using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.ApplicationPages;

public class UserRoles : CBaseAclPage
{
	protected const string colUserName = "UserName";

	protected const string colType = "Type";

	private const string showLimitedAccessUsersQueryStringParameter = "showLimitedAccessUsers";

	private const string typeUser = "user";

	private const string typeDomainGroup = "domainGroup";

	private const string typeGroup = "group";

	protected Literal litPageTitle;

	protected Label lbPageTitleInTitleArea;

	protected Label lbPageDescription;

	private static readonly Guid BlockRemoveFromUIKillSwitch = new Guid("b91d28f9-4900-41c8-960e-95de4f1f236b");

	private string PageStatusHtml = string.Empty;

	private Hashtable htRibbonEnabled;

	private Hashtable htRibbonScript;

	private static string[][] ribbonIdCmds = new string[12][]
	{
		new string[2] { "Ribbon.Permission.Parent.ManageParent", "Perm_ManageParent" },
		new string[2] { "Ribbon.Permission.Add.AddUser", "Perm_AddUser" },
		new string[2] { "Ribbon.Permission.Add.NewGroup", "Perm_NewGroup" },
		new string[2] { "Ribbon.Permission.Modify.EditUsrPerm", "Perm_EditUsrPerm" },
		new string[2] { "Ribbon.Permission.Modify.RemovePerms", "Perm_RemovePerms" },
		new string[2] { "Ribbon.Permission.Check.CheckUsrPerm", "Perm_CheckUsrPerm" },
		new string[2] { "Ribbon.Permission.Manage.AnonyAccess", "Perm_AnonyAccess" },
		new string[2] { "Ribbon.Permission.Manage.PermLevels", "Perm_PermLevels" },
		new string[2] { "Ribbon.Permission.Manage.ManageAccReq", "Perm_ManageAccReq" },
		new string[2] { "Ribbon.Permission.Manage.SiteColAdmin", "Perm_SiteColAdmin" },
		new string[2] { "Ribbon.Permission.Manage.Inherit", "Perm_Inherit" },
		new string[2] { "Ribbon.Permission.Manage.StopInherit", "Perm_StopInherit" }
	};

	protected SPGridView rptrUsers;

	protected SPGridView rptrAnony;

	protected SPGridView rptrSharingOrganizationEditGroups;

	protected SPGridView rptrSharingOrganizationViewGroups;

	protected SPGridView rptrSharingAnonymousEditGroups;

	protected SPGridView rptrSharingAnonymousViewGroups;

	private DataTable sharingLinkUsersDt;

	private DataTable usersDt;

	protected HtmlGenericControl AnonySplitLine;

	protected HtmlGenericControl SharingLinkUsersHeader;

	internal string sortExpression = "";

	protected static readonly string colPrincipalType = "PrincipalType";

	protected static readonly string colFullName = "FullName";

	protected static readonly string colUserRoles = "UserRoles";

	protected static readonly string colID = "ID";

	protected static readonly string colIMNControl = "IMNControl";

	protected static readonly string colPageLink = "PageLink";

	protected static readonly string colFullAndUserName = "FullAndUserName";

	protected static readonly string colSharingLinkType = "SharingLinkType";

	protected static readonly string colBlockRemoveInUI = "BlockRemoveInUI";

	private bool limitedAccessUserPresent;

	protected EncodedLiteral ObjectDisplayName;

	protected HtmlInputHidden hdnPrincipalsToDelete;

	protected HtmlInputHidden hdnOperation;

	protected HtmlGenericControl spnGrps;

	protected HtmlGenericControl spnDomainGrps;

	protected HyperLink linkSetAnon;

	protected HyperLink linkSetReq;

	protected HyperLink linkManageRoles;

	protected HyperLink linkManageParent;

	protected HyperLink linkSiteAdmin;

	protected HyperLink linkGetLinksDialog;

	protected ToolBar onetidGrpsTB_root;

	protected ToolBar onetidGrpsTB1;

	protected ToolBar onetidGrpsTB2;

	protected ToolBar onetIdPermToolBar;

	protected bool m_bUserCanManagePermissions;

	protected bool m_bUserCanManagePermissionsOnAncestor;

	protected bool m_bUserCanEnumeratePermissions;

	protected bool m_bShowCheckbox;

	protected bool m_bShowAnony;

	protected bool m_bShowLeftNav;

	protected bool m_bShowSharingLinksGroupUsers;

	protected int m_iUIVersion;

	protected Menu MenuQuickLaunch;

	protected Menu MenuSettings;

	protected Menu MenuNew;

	protected ListSiteMapPath listSiteMapPath;

	protected MenuItemTemplate MenuItemAddUser;

	protected MenuItemTemplate MenuItemCreateNewGroup;

	protected MenuItemTemplate MenuItemRemoveUserPerm;

	protected MenuItemTemplate MenuItemEditUserPerm;

	protected MenuItemTemplate MenuItemInheritPermFromParent;

	protected MenuItemTemplate MenuItemEditParenPerm;

	protected MenuItemTemplate MenuItemCopyParenPerm;

	protected MenuItemTemplate MenuItemCheckPerm;

	protected MenuItemTemplate MenuItemEditGroupsQuickLaunch;

	protected MenuItemTemplate MenuItemSetupGroups;

	protected MenuItemTemplate MenuItemSiteAdmins;

	protected MenuItemTemplate MenuItemAccessRequest;

	protected MenuItemTemplate MenuItemAnonAccess;

	protected MenuItemTemplate MenuItemPermLevel;

	private bool? m_doesListHaveUniqueColumns = null;

	private static Guid ShowLimitedAccessSystemGroupKillswitch = new Guid("685C60CA-A11D-42A5-81BA-60CC41134482");

	private List<int> m_associatedGroupIds;

	private List<SPGroup> m_associatedGroups;

