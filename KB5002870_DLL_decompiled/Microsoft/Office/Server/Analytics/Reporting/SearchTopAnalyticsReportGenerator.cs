using System;
using System.Globalization;
using System.Xml;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.Reporting;
using Microsoft.Office.Server.OpenXml;
using Microsoft.Office.Server.Search.Analytics;

namespace Microsoft.Office.Server.Analytics.Reporting;

internal sealed class SearchTopAnalyticsReportGenerator : AnalyticsReportGenerator
{
	private static readonly PolicyResourceManager.Ids[][] s_DataColumnHeaders = new PolicyResourceManager.Ids[4][]
	{
		new PolicyResourceManager.Ids[4]
		{
			PolicyResourceManager.Ids.SearchTopAnalyticsReportColumnHeaderScope,
			PolicyResourceManager.Ids.SearchTopAnalyticsReportColumnHeaderQuery,
			PolicyResourceManager.Ids.SearchTopAnalyticsReportColumnHeaderTotalQueries,
			PolicyResourceManager.Ids.SearchTopAnalyticsReportColumnHeaderPercentageOverall
		},
		new PolicyResourceManager.Ids[4]
		{
			PolicyResourceManager.Ids.SearchTopAnalyticsReportColumnHeaderScope,
			PolicyResourceManager.Ids.SearchTopAnalyticsReportColumnHeaderQuery,
			PolicyResourceManager.Ids.SearchTopAnalyticsReportColumnHeaderTotalQueries,
			PolicyResourceManager.Ids.SearchTopAnalyticsReportColumnHeaderPercentageNoClickThrough
		},
		new PolicyResourceManager.Ids[4]
		{
			PolicyResourceManager.Ids.SearchTopAnalyticsReportColumnHeaderScope,
			PolicyResourceManager.Ids.SearchTopAnalyticsReportColumnHeaderQuery,
			PolicyResourceManager.Ids.SearchTopAnalyticsReportColumnHeaderTotalQueries,
			PolicyResourceManager.Ids.SearchTopAnalyticsReportColumnHeaderPercentageNoResults
		},
		new PolicyResourceManager.Ids[9]
		{
			PolicyResourceManager.Ids.SearchTopAnalyticsReportColumnHeaderScope,
			PolicyResourceManager.Ids.SearchBestBetReportColumnHeaderRuleName,
			PolicyResourceManager.Ids.SearchBestBetReportColumnHeaderRuleOwner,
			PolicyResourceManager.Ids.SearchBestBetReportColumnHeaderRuleOwnerType,
			PolicyResourceManager.Ids.SearchBestBetReportColumnHeaderRuleTerms,
			PolicyResourceManager.Ids.SearchBestBetReportColumnHeaderRuleFired,
			PolicyResourceManager.Ids.SearchBestBetReportColumnHeaderBestBetUrl,
			PolicyResourceManager.Ids.SearchBestBetReportColumnHeaderBestBetClicks,
			PolicyResourceManager.Ids.SearchBestBetReportColumnHeaderBestBetClickThrough
		}
	};

	private SearchTopAnalyticsReportGenerator()
	{
	}

