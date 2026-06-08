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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200081C RID: 2076
	[Guid("5edee2ef-eb5c-4599-a7bf-6a90b36bec53")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPContentDBStatisticsUpdateForProjectServerJobDefinition : SPJobDefinition
	{
		// Token: 0x0600554E RID: 21838 RVA: 0x00294631 File Offset: 0x00292831
		public SPContentDBStatisticsUpdateForProjectServerJobDefinition()
			: base("job-update-statistics-out-of-date-projectserver", SPFarm.Local.TimerService, null, SPJobLockType.Job)
		{
		}

		// Token: 0x170017E2 RID: 6114
		// (get) Token: 0x0600554F RID: 21839 RVA: 0x0029464A File Offset: 0x0029284A
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleProjectServerDBstatisticsUpdate", new object[0]);
			}
		}

		// Token: 0x170017E3 RID: 6115
		// (get) Token: 0x06005550 RID: 21840 RVA: 0x0029465C File Offset: 0x0029285C
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionProjectServerDBstatisticsUpdate", new object[0]);
			}
		}

		// Token: 0x06005551 RID: 21841 RVA: 0x0029468C File Offset: 0x0029288C
		public override void Execute(Guid targetInstanceId)
		{
			if (!SPKillSwitch.IsActivated(new Guid("8BDD0154-B1C4-4CB2-8D21-A690F0B36874"), "04/12/2017", "killProjectServerDBUpdateStats"))
			{
				ULS.SendTraceTag(22913310U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Scanning all servers for out-of-date statistics for ProjectServer in parallel.");
				SPDiagnosticsState state = SPDiagnosticsState.Current;
				Parallel.ForEach<SPServer>(SPFarm.Local.Servers, delegate(SPServer server)
				{
					this.UpdateServerDBStasticsForProjectServer(server, state);
				});
			}
		}

		// Token: 0x06005552 RID: 21842 RVA: 0x00294700 File Offset: 0x00292900
		private void UpdateServerDBStasticsForProjectServer(SPServer server, SPDiagnosticsState state)
		{
			using (new SPAsyncThreadDiagnosticsContext(state))
			{
				try
				{
					if (server.IsSqlAzure)
					{
						ULS.SendTraceTag(22913311U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping SQL Azure server {0}.", new object[] { server.Name });
					}
					ULS.SendTraceTag(22913312U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Updating statistics for ProjectServer in all databases on {0}.", new object[] { server.Name });
					SPDatabaseServiceInstanceCollection spdatabaseServiceInstanceCollection = new SPDatabaseServiceInstanceCollection(server);
					foreach (SPDatabaseServiceInstance spdatabaseServiceInstance in spdatabaseServiceInstanceCollection)
					{
						Guid guid = new Guid("8A74ED5C-4EE6-4AD5-B290-50E2386FB0F8");
						HashSet<string> hashSet = new HashSet<string>();
						List<SPContentDatabase> list = new List<SPContentDatabase>();
						bool flag = !SPKillSwitch.IsActivated(guid, "10/17/2016", "killRandomDBProcessingForUpdateStats");
						foreach (SPContentDatabase spcontentDatabase in spdatabaseServiceInstance.Databases.OfType<SPContentDatabase>())
						{
							if (!spcontentDatabase.SupportsProjectServerStatsUpdate)
							{
								ULS.SendTraceTag(22913313U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Can't update statistics for ProjectServer for database {0} because the database schema version doesn't support project server statistics updates.", new object[] { spcontentDatabase.Name });
							}
							else
							{
								list.Add(spcontentDatabase);
							}
						}
						if (flag)
						{
							this.OrderRandomly<SPContentDatabase>(list);
						}
						for (int i = 0; i < 2; i++)
						{
							foreach (SPContentDatabase spcontentDatabase2 in list)
							{
								string text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.UpdateServerDBStasticsForProjectServer (Server [{1}], Database [{2}])", new object[]
								{
									base.GetType().Namespace,
									base.GetType().Name,
									server.Name,
									spcontentDatabase2.Name
								});
								using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope(text, TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
								{
									bool flag2 = true;
									string text2 = string.Empty;
									bool flag3 = false;
									this.LogStartToDatabaseInformation(spcontentDatabase2);
									if (!hashSet.Contains(spcontentDatabase2.Name))
									{
										if (spcontentDatabase2.Status != SPObjectStatus.Online)
										{
											text2 = string.Format(CultureInfo.CurrentCulture, "Skipping statistics update for ProjectServer of the database {0} because it's status is {1}.", new object[] { spcontentDatabase2.Name, spcontentDatabase2.Status });
											ULS.SendTraceTag(22913314U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
											SPDatabaseMaintenanceJobUsageProvider.LogUsage(spmonitoredScope, spcontentDatabase2.Name, text2, false, "StatisticsAreOutOfDateForProjectServer", server.IsSqlAzure);
											this.LogEndToDatabaseInformation(spcontentDatabase2, false, text2);
										}
										else if (!SPContentDatabaseLockManager.CanProcessContentDatabase(spcontentDatabase2))
										{
											text2 = string.Format(CultureInfo.CurrentCulture, "Skipping statistics update of the database {0} because it cannot be processed by a Timer Job.", new object[] { spcontentDatabase2.Name });
											ULS.SendTraceTag(22913315U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
											SPDatabaseMaintenanceJobUsageProvider.LogUsage(spmonitoredScope, spcontentDatabase2.Name, text2, false, "StatisticsAreOutOfDateForProjectServer", server.IsSqlAzure);
											this.LogEndToDatabaseInformation(spcontentDatabase2, false, text2);
										}
										else
										{
											string empty = string.Empty;
											if (!spcontentDatabase2.AcquireUnsafeHighActivityLock("StatisticsAreOutOfDateForProjectServer", out empty, "HighActivityLock"))
											{
												text2 = string.Format("Skipping statistics update for project server of the database {0} because it was unable to acquire HighActivityLock. Locking Info: {1}", spcontentDatabase2.Name, empty);
												ULS.SendTraceTag(22913344U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
												SPDatabaseMaintenanceJobUsageProvider.LogUsage(spmonitoredScope, spcontentDatabase2.Name, text2, false, "StatisticsAreOutOfDateForProjectServer", server.IsSqlAzure);
												this.LogEndToDatabaseInformation(spcontentDatabase2, false, text2);
											}
											else
											{
												flag3 = true;
												ULS.SendTraceTag(22913345U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Updating statistics in the database, {0}.", new object[] { spcontentDatabase2.Name });
												try
												{
													using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateStatisticsForProjectServer())
													{
														spcontentDatabase2.SqlSession.ExecuteNonQuery(spsqlCommand);
													}
													hashSet.Add(spcontentDatabase2.Name);
												}
												catch (Exception ex)
												{
													text2 = string.Format(CultureInfo.CurrentCulture, "An error occured while updating statistics in the database, {0}: {1}", new object[]
													{
														spcontentDatabase2.Name,
														ex.ToString()
													});
													ULS.SendTraceTag(22913346U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
													flag2 = false;
												}
												finally
												{
													if (flag3)
													{
														spcontentDatabase2.ReleaseUnsafeHighActivityLock("StatisticsAreOutOfDateForProjectServer", "HighActivityLock");
													}
												}
												SPDatabaseMaintenanceJobUsageProvider.LogUsage(spmonitoredScope, spcontentDatabase2.Name, text2, flag2, "StatisticsAreOutOfDateForProjectServer", server.IsSqlAzure);
												this.LogEndToDatabaseInformation(spcontentDatabase2, flag2, text2);
											}
										}
									}
								}
							}
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(22913347U, ULSCat.msoulscat_WSS_General, ex2, "An error occured while enumerating SPDatabaseServiceInstance for statistics update: ", new object[] { ex2.ToString() });
				}
			}
		}

		// Token: 0x06005553 RID: 21843 RVA: 0x00294CA0 File Offset: 0x00292EA0
		private void OrderRandomly<T>(List<T> list)
		{
			Random random = new Random();
			for (int i = 0; i < list.Count; i++)
			{
				int num = random.Next(i, list.Count);
				T t = list[num];
				list[num] = list[i];
				list[i] = list[num];
			}
		}

		// Token: 0x06005554 RID: 21844 RVA: 0x00294CF8 File Offset: 0x00292EF8
		private void LogStartToDatabaseInformation(SPDatabase database)
		{
			try
			{
				if (database is SPContentDatabase)
				{
					SPContentDatabase spcontentDatabase = database as SPContentDatabase;
					spcontentDatabase.SetDatabaseInformation("StatisticsAreOutOfDateForProjectServerStarted", DateTime.UtcNow.ToString(CultureInfo.CurrentCulture));
					spcontentDatabase.SetDatabaseInformation("StatisticsAreOutOfDateForProjectServerResult", "INVALID");
					spcontentDatabase.SetDatabaseInformation("StatisticsAreOutOfDateForProjectServerError", string.Empty);
				}
			}
			catch (Exception)
			{
				ULS.SendTraceTag(22913348U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error Logging Stats Update StartTime to DatabaseInformation Table");
			}
		}

		// Token: 0x06005555 RID: 21845 RVA: 0x00294D7C File Offset: 0x00292F7C
		private void LogEndToDatabaseInformation(SPDatabase database, bool result, string error)
		{
			try
			{
				if (database is SPContentDatabase)
				{
					SPContentDatabase spcontentDatabase = database as SPContentDatabase;
					spcontentDatabase.SetDatabaseInformation("StatisticsAreOutOfDateForProjectServerEnded", DateTime.UtcNow.ToString(CultureInfo.CurrentCulture));
					spcontentDatabase.SetDatabaseInformation("StatisticsAreOutOfDateForProjectServerResult", result.ToString(CultureInfo.CurrentCulture));
					spcontentDatabase.SetDatabaseInformation("StatisticsAreOutOfDateForProjectServerError", error);
					if (result)
					{
						spcontentDatabase.SetDatabaseInformation("StatisticsAreOutOfDateForProjectServerLastSuccess", DateTime.UtcNow.ToString(CultureInfo.CurrentCulture));
					}
				}
			}
			catch (Exception)
			{
				ULS.SendTraceTag(22913349U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error Logging Stats Update EndTime to DatabaseInformation Table");
			}
		}

		// Token: 0x0400344B RID: 13387
		internal const string DefaultName = "job-update-statistics-out-of-date-projectserver";

		// Token: 0x0400344C RID: 13388
		private const string dbInfoStartTime = "StatisticsAreOutOfDateForProjectServerStarted";

		// Token: 0x0400344D RID: 13389
		private const string dbInfoEndTime = "StatisticsAreOutOfDateForProjectServerEnded";

		// Token: 0x0400344E RID: 13390
		private const string dbInfoResult = "StatisticsAreOutOfDateForProjectServerResult";

		// Token: 0x0400344F RID: 13391
		private const string dbInfoError = "StatisticsAreOutOfDateForProjectServerError";

		// Token: 0x04003450 RID: 13392
		private const string dbInfoLastSuccessTime = "StatisticsAreOutOfDateForProjectServerLastSuccess";
	}
}
