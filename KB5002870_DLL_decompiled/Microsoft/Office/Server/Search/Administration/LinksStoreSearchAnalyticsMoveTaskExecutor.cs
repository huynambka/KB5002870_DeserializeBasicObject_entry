using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Analytics;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class LinksStoreSearchAnalyticsMoveTaskExecutor : LinksStoreMoveTaskExecutor
{
	internal sealed class DatabasePartition
	{
		public Guid Id;

		public SqlConnection Connection;

		public DataTable Table;
	}

	internal sealed class WriteDocuments
	{
		internal static class SearchAnalyticsTable
		{
			public const string FromURL = "FromURL";

			public const string TenantId = "TenantID";

			public const string Pid = "Pid";

			public const string ID = "ID";

			public const string Payload = "Payload";

			public const string Timestamp = "Timestamp";

			public const string DeleteFlag = "DeleteFlag";

			public const string PartitionBucket = "PartitionBucket";

			public const string IndexedChecksum = "IndexedChecksum";

			public const string UrlTenantIdHash = "UrlTenantIdHash";

			public static DataTable CreateDataTable()
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("FromURL", Type.GetType("System.String"));
				dataTable.Columns.Add("TenantID", Type.GetType("System.Guid"));
				dataTable.Columns.Add("Pid", Type.GetType("System.Int16"));
				dataTable.Columns.Add("ID", Type.GetType("System.Int64"));
				dataTable.Columns.Add("Payload", Type.GetType("System.Byte[]"));
				dataTable.Columns.Add("Timestamp", Type.GetType("System.DateTime"));
				dataTable.Columns.Add("DeleteFlag", Type.GetType("System.Boolean"));
				dataTable.Columns.Add("PartitionBucket", Type.GetType("System.Int16"));
				dataTable.Columns.Add("IndexedChecksum", Type.GetType("System.Int32"));
				dataTable.Columns.Add("UrlTenantIdHash", Type.GetType("System.Int64"));
				return dataTable;
			}

			public static void CopyToDataTable(DataTable table, SqlDataReader reader)
			{
				DataRow dataRow = table.NewRow();
				dataRow["FromURL"] = reader["FromURL"];
				dataRow["TenantID"] = reader["TenantID"];
				dataRow["Pid"] = reader["Pid"];
				dataRow["ID"] = reader["ID"];
				dataRow["Payload"] = reader["Payload"];
				dataRow["Timestamp"] = reader["Timestamp"];
				dataRow["DeleteFlag"] = reader["DeleteFlag"];
				dataRow["PartitionBucket"] = reader["PartitionBucket"];
				dataRow["IndexedChecksum"] = reader["IndexedChecksum"];
				dataRow["UrlTenantIdHash"] = reader["UrlTenantIdHash"];
				table.Rows.Add(dataRow);
			}
		}

		internal static class SearchAlertsTable
		{
			public const string ID = "ID";

			public const string ContentSignature = "ContentSignature";

			public const string SchemaSignature = "SchemaSignature";

			public const string PartitionBucket = "PartitionBucket";

			public const string Discovered = "Discovered";

			public const string Modified = "Modified";

			public const string SchemaChanged = "SchemaChanged";

			public static DataTable CreateDataTable()
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("ID", Type.GetType("System.Int64"));
				dataTable.Columns.Add("ContentSignature", Type.GetType("System.Byte[]"));
				dataTable.Columns.Add("SchemaSignature", Type.GetType("System.Byte[]"));
				dataTable.Columns.Add("PartitionBucket", Type.GetType("System.Int16"));
				dataTable.Columns.Add("Discovered", Type.GetType("System.DateTime"));
				dataTable.Columns.Add("Modified", Type.GetType("System.DateTime"));
				dataTable.Columns.Add("SchemaChanged", Type.GetType("System.DateTime"));
				return dataTable;
			}

			public static void CopyToDataTable(DataTable table, SqlDataReader reader)
			{
				DataRow dataRow = table.NewRow();
				dataRow["ID"] = reader["ID"];
				dataRow["ContentSignature"] = reader["ContentSignature"];
				dataRow["SchemaSignature"] = reader["SchemaSignature"];
				dataRow["PartitionBucket"] = reader["PartitionBucket"];
				dataRow["Discovered"] = reader["Discovered"];
				dataRow["Modified"] = reader["Modified"];
				dataRow["SchemaChanged"] = reader["SchemaChanged"];
				table.Rows.Add(dataRow);
			}
		}

		public const int BatchSize = 100000;

		internal static void Upload(DataTable table, string tableName, SqlConnection connection)
		{
			using SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.TableLock | SqlBulkCopyOptions.KeepNulls, null);
			sqlBulkCopy.DestinationTableName = tableName;
			sqlBulkCopy.BatchSize = 0;
			sqlBulkCopy.BulkCopyTimeout = 0;
			foreach (DataColumn column in table.Columns)
			{
				sqlBulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
			}
			sqlBulkCopy.WriteToServer(table);
		}
	}

	private readonly MoveTaskType taskType;

	private readonly string idColumnName;

	private readonly string tableName;

	private SqlConnection sourceConnection;

	private LinksStore sourceLinksStore;

	private Dictionary<Guid, SqlConnection> targetConnections;

	private SearchAnalyticsSettings settings;

	private static readonly Dictionary<MoveTaskType, Func<DataTable>> CreateDataTable = new Dictionary<MoveTaskType, Func<DataTable>>
	{
		{
			MoveTaskType.SearchAlerts,
			WriteDocuments.SearchAlertsTable.CreateDataTable
		},
		{
			MoveTaskType.SearchAnalytics,
			WriteDocuments.SearchAnalyticsTable.CreateDataTable
		}
	};

	private static DatabasePartition CopyRows(MoveTaskType taskType, Dictionary<Guid, DatabasePartition> partitions, SqlDataReader reader, SearchAnalyticsSettings settings)
	{
		return taskType switch
		{
			MoveTaskType.SearchAnalytics => CopySearchAnalyticsRow(partitions, reader, settings), 
			MoveTaskType.SearchAlerts => CopySearchAlertsRow(partitions, reader, settings), 
			_ => throw new InvalidOperationException("Unsupported MoveTaskType " + taskType), 
		};
	}

	internal LinksStoreSearchAnalyticsMoveTaskExecutor(SearchServiceApplication searchApp, RefactoringTask task)
		: base(searchApp, task)
	{
		taskType = (MoveTaskType)task.Parts[0];
		idColumnName = LinksStoreRefactoringUtil.IdColumnNames[taskType];
		tableName = LinksStoreRefactoringUtil.TableNames[taskType];
	}

	public override void ExecuteBatch(SearchApi.RefactoringTaskBatchInfo batch)
	{
		base.batch = batch;
		ULS.SendTraceTag(1452051u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreSearchAnalyticsMoveTaskExecutor: Executing links store {0} refactoring task for batch {1}-{2} on {3}", taskType, batch.startDocId, batch.endDocId, base.Task.SourceComponentId);
		sourceLinksStore = base.SearchApplication.LinksStores[base.Task.SourceComponentId];
		using (sourceConnection = new SqlConnection(sourceLinksStore.DatabaseConnectionString))
		{
			targetConnections = new Dictionary<Guid, SqlConnection>();
			foreach (LinksStore item in (IEnumerable<LinksStore>)base.SearchApplication.LinksStores)
			{
				targetConnections[item.Id] = new SqlConnection(item.DatabaseConnectionString);
			}
			MoveTask(taskType);
		}
	}

	private void MoveTask(MoveTaskType taskType)
	{
		ULS.SendTraceTag(2429534u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor: Start refactoring of table {0}, old store {1}", tableName, base.Task.SourceComponentId);
		DateTime now = DateTime.Now;
		try
		{
			sourceConnection.Open();
			foreach (SqlConnection value in targetConnections.Values)
			{
				value.Open();
			}
			int num = 0;
			while (true)
			{
				try
				{
					MoveTable();
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(2429535u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor caught exception refactoring {0}. Retry {1}. ErrorCode: {2}  Message: {3}", taskType, num, ex.Number, ex.Message);
					if (num == 20)
					{
						throw;
					}
					Thread.Sleep(10000);
					goto IL_00f5;
				}
				break;
				IL_00f5:
				num++;
			}
		}
		finally
		{
			foreach (KeyValuePair<Guid, SqlConnection> targetConnection in targetConnections)
			{
				try
				{
					targetConnection.Value.Close();
				}
				catch
				{
					ULS.SendTraceTag(2429536u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor: Unable to close connection against {0}", targetConnection.Key);
				}
			}
			sourceConnection.Close();
		}
		DateTime now2 = DateTime.Now;
		ULS.SendTraceTag(2429537u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor: End executing links store {0} refactoring task for rows {1}-{2}, took {3} seconds", taskType, batch.startDocId, batch.endDocId, (now2 - now).TotalSeconds);
	}

	private void MoveTable()
	{
		settings = new SearchAnalyticsSettings(base.SearchApplication);
		settings.Refresh();
		if (settings.Aborted)
		{
			ULS.SendTraceTag(2429538u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreSearchAnalyticsMoveTaskExecutor: Skipping links store {0} refactoring task on {1} due to abort", taskType, base.Task.SourceComponentId);
			return;
		}
		Dictionary<Guid, DatabasePartition> dictionary = new Dictionary<Guid, DatabasePartition>();
		foreach (KeyValuePair<Guid, SqlConnection> targetConnection in targetConnections)
		{
			DatabasePartition databasePartition = new DatabasePartition();
			databasePartition.Id = targetConnection.Key;
			DatabasePartition databasePartition2 = databasePartition;
			dictionary[databasePartition2.Id] = databasePartition2;
			databasePartition2.Connection = targetConnection.Value;
			databasePartition2.Table = CreateDataTable[taskType]();
		}
		CopyData(dictionary);
	}

	private void CopyData(Dictionary<Guid, DatabasePartition> partitions)
	{
		string refactoringTempTableNameForTableName = LinksStoreRefactoringUtil.GetRefactoringTempTableNameForTableName(tableName);
		ULS.SendTraceTag(2429539u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "LinksStoreMoveTaskExecutor: copying {0} data rows {1} to {2}", taskType, batch.startDocId, batch.endDocId);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Connection = sourceConnection;
		sqlCommand.CommandTimeout = 0;
		sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "SELECT * FROM {0} WHERE {1} BETWEEN {2} AND {3} ", tableName, idColumnName, batch.startDocId, batch.endDocId);
		using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
		{
			while (sqlDataReader.Read())
			{
				DatabasePartition databasePartition = CopyRows(taskType, partitions, sqlDataReader, settings);
				if (databasePartition.Table.Rows.Count == 100000)
				{
					WriteDocuments.Upload(databasePartition.Table, refactoringTempTableNameForTableName, databasePartition.Connection);
					ULS.SendTraceTag(2429568u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor: batch uploaded {0} {1} rows", databasePartition.Table.Rows.Count, taskType);
					databasePartition.Table.Clear();
				}
			}
		}
		foreach (DatabasePartition value in partitions.Values)
		{
			if (value.Table.Rows.Count > 0)
			{
				WriteDocuments.Upload(value.Table, refactoringTempTableNameForTableName, value.Connection);
				ULS.SendTraceTag(2429569u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor: batch uploaded {0} {1} rows", value.Table.Rows.Count, taskType);
				value.Table.Clear();
			}
		}
		ULS.SendTraceTag(2429570u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "LinksStoreMoveTaskExecutor copied {0} rows {1} to {2}", taskType, batch.startDocId, batch.endDocId);
	}

	private static DatabasePartition CopySearchAnalyticsRow(Dictionary<Guid, DatabasePartition> partitions, SqlDataReader reader, SearchAnalyticsSettings settings)
	{
		short partitionInd = (short)reader["PartitionBucket"];
		DatabasePartition databasePartition = partitions[settings.GetPartition(partitionInd)];
		WriteDocuments.SearchAnalyticsTable.CopyToDataTable(databasePartition.Table, reader);
		return databasePartition;
	}

	private static DatabasePartition CopySearchAlertsRow(Dictionary<Guid, DatabasePartition> partitions, SqlDataReader reader, SearchAnalyticsSettings settings)
	{
		short partitionInd = (short)reader["PartitionBucket"];
		DatabasePartition databasePartition = partitions[settings.GetPartition(partitionInd)];
		WriteDocuments.SearchAlertsTable.CopyToDataTable(databasePartition.Table, reader);
		return databasePartition;
	}
}
