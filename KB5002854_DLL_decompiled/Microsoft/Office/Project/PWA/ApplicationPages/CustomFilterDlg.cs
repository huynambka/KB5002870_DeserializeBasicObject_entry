using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Library.FilterSchema;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

public class CustomFilterDlg : PJWebPage
{
	public enum DialogFlavor
	{
		ClientSideActiveXFilter,
		ServerSideFilter
	}

	protected const string TEXT_FIELD_NAME = "Text";

	protected const string VALUE_FIELD_NAME = "Value";

	protected const string BEGINS_WITH = "BeginsWith";

	protected const string CONTAINS = "Contains";

	private static HashSet<string> timeStampFields = new HashSet<string> { "PROJ_LAST_SAVED", "WPROJ_LAST_PUB", "PROJ_CHECKOUTDATE", "CREATED_DATE", "MOD_DATE", "DELETED_DATE" };

	protected HtmlContainerControl idDivDialog;

	protected ViewConstants.ViewType _ViewType;

	protected Guid _ViewUID;

	protected Guid _TableUID;

	protected DialogFlavor _UIFlavor;

	private DialogFlavor? _OutputFlavorValue;

	protected Guid _viewTableTask = new Guid("{EBAD93E7-2149-410D-9A39-A8680738329D}");

	protected Guid _viewTableAssignment = new Guid("{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}");

	protected Guid _viewTableResource = new Guid("{C8C72436-F730-4443-B82B-52341ABFF84C}");

	protected long _utcOffsetTicks;

	private static HashSet<Tuple<ViewConstants.ViewType, string>> excludedFields = new HashSet<Tuple<ViewConstants.ViewType, string>>
	{
		new Tuple<ViewConstants.ViewType, string>(ViewConstants.ViewType.PROJECT, "TASK_ID"),
		new Tuple<ViewConstants.ViewType, string>(ViewConstants.ViewType.PROJECT, "Predecessors")
	};

	protected DialogFlavor _OutputFlavor
	{
		get
		{
			if (!_OutputFlavorValue.HasValue)
			{
				return _UIFlavor;
			}
			return _OutputFlavorValue.Value;
		}
		set
		{
			_OutputFlavorValue = value;
		}
	}

	protected override PWAMasterPageType PWAMasterPage => PWAMasterPageType.PWADlg;

