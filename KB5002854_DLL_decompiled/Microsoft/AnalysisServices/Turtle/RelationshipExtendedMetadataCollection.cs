namespace Microsoft.AnalysisServices.Turtle;

public sealed class RelationshipExtendedMetadataCollection : NamedObjectCollection<Relationship, ExtendedMetadata>
{
	internal RelationshipExtendedMetadataCollection(Relationship parent)
		: base(parent)
	{
	}
}
