using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class DBCleanupPage : PJWebPage
{
	private enum TimeUnit
	{
		Days,
		Weeks,
		Months,
		Years
	}

	private const string VersionIdMappingKey = "VersionIdMap";

	private const string SearchKey = "search";

	private const int MaximumNumberOfResourcesToLoad = 2000;

	private bool refreshGrid;

	private int? numberOfResources;

	protected Button deleteButtonTop;

	protected Button deleteButtonBottom;

	protected Button cancelButtonTop;

	protected Button cancelButtonBottom;

	protected RadioButton rbProject;

	protected RadioButton rbResource;

	protected RadioButton rbStatusRep;

	protected RadioButton rbTimeSheets;

	protected RadioButton rbUserDelegations;

	protected Panel projectOptionsSection;

	protected Panel resourceOptionsSection;

	protected Panel statusReportOptionsSection;

	protected Panel timeSheetOptionsSection;

	protected Panel userDelegationOptionsSection;

	protected Panel gridSection;

	protected RadioButton rbWorkingAndPublished;

	protected RadioButton rbPublishedOnly;

	protected RadioButton rbVersionOnly;

	protected CheckBox deleteSharePointSites;

	protected Label projectCheckinWarning;

	protected Label resourceCheckinWarning;

	protected Label deleteSpUserWarning;

	protected HtmlTableRow resourceFilterSection;

	protected TextBox resourceFilterTextBox;

	protected Button resourceFilterButton;

	protected TextBox tbSRDateUnit;

	protected ListBox lbSRDateUnit;

	protected RequiredFieldValidator statusReportRequiredValidator;

	protected CompareValidator statusReportNumericalValidator;

	protected CompareValidator statusReportNotNegativeValidator;

	protected TextBox tbUDDateUnit;

	protected ListBox lbUDDateUnit;

	protected RequiredFieldValidator UDRequiredValidator;

	protected CompareValidator UDNumericalValidator;

	protected CompareValidator UDNotNegativeValidator;

	protected TextBox timeSheetFromDate;

	protected TextBox timeSheetToDate;

	protected TextConvValidator timeSheetFromDateRequiredValidator;

	protected TextConvValidator timeSheetToDateRequiredValidator;

	protected TextConvValidator timeSheetDateRangeValidator;

	protected XmlGrid grid;

	protected SPPageStatusSetter pageStatus;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.DBCleanup;
		}
	}

	protected string SelectedTypeText
	{
		get
		{
			if (rbProject.Checked)
			{
				return rbProject.Text;
			}
			if (rbResource.Checked)
			{
				return rbResource.Text;
			}
			if (rbStatusRep.Checked)
			{
				return rbStatusRep.Text;
			}
			if (rbUserDelegations.Checked)
			{
				return rbUserDelegations.Text;
			}
			if (rbTimeSheets.Checked)
			{
				return rbTimeSheets.Text;
			}
			return GetLocalizedString("ADMIN_DBCLEANUP_DEFAULT_OBJECT_TYPE_TEXT");
		}
	}

	private bool TooManyResources
	{
		get
		{
			if (!numberOfResources.HasValue)
			{
				numberOfResources = base.PjContext.PSI.PWAWebService.ResourceReadResourceCount(0);
			}
			return numberOfResources > 2000;
		}
	}

	private string SearchFilter => ((Control)(object)this).ViewState["search"] as string;

	protected string PageIsReadOnly
	{
		get
		{
			if (base.PjContext == null || !base.PjContext.IsReadOnly)
			{
				return "false";
			}
			return "true";
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		InitControls();
		AddClientIDReferences();
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("DBCleanup");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoadComplete(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoadComplete(e);
		InitGrid();
	}

	private void InitControls()
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_DBCLEANUP");
		rbProject.AccessKey = "P";
		rbResource.AccessKey = "R";
		rbStatusRep.AccessKey = "S";
		rbUserDelegations.AccessKey = "U";
		rbTimeSheets.AccessKey = "M";
		deleteButtonTop.AccessKey = "D";
		cancelButtonTop.AccessKey = "C";
		deleteButtonBottom.AccessKey = "D";
		cancelButtonBottom.AccessKey = "C";
		CompareValidator compareValidator = statusReportNumericalValidator;
		string valueToCompare = (UDNumericalValidator.ValueToCompare = int.MaxValue.ToString(CultureInfo.InvariantCulture));
		compareValidator.ValueToCompare = valueToCompare;
		SetAllowDuplicateErrors(allowDuplicates: true);
		deleteButtonTop.Attributes.Add("onClick", "return ConfirmDeletion()");
		deleteButtonBottom.Attributes.Add("onClick", "return ConfirmDeletion()");
		projectCheckinWarning.Text = SPHttpUtility.HtmlEncode(PJUtility.FormatString(GetLocalizedString("ADMIN_DBCLEANUP_CHECKIN_WARNING"), rbProject.Text));
		resourceCheckinWarning.Text = SPHttpUtility.HtmlEncode(PJUtility.FormatString(GetLocalizedString("ADMIN_DBCLEANUP_CHECKIN_WARNING"), rbResource.Text));
		if (base.PjContext.Security.PermissionMode == Security.PermissionMode.SharePoint)
		{
			rbUserDelegations.Visible = false;
			deleteSpUserWarning.Visible = false;
		}
		InitDropDowns();
	}

	private void InitDropDowns()
	{
		if (!((Page)(object)this).IsPostBack)
		{
			SortedList sortedList = new SortedList();
			sortedList.Add(0, GetLocalizedString("SHARED_INTERVAL_DAYS_TEXT"));
			sortedList.Add(1, GetLocalizedString("SHARED_INTERVAL_WEEKS_TEXT"));
			sortedList.Add(2, GetLocalizedString("SHARED_INTERVAL_MONTHS_TEXT"));
			sortedList.Add(3, GetLocalizedString("SHARED_INTERVAL_YEARS_TEXT"));
			lbSRDateUnit.DataSource = sortedList;
			lbSRDateUnit.DataTextField = "Value";
			lbSRDateUnit.DataValueField = "Key";
			lbSRDateUnit.DataBind();
			lbUDDateUnit.DataSource = sortedList;
			lbUDDateUnit.DataTextField = "Value";
			lbUDDateUnit.DataValueField = "Key";
			lbUDDateUnit.DataBind();
		}
	}

	private void InitGrid()
	{
		((Control)(object)this).ViewState.Remove("VersionIdMap");
		if (rbProject.Checked)
		{
			bool fFromWorking = rbWorkingAndPublished.Checked;
			bool fFromVersion = rbVersionOnly.Checked;
			ShowProjectsGrid(fFromWorking, fFromVersion);
		}
		else if (rbResource.Checked)
		{
			ShowResourcesGrid(filterCurrentUser: true);
		}
		else
		{
			gridSection.Visible = false;
		}
	}

	private void ShowProjectsGrid(bool fFromWorking, bool fFromVersion)
	{
		DataSet dataSet;
		if (!fFromVersion)
		{
			dataSet = base.PjContext.PSI.PWAWebService.AdminReadDBCleanableProjects(fFromWorking);
			projectCheckinWarning.Visible = true;
		}
		else
		{
			dataSet = base.PjContext.PSI.ArchiveWebService.ReadArchivedProjectsList();
			projectCheckinWarning.Visible = false;
			Hashtable hashtable = new Hashtable(dataSet.Tables[0].Rows.Count);
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				Guid guid = (Guid)row["PROJ_UID"];
				Guid guid2 = (Guid)row["PROJ_VERSION_UID"];
				hashtable.Add(guid, guid2);
			}
			((Control)(object)this).ViewState["VersionIdMap"] = hashtable;
		}
		if (!((Page)(object)this).IsPostBack || refreshGrid)
		{
			PrepareGridStructure(GetProjectGridStructure(fFromVersion));
		}
		AddProjectQueueStateToDataSet(dataSet);
		if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Columns.Contains("MOD_DATE"))
		{
			foreach (DataRow row2 in dataSet.Tables[0].Rows)
			{
				row2["MOD_DATE"] = PJUtility.ConvertUtcToLocal(row2.Field<DateTime>("MOD_DATE"));
			}
		}
		InitGridData(dataSet.Tables[0], dataSet.Tables[0].Rows.Count);
	}

	private void ShowResourcesGrid(bool filterCurrentUser)
	{
		resourceFilterSection.Visible = TooManyResources;
		if (SearchFilter != null || !TooManyResources)
		{
			ResourceDataSet resourceDataSet = base.PjContext.PSI.PWAWebService.AdminGetDBCleanableResources(SearchFilter);
			if (filterCurrentUser)
			{
				resourceDataSet.Resources.DefaultView.RowFilter = "RES_UID <> '" + base.PjContext.UserGuid.ToString() + "'";
			}
			if (!((Page)(object)this).IsPostBack || refreshGrid)
			{
				PrepareGridStructure(GetResourcesGridStructure());
			}
			int rowCount = (filterCurrentUser ? (resourceDataSet.Resources.Count - 1) : resourceDataSet.Resources.Count);
			InitGridData(resourceDataSet.Resources, rowCount);
		}
		else
		{
			gridSection.Visible = false;
		}
	}

	private void PrepareGridStructure(XmlGridStructure structure)
	{
		grid.GridStructure = structure;
	}

	private void InitGridData(object dataSource, int rowCount)
	{
		grid.HeaderStyle.Height = new Unit(22);
		grid.AllowSorting = true;
		grid.AllowPaging = true;
		grid.PageSize = 250;
		grid.PagingMode = XmlGrid.XmlGridPagingMode.PageDropdown;
		grid.BackImageUrl = "";
		grid.DataSource = dataSource;
		int num = rowCount / grid.PageSize;
		if (rowCount > num * grid.PageSize)
		{
			num++;
		}
		while (grid.CurrentPageIndex > 0 && grid.CurrentPageIndex >= num)
		{
			grid.CurrentPageIndex--;
		}
		grid.DataBind();
		gridSection.Visible = true;
	}

	private XmlGridStructure GetProjectGridStructure(bool fFromVersion)
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("PROJ_NAME", GetLocalizedString("DBCLEAN_PRJGRID_NAME_COL"), "PROJ_NAME", editable: false, base.PjContext);
		XmlGridTextColumn value = new XmlGridTextColumn("RES_NAME", GetLocalizedString("ADMIN_DBCLEANUP_PROJECT_MANAGER_COLUMN_NAME"), "RES_NAME", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn("PROJ_TYPE", GetLocalizedString("ADMIN_DBCLEANUP_PROJECT_TYPE_COLUMN_NAME"), "PROJ_TYPE", editable: false, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("MOD_DATE", GetLocalizedString("ADMIN_DBCLEANUP_PROJECT_UPDATED_COLUMN_NAME"), "MOD_DATE", editable: false, base.PjContext);
		XmlGridTextColumn value3 = new XmlGridTextColumn("State", PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_JOB_STATE"), "QUEUE_STATE", editable: false, base.PjContext);
		xmlGridTextColumn.PageDropdownTemplate = GetLocalizedString("WEBCONTROLS_XMLGRID_PAGEDROPDOWN_WITH_ITEMS_LBL");
		xmlGridTextColumn2.AddTranslation(-1, string.Empty);
		xmlGridTextColumn2.AddTranslation(0, GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_PROJECT"));
		xmlGridTextColumn2.AddTranslation(1, GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_TEMPLATE"));
		xmlGridTextColumn2.AddTranslation(2, GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_GLOBAL"));
		xmlGridTextColumn2.AddTranslation(3, GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_RESOURCE_GLOBAL"));
		xmlGridTextColumn2.AddTranslation(4, GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_MAINTENANCE_PROJECT"));
		xmlGridTextColumn2.AddTranslation(5, GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_SUB_PROJECT"));
		xmlGridTextColumn2.AddTranslation(6, GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_MASTER_PROJECT"));
		xmlGridTextColumn2.AddTranslation(100, GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_NEW_PROJECT"));
		xmlGridTextColumn2.AddTranslation(101, GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_NEW_TEMPLATE"));
		xmlGridTextColumn2.AddTranslation(102, GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_NEW_GLOBAL"));
		xmlGridTextColumn2.AddTranslation(103, GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_NEW_RESOURCE_GLOBAL"));
		xmlGridTextColumn2.AddTranslation(1000, GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_INACTIVE_PROJECT"));
		xmlGridTextColumn2.AddTranslation(1001, GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_INACTIVE_TEMPLATE"));
		xmlGridTextColumn2.AddTranslation(1002, GetLocalizedString("ADMIN_SHARED_PROJECT_TYPE_INACTIVE_GLOBAL"));
		XmlGridTextColumn value4 = null;
		XmlGridTextColumn xmlGridTextColumn3 = null;
		XmlGridTextColumn xmlGridTextColumn4;
		if (!fFromVersion)
		{
			xmlGridTextColumn4 = new XmlGridTextColumn("VERS_UID", GetLocalizedString("DBCLEAN_PRJGRID_VERSION_COL"), "VERS_UID", editable: false, base.PjContext);
			xmlGridTextColumn3 = new XmlGridTextColumn("PROJ_CHECKEDOUT", GetLocalizedString("ADMIN_DBCLEANUP_GRID_CHECKEDOUT_COL"), "PROJ_CHECKEDOUT", editable: false, base.PjContext);
			xmlGridTextColumn4.AddTranslation(Admin.PublishedVersionGuid, PJUtility.GetLocalizedString("SHARED_PROJECT_VERSION_PUBLISHED"));
			xmlGridTextColumn4.AddTranslation(Admin.WorkingVersionGuid, PJUtility.GetLocalizedString("SHARED_PROJECT_VERSION_WORKING"));
			xmlGridTextColumn3.AddTranslation(0, PJUtility.GetLocalizedString("SHARED_NO_TEXT"));
			xmlGridTextColumn3.AddTranslation(1, PJUtility.GetLocalizedString("SHARED_YES_TEXT"));
		}
		else
		{
			xmlGridTextColumn4 = new XmlGridTextColumn("PROJ_VERSION_DESCRIPTION", GetLocalizedString("DBCLEAN_PRJGRID_VERSION_COL"), "PROJ_VERSION_DESCRIPTION", editable: false, base.PjContext);
			value4 = new XmlGridTextColumn("PROJ_VERSION_UID", GetLocalizedString("DBCLEAN_PRJGRID_VERSION_COL"), "PROJ_VERSION_UID", editable: false, base.PjContext);
		}
		xmlGridStructure.KeyColumn = "PROJ_UID";
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(xmlGridTextColumn4);
		xmlGridStructure.Columns.Add(xmlGridTextColumn2);
		xmlGridStructure.Columns.Add(value2);
		if (fFromVersion)
		{
			xmlGridStructure.Columns.Add(value4);
		}
		else
		{
			xmlGridStructure.Columns.Add(xmlGridTextColumn3);
		}
		xmlGridStructure.Columns.Add(value3);
		xmlGridStructure.AddSortColumn("PROJ_NAME", ListSortDirection.Ascending);
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.WebStyle;
		xmlGridStructure.AllowMultiSelect = true;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		return xmlGridStructure;
	}

	private XmlGridStructure GetResourcesGridStructure()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("RES_NAME", GetLocalizedString("DBCLEAN_RSCGRID_NAME_COL"), "RES_NAME", editable: false, base.PjContext);
		XmlGridTextColumn value = new XmlGridTextColumn("RES_RBS_NAME", GetLocalizedString("DBCLEAN_RSCGRID_RBS_COL"), "RES_RBS_NAME", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn("RES_TYPE", GetLocalizedString("ADMIN_DBCLEANUP_RSCGRID_TYPE_COL"), "RES_TYPE", editable: false, base.PjContext);
		XmlGridColumn xmlGridColumn = new XmlGridTextColumn("RES_IS_ACTIVE", GetLocalizedString("SHARED_ACTIVE_ITEM_TEXT"), "RES_IS_ACTIVE", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn3 = new XmlGridTextColumn("RES_CHECKEDOUT", GetLocalizedString("ADMIN_DBCLEANUP_GRID_CHECKEDOUT_COL"), "RES_CHECKEDOUT", editable: false, base.PjContext);
		xmlGridTextColumn.PageDropdownTemplate = GetLocalizedString("WEBCONTROLS_XMLGRID_PAGEDROPDOWN_WITH_ITEMS_LBL");
		xmlGridTextColumn2.AddTranslation(0, PJUtility.GetLocalizedString("ADMIN_DBCLEANUP_RSC_TYPE_WORK"));
		xmlGridTextColumn2.AddTranslation(1, PJUtility.GetLocalizedString("ADMIN_DBCLEANUP_RSC_TYPE_MATERIAL"));
		xmlGridTextColumn2.AddTranslation(2, PJUtility.GetLocalizedString("ADMIN_DBCLEANUP_RSC_TYPE_COST"));
		xmlGridColumn.AddTranslation(false, PJUtility.GetLocalizedString("SHARED_NO_TEXT"));
		xmlGridColumn.AddTranslation(0, PJUtility.GetLocalizedString("SHARED_NO_TEXT"));
		xmlGridColumn.AddTranslation(true, PJUtility.GetLocalizedString("SHARED_YES_TEXT"));
		xmlGridColumn.AddTranslation(1, PJUtility.GetLocalizedString("SHARED_YES_TEXT"));
		xmlGridTextColumn3.AddTranslation(0, PJUtility.GetLocalizedString("SHARED_NO_TEXT"));
		xmlGridTextColumn3.AddTranslation(1, PJUtility.GetLocalizedString("SHARED_YES_TEXT"));
		xmlGridStructure.KeyColumn = "RES_UID";
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn2);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(xmlGridColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn3);
		xmlGridStructure.AddSortColumn("RES_NAME", ListSortDirection.Ascending);
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.WebStyle;
		xmlGridStructure.AllowMultiSelect = true;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		return xmlGridStructure;
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(deleteButtonTop);
		AddClientIDReference(deleteButtonBottom);
		AddClientIDReference(rbProject);
		AddClientIDReference(rbResource);
		AddClientIDReference(rbStatusRep);
		AddClientIDReference(rbTimeSheets);
		AddClientIDReference(rbUserDelegations);
		AddClientIDReference(tbSRDateUnit);
		AddClientIDReference(lbSRDateUnit);
		AddClientIDReference(statusReportRequiredValidator);
		AddClientIDReference(statusReportNumericalValidator);
		AddClientIDReference(statusReportNotNegativeValidator);
		AddClientIDReference(tbUDDateUnit);
		AddClientIDReference(lbUDDateUnit);
		AddClientIDReference(UDRequiredValidator);
		AddClientIDReference(UDNumericalValidator);
		AddClientIDReference(UDNotNegativeValidator);
		AddClientIDReference(timeSheetFromDate);
		AddClientIDReference(timeSheetToDate);
		AddClientIDReference(timeSheetFromDateRequiredValidator);
		AddClientIDReference(timeSheetToDateRequiredValidator);
		AddClientIDReference(timeSheetDateRangeValidator);
		AddClientIDReference(gridSection);
		AddClientIDReference(grid);
	}

	protected void OnDeleteSectionRadioButtonChecked(object sender, EventArgs args)
	{
		ClearUserInput();
		projectOptionsSection.Visible = false;
		resourceOptionsSection.Visible = false;
		statusReportOptionsSection.Visible = false;
		userDelegationOptionsSection.Visible = false;
		timeSheetOptionsSection.Visible = false;
		gridSection.Visible = false;
		if (sender == rbProject)
		{
			projectOptionsSection.Visible = true;
			rbWorkingAndPublished.Checked = true;
			rbPublishedOnly.Checked = false;
			rbVersionOnly.Checked = false;
		}
		else if (sender == rbResource)
		{
			resourceOptionsSection.Visible = true;
		}
		else if (sender == rbStatusRep)
		{
			statusReportOptionsSection.Visible = true;
		}
		else if (sender == rbUserDelegations)
		{
			userDelegationOptionsSection.Visible = true;
		}
		else if (sender == rbTimeSheets)
		{
			timeSheetOptionsSection.Visible = true;
		}
		refreshGrid = true;
	}

	protected void OnProjectSourceCheckedChanged(object sender, EventArgs args)
	{
		ClearUserInput();
		refreshGrid = true;
	}

	protected void OnResourceFilterButtonClicked(object sender, EventArgs args)
	{
		((Control)(object)this).ViewState["search"] = (string.IsNullOrEmpty(resourceFilterTextBox.Text) ? null : resourceFilterTextBox.Text);
		refreshGrid = true;
		grid.CurrentPageIndex = 0;
	}

	protected void OnCancelButtonClicked(object sender, EventArgs args)
	{
		LeavePage("Admin/Admin.aspx");
	}

	protected void OnDeleteButtonClicked(object sender, EventArgs args)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		try
		{
			if (rbProject.Checked)
			{
				refreshGrid = true;
				DeleteProjects();
			}
			else if (rbResource.Checked)
			{
				refreshGrid = true;
				DeleteResources();
			}
			else if (rbStatusRep.Checked)
			{
				DeleteStatusReports();
			}
			else if (rbUserDelegations.Checked)
			{
				DeleteUserDelegations();
			}
			else if (rbTimeSheets.Checked)
			{
				DeleteTimeSheets();
			}
			string text;
			if (!rbProject.Checked)
			{
				text = ((!rbTimeSheets.Checked) ? SPHttpUtility.HtmlEncode(PJUtility.FormatString(GetLocalizedString("ADMIN_DBCLEANUP_DELETE_MSG"), SelectedTypeText)) : SPHttpUtility.HtmlEncode(PJUtility.FormatString(GetLocalizedString("ADMIN_DBCLEANUP_QUEUE_DELETE_MSG"), SelectedTypeText)));
			}
			else
			{
				text = SPHttpUtility.HtmlEncode(PJUtility.FormatString(GetLocalizedString("ADMIN_DBCLEANUP_QUEUE_DELETE_MSG"), SelectedTypeText));
				text = text + "<br/>" + SPHttpUtility.HtmlEncode(PJUtility.FormatString(GetLocalizedString("ADMIN_DBCLEANUP_QUEUE_DELETE_STILL_DISPLAYED_MSG"), SelectedTypeText));
			}
			pageStatus.AddStatus(string.Empty, text, (SPPageStatusColor)0);
		}
		catch (SoapException e)
		{
			if (rbProject.Checked)
			{
				string localizedString = GetLocalizedString("ADMIN_DBCLEANUP_ERR_PROJ_CHECKED_OUT");
				OverrideError(PSErrorID.CICOCheckedOutToOtherUser, localizedString);
				OverrideError(PSErrorID.CICOAlreadyCheckedOutToYou, localizedString);
				string errmsg = PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_DBCLEANUP_CHECKOUT_GENERAL_ERROR"), SelectedTypeText);
				OverrideError(PSErrorID.CICONotCheckedOut, errmsg);
			}
			else if (rbResource.Checked)
			{
				string localizedString2 = GetLocalizedString("ADMIN_DBCLEANUP_ERR_RSC_CHECKED_OUT");
				OverrideError(PSErrorID.CICOCheckedOutToOtherUser, localizedString2);
				OverrideError(PSErrorID.CICOAlreadyCheckedOutToYou, localizedString2);
				string errmsg2 = PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_DBCLEANUP_CHECKOUT_GENERAL_ERROR"), SelectedTypeText);
				OverrideError(PSErrorID.CICONotCheckedOut, errmsg2);
			}
			OverrideError(PSErrorID.ResourceCannotDeleteCallingUserAccount, GetLocalizedString("ADMIN_DBCLEANUP_ERROR_MESSAGE_CANNOT_DELETE_SELF"));
			OverrideError(PSErrorID.ResourceUserHasItemCheckedOutToItStill, GetLocalizedString("ADMIN_DBCLEANUP_ERROR_MESSAGE_RESOURCE_HAS_ITEM_CHECKED_OUT"));
			SetPageErrorHeader(PJUtility.FormatString(GetLocalizedString("ADMIN_DBCLEANUP_DELETE_ERROR_HEADER"), SelectedTypeText));
			AddPageError(new PSClientError(e));
		}
	}

	private void DeleteProjects()
	{
		bool deleteWSS = deleteSharePointSites.Checked;
		OverrideError(PSErrorID.ProjectDoesNotExist, null);
		OverrideError(PSErrorID.GeneralItemDoesNotExist, null);
		if (!rbVersionOnly.Checked)
		{
			Guid[] selectedObjectsList = GetSelectedObjectsList();
			bool deleteBoth = rbWorkingAndPublished.Checked;
			base.PjContext.PSI.PWAWebService.ProjectQueueDeleteProjects(PSUtility.NewSequentialUid(), deleteWSS, selectedObjectsList, deleteBoth);
			return;
		}
		if (!(((Control)(object)this).ViewState["VersionIdMap"] is Hashtable hashtable))
		{
			AddPageError(GetLocalizedString("ADMIN_DBCLEANUP_VERSIONID_LOOKUP_ERROR_MSG"));
			return;
		}
		Guid[] selectedObjectsList2 = GetSelectedObjectsList();
		Guid[] array = new Guid[selectedObjectsList2.Length];
		for (int i = 0; i < selectedObjectsList2.Length; i++)
		{
			if (!hashtable.Contains(selectedObjectsList2[i]))
			{
				AddPageError(GetLocalizedString("ADMIN_DBCLEANUP_VERSIONID_LOOKUP_ERROR_MSG"));
				return;
			}
			ref Guid reference = ref array[i];
			reference = (Guid)hashtable[selectedObjectsList2[i]];
		}
		base.PjContext.PSI.PWAWebService.AdminQueueDeleteArchivedProjects(array, selectedObjectsList2);
	}

	private void DeleteResources()
	{
		OverrideError(PSErrorID.GeneralItemDoesNotExist, null);
		Guid[] selectedObjectsList = GetSelectedObjectsList();
		base.PjContext.PSI.PWAWebService.ResourceDeleteResourcesCleanup(selectedObjectsList);
	}

	private void DeleteStatusReports()
	{
		GetOlderThanDateInfo(tbSRDateUnit, lbSRDateUnit, out var dateTo);
		base.PjContext.PSI.PWAWebService.StatusReportsDeleteStatusReportsOlderThan(dateTo);
	}

	private void DeleteUserDelegations()
	{
		GetOlderThanDateInfo(tbUDDateUnit, lbUDDateUnit, out var dateTo);
		base.PjContext.PSI.PWAWebService.UserDelegationDeleteDelegationsBefore(dateTo);
	}

	private void DeleteTimeSheets()
	{
		GetBetweenDateInfo(timeSheetFromDate, timeSheetToDate, base.PjTextConverter, out var dateFrom, out var dateTo);
		base.PjContext.PSI.TimeSheetWebService.QueueCleanUpTimesheets(dateFrom, dateTo);
	}

	private void ClearUserInput()
	{
		deleteSharePointSites.Checked = false;
		tbSRDateUnit.Text = "0";
		lbSRDateUnit.ClearSelection();
		tbUDDateUnit.Text = "0";
		lbUDDateUnit.ClearSelection();
		timeSheetFromDate.Text = string.Empty;
		timeSheetToDate.Text = string.Empty;
		grid.SelectedRowIDs = new string[0];
		grid.CurrentPageIndex = 0;
		resourceFilterTextBox.Text = SPHttpUtility.HtmlEncode(string.Empty);
		((Control)(object)this).ViewState["search"] = null;
	}

	private static void GetOlderThanDateInfo(TextBox durationTextBox, ListBox durationUnitBox, out DateTime dateTo)
	{
		if (string.IsNullOrEmpty(durationTextBox.Text))
		{
			dateTo = SqlDateTime.MinValue.Value;
			return;
		}
		TimeUnit timeUnit = (TimeUnit)Enum.Parse(typeof(TimeUnit), durationUnitBox.SelectedValue);
		int num = int.Parse(durationTextBox.Text, Thread.CurrentThread.CurrentCulture);
		DateTime dateTime = PJUtility.GetTodaysLocalDate();
		num = -num;
		try
		{
			switch (timeUnit)
			{
			case TimeUnit.Days:
				dateTime = dateTime.AddDays(num);
				break;
			case TimeUnit.Weeks:
				dateTime = dateTime.AddDays(num * 7);
				break;
			case TimeUnit.Months:
				dateTime = dateTime.AddMonths(num);
				break;
			case TimeUnit.Years:
				dateTime = dateTime.AddYears(num);
				break;
			}
		}
		catch (ArgumentOutOfRangeException)
		{
			dateTo = SqlDateTime.MinValue.Value;
			return;
		}
		dateTo = dateTime;
	}

	private static void GetBetweenDateInfo(TextBox startDateTextBox, TextBox endDateTextBox, TextConverter textConv, out DateTime dateFrom, out DateTime dateTo)
	{
		dateFrom = textConv.Date.Parse(startDateTextBox.Text);
		dateTo = textConv.Date.Parse(endDateTextBox.Text);
		if (dateFrom > dateTo)
		{
			DateTime dateTime = dateFrom;
			dateFrom = dateTo;
			dateTo = dateTime;
		}
	}

	private Guid[] GetSelectedObjectsList()
	{
		if (grid.SelectedRowIDs == null || grid.SelectedRowIDs.Length == 0)
		{
			AddPageError(PJUtility.FormatString(GetLocalizedString("ADMIN_DBCLEANUP_NO_ROWS_SELECTED_MSG"), SelectedTypeText));
			return null;
		}
		Guid[] array = new Guid[grid.SelectedRowIDs.Length];
		for (int i = 0; i < grid.SelectedRowIDs.Length; i++)
		{
			ref Guid reference = ref array[i];
			reference = new Guid(grid.SelectedRowIDs[i]);
		}
		return array;
	}

	private static void AddProjectQueueStateToDataSet(DataSet dataset)
	{
		List<Guid> list = new List<Guid>();
		foreach (DataRow row in dataset.Tables[0].Rows)
		{
			list.Add((Guid)row["PROJ_UID"]);
		}
		QueueConstants.JobState[] jobCompletionStates = new QueueConstants.JobState[12]
		{
			QueueConstants.JobState.Canceled,
			QueueConstants.JobState.CorrelationBlocked,
			QueueConstants.JobState.Failed,
			QueueConstants.JobState.FailedNotBlocking,
			QueueConstants.JobState.OnHold,
			QueueConstants.JobState.Processing,
			QueueConstants.JobState.ProcessingDeferred,
			QueueConstants.JobState.ReadyForLaunch,
			QueueConstants.JobState.ReadyForProcessing,
			QueueConstants.JobState.SendIncomplete,
			QueueConstants.JobState.Sleeping,
			QueueConstants.JobState.Unknown
		};
		QueueConstants.QueueMsgType[] messageTypes = new QueueConstants.QueueMsgType[1] { QueueConstants.QueueMsgType.ProjectDelete };
		DateTime currentLocalDateTime = PJUtility.GetCurrentLocalDateTime();
		QueueStatusDataSet queueStatusDataSet = PJContext.Current.PSI.QueueSystemWebService.ReadProjectJobStatus(list.ToArray(), messageTypes, jobCompletionStates, currentLocalDateTime - new TimeSpan(10, 0, 0), currentLocalDateTime + new TimeSpan(1, 0, 0), -1, includeWaitTime: false, QueueConstants.SortColumn.Undefined, QueueConstants.SortOrder.Undefined);
		Dictionary<Guid, QueueConstants.JobState> dictionary = new Dictionary<Guid, QueueConstants.JobState>();
		foreach (QueueStatusDataSet.StatusRow row2 in queueStatusDataSet.Status.Rows)
		{
			if (!dictionary.ContainsKey(row2.CorrelationGUID))
			{
				dictionary.Add(row2.CorrelationGUID, (QueueConstants.JobState)row2.JobCompletionState);
			}
		}
		dataset.Tables[0].Columns.Add("QUEUE_STATE", typeof(string));
		foreach (DataRow row3 in dataset.Tables[0].Rows)
		{
			row3["QUEUE_STATE"] = GetQueueStatusString(dictionary, (Guid)row3["PROJ_UID"]);
		}
	}

	private static string GetQueueStatusString(Dictionary<Guid, QueueConstants.JobState> projectJobStates, Guid projectUID)
	{
		if (projectJobStates.ContainsKey(projectUID))
		{
			return projectJobStates[projectUID] switch
			{
				QueueConstants.JobState.ReadyForProcessing => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_READYFORPROCESSING"), 
				QueueConstants.JobState.SendIncomplete => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_SENDINCOMPLETE"), 
				QueueConstants.JobState.Processing => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_PROCESSING"), 
				QueueConstants.JobState.Success => string.Empty, 
				QueueConstants.JobState.Failed => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_FAILED"), 
				QueueConstants.JobState.FailedNotBlocking => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_FAILEDNOTBLOCKING"), 
				QueueConstants.JobState.ProcessingDeferred => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_SKIPPED"), 
				QueueConstants.JobState.CorrelationBlocked => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_CORRELATIONBLOCKED"), 
				QueueConstants.JobState.Canceled => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_CANCELLED"), 
				QueueConstants.JobState.OnHold => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_ONHOLD"), 
				QueueConstants.JobState.Sleeping => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_SLEEPING"), 
				QueueConstants.JobState.ReadyForLaunch => PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_READYFORLAUNCH"), 
				_ => string.Empty, 
			};
		}
		return string.Empty;
	}
}
