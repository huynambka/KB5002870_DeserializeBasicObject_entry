namespace Microsoft.AnalysisServices.Turtle;

public sealed class TableHierarchyCollection : NamedObjectCollection<Table, Hierarchy>
{
	internal TableHierarchyCollection(Table parent)
		: base(parent)
	{
	}
}
