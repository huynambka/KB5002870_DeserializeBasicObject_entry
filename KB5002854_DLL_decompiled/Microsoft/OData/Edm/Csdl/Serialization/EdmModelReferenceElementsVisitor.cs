using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.OData.Edm.Csdl.Serialization;

internal class EdmModelReferenceElementsVisitor
{
	private readonly EdmModelCsdlSchemaWriter schemaWriter;

	internal EdmModelReferenceElementsVisitor(IEdmModel model, XmlWriter xmlWriter, Version edmxVersion)
	{
		schemaWriter = new EdmModelCsdlSchemaWriter(model, model.GetNamespaceAliases(), xmlWriter, edmxVersion);
	}

	internal void VisitEdmReferences(IEdmModel model)
	{
		IEnumerable<IEdmReference> edmReferences = model.GetEdmReferences();
		if (model == null || edmReferences == null)
		{
			return;
		}
		foreach (IEdmReference item in edmReferences)
		{
			schemaWriter.WriteReferenceElementHeader(item);
			if (item.Includes != null)
			{
				foreach (IEdmInclude include in item.Includes)
				{
					schemaWriter.WriteIncludeElement(include);
				}
			}
			if (item.IncludeAnnotations != null)
			{
				foreach (IEdmIncludeAnnotations includeAnnotation in item.IncludeAnnotations)
				{
					schemaWriter.WriteIncludeAnnotationsElement(includeAnnotation);
				}
			}
			schemaWriter.WriteEndElement();
		}
	}
}
