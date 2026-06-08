namespace Microsoft.AnalysisServices.Turtle;

public sealed class TablePartitionCollection : NamedObjectCollection<Table, Partition>
{
	internal TablePartitionCollection(Table parent)
		: base(parent)
	{
	}
}
