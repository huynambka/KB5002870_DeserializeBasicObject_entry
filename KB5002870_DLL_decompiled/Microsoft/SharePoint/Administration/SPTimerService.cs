using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.SPSQLConfigure;
using Microsoft.SharePoint.Administration.Usage;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Webhooks;

namespace Microsoft.SharePoint.Administration;

[Guid("02BC7B96-F467-4687-A220-53EB98A40F1D")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTimerService : SPWindowsService
{
	internal static readonly Guid IncreaseWebhookProcessingJobFrequencyKillSwitch = new Guid("{23806EA2-6768-49AF-A91A-D9C8E895C73B}");

	internal static readonly Guid SPRemoteMessageProcessingJobDefinitionKillSwitch = new Guid("{55d39491-e6cc-46f1-bd03-afa405f12fdd}");

	internal static readonly Guid IncreaseOneNoteTimerJobFrequencyKillSwitch = new Guid("{C0F08732-0DE1-4A94-84D8-DFAC438CB3C9}");

	internal static readonly Guid MicroserviceTimerJobScheduleKillSwitch = new Guid("2F30D13C-F8AF-46F6-82B9-1FD40A4E9A61");

	private static readonly Guid EnableAppsTimerJob = new Guid("{F398C908-6640-43DB-9E1A-0B6C36684F49}");

	private static readonly Guid RandomizeChangeLogSyncStartTimeKillSwitch = new Guid("3ed49585-49e1-46b2-a4b8-8491260c3291");

	internal readonly char EXCLUSIONLIST_SEPARATOR = ',';

	[Persisted]
	private string m_InitialSweepSchedule = "every 5 minutes between 0 and 59";

	[Persisted]
	private string m_SweepSchedule = "hourly between 0 and 59";

	[Persisted]
	private string m_LockRefreshSchedule = "every 15 minutes";

	[Persisted]
	private int m_LockTimeout = 20;

	[Persisted]
	private uint m_recycleWarningMinutes = 10u;

	[Persisted]
	private int m_DatabaseAndTimerJobPartitioningConstant = 3;

	[Persisted]
	private string m_ExclusionListForTimerJobToDatabasePartitioning = "job-migration";

	[Persisted]
	private int m_DatabaseAndTimerJobPartitioningCacheDurationInMins = 30;

	private CachedPartitioningBucketForBackEndServerAndDatabase m_CachedPartitioningBucketForBackEndServerAndDatabase;

	private static readonly Guid m_GetManifestKillSwitch = new Guid("4eef48e9-111e-46e7-8a2f-2fc0330f17a7");

	private static readonly Guid m_SPUnifiedAuditEntryNonAuditTimerJob = new Guid("1AE050AE-30BE-4338-AD5C-96006DCF676F");

	private static readonly Guid m_SPSiphonEventCheckingTimerJob = new Guid("BB25420F-D3DD-41F2-8BF2-E4008D0036D0");

	public override string TypeName => SPResource.GetString("WssTimerServiceInstanceTypeName");

	public override string Description => SPResource.GetString("WssTimerServiceDescription");

	public override string DisplayName => SPResource.GetString("WssTimerServiceDisplayName");

	public override bool SystemService => true;

	[Obsolete("The InitialSweepSchedule setting is no longer used.", false)]
	public SPSchedule InitialSweepSchedule
	{
		get
		{
			return SPSchedule.FromString(m_InitialSweepSchedule);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			m_InitialSweepSchedule = value.ToString();
		}
	}

	public SPSchedule SweepSchedule
	{
		get
		{
			return SPSchedule.FromString(m_SweepSchedule);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			m_SweepSchedule = value.ToString();
		}
	}

	public SPSchedule LockRefreshSchedule
	{
		get
		{
			return SPSchedule.FromString(m_LockRefreshSchedule);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			m_LockRefreshSchedule = value.ToString();
		}
	}

	public int LockTimeout
	{
		get
		{
			return m_LockTimeout;
		}
		set
		{
			m_LockTimeout = value;
		}
	}

	public uint RecycleWarningMinutes
	{
		get
		{
			return m_recycleWarningMinutes;
		}
		set
		{
			m_recycleWarningMinutes = value;
		}
	}

	internal int DatabaseAndTimerJobPartitioningConstant
	{
		get
		{
			return m_DatabaseAndTimerJobPartitioningConstant;
		}
		set
		{
			m_DatabaseAndTimerJobPartitioningConstant = value;
		}
	}

	internal string ExclusionListForTimerJobToDatabasePartitioning
	{
		get
		{
			return m_ExclusionListForTimerJobToDatabasePartitioning;
		}
		set
		{
			m_ExclusionListForTimerJobToDatabasePartitioning = value;
		}
	}

	internal int DatabaseAndTimerJobPartitioningCacheDurationInMins
	{
		get
		{
			return m_DatabaseAndTimerJobPartitioningCacheDurationInMins;
		}
		set
		{
			m_DatabaseAndTimerJobPartitioningCacheDurationInMins = value;
		}
	}

	internal CachedPartitioningBucketForBackEndServerAndDatabase CachedPartitioningBucketForBackEndServerAndDatabase
	{
		get
		{
			if (m_CachedPartitioningBucketForBackEndServerAndDatabase == null || m_CachedPartitioningBucketForBackEndServerAndDatabase.IsCacheExpired())
			{
				m_CachedPartitioningBucketForBackEndServerAndDatabase = new CachedPartitioningBucketForBackEndServerAndDatabase();
			}
			return m_CachedPartitioningBucketForBackEndServerAndDatabase;
		}
	}

	public SPTimerService(string name, SPFarm farm)
		: base(name, farm)
	{
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		SPProcessIdentity processIdentity = base.ProcessIdentity;
		if (local != null)
		{
			SPApplicationPool applicationPool = local.ApplicationPool;
			processIdentity.Username = applicationPool.Username;
			processIdentity.CurrentIdentityType = applicationPool.CurrentIdentityType;
		}
		else
		{
			processIdentity.CurrentIdentityType = IdentityType.NetworkService;
			processIdentity.Username = null;
		}
		base.ProcessIdentity.IsCredentialUpdateEnabled = false;
		base.ProcessIdentity.IsCredentialDeploymentEnabled = false;
	}

	public SPTimerService()
	{
	}

	public void EnsureDefaultJobs()
	{
		SPConfigurationRefreshJobDefinition sPConfigurationRefreshJobDefinition = base.JobDefinitions.GetValue(typeof(SPConfigurationRefreshJobDefinition), "job-config-refresh") as SPConfigurationRefreshJobDefinition;
		if (sPConfigurationRefreshJobDefinition == null)
		{
			sPConfigurationRefreshJobDefinition = new SPConfigurationRefreshJobDefinition("job-config-refresh", this);
			sPConfigurationRefreshJobDefinition.Schedule = SPSchedule.FromString("every 15 seconds");
			sPConfigurationRefreshJobDefinition.Flags = 10;
			sPConfigurationRefreshJobDefinition.Update();
		}
		else if ((sPConfigurationRefreshJobDefinition.Flags & 8) == 0)
		{
			sPConfigurationRefreshJobDefinition.Flags |= 8;
			sPConfigurationRefreshJobDefinition.Update();
		}
		SPConfigurationCollectionCacheRefreshJobDefinition sPConfigurationCollectionCacheRefreshJobDefinition = base.JobDefinitions.GetValue(typeof(SPConfigurationCollectionCacheRefreshJobDefinition), "job-config-collection-cache-refresh") as SPConfigurationCollectionCacheRefreshJobDefinition;
		if (sPConfigurationCollectionCacheRefreshJobDefinition == null)
		{
			sPConfigurationCollectionCacheRefreshJobDefinition = new SPConfigurationCollectionCacheRefreshJobDefinition("job-config-collection-cache-refresh", this);
			sPConfigurationCollectionCacheRefreshJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			sPConfigurationCollectionCacheRefreshJobDefinition.Update();
		}
		SPConfigurationCollectionFullCacheRefreshJobDefinition sPConfigurationCollectionFullCacheRefreshJobDefinition = base.JobDefinitions.GetValue(typeof(SPConfigurationCollectionFullCacheRefreshJobDefinition), "job-config-collection-full-cache-refresh") as SPConfigurationCollectionFullCacheRefreshJobDefinition;
		if (sPConfigurationCollectionFullCacheRefreshJobDefinition == null)
		{
			sPConfigurationCollectionFullCacheRefreshJobDefinition = new SPConfigurationCollectionFullCacheRefreshJobDefinition("job-config-collection-full-cache-refresh", this);
			sPConfigurationCollectionFullCacheRefreshJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00 and 02:00");
			sPConfigurationCollectionFullCacheRefreshJobDefinition.Update();
		}
		else
		{
			sPConfigurationCollectionFullCacheRefreshJobDefinition.RefreshScheduleOverride();
		}
		if (base.JobDefinitions.GetValue(typeof(SPSiteLookupRefreshJobDefinition), "job-sitelookup-refresh") == null)
		{
			SPSiteLookupRefreshJobDefinition sPSiteLookupRefreshJobDefinition = new SPSiteLookupRefreshJobDefinition("job-sitelookup-refresh", this);
			sPSiteLookupRefreshJobDefinition.Schedule = SPSchedule.FromString("every 10 minutes");
			sPSiteLookupRefreshJobDefinition.Update();
		}
		if (base.JobDefinitions.GetValue(typeof(SPExtensionMapRefreshJobDefinition), "job-extensionmap-refresh") == null)
		{
			SPExtensionMapRefreshJobDefinition sPExtensionMapRefreshJobDefinition = new SPExtensionMapRefreshJobDefinition("job-extensionmap-refresh", this);
			sPExtensionMapRefreshJobDefinition.Schedule = SPSchedule.FromString("every 10 minutes");
			sPExtensionMapRefreshJobDefinition.Update();
		}
		if (base.JobDefinitions.GetValue(typeof(SPSqmTimerJobDefinition), "job-ceip-datacollection") == null)
		{
			SPSqmTimerJobDefinition sPSqmTimerJobDefinition = new SPSqmTimerJobDefinition("job-ceip-datacollection", this);
			sPSqmTimerJobDefinition.Schedule = SPSchedule.FromString("daily between 04:31:00 and 04:33:00");
			sPSqmTimerJobDefinition.Update();
		}
		SPDeleteJobHistoryJobDefinition sPDeleteJobHistoryJobDefinition = base.JobDefinitions.GetValue(typeof(SPDeleteJobHistoryJobDefinition), "job-delete-job-history") as SPDeleteJobHistoryJobDefinition;
		if (sPDeleteJobHistoryJobDefinition == null)
		{
			sPDeleteJobHistoryJobDefinition = new SPDeleteJobHistoryJobDefinition("job-delete-job-history", this);
			if (SPGlobal.IsSPO)
			{
				sPDeleteJobHistoryJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			}
			else
			{
				sPDeleteJobHistoryJobDefinition.TableRowCountThreshold = 0L;
				sPDeleteJobHistoryJobDefinition.Schedule = SPSchedule.FromString("daily between 04:41:00 and 04:43:00");
			}
			sPDeleteJobHistoryJobDefinition.Update();
		}
		else
		{
			if (SPGlobal.IsSPO && sPDeleteJobHistoryJobDefinition.Schedule != SPSchedule.FromString("hourly between 0 and 59"))
			{
				sPDeleteJobHistoryJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
				sPDeleteJobHistoryJobDefinition.Update(ensure: true);
			}
			if (!SPGlobal.IsSPO && sPDeleteJobHistoryJobDefinition.TableRowCountThreshold > 0)
			{
				sPDeleteJobHistoryJobDefinition.TableRowCountThreshold = 0L;
				sPDeleteJobHistoryJobDefinition.Update(ensure: true);
			}
		}
		if (base.JobDefinitions.GetValue(typeof(SPPasswordManagementJobDefinition), "job-password-management") == null)
		{
			SPPasswordManagementJobDefinition sPPasswordManagementJobDefinition = new SPPasswordManagementJobDefinition("job-password-management", this);
			sPPasswordManagementJobDefinition.Schedule = SPSchedule.FromString("daily between 00:31:00 and 00:33:00");
			sPPasswordManagementJobDefinition.Update();
		}
		if (base.JobDefinitions.GetValue(typeof(SPAppInstallationJobDefinition), "job-app-installation") == null)
		{
			SPAppInstallationJobDefinition sPAppInstallationJobDefinition = new SPAppInstallationJobDefinition(this, "job-app-installation");
			sPAppInstallationJobDefinition.Schedule = SPSchedule.FromString("every 5 minutes");
			sPAppInstallationJobDefinition.Update();
		}
		if (base.JobDefinitions.GetValue(typeof(SPAppStatisticsProviderJobDefinition), SPAppStatisticsProviderJobDefinition.DefaultName) == null)
		{
			SPAppStatisticsProviderJobDefinition sPAppStatisticsProviderJobDefinition = new SPAppStatisticsProviderJobDefinition(this);
			sPAppStatisticsProviderJobDefinition.Update();
		}
		if (base.JobDefinitions.GetValue(typeof(SPAutoHostedAppInstanceCounterJobDefinition), "job-autohosted-appinstance-counter") == null)
		{
			SPAutoHostedAppInstanceCounterJobDefinition sPAutoHostedAppInstanceCounterJobDefinition = new SPAutoHostedAppInstanceCounterJobDefinition(this, "job-autohosted-appinstance-counter");
			sPAutoHostedAppInstanceCounterJobDefinition.Schedule = SPSchedule.FromString("weekly at sun 05:00:00");
			sPAutoHostedAppInstanceCounterJobDefinition.Update();
		}
		if (base.JobDefinitions.GetValue(typeof(SPProductVersionJobDefinition), SPProductVersionJobDefinition.RegularName) == null)
		{
			SPProductVersionJobDefinition sPProductVersionJobDefinition = new SPProductVersionJobDefinition(base.Farm);
			sPProductVersionJobDefinition.Update();
		}
		SPTimerRecycleJobDefinition sPTimerRecycleJobDefinition = base.JobDefinitions.GetValue(typeof(SPTimerRecycleJobDefinition), "job-timer-recycle") as SPTimerRecycleJobDefinition;
		if (sPTimerRecycleJobDefinition == null)
		{
			sPTimerRecycleJobDefinition = new SPTimerRecycleJobDefinition(this);
			sPTimerRecycleJobDefinition.Schedule = SPSchedule.FromString("daily at 06:00:00");
			sPTimerRecycleJobDefinition.Update();
		}
		else if ((sPTimerRecycleJobDefinition.Flags & 0x20) == 0)
		{
			sPTimerRecycleJobDefinition.Flags |= 32;
			sPTimerRecycleJobDefinition.Update(ensure: true);
		}
		SPDatabaseLocksJobDefinition sPDatabaseLocksJobDefinition = base.JobDefinitions.GetValue(typeof(SPDatabaseLocksJobDefinition), "job-timer-locks") as SPDatabaseLocksJobDefinition;
		if (sPDatabaseLocksJobDefinition == null)
		{
			sPDatabaseLocksJobDefinition = new SPDatabaseLocksJobDefinition(this);
			sPDatabaseLocksJobDefinition.Update(ensure: true);
		}
		else if ((sPDatabaseLocksJobDefinition.Flags & 8) != 0)
		{
			sPDatabaseLocksJobDefinition.Flags &= 16;
			sPDatabaseLocksJobDefinition.Update(ensure: true);
		}
		if (base.JobDefinitions.GetValue(typeof(SPAppStateQueryJobDefinition), "job-spapp-statequery") == null)
		{
			SPAppStateQueryJobDefinition sPAppStateQueryJobDefinition = new SPAppStateQueryJobDefinition("job-spapp-statequery");
			sPAppStateQueryJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			sPAppStateQueryJobDefinition.Update(ensure: true);
		}
		if (base.JobDefinitions.GetValue(typeof(SPInternalAppStateQueryJobDefinition), "job-internalspapp-statequery") == null)
		{
			SPInternalAppStateQueryJobDefinition sPInternalAppStateQueryJobDefinition = new SPInternalAppStateQueryJobDefinition("job-internalspapp-statequery");
			sPInternalAppStateQueryJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			sPInternalAppStateQueryJobDefinition.Update(ensure: true);
		}
		if (base.JobDefinitions.GetValue(typeof(SPMachineKeyRotationJobDefinition), "job-config-machine-key-rotation") == null)
		{
			SPMachineKeyRotationJobDefinition sPMachineKeyRotationJobDefinition = new SPMachineKeyRotationJobDefinition("job-config-machine-key-rotation");
			sPMachineKeyRotationJobDefinition.Schedule = new SPWeeklySchedule
			{
				BeginDayOfWeek = DayOfWeek.Sunday,
				EndDayOfWeek = DayOfWeek.Sunday
			};
			sPMachineKeyRotationJobDefinition.Update(ensure: true);
		}
		if (base.JobDefinitions.GetValue(typeof(SPDatabaseWaitStatisticsJobDefinition), "job-usage-database-wait-statistics") == null)
		{
			SPDatabaseWaitStatisticsJobDefinition sPDatabaseWaitStatisticsJobDefinition = new SPDatabaseWaitStatisticsJobDefinition(this);
			sPDatabaseWaitStatisticsJobDefinition.Update();
		}
		if (!SPGlobal.IsSPO && base.JobDefinitions.GetValue(typeof(SPStartODLErrorLogUploadJobDefinition), "job-start-officedataloader-criticalerrorlogs-uploader") == null)
		{
			SPStartODLErrorLogUploadJobDefinition sPStartODLErrorLogUploadJobDefinition = new SPStartODLErrorLogUploadJobDefinition("job-start-officedataloader-criticalerrorlogs-uploader", this);
			sPStartODLErrorLogUploadJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			sPStartODLErrorLogUploadJobDefinition.IsDisabled = true;
			sPStartODLErrorLogUploadJobDefinition.Update();
		}
		SPUpgradeSessionCleanupJobDefinition sPUpgradeSessionCleanupJobDefinition = base.JobDefinitions.GetValue(typeof(SPUpgradeSessionCleanupJobDefinition), "job-upgrade-upgradesession-cleanup") as SPUpgradeSessionCleanupJobDefinition;
		if (sPUpgradeSessionCleanupJobDefinition == null)
		{
			sPUpgradeSessionCleanupJobDefinition = new SPUpgradeSessionCleanupJobDefinition("job-upgrade-upgradesession-cleanup", this);
			sPUpgradeSessionCleanupJobDefinition.Schedule = SPSchedule.FromString("weekly at sun 01:00:00");
			sPUpgradeSessionCleanupJobDefinition.Update();
		}
		SQLDBCheckTimerJob sQLDBCheckTimerJob = base.JobDefinitions.GetValue(typeof(SQLDBCheckTimerJob), "job-SQLDBCheckTimerJob") as SQLDBCheckTimerJob;
		if (sQLDBCheckTimerJob == null)
		{
			ULS.SendTraceTag(592488140u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Creating the SQLServiceConfigurationCheckTimerJob.");
			sQLDBCheckTimerJob = new SQLDBCheckTimerJob(this);
			sQLDBCheckTimerJob.Schedule = SPSchedule.FromString("daily between 00:00:00 and 03:00:00");
			sQLDBCheckTimerJob.Update();
		}
		if (!SPKillSwitch.IsActivated(EnableAppsTimerJob, "02/05/2018", "Enable apps timer job"))
		{
			SPAppInstallationJobDefinition sPAppInstallationJobDefinition2 = base.JobDefinitions.GetValue(typeof(SPAppInstallationJobDefinition), "job-app-installation") as SPAppInstallationJobDefinition;
			if (sPAppInstallationJobDefinition2 != null && sPAppInstallationJobDefinition2.IsDisabled)
			{
				sPAppInstallationJobDefinition2.IsDisabled = false;
				sPAppInstallationJobDefinition2.Update();
			}
		}
		EnsureDefaultSearchProxyDefaultJobs();
		EnsureDefaultOverrideJobs();
	}

	private void EnsureDefaultSearchProxyDefaultJobs()
	{
		if (!SPKillSwitch.IsActivated(new Guid("66312544-b950-4854-8a69-063c2589ccfc"), "9/4/2017", "SearchProxyDefaultJobsKillSwitch"))
		{
			string text = "Microsoft.Office.Server.Search.Administration.SearchServiceApplicationProxy, Microsoft.Office.Server.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
			Type type = Type.GetType(text);
			if (type == null)
			{
				string strMessage = string.Format(CultureInfo.InvariantCulture, "Failed to get type \"{0}\"", new object[1] { text });
				throw new SPException(strMessage);
			}
			MethodInfo method = type.GetMethod("EnsureDefaultTimerJobs", new Type[0]);
			if (method == null)
			{
				string strMessage2 = string.Format(CultureInfo.InvariantCulture, "Failed to get method EnsureDefaultTimerJobs from \"{0}\"", new object[1] { text });
				throw new SPException(strMessage2);
			}
			method.Invoke(null, null);
		}
	}

	private void SetDefaultUsageRetention()
	{
	}

	private void AddDedicatedUsageTimerJob(string name, string jobName)
	{
		AddDedicatedUsageTimerJob(name, jobName, "every 1 minutes between 10 and 37");
	}

	private void AddDedicatedUsageTimerJob(string name, string jobName, string jobScheduleString)
	{
		try
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Microsoft.Online.SharePoint.Common.{0}, Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new object[1] { name });
			Type type = Type.GetType(text);
			if (SPUsageService.Local.JobDefinitions.GetValue(type, jobName) == null)
			{
				UpdateJobByReflection(base.Farm.TimerService.JobDefinitions, jobName, text, new Type[1] { typeof(SPUsageService) }, new object[1] { SPUsageService.Local }, jobScheduleString);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17319519u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to provision {0} : {1}", name, ex.Message);
		}
	}

	private void EnsureDefaultOverrideJobs()
	{
		string[] array = base.Farm.InitializationSettings.GetValueOrDefault("TimerServiceJobOverrideAssemblies", string.Empty).Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				Assembly assembly = Assembly.Load(text);
				Type[] types = assembly.GetTypes();
				foreach (Type type in types)
				{
					if (!type.IsSubclassOf(typeof(SPJobDefinition)) || type.IsAbstract)
					{
						continue;
					}
					try
					{
						bool flag = false;
						foreach (SPJobDefinition jobDefinition in base.JobDefinitions)
						{
							if (type == jobDefinition.GetType())
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							continue;
						}
						Type[] types2 = new Type[1] { GetType() };
						ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, types2, null);
						if (!(constructor == null))
						{
							object[] parameters = new object[1] { this };
							try
							{
								SPJobDefinition sPJobDefinition = constructor.Invoke(parameters) as SPJobDefinition;
								sPJobDefinition.Update();
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(22299294u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Error instantiating timer job class [{0}] in assembly [{1}]: {2}", type.FullName, text, ex);
							}
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(22299295u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Error ensuring installation of timer job class [{0}] in assembly [{1}]: {2}", type.FullName, text, ex2);
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(6358164u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "The override timer service job assembly [{0}] contained in unattend.txt could not be loaded: {1}", text, ex3);
			}
		}
	}

	internal static void EnsureDefaultWebApplicationJobs(SPWebApplication webApplication)
	{
		if (webApplication == null)
		{
			throw new ArgumentNullException("webApplication");
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPImmediateAlertsJobDefinition), "job-immediate-alerts") == null)
		{
			SPImmediateAlertsJobDefinition sPImmediateAlertsJobDefinition = new SPImmediateAlertsJobDefinition("job-immediate-alerts", webApplication);
			string recurrenceValue = "every 1 minutes between 0 and 59";
			sPImmediateAlertsJobDefinition.Schedule = SPSchedule.FromString(recurrenceValue);
			sPImmediateAlertsJobDefinition.Update(ensure: true);
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPDeadSiteDeleteJobDefinition), "job-dead-site-delete") == null)
		{
			SPDeadSiteDeleteJobDefinition sPDeadSiteDeleteJobDefinition = new SPDeadSiteDeleteJobDefinition("job-dead-site-delete", webApplication);
			sPDeadSiteDeleteJobDefinition.Schedule = SPSchedule.FromString("weekly at sat 21:00:00");
			sPDeadSiteDeleteJobDefinition.IsDisabled = true;
			sPDeadSiteDeleteJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPDiskQuotaWarningJobDefinition), "job-diskquota-warning") == null)
		{
			SPDiskQuotaWarningJobDefinition sPDiskQuotaWarningJobDefinition = new SPDiskQuotaWarningJobDefinition("job-diskquota-warning", webApplication);
			sPDiskQuotaWarningJobDefinition.Schedule = SPSchedule.FromString("weekly at sat 22:00:00");
			sPDiskQuotaWarningJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPChangeLogJobDefinition), "job-change-log-expiration") == null)
		{
			SPChangeLogJobDefinition sPChangeLogJobDefinition = new SPChangeLogJobDefinition("job-change-log-expiration", webApplication);
			sPChangeLogJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
			sPChangeLogJobDefinition.Update();
		}
		else
		{
			SPChangeLogJobDefinition sPChangeLogJobDefinition2 = webApplication.JobDefinitions.GetValue(typeof(SPChangeLogJobDefinition), "job-change-log-expiration") as SPChangeLogJobDefinition;
			if (sPChangeLogJobDefinition2 != null)
			{
				sPChangeLogJobDefinition2.RefreshScheduleOverride();
			}
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPRecycleBinCleanupJobDefinition), "job-recycle-bin-cleanup") == null)
		{
			SPRecycleBinCleanupJobDefinition sPRecycleBinCleanupJobDefinition = new SPRecycleBinCleanupJobDefinition("job-recycle-bin-cleanup", webApplication);
			sPRecycleBinCleanupJobDefinition.Schedule = SPSchedule.FromString("daily at 00:00:00");
			sPRecycleBinCleanupJobDefinition.Update();
		}
		else
		{
			SPRecycleBinCleanupJobDefinition sPRecycleBinCleanupJobDefinition2 = webApplication.JobDefinitions.GetValue(typeof(SPRecycleBinCleanupJobDefinition), "job-recycle-bin-cleanup") as SPRecycleBinCleanupJobDefinition;
			if (sPRecycleBinCleanupJobDefinition2 != null)
			{
				sPRecycleBinCleanupJobDefinition2.RefreshScheduleOverride();
			}
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPActivitiesAutoCleanJobDefinition), "job-activities-autoclean") == null)
		{
			SPActivitiesAutoCleanJobDefinition sPActivitiesAutoCleanJobDefinition = new SPActivitiesAutoCleanJobDefinition("job-activities-autoclean", webApplication);
			sPActivitiesAutoCleanJobDefinition.Schedule = SPSchedule.FromString("weekly at sat 05:00:00");
			sPActivitiesAutoCleanJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPWorkflowAutoCleanJobDefinition), "job-workflow-autoclean") == null)
		{
			SPWorkflowAutoCleanJobDefinition sPWorkflowAutoCleanJobDefinition = new SPWorkflowAutoCleanJobDefinition("job-workflow-autoclean", webApplication);
			sPWorkflowAutoCleanJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
			sPWorkflowAutoCleanJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPWorkflowFailOverJobDefinition), "job-workflow-failover") == null)
		{
			SPWorkflowFailOverJobDefinition sPWorkflowFailOverJobDefinition = new SPWorkflowFailOverJobDefinition("job-workflow-failover", webApplication);
			sPWorkflowFailOverJobDefinition.Schedule = SPSchedule.FromString("every 15 minutes between 0 and 59");
			sPWorkflowFailOverJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPWorkflowJobDefinition), "job-workflow") != null)
		{
			SPJobDefinition sPJobDefinition = (SPJobDefinition)webApplication.JobDefinitions.GetValue(typeof(SPWorkflowJobDefinition), "job-workflow");
			sPJobDefinition.Delete();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPSiteInfoJobDefinition), "job-siteinfo") == null)
		{
			SPSiteInfoJobDefinition sPSiteInfoJobDefinition = new SPSiteInfoJobDefinition("job-siteinfo", webApplication);
			sPSiteInfoJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
			sPSiteInfoJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPWebInfoJobDefinition), "job-webinfo") == null)
		{
			SPWebInfoJobDefinition sPWebInfoJobDefinition = new SPWebInfoJobDefinition("job-webinfo", webApplication);
			sPWebInfoJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
			sPWebInfoJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPSiteDeletionJobDefinition), "job-site-deletion") == null)
		{
			SPSiteDeletionJobDefinition sPSiteDeletionJobDefinition = new SPSiteDeletionJobDefinition("job-site-deletion", webApplication);
			sPSiteDeletionJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			sPSiteDeletionJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPFixSiteStorageMetricsJobDefinition), "job-fix-site-storage-metrics") == null)
		{
			SPFixSiteStorageMetricsJobDefinition sPFixSiteStorageMetricsJobDefinition = new SPFixSiteStorageMetricsJobDefinition("job-fix-site-storage-metrics", webApplication);
			sPFixSiteStorageMetricsJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			sPFixSiteStorageMetricsJobDefinition.FetchLimit = 25L;
			sPFixSiteStorageMetricsJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPRecalculateThicketsJobDefinition), "job-recalc-thickets") == null)
		{
			SPRecalculateThicketsJobDefinition sPRecalculateThicketsJobDefinition = new SPRecalculateThicketsJobDefinition("job-recalc-thickets", webApplication);
			sPRecalculateThicketsJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
			sPRecalculateThicketsJobDefinition.FetchLimit = 25L;
			sPRecalculateThicketsJobDefinition.Update();
		}
		else
		{
			SPRecalculateThicketsJobDefinition sPRecalculateThicketsJobDefinition2 = webApplication.JobDefinitions.GetValue(typeof(SPRecalculateThicketsJobDefinition), "job-recalc-thickets") as SPRecalculateThicketsJobDefinition;
			if (sPRecalculateThicketsJobDefinition2 != null)
			{
				sPRecalculateThicketsJobDefinition2.RefreshScheduleOverride();
			}
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPRepairThicketsJobDefinition), "job-repair-thickets") == null)
		{
			SPRepairThicketsJobDefinition sPRepairThicketsJobDefinition = new SPRepairThicketsJobDefinition("job-repair-thickets", webApplication);
			sPRepairThicketsJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
			sPRepairThicketsJobDefinition.FetchLimit = 100000L;
			sPRepairThicketsJobDefinition.Update();
		}
		else
		{
			SPRepairThicketsJobDefinition sPRepairThicketsJobDefinition2 = webApplication.JobDefinitions.GetValue(typeof(SPRepairThicketsJobDefinition), "job-repair-thickets") as SPRepairThicketsJobDefinition;
			if (sPRepairThicketsJobDefinition2 != null)
			{
				sPRepairThicketsJobDefinition2.RefreshScheduleOverride();
			}
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPBulkOperationDetectionJobDefinition), "job-bulk-operation-detection") == null)
		{
			SPBulkOperationDetectionJobDefinition sPBulkOperationDetectionJobDefinition = new SPBulkOperationDetectionJobDefinition("job-bulk-operation-detection", webApplication);
			sPBulkOperationDetectionJobDefinition.Schedule = SPSchedule.FromString("every 15 minutes between 0 and 59");
			sPBulkOperationDetectionJobDefinition.IsDisabled = true;
			sPBulkOperationDetectionJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPRepairSiteJobDefinition), "job-repair-site") == null)
		{
			SPRepairSiteJobDefinition sPRepairSiteJobDefinition = new SPRepairSiteJobDefinition("job-repair-site", webApplication);
			sPRepairSiteJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
			sPRepairSiteJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPCleanupLimitedPermsJobDefinition), "job-cleanup-limited-perms") == null)
		{
			SPCleanupLimitedPermsJobDefinition sPCleanupLimitedPermsJobDefinition = new SPCleanupLimitedPermsJobDefinition("job-cleanup-limited-perms", webApplication);
			sPCleanupLimitedPermsJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
			sPCleanupLimitedPermsJobDefinition.FetchLimit = 5000L;
			sPCleanupLimitedPermsJobDefinition.Update();
		}
		else
		{
			SPCleanupLimitedPermsJobDefinition sPCleanupLimitedPermsJobDefinition2 = webApplication.JobDefinitions.GetValue(typeof(SPCleanupLimitedPermsJobDefinition), "job-cleanup-limited-perms") as SPCleanupLimitedPermsJobDefinition;
			if (sPCleanupLimitedPermsJobDefinition2 != null)
			{
				sPCleanupLimitedPermsJobDefinition2.RefreshScheduleOverride();
			}
		}
		IEnumerable<string> jobNames = SPMultiInstanceJobDBSelector<SPAntivirusScanningChangeJob>.GetJobNames("job-antivirus-scanchange", 1);
		foreach (string item in jobNames)
		{
			if (webApplication.JobDefinitions.GetValue<SPAntivirusScanningChangeJob>(item) == null)
			{
				SPAntivirusScanningChangeJob sPAntivirusScanningChangeJob = new SPAntivirusScanningChangeJob(item, webApplication);
				sPAntivirusScanningChangeJob.Schedule = SPSchedule.FromString("hourly between 0 and 59");
				sPAntivirusScanningChangeJob.IsDisabled = true;
				sPAntivirusScanningChangeJob.Update();
			}
		}
		if (webApplication.JobDefinitions.GetValue<SPAntivirusScanningFullJob>("job-antivirus-scanfull") == null)
		{
			SPAntivirusScanningFullJob sPAntivirusScanningFullJob = new SPAntivirusScanningFullJob("job-antivirus-scanfull", webApplication);
			sPAntivirusScanningFullJob.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			sPAntivirusScanningFullJob.IsDisabled = true;
			sPAntivirusScanningFullJob.Update();
		}
		if (webApplication.JobDefinitions.GetValue<SPCompressionScanningFullJob>("job-compression-scanfull") == null)
		{
			SPCompressionScanningFullJob sPCompressionScanningFullJob = new SPCompressionScanningFullJob("job-compression-scanfull", webApplication);
			sPCompressionScanningFullJob.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			sPCompressionScanningFullJob.IsDisabled = true;
			sPCompressionScanningFullJob.Update();
		}
		if (webApplication.JobDefinitions.GetValue<SPHighVolumeWriteAntivirusIncJob>("job-antivirus-hvscanchange") == null)
		{
			SPHighVolumeWriteAntivirusIncJob sPHighVolumeWriteAntivirusIncJob = new SPHighVolumeWriteAntivirusIncJob("job-antivirus-hvscanchange", webApplication);
			sPHighVolumeWriteAntivirusIncJob.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			sPHighVolumeWriteAntivirusIncJob.IsDisabled = true;
			sPHighVolumeWriteAntivirusIncJob.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPAuditLogTrimmingJobDefinition), "job-audit-log-trimming") == null)
		{
			SPAuditLogTrimmingJobDefinition sPAuditLogTrimmingJobDefinition = new SPAuditLogTrimmingJobDefinition("job-audit-log-trimming", webApplication);
			sPAuditLogTrimmingJobDefinition.Schedule = SPSchedule.FromString("monthly at 31 02:00:00");
			sPAuditLogTrimmingJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPSolutionResourceUsageLogJobDefinition), "job-solution-resource-usage-log") == null)
		{
			SPSolutionResourceUsageLogJobDefinition sPSolutionResourceUsageLogJobDefinition = new SPSolutionResourceUsageLogJobDefinition("job-solution-resource-usage-log", webApplication);
			sPSolutionResourceUsageLogJobDefinition.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
			sPSolutionResourceUsageLogJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPSolutionResourceUsageUpdateJobDefinition), "job-solution-resource-usage-update") == null)
		{
			SPSolutionResourceUsageUpdateJobDefinition sPSolutionResourceUsageUpdateJobDefinition = new SPSolutionResourceUsageUpdateJobDefinition("job-solution-resource-usage-update", webApplication);
			sPSolutionResourceUsageUpdateJobDefinition.Schedule = SPSchedule.FromString("every 15 minutes between 0 and 59");
			sPSolutionResourceUsageUpdateJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPSolutionDailyResourceUsageJobDefinition), "job-solution-daily-resource-usage") == null)
		{
			SPSolutionDailyResourceUsageJobDefinition sPSolutionDailyResourceUsageJobDefinition = new SPSolutionDailyResourceUsageJobDefinition("job-solution-daily-resource-usage", webApplication);
			sPSolutionDailyResourceUsageJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
			sPSolutionDailyResourceUsageJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPUpgradeWorkItemJobDefinition), "job-upgrade-workitems") == null)
		{
			SPUpgradeWorkItemJobDefinition sPUpgradeWorkItemJobDefinition = new SPUpgradeWorkItemJobDefinition(webApplication);
			sPUpgradeWorkItemJobDefinition.Schedule = SPSchedule.FromString("daily between 22:30:00 and 23:00:00");
			sPUpgradeWorkItemJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPFileFragmentsTableCleanupJobDefinition), "job-filefragments-cleanup") == null)
		{
			SPFileFragmentsTableCleanupJobDefinition sPFileFragmentsTableCleanupJobDefinition = new SPFileFragmentsTableCleanupJobDefinition("job-filefragments-cleanup", webApplication);
			sPFileFragmentsTableCleanupJobDefinition.FetchLimit = 1000L;
			sPFileFragmentsTableCleanupJobDefinition.Schedule = SPSchedule.FromString("every 15 minutes between 0 and 59");
			sPFileFragmentsTableCleanupJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPStorageMetricsProcessingJobDefinition), "job-storage-metrics-processing") == null)
		{
			SPStorageMetricsProcessingJobDefinition sPStorageMetricsProcessingJobDefinition = new SPStorageMetricsProcessingJobDefinition("job-storage-metrics-processing", webApplication);
			sPStorageMetricsProcessingJobDefinition.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
			sPStorageMetricsProcessingJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPDeleteUpgradeEvalSiteJobDefinition), "job-delete-upgrade-eval-sites") == null)
		{
			SPDeleteUpgradeEvalSiteJobDefinition sPDeleteUpgradeEvalSiteJobDefinition = new SPDeleteUpgradeEvalSiteJobDefinition("job-delete-upgrade-eval-sites", webApplication);
			sPDeleteUpgradeEvalSiteJobDefinition.Schedule = SPSchedule.FromString("daily between 1:00:00 and 1:30:00");
			sPDeleteUpgradeEvalSiteJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPUpgradeSiteCollectionJobDefinition), "job-upgrade-sites") == null)
		{
			SPUpgradeSiteCollectionJobDefinition sPUpgradeSiteCollectionJobDefinition = new SPUpgradeSiteCollectionJobDefinition("job-upgrade-sites", 10, webApplication);
			sPUpgradeSiteCollectionJobDefinition.Schedule = SPSchedule.FromString("every 10 minutes between 0 and 59");
			sPUpgradeSiteCollectionJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPUpgradeSiteCollectionJobDefinition), "job-upgrade-sites-normal") == null)
		{
			SPUpgradeSiteCollectionJobDefinition sPUpgradeSiteCollectionJobDefinition2 = new SPUpgradeSiteCollectionJobDefinition("job-upgrade-sites-normal", 127, webApplication);
			sPUpgradeSiteCollectionJobDefinition2.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			sPUpgradeSiteCollectionJobDefinition2.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPUpgradeSiteCollectionJobDefinition), "job-upgrade-sites-all") == null)
		{
			SPUpgradeSiteCollectionJobDefinition sPUpgradeSiteCollectionJobDefinition3 = new SPUpgradeSiteCollectionJobDefinition("job-upgrade-sites-all", byte.MaxValue, webApplication);
			sPUpgradeSiteCollectionJobDefinition3.Schedule = SPSchedule.FromString("daily between 00:00:00 and 02:00:00");
			sPUpgradeSiteCollectionJobDefinition3.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPOverQuotaNotificationJobDefinition), "job-quota-dailymessage") == null)
		{
			SPOverQuotaNotificationJobDefinition sPOverQuotaNotificationJobDefinition = new SPOverQuotaNotificationJobDefinition("job-quota-dailymessage", webApplication);
			sPOverQuotaNotificationJobDefinition.Schedule = SPSchedule.FromString("daily between 00:00:00 and 00:30:00");
			sPOverQuotaNotificationJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPOverQuotaSingleMessageJobDefinition), "job-quota-singlemessage") == null)
		{
			SPOverQuotaSingleMessageJobDefinition sPOverQuotaSingleMessageJobDefinition = new SPOverQuotaSingleMessageJobDefinition("job-quota-singlemessage", webApplication);
			sPOverQuotaSingleMessageJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			sPOverQuotaSingleMessageJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPContentDatabaseManageAutoIndexesForLargeListsJobDefinition), "job-list-automatic-index-management") == null)
		{
			SPContentDatabaseManageAutoIndexesForLargeListsJobDefinition sPContentDatabaseManageAutoIndexesForLargeListsJobDefinition = new SPContentDatabaseManageAutoIndexesForLargeListsJobDefinition("job-list-automatic-index-management", webApplication);
			sPContentDatabaseManageAutoIndexesForLargeListsJobDefinition.Schedule = SPSchedule.FromString("daily between 00:00:00 and 00:30:00");
			sPContentDatabaseManageAutoIndexesForLargeListsJobDefinition.Update();
		}
		if (SPGlobal.IsSPO)
		{
			if (webApplication.JobDefinitions.GetValue(typeof(SPValidateABSDocStreams), "job-validate-docstreams-abs") == null)
			{
				SPValidateABSDocStreams sPValidateABSDocStreams = new SPValidateABSDocStreams("job-validate-docstreams-abs", webApplication);
				sPValidateABSDocStreams.FetchLimit = 100L;
				sPValidateABSDocStreams.JobRunTime = 240;
				sPValidateABSDocStreams.IsDisabled = false;
				sPValidateABSDocStreams.Schedule = SPSchedule.FromString("every 20 minutes between 0 and 59");
				sPValidateABSDocStreams.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPOnboardTenantForBringYourOwnKeyJobDefinition), "job-byok-onboard-tenant") == null)
			{
				SPOnboardTenantForBringYourOwnKeyJobDefinition sPOnboardTenantForBringYourOwnKeyJobDefinition = new SPOnboardTenantForBringYourOwnKeyJobDefinition("job-byok-onboard-tenant", webApplication);
				sPOnboardTenantForBringYourOwnKeyJobDefinition.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
				sPOnboardTenantForBringYourOwnKeyJobDefinition.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPOnboardSiteForBringYourOwnKeyJobDefinition), "job-byok-onboard-site") == null)
			{
				SPOnboardSiteForBringYourOwnKeyJobDefinition sPOnboardSiteForBringYourOwnKeyJobDefinition = new SPOnboardSiteForBringYourOwnKeyJobDefinition("job-byok-onboard-site", webApplication);
				sPOnboardSiteForBringYourOwnKeyJobDefinition.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
				sPOnboardSiteForBringYourOwnKeyJobDefinition.Update();
			}
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPSiteMasterInvalidationJobDefinition), "job-site-master-invalidation") == null)
		{
			SPSiteMasterInvalidationJobDefinition sPSiteMasterInvalidationJobDefinition = new SPSiteMasterInvalidationJobDefinition("job-site-master-invalidation", webApplication);
			sPSiteMasterInvalidationJobDefinition.JobRunTime = 480;
			sPSiteMasterInvalidationJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			sPSiteMasterInvalidationJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPFilePostProcessorJob), "job-file-post-processor") == null)
		{
			SPFilePostProcessorJob sPFilePostProcessorJob = new SPFilePostProcessorJob("job-file-post-processor", webApplication);
			sPFilePostProcessorJob.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
			sPFilePostProcessorJob.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPDeferredAclApplicationJobDefinition), "job-deferred-acl-application") == null)
		{
			SPDeferredAclApplicationJobDefinition sPDeferredAclApplicationJobDefinition = new SPDeferredAclApplicationJobDefinition("job-deferred-acl-application", webApplication);
			sPDeferredAclApplicationJobDefinition.FetchLimit = 1000L;
			sPDeferredAclApplicationJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes");
			sPDeferredAclApplicationJobDefinition.Update();
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPIdentityColumnMaintenanceJobDefinition), "job-identity-column-maintenance") == null)
		{
			SPIdentityColumnMaintenanceJobDefinition sPIdentityColumnMaintenanceJobDefinition = new SPIdentityColumnMaintenanceJobDefinition("job-identity-column-maintenance", webApplication);
			sPIdentityColumnMaintenanceJobDefinition.Schedule = SPSchedule.FromString("weekly at sat 05:00:00");
			sPIdentityColumnMaintenanceJobDefinition.Update();
		}
		if (SPGlobal.IsSPO && webApplication.JobDefinitions.GetValue(typeof(SPAverageResourceUtilizationLog), "job-collect-qds-utilization") == null)
		{
			SPAverageResourceUtilizationLog sPAverageResourceUtilizationLog = new SPAverageResourceUtilizationLog("job-collect-qds-utilization", webApplication);
			sPAverageResourceUtilizationLog.JobRunTime = 480;
			sPAverageResourceUtilizationLog.IsDisabled = false;
			sPAverageResourceUtilizationLog.Schedule = SPSchedule.FromString("hourly between 0 and 59");
			sPAverageResourceUtilizationLog.Update();
		}
		if (!SPKillSwitch.IsActivated(m_GetManifestKillSwitch, "9/1/2016", "Only create the GetManifest Timer Job in DataCenter and not in any configs. This is to reduce traffic to the Manifest Service."))
		{
			if (SPGlobal.IsSPO)
			{
				string value = webApplication.Farm.InitializationSettings.GetValue<string>("Deployment_TargetEnvironment");
				if (!string.IsNullOrEmpty(value) && value.Equals("DataCenter", StringComparison.OrdinalIgnoreCase) && webApplication.JobDefinitions.GetValue(typeof(SPGetManifestsJobDefinition), "job-get-manifests") == null)
				{
					SPGetManifestsJobDefinition sPGetManifestsJobDefinition = new SPGetManifestsJobDefinition("job-get-manifests");
					sPGetManifestsJobDefinition.Update(ensure: true);
				}
			}
		}
		else if (webApplication.JobDefinitions.GetValue(typeof(SPGetManifestsJobDefinition), "job-get-manifests") == null)
		{
			SPGetManifestsJobDefinition sPGetManifestsJobDefinition2 = new SPGetManifestsJobDefinition("job-get-manifests");
			sPGetManifestsJobDefinition2.Update(ensure: true);
		}
		SPWebhookProcessingJobDefinition sPWebhookProcessingJobDefinition = webApplication.JobDefinitions.GetValue(typeof(SPWebhookProcessingJobDefinition), "webhook-processing") as SPWebhookProcessingJobDefinition;
		if (sPWebhookProcessingJobDefinition == null)
		{
			sPWebhookProcessingJobDefinition = new SPWebhookProcessingJobDefinition("webhook-processing", webApplication);
			sPWebhookProcessingJobDefinition.IsDisabled = false;
			if (!SPKillSwitch.IsActivated(IncreaseWebhookProcessingJobFrequencyKillSwitch, "02/15/2017", "Increases the frequency of the webhook processing timer job to 1 minute."))
			{
				sPWebhookProcessingJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
			}
			else
			{
				sPWebhookProcessingJobDefinition.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
			}
			sPWebhookProcessingJobDefinition.Update();
		}
		else if (!SPKillSwitch.IsActivated(IncreaseWebhookProcessingJobFrequencyKillSwitch, "02/15/2017", "Increases the frequency of the webhook processing timer job to 1 minute.") && sPWebhookProcessingJobDefinition.Schedule != SPSchedule.FromString("every 1 minutes between 0 and 59"))
		{
			sPWebhookProcessingJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
			sPWebhookProcessingJobDefinition.Update(ensure: true);
			ULS.SendTraceTag(21804317u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Succeeded increasing the frequency of the webhook processing timer job to 1 minute.");
		}
		if (webApplication.JobDefinitions.GetValue(typeof(SPAppInstallationQueueJobDefinition), "job-app-install-queue") == null)
		{
			SPAppInstallationQueueJobDefinition sPAppInstallationQueueJobDefinition = new SPAppInstallationQueueJobDefinition("job-app-install-queue", webApplication);
			sPAppInstallationQueueJobDefinition.IsDisabled = false;
			sPAppInstallationQueueJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes");
			sPAppInstallationQueueJobDefinition.Update();
		}
		SPJobDefinition sPJobDefinition2 = webApplication.JobDefinitions.GetValue(typeof(SPAsyncFeatureActivationJobDefinition), "job-async-feature-activation") as SPJobDefinition;
		if (sPJobDefinition2 == null || sPJobDefinition2.LockType != SPAsyncFeatureActivationJobDefinition.JobLockType)
		{
			if (sPJobDefinition2 != null)
			{
				sPJobDefinition2.Delete();
			}
			SPAsyncFeatureActivationJobDefinition sPAsyncFeatureActivationJobDefinition = new SPAsyncFeatureActivationJobDefinition("job-async-feature-activation", webApplication);
			sPAsyncFeatureActivationJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
			sPAsyncFeatureActivationJobDefinition.Update();
		}
		sPJobDefinition2 = webApplication.JobDefinitions.GetValue(typeof(SPAsyncFeatureActivationJobDefinition2), "job-async-feature-activation2") as SPJobDefinition;
		if (sPJobDefinition2 == null || sPJobDefinition2.LockType != SPAsyncFeatureActivationJobDefinition.JobLockType)
		{
			if (sPJobDefinition2 != null)
			{
				sPJobDefinition2.Delete();
			}
			SPAsyncFeatureActivationJobDefinition2 sPAsyncFeatureActivationJobDefinition2 = new SPAsyncFeatureActivationJobDefinition2("job-async-feature-activation2", webApplication);
			sPAsyncFeatureActivationJobDefinition2.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
			sPAsyncFeatureActivationJobDefinition2.Update();
		}
		if (!SPKillSwitch.IsActivated(SPField.s_guidGradualIndex, "11/1/2017", "SNAP_GradualIndexTimerJob") && webApplication.JobDefinitions.GetValue(typeof(SPGradualIndexJobDefinition), SPGradualIndexJobDefinition.DefaultName) == null)
		{
			SPGradualIndexJobDefinition sPGradualIndexJobDefinition = new SPGradualIndexJobDefinition(SPGradualIndexJobDefinition.DefaultName, webApplication);
			string recurrenceValue2 = string.Format(CultureInfo.InvariantCulture, "every {0} minutes between 0 and 59", new object[1] { SPGradualIndexJobDefinition.DefaultIntervalInMinutes });
			sPGradualIndexJobDefinition.Schedule = SPSchedule.FromString(recurrenceValue2);
			sPGradualIndexJobDefinition.Update();
		}
		if (SPGlobal.IsSPO)
		{
			if (webApplication.JobDefinitions.GetValue(typeof(SPCreateUpgradeEvalSitesJobDefintion), "job-create-upgrade-eval-sites") == null)
			{
				SPCreateUpgradeEvalSitesJobDefintion sPCreateUpgradeEvalSitesJobDefintion = new SPCreateUpgradeEvalSitesJobDefintion("job-create-upgrade-eval-sites", webApplication);
				sPCreateUpgradeEvalSitesJobDefintion.Schedule = SPSchedule.FromString("daily between 1:00:00 and 1:30:00");
				sPCreateUpgradeEvalSitesJobDefintion.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPScheduleSiteCollectionUpgradeJobDefinition), "job-schedule-site-upgrade") == null)
			{
				SPScheduleSiteCollectionUpgradeJobDefinition sPScheduleSiteCollectionUpgradeJobDefinition = new SPScheduleSiteCollectionUpgradeJobDefinition("job-schedule-site-upgrade", webApplication);
				sPScheduleSiteCollectionUpgradeJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 23:59:00");
				sPScheduleSiteCollectionUpgradeJobDefinition.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPContentDatabasePostRegisterFixupJobDefinition), "job-post-register-fixup-contentdbs") == null)
			{
				SPContentDatabasePostRegisterFixupJobDefinition sPContentDatabasePostRegisterFixupJobDefinition = new SPContentDatabasePostRegisterFixupJobDefinition("job-post-register-fixup-contentdbs", webApplication);
				sPContentDatabasePostRegisterFixupJobDefinition.Schedule = SPSchedule.FromString("every 15 minutes between 0 and 59");
				sPContentDatabasePostRegisterFixupJobDefinition.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPQuotaRecalcJobDefinition), "job-quota-storageRecalc") == null)
			{
				SPQuotaRecalcJobDefinition sPQuotaRecalcJobDefinition = new SPQuotaRecalcJobDefinition("job-quota-storageRecalc", webApplication);
				sPQuotaRecalcJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
				sPQuotaRecalcJobDefinition.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPQuotaSubscriptionNotificationJobDefinition), "job-quota-subscription-notification") == null)
			{
				SPQuotaSubscriptionNotificationJobDefinition sPQuotaSubscriptionNotificationJobDefinition = new SPQuotaSubscriptionNotificationJobDefinition("job-quota-subscription-notification", webApplication);
				sPQuotaSubscriptionNotificationJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
				sPQuotaSubscriptionNotificationJobDefinition.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPQuotaCacheResetJobDefinition), "job-quota-cachereset") == null)
			{
				SPQuotaCacheResetJobDefinition sPQuotaCacheResetJobDefinition = new SPQuotaCacheResetJobDefinition("job-quota-cachereset", webApplication);
				sPQuotaCacheResetJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes");
				sPQuotaCacheResetJobDefinition.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPRequestMoreQuotaJobDefinition), "job-quota-requestmore") == null)
			{
				SPRequestMoreQuotaJobDefinition sPRequestMoreQuotaJobDefinition = new SPRequestMoreQuotaJobDefinition("job-quota-requestmore", webApplication);
				sPRequestMoreQuotaJobDefinition.Schedule = SPSchedule.FromString("every 30 minutes");
				sPRequestMoreQuotaJobDefinition.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPMigrationJobDefinition), "job-migration") == null)
			{
				SPMigrationJobDefinition sPMigrationJobDefinition = new SPMigrationJobDefinition("job-migration", webApplication);
				sPMigrationJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
				sPMigrationJobDefinition.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPMigrationXSiteJobDefinition), "job-migration") == null)
			{
				SPMigrationXSiteJobDefinition sPMigrationXSiteJobDefinition = new SPMigrationXSiteJobDefinition("job-migration", webApplication);
				sPMigrationXSiteJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
				sPMigrationXSiteJobDefinition.Update();
			}
			UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "AccessServicesGeoDrTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesGeoDrTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPService) }, new object[1] { webApplication.Farm.TimerService });
			UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "AccessServicesDatabaseServerCapacityUpdateTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesDatabaseServerCapacityUpdateTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPService) }, new object[1] { webApplication.Farm.TimerService });
			UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "AccessServicesDatabaseStorageCleanupTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesDatabaseStorageCleanupTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPService) }, new object[1] { webApplication.Farm.TimerService });
			UpdateJobByReflection(webApplication.JobDefinitions, "AccessServicesColdStorageTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesColdStorageTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication });
			UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "AccessServicesAppDetailsTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesAppDetailsTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPService) }, new object[1] { webApplication.Farm.TimerService });
			UpdateJobByReflection(webApplication.JobDefinitions, "AccessServicesOrphanAppDetectionTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesOrphanAppDetectionTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication });
			UpdateJobByReflection(webApplication.JobDefinitions, "AccessServicesPackageAppTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesPackageAppTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication });
			UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "AccessServicesDatabaseCreationTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesDatabaseCreationTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPService) }, new object[1] { webApplication.Farm.TimerService });
			UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "RefreshCachedGridManagerItems", "Microsoft.Online.SharePoint.Common.GridManagerSyncTimerJob, Microsoft.Online.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPService) }, new object[1] { webApplication.Farm.TimerService }, "hourly between 0 and 59");
			string text = "job-cdnhealth";
			UpdateJobByReflection(webApplication.JobDefinitions, text, "Microsoft.Online.SharePoint.Common.CdnHealthJobDefinition, Microsoft.Online.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[2]
			{
				typeof(string),
				typeof(SPWebApplication)
			}, new object[2] { text, webApplication }, "every 5 minutes between 0 and 59");
			UpdateJobByReflection(webApplication.JobDefinitions, "import-profile-properties-job", "Microsoft.Office.Server.ImportProfileProperties.SPImportProfilePropertiesJobDefinition, Microsoft.Office.Server.ImportProfileProperties, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication }, "every 5 minutes between 0 and 59");
			UpdateJobByReflection(webApplication.JobDefinitions, "AccessServicesTenantAppMoveTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesTenantAppMoveTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication });
			UpdateJobByReflection(webApplication.JobDefinitions, "AccessServicesTenantMoveTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesTenantMoveTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication });
			UpdateJobByReflection(webApplication.JobDefinitions, "AccessServicesTenantMoveCleanupStorageTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesTenantMoveCleanupStorageTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication });
			UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "AccessServicesTenantAppMoveWorkitemUpdateTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesTenantAppMoveWorkitemUpdateTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPService) }, new object[1] { webApplication.Farm.TimerService });
			UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "AccessServicesTenantMoveTelemetryTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesTenantMoveTelemetryTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPService) }, new object[1] { webApplication.Farm.TimerService });
			string text2 = "job-check-dbautosplit";
			UpdateJobByReflection(webApplication.JobDefinitions, text2, "Microsoft.Online.SharePoint.Common.SharePoint.timerjobs.SPContentDatabaseAutoSplitTimer, Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[2]
			{
				typeof(string),
				typeof(SPWebApplication)
			}, new object[2] { text2, webApplication }, "daily between 10:00:00 and 16:00:00");
			string text3 = "job-spsearch-datacleanup";
			UpdateJobByReflection(webApplication.JobDefinitions, text3, "Microsoft.Online.SharePoint.Common.SharePoint.timerjobs.SPSearchDataCleanupJobDefinition, Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[2]
			{
				typeof(string),
				typeof(SPWebApplication)
			}, new object[2] { text3, webApplication }, "daily between 02:00:00 and 03:00:00");
			string text4 = "job-spsearch-completenesscheck";
			UpdateJobByReflection(webApplication.JobDefinitions, text4, "Microsoft.Online.SharePoint.Common.SharePoint.timerjobs.SPSearchCompletenessCheckJobDefinition, Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[2]
			{
				typeof(string),
				typeof(SPWebApplication)
			}, new object[2] { text4, webApplication }, "daily between 00:00:00 and 03:00:00");
			string text5 = "job-spsearch-fastchangingdocuments";
			UpdateJobByReflection(webApplication.JobDefinitions, text5, "Microsoft.Online.SharePoint.Common.SharePoint.timerjobs.SPSearchDetectFastChangingDocumentsJobDefinition, Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[2]
			{
				typeof(string),
				typeof(SPWebApplication)
			}, new object[2] { text5, webApplication }, "hourly between 0 and 59");
			string text6 = "Microsoft.Online.SharePoint.Sync.SyncToADTimerJob, Microsoft.Online.SharePoint.SyncTimerJob, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
			Type type = Type.GetType(text6);
			if (type == null)
			{
				string strMessage = string.Format(CultureInfo.InvariantCulture, "Failed to get type \"{0}\"", new object[1] { text6 });
				throw new SPException(strMessage);
			}
			MethodInfo method = type.GetMethod("CreateSyncToADTimerJobs");
			method.Invoke(null, new object[1] { webApplication });
			string value2 = webApplication.Farm.InitializationSettings.GetValue<string>("Deployment_TargetEnvironment");
			if (!string.IsNullOrEmpty(value2) && value2.Equals("DevBox", StringComparison.OrdinalIgnoreCase))
			{
				DisableTimerJobsInOneBox(webApplication.Farm);
			}
			string jobName = "job-AkamaiDnsUpdateTimerJob";
			string jobTypeName = "Microsoft.Online.SharePoint.Failover.DnsUpdateTimerJob, Microsoft.Online.SharePoint.Failover.DnsUpdateTimerJob, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
			UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, jobName, jobTypeName, new Type[1] { typeof(SPService) }, new object[1] { webApplication.Farm.TimerService }, "every 1 minutes between 0 and 59");
			UpdateJobByReflection(webApplication.JobDefinitions, "DarMaintenanceJob", "Microsoft.Office.CompliancePolicy.SharePoint.Internal.SPDarMaintenanceJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication }, "daily between 00:30:00 and 01:00:00");
			int num = 5;
			for (int i = 0; i < num; i++)
			{
				string text7 = "DarProcessingMuxJob" + ((i == 0) ? string.Empty : i.ToString(CultureInfo.InvariantCulture));
				UpdateJobByReflection(webApplication.JobDefinitions, text7, "Microsoft.Office.CompliancePolicy.SharePoint.Internal.DarProcessingMuxJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[2]
				{
					typeof(string),
					typeof(SPWebApplication)
				}, new object[2] { text7, webApplication }, "every 10 minutes between 0 and 59");
				text7 = "HiPriPolicyProcessingMuxJob" + ((i == 0) ? string.Empty : i.ToString(CultureInfo.InvariantCulture));
				UpdateJobByReflection(webApplication.JobDefinitions, text7, "Microsoft.Office.CompliancePolicy.SharePoint.Internal.HiPriPolicyProcessingMuxJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[2]
				{
					typeof(string),
					typeof(SPWebApplication)
				}, new object[2] { text7, webApplication }, "every 15 minutes between 0 and 59");
				text7 = "RetentionPolicyProcessingMuxJob" + ((i == 0) ? string.Empty : i.ToString(CultureInfo.InvariantCulture));
				UpdateJobByReflection(webApplication.JobDefinitions, text7, "Microsoft.Office.CompliancePolicy.SharePoint.Internal.ExpirationProcessingMuxJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[2]
				{
					typeof(string),
					typeof(SPWebApplication)
				}, new object[2] { text7, webApplication }, "daily between 01:00:00 and 02:00:00");
			}
			UpdateJobByReflection(webApplication.JobDefinitions, "HoldSnapshotJob", "Microsoft.Office.RecordsManagement.Internal.HoldSnapshotJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication }, "daily between 00:30:00 and 01:00:00");
			UpdateJobByReflection(webApplication.JobDefinitions, "HoldValidationJob", "Microsoft.Office.RecordsManagement.Internal.HoldValidationJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication }, "hourly between 0 and 59");
			UpdateJobByReflection(webApplication.JobDefinitions, "UpdateListRetentionJob", "Microsoft.Office.CompliancePolicy.SharePoint.Internal.UpdateListRetentionJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication }, "daily between 01:30:00 and 02:00:00");
			UpdateJobByReflection(webApplication.JobDefinitions, "GlobalHoldStampingJob", "Microsoft.Office.CompliancePolicy.SharePoint.Internal.GlobalHoldStampingJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication }, "daily between 23:00:00 and 23:30:00");
			UpdateJobByReflection(webApplication.JobDefinitions, "PolicyEventsPurgingJob", "Microsoft.Office.CompliancePolicy.SharePoint.Internal.PolicyEventPurgingJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication }, "daily between 23:00:00 and 23:30:00");
			if (webApplication.JobDefinitions.GetValue(typeof(SPComplianceResetTagJobDefinition), "job-untag-deletedcompliancetags") == null)
			{
				SPComplianceResetTagJobDefinition sPComplianceResetTagJobDefinition = new SPComplianceResetTagJobDefinition("job-untag-deletedcompliancetags", webApplication);
				sPComplianceResetTagJobDefinition.JobRunTime = 120;
				sPComplianceResetTagJobDefinition.IsDisabled = false;
				sPComplianceResetTagJobDefinition.Schedule = SPSchedule.FromString("daily between 00:30:00 and 01:00:00");
				sPComplianceResetTagJobDefinition.Update();
			}
			string text8 = "Microsoft.Office.Server.UserProfiles.PersonalSiteQuotaRefreshJob, Microsoft.Office.Server.UserProfiles, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
			string name = "ODBQuotaRefreshJob";
			string text9 = "PersonalSiteQuotaRefreshJob";
			sPJobDefinition2 = webApplication.Farm.TimerService.JobDefinitions.GetValue(Type.GetType(text8), name) as SPJobDefinition;
			if (sPJobDefinition2 != null)
			{
				sPJobDefinition2.Delete();
			}
			UpdateJobByReflection(webApplication.JobDefinitions, text9, text8, new Type[2]
			{
				typeof(string),
				typeof(SPWebApplication)
			}, new object[2] { text9, webApplication }, "hourly between 0 and 59");
			Type type2 = Type.GetType("Microsoft.Online.SharePoint.TenantWorkflowService, Microsoft.Online.SharePoint.Onboarding, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
			if (type2 == null)
			{
				throw new SPException("Failed to get job service type \"Microsoft.Online.SharePoint.TenantWorkflowService\"");
			}
			MethodInfo method2 = type2.GetMethod("CreateWorkflowJob", BindingFlags.Static | BindingFlags.Public);
			if (method2 == null)
			{
				throw new SPException("Failed to get service method \"Microsoft.Online.SharePoint.TenantWorkflowService.CreateWorkflowJob\"");
			}
			method2.Invoke(null, null);
			Type type3 = Type.GetType("Microsoft.Online.SharePoint.TenantPostProvWorkflowService, Microsoft.Online.SharePoint.Onboarding, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
			if (type3 == null)
			{
				throw new SPException("Failed to get job service type \"Microsoft.Online.SharePoint.TenantPostProvWorkflowService\"");
			}
			method2 = type3.GetMethod("CreatePostProvWorkflowJob", BindingFlags.Static | BindingFlags.Public);
			if (method2 == null)
			{
				throw new SPException("Failed to get service method \"Microsoft.Online.SharePoint.TenantPostProvWorkflowService.CreatePostProvWorkflowJob\"");
			}
			method2.Invoke(null, null);
			string text10 = "job-VerifyTenantConfiguredRoutingState";
			UpdateJobByReflection(webApplication.JobDefinitions, text10, "Microsoft.Online.SharePoint.Common.VerifyTenantConfiguredRoutingStateJob, Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[2]
			{
				typeof(string),
				typeof(SPWebApplication)
			}, new object[2] { text10, webApplication }, "hourly between 0 and 59");
			string text11 = "job-ConfigureTenantRoutingState";
			UpdateJobByReflection(webApplication.JobDefinitions, text11, "Microsoft.Online.SharePoint.Common.ConfigureTenantRoutingStateJob, Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[2]
			{
				typeof(string),
				typeof(SPWebApplication)
			}, new object[2] { text11, webApplication }, "hourly between 0 and 59");
			UpdateJobByReflection(webApplication.JobDefinitions, "UnifiedPolicyFileSyncJobDefinition", "Microsoft.Office.CompliancePolicy.SharePoint.Internal.UnifiedPolicyFileSyncJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication }, "every 5 minutes");
			UpdateJobByReflection(webApplication.JobDefinitions, "UnifiedPolicyFileSyncUrgentJobDefinition", "Microsoft.Office.CompliancePolicy.SharePoint.Internal.UnifiedPolicyFileSyncUrgentJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication }, "every 15 minutes");
		}
		if (SPGlobal.IsSPO)
		{
			UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "SCInsightsTimerJob", "Microsoft.Office.RecordsManagement.Internal.SCInsightsTimerJob, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPService) }, new object[1] { webApplication.Farm.TimerService }, "daily between 02:00:00 and 02:30:00");
			UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "ScheduledPrecannedInsightsQueries", "Microsoft.Office.RecordsManagement.Internal.ScheduledPrecannedInsightsQueries, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPService) }, new object[1] { webApplication.Farm.TimerService }, "daily between 02:30:00 and 03:00:00");
			UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "ScheduledComplianceTagActionInsightsJob", "Microsoft.Office.RecordsManagement.Internal.ScheduledComplianceTagActionInsightsJob, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPService) }, new object[1] { webApplication.Farm.TimerService }, "daily between 03:00:00 and 03:30:00");
			UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "ScheduledRetentionInsightsJob", "Microsoft.Office.RecordsManagement.Internal.ScheduledRetentionInsightsJob, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPService) }, new object[1] { webApplication.Farm.TimerService }, "daily between 03:30:00 and 04:00:00");
		}
		UpdateJobByReflection(webApplication.JobDefinitions, "AccessServicesExportToSharePointListTimerJob", "Microsoft.Office.Access.Services.Timers.AccessServicesExportToSharePointListTimerJob, Microsoft.Office.Access.Services.Moss, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[1] { typeof(SPWebApplication) }, new object[1] { webApplication });
		if (webApplication.JobDefinitions.GetValue(typeof(SPComplianceSyncDefaultTagWIJD), SPComplianceSyncDefaultTagWIJD.DefaultName) == null)
		{
			SPComplianceSyncDefaultTagWIJD sPComplianceSyncDefaultTagWIJD = new SPComplianceSyncDefaultTagWIJD(SPComplianceSyncDefaultTagWIJD.DefaultName, webApplication);
			sPComplianceSyncDefaultTagWIJD.IsDisabled = false;
			sPComplianceSyncDefaultTagWIJD.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
			sPComplianceSyncDefaultTagWIJD.Update();
		}
		SPMicroserviceWorkItemJobDefinition sPMicroserviceWorkItemJobDefinition = webApplication.JobDefinitions.GetValue(typeof(SPMicroserviceWorkItemJobDefinition), SPMicroserviceWorkItemJobDefinition.DefaultName) as SPMicroserviceWorkItemJobDefinition;
		if (sPMicroserviceWorkItemJobDefinition == null)
		{
			sPMicroserviceWorkItemJobDefinition = new SPMicroserviceWorkItemJobDefinition(webApplication);
			sPMicroserviceWorkItemJobDefinition.IsDisabled = false;
			if (!SPKillSwitch.IsActivated(MicroserviceTimerJobScheduleKillSwitch, "11/14/2017", "Run timer job every minute."))
			{
				sPMicroserviceWorkItemJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
			}
			else
			{
				sPMicroserviceWorkItemJobDefinition.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
			}
			sPMicroserviceWorkItemJobDefinition.Update(ensure: true);
		}
		else if (!SPKillSwitch.IsActivated(MicroserviceTimerJobScheduleKillSwitch, "11/14/2017", "Run timer job every minute.") && sPMicroserviceWorkItemJobDefinition.Schedule != SPSchedule.FromString("every 1 minutes between 0 and 59"))
		{
			sPMicroserviceWorkItemJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
			sPMicroserviceWorkItemJobDefinition.Update(ensure: true);
		}
	}

	private static void DeleteJobByReflection(SPJobDefinitionCollection jobDefinitions, string jobName, string jobTypeName)
	{
		Type type = Type.GetType(jobTypeName);
		if (type == null)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "Failed to get type \"{0}\"", new object[1] { jobTypeName });
			ULS.SendTraceTag(24159046u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, output);
			return;
		}
		SPPersistedObject value = jobDefinitions.GetValue(type, jobName);
		if (value != null)
		{
			value.Delete();
			ULS.SendTraceTag(24159047u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Delete {0} of type: {1} Successfully.", jobName, jobTypeName);
		}
	}

	internal static void UpdateJobByReflection(SPJobDefinitionCollection jobDefinitions, string jobName, string jobTypeName, Type[] ctorParamType, object[] ctorParam, string jobScheduleString = null)
	{
		Type type = Type.GetType(jobTypeName);
		if (type == null)
		{
			string strMessage = string.Format(CultureInfo.InvariantCulture, "Failed to get type \"{0}\"", new object[1] { jobTypeName });
			throw new SPException(strMessage);
		}
		if (jobDefinitions.GetValue(type, jobName) == null)
		{
			ConstructorInfo constructor = type.GetConstructor(ctorParamType);
			object obj = constructor.Invoke(ctorParam);
			if (jobScheduleString != null)
			{
				PropertyInfo property = type.GetProperty("Schedule");
				SPSchedule value = SPSchedule.FromString(jobScheduleString);
				property.SetValue(obj, value, null);
			}
			MethodInfo method = type.GetMethod("Update", new Type[0]);
			method.Invoke(obj, null);
		}
	}

	internal static void DisableTimerJobsInOneBox(SPFarm farm)
	{
		foreach (SPJobDefinition jobDefinition in farm.TimerService.JobDefinitions)
		{
			try
			{
				if (jobDefinition.DisplayName.IndexOf("SMART Monitor Job", StringComparison.OrdinalIgnoreCase) != -1 && !jobDefinition.IsDisabled)
				{
					jobDefinition.IsDisabled = true;
					jobDefinition.Update();
				}
			}
			catch (Exception ex)
			{
				string strMessage = string.Format(CultureInfo.InvariantCulture, "Exception occured during disabling job [{0}]. Exception={1}", new object[2] { jobDefinition.Name, ex });
				throw new SPException(strMessage);
			}
		}
	}

	private bool IsTimerServiceOnline(SPTimerServiceInstance timerServiceInstance)
	{
		try
		{
			if (timerServiceInstance.Status != SPObjectStatus.Online)
			{
				return false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35484800u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[CachedPartitioningBucketForBackEndServerAndDatabase.IsTimerServiceOnline] Failed to check if Timer Service is Online. Exception hit! [{0}]", ex.ToString());
			return false;
		}
		return true;
	}

	internal List<SPServer> GetBackEndServerListRunningOnFarm()
	{
		List<SPServer> list = new List<SPServer>();
		try
		{
			if (SPFarm.Local != null && SPFarm.Local.Servers != null && SPFarm.Local.Servers.Count > 0)
			{
				foreach (SPServer server in SPFarm.Local.Servers)
				{
					SPTimerServiceInstance sPTimerServiceInstance = null;
					if (server.ServiceInstances != null)
					{
						try
						{
							sPTimerServiceInstance = server.ServiceInstances.GetValue<SPTimerServiceInstance>();
						}
						catch
						{
						}
					}
					if (sPTimerServiceInstance != null && sPTimerServiceInstance.Status == SPObjectStatus.Online && sPTimerServiceInstance.AllowContentDatabaseJobs)
					{
						list.Add(server);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35484801u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.GetBackEndServerListRunningOnFarm] Exception hit! [{0}]", ex.ToString());
		}
		return list;
	}

	internal List<SPContentDatabase> GetContentDatabaseListRunningOnFarm()
	{
		List<SPContentDatabase> list = new List<SPContentDatabase>();
		try
		{
			foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
			{
				if (!(webApplication != null))
				{
					continue;
				}
				foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
				{
					list.Add(contentDatabase);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35484802u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.GetContentDatabaseListRunningOnFarm] Exception hit! [{0}]", ex.ToString());
		}
		return list;
	}
}
