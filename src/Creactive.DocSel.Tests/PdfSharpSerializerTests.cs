using System;
using System.IO;
using Creactive.DocSel.PdfSharp;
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
    }
}
