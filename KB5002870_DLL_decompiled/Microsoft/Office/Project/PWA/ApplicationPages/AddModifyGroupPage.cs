using System;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class AddModifyGroupPage : PJWebPage
{
	protected enum ReturnLocation
	{
		Undefined = -1,
		EffectiveRights = 3
	}

	protected internal const string ALLOW = "ALLOW";

	protected internal const string DENY = "DENY";

	protected internal const string PARENT_NAME = "PARENT_NAME";

	protected internal const string ENABLED = "ENABLED";

	protected Guid _groupUid;

	protected SecurityGroupsDataSet _group;

	protected PSErrorID _error;

	protected XmlGrid idGrdCatPerms;

	protected XmlGrid idGrdGlobalPerms;

	protected bool _create;

	protected int _orgOrdinal;

	protected ReturnLocation _returnLocation;

	protected Guid _effectiveRightsResUid;

	protected ItemSwapper idSwpUsers;

	protected ItemSwapper idSwpCategories;

	protected Label idSwpUsersCaption;

	protected PlaceHolder CatPermGrid;

	protected PlaceHolder GlobalPermGrid;

	protected DropDownList idDdlCatTemplates;

	protected DropDownList idDdlGlobalTemplates;

	protected InputFormSection idFormSectionADGroupSyncDetails;

	protected ClientPeoplePicker _adGroupSyncEditor;

	protected HtmlInputText idGroupName;

	protected HtmlInputText idGroupDesc;

	protected HtmlInputHidden idXmlGroup;

	protected HtmlInputHidden idXmlCategoryPermissions;

	protected HtmlInputHidden idXmlGlobalPermissions;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.AddModifyGroup;
		}
	}

	public override bool DisabledInSharePointPermissionMode => true;

	protected string GroupXml
	{
		get
		{
			if (_group == null)
			{
				return string.Empty;
			}
			using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
			_group.SecurityGroups.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	protected string GlobalPermissionXml
	{
		get
		{
			if (_group == null)
			{
				return string.Empty;
			}
			using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
			_group.GlobalPermissions.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	protected string PermissionXml
	{
		get
		{
			if (_group == null)
			{
				return string.Empty;
			}
			using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
			_group.CategoryPermissions.WriteXml(stringWriter);
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	private XmlGridStructure CatPermsGridStruct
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
			xmlGridImageColumn.Tooltip = "{" + _orgOrdinal + "}";
			xmlGridImageColumn.AddTranslation(PJUtility.GetLocalizedString("ADMIN_SHARED_ORG_DENY_TIP"), PJUtility.PWAImagePath("redx.gif"));
			xmlGridImageColumn.AddTranslation("", PJUtility.PWAImagePath("blank.gif"));
			xmlGridCheckboxColumn.EnableGroupCheckbox = true;
			xmlGridCheckboxColumn2.EnableGroupCheckbox = true;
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
			xmlGridStructure.AddGroupColumn("PARENT_NAME", ListSortDirection.Ascending);
			xmlGridStructure.AddSortColumn("WSEC_FEA_ACT_NAME", ListSortDirection.Ascending);
			return xmlGridStructure;
		}
	}

	private XmlGridStructure GlobalPermsGridStruct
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
			xmlGridImageColumn.Tooltip = "{" + _orgOrdinal + "}";
			xmlGridImageColumn.AddTranslation(PJUtility.GetLocalizedString("ADMIN_SHARED_ORG_DENY_TIP"), PJUtility.PWAImagePath("redx.gif"));
			xmlGridImageColumn.AddTranslation("", PJUtility.PWAImagePath("blank.gif"));
			xmlGridCheckboxColumn.EnableGroupCheckbox = true;
			xmlGridCheckboxColumn2.EnableGroupCheckbox = true;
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
			xmlGridStructure.AddGroupColumn("PARENT_NAME", ListSortDirection.Ascending);
			xmlGridStructure.AddSortColumn("WSEC_FEA_ACT_NAME", ListSortDirection.Ascending);
			return xmlGridStructure;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		((Page)(object)this).ClientScript.RegisterForEventValidation(idDdlCatTemplates.UniqueID);
		((Page)(object)this).ClientScript.RegisterForEventValidation(idDdlGlobalTemplates.UniqueID);
		base.Render(writer);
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
		LogUserEngagement("AddModifyGroup");
	}

	protected void InitGlobals()
	{
		if (string.IsNullOrEmpty(((Page)(object)this).Request["groupUid"]))
		{
			_groupUid = PSUtility.NewSequentialUid();
			_group = new SecurityGroupsDataSet();
			SecurityGroupsDataSet.SecurityGroupsRow securityGroupsRow = _group.SecurityGroups.NewSecurityGroupsRow();
			securityGroupsRow.WSEC_GRP_UID = _groupUid;
			securityGroupsRow.WSEC_GRP_NAME = "";
			securityGroupsRow.WSEC_GRP_DESC = "";
			securityGroupsRow.WSEC_GRP_AD_GROUP = "";
			_group.SecurityGroups.Rows.Add(securityGroupsRow);
			_create = true;
		}
		else
		{
			_groupUid = new Guid(((Page)(object)this).Request["groupUid"]);
			_group = base.PjContext.PSI.SecurityWebService.ReadGroup(_groupUid);
		}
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

	protected void InitControls()
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ADDMODIFYGROUP");
		InitUsersSwapper();
		InitCatSwapper();
		InitCatPermsGrid();
		InitGlobalPermsGrid();
		InitTemplateDropDownLists();
		InitADSync();
		InitGroupDetailsSection();
		InitXMLData();
	}

	private void InitGroupDetailsSection()
	{
		SecurityGroupsDataSet.SecurityGroupsRow securityGroupsRow = _group.SecurityGroups.FindByWSEC_GRP_UID(_groupUid);
		if (securityGroupsRow != null)
		{
			idGroupName.Value = securityGroupsRow.WSEC_GRP_NAME;
			idGroupDesc.Value = securityGroupsRow.WSEC_GRP_DESC;
		}
		idGroupName.ClientIDMode = ClientIDMode.Static;
		idGroupDesc.ClientIDMode = ClientIDMode.Static;
		idGroupName.MaxLength = 255;
		idGroupDesc.MaxLength = 1000;
	}

	private void InitXMLData()
	{
		idXmlGroup.Value = GroupXml;
		idXmlCategoryPermissions.Value = PermissionXml;
		idXmlGlobalPermissions.Value = GlobalPermissionXml;
	}

	private void InitADSync()
	{
		bool flag = base.PjContext.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ManageActiveDirectorySettings];
		InputFormSection obj = idFormSectionADGroupSyncDetails;
		bool visible = (((WebControl)(object)_adGroupSyncEditor).Enabled = flag);
		((Control)(object)obj).Visible = visible;
		if (!flag)
		{
			return;
		}
		SecurityGroupsDataSet.SecurityGroupsRow securityGroupsRow = _group.SecurityGroups.FindByWSEC_GRP_UID(_groupUid);
		if (!securityGroupsRow.IsWSEC_GRP_AD_GUIDNull())
		{
			ActiveDirectoryGroup[] array = base.PjContext.PSI.PWAWebService.AdminResolveActiveDirectoryGroups(null, new Guid[1] { securityGroupsRow.WSEC_GRP_AD_GUID });
			if (array != null && array.Any() && array[0] != null)
			{
				string value = SPClaimProviderManager.Local.DecodeClaim(array[0].EncodedClaim).Value;
				PJUtility.SendTraceTag(5771911u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "AddModifyGroup picker InitialUserAccounts: {0}", PIIUtility.FormatForPIIScrub(value));
				_adGroupSyncEditor.InitialUserAccounts = value;
			}
		}
	}

	private static void RenameSwapperButtons(ItemSwapper swapper)
	{
		swapper.BtnRemoveAll.InnerHtml = PJUtility.GetLocalizedString("ADMIN_SHARED_ADD_ALL");
		swapper.BtnRemoveItem.InnerHtml = PJUtility.GetLocalizedString("ADMIN_SHARED_ADD");
		swapper.BtnRestoreItem.InnerHtml = PJUtility.GetLocalizedString("ADMIN_SHARED_REMOVE");
		swapper.BtnRestoreAll.InnerHtml = PJUtility.GetLocalizedString("ADMIN_SHARED_REMOVE_ALL");
		swapper.BtnRemoveAll.Attributes["title"] = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_ALL_TOOLTIP");
		swapper.BtnRemoveItem.Attributes["title"] = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_ADD_TOOLTIP");
		swapper.BtnRestoreItem.Attributes["title"] = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_TOOLTIP");
		swapper.BtnRestoreAll.Attributes["title"] = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_BTN_REMOVE_ALL_TOOLTIP");
		swapper.LblAlphaList.ToolTip = "";
		swapper.LblBetaList.ToolTip = "";
	}

	protected void InitUsersSwapper()
	{
		bool flag = base.PjContext.PSI.PWAWebService.ResourceReadResourceCount(1) > 1000;
		idSwpUsers.EnableFiltering = flag;
		idSwpUsers.FilterPSICallIsPwaWebMethod = true;
		idSwpUsers.FilterPSIMethod = "AdminReadFilteredUsers";
		idSwpUsers.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_GROUPS_AVAILABLE_USERS_LBL"));
		idSwpUsers.LblAlphaList.AccessKey = "U";
		idSwpUsers.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_GROUPS_SELECTED_USERS_LBL"));
		idSwpUsers.LblBetaList.AccessKey = "R";
		idSwpUsers.AlphaListID = "users_Alpha";
		idSwpUsers.BetaListID = "users_Beta";
		idSwpUsers.TrackBetaListChanges = false;
		RenameSwapperButtons(idSwpUsers);
		ResourceDataSet resourceDataSet = new ResourceDataSet();
		ResourceDataSet resourceDataSet2 = new ResourceDataSet();
		if (!flag)
		{
			ResourceDataSet resourceDataSet3 = base.PjContext.PSI.ResourceWebService.ReadUserList(ResourceActiveFilter.Active);
			ResourceDataSet resourceDataSet4 = base.PjContext.PSI.ResourceWebService.ReadUserList(ResourceActiveFilter.Inactive);
			resourceDataSet = resourceDataSet3;
			foreach (SecurityGroupsDataSet.GroupMembersRow row in _group.GroupMembers.Rows)
			{
				DataRow[] array = resourceDataSet.Resources.Select("RES_UID='" + row.RES_UID.ToString() + "'");
				ResourceDataSet.ResourcesRow resourcesRow = null;
				ResourceDataSet resourceDataSet5 = null;
				if (array.Length >= 1)
				{
					resourceDataSet5 = resourceDataSet;
				}
				else
				{
					array = resourceDataSet4.Resources.Select("RES_UID='" + row.RES_UID.ToString() + "'");
					if (array.Length >= 1)
					{
						resourceDataSet5 = resourceDataSet4;
					}
				}
				if (resourceDataSet5 != null && array[0] is ResourceDataSet.ResourcesRow resourcesRow2)
				{
					ResourceDataSet.ResourcesRow resourcesRow3 = resourceDataSet2.Resources.NewResourcesRow();
					resourcesRow3.RES_UID = resourcesRow2.RES_UID;
					resourcesRow3.RES_NAME = resourcesRow2.RES_NAME;
					resourceDataSet2.Resources.AddResourcesRow(resourcesRow3);
					resourceDataSet5.Resources.RemoveResourcesRow(resourcesRow2);
				}
			}
		}
		else
		{
			Guid[] array2 = PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(_group.GroupMembers, "RES_UID");
			if (array2 != null)
			{
				ResourceDataSet resourceDataSet6 = base.PjContext.PSI.PWAWebService.ResourceUserGuidsToNames(array2);
				foreach (ResourceDataSet.ResourcesRow row2 in resourceDataSet6.Resources.Rows)
				{
					ResourceDataSet.ResourcesRow resourcesRow5 = resourceDataSet2.Resources.NewResourcesRow();
					resourcesRow5.RES_UID = row2.RES_UID;
					resourcesRow5.RES_NAME = row2.RES_NAME;
					resourceDataSet2.Resources.Rows.Add(resourcesRow5);
				}
			}
		}
		ItemSwapper.SetSortedSource(resourceDataSet.Resources, "RES_NAME", idSwpUsers.AlphaSelect);
		idSwpUsers.AlphaSelect.DataTextField = "RES_NAME";
		idSwpUsers.AlphaSelect.DataValueField = "RES_UID";
		ItemSwapper.SetSortedSource(resourceDataSet2.Resources, "RES_NAME", idSwpUsers.BetaSelect);
		idSwpUsers.BetaSelect.DataTextField = "RES_NAME";
		idSwpUsers.BetaSelect.DataValueField = "RES_UID";
		idSwpUsers.BetaSelect.Multiple = false;
		idSwpUsersCaption.Style.Add("visibility", "hidden");
	}

	protected void InitCatSwapper()
	{
		idSwpCategories.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_GROUPS_AVAILABLE_CATEGORIES_LBL"));
		idSwpCategories.LblAlphaList.AccessKey = "G";
		idSwpCategories.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_GROUPS_SELECTED_CATEGORIES_LBL"));
		idSwpCategories.LblBetaList.AccessKey = "O";
		idSwpCategories.AlphaListID = "categories_Alpha";
		idSwpCategories.BetaListID = "categories_Beta";
		idSwpCategories.TrackBetaListChanges = false;
		RenameSwapperButtons(idSwpCategories);
		SecurityCategoriesDataSet securityCategoriesDataSet = base.PjContext.PSI.SecurityWebService.ReadCategoryList();
		SecurityCategoriesDataSet securityCategoriesDataSet2 = new SecurityCategoriesDataSet();
		foreach (SecurityGroupsDataSet.SecurityPrincipleCategoryRelationsRow row in _group.SecurityPrincipleCategoryRelations.Rows)
		{
			DataRow[] array = securityCategoriesDataSet.SecurityCategories.Select("WSEC_CAT_UID='" + row.WSEC_CAT_UID.ToString() + "'");
			SecurityCategoriesDataSet.SecurityCategoriesRow securityCategoriesRow = (SecurityCategoriesDataSet.SecurityCategoriesRow)array[0];
			securityCategoriesDataSet2.SecurityCategories.AddSecurityCategoriesRow(securityCategoriesRow.WSEC_CAT_UID, securityCategoriesRow.WSEC_CAT_NAME, "");
			securityCategoriesDataSet.SecurityCategories.Rows.Remove(securityCategoriesRow);
		}
		idSwpCategories.AlphaSelect.DataSource = securityCategoriesDataSet.SecurityCategories;
		idSwpCategories.AlphaSelect.DataTextField = "WSEC_CAT_NAME";
		idSwpCategories.AlphaSelect.DataValueField = "WSEC_CAT_UID";
		idSwpCategories.BetaSelect.DataSource = securityCategoriesDataSet2.SecurityCategories;
		idSwpCategories.BetaSelect.DataTextField = "WSEC_CAT_NAME";
		idSwpCategories.BetaSelect.DataValueField = "WSEC_CAT_UID";
		idSwpCategories.BetaSelect.Multiple = false;
	}

	protected void InitCatPermsGrid()
	{
		if (idGrdCatPerms == null)
		{
			idGrdCatPerms = new XmlGrid("idGrdCatPerms");
		}
		if (!CatPermGrid.Controls.Contains(idGrdCatPerms))
		{
			CatPermGrid.Controls.Add(idGrdCatPerms);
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
			idGrdCatPerms.GridStructure = CatPermsGridStruct;
			idGrdCatPerms.HeaderStyle.Height = new Unit(22);
		}
		idGrdCatPerms.DataSource = permissionDataSet.Actions;
		idGrdCatPerms.AllowSorting = false;
		idGrdCatPerms.AllowPaging = false;
		idGrdCatPerms.BackImageUrl = "";
		idGrdCatPerms.DataBind();
	}

	protected void InitGlobalPermsGrid()
	{
		if (idGrdGlobalPerms == null)
		{
			idGrdGlobalPerms = new XmlGrid("idGrdGlobalPerms");
		}
		if (!GlobalPermGrid.Controls.Contains(idGrdGlobalPerms))
		{
			GlobalPermGrid.Controls.Add(idGrdGlobalPerms);
		}
		PermissionDataSet permissionDataSet = base.PjContext.PSI.SecurityWebService.ReadGlobalPermissions();
		permissionDataSet.Features.DefaultView.Sort = "WSEC_FEA_ACT_NAME";
		permissionDataSet.Actions.DefaultView.Sort = "WSEC_FEA_ACT_NAME";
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
			idGrdGlobalPerms.GridStructure = GlobalPermsGridStruct;
			idGrdGlobalPerms.HeaderStyle.Height = new Unit(22);
		}
		idGrdGlobalPerms.DataSource = permissionDataSet.Actions.DefaultView.ToTable();
		idGrdGlobalPerms.AllowSorting = false;
		idGrdGlobalPerms.AllowPaging = false;
		idGrdGlobalPerms.BackImageUrl = "";
		idGrdGlobalPerms.DataBind();
	}

	private void AddEnabledColumn(PermissionDataSet ds)
	{
		DataColumn dataColumn = new DataColumn("ENABLED", typeof(string));
		dataColumn.DefaultValue = "";
		ds.Actions.Columns.Add(dataColumn);
		_orgOrdinal = dataColumn.Ordinal;
	}

	protected void InitTemplateDropDownLists()
	{
		SecurityTemplatesDataSet dataSource = base.PjContext.PSI.SecurityWebService.ReadTemplateList();
		idDdlCatTemplates.DataSource = dataSource;
		idDdlCatTemplates.DataMember = "SecurityTemplates";
		idDdlCatTemplates.DataTextField = "WSEC_TMPL_NAME";
		idDdlCatTemplates.DataValueField = "WSEC_TMPL_UID";
		idDdlCatTemplates.DataBind();
		idDdlGlobalTemplates.DataSource = dataSource;
		idDdlGlobalTemplates.DataMember = "SecurityTemplates";
		idDdlGlobalTemplates.DataTextField = "WSEC_TMPL_NAME";
		idDdlGlobalTemplates.DataValueField = "WSEC_TMPL_UID";
		idDdlGlobalTemplates.DataBind();
	}

	protected void AddClientIdReferences()
	{
		AddClientIDReference(idGrdGlobalPerms);
		AddClientIDReference(idGrdCatPerms);
		AddClientIDReference(idXmlGroup);
		AddClientIDReference(idXmlCategoryPermissions);
		AddClientIDReference(idXmlGlobalPermissions);
		AddClientIDReference(idDdlCatTemplates);
		AddClientIDReference(idDdlGlobalTemplates);
	}

	protected override string ProcessCallback(string arg)
	{
		return new AddModifyGroupPageCallBack().ProcessCallBack(arg);
	}
}
