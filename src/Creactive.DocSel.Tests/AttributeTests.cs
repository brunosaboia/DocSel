using Creactive.DocSel.Attributes;
using Xunit;

namespace Creactive.DocSel.Tests
{
    public class AttributeTests
    {
        [Fact]
        public void JoinValue_DefaultsToAmpersandJoiner()
        {
            var attr = new DocumentJoinValueAttribute("Field");

            Assert.Equal(" & ", attr.Joiner);
            Assert.Equal("Field", attr.FieldName);
        }

        [Fact]
        public void JoinValue_UsesProvidedJoiner()
        {
            var attr = new DocumentJoinValueAttribute("Field", "/");

            Assert.Equal("/", attr.Joiner);
        }

        [Fact]
        public void List_DefaultsToZeroBasedIndex()
        {
            var attr = new DocumentListAttribute();

            Assert.Equal(0, attr.InitialIndex);
        }

        [Fact]
        public void List_UsesProvidedInitialIndex()
        {
            var attr = new DocumentListAttribute(1);

            Assert.Equal(1, attr.InitialIndex);
        }

        [Fact]
        public void Enum_NoArgsConstructor_HasNullDictionary()
        {
            var attr = new DocumentEnumAttribute();

            Assert.Null(attr.EnumDictionary);
        }

        [Fact]
        public void Enum_AutoValues_GeneratesPowersOfTwo()
        {
            var attr = new DocumentEnumAttribute(false, "A", "B", "C", "D");

            Assert.Equal(1, attr.EnumDictionary["A"]);
            Assert.Equal(2, attr.EnumDictionary["B"]);
            Assert.Equal(4, attr.EnumDictionary["C"]);
            Assert.Equal(8, attr.EnumDictionary["D"]);
        }

        [Fact]
        public void Enum_CustomValues_ParsesKeyEqualsValue()
        {
            var attr = new DocumentEnumAttribute(true, "Reading = 1", "Music = 4", "Travel = 8");

            Assert.Equal(1, attr.EnumDictionary["Reading"]);
            Assert.Equal(4, attr.EnumDictionary["Music"]);
            Assert.Equal(8, attr.EnumDictionary["Travel"]);
        }

        [Fact]
        public void Enum_CustomValues_IgnoresMalformedEntries()
        {
            var attr = new DocumentEnumAttribute(true, "Valid = 2", "not a pair");

            Assert.Single(attr.EnumDictionary);
            Assert.Equal(2, attr.EnumDictionary["Valid"]);
        }

        [Fact]
        public void SplitDate_StoresFieldNames()
        {
            var attr = new DocumentSplitDateAttribute("Y", "M", "D");

            Assert.Equal("Y", attr.YearField);
            Assert.Equal("M", attr.MonthField);
            Assert.Equal("D", attr.DayField);
        }

        [Fact]
        public void SplitBool_StoresFieldNames()
        {
            var attr = new DocumentSplitBoolAttribute("Yes", "No");

            Assert.Equal("Yes", attr.TrueField);
            Assert.Equal("No", attr.FalseField);
        }
    }
}
