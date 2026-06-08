using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal abstract class DeployEcbMenu : TreeViewEcbMenu
{
	private const string MenuItemSelect = "TVSelect";

	private const string MenuItemSelectTree = "TVSelectTree";

	private const string MenuItemUnselect = "TVUnselect";

	private const string MenuItemUnselectTree = "TVUnselectTree";

	protected DeployEcbMenu(Control ownerControl, ObjectSerializer treeViewObject, DeployTreeNode treeNode)
		: base(ownerControl, treeViewObject)
	{
		((Menu)this).EnableTreeViewClickToOpen = true;
		switch (treeNode.SelectState)
		{
		case DeployTreeNodeSelectState.SelectedWithEntireSubtree:
			((Menu)this).HiddenMenuItemIds = "TVSelect" + Menu.AttributeListDelimiter + "TVSelectTree" + Menu.AttributeListDelimiter + "TVUnselect";
			break;
		case DeployTreeNodeSelectState.SelectedWithNoChildrenSelected:
			((Menu)this).HiddenMenuItemIds = "TVSelect" + Menu.AttributeListDelimiter + "TVSelectTree" + Menu.AttributeListDelimiter + "TVUnselectTree";
			break;
		case DeployTreeNodeSelectState.SelectedWithOneOrMoreChildrenSelected:
			((Menu)this).HiddenMenuItemIds = "TVSelect" + Menu.AttributeListDelimiter + "TVSelectTree";
			break;
		case DeployTreeNodeSelectState.Unselected:
			((Menu)this).HiddenMenuItemIds = "TVUnselect" + Menu.AttributeListDelimiter + "TVUnselectTree";
			break;
		case DeployTreeNodeSelectState.UnselectedWithOneOrMoreChildrenSelected:
			((Menu)this).HiddenMenuItemIds = "TVUnselect";
			break;
		case DeployTreeNodeSelectState.SelectedViaAncestor:
			((Menu)this).HiddenMenuItemIds = "TVSelect" + Menu.AttributeListDelimiter + "TVSelectTree";
			((Menu)this).DisabledMenuItemIds = "TVUnselect" + Menu.AttributeListDelimiter + "TVUnselectTree";
			break;
		}
	}

	protected override void setupTypeSpecificMenu()
	{
	}
}
