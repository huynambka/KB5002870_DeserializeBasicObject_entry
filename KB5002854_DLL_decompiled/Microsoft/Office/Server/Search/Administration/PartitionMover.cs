using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class PartitionMover
{
	private delegate void ExecBulkCopyDelegate(CrawlStore source, CrawlStore destination, DataMoveInfo dataMove, string cmdText);

	public static readonly int BulkCopyBatchSize = 100000;

	public static readonly int NumParallelCopies = 4;

	private SearchAdminDatabase admin;

	private int numParallelInserts;

	private int bulkCopyBatchSize;

	private bool useTabLock;

	public PartitionMover(SearchAdminDatabase admin)
		: this(admin, NumParallelCopies, BulkCopyBatchSize, useTabLock: false)
	{
	}

	public PartitionMover(SearchAdminDatabase admin, int numParallelInserts, int bulkCopyBatchSize, bool useTabLock)
	{
		this.admin = admin;
		this.numParallelInserts = numParallelInserts;
		this.bulkCopyBatchSize = bulkCopyBatchSize;
		this.useTabLock = useTabLock;
	}

	public void CopyPartition(CrawlStore source, CrawlStore destination, int partitionID, DataMoveInfo dataMove, int moveOnlyNotDeleted)
	{
		DeletePartition(destination, partitionID, dataMove, 0);
		string text = "*";
		if (dataMove.ExcludedColumns.Count > 0 || dataMove.StaticValueColumns.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<string> columnList = GetColumnList(source, dataMove.TableName);
			foreach (string item in columnList)
			{
				if (!dataMove.ExcludedColumns.Contains(item))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(", ");
					}
					if (dataMove.StaticValueColumns.ContainsKey(item))
					{
						int num = dataMove.StaticValueColumns[item];
						stringBuilder.Append($"{num} AS {item}");
					}
					stringBuilder.Append(item);
				}
			}
			if (stringBuilder.Length > 0)
			{
				text = stringBuilder.ToString();
			}
		}
		if (numParallelInserts <= 1)
		{
			string text2 = "SELECT {0} FROM {1} WHERE {2} = {3} ";
			if (moveOnlyNotDeleted != 0 && dataMove.TableName.Equals("MssCrawlUrlReport", StringComparison.OrdinalIgnoreCase))
			{
				text2 += " AND IsDeleted = 0 ";
			}
			string cmdText = string.Format(text2, text, dataMove.TableName, dataMove.PartitionKey, partitionID.ToString());
			ExecBulkCopy(source, destination, dataMove, cmdText);
			return;
		}
		int rowsToMove = GetRowsToMove(source, dataMove, partitionID, moveOnlyNotDeleted);
		int num2 = rowsToMove / numParallelInserts + 1;
		List<int> list = new List<int>();
		if (numParallelInserts > 1)
		{
			list = GetBatchEndIDs(source, dataMove, partitionID, num2, moveOnlyNotDeleted);
		}
		List<IAsyncResult> list2 = new List<IAsyncResult>();
		List<WaitHandle> list3 = new List<WaitHandle>();
		for (int i = 0; i < list.Count; i++)
		{
			string text3 = "SELECT TOP {0} {1} FROM {2} WHERE {3} = {4} AND {5} > {6}";
			if (moveOnlyNotDeleted != 0 && dataMove.TableName.Equals("MssCrawlUrlReport", StringComparison.OrdinalIgnoreCase))
			{
				text3 += " AND IsDeleted = 0 ";
			}
			text3 += " ORDER BY {5} ASC ";
			string cmdText2 = string.Format(text3, num2, text, dataMove.TableName, dataMove.PartitionKey, partitionID.ToString(), dataMove.BatchingColumn, list[i].ToString());
			ExecBulkCopyDelegate execBulkCopyDelegate = ExecBulkCopy;
			IAsyncResult asyncResult = execBulkCopyDelegate.BeginInvoke(source, destination, dataMove, cmdText2, null, null);
			list2.Add(asyncResult);
			list3.Add(asyncResult.AsyncWaitHandle);
		}
		if (list3.Count > 0)
		{
			WaitHandle.WaitAll(list3.ToArray());
		}
		foreach (IAsyncResult item2 in list2)
		{
			AsyncResult asyncResult2 = (AsyncResult)item2;
			ExecBulkCopyDelegate execBulkCopyDelegate2 = (ExecBulkCopyDelegate)asyncResult2.AsyncDelegate;
			execBulkCopyDelegate2.EndInvoke(asyncResult2);
		}
	}

	public void DeletePartition(CrawlStore target, int partitionID, DataMoveInfo dataMove, int moveOnlyNotDeleted)
	{
		string text = "DELETE FROM {0} WHERE {1} = {2} ";
		if (moveOnlyNotDeleted != 0 && dataMove.TableName.Equals("MssCrawlUrlReport", StringComparison.OrdinalIgnoreCase))
		{
			text += " AND IsDeleted = 0 ";
		}
		string cmdText = string.Format(text, dataMove.TableName, dataMove.PartitionKey, partitionID);
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandTimeout = 0;
		target.Database.SqlSession.ExecuteNonQuery(sqlCommand);
	}

	public void SetInProgressCrawlDataForPartition(CrawlStore partitionOwner, int partitionID)
	{
		Dictionary<int, List<int>> inProgressCrawlsForPartition = GetInProgressCrawlsForPartition(partitionOwner, partitionID);
		foreach (KeyValuePair<int, List<int>> item in inProgressCrawlsForPartition)
		{
			int key = item.Key;
			foreach (int item2 in item.Value)
			{
				string cmdText = "proc_MSS_AddInProgressCrawl";
				using SqlCommand sqlCommand = new SqlCommand(cmdText);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add(new SqlParameter("@CrawlID", item2));
				sqlCommand.Parameters.Add(new SqlParameter("@ContentSourceID", key));
				sqlCommand.Parameters.Add(new SqlParameter("@CrawlStoreID", partitionOwner.Id.ToString()));
				admin.SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}
	}

	public void RecalculateInProgressCrawlsForCrawlStore(CrawlStore target)
	{
		string cmdText = "proc_MSS_RemoveAllInProgressCrawlsForCrawlStore";
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@CrawlStoreID", target.Id.ToString()));
			admin.SqlSession.ExecuteNonQuery(sqlCommand);
		}
		Dictionary<int, List<int>> allInProgressCrawlsForCrawlStore = GetAllInProgressCrawlsForCrawlStore(target);
		foreach (KeyValuePair<int, List<int>> item in allInProgressCrawlsForCrawlStore)
		{
			int key = item.Key;
			foreach (int item2 in item.Value)
			{
				string cmdText2 = "proc_MSS_AddInProgressCrawl";
				using SqlCommand sqlCommand2 = new SqlCommand(cmdText2);
				sqlCommand2.CommandType = CommandType.StoredProcedure;
				sqlCommand2.Parameters.Add(new SqlParameter("@CrawlID", item2));
				sqlCommand2.Parameters.Add(new SqlParameter("@ContentSourceID", key));
				sqlCommand2.Parameters.Add(new SqlParameter("@CrawlStoreID", target.Id.ToString()));
				admin.SqlSession.ExecuteNonQuery(sqlCommand2);
			}
		}
	}

	public void SetPartitionOwner(CrawlStore newOwner, int partitionID)
	{
		string cmdText = $"UPDATE MSSCrawlPartitions SET CrawlStoreID = '{newOwner.Id}' WHERE PartitionID = {partitionID}";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandTimeout = 0;
		admin.SqlSession.ExecuteNonQuery(sqlCommand);
	}

	private void ExecBulkCopy(CrawlStore source, CrawlStore destination, DataMoveInfo dataMove, string cmdText)
	{
		ULS.SendTraceTag(921690u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Starting bulk copy of {0} using using SqlBulkCopy.BatchSize = {1} Command text: {2}", dataMove.TableName, bulkCopyBatchSize, cmdText);
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandTimeout = 0;
		DateTime minValue = DateTime.MinValue;
		DateTime maxValue = DateTime.MaxValue;
		using SqlDataReader sqlDataReader = source.Database.SqlSession.ExecuteReader(sqlCommand);
		SqlBulkCopyOptions copyOptions = SqlBulkCopyOptions.UseInternalTransaction;
		if (useTabLock)
		{
			copyOptions = SqlBulkCopyOptions.TableLock | SqlBulkCopyOptions.UseInternalTransaction;
		}
		using SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(destination.DatabaseConnectionString, copyOptions);
		sqlBulkCopy.BatchSize = bulkCopyBatchSize;
		sqlBulkCopy.DestinationTableName = dataMove.TableName;
		sqlBulkCopy.BulkCopyTimeout = 0;
		for (int i = 0; i < sqlDataReader.FieldCount; i++)
		{
			sqlBulkCopy.ColumnMappings.Add(sqlDataReader.GetName(i), sqlDataReader.GetName(i));
		}
		minValue = DateTime.UtcNow;
		sqlBulkCopy.WriteToServer((IDataReader)sqlDataReader);
		maxValue = DateTime.UtcNow;
		ULS.SendTraceTag(921691u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Completed bulk copy of {0} using using SqlBulkCopy.BatchSize = {1} Command text: {2} Duration: {3}", dataMove.TableName, bulkCopyBatchSize, cmdText, (maxValue - minValue).ToString("g"));
	}

	private List<string> GetColumnList(CrawlStore target, string tableName)
	{
		SqlSession sqlSession = target.Database.SqlSession;
		SqlCommand command = new SqlCommand("SELECT TOP 1 * FROM " + tableName);
		List<string> list = new List<string>();
		using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command, CommandBehavior.SchemaOnly);
		DataTable schemaTable = sqlDataReader.GetSchemaTable();
		foreach (DataRow row in schemaTable.Rows)
		{
			int.Parse(row["ColumnOrdinal"].ToString());
			string item = row["BaseColumnName"].ToString();
			list.Add(item);
		}
		sqlDataReader.Close();
		return list;
	}

	private int GetRowsToMove(CrawlStore source, DataMoveInfo dataMove, int partitionID, int moveOnlyNotDeleted)
	{
		int result = 0;
		string text = "SELECT COUNT(*) FROM {0} WITH (NOLOCK) WHERE {1} = {2} ";
		if (moveOnlyNotDeleted != 0 && dataMove.TableName.Equals("MssCrawlUrlReport", StringComparison.OrdinalIgnoreCase))
		{
			text += " AND IsDeleted = 0 ";
		}
		string cmdText = string.Format(text, dataMove.TableName, dataMove.PartitionKey, partitionID.ToString());
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandTimeout = 0;
		using SqlDataReader sqlDataReader = source.Database.SqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			result = sqlDataReader.GetInt32(0);
		}
		return result;
	}

	private List<int> GetBatchEndIDs(CrawlStore source, DataMoveInfo dataMove, int partitionID, int batchSize, int moveOnlyNotDeleted)
	{
		List<int> list = new List<int>();
		int num = 0;
		int num2 = 0;
		bool flag = true;
		while (flag)
		{
			string text = " SELECT MAX(a.{0}) FROM (SELECT TOP({1}) {0} FROM {2} WITH (NOLOCK) WHERE PartitionID = {3} AND {0} > {4} ";
			if (moveOnlyNotDeleted != 0 && dataMove.TableName.Equals("MssCrawlUrlReport", StringComparison.OrdinalIgnoreCase))
			{
				text += " AND IsDeleted = 0 ";
			}
			text += " ORDER BY {0}) AS a ";
			string cmdText = string.Format("SELECT MAX(a.{0}) FROM (SELECT TOP({1}) {0} FROM {2} WITH (NOLOCK) WHERE PartitionID = {3} AND {0} > {4} ORDER BY {0}) AS a", dataMove.BatchingColumn, batchSize, dataMove.TableName, partitionID.ToString(), num);
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandTimeout = 0;
			using (SqlDataReader sqlDataReader = source.Database.SqlSession.ExecuteReader(sqlCommand))
			{
				while (sqlDataReader.Read())
				{
					if (DBNull.Value != sqlDataReader.GetValue(0))
					{
						object value = sqlDataReader.GetValue(0);
						num2 = int.Parse(value.ToString());
					}
				}
			}
			if (num2 == num)
			{
				flag = false;
				continue;
			}
			list.Add(num);
			num = num2;
		}
		return list;
	}

	private Dictionary<int, List<int>> GetInProgressCrawlsForPartition(CrawlStore target, int partitionID)
	{
		string cmdText = "proc_MSS_GetContentSourceIDsForPartition";
		List<int> list = new List<int>();
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@PartitionID", partitionID));
			using SqlDataReader sqlDataReader = target.Database.SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				int @int = sqlDataReader.GetInt32(0);
				list.Add(@int);
			}
		}
		return GetInProgressCrawlsByContentSourceID(target, list);
	}

	private Dictionary<int, List<int>> GetAllInProgressCrawlsForCrawlStore(CrawlStore target)
	{
		string cmdText = "proc_MSS_GetContentSourceIDs";
		List<int> list = new List<int>();
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			using SqlDataReader sqlDataReader = target.Database.SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				int @int = sqlDataReader.GetInt32(0);
				list.Add(@int);
			}
		}
		return GetInProgressCrawlsByContentSourceID(target, list);
	}

	private Dictionary<int, List<int>> GetInProgressCrawlsByContentSourceID(CrawlStore target, List<int> contentSourceIDList)
	{
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		if (contentSourceIDList.Count == 0)
		{
			return dictionary;
		}
		string cmdText = "proc_MSS_GetInProgressCrawlsByContentSourceID";
		string empty = string.Empty;
		empty = string.Join(",", contentSourceIDList.ToArray());
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@ContentSourceIDList", empty));
		using SqlDataReader sqlDataReader = admin.SqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			int @int = sqlDataReader.GetInt32(0);
			int int2 = sqlDataReader.GetInt32(1);
			if (!dictionary.ContainsKey(int2))
			{
				dictionary.Add(int2, new List<int>());
			}
			dictionary[int2].Add(@int);
		}
		return dictionary;
	}
}
