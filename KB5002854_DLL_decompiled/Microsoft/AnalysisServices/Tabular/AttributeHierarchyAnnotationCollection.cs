namespace Microsoft.AnalysisServices.Tabular;

public sealed class AttributeHierarchyAnnotationCollection : NamedMetadataObjectCollection<Annotation, AttributeHierarchy>
{
	public AttributeHierarchyAnnotationCollection(AttributeHierarchy parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal AttributeHierarchyAnnotationCollection(AttributeHierarchy parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
