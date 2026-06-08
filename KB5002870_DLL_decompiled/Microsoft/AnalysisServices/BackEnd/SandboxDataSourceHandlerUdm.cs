using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class SandboxDataSourceHandlerUdm : ISandboxDataSourceHandler
{
	public IEnumerable<DataModelingDataSource> ReadDataSources(DataModelingSandbox sandbox, Dictionary<string, DataModelingDataSource> oldMap)
	{
		DataModelingSandboxAmo amoSandbox = (DataModelingSandboxAmo)sandbox.Impl;
		Database database = amoSandbox.Database;
		if (database.DataSources == null)
		{
			yield break;
		}
		foreach (DataSource item in (ModelComponentCollection)database.DataSources)
		{
			DataSource amoDataSource = item;
			if (!string.Equals(((NamedComponent)amoDataSource).ID, "PushedDataSource-F052E9FD-98DA-441C-A0C0-B84DA82E5F25", StringComparison.Ordinal))
			{
				if (oldMap != null && oldMap.TryGetValue(((NamedComponent)amoDataSource).ID, out var dataSource))
				{
					((DataModelingDataSourceAmo)dataSource).Refresh(amoDataSource);
				}
				else
				{
					dataSource = new DataModelingDataSourceAmo(amoSandbox, amoDataSource);
				}
				yield return dataSource;
			}
		}
	}
}
