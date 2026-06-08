using System;
using System.Collections.Generic;
using System.Data.Common;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class AddonDataProvider : DataProvider
{
	private AddonDataSource dataSource;

	internal AddonDataSource DataSource
	{
		get
		{
			return dataSource;
		}
		set
		{
			dataSource = value;
		}
	}

	internal AddonDataProvider(string providerId, DataProviderConnectionSettings connectionSettings)
		: base(providerId, connectionSettings)
	{
		base.ProviderType = (DataProviderType)6;
	}

	internal override void ExecuteQuery()
	{
		if (DataSource == null || DataSource.Data == null || DataSource.Data.Tables.Count == 0)
		{
			throw new InvalidOperationException();
		}
		base.QueryResults = DataSource.Data;
		UpdateQueryState();
	}

	internal void GatherDataSourceInfo()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		if (base.Queries == null || base.Queries.Count == 0)
		{
			throw new InvalidOperationException();
		}
		SortedDictionary<int, Query>.ValueCollection.Enumerator enumerator = base.Queries.Values.GetEnumerator();
		enumerator.MoveNext();
		Query current = enumerator.Current;
		dataSource = new AddonDataSource();
		dataSource.Id = base.ConnectionSettings.ID;
		dataSource.ConnectionString = ProcessConnectionString();
		dataSource.QueryString = current.CommandText;
		dataSource.Data = current.GetDataStructure();
	}

	private string ProcessConnectionString()
	{
		DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder(useOdbcRules: true);
		dbConnectionStringBuilder.ConnectionString = base.ConnectionSettings.EmbeddedConnectionSettings.ConnectionString;
		dbConnectionStringBuilder.Add("DataModule", base.ProviderId);
		return dbConnectionStringBuilder.ToString();
	}
}
