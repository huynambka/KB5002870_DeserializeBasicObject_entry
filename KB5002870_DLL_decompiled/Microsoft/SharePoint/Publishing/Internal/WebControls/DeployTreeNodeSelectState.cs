namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal enum DeployTreeNodeSelectState
{
	Unknown = -1,
	Unselected,
	UnselectedWithOneOrMoreChildrenSelected,
	SelectedWithNoChildrenSelected,
	SelectedWithOneOrMoreChildrenSelected,
	SelectedWithEntireSubtree,
	SelectedViaAncestor
}
