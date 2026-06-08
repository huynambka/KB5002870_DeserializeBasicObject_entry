namespace Microsoft.AnalysisServices.Turtle;

public sealed class HierarchyExtendedMetadataCollection : NamedObjectCollection<Hierarchy, ExtendedMetadata>
{
	internal HierarchyExtendedMetadataCollection(Hierarchy parent)
		: base(parent)
	{
	}
}
