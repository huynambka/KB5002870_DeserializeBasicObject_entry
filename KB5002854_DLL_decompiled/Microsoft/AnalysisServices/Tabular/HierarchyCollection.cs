namespace Microsoft.AnalysisServices.Tabular;

public sealed class HierarchyCollection : NamedMetadataObjectCollection<Hierarchy, Table>
{
	internal HierarchyCollection(Table parent)
		: base(ObjectType.Hierarchy, parent)
	{
	}

	internal HierarchyCollection(Table parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Hierarchy, parent, comparerInfo)
	{
	}
}
