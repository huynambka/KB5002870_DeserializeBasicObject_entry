using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.Administration;

internal abstract class SqlStatsProvider : SPFirstAvailableServiceJobDefinition
{
	private const int LagInMinutes = 120;

	private const string JobSchedule = "daily between 00:00:01 and 02:00:00";

	private static TimeSpan BlankExecutionTimeSpan = new TimeSpan(2, 0, 0);

	[Persisted]
	private DateTime m_timeRangeStartUTC;

	public SqlStatsProvider()
	{
	}

	public SqlStatsProvider(string name, SPService service)
		: base(name, service)
	{
		((SPJobDefinition)this).IsDisabled = true;
		((SPJobDefinition)this).Schedule = SPSchedule.FromString("daily between 00:00:01 and 02:00:00");
		m_timeRangeStartUTC = DateTime.UtcNow.Subtract(new TimeSpan(15, 0, 0, 0));
	}

	public override void Execute(SPJobState jobState)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		ULS.SendTraceTag(2883734u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "{0} : Starting Job.", ((SPPersistedObject)this).Name, DateTime.UtcNow);
		if (IsBlankExecution())
		{
			ULS.SendTraceTag(2883735u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "{0} : New job schedule within BlankExecutionTimeSpan ({1}). Ignoring this invocation.", ((SPPersistedObject)this).Name, BlankExecutionTimeSpan);
		}
		else
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			long ticks = DateTime.Now.Ticks;
			long num = 0L;
			SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
			SPServiceContextScope val = new SPServiceContextScope(context);
			try
			{
				AccessServicesWebServiceApplication local = AccessServicesWebServiceApplication.Local;
				DateTime dateTime = DateTime.UtcNow.Subtract(new TimeSpan(0, 120, 0));
				SqlString command = GetCommand(m_timeRangeStartUTC, dateTime);
				ULS.SendTraceTag(2883736u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "{0} : Retrieving records between '{1}' and '{2}' (UTC). Using following T-SQL query - '{3}'", ((SPPersistedObject)this).Name, m_timeRangeStartUTC, dateTime, command.ToString());
				foreach (AccessServicesDatabaseServerGroup item in (SPPersistedObjectCollection<AccessServicesDatabaseServerGroup>)(object)local.DatabaseServerGroups)
				{
					foreach (AccessServicesDatabaseServer item2 in (SPPersistedObjectCollection<AccessServicesDatabaseServer>)(object)item.DatabaseServers)
					{
						IDatabaseServerConfiguration server = new DatabaseServerConfiguration(item2);
						long num2 = ProcessServer(jobState, server, command);
						num += num2;
						if (jobState.ShouldStop)
						{
							ULS.SendTraceTag(2883737u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "{0} : Job Paused.", ((SPPersistedObject)this).Name);
							return;
						}
					}
				}
				ULS.SendTraceTag(2883738u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "{0} : Updating last visited record time to be '{1}'", ((SPPersistedObject)this).Name, dateTime);
				m_timeRangeStartUTC = dateTime;
				((SPPersistedObject)this).Update(true);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			stopwatch.Stop();
			ULS.SendTraceTag(2883739u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "{0} : Time taken - '{1}'. Total # Rows written - '{2}'.", ((SPPersistedObject)this).Name, stopwatch.Elapsed, num);
			UpdatePerfCounters(ticks, num);
		}
		ULS.SendTraceTag(2883740u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "{0} : Job Finished.", ((SPPersistedObject)this).Name);
	}

	private bool IsBlankExecution()
	{
		DateTime dateTime = ((SPJobDefinition)this).LastRunTime.ToUniversalTime();
		ULS.SendTraceTag(2883741u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "{0} : LastRunTime UTC - '{1}'.", ((SPPersistedObject)this).Name, dateTime);
		TimeSpan timeSpan = DateTime.UtcNow.Subtract(dateTime);
		bool result = timeSpan <= BlankExecutionTimeSpan;
		ULS.SendTraceTag(2883742u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "{0} : Actual TimeSpan between previous and current invocation - {1}.", ((SPPersistedObject)this).Name, timeSpan);
		return result;
	}

	private long ProcessServer(SPJobState jobState, IDatabaseServerConfiguration server, SqlString commandText)
	{
		long count = 0L;
		ElevatedSqlConnectionScope connectionScope = DataHost.OpenConnectionForDatabaseManagement(server);
		try
		{
			if (DataHost.ServerIsSQLAzure(connectionScope.Connection))
			{
				ULS.SendTraceTag(2883743u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "{0} : Database Server '{1}' - Gathering statistics", ((SPPersistedObject)this).Name, server.ServerName);
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				SqlRetryUtil.ExecuteTransactionalSession(delegate
				{
					using SecureSqlCommand secureSqlCommand = connectionScope.Connection.CreateCommand();
					secureSqlCommand.CommandText = commandText;
					using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged();
					if (sqlDataReader.HasRows)
					{
						while (sqlDataReader.Read())
						{
							if (jobState.ShouldStop)
							{
								ULS.SendTraceTag(2883744u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "{0} : Database Server '{1}' - Job is being paused. Found '{2}' records. Count may not be accurate.", ((SPPersistedObject)this).Name, server.ServerName, count);
								break;
							}
							ProcessDataRecord(server, sqlDataReader);
							count++;
						}
					}
				}, connectionScope);
				stopwatch.Stop();
				ULS.SendTraceTag(2883745u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "{0} : Database Server '{1}' - Finished gathering statistics. Found '{2}' records. Time taken '{3}'", ((SPPersistedObject)this).Name, server.ServerName, count, stopwatch.Elapsed);
			}
			else
			{
				ULS.SendTraceTag(2883746u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "{0} : Database Server '{1}' is NOT a Sql Azure Server, skipping.", ((SPPersistedObject)this).Name, server.ServerName);
			}
		}
		finally
		{
			if (connectionScope != null)
			{
				((IDisposable)connectionScope).Dispose();
			}
		}
		return count;
	}

	public abstract SqlString GetCommand(DateTime timeRangeStart, DateTime timeRangeEnd);

	public abstract void ProcessDataRecord(IDatabaseServerConfiguration server, IDataRecord record);

	public abstract void UpdatePerfCounters(long startTicks, long rowCount);
}
