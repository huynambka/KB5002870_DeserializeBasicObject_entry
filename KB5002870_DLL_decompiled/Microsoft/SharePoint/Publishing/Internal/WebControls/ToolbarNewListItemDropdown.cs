using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class ToolbarNewListItemDropdown : ToolbarDropdown
{
	private const string ListMenuTemplate = "TBNewListItemMenuTemplate";

	private const string ListNewItemUrl = "ListNewItemUrl";

	private const string ListNewFolderUrl = "ListNewFolderUrl";

	private const string ListNewItemMenu = "SmtToolbarDropdownNewItem";

	public ToolbarNewListItemDropdown()
	{
	}

	public ToolbarNewListItemDropdown(string id, string menuText, string title, string accessKey, string image, string imageAlt, string cssStyle, string width, bool displayState, bool enabledState, string nodeIdentity, string parentIdentity)
		: base(id, menuText, title, accessKey, image, imageAlt, cssStyle, width, displayState, enabledState, nodeIdentity, parentIdentity)
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		EnsureChildControls();
	}

	protected override void CreateChildControls()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		base.CreateChildControls();
		dropdownMenu = new Menu(base.Title);
		dropdownMenu.MenuFormat = (MenuFormat)2;
		dropdownMenu.TemplateId = "TBNewListItemMenuTemplate";
		((Control)(object)dropdownMenu).ID = CommonUtilities.GetUniqueControlId("SmtToolbarDropdownNewItem");
		dropdownMenu.HoverCellActiveCssClass = "ms-menubuttonactivehover";
		dropdownMenu.HoverCellInActiveCssClass = "ms-menubuttoninactivehover";
		dropdownMenu.InitializeControlIds(NamingContainer);
		((WebControl)(object)dropdownMenu).AccessKey = AccessKey;
		Controls.Add((Control)(object)dropdownMenu);
		base.ChildControlsCreated = true;
	}

	protected override void SetupMenuItems()
	{
		base.SetupMenuItems();
		if (wssObject.Type == "SPFolder")
		{
			try
			{
				SPListItem item = wssObject.Folder.Item;
				if (item != null)
				{
					if (!((SPSecurableObject)item).DoesUserHavePermissions((SPBasePermissions)2))
					{
						dropdownMenu.HiddenMenuItemIds = "TBNewListItemNewFolder,TBNewListItemNewItem";
					}
				}
				else if (!wssObject.Folder.ParentListId.Equals(Guid.Empty) && !((SPSecurableObject)wssObject.Folder.ParentWeb.Lists[wssObject.Folder.ParentListId]).DoesUserHavePermissions((SPBasePermissions)2))
				{
					dropdownMenu.HiddenMenuItemIds = "TBNewListItemNewFolder,TBNewListItemNewItem";
				}
			}
			catch (SPException)
			{
				dropdownMenu.HiddenMenuItemIds = "TBNewListItemNewItem";
			}
			dropdownMenu.TokenNamesAndValues.Add("ListNewItemUrl", SmtUrlGenerator.GetFolderNewItemLink(wssObject.Folder));
			dropdownMenu.TokenNamesAndValues.Add("ListNewFolderUrl", SmtUrlGenerator.GetFolderNewFolderLink(wssObject.Folder));
		}
		else
		{
			if (!((SPSecurableObject)wssObject.List).DoesUserHavePermissions((SPBasePermissions)2))
			{
				dropdownMenu.HiddenMenuItemIds = "TBNewListItemNewFolder,TBNewListItemNewItem";
			}
			dropdownMenu.TokenNamesAndValues.Add("ListNewItemUrl", SmtUrlGenerator.GetListNewItemLink(wssObject));
			dropdownMenu.TokenNamesAndValues.Add("ListNewFolderUrl", SmtUrlGenerator.GetListNewFolderLink(wssObject));
		}
	}
}
