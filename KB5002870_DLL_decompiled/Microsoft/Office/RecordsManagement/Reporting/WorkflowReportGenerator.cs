using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.OpenXml;

namespace Microsoft.Office.RecordsManagement.Reporting;

internal sealed class WorkflowReportGenerator : ExcelOpenXmlReportGenerator
{
	private const string s_strParamKeyDefaultWorkflowInstanceId = "DefaultWorkflowInstanceId";

	private const string s_strParamKeyDefaultEvent = "DefaultEvent";

	private const string s_strParamKeyDefaultGroup = "DefaultGroup";

	private const string s_strParamKeyDataTableRange = "DataTableRange";

	private const string s_strMaxColumns = "13";

	private const string s_strMaxColumn = "M";

	private static readonly string[] s_rgstrTokenizedPartNames = new string[4] { "/xl/pivotCache/pivotCacheDefinition1.xml", "/xl/pivotTables/pivotTable1.xml", "/xl/tables/table1.xml", "/xl/workbook.xml" };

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
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "1", "4", ColumnWidth.Medium);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "5", "12", ColumnWidth.Small);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "13", "13", ColumnWidth.Wide);
		});
		string strRowNumber = (++m_cRowsWorksheet1).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "13", delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.WorkflowReportTemplate_WorkflowInstance, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.WorkflowReportTemplate_WorkflowAssociation, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.WorkflowReportTemplate_WorkflowTemplate, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.WorkflowReportTemplate_List, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.WorkflowReportTemplate_Item, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.WorkflowReportTemplate_User, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.WorkflowReportTemplate_Occurred, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.WorkflowReportTemplate_Event, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.WorkflowReportTemplate_Group, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.WorkflowReportTemplate_Outcome, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.WorkflowReportTemplate_Duration, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.WorkflowReportTemplate_Description, CultureInfo.CurrentUICulture));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, PolicyResourceManager.GetString(PolicyResourceManager.Ids.WorkflowReportTemplate_Other, CultureInfo.CurrentUICulture));
		});
	}

	protected override void OnInjectDataRow(string[] rgstrColData)
	{
		if (rgstrColData == null || rgstrColData.Length != 13)
		{
			throw new ArgumentException("rgstrColData");
		}
		if (base.DataRowCount == 1)
		{
			base.Parameters["DefaultWorkflowInstanceId"] = rgstrColData[0];
			base.Parameters["DefaultGroup"] = rgstrColData[8];
			base.Parameters["DefaultEvent"] = rgstrColData[7];
		}
		string strRowNumber = (++m_cRowsWorksheet1).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "13", delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			for (int i = 0; i < 13; i++)
			{
				string strCellId = c++ + strRowNumber;
				switch (i)
				{
				default:
					WriteCellSimpleStringValue(xmlwrtr, strCellId, rgstrColData[i]);
					break;
				case 6:
					ExcelOpenXmlReportGenerator.WriteCellDateTime(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
					{
						_xmlwrtr.WriteAttributeString("s", "1");
					}, rgstrColData[i]);
					break;
				case 8:
				case 10:
					ExcelOpenXmlReportGenerator.WriteCellValue(xmlwrtr, strCellId, null, rgstrColData[i]);
					break;
				case 12:
					WriteCellStringValue(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
					{
						_xmlwrtr.WriteAttributeString("s", "2");
					}, rgstrColData[i]);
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
		base.Parameters["DataTableRange"] = string.Format(CultureInfo.InvariantCulture, "$A$1:${0}${1}", new object[2] { "M", m_cRowsWorksheet1 });
		ReplaceTokensInParts(s_rgstrTokenizedPartNames);
	}
}
