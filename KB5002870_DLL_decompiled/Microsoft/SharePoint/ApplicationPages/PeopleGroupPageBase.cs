using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PeopleGroupPageBase : LayoutsPageBase
{
	protected Menu MenuNew;

	protected MenuItemTemplate MenuItemCreateNewGroup;

	protected MenuItemTemplate MenuItemEditGroupsQuickLaunch;

	protected MenuItemTemplate MenuItemSetupGroups;

	protected MenuItemTemplate MenuItemCustomize;

	internal static int GroupsMenuItemIndex;

	internal static int AllPeopleMenuItemIndex = 1;

	internal static int SitePermissionMenuItemIdex = 2;

	protected Menu MenuQuickLaunch;

	protected ListView UserListView;

	private string m_defaultNewMenuAction;

	private SPGroupCollection m_siteGroups;

	private Dictionary<int, SPGroup> m_referencedGroups;

	private List<int> m_associatedGroupIds;

	private List<SPGroup> m_associatedGroups;

	protected string DefaultNewMenuAction
	{
		get
		{
			return m_defaultNewMenuAction;
		}
		set
		{
			m_defaultNewMenuAction = value;
		}
	}

	protected SPGroupCollection SiteGroups
	{
		get
		{
			if (m_siteGroups == null)
			{
				m_siteGroups = ((UnsecuredLayoutsPageBase)this).Web.SiteGroups;
			}
			return m_siteGroups;
		}
	}

	protected Dictionary<int, SPGroup> ReferencedGroups
	{
		get
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			if (m_referencedGroups == null)
			{
				m_referencedGroups = new Dictionary<int, SPGroup>();
				SPGroupCollection val = QueryGroupsByIds(AssociatedGroupIds);
				foreach (SPGroup item in (SPBaseCollection)val)
				{
					SPGroup val2 = item;
					m_referencedGroups[((SPMember)val2).ID] = val2;
				}
			}
			return m_referencedGroups;
		}
	}

	private List<int> AssociatedGroupIds
	{
		get
		{
			if (m_associatedGroupIds == null)
			{
				string str = ((UnsecuredLayoutsPageBase)this).Web.AllProperties["vti_associategroups"] as string;
				m_associatedGroupIds = ParseAssociateGroupsFromString(str);
			}
			return m_associatedGroupIds;
		}
	}

	protected List<SPGroup> AssociatedGroups
	{
		get
		{
			if (m_associatedGroups == null)
			{
				m_associatedGroups = new List<SPGroup>();
				List<int> associatedGroupIds = AssociatedGroupIds;
				foreach (int item in associatedGroupIds)
				{
					SPGroup value = null;
					if (ReferencedGroups.TryGetValue(item, out value) && !value.Hidden)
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

	protected virtual SPGroupCollection QueryGroupsByIds(List<int> groupIds)
	{
		return SiteGroups.GetCollection(groupIds.ToArray());
	}

	internal static List<int> ParseAssociateGroupsFromString(string str)
	{
		return AccessRequestsHelper.ParseAssociateGroupsFromString(str);
	}

	internal static string ConvertAssociateGroupsToString(List<int> groupIds)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < groupIds.Count; i++)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(';');
			}
			stringBuilder.Append(groupIds[i].ToString(CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}

	protected void UpdateQuickLaunchMenu(int nSelectedGroupId)
	{
		UpdateQuickLaunchMenu(MenuQuickLaunch, AssociatedGroups, nSelectedGroupId);
		if (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)4611686018427387904L) && MenuQuickLaunch.Items.Count > SitePermissionMenuItemIdex)
		{
			MenuQuickLaunch.Items.RemoveAt(SitePermissionMenuItemIdex);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (MenuNew != null && !string.IsNullOrEmpty(DefaultNewMenuAction))
		{
			MenuNew.MenuFormat = (MenuFormat)4;
			MenuNew.ClientOnClickScript = DefaultNewMenuAction;
			MenuNew.HoverCellInActiveCssClass = "ms-splitbutton";
			MenuNew.HoverCellActiveCssClass = "ms-splitbuttonhover";
		}
		if (((UnsecuredLayoutsPageBase)this).Web.UIVersion < 4 && MenuQuickLaunch != null)
		{
			MenuQuickLaunch.CssClass = "";
			if (MenuQuickLaunch is AspMenu)
			{
				((AspMenu)MenuQuickLaunch).UseSimpleRendering = false;
			}
		}
	}

	internal static void UpdateQuickLaunchMenu(Menu MenuQuickLaunch, List<SPGroup> AssociatedGroups, int nSelectedGroupId)
	{
		MenuItem menuItem = MenuQuickLaunch.Items[GroupsMenuItemIndex];
		for (int num = menuItem.ChildItems.Count - 2; num >= 0; num--)
		{
			menuItem.ChildItems.RemoveAt(num);
		}
		for (int num2 = AssociatedGroups.Count - 1; num2 >= 0; num2--)
		{
			SPGroup val = AssociatedGroups[num2];
			MenuItem menuItem2 = new MenuItem();
			menuItem2.Text = ((SPPrincipal)val).Name;
			menuItem2.NavigateUrl = SPHttpUtility.UrlPathEncode("people.aspx?MembershipGroupId=" + ((SPMember)val).ID.ToString(CultureInfo.InvariantCulture), false);
			menuItem2.Selected = ((SPMember)val).ID == nSelectedGroupId;
			menuItem.ChildItems.AddAt(0, menuItem2);
		}
		if (AssociatedGroups.Count == 0)
		{
			for (int num3 = menuItem.ChildItems.Count - 1; num3 >= 0; num3--)
			{
				menuItem.ChildItems.RemoveAt(num3);
			}
		}
	}

	internal static void UpdateUserPageMenuItems(SPWeb Web, MenuItemTemplate MenuItemCreateNewGroup, MenuItemTemplate MenuItemEditGroupsQuickLaunch, MenuItemTemplate MenuItemSetupGroups, MenuItemTemplate MenuItemSiteAdmins, MenuItemTemplate MenuItemPermLevel, MenuItemTemplate MenuItemCustomize)
	{
		string text = Web.Site.MakeFullUrl(SPUtility.OriginalServerRelativeRequestUrl);
		if (MenuItemCreateNewGroup != null)
		{
			((Control)(object)MenuItemCreateNewGroup).Visible = ((SPSecurableObject)Web).DoesUserHavePermissions((SPBasePermissions)16777216);
			if (((Control)(object)MenuItemCreateNewGroup).Visible)
			{
				string text2 = SPUtility.GetWebLayoutsFolder(Web) + "newgrp.aspx?Source=" + text;
				MenuItemCreateNewGroup.ClientOnClickNavigateUrl = SPHttpUtility.UrlPathEncode(text2, false);
			}
		}
		if (MenuItemEditGroupsQuickLaunch != null)
		{
			((Control)(object)MenuItemEditGroupsQuickLaunch).Visible = ((SPSecurableObject)Web).DoesUserHavePermissions((SPBasePermissions)1073741824);
			if (((Control)(object)MenuItemEditGroupsQuickLaunch).Visible)
			{
				string text2 = SPUtility.GetWebLayoutsFolder(Web) + "associatedgroups.aspx";
				SetMenuItemNavigateUrlAppendGoToPage(MenuItemEditGroupsQuickLaunch, text2);
			}
		}
		if (MenuItemSetupGroups != null)
		{
			((Control)(object)MenuItemSetupGroups).Visible = ((SPSecurableObject)Web).DoesUserHavePermissions((SPBasePermissions)1124073472);
			if (((Control)(object)MenuItemSetupGroups).Visible)
			{
				string text2 = SPUtility.GetWebLayoutsFolder(Web) + "permsetup.aspx";
				SetMenuItemNavigateUrlAppendGoToPage(MenuItemSetupGroups, text2);
			}
		}
		if (MenuItemSiteAdmins != null)
		{
			((Control)(object)MenuItemSiteAdmins).Visible = Web.CurrentUser.IsSiteAdmin && Web.IsRootWeb;
			if (((Control)(object)MenuItemSiteAdmins).Visible)
			{
				string text2 = SPUtility.GetWebLayoutsFolder(Web) + "mngsiteadmin.aspx";
				SetMenuItemNavigateUrlAppendGoToPage(MenuItemSiteAdmins, text2);
			}
		}
		if (MenuItemPermLevel != null)
		{
			((Control)(object)MenuItemPermLevel).Visible = ((SPSecurableObject)Web).HasUniqueRoleAssignments && ((SPSecurableObject)Web).DoesUserHavePermissions((SPBasePermissions)4611686018427387904L);
			if (((Control)(object)MenuItemPermLevel).Visible)
			{
				string text2 = SPUtility.GetWebLayoutsFolder(Web) + "role.aspx";
				SetMenuItemNavigateUrlAppendGoToPage(MenuItemPermLevel, text2);
			}
		}
		if (MenuItemCustomize != null)
		{
			((Control)(object)MenuItemCustomize).Visible = Web.IsRootWeb && Web.CurrentUser != null && Web.CurrentUser.IsSiteAdmin;
			if (((Control)(object)MenuItemCustomize).Visible)
			{
				SetMenuItemNavigateUrlAppendGoToPage(MenuItemCustomize, SPUtility.GetWebLayoutsFolder(Web) + "listedit.aspx?List=" + Web.SiteUserInfoList.ID.ToString());
			}
		}
	}

	internal static void SetMenuItemNavigateUrlAppendGoToPage(MenuItemTemplate menuItem, string url)
	{
		url = SPHttpUtility.UrlPathEncode(url, false);
		menuItem.ClientOnClickScript = "javascript:GoToPage('" + SPHttpUtility.EcmaScriptStringLiteralEncode(url) + "');";
	}
}
