namespace Microsoft.AnalysisServices.Tabular;

public sealed class PartitionCollection : NamedMetadataObjectCollection<Partition, Table>
{
	internal PartitionCollection(Table parent)
		: base(ObjectType.Partition, parent)
	{
	}

	internal PartitionCollection(Table parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Partition, parent, comparerInfo)
	{
	}
}
