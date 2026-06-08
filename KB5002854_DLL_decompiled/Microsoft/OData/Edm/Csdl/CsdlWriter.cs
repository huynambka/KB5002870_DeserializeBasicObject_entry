using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Microsoft.OData.Edm.Csdl.Serialization;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl;

public class CsdlWriter
{
	private readonly IEdmModel model;

	private readonly IEnumerable<EdmSchema> schemas;

	private readonly XmlWriter writer;

	private readonly Version edmxVersion;

	private readonly string edmxNamespace;

	private readonly CsdlTarget target;

	private CsdlWriter(IEdmModel model, IEnumerable<EdmSchema> schemas, XmlWriter writer, Version edmxVersion, CsdlTarget target)
	{
		this.model = model;
		this.schemas = schemas;
		this.writer = writer;
		this.edmxVersion = edmxVersion;
		this.target = target;
		edmxNamespace = CsdlConstants.SupportedEdmxVersions[edmxVersion];
	}

	public static bool TryWriteCsdl(IEdmModel model, XmlWriter writer, CsdlTarget target, out IEnumerable<EdmError> errors)
	{
		EdmUtil.CheckArgumentNull(model, "model");
		EdmUtil.CheckArgumentNull(writer, "writer");
		errors = model.GetSerializationErrors();
		if (errors.FirstOrDefault() != null)
		{
			return false;
		}
		Version value = model.GetEdmxVersion();
		if (value != null)
		{
			if (!CsdlConstants.SupportedEdmxVersions.ContainsKey(value))
			{
				errors = new EdmError[1]
				{
					new EdmError(new CsdlLocation(0, 0), EdmErrorCode.UnknownEdmxVersion, Strings.Serializer_UnknownEdmxVersion)
				};
				return false;
			}
		}
		else if (!CsdlConstants.EdmToEdmxVersions.TryGetValue(model.GetEdmVersion() ?? EdmConstants.EdmVersionLatest, out value))
		{
			errors = new EdmError[1]
			{
				new EdmError(new CsdlLocation(0, 0), EdmErrorCode.UnknownEdmVersion, Strings.Serializer_UnknownEdmVersion)
			};
			return false;
		}
		IEnumerable<EdmSchema> enumerable = new EdmModelSchemaSeparationSerializationVisitor(model).GetSchemas();
		CsdlWriter csdlWriter = new CsdlWriter(model, enumerable, writer, value, target);
		csdlWriter.WriteCsdl();
		errors = Enumerable.Empty<EdmError>();
		return true;
	}

	private void WriteCsdl()
	{
		switch (target)
		{
		case CsdlTarget.EntityFramework:
			WriteEFCsdl();
			break;
		case CsdlTarget.OData:
			WriteODataCsdl();
			break;
		default:
			throw new InvalidOperationException(Strings.UnknownEnumVal_CsdlTarget(target.ToString()));
		}
	}

	private void WriteODataCsdl()
	{
		WriteEdmxElement();
		WriteReferenceElements();
		WriteDataServicesElement();
		WriteSchemas();
		EndElement();
		EndElement();
	}

	private void WriteEFCsdl()
	{
		WriteEdmxElement();
		WriteRuntimeElement();
		WriteConceptualModelsElement();
		WriteSchemas();
		EndElement();
		EndElement();
		EndElement();
	}

	private void WriteEdmxElement()
	{
		writer.WriteStartElement("edmx", "Edmx", edmxNamespace);
		writer.WriteAttributeString("Version", edmxVersion.ToString());
	}

	private void WriteRuntimeElement()
	{
		writer.WriteStartElement("edmx", "Runtime", edmxNamespace);
	}

	private void WriteConceptualModelsElement()
	{
		writer.WriteStartElement("edmx", "ConceptualModels", edmxNamespace);
	}

	private void WriteReferenceElements()
	{
		EdmModelReferenceElementsVisitor edmModelReferenceElementsVisitor = new EdmModelReferenceElementsVisitor(model, writer, edmxVersion);
		edmModelReferenceElementsVisitor.VisitEdmReferences(model);
	}

	private void WriteDataServicesElement()
	{
		writer.WriteStartElement("edmx", "DataServices", edmxNamespace);
	}

	private void WriteSchemas()
	{
		Version edmVersion = model.GetEdmVersion() ?? EdmConstants.EdmVersionLatest;
		foreach (EdmSchema schema in schemas)
		{
			EdmModelCsdlSerializationVisitor edmModelCsdlSerializationVisitor = new EdmModelCsdlSerializationVisitor(model, writer, edmVersion);
			edmModelCsdlSerializationVisitor.VisitEdmSchema(schema, model.GetNamespacePrefixMappings());
		}
	}

	private void EndElement()
	{
		writer.WriteEndElement();
	}
}
