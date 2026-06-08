using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading.Tasks;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class StatisticsAreOutOfDate : SPRepairableHealthAnalysisRule
{
	private const string dbInfoStartTime = "StatisticsAreOutOfDateStarted";

	private const string dbInfoEndTime = "StatisticsAreOutOfDateEnded";

	private const string dbInfoResult = "StatisticsAreOutOfDateResult";

	private const string dbInfoError = "StatisticsAreOutOfDateError";

	private const string dbInfoLastSuccessTime = "StatisticsAreOutOfDateLastSuccess";

	public override string Summary => SPResource.GetString("HealthRule_Summary_StatisticsAreOutOfDate", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_StatisticsAreOutOfDate", new object[0]);

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_StatisticsAreOutOfDate", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)2;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPTimerService);
			val.RepairAutomatically = true;
			return val;
		}
	}

	public override long KnowledgeBaseArticleId => 163441L;

	private static void LogStartToDatabaseInformation(SPDatabase database)
	{
		try
		{
			if (database is SPContentDatabase)
			{
				SPContentDatabase val = (SPContentDatabase)(object)((database is SPContentDatabase) ? database : null);
				val.SetDatabaseInformation("StatisticsAreOutOfDateStarted", DateTime.UtcNow.ToString(CultureInfo.CurrentCulture));
				val.SetDatabaseInformation("StatisticsAreOutOfDateResult", "INVALID");
				val.SetDatabaseInformation("StatisticsAreOutOfDateError", string.Empty);
			}
		}
		catch (Exception)
		{
			ULS.SendTraceTag(20292065u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Error Logging Stats Update StartTime to DatabaseInformation Table");
		}
	}

	private static void LogEndToDatabaseInformation(SPDatabase database, bool result, string error)
	{
		try
		{
			if (database is SPContentDatabase)
			{
				SPContentDatabase val = (SPContentDatabase)(object)((database is SPContentDatabase) ? database : null);
				val.SetDatabaseInformation("StatisticsAreOutOfDateEnded", DateTime.UtcNow.ToString(CultureInfo.CurrentCulture));
				val.SetDatabaseInformation("StatisticsAreOutOfDateResult", result.ToString(CultureInfo.CurrentCulture));
				val.SetDatabaseInformation("StatisticsAreOutOfDateError", error);
				if (result)
				{
					val.SetDatabaseInformation("StatisticsAreOutOfDateLastSuccess", DateTime.UtcNow.ToString(CultureInfo.CurrentCulture));
				}
			}
		}
		catch (Exception)
		{
			ULS.SendTraceTag(20292066u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Error Logging Stats Update EndTime to DatabaseInformation Table");
		}
	}

	public override SPHealthCheckStatus Check()
	{
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		return (SPHealthCheckStatus)1;
	}

	public override SPHealthRepairStatus Repair()
	{
		ULS.SendTraceTag(3728223u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Scanning all servers for out-of-date statistics in parallel.");
		SPDiagnosticsState state = SPDiagnosticsState.Current;
		Parallel.ForEach((IEnumerable<SPServer>)SPFarm.Local.Servers, delegate(SPServer server)
		{
			RepairSPServer(server, state);
		});
		return (SPHealthRepairStatus)0;
	}

	internal static void RepairSPServer(SPServer server, SPDiagnosticsState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected O, but got Unknown
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		SPAsyncThreadDiagnosticsContext val = new SPAsyncThreadDiagnosticsContext(state);
		try
		{
			SPDatabaseServiceInstanceCollection val2 = new SPDatabaseServiceInstanceCollection(server);
			if (((SPPersistedObjectCollection<SPDatabaseServiceInstance>)(object)val2).Count == 0)
			{
				ULS.SendTraceTag(36480400u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Server {0} does not host DB's, skipping.", new object[1] { ((SPPersistedObject)server).Name });
				return;
			}
			if (server.IsSqlAzure && SPKillSwitch.IsActivated(new Guid("7dc0181e-bdc2-4406-be75-d9c576c73d93"), "3/3/2018", "SkipStatsUpdateForSQLAzure"))
			{
				ULS.SendTraceTag(4572001u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Skipping SQL Azure server {0}.", new object[1] { ((SPPersistedObject)server).Name });
				return;
			}
			bool flag = !SPKillSwitch.IsActivated(new Guid("d91bd8ac-9ad5-4b9b-bd17-8a8a851c2cf3"), "2/16/2018", "CheckForOffPeakTime");
			bool flag2 = false;
			ULS.SendTraceTag(1668100472u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Updating statistics in all databases on {0}.", new object[1] { ((SPPersistedObject)server).Name });
			foreach (SPDatabaseServiceInstance item in (SPPersistedObjectCollection<SPDatabaseServiceInstance>)(object)val2)
			{
				if (flag2)
				{
					break;
				}
				Guid guid = new Guid("8A74ED5C-4EE6-4AD5-B290-50E2386FB0F8");
				List<string> list = new List<string>();
				List<SPDatabase> list2 = new List<SPDatabase>();
				bool flag3 = !SPKillSwitch.IsActivated(guid, "10/17/2016", "killRandomDBProcessingForUpdateStats");
				foreach (SPDatabase item2 in (SPPersistedObjectCollection<SPDatabase>)(object)item.Databases)
				{
					list2.Add(item2);
				}
				if (flag3)
				{
					list2 = DatabasesAreFragmented.OrderRandomly(list2);
				}
				for (int i = 0; i < 2; i++)
				{
					if (flag2)
					{
						break;
					}
					foreach (SPDatabase item3 in list2)
					{
						if (flag && !SPUtility.IsOffPeakTime())
						{
							ULS.SendTraceTag(36262912u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Time is now out of Off Peak window - skipping remaining stats update for server {0}", new object[1] { ((SPPersistedObject)server).Name });
							flag2 = true;
							break;
						}
						string text = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.Administration.Health.StatisticsAreOutOfDate.Repair (Server [{0}], Database [{1}])", new object[2]
						{
							((SPPersistedObject)server).Name,
							((SPPersistedObject)item3).Name
						});
						SPMonitoredScope val3 = new SPMonitoredScope(text, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
						try
						{
							bool flag4 = true;
							string text2 = string.Empty;
							bool flag5 = false;
							if (list.Contains(((SPPersistedObject)item3).Name))
							{
								continue;
							}
							LogStartToDatabaseInformation(item3);
							if ((int)((SPPersistedObject)item3).Status != 0)
							{
								text2 = string.Format(CultureInfo.CurrentCulture, "Skipping statistics update of the database {0} because it it's status is {1}.", new object[2]
								{
									((SPPersistedObject)item3).Name,
									((SPPersistedObject)item3).Status
								});
								ULS.SendTraceTag(1684171826u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, text2);
								SPDatabaseMaintenanceJobUsageProvider.LogUsage(val3, ((SPPersistedObject)item3).Name, text2, false, "StatisticsAreOutOfDate", server.IsSqlAzure);
								LogEndToDatabaseInformation(item3, result: false, text2);
								continue;
							}
							SPContentDatabase val4 = (SPContentDatabase)(object)((item3 is SPContentDatabase) ? item3 : null);
							if (!((SPPersistedObject)(object)val4 != (SPPersistedObject)null))
							{
								goto IL_03ad;
							}
							if (!SPContentDatabaseLockManager.CanProcessContentDatabase(val4))
							{
								text2 = string.Format(CultureInfo.CurrentCulture, "Skipping statistics update of the database {0} because it cannot be processed by a Timer Job.", new object[1] { ((SPPersistedObject)val4).Name });
								ULS.SendTraceTag(4994643u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, text2);
								SPDatabaseMaintenanceJobUsageProvider.LogUsage(val3, ((SPPersistedObject)item3).Name, text2, false, "StatisticsAreOutOfDate", server.IsSqlAzure);
								LogEndToDatabaseInformation(item3, result: false, text2);
								continue;
							}
							string empty = string.Empty;
							if (!val4.AcquireUnsafeHighActivityLock("StatisticsAreOutOfDate", ref empty, "HighActivityLock"))
							{
								text2 = $"Skipping auto statistics update of the database {((SPPersistedObject)val4).Name} because it was unable to acquire HighActivityLock. Locking Info: {empty}";
								ULS.SendTraceTag(22913309u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, text2);
								SPDatabaseMaintenanceJobUsageProvider.LogUsage(val3, ((SPPersistedObject)item3).Name, text2, false, "StatisticsAreOutOfDate", server.IsSqlAzure);
								LogEndToDatabaseInformation(item3, result: false, text2);
								continue;
							}
							flag5 = true;
							goto IL_03ad;
							IL_03ad:
							ULS.SendTraceTag(1668100473u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Updating statistics in the database, {0}.", new object[1] { ((SPPersistedObject)item3).Name });
							try
							{
								if (SPDiagnosticsProvider.DatabaseObjectExists("proc_UpdateStatistics", 'P', item3.SqlSession))
								{
									SPSqlCommand val5 = SPStoredProceduresContent.proc_UpdateStatistics();
									try
									{
										item3.SqlSession.ExecuteNonQuery(SPSqlCommand.op_Implicit(val5));
									}
									finally
									{
										((IDisposable)val5)?.Dispose();
									}
									list.Add(((SPPersistedObject)item3).Name);
								}
							}
							catch (Exception ex)
							{
								text2 = string.Format(CultureInfo.CurrentCulture, "An error occured while updating statistics in the database, {0}: {1}", new object[2]
								{
									((SPPersistedObject)item3).Name,
									ex.ToString()
								});
								ULS.SendTraceTag(1698259558u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, text2);
								flag4 = false;
							}
							finally
							{
								if (flag5)
								{
									try
									{
										if (val4.SupportsUpdateDatabaseDefaultOptions)
										{
											SPSqlCommand val6 = SPStoredProceduresContent.proc_UpdateDatabaseDefaultOptions();
											try
											{
												item3.SqlSession.ExecuteNonQuery(SPSqlCommand.op_Implicit(val6));
											}
											finally
											{
												((IDisposable)val6)?.Dispose();
											}
										}
									}
									catch (Exception ex2)
									{
										text2 = string.Format(CultureInfo.CurrentCulture, "An error occured while performing Post Rebuild Update to the database, {0}", new object[2]
										{
											((SPPersistedObject)item3).Name,
											ex2.ToString()
										});
										flag4 = false;
										ULS.SendExceptionTag(20305178u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, ex2, text2, new object[0]);
									}
									val4.ReleaseUnsafeHighActivityLock("StatisticsAreOutOfDate", "HighActivityLock");
								}
								LogEndToDatabaseInformation(item3, flag4, text2);
								SPDatabaseMaintenanceJobUsageProvider.LogUsage(val3, ((SPPersistedObject)item3).Name, text2, flag4, "StatisticsAreOutOfDate", server.IsSqlAzure);
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(3728225u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, ex3, "An error occured while enumerating SPDatabaseServiceInstance for statistics update: ", new object[1] { ex3.ToString() });
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
