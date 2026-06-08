namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveHierarchyExtendedMetadataCollection : NamedObjectCollection<PerspectiveHierarchy, ExtendedMetadata>
{
	internal PerspectiveHierarchyExtendedMetadataCollection(PerspectiveHierarchy parent)
		: base(parent)
	{
	}
}
