namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveTablePerspectiveHierarchyCollection : NamedObjectCollection<PerspectiveTable, PerspectiveHierarchy>
{
	internal PerspectiveTablePerspectiveHierarchyCollection(PerspectiveTable parent)
		: base(parent)
	{
	}
}
