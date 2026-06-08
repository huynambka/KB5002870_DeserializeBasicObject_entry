using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.Edm.Csdl.Parsing.Common;

internal class XmlElementInfo : IXmlElementAttributes
{
	private readonly Dictionary<string, XmlAttributeInfo> attributes;

	private List<XmlAnnotationInfo> annotations;

	IEnumerable<XmlAttributeInfo> IXmlElementAttributes.Unused
	{
		get
		{
			if (attributes == null)
			{
				yield break;
			}
			foreach (XmlAttributeInfo item in attributes.Values.Where((XmlAttributeInfo attr) => !attr.IsUsed))
			{
				yield return item;
			}
		}
	}

	internal string Name { get; private set; }

	internal CsdlLocation Location { get; private set; }

	internal IXmlElementAttributes Attributes => this;

	internal IList<XmlAnnotationInfo> Annotations => annotations ?? ((IList<XmlAnnotationInfo>)new XmlAnnotationInfo[0]);

	XmlAttributeInfo IXmlElementAttributes.this[string attributeName]
	{
		get
		{
			if (attributes != null && attributes.TryGetValue(attributeName, out var value))
			{
				value.IsUsed = true;
				return value;
			}
			return XmlAttributeInfo.Missing;
		}
	}

	internal XmlElementInfo(string elementName, CsdlLocation elementLocation, IList<XmlAttributeInfo> attributes, List<XmlAnnotationInfo> annotations)
	{
		Name = elementName;
		Location = elementLocation;
		if (attributes != null && attributes.Count > 0)
		{
			this.attributes = new Dictionary<string, XmlAttributeInfo>();
			foreach (XmlAttributeInfo attribute in attributes)
			{
				this.attributes.Add(attribute.Name, attribute);
			}
		}
		this.annotations = annotations;
	}

	internal void AddAnnotation(XmlAnnotationInfo annotation)
	{
		if (annotations == null)
		{
			annotations = new List<XmlAnnotationInfo>();
		}
		annotations.Add(annotation);
	}
}
