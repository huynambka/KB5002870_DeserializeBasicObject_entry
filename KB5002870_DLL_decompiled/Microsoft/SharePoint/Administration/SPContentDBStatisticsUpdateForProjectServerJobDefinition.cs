using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("5edee2ef-eb5c-4599-a7bf-6a90b36bec53")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPContentDBStatisticsUpdateForProjectServerJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-update-statistics-out-of-date-projectserver";

	private const string dbInfoStartTime = "StatisticsAreOutOfDateForProjectServerStarted";

	private const string dbInfoEndTime = "StatisticsAreOutOfDateForProjectServerEnded";

	private const string dbInfoResult = "StatisticsAreOutOfDateForProjectServerResult";

	private const string dbInfoError = "StatisticsAreOutOfDateForProjectServerError";

	private const string dbInfoLastSuccessTime = "StatisticsAreOutOfDateForProjectServerLastSuccess";

	public override string DisplayName => SPResource.GetString("TimerJobTitleProjectServerDBstatisticsUpdate");

	public override string Description => SPResource.GetString("TimerJobDescriptionProjectServerDBstatisticsUpdate");

	public SPContentDBStatisticsUpdateForProjectServerJobDefinition()
		: base("job-update-statistics-out-of-date-projectserver", SPFarm.Local.TimerService, null, SPJobLockType.Job)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		if (!SPKillSwitch.IsActivated(new Guid("8BDD0154-B1C4-4CB2-8D21-A690F0B36874"), "04/12/2017", "killProjectServerDBUpdateStats"))
		{
			ULS.SendTraceTag(22913310u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Scanning all servers for out-of-date statistics for ProjectServer in parallel.");
			SPDiagnosticsState state = SPDiagnosticsState.Current;
			Parallel.ForEach(SPFarm.Local.Servers, delegate(SPServer server)
			{
				UpdateServerDBStasticsForProjectServer(server, state);
			});
		}
	}

	private void UpdateServerDBStasticsForProjectServer(SPServer server, SPDiagnosticsState state)
	{
		using (new SPAsyncThreadDiagnosticsContext(state))
		{
			try
			{
				if (server.IsSqlAzure)
				{
					ULS.SendTraceTag(22913311u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping SQL Azure server {0}.", server.Name);
				}
				ULS.SendTraceTag(22913312u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Updating statistics for ProjectServer in all databases on {0}.", server.Name);
				SPDatabaseServiceInstanceCollection sPDatabaseServiceInstanceCollection = new SPDatabaseServiceInstanceCollection(server);
				foreach (SPDatabaseServiceInstance item in sPDatabaseServiceInstanceCollection)
				{
					Guid id = new Guid("8A74ED5C-4EE6-4AD5-B290-50E2386FB0F8");
					HashSet<string> hashSet = new HashSet<string>();
					List<SPContentDatabase> list = new List<SPContentDatabase>();
					bool flag = !SPKillSwitch.IsActivated(id, "10/17/2016", "killRandomDBProcessingForUpdateStats");
					foreach (SPContentDatabase item2 in item.Databases.OfType<SPContentDatabase>())
					{
						if (!item2.SupportsProjectServerStatsUpdate)
						{
							ULS.SendTraceTag(22913313u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Can't update statistics for ProjectServer for database {0} because the database schema version doesn't support project server statistics updates.", item2.Name);
						}
						else
						{
							list.Add(item2);
						}
					}
					if (flag)
					{
						OrderRandomly(list);
					}
					for (int i = 0; i < 2; i++)
					{
						foreach (SPContentDatabase item3 in list)
						{
							string name = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.UpdateServerDBStasticsForProjectServer (Server [{1}], Database [{2}])", GetType().Namespace, GetType().Name, server.Name, item3.Name);
							using SPMonitoredScope scope = new SPMonitoredScope(name, TraceSeverity.Medium);
							bool flag2 = true;
							string text = string.Empty;
							bool flag3 = false;
							LogStartToDatabaseInformation(item3);
							if (hashSet.Contains(item3.Name))
							{
								continue;
							}
							if (item3.Status != SPObjectStatus.Online)
							{
								text = string.Format(CultureInfo.CurrentCulture, "Skipping statistics update for ProjectServer of the database {0} because it's status is {1}.", new object[2] { item3.Name, item3.Status });
								ULS.SendTraceTag(22913314u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
								SPDatabaseMaintenanceJobUsageProvider.LogUsage(scope, item3.Name, text, success: false, "StatisticsAreOutOfDateForProjectServer", server.IsSqlAzure);
								LogEndToDatabaseInformation(item3, result: false, text);
								continue;
							}
							if (!SPContentDatabaseLockManager.CanProcessContentDatabase(item3))
							{
								text = string.Format(CultureInfo.CurrentCulture, "Skipping statistics update of the database {0} because it cannot be processed by a Timer Job.", new object[1] { item3.Name });
								ULS.SendTraceTag(22913315u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
								SPDatabaseMaintenanceJobUsageProvider.LogUsage(scope, item3.Name, text, success: false, "StatisticsAreOutOfDateForProjectServer", server.IsSqlAzure);
								LogEndToDatabaseInformation(item3, result: false, text);
								continue;
							}
							string lockingInfo = string.Empty;
							if (!item3.AcquireUnsafeHighActivityLock("StatisticsAreOutOfDateForProjectServer", out lockingInfo))
							{
								text = $"Skipping statistics update for project server of the database {item3.Name} because it was unable to acquire HighActivityLock. Locking Info: {lockingInfo}";
								ULS.SendTraceTag(22913344u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
								SPDatabaseMaintenanceJobUsageProvider.LogUsage(scope, item3.Name, text, success: false, "StatisticsAreOutOfDateForProjectServer", server.IsSqlAzure);
								LogEndToDatabaseInformation(item3, result: false, text);
								continue;
							}
							flag3 = true;
							ULS.SendTraceTag(22913345u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Updating statistics in the database, {0}.", item3.Name);
							try
							{
								using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateStatisticsForProjectServer())
								{
									item3.SqlSession.ExecuteNonQuery(sPSqlCommand);
								}
								hashSet.Add(item3.Name);
							}
							catch (Exception ex)
							{
								text = string.Format(CultureInfo.CurrentCulture, "An error occured while updating statistics in the database, {0}: {1}", new object[2]
								{
									item3.Name,
									ex.ToString()
								});
								ULS.SendTraceTag(22913346u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
								flag2 = false;
							}
							finally
							{
								if (flag3)
								{
									item3.ReleaseUnsafeHighActivityLock("StatisticsAreOutOfDateForProjectServer");
								}
							}
							SPDatabaseMaintenanceJobUsageProvider.LogUsage(scope, item3.Name, text, flag2, "StatisticsAreOutOfDateForProjectServer", server.IsSqlAzure);
							LogEndToDatabaseInformation(item3, flag2, text);
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(22913347u, ULSCat.msoulscat_WSS_General, ex2, "An error occured while enumerating SPDatabaseServiceInstance for statistics update: ", ex2.ToString());
			}
		}
	}

	private void OrderRandomly<T>(List<T> list)
	{
		Random random = new Random();
		for (int i = 0; i < list.Count; i++)
		{
			int index = random.Next(i, list.Count);
			_ = list[index];
			list[index] = list[i];
			list[i] = list[index];
		}
	}

	private void LogStartToDatabaseInformation(SPDatabase database)
	{
		try
		{
			if (database is SPContentDatabase)
			{
				SPContentDatabase sPContentDatabase = database as SPContentDatabase;
				sPContentDatabase.SetDatabaseInformation("StatisticsAreOutOfDateForProjectServerStarted", DateTime.UtcNow.ToString(CultureInfo.CurrentCulture));
				sPContentDatabase.SetDatabaseInformation("StatisticsAreOutOfDateForProjectServerResult", "INVALID");
				sPContentDatabase.SetDatabaseInformation("StatisticsAreOutOfDateForProjectServerError", string.Empty);
			}
		}
		catch (Exception)
		{
			ULS.SendTraceTag(22913348u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error Logging Stats Update StartTime to DatabaseInformation Table");
		}
	}

	private void LogEndToDatabaseInformation(SPDatabase database, bool result, string error)
	{
		try
		{
			if (database is SPContentDatabase)
			{
				SPContentDatabase sPContentDatabase = database as SPContentDatabase;
				sPContentDatabase.SetDatabaseInformation("StatisticsAreOutOfDateForProjectServerEnded", DateTime.UtcNow.ToString(CultureInfo.CurrentCulture));
				sPContentDatabase.SetDatabaseInformation("StatisticsAreOutOfDateForProjectServerResult", result.ToString(CultureInfo.CurrentCulture));
				sPContentDatabase.SetDatabaseInformation("StatisticsAreOutOfDateForProjectServerError", error);
				if (result)
				{
					sPContentDatabase.SetDatabaseInformation("StatisticsAreOutOfDateForProjectServerLastSuccess", DateTime.UtcNow.ToString(CultureInfo.CurrentCulture));
				}
			}
		}
		catch (Exception)
		{
			ULS.SendTraceTag(22913349u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error Logging Stats Update EndTime to DatabaseInformation Table");
		}
	}
}
