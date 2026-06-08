using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public abstract class PartitionSource
{
	private Partition partition;

	internal abstract PartitionSourceType Type { get; }

	internal bool IsRemoved { get; private set; }

	public Partition Partition
	{
		get
		{
			return partition;
		}
		internal set
		{
			partition = value;
		}
	}

	internal abstract void LoadDataFromPartition(Partition partition);

	internal abstract void MoveDataToPartition(Partition partition);

	internal void AttachToPartition(Partition partition, bool moveDataToPartition)
	{
		this.partition = partition;
		if (moveDataToPartition)
		{
			MoveDataToPartition(partition);
		}
	}

	internal void DetachFromPartition()
	{
		LoadDataFromPartition(partition);
		partition = null;
		MarkAsRemoved();
	}

	internal abstract IEnumerable<CustomizedPropertyName> GetCustomizedPropertyNames();

	internal void MarkAsRemoved()
	{
		IsRemoved = true;
	}
}
