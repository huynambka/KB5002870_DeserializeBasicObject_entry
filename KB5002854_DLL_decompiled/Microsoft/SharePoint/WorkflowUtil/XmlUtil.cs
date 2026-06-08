using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.WorkflowUtil;

internal static class XmlUtil
{
	internal const string WSSDataFieldsNamespace = "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields";

	internal const string InfoPathFormNamespace = "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution";

	internal const string XMLSchemaNamespace = "http://www.w3.org/2001/XMLSchema-instance";

	internal static Hashtable XmlToHashtable(string xml)
	{
		Hashtable hashtable = new Hashtable();
		StringReader stringReader = null;
		try
		{
			stringReader = new StringReader(xml);
			using XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			stringReader = null;
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			if (xmlTextReader.IsEmptyElement)
			{
				return hashtable;
			}
			xmlTextReader.ReadStartElement();
			while (xmlTextReader.IsStartElement())
			{
				string key = XmlConvert.DecodeName(xmlTextReader.LocalName);
				string value = xmlTextReader.ReadInnerXml();
				hashtable[key] = value;
			}
			if (xmlTextReader.NodeType == XmlNodeType.None)
			{
				return hashtable;
			}
			xmlTextReader.ReadEndElement();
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
	}

	internal static Hashtable XmlToHashtable2(string strXml)
	{
		Hashtable hashtable = new Hashtable();
		XmlDocument xmlDocument = new XmlDocument();
		StringReader stringReader = null;
		try
		{
			stringReader = new StringReader(strXml);
			using XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			stringReader = null;
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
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
		foreach (XmlNode childNode in firstChild.ChildNodes)
		{
			string key = XmlConvert.DecodeName(childNode.LocalName);
			if (childNode.HasChildNodes)
			{
				if (childNode.ChildNodes.Count == 1 && !childNode.FirstChild.HasChildNodes)
				{
					hashtable[key] = childNode.InnerText;
				}
				else
				{
					hashtable[key] = childNode.InnerXml;
				}
			}
			else
			{
				hashtable[key] = childNode.InnerText;
			}
		}
		return hashtable;
	}

	internal static Hashtable XsnXmlToHashtable(SPContext context, string strXml)
	{
		return XsnXmlToHashtable(strXml, bIsTaskXml: true, context);
	}

	internal static Hashtable XsnXmlToHashtable(string strXml)
	{
		return XsnXmlToHashtable(strXml, bIsTaskXml: true, null);
	}

	internal static Hashtable InitXmlToHashtable(string strXml)
	{
		return XsnXmlToHashtable(strXml, bIsTaskXml: false, null);
	}

	internal static Hashtable XsnXmlToHashtable(string strXml, bool bIsTaskXml, SPContext context)
	{
		Hashtable hashtable = new Hashtable();
		XmlDocument xmlDocument = new XmlDocument();
		StringReader stringReader = null;
		try
		{
			stringReader = new StringReader(strXml);
			using XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			stringReader = null;
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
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
		string xpath;
		if (bIsTaskXml)
		{
			xmlNamespaceManager.AddNamespace("dfs", "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution");
			xmlNamespaceManager.AddNamespace("my", "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields");
			xpath = "/dfs:myFields/dfs:dataFields/my:SharePointListItem_RW";
		}
		else
		{
			if (firstChild.LocalName != "myFields")
			{
				return XmlToHashtableDoDecode(strXml);
			}
			xmlNamespaceManager.AddNamespace("dfs", "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution");
			xmlNamespaceManager.AddNamespace("d", "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields");
			xpath = "/dfs:myFields/dfs:dataFields/d:SharePointListItem_RW";
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode(xpath, xmlNamespaceManager);
		if (xmlNode == null)
		{
			return hashtable;
		}
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			string text = childNode.LocalName;
			if (bIsTaskXml)
			{
				if (!text.StartsWith("FieldName_", StringComparison.Ordinal))
				{
					continue;
				}
				if (text == "FieldName_TaskStatus")
				{
					text = "TaskStatus";
				}
				if (context != null && DateTime.TryParse(childNode.InnerText, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result) && result.Kind == DateTimeKind.Unspecified)
				{
					result = DateTime.SpecifyKind(result, DateTimeKind.Local);
					DateTime value = context.RegionalSettings.TimeZone.LocalTimeToUTC(result);
					childNode.InnerText = DateTime.SpecifyKind(value, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture);
				}
			}
			if (!childNode.HasChildNodes || (childNode.HasChildNodes && childNode.ChildNodes.Count == 1 && !childNode.FirstChild.HasChildNodes))
			{
				XmlNode xmlNode3 = childNode.SelectSingleNode("@Description");
				if (xmlNode3 != null && !string.IsNullOrEmpty(xmlNode3.Value))
				{
					hashtable[text] = childNode.InnerText + ", " + xmlNode3.Value;
				}
				else
				{
					hashtable[text] = childNode.InnerText;
				}
			}
			else
			{
				hashtable[text] = childNode.InnerXml;
			}
		}
		return hashtable;
	}

	internal static Hashtable XmlToHashtableDoDecode(string xml)
	{
		Hashtable hashtable = new Hashtable();
		StringReader stringReader = null;
		try
		{
			stringReader = new StringReader(xml);
			using XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			stringReader = null;
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			if (xmlTextReader.IsEmptyElement)
			{
				return hashtable;
			}
			xmlTextReader.ReadStartElement();
			while (xmlTextReader.IsStartElement())
			{
				string key = XmlConvert.DecodeName(xmlTextReader.LocalName);
				string value = xmlTextReader.ReadString();
				hashtable[key] = value;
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
	}

	internal static string HashtableToXml(Hashtable ht)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter stringWriter = null;
		try
		{
			stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			using XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			stringWriter = null;
			xmlTextWriter.WriteStartElement("Data");
			if (ht != null)
			{
				foreach (DictionaryEntry item in ht)
				{
					xmlTextWriter.WriteStartElement(XmlConvert.EncodeLocalName(item.Key.ToString()));
					if (item.Value != null)
					{
						xmlTextWriter.WriteRaw(item.Value.ToString());
					}
					xmlTextWriter.WriteEndElement();
				}
			}
			xmlTextWriter.WriteEndElement();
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

	internal static string HashtableToXmlDoEncode(Hashtable ht)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter stringWriter = null;
		try
		{
			stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			using XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			stringWriter = null;
			xmlTextWriter.WriteStartElement("Data");
			if (ht != null)
			{
				foreach (DictionaryEntry item in ht)
				{
					xmlTextWriter.WriteStartElement(XmlConvert.EncodeLocalName(item.Key.ToString()));
					if (item.Value != null)
					{
						xmlTextWriter.WriteString(item.Value.ToString());
					}
					xmlTextWriter.WriteEndElement();
				}
			}
			xmlTextWriter.WriteEndElement();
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

	internal static string XmlValueEncode(string valueToEncode)
	{
		if (string.IsNullOrEmpty(valueToEncode))
		{
			return valueToEncode;
		}
		int length = valueToEncode.Length;
		StringBuilder stringBuilder = new StringBuilder(length);
		int startIndex = 0;
		int num = 0;
		for (int i = 0; i < length; i++)
		{
			char c = valueToEncode[i];
			if (c < '?')
			{
				if (num > 0)
				{
					stringBuilder.Append(valueToEncode, startIndex, num);
					num = 0;
				}
				startIndex = i + 1;
				switch (c)
				{
				case '&':
					stringBuilder.Append("&amp;");
					continue;
				case '"':
					stringBuilder.Append("&quot;");
					continue;
				case '\'':
					stringBuilder.Append("&#39;");
					continue;
				case '<':
					stringBuilder.Append("&lt;");
					continue;
				case '>':
					stringBuilder.Append("&gt;");
					continue;
				}
				if (c < ' ')
				{
					stringBuilder.Append("&#");
					int num2 = c;
					stringBuilder.Append(num2.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append(";");
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			else
			{
				num++;
			}
		}
		if (num > 0)
		{
			stringBuilder.Append(valueToEncode, startIndex, num);
		}
		return stringBuilder.ToString();
	}

	internal static string XmlValueDecode(string valueToDecode)
	{
		if (string.IsNullOrEmpty(valueToDecode) && valueToDecode.IndexOf('&') < 0)
		{
			return valueToDecode;
		}
		int length = valueToDecode.Length;
		StringBuilder stringBuilder = new StringBuilder(length);
		int startIndex = 0;
		int num = 0;
		for (int i = 0; i < length; i++)
		{
			if (valueToDecode[i] == '&')
			{
				if (num > 0)
				{
					stringBuilder.Append(valueToDecode, startIndex, num);
					num = 0;
				}
				startIndex = i + 1;
				for (; i < length && valueToDecode[i] != ';'; i++)
				{
				}
				if (i == length || startIndex == length)
				{
					throw new FormatException();
				}
				int num2 = i - startIndex;
				if (num2 > 1 && valueToDecode[startIndex] == '#')
				{
					if (valueToDecode[startIndex + 1] == 'x')
					{
						stringBuilder.Append((char)int.Parse(valueToDecode.Substring(startIndex + 2, num2 - 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture));
					}
					else
					{
						stringBuilder.Append((char)int.Parse(valueToDecode.Substring(startIndex + 1, num2 - 1), NumberStyles.None, CultureInfo.InvariantCulture));
					}
				}
				else if (num2 == 2 && string.CompareOrdinal(valueToDecode, startIndex, "lt", 0, 2) == 0)
				{
					stringBuilder.Append('<');
				}
				else if (num2 == 2 && string.CompareOrdinal(valueToDecode, startIndex, "gt", 0, 2) == 0)
				{
					stringBuilder.Append('>');
				}
				else if (num2 == 3 && string.CompareOrdinal(valueToDecode, startIndex, "amp", 0, 3) == 0)
				{
					stringBuilder.Append('&');
				}
				else
				{
					if (num2 != 4 || string.CompareOrdinal(valueToDecode, startIndex, "quot", 0, 4) != 0)
					{
						throw new FormatException();
					}
					stringBuilder.Append('"');
				}
				startIndex = i + 1;
			}
			else
			{
				num++;
			}
		}
		if (num > 0)
		{
			stringBuilder.Append(valueToDecode, startIndex, num);
		}
		return stringBuilder.ToString();
	}
}
