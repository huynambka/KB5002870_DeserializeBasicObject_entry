using System;
using System.ComponentModel;
using System.Data;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ManageUsersPage : PJWebPage
{
	internal const string SELECTED = "SELECTED";

	protected const int LOAD_LIMIT = 2000;

	protected ToolbarButton btnAdd;

	protected ToolbarButton btnDeactivate;

	protected ToolbarButton btnEffectiveRights;

	protected ToolbarButton btnPrint;

	protected ToolbarButton btnExportToExcel;

	protected DropDownList idDdlUserList;

	protected HtmlInputRadioButton idRdbShowAll;

	protected HtmlInputRadioButton idRdbShowLoadSelected;

	protected HtmlInputRadioButton idRdbShowSelected;

	protected HtmlInputHidden idOperation;

	protected XmlGrid idGrdUsers;

	protected Toolbar idToolbar;

	private int? _userCount;

	public int UserCount
	{
		get
		{
			if (!_userCount.HasValue)
			{
				_userCount = base.PjContext.PSI.PWAWebService.ResourceReadResourceCount(1);
			}
			return _userCount.Value;
		}
	}

	public bool LoadUsers => UserCount <= 2000;

	public bool LoadGrid => true;

	public string Search
	{
		get
		{
			if (((Page)(object)this).Request["search"] == null)
			{
				return "";
			}
			return ((Page)(object)this).Request["search"];
		}
	}

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ManageUsers;
		}
	}

	public override bool DisabledInSharePointPermissionMode => true;

	public bool InShowAllMode
	{
		get
		{
			if (((Page)(object)this).Request["show"] == null || !(((Page)(object)this).Request["show"] == "all"))
			{
				if (((Page)(object)this).Request["search"] == null && ((Page)(object)this).Request["show"] == null)
				{
					return LoadUsers;
				}
				return false;
			}
			return true;
		}
	}

	public bool InSearchMode => !string.IsNullOrEmpty(((Page)(object)this).Request["search"]);

	public bool InShowSelectedMode
	{
		get
		{
			if (!string.IsNullOrEmpty(((Page)(object)this).Request["show"]))
			{
				return ((Page)(object)this).Request["show"] != "all";
			}
			return false;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		InitControls();
		if (((Control)(object)this).Page.IsPostBack)
		{
			HandleExportExcelAndPrintGrid();
		}
		AddClientIdReferences();
		LogUserEngagement("ManageUsers");
	}

	protected void InitControls()
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_MANAGEUSERS");
		if (!((Control)(object)this).Page.IsPostBack)
		{
			InitUsersDropDownList();
		}
		InitToolbar();
		InitUsersXmlGrid();
		if (LoadUsers)
		{
			idDdlUserList.SelectedValue = Guid.Empty.ToString();
		}
		idRdbShowLoadSelected.Checked = InShowSelectedMode;
		idRdbShowLoadSelected.Attributes.Add("accesskey", "P");
		idRdbShowSelected.Checked = InShowSelectedMode;
		idRdbShowSelected.Attributes.Add("accesskey", "P");
		idRdbShowAll.Checked = InShowAllMode;
		idRdbShowAll.Attributes.Add("accesskey", "O");
	}

	private ResourceDataSet GetResourceDataSet()
	{
		ResourceDataSet resourceDataSet = null;
		if (InShowAllMode)
		{
			resourceDataSet = base.PjContext.PSI.PWAWebService.ResourceReadUserSummariesAll();
		}
		else if (InShowSelectedMode)
		{
			Guid resourceUid = new Guid(((Page)(object)this).Request["show"]);
			resourceDataSet = base.PjContext.PSI.PWAWebService.ResourceReadUserSummary(resourceUid);
			idDdlUserList.SelectedValue = ((Page)(object)this).Request["show"];
		}
		else if (InSearchMode)
		{
			resourceDataSet = base.PjContext.PSI.PWAWebService.ResourceReadUserSummariesFilterByNameOrEmail(Search);
		}
		else if (!InSearchMode)
		{
			resourceDataSet = new ResourceDataSet();
		}
		if (resourceDataSet == null)
		{
			resourceDataSet = new ResourceDataSet();
		}
		return resourceDataSet;
	}

	protected void InitUsersDropDownList()
	{
		ResourceDataSet resourceDataSet;
		if (LoadUsers)
		{
			resourceDataSet = base.PjContext.PSI.PWAWebService.ResourceReadUserListAll();
			ResourceDataSet.ResourcesRow resourcesRow = resourceDataSet.Resources.NewResourcesRow();
			resourcesRow.RES_NAME = PJUtility.GetLocalizedString("ADMIN_MANAGEUSERS_SELECT_USER_DEFAULT");
			resourcesRow.RES_UID = Guid.Empty;
			resourceDataSet.Resources.AddResourcesRow(resourcesRow);
		}
		else
		{
			resourceDataSet = new ResourceDataSet();
		}
		idDdlUserList.DataSource = resourceDataSet;
		idDdlUserList.DataMember = "Resources";
		idDdlUserList.DataTextField = "RES_NAME";
		idDdlUserList.DataValueField = "RES_UID";
		idDdlUserList.DataBind();
	}

	protected void InitUsersXmlGrid()
	{
		ResourceDataSet resourceDataSet = GetResourceDataSet();
		if (resourceDataSet.Resources.Columns.Contains("WRES_LAST_CONNECT_DATE"))
		{
			foreach (DataRow row in resourceDataSet.Resources.Rows)
			{
				DateTime? dateTime = row.Field<DateTime?>("WRES_LAST_CONNECT_DATE");
				if (dateTime.HasValue)
				{
					row["WRES_LAST_CONNECT_DATE"] = PJUtility.ConvertUtcToLocal(dateTime.Value);
				}
			}
		}
		DataColumn dataColumn = new DataColumn("SELECTED", typeof(bool));
		dataColumn.DefaultValue = "0";
		resourceDataSet.Resources.Columns.Add(dataColumn);
		if (idGrdUsers != null)
		{
			if (!((Control)(object)this).Page.IsPostBack)
			{
				idGrdUsers.GridStructure = GetIdGrdUsersStruct(base.PjContext);
				idGrdUsers.HeaderStyle.Height = new Unit(22);
			}
			idGrdUsers.DataSource = resourceDataSet.Resources;
			idGrdUsers.PageSize = 200;
			idGrdUsers.AllowSorting = true;
			idGrdUsers.AllowPaging = true;
			idGrdUsers.BackImageUrl = "";
			idGrdUsers.DataBind();
		}
	}

	internal static XmlGridStructure GetIdGrdUsersStruct(PJContext pjContext)
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridCheckboxColumn value = new XmlGridCheckboxColumn("SELECTED", "", "SELECTED", editable: true, pjContext);
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("RES_NAME", PJUtility.GetLocalizedString("ADMIN_USERS_USER_NAME_LBL"), "RES_NAME", editable: false, pjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("WRES_EMAIL", PJUtility.GetLocalizedString("ADMIN_USERS_EMAIL_ADDRESS_LBL"), "WRES_EMAIL", editable: false, pjContext);
		XmlGridTextColumn value3 = new XmlGridTextColumn("WRES_ACCOUNT", PJUtility.GetLocalizedString("ADMIN_USERS_NT_ACCOUNT_LBL"), "WRES_ACCOUNT", editable: false, pjContext);
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("RES_IS_ACTIVE", PJUtility.GetLocalizedString("ADMIN_USERS_STATE_LBL"), "RES_IS_ACTIVE", editable: false, pjContext);
		xmlGridTextColumn.AddTranslation(0, PJUtility.GetLocalizedString("ADMIN_ADDMODIFYUSER_ACTIVE_INACTIVE_LBL"));
		xmlGridTextColumn.AddTranslation(1, PJUtility.GetLocalizedString("ADMIN_ADDMODIFYUSER_ACTIVE_ACTIVE_LBL"));
		xmlGridStructure.ChangelistProps.Add("IsActive", "RES_IS_ACTIVE");
		XmlGridTextColumn value4 = new XmlGridTextColumn("RES_RBS_NAME", PJUtility.GetLocalizedString("ADMIN_USERS_RBS_LBL"), "RES_RBS_NAME", editable: false, pjContext);
		xmlGridStructure.KeyColumn = "RES_UID";
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.Columns.Add(value3);
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(value4);
		xmlGridStructure.AddSortColumn("RES_NAME", ListSortDirection.Ascending);
		xmlGridLinkColumn.Url = "javascript:User_CreateResponse('{0}')";
		xmlGridLinkColumn.Tooltip = PJUtility.GetLocalizedString("ADMIN_USERS_EDIT_USER_ALT");
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.CellOnly;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		return xmlGridStructure;
	}

	protected void InitToolbar()
	{
		idToolbar.PjContext = base.PjContext;
		btnAdd = new ToolbarButton("AddUser", PJUtility.GetLocalizedString("ADMIN_USERS_ADD_USER_BTN"), PJUtility.GetLocalizedString("ADMIN_USERS_ADD_USER_BTN"), "U", PJUtility.PWAImagePath("AddUser.gif"), PJUtility.GetLocalizedString("ADMIN_USERS_ADD_USER_BTN"), null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		btnAdd.OnClientClick = "User_AddNewUser();";
		idToolbar.Add(btnAdd);
		btnDeactivate = new ToolbarButton("DeactivateUser", PJUtility.GetLocalizedString("ADMIN_USERS_DEACTIVATE_USER_BTN"), PJUtility.GetLocalizedString("ADMIN_USERS_DEACTIVATE_USER_BTN"), "T", PJUtility.PWAImagePath("DeactivateUser.gif"), PJUtility.GetLocalizedString("ADMIN_USERS_DEACTIVATE_USER_BTN"), null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None);
		btnDeactivate.OnClientClick = "User_DeactivateUsers();";
		idToolbar.Add(btnDeactivate);
		btnEffectiveRights = new ToolbarButton("EffectiveRights", PJUtility.GetLocalizedString("ADMIN_USERS_CHECK_EFFECTIVE_RIGHTS_BTN"), PJUtility.GetLocalizedString("ADMIN_USERS_CHECK_EFFECTIVE_RIGHTS_BTN"), "E", null, null, null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None, isReadOnlySafe: true);
		btnEffectiveRights.OnClientClick = "User_CheckEffectiveRights();";
		idToolbar.Add(btnEffectiveRights);
		btnPrint = new ToolbarButton("PrintGrid", PJUtility.GetLocalizedString("SHARED_PRINT_LABEL"), PJUtility.GetLocalizedString("SHARED_PRINT_LABEL"), "$", PJUtility.PWAImagePath("PWAPrint.gif"), PJUtility.GetLocalizedString("SHARED_PRINT_LABEL"), null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None, isReadOnlySafe: true);
		btnPrint.OnClientClick = $"PrintGridExportToExcelClick('{Operation.PrintGrid}');";
		idToolbar.Add(btnPrint);
		btnExportToExcel = new ToolbarButton("ExportToExcel", PJUtility.GetLocalizedString("PWA_PRINT_BTN_COPY_LBL"), PJUtility.GetLocalizedString("PWA_PRINT_BTN_COPY_LBL"), "$", PJUtility.PWAImagePath("PWAExcel.gif"), PJUtility.GetLocalizedString("PWA_PRINT_BTN_COPY_LBL"), null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None, isReadOnlySafe: true);
		btnExportToExcel.OnClientClick = $"PrintGridExportToExcelClick('{Operation.ExportExcel}');";
		idToolbar.Add(btnExportToExcel);
	}

	private void HandleExportExcelAndPrintGrid()
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			if (idOperation.Value == Operation.PrintGrid)
			{
				idGrdUsers.GridRendering = new PrintGrid(((Page)(object)this).Title, base.PjContext);
			}
			else if (idOperation.Value == Operation.ExportExcel)
			{
				idGrdUsers.GridRendering = new ExportExcel(((Page)(object)this).Title);
			}
		}
	}

	protected void AddClientIdReferences()
	{
		AddClientIDReference(idRdbShowAll);
		AddClientIDReference(idRdbShowLoadSelected);
		AddClientIDReference(idRdbShowSelected);
		AddClientIDReference(idDdlUserList);
		AddClientIDReference(idToolbar);
		AddClientIDReference(idOperation);
	}

	protected void Search_OnClick(object sender, EventArgs e)
	{
	}

	protected void UserList_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	protected void ShowAllUsers_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	protected override string ProcessCallback(string arg)
	{
		return new ManageUsersCallBack().ProcessCallBack(arg);
	}
}
