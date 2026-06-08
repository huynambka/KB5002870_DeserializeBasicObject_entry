using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class PartitionChangeController
{
	public static readonly int PersistFailureRetrySleepIntervalInMillis = 2000;

	private SearchServiceApplication ssa;

	public PartitionChangeController(SearchServiceApplication ssa)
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

	public void ClearStateForSearchApplicationReset()
	{
		PartitionChangeType changeType = GetChangeType();
		if (changeType != PartitionChangeType.None)
		{
			UnregisterPartitionChange(changeType);
		}
		PartitionMoveStateAccessor partitionMoveStateAccessor = new PartitionMoveStateAccessor(ssa);
		partitionMoveStateAccessor.ClearPartitionMoveState();
		PartitionSplitStateAccessor partitionSplitStateAccessor = new PartitionSplitStateAccessor(ssa);
		partitionSplitStateAccessor.ClearAllPartitionSplitStates();
		CrawlDatabaseInfoAccessor crawlDatabaseInfoAccessor = new CrawlDatabaseInfoAccessor(ssa);
		crawlDatabaseInfoAccessor.ClearCrawlDatabaseInfo();
	}

	public Guid? RegisterPartitionChange(PartitionChangeType change, int initialState, out string failureMessage)
	{
		Guid guid = Guid.NewGuid();
		failureMessage = string.Empty;
		SearchApplicationState searchApplicationState = ((change == PartitionChangeType.Move) ? SearchApplicationState.MovePartitions : SearchApplicationState.Rebalance);
		ssa.SetApplicationState(searchApplicationState);
		string cmdText = "proc_MSS_StartPartitionChange";
		bool flag = false;
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@SSAID", SqlDbType.UniqueIdentifier).Value = ((SPPersistedObject)ssa).Id;
			sqlCommand.Parameters.Add("@ChangeID", SqlDbType.UniqueIdentifier).Value = guid;
			sqlCommand.Parameters.Add("@ChangeType", SqlDbType.Int).Value = change;
			sqlCommand.Parameters.Add("@ChangeState", SqlDbType.Int).Value = initialState;
			try
			{
				GetAdminSqlSession().ExecuteNonQuery(sqlCommand);
				int num = (int)sqlCommand.Parameters["@ReturnValue"].Value;
				if (num == 1)
				{
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(921608u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionChangeController.StartPartitionChange: Failed to register partition move due to exception '{1}'. Stack trace '{2}' Additional information: '{3}'", ex.Message, ex.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex));
			}
		}
		if (!flag)
		{
			ssa.ResetApplicationState(searchApplicationState);
			failureMessage = string.Format(StringResourceManager.GetString(LocStringId.CrawlStoreRebalancingOM_FailedToRegisterChange_FailureMessageString), change.ToString(), ((SPPersistedObject)ssa).DisplayName);
			ULS.SendTraceTag(921609u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, failureMessage);
			return null;
		}
		return guid;
	}

	public void EndPartitionChange(PartitionChangeType change, bool remountCrawlComponents)
	{
		//IL_0175: Expected O, but got Unknown
		if (remountCrawlComponents)
		{
			bool flag = true;
			int num = 0;
			while (flag)
			{
				try
				{
					ssa.SearchApi.IncreaseRegistryVersion();
					flag = false;
				}
				catch (Exception ex)
				{
					num++;
					ULS.SendTraceTag(4989076u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionChangeController.EndPartitionChange: Failed to increase registry version on attempt {0} due to exception '{1}'. Stack trace '{2}'", num, ex.Message, ex.StackTrace);
					Thread.Sleep(500);
					ssa = ((SPPersistedObject)ssa).Clone() as SearchServiceApplication;
				}
			}
		}
		ResumeFromRefactoring();
		bool flag2 = true;
		int num2 = 0;
		while (flag2)
		{
			try
			{
				UnregisterPartitionChange(change);
				flag2 = false;
			}
			catch (Exception ex2)
			{
				num2++;
				ULS.SendTraceTag(921610u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionChangeController.EndPartitionChange: Failed to unregister partition move on attempt {0} due to exception '{1}'. Stack trace '{2}' Additional information: '{3}'", num2, ex2.Message, ex2.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex2));
			}
		}
		bool flag3 = true;
		num2 = 0;
		while (flag3)
		{
			try
			{
				SearchApplicationState state = ((change == PartitionChangeType.Move) ? SearchApplicationState.MovePartitions : SearchApplicationState.Rebalance);
				ssa.ResetApplicationState(state);
				flag3 = false;
			}
			catch (UpdatedConcurrencyException ex3)
			{
				ULS.SendTraceTag(1955719u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "PartitionChangeController.EndPartitionChange: Caught UpdatedConcurrencyException when unregistering. Attempt {0}. Exception: {1}", num2, ex3.ToString());
				ssa = ((SPPersistedObject)ssa).Clone() as SearchServiceApplication;
			}
			catch (SPUpdatedConcurrencyException ex4)
			{
				SPUpdatedConcurrencyException ex5 = ex4;
				ULS.SendTraceTag(1955720u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "PartitionChangeController.EndPartitionChange: Caught SPUpdatedConcurrencyException when unregistering. Attempt {0}. Exception: {1}", num2, ((object)ex5).ToString());
				ssa = ((SPPersistedObject)ssa).Clone() as SearchServiceApplication;
			}
		}
	}

	public PartitionChangeType GetChangeType()
	{
		string cmdText = "proc_MSS_GetPartitionChangeType";
		PartitionChangeType result = PartitionChangeType.None;
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SSAID", SqlDbType.UniqueIdentifier).Value = ((SPPersistedObject)ssa).Id;
		using SqlDataReader sqlDataReader = GetAdminSqlSession().ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			if (sqlDataReader.GetValue(0) != null && sqlDataReader.GetValue(0) != DBNull.Value)
			{
				result = (PartitionChangeType)sqlDataReader.GetInt32(0);
			}
		}
		return result;
	}

	public Guid? GetChangeID()
	{
		string cmdText = "proc_MSS_GetPartitionChangeID";
		Guid? result = null;
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SSAID", SqlDbType.UniqueIdentifier).Value = ((SPPersistedObject)ssa).Id;
		using SqlDataReader sqlDataReader = GetAdminSqlSession().ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			if (sqlDataReader.GetValue(0) != null && sqlDataReader.GetValue(0) != DBNull.Value)
			{
				result = sqlDataReader.GetGuid(0);
			}
		}
		return result;
	}

	public int GetChangeState(PartitionChangeType change)
	{
		string cmdText = "proc_MSS_GetPartitionChangeState";
		int result = 0;
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SSAID", SqlDbType.UniqueIdentifier).Value = ((SPPersistedObject)ssa).Id;
		sqlCommand.Parameters.Add("@ChangeType", SqlDbType.Int).Value = change;
		using SqlDataReader sqlDataReader = GetAdminSqlSession().ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			if (sqlDataReader.GetValue(0) != null && sqlDataReader.GetValue(0) != DBNull.Value)
			{
				result = sqlDataReader.GetInt32(0);
			}
		}
		return result;
	}

	public void SetChangeState(PartitionChangeType change, int state)
	{
		string cmdText = "proc_MSS_SetPartitionChangeState";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SSAID", SqlDbType.UniqueIdentifier).Value = ((SPPersistedObject)ssa).Id;
		sqlCommand.Parameters.Add("@ChangeType", SqlDbType.Int).Value = change;
		sqlCommand.Parameters.Add("@ChangeState", SqlDbType.Int).Value = state;
		GetAdminSqlSession().ExecuteNonQuery(sqlCommand);
	}

	public bool PauseForRefactoring(out string failureMessage)
	{
		failureMessage = string.Empty;
		if (IsPausedForRefactoring())
		{
			return true;
		}
		int num = ssa.IsPaused();
		if (2 == (num & 2))
		{
			failureMessage = StringResourceManager.GetString(LocStringId.CrawlStoreRebalancingOM_BackupRestoreInProgress_FailureMessageString);
			return false;
		}
		ssa.SearchApi.PauseForRefactoring();
		return true;
	}

	public void UnregisterPartitionChange(PartitionChangeType change)
	{
		string cmdText = "proc_MSS_EndPartitionChange";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SSAID", SqlDbType.UniqueIdentifier).Value = ((SPPersistedObject)ssa).Id;
		sqlCommand.Parameters.Add("@ChangeType", SqlDbType.Int).Value = change;
		GetAdminSqlSession().ExecuteNonQuery(sqlCommand);
	}

	public bool IsPausingForRefactoring()
	{
		int num = ssa.IsPaused();
		int num2 = 32;
		return (num & num2) == num2;
	}

	public bool IsPausedForRefactoring()
	{
		if (ssa.IsSearchApplicationPaused())
		{
			return IsPausingForRefactoring();
		}
		return false;
	}

	private void ResumeFromRefactoring()
	{
		if (IsPausedForRefactoring() && !ssa.SearchApi.SetRequestToResumeSearchApplication(32, canWait: true))
		{
			ULS.SendTraceTag(921611u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Failed to post request to resume crawls");
		}
	}

	private SqlSession GetAdminSqlSession()
	{
		return ssa.SearchAdminDatabase.SqlSession;
	}
}
