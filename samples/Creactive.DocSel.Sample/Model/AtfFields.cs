using System;

namespace Creactive.DocSel.Sample.Model
{
    /// <summary>
    /// Fully-qualified AcroForm field-name prefixes for the ATF Form 4473 PDF.
    ///
    /// The 4473 is an XFA (Adobe LiveCycle) form, so every field lives under a
    /// hierarchical name such as "topmostSubform[0].Page1[0].TextField2[0]".
    /// These constants let the attributes in <see cref="Form4473"/> read cleanly,
    /// e.g. <c>P1 + "TextField2[0]"</c>.
    /// </summary>
    public static class AtfFields
    {
        public const string P1 = "topmostSubform[0].Page1[0].";
        public const string P2 = "topmostSubform[0].Page2[0].";
        public const string P3 = "topmostSubform[0].Page3[0].";
    }

    /// <summary>
    /// Question 18.b. Race. A [Flags] enum so the transferee can select one or more.
    /// The bit values line up with the custom mapping in <see cref="Form4473.Race"/>.
    /// </summary>
    [Flags]
    public enum Race
    {
        None = 0,
        AmericanIndianOrAlaskaNative = 1,
        Asian = 2,
        BlackOrAfricanAmerican = 4,
        NativeHawaiianOrOtherPacificIslander = 8,
        White = 16
    }

    /// <summary>
    /// Question 24. Category of firearm(s) to be transferred. Also multi-select.
    /// </summary>
    [Flags]
    public enum FirearmCategory
    {
        None = 0,
        Handgun = 1,
        LongGun = 2,
        Other = 4
    }
}
