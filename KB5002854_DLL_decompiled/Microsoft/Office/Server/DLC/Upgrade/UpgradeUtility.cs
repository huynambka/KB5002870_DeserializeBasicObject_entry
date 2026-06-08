using System.Collections;
using System.Xml;

namespace Microsoft.Office.Server.DLC.Upgrade;

internal static class UpgradeUtility
{
	internal static XmlNode FillInXmlNode(XmlDocument doc, string name, string ns, Queue attributes)
	{
		XmlNode xmlNode = doc.CreateNode(XmlNodeType.Element, name, ns);
		if (attributes == null)
		{
			return xmlNode;
		}
		foreach (DictionaryEntry attribute in attributes)
		{
			XmlAttribute xmlAttribute = doc.CreateAttribute((string)attribute.Key);
			xmlAttribute.Value = (string)attribute.Value;
			xmlNode.Attributes.Append(xmlAttribute);
		}
		return xmlNode;
	}
}