	public override string PageToRedirectOnCancel
	{
		get
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Invalid comparison between Unknown and I4
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Invalid comparison between Unknown and I4
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Expected O, but got Unknown
			string text = null;
			if ((int)m_auim == 0)
			{
				return "settings.aspx";
			}
			if ((int)m_auim == 1 || (int)m_auim == 3)
			{
				return "listedit.aspx?List=" + m_list.InternalName;
			}
			text = ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl;
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			SPListItem val = (SPListItem)Securable;
			return text + val.ParentList.Forms[(PAGETYPE)4].Url + "?ID=" + ((SPItem)val).ID.ToString(CultureInfo.InvariantCulture);
		}
	}

	protected string WarningStringToInherit => m_cba.StrWarningToInherit;

	internal bool DoesListHaveUniqueColumns
	{
		get
		{
			if (!m_doesListHaveUniqueColumns.HasValue)
			{
				SPSecurableObject securable = Securable;
				SPListItem val = (SPListItem)(object)((securable is SPListItem) ? securable : null);
				m_doesListHaveUniqueColumns = CheckIfListHasUniqueFields(val.ParentList);
			}
			return m_doesListHaveUniqueColumns.Value;
		}
	}

	protected string WarningStringToUnique
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Invalid comparison between Unknown and I4
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Invalid comparison between Unknown and I4
			if (((int)m_auim == 6 || (int)m_auim == 5 || (int)m_auim == 4 || (int)m_auim == 7) && DoesListHaveUniqueColumns)
			{
				return m_cba.StrWarningToUniqueHasUniqueColumns;
			}
			return m_cba.StrWarningToUnique;
		}
	}

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4611686018427387904L;

	private static bool QueryStringControlledLimitedAccessUsers => true;

	internal static bool ShowLimitedAccessUsers => !string.IsNullOrEmpty(SPRequestParameterUtility.TryGetValue<string>(HttpContext.Current.Request, "showLimitedAccessUsers"));

	private static bool DisplayShowLimitedAccessUsersWarning => QueryStringControlledLimitedAccessUsers && !ShowLimitedAccessUsers;

	private static bool DisplayHideLimitedAccessUsersWarning => QueryStringControlledLimitedAccessUsers && ShowLimitedAccessUsers;

	private List<int> AssociatedGroupIds
	{
		get
		{
			if (m_associatedGroupIds == null)
			{
				string str = ((UnsecuredLayoutsPageBase)this).Web.AllProperties["vti_associategroups"] as string;
				m_associatedGroupIds = PeopleGroupPageBase.ParseAssociateGroupsFromString(str);
			}
			return m_associatedGroupIds;
		}
	}

	protected List<SPGroup> AssociatedGroups
	{
		get
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Expected O, but got Unknown
			if (m_associatedGroups == null)
			{
				m_associatedGroups = new List<SPGroup>();
				List<int> associatedGroupIds = AssociatedGroupIds;
				Dictionary<int, SPGroup> dictionary = new Dictionary<int, SPGroup>();
				SPGroupCollection collection = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups.GetCollection(AssociatedGroupIds.ToArray());
				foreach (SPGroup item in (SPBaseCollection)collection)
				{
					SPGroup val = item;
					dictionary[((SPMember)val).ID] = val;
				}
				foreach (int item2 in associatedGroupIds)
				{
					SPGroup value = null;
					if (dictionary.TryGetValue(item2, out value))
					{
						m_associatedGroups.Add(value);
					}
				}
			}
			return m_associatedGroups;
		}
	}

	public override RequestResources RequestResources
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			RequestResources requestResources = ((UnsecuredLayoutsPageBase)this).RequestResources;
			return (RequestResources)(requestResources | 4 | 1 | 2);
		}
	}

	internal static bool CheckIfListHasUniqueFields(SPList list)
	{
		bool result = false;
		string text = default(string);
		string text2 = default(string);
		for (int i = 0; i < ((SPBaseCollection)list.Fields).Count; i++)
		{
			try
			{
				SPField val = list.Fields[i];
				if (val.EnforceUniqueValues)
				{
					result = true;
					break;
				}
			}
			catch (SPException)
			{
				list.Fields.GetInternalAndDisplayNamesByIndex(i, ref text, ref text2);
				ULS.SendTraceTag(1869382u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "The Field with Internal name '{0}', Display name '{1}' for list {2} (ID: '{3}') is invalid. Please delete the field from the list using the list settings page", new object[4] { text, text2, list.Title, list.ID });
			}
		}
		return result;
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ScriptLink.RegisterOnDemand((Control)(object)this, ((Control)(object)this).Page, "inplview", "inplview.js", false);
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "init.js", SPUtility.ContextCompatibilityLevel < 15, false);
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "core.js", SPUtility.ContextCompatibilityLevel < 15, false);
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "CUI.js", false, true);
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "SP.js", false, true);
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "SP.UI.ApplicationPages.js", false, true);
		string text = "\r\n                    function _initPermRibbon()\r\n                    {\r\n                        SP.UI.ApplicationPages.PermLayoutPageComponent.registerWithPageManager();\r\n                    }\r\n                    ExecuteOrDelayUntilScriptLoaded(_initPermRibbon, \"SP.UI.ApplicationPages.js\");\r\n";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(SPRibbon), "permribbon", text);
		if (!SPKillSwitch.IsActivated(new Guid("{B0D6E507-0BBF-42EA-8176-6899393899C7}"), "02/05/2016", "Hide list site map in dialogs.") && SPUtility.IsCompatibilityLevel15Up && ((UnsecuredLayoutsPageBase)this).IsDialogMode && listSiteMapPath != null)
		{
			((Control)(object)listSiteMapPath).Visible = false;
		}
		SetStatusVisibility();
		SetRibbonClientData();
		TrimRibbonTab();
	}

	private void UpdateMenuItemDescription(bool bUserCanManagePermissions, bool bUserCanManagePermissionsOnAncestor)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if ((bUserCanManagePermissions && (Securable.HasUniqueRoleAssignments || ((int)m_auim == 0 && AssociatedGroups.Count > 0))) || (bUserCanManagePermissionsOnAncestor && (int)m_auim == 0))
		{
			MenuItemAddUser.Description = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("people_addusersdesc", new object[1] { m_cba.StrObjectType }));
			string usersPage = GetUsersPage("aclinv.aspx");
			usersPage = SPHttpUtility.EcmaScriptStringLiteralEncode(usersPage);
			MenuItemAddUser.ClientOnClickScript = "javascript:ShowPopupDialog('" + usersPage + "');";
			htRibbonEnabled["Perm_AddUser"] = true;
			htRibbonScript["Perm_AddUser"] = usersPage;
			MenuNew.MenuFormat = (MenuFormat)4;
			MenuNew.ClientOnClickScript = "STSNavigate('" + usersPage + "');";
			MenuNew.HoverCellInActiveCssClass = "ms-splitbutton";
			MenuNew.HoverCellActiveCssClass = "ms-splitbuttonhover";
		}
		else
		{
			((Control)(object)MenuItemAddUser).Visible = false;
		}
		MenuItemEditParenPerm.Description = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("people_editparentpermdesc", new object[1] { m_cba.StrObjectType }));
		MenuItemAccessRequest.Description = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("people_accessrequestdesc", new object[1] { m_cba.StrObjectType }));
		MenuItemAnonAccess.Description = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("people_anonaccessdesc", new object[1] { m_cba.StrObjectType }));
		MenuItemPermLevel.Description = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("people_permleveldesc", new object[1] { m_cba.StrObjectType }));
	}

	protected void UsersDS_ObjectCreating(object obj, ObjectDataSourceEventArgs e)
	{
		e.ObjectInstance = new UserRolesDataSource(this);
	}

	private bool ShowIMNControl()
	{
		if (((UnsecuredLayoutsPageBase)this).Web.EffectivePresenceEnabled)
		{
			return Securable != null;
		}
		return false;
	}

	protected void Users_RowCreated(object sender, GridViewRowEventArgs e)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (e.Row.RowType == DataControlRowType.Header)
		{
			Control control = e.Row.Cells[1];
			string contextLayoutsFolder = SPUtility.ContextLayoutsFolder;
			LiteralControl child;
			if (ShowIMNControl())
			{
				PresenceIndicatorSize val = (PresenceIndicatorSize)(SPUtility.IsCompatibilityLevel15Up ? 10 : 12);
				child = new LiteralControl(string.Concat("<span nowrap=\"nowrap\"><img style=\"vertical-align:middle; border:none; height:", val, "px; width:", val, "px\" alt=\"\" altbase=\"", SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,idPresEnabled;", "core", SPContext.Current.Web.Language)), "\" src=\"/", contextLayoutsFolder, "/images/blank.gif\" onload=\"IMNRegisterHeader(event)\" class=\"ms-imnImg\" id=\"users_imn_header\" /><img style=\"height:1px; width:3px\" alt=\"\" src=\"/", contextLayoutsFolder, "/images/blank.gif\" />"));
			}
			else
			{
				child = new LiteralControl("<span nowrap=\"nowrap\"><img style=\"height:1px; width:3px\" alt=\"\" class=\"ms-imnImg\" src=\"/" + contextLayoutsFolder + "/images/blank.gif\" />");
			}
			LiteralControl child2 = new LiteralControl("</span>");
			control.Controls.AddAt(0, child);
			control.Controls.Add(child2);
		}
	}

	protected void AnonymousDS_ObjectCreating(object obj, ObjectDataSourceEventArgs e)
	{
		e.ObjectInstance = new AnonymousRoleDataSource(this);
	}

	protected void SharingLinksGroupsDS_ObjectCreating(object obj, ObjectDataSourceEventArgs e)
	{
		e.ObjectInstance = new SharingLinksRolesDataSource(this);
	}

	protected override void InitPage()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between I4 and Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Invalid comparison between Unknown and I4
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Invalid comparison between Unknown and I4
		//IL_0793: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Expected O, but got Unknown
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Expected O, but got Unknown
		//IL_086c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0873: Expected O, but got Unknown
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Invalid comparison between Unknown and I4
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Invalid comparison between Unknown and I4
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		if (2 == (int)m_auim)
		{
			throw new ArgumentException();
		}
		m_iUIVersion = ((UnsecuredLayoutsPageBase)this).Web.UIVersion;
		SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
		if (m_iUIVersion > 3 && current != null)
		{
			((Ribbon)(object)current).CommandUIVisible = true;
			((Ribbon)(object)current).MakeContextualGroupInitiallyVisible("Ribbon.PermissionContextualGroup", "WSSPermission");
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.Permission", "WSSPermission");
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.Read", "WSSPermission");
			((Ribbon)(object)current).InitialTabId = "Ribbon.Permission";
			((Ribbon)(object)current).Minimized = false;
			((Ribbon)(object)current).EnableVisibilityContext("WSSPermission");
		}
		InitRibbonData();
		string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("user_pagetitle2", new object[0]);
		resourceString = resourceString.Replace("%1", m_cba.StrName);
		litPageTitle.Text = SPHttpUtility.HtmlEncode(resourceString);
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			lbPageTitleInTitleArea.Text = SPHttpUtility.HtmlEncode(resourceString);
			if (Securable is SPWeb)
			{
				lbPageTitleInTitleArea.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("user_pagetitle", new object[0]));
			}
		}
		((Literal)(object)ObjectDisplayName).Text = m_cba.StrName;
		m_bUserCanManagePermissions = Securable.DoesUserHavePermissions((SPBasePermissions)33554432);
		SPSecurableObject firstUniqueAncestorSecurableObject = Securable.FirstUniqueAncestorSecurableObject;
		m_bUserCanManagePermissionsOnAncestor = SPUtility.IsCompatibilityLevel15Up && firstUniqueAncestorSecurableObject != null && firstUniqueAncestorSecurableObject.DoesUserHavePermissions((SPBasePermissions)33554432);
		m_bUserCanEnumeratePermissions = Securable.DoesUserHavePermissions((SPBasePermissions)4611686018427387904L);
		if (m_iUIVersion > 3)
		{
			((Control)(object)MenuItemCheckPerm).Visible = m_bUserCanEnumeratePermissions;
			htRibbonEnabled["Perm_CheckUsrPerm"] = m_bUserCanEnumeratePermissions;
		}
		else
		{
			((Control)(object)MenuItemCheckPerm).Visible = false;
		}
		PeopleGroupPageBase.UpdateUserPageMenuItems(((UnsecuredLayoutsPageBase)this).Web, MenuItemCreateNewGroup, null, null, ((int)m_auim == 0) ? MenuItemSiteAdmins : null, ((int)m_auim == 0) ? MenuItemPermLevel : null, null);
		UpdateRibbonForMenuItems();
		if (((GridView)(object)rptrAnony).Rows.Count > 0)
		{
			m_bShowAnony = true;
		}
		else
		{
			m_bShowAnony = false;
		}
		SetExceptionStatus();
		SetLimitedAccessStatus();
		SetInheritStatus();
		if ((int)m_auim != 0)
		{
			((Control)(object)MenuItemCreateNewGroup).Visible = false;
		}
		UpdateMenuItemDescription(m_bUserCanManagePermissions, m_bUserCanManagePermissionsOnAncestor);
		if (Securable.HasUniqueRoleAssignments)
		{
			m_bShowCheckbox = m_bUserCanManagePermissions;
			lbPageDescription.Text = SPHttpUtility.HtmlEncode(m_cba.StrUniquePermPageDescription);
			((Control)(object)MenuItemRemoveUserPerm).Visible = m_bUserCanManagePermissions;
			((Control)(object)MenuItemEditUserPerm).Visible = m_bUserCanManagePermissions;
			if (m_bUserCanManagePermissions)
			{
				htRibbonEnabled["Perm_RemovePerms"] = true;
				htRibbonEnabled["Perm_EditUsrPerm"] = true;
			}
			if ((int)m_auim == 0 && ((UnsecuredLayoutsPageBase)this).Web.IsRootWeb)
			{
				((Control)(object)onetidGrpsTB_root).Visible = m_bUserCanManagePermissions;
			}
			else
			{
				((Control)(object)onetidGrpsTB1).Visible = m_bUserCanManagePermissions;
				((Control)(object)MenuItemInheritPermFromParent).Visible = m_bUserCanManagePermissions;
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					if ((int)m_auim == 0)
					{
						MenuItemInheritPermFromParent.Description = "people_clearandinheritpermfromparentdesc";
						MenuItemInheritPermFromParent.Text = "people_clearandinheritpermfromparent";
					}
					else
					{
						MenuItemInheritPermFromParent.Description = "people_inheritpermfromparent";
						MenuItemInheritPermFromParent.Text = "people_inheritpermfromparentdesc";
					}
				}
			}
			if ((int)m_auim == 0 || (int)m_auim == 1 || (int)m_auim == 3)
			{
				linkSetAnon.Visible = !(((UnsecuredLayoutsPageBase)this).Site.WebApplication is SPAdministrationWebApplication);
				string text = ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl;
				if (!text.EndsWith("/"))
				{
					text += "/";
				}
				text = text + SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site) + "/setanon.aspx";
				string text2 = text + "?obj=" + SPHttpUtility.UrlKeyValueEncode(StrAclObj());
				text2 = SPHttpUtility.UrlPathEncode(text2, false);
				linkSetAnon.NavigateUrl = SPHttpUtility.HtmlUrlAttributeEncode(text2);
				((Control)(object)MenuItemAnonAccess).Visible = m_bUserCanManagePermissions && !(((UnsecuredLayoutsPageBase)this).Site.WebApplication is SPAdministrationWebApplication) && ((UnsecuredLayoutsPageBase)this).Site.IISAllowsAnonymous && SPSecurity.WebConfigAllowsAnonymous;
				MenuItemAnonAccess.ClientOnClickScript = "javascript:ShowPopupDialog('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "');";
				htRibbonEnabled["Perm_AnonyAccess"] = m_bUserCanManagePermissions && !(((UnsecuredLayoutsPageBase)this).Site.WebApplication is SPAdministrationWebApplication) && ((UnsecuredLayoutsPageBase)this).Site.IISAllowsAnonymous && SPSecurity.WebConfigAllowsAnonymous;
				if (current != null && !(bool)htRibbonEnabled["Perm_AnonyAccess"])
				{
					((Ribbon)(object)current).TrimById("Ribbon.Permission.Manage.AnonyAccess");
				}
				htRibbonScript["Perm_AnonyAccess"] = SPHttpUtility.EcmaScriptStringLiteralEncode(text2);
				if (!((UnsecuredLayoutsPageBase)this).Web.IsADAccountCreationMode)
				{
					bool flag = ((UnsecuredLayoutsPageBase)this).Site.WebApplication.RequestAccessEnabled && ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)33554432);
					if ((int)m_auim == 1 || (int)m_auim == 3)
					{
						flag = !SPUtility.IsCompatibilityLevel15Up && (flag & ((UnsecuredLayoutsPageBase)this).Web.RequestAccessEnabled);
					}
					if ((int)m_auim == 0 && SPUtility.IsCompatibilityLevel15Up)
					{
						flag = true;
					}
					((Control)(object)MenuItemAccessRequest).Visible = flag;
					string requestForAccessPage = GetRequestForAccessPage();
					requestForAccessPage = SPHttpUtility.UrlPathEncode(requestForAccessPage, false);
					MenuItemAccessRequest.ClientOnClickNavigateUrl = SPHttpUtility.EcmaScriptStringLiteralEncode(requestForAccessPage);
					htRibbonEnabled["Perm_ManageAccReq"] = flag;
					htRibbonScript["Perm_ManageAccReq"] = SPHttpUtility.EcmaScriptStringLiteralEncode(requestForAccessPage);
					linkSetReq.Visible = true;
					linkSetReq.NavigateUrl = SPHttpUtility.HtmlUrlAttributeEncode(requestForAccessPage);
				}
			}
			linkManageRoles.Visible = true;
			linkManageRoles.NavigateUrl = "role.aspx";
		}
		else
		{
			lbPageDescription.Text = SPHttpUtility.HtmlEncode(m_cba.StrInheritedPermPageDescription);
			((Control)(object)onetidGrpsTB2).Visible = m_bUserCanManagePermissions;
			string strParentName = string.Empty;
			string parentPermissionPage = GetParentPermissionPage(ref strParentName);
			parentPermissionPage = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(parentPermissionPage, false));
			((Control)(object)MenuItemEditParenPerm).Visible = true;
			MenuItemEditParenPerm.ClientOnClickNavigateUrl = parentPermissionPage;
			htRibbonEnabled["Perm_ManageParent"] = true;
			htRibbonScript["Perm_ManageParent"] = parentPermissionPage;
			((Control)(object)MenuItemCopyParenPerm).Visible = m_bUserCanManagePermissions;
		}
		if (((UnsecuredLayoutsPageBase)this).Web.IsRootWeb && ((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAdmin)
		{
			linkSiteAdmin.Visible = true;
		}
		if ((int)m_auim == 0)
		{
			MenuQuickLaunch.Visible = true;
			m_bShowLeftNav = false;
		}
		else
		{
			MenuQuickLaunch.Visible = false;
		}
		if (m_iUIVersion > 3 && current != null)
		{
			((Control)(object)onetIdPermToolBar).Visible = false;
		}
		if (((Page)(object)this).IsPostBack)
		{
			string value = hdnOperation.Value;
			if (CUtil.FValidString(value))
			{
				string page = ((Page)(object)this).Request.RawUrl;
				switch (value)
				{
				case "deleteUser":
				{
					SPReliabilityMonitor val4 = new SPReliabilityMonitor("Sharing - Delete user from a Scope(site or document)", TaggingUtilities.ReserveTag(5023827u), TaggingUtilities.ReserveTag(5023828u), TaggingUtilities.ReserveTag(5023829u), (SPLogType)0, (Dictionary<string, object>)null);
					try
					{
						DeletePrincipals();
						((SPReliabilityMonitorBase)val4).Success((Dictionary<string, object>)null);
					}
					catch (Exception ex3)
					{
						SharingMonitoringHelper.LogMonitoringFailure(val4, ex3);
						throw;
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
					break;
				}
				case "resetPermission":
				{
					SPReliabilityMonitor val3 = new SPReliabilityMonitor("Sharing - Reset Permissions (inherit permissions)", TaggingUtilities.ReserveTag(6113353u), TaggingUtilities.ReserveTag(6113354u), TaggingUtilities.ReserveTag(6113355u), (SPLogType)0, (Dictionary<string, object>)null);
					try
					{
						Securable.ResetRoleInheritance();
						((SPReliabilityMonitorBase)val3).Success((Dictionary<string, object>)null);
					}
					catch (Exception ex2)
					{
						((SPReliabilityMonitorBase)val3).UnexpectedFailure(ex2, (Dictionary<string, object>)null);
						throw;
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
					break;
				}
				case "copyPermission":
				{
					SPReliabilityMonitor val = new SPReliabilityMonitor("Sharing - Copy Permissions (stop inheriting permissions)", TaggingUtilities.ReserveTag(6113356u), TaggingUtilities.ReserveTag(6113357u), TaggingUtilities.ReserveTag(6113358u), (SPLogType)0, (Dictionary<string, object>)null);
					try
					{
						SPSharingPermissionsHelper.EnsureUniquePermissions(Securable, true);
						SPSecurableObject securable = Securable;
						SPWeb val2 = (SPWeb)(object)((securable is SPWeb) ? securable : null);
						if (val2 != null && !val2.IsAppWeb)
						{
							page = ((!SPUtility.IsCompatibilityLevel15Up) ? (((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl + "/" + SPUtility.RELATIVE_LAYOUTS_LATESTVERSION + "permsetup.aspx?HideCancel=1") : (((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl + "/" + SPUtility.RELATIVE_LAYOUTS_LATESTVERSION + "permsetup.aspx?HideCancel=1&StopInherit=1"));
						}
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					}
					catch (Exception ex)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
						throw;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					break;
				}
				default:
					throw new ArgumentException();
				}
				RedirectToPage(page, useSource: false, null);
			}
		}
		((GridView)(object)rptrUsers).Columns[0].Visible = Securable.HasUniqueRoleAssignments;
	}

	protected void Users_Sorting(object sender, GridViewSortEventArgs e)
	{
		string text = ((Control)(object)this).ViewState["rptrUsersLastSortExp"] as string;
		string text2 = ((Control)(object)this).ViewState["rptrUsersLastSortDir"] as string;
		if (e.SortExpression != text)
		{
			text = e.SortExpression;
			text2 = "ASC";
		}
		else if (text2 == "ASC")
		{
			text = e.SortExpression;
			text2 = "DESC";
		}
		else
		{
			text = e.SortExpression;
			text2 = "ASC";
		}
		((Control)(object)this).ViewState["rptrUsersLastSortExp"] = text;
		((Control)(object)this).ViewState["rptrUsersLastSortDir"] = text2;
		string usersSortExpression = e.SortExpression + " " + text2;
		ConstructUsersDataSource(usersSortExpression);
		((BaseDataBoundControl)(object)rptrUsers).DataSourceID = string.Empty;
		((BaseDataBoundControl)(object)rptrUsers).DataSource = usersDt;
		((Control)(object)rptrUsers).DataBind();
	}

	private static DataRow InitializeDataRow(DataTable dt, SPRoleAssignment roleAssignment, SPPrincipal principal, out bool limitedAccessDetected)
	{
		DataRow dataRow = null;
		string text = CBaseAclPage.StrGetRoles(roleAssignment.RoleDefinitionBindings, ShowLimitedAccessUsers, out limitedAccessDetected);
		if (!string.IsNullOrEmpty(text) || !SPUtility.IsCompatibilityLevel15Up)
		{
			dataRow = dt.NewRow();
			dataRow[colUserRoles] = SPHttpUtility.HtmlEncode(text);
			dataRow[colFullName] = principal.Name;
			dataRow[colID] = ((SPMember)principal).ID.ToString(CultureInfo.InvariantCulture);
		}
		return dataRow;
	}

	private DataView ConstructUsersDataSource(string usersSortExpression)
	{
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		SPRoleAssignmentCollection roleAssignments = Securable.RoleAssignments;
		bool flag = ShowIMNControl();
		bool? flag2 = null;
		IDictionary<int, SPPrincipalInfo> dictionary = null;
		if (flag)
		{
			List<int> list = new List<int>();
			foreach (SPRoleAssignment item in (SPBaseCollection)roleAssignments)
			{
				SPRoleAssignment val = item;
				SPPrincipal member = val.Member;
				SPUser val2 = (SPUser)(object)((member is SPUser) ? member : null);
				if (val2 != null && !val2.IsDomainGroup)
				{
					list.Add(((SPMember)val2).ID);
				}
			}
			dictionary = SPUtility.GetPrincipalInfoByIds(((UnsecuredLayoutsPageBase)this).Web, (IList<int>)list);
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = ((UnsecuredLayoutsPageBase)this).Web.Locale;
		dataTable.Columns.Add(new DataColumn("UserName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Type", typeof(string)));
		dataTable.Columns.Add(new DataColumn(colPrincipalType, typeof(string)));
		dataTable.Columns.Add(new DataColumn(colFullName, typeof(string)));
		dataTable.Columns.Add(new DataColumn(colUserRoles, typeof(string)));
		dataTable.Columns.Add(new DataColumn(colID, typeof(string)));
		dataTable.Columns.Add(new DataColumn(colIMNControl, typeof(string)));
		dataTable.Columns.Add(new DataColumn(colPageLink, typeof(string)));
		dataTable.Columns.Add(new DataColumn(colFullAndUserName, typeof(string)));
		dataTable.Columns.Add(new DataColumn(colBlockRemoveInUI, typeof(bool)));
		foreach (SPRoleAssignment item2 in (SPBaseCollection)roleAssignments)
		{
			SPRoleAssignment val3 = item2;
			SPPrincipal member2 = val3.Member;
			DataRow dataRow = null;
			if (member2 is SPGroup)
			{
				SPGroup val4 = (SPGroup)(object)((member2 is SPGroup) ? member2 : null);
				if (!val4.Hidden || (!SPKillSwitch.IsActivated(ShowLimitedAccessSystemGroupKillswitch, "01/17/2018", "Show limited access system group") && ShowLimitedAccessUsers))
				{
					bool limitedAccessDetected = false;
					dataRow = InitializeDataRow(dataTable, val3, member2, out limitedAccessDetected);
					if (limitedAccessDetected)
					{
						limitedAccessUserPresent = true;
					}
					if (dataRow == null)
					{
						continue;
					}
					dataRow["Type"] = SPResource.GetString("PrincipalTypeGroup", new object[0]);
					dataRow[colPrincipalType] = "group";
					dataRow["UserName"] = ((SPPrincipal)val4).Name;
					if (flag)
					{
						dataRow[colIMNControl] = SPUtility.GetEmptyImnPawnHtml();
					}
					else
					{
						dataRow[colIMNControl] = "";
					}
					if (!SPUtility.IsCompatibilityLevel15Up)
					{
						dataRow[colPageLink] = SPHttpUtility.UrlPathEncode("people.aspx?MembershipGroupId=" + ((SPMember)val4).ID.ToString(CultureInfo.InvariantCulture), false);
					}
					else
					{
						dataRow[colPageLink] = "STSNavigate('" + SPHttpUtility.UrlPathEncode("people.aspx?MembershipGroupId=" + ((SPMember)val4).ID.ToString(CultureInfo.InvariantCulture), false) + "'); PreventDefaultNavigation();";
					}
					dataRow[colFullAndUserName] = ((SPPrincipal)val4).Name;
					dataRow[colBlockRemoveInUI] = false;
					if (!SPKillSwitch.IsActivated(BlockRemoveFromUIKillSwitch, "1/23/2017", "BlockRemoveOfAssociatedSPGroups") && ((UnsecuredLayoutsPageBase)this).Site.GroupId != Guid.Empty && ((((UnsecuredLayoutsPageBase)this).Web.AssociatedOwnerGroup != null && ((SPMember)val4).ID == ((SPMember)((UnsecuredLayoutsPageBase)this).Web.AssociatedOwnerGroup).ID) || (((UnsecuredLayoutsPageBase)this).Web.AssociatedMemberGroup != null && ((SPMember)val4).ID == ((SPMember)((UnsecuredLayoutsPageBase)this).Web.AssociatedMemberGroup).ID) || (((UnsecuredLayoutsPageBase)this).Web.AssociatedVisitorGroup != null && ((SPMember)val4).ID == ((SPMember)((UnsecuredLayoutsPageBase)this).Web.AssociatedVisitorGroup).ID)))
					{
						SPSecurableObject securable = Securable;
						SPWeb val5 = (SPWeb)(object)((securable is SPWeb) ? securable : null);
						dataRow[colBlockRemoveInUI] = val5 != null && val5.IsRootWeb;
					}
				}
			}
			else
			{
				SPUser val6 = (SPUser)(object)((member2 is SPUser) ? member2 : null);
				bool flag3 = ((SPPrincipal)val6).IsHiddenInUI;
				if (!flag3 && val6.IsShareByEmailGuestUser)
				{
					if (!flag2.HasValue)
					{
						flag2 = !SPSharingSettingsManager.IsShareByEmailToExistingGuestEnabledOnSite(((SPPrincipal)val6).ParentWeb.Site);
					}
					if (SPContext.IsCurrentContextInitialized && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.Guest14ModeAlwaysShowExternalUsers))
					{
						if (SPUtility.IsCompatibilityLevel15Up)
						{
							flag3 = flag2.Value;
						}
						else
						{
							ULS.SendTraceTag(4571590u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "UserRoles.ConstructUsersDataSource: Ignoring ShareByEmailEnabled for 14 mode site collection.");
						}
					}
					else
					{
						flag3 = flag2.Value;
					}
				}
				if (!flag3)
				{
					bool limitedAccessDetected2 = false;
					dataRow = InitializeDataRow(dataTable, val3, member2, out limitedAccessDetected2);
					if (limitedAccessDetected2)
					{
						limitedAccessUserPresent = true;
					}
					if (dataRow == null)
					{
						continue;
					}
					dataRow["UserName"] = ((SPPrincipal)val6).LoginName;
					if (string.IsNullOrEmpty(((SPPrincipal)val6).Name))
					{
						dataRow[colFullName] = ((SPPrincipal)val6).LoginName;
					}
					if (val6.IsDomainGroup)
					{
						dataRow["Type"] = SPResource.GetString("PrincipalTypeDomainGroup", new object[0]);
						dataRow[colPrincipalType] = "domainGroup";
						if (flag)
						{
							dataRow[colIMNControl] = SPUtility.GetEmptyImnPawnHtml();
						}
						else
						{
							dataRow[colIMNControl] = "";
						}
						if (!SPUtility.IsCompatibilityLevel15Up)
						{
							dataRow[colPageLink] = SPHttpUtility.UrlPathEncode("userdisp.aspx?ID=" + ((SPMember)val6).ID.ToString(CultureInfo.InvariantCulture) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(((UnsecuredLayoutsPageBase)this).Web.Url + SPAlternateUrl.ContextUri.PathAndQuery), false);
						}
						else
						{
							dataRow[colPageLink] = "STSNavigate('" + SPHttpUtility.UrlPathEncode("userdisp.aspx?ID=" + ((SPMember)val6).ID.ToString(CultureInfo.InvariantCulture) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.AbsoluteUri), false) + "'); PreventDefaultNavigation();";
						}
						dataRow[colBlockRemoveInUI] = false;
					}
					else
					{
						dataRow["Type"] = SPResource.GetString("PrincipalTypeUser", new object[0]);
						dataRow[colPrincipalType] = "user";
						if (flag)
						{
							if (dictionary != null && dictionary.ContainsKey(((SPMember)val6).ID))
							{
								dataRow[colIMNControl] = SPUtility.GetImnPawnHtml(dictionary[((SPMember)val6).ID].SIPAddress, dictionary[((SPMember)val6).ID].Email);
							}
							else
							{
								dataRow[colIMNControl] = SPUtility.GetEmptyImnPawnHtml();
							}
						}
						else
						{
							dataRow[colIMNControl] = "";
						}
						if (!SPUtility.IsCompatibilityLevel15Up)
						{
							dataRow[colPageLink] = SPHttpUtility.UrlPathEncode("userdisp.aspx?ID=" + ((SPMember)val6).ID.ToString(CultureInfo.InvariantCulture) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(((UnsecuredLayoutsPageBase)this).Web.Url + SPAlternateUrl.ContextUri.PathAndQuery), false);
						}
						else
						{
							dataRow[colPageLink] = "STSNavigate('" + SPHttpUtility.UrlPathEncode("userdisp.aspx?ID=" + ((SPMember)val6).ID.ToString(CultureInfo.InvariantCulture) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.ToString()), false) + "'); PreventDefaultNavigation();";
						}
						dataRow[colBlockRemoveInUI] = false;
					}
					dataRow[colFullAndUserName] = (string)dataRow[colFullName];
					if (!SPUtility.IsCompatibilityLevel15Up && !((string)dataRow[colFullName]).Equals((string)dataRow["UserName"]))
					{
						DataRow dataRow3;
						DataRow dataRow2 = (dataRow3 = dataRow);
						string columnName2;
						string columnName = (columnName2 = colFullAndUserName);
						object obj = dataRow3[columnName2];
						dataRow2[columnName] = string.Concat(obj, " (", (string)dataRow["UserName"], ")");
					}
				}
			}
			if (dataRow != null)
			{
				dataTable.Rows.Add(dataRow);
			}
		}
		DataView defaultView = dataTable.DefaultView;
		if (!string.IsNullOrEmpty(usersSortExpression))
		{
			defaultView.Sort = usersSortExpression;
		}
		else
		{
			defaultView.Sort = colFullName;
		}
		usersDt = dataTable;
		return defaultView;
	}

	internal DataView ListUsers(string sortExpression)
	{
		return ConstructUsersDataSource(sortExpression);
	}

	internal DataTable ListSharingLinksGroupUsers()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Expected O, but got Unknown
		SPSecurableObject securable = Securable;
		SPListItem val = (SPListItem)(object)((securable is SPListItem) ? securable : null);
		if (val == null || !SPUtility.IsCompatibilityLevel15Up || SPContext.Current == null)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				SharingLinkUsersHeader.Visible = false;
			}
			return null;
		}
		ULS.SendTraceTag(17142343u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "UserRoles.ListSharingLinksGroupUsers: Listing users that belong to sharing link groups.");
		if (sharingLinkUsersDt == null)
		{
			ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(val);
			string currentPageUrl = SPAlternateUrl.ContextUri.ToString();
			SPRoleAssignmentCollection roleAssignments = Securable.RoleAssignments;
			bool fShowIMNControl = ShowIMNControl();
			IDictionary<int, SPPrincipalInfo> principalInfos = null;
			if (fShowIMNControl)
			{
				List<int> list = new List<int>();
				foreach (SPRoleAssignment item in (SPBaseCollection)roleAssignments)
				{
					SPRoleAssignment val2 = item;
					SPPrincipal member = val2.Member;
					SPUser val3 = (SPUser)(object)((member is SPUser) ? member : null);
					if (val3 != null && !val3.IsDomainGroup)
					{
						list.Add(((SPMember)val3).ID);
					}
				}
				principalInfos = SPUtility.GetPrincipalInfoByIds(((UnsecuredLayoutsPageBase)this).Web, (IList<int>)list);
			}
			DataTable dt = new DataTable();
			dt.Locale = CultureInfo.CurrentUICulture;
			dt.Columns.Add(new DataColumn("UserName", typeof(string)));
			dt.Columns.Add(new DataColumn("Type", typeof(string)));
			dt.Columns.Add(new DataColumn(colPrincipalType, typeof(string)));
			dt.Columns.Add(new DataColumn(colFullName, typeof(string)));
			dt.Columns.Add(new DataColumn(colUserRoles, typeof(string)));
			dt.Columns.Add(new DataColumn(colID, typeof(string)));
			dt.Columns.Add(new DataColumn(colIMNControl, typeof(string)));
			dt.Columns.Add(new DataColumn(colPageLink, typeof(string)));
			dt.Columns.Add(new DataColumn(colFullAndUserName, typeof(string)));
			dt.Columns.Add(new DataColumn(colSharingLinkType, typeof(string)));
			foreach (DataColumn column in dt.Columns)
			{
				column.AllowDBNull = true;
			}
			foreach (SPRoleAssignment item2 in (SPBaseCollection)roleAssignments)
			{
				SPRoleAssignment roleAssignment = item2;
				SPPrincipal member2 = roleAssignment.Member;
				SPGroup group = (SPGroup)(object)((member2 is SPGroup) ? member2 : null);
				DataRow drT = null;
				AccessInformation.GetUsersFromSharingLinkGroups(iSPShareableByLinkObject, group, (Action<SPUserCollection>)delegate(SPUserCollection groupUsers)
				{
					//IL_0012: Unknown result type (might be due to invalid IL or missing references)
					//IL_0018: Expected O, but got Unknown
					foreach (SPPrincipal item3 in (SPBaseCollection)groupUsers)
					{
						SPPrincipal val4 = item3;
						SPUser val5 = (SPUser)(object)((val4 is SPUser) ? val4 : null);
						if (val5 != null && !((SPPrincipal)val5).IsHiddenInUI)
						{
							bool limitedAccessDetected = false;
							drT = InitializeDataRow(dt, roleAssignment, val4, out limitedAccessDetected);
							if (drT != null)
							{
								drT["UserName"] = ((SPPrincipal)val5).LoginName;
								if (string.IsNullOrEmpty(((SPPrincipal)val5).Name))
								{
									drT[colFullName] = ((SPPrincipal)val5).LoginName;
								}
								drT["Type"] = SPResource.GetString("PrincipalTypeUser", new object[0]);
								drT[colPrincipalType] = "user";
								if (fShowIMNControl)
								{
									if (principalInfos != null && principalInfos.ContainsKey(((SPMember)val5).ID))
									{
										drT[colIMNControl] = SPUtility.GetImnPawnHtml(principalInfos[((SPMember)val5).ID].SIPAddress, principalInfos[((SPMember)val5).ID].Email);
									}
									else
									{
										drT[colIMNControl] = SPUtility.GetEmptyImnPawnHtml();
									}
								}
								else
								{
									drT[colIMNControl] = "";
								}
								drT[colPageLink] = "STSNavigate('" + SPHttpUtility.UrlPathEncode("userdisp.aspx?ID=" + ((SPMember)val5).ID.ToString(CultureInfo.InvariantCulture) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(currentPageUrl), false) + "'); PreventDefaultNavigation();";
								drT[colFullAndUserName] = (string)drT[colFullName];
								drT[colSharingLinkType] = SPSharingGroupProvider.GetSharingLinkTypeFromGroupName(((SPPrincipal)group).Name);
								dt.Rows.Add(drT);
								m_bShowSharingLinksGroupUsers = true;
							}
							else
							{
								ULS.SendTraceTag(17142346u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "UserRoles.ListSharingLinksGroupUsers: Failed to init data row.");
							}
						}
					}
					sharingLinkUsersDt = dt;
					ULS.SendTraceTag(17142347u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "UserRoles.ListSharingLinksGroupUsers: Data table is now initialized for the views.");
				});
			}
		}
		if (m_bShowSharingLinksGroupUsers && sharingLinkUsersDt != null)
		{
			ULS.SendTraceTag(17142348u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "UserRoles.ListSharingLinksGroupUsers: Rendering a sharing link group view.");
			linkGetLinksDialog.Attributes.Add("onclick", SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, "EnsureScriptFunc('sharing.js', 'DisplaySharingDialogCore', function() {{ \r\n                        DisplaySharingDialogCore(\"{0}\", \"{1}\", \"{2}\", 1/*tabId*/, null/*fsObjType*/, null/*fileType*/); }});", new object[3]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl),
				val.ParentList.ID.ToString(),
				((SPItem)val).ID
			})));
			return sharingLinkUsersDt;
		}
		ULS.SendTraceTag(17142349u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "UserRoles.ListSharingLinksGroupUsers: The sharing links group view will not get rendered.");
		SharingLinkUsersHeader.Visible = false;
		return null;
	}

	internal DataView ListAnonymousUser(string sortExpression)
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Invalid comparison between Unknown and I4
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected I4, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("UserName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Type", typeof(string)));
		dataTable.Columns.Add(new DataColumn(colPrincipalType, typeof(string)));
		dataTable.Columns.Add(new DataColumn(colFullName, typeof(string)));
		dataTable.Columns.Add(new DataColumn(colUserRoles, typeof(string)));
		dataTable.Columns.Add(new DataColumn(colID, typeof(string)));
		dataTable.Columns.Add(new DataColumn(colIMNControl, typeof(string)));
		dataTable.Columns.Add(new DataColumn(colPageLink, typeof(string)));
		foreach (DataColumn column in dataTable.Columns)
		{
			column.AllowDBNull = true;
		}
		if ((int)m_auim != 2)
		{
			if (!(((UnsecuredLayoutsPageBase)this).Site.WebApplication is SPAdministrationWebApplication) && ((UnsecuredLayoutsPageBase)this).Site.IISAllowsAnonymous && SPSecurity.WebConfigAllowsAnonymous)
			{
				string text = string.Empty;
				AclUIMode auim = m_auim;
				switch ((int)auim)
				{
				case 1:
				case 3:
					text = GetListAnony();
					break;
				case 0:
					text = GetWebAnony();
					break;
				case 4:
				case 5:
				case 6:
				case 7:
				{
					SPSecurableObject securable = Securable;
					SPListItem listItem = (SPListItem)(object)((securable is SPListItem) ? securable : null);
					SPBasePermissions itemAnonymousPermission = GetItemAnonymousPermission(listItem);
					SPBasePermissions permMaskForDisplay = (SPBasePermissions)(itemAnonymousPermission & 0xF);
					text = GetPermissionString(permMaskForDisplay);
					break;
				}
				}
				DataRow dataRow = dataTable.NewRow();
				if (!string.IsNullOrEmpty(text))
				{
					dataRow[colFullName] = SPHttpUtility.HtmlEncode(SPResource.GetString("PrincipalTypeAnony", new object[0]));
					dataRow[colID] = AnonyPrincipalID.ToString();
					dataRow[colPrincipalType] = SPHttpUtility.HtmlEncode(SPResource.GetString("PrincipalTypeAnony", new object[0]));
					dataRow["Type"] = SPHttpUtility.HtmlEncode(SPResource.GetString("PrincipalTypeAnony", new object[0]));
					dataRow["UserName"] = SPHttpUtility.HtmlEncode(SPResource.GetString("PrincipalTypeAnony", new object[0]));
					if (ShowIMNControl())
					{
						dataRow[colIMNControl] = SPUtility.GetEmptyImnPawnHtml();
					}
					else
					{
						dataRow[colIMNControl] = "";
					}
					dataRow[colUserRoles] = SPHttpUtility.HtmlEncode(text);
					if (!SPUtility.IsCompatibilityLevel15Up)
					{
						dataRow[colPageLink] = string.Empty;
					}
					else
					{
						dataRow[colPageLink] = "PreventDefaultNavigation();";
					}
					dataTable.Rows.Add(dataRow);
					((GridView)(object)rptrUsers).ShowHeader = false;
				}
				else
				{
					dataRow[colFullName] = string.Empty;
					dataRow[colID] = string.Empty;
					dataRow[colPrincipalType] = string.Empty;
					dataRow["Type"] = string.Empty;
					dataRow["UserName"] = string.Empty;
					dataRow[colIMNControl] = string.Empty;
					dataRow[colUserRoles] = string.Empty;
					dataRow[colPageLink] = string.Empty;
					((GridView)(object)rptrUsers).ShowHeader = true;
					AnonySplitLine.Visible = false;
				}
			}
			else
			{
				((GridView)(object)rptrUsers).ShowHeader = true;
				AnonySplitLine.Visible = false;
			}
		}
		else
		{
			((GridView)(object)rptrUsers).ShowHeader = true;
			AnonySplitLine.Visible = false;
		}
		DataView defaultView = dataTable.DefaultView;
		if (!string.IsNullOrEmpty(sortExpression))
		{
			defaultView.Sort = sortExpression;
		}
		else
		{
			defaultView.Sort = colFullName;
		}
		if (((Control)(object)rptrAnony).Visible)
		{
			ConstructUsersDataSource(sortExpression);
			if (usersDt != null)
			{
				((BaseDataBoundControl)(object)rptrUsers).DataSourceID = string.Empty;
				((BaseDataBoundControl)(object)rptrUsers).DataSource = usersDt;
				((Control)(object)rptrUsers).DataBind();
			}
		}
		return defaultView;
	}

	private void DeletePrincipals()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		string value = hdnPrincipalsToDelete.Value;
		if (!CUtil.FValidString(value))
		{
			ULS.SendTraceTag(3549315u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "UserRoles.DeletePrincipals: Too Many Groups To Delete");
			throw new SPException(SPResource.GetString("TooManyGroupsToDelete", new object[0]));
		}
		char[] rgchDelim = new char[1] { ',' };
		string[] array = CUtil.RgStrGetValues(((Page)(object)this).Server.UrlDecode(value), rgchDelim);
		if (array != null)
		{
			SPRoleAssignmentCollection roleAssignments = Securable.RoleAssignments;
			string[] array2 = array;
			foreach (string value2 in array2)
			{
				int num = Convert.ToInt32(value2);
				roleAssignments.RemoveById(num);
			}
		}
	}

	private void InitRibbonData()
	{
		htRibbonEnabled = new Hashtable();
		htRibbonScript = new Hashtable();
		for (int i = 0; i < ribbonIdCmds.Length; i++)
		{
			htRibbonEnabled.Add(ribbonIdCmds[i][1], false);
			htRibbonScript.Add(ribbonIdCmds[i][1], string.Empty);
		}
	}

	private void SetRibbonClientData()
	{
		int num = ribbonIdCmds.Length;
		StringBuilder stringBuilder = new StringBuilder(" var PermRibbonEnable = new Array(" + num + ");  var PermRibbonUrl = new Array(" + num + "); ");
		foreach (DictionaryEntry item in htRibbonEnabled)
		{
			stringBuilder.Append(string.Concat("PermRibbonEnable['", item.Key, "'] = ", item.Value.ToString().ToLowerInvariant(), ";"));
		}
		foreach (DictionaryEntry item2 in htRibbonScript)
		{
			stringBuilder.Append(string.Concat("PermRibbonUrl['", item2.Key, "'] = '", item2.Value, "';"));
		}
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(SPRibbon), "permribbon", stringBuilder.ToString());
	}

	private void TrimRibbonTab()
	{
		SPRibbon current = SPRibbon.GetCurrent((Page)(object)this);
		if (htRibbonEnabled == null || current == null)
		{
			return;
		}
		for (int i = 0; i < ribbonIdCmds.Length; i++)
		{
			if (!(bool)htRibbonEnabled[ribbonIdCmds[i][1]])
			{
				((Ribbon)(object)current).TrimById(ribbonIdCmds[i][0]);
			}
		}
	}

	private void UpdateRibbonForMenuItems()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)m_auim == 0)
		{
			htRibbonEnabled["Perm_NewGroup"] = ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)16777216);
			string url = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site) + "/newgrp.aspx?Source=" + SPHttpUtility.UrlKeyValueEncode(((UnsecuredLayoutsPageBase)this).CurrentRequestUrlAndQuery);
			htRibbonScript["Perm_NewGroup"] = GetNavigateUrlAppendGoToPage(url);
			htRibbonEnabled["Perm_SiteColAdmin"] = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAdmin && ((UnsecuredLayoutsPageBase)this).Web.IsRootWeb;
			url = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site) + "/mngsiteadmin.aspx";
			htRibbonScript["Perm_SiteColAdmin"] = GetNavigateUrlAppendGoToPage(url);
			htRibbonEnabled["Perm_PermLevels"] = ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).HasUniqueRoleAssignments && ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)4611686018427387904L);
			url = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site) + "/role.aspx";
			htRibbonScript["Perm_PermLevels"] = GetNavigateUrlAppendGoToPage(url);
		}
	}

	private void SetStatusVisibility()
	{
		string empty = string.Empty;
		if (m_iUIVersion <= 3)
		{
			return;
		}
		ScriptManager.RegisterStartupScript(script: string.IsNullOrEmpty(PageStatusHtml) ? "\r\n                    <script type=\"text/javascript\">\r\n                    //<![CDATA[\r\n                        removeAllStatus(true);\r\n                    //]]>\r\n                    </script>" : ("<script type=\"text/javascript\">\r\n                                        //<![CDATA[                                        \r\n                                        var statusId = addStatus('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(PageStatusHtml.Trim()) + "', false); setStatusPriColor(statusId, 'yellow');\r\n                                        //]]>\r\n                                        </script>"), page: ((Control)(object)this).Page, type: typeof(SPRibbon), key: "permstatus", addScriptTags: false);
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			return;
		}
		SPWeb firstUniqueAncestorWeb = ((UnsecuredLayoutsPageBase)this).Web.FirstUniqueAncestorWeb;
		WebAccessRequestsPromptStatus webAccessRequestsPromptStatus = SPAccessRequestsUtility.GetWebAccessRequestsPromptStatus(firstUniqueAncestorWeb);
		if (webAccessRequestsPromptStatus.ShouldPromptUserForPendingAccessRequests)
		{
			string href = SPHttpUtility.HtmlEncode(SPAccessRequestsUtility.GetUrlToPendingRequestsPage(firstUniqueAncestorWeb, (RequestsPageType)0));
			string text = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlStatusBarMsg2_1", new object[0]));
			string title = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlStatusBarMsg2_2", new object[0]));
			string text2 = text + GetHtmlForATag(href, title);
			string text3 = "var sid = addStatus('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "', false); setStatusPriColor(sid, 'yellow');";
			SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(SPRibbon), "pendingReq", text3);
		}
		if (SPAccessRequestsUtility.ShouldDisplayMembersCanShareAttractUI(((UnsecuredLayoutsPageBase)this).Web))
		{
			bool? flag = htRibbonEnabled["Perm_ManageAccReq"] as bool?;
			if (flag.HasValue && flag.Value)
			{
				string text4 = htRibbonScript["Perm_ManageAccReq"] as string;
				text4 = "javascript:ShowPopupDialog('" + text4 + "');";
				string text5 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_AdvertiseMembersCanShare", new object[0]), new object[2]
				{
					"<a href =\"" + text4 + "\">",
					"</a>"
				});
				string text6 = "var sid = addStatus('', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text5) + "', false); setStatusPriColor(sid, 'blue');";
				SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(SPRibbon), "membersCanShareAttractBar", text6);
			}
		}
	}

	private string GetHtmlForATag(string href, string title)
	{
		return string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\" onclick=\"return STSNavigate(this.href);\">{1}</a>", new object[2] { href, title });
	}

	private void SetInheritStatus()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Invalid comparison between Unknown and I4
		string text = string.Empty;
		if (m_iUIVersion <= 3 || (Securable is SPWeb && ((SPWeb)Securable).IsRootWeb))
		{
			return;
		}
		if (m_bUserCanManagePermissions)
		{
			if (Securable.HasUniqueRoleAssignments)
			{
				htRibbonEnabled["Perm_Inherit"] = true;
				htRibbonScript["Perm_Inherit"] = "inheritPerms()";
				htRibbonEnabled["Perm_StopInherit"] = false;
				htRibbonScript["Perm_StopInherit"] = "";
				text += SPHttpUtility.HtmlEncode(m_cba.StrUniquePermPageStatus);
			}
			else
			{
				htRibbonEnabled["Perm_Inherit"] = false;
				htRibbonScript["Perm_Inherit"] = "";
				htRibbonEnabled["Perm_StopInherit"] = true;
				htRibbonScript["Perm_StopInherit"] = "uniquePerms()";
				string strParentName = string.Empty;
				string parentPermissionPage = GetParentPermissionPage(ref strParentName);
				text += SPHttpUtility.HtmlEncode(m_cba.StrInheritedPermPageStatus);
				string text2 = text;
				text = text2 + "<a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(parentPermissionPage) + "\" >" + SPHttpUtility.HtmlEncode(strParentName) + "</a>";
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (!string.IsNullOrEmpty(PageStatusHtml.Trim()))
			{
				PageStatusHtml += "<br/>";
			}
			PageStatusHtml += text;
		}
		if (Securable is SPList && (int)((SPList)Securable).BaseTemplate == 119)
		{
			PageStatusHtml = PageStatusHtml + "<br />" + SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("AttachmentPermissionsNotice", new object[0]));
		}
	}

	private void SetExceptionStatus()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		if (m_iUIVersion <= 3 || !m_bUserCanManagePermissions)
		{
			return;
		}
		string text2 = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site) + "/uniqperm.aspx";
		text2 = SPHttpUtility.UrlPathEncode(text2, false);
		if (Securable is SPWeb)
		{
			if (((SPWeb)Securable).HasListsWithUniquePermissions())
			{
				string versionedResourceString = ((UnsecuredLayoutsPageBase)this).GetVersionedResourceString15("user_lbPermExcpDescription_web", new object[0]);
				text += SPHttpUtility.HtmlEncode(versionedResourceString);
			}
		}
		else if (Securable is SPList && ((SPList)Securable).HasUniqueScopes)
		{
			text2 = text2 + "?obj=" + SPEncode.UrlEncodeAsUrl(StrAclObj()) + "&List=" + SPHttpUtility.UrlKeyValueEncode(((SPList)Securable).ID);
			string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("user_lbPermExcpDescription_list", new object[0]);
			text += SPHttpUtility.HtmlEncode(resourceString);
		}
		if (!string.IsNullOrEmpty(text))
		{
			string text3 = ((!SPUtility.IsCompatibilityLevel15Up) ? ("javascript:ShowPopupDialog('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "');") : ("ShowUniquePerms('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "');"));
			string versionedResourceString2 = ((UnsecuredLayoutsPageBase)this).GetVersionedResourceString15("user_lkbtnException_weblink", new object[0]);
			string text4 = text;
			text = text4 + "&nbsp&nbsp<a href=\"javascript:\" onclick=\"" + text3 + "\"><u>" + SPHttpUtility.HtmlEncode(versionedResourceString2) + "</u></a>";
			if (!string.IsNullOrEmpty(PageStatusHtml.Trim()))
			{
				PageStatusHtml += "<br/>";
			}
			PageStatusHtml += text;
		}
	}

	private void SetLimitedAccessStatus()
	{
		string text = string.Empty;
		if (limitedAccessUserPresent)
		{
			if (DisplayShowLimitedAccessUsersWarning)
			{
				string text2 = SPMobileUtility.AppendQueryString(SPAlternateUrl.ContextUri.AbsoluteUri, "showLimitedAccessUsers", "true");
				string text3 = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("ShowLimitedAccessUsersBarLinkTitle", new object[0]));
				string text4 = string.Format(CultureInfo.InvariantCulture, "<a id=\"showLimitedAccessUsers\" href=\"{0}\">{1}</a>", new object[2] { text2, text3 });
				text += string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("ShowLimitedAccessUsersBar", new object[0])), new object[1] { text4 });
			}
			else if (DisplayHideLimitedAccessUsersWarning)
			{
				SPReliabilityMonitorBase.WriteStartTag(5009871u, "Full Control Sharing documents and folders Start.", (string)null, default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null);
				text += SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("HideLimitedAccessUsersBar", new object[0]));
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (!string.IsNullOrEmpty(PageStatusHtml.Trim()))
			{
				PageStatusHtml += "<br/>";
			}
			PageStatusHtml += text;
		}
	}

	private string GetNavigateUrlAppendGoToPage(string url)
	{
		if (url == null)
		{
			return string.Empty;
		}
		url = SPHttpUtility.UrlPathEncode(url, false);
		url = SPHttpUtility.EcmaScriptStringLiteralEncode(url);
		return url;
	}

	private string GetRequestForAccessPage()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		string result = string.Empty;
		if ((int)m_auim == 0)
		{
			result = "setrqacc.aspx?type=web&Source=" + SPHttpUtility.UrlKeyValueEncode(GetUsersPage("user.aspx"));
		}
		else if ((int)m_auim == 1 || (int)m_auim == 3)
		{
			result = "setrqacc.aspx?type=list&name=" + m_strAclId + "&Source=" + SPHttpUtility.UrlKeyValueEncode(GetUsersPage("user.aspx"));
		}
		return result;
	}

	private string GetParentPermissionPage()
	{
		string strParentName = string.Empty;
		return GetParentPermissionPage(ref strParentName);
	}

	private string GetParentPermissionPage(ref string strParentName)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		SPSecurableObject firstUniqueAncestorSecurableObject = Securable.FirstUniqueAncestorSecurableObject;
		SPWeb val = null;
		string text = null;
		if (firstUniqueAncestorSecurableObject is SPWeb)
		{
			val = (SPWeb)firstUniqueAncestorSecurableObject;
			if (((SPSecurableObject)val).DoesUserHavePermissions((SPBasePermissions)65536))
			{
				strParentName = ((SPWeb)firstUniqueAncestorSecurableObject).Title;
			}
			else
			{
				strParentName = SPResource.GetString(CultureInfo.CurrentUICulture, "PermissionParentWeb", new object[0]);
			}
		}
		else if (firstUniqueAncestorSecurableObject is SPList)
		{
			SPList val2 = (SPList)(object)((firstUniqueAncestorSecurableObject is SPList) ? firstUniqueAncestorSecurableObject : null);
			val = val2.ParentWeb;
			text = "?obj=" + val2.InternalName;
			text = ((!(val2 is SPDocumentLibrary)) ? (text + ",list") : (text + ",doclib"));
			strParentName = ((SPList)firstUniqueAncestorSecurableObject).Title;
		}
		else
		{
			SPListItem val3 = (SPListItem)(object)((firstUniqueAncestorSecurableObject is SPListItem) ? firstUniqueAncestorSecurableObject : null);
			val = val3.Web;
			text = "?obj=" + val3.ParentList.InternalName + "," + ((SPItem)val3).ID.ToString(CultureInfo.InvariantCulture) + ",LISTITEM";
			strParentName = ((SPListItem)firstUniqueAncestorSecurableObject).DisplayName;
		}
		strParentName = " (" + strParentName + ")";
		string text2 = val.ServerRelativeUrl;
		if (!text2.EndsWith("/"))
		{
			text2 += "/";
		}
		return text2 + SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site) + "/user.aspx" + text;
	}
}
