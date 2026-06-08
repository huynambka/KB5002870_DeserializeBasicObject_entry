using System.Collections;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

internal static class SPActionUtility
{
	private static SPLog s_log;

	private static SPLog Log
	{
		get
		{
			if (s_log == null)
			{
				s_log = SPLog.GetInstance(typeof(SPActionUtility));
			}
			return s_log;
		}
	}

	internal static XmlNode FillInXmlNode(XmlDocument doc, string name, Queue attributes)
	{
		XmlNode xmlNode = doc.CreateNode(XmlNodeType.Element, name, null);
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
