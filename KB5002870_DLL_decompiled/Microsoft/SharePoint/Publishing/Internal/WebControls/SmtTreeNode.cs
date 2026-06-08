using System.Web.UI;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal sealed class SmtTreeNode : EcbEnabledTreeNode
{
	private const string MenuPrefix = "OL";

	internal SmtTreeNode(EcbEnabledTreeView owner)
		: base(owner)
	{
	}

	internal SmtTreeNode(EcbEnabledTreeView owner, SPWeb web)
		: base(owner, web)
	{
	}

	internal SmtTreeNode(EcbEnabledTreeView owner, PublishingWeb area)
		: base(owner, area)
	{
	}

	internal SmtTreeNode(EcbEnabledTreeView owner, SPList list)
		: base(owner, list)
	{
	}

	internal SmtTreeNode(EcbEnabledTreeView owner, SPFolder folder)
		: base(owner, folder)
	{
	}

	protected override TreeViewEcbMenu createEcbMenu(Control ownerTreeView, ObjectSerializer treeViewObject, ObjectSerializer treeViewObjectParent)
	{
		CommonUtilities.ConfirmNotNull(base.ownerTreeView.EcbNamingContainer, "EcbNamingContainer");
		return SmtEcbMenuFactory.CreateSmtEcbMenu(base.ownerTreeView.EcbNamingContainer, ownerTreeView as ISmtPageControl, treeViewObject, treeViewObjectParent, "OL");
	}
}
