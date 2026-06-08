using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal interface IDataModelingPartitionReader
{
	IEnumerable<DataModelingPartition> Read(DataModelingTable table);
}
