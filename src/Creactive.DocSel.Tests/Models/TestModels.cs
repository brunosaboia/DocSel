using System;
using System.Collections.Generic;
using Creactive.DocSel.Attributes;

namespace Creactive.DocSel.Tests.Models
{
    /// <summary>
    /// A flags enum used to exercise the bitwise enum mapping (auto powers-of-two and custom mapping).
    /// </summary>
    [Flags]
    public enum Hobbies
    {
        None = 0,
        Reading = 1,
        Sports = 2,
        Music = 4,
        Travel = 8
    }

    /// <summary>
    /// Simple value mapping.
    /// </summary>
    public class SimpleValueModel
    {
        [DocumentValue("FullName")]
        public string Name { get; set; }

        [DocumentValue("Age")]
        public int Age { get; set; }
    }

    /// <summary>
    /// Two properties joined into a single field.
    /// </summary>
    public class JoinModel
    {
        [DocumentJoinValue("FullName")]
        public string FirstName { get; set; }

        [DocumentJoinValue("FullName")]
        public string LastName { get; set; }
    }

    /// <summary>
    /// Two properties joined into a single field with a custom joiner.
    /// </summary>
    public class JoinCustomJoinerModel
    {
        [DocumentJoinValue("Address", ", ")]
        public string Street { get; set; }

        [DocumentJoinValue("Address", ", ")]
        public string City { get; set; }
    }

    /// <summary>
    /// A date split into year/month/day fields.
    /// </summary>
    public class SplitDateModel
    {
        [DocumentSplitDate("BirthYear", "BirthMonth", "BirthDay")]
        public DateTime BirthDate { get; set; }
    }

    /// <summary>
    /// A boolean split into two mutually-exclusive fields.
    /// </summary>
    public class SplitBoolModel
    {
        [DocumentSplitBool("IsActiveYes", "IsActiveNo")]
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// An element of a list, using the {} index placeholder.
    /// </summary>
    public class LineItem
    {
        [DocumentValue("Item{}Description")]
        public string Description { get; set; }

        [DocumentValue("Item{}Price")]
        public string Price { get; set; }
    }

    /// <summary>
    /// A model containing a list of elements.
    /// </summary>
    public class ListModel
    {
        [DocumentList]
        public List<LineItem> Items { get; set; }
    }

    /// <summary>
    /// A model containing a list of elements starting at index 1.
    /// </summary>
    public class ListOneBasedModel
    {
        [DocumentList(1)]
        public List<LineItem> Items { get; set; }
    }

    /// <summary>
    /// Enum mapped with custom "key = value" field mapping.
    /// </summary>
    public class EnumCustomMapModel
    {
        [DocumentEnum(true, "HobbyReading = 1", "HobbySports = 2", "HobbyMusic = 4", "HobbyTravel = 8")]
        public Hobbies Hobbies { get; set; }
    }

    /// <summary>
    /// Enum mapped using the enum member names (no custom mapping).
    /// </summary>
    public class EnumNameMapModel
    {
        [DocumentEnum]
        public Hobbies Hobbies { get; set; }
    }

    /// <summary>
    /// A dynamic field whose name comes from the KeyValuePair key.
    /// </summary>
    public class KeyValueModel
    {
        [DocumentKeyValue]
        public KeyValuePair<string, string> Dynamic { get; set; }
    }

    public enum Size
    {
        Small,
        Large
    }

    public class NullableTypesModel
    {
        [DocumentValue("Count")]
        public int? Count { get; set; }

        [DocumentValue("Size")]
        public Size? Size { get; set; }

        [DocumentValue("Agree")]
        public bool? Agree { get; set; }

        [DocumentSplitBool("Yes", "No")]
        public bool? Answer { get; set; }
    }

    /// <summary>
    /// Value types, which have a default value even when nothing was set.
    /// </summary>
    public class ValueTypesModel
    {
        [DocumentValue("Count")]
        public int Count { get; set; }

        [DocumentValue("Size")]
        public Size Size { get; set; }

        [DocumentValue("Date")]
        public DateTime Date { get; set; }

        [DocumentValue("Agree")]
        public bool Agree { get; set; }

        [DocumentKeyValue]
        public KeyValuePair<string, string> Dynamic { get; set; }
    }

    /// <summary>
    /// Maps directly onto the "Name" (text) and "Agree" (checkbox) fields of the
    /// integration-test template PDF.
    /// </summary>
    public class PersonFormModel
    {
        [DocumentValue("Name")]
        public string Name { get; set; }

        [DocumentValue("Agree")]
        public bool Agree { get; set; }
    }
}
