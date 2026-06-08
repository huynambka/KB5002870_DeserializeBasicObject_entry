using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.ServiceModel;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Administration;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal abstract class DataProvider : IDisposable
{
	private const string QueryDelimeter = ";";

	private const string DefaultTableName = "Table";

	private DataProviderConnectionSettings connectionSettings;

	private SortedDictionary<int, int> queryIdToIndexMap = new SortedDictionary<int, int>();

	private SortedDictionary<int, Query> queries = new SortedDictionary<int, Query>();

	private DataSet queryResults = new DataSet();

	private string providerId;

	private DataProviderType providerType;

	internal DataProviderConnectionSettings ConnectionSettings => connectionSettings;

	internal DataSet QueryResults
	{
		get
		{
			return queryResults;
		}
		set
		{
			queryResults = value;
		}
	}

	internal SortedDictionary<int, Query> Queries => queries;

	internal DataProviderType ProviderType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return providerType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			providerType = value;
		}
	}

	internal string ProviderId => providerId;

	protected DataProvider(string providerId, DataProviderConnectionSettings connectionSettings)
	{
		queryResults.Locale = CultureInfo.InvariantCulture;
		this.providerId = providerId;
		this.connectionSettings = connectionSettings;
	}

	public virtual void Dispose()
	{
		if (queryResults != null)
		{
			queryResults.Dispose();
		}
	}

	internal static DataProvider CreateDataProvider(DataProviderConnectionSettings settings, bool disableConfigChecks, string visioFileUrl)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected I4, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Invalid comparison between I4 and Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1647601715u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProvider.CreateDataProvider");
		string connectionString = settings.ActiveConnectionSettings.ConnectionString;
		DataProviderType val = DataConnectionService.ParseConnectionString(connectionString, out var text, out var dataSource);
		string text2 = null;
		if (!disableConfigChecks)
		{
			TrustedDataProvider provider = ConfigStore.CreateTrustedDataProvider(text, val, string.Empty);
			text2 = SecurityUtility.MatchTrustedDataProvider(provider);
		}
		else
		{
			text2 = text;
		}
		if (text2 == null)
		{
			if (text.Contains("Microsoft.ACE.OLEDB.") && isExcelDataSource(dataSource))
			{
				ULS.SendTraceTag(1630888802u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, "The excel data source file is not in the SharePoint");
				throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)114));
			}
			ULS.SendTraceTag(2209952u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, "The server is not configured to trust the data provider: {0}", text);
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)22));
		}
		if ((int)val == 6)
		{
			text = text2;
		}
		DataProviderType val2 = val;
		DataProvider result;
		switch (val2 - 1)
		{
		case 2:
		case 3:
			result = new OdbcDataProvider(text, settings, 4 == (int)val);
			break;
		case 0:
			if (OleDbDataProvider.CanConvertToSqlDataProvider(text))
			{
				SqlDataProvider sqlDataProvider = new SqlDataProvider(text, settings);
				try
				{
					settings.ActiveConnectionSettings.ConnectionString = OleDbDataProvider.MakeSqlDataProviderConnectionString(connectionString);
					val = (DataProviderType)2;
					result = sqlDataProvider;
					sqlDataProvider = null;
				}
				finally
				{
					sqlDataProvider?.Dispose();
				}
			}
			else
			{
				result = new OleDbDataProvider(text, settings);
			}
			break;
		case 1:
			result = new SqlDataProvider(text, settings);
			break;
		case 4:
		{
			WssDataProvider wssDataProvider = new WssDataProvider(text, settings);
			try
			{
				string wssListPath = wssDataProvider.WssListPath;
				if (!disableConfigChecks && !SecurityUtility.CheckDomainCompatability(wssListPath, visioFileUrl))
				{
					ULS.SendTraceTag(1647407724u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, "The domain is incompatible between WSS list data provider site {0} and file site {1}", wssListPath, visioFileUrl);
					throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)109));
				}
				result = wssDataProvider;
				wssDataProvider = null;
			}
			finally
			{
				wssDataProvider?.Dispose();
			}
			break;
		}
		case 5:
			result = new AddonDataProvider(text, settings);
			break;
		default:
			throw new InvalidOperationException("Invalid DataProviderType");
		}
		return result;
	}

	internal static bool DoesConnectionStringRequireCredentials(CredentialsMethod credentialsMethod)
	{
		return CredentialsMethod.None != credentialsMethod;
	}

	internal virtual bool SupportBatchQuery()
	{
		return false;
	}

	internal virtual bool SupportAsynchronousQuery()
	{
		return false;
	}

	internal virtual string CoalesceQueries(DataConnectionSettings settings)
	{
		ULS.SendTraceTag(1647601716u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProvider.CoalesceQueries");
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Query value in queries.Values)
		{
			stringBuilder.Append(GetCommandText(value, settings));
			stringBuilder.Append(";");
		}
		return stringBuilder.ToString();
	}

	internal virtual string MakeConnectionStringWithCredentials(string connectionString, Credentials credentials)
	{
		throw new InvalidOperationException();
	}

	internal void ExecuteQueryWithConnectionFallback()
	{
		ULS.SendTraceTag(1365584u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProvider.ExecuteQueryWithConnectionFallback");
		try
		{
			ExecuteQuery();
		}
		catch (DbException)
		{
			if (FallbackToOtherConnection())
			{
				ExecuteQuery();
				return;
			}
			ULS.SendTraceTag(909206900u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, "Initial query fails and fall back to other connection also fails");
			throw;
		}
	}

	internal virtual void ExecuteQuery()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between I4 and Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between I4 and Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1647601717u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProvider.ExecuteQuery");
		DataConnectionSettings settings = connectionSettings.ActiveConnectionSettings;
		Context context = Context.Create(settings);
		string connectionString = settings.ConnectionString;
		if ((3 == (int)providerType || 4 == (int)providerType) && DataConnectionService.TryGetOdbcConnectionString(connectionString, out var odbcConnectionString))
		{
			connectionString = odbcConnectionString;
		}
		if (DoesConnectionStringRequireCredentials(settings.CredentialsMethod))
		{
			context.SetCredentials(delegate(Credentials credentials)
			{
				connectionString = MakeConnectionStringWithCredentials(connectionString, credentials);
			});
		}
		DescriptionAttribute descriptionAttribute = (DescriptionAttribute)((object)providerType).GetType().GetField(((object)providerType).ToString()).GetCustomAttributes(typeof(DescriptionAttribute), inherit: false)[0];
		DbProviderFactory factory = DbProviderFactories.GetFactory(descriptionAttribute.Description);
		using (DbConnection dbConnection = factory.CreateConnection())
		{
			DbCommand command = factory.CreateCommand();
			try
			{
				DbDataAdapter adapter = factory.CreateDataAdapter();
				dbConnection.ConnectionString = connectionString;
				command.Connection = dbConnection;
				adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
				context.Execute(delegate
				{
					if (SupportBatchQuery())
					{
						command.CommandText = CoalesceQueries(settings);
						adapter.SelectCommand = command;
						adapter.FillSchema(queryResults, SchemaType.Source);
						adapter.Fill(queryResults);
						return;
					}
					int num = 0;
					foreach (Query value in queries.Values)
					{
						command.CommandText = GetCommandText(value, settings);
						adapter.SelectCommand = command;
						DataTable dataTable = new DataTable();
						try
						{
							dataTable.Locale = CultureInfo.InvariantCulture;
							dataTable.BeginLoadData();
							adapter.FillSchema(dataTable, SchemaType.Source);
							dataTable.TableName = "Table" + Convert.ToString(checked(num++), CultureInfo.InvariantCulture);
							adapter.Fill(dataTable);
							dataTable.EndLoadData();
							queryResults.Tables.Add(dataTable);
							dataTable = null;
						}
						finally
						{
							dataTable?.Dispose();
						}
					}
				});
			}
			finally
			{
				if (command != null)
				{
					((IDisposable)command).Dispose();
				}
			}
		}
		UpdateQueryState();
	}

	internal IAsyncResult BeginQueryWithConnectionFallback()
	{
		try
		{
			return BeginQuery();
		}
		catch (DbException)
		{
			if (FallbackToOtherConnection())
			{
				ULS.SendTraceTag(8255249u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Opening the SQL connection with ODC file fails.");
			}
			else
			{
				if (connectionSettings.ActiveConnectionSettings.CredentialsMethod != CredentialsMethod.Integrated)
				{
					ULS.SendTraceTag(1365585u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, "Initial query fails and fall back to other connection also fails");
					throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)0));
				}
				ULS.SendTraceTag(8255250u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Opening the SQL connection with User Credentials fails.");
				connectionSettings.ActiveConnectionSettings.CredentialsMethod = CredentialsMethod.None;
			}
		}
		try
		{
			return BeginQuery();
		}
		catch (DbException)
		{
			ULS.SendTraceTag(8255251u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, "Opening the SQL connection with Unattended Service account fails or Embedded connection fails.");
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)0));
		}
	}

	internal virtual IAsyncResult BeginQuery()
	{
		throw new InvalidOperationException();
	}

	internal virtual void EndQuery(IAsyncResult result)
	{
		throw new InvalidOperationException();
	}

	internal virtual void AddQuery(Query query)
	{
		ULS.SendTraceTag(1647601718u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProvider.AddQuery");
		lock (((ICollection)queries).SyncRoot)
		{
			queryIdToIndexMap.Add(query.QueryId, queries.Count);
			queries.Add(query.QueryId, query);
		}
	}

	internal DataView GetData(int queryId)
	{
		ULS.SendTraceTag(1647601719u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProvider.GetData");
		int index = queryIdToIndexMap[queryId];
		DataTable table = queryResults.Tables[index];
		DataView dataView = queryResults.DefaultViewManager.CreateDataView(table);
		dataView.AllowDelete = false;
		dataView.AllowEdit = false;
		dataView.AllowNew = false;
		return dataView;
	}

	internal bool FallbackToOtherConnection()
	{
		ULS.SendTraceTag(1647601720u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProvider.FallbackToOtherConnection");
		if (connectionSettings != null)
		{
			connectionSettings.FallbackConnection = false;
		}
		return false;
	}

	internal string GetFirstRecordsetName()
	{
		using (SortedDictionary<int, Query>.ValueCollection.Enumerator enumerator = queries.Values.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				Query current = enumerator.Current;
				return current.RecordsetName;
			}
		}
		return string.Empty;
	}

	protected void UpdateQueryState()
	{
		ULS.SendTraceTag(1647601721u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataProvider.UpdateQueryState");
		foreach (Query value in queries.Values)
		{
			DataView data = GetData(value.QueryId);
			DataTable table = data.Table;
			Dictionary<string, Column> columns = value.Columns;
			foreach (Column value2 in columns.Values)
			{
				if (!table.Columns.Contains(value2.Name))
				{
					value2.State = ColumnState.Deleted;
				}
				else if (!value2.IsCompatible(table.Columns[value2.Name].DataType))
				{
					value2.State = ColumnState.Changed;
				}
			}
			foreach (DataColumn column2 in table.Columns)
			{
				if (!columns.ContainsKey(column2.ColumnName) && Column.TryConvert(column2.DataType, out var visioDataType))
				{
					Column column = new Column(column2.ColumnName, column2.ColumnName, visioDataType, column2.Unique);
					column.State = ColumnState.Added;
					columns.Add(column2.ColumnName, column);
				}
			}
		}
	}

	private static bool isExcelDataSource(string dataSource)
	{
		if (!string.IsNullOrEmpty(dataSource))
		{
			if (!dataSource.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) && !dataSource.EndsWith(".xlsm", StringComparison.OrdinalIgnoreCase) && !dataSource.EndsWith(".xlsb", StringComparison.OrdinalIgnoreCase) && !dataSource.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
			{
				return dataSource.EndsWith(".xlw", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	private static string GetCommandText(Query query, DataConnectionSettings settings)
	{
		if (string.IsNullOrEmpty(settings.CommandText))
		{
			return query.CommandText;
		}
		return settings.CommandText;
	}
}