	protected override void OnInit(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("CustomFilterDlg::OnInit");
		try
		{
			if (((Control)(object)this).Page.Request["ViewUID"] != null)
			{
				_ViewUID = new Guid(((Control)(object)this).Page.Request["ViewUID"]);
				_UIFlavor = DialogFlavor.ClientSideActiveXFilter;
				if (_ViewUID == Guid.Empty && ((Control)(object)this).Page.Request["ViewType"] != null)
				{
					_ViewType = (ViewConstants.ViewType)Convert.ToInt32(((Control)(object)this).Page.Request["ViewType"], Thread.CurrentThread.CurrentCulture);
				}
			}
			else if (((Control)(object)this).Page.Request["ViewType"] != null)
			{
				_ViewType = (ViewConstants.ViewType)Convert.ToInt32(((Control)(object)this).Page.Request["ViewType"], Thread.CurrentThread.CurrentCulture);
				if (((Control)(object)this).Page.Request["TableUID"] != null)
				{
					_TableUID = new Guid(((Control)(object)this).Page.Request["TableUID"]);
				}
				_UIFlavor = DialogFlavor.ServerSideFilter;
			}
			if (((Control)(object)this).Page.Request["ServerFilter"] != null)
			{
				_OutputFlavor = (bool.Parse(((Control)(object)this).Page.Request["ServerFilter"]) ? DialogFlavor.ServerSideFilter : DialogFlavor.ClientSideActiveXFilter);
			}
			_utcOffsetTicks = PJUtility.CurrentTimeZoneOffset.Ticks;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("CustomFilterDlg::PJWebPage_OnLoad");
		try
		{
			CustomFilterControl customFilterControl = new CustomFilterControl();
			customFilterControl.OperatorsStruct = new CustomFilterDataViewStruct(GetFieldOperators(_UIFlavor), "Text", "Value");
			customFilterControl.ConditionsStruct = new CustomFilterDataViewStruct(GetLogicalOperators(_UIFlavor), "Text", "Value");
			if (_UIFlavor == DialogFlavor.ClientSideActiveXFilter)
			{
				customFilterControl.FieldListStruct = new CustomFilterDataViewStruct(GetFieldListClient(), "Text", "Value");
			}
			else
			{
				customFilterControl.FieldListStruct = new CustomFilterDataViewStruct(GetFieldListServer(), "Text", "Value");
			}
			idDivDialog.Controls.Add(customFilterControl);
			AddClientIDReference(idDivDialog);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
			LogUserEngagement(typeof(CustomFilterDlg).Name);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("CustomFilterDlg::OnPreRender");
		try
		{
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "CustomFilter" }), false);
			base.OnPreRender(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static string GetSqlFieldName(string fieldName)
	{
		if (string.Compare(fieldName, "RES_TYPE_NAME", StringComparison.Ordinal) == 0)
		{
			return "RES_TYPE";
		}
		if (string.Compare(fieldName, "PROJ_TYPE_NAME", StringComparison.Ordinal) == 0)
		{
			return "PROJ_TYPE";
		}
		return fieldName;
	}

	private static int GetSqlFieldTextConvType(string fieldName, int convType)
	{
		if (string.Compare(fieldName, "RES_TYPE_NAME", StringComparison.Ordinal) == 0)
		{
			return 43;
		}
		if (string.Compare(fieldName, "PROJ_TYPE_NAME", StringComparison.Ordinal) == 0)
		{
			return 47;
		}
		if (string.Compare(fieldName, "CORE_RES_TYPE", StringComparison.Ordinal) == 0)
		{
			return 63;
		}
		if (timeStampFields.Contains(fieldName))
		{
			return 66;
		}
		return convType;
	}

	private DataView GetFieldListServer()
	{
		DataView dataView = new DataView();
		ViewFieldList viewFieldList = new ViewFieldList();
		switch (_ViewType)
		{
		case ViewConstants.ViewType.PORTFOLIO:
		case ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION:
			viewFieldList = base.PjContext.PSI.PWAWebService.ViewGetAllPortfolioFieldsAndTypesTyped2();
			break;
		case ViewConstants.ViewType.PROJECT:
			viewFieldList = base.PjContext.PSI.PWAWebService.ViewGetAllProjectFieldsAndTypesTyped2(_TableUID);
			break;
		case ViewConstants.ViewType.RESCENTER:
		case ViewConstants.ViewType.BUILDTEAM:
			viewFieldList = base.PjContext.PSI.PWAWebService.ViewGetAllResRegFieldsAndTypesTyped2();
			break;
		case ViewConstants.ViewType.RESOURCEASSN:
			viewFieldList = base.PjContext.PSI.PWAWebService.ViewGetResourceAssignmentFieldsAndTypesTyped2();
			UpdateResourceAssignmentFieldText(viewFieldList);
			break;
		case ViewConstants.ViewType.ENGAGEMENT:
		case ViewConstants.ViewType.PROJECTENGAGEMENT:
			viewFieldList = base.PjContext.PSI.ViewWebService.ReadEngagementsFields2();
			break;
		}
		DataTable dataTable = InitFieldListDataTable();
		foreach (ViewField item in viewFieldList)
		{
			string text;
			switch (item.FieldType)
			{
			case ViewConstants.FieldType.UnknownField:
			case ViewConstants.FieldType.IntrinsicField:
				text = ((item.SQLName != null) ? GetSqlFieldName(item.SQLName) : string.Empty);
				break;
			default:
				text = item.Uid.ToString("D", CultureInfo.InvariantCulture);
				break;
			}
			if (!IsExcludableField((int)item.ConvType.Value, item.IsMultilineText) && !excludedFields.Contains(new Tuple<ViewConstants.ViewType, string>(_ViewType, text)))
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = text;
				dataRow[1] = item.ConvString;
				dataRow[2] = GetSqlFieldTextConvType(item.SQLName, (int)item.ConvType.Value);
				dataRow[3] = item.FieldType;
				if (item.LookupTableUid.HasValue)
				{
					dataRow[4] = item.LookupTableUid;
				}
				else
				{
					dataRow[4] = DBNull.Value;
				}
				dataRow[5] = item.IsMultiValue;
				dataTable.Rows.Add(dataRow);
			}
		}
		dataView = new DataView(dataTable);
		dataView.Sort = "Text";
		return dataView;
	}

	private void UpdateResourceAssignmentFieldText(ViewFieldList dsViewFields)
	{
		List<string> duplicateResourceAssignmentFields = GetDuplicateResourceAssignmentFields();
		foreach (ViewField dsViewField in dsViewFields)
		{
			if (duplicateResourceAssignmentFields.Contains(dsViewField.SQLName))
			{
				dsViewField.ConvString = UpdateText(dsViewField.ConvString, dsViewField.TableUid ?? Guid.Empty);
			}
		}
	}

	private string UpdateText(string convString, Guid tableUid)
	{
		string result = convString;
		if (tableUid == _viewTableTask)
		{
			result = PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_TASK_FIELD_LABEL_FORMAT"), convString);
		}
		else if (tableUid == _viewTableAssignment)
		{
			result = PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_ASSIGNMENT_LABEL_FORMAT"), convString);
		}
		else if (tableUid == _viewTableResource)
		{
			result = PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_VIEWSADDMOD_RESOURCE_LABEL_FORMAT"), convString);
		}
		return result;
	}

	private List<string> GetDuplicateResourceAssignmentFields()
	{
		List<string> list = new List<string>();
		list.Add("ASSN_ACWP");
		list.Add("RES_ACWP");
		list.Add("TASK_ACWP");
		list.Add("ASSN_BCWP");
		list.Add("RES_BCWP");
		list.Add("TASK_BCWP");
		list.Add("ASSN_BCWS");
		list.Add("RES_BCWS");
		list.Add("TASK_BCWS");
		list.Add("ASSN_BOOKING_TYPE");
		list.Add("RES_BOOKING_TYPE");
		list.Add("ASSN_COST_VAR");
		list.Add("RES_COST_VAR");
		list.Add("TASK_COST_VAR");
		list.Add("ASSN_CV");
		list.Add("RES_CV");
		list.Add("TASK_CV");
		list.Add("ASSN_FINISH_VAR");
		list.Add("TASK_FINISH_VAR");
		list.Add("ASSN_HYPERLINK_FRIENDLY_NAME");
		list.Add("RES_HYPERLINK_FRIENDLY_NAME");
		list.Add("TASK_HYPERLINK_FRIENDLY_NAME");
		list.Add("ASSN_HYPERLINK_ADDRESS");
		list.Add("RES_HYPERLINK_ADDRESS");
		list.Add("TASK_HYPERLINK_ADDRESS");
		list.Add("ASSN_SV");
		list.Add("RES_SV");
		list.Add("TASK_SV");
		list.Add("ASSN_IS_OVERALLOCATED");
		list.Add("RES_IS_OVERALLOCATED");
		list.Add("TASK_IS_OVERALLOCATED");
		list.Add("TASK_ID");
		list.Add("RES_ID");
		list.Add("ASSN_REM_COST");
		list.Add("RES_REM_COST");
		list.Add("TASK_REM_COST");
		list.Add("ASSN_START_VAR");
		list.Add("TASK_START_VAR");
		list.Add("ASSN_VAC");
		list.Add("RES_VAC");
		list.Add("TASK_VAC");
		list.Add("ASSN_WORK_VAR");
		list.Add("RES_WORK_VAR");
		list.Add("TASK_WORK_VAR");
		return list;
	}

	private DataView GetFieldListClient()
	{
		if (_ViewUID == Guid.Empty && _ViewType != ViewConstants.ViewType.PROJECT)
		{
			return GetFieldListStatic();
		}
		PWAViewReportsDataSet pWAViewReportsDataSet = base.PjContext.PSI.ViewWebService.ReadView(_ViewUID);
		DataTable dataTable = InitFieldListDataTable();
		foreach (PWAViewReportsDataSet.ViewReportFieldsRow viewReportField in pWAViewReportsDataSet.ViewReportFields)
		{
			string text;
			switch (viewReportField.WFIELD_IS_CUSTOM_FIELD)
			{
			case -1:
			case 0:
				text = ((!viewReportField.IsWFIELD_NAME_SQLNull()) ? GetSqlFieldName(viewReportField.WFIELD_NAME_SQL) : string.Empty);
				break;
			default:
				text = viewReportField.WFIELD_UID.ToString("D", CultureInfo.InvariantCulture);
				break;
			}
			if (!IsExcludableField(viewReportField.WFIELD_TEXTCONV_TYPE, isMultiLineTextField: false) && !excludedFields.Contains(new Tuple<ViewConstants.ViewType, string>(_ViewType, text)))
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = text;
				if (!viewReportField.IsWVIEW_FIELD_CUSTOM_LABELNull() && !string.IsNullOrEmpty(viewReportField.WVIEW_FIELD_CUSTOM_LABEL))
				{
					dataRow[1] = viewReportField.WVIEW_FIELD_CUSTOM_LABEL;
				}
				else
				{
					dataRow[1] = viewReportField.CONV_STRING;
				}
				dataRow[2] = GetSqlFieldTextConvType(viewReportField.WFIELD_NAME_SQL, viewReportField.WFIELD_TEXTCONV_TYPE);
				dataRow[3] = viewReportField.WFIELD_IS_CUSTOM_FIELD;
				dataRow[4] = viewReportField["WFIELD_LOOKUP_TABLE_UID"];
				dataRow[5] = viewReportField["WFIELD_IS_MULTI_VALUE"];
				dataTable.Rows.Add(dataRow);
			}
		}
		DataView dataView = new DataView(dataTable);
		dataView.Sort = "Text";
		return dataView;
	}

