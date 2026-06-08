using System;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class ReviewTSPage : PJWebPage
{
	private class TimesheetHistoryPagePropertyGroup : IPropertyGroup
	{
		[PWAProperty(PersistenceType.IfChanged)]
		public bool TabExpanded { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool DateFilterChecked { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool ResourceFilterChecked { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string StartDate { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string FinishDate { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int FilterMode { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool CustomFilterSelected { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public string CostCenter { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int SelectedResource { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int SelectedFiscalPeriod { get; set; }
	}

	private const string _persistenceKey = "TIMESHEET_HISTORY_PAGE_KEY";

	protected const string PeriodRangeCol = "WPRD_RANGE";

	protected const string LinkCol = "TSlink";

	protected const string TSStatusCol = "TS_STATUS";

	protected const string PseudoUIDCol = "PSEUDO_UID";

	private PropertyManager _propertyManager;

	private TimesheetHistoryPagePropertyGroup _properties;

	protected TimesheetListDataSet _dsTSList;

	protected Guid _resUID;

	private bool _costCenterChanged;

	protected Guid _tsManagerUID = Guid.Empty;

	protected string _tsManagerName = string.Empty;

	protected XmlGrid idGrid;

	protected ErrorInfo idError;

	protected DropDownList _idFiscalPeriodDropdown;

	protected DropDownList _idResDropdown;

	protected CheckBox _idDateFilter;

	protected CheckBox _idResFilter;

	protected RadioButton _idFiscalRBtn;

	protected RadioButton _idCustomRBtn;

	protected RadioButton _idApprovedRBtn;

	protected RadioButton _idAllRBtn;

	protected RadioButton _idUnsubmittedRBtn;

	protected TextBox _idCostCenter;

	protected TextConvBox _idStartDate;

	protected TextConvBox _idFinishDate;

	protected TabStrip idTabStripControl;

	protected FiscalPeriodDataSet _dsFiscalPeriods;

	protected ResourceDataSet _dsResources;

	protected TableRow tc4_tbl1_tr1;

	protected TableRow tc4_tbl1_tr2;

	protected TableRow tc4_tbl1_tr3;

	protected TableRow tc4_tbl1_tr3_tc1_tbl1_tr1;

	protected Button tc4_tbl1_tr3_tc1_tbl1_tr1_tc13_btn1;

	protected TabStripPanel idFilterTab;

	protected bool tiedMode;

	protected HtmlInputHidden _Operation;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.TimesheetHistory;
		}
	}

	protected string SerializedPropertyManager => Serializer.Shared.SerializeToJson((object)_propertyManager);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		InitControls();
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_TIMESHEETHISTORY");
		_resUID = base.PjContext.UserGuid;
		SetTSHoursPerDay(base.PjTextConverter);
		WebAdminDataSet.WebAdminDataTable webAdmin = base.PjContext.PSI.PWAWebService.AdminReadServerConfigSettings().WebAdmin;
		tiedMode = webAdmin[0].WADMIN_TS_TIED_MODE;
		InitRibbon(RibbonTab.Ribbon_Tabs_ReviewTimesheets_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_ReviewTimesheets_Home }, null);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("ps.teammembers.js"), false, false);
		InitPropertyManager();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			LoadResources(fromCache: false);
			LoadFiscalPeriods(fromCache: false);
			BindControls(reBindFiscalPeriods: true, reBindResources: true);
			GetPersistSetting();
			idGrid.GridStructure = GetGridStruct();
			DateTime todaysLocalDate = PJUtility.GetTodaysLocalDate();
			_idStartDate.DataSource = _idStartDate.DataSource ?? ((object)new DateTime(todaysLocalDate.Year, todaysLocalDate.Month, 1));
			_idFinishDate.DataSource = _idFinishDate.DataSource ?? ((object)new DateTime(todaysLocalDate.Year, todaysLocalDate.Month, 1).AddMonths(1).AddDays(-1.0));
			LoadReviewData(fromCache: false);
		}
		else
		{
			GetPersistSetting();
			idGrid.GridStructure = GetGridStruct();
			LoadResources(fromCache: true);
			LoadFiscalPeriods(fromCache: true);
			LoadReviewData(fromCache: true);
		}
		base.PjContext.TryPSITag(914560u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			DataSet dataSet = psi.PWAWebService.TimeSheetGetResourceTimesheetMgr(_resUID);
			if (dataSet.Tables[0].Rows[0]["RES_TIMESHEET_MGR_UID"] != DBNull.Value)
			{
				_tsManagerUID = (Guid)dataSet.Tables[0].Rows[0]["RES_TIMESHEET_MGR_UID"];
				_tsManagerName = (string)dataSet.Tables[0].Rows[0]["TimesheetManagerName"];
			}
		}, delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}, () => false);
		idGrid.HeaderStyle.Height = new Unit(22);
		idGrid.AllowSorting = true;
		AddClientIDReferences();
		HandleExportExcelAndPrintGrid();
		LogUserEngagement("TimesheetHistory");
	}

	private void InitPropertyManager()
	{
		DataSet persistedValues = PJContext.Current.PSI.PWAWebService.AdminGetUserWebpartProperties("TIMESHEET_HISTORY_PAGE_KEY");
		_properties = new TimesheetHistoryPagePropertyGroup();
		_propertyManager = new PropertyManager();
		_propertyManager.Init(null, _properties, persistedValues, "TIMESHEET_HISTORY_PAGE_KEY");
	}

	private void SetRtnState(RadioButton checkedBtn)
	{
		_idApprovedRBtn.Checked = checkedBtn == _idApprovedRBtn;
		_idAllRBtn.Checked = checkedBtn == _idAllRBtn;
		_idUnsubmittedRBtn.Checked = checkedBtn == _idUnsubmittedRBtn;
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(_idDateFilter);
		AddClientIDReference(_idResFilter);
		AddClientIDReference(_idStartDate);
		AddClientIDReference(_idFinishDate);
		AddClientIDReference(_idUnsubmittedRBtn);
		AddClientIDReference(_idApprovedRBtn);
		AddClientIDReference(_idAllRBtn);
		AddClientIDReference(_idFiscalRBtn);
		AddClientIDReference(_idCustomRBtn);
		AddClientIDReference(_idCostCenter);
		AddClientIDReference(_idFiscalPeriodDropdown);
		AddClientIDReference(_idResDropdown);
	}

	private void HandleExportExcelAndPrintGrid()
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			if (_Operation.Value == "Print")
			{
				idGrid.GridRendering = new PrintGrid(((Page)(object)this).Title, base.PjContext);
			}
			else if (_Operation.Value == "ExportExcel")
			{
				idGrid.GridRendering = new ExportExcel(((Page)(object)this).Title);
			}
		}
	}

	private void GetPersistSetting()
	{
		idFilterTab.TabExpandedStatus = (_properties.TabExpanded ? TabStrip.ExpandedStatus.Expanded : TabStrip.ExpandedStatus.Collapsed);
		_idDateFilter.Checked = _properties.DateFilterChecked;
		_idResFilter.Checked = _properties.ResourceFilterChecked;
		DateTime currentLocalDateTime = PJUtility.GetCurrentLocalDateTime();
		if (string.IsNullOrEmpty(_properties.StartDate) || string.IsNullOrEmpty(_properties.FinishDate))
		{
			_idStartDate.DataSource = currentLocalDateTime.AddDays(-30.0);
			_idFinishDate.DataSource = currentLocalDateTime.AddDays(30.0);
		}
		else
		{
			try
			{
				_idStartDate.DataSource = base.PjTextConverter.Date.Parse(_properties.StartDate);
			}
			catch (FormatException)
			{
				_idStartDate.DataSource = currentLocalDateTime.AddDays(-30.0);
			}
			try
			{
				_idFinishDate.DataSource = base.PjTextConverter.Date.Parse(_properties.FinishDate);
			}
			catch (FormatException)
			{
				_idFinishDate.DataSource = currentLocalDateTime.AddDays(30.0);
			}
		}
		if (base.PjContext.Request["A"] == null)
		{
			switch (_properties.FilterMode)
			{
			case 1:
				SetRtnState(_idUnsubmittedRBtn);
				break;
			case 2:
				SetRtnState(_idApprovedRBtn);
				break;
			default:
				SetRtnState(_idAllRBtn);
				break;
			}
		}
		_idFiscalRBtn.Checked = !_properties.CustomFilterSelected;
		_idCustomRBtn.Checked = _properties.CustomFilterSelected;
		_idCostCenter.Text = _properties.CostCenter;
		_idResDropdown.SelectedIndex = ((_properties.SelectedResource < _idResDropdown.Items.Count) ? _properties.SelectedResource : (-1));
		_idFiscalPeriodDropdown.SelectedIndex = ((_properties.SelectedFiscalPeriod < _idFiscalPeriodDropdown.Items.Count) ? _properties.SelectedFiscalPeriod : (-1));
	}

	protected void LoadReviewData(bool fromCache)
	{
		GetQueryParameters(out var start, out var finish, out var resUIDs);
		base.PjContext.TryPSITag(914561u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (_idApprovedRBtn.Checked)
			{
				_dsTSList = psi.TimeSheetWebService.ReadReviewedTimesheets(start, finish, resUIDs);
			}
			else if (_idAllRBtn.Checked)
			{
				_dsTSList = psi.TimeSheetWebService.ReadTimesheetsToAdjust(start, finish, resUIDs);
			}
			else
			{
				_dsTSList = psi.TimeSheetWebService.ReadResourceLateTimesheets(PJUtility.GetTodaysLocalDate());
			}
			PostProcessData(_idApprovedRBtn.Checked);
			idGrid.ChangeList = "";
			idGrid.SelectedRowIDs = new string[0];
		}, delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}, () => false);
		idGrid.DataSource = _dsTSList;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoadComplete(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoadComplete(e);
		if (idGrid.GridStructure.Columns["TS_GRAND_TOTAL_ACT_VALUE"] != null)
		{
			TextConverter textConv = idGrid.GridStructure.Columns["TS_GRAND_TOTAL_ACT_VALUE"].TextConv;
			TextConverter textConv2 = idGrid.GridStructure.Columns["TS_TOTAL_ACT_VALUE"].TextConv;
			TextConverter textConv3 = idGrid.GridStructure.Columns["TS_TOTAL_ACT_OVT_VALUE"].TextConv;
			TextConverter textConv4 = idGrid.GridStructure.Columns["TS_TOTAL_ACT_NON_BILLABLE_VALUE"].TextConv;
			int num = (idGrid.GridStructure.Columns["TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE"].TextConv.MinutesPerDay = base.PjTextConverter.MinutesPerDay);
			int num2 = (textConv4.MinutesPerDay = num);
			int num4 = (textConv3.MinutesPerDay = num2);
			int minutesPerDay2 = (textConv2.MinutesPerDay = num4);
			textConv.MinutesPerDay = minutesPerDay2;
			TextConverter textConv5 = idGrid.GridStructure.Columns["TS_GRAND_TOTAL_ACT_VALUE"].TextConv;
			TextConverter textConv6 = idGrid.GridStructure.Columns["TS_TOTAL_ACT_VALUE"].TextConv;
			TextConverter textConv7 = idGrid.GridStructure.Columns["TS_TOTAL_ACT_OVT_VALUE"].TextConv;
			TextConverter textConv8 = idGrid.GridStructure.Columns["TS_TOTAL_ACT_NON_BILLABLE_VALUE"].TextConv;
			int num7 = (idGrid.GridStructure.Columns["TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE"].TextConv.MinutesPerWeek = base.PjTextConverter.MinutesPerWeek);
			int num8 = (textConv8.MinutesPerWeek = num7);
			int num10 = (textConv7.MinutesPerWeek = num8);
			int minutesPerWeek2 = (textConv6.MinutesPerWeek = num10);
			textConv5.MinutesPerWeek = minutesPerWeek2;
		}
		AddClientIDReference(_Operation);
	}

	protected void GetQueryParameters(out DateTime start, out DateTime finish, out Guid[] resUIDs)
	{
		if (!_idDateFilter.Checked)
		{
			start = new DateTime(1900, 1, 1);
			finish = new DateTime(2150, 1, 1);
		}
		else if (_idFiscalRBtn.Checked && _idFiscalPeriodDropdown.SelectedIndex != -1)
		{
			FiscalPeriodDataSet.FiscalPeriodsRow fiscalPeriodsRow = _dsFiscalPeriods.FiscalPeriods.FindByWFISCAL_PERIOD_UID(new Guid(_idFiscalPeriodDropdown.SelectedValue.ToString()));
			start = fiscalPeriodsRow.WFISCAL_PERIOD_START_DATE;
			finish = fiscalPeriodsRow.WFISCAL_PERIOD_FINISH_DATE;
		}
		else
		{
			start = ((_idStartDate.DataSource != null) ? ((DateTime)_idStartDate.DataSource) : new DateTime(1900, 1, 1));
			finish = ((_idFinishDate.DataSource != null) ? ((DateTime)_idFinishDate.DataSource) : new DateTime(2150, 1, 1));
		}
		if (!_idResFilter.Checked || _idResDropdown.SelectedIndex == -1)
		{
			resUIDs = null;
			return;
		}
		ResourceDataSet.ResourcesRow resourcesRow = _dsResources.Resources.FindByRES_UID(new Guid(_idResDropdown.SelectedValue.ToString()));
		Guid rES_UID = resourcesRow.RES_UID;
		resUIDs = new Guid[1];
		resUIDs[0] = rES_UID;
	}

	protected void PostProcessData(bool removePending)
	{
		TimesheetListDataSet.TimesheetsDataTable timesheets = _dsTSList.Timesheets;
		timesheets.Columns.Add(new DataColumn("WPRD_RANGE", Type.GetType("System.String")));
		timesheets.Columns.Add(new DataColumn("TSlink", Type.GetType("System.String")));
		timesheets.Columns.Add(new DataColumn("TS_STATUS", Type.GetType("System.String")));
		timesheets.Columns.Add(new DataColumn("PSEUDO_UID", Type.GetType("System.Guid")));
		for (int i = 0; i < timesheets.Count; i++)
		{
			TimesheetListDataSet.TimesheetsRow timesheetsRow = timesheets[i];
			timesheetsRow["WPRD_RANGE"] = PJUtility.PJFormatPeriodString(timesheetsRow.WPRD_NAME, timesheetsRow.WPRD_START_DATE, timesheetsRow.WPRD_FINISH_DATE);
			timesheetsRow["TSlink"] = base.PjContext.GetWebPartPageUrl(string.Format(CultureInfo.InvariantCulture, "ReviewTSDetail.aspx?TSUID={0}", new object[1] { timesheetsRow["TS_UID"] }));
			timesheetsRow["PSEUDO_UID"] = PSUtility.NewSequentialUid();
			if (timesheetsRow.IsTS_UIDNull())
			{
				timesheetsRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_NOT_CREATED");
				continue;
			}
			switch ((TimesheetEnum.Status)timesheetsRow.TS_STATUS_ENUM)
			{
			case TimesheetEnum.Status.InProgress:
				timesheetsRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_IN_PROGRESS");
				break;
			case TimesheetEnum.Status.Submitted:
				timesheetsRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_SUBMITTED");
				break;
			case TimesheetEnum.Status.Approved:
				timesheetsRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_APPROVED");
				break;
			case TimesheetEnum.Status.Rejected:
				timesheetsRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_REJECTED");
				break;
			case TimesheetEnum.Status.Acceptable:
				timesheetsRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_ACCEPTABLE");
				break;
			}
			if (timesheetsRow["RES_TIMESHEET_MGR_UID"] == DBNull.Value)
			{
				timesheetsRow["RES_TIMESHEET_MGR_UID"] = Guid.Empty;
			}
		}
		if (removePending)
		{
			_dsTSList.Timesheets.AcceptChanges();
		}
	}

	protected XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.FixedLayout = false;
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.AllowMultiSelect = true;
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		XmlGridTextColumn value = new XmlGridTextColumn("WPRD_RANGE", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_PERIOD_RANGE"), "WPRD_RANGE", editable: false, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("TS_STATUS", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_TS_STATUS"), "TS_STATUS", editable: false, base.PjContext);
		if (!_idUnsubmittedRBtn.Checked)
		{
			XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("TS_CACHED_RES_NAME", GetLocalizedString("TIMESHEET_REVIEW_GRID_TITLE_RES_NAME"), "TS_CACHED_RES_NAME", editable: false, base.PjContext);
			XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("TS_NAME", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_TS_NAME"), "TS_NAME", editable: false, base.PjContext);
			XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn("TS_ACTION_CACHED_RES_NAME", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_TS_LAST_APPROVER"), "TS_ACTION_CACHED_RES_NAME", editable: false, base.PjContext);
			XmlGridTextColumn xmlGridTextColumn3 = new XmlGridTextColumn("TS_ACTION_COMMENT", GetLocalizedString("TIMESHEET_REVIEW_GRID_TITLE_TS_COMMENTS"), "TS_ACTION_COMMENT", editable: false, base.PjContext);
			XmlGridNumericColumn value3 = new XmlGridNumericColumn("TS_GRAND_TOTAL_ACT_VALUE", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_GRAND_TOTAL"), "TS_GRAND_TOTAL_ACT_VALUE", editable: false, ConversionType.Work, DurationFormatType.Invalid, base.TSActualsUnit, base.PjContext);
			XmlGridNumericColumn value4 = new XmlGridNumericColumn("TS_TOTAL_ACT_VALUE", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_ACT_TOTAL"), "TS_TOTAL_ACT_VALUE", editable: false, ConversionType.Work, DurationFormatType.Invalid, base.TSActualsUnit, base.PjContext);
			XmlGridNumericColumn value5 = new XmlGridNumericColumn("TS_TOTAL_ACT_OVT_VALUE", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_OVT_TOTAL"), "TS_TOTAL_ACT_OVT_VALUE", editable: false, ConversionType.Work, DurationFormatType.Invalid, base.TSActualsUnit, base.PjContext);
			XmlGridNumericColumn value6 = new XmlGridNumericColumn("TS_TOTAL_ACT_NON_BILLABLE_VALUE", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_NB_ACT_TOTAL"), "TS_TOTAL_ACT_NON_BILLABLE_VALUE", editable: false, ConversionType.Work, DurationFormatType.Invalid, base.TSActualsUnit, base.PjContext);
			XmlGridNumericColumn value7 = new XmlGridNumericColumn("TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_NB_OVT_TOTAL"), "TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE", editable: false, ConversionType.Work, DurationFormatType.Invalid, base.TSActualsUnit, base.PjContext);
			xmlGridTextColumn3.OnAfterInitCell += CommentInitCell;
			int num = 22;
			xmlGridStructure.KeyColumn = "TS_UID";
			bool flag = (xmlGridLinkColumn.WrapText = true);
			bool flag3 = (xmlGridTextColumn2.WrapText = flag);
			bool wrapText = (xmlGridTextColumn.WrapText = flag3);
			xmlGridTextColumn3.WrapText = wrapText;
			xmlGridStructure.Columns.Add(xmlGridTextColumn);
			xmlGridStructure.Columns.Add(xmlGridLinkColumn);
			xmlGridStructure.Columns.Add(value);
			xmlGridStructure.Columns.Add(value2);
			if (_idApprovedRBtn.Checked)
			{
				xmlGridLinkColumn.Url = string.Format(CultureInfo.InvariantCulture, "{{{0}}}", new object[1] { num });
			}
			else
			{
				xmlGridLinkColumn.Url = string.Format(CultureInfo.InvariantCulture, "{{{0}}}", new object[1] { num - 2 });
			}
			xmlGridStructure.Columns.Add(value3);
			xmlGridStructure.Columns.Add(value4);
			xmlGridStructure.Columns.Add(value5);
			xmlGridStructure.Columns.Add(value6);
			xmlGridStructure.Columns.Add(value7);
		}
		else
		{
			XmlGridTextColumn value8 = new XmlGridTextColumn("RES_NAME", GetLocalizedString("TIMESHEET_REVIEW_GRID_TITLE_RES_NAME"), "RES_NAME", editable: false, base.PjContext);
			XmlGridTextColumn value9 = new XmlGridTextColumn("TS_NAME", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_TS_NAME"), "TS_NAME", editable: false, base.PjContext);
			xmlGridStructure.KeyColumn = "PSEUDO_UID";
			xmlGridStructure.Columns.Add(value8);
			xmlGridStructure.Columns.Add(value9);
			xmlGridStructure.Columns.Add(value);
			xmlGridStructure.Columns.Add(value2);
		}
		idGrid.ItemCreated += Grid_ItemCreated;
		return xmlGridStructure;
	}

	protected static void CommentInitCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		HtmlAnchor htmlAnchor = args.Cell.Controls[0] as HtmlAnchor;
		htmlAnchor.InnerHtml = htmlAnchor.InnerHtml.Replace("\n", "<BR/>");
	}

	protected void Grid_ItemCreated(object sender, DataGridItemEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (e.Item.ItemType == ListItemType.Header)
		{
			for (int i = 0; i < e.Item.Cells.Count; i++)
			{
				e.Item.Cells[i].ToolTip = e.Item.Cells[i].ToolTip.Replace("<BR/>", " ");
			}
		}
	}

	protected override string ProcessCallback(string arg)
	{
		if (string.IsNullOrEmpty(arg))
		{
			return string.Empty;
		}
		string[] selectedIds = arg.Split(',');
		RecallTimesheets(selectedIds);
		return string.Empty;
	}

	protected void RecallTimesheets(string[] selectedIds)
	{
		if (selectedIds != null)
		{
			for (int i = 0; i < selectedIds.Length; i++)
			{
				PJContext.Current.PSI.TimeSheetWebService.QueueRecallTimesheet(PSUtility.NewSequentialUid(), new Guid(selectedIds[i]));
			}
		}
	}

	protected void Apply_OnClick(object sender, EventArgs e)
	{
		base.PjContext.RedirectPWAPage("Timesheet/TimesheetHistory.aspx");
	}

	protected void OnCostCenterChanged(object sender, EventArgs e)
	{
		_costCenterChanged = true;
	}

	protected void CostCenter_OnClick(object sender, ImageClickEventArgs e)
	{
		LoadResources(fromCache: false);
		BindControls(reBindFiscalPeriods: false, _costCenterChanged);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (idGrid != null && idGrid.DataSource != null)
		{
			idGrid.DataBind();
		}
		if (_idApprovedRBtn.Checked)
		{
			ChangeVisibleState(state: true);
		}
		else if (_idAllRBtn.Checked)
		{
			ChangeVisibleState(state: true);
		}
		else
		{
			ChangeVisibleState(state: false);
		}
		if (_idUnsubmittedRBtn.Checked)
		{
			return;
		}
		for (int i = 0; i < _dsTSList.Timesheets.Count; i++)
		{
			TimesheetListDataSet.TimesheetsRow timesheetsRow = _dsTSList.Timesheets[i];
			if (timesheetsRow["TS_FAILED_JOB_UID"] == DBNull.Value)
			{
				continue;
			}
			Guid jobUID = (Guid)timesheetsRow["TS_FAILED_JOB_UID"];
			string errorString = "";
			PSClientError errors = null;
			QueueConstants.JobState jobState = QueueConstants.JobState.Success;
			base.PjContext.TryPSITag(914562u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				jobState = psi.QueueSystemWebService.GetJobCompletionState(jobUID, out errorString);
			}, delegate
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
			}, () => false);
			if (jobState == QueueConstants.JobState.Failed || jobState == QueueConstants.JobState.FailedNotBlocking)
			{
				if (!string.IsNullOrEmpty(errorString))
				{
					errors = new PSClientError(errorString);
				}
				ProcessError(errors, timesheetsRow);
			}
		}
	}

	private void ChangeVisibleState(bool state)
	{
		TableRow tableRow = tc4_tbl1_tr1;
		bool visible = (tc4_tbl1_tr2.Visible = state);
		tableRow.Visible = visible;
		if (state)
		{
			for (int i = 0; i < tc4_tbl1_tr3_tc1_tbl1_tr1.Cells.Count; i++)
			{
				tc4_tbl1_tr3_tc1_tbl1_tr1.Cells[i].Visible = true;
			}
			return;
		}
		for (int j = 0; j < tc4_tbl1_tr3_tc1_tbl1_tr1.Cells.Count; j++)
		{
			if (tc4_tbl1_tr3_tc1_tbl1_tr1.Cells[j].Controls.Contains(tc4_tbl1_tr3_tc1_tbl1_tr1_tc13_btn1))
			{
				tc4_tbl1_tr3_tc1_tbl1_tr1.Cells[j].Visible = true;
			}
			else
			{
				tc4_tbl1_tr3_tc1_tbl1_tr1.Cells[j].Visible = false;
			}
		}
	}

	private void ProcessError(PSClientError errors, DataRow dr)
	{
		if (errors == null || !errors.HasErrors)
		{
			return;
		}
		string text = "";
		if (dr != null)
		{
			text = PJUtility.FormatString(GetLocalizedString("TIMESHEET_SAVE_ERROR_IDENTITY"), dr["TS_NAME"].ToString(), dr["TS_CACHED_RES_NAME"].ToString(), dr["WPRD_RANGE"].ToString());
		}
		if (!errors.HasGeneralErrors)
		{
			return;
		}
		string[] generalNames = errors.GetGeneralNames();
		for (int i = 0; i < generalNames.Length; i++)
		{
			PSErrorInfo[] generalErrors = errors.GetGeneralErrors(generalNames[i]);
			for (int j = 0; j < generalErrors.Length; j++)
			{
				if (generalErrors[j].ErrId == PSErrorID.TimesheetHoursPerTSLimitExceeded)
				{
					AddPageError(text + PJUtility.FormatString(GetLocalizedString("TIMESHEET_SAVE_ERROR1"), generalErrors[j].ErrorAttributes[0], generalErrors[j].ErrorAttributes[1], generalErrors[j].ErrorAttributes[2]));
				}
				else if (generalErrors[j].ErrId == PSErrorID.TimesheetMaxHourPerDayExceeded)
				{
					AddPageError(text + PJUtility.FormatString(GetLocalizedString("TIMESHEET_SAVE_ERROR2"), generalErrors[j].ErrorAttributes[0], generalErrors[j].ErrorAttributes[2], generalErrors[j].ErrorAttributes[1]));
				}
				else if (generalErrors[j].ErrId == PSErrorID.GeneralObjectAlreadyExists)
				{
					AddPageError(text + PJUtility.FormatString(GetLocalizedString("TIMESHEET_SAVE_ERROR3")));
				}
				else if (generalErrors[j].ErrId == PSErrorID.TimesheetInvalidApprover)
				{
					AddPageError(text + PJUtility.FormatString(GetLocalizedString("TIMESHEET_SAVE_ERROR4")));
				}
				else if (generalErrors[j].ErrId != PSErrorID.GeneralQueueJobFailed || generalNames.Length == 1)
				{
					AddPageError(text + PJUtility.FormatString(GetLocalizedString("TIMESHEET_SAVE_ERROR_GENERAL")));
				}
			}
		}
	}

	private Control GetFilterTabUI()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		Table table = new Table();
		htmlGenericControl.Controls.Add(table);
		table.CellPadding = 0;
		table.CellSpacing = 0;
		table.Style.Add("width", "100%");
		TableRow tableRow = new TableRow();
		table.Controls.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableRow.Controls.Add(tableCell);
		tableCell.Wrap = false;
		tableCell.Style.Add("vertical-align", "top");
		Table table2 = new Table();
		tableCell.Controls.Add(table2);
		TableRow tableRow2 = new TableRow();
		TableRow tableRow3 = new TableRow();
		TableRow tableRow4 = new TableRow();
		TableRow tableRow5 = new TableRow();
		table2.Controls.Add(tableRow2);
		table2.Controls.Add(tableRow3);
		table2.Controls.Add(tableRow4);
		table2.Controls.Add(tableRow5);
		TableCell tableCell2 = new TableCell();
		TableCell tableCell3 = new TableCell();
		TableCell tableCell4 = new TableCell();
		TableCell tableCell5 = new TableCell();
		tableRow2.Controls.Add(tableCell2);
		tableRow3.Controls.Add(tableCell3);
		tableRow4.Controls.Add(tableCell4);
		tableRow5.Controls.Add(tableCell5);
		tableCell2.Wrap = false;
		tableCell3.Wrap = false;
		tableCell4.Wrap = false;
		tableCell5.Wrap = false;
		_idApprovedRBtn = new RadioButton();
		_idApprovedRBtn.ID = "idApprovedRBtn";
		_idAllRBtn = new RadioButton();
		_idAllRBtn.ID = "idAllRBtn";
		_idUnsubmittedRBtn = new RadioButton();
		_idUnsubmittedRBtn.ID = "idUnsubmittedRBtn";
		tableCell3.Controls.Add(_idApprovedRBtn);
		tableCell4.Controls.Add(_idAllRBtn);
		tableCell5.Controls.Add(_idUnsubmittedRBtn);
		_idApprovedRBtn.Text = GetLocalizedString("TIMESHEET_REVIEW_FILTER2");
		_idAllRBtn.Text = GetLocalizedString("TIMESHEET_REVIEW_FILTER3");
		_idUnsubmittedRBtn.Text = GetLocalizedString("TIMESHEET_REVIEW_FILTER4");
		RadioButton idApprovedRBtn = _idApprovedRBtn;
		RadioButton idAllRBtn = _idAllRBtn;
		string text = (_idUnsubmittedRBtn.GroupName = "ActionGroup");
		string groupName = (idAllRBtn.GroupName = text);
		idApprovedRBtn.GroupName = groupName;
		TableCell tableCell6 = new TableCell();
		tableRow.Controls.Add(tableCell6);
		tableCell6.Style.Add("width", "20px");
		tableCell6.Style.Add("text-align", "center");
		tableCell6.Style.Add("border-" + PJContext.Current.LanguageDirection.right + "-style", "groove");
		tableCell6.Style.Add("border-" + PJContext.Current.LanguageDirection.right + "-width", "2px");
		Image image = new Image();
		tableCell6.Controls.Add(image);
		image.ImageUrl = PJUtility.PWAImagePath("blank.gif");
		image.AlternateText = string.Empty;
		image.GenerateEmptyAlternateText = true;
		image.Style.Add("width", "10px");
		image.Style.Add("height", "100%");
		TableCell tableCell7 = new TableCell();
		tableRow.Controls.Add(tableCell7);
		tableCell7.Style.Add("text-align", "center");
		Image image2 = new Image();
		tableCell7.Controls.Add(image2);
		image2.ImageUrl = PJUtility.PWAImagePath("blank.gif");
		image2.AlternateText = string.Empty;
		image2.GenerateEmptyAlternateText = true;
		image2.Style.Add("width", "10px");
		image2.Style.Add("height", "100%");
		TableCell tableCell8 = new TableCell();
		tableRow.Controls.Add(tableCell8);
		tableCell8.Style.Add("width", "100%");
		Table table3 = new Table();
		tableCell8.Controls.Add(table3);
		table3.Style.Add("width", "100%");
		tc4_tbl1_tr1 = new TableRow();
		table3.Controls.Add(tc4_tbl1_tr1);
		TableCell tableCell9 = new TableCell();
		tc4_tbl1_tr1.Controls.Add(tableCell9);
		tableCell9.CssClass = "ms-textLarge";
		tableCell9.Text = GetLocalizedString("TIMESHEET_REVIEW_FILTER_FISCAL_BY");
		tc4_tbl1_tr2 = new TableRow();
		table3.Controls.Add(tc4_tbl1_tr2);
		TableCell tableCell10 = new TableCell();
		tc4_tbl1_tr2.Controls.Add(tableCell10);
		Table table4 = new Table();
		tableCell10.Controls.Add(table4);
		TableRow tableRow6 = new TableRow();
		TableRow tableRow7 = new TableRow();
		table4.Controls.Add(tableRow6);
		table4.Controls.Add(tableRow7);
		TableCell tableCell11 = new TableCell();
		TableCell tableCell12 = new TableCell();
		TableCell tableCell13 = new TableCell();
		TableCell tableCell14 = new TableCell();
		TableCell tableCell15 = new TableCell();
		tableRow6.Controls.Add(tableCell11);
		tableRow6.Controls.Add(tableCell12);
		tableRow6.Controls.Add(tableCell13);
		tableRow6.Controls.Add(tableCell14);
		tableRow6.Controls.Add(tableCell15);
		tableCell11.Wrap = false;
		tableCell12.Text = "&nbsp;";
		tableCell13.Wrap = false;
		tableCell14.Text = "&nbsp;";
		tableCell15.Wrap = false;
		tableCell15.ColumnSpan = 5;
		_idDateFilter = new CheckBox();
		_idDateFilter.ID = "idDateFilter";
		tableCell11.Controls.Add(_idDateFilter);
		_idDateFilter.Text = "&nbsp;" + GetLocalizedString("TIMESHEET_REVIEW_FILTER_DATE");
		_idFiscalRBtn = new RadioButton();
		_idFiscalRBtn.ID = "idFiscalRBtn";
		tableCell13.Controls.Add(_idFiscalRBtn);
		_idFiscalRBtn.Text = GetLocalizedString("TIMESHEET_REVIEW_FILTER_FISCAL_PERIOD");
		_idFiscalPeriodDropdown = new DropDownList();
		_idFiscalPeriodDropdown.Attributes.Add("Title", GetLocalizedString("TIMESHEET_REVIEW_FILTER_FISCAL_PERIOD"));
		tableCell15.Controls.Add(_idFiscalPeriodDropdown);
		TableCell tableCell16 = new TableCell();
		TableCell tableCell17 = new TableCell();
		TableCell tableCell18 = new TableCell();
		TableCell tableCell19 = new TableCell();
		TableCell tableCell20 = new TableCell();
		TableCell tableCell21 = new TableCell();
		TableCell tableCell22 = new TableCell();
		TableCell tableCell23 = new TableCell();
		TableCell tableCell24 = new TableCell();
		tableRow7.Controls.Add(tableCell16);
		tableRow7.Controls.Add(tableCell17);
		tableRow7.Controls.Add(tableCell18);
		tableRow7.Controls.Add(tableCell19);
		tableRow7.Controls.Add(tableCell20);
		tableRow7.Controls.Add(tableCell21);
		tableRow7.Controls.Add(tableCell22);
		tableRow7.Controls.Add(tableCell23);
		tableRow7.Controls.Add(tableCell24);
		tableCell16.Text = "&nbsp;";
		tableCell17.Text = "&nbsp;";
		tableCell18.Wrap = false;
		tableCell19.Text = "&nbsp;";
		tableCell20.Wrap = false;
		tableCell21.Text = "&nbsp;";
		tableCell22.Wrap = false;
		tableCell22.Text = "to";
		tableCell23.Text = "&nbsp;";
		tableCell24.Wrap = false;
		_idCustomRBtn = new RadioButton();
		_idCustomRBtn.ID = "idCustomRBtn";
		tableCell18.Controls.Add(_idCustomRBtn);
		_idCustomRBtn.Text = GetLocalizedString("TIMESHEET_REVIEW_FILTER_CUSTOM_RANGE");
		_idCustomRBtn.Checked = true;
		RadioButton idFiscalRBtn = _idFiscalRBtn;
		string groupName2 = (_idCustomRBtn.GroupName = "DateGroup");
		idFiscalRBtn.GroupName = groupName2;
		_idStartDate = new TextConvBox();
		tableCell20.Controls.Add(_idStartDate);
		_idStartDate.ID = "idStartDate";
		_idStartDate.DataType = ConversionType.Date;
		_idStartDate.MaxLength = 10;
		_idStartDate.Attributes.Add("title", GetLocalizedString("SHARED_DATEPICKER_FROM_TITLE"));
		DatePickerLink datePickerLink = new DatePickerLink(base.PjContext);
		tableCell20.Controls.Add(datePickerLink);
		datePickerLink.TargetElement = "idStartDate";
		datePickerLink.TargetAttribute = "value";
		_idFinishDate = new TextConvBox();
		tableCell22.Controls.Add(_idFinishDate);
		_idFinishDate.ID = "idFinishDate";
		_idFinishDate.DataType = ConversionType.Date;
		_idFinishDate.MaxLength = 10;
		_idFinishDate.Attributes.Add("title", GetLocalizedString("SHARED_DATEPICKER_TO_TITLE"));
		DatePickerLink datePickerLink2 = new DatePickerLink(base.PjContext);
		tableCell22.Controls.Add(datePickerLink2);
		datePickerLink2.TargetElement = "idFinishDate";
		datePickerLink2.TargetAttribute = "value";
		tc4_tbl1_tr3 = new TableRow();
		table3.Controls.Add(tc4_tbl1_tr3);
		TableCell tableCell25 = new TableCell();
		tc4_tbl1_tr3.Controls.Add(tableCell25);
		tableCell25.Style.Add("padding-top", "10px");
		Table table5 = new Table();
		tableCell25.Controls.Add(table5);
		tc4_tbl1_tr3_tc1_tbl1_tr1 = new TableRow();
		table5.Controls.Add(tc4_tbl1_tr3_tc1_tbl1_tr1);
		TableCell tableCell26 = new TableCell();
		TableCell tableCell27 = new TableCell();
		TableCell tableCell28 = new TableCell();
		TableCell tableCell29 = new TableCell();
		TableCell tableCell30 = new TableCell();
		TableCell tableCell31 = new TableCell();
		TableCell tableCell32 = new TableCell();
		TableCell tableCell33 = new TableCell();
		TableCell tableCell34 = new TableCell();
		TableCell tableCell35 = new TableCell();
		TableCell tableCell36 = new TableCell();
		TableCell tableCell37 = new TableCell();
		TableCell tableCell38 = new TableCell();
		tc4_tbl1_tr3_tc1_tbl1_tr1.Controls.Add(tableCell26);
		tc4_tbl1_tr3_tc1_tbl1_tr1.Controls.Add(tableCell27);
		tc4_tbl1_tr3_tc1_tbl1_tr1.Controls.Add(tableCell28);
		tc4_tbl1_tr3_tc1_tbl1_tr1.Controls.Add(tableCell29);
		tc4_tbl1_tr3_tc1_tbl1_tr1.Controls.Add(tableCell30);
		tc4_tbl1_tr3_tc1_tbl1_tr1.Controls.Add(tableCell31);
		tc4_tbl1_tr3_tc1_tbl1_tr1.Controls.Add(tableCell32);
		tc4_tbl1_tr3_tc1_tbl1_tr1.Controls.Add(tableCell33);
		tc4_tbl1_tr3_tc1_tbl1_tr1.Controls.Add(tableCell34);
		tc4_tbl1_tr3_tc1_tbl1_tr1.Controls.Add(tableCell35);
		tc4_tbl1_tr3_tc1_tbl1_tr1.Controls.Add(tableCell36);
		tc4_tbl1_tr3_tc1_tbl1_tr1.Controls.Add(tableCell37);
		tc4_tbl1_tr3_tc1_tbl1_tr1.Controls.Add(tableCell38);
		tableCell26.Wrap = false;
		tableCell27.Text = "&nbsp;";
		tableCell28.Wrap = false;
		tableCell28.Text = GetLocalizedString("TIMESHEET_REVIEW_FILTER_COST_CENTER");
		tableCell29.Text = "&nbsp;";
		tableCell30.Wrap = false;
		tableCell31.Text = "&nbsp;";
		tableCell32.Wrap = false;
		tableCell33.Text = "&nbsp;";
		tableCell34.Wrap = false;
		tableCell34.Text = GetLocalizedString("TIMESHEET_REVIEW_FILTER_RESOURCE_NAME");
		tableCell35.Text = "&nbsp;";
		tableCell36.Wrap = false;
		tableCell37.Text = "&nbsp;";
		tableCell37.Style.Add("padding-left", "40px");
		tableCell37.Style.Add("padding-right", "40px");
		tableCell38.Style.Add("text-align", PJContext.Current.LanguageDirection.right);
		_idResFilter = new CheckBox();
		_idResFilter.ID = "idResFilter";
		tableCell26.Controls.Add(_idResFilter);
		_idResFilter.Text = "&nbsp;" + GetLocalizedString("TIMESHEET_REVIEW_FILTER_RESOURCES");
		_idCostCenter = new TextBox();
		_idCostCenter.Attributes.Add("title", GetLocalizedString("TIMESHEET_REVIEW_FILTER_RESOURCES"));
		tableCell30.Controls.Add(_idCostCenter);
		_idCostCenter.TextChanged += OnCostCenterChanged;
		ImageButton imageButton = new ImageButton();
		imageButton.AlternateText = GetLocalizedString("ADMIN_ADDMODIFYUSER_SEARCH");
		tableCell32.Controls.Add(imageButton);
		imageButton.ImageUrl = PJUtility.PWAImagePath("gosearch.gif");
		imageButton.Click += CostCenter_OnClick;
		_idResDropdown = new DropDownList();
		_idResDropdown.Attributes.Add("title", GetLocalizedString("TIMESHEET_REVIEW_FILTER_RESOURCE_NAME"));
		tableCell36.Controls.Add(_idResDropdown);
		tc4_tbl1_tr3_tc1_tbl1_tr1_tc13_btn1 = new Button();
		tableCell38.Controls.Add(tc4_tbl1_tr3_tc1_tbl1_tr1_tc13_btn1);
		tc4_tbl1_tr3_tc1_tbl1_tr1_tc13_btn1.Text = GetLocalizedString("TIMESHEET_REVIEW_FILTER_BTN_APPLY");
		tc4_tbl1_tr3_tc1_tbl1_tr1_tc13_btn1.Click += Apply_OnClick;
		return htmlGenericControl;
	}

	protected void InitControls()
	{
		InitTabStrip();
	}

	protected void InitTabStrip()
	{
		idFilterTab = idTabStripControl.AddTab(TabStrip.ViewOptionsType.Filter.ToString());
		idFilterTab.Controls.Add(GetFilterTabUI());
		idTabStripControl.Controls.Add(idFilterTab);
	}

	private void BindControls(bool reBindFiscalPeriods, bool reBindResources)
	{
		if (reBindFiscalPeriods)
		{
			_idFiscalPeriodDropdown.DataSource = _dsFiscalPeriods;
			_idFiscalPeriodDropdown.DataTextField = "WFISCAL_PERIOD_NAME";
			_idFiscalPeriodDropdown.DataValueField = "WFISCAL_PERIOD_UID";
			_idFiscalPeriodDropdown.DataBind();
		}
		if (reBindResources)
		{
			_idResDropdown.DataSource = _dsResources.Resources.DefaultView;
			_idResDropdown.DataTextField = "RES_NAME";
			_idResDropdown.DataValueField = "RES_UID";
			_idResDropdown.DataBind();
		}
	}

	private void LoadResources(bool fromCache)
	{
		base.PjContext.TryPSITag(914563u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			_dsResources = psi.PWAWebService.ResourceReadUserSummariesAll();
		}, delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}, () => false);
		string text = _idCostCenter.Text.TrimEnd(' ');
		if (!string.IsNullOrEmpty(text))
		{
			_dsResources.Resources.DefaultView.RowFilter = string.Format(CultureInfo.InvariantCulture, "{0} = '{1}'", new object[2] { "RES_COST_CENTER", text });
		}
	}

	private void LoadFiscalPeriods(bool fromCache)
	{
		base.PjContext.TryPSITag(914564u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			_dsFiscalPeriods = psi.AdminWebService.ReadFiscalPeriods(-1);
		}, delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}, () => false);
	}
}
