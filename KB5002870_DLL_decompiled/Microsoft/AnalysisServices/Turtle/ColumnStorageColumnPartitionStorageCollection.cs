namespace Microsoft.AnalysisServices.Turtle;

public sealed class ColumnStorageColumnPartitionStorageCollection : ObjectCollection<ColumnStorage, ColumnPartitionStorage>
{
	internal ColumnStorageColumnPartitionStorageCollection(ColumnStorage parent)
		: base(parent)
	{
	}
}
