# DocSel #
DocSel is a library which aims to make it easy to create document files (PDF, DOCX) from an object.

## Details ##
Chances are that a developer will have to handle with document filling during his coding adventures. This library helps this task, providing an easy way to create document files from a class.

Currently, for PDF, the [PDFsharp](https://github.com/empira/PDFsharp "PDFSharp") library is the only one supported, but we plan to add [iTextSharp](https://github.com/itext/itextsharp "iTextSharp") in a near future.

There is no support for DOCX, but we will add it soon.


## Features ##
Currently, DocSerializer can serialize the following object types:

- String (text fields);
- Enum (multiple choice);
- Bool (yes/no or similar);
- Byte[] (for images) (**experimental**);
- KeyValuePair (for when an answer can go in different fields);
- IList<T> (for a list with sequential integer values for field names);

## Optional values ##
The type of a property says whether its value is optional:

- `int`, `bool`, enums and similar types are always written, including `0` and `false`;
- `int?`, `bool?` and other nullable types are left out when they are `null`, and so are strings;
- a `DateTime` that was not set and an empty `KeyValuePair` are left out.

Use nullable types for questions that may stay unanswered: a `bool` that nobody set answers "no".

## Strict mode ##
By default, values for fields that the form does not have are ignored. Pass `strict: true` to get a
`MissingFieldsException` listing them instead, for example to notice that a form was revised:

```csharp
PdfSharpSerializer.WriteDocumentFromClass<MyForm>(form, "template.pdf", "filled.pdf", strict: true);
```

Only fields that have a value are checked, so test with an object that has every property set.
