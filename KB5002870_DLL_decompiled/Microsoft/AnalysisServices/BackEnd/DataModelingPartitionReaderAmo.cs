using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class DataModelingPartitionReaderAmo : IDataModelingPartitionReader
{
	public IEnumerable<DataModelingPartition> Read(DataModelingTable table)
	{
		IEnumerator enumerator = ((ModelComponentCollection)((DataModelingTableAmo)table).MeasureGroup.Partitions).GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				yield return new DataModelingPartitionAmo(partitionId: ((NamedComponent)(Partition)enumerator.Current).ID, table: (DataModelingTableAmo)table);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}
}
