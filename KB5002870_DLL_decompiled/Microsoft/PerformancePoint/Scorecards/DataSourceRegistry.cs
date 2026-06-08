using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.PerformancePoint.Scorecards;

public static class DataSourceRegistry
{
	private static Dictionary<string, ConstructorInfo> dataSourceConstructors = new Dictionary<string, ConstructorInfo>();

	public static void RegisterDataSource(Type type)
	{
		ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
		IDataSourceProvider dataSourceProvider = (IDataSourceProvider)constructor.Invoke(null);
		string id = dataSourceProvider.GetId();
		dataSourceConstructors[id] = constructor;
	}

	public static IDataSourceProvider GetDataSource(DataSource dataSource)
	{
		IDataSourceProvider dataSourceProvider = null;
		if (dataSource != null)
		{
			string sourceName = dataSource.SourceName;
			if (dataSourceConstructors.TryGetValue(sourceName, out var value))
			{
				dataSourceProvider = (IDataSourceProvider)value.Invoke(new object[0]);
				dataSourceProvider.SetDataSource(dataSource);
			}
		}
		return dataSourceProvider;
	}

	public static IAdomdDataSourceProvider GetAdomdDataSource(DataSource dataSource)
	{
		IAdomdDataSourceProvider adomdDataSourceProvider = null;
		if (dataSource != null)
		{
			string sourceName = dataSource.SourceName;
			if (dataSourceConstructors.TryGetValue(sourceName, out var value))
			{
				adomdDataSourceProvider = (IAdomdDataSourceProvider)value.Invoke(new object[0]);
				adomdDataSourceProvider.SetDataSource(dataSource);
			}
		}
		return adomdDataSourceProvider;
	}
}
