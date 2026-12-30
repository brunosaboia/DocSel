using System;
using System.Collections.Generic;
using System.IO;
using Creactive.DocSel.PdfSharp;
using Creactive.DocSel.Tests.Helpers;
using PdfSharp.Pdf;
using PdfSharp.Pdf.AcroForms;
using PdfSharp.Pdf.IO;
using Xunit;

namespace Creactive.DocSel.Tests
{
    /// <summary>
    /// Integration tests that exercise the full path: dictionary -> PDFsharp AcroForm -> PDF.
    /// Each test builds a fresh template PDF in a temp directory and cleans up afterwards.
    /// </summary>
    public class PdfSharpHelperTests : IDisposable
    {
        private readonly string _dir;
        private readonly string _templatePath;

        public PdfSharpHelperTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "docsel-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
            _templatePath = Path.Combine(_dir, "template.pdf");
            PdfTemplateFactory.CreateNameAndAgreeTemplate(_templatePath);
        }

        public void Dispose()
        {
            try { Directory.Delete(_dir, recursive: true); } catch { /* best effort */ }
        }

        [Fact]
        public void WritePdfValues_FromPaths_FillsTextAndCheckbox()
        {
            var outPath = Path.Combine(_dir, "out.pdf");
            var dict = new Dictionary<string, object>
            {
                ["Name"] = "Hello World",
                ["Agree"] = true
            };

            PdfSharpHelper.WritePdfValues(_templatePath, outPath, dict, flatten: false);

            using var result = PdfReader.Open(outPath, PdfDocumentOpenMode.Import);
            var fields = result.AcroForm.Fields;
            Assert.Contains("Hello World", fields["Name"].Value.ToString());
            Assert.True(((PdfCheckBoxField)fields["Agree"]).Checked);
        }

        [Fact]
        public void WritePdfValues_UncheckedCheckbox_StaysOff()
        {
            var outPath = Path.Combine(_dir, "out.pdf");
            var dict = new Dictionary<string, object> { ["Agree"] = false };

            PdfSharpHelper.WritePdfValues(_templatePath, outPath, dict, flatten: false);

            using var result = PdfReader.Open(outPath, PdfDocumentOpenMode.Import);
            Assert.False(((PdfCheckBoxField)result.AcroForm.Fields["Agree"]).Checked);
        }

        [Fact]
        public void WritePdfValues_SetsNeedAppearances()
        {
            var outPath = Path.Combine(_dir, "out.pdf");
            var dict = new Dictionary<string, object> { ["Name"] = "X" };

            PdfSharpHelper.WritePdfValues(_templatePath, outPath, dict, flatten: false);

            using var result = PdfReader.Open(outPath, PdfDocumentOpenMode.Import);
            var na = result.AcroForm.Elements["/NeedAppearances"] as PdfBoolean;
            Assert.NotNull(na);
            Assert.True(na.Value);
        }

        [Fact]
        public void WritePdfValues_UnknownFields_AreIgnored()
        {
            var outPath = Path.Combine(_dir, "out.pdf");
            var dict = new Dictionary<string, object>
            {
                ["Name"] = "Present",
                ["DoesNotExist"] = "ignored"
            };

            // Should not throw even though "DoesNotExist" is not in the template.
            PdfSharpHelper.WritePdfValues(_templatePath, outPath, dict, flatten: false);

            using var result = PdfReader.Open(outPath, PdfDocumentOpenMode.Import);
            Assert.Contains("Present", result.AcroForm.Fields["Name"].Value.ToString());
        }

        [Fact]
        public void WritePdfValues_WithFlatten_MakesFieldsReadOnly()
        {
            var outPath = Path.Combine(_dir, "out.pdf");
            var dict = new Dictionary<string, object> { ["Name"] = "Locked" };

            PdfSharpHelper.WritePdfValues(_templatePath, outPath, dict, flatten: true);

            using var result = PdfReader.Open(outPath, PdfDocumentOpenMode.Import);
            Assert.True(result.AcroForm.Fields["Name"].ReadOnly);
            Assert.True(result.AcroForm.Fields["Agree"].ReadOnly);
        }

        [Fact]
        public void FlattenDocument_SetsAllFieldsReadOnly()
        {
            using var doc = PdfReader.Open(_templatePath, PdfDocumentOpenMode.Modify);
            Assert.False(doc.AcroForm.Fields["Name"].ReadOnly);

            PdfSharpHelper.FlattenDocument(doc);

            Assert.True(doc.AcroForm.Fields["Name"].ReadOnly);
            Assert.True(doc.AcroForm.Fields["Agree"].ReadOnly);
        }

        [Fact]
        public void FlattenDocument_LocksNestedFields()
        {
            var path = Path.Combine(_dir, "flattened.pdf");
            using (var doc = PdfReader.Open(Path.Combine(AppContext.BaseDirectory, "4473.pdf"), PdfDocumentOpenMode.Modify))
            {
                PdfSharpHelper.FlattenDocument(doc);
                doc.Save(path);
            }

            using var result = PdfReader.Open(path, PdfDocumentOpenMode.Import);
            var fields = result.AcroForm.Fields;
            Assert.Equal(149, fields.DescendantNames.Length);
            Assert.All(fields.DescendantNames, name => Assert.True(fields[name].ReadOnly, name));
        }

        [Fact]
        public void WritePdfValues_OnDocument_ReturnsFilledInMemoryDocument()
        {
            using var doc = PdfReader.Open(_templatePath, PdfDocumentOpenMode.Modify);
            var dict = new Dictionary<string, object> { ["Name"] = "InMemory" };

            PdfSharpHelper.WritePdfValues(doc, dict, flatten: false);

            Assert.Contains("InMemory", doc.AcroForm.Fields["Name"].Value.ToString());
        }
    }
}
