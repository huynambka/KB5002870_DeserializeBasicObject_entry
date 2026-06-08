using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.Reporting;
using Microsoft.Office.Server.OpenXml;
using Microsoft.Office.Server.OpenXml.Internal.Excel;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Analytics.Reporting;

internal class AnalyticsReportGenerator : ExcelOpenXmlReportGenerator
{
	private enum DataColumn
	{
		Date,
		Hits,
		UniqueUsers,
		Padding,
		Graph,
		Count
	}

	private const int s_iMaxColumns = 5;

	private static readonly PolicyResourceManager.Ids[] s_DailyDataColumnHeaders = new PolicyResourceManager.Ids[3]
	{
		PolicyResourceManager.Ids.AnalyticsReportColumnHeaderDay,
		PolicyResourceManager.Ids.AnalyticsReportColumnHeaderHits,
		PolicyResourceManager.Ids.AnalyticsReportColumnHeaderUniqueUsers
	};

	private static readonly PolicyResourceManager.Ids[] s_MonthlyDataColumnHeaders = new PolicyResourceManager.Ids[3]
	{
		PolicyResourceManager.Ids.AnalyticsReportColumnHeaderMonth,
		PolicyResourceManager.Ids.AnalyticsReportColumnHeaderHits,
		PolicyResourceManager.Ids.AnalyticsReportColumnHeaderUniqueUsers
	};

	protected OfficePart m_partWorkbook;

	protected Stream m_stmWorkbook;

	protected XmlTextWriter m_xmlwrtrWorkbook;

	protected int m_cDataParts;

	protected OfficePart m_partData;

	protected Stream m_stmData;

	protected XmlTextWriter m_xmlwrtrData;

	protected ExcelWorksheetRelatedDataReferenceCollection m_mergedCellsData = new ExcelWorksheetRelatedDataReferenceCollection("mergeCells", "mergeCell");

	protected ExcelWorksheetHyperlinkCollection m_linksData = new ExcelWorksheetHyperlinkCollection();

	protected ExcelChartCollection m_chartsData = new ExcelChartCollection();

	protected ExcelWorksheetRelatedDataReferenceCollection m_tableRefsData = new ExcelWorksheetRelatedDataReferenceCollection("tableParts", "tablePart");

	protected int m_cRowsWorksheet;

	public override int MaxRows => 1000;

	protected AnalyticsReportGenerator()
	{
	}

	public override void Dispose()
	{
		try
		{
			if (m_chartsData != null)
			{
				m_chartsData.Dispose();
				m_chartsData = null;
			}
			CloseDataPart();
			CloseWorkbookPart();
		}
		finally
		{
			base.Dispose();
		}
	}

	private void CloseWorkbookPart()
	{
		if (m_xmlwrtrWorkbook != null)
		{
			m_xmlwrtrWorkbook.Close();
			m_xmlwrtrWorkbook = null;
		}
		if (m_stmWorkbook != null)
		{
			m_stmWorkbook.Dispose();
			m_stmWorkbook = null;
		}
		if (m_partWorkbook != null)
		{
			m_partWorkbook.Dispose();
			m_partWorkbook = null;
		}
	}

	protected override void OnReportStarted()
	{
		m_partWorkbook = base.Package.GetPart("/xl/workbook.xml");
		m_stmWorkbook = m_partWorkbook.GetStream(FileAccess.Write, fForwardOnly: true);
		m_xmlwrtrWorkbook = new XmlTextWriter(m_stmWorkbook, Encoding.UTF8);
		m_xmlwrtrWorkbook.Formatting = Formatting.Indented;
		m_xmlwrtrWorkbook.WriteStartDocument(standalone: true);
		m_xmlwrtrWorkbook.WriteStartElement("workbook", ExcelPackage.SpreadsheetMLNS);
		m_xmlwrtrWorkbook.WriteAttributeString("xmlns", "r", null, OfficePackage.OfficeRelationshipsNS);
		m_xmlwrtrWorkbook.WriteStartElement("fileVersion");
		m_xmlwrtrWorkbook.WriteAttributeString("appName", "xl");
		m_xmlwrtrWorkbook.WriteAttributeString("lastEdited", "4");
		m_xmlwrtrWorkbook.WriteAttributeString("lowestEdited", "4");
		m_xmlwrtrWorkbook.WriteAttributeString("rupBuild", "4518");
		m_xmlwrtrWorkbook.WriteEndElement();
		m_xmlwrtrWorkbook.WriteStartElement("workbookPr");
		m_xmlwrtrWorkbook.WriteAttributeString("defaultThemeVersion", "124226");
		m_xmlwrtrWorkbook.WriteEndElement();
		m_xmlwrtrWorkbook.WriteStartElement("bookViews");
		m_xmlwrtrWorkbook.WriteStartElement("workbookView");
		m_xmlwrtrWorkbook.WriteAttributeString("xWindow", "120");
		m_xmlwrtrWorkbook.WriteAttributeString("yWindow", "132");
		m_xmlwrtrWorkbook.WriteAttributeString("windowWidth", "9996");
		m_xmlwrtrWorkbook.WriteAttributeString("windowHeight", "9996");
		m_xmlwrtrWorkbook.WriteEndElement();
		m_xmlwrtrWorkbook.WriteEndElement();
		m_xmlwrtrWorkbook.WriteStartElement("sheets");
	}

