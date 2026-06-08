using System.Collections.Generic;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class DataModelingPartitionReaderTabular : IDataModelingPartitionReader
{
	public IEnumerable<DataModelingPartition> Read(DataModelingTable table)
	{
		using IEnumerator<Partition> enumerator = ((MetadataObjectCollection<Partition, Table>)(object)((DataModelingTableTabular)table).Table.Partitions).GetEnumerator();
		while (enumerator.MoveNext())
		{
			yield return new DataModelingPartitionTabular(partition: enumerator.Current, table: (DataModelingTableTabular)table);
		}
	}
}
