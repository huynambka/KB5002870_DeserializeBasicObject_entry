using System;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.Administration;

internal sealed class AccessServicesMonitorTimerJob : SPFirstAvailableServiceJobDefinition
{
	public const string JobName = "AccessServicesMonitorTimerJob";

	private static readonly SqlString SelectDatabaseCountCommand = SqlString.Constant("SELECT SUM(CASE WHEN state_desc = 'ONLINE' THEN 1 ELSE 0 END), COUNT(*) FROM sys.databases");

	public override string DisplayName => StringManager.GetString(StringManager.StringId.Title_AccessServicesMonitorTimerJob);

	public override string Description => StringManager.GetString(StringManager.StringId.Description_AccessServicesMonitorTimerJob);

	public AccessServicesMonitorTimerJob()
	{
	}

	public AccessServicesMonitorTimerJob(SPService service)
		: base("AccessServicesMonitorTimerJob", service)
	{
		((SPJobDefinition)this).IsDisabled = true;
		SetSchedule(5);
	}

	public void SetSchedule(int minutes)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPMinuteSchedule val = new SPMinuteSchedule();
		val.Interval = minutes;
		((SPJobDefinition)this).Schedule = (SPSchedule)(object)val;
	}

	public override void Execute(SPJobState jobState)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
			SPServiceContextScope val = new SPServiceContextScope(context);
			try
			{
				using (new RequestCache())
				{
					AccessServicesWebServiceApplication local = AccessServicesWebServiceApplication.Local;
					ULS.SendTraceTag(2402515u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesMonitorTimerJob.Execute: Monitoring Web Service Application '{0}'", ((SPPersistedObject)local).DisplayName);
					foreach (AccessServicesDatabaseServerGroup item in (SPPersistedObjectCollection<AccessServicesDatabaseServerGroup>)(object)local.DatabaseServerGroups)
					{
						ULS.SendTraceTag(2402516u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesMonitorTimerJob.Execute: Monitoring Database Server Group '{0}'. Start", ((SPPersistedObject)item).DisplayName);
						int num = 0;
						int num2 = 0;
						int num3 = 0;
						foreach (AccessServicesDatabaseServer item2 in (SPPersistedObjectCollection<AccessServicesDatabaseServer>)(object)item.DatabaseServers)
						{
							ULS.SendTraceTag(2402517u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesMonitorTimerJob.Execute: Monitoring Database Server '{0}'. Start", ((SPPersistedObject)item2).DisplayName);
							string errorDetail = null;
							int databasesOnline = 0;
							int databasesTotal = 0;
							IDatabaseServerConfiguration configuration = new DatabaseServerConfiguration(item2);
							string connectivity;
							if (QueryDatabaseServer(configuration, out databasesOnline, out databasesTotal, ref errorDetail))
							{
								connectivity = "ONLINE";
								int maxDatabasesPerLogicalServer = ApplicationHost.GetMaxDatabasesPerLogicalServer();
								bool flag = DatabaseServerAvailableForCreate(databasesTotal, maxDatabasesPerLogicalServer);
								if (item2.AvailableForCreate != flag)
								{
									item2.AvailableForCreate = flag;
									((SPPersistedObject)item2).Update();
								}
								if (flag && maxDatabasesPerLogicalServer > 0)
								{
									num3 += maxDatabasesPerLogicalServer - databasesTotal;
								}
							}
							else
							{
								TdsPing tdsPing = new TdsPing();
								connectivity = (tdsPing.PingSqlAzure(item2.ServerName) ? ("OFFLINE: SQL query failed - " + errorDetail) : ("OFFLINE: TCP connection failed - SocketError '" + tdsPing.Status.ToString() + "'"));
								num2++;
							}
							num++;
							AccessServicesMonitorUsageProvider.WriteUsageData(((SPPersistedObject)item2).DisplayName, ((SPPersistedObject)item).DisplayName, connectivity, databasesOnline, databasesTotal);
							ULS.SendTraceTag(2402521u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesMonitorTimerJob.Execute: Monitoring Database Server '{0}'. End", ((SPPersistedObject)item2).DisplayName);
						}
						ULS.SendTraceTag(2402522u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesMonitorTimerJob.Execute: Monitoring Database Server Group '{0}'. End", ((SPPersistedObject)item).DisplayName);
						SetPerformanceCounters(num3, num2, num, item.GroupName);
					}
					ULS.SendTraceTag(2402523u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesMonitorTimerJob.Execute: Monitoring Web Service Application '{0}'", ((SPPersistedObject)local).DisplayName);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2402524u, ULSCat.msoulscat_ACCSRV_Administration, ex, "AccessServicesMonitorTimerJob.Execute: Exception thrown: '{0}'", ex);
			throw;
		}
	}

	private static bool QueryDatabaseServer(IDatabaseServerConfiguration configuration, out int databasesOnline, out int databasesTotal, ref string errorDetail)
	{
		ULS.SendTraceTag(2402525u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesMonitorTimerJob.QueryDatabaseServer: Querying Database Server '{0}'. Start", configuration.ServerName);
		bool queried = false;
		int DbOnline = 0;
		int DbTotal = 0;
		try
		{
			ElevatedSqlConnectionScope scope = DataHost.OpenConnectionForDatabaseManagement(configuration);
			try
			{
				SqlRetryUtil.TransactionalSession session = delegate
				{
					using SecureSqlCommand secureSqlCommand = scope.Connection.CreateCommand();
					secureSqlCommand.CommandText = SelectDatabaseCountCommand;
					using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged();
					sqlDataReader.Read();
					DbOnline = sqlDataReader.GetInt32(0);
					DbTotal = sqlDataReader.GetInt32(1);
					ULS.SendTraceTag(2887810u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesMonitorTimerJob.QueryDatabaseServer: Query successful for database server '{0}'. Data retreived: Number of databases online = '{1}'. Number of databases total = '{2}'", configuration.ServerName, DbOnline, DbTotal);
					queried = true;
				};
				SqlRetryUtil.ExecuteTransactionalSession(session, scope);
			}
			finally
			{
				if (scope != null)
				{
					((IDisposable)scope).Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2887811u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesMonitorTimerJob.QueryDatabaseServer: Query failed for Database Server '{0}'. {1} thrown: {2}", configuration.ServerName, ex.GetType().Name, ex.Message);
			string errorCode = GetErrorCode(ex);
			errorDetail = string.Concat(ex.GetType(), (errorCode != null) ? (" '" + errorCode + "'") : null);
		}
		ULS.SendTraceTag(2402527u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesMonitorTimerJob.QueryDatabaseServer: Querying Database Server '{0}'. End", configuration.ServerName);
		databasesOnline = DbOnline;
		databasesTotal = DbTotal;
		return queried;
	}

	public static bool DatabaseServerAvailableForCreate(int databases, int maxDatabasesPerLogicalServer)
	{
		if (maxDatabasesPerLogicalServer >= 0 && databases >= maxDatabasesPerLogicalServer)
		{
			ULS.SendTraceTag(2402519u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesMonitorTimerJob.DatabaseServerAvailableForCreate: Number of databases '{0}' exceeded limit of '{1}'.", databases, maxDatabasesPerLogicalServer);
			return false;
		}
		return true;
	}

	private static string GetErrorCode(Exception ex)
	{
		string result = null;
		if (ex is SqlException)
		{
			result = ((SqlException)ex).Number.ToString(CultureInfo.InvariantCulture);
		}
		else if (ex is AccessServerMessageIdException)
		{
			result = ((AccessServerMessageIdException)ex).ExceptionMessage.Id.ToString();
		}
		return result;
	}

	private static void SetPerformanceCounters(int capacity, int unavailable, int serverCount, string workload)
	{
		int num = 0;
		if (serverCount > 0)
		{
			num = (int)(100.0 * (1.0 - (double)unavailable / (double)serverCount));
		}
		ULS.SendTraceTag(2402528u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesMonitorTimerJob.SetPerformanceCounters: Database server group '{0}'. Remaining capacity for databases is '{1}'. Availablilty of logical servers (connectivity) is '{2}%'. '{3}' unavailable servers out of '{4}' total servers", workload, capacity, num, unavailable, serverCount);
		if (string.Equals(workload, "Access"))
		{
			ULS.PerfmonSet(PCID.AsAdsCapacityAccessWorkload, capacity);
			ULS.PerfmonSet(PCID.AsAdsAvailabilityAccessWorkload, num);
		}
		else if (string.Equals(workload, "Application"))
		{
			ULS.PerfmonSet(PCID.AsAdsCapacityAppWorkload, capacity);
			ULS.PerfmonSet(PCID.AsAdsAvailabilityAppWorkload, num);
		}
	}
}
