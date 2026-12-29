using System;
using System.Collections.Generic;
using Creactive.DocSel.Serializers;
using Creactive.DocSel.Tests.Models;
using Xunit;

namespace Creactive.DocSel.Tests
{
    public class DocumentDictionaryGeneratorTests
    {
        [Fact]
        public void NullObject_ReturnsEmptyDictionary()
        {
            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<SimpleValueModel>(null);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void SimpleValue_MapsPropertyToNamedField()
        {
            var model = new SimpleValueModel { Name = "Alice", Age = 30 };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<SimpleValueModel>(model);

            Assert.Equal("Alice", result["FullName"]);
            Assert.Equal(30, result["Age"]);
        }

        [Fact]
        public void NullReferenceValue_IsSkipped()
        {
            var model = new SimpleValueModel { Name = null, Age = 42 };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<SimpleValueModel>(model);

            Assert.False(result.ContainsKey("FullName"));
            Assert.Equal(42, result["Age"]);
        }

        [Fact]
        public void DefaultValues_AreWritten_ExceptDatesAndKeyValues()
        {
            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<ValueTypesModel>(new ValueTypesModel());

            Assert.Equal(new Dictionary<string, object> { ["Count"] = 0, ["Size"] = Size.Small, ["Agree"] = false }, result);
        }

        [Fact]
        public void NullableTypes_AreSkippedWhenNull()
        {
            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<NullableTypesModel>(new NullableTypesModel());

            Assert.Empty(result);
        }

        [Fact]
        public void NullableTypes_AreWrittenWhenSetToTheirDefault()
        {
            var model = new NullableTypesModel { Count = 0, Size = Size.Small, Agree = false, Answer = false };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<NullableTypesModel>(model);

            Assert.Equal(new Dictionary<string, object>
            {
                ["Count"] = 0, ["Size"] = Size.Small, ["Agree"] = false, ["Yes"] = false, ["No"] = true
            }, result);
        }

        [Fact]
        public void IndexPlaceholder_IsNotReplacedAtTopLevel()
        {
            // The {} placeholder is only substituted when serializing list elements (index >= 0).
            var item = new LineItem { Description = "Widget", Price = "9.99" };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<LineItem>(item);

            Assert.True(result.ContainsKey("Item{}Description"));
            Assert.True(result.ContainsKey("Item{}Price"));
        }

        [Fact]
        public void JoinValue_ConcatenatesWithDefaultJoiner()
        {
            var model = new JoinModel { FirstName = "Ada", LastName = "Lovelace" };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<JoinModel>(model);

            Assert.Equal("Ada & Lovelace", result["FullName"]);
        }

        [Fact]
        public void JoinValue_ConcatenatesWithCustomJoiner()
        {
            var model = new JoinCustomJoinerModel { Street = "1 Main St", City = "Springfield" };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<JoinCustomJoinerModel>(model);

            Assert.Equal("1 Main St, Springfield", result["Address"]);
        }

        [Fact]
        public void JoinValue_SingleNonNullValue_KeepsRawValue()
        {
            var model = new JoinModel { FirstName = "Solo", LastName = null };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<JoinModel>(model);

            Assert.Equal("Solo", result["FullName"]);
        }

        [Fact]
        public void SplitDate_ProducesYearMonthDayFields()
        {
            var model = new SplitDateModel { BirthDate = new DateTime(1990, 7, 4) };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<SplitDateModel>(model);

            Assert.Equal("1990", result["BirthYear"]);
            Assert.Equal("7", result["BirthMonth"]);
            Assert.Equal("4", result["BirthDay"]);
        }

        [Fact]
        public void SplitDate_DefaultDate_ProducesNoFields()
        {
            var model = new SplitDateModel { BirthDate = default };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<SplitDateModel>(model);

            Assert.False(result.ContainsKey("BirthYear"));
            Assert.False(result.ContainsKey("BirthMonth"));
            Assert.False(result.ContainsKey("BirthDay"));
        }

        [Fact]
        public void SplitBool_True_SetsTrueAndFalseFields()
        {
            var model = new SplitBoolModel { IsActive = true };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<SplitBoolModel>(model);

            Assert.Equal(true, result["IsActiveYes"]);
            Assert.Equal(false, result["IsActiveNo"]);
        }

        [Fact]
        public void SplitBool_False_SetsTrueAndFalseFields()
        {
            var model = new SplitBoolModel { IsActive = false };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<SplitBoolModel>(model);

            Assert.Equal(false, result["IsActiveYes"]);
            Assert.Equal(true, result["IsActiveNo"]);
        }

        [Fact]
        public void List_ZeroBased_SubstitutesRunningIndex()
        {
            var model = new ListModel
            {
                Items = new List<LineItem>
                {
                    new LineItem { Description = "First", Price = "1.00" },
                    new LineItem { Description = "Second", Price = "2.00" }
                }
            };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<ListModel>(model);

            Assert.Equal("First", result["Item0Description"]);
            Assert.Equal("1.00", result["Item0Price"]);
            Assert.Equal("Second", result["Item1Description"]);
            Assert.Equal("2.00", result["Item1Price"]);
        }

        [Fact]
        public void List_OneBased_StartsAtIndexOne()
        {
            var model = new ListOneBasedModel
            {
                Items = new List<LineItem>
                {
                    new LineItem { Description = "First", Price = "1.00" }
                }
            };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<ListOneBasedModel>(model);

            Assert.True(result.ContainsKey("Item1Description"));
            Assert.False(result.ContainsKey("Item0Description"));
        }

        [Fact]
        public void List_SkipsNullElements()
        {
            var model = new ListModel
            {
                Items = new List<LineItem>
                {
                    new LineItem { Description = "Only", Price = "1.00" },
                    null
                }
            };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<ListModel>(model);

            Assert.Equal("Only", result["Item0Description"]);
            // The null element is skipped, so no index-1 fields are produced.
            Assert.False(result.ContainsKey("Item1Description"));
        }

        [Fact]
        public void EnumCustomMap_SingleFlag_SetsMatchingField()
        {
            var model = new EnumCustomMapModel { Hobbies = Hobbies.Music };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<EnumCustomMapModel>(model);

            Assert.Equal(true, result["HobbyMusic"]);
            Assert.False(result.ContainsKey("HobbyReading"));
            Assert.False(result.ContainsKey("HobbySports"));
            Assert.False(result.ContainsKey("HobbyTravel"));
        }

        [Fact]
        public void EnumCustomMap_MultipleFlags_SetsAllMatchingFields()
        {
            var model = new EnumCustomMapModel { Hobbies = Hobbies.Reading | Hobbies.Travel };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<EnumCustomMapModel>(model);

            Assert.Equal(true, result["HobbyReading"]);
            Assert.Equal(true, result["HobbyTravel"]);
            Assert.False(result.ContainsKey("HobbySports"));
            Assert.False(result.ContainsKey("HobbyMusic"));
        }

        [Fact]
        public void EnumNameMap_MultipleFlags_UsesEnumMemberNames()
        {
            var model = new EnumNameMapModel { Hobbies = Hobbies.Sports | Hobbies.Music };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<EnumNameMapModel>(model);

            Assert.Equal(true, result[nameof(Hobbies.Sports)]);
            Assert.Equal(true, result[nameof(Hobbies.Music)]);
            Assert.False(result.ContainsKey(nameof(Hobbies.Reading)));
            Assert.False(result.ContainsKey(nameof(Hobbies.Travel)));
        }

        [Fact]
        public void KeyValue_UsesKeyAsFieldName()
        {
            var model = new KeyValueModel
            {
                Dynamic = new KeyValuePair<string, string>("DynamicField", "DynamicValue")
            };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<KeyValueModel>(model);

            Assert.Equal("DynamicValue", result["DynamicField"]);
        }

        [Fact]
        public void NonGenericOverload_WithNegativeIndex_DoesNotSubstitutePlaceholder()
        {
            var item = new LineItem { Description = "X", Price = "1" };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary(typeof(LineItem), item, -1);

            Assert.True(result.ContainsKey("Item{}Description"));
        }

        [Fact]
        public void GenericIndexedOverload_SubstitutesPlaceholder()
        {
            var item = new LineItem { Description = "X", Price = "1" };

            var result = DocumentDictionaryGenerator.GenerateValuesDictionary<LineItem>(item, 5);

            Assert.True(result.ContainsKey("Item5Description"));
            Assert.True(result.ContainsKey("Item5Price"));
        }
    }
}
