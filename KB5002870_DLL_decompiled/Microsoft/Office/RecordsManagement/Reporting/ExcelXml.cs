using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Reporting;

public class ExcelXml
{
	internal const string strNsSSUri = "urn:schemas-microsoft-com:office:spreadsheet";

	internal const string strNsXUri = "urn:schemas-microsoft-com:office:excel";

	internal const string strNsX2Uri = "http://schemas.microsoft.com/office/excel/2003/xml";

	internal const string strNsOUri = "urn:schemas-microsoft-com:office:office";

	internal const string strNsCUri = "urn:schemas-microsoft-com:office:component:spreadsheet";

	internal const string strNsSSPrefix = "ss";

	internal const string strNsXPrefix = "x";

	internal const string strNsX2Prefix = "x2";

	internal const string strNsOPrefix = "o";

	internal const string strNsCPrefix = "c";

	internal const string strStyleDate = "ReportDate";

	internal const string strElWrkBook = "Workbook";

	internal const string strElWrkSheet = "Worksheet";

	internal const string strElNamedRange = "NamedRange";

	internal const string strElFileName = "FileName";

	internal const string strElTable = "Table";

	internal const string strElSmartTagType = "SmartTagType";

	internal const string strElDocumentProperties = "DocumentProperties";

	internal const string strElCustomDocumentProperties = "CustomDocumentProperties";

	internal const string strElOfficeDocumentSettings = "OfficeDocumentSettings";

	internal const string strElExcelWorkbook = "ExcelWorkbook";

	internal const string strElStyles = "Styles";

	internal const string strElStyle = "Style";

	internal const string strElNames = "Names";

	internal const string strElNumberFormat = "NumberFormat";

	internal const string strElWorksheetOptions = "WorksheetOptions";

	internal const string strElVisible = "Visible";

	internal const string strElVisibleValueHidden = "SheetHidden";

	internal const string strAttrFormat = "Format";

	internal const string strAttrID = "ID";

	internal const string strAttrName = "Name";

	internal const string strAttrRefersTo = "RefersTo";

	internal const string strValueIsoDateTime = "yyyy-mm-ddThh:mm:ss";

	internal const int cchMaxCellData = 32766;

	protected const string strPreWorksheetElemQuery = "//o:SmartTagType|//o:DocumentProperties|//o:CustomDocumentProperties|//o:OfficeDocumentSettings|//o:ExcelWorkbook|//o:Styles|//o:Names";

	protected const string strDataSheetName = "Report Data {0}";

	protected const string s_strErrInvalidDoc = "The Template XML Document is not well-formed";

	protected const string strRowStart = "<Row>";

	protected const string strRowEnd = "</Row>";

	protected const string strEmptyRow = "<Row></Row>";

	protected const string strNumber = "Number";

	protected const string strString = "String";

	protected const string strDateTime = "DateTime";

	protected const string strBoolean = "Boolean";

	private XmlDocument m_xmld;

	private XmlNamespaceManager m_nsmgr;

	private XmlNode m_xmlnLastInsertedSheet;

	protected bool fRunAddStyles = true;

	public ExcelXml(string excelXml)
	{
		try
		{
			m_xmld = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(excelXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				m_xmld.Load(xmlTextReader);
			}
			Init();
		}
		catch
		{
			throw new XmlSchemaValidationException("The Template XML Document is not well-formed");
		}
	}

	public ExcelXml(byte[] excelXml)
	{
		MemoryStream memoryStream = new MemoryStream(excelXml);
		try
		{
			m_xmld = new XmlDocument();
			XmlReader reader = XmlReader.Create(memoryStream);
			m_xmld.Load(reader);
			Init();
		}
		catch
		{
			throw new XmlSchemaValidationException("The Template XML Document is not well-formed");
		}
		finally
		{
			memoryStream?.Close();
		}
	}

