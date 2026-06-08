using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Parsing.Operators;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class XmlToFieldMappingDescriptor
{
	private readonly IDictionary<string, ElementToAnnotationMapping> annotations;

	public DelegateXmlToFieldValue TypeDelegate { get; private set; }

	public int Position { get; private set; }

	public XmlToFieldMapping XmlToFieldMapping { get; private set; }

	public XmlToFieldMappingDescriptor(XmlToFieldMapping mapping, int position)
	{
		Position = position;
		XmlToFieldMapping = mapping;
		TypeDelegate = XmlToFieldValueConverterRegister.GetSetterForField(mapping.FieldType);
		annotations = new Dictionary<string, ElementToAnnotationMapping>();
		foreach (ElementToAnnotationMapping annotation in mapping.Annotations)
		{
			foreach (string element in annotation.Elements)
			{
				annotations[element] = annotation;
			}
		}
	}

	public bool ContainsAnyAnnotationMapping()
	{
		return annotations.Count > 0;
	}

	public bool ContainsAnnotationMapping(string elementName)
	{
		return annotations.ContainsKey(elementName);
	}

	public ElementToAnnotationMapping GetAnnotationMarkup(string elementName)
	{
		return annotations[elementName];
	}
}
