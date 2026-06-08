namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal sealed class TargetPickerTreeNode : EcbEnabledTreeNode
{
	internal TargetPickerTreeNode(EcbEnabledTreeView owner)
		: base(owner)
	{
	}

	internal TargetPickerTreeNode(EcbEnabledTreeView owner, SPWeb web)
		: base(owner, web)
	{
	}

	internal TargetPickerTreeNode(EcbEnabledTreeView owner, PublishingWeb area)
		: base(owner, area)
	{
	}

	internal TargetPickerTreeNode(EcbEnabledTreeView owner, SPList list)
		: base(owner, list)
	{
	}

	internal TargetPickerTreeNode(EcbEnabledTreeView owner, SPFolder folder)
		: base(owner, folder)
	{
	}
}
