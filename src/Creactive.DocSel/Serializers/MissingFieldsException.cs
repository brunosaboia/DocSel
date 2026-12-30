using System;
using System.Collections.Generic;

namespace Creactive.DocSel.Serializers
{
    /// <summary>
    /// Thrown in strict mode when there are values for fields that the form does not have
    /// </summary>
    public class MissingFieldsException : Exception
    {
        /// <summary>
        /// The names of all the fields that are missing from the form
        /// </summary>
        public IReadOnlyList<string> FieldNames { get; }

        public MissingFieldsException(IReadOnlyList<string> fieldNames)
            : base("The form does not have these fields: " + string.Join(", ", fieldNames))
        {
            FieldNames = fieldNames;
        }
    }
}
