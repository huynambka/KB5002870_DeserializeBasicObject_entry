using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.SecureStoreService.Server;

internal class SqlSessionWrapper
{
	private uint MaxRetryCountLimit = 10u;

	private uint maxRetryCount;

	private ISecureStoreDatabaseProvider databaseProvider;

	internal uint MaxRetryCount => maxRetryCount;

	internal ISecureStoreDatabaseProvider DatabaseProvider => databaseProvider;

	internal SqlSessionWrapper(ISecureStoreDatabaseProvider databaseProvider, uint retryCount)
	{
		if (retryCount > MaxRetryCountLimit)
		{
			throw new ArgumentOutOfRangeException("retryCount");
		}
		if (databaseProvider == null)
		{
			throw new ArgumentNullException("databaseProvider");
		}
		this.databaseProvider = databaseProvider;
		maxRetryCount = retryCount;
	}

	public SqlDataReader ExecuteReader(Guid? partitionId, SqlCommand command, CommandBehavior behavior)
	{
		int num = 0;
		SqlSession session = DatabaseProvider.GetSession(partitionId, forceGetContentDbSession: false);
		if (SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceRemovePartialStateCheckKillSwitch, "09/14/2017", "Ecosystem_SecureStoreService") && DatabaseProvider is SSContentDatabaseProvider sSContentDatabaseProvider && sSContentDatabaseProvider.IsServiceDBSession(session))
		{
			command = sSContentDatabaseProvider.FallBackCommandToServiceDBVersion(command);
		}
		while (num < MaxRetryCount)
		{
			try
			{
				return session.ExecuteReader(command, behavior, partitionId.HasValue ? new SqlPartitionKey(partitionId.Value) : null);
			}
			catch (SqlException ex)
			{
				num++;
				if (num < MaxRetryCount && IsRetryableSqlException(ex))
				{
					ULS.SendTraceTag(1717728054u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SqlSessionWrapper.ExecuteReader: Retrying ExecuteReader. Retry count: {0}{1}{2}", num, " Exception: ", ex);
					continue;
				}
				if (num < MaxRetryCount)
				{
					ULS.SendTraceTag(3728150u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SqlSessionWrapper.ExecuteReader: Unretryable exception with errorNumber: {0}", ex.Number);
				}
				throw;
			}
		}
		return null;
	}

	public void ExecuteNonQuery(Guid? partitionId, SqlCommand command)
	{
		SqlSession session = DatabaseProvider.GetSession(partitionId, forceGetContentDbSession: false);
		if (SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceRemovePartialStateCheckKillSwitch, "09/14/2017", "Ecosystem_SecureStoreService") && DatabaseProvider is SSContentDatabaseProvider sSContentDatabaseProvider && sSContentDatabaseProvider.IsServiceDBSession(session))
		{
			command = sSContentDatabaseProvider.FallBackCommandToServiceDBVersion(command);
		}
		session.ExecuteNonQuery(command, partitionId.HasValue ? new SqlPartitionKey(partitionId.Value) : null);
	}

	private static bool IsRetryableSqlException(SqlException e)
	{
		int number = e.Number;
		if (number == -2 || number == 53 || number == 1205 || number == 4060 || number == 233 || number == 10052 || number == 10054 || number == 10060 || number == 10061)
		{
			return true;
		}
		return false;
	}
}
