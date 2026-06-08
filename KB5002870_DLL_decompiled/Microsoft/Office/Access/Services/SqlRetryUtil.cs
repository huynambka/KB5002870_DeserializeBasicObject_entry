using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal static class SqlRetryUtil
{
	internal delegate void TransactionalSession();

	internal const int MaximumRetryCount = 4;

	internal const int SleepBetweenConnectionRetries = 5000;

	private const int SqlInvalidFirewallRulesErrorCode = 40615;

	private const int SqlLoginFailedErrorCode = 18456;

	private const string FirewallRulesExceptionMessageTemplate = "Cannot open server '(.+)' requested by the login. Client with IP address '(.+)' is not allowed to access the server.  To enable access, use the SQL Azure Portal or run sp_set_firewall_rule on the master database to create a firewall rule for this IP address or address range.  It may take up to five minutes for this change to take effect\\.";

	private const string LoginFailedExceptionMessageTemplate = "Login failed for user '(.+)'.";

	internal static void ExecuteTransactionalSession(TransactionalSession session, ISqlConnectionFactory sqlConnection)
	{
		bool flag = false;
		for (int i = 0; i < 4; i++)
		{
			try
			{
				session();
			}
			catch (ConnectionRetryException)
			{
				ULS.SendTraceTag(1701776u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Monitorable, "SqlRetryUtil.ExecuteTransactionalSession: A Retry exception was thrown while before transactional session is finished. Retry Attempt#{0}.", i + 1);
				if (i == 4)
				{
					flag = true;
				}
				else
				{
					sqlConnection.ResetConnection();
				}
				continue;
			}
			break;
		}
		if (flag)
		{
			ULS.SendTraceTag(3686988u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlRetryUtil.ExecuteTransactionalSession: All retry attempts failed for server '{0}'", sqlConnection.Connection.DataSource);
			TdsPing.TestConnection(sqlConnection.Connection);
			throw new AccessException(AccessServerMessageId.AccessSqlException_GenericError);
		}
	}

	internal static void OpenConnection(SqlConnection sqlConnection)
	{
		ULS.PerfmonEvent(PCID.AsDalTotalUniqueSQLConnectionAttempts);
		ULS.PerfmonEvent(PCID.AsDalAvgSQLConnectionRetryAttemptsBase);
		ULS.PerfmonEvent(PCID.AsDalAvgSQLConnectionRetryFailuresBase);
		ULS.PerfmonEvent(PCID.AsDalAvgSucceededSQLRetryAttemptsBase);
		ULS.PerfmonEvent(PCID.AsDalAvgSucceededSQLConnectionAttemptsBase);
		for (int i = 0; i < 4; i++)
		{
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.Logon);
			monitoredScopeToLogResponseData.AppendNote("Attempt#", i.ToString(CultureInfo.InvariantCulture));
			try
			{
				ULS.PerfmonEvent(PCID.AsDalTotalSQLConnectionAttempts);
				if (i > 0)
				{
					ULS.PerfmonEvent(PCID.AsDalTotalSqlConnectionRetryAttempts);
				}
				sqlConnection.Open();
				if (i > 0)
				{
					ULS.PerfmonEvent(PCID.AsDalTotalSqlConnectionRetrySuccess);
					ULS.PerfmonEvent(PCID.AsDalAvgSucceededSQLRetryAttempts);
				}
				else
				{
					ULS.PerfmonEvent(PCID.AsDalAvgSucceededSQLConnectionAttempts);
				}
				ULS.PerfmonEvent(PCID.AsDalTotalUniqueSqlConnectionSuccess);
				break;
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(6131858u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "SqlRetryUtil.OpenConnection: A SqlException was thrown while trying to open a connection {{{0}}}", ex);
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				if (ex.Number == 18456)
				{
					IList<string> list = ExtractParameters(ex, "Login failed for user '(.+)'.", "<unknown login>");
					ULSEvent.eventAccSrvSqlLoginFailed.Send(list[0]);
					throw new SqlServerUnreachableException(AccessServerMessageId.DatabaseServerLoginFailed);
				}
				if (ex.Number == 40615)
				{
					IList<string> list2 = ExtractParameters(ex, "Cannot open server '(.+)' requested by the login. Client with IP address '(.+)' is not allowed to access the server.  To enable access, use the SQL Azure Portal or run sp_set_firewall_rule on the master database to create a firewall rule for this IP address or address range.  It may take up to five minutes for this change to take effect\\.", "<unknown server>", "<unknown IP address>");
					ULSEvent.eventAccSrvInvalidDatabaseServerFirewallRules.Send(list2[0], IPAddressFormatter.ToScrubFreeString(list2[1]));
					throw new SqlServerUnreachableException(AccessServerMessageId.DatabaseServerLoginFailed);
				}
				if (i == 3)
				{
					ULS.SendTraceTag(6131859u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "SqlRetryUtil.OpenConnection: Maximum Retries reached. Giving up");
					string @string = string.Empty;
					string string2 = string.Empty;
					try
					{
						if (sqlConnection != null && !string.IsNullOrWhiteSpace(sqlConnection.ConnectionString))
						{
							SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(sqlConnection.ConnectionString);
							@string = sqlConnectionStringBuilder.DataSource;
							string2 = sqlConnectionStringBuilder.InitialCatalog;
							TdsPing.TestConnection(new SecureSqlConnection(sqlConnection));
						}
					}
					catch (Exception)
					{
					}
					ULSEvent.eventAccSrvSqlUnableToConnect_sss.Send(@string, string2, ex.Message);
					ULS.PerfmonEvent(PCID.AsDalAvgSQLConnectionRetryFailures);
					throw new SqlServerUnreachableException(AccessServerMessageId.InternalError);
				}
				int num = (i + 1) * 5000;
				ULS.SendTraceTag(6131860u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "SqlRetryUtil.OpenConnection: Sleeping for {0} milliseconds and Retrying. Attempt#{1}", num, i + 1);
				Thread.Sleep(num);
				ULS.PerfmonEvent(PCID.AsDalAvgSQLConnectionRetryAttempts);
			}
		}
	}

	private static IList<string> ExtractParameters(Exception ex, string messageTemplate, params string[] defaultParameters)
	{
		if (!AccessExceptionMap.ExtractParameters(messageTemplate, ex.Message, out var parameters) || defaultParameters.Length > parameters.Count)
		{
			return defaultParameters;
		}
		return parameters;
	}

	internal static void OpenConnection(SecureSqlConnection secureSqlConnection)
	{
		OpenConnection(((IUnsafeSqlConnection)secureSqlConnection).UnsafeSqlConnection);
	}
}
