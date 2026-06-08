using System;
using System.Web.UI;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal static class DeployEcbMenuFactory
{
	internal static DeployEcbMenu CreateDeployEcbMenu(Control ownerTreeView, ObjectSerializer treeViewObject, DeployTreeNode treeNode, string menuPrefix)
	{
		DeployEcbMenu deployEcbMenu = null;
		switch (treeViewObject.Type)
		{
		case "SPWeb":
		case "Area":
			deployEcbMenu = new DeployWebEcbMenu(ownerTreeView, treeViewObject, treeNode, menuPrefix);
			deployEcbMenu.SetupMenuItems();
			return deployEcbMenu;
		default:
			throw new ArgumentException(Resources.GetFormattedString("DeployInvalidTreeViewObject", treeViewObject.Type));
		}
	}
}
