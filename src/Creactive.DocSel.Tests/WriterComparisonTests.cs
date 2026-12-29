using Creactive.DocSel.Attributes;
using Creactive.DocSel.OfficeImo;
using Creactive.DocSel.PdfSharp;
using Creactive.DocSel.Tests.Helpers;
using Creactive.DocSel.Tests.Models;
using OfficeIMO.Pdf;
using PdfSharp.Pdf.AcroForms;
using PdfSharp.Pdf.IO;

namespace Creactive.DocSel.Tests
{
    /// <summary>
    /// Runs the same cases through the PDFsharp and OfficeIMO writers.
    /// </summary>
    public class WriterComparisonTests : IDisposable
    {
        public enum Writer { PdfSharp, OfficeImo }

        private readonly string _dir = Directory.CreateTempSubdirectory("docsel-writers").FullName;
        private readonly string _template;
        private readonly string _output;

        public WriterComparisonTests()
        {
            _template = Path.Combine(_dir, "template.pdf");
            _output = Path.Combine(_dir, "out.pdf");
            PdfTemplateFactory.CreateNameAndAgreeTemplate(_template);
        }

        public void Dispose() => Directory.Delete(_dir, recursive: true);

        [Theory]
        [InlineData(Writer.PdfSharp, true)]
        [InlineData(Writer.PdfSharp, false)]
        [InlineData(Writer.OfficeImo, true)]
        [InlineData(Writer.OfficeImo, false)]
        public void FillsTextAndCheckBox(Writer writer, bool agree)
        {
            Write(writer, new PersonFormModel { Name = "Jane Doe", Agree = agree }, _template, flatten: false);

            using var result = PdfReader.Open(_output, PdfDocumentOpenMode.Import);
            Assert.Equal("Jane Doe", ((PdfTextField)result.AcroForm.Fields["Name"]).Text);
            var checkBox = (PdfCheckBoxField)result.AcroForm.Fields["Agree"];
            Assert.Equal(agree, checkBox.Checked);
            Assert.Equal(agree ? "/Yes" : "/Off", checkBox.Elements.GetName("/AS"));
        }

        [Theory]
        [InlineData(Writer.PdfSharp)]
        [InlineData(Writer.OfficeImo)]
        public void IgnoresUnknownFields(Writer writer)
        {
            Write(writer, new SimpleValueModel { Name = "Nobody", Age = 1 }, _template, flatten: false);

            Assert.True(File.Exists(_output));
        }

        [Fact]
        public void PdfSharp_FlatteningOnlyMakesFieldsReadOnly()
        {
            Write(Writer.PdfSharp, new PersonFormModel { Name = "Jane Doe", Agree = true }, _template, flatten: true);

            using var result = PdfDocument.Load(_output);
            Assert.All(result.Forms.GetForInteraction().Fields, f => Assert.True(f.IsReadOnly));
            Assert.NotEmpty(result.Forms.GetForInteraction().Fields);
        }

        [Fact]
        public void OfficeImo_FlatteningRemovesTheFields()
        {
            Write(Writer.OfficeImo, new PersonFormModel { Name = "Jane Doe", Agree = true }, _template, flatten: true);

            using var result = PdfDocument.Load(_output);
            Assert.Empty(result.Forms.GetForInteraction().Fields);
        }

        [Theory]
        [InlineData(Writer.PdfSharp, false)]
        [InlineData(Writer.PdfSharp, true)]
        [InlineData(Writer.OfficeImo, false)]
        [InlineData(Writer.OfficeImo, true)]
        public void DrawsImagesOverTheirField(Writer writer, bool flatten)
        {
            Write(writer, new ImageModel { Image = Png }, _template, flatten);

            using var result = PdfReader.Open(_output, PdfDocumentOpenMode.Import);
            var resources = result.Pages[0].Elements.GetDictionary("/Resources");
            Assert.NotEmpty(resources.Elements.GetDictionary("/XObject").Elements);
        }

        [Fact]
        public void PdfSharp_FillsTheReal4473Form()
        {
            Write(Writer.PdfSharp, new Form4473Model { LastName = "TEST" }, Form4473, flatten: false);

            using var result = PdfReader.Open(_output, PdfDocumentOpenMode.Import);
            Assert.Contains("TEST", result.AcroForm.Fields["topmostSubform[0].Page1[0].TextField2[0]"].Value.ToString());
        }

        /// <summary>
        /// Records a limit of OfficeIMO.Pdf 4.1.0: it treats this form as signed. If this
        /// test starts failing after an upgrade, the writer can probably be used for it.
        /// </summary>
        [Fact]
        public void OfficeImo_RefusesTheReal4473Form()
        {
            Assert.Throws<PdfMutationBlockedException>(() =>
                Write(Writer.OfficeImo, new Form4473Model { LastName = "TEST" }, Form4473, flatten: false));
            Assert.False(File.Exists(_output));
        }

        private void Write<T>(Writer writer, T model, string template, bool flatten) where T : class
        {
            if (writer == Writer.PdfSharp)
                PdfSharpSerializer.WriteDocumentFromClass<T>(model, template, _output, flatten);
            else
                OfficeImoSerializer.WriteDocumentFromClass<T>(model, template, _output, flatten);
        }

        private static string Form4473 => Path.Combine(AppContext.BaseDirectory, "4473.pdf");

        private static readonly byte[] Png = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAIAAACQd1PeAAAADElEQVR4nGP4z8AAAAMBAQDJ/pLvAAAAAElFTkSuQmCC");

        private class ImageModel
        {
            [DocumentValue("Name")]
            public byte[] Image { get; set; }
        }

        private class Form4473Model
        {
            [DocumentValue("topmostSubform[0].Page1[0].TextField2[0]")]
            public string LastName { get; set; }
        }
    }
}
