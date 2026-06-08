using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class LinksStoreQLogMoveTaskExecutor : LinksStoreMoveTaskExecutor
{
	private SqlConnection sourceConnection;

	private SqlConnection targetConnection;

	private LinksStore sourceLinksStore;

	private LinksStore targetLinksStore;

	internal LinksStoreQLogMoveTaskExecutor(SearchServiceApplication searchApp, RefactoringTask task)
		: base(searchApp, task)
	{
	}

	public override void ExecuteBatch(SearchApi.RefactoringTaskBatchInfo batch)
	{
		base.batch = batch;
		ULS.SendTraceTag(1452050u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreQLogMoveTaskExecutor: Executing links store refactoring task for bucket id {0}, type {1}", base.Task.Parts[0], base.Task.TaskType);
		sourceLinksStore = base.SearchApplication.LinksStores[base.Task.SourceComponentId];
		targetLinksStore = base.SearchApplication.LinksStores[base.Task.DestinationComponentId];
		sourceConnection = new SqlConnection(sourceLinksStore.DatabaseConnectionString);
		targetConnection = new SqlConnection(targetLinksStore.DatabaseConnectionString);
		MoveTask(MoveTaskType.Query);
		MoveTask(MoveTaskType.QueryRules);
		MoveTask(MoveTaskType.Blocks);
		MoveTask(MoveTaskType.Results);
		MoveTask(MoveTaskType.Clicks);
		MoveTask(MoveTaskType.O14Clicks);
		MoveTask(MoveTaskType.Docs);
		short bucketId = (short)base.Task.Parts[0];
		QueryLogSettings queryLogSettings = new QueryLogSettings(base.SearchApplication);
		queryLogSettings.UpdatePartition(bucketId, base.Task.DestinationComponentId);
	}

	private void MoveTask(MoveTaskType taskType)
	{
		string text = string.Empty;
		switch (taskType)
		{
		case MoveTaskType.Query:
			text = "MSSQLogPageImpressionQuery";
			break;
		case MoveTaskType.Blocks:
			text = "MSSQLogPageImpressionBlock";
			break;
		case MoveTaskType.Results:
			text = "MSSQLogPageImpressionResult";
			break;
		case MoveTaskType.Clicks:
			text = "MSSQLogPageClick";
			break;
		case MoveTaskType.O14Clicks:
			text = "MSSQLogO14PageClick";
			break;
		case MoveTaskType.Docs:
			text = "MSSQLogResultDocs";
			break;
		case MoveTaskType.QueryRules:
			text = "MSSQLogPageImpressionQueryRule";
			break;
		}
		int num = base.Task.Parts[0];
		ULS.SendTraceTag(2429529u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor: Start moving query log bucket {0}, table {1}, old store {2}, new store {3}", num, text, base.Task.SourceComponentId, base.Task.DestinationComponentId);
		DateTime now = DateTime.Now;
		try
		{
			sourceConnection.Open();
			targetConnection.Open();
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.Connection = sourceConnection;
				sqlCommand.CommandText = "SET XACT_ABORT ON";
				sqlCommand.ExecuteNonQuery();
			}
			using (SqlCommand sqlCommand2 = new SqlCommand())
			{
				sqlCommand2.Connection = targetConnection;
				sqlCommand2.CommandText = "SET XACT_ABORT ON";
				sqlCommand2.ExecuteNonQuery();
			}
			ULS.SendTraceTag(2429530u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor: Moving {0}, type {1}", num, taskType);
			int num2 = 0;
			while (true)
			{
				try
				{
					MoveTable(taskType, text);
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(2429531u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor caught exception. Bucket {0}. Task type: {1}. Retry {2}. ErrorCode: {3}  Message: {4}.", num, base.Task.TaskType.ToString(), num2, ex.Number, ex.Message);
					if (num2 == 20)
					{
						throw;
					}
					Thread.Sleep(10000);
					goto IL_0216;
				}
				break;
				IL_0216:
				num2++;
			}
		}
		finally
		{
			targetConnection.Close();
			sourceConnection.Close();
		}
		DateTime now2 = DateTime.Now;
		ULS.SendTraceTag(2429532u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor: End executing links store refactoring task for bucket id {0}, type {1}, took {2} seconds", base.Task.Parts[0], base.Task.TaskType, (now2 - now).TotalSeconds);
		ULS.SendTraceTag(2429533u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor: End moving query log bucket {0}, table {1}, old store {2}, new store {3}", num, text, base.Task.SourceComponentId, base.Task.DestinationComponentId);
	}

	private void MoveTable(MoveTaskType taskType, string taskMainTableName)
	{
		SqlTransaction sqlTransaction = null;
		try
		{
			if (!IsCopyComplete(targetLinksStore.Database.SqlSession, taskMainTableName))
			{
				sqlTransaction = targetConnection.BeginTransaction();
				CopyData(sqlTransaction, taskType, taskMainTableName);
				sqlTransaction.Commit();
			}
		}
		catch (Exception)
		{
			sqlTransaction?.Rollback();
			throw;
		}
		DeleteData(sourceLinksStore.Database.SqlSession, taskMainTableName);
	}

	private void CopyData(SqlTransaction targetTransaction, MoveTaskType taskType, string taskMainTableName)
	{
		int num = base.Task.Parts[0];
		ULS.SendTraceTag(2466447u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor: Copying data for bucket {0} in table {1}", num, taskMainTableName);
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.Connection = sourceConnection;
			sqlCommand.CommandTimeout = 7200;
			sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "SELECT * FROM {0} WHERE partitionBucket = {1}", new object[2] { taskMainTableName, num });
			using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			using SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(targetConnection, SqlBulkCopyOptions.KeepNulls, targetTransaction);
			sqlBulkCopy.DestinationTableName = taskMainTableName;
			sqlBulkCopy.BatchSize = 100000;
			sqlBulkCopy.BulkCopyTimeout = 7200;
			for (int i = 0; i < sqlDataReader.FieldCount; i++)
			{
				if (!string.Equals(sqlDataReader.GetName(i), "partitionBucket", StringComparison.OrdinalIgnoreCase) || (!string.Equals(taskMainTableName, "MSSQLogPageImpressionQuery", StringComparison.OrdinalIgnoreCase) && !string.Equals(taskMainTableName, "MSSQLogResultDocs", StringComparison.OrdinalIgnoreCase) && !string.Equals(taskMainTableName, "MSSQLogO14PageClick", StringComparison.OrdinalIgnoreCase)))
				{
					sqlBulkCopy.ColumnMappings.Add(i, sqlDataReader.GetName(i));
				}
			}
			sqlBulkCopy.WriteToServer((IDataReader)sqlDataReader);
		}
		ULS.SendTraceTag(2466448u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor: Completed copying data for bucket {0} in table {1}", num, taskMainTableName);
	}

	private void DeleteData(SqlSession sqlSession, string taskMainTableName)
	{
		int num = base.Task.Parts[0];
		ULS.SendTraceTag(2466449u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor: Deleting data for bucket {0} in table {1}", num, taskMainTableName);
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandTimeout = 7200;
			sqlCommand.CommandText = $"DELETE FROM {taskMainTableName} WHERE partitionBucket = {num}";
			sqlSession.ExecuteNonQuery(sqlCommand);
		}
		ULS.SendTraceTag(2466450u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "LinksStoreMoveTaskExecutor: Completed deleting data for bucket {0} in table {1}", num, taskMainTableName);
	}

	private bool IsCopyComplete(SqlSession sqlSession, string taskMainTableName)
	{
		int num = base.Task.Parts[0];
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandTimeout = 60;
		sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "SELECT TOP 1 1 FROM {0} WHERE partitionBucket = {1}", new object[2] { taskMainTableName, num });
		using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
		if (sqlDataReader.Read())
		{
			return true;
		}
		return false;
	}
}
