using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal interface ISandboxDataSourceHandler
{
	IEnumerable<DataModelingDataSource> ReadDataSources(DataModelingSandbox sandbox, Dictionary<string, DataModelingDataSource> oldMap);
}
