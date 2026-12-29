using System;
using System.Collections.Generic;
using System.IO;
using Creactive.DocSel.OfficeImo;
using Creactive.DocSel.PdfSharp;
using Creactive.DocSel.Sample.Model;
using PdfSharp.Fonts;
using PdfSharp.Snippets.Font;
using static Creactive.DocSel.Sample.Model.AtfFields;

// Fills the form with both writers, using made-up data, to compare the results.
// Usage: dotnet run [template.pdf [output folder]]
var template = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "4473.pdf");
var output = args.Length > 1 ? args[1] : Path.Combine(AppContext.BaseDirectory, "output");
Directory.CreateDirectory(output);

GlobalFontSettings.FontResolver ??= new FailsafeFontResolver();

var form = new Form4473
{
    SellerTransactionNumber = "SAMPLE-0000",
    LastName = "TEST",
    FirstName = "SAMPLE",
    MiddleName = "NOT REAL",
    WeightLbs = "000",
    SocialSecurityNumber = "000-00-0000",
    TotalNumberOfFirearms = "zero (sample)",
    PlaceOfBirthCity = "Testville",
    PlaceOfBirthState = "Nowhere",
    DateOfBirth = new DateTime(1900, 1, 2),
    CertificationDate = new DateTime(1900, 3, 4),
    IsHispanicOrLatino = false,
    Race = Race.Asian | Race.White,
    FirearmCategories = FirearmCategory.Handgun | FirearmCategory.Other,
    Firearms = new List<FirearmManufacturer>
    {
        new FirearmManufacturer { Name = "SAMPLE MAKER 1" },
        new FirearmManufacturer { Name = "SAMPLE MAKER 2" }
    },
    DynamicField = new KeyValuePair<string, string>(P1 + "TextField11[0]", "SAMPLE")
};

foreach (var flatten in new[] { false, true })
{
    var suffix = flatten ? "-flattened.pdf" : ".pdf";
    Run("PDFsharp" + suffix, path => PdfSharpSerializer.WriteDocumentFromClass<Form4473>(form, template, path, flatten));
    Run("OfficeIMO" + suffix, path => OfficeImoSerializer.WriteDocumentFromClass<Form4473>(form, template, path, flatten));
}

void Run(string name, Action<string> write)
{
    var path = Path.Combine(output, name);
    try
    {
        write(path);
        Console.WriteLine($"{name}: written to {path}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{name}: {ex.GetType().Name}: {ex.Message}");
    }
}
