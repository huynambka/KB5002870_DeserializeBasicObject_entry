using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.WorkflowUtil
{
	// Token: 0x02002450 RID: 9296
	internal static class XmlUtil
	{
		// Token: 0x06016DFB RID: 93691 RVA: 0x008BC058 File Offset: 0x008BA258
		internal static Hashtable XmlToHashtable(string xml)
		{
			Hashtable hashtable = new Hashtable();
			StringReader stringReader = null;
			try
			{
				stringReader = new StringReader(xml);
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					stringReader = null;
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					if (xmlTextReader.IsEmptyElement)
					{
						return hashtable;
					}
					xmlTextReader.ReadStartElement();
					while (xmlTextReader.IsStartElement())
					{
						string text = XmlConvert.DecodeName(xmlTextReader.LocalName);
						string text2 = xmlTextReader.ReadInnerXml();
						hashtable[text] = text2;
					}
					if (xmlTextReader.NodeType == XmlNodeType.None)
					{
						return hashtable;
					}
					xmlTextReader.ReadEndElement();
				}
			}
			finally
			{
				if (stringReader != null)
				{
					stringReader.Close();
					stringReader = null;
				}
			}
			return hashtable;
		}

		// Token: 0x06016DFC RID: 93692 RVA: 0x008BC10C File Offset: 0x008BA30C
		internal static Hashtable XmlToHashtable2(string strXml)
		{
			Hashtable hashtable = new Hashtable();
			XmlDocument xmlDocument = new XmlDocument();
			StringReader stringReader = null;
			try
			{
				stringReader = new StringReader(strXml);
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					stringReader = null;
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
			}
			finally
			{
				if (stringReader != null)
				{
					stringReader.Close();
					stringReader = null;
				}
			}
			XmlNode firstChild = xmlDocument.FirstChild;
			foreach (object obj in firstChild.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = XmlConvert.DecodeName(xmlNode.LocalName);
				if (xmlNode.HasChildNodes)
				{
					if (xmlNode.ChildNodes.Count == 1 && !xmlNode.FirstChild.HasChildNodes)
					{
						hashtable[text] = xmlNode.InnerText;
					}
					else
					{
						hashtable[text] = xmlNode.InnerXml;
					}
				}
				else
				{
					hashtable[text] = xmlNode.InnerText;
				}
			}
			return hashtable;
		}

		// Token: 0x06016DFD RID: 93693 RVA: 0x008BC234 File Offset: 0x008BA434
		internal static Hashtable XsnXmlToHashtable(SPContext context, string strXml)
		{
			return XmlUtil.XsnXmlToHashtable(strXml, true, context);
		}

		// Token: 0x06016DFE RID: 93694 RVA: 0x008BC23E File Offset: 0x008BA43E
		internal static Hashtable XsnXmlToHashtable(string strXml)
		{
			return XmlUtil.XsnXmlToHashtable(strXml, true, null);
		}

		// Token: 0x06016DFF RID: 93695 RVA: 0x008BC248 File Offset: 0x008BA448
		internal static Hashtable InitXmlToHashtable(string strXml)
		{
			return XmlUtil.XsnXmlToHashtable(strXml, false, null);
		}

		// Token: 0x06016E00 RID: 93696 RVA: 0x008BC254 File Offset: 0x008BA454
		internal static Hashtable XsnXmlToHashtable(string strXml, bool bIsTaskXml, SPContext context)
		{
			Hashtable hashtable = new Hashtable();
			XmlDocument xmlDocument = new XmlDocument();
			StringReader stringReader = null;
			try
			{
				stringReader = new StringReader(strXml);
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					stringReader = null;
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
			}
			catch (XmlException)
			{
				return hashtable;
			}
			finally
			{
				if (stringReader != null)
				{
					stringReader.Close();
					stringReader = null;
				}
			}
			XmlNode firstChild = xmlDocument.FirstChild;
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			string text;
			if (bIsTaskXml)
			{
				xmlNamespaceManager.AddNamespace("dfs", "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution");
				xmlNamespaceManager.AddNamespace("my", "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields");
				text = "/dfs:myFields/dfs:dataFields/my:SharePointListItem_RW";
			}
			else
			{
				if (firstChild.LocalName != "myFields")
				{
					hashtable = XmlUtil.XmlToHashtableDoDecode(strXml);
					return hashtable;
				}
				xmlNamespaceManager.AddNamespace("dfs", "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution");
				xmlNamespaceManager.AddNamespace("d", "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields");
				text = "/dfs:myFields/dfs:dataFields/d:SharePointListItem_RW";
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode(text, xmlNamespaceManager);
			if (xmlNode == null)
			{
				return hashtable;
			}
			foreach (object obj in xmlNode.ChildNodes)
			{
				XmlNode xmlNode2 = (XmlNode)obj;
				string text2 = xmlNode2.LocalName;
				if (bIsTaskXml)
				{
					if (!text2.StartsWith("FieldName_", StringComparison.Ordinal))
					{
						continue;
					}
					if (text2 == "FieldName_TaskStatus")
					{
						text2 = "TaskStatus";
					}
					DateTime dateTime;
					if (context != null && DateTime.TryParse(xmlNode2.InnerText, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dateTime) && dateTime.Kind == DateTimeKind.Unspecified)
					{
						dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Local);
						DateTime dateTime2 = context.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
						xmlNode2.InnerText = DateTime.SpecifyKind(dateTime2, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture);
					}
				}
				if (!xmlNode2.HasChildNodes || (xmlNode2.HasChildNodes && xmlNode2.ChildNodes.Count == 1 && !xmlNode2.FirstChild.HasChildNodes))
				{
					XmlNode xmlNode3 = xmlNode2.SelectSingleNode("@Description");
					if (xmlNode3 != null && !string.IsNullOrEmpty(xmlNode3.Value))
					{
						hashtable[text2] = xmlNode2.InnerText + ", " + xmlNode3.Value;
					}
					else
					{
						hashtable[text2] = xmlNode2.InnerText;
					}
				}
				else
				{
					hashtable[text2] = xmlNode2.InnerXml;
				}
			}
			return hashtable;
		}

		// Token: 0x06016E01 RID: 93697 RVA: 0x008BC528 File Offset: 0x008BA728
		internal static Hashtable XmlToHashtableDoDecode(string xml)
		{
			Hashtable hashtable = new Hashtable();
			StringReader stringReader = null;
			try
			{
				stringReader = new StringReader(xml);
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					stringReader = null;
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					if (xmlTextReader.IsEmptyElement)
					{
						return hashtable;
					}
					xmlTextReader.ReadStartElement();
					while (xmlTextReader.IsStartElement())
					{
						string text = XmlConvert.DecodeName(xmlTextReader.LocalName);
						string text2 = xmlTextReader.ReadString();
						hashtable[text] = text2;
						bool flag;
						for (flag = xmlTextReader.Read(); flag && !xmlTextReader.IsStartElement(); flag = xmlTextReader.Read())
						{
						}
						if (!flag)
						{
							break;
						}
					}
					if (xmlTextReader.NodeType == XmlNodeType.None)
					{
						return hashtable;
					}
					xmlTextReader.ReadEndElement();
				}
			}
			finally
			{
				if (stringReader != null)
				{
					stringReader.Close();
					stringReader = null;
				}
			}
			return hashtable;
		}

		// Token: 0x06016E02 RID: 93698 RVA: 0x008BC600 File Offset: 0x008BA800
		internal static string HashtableToXml(Hashtable ht)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter stringWriter = null;
			try
			{
				stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
				using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
				{
					stringWriter = null;
					xmlTextWriter.WriteStartElement("Data");
					if (ht != null)
					{
						foreach (object obj in ht)
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
							xmlTextWriter.WriteStartElement(XmlConvert.EncodeLocalName(dictionaryEntry.Key.ToString()));
							if (dictionaryEntry.Value != null)
							{
								xmlTextWriter.WriteRaw(dictionaryEntry.Value.ToString());
							}
							xmlTextWriter.WriteEndElement();
						}
					}
					xmlTextWriter.WriteEndElement();
				}
			}
			finally
			{
				if (stringWriter != null)
				{
					stringWriter.Close();
					stringWriter = null;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06016E03 RID: 93699 RVA: 0x008BC6F8 File Offset: 0x008BA8F8
		internal static string HashtableToXmlDoEncode(Hashtable ht)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter stringWriter = null;
			try
			{
				stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
				using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
				{
					stringWriter = null;
					xmlTextWriter.WriteStartElement("Data");
					if (ht != null)
					{
						foreach (object obj in ht)
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
							xmlTextWriter.WriteStartElement(XmlConvert.EncodeLocalName(dictionaryEntry.Key.ToString()));
							if (dictionaryEntry.Value != null)
							{
								xmlTextWriter.WriteString(dictionaryEntry.Value.ToString());
							}
							xmlTextWriter.WriteEndElement();
						}
					}
					xmlTextWriter.WriteEndElement();
				}
			}
			finally
			{
				if (stringWriter != null)
				{
					stringWriter.Close();
					stringWriter = null;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06016E04 RID: 93700 RVA: 0x008BC7F0 File Offset: 0x008BA9F0
		internal static string XmlValueEncode(string valueToEncode)
		{
			if (string.IsNullOrEmpty(valueToEncode))
			{
				return valueToEncode;
			}
			int length = valueToEncode.Length;
			StringBuilder stringBuilder = new StringBuilder(length);
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < length; i++)
			{
				char c = valueToEncode[i];
				if (c < '?')
				{
					if (num2 > 0)
					{
						stringBuilder.Append(valueToEncode, num, num2);
						num2 = 0;
					}
					num = i + 1;
					char c2 = c;
					if (c2 != '"')
					{
						switch (c2)
						{
						case '&':
							stringBuilder.Append("&amp;");
							break;
						case '\'':
							stringBuilder.Append("&#39;");
							break;
						default:
							switch (c2)
							{
							case '<':
								stringBuilder.Append("&lt;");
								goto IL_010C;
							case '>':
								stringBuilder.Append("&gt;");
								goto IL_010C;
							}
							if (c < ' ')
							{
								stringBuilder.Append("&#");
								StringBuilder stringBuilder2 = stringBuilder;
								int num3 = (int)c;
								stringBuilder2.Append(num3.ToString(CultureInfo.InvariantCulture));
								stringBuilder.Append(";");
							}
							else
							{
								stringBuilder.Append(c);
							}
							break;
						}
					}
					else
					{
						stringBuilder.Append("&quot;");
					}
				}
				else
				{
					num2++;
				}
				IL_010C:;
			}
			if (num2 > 0)
			{
				stringBuilder.Append(valueToEncode, num, num2);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06016E05 RID: 93701 RVA: 0x008BC92C File Offset: 0x008BAB2C
		internal static string XmlValueDecode(string valueToDecode)
		{
			if (string.IsNullOrEmpty(valueToDecode) && valueToDecode.IndexOf('&') < 0)
			{
				return valueToDecode;
			}
			int length = valueToDecode.Length;
			StringBuilder stringBuilder = new StringBuilder(length);
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < length; i++)
			{
				if (valueToDecode[i] == '&')
				{
					if (num2 > 0)
					{
						stringBuilder.Append(valueToDecode, num, num2);
						num2 = 0;
					}
					num = i + 1;
					while (i < length && valueToDecode[i] != ';')
					{
						i++;
					}
					if (i == length || num == length)
					{
						throw new FormatException();
					}
					int num3 = i - num;
					if (num3 > 1 && valueToDecode[num] == '#')
					{
						if (valueToDecode[num + 1] == 'x')
						{
							stringBuilder.Append((char)int.Parse(valueToDecode.Substring(num + 2, num3 - 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture));
						}
						else
						{
							stringBuilder.Append((char)int.Parse(valueToDecode.Substring(num + 1, num3 - 1), NumberStyles.None, CultureInfo.InvariantCulture));
						}
					}
					else if (num3 == 2 && string.CompareOrdinal(valueToDecode, num, "lt", 0, 2) == 0)
					{
						stringBuilder.Append('<');
					}
					else if (num3 == 2 && string.CompareOrdinal(valueToDecode, num, "gt", 0, 2) == 0)
					{
						stringBuilder.Append('>');
					}
					else if (num3 == 3 && string.CompareOrdinal(valueToDecode, num, "amp", 0, 3) == 0)
					{
						stringBuilder.Append('&');
					}
					else
					{
						if (num3 != 4 || string.CompareOrdinal(valueToDecode, num, "quot", 0, 4) != 0)
						{
							throw new FormatException();
						}
						stringBuilder.Append('"');
					}
					num = i + 1;
				}
				else
				{
					num2++;
				}
			}
			if (num2 > 0)
			{
				stringBuilder.Append(valueToDecode, num, num2);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400E9C9 RID: 59849
		internal const string WSSDataFieldsNamespace = "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields";

		// Token: 0x0400E9CA RID: 59850
		internal const string InfoPathFormNamespace = "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution";

		// Token: 0x0400E9CB RID: 59851
		internal const string XMLSchemaNamespace = "http://www.w3.org/2001/XMLSchema-instance";
	}
}
