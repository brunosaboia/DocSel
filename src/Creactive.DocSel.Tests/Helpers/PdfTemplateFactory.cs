using System.Text;
using PdfSharp.Pdf;

namespace Creactive.DocSel.Tests.Helpers
{
    /// <summary>
    /// Builds minimal AcroForm template PDFs for integration testing, since PDFsharp 6
    /// does not expose a public API to create form fields. The fields are constructed
    /// directly against the low-level PDF object model the way a real template authored
    /// in Acrobat would be (with /AP appearance streams for checkboxes).
    /// </summary>
    public static class PdfTemplateFactory
    {
        /// <summary>
        /// Creates a template PDF with a single-page form containing:
        /// a text field named "Name" and a checkbox named "Agree".
        /// </summary>
        /// <param name="path">Where to write the template.</param>
        public static void CreateNameAndAgreeTemplate(string path)
        {
            var doc = new PdfDocument();
            var page = doc.AddPage();

            var acro = new PdfDictionary(doc);
            doc.Internals.AddObject(acro);
            acro.Elements["/DA"] = new PdfString("/Helv 0 Tf 0 g");

            var fields = new PdfArray(doc);

            // ---- Text field "Name" ----
            var text = new PdfDictionary(doc);
            doc.Internals.AddObject(text);
            text.Elements["/FT"] = new PdfName("/Tx");
            text.Elements["/T"] = new PdfString("Name");
            text.Elements["/Type"] = new PdfName("/Annot");
            text.Elements["/Subtype"] = new PdfName("/Widget");
            text.Elements["/P"] = page.Reference;
            text.Elements["/Rect"] = MakeRect(doc, 100, 700, 300, 720);
            fields.Elements.Add(text.Reference);

            // ---- Checkbox "Agree" ----
            var check = new PdfDictionary(doc);
            doc.Internals.AddObject(check);
            check.Elements["/FT"] = new PdfName("/Btn");
            check.Elements["/T"] = new PdfString("Agree");
            check.Elements["/Type"] = new PdfName("/Annot");
            check.Elements["/Subtype"] = new PdfName("/Widget");
            check.Elements["/P"] = page.Reference;
            check.Elements["/V"] = new PdfName("/Off");
            check.Elements["/AS"] = new PdfName("/Off");
            check.Elements["/Rect"] = MakeRect(doc, 100, 650, 120, 670);

            // Appearance dictionary giving the checkbox an explicit "/Yes" on-state.
            var ap = new PdfDictionary(doc);
            var normal = new PdfDictionary(doc);
            normal.Elements["/Yes"] = MakeAppearanceStream(doc).Reference;
            normal.Elements["/Off"] = MakeAppearanceStream(doc).Reference;
            ap.Elements["/N"] = normal;
            check.Elements["/AP"] = ap;
            fields.Elements.Add(check.Reference);

            acro.Elements["/Fields"] = fields;
            doc.Internals.Catalog.Elements["/AcroForm"] = acro.Reference;

            var annots = new PdfArray(doc);
            annots.Elements.Add(text.Reference);
            annots.Elements.Add(check.Reference);
            page.Elements["/Annots"] = annots;

            doc.Save(path);
        }

        private static PdfArray MakeRect(PdfDocument doc, int x1, int y1, int x2, int y2)
        {
            var rect = new PdfArray(doc);
            rect.Elements.Add(new PdfInteger(x1));
            rect.Elements.Add(new PdfInteger(y1));
            rect.Elements.Add(new PdfInteger(x2));
            rect.Elements.Add(new PdfInteger(y2));
            return rect;
        }

        private static PdfDictionary MakeAppearanceStream(PdfDocument doc)
        {
            var stream = new PdfDictionary(doc);
            doc.Internals.AddObject(stream);
            stream.Elements["/Type"] = new PdfName("/XObject");
            stream.Elements["/Subtype"] = new PdfName("/Form");
            var bbox = new PdfArray(doc);
            bbox.Elements.Add(new PdfInteger(0));
            bbox.Elements.Add(new PdfInteger(0));
            bbox.Elements.Add(new PdfInteger(20));
            bbox.Elements.Add(new PdfInteger(20));
            stream.Elements["/BBox"] = bbox;
            stream.CreateStream(Encoding.ASCII.GetBytes(string.Empty));
            return stream;
        }
    }
}
