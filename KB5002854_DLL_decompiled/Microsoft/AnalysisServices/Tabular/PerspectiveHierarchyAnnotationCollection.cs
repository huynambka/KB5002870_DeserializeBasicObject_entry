namespace Microsoft.AnalysisServices.Tabular;

public sealed class PerspectiveHierarchyAnnotationCollection : NamedMetadataObjectCollection<Annotation, PerspectiveHierarchy>
{
	public PerspectiveHierarchyAnnotationCollection(PerspectiveHierarchy parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal PerspectiveHierarchyAnnotationCollection(PerspectiveHierarchy parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
