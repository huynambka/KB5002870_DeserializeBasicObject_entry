using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Microsoft.OData.Edm.Csdl.Serialization;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl;

public static class SchemaWriter
{
	public static bool TryWriteSchema(this IEdmModel model, XmlWriter writer, out IEnumerable<EdmError> errors)
	{
		return TryWriteSchema(model, (string x) => writer, singleFileExpected: true, out errors);
	}

	public static bool TryWriteSchema(this IEdmModel model, Func<string, XmlWriter> writerProvider, out IEnumerable<EdmError> errors)
	{
		return TryWriteSchema(model, writerProvider, singleFileExpected: false, out errors);
	}

	internal static bool TryWriteSchema(IEdmModel model, Func<string, XmlWriter> writerProvider, bool singleFileExpected, out IEnumerable<EdmError> errors)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(writerProvider, "writerProvider");
		errors = model.GetSerializationErrors();
		if (errors.FirstOrDefault() != null)
		{
			return false;
		}
		IEnumerable<EdmSchema> schemas = new EdmModelSchemaSeparationSerializationVisitor(model).GetSchemas();
		if (schemas.Count() > 1 && singleFileExpected)
		{
			errors = new EdmError[1]
			{
				new EdmError(new CsdlLocation(0, 0), EdmErrorCode.SingleFileExpected, Strings.Serializer_SingleFileExpected)
			};
			return false;
		}
		if (schemas.Count() == 0)
		{
			errors = new EdmError[1]
			{
				new EdmError(new CsdlLocation(0, 0), EdmErrorCode.NoSchemasProduced, Strings.Serializer_NoSchemasProduced)
			};
			return false;
		}
		WriteSchemas(model, schemas, writerProvider);
		errors = Enumerable.Empty<EdmError>();
		return true;
	}

	internal static void WriteSchemas(IEdmModel model, IEnumerable<EdmSchema> schemas, Func<string, XmlWriter> writerProvider)
	{
		Version edmVersion = model.GetEdmVersion() ?? EdmConstants.EdmVersionLatest;
		foreach (EdmSchema schema in schemas)
		{
			XmlWriter xmlWriter = writerProvider(schema.Namespace);
			if (xmlWriter != null)
			{
				EdmModelCsdlSerializationVisitor edmModelCsdlSerializationVisitor = new EdmModelCsdlSerializationVisitor(model, xmlWriter, edmVersion);
				edmModelCsdlSerializationVisitor.VisitEdmSchema(schema, model.GetNamespacePrefixMappings());
			}
		}
	}
}
