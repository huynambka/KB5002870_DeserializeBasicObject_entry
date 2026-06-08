using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryLogSettings : LinksStoreSettingsBase<bool>
{
	private int cleanupDays = 100;

	private int loggingPercent = 100;

	private bool enabled = true;

	private int tenantDailyLimit = 65000;

	protected override string InitPartitionInfoSprocName => "dbo.proc_MSS_QLog_InitPartitionInfo";

	protected override string GetPartitionsSprocName => "dbo.proc_MSS_QLog_GetPartitions";

	protected override string SetRepartitioningSprocName => "dbo.proc_MSS_QLog_SetRepartitioning";

	protected override string UpdatePartitionSprocName => "dbo.proc_MSS_QLog_UpdatePartition";

	public bool QLogEnabled
	{
		get
		{
			return enabled;
		}
		set
		{
			ValidateWriteAccess();
			SqlSession sqlSession = base.searchApp.SearchAdminDatabase.SqlSession;
			try
			{
				using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_QLog_SetEnabled");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@enabled", SqlDbType.Bit).Value = value;
				sqlSession.ExecuteNonQuery(sqlCommand);
				int num = (int)sqlCommand.Parameters["@ReturnValue"].Value;
				if (num == base.version + 1)
				{
					enabled = value;
					base.version = num;
				}
				else
				{
					Refresh();
				}
			}
			catch (SqlException ex)
			{
				throw QueryPipelineErrorHandler.TranslateSqlException(ex);
			}
		}
	}

	internal override bool LinksStoreRepartitioningInProgress
	{
		get
		{
			return base.LinksStoreRepartitioningInProgress;
		}
		set
		{
			try
			{
				SetLinksStoreRepartitioningInProgress(SqlDbType.Bit, value);
			}
			catch (SqlException ex)
			{
				throw QueryPipelineErrorHandler.TranslateSqlException(ex);
			}
		}
	}

	public int CleanupDays
	{
		get
		{
			return cleanupDays;
		}
		set
		{
			ValidateWriteAccess();
			SqlSession sqlSession = base.searchApp.SearchAdminDatabase.SqlSession;
			try
			{
				using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_QLog_SetCleanupDays");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@cleanupDays", SqlDbType.Int).Value = value;
				sqlSession.ExecuteNonQuery(sqlCommand);
				int num = (int)sqlCommand.Parameters["@ReturnValue"].Value;
				if (num == base.version + 1)
				{
					cleanupDays = value;
					base.version = num;
				}
				else
				{
					Refresh();
				}
			}
			catch (SqlException ex)
			{
				throw QueryPipelineErrorHandler.TranslateSqlException(ex);
			}
		}
	}

	public int LoggingPercent
	{
		get
		{
			return loggingPercent;
		}
		set
		{
			ValidateWriteAccess();
			SqlSession sqlSession = base.searchApp.SearchAdminDatabase.SqlSession;
			try
			{
				using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_QLog_SetLoggingPercent");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@loggingPercent", SqlDbType.Int).Value = value;
				sqlSession.ExecuteNonQuery(sqlCommand);
				int num = (int)sqlCommand.Parameters["@ReturnValue"].Value;
				if (num == base.version + 1)
				{
					loggingPercent = value;
					base.version = num;
				}
				else
				{
					Refresh();
				}
			}
			catch (SqlException ex)
			{
				throw QueryPipelineErrorHandler.TranslateSqlException(ex);
			}
		}
	}

	public int TenantDailyLimit
	{
		get
		{
			return tenantDailyLimit;
		}
		set
		{
			ValidateWriteAccess();
			SqlSession sqlSession = base.searchApp.SearchAdminDatabase.SqlSession;
			try
			{
				using SqlCommand sqlCommand = new SqlCommand("proc_MSS_QLog_SetTenantDailyLimit");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@tenantDailyLimit", SqlDbType.Int).Value = value;
				sqlSession.ExecuteNonQuery(sqlCommand);
				int num = (int)sqlCommand.Parameters["@ReturnValue"].Value;
				if (num == base.version + 1)
				{
					tenantDailyLimit = value;
					base.version = num;
				}
				else
				{
					Refresh();
				}
			}
			catch (SqlException ex)
			{
				throw QueryPipelineErrorHandler.TranslateSqlException(ex);
			}
		}
	}

	public QueryLogSettings(SearchServiceApplication ssa)
		: base(ssa)
	{
	}

	internal override void InitPartitions()
	{
		try
		{
			base.InitPartitions();
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public override void Refresh()
	{
		lock (base.searchApp)
		{
			SqlSession sqlSession = base.searchApp.SearchAdminDatabase.SqlSession;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			try
			{
				using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_QLog_GetSettingsVersion");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
				sqlSession.ExecuteNonQuery(sqlCommand);
				num = (int)sqlCommand.Parameters["@ReturnValue"].Value;
			}
			catch (SqlException ex)
			{
				throw QueryPipelineErrorHandler.TranslateSqlException(ex);
			}
			if (num < 0)
			{
				ProvisionSettings();
			}
			if (num == base.version)
			{
				return;
			}
			try
			{
				using SqlCommand command = new SqlCommand("dbo.proc_MSS_QLog_GetSettings");
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command);
				if (!sqlDataReader.Read())
				{
					throw new InvalidOperationException("Query logging settings are not initialized in MSSQLogSettings");
				}
				num = (int)sqlDataReader[0];
				num2 = (int)sqlDataReader[1];
				num3 = (int)sqlDataReader[2];
				enabled = (bool)sqlDataReader[3];
				base.repartitioning = (bool)sqlDataReader[4];
				cleanupDays = (int)sqlDataReader[5];
				loggingPercent = (int)sqlDataReader[6];
				tenantDailyLimit = (int)sqlDataReader[7];
			}
			catch (SqlException ex2)
			{
				throw QueryPipelineErrorHandler.TranslateSqlException(ex2);
			}
			if (num2 != base.partitionVersion)
			{
				lock (base.bucketMap)
				{
					base.bucketMap.Clear();
				}
				base.partitionVersion = num2;
			}
			if (num3 != base.storageVersion)
			{
				SearchServiceApplication ssaTo = (SearchServiceApplication)((SPPersistedObject)base.searchApp).Clone();
				CopyLinksStoreSettings(base.searchApp, ssaTo);
				base.searchApp = ssaTo;
				base.storageVersion = num3;
			}
			base.version = num;
		}
	}

	private void ProvisionSettings()
	{
		SqlSession sqlSession = base.searchApp.SearchAdminDatabase.SqlSession;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_QLog_InitSettings");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@enabled", SqlDbType.Bit).Value = enabled;
			sqlCommand.Parameters.Add("@repartitioning", SqlDbType.Bit).Value = base.repartitioning;
			sqlCommand.Parameters.Add("@cleanupDays", SqlDbType.Int).Value = cleanupDays;
			sqlCommand.Parameters.Add("@loggingPercent", SqlDbType.Int).Value = loggingPercent;
			sqlCommand.Parameters.Add("@tenantDailyLimit", SqlDbType.Int).Value = tenantDailyLimit;
			sqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	internal override void UpdatePartition(short bucketId, Guid newStoreId)
	{
		try
		{
			base.UpdatePartition(bucketId, newStoreId);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	internal override Guid GetPartition(int partitionInd)
	{
		try
		{
			return base.GetPartition(partitionInd);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	protected override void CopyLinksStoreSettings(SearchServiceApplication ssaFrom, SearchServiceApplication ssaTo)
	{
		ssaTo.QueryLogSettingsValue = this;
		ssaTo.SearchAnalyticsSettingsValue = ssaFrom.SearchAnalyticsSettingsValue;
	}
}
