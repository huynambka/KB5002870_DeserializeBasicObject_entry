using System.Collections.Generic;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class SandboxDataSourceHandlerTabular : ISandboxDataSourceHandler
{
	public IEnumerable<DataModelingDataSource> ReadDataSources(DataModelingSandbox sandbox, Dictionary<string, DataModelingDataSource> oldMap)
	{
		DataModelingSandboxTabular tabularSandbox = (DataModelingSandboxTabular)sandbox.Impl;
		foreach (DataSource ds in (MetadataObjectCollection<DataSource, Model>)(object)tabularSandbox.Database.Model.DataSources)
		{
			string id = ((NamedMetadataObject)ds).Name;
			if (oldMap != null && oldMap.TryGetValue(id, out var modelingDataSource))
			{
				((DataModelingDataSourceTabular)modelingDataSource).Refresh(ds);
			}
			else
			{
				modelingDataSource = new DataModelingDataSourceTabular(tabularSandbox, ds);
			}
			yield return modelingDataSource;
		}
	}
}
