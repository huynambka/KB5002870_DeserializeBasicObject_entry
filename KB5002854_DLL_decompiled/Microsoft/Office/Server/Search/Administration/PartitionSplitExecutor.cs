using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class PartitionSplitExecutor
{
	private SearchServiceApplication ssa;

	public PartitionSplitExecutor(SearchServiceApplication ssa)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		this.ssa = ssa;
	}

	public bool SplitMasterPartition(int masterPartitionID, List<PartitionSplitState> splits)
	{
		PartitionSplitStateAccessor partitionSplitStateAccessor = new PartitionSplitStateAccessor(ssa);
		foreach (PartitionSplitState split in splits)
		{
			if (split.SplitComplete)
			{
				continue;
			}
			string cmdText = "proc_MSS_SplitPartition";
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@OldPartitionID", split.PartitionID));
			sqlCommand.Parameters.Add(new SqlParameter("@NewPartitionID", split.NewPartitionID));
			sqlCommand.Parameters.Add(new SqlParameter("@AccessHashMask", split.AccessHashMask));
			CrawlStore crawlStore = ssa.CrawlStores[split.CrawlStoreID];
			try
			{
				crawlStore.Database.SqlSession.ExecuteNonQuery(sqlCommand);
				split.SplitComplete = true;
				partitionSplitStateAccessor.SetPartitionSplitState(split);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(921734u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionSplitExecutor.SplitMasterPartition: Aborting partition split due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex.Message, ex.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex));
				return false;
			}
		}
		List<PartitionSplitState> list = null;
		try
		{
			list = partitionSplitStateAccessor.GetPartitionSplitStates();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(921735u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionSplitExecutor.SplitMasterPartition: Tried to retrieve persisted partition split info and failed.  Aborting partition split due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex2.Message, ex2.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex2));
			return false;
		}
		foreach (PartitionSplitState item in list)
		{
			if (item.MasterPartitionID == masterPartitionID && !item.SplitComplete)
			{
				ULS.SendTraceTag(921739u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionSplitExecutor.SplitMasterPartition: Expected that all partition splits for master partition {0} would be complete but found incomplete split: CrawlStoreID: {1} PartitionID: {2} NewPartitionID: {3} AccessHashMask: {4}.  Aborting split.", masterPartitionID, item.CrawlStoreID, item.PartitionID, item.NewPartitionID, item.AccessHashMask);
				return false;
			}
		}
		string cmdText2 = "proc_MSS_SplitMasterPartition";
		using (SqlCommand sqlCommand2 = new SqlCommand(cmdText2))
		{
			int num = list.Count * 2;
			int num2 = (int)Math.Log(num, 2.0);
			sqlCommand2.CommandType = CommandType.StoredProcedure;
			sqlCommand2.Parameters.Add(new SqlParameter("@MasterPartitionID", masterPartitionID));
			sqlCommand2.Parameters.Add(new SqlParameter("@TargetSplitCount", num2));
			try
			{
				ssa.SearchAdminDatabase.SqlSession.ExecuteNonQuery(sqlCommand2);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(921741u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionSplitExecutor.SplitMasterPartition: Aborting execution on master partition split due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex3.Message, ex3.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex3));
				return false;
			}
		}
		bool flag = true;
		int num3 = 0;
		while (flag)
		{
			try
			{
				partitionSplitStateAccessor.ClearPartitionSplitState(masterPartitionID);
				flag = false;
			}
			catch (Exception ex4)
			{
				num3++;
				ULS.SendTraceTag(921742u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionSplitExecutor.SplitMasterPartition: Could not persist completed master partition split state on attempt {0} due to exception '{1}'. Stack trace '{2}' Additional information: '{3}'", num3, ex4.Message, ex4.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex4));
				Thread.Sleep(PartitionSplitStateAccessor.PersistFailureRetrySleepIntervalInMillis);
			}
		}
		ULS.SendTraceTag(921743u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "PartitionSplitExecutor.SplitMasterPartition: Split completed successfully for master partition {0}", masterPartitionID);
		return true;
	}
}
