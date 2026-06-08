using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.OpenXml;

namespace Microsoft.Office.RecordsManagement.Reporting;

internal sealed class AuditReportGenerator : ExcelOpenXmlReportGenerator
{
	private const string s_strParamKeyDefaultSiteId = "DefaultSiteId";

	private const string s_strParamKeyDefaultDocLocation = "DefaultDocLocation";

	private const string s_strParamKeyDefaultAuditEvent = "DefaultAuditEvent";

	private const string s_strParamKeyDataTableRange = "DataTableRange";

	private const string s_strMaxColumns14 = "11";

	private const string s_strMaxColumn14 = "K";

	private const string s_strMaxColumns = "12";

	private const string s_strMaxColumn = "L";

	private const int maxRows = 10000;

	private static readonly string[] s_rgstrTokenizedPartNames = new string[4] { "/xl/pivotCache/pivotCacheDefinition1.xml", "/xl/pivotTables/pivotTable1.xml", "/xl/tables/table1.xml", "/xl/workbook.xml" };

	private int m_siteCompatibilityLevel;

	private OfficePart m_partData;

	private Stream m_stmData;

	private XmlTextWriter m_xmlwrtrData;

	private int m_cRowsWorksheet1;

	internal string MaxColumns
	{
		get
		{
			if (m_siteCompatibilityLevel >= 15)
			{
				return "12";
			}
			return "11";
		}
	}

	internal string MaxColumn
	{
		get
		{
			if (m_siteCompatibilityLevel >= 15)
			{
				return "L";
			}
			return "K";
		}
	}

	public override int MaxRows => Math.Min(base.MaxRows, 10000);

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
		m_siteCompatibilityLevel = (int)base.Parameters["SiteCompatLevel"];
		m_partData = base.Package.GetPart("/xl/worksheets/sheet2.xml");
		m_stmData = m_partData.GetStream(FileAccess.Write, fForwardOnly: true);
		m_xmlwrtrData = new XmlTextWriter(m_stmData, Encoding.UTF8);
		ExcelOpenXmlReportGenerator.WriteWorksheetHeader(m_xmlwrtrData, delegate(XmlTextWriter xmlwrtr)
		{
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "1", "2", ColumnWidth.Medium);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "3", "10", ColumnWidth.Small);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "11", "11", ColumnWidth.Wide);
			if (m_siteCompatibilityLevel >= 15)
			{
				ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "12", "12", ColumnWidth.Medium);
			}
		});
		string strRowNumber = (++m_cRowsWorksheet1).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, MaxColumns, delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.AuditReportTemplate_SiteUrl, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, base.Parameters["Site Url"].ToString());
		});
		m_cRowsWorksheet1++;
		strRowNumber = (++m_cRowsWorksheet1).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, MaxColumns, delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.AuditReportTemplate_SiteId, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.AuditReportTemplate_ItemId, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.AuditReportTemplate_ItemType, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.AuditReportTemplate_UserId, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.AuditReportTemplate_DocLocation, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.AuditReportTemplate_Occurred, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.AuditReportTemplate_Event, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.AuditReportTemplate_EventName, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.AuditReportTemplate_EventSource, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.AuditReportTemplate_SourceName, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.AuditReportTemplate_EventData, CultureInfo.CurrentUICulture));
			if (m_siteCompatibilityLevel >= 15)
			{
				WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.AuditReportTemplate_AppId, CultureInfo.CurrentUICulture));
			}
		});
	}

	protected override void OnInjectDataRow(string[] rgstrColData)
	{
		if (rgstrColData == null || rgstrColData.Length != 12)
		{
			throw new ArgumentException("rgstrColData");
		}
		if (base.DataRowCount == 1)
		{
			base.Parameters["DefaultSiteId"] = rgstrColData[0];
			base.Parameters["DefaultDocLocation"] = rgstrColData[4];
			base.Parameters["DefaultAuditEvent"] = rgstrColData[6];
		}
		string strRowNumber = (++m_cRowsWorksheet1).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, MaxColumns, delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			for (int i = 0; i < 12; i++)
			{
				string strCellId = c++ + strRowNumber;
				switch (i)
				{
				default:
					WriteCellSimpleStringValue(xmlwrtr, strCellId, rgstrColData[i]);
					break;
				case 5:
					ExcelOpenXmlReportGenerator.WriteCellDateTime(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
					{
						_xmlwrtr.WriteAttributeString("s", "1");
					}, rgstrColData[i]);
					break;
				case 10:
					WriteCellStringValue(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
					{
						_xmlwrtr.WriteAttributeString("s", "2");
					}, rgstrColData[i]);
					break;
				case 11:
					if (m_siteCompatibilityLevel >= 15)
					{
						WriteCellSimpleStringValue(xmlwrtr, strCellId, rgstrColData[i]);
					}
					break;
				}
			}
		});
	}

	protected override void OnReportEnding()
	{
		ExcelOpenXmlReportGenerator.WriteWorksheetFooterWithTable(m_xmlwrtrData, "rId2");
		m_xmlwrtrData.Flush();
		CloseDataPart();
		base.Parameters["DataTableRange"] = string.Format(CultureInfo.InvariantCulture, "$A$3:${0}${1}", new object[2] { MaxColumn, m_cRowsWorksheet1 });
		ReplaceTokensInParts(s_rgstrTokenizedPartNames);
	}
}
