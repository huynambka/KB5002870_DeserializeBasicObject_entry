using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.Reporting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.OpenXml;

namespace Microsoft.Office.RecordsManagement.Holds;

internal sealed class HoldReportGenerator : ExcelOpenXmlReportGenerator
{
	internal const string s_strParamKeyHoldName = "HoldName";

	internal const string s_strParamKeyHoldDesc = "HoldDesc";

	internal const string s_strParamKeyHoldMngr = "HoldManager";

	internal const string s_strParamKeyHoldCount = "HoldCount";

	internal const string s_strParamKeyDiscoveryQueries = "HoldDiscoveryQueries";

	internal const string s_strParamKeyRptDate = "RptDate";

	private const string s_strParamKeyDataTableRange = "DataTableRange";

	private const string s_strMaxColumns = "2";

	private const string s_strMaxColumn = "B";

	private static readonly string[] s_rgstrTokenizedPartNames = new string[2] { "/xl/tables/table1.xml", "/xl/workbook.xml" };

	private OfficePart m_partData;

	private Stream m_stmData;

	private XmlTextWriter m_xmlwrtrData;

	private int m_cRowsWorksheet1;

	public override void Dispose()
	{
		CloseDataPart();
		base.Dispose();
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

	protected override void OnReportStarted()
	{
		m_partData = base.Package.GetPart("/xl/worksheets/sheet2.xml");
		m_stmData = m_partData.GetStream(FileAccess.Write, fForwardOnly: true);
		m_xmlwrtrData = new XmlTextWriter(m_stmData, Encoding.UTF8);
		ExcelOpenXmlReportGenerator.WriteWorksheetHeader(m_xmlwrtrData, delegate(XmlTextWriter xmlwrtr)
		{
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "1", ColumnWidth.Small);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "2", ColumnWidth.Url);
		});
		string strRowNumber = (++m_cRowsWorksheet1).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "2", delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.HoldReportTemplate_ItemsOnHold_Title));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.HoldReportTemplate_ItemsOnHold_Url));
		});
	}

	protected override void OnInjectDataRow(string[] rgstrColData)
	{
		if (rgstrColData == null || rgstrColData.Length != 2)
		{
			throw new ArgumentException("rgstrColData");
		}
		string strRowNumber = (++m_cRowsWorksheet1).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "2", delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			for (int i = 0; i < 2; i++)
			{
				string strCellId = c++ + strRowNumber;
				if (i != 1)
				{
					WriteCellSimpleStringValue(xmlwrtr, strCellId, rgstrColData[i]);
				}
				else
				{
					WriteCellStringValue(xmlwrtr, strCellId, null, rgstrColData[i], bIsUniqueString: true);
				}
			}
		});
	}

	protected override void OnReportEnding()
	{
		ExcelOpenXmlReportGenerator.WriteWorksheetFooterWithTable(m_xmlwrtrData, "rId2");
		m_xmlwrtrData.Flush();
		CloseDataPart();
		WriteSummaryPart();
		base.Parameters["DataTableRange"] = string.Format(CultureInfo.InvariantCulture, "$A$1:${0}${1}", new object[2] { "B", m_cRowsWorksheet1 });
		ReplaceTokensInParts(s_rgstrTokenizedPartNames);
	}

	private void WriteSummaryPart()
	{
		int num = 0;
		m_partData = base.Package.GetPart("/xl/worksheets/sheet1.xml");
		m_stmData = m_partData.GetStream(FileAccess.Write, fForwardOnly: true);
		m_xmlwrtrData = new XmlTextWriter(m_stmData, Encoding.UTF8);
		ExcelOpenXmlReportGenerator.WriteWorksheetHeader(m_xmlwrtrData, delegate(XmlTextWriter xmlwrtr)
		{
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "1", "2", ColumnWidth.Small);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "4", ColumnWidth.Small);
		});
		int num2 = ++num;
		string strRowNumber = num2.ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "2", delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.HoldReportTemplate_ReportFor));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, (string)base.Parameters["HoldName"]);
		});
		int num3 = ++num;
		strRowNumber = num3.ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "2", delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.HoldReportTemplate_HoldDescription));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, (string)base.Parameters["HoldDesc"]);
		});
		int num4 = ++num;
		strRowNumber = num4.ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "2", delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.HoldReportTemplate_ManagedBy));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, (string)base.Parameters["HoldManager"]);
		});
		int num5 = ++num;
		strRowNumber = num5.ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "2", delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.HoldReportTemplate_ManagedItems));
			string strCellId = c++ + strRowNumber;
			ExcelOpenXmlReportGenerator.WriteCellValue(xmlwrtr, strCellId, null, (m_cRowsWorksheet1 - 1).ToString(CultureInfo.InvariantCulture));
		});
		int num6 = ++num;
		strRowNumber = num6.ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "2", delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.HoldReportTemplate_ReportDate));
			string strCellId = c++ + strRowNumber;
			ExcelOpenXmlReportGenerator.WriteCellDateTime(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
			{
				_xmlwrtr.WriteAttributeString("s", "1");
			}, (string)base.Parameters["RptDate"]);
		});
		if (!string.IsNullOrEmpty((string)base.Parameters["HoldDiscoveryQueries"]))
		{
			SearchQueries searchQueries = new SearchQueries();
			try
			{
				searchQueries.DeserializeSearchQueries((string)base.Parameters["HoldDiscoveryQueries"]);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946745702u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to Deserialize Search Queries. Exception : {0}", ex.Message);
			}
			if (searchQueries.QueryList != null && searchQueries.QueryList.Count > 0)
			{
				int num7 = ++num;
				strRowNumber = num7.ToString(CultureInfo.InvariantCulture);
				ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "2", delegate
				{
				});
				int num8 = ++num;
				strRowNumber = num8.ToString(CultureInfo.InvariantCulture);
				ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "2", delegate(XmlTextWriter xmlwrtr)
				{
					char c = 'A';
					WriteCellSimpleStringValue(xmlwrtr, c + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.HoldDiscoveryQueriesFieldName));
					c = (char)(c + 1);
					WriteCellSimpleStringValue(xmlwrtr, c + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.HoldReportDiscoverySiteFieldName));
					c = (char)(c + 1);
					WriteCellSimpleStringValue(xmlwrtr, c + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.HoldReportDiscoveryQueryFieldName));
					c = (char)(c + 1);
					WriteCellSimpleStringValue(xmlwrtr, c + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.HoldReportDiscoveryCompletedDateFieldName));
					ULS.SendTraceTag(1650669413u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Discovery search queries headers written to the hold report");
				});
				foreach (SearchInfo query in searchQueries.QueryList)
				{
					int num9 = ++num;
					strRowNumber = num9.ToString(CultureInfo.InvariantCulture);
					XmlTextWriter xmlwrtrData = m_xmlwrtrData;
					string strRowNumber2 = strRowNumber;
					WriteXmlData delWrtCells = delegate(XmlTextWriter xmlwrtr)
					{
						char c = 'A';
						c = (char)(c + 1);
						string strCellId = c + strRowNumber;
						if (query != null)
						{
							WriteCellSimpleStringValue(xmlwrtr, strCellId, query.ContextUrl);
							c = (char)(c + 1);
							strCellId = c + strRowNumber;
							WriteCellSimpleStringValue(xmlwrtr, strCellId, query.Query);
							c = (char)(c + 1);
							strCellId = c + strRowNumber;
							ExcelOpenXmlReportGenerator.WriteCellDateTime(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
							{
								_xmlwrtr.WriteAttributeString("s", "1");
							}, query.DatePerfomed);
						}
					};
					ExcelOpenXmlReportGenerator.WriteWorksheetRow(xmlwrtrData, strRowNumber2, "2", delWrtCells);
				}
			}
		}
		ExcelOpenXmlReportGenerator.WriteWorksheetFooter(m_xmlwrtrData, null);
		m_xmlwrtrData.Flush();
		CloseDataPart();
		ULS.SendTraceTag(1650669414u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Hold Reports : Write Summary part complete.");
	}
}
