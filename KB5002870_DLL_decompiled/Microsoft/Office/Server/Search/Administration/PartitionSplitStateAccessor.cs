using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class PartitionSplitStateAccessor
{
	public static readonly int PersistFailureRetrySleepIntervalInMillis = 2000;

	private SearchServiceApplication ssa;

	public PartitionSplitStateAccessor(SearchServiceApplication ssa)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		this.ssa = ((SPPersistedObject)ssa).Clone() as SearchServiceApplication;
		if ((SPPersistedObject)(object)this.ssa == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("Cloned search service application was null.");
		}
	}

	public List<PartitionSplitState> GetPartitionSplitStates()
	{
		string cmdText = "proc_MSS_GetPartitionSplitStates";
		List<PartitionSplitState> list = new List<PartitionSplitState>();
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SSAID", SqlDbType.UniqueIdentifier).Value = ((SPPersistedObject)ssa).Id;
		using SqlDataReader sqlDataReader = GetAdminSqlSession().ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			Guid guid = sqlDataReader.GetGuid(0);
			Guid guid2 = sqlDataReader.GetGuid(1);
			int @int = sqlDataReader.GetInt32(2);
			int int2 = sqlDataReader.GetInt32(3);
			int int3 = sqlDataReader.GetInt32(4);
			int int4 = sqlDataReader.GetInt32(5);
			bool boolean = sqlDataReader.GetBoolean(6);
			PartitionSplitState item = new PartitionSplitState(guid, guid2, @int, int2, int3, int4, boolean);
			list.Add(item);
		}
		return list;
	}

	public void SetPartitionSplitState(PartitionSplitState split)
	{
		string cmdText = "proc_MSS_SetPartitionSplitState";
		ULS.SendTraceTag(921622u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PartitionMover.SetPartitionSplitState:  Writing split SSA {0} MasterPartitionID {1} CrawlStoreID {2} PartitionID {3} NewPartitionID {4} AccessHashMask {5} SplitComplete {6}", split.SSAID, split.CrawlStoreID, split.MasterPartitionID, split.PartitionID, split.NewPartitionID, split.AccessHashMask, split.SplitComplete);
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SSAID", SqlDbType.UniqueIdentifier).Value = split.SSAID;
		sqlCommand.Parameters.Add("@CrawlStoreID", SqlDbType.UniqueIdentifier).Value = split.CrawlStoreID;
		sqlCommand.Parameters.Add("@MasterPartitionID", SqlDbType.Int).Value = split.MasterPartitionID;
		sqlCommand.Parameters.Add("@PartitionID", SqlDbType.Int).Value = split.PartitionID;
		sqlCommand.Parameters.Add("@NewPartitionID", SqlDbType.Int).Value = split.NewPartitionID;
		sqlCommand.Parameters.Add("@AccessHashMask", SqlDbType.Int).Value = split.AccessHashMask;
		sqlCommand.Parameters.Add("@SplitComplete", SqlDbType.Bit).Value = split.SplitComplete;
		GetAdminSqlSession().ExecuteNonQuery(sqlCommand);
	}

	public void SetPartitionSplitStates(List<PartitionSplitState> splits)
	{
		foreach (PartitionSplitState split in splits)
		{
			SetPartitionSplitState(split);
		}
	}

	public void ClearPartitionSplitState(int masterPartitionID)
	{
		string cmdText = "proc_MSS_ClearPartitionSplitStates";
		ULS.SendTraceTag(921623u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "PartitionMover.ClearPartitionSplitState:  Clearing all state for SSA {0} MasterPartitionID {1}", ((SPPersistedObject)ssa).Id, masterPartitionID);
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SSAID", SqlDbType.UniqueIdentifier).Value = ((SPPersistedObject)ssa).Id;
		sqlCommand.Parameters.Add("@MasterPartitionID", SqlDbType.Int).Value = masterPartitionID;
		GetAdminSqlSession().ExecuteNonQuery(sqlCommand);
	}

	public void ClearAllPartitionSplitStates()
	{
		List<PartitionSplitState> partitionSplitStates = GetPartitionSplitStates();
		foreach (PartitionSplitState item in partitionSplitStates)
		{
			ClearPartitionSplitState(item.MasterPartitionID);
		}
	}

	private SqlSession GetAdminSqlSession()
	{
		return ssa.SearchAdminDatabase.SqlSession;
	}
}
