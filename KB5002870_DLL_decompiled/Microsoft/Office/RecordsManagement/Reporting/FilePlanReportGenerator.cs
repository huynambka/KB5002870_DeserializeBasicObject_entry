using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.RecordsManagement.Controls;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.OpenXml;
using Microsoft.Office.Server.OpenXml.Internal.Excel;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Reporting;

internal sealed class FilePlanReportGenerator : ExcelOpenXmlReportGenerator
{
	internal const string s_strParamKeyList = "List";

	private const string s_strParamKeyDataTableRange = "DataTableRange";

	private const string s_strMaxColumnsListMetadata = "3";

	private const string s_strMaxColumnListMetadata = "C";

	private const string s_strMaxColumnsContentTypeSummary = "3";

	private const string s_strMaxColumnContentTypeSummary = "C";

	private const string s_strMaxColumnsRetentionDetails = "3";

	private const string s_strMaxColumnRetentionDetails = "C";

	private const string s_strMaxColumnsFolderDetails = "7";

	private const string s_strMaxColumnFolderDetails = "G";

	private const string TitleRowHeight = "22";

	private const string SectionTitleRowHeight = "18";

	private const string SectionSubtitleRowHeight = "16";

	private SPList m_list;

	private OfficePart m_partData;

	private Stream m_stmData;

	private XmlTextWriter m_xmlwrtrData;

	private ExcelWorksheetHyperlinkCollection m_linksData = new ExcelWorksheetHyperlinkCollection();

	private int m_cRowsWorksheetSummary;

	private string m_strRowNumberContentTypeSummary;

	private int m_cRowsWorksheetRetentionDetails;

	private List<string> m_lstRetentionDetailsTableRefs = new List<string>();

	private int m_cRowsWorksheetFolderDetails;

	private FilePlanReport.RowType m_lastRowType = FilePlanReport.RowType.Invalid;

	private static readonly PolicyResourceManager.Ids[] s_ListMetadataColumnHeaders = new PolicyResourceManager.Ids[16]
	{
		PolicyResourceManager.Ids.IDS_Null,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_Name,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_SiteName,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_Url,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_Description,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_ReportDate,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_CreatedBy,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_FolderCount,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_ItemCount,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_Versioning,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_ContentApproval,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_DraftVisibility,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_RetentionSource,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_RecordsKeeping,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_HasRecords,
		PolicyResourceManager.Ids.FilePlanReport_ListMetadata_HasHolds
	};

	private static readonly PolicyResourceManager.Ids[] s_RetentionDetailsColumnHeaders = new PolicyResourceManager.Ids[3]
	{
		PolicyResourceManager.Ids.FilePlanReportTemplate_Event,
		PolicyResourceManager.Ids.FilePlanReportTemplate_Action,
		PolicyResourceManager.Ids.FilePlanReportTemplate_Recurrence
	};

	private FilePlanReportGenerator()
	{
	}

	public override void Dispose()
	{
		try
		{
			CloseDataPart();
		}
		finally
		{
			base.Dispose();
		}
	}