	private DataView GetFieldListStatic()
	{
		PWAViewManager pWAViewManager = new PWAViewManager(base.PjContext);
		pWAViewManager.InitViewReportInfo(PJUtility.GetStaticColumnList());
		DataTable dataTable = InitFieldListDataTable();
		foreach (PWAViewReportField field in pWAViewManager.Fields)
		{
			if (!string.IsNullOrEmpty(field.Name))
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = field.SQLName;
				dataRow[1] = field.Name;
				dataRow[2] = field.ConvType;
				dataRow[3] = field.IsCustomField;
				dataRow[4] = Convert.DBNull;
				dataRow[5] = 0;
				dataTable.Rows.Add(dataRow);
			}
		}
		DataView dataView = new DataView(dataTable);
		dataView.Sort = "Text";
		return dataView;
	}

	private static DataTable InitFieldListDataTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.CurrentUICulture;
		dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		dataTable.Columns.Add(new DataColumn("WFIELD_TEXTCONV_TYPE", typeof(string)));
		dataTable.Columns.Add(new DataColumn("WFIELD_IS_CUSTOM_FIELD", typeof(int)));
		dataTable.Columns.Add(new DataColumn("WFIELD_LOOKUP_TABLE_UID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("WFIELD_IS_MULTI_VALUE", typeof(int)));
		DataRow dataRow = dataTable.NewRow();
		dataRow[0] = string.Empty;
		dataRow[1] = string.Empty;
		dataRow[2] = string.Empty;
		dataRow[3] = Convert.DBNull;
		dataRow[4] = Convert.DBNull;
		dataRow[5] = Convert.DBNull;
		dataTable.Rows.Add(dataRow);
		return dataTable;
	}

	private static bool IsExcludableField(int fieldTextConvType, bool isMultiLineTextField)
	{
		bool result = false;
		switch (fieldTextConvType)
		{
		case 14:
		case 20:
		case 42:
		case 58:
		case 60:
		case 61:
			result = true;
			break;
		case 21:
			if (isMultiLineTextField)
			{
				result = true;
			}
			break;
		}
		return result;
	}

	private DataView GetLogicalOperators(DialogFlavor flavor)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		DataRow dataRow = dataTable.NewRow();
		dataRow[0] = LogicalOperationType.Nop;
		dataRow[1] = string.Empty;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = LogicalOperationType.And;
		dataRow[1] = GetLocalizedString("CUSTOMFILTER_LOGICALOPERATOR_AND");
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = LogicalOperationType.Or;
		dataRow[1] = GetLocalizedString("CUSTOMFILTER_LOGICALOPERATOR_OR");
		dataTable.Rows.Add(dataRow);
		return new DataView(dataTable);
	}

	private DataView GetFieldOperators(DialogFlavor flavor)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		DataRow dataRow = dataTable.NewRow();
		dataRow[0] = string.Empty;
		dataRow[1] = string.Empty;
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = FieldOperationType.Equal;
		dataRow[1] = GetLocalizedString("CUSTOMFILTER_FIELD_OP_TYPE_EQUAL");
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = FieldOperationType.NotEqual;
		dataRow[1] = GetLocalizedString("CUSTOMFILTER_FIELD_OP_TYPE_NOTEQUAL");
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = FieldOperationType.LessThan;
		dataRow[1] = GetLocalizedString("CUSTOMFILTER_FIELD_OP_TYPE_LESSTHAN");
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = FieldOperationType.LessThanEqual;
		dataRow[1] = GetLocalizedString("CUSTOMFILTER_FIELD_OP_TYPE_LESSTHANEQUAL");
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = FieldOperationType.GreaterThan;
		dataRow[1] = GetLocalizedString("CUSTOMFILTER_FIELD_OP_TYPE_GREATERTHAN");
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = FieldOperationType.GreaterThanEqual;
		dataRow[1] = GetLocalizedString("CUSTOMFILTER_FIELD_OP_TYPE_GREATERTHANEQUAL");
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = string.Concat(FieldOperationType.Like, "BeginsWith");
		dataRow[1] = GetLocalizedString("CUSTOMFILTER_FIELD_OP_TYPE_BEGINSWITH");
		dataTable.Rows.Add(dataRow);
		dataRow = dataTable.NewRow();
		dataRow[0] = string.Concat(FieldOperationType.Like, "Contains");
		dataRow[1] = GetLocalizedString("CUSTOMFILTER_FIELD_OP_TYPE_CONTAIN");
		dataTable.Rows.Add(dataRow);
		if (flavor == DialogFlavor.ServerSideFilter)
		{
			dataRow = dataTable.NewRow();
			dataRow[0] = FieldOperationType.NotContain;
			dataRow[1] = GetLocalizedString("CUSTOMFILTER_FIELD_OP_TYPE_NOTCONTAIN");
			dataTable.Rows.Add(dataRow);
		}
		return new DataView(dataTable);
	}
}
