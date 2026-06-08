namespace Microsoft.AnalysisServices.Turtle;

public sealed class PartitionExtendedMetadataCollection : NamedObjectCollection<Partition, ExtendedMetadata>
{
	internal PartitionExtendedMetadataCollection(Partition parent)
		: base(parent)
	{
	}
}
