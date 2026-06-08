namespace Microsoft.AnalysisServices.Turtle;

public sealed class ModelRelationshipCollection : NamedObjectCollection<Model, Relationship>
{
	internal ModelRelationshipCollection(Model parent)
		: base(parent)
	{
	}
}
