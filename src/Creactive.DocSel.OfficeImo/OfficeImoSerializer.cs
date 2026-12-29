using Creactive.DocSel.Serializers;
using OfficeIMO;
using OfficeIMO.Pdf;

namespace Creactive.DocSel.OfficeImo
{
    /// <summary>
    /// Fills PDF forms from annotated objects using OfficeIMO.Pdf
    /// </summary>
    public static class OfficeImoSerializer
    {
        /// <summary>
        /// Writes a PDF document from an object
        /// </summary>
        /// <param name="obj">The object to construct the PDF from</param>
        /// <param name="sourcePath">The path of the source (template) PDF</param>
        /// <param name="destinationPath">The path to write the document to</param>
        /// <param name="flatten">Whether to turn the filled fields into regular page content</param>
        /// <exception cref="PdfMutationBlockedException">The form cannot be changed safely, for example because it is signed</exception>
        public static void WriteDocumentFromClass<T>(object obj, string sourcePath, string destinationPath, bool flatten = true) where T : class
        {
            var values = DocumentDictionaryGenerator.GenerateValuesDictionary<T>(obj);

            using var document = PdfDocument.Load(sourcePath);
            WritePdfValues(document, values, flatten);
            document.Save(destinationPath);
        }

        /// <summary>
        /// Fills the fields of a document. Values for fields the form does not have are ignored.
        /// </summary>
        public static void WritePdfValues(PdfDocument document, Dictionary<string, object> values, bool flatten = true)
        {
            var fields = document.Forms.GetForInteraction().Fields.ToDictionary(f => f.Name);
            var fieldValues = new Dictionary<string, PdfFormFieldValue>();
            var images = new List<(PdfFormWidget Widget, byte[] Image)>();

            foreach (var (name, value) in values)
            {
                if (value == null || !fields.TryGetValue(name, out var field))
                    continue;

                if (value is byte[] image)
                {
                    images.AddRange(field.Widgets.Where(w => w.PageNumber.HasValue).Select(w => (w, image)));
                }
                else if (value is bool isChecked)
                {
                    if (field.IsCheckBox)
                        fieldValues[name] = isChecked ? GetOnState(field) : "Off";
                }
                else
                {
                    fieldValues[name] = value.ToString();
                }
            }

            // Stamped first, because flattening removes the fields
            foreach (var (widget, image) in images)
            {
                document.Stamp.Image(image, new PdfImageStampOptions
                {
                    TargetPages = OfficePageSelector.From(widget.PageNumber.Value),
                    X = OfficeLength.Points(widget.X1),
                    Y = OfficeLength.Points(widget.Y1),
                    Width = OfficeLength.Points(widget.Width),
                    Height = OfficeLength.Points(widget.Height)
                });
            }

            if (fieldValues.Count > 0)
            {
                var plan = document.PlanMutation(PdfMutationOperation.FillFormFields, fieldValues.Keys);
                if (!flatten && plan.ExecutionMode == PdfMutationExecutionMode.AppendOnly)
                {
                    // Viewers such as Acrobat would otherwise keep showing the old values from the XFA data
                    document.Forms.AppendRevision(fieldValues, new PdfIncrementalFormFieldUpdateOptions
                    {
                        GenerateAppearanceStreams = true,
                        KeepNeedAppearances = false,
                        XfaHandling = PdfFormXfaHandling.Remove
                    });
                }
                else
                {
                    document.Forms.Fill(fieldValues);
                }
            }

            if (flatten)
                document.Forms.Flatten();
        }

        // Each form chooses its own name for the checked state
        private static string GetOnState(PdfFormField field)
        {
            return field.Widgets.SelectMany(w => w.NormalAppearanceStates).FirstOrDefault(s => s != "Off") ?? "Yes";
        }
    }
}
