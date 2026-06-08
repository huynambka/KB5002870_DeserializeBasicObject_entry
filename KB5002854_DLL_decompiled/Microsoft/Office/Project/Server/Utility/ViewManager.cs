using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.Utility;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ViewManager
{
	public ViewConstants.ViewType ViewType { get; set; }

	public string ViewName { get; set; }

	public Guid? TableUID { get; set; }

	public Guid GanttSchemeUID { get; set; }

	public Guid GroupSchemeUID { get; set; }

	public int DividerPosition { get; set; }

	public int ViewOutlineLevel { get; set; }

	public string FilterBy { get; set; }

	public string SelectedFilterId { get; set; }

	public bool FilterByRBS { get; set; }

	public string GroupBy0 { get; set; }

	public string GroupBy1 { get; set; }

	public string GroupBy2 { get; set; }

	public string SortBy { get; set; }

	public int SortByOrder { get; set; }

	public IEnumerable<PWAViewReportField> Fields { get; set; }

	public string FilterXml { get; set; }

	public int NumCustomFields { get; set; }

	public Guid TimeStampUID { get; set; }

	protected PWAViewReportsDataSet ViewReportDS { get; set; }

	public Guid ViewUID { get; set; }

	public int DefaultLayout { get; set; }

	public ViewManager()
	{
		FilterXml = string.Empty;
	}

	protected string GetSQLNameFromGuid(string fieldGuid)
	{
		if (PSUtility.TryParseGuid(fieldGuid, out var guid))
		{
			foreach (PWAViewReportField field in Fields)
			{
				if (field.FieldUID == guid)
				{
					return field.SQLName;
				}
			}
		}
		return "";
	}

	public virtual bool InitViewReportInfo(PWAViewReportsDataSet viewReportDS, Guid viewUID, int lcid, bool normalizeCustomFieldNames)
	{
		if (viewReportDS == null || viewReportDS.ViewReportFields == null || viewReportDS.ViewReportFields.Rows == null || viewReportDS.ViewReports == null || viewReportDS.ViewReports.Count < 1 || viewReportDS.ViewReports[0] == null)
		{
			ULS.SendTraceTag(2482696u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "InitViewReportInfo ViewUid:{0} is not found.", viewUID);
			return false;
		}
		FilterByRBS = viewReportDS.ViewReports[0].WVIEW_FILTER_BY_RBS != 0;
		ViewReportDS = viewReportDS;
		ViewUID = viewUID;
		Fields = new List<PWAViewReportField>(viewReportDS.ViewReportFields.Rows.Count);
		if (!viewReportDS.ViewReports[0].IsWVIEW_FILTERNull())
		{
			FilterXml = viewReportDS.ViewReports[0].WVIEW_FILTER;
		}
		else
		{
			FilterXml = string.Empty;
		}
		Fields = viewReportDS.ViewReportFields.Rows.OfType<PWAViewReportsDataSet.ViewReportFieldsRow>().Select(delegate(PWAViewReportsDataSet.ViewReportFieldsRow row)
		{
			PWAViewReportField pWAViewReportField = new PWAViewReportField
			{
				IsCustomField = row.WFIELD_IS_CUSTOM_FIELD,
				IsFormula = row.WFIELD_IS_FORMULA,
				FieldUID = row.WFIELD_UID,
				AutoSize = row.WVIEW_FIELD_AUTOSIZE,
				ConvType = row.WFIELD_TEXTCONV_TYPE,
				Name = row.CONV_STRING,
				Order = row.WVIEW_FIELD_ORDER,
				SQLName = row.WFIELD_NAME_SQL,
				Width = row.WVIEW_FIELD_WIDTH,
				Group = row.WFIELD_GROUP,
				Label = ((viewReportDS.ViewReportFields.Columns.Contains("WVIEW_FIELD_CUSTOM_LABEL") && !row.IsNull("WVIEW_FIELD_CUSTOM_LABEL") && !string.IsNullOrEmpty((string)row["WVIEW_FIELD_CUSTOM_LABEL"])) ? ((string)row["WVIEW_FIELD_CUSTOM_LABEL"]) : null),
				IsReadOnly = (viewReportDS.ViewReportFields.Columns.Contains("WVIEW_FIELD_IS_READ_ONLY") && !row.IsNull("WVIEW_FIELD_IS_READ_ONLY") && (byte)row["WVIEW_FIELD_IS_READ_ONLY"] != 0),
				IsHidden = (viewReportDS.ViewReportFields.Columns.Contains("WVIEW_FIELD_IS_HIDDEN") && !row.IsNull("WVIEW_FIELD_IS_HIDDEN") && (bool)row["WVIEW_FIELD_IS_HIDDEN"])
			};
			if (pWAViewReportField.SQLName.Equals("PROJ_TYPE_NAME", StringComparison.Ordinal))
			{
				pWAViewReportField.SQLName = "PROJ_TYPE";
				pWAViewReportField.ConvType = 47;
			}
			else if (pWAViewReportField.SQLName.Equals("RES_TYPE_NAME", StringComparison.Ordinal))
			{
				pWAViewReportField.SQLName = "RES_TYPE";
				pWAViewReportField.ConvType = 43;
			}
			if (pWAViewReportField.IsCustomField > 0)
			{
				pWAViewReportField.SQLName = (normalizeCustomFieldNames ? "" : "@") + pWAViewReportField.FieldUID.ToString(string.Empty, CultureInfo.InvariantCulture);
				NumCustomFields++;
			}
			if (viewReportDS.ViewReportFields.Columns.Contains("WTABLE_UID") && !row.IsNull("WTABLE_UID"))
			{
				pWAViewReportField.TableUID = (Guid)row["WTABLE_UID"];
			}
			return pWAViewReportField;
		}).ToArray();
		ViewType = (ViewConstants.ViewType)viewReportDS.ViewReports[0].WVIEW_TYPE;
		if (ViewType == ViewConstants.ViewType.PROJECT)
		{
			TableUID = viewReportDS.ViewReports[0].WTABLE_UID;
		}
		DividerPosition = viewReportDS.ViewReports[0].WVIEW_SPLITTER_POS;
		GanttSchemeUID = viewReportDS.ViewReports[0].WGANTT_SCHEME_UID;
		GroupSchemeUID = viewReportDS.ViewReports[0].WGROUP_SCHEME_UID;
		ViewOutlineLevel = viewReportDS.ViewReports[0].WVIEW_OUTLINE_LEVEL;
		TimeStampUID = viewReportDS.ViewReports[0].WVIEW_TIMESTAMP;
		ViewName = viewReportDS.ViewReports[0].WVIEW_NAME;
		DefaultLayout = (viewReportDS.ViewReports.Columns.Contains("WVIEW_DEFAULT_LAYOUT") ? viewReportDS.ViewReports[0].WVIEW_DEFAULT_LAYOUT : 0);
		if (!viewReportDS.ViewReports[0].IsWVIEW_GROUPING_SORTING_PARAMSNull())
		{
			string wVIEW_GROUPING_SORTING_PARAMS = viewReportDS.ViewReports[0].WVIEW_GROUPING_SORTING_PARAMS;
			if (!string.IsNullOrEmpty(wVIEW_GROUPING_SORTING_PARAMS))
			{
				XmlDocument xmlDocument = new XmlDocument();
				using XmlReader reader = XmlReader.Create(new StringReader(wVIEW_GROUPING_SORTING_PARAMS));
				xmlDocument.Load(reader);
				GroupBy0 = GetSQLNameFromGuid(xmlDocument.SelectSingleNode("VIEW/GRPBY0").InnerText);
				GroupBy1 = GetSQLNameFromGuid(xmlDocument.SelectSingleNode("VIEW/GRPBY1").InnerText);
				GroupBy2 = GetSQLNameFromGuid(xmlDocument.SelectSingleNode("VIEW/GRPBY2").InnerText);
				SortBy = GetSQLNameFromGuid(xmlDocument.SelectSingleNode("VIEW/SORTBY").InnerText);
				SortByOrder = Convert.ToInt32(xmlDocument.SelectSingleNode("VIEW/SORTBYORDER").InnerText, CultureInfo.InvariantCulture);
			}
			else
			{
				GroupBy0 = "";
				GroupBy1 = "";
				GroupBy2 = "";
				SortBy = "";
				SortByOrder = 0;
			}
		}
		return true;
	}

	public Filter CreateFilterObject()
	{
		string MainTableName;
		string CFTableName;
		return CreateFilterObject(out MainTableName, out CFTableName);
	}

	public Filter CreateFilterObject(out string MainTableName, out string CFTableName)
	{
		MainTableName = "";
		CFTableName = "";
		if (Fields == null)
		{
			return null;
		}
		switch (ViewType)
		{
		case ViewConstants.ViewType.PORTFOLIO:
		case ViewConstants.ViewType.ANALYSIS:
		case ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION:
			MainTableName = "ProjectSummaries";
			CFTableName = "ProjectSummaryCustomFields";
			break;
		case ViewConstants.ViewType.PROJECT:
			if (TableUID == new Guid("{EBAD93E7-2149-410D-9A39-A8680738329D}"))
			{
				MainTableName = "Task";
				CFTableName = "TaskCustomFields";
			}
			else if (TableUID == new Guid("{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}"))
			{
				MainTableName = "Assignment";
				CFTableName = "AssignmentCustomFields";
			}
			else if (TableUID == new Guid("{C8C72436-F730-4443-B82B-52341ABFF84C}"))
			{
				MainTableName = "ProjectResource";
				CFTableName = "ProjectResourceCustomFields";
			}
			break;
		case ViewConstants.ViewType.RESCENTER:
		case ViewConstants.ViewType.BUILDTEAM:
			MainTableName = "Resources";
			CFTableName = "ResourceCustomFields";
			break;
		case ViewConstants.ViewType.RESOURCEASSN:
		case ViewConstants.ViewType.RESTEAM:
			MainTableName = "ResourceAssignment";
			CFTableName = "ResourceAssignmentCustomFields";
			break;
		case ViewConstants.ViewType.RESPLAN:
			MainTableName = "PlanResources";
			CFTableName = "PlanAssignmentCustomFields";
			break;
		case ViewConstants.ViewType.TIMESHEET:
			MainTableName = "Lines";
			CFTableName = "CustomFields";
			break;
		case ViewConstants.ViewType.MYWORK:
			MainTableName = "Assignment";
			CFTableName = "AssignmentCustomFields";
			break;
		case ViewConstants.ViewType.ENGAGEMENT:
		case ViewConstants.ViewType.PROJECTENGAGEMENT:
			MainTableName = "Engagements";
			break;
		default:
			return null;
		}
		Filter filter = null;
		if (!FilterUtil.TryCreateFilterFromXml(FilterXml, out filter))
		{
			ULS.SendTraceTag(22381510u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "CreateFilterObject: Could not create filter for viewUid {0}. Proceeding with empty filter.", ViewUID);
			filter = new Filter();
		}
		filter.FilterTableName = MainTableName;
		filter.FilterViewUID = ViewUID;
		foreach (PWAViewReportField field in Fields)
		{
			if (field.IsCustomField != -1)
			{
				if (field.IsCustomField > 0)
				{
					filter.Fields.Add(new Filter.CustomField(CFTableName, field.FieldUID, FilterUtil.GetFilterPropTypeFromTextConvType(field.ConvType)));
				}
				else if (field.SQLName.Length > 0)
				{
					filter.Fields.Add(new Filter.Field(MainTableName, field.SQLName));
				}
			}
		}
		return filter;
	}
}
