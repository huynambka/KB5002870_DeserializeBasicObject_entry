namespace Microsoft.AnalysisServices.Tabular;

public sealed class RelationshipCollection : NamedMetadataObjectCollection<Relationship, Model>
{
	internal RelationshipCollection(Model parent)
		: base(ObjectType.Relationship, parent)
	{
	}

	internal RelationshipCollection(Model parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Relationship, parent, comparerInfo)
	{
	}
}
