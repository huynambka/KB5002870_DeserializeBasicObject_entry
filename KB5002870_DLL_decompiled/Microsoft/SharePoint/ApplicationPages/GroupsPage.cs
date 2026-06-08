using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class GroupsPage : PeopleGroupPageBase
{
	private const string BaseViewIDForGroupView = "3";

	protected MenuItemTemplate MenuItemAddUserToGroup;

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "inplview.js", false, false);
		base.OnPreRender(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		string text = null;
		foreach (SPView item in (SPBaseCollection)UserListView.List.Views)
		{
			SPView val = item;
			if (val.BaseViewID == "3")
			{
				text = val.ID.ToString();
			}
		}
		if (text == null)
		{
			throw new SPException(SPResource.GetString("ViewGone", new object[0]));
		}
		UserListView.ViewId = text;
		UpdateQuickLaunchMenu(-1);
		MenuItem menuItem = MenuQuickLaunch.Items[PeopleGroupPageBase.GroupsMenuItemIndex];
		if (menuItem.ChildItems.Count > 0)
		{
			menuItem.ChildItems[menuItem.ChildItems.Count - 1].Selected = true;
		}
		else
		{
			menuItem.Selected = true;
		}
		if (!((Page)(object)this).IsPostBack)
		{
			((Control)(object)MenuItemAddUserToGroup).Visible = false;
			((Control)(object)MenuItemSetupGroups).Visible = false;
			PeopleGroupPageBase.UpdateUserPageMenuItems(((UnsecuredLayoutsPageBase)this).Web, MenuItemCreateNewGroup, MenuItemEditGroupsQuickLaunch, null, null, null, null);
			if (((Control)(object)MenuItemCreateNewGroup).Visible)
			{
				base.DefaultNewMenuAction = "STSNavigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(MenuItemCreateNewGroup.ClientOnClickNavigateUrl) + "');";
			}
		}
	}
}
