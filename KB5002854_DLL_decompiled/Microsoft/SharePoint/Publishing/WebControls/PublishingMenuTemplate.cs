using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class PublishingMenuTemplate : MenuTemplate
{
	internal static void addChildrenRecursive(Control parentControl, IHierarchicalEnumerable myHE, Menu topMenu)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		foreach (object item in myHE)
		{
			IHierarchyData hierarchyData = myHE.GetHierarchyData(item);
			PublishingMenuItem publishingMenuItem = new PublishingMenuItem(hierarchyData as ConsoleHierarchyData, item);
			if (hierarchyData.HasChildren)
			{
				SubMenuTemplate val = new SubMenuTemplate();
				val.Text = publishingMenuItem.DisplayText;
				((Control)(object)val).ID = publishingMenuItem.ID;
				if (publishingMenuItem.Enabled)
				{
					addChildrenRecursive((Control)(object)val, hierarchyData.GetChildren(), topMenu);
					parentControl.Controls.Add((Control)(object)val);
					continue;
				}
				MenuItemTemplate val2 = new MenuItemTemplate();
				val2.Text = publishingMenuItem.DisplayText;
				((Control)(object)val2).ID = publishingMenuItem.ID;
				val2.ImageUrl = publishingMenuItem.ImageUrl;
				val2.Title = publishingMenuItem.Title;
				parentControl.Controls.Add((Control)(object)val2);
				topMenu.DisabledMenuItems.Add(val2);
				continue;
			}
			if (publishingMenuItem.IsSeparator)
			{
				MenuSeparatorTemplate child = new MenuSeparatorTemplate();
				parentControl.Controls.Add((Control)(object)child);
				continue;
			}
			MenuItemTemplate val3 = new MenuItemTemplate();
			val3.Text = publishingMenuItem.DisplayText;
			((Control)(object)val3).ID = publishingMenuItem.ID;
			val3.ImageUrl = publishingMenuItem.ImageUrl;
			val3.Title = publishingMenuItem.Title;
			if (publishingMenuItem.ClientOnClickScript.Length != 0)
			{
				val3.ClientOnClickScript = publishingMenuItem.ClientOnClickScript;
			}
			else
			{
				val3.ClientOnClickNavigateUrl = publishingMenuItem.NavigateUrl;
			}
			if (publishingMenuItem.ClientOnClickScript.ToUpperInvariant() == ConsoleUtilities.DeadLink.ToUpperInvariant())
			{
				publishingMenuItem.Enabled = false;
			}
			if (!publishingMenuItem.Enabled)
			{
				topMenu.DisabledMenuItems.Add(val3);
			}
			parentControl.Controls.Add((Control)(object)val3);
		}
	}
}
