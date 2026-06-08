using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using System.Text;
using System.Xml;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.OpenXml;
using Microsoft.Office.Server.OpenXml.Internal.Excel;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.RecordsManagement.Reporting;

internal abstract class ExcelOpenXmlReportGenerator : IReportGenerator, IDisposable
{
	protected enum ReportGenerationState
	{
		NotStarted,
		InProgress,
		Completed
	}

	protected enum ColumnWidth
	{
		Padding,
		XSmall,
		Small,
		Medium,
		Wide,
		Url,
		Graph
	}

	protected delegate void WriteXmlData(XmlTextWriter xmlwrtr);

	public const int MaxRowsPerWorksheet = 1048576;

	public const int MaxCellStringLength = 30000;

	public const int MaxWorksheetNameLength = 31;

	public const string MimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

	private const string s_strWidthPadding = "5";

	private const string s_strWidthXSmall = "15";

	private const string s_strWidthSmall = "25";

	private const string s_strWidthMedium = "35";

	private const string s_strWidthWide = "50";

	private const string s_strWidthUrl = "125";

	private const string s_strWidthGraph = "80";

	private static readonly string[] StandardWidths = new string[7] { "5", "15", "25", "35", "50", "125", "80" };

	private ReportGenerationState m_state;

	private Hashtable m_parameters;

	private int m_iDataRowCount;

	private string m_strReportFileName;

	private ExcelPackage m_package;

	protected ReportGenerationState State => m_state;

	protected Hashtable Parameters => m_parameters;

	protected int DataRowCount
	{
		get
		{
			return m_iDataRowCount;
		}
		set
		{
			m_iDataRowCount = value;
		}
	}

	internal string ReportFileName => m_strReportFileName;

	public OfficePackage Package => m_package;

	public virtual int MinRows => 1;

	public virtual int MaxRows => 1048476;

