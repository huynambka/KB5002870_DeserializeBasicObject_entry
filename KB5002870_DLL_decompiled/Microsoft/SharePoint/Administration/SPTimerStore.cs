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

namespace Microsoft.SharePoint.Administration;

internal static class SPTimerStore
{
	internal enum JobFields
	{
		Min = 0,
		ServiceId = 0,
		WebApplicationId = 1,
		Id = 2,
		Title = 3,
		ServerId = 4,
		LockType = 5,
		Recurrence = 6,
		OneTimeOccurrence = 7,
		Flags = 8,
		RunNowTime = 9,
		Max = 10
	}

	internal enum JobResult
	{
		Scheduled = 0,
		Initialized = 1,
		Succeeded = 2,
		Failed = 3,
		Retry = 4,
		Aborted = 5,
		Pausing = 6,
		Paused = 7,
		StatusMask = 255,
		Delete = 256
	}

	internal enum TimerMode
	{
		Normal,
		Upgrade,
		UpgradeWait,
		UpgradeError
	}

	internal enum LockStatus
	{
		Unknown,
		LockedByOther,
		LockedByMe,
		LockOverriden,
		Error
	}

	private const int c_InitialJobsCapacity = 16;

	private const int c_InitialServersCapacity = 8;

	private const int c_InitialServicesCapacity = 8;

	private const int c_InitialServiceInstancesCapacity = 8;

	private const long MinVtimeTicks = 599581440000000000L;

	private static Dictionary<Guid, SPService> s_dictServiceInstancesOnline;

	private static readonly Guid s_AddingTimerJobHistoryOnShutDownLoggingKillSwitch = new Guid("70ddc8ef-8961-4c48-9705-0e155f393542");

	private static readonly Guid s_SPEED_ConfigDB_refreshTimerConfigCacheLoggingKillSwitch = new Guid("477b1c44-9909-41f2-99eb-32c8fa30533f");

	public static void InitializeTimer(out long cacheVersion, out object jobDefinitions, out int timerMode, out Guid serverId, out bool isServerBusy)
	{
		ULS.SendTraceTag(926246201u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "{0}", "Entered SPTimerStore.InitializeTimer");
		cacheVersion = SPConstants.InvalidRowVersion;
		jobDefinitions = null;
		timerMode = 0;
		SPServer local = SPServer.Local;
		serverId = local.Id;
		isServerBusy = SPServerPerformanceInspector.Local.IsServerBusy();
		ULS.SendTraceTag(930493490u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "The current server busy status is {0}", isServerBusy.ToString(CultureInfo.InvariantCulture));
		SPFarm sPFarm = null;
		SPConfigurationDatabase sPConfigurationDatabase = null;
		try
		{
			sPFarm = SPFarm.Local;
			sPConfigurationDatabase = SPConfigurationDatabase.Local;
		}
		catch (Exception)
		{
		}
		if (sPFarm == null || sPConfigurationDatabase == null)
		{
			ULS.SendTraceTag(926246241u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "{0}", "SPTimerStore.InitializeTimer: Could not get SPFarm.Local or SPConfigurationDatabase.Local");
		}
		else
		{
			SPConfigurationDatabase.AllowDerivedCollectionCacheBuild = false;
			sPConfigurationDatabase.RefreshCache();
			cacheVersion = sPConfigurationDatabase.LastCacheRefresh;
			if (cacheVersion == 0)
			{
				cacheVersion = SPConstants.InvalidRowVersion;
			}
			if (cacheVersion == SPConstants.InvalidRowVersion)
			{
				ULS.SendTraceTag(926246242u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "{0}", "SPTimerStore.InitializeTimer: SPConfigurationDatabase.RefreshCache returned SPConstants.InvalidRowVersion");
			}
			else if (!CheckEnterUpgradeMode(sPFarm, ref jobDefinitions, ref timerMode))
			{
				CheckNeedProductVersionJob(sPFarm, local);
				Dictionary<Guid, SPService> localProvisionedServices = GetLocalProvisionedServices(cacheOnlineInstances: true);
				ArrayList alJobdefs = LoadJobDefinitions(localProvisionedServices, isRefresh: false);
				CopyJobDefinitionData(alJobdefs, out var jobDefinitionsData);
				jobDefinitions = jobDefinitionsData;
				sPConfigurationDatabase.RefreshCache();
				if (!isServerBusy)
				{
					SPContentDatabaseLockManager.AcquireLocks();
				}
			}
		}
		ULS.SendTraceTag(926246243u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "{0}", "Exiting SPTimerStore.InitializeTimer");
	}

