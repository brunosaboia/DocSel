using System;
using System.Collections.Generic;
using Creactive.DocSel.Attributes;
using static Creactive.DocSel.Sample.Model.AtfFields;

namespace Creactive.DocSel.Sample.Model
{
    /// <summary>
    /// A plain C# object describing the data for an ATF Form 4473, annotated so that
    /// DocSel can serialize it straight into the form's AcroForm fields.
    ///
    /// This single class is deliberately built to exercise EVERY DocSel attribute:
    ///   - DocumentValue       (simple text fields)
    ///   - DocumentJoinValue   (several properties concatenated into one field)
    ///   - DocumentSplitDate   (a DateTime spread across month/day/year fields)
    ///   - DocumentSplitBool   (a bool driving two mutually-exclusive checkboxes)
    ///   - DocumentEnum        (a [Flags] enum lighting up several checkboxes)
    ///   - DocumentList        (a collection filling indexed/repeating fields)
    ///   - DocumentKeyValue    (a field whose NAME is chosen at runtime)
    /// </summary>
    public class Form4473
    {
        // ------------------------------------------------------------------
        // DocumentValue: map a single property to a single named text field.
        // ------------------------------------------------------------------

        /// <summary>Seller's transaction number (top of page 1).</summary>
        [DocumentValue(P1 + "TextField1[0]")]
        public string SellerTransactionNumber { get; set; }

        /// <summary>Question 9 - Transferee's/Buyer's Full Name (Last / First / Middle).</summary>
        [DocumentValue(P1 + "TextField2[0]")]
        public string LastName { get; set; }

        [DocumentValue(P1 + "TextField2[1]")]
        public string FirstName { get; set; }

        [DocumentValue(P1 + "TextField2[2]")]
        public string MiddleName { get; set; }

        /// <summary>Question 13 - Weight (lbs.).</summary>
        [DocumentValue(P1 + "TextField8[0]")]
        public string WeightLbs { get; set; }

        /// <summary>Question 16 - Social Security Number (optional).</summary>
        [DocumentValue(P1 + "TextField10[0]")]
        public string SocialSecurityNumber { get; set; }

        /// <summary>Question 6 - Total number of firearms (spelled out, e.g. "two").</summary>
        [DocumentValue(P1 + "TextField19[15]")]
        public string TotalNumberOfFirearms { get; set; }

        // ------------------------------------------------------------------
        // DocumentJoinValue: concatenate several properties into one field.
        // Question 11 - Place of Birth (U.S. City and State) is a single field,
        // so we join the city and state with ", ".
        // ------------------------------------------------------------------

        [DocumentJoinValue(P1 + "TextField5[0]", ", ")]
        public string PlaceOfBirthCity { get; set; }

        [DocumentJoinValue(P1 + "TextField5[0]", ", ")]
        public string PlaceOfBirthState { get; set; }

        // ------------------------------------------------------------------
        // DocumentSplitDate: one DateTime -> three separate fields.
        // The attribute takes the YEAR, MONTH and DAY field names (in that order).
        // ------------------------------------------------------------------

        /// <summary>Question 15 - Birth Date (Month / Day / Year fields).</summary>
        [DocumentSplitDate(P1 + "TextField9[2]", P1 + "TextField9[0]", P1 + "TextField9[1]")]
        public DateTime DateOfBirth { get; set; }

        /// <summary>Question 23 - Certification Date (page 2: Month / Day / Year).</summary>
        [DocumentSplitDate(P2 + "TextField27[0]", P2 + "TextField25[0]", P2 + "TextField26[0]")]
        public DateTime CertificationDate { get; set; }

        // ------------------------------------------------------------------
        // DocumentSplitBool: a bool toggling two mutually-exclusive checkboxes.
        // Question 18.a - Ethnicity: Hispanic or Latino vs. Not Hispanic or Latino.
        // ------------------------------------------------------------------

        [DocumentSplitBool(P1 + "CheckBox1[0]", P1 + "CheckBox2[0]")]
        public bool IsHispanicOrLatino { get; set; }

        // ------------------------------------------------------------------
        // DocumentEnum (custom mapping): a [Flags] enum where each flag maps to a
        // specific checkbox field. The "{field} = {bit}" strings tie each enum bit
        // to the checkbox that should be ticked when that bit is set.
        // ------------------------------------------------------------------

        /// <summary>Question 18.b - Race (one or more).</summary>
        [DocumentEnum(true,
            P1 + "CheckBox1[1] = 1",   // American Indian or Alaska Native
            P1 + "CheckBox2[1] = 2",   // Asian
            P1 + "CheckBox1[2] = 4",   // Black or African American
            P1 + "CheckBox2[2] = 8",   // Native Hawaiian or Other Pacific Islander
            P1 + "CheckBox2[3] = 16")] // White
        public Race Race { get; set; }

        /// <summary>Question 24 - Category of firearm(s) to be transferred (page 2).</summary>
        [DocumentEnum(true,
            P2 + "CheckBox4[0] = 1",   // Handgun
            P2 + "CheckBox4[1] = 2",   // Long Gun
            P2 + "CheckBox4[2] = 4")]  // Other Firearm
        public FirearmCategory FirearmCategories { get; set; }

        // ------------------------------------------------------------------
        // DocumentList: a collection mapped to repeating/indexed fields. The "{}"
        // placeholder in the child field names is replaced with the element index.
        // The 4473 firearm table stores each manufacturer in TextField19[0..2],
        // so the list fills those rows top to bottom.
        // ------------------------------------------------------------------

        [DocumentList(0)]
        public List<FirearmManufacturer> Firearms { get; set; }

        // ------------------------------------------------------------------
        // DocumentKeyValue: the field NAME itself is data, decided at runtime.
        // Here it is used to drop a value into the UPIN field (question 17) without
        // the field name being hard-coded on the property.
        // ------------------------------------------------------------------

        [DocumentKeyValue]
        public KeyValuePair<string, string> DynamicField { get; set; }
    }

    /// <summary>
    /// One row of the firearm manufacturer column. Used by <see cref="Form4473.Firearms"/>
    /// to demonstrate <see cref="DocumentListAttribute"/>; the "{}" placeholder becomes
    /// the row index (0, 1, 2, ...).
    /// </summary>
    public class FirearmManufacturer
    {
        [DocumentValue(P1 + "TextField19[{}]")]
        public string Name { get; set; }
    }
}
