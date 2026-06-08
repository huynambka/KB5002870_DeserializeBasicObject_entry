namespace Microsoft.AnalysisServices.Turtle;

public sealed class HierarchyLevelCollection : NamedObjectCollection<Hierarchy, Level>
{
	internal HierarchyLevelCollection(Hierarchy parent)
		: base(parent)
	{
	}
}
