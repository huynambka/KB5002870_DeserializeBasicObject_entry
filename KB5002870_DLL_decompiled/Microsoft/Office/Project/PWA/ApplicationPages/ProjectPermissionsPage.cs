using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ProjectPermissionsPage : ProjectPermissionsBase, IPostBackEventHandler
{
	protected internal const string SELECTED = "SELECTED";

	protected internal const string PERMISSIONS = "PERMISSIONS";

	protected XmlGrid idGrid;

	protected HtmlContainerControl idDivEmptyGridFeedback;

	protected PermissionDataSet.ActionsDataTable _actionsDataTable;

	public override Guid PageUID => PageGuid.ProjectPermissions;

	public override bool DisabledInSharePointPermissionMode => true;

	public override bool CheckPagePermission()
	{
		return true;
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		CheckUserPagePermissions();
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_PROJECTPERMISSIONS");
		AddClientIDReferences();
		InitRibbon();
		InitMemberVariables();
		LogUserEngagement("ProjectPermissions");
	}

	private void InitRibbon()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		InitRibbon(RibbonTab.Ribbon_Tabs_ProjectPermissions_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_ProjectPermissions_Home }, null);
		List<IRibbonCommand> list = new List<IRibbonCommand>();
		list.Add((IRibbonCommand)new SPRibbonPostBackCommand("RemovePerm", (IPostBackEventHandler)this));
		SPRibbonScriptManager val = new SPRibbonScriptManager();
		val.RegisterHandleCommandFunction((Control)(object)this, "handleCommand", (IEnumerable<IRibbonCommand>)list);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("ps.projectmanagers.js"), false, false);
	}

	protected override void OnPreRender(EventArgs e)
	{
		InitXmlGrid();
		base.OnPreRender(e);
	}

	private void CheckUserPagePermissions()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		ExtractProjectUID();
		if (!PJContext.Current.Security.AccessCheckProject(PSSecurityCategoryPermission.ManageBasicProjectSecurity, _projectUID.Value))
		{
			throw new SPException(AccessDeniedErrorMessage);
		}
	}

	private void ExtractProjectUID()
	{
		string empty = string.Empty;
		_projectUID = ProjectPermissionsBase.GetProjectUIDFromRequest(propertyName: ((Control)(object)this).Page.IsPostBack ? _hiddenProjectUID.UniqueID : "ProjectUID", request: ((Page)(object)this).Request);
		if (!_projectUID.HasValue)
		{
			_projectUID = new Guid(((Control)(object)this).Page.Request["_projectUID"]);
		}
		if (!_projectUID.HasValue)
		{
			ProjectPermissionsBase.ThrowInvalidFormDataSPException();
		}
	}

	private void InitMemberVariables()
	{
		ProjectPermissionsBase.PageTitleToken = "VIEWS_PROJECTPERMISSIONS_PROJECT_PERMISSIONS_PAGE_TITLE";
		_hiddenProjectUID.Value = _projectUID.Value.ToString();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			_hiddenReturnLocation.Value = ProjectPermissionsBase.GetReturnLocationFromRequest(((Page)(object)this).Request).ToString();
		}
		Guid[] projUids = new Guid[1] { _projectUID.Value };
		_securityGroupsDS = base.PjContext.PSI.PWAWebService.SecurityReadGroupListUsingCategoryPermissionCheck(projUids);
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		SPRibbonPostBackEvent val = SPRibbonPostBackCommand.DeserializePostBackEvent(eventArgument);
		string id;
		if ((id = val.Id) != null && id == "RemovePerm")
		{
			DeletePermissions(idGrid.SelectedRowIDs);
		}
	}

	protected void DeletePermissions(string[] userAndGroupGUIDs)
	{
		List<Guid> list = new List<Guid>();
		List<Guid> list2 = new List<Guid>();
		_groups.Clear();
		foreach (SecurityGroupsDataSet.SecurityGroupsRow securityGroup in _securityGroupsDS.SecurityGroups)
		{
			_groups.Add(securityGroup.WSEC_GRP_UID);
		}
		foreach (string g in userAndGroupGUIDs)
		{
			Guid item = new Guid(g);
			if (_groups.Contains(item))
			{
				list2.Add(item);
			}
			else
			{
				list.Add(item);
			}
		}
		SecurityProjectCategoriesDataSet ds = new SecurityProjectCategoriesDataSet();
		ds = base.PjContext.PSI.SecurityWebService.ReadProjectCategory(_projectUID.Value);
		SecurityProjectCategoriesDataSet.ProjectCategoriesDataTable projectCategories = ds.ProjectCategories;
		SecurityProjectCategoriesDataSet.UserRelationsDataTable userRelations = ds.UserRelations;
		SecurityProjectCategoriesDataSet.GroupRelationsDataTable groupRelations = ds.GroupRelations;
		_ = (Guid)projectCategories.Rows[0]["WSEC_CAT_UID"];
		if (userRelations.Rows.Count == list.Count && groupRelations.Rows.Count == list2.Count)
		{
			base.PjContext.TryPSITag(1405312u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				psi.SecurityWebService.DeleteProjectCategories(new Guid[1] { _projectUID.Value });
			}, delegate(PSI psi, PSClientError err)
			{
				ProcessError(PJUtility.GetLocalizedString("VIEWS_PROJECTPERMISSIONS_ERROR_TITLE"), err);
			}, () => false);
			return;
		}
		foreach (Guid item2 in list)
		{
			SecurityProjectCategoriesDataSet.UserRelationsRow userRelationsRow = (SecurityProjectCategoriesDataSet.UserRelationsRow)userRelations.Select(PJUtility.FormatString("{0} = '{1}'", "RES_UID", item2))[0];
			userRelationsRow.Delete();
		}
		foreach (Guid item3 in list2)
		{
			SecurityProjectCategoriesDataSet.GroupRelationsRow groupRelationsRow = (SecurityProjectCategoriesDataSet.GroupRelationsRow)groupRelations.Select(PJUtility.FormatString("{0} = '{1}'", "WSEC_GRP_UID", item3))[0];
			groupRelationsRow.Delete();
		}
		base.PjContext.TryPSITag(1405313u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			psi.SecurityWebService.UpdateProjectCategories(ds);
		}, delegate(PSI psi, PSClientError err)
		{
			ProcessError(PJUtility.GetLocalizedString("VIEWS_PROJECTPERMISSIONS_ERROR_TITLE"), err);
		}, () => false);
	}

	private void InitXmlGrid()
	{
		DataTable dataTable = GetDataTable();
		if (idGrid != null && dataTable.Rows.Count > 0)
		{
			if (!((Control)(object)this).Page.IsPostBack)
			{
				idGrid.GridStructure = GetGridStruct(base.PjContext);
				idGrid.HeaderStyle.Height = new Unit(22);
			}
			idGrid.Width = new Unit("100%", CultureInfo.InvariantCulture);
			idGrid.DataSource = dataTable;
			idGrid.AllowSorting = true;
			idGrid.AllowPaging = false;
			idGrid.BackImageUrl = "";
			idGrid.DataBind();
		}
		else
		{
			idGrid.Visible = false;
			idDivEmptyGridFeedback.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
		}
	}

	internal static XmlGridStructure GetGridStruct(PJContext pjContext)
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridTextColumn value = new XmlGridTextColumn("NAME", PJUtility.GetLocalizedString("VIEWS_PROJECTPERMISSIONS_USERSGROUPS_COL_TEXT"), "NAME", editable: false, pjContext);
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("PERMISSIONS", PJUtility.GetLocalizedString("VIEWS_PROJECTPERMISSIONS_PERMISSIONS_COL_TEXT"), "PERMISSIONS", editable: false, pjContext);
		xmlGridTextColumn.WrapText = true;
		xmlGridStructure.KeyColumn = "VALUE";
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.AddSortColumn("NAME", ListSortDirection.Ascending);
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.WebStyle;
		xmlGridStructure.AllowMultiSelect = true;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		return xmlGridStructure;
	}

	private DataTable GetDataTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		int ordinal = dataTable.Columns.Add("VALUE", typeof(string)).Ordinal;
		int ordinal2 = dataTable.Columns.Add("NAME", typeof(string)).Ordinal;
		dataTable.Columns.Add(new DataColumn("PERMISSIONS", typeof(string)));
		dataTable.Columns.Add(new DataColumn("SELECTED", typeof(bool)));
		SecurityProjectCategoriesDataSet securityProjectCategoriesDataSet = base.PjContext.PSI.SecurityWebService.ReadProjectCategory(_projectUID.Value);
		if (securityProjectCategoriesDataSet != null)
		{
			SecurityGroupsDataSet.SecurityGroupsDataTable securityGroups = _securityGroupsDS.SecurityGroups;
			SecurityProjectCategoriesDataSet.GroupRelationsDataTable groupRelations = securityProjectCategoriesDataSet.GroupRelations;
			SecurityProjectCategoriesDataSet.GroupPermissionsDataTable groupPermissions = securityProjectCategoriesDataSet.GroupPermissions;
			foreach (SecurityProjectCategoriesDataSet.GroupRelationsRow item in groupRelations)
			{
				SecurityProjectCategoriesDataSet.GroupPermissionsRow[] rows = (SecurityProjectCategoriesDataSet.GroupPermissionsRow[])groupPermissions.Select(PJUtility.FormatString("{0} = '{1}'", "WSEC_GRP_UID", item.WSEC_GRP_UID));
				SecurityGroupsDataSet.SecurityGroupsRow securityGroupsRow = securityGroups.FindByWSEC_GRP_UID(item.WSEC_GRP_UID);
				DataRow dataRow = dataTable.NewRow();
				dataRow[ordinal] = securityGroupsRow.WSEC_GRP_UID;
				dataRow[ordinal2] = "*" + securityGroupsRow.WSEC_GRP_NAME;
				dataRow["PERMISSIONS"] = GetPermissionsStrings(rows);
				dataRow["SELECTED"] = false;
				dataTable.Rows.Add(dataRow);
			}
			Guid[] projUids = new Guid[1] { _projectUID.Value };
			ResourceDataSet resourceDataSet = base.PjContext.PSI.PWAWebService.ResourceReadUserListUsingCategoryPermissionCheck(ResourceActiveFilter.All, projUids);
			SecurityProjectCategoriesDataSet.UserRelationsDataTable userRelations = securityProjectCategoriesDataSet.UserRelations;
			SecurityProjectCategoriesDataSet.UserPermissionsDataTable userPermissions = securityProjectCategoriesDataSet.UserPermissions;
			foreach (SecurityProjectCategoriesDataSet.UserRelationsRow item2 in userRelations)
			{
				SecurityProjectCategoriesDataSet.UserPermissionsRow[] rows2 = (SecurityProjectCategoriesDataSet.UserPermissionsRow[])userPermissions.Select(PJUtility.FormatString("{0} = '{1}'", "RES_UID", item2.RES_UID));
				ResourceDataSet.ResourcesRow resourcesRow = resourceDataSet.Resources.FindByRES_UID(item2.RES_UID);
				DataRow dataRow = dataTable.NewRow();
				dataRow[ordinal] = resourcesRow.RES_UID;
				dataRow[ordinal2] = resourcesRow.RES_NAME;
				dataRow["PERMISSIONS"] = GetPermissionsStrings(rows2);
				dataRow["SELECTED"] = false;
				dataTable.Rows.Add(dataRow);
			}
		}
		dataTable.DefaultView.Sort = "NAME";
		return dataTable;
	}

	private string GetPermissionsStrings(DataRow[] rows)
	{
		string localizedString = PJUtility.GetLocalizedString("VIEWS_PROJECTPERMISSIONS_PERMISSIONS_DELIMITER");
		string empty = string.Empty;
		if (_actionsDataTable == null)
		{
			PermissionDataSet permissionDataSet = base.PjContext.PSI.SecurityWebService.ReadProjectCategoryPermissionsAll();
			_actionsDataTable = permissionDataSet.Actions;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (DataRow dataRow in rows)
		{
			PermissionDataSet.ActionsRow actionsRow = (PermissionDataSet.ActionsRow)_actionsDataTable.Select(PJUtility.FormatString("{0} = '{1}'", "WSEC_FEA_ACT_UID", dataRow["WSEC_FEA_ACT_UID"].ToString()))[0];
			stringBuilder.Append(actionsRow.WSEC_FEA_ACT_NAME + localizedString);
		}
		empty = stringBuilder.ToString();
		return empty.TrimEnd(localizedString.ToCharArray());
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(_hiddenProjectUID);
		AddClientIDReference(_hiddenReturnLocation);
	}
}