	protected override void OnInjectDataRow(string[] rgstrColData)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (rgstrColData == null || rgstrColData.Length < 8)
		{
			throw new ArgumentException("rgstrColData");
		}
		string value = rgstrColData[0];
		AddDataPart(out var relId);
		m_xmlwrtrWorkbook.WriteStartElement("sheet");
		m_xmlwrtrWorkbook.WriteAttributeString("name", value);
		m_xmlwrtrWorkbook.WriteAttributeString("sheetId", m_cDataParts.ToString(CultureInfo.InvariantCulture));
		m_xmlwrtrWorkbook.WriteAttributeString("id", OfficePackage.OfficeRelationshipsNS, relId);
		m_xmlwrtrWorkbook.WriteEndElement();
		StartDataPart(rgstrColData, out var reportType);
		m_cRowsWorksheet += 2;
		GenerateTable(reportType, s_DataColumnHeaders[reportType - 1], rgstrColData, 8, int.Parse(rgstrColData[7], CultureInfo.InvariantCulture));
		EndDataPart();
	}

	private void StartDataPart(string[] rgstrColData, out SearchReportTypeId reportType)
	{
		reportType = (SearchReportTypeId)int.Parse(rgstrColData[2], CultureInfo.InvariantCulture);
		DetermineMaxColumns(reportType, out var _, out var cDataCols);
		ExcelOpenXmlReportGenerator.WriteWorksheetHeader(m_xmlwrtrData, disableGridLines: true, delegate(XmlTextWriter xmlwrtr)
		{
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "1", ColumnWidth.XSmall);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "2", ColumnWidth.Medium);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "3", cDataCols.ToString(CultureInfo.InvariantCulture), ColumnWidth.XSmall);
		});
		WriteHeaderRow(cDataCols, "7", rgstrColData[1]);
		string strRef = WriteHeaderRow(cDataCols, "8", rgstrColData[5]);
		string text = rgstrColData[6];
		if (!string.IsNullOrEmpty(text))
		{
			m_linksData.AddLink(strRef, text);
		}
		string text2 = rgstrColData[3];
		if (!string.IsNullOrEmpty(text2))
		{
			strRef = WriteHeaderRow(cDataCols, "2", text2, 2);
			text = rgstrColData[4];
			if (!string.IsNullOrEmpty(text))
			{
				m_linksData.AddLink(strRef, text);
			}
		}
	}

	internal static int DetermineMaxColumns(SearchReportTypeId reportType, bool includeUrlCols)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		DetermineMaxColumns(reportType, out var isBestBetReport, out var cDataCols);
		if (isBestBetReport && includeUrlCols)
		{
			return cDataCols + 3;
		}
		return cDataCols;
	}

	private static void DetermineMaxColumns(SearchReportTypeId reportType, out bool isBestBetReport, out int cDataCols)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		PolicyResourceManager.Ids[] array = s_DataColumnHeaders[reportType - 1];
		isBestBetReport = (int)reportType == 4;
		cDataCols = array.Length;
	}

	private void GenerateTable(SearchReportTypeId reportType, PolicyResourceManager.Ids[] columnHeaders, string[] rgstrColData, int dataIdx, int cQueryData)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		DetermineMaxColumns(reportType, out var isBestBetReport, out var cDataCols);
		string text = cDataCols.ToString(CultureInfo.InvariantCulture);
		string text2 = ((char)(65 + cDataCols - 1)).ToString(CultureInfo.InvariantCulture);
		string strRowNumber = (++m_cRowsWorksheet).ToString(CultureInfo.InvariantCulture);
		string strCellIdTopLeft = "A" + strRowNumber;
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, text, delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			PolicyResourceManager.Ids[] array = columnHeaders;
			foreach (PolicyResourceManager.Ids ids in array)
			{
				WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(ids));
			}
		});
		if (cQueryData == 0)
		{
			strRowNumber = (++m_cRowsWorksheet).ToString(CultureInfo.InvariantCulture);
		}
		else
		{
			for (int num = 0; num < cQueryData; num++)
			{
				strRowNumber = (++m_cRowsWorksheet).ToString(CultureInfo.InvariantCulture);
				if (isBestBetReport)
				{
					WriteBestBetReportRow(strRowNumber, text, rgstrColData, ref dataIdx);
				}
				else
				{
					WriteQueryReportRow(strRowNumber, text, rgstrColData, ref dataIdx);
				}
			}
		}
		string strCellIdBottomRight = text2 + strRowNumber;
		string strTableName = ((object)reportType).ToString() + m_cDataParts.ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.AddTable(m_partData, m_tableRefsData, strTableName, columnHeaders, strCellIdTopLeft, strCellIdBottomRight, fAlternateTableColor: true);
	}

	private void WriteQueryReportRow(string strRowNumber, string strMaxCols, string[] rgstrColData, ref int _dataIdx)
	{
		int dataIdx = _dataIdx;
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, strMaxCols, delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, rgstrColData[dataIdx++]);
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, rgstrColData[dataIdx++]);
			ExcelOpenXmlReportGenerator.WriteCellValue(xmlwrtr, c++ + strRowNumber, null, rgstrColData[dataIdx++]);
			ExcelOpenXmlReportGenerator.WriteCellValue(xmlwrtr, c++ + strRowNumber, null, rgstrColData[dataIdx++]);
		});
		_dataIdx = dataIdx;
	}

	private void WriteBestBetReportRow(string strRowNumber, string strMaxCols, string[] rgstrColData, ref int _dataIdx)
	{
		int dataIdx = _dataIdx;
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, strMaxCols, delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, rgstrColData[dataIdx++]);
			string text = c++ + strRowNumber;
			WriteCellSimpleStringValue(xmlwrtr, text, rgstrColData[dataIdx++]);
			string text2 = rgstrColData[dataIdx++];
			if (!string.IsNullOrEmpty(text2))
			{
				m_linksData.AddLink(text, text2);
			}
			text = c++ + strRowNumber;
			WriteCellSimpleStringValue(xmlwrtr, text, rgstrColData[dataIdx++]);
			text2 = rgstrColData[dataIdx++];
			if (!string.IsNullOrEmpty(text2))
			{
				m_linksData.AddLink(text, text2);
			}
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, rgstrColData[dataIdx++]);
			ExcelOpenXmlReportGenerator.WriteCellValue(xmlwrtr, c++ + strRowNumber, null, rgstrColData[dataIdx++]);
			ExcelOpenXmlReportGenerator.WriteCellValue(xmlwrtr, c++ + strRowNumber, null, rgstrColData[dataIdx++]);
			text = c++ + strRowNumber;
			WriteCellSimpleStringValue(xmlwrtr, text, rgstrColData[dataIdx++]);
			text2 = rgstrColData[dataIdx++];
			if (!string.IsNullOrEmpty(text2))
			{
				m_linksData.AddLink(text, text2);
			}
			ExcelOpenXmlReportGenerator.WriteCellValue(xmlwrtr, c++ + strRowNumber, null, rgstrColData[dataIdx++]);
			ExcelOpenXmlReportGenerator.WriteCellValue(xmlwrtr, c++ + strRowNumber, null, rgstrColData[dataIdx++]);
		});
		_dataIdx = dataIdx;
	}
}
