using System;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class XmlAccessor
{
	public XmlDocument LoadXml(string xml)
	{
		if (string.IsNullOrEmpty(xml))
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlDocument.Load(xmlTextReader);
		return xmlDocument;
	}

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

	public XmlNode SelectSingleNode(XmlNode element, string xpath, string namespaceUri)
	{
		if (element == null || string.IsNullOrEmpty(xpath))
		{
			return null;
		}
		string text = "ns";
		XmlNamespaceManager xmlNamespaceManager = CreateNamespaceManager(element, namespaceUri, text);
		string text2 = xpath;
		if (xmlNamespaceManager != null)
		{
			string[] array = text2.Split('/');
			text2 = string.Empty;
			string[] array2 = array;
			foreach (string text3 in array2)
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
		XmlNode xmlNode = null;
		if (xmlNamespaceManager != null)
		{
			return element.SelectSingleNode(text2, xmlNamespaceManager);
		}
		return element.SelectSingleNode(text2);
	}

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
			text = RetrieveNamespaceUri(element);
		}
		XmlNamespaceManager xmlNamespaceManager = null;
		if (!string.IsNullOrEmpty(text))
		{
			XmlDocument xmlDocument = RetrieveOwnerDocument(element);
			if (xmlDocument != null)
			{
				xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace(namespaceArias, text);
			}
		}
		return xmlNamespaceManager;
	}

	public string RetrieveNamespaceUri(XmlNode element)
	{
		if (element == null)
		{
			return null;
		}
		string result = string.Empty;
		XmlDocument xmlDocument = RetrieveOwnerDocument(element);
		if (xmlDocument != null)
		{
			XmlNode documentElement = xmlDocument.DocumentElement;
			if (documentElement != null)
			{
				result = documentElement.NamespaceURI;
			}
		}
		return result;
	}

	public XmlAttribute GetAttribute(XmlNode element, string name)
	{
		if (element == null || string.IsNullOrEmpty(name))
		{
			return null;
		}
		XmlAttribute result = null;
		if (element.Attributes != null && element.Attributes.Count > 0)
		{
			result = element.Attributes.GetNamedItem(name) as XmlAttribute;
		}
		return result;
	}

	public string GetAttributeValue(XmlNode element, string name)
	{
		if (element == null || string.IsNullOrEmpty(name))
		{
			return null;
		}
		string result = null;
		XmlAttribute attribute = GetAttribute(element, name);
		if (attribute != null)
		{
			result = attribute.Value;
		}
		return result;
	}
}
