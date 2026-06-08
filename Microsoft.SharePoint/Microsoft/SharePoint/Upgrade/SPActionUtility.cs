using System;
using System.Collections;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200324F RID: 12879
	internal static class SPActionUtility
	{
		// Token: 0x17009DDB RID: 40411
		// (get) Token: 0x0601E90A RID: 125194 RVA: 0x00A8667E File Offset: 0x00A8487E
		private static SPLog Log
		{
			get
			{
				if (SPActionUtility.s_log == null)
				{
					SPActionUtility.s_log = SPLog.GetInstance(typeof(SPActionUtility));
				}
				return SPActionUtility.s_log;
			}
		}

		// Token: 0x0601E90B RID: 125195 RVA: 0x00A866A0 File Offset: 0x00A848A0
		internal static XmlNode FillInXmlNode(XmlDocument doc, string name, Queue attributes)
		{
			XmlNode xmlNode = doc.CreateNode(XmlNodeType.Element, name, null);
			if (attributes == null)
			{
				return xmlNode;
			}
			foreach (object obj in attributes)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				XmlAttribute xmlAttribute = doc.CreateAttribute((string)dictionaryEntry.Key);
				xmlAttribute.Value = (string)dictionaryEntry.Value;
				xmlNode.Attributes.Append(xmlAttribute);
			}
			return xmlNode;
		}

		// Token: 0x0401937A RID: 103290
		private static SPLog s_log;
	}
}
