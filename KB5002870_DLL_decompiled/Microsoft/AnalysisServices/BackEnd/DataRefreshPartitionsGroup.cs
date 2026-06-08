using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataRefreshPartitionsGroup
{
	private List<DataModelingPartition> partitions;

	private ProcessType processType;

	public ReadOnlyCollection<DataModelingPartition> Partitions => new ReadOnlyCollection<DataModelingPartition>(partitions);

	public ProcessType ProcessType => processType;

	internal bool RecalculateAfterProcessClear { get; set; }

	public DataRefreshPartitionsGroup(ProcessType processType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		partitions = new List<DataModelingPartition>();
		this.processType = processType;
	}

	public void AddModelingPartition(DataModelingPartition partition)
	{
		partitions.Add(partition);
	}

	internal bool Contains(DataModelingPartition partition)
	{
		return partitions.Contains(partition);
	}
}
