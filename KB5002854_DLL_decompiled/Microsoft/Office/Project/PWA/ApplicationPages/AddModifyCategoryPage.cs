using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class AddModifyCategoryPage : PJWebPage
{
	protected enum ReturnLocation
	{
		Undefined = -1,
		EffectiveRights = 3
	}

	protected internal const string ALLOW = "ALLOW";

	protected internal const string DENY = "DENY";

	protected internal const string ADD = "ADD";

	protected internal const string PARENT_NAME = "PARENT_NAME";

	protected internal const string VALUE = "VALUE";

	protected internal const string NAME = "NAME";

	protected internal const string GROUP_NAME_PREFIX = "*";

	protected internal const string USER_NAME_PREFIX = "";

	protected internal const string ENABLED = "ENABLED";

	protected Guid _categoryUid;

	protected SecurityCategoriesDataSet _category;

	protected bool[] _projectRules = new bool[Enum.GetValues(typeof(ProjectSecurityRules)).Length];

	protected bool[] _resourceRules = new bool[Enum.GetValues(typeof(ResourceSecurityRules)).Length];

	protected string _groupGuids;

	protected XmlGrid idGrdViews;

	protected XmlGrid idGrdPermissions;

	protected PSErrorID _error;

	protected int _orgOrdinal;

	protected int _costAccess;

	protected int _baselineAccess;

	protected bool _create;

	protected bool _hasUseAXControlPermission;

	protected bool _hasDownloadAXControlPermission;

	protected WebControl NoticeDiv;

	protected ReturnLocation _returnLocation;

	protected Guid _effectiveRightsResUid;

	protected DropDownList idDdlCatTemplates;

	protected ItemSwapper idSwpProjects;

	protected ItemSwapper idSwpResources;

	protected PlaceHolder DisplayDiv;

	protected ItemSwapper idSwpUsersAndGroups;

	protected PlaceHolder PermGrid;

	protected PlaceHolder ViewsGrid;

	protected HtmlInputHidden idXmlGroupPermissions;

	protected HtmlInputHidden idXmlUserPermissions;

	protected HtmlInputHidden idXmlViews;

	protected HtmlInputText idCategoryName;

	protected HtmlInputText idCategoryDesc;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.AddModifyCategory;
		}
	}

	public override bool DisabledInSharePointPermissionMode => true;

	private string GroupPermissionXml
	{
		get
		{
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			_category.GroupPermissions.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	private string UserPermissionXml
	{
		get
		{
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			_category.UserPermissions.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	private string ViewsXml
	{
		get
		{
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			DataSet dataSet = _category.Clone();
			DataTable dataTable = dataSet.Tables["SecurityCategoryObjects"];
			DataRow[] array = _category.SecurityCategoryObjects.Select(string.Concat("WSEC_OBJ_TYPE_UID='", PSSecurityObjectType.View, "'"));
			for (int i = 0; i < array.Length; i++)
			{
				dataTable.ImportRow(array[i]);
			}
			dataTable.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	protected XmlGridStructure PermissionsGridStruct
	{
		get
		{
			XmlGridStructure xmlGridStructure = new XmlGridStructure();
			XmlGridTextColumn value = new XmlGridTextColumn("WSEC_FEA_ACT_NAME", PJUtility.GetLocalizedString("ADMIN_GROUPS_NAME_LBL"), "WSEC_FEA_ACT_NAME", editable: false, isFiller: true, base.PjContext);
			XmlGridCheckboxColumn xmlGridCheckboxColumn = new XmlGridCheckboxColumn("ALLOW", PJUtility.GetLocalizedString("ADMIN_GROUPS_ALLOW_LBL"), "ALLOW", editable: true, base.PjContext);
			xmlGridCheckboxColumn.SuperEditable = true;
			XmlGridCheckboxColumn xmlGridCheckboxColumn2 = new XmlGridCheckboxColumn("DENY", PJUtility.GetLocalizedString("ADMIN_GROUPS_DENY_LBL"), "DENY", editable: true, base.PjContext);
			xmlGridCheckboxColumn2.SuperEditable = true;
			XmlGridImageColumn xmlGridImageColumn = new XmlGridImageColumn("ENABLED", "", "ENABLED", base.PjContext);
			xmlGridCheckboxColumn.EnableGroupCheckbox = true;
			xmlGridCheckboxColumn2.EnableGroupCheckbox = true;
			xmlGridImageColumn.Tooltip = "{" + _orgOrdinal + "}";
			xmlGridStructure.KeyColumn = "WSEC_FEA_ACT_UID";
			xmlGridStructure.Columns.Add(xmlGridImageColumn);
			xmlGridStructure.Columns.Add(value);
			xmlGridStructure.Columns.Add(xmlGridCheckboxColumn);
			xmlGridStructure.Columns.Add(xmlGridCheckboxColumn2);
			xmlGridStructure.ClientValidation = false;
			xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
			xmlGridStructure.AllowMultiSelect = false;
			xmlGridStructure.AllowRowInsert = false;
			xmlGridStructure.AllowRowDelete = false;
			xmlGridStructure.GroupDisplayColumn = "WSEC_FEA_ACT_NAME";
			xmlGridImageColumn.AddTranslation(PJUtility.GetLocalizedString("ADMIN_SHARED_ORG_DENY_TIP"), PJUtility.PWAImagePath("redx.gif"));
			xmlGridImageColumn.AddTranslation("", PJUtility.PWAImagePath("blank.gif"));
			xmlGridStructure.AddGroupColumn("PARENT_NAME", ListSortDirection.Ascending);
			xmlGridStructure.AddSortColumn("WSEC_FEA_ACT_NAME", ListSortDirection.Ascending);
			return xmlGridStructure;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		try
		{
			InitGlobals();
			InitControls();
			AddClientIdReferences();
		}
		catch (SoapException e2)
		{
			PSClientError pSClientError = new PSClientError(e2);
			PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
			for (int i = 0; i < allErrors.Length; i++)
			{
				if (allErrors[i].ErrId == PSErrorID.GeneralInvalidObject)
				{
					_error = PSErrorID.GeneralInvalidObject;
					break;
				}
			}
		}
		LogUserEngagement("AddModifyCategory");
	}

	protected void InitGlobals()
	{
		if (string.IsNullOrEmpty(((Page)(object)this).Request["categoryUid"]))
		{
			_categoryUid = PSUtility.NewSequentialUid();
			_category = new SecurityCategoriesDataSet();
			SecurityCategoriesDataSet.SecurityCategoriesRow securityCategoriesRow = _category.SecurityCategories.NewSecurityCategoriesRow();
			securityCategoriesRow.WSEC_CAT_UID = _categoryUid;
			securityCategoriesRow.WSEC_CAT_NAME = "";
			securityCategoriesRow.WSEC_CAT_DESC = "";
			_category.SecurityCategories.Rows.Add(securityCategoriesRow);
			_create = true;
			BindCategory();
		}
		else
		{
			_categoryUid = new Guid(((Page)(object)this).Request["categoryUid"]);
			_category = base.PjContext.PSI.SecurityWebService.ReadCategory(_categoryUid);
			BindCategory();
		}
		_hasUseAXControlPermission = true;
		_hasDownloadAXControlPermission = true;
		string text = ((Page)(object)this).Request["returnLocation"];
		short result = -1;
		if (!string.IsNullOrEmpty(text))
		{
			short.TryParse(text, out result);
		}
		_returnLocation = (ReturnLocation)result;
		if (_returnLocation != ReturnLocation.Undefined)
		{
			Guid.TryParse(((Page)(object)this).Request["returnResUid"], out _effectiveRightsResUid);
		}
	}

	private DataTable GetProjectNames(DataRow[] current, string guidCol)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		if (current != null || current.Length > 0)
		{
			DataSet dataSet = base.PjContext.PSI.PWAWebService.ProjectGuidsToNames(PSDBUtility.ExtractArrayOfSpecificKeysFromDataRows(current, guidCol));
			if (dataSet != null)
			{
				dataTable = dataSet.Tables[0];
			}
		}
		return dataTable;
	}

	private DataTable GetResourceNames(DataRow[] current, string guidCol)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		if (current != null || current.Length > 0)
		{
			DataSet dataSet = base.PjContext.PSI.PWAWebService.ResourceGuidsToNames(PSDBUtility.ExtractArrayOfSpecificKeysFromDataRows(current, guidCol));
			if (dataSet != null)
			{
				dataTable = dataSet.Tables[0];
			}
		}
		return dataTable;
	}

	protected void InitControls()
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ADDMODIFYCATEGORY");
		InitUsersAndGroupsSwapper();
		InitPermissionsGrid();
		InitViewsGrid();
		InitTemplateDropDownLists();
		bool flag = base.PjContext.PSI.PWAWebService.ProjectReadProjectCount() > 1000;
		DataSet dataSet = ((!flag) ? base.PjContext.PSI.PWAWebService.ProjectReadProjectsFiltered(string.Empty) : new DataSet());
		dataSet.Locale = CultureInfo.InvariantCulture;
		ProjectDataSet projectDataSet = new ProjectDataSet();
		projectDataSet.Locale = CultureInfo.InvariantCulture;
		DataRow[] current = _category.SecurityCategoryObjects.Select("WSEC_OBJ_TYPE_UID='" + PSSecurityObjectType.Project.ToString() + "'");
		DataTable dataTable = (flag ? GetProjectNames(current, "WSEC_OBJ_UID") : new DataTable());
		dataTable.Locale = CultureInfo.InvariantCulture;
		idSwpProjects.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_AVAILABLE_PROJECTS_TEXT"));
		idSwpProjects.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_SELECTED_PROJECTS_TEXT"));
		InitSwapper("projects", idSwpProjects, (dataSet.Tables.Count > 0) ? dataSet.Tables[0] : null, projectDataSet.Project, current, "PROJ_UID", "PROJ_NAME", "WSEC_OBJ_UID", "O", "$", "AdminReadFilteredProjects", flag, dataTable, "PROJ_UID", "PROJ_NAME");
		flag = base.PjContext.PSI.PWAWebService.ResourceReadResourceCount(0) > 1000;
		ResourceDataSet resourceDataSet = ((!flag) ? base.PjContext.PSI.PWAWebService.ResourceReadResourceListAll() : new ResourceDataSet());
		ResourceDataSet resourceDataSet2 = new ResourceDataSet();
		current = _category.SecurityCategoryObjects.Select("WSEC_OBJ_TYPE_UID='" + PSSecurityObjectType.Resource.ToString() + "'");
		dataTable = (flag ? GetResourceNames(current, "WSEC_OBJ_UID") : new DataTable());
		dataTable.Locale = CultureInfo.InvariantCulture;
		idSwpResources.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_AVAILABLE_RESOURCES_TEXT"));
		idSwpResources.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_SELECTED_RESOURCES_TEXT"));
		InitSwapper("resources", idSwpResources, resourceDataSet.Resources, resourceDataSet2.Resources, current, "RES_UID", "RES_NAME", "WSEC_OBJ_UID", "K", "$", "AdminReadFilteredResources", flag, dataTable, "RES_UID", "RES_NAME");
		InitCategoryDetailsSection();
		InitXmlData();
	}

	private void InitCategoryDetailsSection()
	{
		SecurityCategoriesDataSet.SecurityCategoriesRow securityCategoriesRow = _category.SecurityCategories.FindByWSEC_CAT_UID(_categoryUid);
		if (securityCategoriesRow != null)
		{
			idCategoryName.Value = securityCategoriesRow.WSEC_CAT_NAME;
			idCategoryDesc.Value = securityCategoriesRow.WSEC_CAT_DESC;
		}
		idCategoryName.ClientIDMode = ClientIDMode.Static;
		idCategoryDesc.ClientIDMode = ClientIDMode.Static;
		idCategoryName.MaxLength = 255;
		idCategoryDesc.MaxLength = 1000;
	}

	private void InitXmlData()
	{
		idXmlGroupPermissions.Value = GroupPermissionXml;
		idXmlUserPermissions.Value = UserPermissionXml;
		idXmlViews.Value = ViewsXml;
	}

	protected void InitTemplateDropDownLists()
	{
		SecurityTemplatesDataSet dataSource = base.PjContext.PSI.SecurityWebService.ReadTemplateList();
		idDdlCatTemplates.DataSource = dataSource;
		idDdlCatTemplates.DataMember = "SecurityTemplates";
		idDdlCatTemplates.DataTextField = "WSEC_TMPL_NAME";
		idDdlCatTemplates.DataValueField = "WSEC_TMPL_UID";
		idDdlCatTemplates.DataBind();
	}

	protected void BindCategory()
	{
		FillRulesArray(_projectRules, PSSecurityObjectType.Project);
		_projectRules[1] = !_projectRules[0];
		FillRulesArray(_resourceRules, PSSecurityObjectType.Resource);
		_resourceRules[1] = !_resourceRules[0];
	}

	protected void FillRulesArray(bool[] rulesArray, Guid objTypeUid)
	{
		if (rulesArray == null)
		{
			throw new ArgumentNullException("rulesArray");
		}
		DataRow[] array = _category.SecurityCategoryRules.Select("WSEC_OBJ_TYPE_UID='" + objTypeUid.ToString() + "'");
		Array.Clear(rulesArray, 0, rulesArray.Length);
		DataRow[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			SecurityCategoriesDataSet.SecurityCategoryRulesRow securityCategoryRulesRow = (SecurityCategoriesDataSet.SecurityCategoryRulesRow)array2[i];
			rulesArray[securityCategoryRulesRow.WSEC_OBJ_RULE_TYPE] = true;
		}
	}

	private static void RenameSwapperButtons(ItemSwapper swapper)
	{
		swapper.BtnRemoveAll.InnerHtml = PJUtility.GetLocalizedString("ADMIN_SHARED_ADD_ALL");
		swapper.BtnRemoveItem.InnerHtml = PJUtility.GetLocalizedString("ADMIN_SHARED_ADD");
		swapper.BtnRestoreItem.InnerHtml = PJUtility.GetLocalizedString("ADMIN_SHARED_REMOVE");
		swapper.BtnRestoreAll.InnerHtml = PJUtility.GetLocalizedString("ADMIN_SHARED_REMOVE_ALL");
		swapper.BtnRemoveAll.Attributes["title"] = "";
		swapper.BtnRemoveItem.Attributes["title"] = "";
		swapper.BtnRestoreItem.Attributes["title"] = "";
		swapper.BtnRestoreAll.Attributes["title"] = "";
		swapper.LblAlphaList.ToolTip = "";
		swapper.LblBetaList.ToolTip = "";
	}

	private void InitUserInformationForUGSwapper(ResourceDataSet usersDs, DataTable alphaSource, DataTable betaSource, int nameOrd, int valueOrd)
	{
		foreach (SecurityCategoriesDataSet.UserRelationsRow row in _category.UserRelations.Rows)
		{
			DataRow[] array = usersDs.Resources.Select("RES_UID='" + row.RES_UID.ToString() + "'");
			if (array.Length >= 1)
			{
				ResourceDataSet.ResourcesRow resourcesRow = array[0] as ResourceDataSet.ResourcesRow;
				DataRow dataRow = betaSource.NewRow();
				dataRow[nameOrd] = resourcesRow.RES_NAME ?? "";
				dataRow[valueOrd] = resourcesRow.RES_UID;
				betaSource.Rows.Add(dataRow);
				usersDs.Resources.RemoveResourcesRow(resourcesRow);
			}
		}
		foreach (ResourceDataSet.ResourcesRow row2 in usersDs.Resources.Rows)
		{
			DataRow dataRow2 = alphaSource.NewRow();
			dataRow2[nameOrd] = row2.RES_NAME ?? "";
			dataRow2[valueOrd] = row2.RES_UID;
			alphaSource.Rows.Add(dataRow2);
		}
	}

	private void InitUsersAndGroupsSwapper()
	{
		bool flag = base.PjContext.PSI.PWAWebService.ResourceReadResourceCount(1) > 1000;
		idSwpUsersAndGroups.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_CATEGORIES_AVAILABLE_USERS_AND_GROUPS"));
		idSwpUsersAndGroups.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_CATEGORIES_USERS_AND_GROUPS_WITH_PERMISSIONS"));
		idSwpUsersAndGroups.ListWidth = "15em";
		idSwpUsersAndGroups.AlphaListID = "usersAndGroups_Alpha";
		idSwpUsersAndGroups.BetaListID = "usersAndGroups_Beta";
		RenameSwapperButtons(idSwpUsersAndGroups);
		ResourceDataSet usersDs = ((!flag) ? base.PjContext.PSI.ResourceWebService.ReadUserList(ResourceActiveFilter.All) : new ResourceDataSet());
		SecurityGroupsDataSet securityGroupsDataSet = base.PjContext.PSI.SecurityWebService.ReadGroupList();
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		int ordinal = dataTable.Columns.Add("VALUE", typeof(string)).Ordinal;
		int ordinal2 = dataTable.Columns.Add("NAME", typeof(string)).Ordinal;
		DataTable dataTable2 = new DataTable();
		dataTable2.Locale = CultureInfo.InvariantCulture;
		ordinal = dataTable2.Columns.Add("VALUE", typeof(string)).Ordinal;
		ordinal2 = dataTable2.Columns.Add("NAME", typeof(string)).Ordinal;
		_groupGuids = PSDBUtility.GuidArrayToCommaDelimitedString(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(securityGroupsDataSet.SecurityGroups, "WSEC_GRP_UID"));
		foreach (SecurityCategoriesDataSet.GroupRelationsRow row in _category.GroupRelations.Rows)
		{
			DataRow[] array = securityGroupsDataSet.SecurityGroups.Select("WSEC_GRP_UID='" + row.WSEC_GRP_UID.ToString() + "'");
			SecurityGroupsDataSet.SecurityGroupsRow securityGroupsRow = null;
			if (array.Length != 0)
			{
				securityGroupsRow = array[0] as SecurityGroupsDataSet.SecurityGroupsRow;
				DataRow dataRow = dataTable.NewRow();
				dataRow[ordinal2] = "*" + securityGroupsRow.WSEC_GRP_NAME;
				dataRow[ordinal] = securityGroupsRow.WSEC_GRP_UID;
				dataTable.Rows.Add(dataRow);
				securityGroupsDataSet.SecurityGroups.RemoveSecurityGroupsRow(securityGroupsRow);
			}
		}
		if (!flag)
		{
			foreach (SecurityGroupsDataSet.SecurityGroupsRow row2 in securityGroupsDataSet.SecurityGroups.Rows)
			{
				DataRow dataRow2 = dataTable2.NewRow();
				dataRow2[ordinal2] = "*" + row2.WSEC_GRP_NAME;
				dataRow2[ordinal] = row2.WSEC_GRP_UID;
				dataTable2.Rows.Add(dataRow2);
			}
			InitUserInformationForUGSwapper(usersDs, dataTable2, dataTable, ordinal2, ordinal);
		}
		else
		{
			Guid[] array2 = PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(_category.UserRelations, "RES_UID");
			if (array2 != null)
			{
				ResourceDataSet resourceDataSet = base.PjContext.PSI.PWAWebService.ResourceUserGuidsToNames(array2);
				foreach (ResourceDataSet.ResourcesRow row3 in resourceDataSet.Resources.Rows)
				{
					DataRow dataRow3 = dataTable.NewRow();
					dataRow3[ordinal2] = row3.RES_NAME ?? "";
					dataRow3[ordinal] = row3.RES_UID;
					dataTable.Rows.Add(dataRow3);
				}
			}
		}
		ItemSwapper.SetSortedSource(dataTable2, "NAME", idSwpUsersAndGroups.AlphaSelect);
		idSwpUsersAndGroups.AlphaSelect.DataTextField = "NAME";
		idSwpUsersAndGroups.AlphaSelect.DataValueField = "VALUE";
		ItemSwapper.SetSortedSource(dataTable, "NAME", idSwpUsersAndGroups.BetaSelect);
		idSwpUsersAndGroups.BetaSelect.DataTextField = "NAME";
		idSwpUsersAndGroups.BetaSelect.DataValueField = "VALUE";
		idSwpUsersAndGroups.BetaSelect.Multiple = false;
		idSwpUsersAndGroups.EnableFiltering = flag;
		idSwpUsersAndGroups.FilterPSICallIsPwaWebMethod = true;
		idSwpUsersAndGroups.FilterPSIMethod = "AdminReadFilteredUsersAndGroups";
	}

	protected void InitPermissionsGrid()
	{
		if (idGrdPermissions == null)
		{
			idGrdPermissions = new XmlGrid("idGrdPermissions");
		}
		if (!PermGrid.Controls.Contains(idGrdPermissions))
		{
			PermGrid.Controls.Add(idGrdPermissions);
		}
		PermissionDataSet permissionDataSet = base.PjContext.PSI.SecurityWebService.ReadCategoryPermissions();
		DataColumn dataColumn = new DataColumn("ALLOW", typeof(string));
		dataColumn.DefaultValue = "0";
		permissionDataSet.Actions.Columns.Add(dataColumn);
		dataColumn = new DataColumn("DENY", typeof(string));
		dataColumn.DefaultValue = "0";
		permissionDataSet.Actions.Columns.Add(dataColumn);
		dataColumn = new DataColumn("PARENT_NAME", typeof(string), "Parent.WSEC_FEA_ACT_NAME");
		permissionDataSet.Actions.Columns.Add(dataColumn);
		AddEnabledColumn(permissionDataSet);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idGrdPermissions.GridStructure = PermissionsGridStruct;
			idGrdPermissions.HeaderStyle.Height = new Unit(22);
		}
		idGrdPermissions.DataSource = permissionDataSet.Actions;
		idGrdPermissions.AllowSorting = false;
		idGrdPermissions.AllowPaging = false;
		idGrdPermissions.BackImageUrl = "";
		idGrdPermissions.DataBind();
	}

	protected void InitViewsGrid()
	{
		if (idGrdViews == null)
		{
			idGrdViews = new XmlGrid("idGrdViews");
		}
		if (!ViewsGrid.Controls.Contains(idGrdViews))
		{
			ViewsGrid.Controls.Add(idGrdViews);
		}
		PWAViewReportsDataSet pWAViewReportsDataSet = base.PjContext.PSI.ViewWebService.ReadViewSummaries();
		DataColumn dataColumn = new DataColumn("ADD", typeof(string));
		dataColumn.DefaultValue = "0";
		pWAViewReportsDataSet.ViewReports.Columns.Add(dataColumn);
		PWAViewReportsDataSet.ViewReportsRow viewReportsRow = pWAViewReportsDataSet.ViewReports.FindByWVIEW_UID(ViewConstants.MyTimesheetViewUID);
		if (viewReportsRow != null)
		{
			pWAViewReportsDataSet.ViewReports.RemoveViewReportsRow(viewReportsRow);
		}
		pWAViewReportsDataSet.AcceptChanges();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idGrdViews.GridStructure = GetViewsGridStruct(base.PjContext);
			idGrdViews.HeaderStyle.Height = new Unit(22);
		}
		idGrdViews.DataSource = pWAViewReportsDataSet.ViewReports;
		idGrdViews.AllowSorting = false;
		idGrdViews.AllowPaging = false;
		idGrdViews.BackImageUrl = "";
		idGrdViews.DataBind();
	}

	internal static XmlGridStructure GetViewsGridStruct(PJContext pjContext)
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("WVIEW_NAME", PJUtility.GetLocalizedString("ADMIN_ADDMODIFYCATEGORY_NAME_LBL"), "WVIEW_NAME", editable: false, isFiller: true, pjContext);
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridTextColumn.AddTranslation(0, PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_PROJECT"));
		xmlGridTextColumn.AddTranslation(1, PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_PROJECT_CENTER"));
		xmlGridTextColumn.AddTranslation(2, PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_ASSIGNMENT"));
		xmlGridTextColumn.AddTranslation(3, PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_RESOURCE_CENTER"));
		xmlGridTextColumn.AddTranslation(5, PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_MY_WORK"));
		xmlGridTextColumn.AddTranslation(6, PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_RESOURCE_PLANS"));
		xmlGridTextColumn.AddTranslation(7, PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_TEAM_ASSIGNMENTS"));
		xmlGridTextColumn.AddTranslation(8, PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_TEAM_BUILDER"));
		xmlGridTextColumn.AddTranslation(9, PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_TIMESHEET"));
		xmlGridTextColumn.AddTranslation(10, PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_ANALYSIS"));
		xmlGridTextColumn.AddTranslation(11, PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_ANALYSIS_PROJECT_SELECTION"));
		xmlGridTextColumn.AddTranslation(12, PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_RESOURCE_REQUESTS"));
		xmlGridTextColumn.AddTranslation(13, PJUtility.GetLocalizedString("ADMIN_VIEWSMAIN_VIEW_TYPE_PROJECT_ENGAGEMENT"));
		XmlGridCheckboxColumn xmlGridCheckboxColumn = new XmlGridCheckboxColumn("ADD", PJUtility.GetLocalizedString("ADMIN_CATEGORIES_ADD_VIEW_LBL"), "ADD", editable: true, pjContext);
		xmlGridCheckboxColumn.SuperEditable = true;
		xmlGridCheckboxColumn.EnableGroupCheckbox = true;
		xmlGridStructure.Columns.Add(xmlGridCheckboxColumn);
		xmlGridStructure.KeyColumn = "WVIEW_UID";
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		xmlGridStructure.GroupDisplayColumn = "WVIEW_NAME";
		xmlGridStructure.AddGroupColumn("WVIEW_TYPE", ListSortDirection.Ascending);
		xmlGridStructure.AddSortColumn("WVIEW_NAME", ListSortDirection.Ascending);
		return xmlGridStructure;
	}

	private void AddEnabledColumn(PermissionDataSet ds)
	{
		DataColumn dataColumn = new DataColumn("ENABLED", typeof(string));
		dataColumn.DefaultValue = "";
		ds.Actions.Columns.Add(dataColumn);
		_orgOrdinal = dataColumn.Ordinal;
	}

	private static void InitSwapper(string name, ItemSwapper swapper, DataTable alphaSource, DataTable betaSource, DataRow[] current, string uidField, string nameField, string currentUidField, string alphaKey, string betaKey, string filterPSI, bool filterEnabled, DataTable guidsToNames, string guidCol, string nameCol)
	{
		swapper.FilterPSICallIsPwaWebMethod = true;
		swapper.FilterPSIMethod = filterPSI;
		swapper.EnableFiltering = filterEnabled;
		swapper.ListWidth = "15em";
		swapper.LblAlphaList.AccessKey = alphaKey;
		swapper.LblBetaList.AccessKey = betaKey;
		swapper.AlphaListID = name + "_Alpha";
		swapper.BetaListID = name + "_Beta";
		RenameSwapperButtons(swapper);
		if (!filterEnabled)
		{
			foreach (DataRow dataRow in current)
			{
				DataRow[] array = alphaSource.Select(uidField + "='" + dataRow[currentUidField].ToString() + "'");
				DataRow dataRow2 = null;
				if (array.Length != 0)
				{
					dataRow2 = array[0];
					DataRow dataRow3 = betaSource.NewRow();
					dataRow3[nameField] = dataRow2[nameField];
					dataRow3[uidField] = dataRow2[uidField];
					betaSource.Rows.Add(dataRow3);
					alphaSource.Rows.Remove(dataRow2);
				}
			}
		}
		else
		{
			foreach (DataRow row in guidsToNames.Rows)
			{
				DataRow dataRow5 = betaSource.NewRow();
				dataRow5[nameField] = row[nameCol];
				dataRow5[uidField] = row[guidCol];
				betaSource.Rows.Add(dataRow5);
			}
		}
		ItemSwapper.SetSortedSource(alphaSource, nameCol, swapper.AlphaSelect);
		swapper.AlphaSelect.DataTextField = nameField;
		swapper.AlphaSelect.DataValueField = uidField;
		ItemSwapper.SetSortedSource(betaSource, nameCol, swapper.BetaSelect);
		swapper.BetaSelect.DataTextField = nameField;
		swapper.BetaSelect.DataValueField = uidField;
	}

	protected void AddClientIdReferences()
	{
		AddClientIDReference(idGrdViews);
		AddClientIDReference(idGrdPermissions);
		AddClientIDReference(idXmlGroupPermissions);
		AddClientIDReference(idXmlUserPermissions);
		AddClientIDReference(idXmlViews);
	}

	protected override string ProcessCallback(string arg)
	{
		return new AddModifyCategoryPageCallBack().ProcessCallBack(arg);
	}
}
