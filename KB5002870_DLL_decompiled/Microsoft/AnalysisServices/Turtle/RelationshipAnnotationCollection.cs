namespace Microsoft.AnalysisServices.Turtle;

public sealed class RelationshipAnnotationCollection : AnnotationCollection<Relationship>
{
	internal RelationshipAnnotationCollection(Relationship parent)
		: base(parent)
	{
	}
}
