using System;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.SoapServer
{
	// Token: 0x02001F07 RID: 7943
	internal sealed class XmlUtil
	{
		// Token: 0x06013AD8 RID: 80600 RVA: 0x007A0C0C File Offset: 0x0079EE0C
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

		// Token: 0x06013AD9 RID: 80601 RVA: 0x007A0C5C File Offset: 0x0079EE5C
		internal static XmlNode SelectThisNode(XmlDocument doc, string strNodeName, string strNameSpaceName, string strNameSpaceValue)
		{
			if (doc == null || strNodeName == null)
			{
				return null;
			}
			XmlNode xmlNode;
			if (strNameSpaceName != null && strNameSpaceValue != null)
			{
				XmlNamespaceManager xmlNamespaceManager = XmlUtil.AddNameSpace(doc, strNameSpaceName, strNameSpaceValue);
				xmlNode = doc.SelectSingleNode(strNodeName, xmlNamespaceManager);
			}
			else
			{
				xmlNode = doc.SelectSingleNode(strNodeName);
			}
			return xmlNode;
		}

		// Token: 0x06013ADA RID: 80602 RVA: 0x007A0C98 File Offset: 0x0079EE98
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
				if (xmlNamespaceManager != null)
				{
					xmlNamespaceManager.AddNamespace(strNameSpaceName, strNameSpaceValue);
				}
			}
			return xmlNamespaceManager;
		}

		// Token: 0x06013ADB RID: 80603 RVA: 0x007A0CCC File Offset: 0x0079EECC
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

		// Token: 0x06013ADC RID: 80604 RVA: 0x007A0D38 File Offset: 0x0079EF38
		internal static string GetElementInnerXml(string strXml, string strElementName)
		{
			string text = null;
			StringReader stringReader = new StringReader(strXml);
			XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == strElementName)
				{
					return xmlTextReader.ReadInnerXml();
				}
			}
			return text;
		}

		// Token: 0x06013ADD RID: 80605 RVA: 0x007A0D90 File Offset: 0x0079EF90
		internal static string GetElementInnerXml(string strXml)
		{
			string text = null;
			StringReader stringReader = new StringReader(strXml);
			XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			if (xmlTextReader.Read())
			{
				return xmlTextReader.ReadInnerXml();
			}
			return text;
		}

		// Token: 0x06013ADE RID: 80606 RVA: 0x007A0DD0 File Offset: 0x0079EFD0
		internal static string GetElementAttrXml(string strXml, string strElementName, string strAttributeName)
		{
			string text = null;
			StringReader stringReader = new StringReader(strXml);
			XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == strElementName)
				{
					return xmlTextReader.GetAttribute(strAttributeName);
				}
			}
			return text;
		}

		// Token: 0x06013ADF RID: 80607 RVA: 0x007A0E28 File Offset: 0x0079F028
		internal static string CreateElementVal(string strElemName, string strVal)
		{
			return string.Concat(new string[] { "<", strElemName, ">", strVal, "</", strElemName, ">" });
		}

		// Token: 0x06013AE0 RID: 80608 RVA: 0x007A0E70 File Offset: 0x0079F070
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

		// Token: 0x06013AE1 RID: 80609 RVA: 0x007A0ED4 File Offset: 0x0079F0D4
		internal static bool CopyXmlElement2WriterWithoutEndTag(XmlTextWriter w, string xml)
		{
			return XmlUtil.CopyXmlElementStartTag2Writer(w, xml, true);
		}

		// Token: 0x06013AE2 RID: 80610 RVA: 0x007A0EE0 File Offset: 0x0079F0E0
		public static bool CopyXmlElementStartTag2Writer(XmlTextWriter w, string xml, bool bIncStartTag)
		{
			bool flag = false;
			StringReader stringReader = new StringReader(xml);
			XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			if (xmlTextReader.Read() && xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.IsStartElement())
			{
				if (bIncStartTag)
				{
					w.WriteStartElement(xmlTextReader.Name);
				}
				flag = true;
				if (xmlTextReader.HasAttributes)
				{
					bool flag2 = false;
					while (xmlTextReader.MoveToNextAttribute())
					{
						if (flag2 || !string.IsNullOrEmpty(xmlTextReader.Value))
						{
							w.WriteAttributeString(xmlTextReader.Name, xmlTextReader.Value);
							flag2 = true;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06013AE3 RID: 80611 RVA: 0x007A0F6E File Offset: 0x0079F16E
		internal static void CopyXmlElementAttributes2Writer(XmlTextWriter w, XmlTextReader reader)
		{
			reader.WhitespaceHandling = WhitespaceHandling.Significant;
			reader.MoveToContent();
			w.WriteAttributes(reader, true);
		}

		// Token: 0x06013AE4 RID: 80612 RVA: 0x007A0F86 File Offset: 0x0079F186
		internal static bool AssertNotEmpty(string strIn)
		{
			return strIn != null && strIn.Length != 0;
		}

		// Token: 0x06013AE5 RID: 80613 RVA: 0x007A0F96 File Offset: 0x0079F196
		internal static bool ParseBool(string strIn)
		{
			return strIn != null && strIn.Length != 0 && Convert.ToBoolean(strIn);
		}
	}
}
