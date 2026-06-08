using System.Xml;

namespace Microsoft.SharePoint.Internal;

public static class SPFieldUtility
{
	public static void AddAttributeNode(XmlNode fieldRefNode, string attributeName, string attributeValue)
	{
		if (attributeValue != null && attributeName != null && fieldRefNode != null)
		{
			XmlAttribute xmlAttribute = fieldRefNode.OwnerDocument.CreateAttribute(attributeName);
			xmlAttribute.Value = attributeValue;
			fieldRefNode.Attributes.SetNamedItem(xmlAttribute);
		}
	}
}
