using System;
using System.Xml;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x02003552 RID: 13650
	public static class SPFieldUtility
	{
		// Token: 0x0601FC42 RID: 130114 RVA: 0x00B00E24 File Offset: 0x00AFF024
		public static void AddAttributeNode(XmlNode fieldRefNode, string attributeName, string attributeValue)
		{
			if (attributeValue == null || attributeName == null || fieldRefNode == null)
			{
				return;
			}
			XmlAttribute xmlAttribute = fieldRefNode.OwnerDocument.CreateAttribute(attributeName);
			xmlAttribute.Value = attributeValue;
			fieldRefNode.Attributes.SetNamedItem(xmlAttribute);
		}
	}
}
