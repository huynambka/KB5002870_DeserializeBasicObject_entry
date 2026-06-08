using System;
using System.ComponentModel;
using System.Data;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ManageGroupsPage : PJWebPage
{
	internal const string SELECTED = "SELECTED";

	private DateTime _lastSyncTime;

	protected Toolbar _toolbar;

	protected ToolbarButton btnAdd;

	protected ToolbarButton btnDelete;

	protected ToolbarButton btnSyncAD;

	protected XmlGrid idGrdGroups;

	private DateTime LastSyncTime
	{
		get
		{
			if (_lastSyncTime == DateTime.MinValue)
			{
				_lastSyncTime = PJUtility.ConvertUtcToLocal(base.PjContext.PSI.AdminWebService.GetActiveDirectorySyncGroupSettings().LastUpdateTime);
			}
			return _lastSyncTime;
		}
	}

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ManageGroups;
		}
	}

	public override bool DisabledInSharePointPermissionMode => true;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		InitControls();
		AddClientIdReferences();
		LogUserEngagement("ManageGroups");
	}

	private void InitControls()
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_MANAGEGROUPS");
		InitToolbar();
		InitGroupsXmlGrid();
	}

	private void InitGroupsXmlGrid()
	{
		SecurityGroupsDataSet securityGroupsDataSet = base.PjContext.PSI.PWAWebService.SecurityReadGroupSummariesAll();
		DataColumn dataColumn = new DataColumn("SELECTED", typeof(bool));
		dataColumn.DefaultValue = "0";
		securityGroupsDataSet.SecurityGroups.Columns.Add(dataColumn);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idGrdGroups.GridStructure = GetidGrdGroupsStruct();
			idGrdGroups.HeaderStyle.Height = new Unit(22);
		}
		idGrdGroups.DataSource = securityGroupsDataSet.SecurityGroups;
		idGrdGroups.AllowSorting = true;
		idGrdGroups.AllowPaging = true;
		idGrdGroups.PageSize = 100;
		idGrdGroups.BackImageUrl = "";
		idGrdGroups.DataBind();
	}

	private XmlGridStructure GetidGrdGroupsStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("WSEC_GRP_NAME", GetLocalizedString("ADMIN_GROUPS_TABLE_NAME"), "WSEC_GRP_NAME", editable: false, base.PjContext);
		XmlGridTextColumn value = new XmlGridTextColumn("WSEC_GRP_DESC", GetLocalizedString("ADMIN_GROUPS_TABLE_DESCRIPTION"), "WSEC_GRP_DESC", editable: false, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("WSEC_GRP_AD_GROUP", GetLocalizedString("ADMIN_GROUPS_TABLE_AD_GROUP"), "WSEC_GRP_AD_GROUP", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("WSEC_GRP_AD_LOG", GetLocalizedString("ADMIN_GROUPS_TABLE_LAST_SYNC"), "WSEC_GRP_AD_LOG", editable: false, base.PjContext);
		xmlGridStructure.KeyColumn = "WSEC_GRP_UID";
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridTextColumn.AddTranslation((short)0, "");
		xmlGridTextColumn.AddTranslation((short)1, PJUtility.GetLocalizedString("ADMIN_MANAGEGROUPS_ADSYNC_PARTIALFAIL_SHORTSTATUS", base.PjTextConverter.Date.ToString(LastSyncTime)));
		xmlGridTextColumn.AddTranslation((short)2, PJUtility.GetLocalizedString("ADMIN_MANAGEGROUPS_ADSYNC_FAIL_SHORTSTATUS", base.PjTextConverter.Date.ToString(LastSyncTime)));
		xmlGridTextColumn.AddTranslation((short)3, PJUtility.GetLocalizedString("ADMIN_MANAGEGROUPS_ADSYNC_IN_PROGRESS_SHORTSTATUS"));
		xmlGridTextColumn.AddTranslation((short)4, PJUtility.GetLocalizedString("ADMIN_MANAGEGROUPS_ADSYNC_GROUP_NOT_FOUND_SHORTSTATUS"));
		xmlGridTextColumn.AddTranslation((short)5, PJUtility.GetLocalizedString("ADMIN_MANAGEGROUPS_ADSYNC_SUCCEEDED_SHORTSTATUS", base.PjTextConverter.Date.ToString(LastSyncTime)));
		xmlGridStructure.AddSortColumn("WSEC_GRP_NAME", ListSortDirection.Ascending);
		xmlGridLinkColumn.Url = "javascript:Group_CreateResponse('{0}')";
		xmlGridLinkColumn.Tooltip = PJUtility.GetLocalizedString("ADMIN_MANAGEGROUPS_NAME_TIP");
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		xmlGridStructure.SelectionType = XmlGridSelection.WebStyle;
		return xmlGridStructure;
	}

	private void InitToolbar()
	{
		btnAdd = new ToolbarButton("AddGroup", GetLocalizedString("ADMIN_GROUPS_BTN_ADD_GROUP"), GetLocalizedString("ADMIN_GROUPS_BTN_ADD_GROUP"), "G", PJUtility.PWAImagePath("newitem.gif"), GetLocalizedString("ADMIN_GROUPS_BTN_ADD_GROUP"), null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		btnDelete = new ToolbarButton("DeleteGroup", GetLocalizedString("ADMIN_GROUPS_BTN_DELETE_GROUP"), GetLocalizedString("ADMIN_GROUPS_BTN_DELETE_GROUP"), "G", PJUtility.PWAImagePath("delete.gif"), GetLocalizedString("ADMIN_GROUPS_BTN_DELETE_GROUP"), null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None);
		btnAdd.OnClientClick = "Group_AddNewGroup();";
		btnDelete.OnClientClick = "Group_DeleteSelectedGroups();";
		_toolbar.PjContext = base.PjContext;
		_toolbar.Add(btnAdd);
		_toolbar.Add(btnDelete);
		btnSyncAD = new ToolbarButton("SyncUser", GetLocalizedString("ADMIN_MANAGEGROUPS_ADSYNC_OPTIONS_BUTTON_TEXT"), GetLocalizedString("ADMIN_MANAGEGROUPS_ADSYNC_OPTIONS_BUTTON_TEXT"), "$", PJUtility.PWAImagePath("syncuser.gif"), GetLocalizedString("ADMIN_MANAGEGROUPS_ADSYNC_OPTIONS_BUTTON_TEXT"), null, fDisplayState: true, base.PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ManageActiveDirectorySettings], ToolbarButton.TriState.None, isReadOnlySafe: true);
		btnSyncAD.OnClientClick = "SyncADGroupSettings();";
		_toolbar.Add(btnSyncAD);
	}

	private void AddClientIdReferences()
	{
		AddClientIDReference(_toolbar);
		AddClientIDReference(idGrdGroups);
	}

	protected override string ProcessCallback(string arg)
	{
		return new ManageGroupsCallBack().ProcessCallBack(arg);
	}
}
