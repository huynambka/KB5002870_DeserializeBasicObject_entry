using System;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.SoapServer;

internal sealed class XmlUtil
{
	internal static XmlNodeList SelectNodeList(string strXmlData, string strNodePath)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strXmlData)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		return xmlDocument.SelectNodes(strNodePath);
	}

	internal static XmlNode SelectThisNode(XmlDocument doc, string strNodeName, string strNameSpaceName, string strNameSpaceValue)
	{
		if (doc == null || strNodeName == null)
		{
			return null;
		}
		XmlNode xmlNode = null;
		if (strNameSpaceName != null && strNameSpaceValue != null)
		{
			XmlNamespaceManager nsmgr = AddNameSpace(doc, strNameSpaceName, strNameSpaceValue);
			return doc.SelectSingleNode(strNodeName, nsmgr);
		}
		return doc.SelectSingleNode(strNodeName);
	}

	internal static XmlNamespaceManager AddNameSpace(XmlDocument doc, string strNameSpaceName, string strNameSpaceValue)
	{
		if (strNameSpaceName == null || strNameSpaceValue == null)
		{
			return null;
		}
		XmlNamespaceManager xmlNamespaceManager = null;
		if (doc != null)
		{
			xmlNamespaceManager = new XmlNamespaceManager(doc.NameTable);
			xmlNamespaceManager?.AddNamespace(strNameSpaceName, strNameSpaceValue);
		}
		return xmlNamespaceManager;
	}

	internal static XmlElement CreateNewElement(XmlDocument doc, string strPrefix, string strElementName, string strElementText, string[] strElementAttributes, string[] strElementAttributesValues)
	{
		if (doc == null || strElementName == null)
		{
			return null;
		}
		XmlElement xmlElement;
		if ((xmlElement = doc.CreateElement(strElementName)) == null)
		{
			return null;
		}
		if (strElementText != null)
		{
			xmlElement.InnerText = strElementText;
		}
		if (strElementAttributes != null && strElementAttributesValues != null)
		{
			int num = Math.Min(strElementAttributes.Length, strElementAttributesValues.Length);
			for (int i = 0; i < num; i++)
			{
				XmlAttribute xmlAttribute = doc.CreateAttribute(strElementAttributes[i]);
				xmlAttribute.Value = strElementAttributesValues[i];
				xmlElement.SetAttributeNode(xmlAttribute);
			}
		}
		return xmlElement;
	}

	internal static string GetElementInnerXml(string strXml, string strElementName)
	{
		string result = null;
		StringReader input = new StringReader(strXml);
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == strElementName)
			{
				return xmlTextReader.ReadInnerXml();
			}
		}
		return result;
	}

	internal static string GetElementInnerXml(string strXml)
	{
		string result = null;
		StringReader input = new StringReader(strXml);
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		if (xmlTextReader.Read())
		{
			return xmlTextReader.ReadInnerXml();
		}
		return result;
	}

	internal static string GetElementAttrXml(string strXml, string strElementName, string strAttributeName)
	{
		string result = null;
		StringReader input = new StringReader(strXml);
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == strElementName)
			{
				return xmlTextReader.GetAttribute(strAttributeName);
			}
		}
		return result;
	}

	internal static string CreateElementVal(string strElemName, string strVal)
	{
		return "<" + strElemName + ">" + strVal + "</" + strElemName + ">";
	}

	internal static XmlElement String2XmlElement(string val)
	{
		if (val == null || val == "")
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(val)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		return xmlDocument.DocumentElement;
	}

	internal static bool CopyXmlElement2WriterWithoutEndTag(XmlTextWriter w, string xml)
	{
		return CopyXmlElementStartTag2Writer(w, xml, bIncStartTag: true);
	}

	public static bool CopyXmlElementStartTag2Writer(XmlTextWriter w, string xml, bool bIncStartTag)
	{
		bool result = false;
		StringReader input = new StringReader(xml);
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		if (xmlTextReader.Read() && xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.IsStartElement())
		{
			if (bIncStartTag)
			{
				w.WriteStartElement(xmlTextReader.Name);
			}
			result = true;
			if (xmlTextReader.HasAttributes)
			{
				bool flag = false;
				while (xmlTextReader.MoveToNextAttribute())
				{
					if (flag || !string.IsNullOrEmpty(xmlTextReader.Value))
					{
						w.WriteAttributeString(xmlTextReader.Name, xmlTextReader.Value);
						flag = true;
					}
				}
			}
		}
		return result;
	}

	internal static void CopyXmlElementAttributes2Writer(XmlTextWriter w, XmlTextReader reader)
	{
		reader.WhitespaceHandling = WhitespaceHandling.Significant;
		reader.MoveToContent();
		w.WriteAttributes(reader, defattr: true);
	}

	internal static bool AssertNotEmpty(string strIn)
	{
		if (strIn == null || strIn.Length == 0)
		{
			return false;
		}
		return true;
	}

	internal static bool ParseBool(string strIn)
	{
		if (strIn == null || strIn.Length == 0)
		{
			return false;
		}
		return Convert.ToBoolean(strIn);
	}
}
