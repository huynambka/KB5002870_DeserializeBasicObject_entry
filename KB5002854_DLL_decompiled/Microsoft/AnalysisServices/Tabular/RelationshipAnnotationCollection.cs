namespace Microsoft.AnalysisServices.Tabular;

public sealed class RelationshipAnnotationCollection : NamedMetadataObjectCollection<Annotation, Relationship>
{
	public RelationshipAnnotationCollection(Relationship parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal RelationshipAnnotationCollection(Relationship parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