	protected override void OnReportStarted()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		StartFolderDetailsPart();
		m_list = (SPList)base.Parameters["List"];
	}

	protected override void OnInjectDataRow(string[] rgstrColData)
	{
		if (rgstrColData == null)
		{
			throw new ArgumentException("rgstrColData");
		}
		FilePlanReport.RowType rowType = Utility.EnumParse<FilePlanReport.RowType>(rgstrColData[0]);
		switch (rowType)
		{
		case FilePlanReport.RowType.ListMetadata:
			if (m_lastRowType == FilePlanReport.RowType.FolderDetails)
			{
				EndFolderDetailsPart();
				StartRetentionDetailsPart();
			}
			EndRetentionDetailsPart();
			StartSummaryPart();
			OnInjectListMetadataRow(rgstrColData);
			break;
		case FilePlanReport.RowType.ContentTypeSummaryRow:
			if (m_lastRowType == FilePlanReport.RowType.ListMetadata)
			{
				StartContentTypeSummaryTable();
			}
			OnInjectContentTypeSummaryRow(rgstrColData);
			break;
		case FilePlanReport.RowType.ContentTypeRetentionDetails:
		case FilePlanReport.RowType.FolderRetentionDetails:
			if (m_lastRowType == FilePlanReport.RowType.FolderDetails)
			{
				EndFolderDetailsPart();
				StartRetentionDetailsPart();
			}
			OnInjectRetentionDetailsRow(rowType, rgstrColData);
			break;
		case FilePlanReport.RowType.FolderDetails:
			OnInjectFolderDetailsRow(rgstrColData);
			break;
		}
		m_lastRowType = rowType;
	}

	protected override void OnReportEnding()
	{
		EndSummaryPart();
		ReplaceTokensInParts("/xl/workbook.xml");
	}

	private void OpenDataPart(string strPartName)
	{
		m_partData = base.Package.GetPart(strPartName);
		m_stmData = m_partData.GetStream(FileAccess.Write, fForwardOnly: true);
		m_xmlwrtrData = new XmlTextWriter(m_stmData, Encoding.UTF8);
		m_linksData.Reset(m_partData);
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

	private void StartFolderDetailsPart()
	{
		OpenDataPart("/xl/worksheets/FolderDetails.xml");
		ExcelOpenXmlReportGenerator.WriteWorksheetHeader(m_xmlwrtrData, delegate(XmlTextWriter xmlwrtr)
		{
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "1", ColumnWidth.Medium);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "2", ColumnWidth.Wide);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "3", "4", ColumnWidth.Small);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "5", "7", ColumnWidth.Wide);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "8", "9", ColumnWidth.Small);
		});
		string strRowNumber = (++m_cRowsWorksheetFolderDetails).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "7", delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReportTemplate_Folder));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReportTemplate_Path));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReportTemplate_NumberOfItems));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReportTemplate_UniquePerms));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReportTemplate_RetentionSchedule));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReportTemplate_RoutingRules));
			WriteCellSimpleStringValue(xmlwrtr, c++ + strRowNumber, Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReportTemplate_ContentTypes));
		});
	}

	private void OnInjectFolderDetailsRow(string[] rgstrColData)
	{
		if (rgstrColData == null || rgstrColData.Length < 9)
		{
			throw new ArgumentException("rgstrColData");
		}
		bool fRootFolder = m_lastRowType == FilePlanReport.RowType.Invalid;
		string strRowNumber = (++m_cRowsWorksheetFolderDetails).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "7", delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			for (int i = 1; i < 9; i++)
			{
				string text = c++ + strRowNumber;
				switch ((FilePlanReport.FolderDetailsColumn)i)
				{
				default:
					WriteCellStringValue(xmlwrtr, text, delegate(XmlTextWriter _xmlwrtr)
					{
						_xmlwrtr.WriteAttributeString("s", "5");
					}, rgstrColData[i]);
					break;
				case FilePlanReport.FolderDetailsColumn.Folder:
					WriteCellStringValue(xmlwrtr, text, delegate(XmlTextWriter _xmlwrtr)
					{
						_xmlwrtr.WriteAttributeString("s", "5");
					}, fRootFolder ? string.Empty : rgstrColData[i]);
					break;
				case FilePlanReport.FolderDetailsColumn.Path:
					WriteCellStringValue(xmlwrtr, text, delegate(XmlTextWriter _xmlwrtr)
					{
						_xmlwrtr.WriteAttributeString("s", "5");
					}, rgstrColData[i]);
					i++;
					m_linksData.AddLink(text, rgstrColData[i]);
					break;
				case FilePlanReport.FolderDetailsColumn.NumberOfItems:
					ExcelOpenXmlReportGenerator.WriteCellValue(xmlwrtr, text, delegate(XmlTextWriter _xmlwrtr)
					{
						_xmlwrtr.WriteAttributeString("s", "5");
					}, rgstrColData[i]);
					break;
				case FilePlanReport.FolderDetailsColumn.RetentionSchedule:
				case FilePlanReport.FolderDetailsColumn.RoutingRules:
				case FilePlanReport.FolderDetailsColumn.ContentTypes:
					WriteCellStringValue(xmlwrtr, text, delegate(XmlTextWriter _xmlwrtr)
					{
						_xmlwrtr.WriteAttributeString("s", "2");
					}, rgstrColData[i]);
					break;
				}
			}
		});
	}

	private void EndFolderDetailsPart()
	{
		ExcelOpenXmlReportGenerator.WriteWorksheetFooter(m_xmlwrtrData, delegate(XmlTextWriter xmlwrtr)
		{
			m_linksData.WriteRelatedDataReferences(xmlwrtr);
			ExcelOpenXmlReportGenerator.WriteWorksheetTableReferences(xmlwrtr, "rId1");
		});
		m_xmlwrtrData.Flush();
		CloseDataPart();
		base.Parameters["DataTableRange"] = string.Format(CultureInfo.InvariantCulture, "$A$1:${0}${1}", new object[2] { "G", m_cRowsWorksheetFolderDetails });
		ReplaceTokensInParts("/xl/tables/FolderDetails.xml");
	}

	private void StartSummaryPart()
	{
		OpenDataPart("/xl/worksheets/Summary.xml");
		ExcelOpenXmlReportGenerator.WriteWorksheetHeader(m_xmlwrtrData, delegate(XmlTextWriter xmlwrtr)
		{
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "1", "2", ColumnWidth.Medium);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "3", "3", ColumnWidth.Wide);
		});
	}

	private void OnInjectListMetadataRow(string[] rgstrColData)
	{
		if (rgstrColData == null || rgstrColData.Length < 16)
		{
			throw new ArgumentException("rgstrColData");
		}
		string strRowNumber = (++m_cRowsWorksheetSummary).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRowWithCustomHeight(m_xmlwrtrData, strRowNumber, "3", "22", delegate(XmlTextWriter xmlwrtr)
		{
			int num = 1;
			WriteCellStringValue(xmlwrtr, "A1", delegate(XmlTextWriter _xmlwrtr)
			{
				_xmlwrtr.WriteAttributeString("s", "7");
			}, Utility.GetResourceString(s_ListMetadataColumnHeaders[num], rgstrColData[num]));
		});
		int iCol;
		for (iCol = 2; iCol < 16; iCol++)
		{
			strRowNumber = (++m_cRowsWorksheetSummary).ToString(CultureInfo.InvariantCulture);
			ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "3", delegate(XmlTextWriter xmlwrtr)
			{
				if (string.IsNullOrEmpty(rgstrColData[iCol]))
				{
					FilePlanReport.ListMetadataColumn listMetadataColumn = (FilePlanReport.ListMetadataColumn)iCol;
					if (listMetadataColumn == FilePlanReport.ListMetadataColumn.RecordsKeeping)
					{
						return;
					}
				}
				char c = 'B';
				string strCellId = c++ + strRowNumber;
				WriteCellStringValue(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
				{
					_xmlwrtr.WriteAttributeString("s", "6");
				}, Utility.GetResourceString(s_ListMetadataColumnHeaders[iCol]));
				strCellId = c++ + strRowNumber;
				FilePlanReport.ListMetadataColumn listMetadataColumn2 = (FilePlanReport.ListMetadataColumn)iCol;
				switch (listMetadataColumn2)
				{
				default:
					WriteCellStringValue(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
					{
						_xmlwrtr.WriteAttributeString("s", "5");
					}, rgstrColData[iCol]);
					break;
				case FilePlanReport.ListMetadataColumn.Url:
					WriteCellStringValue(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
					{
						_xmlwrtr.WriteAttributeString("s", "5");
					}, rgstrColData[iCol], bIsUniqueString: true);
					m_linksData.AddLink(strCellId, rgstrColData[iCol]);
					break;
				case FilePlanReport.ListMetadataColumn.ReportDate:
					ExcelOpenXmlReportGenerator.WriteCellDateTime(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
					{
						_xmlwrtr.WriteAttributeString("s", "1");
					}, rgstrColData[iCol]);
					break;
				case FilePlanReport.ListMetadataColumn.FolderCount:
				case FilePlanReport.ListMetadataColumn.ItemCount:
					ExcelOpenXmlReportGenerator.WriteCellValue(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
					{
						_xmlwrtr.WriteAttributeString("s", "5");
					}, rgstrColData[iCol]);
					break;
				case FilePlanReport.ListMetadataColumn.RecordsKeeping:
					WriteCellStringValue(xmlwrtr, strCellId, delegate(XmlTextWriter _xmlwrtr)
					{
						_xmlwrtr.WriteAttributeString("s", "2");
					}, rgstrColData[iCol]);
					break;
				}
				if (listMetadataColumn2 == FilePlanReport.ListMetadataColumn.CreatedBy)
				{
					m_cRowsWorksheetSummary++;
				}
			});
		}
	}

	private void StartContentTypeSummaryTable()
	{
		m_cRowsWorksheetSummary++;
		m_strRowNumberContentTypeSummary = (++m_cRowsWorksheetSummary).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, m_strRowNumberContentTypeSummary, "3", delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			WriteCellSimpleStringValue(xmlwrtr, c++ + m_strRowNumberContentTypeSummary, Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReportTemplate_ContentType));
			WriteCellSimpleStringValue(xmlwrtr, c++ + m_strRowNumberContentTypeSummary, Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReportTemplate_PolicyName));
			WriteCellSimpleStringValue(xmlwrtr, c++ + m_strRowNumberContentTypeSummary, Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReportTemplate_PolicyDesc));
		});
	}

	private void OnInjectContentTypeSummaryRow(string[] rgstrColData)
	{
		if (rgstrColData == null || rgstrColData.Length < 4)
		{
			throw new ArgumentException("rgstrColData");
		}
		string strRowNumber = (++m_cRowsWorksheetSummary).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "3", delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			for (int i = 1; i < 4; i++)
			{
				string strCellId = c++ + strRowNumber;
				WriteCellSimpleStringValue(xmlwrtr, strCellId, rgstrColData[i]);
			}
		});
	}

	private void EndSummaryPart()
	{
		if (m_lastRowType == FilePlanReport.RowType.ListMetadata)
		{
			StartContentTypeSummaryTable();
			m_cRowsWorksheetSummary++;
		}
		ExcelOpenXmlReportGenerator.WriteWorksheetFooter(m_xmlwrtrData, delegate(XmlTextWriter xmlwrtr)
		{
			m_linksData.WriteRelatedDataReferences(xmlwrtr);
			ExcelOpenXmlReportGenerator.WriteWorksheetTableReferences(xmlwrtr, "rId1");
		});
		m_xmlwrtrData.Flush();
		CloseDataPart();
		base.Parameters["DataTableRange"] = string.Format(CultureInfo.InvariantCulture, "$A${0}:${1}${2}", new object[3] { m_strRowNumberContentTypeSummary, "C", m_cRowsWorksheetSummary });
		ReplaceTokensInParts("/xl/tables/Summary.xml");
	}

	private void StartRetentionDetailsPart()
	{
		OpenDataPart("/xl/worksheets/RetentionDetails.xml");
		ExcelOpenXmlReportGenerator.WriteWorksheetHeader(m_xmlwrtrData, delegate(XmlTextWriter xmlwrtr)
		{
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "1", "2", ColumnWidth.Medium);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "3", "3", ColumnWidth.Wide);
			ExcelOpenXmlReportGenerator.WriteWorksheetColumnHeader(xmlwrtr, "4", ColumnWidth.Medium);
		});
	}

	private void OnInjectRetentionDetailsRow(FilePlanReport.RowType rowType, string[] rgstrColData)
	{
		if (rowType != FilePlanReport.RowType.ContentTypeRetentionDetails && rowType != FilePlanReport.RowType.FolderRetentionDetails)
		{
			throw new ArgumentException("rowType");
		}
		if (rgstrColData == null || rgstrColData.Length < 3)
		{
			throw new ArgumentException("rgstrColData");
		}
		string strLocation = rgstrColData[1];
		string strRetentionXml = rgstrColData[2];
		SPContentType ct = ((rowType == FilePlanReport.RowType.ContentTypeRetentionDetails) ? m_list.ContentTypes[strLocation] : null);
		if (m_cRowsWorksheetRetentionDetails > 0)
		{
			m_cRowsWorksheetRetentionDetails++;
		}
		string strRowNumber;
		if (m_lastRowType != rowType)
		{
			strRowNumber = (++m_cRowsWorksheetRetentionDetails).ToString(CultureInfo.InvariantCulture);
			ExcelOpenXmlReportGenerator.WriteWorksheetRowWithCustomHeight(m_xmlwrtrData, strRowNumber, "3", "18", delegate(XmlTextWriter xmlwrtr)
			{
				WriteCellStringValue(xmlwrtr, "A" + strRowNumber, delegate(XmlTextWriter _xmlwrtr)
				{
					_xmlwrtr.WriteAttributeString("s", "8");
				}, Utility.GetResourceString((rowType == FilePlanReport.RowType.FolderRetentionDetails) ? PolicyResourceManager.Ids.FilePlanReport_Schedule_Folder : PolicyResourceManager.Ids.FilePlanReport_Schedule_ContentType));
			});
			m_cRowsWorksheetRetentionDetails++;
		}
		strRowNumber = (++m_cRowsWorksheetRetentionDetails).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRowWithCustomHeight(m_xmlwrtrData, strRowNumber, "3", "16", delegate(XmlTextWriter xmlwrtr)
		{
			WriteCellStringValue(xmlwrtr, "A" + strRowNumber, delegate(XmlTextWriter _xmlwrtr)
			{
				_xmlwrtr.WriteAttributeString("s", "9");
			}, strLocation);
		});
		using DataTable dataTable = StageViewGridControl.GetReportingDataTableForSchedule(m_list, ct, strRetentionXml);
		DataRow[] array = dataTable.Select("ScheduleType = 0");
		DataRow[] array2 = dataTable.Select("ScheduleType = 1");
		bool flag = array != null && array.Length > 0;
		bool flag2 = array2 != null && array2.Length > 0;
		if (flag)
		{
			WriteRetentionDetailsTable(array, flag2 ? PolicyResourceManager.Ids.FilePlanReport_Schedule_ShortTerm : PolicyResourceManager.Ids.FilePlanReport_Schedule_Default);
		}
		if (flag2)
		{
			WriteRetentionDetailsTable(array2, PolicyResourceManager.Ids.FilePlanReport_Schedule_LongTerm);
		}
	}

	private void WriteRetentionDetailsTable(DataRow[] rows, PolicyResourceManager.Ids idsScheduleType)
	{
		if (rows == null || rows.Length == 0)
		{
			return;
		}
		string strRowNumber = (++m_cRowsWorksheetRetentionDetails).ToString(CultureInfo.InvariantCulture);
		ExcelOpenXmlReportGenerator.WriteWorksheetRowWithCustomHeight(m_xmlwrtrData, strRowNumber, "3", "16", delegate(XmlTextWriter xmlwrtr)
		{
			WriteCellStringValue(xmlwrtr, "A" + strRowNumber, delegate(XmlTextWriter _xmlwrtr)
			{
				_xmlwrtr.WriteAttributeString("s", "10");
			}, Utility.GetResourceString(idsScheduleType));
		});
		strRowNumber = (++m_cRowsWorksheetRetentionDetails).ToString(CultureInfo.InvariantCulture);
		string strCellIdTopLeft = "$A$" + strRowNumber;
		WriteRetentionDetailsTableHeader(strRowNumber);
		foreach (DataRow row in rows)
		{
			strRowNumber = (++m_cRowsWorksheetRetentionDetails).ToString(CultureInfo.InvariantCulture);
			XmlTextWriter xmlwrtrData = m_xmlwrtrData;
			string strRowNumber2 = strRowNumber;
			WriteXmlData delWrtCells = delegate(XmlTextWriter xmlwrtr)
			{
				char c = 'A';
				for (int i = 1; i < row.Table.Columns.Count; i++)
				{
					string strCellId = c++ + strRowNumber;
					WriteCellSimpleStringValue(xmlwrtr, strCellId, row[i].ToString());
				}
			};
			ExcelOpenXmlReportGenerator.WriteWorksheetRow(xmlwrtrData, strRowNumber2, "3", delWrtCells);
		}
		string strCellIdBottomRight = "$C$" + strRowNumber;
		AddRetentionDetailsTable(strCellIdTopLeft, strCellIdBottomRight, idsScheduleType == PolicyResourceManager.Ids.FilePlanReport_Schedule_LongTerm);
	}

	private void WriteRetentionDetailsTableHeader(string strRowNumber)
	{
		ExcelOpenXmlReportGenerator.WriteWorksheetRow(m_xmlwrtrData, strRowNumber, "3", delegate(XmlTextWriter xmlwrtr)
		{
			char c = 'A';
			for (int i = 0; i < s_RetentionDetailsColumnHeaders.Length; i++)
			{
				string strCellId = c++ + strRowNumber;
				WriteCellSimpleStringValue(xmlwrtr, strCellId, Utility.GetResourceString(s_RetentionDetailsColumnHeaders[i]));
			}
		});
	}

	private void AddRetentionDetailsTable(string strCellIdTopLeft, string strCellIdBottomRight, bool fAlternateTableColor)
	{
		string strRelId;
		using OfficePart officePart = m_partData.AddRelatedPart(ExcelPackage.TableXmlPartType, ExcelPackage.TableXmlContentType, out strRelId);
		m_lstRetentionDetailsTableRefs.Add(strRelId);
		string text = (m_lstRetentionDetailsTableRefs.Count + 2).ToString(CultureInfo.InvariantCulture);
		string value = strCellIdTopLeft + ":" + strCellIdBottomRight;
		using Stream w = officePart.GetStream(FileAccess.Write, fForwardOnly: true);
		using XmlTextWriter xmlTextWriter = new XmlTextWriter(w, Encoding.UTF8);
		string value2 = "RetentionDetails" + text;
		xmlTextWriter.WriteStartDocument(standalone: true);
		xmlTextWriter.WriteStartElement("table", ExcelPackage.SpreadsheetMLNS);
		xmlTextWriter.WriteAttributeString("id", text);
		xmlTextWriter.WriteAttributeString("name", value2);
		xmlTextWriter.WriteAttributeString("displayName", value2);
		xmlTextWriter.WriteAttributeString("ref", value);
		xmlTextWriter.WriteAttributeString("totalsRowShown", "0");
		xmlTextWriter.WriteStartElement("autoFilter");
		xmlTextWriter.WriteAttributeString("ref", value);
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteStartElement("tableColumns");
		xmlTextWriter.WriteAttributeString("count", s_RetentionDetailsColumnHeaders.Length.ToString(CultureInfo.InvariantCulture));
		for (int i = 0; i < s_RetentionDetailsColumnHeaders.Length; i++)
		{
			xmlTextWriter.WriteStartElement("tableColumn");
			xmlTextWriter.WriteAttributeString("id", (i + 1).ToString(CultureInfo.InvariantCulture));
			xmlTextWriter.WriteAttributeString("name", Utility.GetResourceString(s_RetentionDetailsColumnHeaders[i]));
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

	private void EndRetentionDetailsPart()
	{
		ExcelOpenXmlReportGenerator.WriteWorksheetFooter(m_xmlwrtrData, delegate(XmlTextWriter xmlwrtr)
		{
			ExcelOpenXmlReportGenerator.WriteWorksheetTableReferences(xmlwrtr, m_lstRetentionDetailsTableRefs);
		});
		m_xmlwrtrData.Flush();
		CloseDataPart();
	}
}