	private void Init()
	{
		m_nsmgr = new XmlNamespaceManager(m_xmld.NameTable);
		m_nsmgr.AddNamespace("ss", "urn:schemas-microsoft-com:office:spreadsheet");
		m_nsmgr.AddNamespace(string.Empty, "urn:schemas-microsoft-com:office:spreadsheet");
		m_nsmgr.AddNamespace("x", "urn:schemas-microsoft-com:office:excel");
		m_nsmgr.AddNamespace("x2", "http://schemas.microsoft.com/office/excel/2003/xml");
		m_nsmgr.AddNamespace("o", "urn:schemas-microsoft-com:office:office");
		m_nsmgr.AddNamespace("c", "urn:schemas-microsoft-com:office:component:spreadsheet");
		m_xmlnLastInsertedSheet = null;
		AddStyles();
	}

	public byte[] GetBytes()
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		return uTF8Encoding.GetBytes(m_xmld.OuterXml);
	}

	public string GetString()
	{
		return m_xmld.OuterXml;
	}

	public void SetFileName(string strName)
	{
		if (string.IsNullOrEmpty(strName))
		{
			return;
		}
		m_nsmgr.AddNamespace("x", "urn:schemas-microsoft-com:office:excel");
		string xpath = StrXPathQuery("FileName", "x");
		XmlNodeList xmlNodeList = m_xmld.SelectNodes(xpath, m_nsmgr);
		foreach (XmlNode item in xmlNodeList)
		{
			item.InnerXml = strName;
		}
	}

	protected void AddStyles()
	{
		if (fRunAddStyles)
		{
			XmlNode xmlNode = m_xmld.SelectSingleNode(StrXPathQuery("Styles", "ss"), m_nsmgr);
			if (xmlNode != null)
			{
				XmlNode xmlNode2 = m_xmld.CreateNode(XmlNodeType.Element, "Style", "urn:schemas-microsoft-com:office:spreadsheet");
				XmlAttribute xmlAttribute = xmlNode2.OwnerDocument.CreateAttribute("ss:ID", "urn:schemas-microsoft-com:office:spreadsheet");
				xmlAttribute.Value = "ReportDate";
				xmlNode2.Attributes.Append(xmlAttribute);
				XmlNode xmlNode3 = m_xmld.CreateNode(XmlNodeType.Element, "NumberFormat", "urn:schemas-microsoft-com:office:spreadsheet");
				XmlAttribute xmlAttribute2 = xmlNode3.OwnerDocument.CreateAttribute("ss:Format", "urn:schemas-microsoft-com:office:spreadsheet");
				xmlAttribute2.Value = "yyyy-mm-ddThh:mm:ss";
				xmlNode3.Attributes.Append(xmlAttribute2);
				xmlNode2.AppendChild(xmlNode3);
				xmlNode.AppendChild(xmlNode2);
			}
			fRunAddStyles = false;
		}
	}

	public bool AddDataAsSheetWithNamedRange(string rangeName, object[,] data)
	{
		return AddDataAsSheetWithNamedRange(rangeName, data, bHiddenSheet: false, null);
	}

	public bool AddDataAsSheetWithNamedRange(string rangeName, object[,] data, bool bHiddenSheet, string sheetName)
	{
		bool result = false;
		string text = ((!string.IsNullOrEmpty(sheetName)) ? sheetName : StrSheetName());
		if (!string.IsNullOrEmpty(text))
		{
			ValidateDataForSheet(data);
			XmlNode xmlNode = null;
			string empty = string.Empty;
			empty = StrXPathQuery("NamedRange", "Name", rangeName, "ss");
			xmlNode = m_xmld.SelectSingleNode(empty, m_nsmgr);
			if (xmlNode != null)
			{
				string name = "ss:RefersTo";
				XmlAttribute xmlAttribute = xmlNode.Attributes[name];
				if (xmlAttribute != null)
				{
					string[] array = xmlAttribute.InnerXml.Split('\'', '=', '!');
					string text2 = null;
					if (array.Length > 2)
					{
						for (int i = 1; i < array.Length; i++)
						{
							if (!string.IsNullOrEmpty(array[i]))
							{
								text2 = array[i];
								break;
							}
						}
					}
					xmlAttribute.InnerXml = string.Format(CultureInfo.InvariantCulture, "='{0}'!R1C1:R{1}C{2}", new object[3]
					{
						text,
						data.GetUpperBound(0) + 1,
						data.GetUpperBound(1) + 1
					});
					if (!string.IsNullOrEmpty(text2))
					{
						RemoveSheet(text2);
					}
				}
			}
			AddDataAsSheet(text, data, bHiddenSheet);
			result = true;
		}
		return result;
	}

	public void AddDataAsSheet(string strSheetName, object[,] data, bool bHiddenSheet)
	{
		if (string.IsNullOrEmpty(strSheetName))
		{
			throw new ArgumentNullException();
		}
		ValidateDataForSheet(data);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Table xmlns:ss='urn:schemas-microsoft-com:office:spreadsheet' xmlns='urn:schemas-microsoft-com:office:spreadsheet'>");
		int upperBound = data.GetUpperBound(0);
		int upperBound2 = data.GetUpperBound(1);
		for (int i = 0; i <= upperBound; i++)
		{
			stringBuilder.Append(StrStartWorkSheetRow());
			for (int j = 0; j <= upperBound2; j++)
			{
				AddDataCell(stringBuilder, data[i, j]);
			}
			stringBuilder.Append(StrEndWorkSheetRow());
		}
		stringBuilder.Append("</");
		stringBuilder.Append("Table");
		stringBuilder.Append(">");
		XmlNode xmlNode = m_xmld.CreateNode(XmlNodeType.Element, "Worksheet", "urn:schemas-microsoft-com:office:spreadsheet");
		xmlNode.Prefix = "ss";
		XmlAttribute xmlAttribute = xmlNode.OwnerDocument.CreateAttribute("ss:Name", "urn:schemas-microsoft-com:office:spreadsheet");
		xmlAttribute.Value = strSheetName;
		xmlNode.Attributes.Append(xmlAttribute);
		xmlNode.InnerXml = stringBuilder.ToString();
		if (bHiddenSheet)
		{
			XmlNode xmlNode2 = m_xmld.CreateNode(XmlNodeType.Element, "WorksheetOptions", "urn:schemas-microsoft-com:office:excel");
			xmlNode.PrependChild(xmlNode2);
			xmlNode2.InnerXml = "<Visible xmlns='urn:schemas-microsoft-com:office:excel'>SheetHidden</Visible>";
		}
		RemoveSheet(strSheetName);
		string xpath = StrXPathQuery("Worksheet", "ss");
		XmlNodeList xmlNodeList = m_xmld.SelectNodes(xpath, m_nsmgr);
		XmlNode xmlNode3 = null;
		if (m_xmlnLastInsertedSheet != null)
		{
			xmlNode3 = m_xmlnLastInsertedSheet;
		}
		else if (xmlNodeList != null || xmlNodeList.Count > 0)
		{
			xmlNode3 = xmlNodeList.Item(xmlNodeList.Count - 1);
		}
		else
		{
			XmlNodeList xmlNodeList2 = m_xmld.SelectNodes("//o:SmartTagType|//o:DocumentProperties|//o:CustomDocumentProperties|//o:OfficeDocumentSettings|//o:ExcelWorkbook|//o:Styles|//o:Names", m_nsmgr);
			if (xmlNodeList2 != null && xmlNodeList2.Count > 0)
			{
				xmlNode3 = xmlNodeList2.Item(xmlNodeList2.Count - 1);
			}
		}
		if (xmlNode3 != null)
		{
			xmlNode3.ParentNode.InsertAfter(xmlNode, xmlNode3);
		}
		else
		{
			m_xmld.DocumentElement.AppendChild(xmlNode);
		}
		m_xmlnLastInsertedSheet = xmlNode;
	}

	public bool RemoveSheet(string strSheetName)
	{
		bool result = false;
		string xpath = StrXPathQuery("Worksheet", "Name", strSheetName, "ss");
		XmlNode xmlNode = m_xmld.SelectSingleNode(xpath, m_nsmgr);
		if (xmlNode != null)
		{
			if (xmlNode == m_xmlnLastInsertedSheet)
			{
				m_xmlnLastInsertedSheet = null;
			}
			xmlNode.ParentNode.RemoveChild(xmlNode);
			result = true;
		}
		return result;
	}

	protected static void ValidateDataForSheet(object[,] data)
	{
		int num = data?.GetUpperBound(0) ?? (-1);
		if (num < 0)
		{
			throw new ArgumentException(PolicyResourceManager.GetString(PolicyResourceManager.Ids.Reporting_Err_NoData, CultureInfo.CurrentUICulture));
		}
		if (num >= 1000000)
		{
			throw new ArgumentException(PolicyResourceManager.GetString(PolicyResourceManager.Ids.Reporting_Err_TooManyResults, CultureInfo.CurrentUICulture));
		}
	}

	protected string StrSheetName()
	{
		string text = null;
		int num = 1;
		while (string.IsNullOrEmpty(text) && num <= 100)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "Report Data {0}", new object[1] { num });
			string xpath = StrXPathQuery("Worksheet", "Name", text2, "ss");
			XmlNode xmlNode = m_xmld.SelectSingleNode(xpath, m_nsmgr);
			if (xmlNode == null)
			{
				text = text2;
			}
			else
			{
				num++;
			}
		}
		return text;
	}

	internal static string StrStartWorkSheetRow()
	{
		return "<Row>";
	}

	internal static string StrEndWorkSheetRow()
	{
		return "</Row>";
	}

	internal static string StrEmptyWorkSheetRow()
	{
		return "<Row></Row>";
	}

	internal static string StrStartWorkSheetColumn()
	{
		return StrStartWorkSheetColumn("");
	}

	internal static string StrStartWorkSheetColumn(object o)
	{
		string value = "String";
		string value2 = null;
		if (o != null)
		{
			Type type = o.GetType();
			if (type.IsPrimitive)
			{
				if (type == typeof(bool))
				{
					value = "Boolean";
				}
				else if (type != typeof(char))
				{
					value = "Number";
				}
			}
			else if (type == typeof(DateTime))
			{
				value = "DateTime";
				value2 = "ReportDate";
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Cell");
		if (!string.IsNullOrEmpty(value2))
		{
			stringBuilder.Append(" ");
			stringBuilder.Append("ss");
			stringBuilder.Append(":StyleID=\"");
			stringBuilder.Append(value2);
			stringBuilder.Append("\"");
		}
		stringBuilder.Append("><Data ss:Type=\"");
		stringBuilder.Append(value);
		stringBuilder.Append("\">");
		return stringBuilder.ToString();
	}

	internal static string StrEndWorkSheetColumn()
	{
		return "</Data></Cell>";
	}

	internal static string StrDataCell(object oData)
	{
		StringBuilder stringBuilder = new StringBuilder();
		AddDataCell(stringBuilder, oData);
		return stringBuilder.ToString();
	}

	internal static void AddDataCell(StringBuilder sb, object oData)
	{
		sb.Append(StrStartWorkSheetColumn(oData));
		if (oData != null)
		{
			if (oData.GetType() == typeof(DateTime))
			{
				sb.Append(SPUtility.CreateISO8601DateTimeFromSystemDateTime((DateTime)oData));
			}
			else
			{
				string text = ((!(oData is double num)) ? ((!(oData is float num2)) ? ((!(oData is decimal num3)) ? oData.ToString() : num3.ToString(CultureInfo.InvariantCulture)) : num2.ToString(CultureInfo.InvariantCulture)) : num.ToString(CultureInfo.InvariantCulture));
				text = SPEncode.HtmlEncode(text);
				if (text.Length > 32766)
				{
					int num4 = text.IndexOf('&', 32760, 6);
					if (num4 != -1)
					{
						sb.Append(text, 0, num4);
					}
					else
					{
						sb.Append(text, 0, 32766);
					}
				}
				else
				{
					sb.Append(text);
				}
			}
		}
		sb.Append(StrEndWorkSheetColumn());
	}

	protected static string StrXPathQuery(string strElName, string strAttrName, string strAttrVal, string strPrefix)
	{
		return StrXPathQuery(strElName, strPrefix) + "[(@" + strPrefix + ":" + strAttrName + "='" + strAttrVal + "')]";
	}

	protected static string StrXPathQuery(string strElName, string strPrefix)
	{
		return "//" + strPrefix + ":" + strElName;
	}
}
