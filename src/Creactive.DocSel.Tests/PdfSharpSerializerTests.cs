using System;
using System.Collections.Generic;
using System.IO;
using Creactive.DocSel.PdfSharp;
using Creactive.DocSel.Serializers;
using Creactive.DocSel.Tests.Helpers;
using Creactive.DocSel.Tests.Models;
using PdfSharp.Pdf.AcroForms;
using PdfSharp.Pdf.IO;
using Xunit;

namespace Creactive.DocSel.Tests
{
    /// <summary>
    /// End-to-end tests for the public entry point: an annotated object all the way to a PDF.
    /// </summary>
    public class PdfSharpSerializerTests : IDisposable
    {
        private readonly string _dir;
        private readonly string _templatePath;

        public PdfSharpSerializerTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "docsel-ser-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
            _templatePath = Path.Combine(_dir, "template.pdf");
            PdfTemplateFactory.CreateNameAndAgreeTemplate(_templatePath);
        }

        public void Dispose()
        {
            try { Directory.Delete(_dir, recursive: true); } catch { /* best effort */ }
        }

        [Fact]
        public void WriteDocumentFromClass_FillsTemplateFromAnnotatedObject()
        {
            var outPath = Path.Combine(_dir, "out.pdf");
            var model = new PersonFormModel { Name = "Jane Doe", Agree = true };

            PdfSharpSerializer.WriteDocumentFromClass<PersonFormModel>(model, _templatePath, outPath, flatten: false);

            using var result = PdfReader.Open(outPath, PdfDocumentOpenMode.Import);
            var fields = result.AcroForm.Fields;
            Assert.Contains("Jane Doe", fields["Name"].Value.ToString());
            Assert.True(((PdfCheckBoxField)fields["Agree"]).Checked);
        }

        [Fact]
        public void DocumentFromClass_FromPath_ReturnsFilledDocument()
        {
            var model = new PersonFormModel { Name = "In Memory", Agree = false };

            using var doc = PdfSharpSerializer.DocumentFromClass<PersonFormModel>(model, _templatePath, flatten: false);

            Assert.Contains("In Memory", doc.AcroForm.Fields["Name"].Value.ToString());
            Assert.False(((PdfCheckBoxField)doc.AcroForm.Fields["Agree"]).Checked);
        }

        [Fact]
        public void WriteDocumentFromClass_WithFlatten_ProducesReadOnlyFields()
        {
            var outPath = Path.Combine(_dir, "out.pdf");
            var model = new PersonFormModel { Name = "Locked", Agree = true };

            PdfSharpSerializer.WriteDocumentFromClass<PersonFormModel>(model, _templatePath, outPath, flatten: true);

            using var result = PdfReader.Open(outPath, PdfDocumentOpenMode.Import);
            Assert.True(result.AcroForm.Fields["Name"].ReadOnly);
        }

        [Fact]
        public void Strict_ReportsEveryMissingField_AndWritesNothing()
        {
            var outPath = Path.Combine(_dir, "out.pdf");
            var model = new SimpleValueModel { Name = "Jane Doe", Age = 1 };
            var expected = DocumentDictionaryGenerator.GenerateValuesDictionary<SimpleValueModel>(model).Keys;

            var ex = Assert.Throws<MissingFieldsException>(() =>
                PdfSharpSerializer.WriteDocumentFromClass<SimpleValueModel>(model, _templatePath, outPath, strict: true));

            Assert.Equal(expected, ex.FieldNames);
            Assert.All(expected, name => Assert.Contains(name, ex.Message));
            Assert.False(File.Exists(outPath));
        }

        [Fact]
        public void Strict_LeavesAnOpenDocumentUnchanged()
        {
            using var doc = PdfReader.Open(_templatePath, PdfDocumentOpenMode.Modify);
            var values = new Dictionary<string, object> { ["Agree"] = true, ["Nope"] = "x" };

            var ex = Assert.Throws<MissingFieldsException>(() =>
                PdfSharpHelper.WritePdfValues(doc, values, flatten: true, strict: true));

            Assert.Equal(new[] { "Nope" }, ex.FieldNames);
            Assert.False(((PdfCheckBoxField)doc.AcroForm.Fields["Agree"]).Checked);
            Assert.False(doc.AcroForm.Fields["Agree"].ReadOnly);
        }

        [Fact]
        public void Strict_FillsTheFormWhenAllFieldsExist()
        {
            var model = new PersonFormModel { Name = "Jane Doe", Agree = true };

            using var fromPath = PdfSharpSerializer.DocumentFromClass<PersonFormModel>(model, _templatePath, strict: true);

            Assert.Contains("Jane Doe", fromPath.AcroForm.Fields["Name"].Value.ToString());
            Assert.True(((PdfCheckBoxField)fromPath.AcroForm.Fields["Agree"]).Checked);
        }

        [Fact]
        public void MissingFields_AreIgnoredByDefault()
        {
            var outPath = Path.Combine(_dir, "out.pdf");

            PdfSharpSerializer.WriteDocumentFromClass<SimpleValueModel>(new SimpleValueModel { Name = "x" }, _templatePath, outPath);

            Assert.True(File.Exists(outPath));
        }
    }
}
