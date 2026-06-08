using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A30 RID: 2608
	internal static class SPTimerStore
	{
		// Token: 0x06006CEB RID: 27883 RVA: 0x00330CCC File Offset: 0x0032EECC
		public static void InitializeTimer(out long cacheVersion, out object jobDefinitions, out int timerMode, out Guid serverId, out bool isServerBusy)
		{
			ULS.SendTraceTag(926246201U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "{0}", new object[] { "Entered SPTimerStore.InitializeTimer" });
			cacheVersion = (long)SPConstants.InvalidRowVersion;
			jobDefinitions = null;
			timerMode = 0;
			SPServer local = SPServer.Local;
			serverId = local.Id;
			isServerBusy = SPServerPerformanceInspector.Local.IsServerBusy();
			ULS.SendTraceTag(930493490U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "The current server busy status is {0}", new object[] { isServerBusy.ToString(CultureInfo.InvariantCulture) });
			SPFarm spfarm = null;
			SPConfigurationDatabase spconfigurationDatabase = null;
			try
			{
				spfarm = SPFarm.Local;
				spconfigurationDatabase = SPConfigurationDatabase.Local;
			}
			catch (Exception)
			{
			}
			if (spfarm == null || spconfigurationDatabase == null)
			{
				ULS.SendTraceTag(926246241U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "{0}", new object[] { "SPTimerStore.InitializeTimer: Could not get SPFarm.Local or SPConfigurationDatabase.Local" });
			}
			else
			{
				SPConfigurationDatabase.AllowDerivedCollectionCacheBuild = false;
				spconfigurationDatabase.RefreshCache();
				cacheVersion = spconfigurationDatabase.LastCacheRefresh;
				if (cacheVersion == 0L)
				{
					cacheVersion = (long)SPConstants.InvalidRowVersion;
				}
				if (cacheVersion == (long)SPConstants.InvalidRowVersion)
				{
					ULS.SendTraceTag(926246242U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "{0}", new object[] { "SPTimerStore.InitializeTimer: SPConfigurationDatabase.RefreshCache returned SPConstants.InvalidRowVersion" });
				}
				else if (!SPTimerStore.CheckEnterUpgradeMode(spfarm, ref jobDefinitions, ref timerMode))
				{
					SPTimerStore.CheckNeedProductVersionJob(spfarm, local);
					Dictionary<Guid, SPService> localProvisionedServices = SPTimerStore.GetLocalProvisionedServices(true);
					ArrayList arrayList = SPTimerStore.LoadJobDefinitions(localProvisionedServices, false);
					object[,] array;
					SPTimerStore.CopyJobDefinitionData(arrayList, out array);
					jobDefinitions = array;
					spconfigurationDatabase.RefreshCache();
					if (!isServerBusy)
					{
						SPContentDatabaseLockManager.AcquireLocks();
					}
				}
			}
			ULS.SendTraceTag(926246243U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "{0}", new object[] { "Exiting SPTimerStore.InitializeTimer" });
		}

		// Token: 0x06006CEC RID: 27884 RVA: 0x00330E84 File Offset: 0x0032F084
		internal static bool RefreshTimer(List<SPPersistedObject> newObjects, List<Guid> deletedObjects, Guid? resumeJobId, out object jobDefinitionsNew, out object objectsDeleted)
		{
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.Medium;
			if (SPKillSwitch.IsActivated(SPTimerStore.s_SPEED_ConfigDB_refreshTimerConfigCacheLoggingKillSwitch, "06/03/2016", "refreshTimerConfigCacheLogging"))
			{
				ulstraceLevel = ULSTraceLevel.Verbose;
			}
			ULS.SendTraceTag(926246244U, ULSCat.msoulscat_WSS_Timer, ulstraceLevel, "{0}", new object[] { "Entered SPTimerStore.RefreshTimer" });
			jobDefinitionsNew = null;
			objectsDeleted = null;
			SPServer local = SPServer.Local;
			SPConfigurationDatabase.AllowDerivedCollectionCacheBuild = true;
			Dictionary<Guid, SPService> dictionary = new Dictionary<Guid, SPService>();
			Dictionary<Guid, SPService> dictionary2 = new Dictionary<Guid, SPService>();
			foreach (SPPersistedObject sppersistedObject in newObjects)
			{
				SPServiceInstance spserviceInstance;
				if ((spserviceInstance = sppersistedObject as SPServiceInstance) != null && spserviceInstance.Server.Id.Equals(local.Id))
				{
					SPService service = spserviceInstance.Service;
					if (spserviceInstance.Status == SPObjectStatus.Online)
					{
						if (!SPTimerStore.s_dictServiceInstancesOnline.ContainsKey(spserviceInstance.Id))
						{
							if (!dictionary.ContainsKey(service.Id))
							{
								dictionary.Add(service.Id, service);
							}
							SPTimerStore.s_dictServiceInstancesOnline.Add(spserviceInstance.Id, service);
						}
					}
					else if (SPTimerStore.s_dictServiceInstancesOnline.ContainsKey(spserviceInstance.Id))
					{
						if (!dictionary2.ContainsKey(service.Id) && !SPTimerStore.IsServiceInstanceOnline(service))
						{
							dictionary2.Add(service.Id, service);
						}
						SPTimerStore.s_dictServiceInstancesOnline.Remove(spserviceInstance.Id);
					}
				}
			}
			ArrayList arrayList = SPTimerStore.LoadJobDefinitions(dictionary, true);
			if (resumeJobId != null)
			{
				SPJobDefinition spjobDefinition = local.Farm.GetObject(resumeJobId.Value) as SPJobDefinition;
				if (spjobDefinition != null && !deletedObjects.Contains(resumeJobId.Value))
				{
					if (!newObjects.Contains(spjobDefinition))
					{
						newObjects.Add(spjobDefinition);
					}
					spjobDefinition.RunNowTime = DateTime.UtcNow;
					ULS.SendTraceTag(3728715U, ULSCat.msoulscat_WSS_Timer, ulstraceLevel, "Resuming paused job [{0}], id [{1}]", new object[]
					{
						spjobDefinition.Name,
						spjobDefinition.Id.ToString()
					});
				}
			}
			foreach (SPPersistedObject sppersistedObject2 in newObjects)
			{
				SPJobDefinition spjobDefinition2;
				if ((spjobDefinition2 = sppersistedObject2 as SPJobDefinition) != null)
				{
					SPPausableJobDefinition sppausableJobDefinition = spjobDefinition2 as SPPausableJobDefinition;
					if (sppausableJobDefinition != null)
					{
						if (sppausableJobDefinition.IsDisabled)
						{
							SPJobStateManager.PauseJobDefinition(sppausableJobDefinition.Id);
						}
						else
						{
							SPJobStateManager.AllowResumeJobDefinition(sppausableJobDefinition.Id);
						}
					}
					object[] array;
					if (dictionary.ContainsKey(spjobDefinition2.Service.Id) || dictionary2.ContainsKey(spjobDefinition2.Service.Id))
					{
						if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Timer, ulstraceLevel))
						{
							ULS.SendTraceTag(19162263U, ULSCat.msoulscat_WSS_Timer, ulstraceLevel, "Job definition {0}, id {1} already handled as part of service {2}, id {3}, ignoring", new object[]
							{
								spjobDefinition2.GetType(),
								spjobDefinition2.Id,
								spjobDefinition2.Service,
								spjobDefinition2.Service.Id
							});
						}
					}
					else if (!SPTimerStore.IsApplicableJob(spjobDefinition2, local, true, true))
					{
						ULS.SendTraceTag(929446257U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, " Job definition {0}, id {1} not applicable, ignoring", new object[]
						{
							spjobDefinition2.GetType(),
							spjobDefinition2.Id
						});
					}
					else if (!SPTimerStore.IsServiceInstanceOnline(spjobDefinition2.Service) && !spjobDefinition2.RunOnDisabledServiceInstances)
					{
						ULS.SendTraceTag(929446258U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Job definition {0}, id {1} has no online instance for service {2}, id {3}, ignoring", new object[]
						{
							spjobDefinition2.GetType(),
							spjobDefinition2.Id,
							spjobDefinition2.Service.GetType(),
							spjobDefinition2.Service.Id
						});
					}
					else if (SPTimerStore.GetJobDefinitionData(spjobDefinition2, true, out array))
					{
						arrayList.Add(array);
						ULS.SendTraceTag(896035635U, ULSCat.msoulscat_WSS_Timer, ulstraceLevel, "Refreshed job definition {0}, id {1}, service {2}, webapp {3}", new object[]
						{
							spjobDefinition2.GetType(),
							spjobDefinition2.Id,
							spjobDefinition2.Service.Id,
							(spjobDefinition2.WebApplication == null) ? "n/a" : spjobDefinition2.WebApplication.Id.ToString()
						});
					}
				}
			}
			if (arrayList.Count > 0)
			{
				object[,] array2;
				SPTimerStore.CopyJobDefinitionData(arrayList, out array2);
				jobDefinitionsNew = array2;
			}
			foreach (Guid guid in deletedObjects)
			{
				SPService service;
				if (SPTimerStore.s_dictServiceInstancesOnline.TryGetValue(guid, out service))
				{
					if (!dictionary2.ContainsKey(guid) && !SPTimerStore.IsServiceInstanceOnline(service))
					{
						dictionary2.Add(service.Id, service);
					}
					SPTimerStore.s_dictServiceInstancesOnline.Remove(guid);
				}
			}
			Dictionary<Guid, SPJobDefinition> dictionary3 = SPTimerStore.UnloadJobDefinitions(dictionary2);
			ArrayList arrayList2 = new ArrayList();
			foreach (KeyValuePair<Guid, SPJobDefinition> keyValuePair in dictionary3)
			{
				arrayList2.Add(keyValuePair.Key);
			}
			foreach (Guid guid2 in deletedObjects)
			{
				if (!dictionary3.ContainsKey(guid2))
				{
					arrayList2.Add(guid2);
				}
			}
			if (arrayList2.Count > 0)
			{
				object[] array3 = new object[arrayList2.Count];
				int num = 0;
				foreach (object obj in arrayList2)
				{
					Guid guid3 = (Guid)obj;
					array3[num] = guid3.ToByteArray();
					num++;
					ULS.SendTraceTag(929446259U, ULSCat.msoulscat_WSS_Timer, ulstraceLevel, "Deleting object id {0}", new object[] { guid3.ToString() });
				}
				objectsDeleted = array3;
			}
			ULS.SendTraceTag(926246245U, ULSCat.msoulscat_WSS_Timer, ulstraceLevel, "{0}", new object[] { "Exiting SPTimerStore.RefreshTimer" });
			return jobDefinitionsNew != null || objectsDeleted != null;
		}

		// Token: 0x06006CED RID: 27885 RVA: 0x003315A0 File Offset: 0x0032F7A0
		internal static ArrayList LoadJobDefinitions(Dictionary<Guid, SPService> dictServices, bool isRefresh)
		{
			ArrayList arrayList = new ArrayList(16);
			SPServer local = SPServer.Local;
			foreach (KeyValuePair<Guid, SPService> keyValuePair in dictServices)
			{
				SPService value = keyValuePair.Value;
				ULS.SendTraceTag(926048615U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Processing service {0}, id {1}", new object[]
				{
					value.GetType(),
					value.Id
				});
				SPJobDefinitionCollection spjobDefinitionCollection = value.JobDefinitions;
				foreach (SPJobDefinition spjobDefinition in spjobDefinitionCollection)
				{
					object[] array;
					if (SPTimerStore.IsApplicableJob(spjobDefinition, local, isRefresh, true) && SPTimerStore.GetJobDefinitionData(spjobDefinition, true, out array))
					{
						arrayList.Add(array);
						ULS.SendTraceTag(926048616U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, " Added job definition {0}, id {1}", new object[]
						{
							spjobDefinition.GetType(),
							spjobDefinition.Id
						});
					}
					else
					{
						ULS.SendTraceTag(926048617U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, " Job definition {0}, id {1} not applicable, ignoring", new object[]
						{
							spjobDefinition.GetType(),
							spjobDefinition.Id
						});
					}
				}
				SPWebService spwebService = value as SPWebService;
				if (spwebService != null)
				{
					ULS.SendTraceTag(926048618U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Processing web service {0}, id {1}", new object[]
					{
						spwebService.GetType(),
						spwebService.Id
					});
					SPWebApplicationCollection webApplications = spwebService.WebApplications;
					foreach (SPWebApplication spwebApplication in webApplications)
					{
						ULS.SendTraceTag(926048619U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, " Processing web application id {0}", new object[] { spwebApplication.Id });
						spjobDefinitionCollection = spwebApplication.JobDefinitions;
						foreach (SPJobDefinition spjobDefinition2 in spjobDefinitionCollection)
						{
							object[] array;
							if (SPTimerStore.IsApplicableJob(spjobDefinition2, local, isRefresh, true) && SPTimerStore.GetJobDefinitionData(spjobDefinition2, true, out array))
							{
								arrayList.Add(array);
								ULS.SendTraceTag(926048620U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "  Added job definition {0}, id {1}", new object[]
								{
									spjobDefinition2.GetType(),
									spjobDefinition2.Id
								});
							}
							else
							{
								ULS.SendTraceTag(926048621U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "  Job definition {0}, id {1} not applicable, ignoring", new object[]
								{
									spjobDefinition2.GetType(),
									spjobDefinition2.Id
								});
							}
						}
					}
				}
			}
			return arrayList;
		}

		// Token: 0x06006CEE RID: 27886 RVA: 0x003318F4 File Offset: 0x0032FAF4
		internal static Dictionary<Guid, SPJobDefinition> UnloadJobDefinitions(Dictionary<Guid, SPService> dictServices)
		{
			Dictionary<Guid, SPJobDefinition> dictionary = new Dictionary<Guid, SPJobDefinition>(16);
			foreach (KeyValuePair<Guid, SPService> keyValuePair in dictServices)
			{
				SPService value = keyValuePair.Value;
				ULS.SendTraceTag(929446260U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Processing offline service {0}, id {1}", new object[]
				{
					value.GetType(),
					value.Id
				});
				SPJobDefinitionCollection spjobDefinitionCollection = value.JobDefinitions;
				foreach (SPJobDefinition spjobDefinition in spjobDefinitionCollection)
				{
					dictionary.Add(spjobDefinition.Id, spjobDefinition);
					ULS.SendTraceTag(929446261U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, " Unloading job definition {0}, id {1}", new object[]
					{
						spjobDefinition.GetType(),
						spjobDefinition.Id
					});
				}
				SPWebService spwebService = value as SPWebService;
				if (spwebService != null)
				{
					ULS.SendTraceTag(929446262U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Processing offline web service {0}, id {1}", new object[]
					{
						spwebService.GetType(),
						spwebService.Id
					});
					SPWebApplicationCollection webApplications = spwebService.WebApplications;
					foreach (SPWebApplication spwebApplication in webApplications)
					{
						ULS.SendTraceTag(929446263U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, " Processing offline web application id {0}", new object[] { spwebApplication.Id });
						spjobDefinitionCollection = spwebApplication.JobDefinitions;
						foreach (SPJobDefinition spjobDefinition2 in spjobDefinitionCollection)
						{
							dictionary.Add(spjobDefinition2.Id, spjobDefinition2);
							ULS.SendTraceTag(929446264U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "  Unloading job definition {0}, id {1}", new object[]
							{
								spjobDefinition2.GetType(),
								spjobDefinition2.Id
							});
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06006CEF RID: 27887 RVA: 0x00331B94 File Offset: 0x0032FD94
		internal static bool CheckEnterUpgradeMode(SPFarm farm, ref object jobDefinitions, ref int timerMode)
		{
			bool flag = false;
			try
			{
				flag = SPManager.GetUpgradeTimerJobMode() != Mode.None;
			}
			catch (Exception ex)
			{
				ULSEvent.eventULS6463.Send(SPResource.GetString("TimerUpgradeRegKeyException", new object[0]), ex.Message);
			}
			if (!flag)
			{
				return false;
			}
			ULS.SendTraceTag(930165871U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Detected upgrade mode regkey");
			SPUpgradeJobDefinition spupgradeJobDefinition = null;
			try
			{
				spupgradeJobDefinition = SPManager.ReadUpgradeTimerJobRegKey(farm);
				spupgradeJobDefinition.Update();
				timerMode = 1;
				ULS.SendTraceTag(930165872U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Created upgrade job definition id {0}, mode {1}, entering timer upgrade mode", new object[] { spupgradeJobDefinition.Id, spupgradeJobDefinition.Mode });
			}
			catch (SPDuplicateObjectException)
			{
				timerMode = 2;
				ULS.SendTraceTag(930165873U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Upgrade job definition already exists, waiting for the existing upgrade to complete");
				return true;
			}
			catch (Exception ex2)
			{
				timerMode = 3;
				ULS.SendTraceTag(930165874U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error entering upgrade mode (will retry later). {0}", new object[] { ex2.Message });
				return true;
			}
			object[] array;
			if (!SPTimerStore.GetJobDefinitionData(spupgradeJobDefinition, false, out array))
			{
				timerMode = 3;
				ULS.SendTraceTag(930165876U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error loading the upgrade job definition (will retry later)");
				return true;
			}
			object[,] array2 = new object[10, 1];
			for (int i = 0; i < 10; i++)
			{
				array2[i, 0] = array[i];
			}
			jobDefinitions = array2;
			return true;
		}

		// Token: 0x06006CF0 RID: 27888 RVA: 0x00331D1C File Offset: 0x0032FF1C
		internal static void CheckNeedProductVersionJob(SPFarm farm, SPServer server)
		{
			if (!SPProductVersionJobDefinition.NeedToCreateJob)
			{
				ULS.SendTraceTag(960051578U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Don't need to create product version job.");
				return;
			}
			SPProductVersionJobDefinition spproductVersionJobDefinition = new SPProductVersionJobDefinition(farm, server);
			try
			{
				spproductVersionJobDefinition.Update();
				ULS.SendTraceTag(960061744U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Created product version job for " + server.Address);
			}
			catch (SPDuplicateObjectException ex)
			{
				ULS.SendTraceTag(960061745U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Product version job already exists for " + server.Address + ". " + ex.Message);
			}
		}

		// Token: 0x06006CF1 RID: 27889 RVA: 0x00331DB8 File Offset: 0x0032FFB8
		internal static void CheckUpgradeMode(out bool isUpgradeMode)
		{
			isUpgradeMode = true;
			if (SPManager.GetUpgradeTimerJobMode() != Mode.None)
			{
				return;
			}
			SPUpgradeJobDefinition upgradeTimerJob = SPManager.GetUpgradeTimerJob(SPFarm.Local);
			if (upgradeTimerJob == null || (upgradeTimerJob.Server != null && upgradeTimerJob.Server != SPServer.Local))
			{
				isUpgradeMode = false;
			}
		}

		// Token: 0x06006CF2 RID: 27890 RVA: 0x00331E0C File Offset: 0x0033000C
		internal static void CleanupNonRecurringJob(Guid jobDefinitionId)
		{
			SPPersistedObject @object = SPConfigurationDatabase.Local.GetObject(jobDefinitionId);
			if (@object == null)
			{
				return;
			}
			SPJobDefinition spjobDefinition = @object as SPJobDefinition;
			if (spjobDefinition == null)
			{
				ULSEvent.eventULS3863.Send(SPResource.GetString("JobExecuteInternalError", new object[] { @object.Id.ToString() }));
				return;
			}
			try
			{
				spjobDefinition.Delete();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1667314286U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "An error occurred while trying to delete the timer job {0}. This may happen if the job was deleted while running. Error: {1}", new object[] { spjobDefinition.Name, ex.Message });
			}
		}

		// Token: 0x06006CF3 RID: 27891 RVA: 0x00331EC4 File Offset: 0x003300C4
		internal static void CompleteRunningJob(Guid serviceId, Guid webApplicationId, Guid jobDefinitionId, int jobResult)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_CompleteTimerRunningJob(new Guid?(serviceId), (webApplicationId != Guid.Empty) ? new Guid?(webApplicationId) : null, new Guid?(jobDefinitionId), new Guid?(SPServer.Local.Id), new int?(jobResult)))
			{
				SPConfigurationDatabase.Local.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x06006CF4 RID: 27892 RVA: 0x00331F5C File Offset: 0x0033015C
		internal static void AddJobHistory(SPJobDefinition jobDefinition, Guid targetInstanceId, DateTime startTime, DateTime endTime, int jobResult, string errorMessage)
		{
			string text = string.Empty;
			SPWebApplication webApplication = jobDefinition.WebApplication;
			if (webApplication != null)
			{
				text = webApplication.DisplayName;
			}
			SPContentDatabase spcontentDatabase = null;
			if (webApplication != null)
			{
				spcontentDatabase = webApplication.ContentDatabases[targetInstanceId];
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_AddTimerJobHistory(new Guid?(jobDefinition.Service.Id), (webApplication == null) ? null : new Guid?(webApplication.Id), text, new Guid?(jobDefinition.Id), jobDefinition.DisplayName, new Guid?(SPServer.Local.Id), SPServer.Local.DisplayName, new int?(jobResult), new DateTime?(startTime), new DateTime?(endTime), (spcontentDatabase != null) ? spcontentDatabase.Name : string.Empty, (errorMessage != null) ? errorMessage : string.Empty))
			{
				SPTimerJobUsageMonitoredScope sptimerJobUsageMonitoredScope = SPThreadContext.GetWithoutCreating<SPMonitoredScope>() as SPTimerJobUsageMonitoredScope;
				if (sptimerJobUsageMonitoredScope != null)
				{
					sptimerJobUsageMonitoredScope.CollectUsageData(jobDefinition.Service.Id, (webApplication != null) ? webApplication.Id : Guid.Empty, jobDefinition.Id, SPServer.Local.Id, jobResult, text, jobDefinition.DisplayName, SPServer.Local.DisplayName);
				}
				jobDefinition.ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					ULS.SendTraceTag(3539524U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error : unable to add job history for job {0}", new object[] { jobDefinition.Name });
				}
			}
		}

		// Token: 0x06006CF5 RID: 27893 RVA: 0x003320FC File Offset: 0x003302FC
		internal static void DeleteOldJobHistoryByRows(long targetRowCount)
		{
			if (SPConfigurationDatabase.Local.SupportsDeleteJobHistoryByRows)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_DeleteOldTimerJobHistoryByRows(new long?(targetRowCount)))
				{
					SPConfigurationDatabase.Local.SqlSession.ExecuteNonQuery(spsqlCommand);
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						ULS.SendTraceTag(17044229U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error : unable to delete old job history entries by rows");
					}
				}
			}
		}

		// Token: 0x06006CF6 RID: 27894 RVA: 0x00332174 File Offset: 0x00330374
		internal static void DeleteOldJobHistory(DateTime deleteBeforeDate)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_DeleteOldTimerJobHistory(new DateTime?(deleteBeforeDate)))
			{
				SPConfigurationDatabase.Local.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					ULS.SendTraceTag(1953194344U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error : unable to delete old job history entries older than {0}", new object[] { deleteBeforeDate.ToString() });
				}
			}
		}

		// Token: 0x06006CF7 RID: 27895 RVA: 0x003321F8 File Offset: 0x003303F8
		internal static void AddTargetInstance(SPJobDefinition jd, Guid targetInstanceId)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_AddTimerTargetInstance(new Guid?(jd.Id), new Guid?(targetInstanceId)))
			{
				jd.ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue != 0)
				{
					throw new SPDeletedConcurrencyException(jd);
				}
			}
		}

		// Token: 0x06006CF8 RID: 27896 RVA: 0x00332260 File Offset: 0x00330460
		internal static void AddTargetInstances(SPJobDefinition jd)
		{
			if (jd.LockType == SPJobLockType.None)
			{
				if (jd.Server != null)
				{
					SPTimerStore.AddTargetInstance(jd, jd.Server.Id);
					return;
				}
				Dictionary<Guid, SPServer> provisionedServers = SPTimerStore.GetProvisionedServers(jd.Service, jd.RunOnDisabledServiceInstances);
				using (Dictionary<Guid, SPServer>.Enumerator enumerator = provisionedServers.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<Guid, SPServer> keyValuePair = enumerator.Current;
						SPServer value = keyValuePair.Value;
						if (value != null && value.ServiceInstances.GetValue<SPTimerServiceInstance>() != null)
						{
							SPTimerStore.AddTargetInstance(jd, keyValuePair.Key);
						}
					}
					return;
				}
			}
			if (jd.LockType == SPJobLockType.ContentDatabase)
			{
				SPContentDatabaseCollection contentDatabases = jd.WebApplication.ContentDatabases;
				using (IEnumerator<SPContentDatabase> enumerator2 = contentDatabases.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						SPContentDatabase spcontentDatabase = enumerator2.Current;
						SPTimerStore.AddTargetInstance(jd, spcontentDatabase.Id);
					}
					return;
				}
			}
			if (jd.LockType == SPJobLockType.Job)
			{
				SPTimerStore.AddTargetInstance(jd, jd.Id);
			}
		}

		// Token: 0x06006CF9 RID: 27897 RVA: 0x00332384 File Offset: 0x00330584
		internal static void DeleteTargetInstances(SPJobDefinition jd)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_DeleteTimerTargetInstances(new Guid?(jd.Id)))
			{
				jd.ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06006CFA RID: 27898 RVA: 0x003323D8 File Offset: 0x003305D8
		internal static void DeleteTargetInstance(Guid targetInstanceId)
		{
			bool flag;
			SPTimerStore.DeleteTargetInstance(null, targetInstanceId, out flag);
		}

		// Token: 0x06006CFB RID: 27899 RVA: 0x003323F8 File Offset: 0x003305F8
		internal static void DeleteTargetInstance(Guid? jobDefinitionId, Guid targetInstanceId, out bool bDeleteJob)
		{
			bDeleteJob = false;
			SqlParameter sqlParameter;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_DeleteTimerTargetInstance(jobDefinitionId, new Guid?(targetInstanceId), out sqlParameter))
			{
				SPConfigurationDatabase.Local.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue == 0 && !(bool)sqlParameter.Value)
				{
					bDeleteJob = true;
				}
			}
		}

		// Token: 0x06006CFC RID: 27900 RVA: 0x00332464 File Offset: 0x00330664
		internal static bool GetTargetInstance(SPJobDefinition jd, Guid targetInstanceId)
		{
			SqlParameter sqlParameter;
			bool flag;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_GetTimerTargetInstance(new Guid?(jd.Id), new Guid?(targetInstanceId), out sqlParameter))
			{
				jd.ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue != 0)
				{
					flag = false;
				}
				else
				{
					flag = (bool)sqlParameter.Value;
				}
			}
			return flag;
		}

		// Token: 0x06006CFD RID: 27901 RVA: 0x003324D8 File Offset: 0x003306D8
		internal static byte[] GetTargetInstanceState(Guid jobDefinitionId, Guid targetInstanceId)
		{
			byte[] array;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_GetTimerTargetInstanceState(new Guid?(jobDefinitionId), new Guid?(targetInstanceId)))
			{
				using (SqlDataReader sqlDataReader = SPConfigurationDatabase.Local.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					if (sqlDataReader.Read() && !sqlDataReader.IsDBNull(0))
					{
						return (byte[])sqlDataReader.GetValue(0);
					}
				}
				array = null;
			}
			return array;
		}

		// Token: 0x06006CFE RID: 27902 RVA: 0x00332568 File Offset: 0x00330768
		internal static void UpdateTargetInstanceState(Guid jobDefinitionId, Guid targetInstanceId, byte[] state)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_UpdateTimerTargetInstanceState(new Guid?(jobDefinitionId), new Guid?(targetInstanceId), state))
			{
				SPConfigurationDatabase.Local.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue != 0)
				{
					ULS.SendTraceTag(842032230U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Unable to save target instance state. JobId: {0}, TargetInstanceId {1}", new object[] { jobDefinitionId, targetInstanceId });
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x06006CFF RID: 27903 RVA: 0x003325F8 File Offset: 0x003307F8
		internal static void DeleteTimerLock(SPJobDefinition jd)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_DeleteTimerLockForJob(new Guid?(jd.Id), null, null))
			{
				jd.ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06006D00 RID: 27904 RVA: 0x0033265C File Offset: 0x0033085C
		internal static void GetLastRunTime(SPJobDefinition jd, out DateTime dtLastRun)
		{
			SqlParameter sqlParameter;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_GetTimerJobLastRunTime(new Guid?(jd.Id), out sqlParameter))
			{
				jd.ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (sqlParameter.Value == DBNull.Value)
				{
					dtLastRun = DateTime.MinValue;
				}
				else
				{
					dtLastRun = (DateTime)sqlParameter.Value;
				}
			}
		}

		// Token: 0x06006D01 RID: 27905 RVA: 0x003326DC File Offset: 0x003308DC
		internal static void DeleteScheduledJobs(SPJobDefinition jd)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_DeleteScheduledJob(null, new Guid?(jd.Id)))
			{
				jd.ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06006D02 RID: 27906 RVA: 0x00332738 File Offset: 0x00330938
		internal static void DeleteRunningJobs(SPJobDefinition jd)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_DeleteTimerRunningJobs(new Guid?(jd.Service.Id), (jd.WebApplication != null) ? new Guid?(jd.WebApplication.Id) : null, new Guid?(jd.Id), null))
			{
				jd.ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06006D03 RID: 27907 RVA: 0x003327CC File Offset: 0x003309CC
		internal static void UpdateRunningJobStatus(Guid jobDefinitionId, int newJobStatus, int oldJobStatus)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_UpdateTimerRunningJobStatus(new Guid?(jobDefinitionId), new Guid?(SPServer.Local.Id), new int?(newJobStatus), new int?(oldJobStatus)))
			{
				SPConfigurationDatabase.Local.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06006D04 RID: 27908 RVA: 0x00332834 File Offset: 0x00330A34
		internal static void ClearTimerStoreServer(SPServer server)
		{
			try
			{
				SPSolutionDeploymentJobDefinition.ReleaseDeploymentJobLock(server);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946758453U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error : deleting Solution deployment job lock. Exception info : {0}", new object[] { ex.Message });
			}
			SPTimerStore.DeleteTimerLocksAndRunningJobs(server.Id, false);
		}

		// Token: 0x06006D05 RID: 27909 RVA: 0x00332890 File Offset: 0x00330A90
		internal static Dictionary<Guid, SPService> GetLocalProvisionedServices(bool cacheOnlineInstances)
		{
			Dictionary<Guid, SPService> dictionary = new Dictionary<Guid, SPService>(8);
			if (cacheOnlineInstances)
			{
				SPTimerStore.s_dictServiceInstancesOnline = new Dictionary<Guid, SPService>(8);
			}
			SPServer local = SPServer.Local;
			SPServiceInstanceCollection serviceInstances = local.ServiceInstances;
			foreach (SPServiceInstance spserviceInstance in serviceInstances)
			{
				SPService service = spserviceInstance.Service;
				if (spserviceInstance.Status != SPObjectStatus.Online)
				{
					ULS.SendTraceTag(926048629U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Service {0}, id {1} not online, ignoring", new object[]
					{
						service.GetType(),
						service.Id
					});
				}
				else
				{
					if (cacheOnlineInstances)
					{
						SPTimerStore.s_dictServiceInstancesOnline.Add(spserviceInstance.Id, service);
					}
					if (!dictionary.ContainsKey(service.Id))
					{
						dictionary.Add(service.Id, service);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06006D06 RID: 27910 RVA: 0x00332980 File Offset: 0x00330B80
		internal static bool IsApplicableJob(SPJobDefinition jd, SPServer server, bool isRefresh, bool logSpadminDisabledEvent)
		{
			if (jd is SPAdministrationServiceJobDefinition && logSpadminDisabledEvent && !SPAdvApi32.IsServiceRunning(SPConstants.AdminServiceName))
			{
				ULSEvent.eventULS7399.Send(SPResource.GetString("JobRequiresSpadminWarning", new object[]
				{
					jd.GetType().FullName,
					jd.Id.ToString()
				}));
			}
			if (jd.Server != null && !jd.Server.Id.Equals(server.Id))
			{
				return false;
			}
			if ((jd.LockType == SPJobLockType.ContentDatabase || (jd is SPWorkItemJobDefinition && (!(jd is SPMigrationJobDefinition) || !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPMigrationJobRunOnUSR)))) && !SPContentDatabaseLockManager.SupportsContentDatabaseJobs(server))
			{
				return false;
			}
			if (jd.IsServiceJob)
			{
				SPTimerServiceInstance value = server.ServiceInstances.GetValue<SPTimerServiceInstance>();
				if (value == null || !value.AllowServiceJobs)
				{
					return false;
				}
			}
			return isRefresh || (jd.Flags & 1) == 0;
		}

		// Token: 0x06006D07 RID: 27911 RVA: 0x00332A78 File Offset: 0x00330C78
		internal static List<SPJobDefinition> GetAdminCmdLineJobs()
		{
			List<SPJobDefinition> list = new List<SPJobDefinition>();
			SPFarm local = SPFarm.Local;
			local.ConfigurationDatabase.RefreshCache();
			Dictionary<Guid, SPService> localProvisionedServices = SPTimerStore.GetLocalProvisionedServices(false);
			foreach (KeyValuePair<Guid, SPService> keyValuePair in localProvisionedServices)
			{
				SPService value = keyValuePair.Value;
				foreach (SPJobDefinition spjobDefinition in value.JobDefinitions)
				{
					if (SPTimerStore.ShouldRunAdminCmdLineJob(spjobDefinition))
					{
						list.Add(spjobDefinition);
					}
				}
				SPWebService spwebService = value as SPWebService;
				if (spwebService != null)
				{
					SPWebApplicationCollection webApplications = spwebService.WebApplications;
					foreach (SPWebApplication spwebApplication in webApplications)
					{
						foreach (SPJobDefinition spjobDefinition2 in spwebApplication.JobDefinitions)
						{
							if (SPTimerStore.ShouldRunAdminCmdLineJob(spjobDefinition2))
							{
								list.Add(spjobDefinition2);
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06006D08 RID: 27912 RVA: 0x00332BDC File Offset: 0x00330DDC
		private static bool ShouldRunAdminCmdLineJob(SPJobDefinition jd)
		{
			return !(jd as SPAdministrationServiceJobDefinition == null) && !(jd is SPTimerRecycleJobDefinition) && SPTimerStore.IsApplicableJob(jd, SPServer.Local, false, false) && jd.LockType != SPJobLockType.ContentDatabase;
		}

		// Token: 0x06006D09 RID: 27913 RVA: 0x00332C18 File Offset: 0x00330E18
		internal static void GetContentDatabaseLock(SPContentDatabase contentDatabase, int lockTimeout, out SPTimerStore.LockStatus lockStatus, out Guid overrideServerId)
		{
			lockStatus = SPTimerStore.LockStatus.Unknown;
			overrideServerId = Guid.Empty;
			try
			{
				SqlParameter sqlParameter;
				SqlParameter sqlParameter2;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetTimerLock(new Guid?(SPServer.Local.Id), new int?(lockTimeout), out sqlParameter, out sqlParameter2))
				{
					contentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue != 0)
					{
						lockStatus = SPTimerStore.LockStatus.Error;
					}
					if (sqlParameter.Value != DBNull.Value)
					{
						lockStatus = (SPTimerStore.LockStatus)sqlParameter.Value;
					}
					if (sqlParameter2.Value != DBNull.Value)
					{
						overrideServerId = (Guid)sqlParameter2.Value;
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(963469685U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "An exception occured while trying to acquire a lock for a content database ({0}): {1}", new object[] { contentDatabase.DisplayName, ex.Message });
			}
		}

		// Token: 0x06006D0A RID: 27914 RVA: 0x00332D08 File Offset: 0x00330F08
		internal static bool GetLockInformation(SPContentDatabase contentDatabase, out Guid lockOwnerId, out DateTime lockedTime)
		{
			lockOwnerId = Guid.Empty;
			lockedTime = DateTime.MinValue;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand("SELECT LockedBy, LockedTime FROM TimerLock"))
				{
					using (SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(sqlCommand))
					{
						if (sqlDataReader.Read())
						{
							lockOwnerId = sqlDataReader.GetGuid(0);
							lockedTime = sqlDataReader.GetDateTime(1);
						}
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(963469686U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "An exception occured while retrieving the lock information for content database ({0}): {1}", new object[] { contentDatabase.DisplayName, ex.Message });
				return false;
			}
			return true;
		}

		// Token: 0x06006D0B RID: 27915 RVA: 0x00332DE4 File Offset: 0x00330FE4
		internal static void OnShutdown()
		{
			try
			{
				SPJobStateManager.PauseAllJobs();
				SPJobStateManager.SaveState();
				try
				{
					foreach (object obj in new SPRunningJobCollection(SPServer.Local))
					{
						SPRunningJob sprunningJob = (SPRunningJob)obj;
						SPJobDefinition jobDefinition = sprunningJob.JobDefinition;
						if (!(jobDefinition == null))
						{
							SPRunningJobStatus sprunningJobStatus;
							if (sprunningJob.Status == SPRunningJobStatus.Initialized)
							{
								sprunningJobStatus = SPRunningJobStatus.Aborted;
							}
							else
							{
								if (sprunningJob.Status != SPRunningJobStatus.Pausing)
								{
									continue;
								}
								sprunningJobStatus = SPRunningJobStatus.Paused;
							}
							if ((jobDefinition.Flags & 8) == 0)
							{
								if (!SPKillSwitch.IsActivated(SPTimerStore.s_AddingTimerJobHistoryOnShutDownLoggingKillSwitch, "04/19/2017", "AddingTimerJobHistoryOnShutDownLogging"))
								{
									ULS.SendTraceTag(22616143U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "SPJobState:OnShutDown - Adding Job History for Timer Job [{0}] JobId: [{1}] during timer service shutdown.", new object[]
									{
										string.IsNullOrEmpty(jobDefinition.DisplayName) ? jobDefinition.Name : jobDefinition.DisplayName,
										jobDefinition.Id.ToString()
									});
								}
								SPTimerStore.AddJobHistory(jobDefinition, Guid.Empty, sprunningJob.StartTime, DateTime.UtcNow, (int)sprunningJobStatus, null);
							}
							try
							{
								ULS.SendTraceTag(3728716U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Found running timer job [{0}] [{1}] during timer service shutdown with status [{2}].", new object[] { sprunningJob.JobDefinitionTitle, sprunningJob.JobDefinitionId, sprunningJob.Status });
							}
							catch
							{
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(3539525U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "An exception occured attempting to log job history for running jobs during timer shutdown: {0}", new object[] { ex.Message });
				}
				SPTimerStore.DeleteTimerLocksAndRunningJobs(SPServer.Local.Id, true);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(3539526U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "An exception occured during timer shutdown: {0}", new object[] { ex2.Message });
			}
		}

		// Token: 0x06006D0C RID: 27916 RVA: 0x00333024 File Offset: 0x00331224
		private static bool GetJobDefinitionData(SPJobDefinition jd, bool logException, out object[] jdData)
		{
			jdData = new object[10];
			try
			{
				jdData[0] = jd.Service.Id.ToByteArray();
				if (jd.WebApplication != null)
				{
					jdData[1] = jd.WebApplication.Id.ToByteArray();
				}
				jdData[2] = jd.Id.ToByteArray();
				jdData[3] = (string.IsNullOrEmpty(jd.DisplayName) ? jd.Name : jd.DisplayName);
				if (jd.Server != null)
				{
					jdData[4] = jd.Server.Id.ToByteArray();
				}
				jdData[5] = jd.LockType;
				if (jd.Recurrence == null)
				{
					jdData[7] = (jd.Schedule as SPOneTimeSchedule).Time.Ticks;
				}
				else
				{
					jdData[6] = jd.Recurrence;
				}
				jdData[8] = jd.Flags;
				if (jd.RunNowTime.Ticks < 599581440000000000L)
				{
					jdData[9] = 599581440000000000L;
				}
				else
				{
					jdData[9] = jd.RunNowTime.Ticks;
				}
			}
			catch (Exception ex)
			{
				if (logException)
				{
					ULSEvent.eventULS6464.Send(SPResource.GetString("JobLoadException", new object[]
					{
						jd.GetType().FullName,
						jd.Id.ToString()
					}), ex.Message);
				}
				return false;
			}
			return true;
		}

		// Token: 0x06006D0D RID: 27917 RVA: 0x003331E0 File Offset: 0x003313E0
		private static void CopyJobDefinitionData(ArrayList alJobdefs, out object[,] jobDefinitionsData)
		{
			jobDefinitionsData = new object[10, alJobdefs.Count];
			int num = 0;
			foreach (object obj in alJobdefs)
			{
				object[] array = (object[])obj;
				for (int i = 0; i < 10; i++)
				{
					jobDefinitionsData[i, num] = array[i];
				}
				num++;
			}
		}

		// Token: 0x06006D0E RID: 27918 RVA: 0x00333260 File Offset: 0x00331460
		private static bool IsServiceInstanceOnline(SPService service)
		{
			SPServer local = SPServer.Local;
			SPServiceInstanceDependencyCollection instances = service.Instances;
			foreach (SPServiceInstance spserviceInstance in instances)
			{
				if (spserviceInstance.Status == SPObjectStatus.Online && spserviceInstance.Server.Id.Equals(local.Id))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06006D0F RID: 27919 RVA: 0x003332E0 File Offset: 0x003314E0
		private static Dictionary<Guid, SPServer> GetProvisionedServers(SPService service, bool runOnDisabledInstances)
		{
			Dictionary<Guid, SPServer> dictionary = new Dictionary<Guid, SPServer>(8);
			SPServiceInstanceDependencyCollection instances = service.Instances;
			foreach (SPServiceInstance spserviceInstance in instances)
			{
				if ((spserviceInstance.Status == SPObjectStatus.Online || runOnDisabledInstances) && !dictionary.ContainsKey(spserviceInstance.Server.Id))
				{
					dictionary.Add(spserviceInstance.Server.Id, spserviceInstance.Server);
				}
			}
			return dictionary;
		}

		// Token: 0x06006D10 RID: 27920 RVA: 0x00333368 File Offset: 0x00331568
		private static void DeleteTimerLocksAndRunningJobs(Guid serverId, bool keepPausedJobs)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_DeleteAllTimerLocksAndRunningJobs(new Guid?(serverId), new bool?(keepPausedJobs)))
			{
				SPConfigurationDatabase.Local.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x04003FEC RID: 16364
		private const int c_InitialJobsCapacity = 16;

		// Token: 0x04003FED RID: 16365
		private const int c_InitialServersCapacity = 8;

		// Token: 0x04003FEE RID: 16366
		private const int c_InitialServicesCapacity = 8;

		// Token: 0x04003FEF RID: 16367
		private const int c_InitialServiceInstancesCapacity = 8;

		// Token: 0x04003FF0 RID: 16368
		private const long MinVtimeTicks = 599581440000000000L;

		// Token: 0x04003FF1 RID: 16369
		private static Dictionary<Guid, SPService> s_dictServiceInstancesOnline;

		// Token: 0x04003FF2 RID: 16370
		private static readonly Guid s_AddingTimerJobHistoryOnShutDownLoggingKillSwitch = new Guid("70ddc8ef-8961-4c48-9705-0e155f393542");

		// Token: 0x04003FF3 RID: 16371
		private static readonly Guid s_SPEED_ConfigDB_refreshTimerConfigCacheLoggingKillSwitch = new Guid("477b1c44-9909-41f2-99eb-32c8fa30533f");

		// Token: 0x02000A31 RID: 2609
		internal enum JobFields
		{
			// Token: 0x04003FF5 RID: 16373
			Min,
			// Token: 0x04003FF6 RID: 16374
			ServiceId = 0,
			// Token: 0x04003FF7 RID: 16375
			WebApplicationId,
			// Token: 0x04003FF8 RID: 16376
			Id,
			// Token: 0x04003FF9 RID: 16377
			Title,
			// Token: 0x04003FFA RID: 16378
			ServerId,
			// Token: 0x04003FFB RID: 16379
			LockType,
			// Token: 0x04003FFC RID: 16380
			Recurrence,
			// Token: 0x04003FFD RID: 16381
			OneTimeOccurrence,
			// Token: 0x04003FFE RID: 16382
			Flags,
			// Token: 0x04003FFF RID: 16383
			RunNowTime,
			// Token: 0x04004000 RID: 16384
			Max
		}

		// Token: 0x02000A32 RID: 2610
		internal enum JobResult
		{
			// Token: 0x04004002 RID: 16386
			Scheduled,
			// Token: 0x04004003 RID: 16387
			Initialized,
			// Token: 0x04004004 RID: 16388
			Succeeded,
			// Token: 0x04004005 RID: 16389
			Failed,
			// Token: 0x04004006 RID: 16390
			Retry,
			// Token: 0x04004007 RID: 16391
			Aborted,
			// Token: 0x04004008 RID: 16392
			Pausing,
			// Token: 0x04004009 RID: 16393
			Paused,
			// Token: 0x0400400A RID: 16394
			StatusMask = 255,
			// Token: 0x0400400B RID: 16395
			Delete
		}

		// Token: 0x02000A33 RID: 2611
		internal enum TimerMode
		{
			// Token: 0x0400400D RID: 16397
			Normal,
			// Token: 0x0400400E RID: 16398
			Upgrade,
			// Token: 0x0400400F RID: 16399
			UpgradeWait,
			// Token: 0x04004010 RID: 16400
			UpgradeError
		}

		// Token: 0x02000A34 RID: 2612
		internal enum LockStatus
		{
			// Token: 0x04004012 RID: 16402
			Unknown,
			// Token: 0x04004013 RID: 16403
			LockedByOther,
			// Token: 0x04004014 RID: 16404
			LockedByMe,
			// Token: 0x04004015 RID: 16405
			LockOverriden,
			// Token: 0x04004016 RID: 16406
			Error
		}
	}
}