	internal static bool RefreshTimer(List<SPPersistedObject> newObjects, List<Guid> deletedObjects, Guid? resumeJobId, out object jobDefinitionsNew, out object objectsDeleted)
	{
		ULSTraceLevel level = ULSTraceLevel.Medium;
		if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_refreshTimerConfigCacheLoggingKillSwitch, "06/03/2016", "refreshTimerConfigCacheLogging"))
		{
			level = ULSTraceLevel.Verbose;
		}
		ULS.SendTraceTag(926246244u, ULSCat.msoulscat_WSS_Timer, level, "{0}", "Entered SPTimerStore.RefreshTimer");
		jobDefinitionsNew = null;
		objectsDeleted = null;
		SPServer local = SPServer.Local;
		SPConfigurationDatabase.AllowDerivedCollectionCacheBuild = true;
		Dictionary<Guid, SPService> dictionary = new Dictionary<Guid, SPService>();
		Dictionary<Guid, SPService> dictionary2 = new Dictionary<Guid, SPService>();
		SPService value;
		foreach (SPPersistedObject newObject in newObjects)
		{
			SPServiceInstance sPServiceInstance;
			if (!((sPServiceInstance = newObject as SPServiceInstance) != null) || !sPServiceInstance.Server.Id.Equals(local.Id))
			{
				continue;
			}
			value = sPServiceInstance.Service;
			if (sPServiceInstance.Status == SPObjectStatus.Online)
			{
				if (!s_dictServiceInstancesOnline.ContainsKey(sPServiceInstance.Id))
				{
					if (!dictionary.ContainsKey(value.Id))
					{
						dictionary.Add(value.Id, value);
					}
					s_dictServiceInstancesOnline.Add(sPServiceInstance.Id, value);
				}
			}
			else if (s_dictServiceInstancesOnline.ContainsKey(sPServiceInstance.Id))
			{
				if (!dictionary2.ContainsKey(value.Id) && !IsServiceInstanceOnline(value))
				{
					dictionary2.Add(value.Id, value);
				}
				s_dictServiceInstancesOnline.Remove(sPServiceInstance.Id);
			}
		}
		ArrayList arrayList = LoadJobDefinitions(dictionary, isRefresh: true);
		if (resumeJobId.HasValue)
		{
			SPJobDefinition sPJobDefinition = local.Farm.GetObject(resumeJobId.Value) as SPJobDefinition;
			if (sPJobDefinition != null && !deletedObjects.Contains(resumeJobId.Value))
			{
				if (!newObjects.Contains(sPJobDefinition))
				{
					newObjects.Add(sPJobDefinition);
				}
				sPJobDefinition.RunNowTime = DateTime.UtcNow;
				ULS.SendTraceTag(3728715u, ULSCat.msoulscat_WSS_Timer, level, "Resuming paused job [{0}], id [{1}]", sPJobDefinition.Name, sPJobDefinition.Id.ToString());
			}
		}
		foreach (SPPersistedObject newObject2 in newObjects)
		{
			SPJobDefinition sPJobDefinition2;
			if (!((sPJobDefinition2 = newObject2 as SPJobDefinition) != null))
			{
				continue;
			}
			SPPausableJobDefinition sPPausableJobDefinition = sPJobDefinition2 as SPPausableJobDefinition;
			if (sPPausableJobDefinition != null)
			{
				if (sPPausableJobDefinition.IsDisabled)
				{
					SPJobStateManager.PauseJobDefinition(sPPausableJobDefinition.Id);
				}
				else
				{
					SPJobStateManager.AllowResumeJobDefinition(sPPausableJobDefinition.Id);
				}
			}
			object[] jdData;
			if (dictionary.ContainsKey(sPJobDefinition2.Service.Id) || dictionary2.ContainsKey(sPJobDefinition2.Service.Id))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Timer, level))
				{
					ULS.SendTraceTag(19162263u, ULSCat.msoulscat_WSS_Timer, level, "Job definition {0}, id {1} already handled as part of service {2}, id {3}, ignoring", sPJobDefinition2.GetType(), sPJobDefinition2.Id, sPJobDefinition2.Service, sPJobDefinition2.Service.Id);
				}
			}
			else if (!IsApplicableJob(sPJobDefinition2, local, isRefresh: true, logSpadminDisabledEvent: true))
			{
				ULS.SendTraceTag(929446257u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, " Job definition {0}, id {1} not applicable, ignoring", sPJobDefinition2.GetType(), sPJobDefinition2.Id);
			}
			else if (!IsServiceInstanceOnline(sPJobDefinition2.Service) && !sPJobDefinition2.RunOnDisabledServiceInstances)
			{
				ULS.SendTraceTag(929446258u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Job definition {0}, id {1} has no online instance for service {2}, id {3}, ignoring", sPJobDefinition2.GetType(), sPJobDefinition2.Id, sPJobDefinition2.Service.GetType(), sPJobDefinition2.Service.Id);
			}
			else if (GetJobDefinitionData(sPJobDefinition2, logException: true, out jdData))
			{
				arrayList.Add(jdData);
				ULS.SendTraceTag(896035635u, ULSCat.msoulscat_WSS_Timer, level, "Refreshed job definition {0}, id {1}, service {2}, webapp {3}", sPJobDefinition2.GetType(), sPJobDefinition2.Id, sPJobDefinition2.Service.Id, (sPJobDefinition2.WebApplication == null) ? "n/a" : sPJobDefinition2.WebApplication.Id.ToString());
			}
		}
		if (arrayList.Count > 0)
		{
			CopyJobDefinitionData(arrayList, out var jobDefinitionsData);
			jobDefinitionsNew = jobDefinitionsData;
		}
		foreach (Guid deletedObject in deletedObjects)
		{
			if (s_dictServiceInstancesOnline.TryGetValue(deletedObject, out value))
			{
				if (!dictionary2.ContainsKey(deletedObject) && !IsServiceInstanceOnline(value))
				{
					dictionary2.Add(value.Id, value);
				}
				s_dictServiceInstancesOnline.Remove(deletedObject);
			}
		}
		Dictionary<Guid, SPJobDefinition> dictionary3 = UnloadJobDefinitions(dictionary2);
		ArrayList arrayList2 = new ArrayList();
		foreach (KeyValuePair<Guid, SPJobDefinition> item in dictionary3)
		{
			arrayList2.Add(item.Key);
		}
		foreach (Guid deletedObject2 in deletedObjects)
		{
			if (!dictionary3.ContainsKey(deletedObject2))
			{
				arrayList2.Add(deletedObject2);
			}
		}
		if (arrayList2.Count > 0)
		{
			object[] array = new object[arrayList2.Count];
			int num = 0;
			foreach (Guid item2 in arrayList2)
			{
				array[num] = item2.ToByteArray();
				num++;
				ULS.SendTraceTag(929446259u, ULSCat.msoulscat_WSS_Timer, level, "Deleting object id {0}", item2.ToString());
			}
			objectsDeleted = array;
		}
		ULS.SendTraceTag(926246245u, ULSCat.msoulscat_WSS_Timer, level, "{0}", "Exiting SPTimerStore.RefreshTimer");
		if (jobDefinitionsNew == null)
		{
			return objectsDeleted != null;
		}
		return true;
	}

	internal static ArrayList LoadJobDefinitions(Dictionary<Guid, SPService> dictServices, bool isRefresh)
	{
		ArrayList arrayList = new ArrayList(16);
		SPServer local = SPServer.Local;
		foreach (KeyValuePair<Guid, SPService> dictService in dictServices)
		{
			SPService value = dictService.Value;
			ULS.SendTraceTag(926048615u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Processing service {0}, id {1}", value.GetType(), value.Id);
			SPJobDefinitionCollection jobDefinitions = value.JobDefinitions;
			object[] jdData;
			foreach (SPJobDefinition item in jobDefinitions)
			{
				if (IsApplicableJob(item, local, isRefresh, logSpadminDisabledEvent: true) && GetJobDefinitionData(item, logException: true, out jdData))
				{
					arrayList.Add(jdData);
					ULS.SendTraceTag(926048616u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, " Added job definition {0}, id {1}", item.GetType(), item.Id);
				}
				else
				{
					ULS.SendTraceTag(926048617u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, " Job definition {0}, id {1} not applicable, ignoring", item.GetType(), item.Id);
				}
			}
			SPWebService sPWebService = value as SPWebService;
			if (!(sPWebService != null))
			{
				continue;
			}
			ULS.SendTraceTag(926048618u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Processing web service {0}, id {1}", sPWebService.GetType(), sPWebService.Id);
			SPWebApplicationCollection webApplications = sPWebService.WebApplications;
			foreach (SPWebApplication item2 in webApplications)
			{
				ULS.SendTraceTag(926048619u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, " Processing web application id {0}", item2.Id);
				jobDefinitions = item2.JobDefinitions;
				foreach (SPJobDefinition item3 in jobDefinitions)
				{
					if (IsApplicableJob(item3, local, isRefresh, logSpadminDisabledEvent: true) && GetJobDefinitionData(item3, logException: true, out jdData))
					{
						arrayList.Add(jdData);
						ULS.SendTraceTag(926048620u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "  Added job definition {0}, id {1}", item3.GetType(), item3.Id);
					}
					else
					{
						ULS.SendTraceTag(926048621u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "  Job definition {0}, id {1} not applicable, ignoring", item3.GetType(), item3.Id);
					}
				}
			}
		}
		return arrayList;
	}

	internal static Dictionary<Guid, SPJobDefinition> UnloadJobDefinitions(Dictionary<Guid, SPService> dictServices)
	{
		Dictionary<Guid, SPJobDefinition> dictionary = new Dictionary<Guid, SPJobDefinition>(16);
		foreach (KeyValuePair<Guid, SPService> dictService in dictServices)
		{
			SPService value = dictService.Value;
			ULS.SendTraceTag(929446260u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Processing offline service {0}, id {1}", value.GetType(), value.Id);
			SPJobDefinitionCollection jobDefinitions = value.JobDefinitions;
			foreach (SPJobDefinition item in jobDefinitions)
			{
				dictionary.Add(item.Id, item);
				ULS.SendTraceTag(929446261u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, " Unloading job definition {0}, id {1}", item.GetType(), item.Id);
			}
			SPWebService sPWebService = value as SPWebService;
			if (!(sPWebService != null))
			{
				continue;
			}
			ULS.SendTraceTag(929446262u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Processing offline web service {0}, id {1}", sPWebService.GetType(), sPWebService.Id);
			SPWebApplicationCollection webApplications = sPWebService.WebApplications;
			foreach (SPWebApplication item2 in webApplications)
			{
				ULS.SendTraceTag(929446263u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, " Processing offline web application id {0}", item2.Id);
				jobDefinitions = item2.JobDefinitions;
				foreach (SPJobDefinition item3 in jobDefinitions)
				{
					dictionary.Add(item3.Id, item3);
					ULS.SendTraceTag(929446264u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "  Unloading job definition {0}, id {1}", item3.GetType(), item3.Id);
				}
			}
		}
		return dictionary;
	}

	internal static bool CheckEnterUpgradeMode(SPFarm farm, ref object jobDefinitions, ref int timerMode)
	{
		bool flag = false;
		try
		{
			flag = SPManager.GetUpgradeTimerJobMode() != Mode.None;
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS6463.Send(SPResource.GetString("TimerUpgradeRegKeyException"), ex.Message);
		}
		if (!flag)
		{
			return false;
		}
		ULS.SendTraceTag(930165871u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Detected upgrade mode regkey");
		SPUpgradeJobDefinition sPUpgradeJobDefinition = null;
		try
		{
			sPUpgradeJobDefinition = SPManager.ReadUpgradeTimerJobRegKey(farm);
			sPUpgradeJobDefinition.Update();
			timerMode = 1;
			ULS.SendTraceTag(930165872u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Created upgrade job definition id {0}, mode {1}, entering timer upgrade mode", sPUpgradeJobDefinition.Id, sPUpgradeJobDefinition.Mode);
		}
		catch (SPDuplicateObjectException)
		{
			timerMode = 2;
			ULS.SendTraceTag(930165873u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Upgrade job definition already exists, waiting for the existing upgrade to complete");
			return true;
		}
		catch (Exception ex3)
		{
			timerMode = 3;
			ULS.SendTraceTag(930165874u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error entering upgrade mode (will retry later). {0}", ex3.Message);
			return true;
		}
		if (!GetJobDefinitionData(sPUpgradeJobDefinition, logException: false, out var jdData))
		{
			timerMode = 3;
			ULS.SendTraceTag(930165876u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error loading the upgrade job definition (will retry later)");
			return true;
		}
		object[,] array = new object[10, 1];
		for (int i = 0; i < 10; i++)
		{
			array[i, 0] = jdData[i];
		}
		jobDefinitions = array;
		return true;
	}

	internal static void CheckNeedProductVersionJob(SPFarm farm, SPServer server)
	{
		if (!SPProductVersionJobDefinition.NeedToCreateJob)
		{
			ULS.SendTraceTag(960051578u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Don't need to create product version job.");
			return;
		}
		SPProductVersionJobDefinition sPProductVersionJobDefinition = new SPProductVersionJobDefinition(farm, server);
		try
		{
			sPProductVersionJobDefinition.Update();
			ULS.SendTraceTag(960061744u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Created product version job for " + server.Address);
		}
		catch (SPDuplicateObjectException ex)
		{
			ULS.SendTraceTag(960061745u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Product version job already exists for " + server.Address + ". " + ex.Message);
		}
	}

	internal static void CheckUpgradeMode(out bool isUpgradeMode)
	{
		isUpgradeMode = true;
		if (SPManager.GetUpgradeTimerJobMode() == Mode.None)
		{
			SPUpgradeJobDefinition upgradeTimerJob = SPManager.GetUpgradeTimerJob(SPFarm.Local);
			if (upgradeTimerJob == null || (upgradeTimerJob.Server != null && upgradeTimerJob.Server != SPServer.Local))
			{
				isUpgradeMode = false;
			}
		}
	}

	internal static void CleanupNonRecurringJob(Guid jobDefinitionId)
	{
		SPPersistedObject sPPersistedObject = SPConfigurationDatabase.Local.GetObject(jobDefinitionId);
		if (sPPersistedObject == null)
		{
			return;
		}
		SPJobDefinition sPJobDefinition = sPPersistedObject as SPJobDefinition;
		if (sPJobDefinition == null)
		{
			ULSEvent.eventULS3863.Send(SPResource.GetString("JobExecuteInternalError", sPPersistedObject.Id.ToString()));
			return;
		}
		try
		{
			sPJobDefinition.Delete();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1667314286u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "An error occurred while trying to delete the timer job {0}. This may happen if the job was deleted while running. Error: {1}", sPJobDefinition.Name, ex.Message);
		}
	}

	internal static void CompleteRunningJob(Guid serviceId, Guid webApplicationId, Guid jobDefinitionId, int jobResult)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_CompleteTimerRunningJob(serviceId, (webApplicationId != Guid.Empty) ? new Guid?(webApplicationId) : ((Guid?)null), jobDefinitionId, SPServer.Local.Id, jobResult);
		SPConfigurationDatabase.Local.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException();
		}
	}

	internal static void AddJobHistory(SPJobDefinition jobDefinition, Guid targetInstanceId, DateTime startTime, DateTime endTime, int jobResult, string errorMessage)
	{
		string webApplicationName = string.Empty;
		SPWebApplication webApplication = jobDefinition.WebApplication;
		if (webApplication != null)
		{
			webApplicationName = webApplication.DisplayName;
		}
		SPContentDatabase sPContentDatabase = null;
		if (webApplication != null)
		{
			sPContentDatabase = webApplication.ContentDatabases[targetInstanceId];
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_AddTimerJobHistory(jobDefinition.Service.Id, (webApplication == null) ? ((Guid?)null) : new Guid?(webApplication.Id), webApplicationName, jobDefinition.Id, jobDefinition.DisplayName, SPServer.Local.Id, SPServer.Local.DisplayName, jobResult, startTime, endTime, (sPContentDatabase != null) ? sPContentDatabase.Name : string.Empty, (errorMessage != null) ? errorMessage : string.Empty);
		if (SPThreadContext.GetWithoutCreating<SPMonitoredScope>() is SPTimerJobUsageMonitoredScope sPTimerJobUsageMonitoredScope)
		{
			sPTimerJobUsageMonitoredScope.CollectUsageData(jobDefinition.Service.Id, (webApplication != null) ? webApplication.Id : Guid.Empty, jobDefinition.Id, SPServer.Local.Id, jobResult, webApplicationName, jobDefinition.DisplayName, SPServer.Local.DisplayName);
		}
		jobDefinition.ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			ULS.SendTraceTag(3539524u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error : unable to add job history for job {0}", jobDefinition.Name);
		}
	}

	internal static void DeleteOldJobHistoryByRows(long targetRowCount)
	{
		if (!SPConfigurationDatabase.Local.SupportsDeleteJobHistoryByRows)
		{
			return;
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_DeleteOldTimerJobHistoryByRows(targetRowCount);
		SPConfigurationDatabase.Local.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			ULS.SendTraceTag(17044229u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error : unable to delete old job history entries by rows");
		}
	}

	internal static void DeleteOldJobHistory(DateTime deleteBeforeDate)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_DeleteOldTimerJobHistory(deleteBeforeDate);
		SPConfigurationDatabase.Local.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			ULS.SendTraceTag(1953194344u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error : unable to delete old job history entries older than {0}", deleteBeforeDate.ToString());
		}
	}

	internal static void AddTargetInstance(SPJobDefinition jd, Guid targetInstanceId)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_AddTimerTargetInstance(jd.Id, targetInstanceId);
		jd.ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new SPDeletedConcurrencyException(jd);
		}
	}

	internal static void AddTargetInstances(SPJobDefinition jd)
	{
		if (jd.LockType == SPJobLockType.None)
		{
			if (jd.Server != null)
			{
				AddTargetInstance(jd, jd.Server.Id);
				return;
			}
			Dictionary<Guid, SPServer> provisionedServers = GetProvisionedServers(jd.Service, jd.RunOnDisabledServiceInstances);
			{
				foreach (KeyValuePair<Guid, SPServer> item in provisionedServers)
				{
					SPServer value = item.Value;
					if (value != null && value.ServiceInstances.GetValue<SPTimerServiceInstance>() != null)
					{
						AddTargetInstance(jd, item.Key);
					}
				}
				return;
			}
		}
		if (jd.LockType == SPJobLockType.ContentDatabase)
		{
			SPContentDatabaseCollection contentDatabases = jd.WebApplication.ContentDatabases;
			{
				foreach (SPContentDatabase item2 in contentDatabases)
				{
					AddTargetInstance(jd, item2.Id);
				}
				return;
			}
		}
		if (jd.LockType == SPJobLockType.Job)
		{
			AddTargetInstance(jd, jd.Id);
		}
	}

	internal static void DeleteTargetInstances(SPJobDefinition jd)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_DeleteTimerTargetInstances(jd.Id);
		jd.ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal static void DeleteTargetInstance(Guid targetInstanceId)
	{
		DeleteTargetInstance(null, targetInstanceId, out var _);
	}

	internal static void DeleteTargetInstance(Guid? jobDefinitionId, Guid targetInstanceId, out bool bDeleteJob)
	{
		bDeleteJob = false;
		SqlParameter Exists;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_DeleteTimerTargetInstance(jobDefinitionId, targetInstanceId, out Exists);
		SPConfigurationDatabase.Local.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue == 0 && !(bool)Exists.Value)
		{
			bDeleteJob = true;
		}
	}

	internal static bool GetTargetInstance(SPJobDefinition jd, Guid targetInstanceId)
	{
		SqlParameter Exists;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_GetTimerTargetInstance(jd.Id, targetInstanceId, out Exists);
		jd.ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			return false;
		}
		return (bool)Exists.Value;
	}

	internal static byte[] GetTargetInstanceState(Guid jobDefinitionId, Guid targetInstanceId)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_GetTimerTargetInstanceState(jobDefinitionId, targetInstanceId);
		using (SqlDataReader sqlDataReader = SPConfigurationDatabase.Local.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			if (sqlDataReader.Read() && !sqlDataReader.IsDBNull(0))
			{
				return (byte[])sqlDataReader.GetValue(0);
			}
		}
		return null;
	}

	internal static void UpdateTargetInstanceState(Guid jobDefinitionId, Guid targetInstanceId, byte[] state)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_UpdateTimerTargetInstanceState(jobDefinitionId, targetInstanceId, state);
		SPConfigurationDatabase.Local.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			ULS.SendTraceTag(842032230u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Unable to save target instance state. JobId: {0}, TargetInstanceId {1}", jobDefinitionId, targetInstanceId);
			throw new InvalidOperationException();
		}
	}

	internal static void DeleteTimerLock(SPJobDefinition jd)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_DeleteTimerLockForJob(jd.Id, null, null);
		jd.ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal static void GetLastRunTime(SPJobDefinition jd, out DateTime dtLastRun)
	{
		SqlParameter LastRunTime;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_GetTimerJobLastRunTime(jd.Id, out LastRunTime);
		jd.ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (LastRunTime.Value == DBNull.Value)
		{
			dtLastRun = DateTime.MinValue;
		}
		else
		{
			dtLastRun = (DateTime)LastRunTime.Value;
		}
	}

	internal static void DeleteScheduledJobs(SPJobDefinition jd)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_DeleteScheduledJob(null, jd.Id);
		jd.ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal static void DeleteRunningJobs(SPJobDefinition jd)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_DeleteTimerRunningJobs(jd.Service.Id, (jd.WebApplication != null) ? new Guid?(jd.WebApplication.Id) : ((Guid?)null), jd.Id, null);
		jd.ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal static void UpdateRunningJobStatus(Guid jobDefinitionId, int newJobStatus, int oldJobStatus)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_UpdateTimerRunningJobStatus(jobDefinitionId, SPServer.Local.Id, newJobStatus, oldJobStatus);
		SPConfigurationDatabase.Local.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal static void ClearTimerStoreServer(SPServer server)
	{
		try
		{
			SPSolutionDeploymentJobDefinition.ReleaseDeploymentJobLock(server);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946758453u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Error : deleting Solution deployment job lock. Exception info : {0}", ex.Message);
		}
		DeleteTimerLocksAndRunningJobs(server.Id, keepPausedJobs: false);
	}

	internal static Dictionary<Guid, SPService> GetLocalProvisionedServices(bool cacheOnlineInstances)
	{
		Dictionary<Guid, SPService> dictionary = new Dictionary<Guid, SPService>(8);
		if (cacheOnlineInstances)
		{
			s_dictServiceInstancesOnline = new Dictionary<Guid, SPService>(8);
		}
		SPServer local = SPServer.Local;
		SPServiceInstanceCollection serviceInstances = local.ServiceInstances;
		foreach (SPServiceInstance item in serviceInstances)
		{
			SPService service = item.Service;
			if (item.Status != SPObjectStatus.Online)
			{
				ULS.SendTraceTag(926048629u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Service {0}, id {1} not online, ignoring", service.GetType(), service.Id);
				continue;
			}
			if (cacheOnlineInstances)
			{
				s_dictServiceInstancesOnline.Add(item.Id, service);
			}
			if (!dictionary.ContainsKey(service.Id))
			{
				dictionary.Add(service.Id, service);
			}
		}
		return dictionary;
	}

	internal static bool IsApplicableJob(SPJobDefinition jd, SPServer server, bool isRefresh, bool logSpadminDisabledEvent)
	{
		if (jd is SPAdministrationServiceJobDefinition && logSpadminDisabledEvent && !SPAdvApi32.IsServiceRunning(SPConstants.AdminServiceName))
		{
			ULSEvent.eventULS7399.Send(SPResource.GetString("JobRequiresSpadminWarning", jd.GetType().FullName, jd.Id.ToString()));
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
		if (!isRefresh)
		{
			return (jd.Flags & 1) == 0;
		}
		return true;
	}

	internal static List<SPJobDefinition> GetAdminCmdLineJobs()
	{
		List<SPJobDefinition> list = new List<SPJobDefinition>();
		SPFarm local = SPFarm.Local;
		local.ConfigurationDatabase.RefreshCache();
		Dictionary<Guid, SPService> localProvisionedServices = GetLocalProvisionedServices(cacheOnlineInstances: false);
		foreach (KeyValuePair<Guid, SPService> item in localProvisionedServices)
		{
			SPService value = item.Value;
			foreach (SPJobDefinition jobDefinition in value.JobDefinitions)
			{
				if (ShouldRunAdminCmdLineJob(jobDefinition))
				{
					list.Add(jobDefinition);
				}
			}
			SPWebService sPWebService = value as SPWebService;
			if (!(sPWebService != null))
			{
				continue;
			}
			SPWebApplicationCollection webApplications = sPWebService.WebApplications;
			foreach (SPWebApplication item2 in webApplications)
			{
				foreach (SPJobDefinition jobDefinition2 in item2.JobDefinitions)
				{
					if (ShouldRunAdminCmdLineJob(jobDefinition2))
					{
						list.Add(jobDefinition2);
					}
				}
			}
		}
		return list;
	}

	private static bool ShouldRunAdminCmdLineJob(SPJobDefinition jd)
	{
		if (jd as SPAdministrationServiceJobDefinition == null)
		{
			return false;
		}
		if (jd is SPTimerRecycleJobDefinition)
		{
			return false;
		}
		if (!IsApplicableJob(jd, SPServer.Local, isRefresh: false, logSpadminDisabledEvent: false))
		{
			return false;
		}
		if (jd.LockType == SPJobLockType.ContentDatabase)
		{
			return false;
		}
		return true;
	}

	internal static void GetContentDatabaseLock(SPContentDatabase contentDatabase, int lockTimeout, out LockStatus lockStatus, out Guid overrideServerId)
	{
		lockStatus = SPTimerStore.LockStatus.Unknown;
		overrideServerId = Guid.Empty;
		try
		{
			SqlParameter LockStatus;
			SqlParameter OverrideServerId;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetTimerLock(SPServer.Local.Id, lockTimeout, out LockStatus, out OverrideServerId);
			contentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				lockStatus = SPTimerStore.LockStatus.Error;
			}
			if (LockStatus.Value != DBNull.Value)
			{
				lockStatus = (LockStatus)LockStatus.Value;
			}
			if (OverrideServerId.Value != DBNull.Value)
			{
				overrideServerId = (Guid)OverrideServerId.Value;
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(963469685u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "An exception occured while trying to acquire a lock for a content database ({0}): {1}", contentDatabase.DisplayName, ex.Message);
		}
	}

	internal static bool GetLockInformation(SPContentDatabase contentDatabase, out Guid lockOwnerId, out DateTime lockedTime)
	{
		lockOwnerId = Guid.Empty;
		lockedTime = DateTime.MinValue;
		try
		{
			using SqlCommand command = new SqlCommand("SELECT LockedBy, LockedTime FROM TimerLock");
			using SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(command);
			if (sqlDataReader.Read())
			{
				lockOwnerId = sqlDataReader.GetGuid(0);
				lockedTime = sqlDataReader.GetDateTime(1);
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(963469686u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "An exception occured while retrieving the lock information for content database ({0}): {1}", contentDatabase.DisplayName, ex.Message);
			return false;
		}
		return true;
	}

	internal static void OnShutdown()
	{
		try
		{
			SPJobStateManager.PauseAllJobs();
			SPJobStateManager.SaveState();
			try
			{
				foreach (SPRunningJob item in new SPRunningJobCollection(SPServer.Local))
				{
					SPJobDefinition jobDefinition = item.JobDefinition;
					if (jobDefinition == null)
					{
						continue;
					}
					SPRunningJobStatus jobResult;
					if (item.Status == SPRunningJobStatus.Initialized)
					{
						jobResult = SPRunningJobStatus.Aborted;
					}
					else
					{
						if (item.Status != SPRunningJobStatus.Pausing)
						{
							continue;
						}
						jobResult = SPRunningJobStatus.Paused;
					}
					if ((jobDefinition.Flags & 8) == 0)
					{
						if (!SPKillSwitch.IsActivated(s_AddingTimerJobHistoryOnShutDownLoggingKillSwitch, "04/19/2017", "AddingTimerJobHistoryOnShutDownLogging"))
						{
							ULS.SendTraceTag(22616143u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "SPJobState:OnShutDown - Adding Job History for Timer Job [{0}] JobId: [{1}] during timer service shutdown.", string.IsNullOrEmpty(jobDefinition.DisplayName) ? jobDefinition.Name : jobDefinition.DisplayName, jobDefinition.Id.ToString());
						}
						AddJobHistory(jobDefinition, Guid.Empty, item.StartTime, DateTime.UtcNow, (int)jobResult, null);
					}
					try
					{
						ULS.SendTraceTag(3728716u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Found running timer job [{0}] [{1}] during timer service shutdown with status [{2}].", item.JobDefinitionTitle, item.JobDefinitionId, item.Status);
					}
					catch
					{
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3539525u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "An exception occured attempting to log job history for running jobs during timer shutdown: {0}", ex.Message);
			}
			DeleteTimerLocksAndRunningJobs(SPServer.Local.Id, keepPausedJobs: true);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(3539526u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "An exception occured during timer shutdown: {0}", ex2.Message);
		}
	}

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
				ULSEvent.eventULS6464.Send(SPResource.GetString("JobLoadException", jd.GetType().FullName, jd.Id.ToString()), ex.Message);
			}
			return false;
		}
		return true;
	}

	private static void CopyJobDefinitionData(ArrayList alJobdefs, out object[,] jobDefinitionsData)
	{
		jobDefinitionsData = new object[10, alJobdefs.Count];
		int num = 0;
		foreach (object[] alJobdef in alJobdefs)
		{
			for (int i = 0; i < 10; i++)
			{
				jobDefinitionsData[i, num] = alJobdef[i];
			}
			num++;
		}
	}

	private static bool IsServiceInstanceOnline(SPService service)
	{
		SPServer local = SPServer.Local;
		SPServiceInstanceDependencyCollection instances = service.Instances;
		foreach (SPServiceInstance item in instances)
		{
			if (item.Status == SPObjectStatus.Online && item.Server.Id.Equals(local.Id))
			{
				return true;
			}
		}
		return false;
	}

	private static Dictionary<Guid, SPServer> GetProvisionedServers(SPService service, bool runOnDisabledInstances)
	{
		Dictionary<Guid, SPServer> dictionary = new Dictionary<Guid, SPServer>(8);
		SPServiceInstanceDependencyCollection instances = service.Instances;
		foreach (SPServiceInstance item in instances)
		{
			if ((item.Status == SPObjectStatus.Online || runOnDisabledInstances) && !dictionary.ContainsKey(item.Server.Id))
			{
				dictionary.Add(item.Server.Id, item.Server);
			}
		}
		return dictionary;
	}

	private static void DeleteTimerLocksAndRunningJobs(Guid serverId, bool keepPausedJobs)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_DeleteAllTimerLocksAndRunningJobs(serverId, keepPausedJobs);
		SPConfigurationDatabase.Local.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}
}