	public virtual void Dispose()
	{
		ClosePackage();
		if (!string.IsNullOrEmpty(m_strReportFileName))
		{
			try
			{
				Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
				{
					File.Delete(m_strReportFileName);
				});
			}
			catch (Exception ex)
			{
				ULSEvent.eventDlcReportingCantRemoveTempFile_ss.Send(m_strReportFileName, ex.ToString());
			}
			m_strReportFileName = null;
		}
		m_state = ReportGenerationState.NotStarted;
	}

	private void ClosePackage()
	{
		if (m_package != null)
		{
			m_package.Dispose();
			m_package = null;
		}
	}

	public void StartReport(Stream stmTemplate, Hashtable parameters)
	{
		if (m_state != ReportGenerationState.NotStarted)
		{
			throw new InvalidOperationException();
		}
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		m_parameters = parameters;
		Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
		{
			m_strReportFileName = Path.GetTempFileName();
			if (stmTemplate != null)
			{
				using FileStream fileStream = new FileStream(m_strReportFileName, FileMode.Open, FileAccess.Write);
				byte[] array = new byte[4096];
				while (true)
				{
					int num = stmTemplate.Read(array, 0, array.Length);
					if (num <= 0)
					{
						break;
					}
					fileStream.Write(array, 0, num);
				}
			}
			m_package = OfficePackageLibrary.OpenPackage(OfficeApplication.Excel, m_strReportFileName, (stmTemplate != null) ? FileMode.Open : FileMode.Create, FileAccess.ReadWrite, FileShare.Read, fDeleteOnRelease: false) as ExcelPackage;
		});
		OnReportStarted();
		m_state = ReportGenerationState.InProgress;
	}

	public void InjectDataRow(string[] rgstrColData)
	{
		if (m_state != ReportGenerationState.InProgress)
		{
			throw new InvalidOperationException();
		}
		if (rgstrColData == null || rgstrColData.Length == 0)
		{
			throw new ArgumentNullException("rgstrColData");
		}
		m_iDataRowCount++;
		OnInjectDataRow(rgstrColData);
	}

	public virtual void EndReport()
	{
		OnReportEnding();
		m_package.Save();
		ClosePackage();
		m_state = ReportGenerationState.Completed;
	}

	public Stream OpenReportStream()
	{
		if (m_state != ReportGenerationState.Completed)
		{
			throw new InvalidOperationException();
		}
		Stream stm = null;
		Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
		{
			stm = File.OpenRead(m_strReportFileName);
		});
		return stm;
	}

	protected abstract void OnReportStarted();

	protected abstract void OnInjectDataRow(string[] rgstrColData);

	protected abstract void OnReportEnding();

	protected void ReplaceTokensInParts(params string[] rgstrPartNames)
	{
		foreach (string strName in rgstrPartNames)
		{
			using OfficePart part = m_package.GetPart(strName);
			ReplaceTokensInPart(part);
		}
	}

	protected void ReplaceTokensInPart(OfficePart part)
	{
		if (part == null)
		{
			throw new ArgumentNullException("part");
		}
		byte[] bytes;
		using (Stream stream = part.GetStream(FileAccess.Read, fForwardOnly: true))
		{
			using StreamReader streamReader = new StreamReader(stream);
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			for (string text = streamReader.ReadLine(); text != null; text = streamReader.ReadLine())
			{
				int num = -"}".Length;
				do
				{
					int num2 = text.IndexOf("{$", num + "}".Length, StringComparison.Ordinal);
					if (num2 >= 0)
					{
						if (num2 > num + "}".Length)
						{
							stringWriter.Write(text.Substring(num + "}".Length, num2 - "}".Length - num));
						}
						int num3 = text.IndexOf("}", num2 + "{$".Length, StringComparison.Ordinal);
						if (num3 < 0)
						{
							throw new InvalidDataException(PolicyResourceManager.GetString(PolicyResourceManager.Ids.Reporting_Err_PreProcessInvalidTokenSequence, CultureInfo.CurrentUICulture));
						}
						if (string.Compare(text, num2 + "{$".Length, "Resources:", 0, "Resources:".Length, StringComparison.Ordinal) == 0)
						{
							string wzid = text.Substring(num2 + "{$".Length + "Resources:".Length, num3 - num2 - "{$".Length - "Resources:".Length);
							stringWriter.Write(PolicyResourceManager.GetString(wzid, CultureInfo.CurrentUICulture));
						}
						else
						{
							if (string.Compare(text, num2 + "{$".Length, "Parameters:", 0, "Parameters:".Length, StringComparison.Ordinal) != 0)
							{
								throw new NotSupportedException(PolicyResourceManager.GetString(PolicyResourceManager.Ids.Reporting_Err_PreProcessUnsupportedToken, CultureInfo.CurrentUICulture));
							}
							string text2 = text.Substring(num2 + "{$".Length + "Parameters:".Length, num3 - num2 - "{$".Length - "Parameters:".Length);
							if (!string.IsNullOrEmpty(text2) && m_parameters[text2] != null)
							{
								string text3 = SecurityElement.Escape(m_parameters[text2].ToString());
								ULS.SendTraceTag(19497760u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Verbose, "ReplaceTokensInPart: strKey: {0}, value: {1}, Escaped value: {2}.", text2, m_parameters[text2], text3);
								stringWriter.Write(text3);
							}
						}
						num = num3;
					}
					else
					{
						stringWriter.Write((num >= 0) ? text.Substring(num + "}".Length) : text);
						num = -"}".Length;
					}
				}
				while (num >= 0 && num + "}".Length < text.Length);
				stringWriter.WriteLine();
			}
			bytes = Encoding.UTF8.GetBytes(stringWriter.ToString());
		}
		using Stream stream2 = part.GetStream(FileAccess.Write, fForwardOnly: true);
		stream2.Write(bytes, 0, bytes.Length);
	}

	protected static void WriteWorksheetHeader(XmlTextWriter xmlwrtr, WriteXmlData delWrtColInfo)
	{
		WriteWorksheetHeader(xmlwrtr, disableGridLines: false, delWrtColInfo);
	}

	protected static void WriteWorksheetHeader(XmlTextWriter xmlwrtr, bool disableGridLines, WriteXmlData delWrtColInfo)
	{
		if (xmlwrtr == null)
		{
			throw new ArgumentNullException("xmlwrtr");
		}
		if (delWrtColInfo == null)
		{
			throw new ArgumentNullException("delWrtColInfo");
		}
		xmlwrtr.WriteStartDocument(standalone: true);
		xmlwrtr.WriteStartElement("worksheet", ExcelPackage.SpreadsheetMLNS);
		xmlwrtr.WriteAttributeString("xmlns", "r", null, OfficePackage.OfficeRelationshipsNS);
		if (disableGridLines)
		{
			xmlwrtr.WriteStartElement("sheetViews");
			xmlwrtr.WriteStartElement("sheetView");
			xmlwrtr.WriteAttributeString("workbookViewId", "0");
			xmlwrtr.WriteAttributeString("showGridLines", disableGridLines ? "0" : "1");
			xmlwrtr.WriteEndElement();
			xmlwrtr.WriteEndElement();
		}
		xmlwrtr.WriteStartElement("sheetFormatPr");
		xmlwrtr.WriteAttributeString("defaultRowHeight", "13.2");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("cols");
		delWrtColInfo(xmlwrtr);
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("sheetData");
	}

	protected static void WriteWorksheetColumnHeader(XmlTextWriter xmlwrtr, string strColStart, string strColEnd, ColumnWidth width, WriteXmlData delWrtColAttrib)
	{
		string value = StandardWidths[(int)width];
		xmlwrtr.WriteStartElement("col");
		xmlwrtr.WriteAttributeString("min", strColStart);
		xmlwrtr.WriteAttributeString("max", strColEnd);
		xmlwrtr.WriteAttributeString("width", value);
		xmlwrtr.WriteAttributeString("bestFit", "1");
		xmlwrtr.WriteAttributeString("customWidth", "1");
		delWrtColAttrib?.Invoke(xmlwrtr);
		xmlwrtr.WriteEndElement();
	}

	protected static void WriteWorksheetColumnHeader(XmlTextWriter xmlwrtr, string strCol, ColumnWidth width)
	{
		WriteWorksheetColumnHeader(xmlwrtr, strCol, strCol, width, null);
	}

	protected static void WriteWorksheetColumnHeader(XmlTextWriter xmlwrtr, string strColStart, string strColEnd, ColumnWidth width)
	{
		WriteWorksheetColumnHeader(xmlwrtr, strColStart, strColEnd, width, null);
	}

	protected static void WriteWorksheetFooter(XmlTextWriter xmlwrtr, WriteXmlData delWrtAddlFooterInfo)
	{
		if (xmlwrtr == null)
		{
			throw new ArgumentNullException("xmlwrtr");
		}
		xmlwrtr.WriteEndElement();
		delWrtAddlFooterInfo?.Invoke(xmlwrtr);
		xmlwrtr.WriteEndElement();
	}

	protected static void WriteWorksheetFooterWithTables(XmlTextWriter xmlwrtr, params string[] rgstrRelIds)
	{
		WriteWorksheetFooter(xmlwrtr, delegate(XmlTextWriter _xmlwrtr)
		{
			WriteWorksheetTableReferences(_xmlwrtr, rgstrRelIds);
		});
	}

	protected static void WriteWorksheetFooterWithTable(XmlTextWriter xmlwrtr, string strRelId)
	{
		WriteWorksheetFooter(xmlwrtr, delegate(XmlTextWriter _xmlwrtr)
		{
			WriteWorksheetTableReferences(_xmlwrtr, strRelId);
		});
	}

	protected static void WriteWorksheetTableReferences(XmlTextWriter xmlwrtr, params string[] rgstrRelIds)
	{
		WriteWorksheetTableReferences(xmlwrtr, (ICollection<string>)rgstrRelIds);
	}

	protected static void WriteWorksheetTableReferences(XmlTextWriter xmlwrtr, ICollection<string> relIds)
	{
		xmlwrtr.WriteStartElement("tableParts");
		xmlwrtr.WriteAttributeString("count", relIds.Count.ToString(CultureInfo.InvariantCulture));
		foreach (string relId in relIds)
		{
			WriteTablePartReference(xmlwrtr, relId);
		}
		xmlwrtr.WriteEndElement();
	}

	protected static void WriteWorksheetTableReferences(XmlTextWriter xmlwrtr, string strRelId)
	{
		xmlwrtr.WriteStartElement("tableParts");
		xmlwrtr.WriteAttributeString("count", "1");
		WriteTablePartReference(xmlwrtr, strRelId);
		xmlwrtr.WriteEndElement();
	}

	protected static void WriteTablePartReference(XmlTextWriter xmlwrtr, string strRelId)
	{
		xmlwrtr.WriteStartElement("tablePart");
		xmlwrtr.WriteAttributeString("r", "id", OfficePackage.OfficeRelationshipsNS, strRelId);
		xmlwrtr.WriteEndElement();
	}

	protected static void WriteWorksheetRow(XmlTextWriter xmlwrtr, string strRowNumber, string strNumColumns, WriteXmlData delWrtCells)
	{
		if (xmlwrtr == null)
		{
			throw new ArgumentNullException("xmlwrtr");
		}
		if (string.IsNullOrEmpty(strRowNumber))
		{
			throw new ArgumentNullException("strRowNumber");
		}
		if (string.IsNullOrEmpty(strNumColumns))
		{
			throw new ArgumentNullException("strNumColumns");
		}
		if (delWrtCells == null)
		{
			throw new ArgumentNullException("delWrtCells");
		}
		xmlwrtr.WriteStartElement("row", ExcelPackage.SpreadsheetMLNS);
		xmlwrtr.WriteAttributeString("r", strRowNumber);
		xmlwrtr.WriteAttributeString("spans", "1:" + strNumColumns);
		delWrtCells(xmlwrtr);
		xmlwrtr.WriteEndElement();
	}

	protected static void WriteWorksheetRowWithCustomHeight(XmlTextWriter xmlwrtr, string strRowNumber, string strNumColumns, string strRowHeight, WriteXmlData delWrtCells)
	{
		if (xmlwrtr == null)
		{
			throw new ArgumentNullException("xmlwrtr");
		}
		if (string.IsNullOrEmpty(strRowNumber))
		{
			throw new ArgumentNullException("strRowNumber");
		}
		if (string.IsNullOrEmpty(strNumColumns))
		{
			throw new ArgumentNullException("strNumColumns");
		}
		if (string.IsNullOrEmpty(strRowHeight))
		{
			throw new ArgumentNullException("strRowHeight");
		}
		if (delWrtCells == null)
		{
			throw new ArgumentNullException("delWrtCells");
		}
		xmlwrtr.WriteStartElement("row", ExcelPackage.SpreadsheetMLNS);
		xmlwrtr.WriteAttributeString("r", strRowNumber);
		xmlwrtr.WriteAttributeString("spans", "1:" + strNumColumns);
		xmlwrtr.WriteAttributeString("customHeight", "1");
		xmlwrtr.WriteAttributeString("ht", strRowHeight);
		delWrtCells(xmlwrtr);
		xmlwrtr.WriteEndElement();
	}

	protected static void WriteWorksheetCell(XmlTextWriter xmlwrtr, string strCellId, WriteXmlData delWrtCellAttribs, WriteXmlData delWrtCellValue)
	{
		if (xmlwrtr == null)
		{
			throw new ArgumentNullException("xmlwrtr");
		}
		if (string.IsNullOrEmpty(strCellId))
		{
			throw new ArgumentNullException("strCellId");
		}
		xmlwrtr.WriteStartElement("c", ExcelPackage.SpreadsheetMLNS);
		xmlwrtr.WriteAttributeString("r", strCellId);
		delWrtCellAttribs?.Invoke(xmlwrtr);
		delWrtCellValue?.Invoke(xmlwrtr);
		xmlwrtr.WriteEndElement();
	}

	protected static void WriteEmptyCell(XmlTextWriter xmlwrtr, string strCellId, WriteXmlData delWrtAddlCellAttribs)
	{
		WriteWorksheetCell(xmlwrtr, strCellId, delWrtAddlCellAttribs, null);
	}

	protected static void WriteCellValue(XmlTextWriter xmlwrtr, string strCellId, WriteXmlData delWrtAddlCellAttribs, string strValue)
	{
		WriteWorksheetCell(xmlwrtr, strCellId, delWrtAddlCellAttribs, delegate(XmlTextWriter _xmlwrtr)
		{
			if (strValue == null)
			{
				strValue = string.Empty;
			}
			_xmlwrtr.WriteElementString("v", strValue);
		});
	}

	protected static void WriteCellFormula(XmlTextWriter xmlwrtr, string strCellId, WriteXmlData delWrtAddlCellAttribs, string strFormula)
	{
		WriteWorksheetCell(xmlwrtr, strCellId, delWrtAddlCellAttribs, delegate(XmlTextWriter _xmlwrtr)
		{
			if (strFormula == null)
			{
				strFormula = string.Empty;
			}
			_xmlwrtr.WriteElementString("f", strFormula);
		});
	}

	protected void WriteCellStringValue(XmlTextWriter xmlwrtr, string strCellId, WriteXmlData delWrtAddlCellAttribs, string strValue)
	{
		WriteCellStringValue(xmlwrtr, strCellId, delWrtAddlCellAttribs, strValue, bIsUniqueString: false);
	}

	protected void WriteCellStringValue(XmlTextWriter xmlwrtr, string strCellId, WriteXmlData delWrtAddlCellAttribs, string strValue, bool bIsUniqueString)
	{
		WriteWorksheetCell(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
		{
			_xmlwrtr.WriteAttributeString("t", "s");
			if (delWrtAddlCellAttribs != null)
			{
				delWrtAddlCellAttribs(_xmlwrtr);
			}
		}, delegate(XmlTextWriter _xmlwrtr)
		{
			if (strValue == null)
			{
				strValue = string.Empty;
			}
			_xmlwrtr.WriteElementString("v", m_package.StringTable.GetStringAtom(strValue, bIsUniqueString));
		});
	}

	protected void WriteCellSimpleStringValue(XmlTextWriter xmlwrtr, string strCellId, string strValue)
	{
		WriteCellStringValue(xmlwrtr, strCellId, null, strValue);
	}

	protected static void WriteCellDateTime(XmlTextWriter xmlwrtr, string strCellId, WriteXmlData delWrtAddlCellAttribs, string strDateTimeValue)
	{
		if (strDateTimeValue == null)
		{
			throw new ArgumentNullException("strDateTimeValue");
		}
		WriteCellValue(xmlwrtr, strCellId, delWrtAddlCellAttribs, strDateTimeValue);
	}

	protected static string BuildCellReference(string strWorksheetName, char col, int row)
	{
		return string.Format(CultureInfo.InvariantCulture, "'{0}'!${1}${2}", new object[3] { strWorksheetName, col, row });
	}

	protected static string BuildCellRangeReference(string strWorksheetName, char col, int row, int columns, int rows)
	{
		return string.Format(CultureInfo.InvariantCulture, "'{0}'!${1}${2}:${3}${4}", strWorksheetName, col, row, (char)(col + columns - 1), row + rows - 1);
	}

	protected static void AddTable(OfficePart partWorksheet, ExcelWorksheetRelatedDataReferenceCollection tableRefsData, string strTableName, PolicyResourceManager.Ids[] columnHeaders, string strCellIdTopLeft, string strCellIdBottomRight, bool fAlternateTableColor)
	{
		AddTable(partWorksheet, tableRefsData, strTableName, columnHeaders, (columnHeaders != null) ? columnHeaders.Length : 0, strCellIdTopLeft, strCellIdBottomRight, fAlternateTableColor);
	}

	protected static void AddTable(OfficePart partWorksheet, ExcelWorksheetRelatedDataReferenceCollection tableRefsData, string strTableName, PolicyResourceManager.Ids[] columnHeaders, int maxColumn, string strCellIdTopLeft, string strCellIdBottomRight, bool fAlternateTableColor)
	{
		if (partWorksheet == null)
		{
			throw new ArgumentNullException("partWorksheet");
		}
		if (tableRefsData == null)
		{
			throw new ArgumentNullException("tableRefsData");
		}
		if (string.IsNullOrEmpty(strTableName))
		{
			throw new ArgumentNullException("strTableName");
		}
		if (columnHeaders == null || columnHeaders.Length == 0)
		{
			throw new ArgumentNullException("columnHeaders");
		}
		if (maxColumn == 0 || maxColumn > columnHeaders.Length)
		{
			throw new ArgumentOutOfRangeException("maxColumn");
		}
		if (string.IsNullOrEmpty(strCellIdTopLeft))
		{
			throw new ArgumentNullException("strCellIdTopLeft");
		}
		if (string.IsNullOrEmpty(strCellIdBottomRight))
		{
			throw new ArgumentNullException("strCellIdBottomRight");
		}
		string strRelId;
		using OfficePart officePart = partWorksheet.AddRelatedPart(ExcelPackage.TableXmlPartType, ExcelPackage.TableXmlContentType, out strRelId);
		tableRefsData.AddRelatedDataRelationship(strRelId);
		string value = strCellIdTopLeft + ":" + strCellIdBottomRight;
		using Stream w = officePart.GetStream(FileAccess.Write, fForwardOnly: true);
		using XmlTextWriter xmlTextWriter = new XmlTextWriter(w, Encoding.UTF8);
		xmlTextWriter.Formatting = Formatting.Indented;
		xmlTextWriter.WriteStartDocument(standalone: true);
		xmlTextWriter.WriteStartElement("table", ExcelPackage.SpreadsheetMLNS);
		xmlTextWriter.WriteAttributeString("id", tableRefsData.CurrentId.ToString(CultureInfo.InvariantCulture));
		xmlTextWriter.WriteAttributeString("name", strTableName);
		xmlTextWriter.WriteAttributeString("displayName", strTableName);
		xmlTextWriter.WriteAttributeString("ref", value);
		xmlTextWriter.WriteAttributeString("totalsRowShown", "0");
		xmlTextWriter.WriteStartElement("autoFilter");
		xmlTextWriter.WriteAttributeString("ref", value);
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteStartElement("tableColumns");
		xmlTextWriter.WriteAttributeString("count", maxColumn.ToString(CultureInfo.InvariantCulture));
		for (int i = 0; i < maxColumn; i++)
		{
			xmlTextWriter.WriteStartElement("tableColumn");
			xmlTextWriter.WriteAttributeString("id", (i + 1).ToString(CultureInfo.InvariantCulture));
			xmlTextWriter.WriteAttributeString("name", Utility.GetResourceString(columnHeaders[i]));
			xmlTextWriter.WriteEndElement();
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteStartElement("tableStyleInfo");
		if (!fAlternateTableColor)
		{
			xmlTextWriter.WriteAttributeString("name", "TableStyleMedium2");
		}
		else
		{
			xmlTextWriter.WriteAttributeString("name", "TableStyleMedium4");
		}
		xmlTextWriter.WriteAttributeString("showFirstColumn", "0");
		xmlTextWriter.WriteAttributeString("showLastColumn", "0");
		xmlTextWriter.WriteAttributeString("showRowStripes", "1");
		xmlTextWriter.WriteAttributeString("showColumnStripes", "0");
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.Flush();
	}
}
