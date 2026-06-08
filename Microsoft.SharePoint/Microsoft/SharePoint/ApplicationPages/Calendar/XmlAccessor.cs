using System;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D9C RID: 3484
	internal class XmlAccessor
	{
		// Token: 0x06009615 RID: 38421 RVA: 0x004057F8 File Offset: 0x004039F8
		public XmlDocument LoadXml(string xml)
		{
			if (string.IsNullOrEmpty(xml))
			{
				return null;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			return xmlDocument;
		}

		// Token: 0x06009616 RID: 38422 RVA: 0x0040584C File Offset: 0x00403A4C
		public XmlDocument RetrieveOwnerDocument(XmlNode element)
		{
			if (element == null)
			{
				return null;
			}
			XmlDocument xmlDocument = element.OwnerDocument;
			if (xmlDocument == null)
			{
				xmlDocument = element as XmlDocument;
			}
			return xmlDocument;
		}

		// Token: 0x06009617 RID: 38423 RVA: 0x00405870 File Offset: 0x00403A70
		public XmlNode SelectSingleNode(XmlNode element, string xpath, string namespaceUri)
		{
			if (element == null || string.IsNullOrEmpty(xpath))
			{
				return null;
			}
			string text = "ns";
			XmlNamespaceManager xmlNamespaceManager = this.CreateNamespaceManager(element, namespaceUri, text);
			string text2 = xpath;
			if (xmlNamespaceManager != null)
			{
				string[] array = text2.Split(new char[] { '/' });
				text2 = string.Empty;
				foreach (string text3 in array)
				{
					if (string.IsNullOrEmpty(text3) || (text2.Length > 0 && !text2.EndsWith("/", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(text3)))
					{
						text2 += "/";
					}
					if (!string.IsNullOrEmpty(text3))
					{
						text2 = text2 + text + ":" + text3;
					}
				}
			}
			XmlNode xmlNode;
			if (xmlNamespaceManager != null)
			{
				xmlNode = element.SelectSingleNode(text2, xmlNamespaceManager);
			}
			else
			{
				xmlNode = element.SelectSingleNode(text2);
			}
			return xmlNode;
		}

		// Token: 0x06009618 RID: 38424 RVA: 0x00405948 File Offset: 0x00403B48
		public XmlNamespaceManager CreateNamespaceManager(XmlNode element, string namespaceUri, string namespaceArias)
		{
			if (element == null || string.IsNullOrEmpty(namespaceArias))
			{
				return null;
			}
			string text = namespaceUri;
			if (string.IsNullOrEmpty(text))
			{
				text = element.NamespaceURI;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = this.RetrieveNamespaceUri(element);
			}
			XmlNamespaceManager xmlNamespaceManager = null;
			if (!string.IsNullOrEmpty(text))
			{
				XmlDocument xmlDocument = this.RetrieveOwnerDocument(element);
				if (xmlDocument != null)
				{
					xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
					xmlNamespaceManager.AddNamespace(namespaceArias, text);
				}
			}
			return xmlNamespaceManager;
		}

		// Token: 0x06009619 RID: 38425 RVA: 0x004059B0 File Offset: 0x00403BB0
		public string RetrieveNamespaceUri(XmlNode element)
		{
			if (element == null)
			{
				return null;
			}
			string text = string.Empty;
			XmlDocument xmlDocument = this.RetrieveOwnerDocument(element);
			if (xmlDocument != null)
			{
				XmlNode documentElement = xmlDocument.DocumentElement;
				if (documentElement != null)
				{
					text = documentElement.NamespaceURI;
				}
			}
			return text;
		}

		// Token: 0x0600961A RID: 38426 RVA: 0x004059E8 File Offset: 0x00403BE8
		public XmlAttribute GetAttribute(XmlNode element, string name)
		{
			if (element == null || string.IsNullOrEmpty(name))
			{
				return null;
			}
			XmlAttribute xmlAttribute = null;
			if (element.Attributes != null && element.Attributes.Count > 0)
			{
				xmlAttribute = element.Attributes.GetNamedItem(name) as XmlAttribute;
			}
			return xmlAttribute;
		}

		// Token: 0x0600961B RID: 38427 RVA: 0x00405A30 File Offset: 0x00403C30
		public string GetAttributeValue(XmlNode element, string name)
		{
			if (element == null || string.IsNullOrEmpty(name))
			{
				return null;
			}
			string text = null;
			XmlAttribute attribute = this.GetAttribute(element, name);
			if (attribute != null)
			{
				text = attribute.Value;
			}
			return text;
		}
	}
}
