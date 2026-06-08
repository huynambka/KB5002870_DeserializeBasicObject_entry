namespace Microsoft.SharePoint.JSGrid;

internal interface IHierarchyQueryNode
{
	int OutlineLevel { get; }

	bool IsParent { get; }

	object Key { get; }

	object ParentKey { get; }
}
