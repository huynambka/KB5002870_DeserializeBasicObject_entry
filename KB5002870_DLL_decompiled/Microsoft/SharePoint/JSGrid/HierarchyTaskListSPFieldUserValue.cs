namespace Microsoft.SharePoint.JSGrid;

internal class HierarchyTaskListSPFieldUserValue : SPFieldUserValue
{
	public HierarchyTaskListSPFieldUserValue(SPWeb web, string fieldValue)
		: base(web, fieldValue)
	{
	}

	public override string ToString()
	{
		return base.ToString() ?? string.Empty;
	}
}