	protected override void OnInjectDataRow(string[] rgstrColData)
	{
		if (rgstrColData == null || rgstrColData.Length < 14)
		{
			throw new ArgumentException("rgstrColData");
		}
		AddDataPart(out var relId);
		m_xmlwrtrWorkbook.WriteStartElement("sheet");
		m_xmlwrtrWorkbook.WriteAttributeString("name", rgstrColData[0]);
		m_xmlwrtrWorkbook.WriteAttributeString("sheetId", m_cDataParts.ToString(CultureInfo.InvariantCulture));
		m_xmlwrtrWorkbook.WriteAttributeString("id", OfficePackage.OfficeRelationshipsNS, relId);
		m_xmlwrtrWorkbook.WriteEndElement();
		StartDataPart(rgstrColData);
		m_cRowsWorksheet++;
		GenerateGraphTable(rgstrColData[0], monthly: false, rgstrColData[8], rgstrColData[9], rgstrColData[10]);
		m_cRowsWorksheet += 2;
		GenerateGraphTable(rgstrColData[0], monthly: true, rgstrColData[11], rgstrColData[12], rgstrColData[13]);
		EndDataPart();
	}

	protected override void OnReportEnding()
	{
		m_xmlwrtrWorkbook.WriteEndElement();
		m_xmlwrtrWorkbook.WriteEndElement();
		m_xmlwrtrWorkbook.Flush();
		CloseWorkbookPart();
	}

	protected void AddDataPart(out string relId)
	{
		m_cDataParts++;
		m_partData = m_partWorkbook.AddRelatedPart(ExcelPackage.WorksheetXmlPartType, ExcelPackage.WorksheetXmlContentType, out relId);
		m_stmData = m_partData.GetStream(FileAccess.Write, fForwardOnly: true);
		m_xmlwrtrData = new XmlTextWriter(m_stmData, Encoding.UTF8);
		m_xmlwrtrData.Formatting = Formatting.Indented;
		m_cRowsWorksheet = 0;
		m_mergedCellsData.Reset();
		m_linksData.Reset(m_partData);
		m_chartsData.Reset(m_partData);
		m_tableRefsData.Reset();
	}

	private void CloseDataPart()
	{
		if (m_xmlwrtrData != null)
		{
			m_xmlwrtrData.Close();
			m_xmlwrtrData = null;
		}
		if (m_stmData != null)
		{
			m_stmData.Dispose();
			m_stmData = null;
		}
		if (m_partData != null)
		{
			m_partData.Dispose();
			m_partData = null;
		}
	}

	protected string WriteHeaderRow(int maxColumns, string strCellStyleId, string strCellValue)
	{
		return WriteHeaderRow(maxColumns, strCellStyleId, strCellValue, 0);
	}

