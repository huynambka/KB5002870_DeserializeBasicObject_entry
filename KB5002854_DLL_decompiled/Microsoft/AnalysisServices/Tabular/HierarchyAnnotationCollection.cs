namespace Microsoft.AnalysisServices.Tabular;

public sealed class HierarchyAnnotationCollection : NamedMetadataObjectCollection<Annotation, Hierarchy>
{
	public HierarchyAnnotationCollection(Hierarchy parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal HierarchyAnnotationCollection(Hierarchy parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