	protected string WriteHeaderRow(int maxColumns, string strCellStyleId, string strCellValue, int extraRowWrap)
	{
		if (maxColumns < 0 || maxColumns > 26)
		{
			throw new ArgumentOutOfRangeException("maxColumns");
		}
		string strCellIdTopLeft = null;
		string strNumColumns = maxColumns.ToString(CultureInfo.InvariantCulture);
		char chMaxColumn = (char)(65 + (maxColumns - 1));
		string strRowNumber = (++m_cRowsWorksheet).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, strNumColumns, delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			string strCellId = (strCellIdTopLeft = c++ + strRowNumber);
			WriteCellStringValue(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
			{
				_xmlwrtr.WriteAttributeString("s", strCellStyleId);
			}, strCellValue);
			for (int num = 1; num < maxColumns; num++)
			{
				strCellId = c++ + strRowNumber;
				ExcelOpenXmlReportGenerator.WriteEmptyCell(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
				{
					_xmlwrtr.WriteAttributeString("s", strCellStyleId);
				});
			}
			m_cRowsWorksheet += extraRowWrap;
			strRowNumber = m_cRowsWorksheet.ToString(CultureInfo.InvariantCulture);
			string text = chMaxColumn + strRowNumber;
			m_mergedCellsData.AddRelatedDataReference(strCellIdTopLeft + ":" + text);
		});
		return strCellIdTopLeft;
	}

	private void StartDataPart(string[] rgstrColData)
	{
		ExcelOpenXmlReportGenerator.WriteWorksheetHeader(m_xmlwrtrData, disableGridLines: true, delegate(XmlTextWriter xmlwrtr)
		{
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "1", "3", ColumnWidth.XSmall);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "4", ColumnWidth.Padding);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "5", ColumnWidth.Graph);
		});
		WriteHeaderRow(5, "7", rgstrColData[1]);
		string strRef = WriteHeaderRow(5, "8", rgstrColData[3]);
		m_linksData.AddLink(strRef, rgstrColData[4]);
		string text = rgstrColData[2];
		if (!string.IsNullOrEmpty(text))
		{
			WriteHeaderRow(5, "2", text, 2);
		}
		else
		{
			m_cRowsWorksheet++;
		}
	}

	private void GenerateGraphTable(string strWorksheetName, bool monthly, string strLabelsCsv, string strHitsCsv, string strUniqueUsersCsv)
	{
		string[] separator = new string[1] { SPFieldMultiChoiceValue.Delimiter };
		GenerateGraphTable(strWorksheetName, monthly, strLabelsCsv.Split(separator, StringSplitOptions.None), strHitsCsv.Split(separator, StringSplitOptions.None), strUniqueUsersCsv.Split(separator, StringSplitOptions.None));
	}

	private void GenerateGraphTable(string strWorksheetName, bool monthly, string[] rgstrLabels, string[] rgstrHits, string[] rgstrUniqueUsers)
	{
		PolicyResourceManager.Ids[] columnHeaders = (monthly ? s_MonthlyDataColumnHeaders : s_DailyDataColumnHeaders);
		bool includeUniqueUsers = rgstrUniqueUsers.Length == rgstrHits.Length;
		int maxColumn = columnHeaders.Length - ((!includeUniqueUsers) ? 1 : 0);
		string strNumColumns = maxColumn.ToString(CultureInfo.InvariantCulture);
		char c = (char)(65 + maxColumn - 1);
		int iRowNumber = ++m_cRowsWorksheet;
		string strRowNumber = iRowNumber.ToString(CultureInfo.InvariantCulture);
		string strCellIdTopLeft = "A" + strRowNumber;
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, strNumColumns, delegate(XmlTextWriter xmlwrtr)
		{
			char c2 = 'A';
			for (int i = 0; i < maxColumn; i++)
			{
				PolicyResourceManager.Ids ids = columnHeaders[i];
				WriteCellSimpleStringValue(xmlwrtr, c2++ + strRowNumber, Utility.GetResourceString(ids));
			}
		});
		int num = rgstrHits.Length;
		int row;
		for (row = 0; row < num; row++)
		{
			strRowNumber = (++m_cRowsWorksheet).ToString(CultureInfo.InvariantCulture);
			ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, strNumColumns, delegate(XmlTextWriter xmlwrtr)
			{
				char c2 = 'A';
				ExcelOpenXmlReportGenerator.WriteCellDateTime(xmlwrtr, c2++ + strRowNumber, delegate(XmlTextWriter _xmlwrtr)
				{
					_xmlwrtr.WriteAttributeString("s", monthly ? "11" : "1");
				}, rgstrLabels[row]);
				ExcelOpenXmlReportGenerator.WriteCellValue(xmlwrtr, c2++ + strRowNumber, null, rgstrHits[row]);
				if (includeUniqueUsers)
				{
					ExcelOpenXmlReportGenerator.WriteCellValue(xmlwrtr, c2++ + strRowNumber, null, rgstrUniqueUsers[row]);
				}
			});
		}
		string strCellIdBottomRight = c + strRowNumber;
		AddGraphTable(monthly, columnHeaders, maxColumn, strCellIdTopLeft, strCellIdBottomRight, fAlternateTableColor: true);
		WriteGraph(strWorksheetName, monthly, includeUniqueUsers, iRowNumber, num);
	}

	private void AddGraphTable(bool monthly, PolicyResourceManager.Ids[] columnHeaders, int maxColumn, string strCellIdTopLeft, string strCellIdBottomRight, bool fAlternateTableColor)
	{
		string strTableName = (monthly ? "MonthlyData" : "DailyData") + m_cDataParts.ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.AddTable(m_partData, m_tableRefsData, strTableName, columnHeaders, maxColumn, strCellIdTopLeft, strCellIdBottomRight, fAlternateTableColor);
	}

	private void WriteGraph(string strWorksheetName, bool monthly, bool includeUniqueUsers, int iRowNumber, int maxRows)
	{
		string strTitle = Utility.GetResourceString(monthly ? PolicyResourceManager.Ids.AnalyticsReportChartTitleMonthly : PolicyResourceManager.Ids.AnalyticsReportChartTitleDaily);
		m_chartsData.WriteChart('E', iRowNumber, 1, 15, delegate(XmlTextWriter xmlwrtr)
		{
			int seriesIndex = 0;
			ExcelChartCollection.WriteChartData(xmlwrtr, strTitle, delegate(XmlTextWriter __xmlwrtr)
			{
				string resourceString = Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsReportColumnHeaderHits);
				m_chartsData.WriteLineChart(__xmlwrtr, null, horizAxisTop: false, deleteHorizAxis: false, resourceString, vertAxisRight: false, deleteVertAxis: false, delegate(XmlTextWriter _xmlwrtr)
				{
					WriteGraphDataSeries(_xmlwrtr, strWorksheetName, uniqueUsers: false, iRowNumber, maxRows, ref seriesIndex);
				});
				if (includeUniqueUsers)
				{
					resourceString = Utility.GetResourceString(PolicyResourceManager.Ids.AnalyticsReportColumnHeaderUniqueUsers);
					m_chartsData.WriteLineChart(__xmlwrtr, null, horizAxisTop: false, deleteHorizAxis: true, resourceString, vertAxisRight: true, deleteVertAxis: false, delegate(XmlTextWriter _xmlwrtr)
					{
						WriteGraphDataSeries(_xmlwrtr, strWorksheetName, uniqueUsers: true, iRowNumber, maxRows, ref seriesIndex);
					});
				}
			});
		});
	}

	private static void WriteGraphDataSeries(XmlTextWriter xmlwrtr, string strWorksheetName, bool uniqueUsers, int iRowNumber, int maxRows, ref int seriesIndex)
	{
		string strCellIdSeriesName = ExcelOpenXmlReportGenerator.BuildCellReference(strWorksheetName, (char)(65 + ((!uniqueUsers) ? 1 : 2)), iRowNumber);
		string strRefHorizAxis = ExcelOpenXmlReportGenerator.BuildCellRangeReference(strWorksheetName, 'A', iRowNumber + 1, 1, maxRows);
		string strRefVertAxis = ExcelOpenXmlReportGenerator.BuildCellRangeReference(strWorksheetName, (char)(65 + ((!uniqueUsers) ? 1 : 2)), iRowNumber + 1, 1, maxRows);
		ExcelChartCollection.WriteLineChartSeries(xmlwrtr, strCellIdSeriesName, strRefHorizAxis, strRefVertAxis, ref seriesIndex);
	}

	protected void EndDataPart()
	{
		ExcelOpenXmlReportGenerator.WriteWorksheetFooter(m_xmlwrtrData, delegate(XmlTextWriter xmlwrtr)
		{
			m_mergedCellsData.WriteRelatedDataReferences(xmlwrtr);
			m_linksData.WriteRelatedDataReferences(xmlwrtr);
			m_chartsData.FlushDrawingsAndWriteDrawingReferences(xmlwrtr);
			m_tableRefsData.WriteRelatedDataReferences(xmlwrtr);
		});
		m_xmlwrtrData.Flush();
		CloseDataPart();
	}
}
