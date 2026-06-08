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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AC7 RID: 2759
	[Guid("02BC7B96-F467-4687-A220-53EB98A40F1D")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPTimerService : SPWindowsService
	{
		// Token: 0x060074AE RID: 29870 RVA: 0x0035A554 File Offset: 0x00358754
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

		// Token: 0x060074AF RID: 29871 RVA: 0x0035A61C File Offset: 0x0035881C
		public SPTimerService()
		{
		}

		// Token: 0x170021D1 RID: 8657
		// (get) Token: 0x060074B0 RID: 29872 RVA: 0x0035A682 File Offset: 0x00358882
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("WssTimerServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x170021D2 RID: 8658
		// (get) Token: 0x060074B1 RID: 29873 RVA: 0x0035A694 File Offset: 0x00358894
		public override string Description
		{
			get
			{
				return SPResource.GetString("WssTimerServiceDescription", new object[0]);
			}
		}

		// Token: 0x170021D3 RID: 8659
		// (get) Token: 0x060074B2 RID: 29874 RVA: 0x0035A6A6 File Offset: 0x003588A6
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("WssTimerServiceDisplayName", new object[0]);
			}
		}

		// Token: 0x170021D4 RID: 8660
		// (get) Token: 0x060074B3 RID: 29875 RVA: 0x0035A6B8 File Offset: 0x003588B8
		public override bool SystemService
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170021D5 RID: 8661
		// (get) Token: 0x060074B4 RID: 29876 RVA: 0x0035A6BB File Offset: 0x003588BB
		// (set) Token: 0x060074B5 RID: 29877 RVA: 0x0035A6C8 File Offset: 0x003588C8
		[Obsolete("The InitialSweepSchedule setting is no longer used.", false)]
		public SPSchedule InitialSweepSchedule
		{
			get
			{
				return SPSchedule.FromString(this.m_InitialSweepSchedule);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				this.m_InitialSweepSchedule = value.ToString();
			}
		}

		// Token: 0x170021D6 RID: 8662
		// (get) Token: 0x060074B6 RID: 29878 RVA: 0x0035A6EC File Offset: 0x003588EC
		// (set) Token: 0x060074B7 RID: 29879 RVA: 0x0035A6FC File Offset: 0x003588FC
		public SPSchedule SweepSchedule
		{
			get
			{
				return SPSchedule.FromString(this.m_SweepSchedule);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				this.m_SweepSchedule = value.ToString();
			}
		}

		// Token: 0x170021D7 RID: 8663
		// (get) Token: 0x060074B8 RID: 29880 RVA: 0x0035A720 File Offset: 0x00358920
		// (set) Token: 0x060074B9 RID: 29881 RVA: 0x0035A730 File Offset: 0x00358930
		public SPSchedule LockRefreshSchedule
		{
			get
			{
				return SPSchedule.FromString(this.m_LockRefreshSchedule);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				this.m_LockRefreshSchedule = value.ToString();
			}
		}

		// Token: 0x170021D8 RID: 8664
		// (get) Token: 0x060074BA RID: 29882 RVA: 0x0035A754 File Offset: 0x00358954
		// (set) Token: 0x060074BB RID: 29883 RVA: 0x0035A75C File Offset: 0x0035895C
		public int LockTimeout
		{
			get
			{
				return this.m_LockTimeout;
			}
			set
			{
				this.m_LockTimeout = value;
			}
		}

		// Token: 0x170021D9 RID: 8665
		// (get) Token: 0x060074BC RID: 29884 RVA: 0x0035A765 File Offset: 0x00358965
		// (set) Token: 0x060074BD RID: 29885 RVA: 0x0035A76D File Offset: 0x0035896D
		public uint RecycleWarningMinutes
		{
			get
			{
				return this.m_recycleWarningMinutes;
			}
			set
			{
				this.m_recycleWarningMinutes = value;
			}
		}

		// Token: 0x170021DA RID: 8666
		// (get) Token: 0x060074BE RID: 29886 RVA: 0x0035A776 File Offset: 0x00358976
		// (set) Token: 0x060074BF RID: 29887 RVA: 0x0035A77E File Offset: 0x0035897E
		internal int DatabaseAndTimerJobPartitioningConstant
		{
			get
			{
				return this.m_DatabaseAndTimerJobPartitioningConstant;
			}
			set
			{
				this.m_DatabaseAndTimerJobPartitioningConstant = value;
			}
		}

		// Token: 0x170021DB RID: 8667
		// (get) Token: 0x060074C0 RID: 29888 RVA: 0x0035A787 File Offset: 0x00358987
		// (set) Token: 0x060074C1 RID: 29889 RVA: 0x0035A78F File Offset: 0x0035898F
		internal string ExclusionListForTimerJobToDatabasePartitioning
		{
			get
			{
				return this.m_ExclusionListForTimerJobToDatabasePartitioning;
			}
			set
			{
				this.m_ExclusionListForTimerJobToDatabasePartitioning = value;
			}
		}

		// Token: 0x170021DC RID: 8668
		// (get) Token: 0x060074C2 RID: 29890 RVA: 0x0035A798 File Offset: 0x00358998
		// (set) Token: 0x060074C3 RID: 29891 RVA: 0x0035A7A0 File Offset: 0x003589A0
		internal int DatabaseAndTimerJobPartitioningCacheDurationInMins
		{
			get
			{
				return this.m_DatabaseAndTimerJobPartitioningCacheDurationInMins;
			}
			set
			{
				this.m_DatabaseAndTimerJobPartitioningCacheDurationInMins = value;
			}
		}

		// Token: 0x170021DD RID: 8669
		// (get) Token: 0x060074C4 RID: 29892 RVA: 0x0035A7A9 File Offset: 0x003589A9
		internal CachedPartitioningBucketForBackEndServerAndDatabase CachedPartitioningBucketForBackEndServerAndDatabase
		{
			get
			{
				if (this.m_CachedPartitioningBucketForBackEndServerAndDatabase == null || this.m_CachedPartitioningBucketForBackEndServerAndDatabase.IsCacheExpired())
				{
					this.m_CachedPartitioningBucketForBackEndServerAndDatabase = new CachedPartitioningBucketForBackEndServerAndDatabase();
				}
				return this.m_CachedPartitioningBucketForBackEndServerAndDatabase;
			}
		}

		// Token: 0x060074C5 RID: 29893 RVA: 0x0035A7D4 File Offset: 0x003589D4
		public void EnsureDefaultJobs()
		{
			SPConfigurationRefreshJobDefinition spconfigurationRefreshJobDefinition = base.JobDefinitions.GetValue(typeof(SPConfigurationRefreshJobDefinition), "job-config-refresh") as SPConfigurationRefreshJobDefinition;
			if (spconfigurationRefreshJobDefinition == null)
			{
				new SPConfigurationRefreshJobDefinition("job-config-refresh", this)
				{
					Schedule = SPSchedule.FromString("every 15 seconds"),
					Flags = 10
				}.Update();
			}
			else if ((spconfigurationRefreshJobDefinition.Flags & 8) == 0)
			{
				spconfigurationRefreshJobDefinition.Flags |= 8;
				spconfigurationRefreshJobDefinition.Update();
			}
			SPConfigurationCollectionCacheRefreshJobDefinition spconfigurationCollectionCacheRefreshJobDefinition = base.JobDefinitions.GetValue(typeof(SPConfigurationCollectionCacheRefreshJobDefinition), "job-config-collection-cache-refresh") as SPConfigurationCollectionCacheRefreshJobDefinition;
			if (spconfigurationCollectionCacheRefreshJobDefinition == null)
			{
				new SPConfigurationCollectionCacheRefreshJobDefinition("job-config-collection-cache-refresh", this)
				{
					Schedule = SPSchedule.FromString("hourly between 0 and 59")
				}.Update();
			}
			SPConfigurationCollectionFullCacheRefreshJobDefinition spconfigurationCollectionFullCacheRefreshJobDefinition = base.JobDefinitions.GetValue(typeof(SPConfigurationCollectionFullCacheRefreshJobDefinition), "job-config-collection-full-cache-refresh") as SPConfigurationCollectionFullCacheRefreshJobDefinition;
			if (spconfigurationCollectionFullCacheRefreshJobDefinition == null)
			{
				new SPConfigurationCollectionFullCacheRefreshJobDefinition("job-config-collection-full-cache-refresh", this)
				{
					Schedule = SPSchedule.FromString("daily between 22:00 and 02:00")
				}.Update();
			}
			else
			{
				spconfigurationCollectionFullCacheRefreshJobDefinition.RefreshScheduleOverride();
			}
			if (base.JobDefinitions.GetValue(typeof(SPSiteLookupRefreshJobDefinition), "job-sitelookup-refresh") == null)
			{
				new SPSiteLookupRefreshJobDefinition("job-sitelookup-refresh", this)
				{
					Schedule = SPSchedule.FromString("every 10 minutes")
				}.Update();
			}
			if (base.JobDefinitions.GetValue(typeof(SPExtensionMapRefreshJobDefinition), "job-extensionmap-refresh") == null)
			{
				new SPExtensionMapRefreshJobDefinition("job-extensionmap-refresh", this)
				{
					Schedule = SPSchedule.FromString("every 10 minutes")
				}.Update();
			}
			if (base.JobDefinitions.GetValue(typeof(SPSqmTimerJobDefinition), "job-ceip-datacollection") == null)
			{
				new SPSqmTimerJobDefinition("job-ceip-datacollection", this)
				{
					Schedule = SPSchedule.FromString("daily between 04:31:00 and 04:33:00")
				}.Update();
			}
			SPDeleteJobHistoryJobDefinition spdeleteJobHistoryJobDefinition = base.JobDefinitions.GetValue(typeof(SPDeleteJobHistoryJobDefinition), "job-delete-job-history") as SPDeleteJobHistoryJobDefinition;
			if (spdeleteJobHistoryJobDefinition == null)
			{
				spdeleteJobHistoryJobDefinition = new SPDeleteJobHistoryJobDefinition("job-delete-job-history", this);
				if (SPGlobal.IsSPO)
				{
					spdeleteJobHistoryJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
				}
				else
				{
					spdeleteJobHistoryJobDefinition.TableRowCountThreshold = 0L;
					spdeleteJobHistoryJobDefinition.Schedule = SPSchedule.FromString("daily between 04:41:00 and 04:43:00");
				}
				spdeleteJobHistoryJobDefinition.Update();
			}
			else
			{
				if (SPGlobal.IsSPO && spdeleteJobHistoryJobDefinition.Schedule != SPSchedule.FromString("hourly between 0 and 59"))
				{
					spdeleteJobHistoryJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
					spdeleteJobHistoryJobDefinition.Update(true);
				}
				if (!SPGlobal.IsSPO && spdeleteJobHistoryJobDefinition.TableRowCountThreshold > 0L)
				{
					spdeleteJobHistoryJobDefinition.TableRowCountThreshold = 0L;
					spdeleteJobHistoryJobDefinition.Update(true);
				}
			}
			if (base.JobDefinitions.GetValue(typeof(SPPasswordManagementJobDefinition), "job-password-management") == null)
			{
				new SPPasswordManagementJobDefinition("job-password-management", this)
				{
					Schedule = SPSchedule.FromString("daily between 00:31:00 and 00:33:00")
				}.Update();
			}
			if (base.JobDefinitions.GetValue(typeof(SPAppInstallationJobDefinition), "job-app-installation") == null)
			{
				new SPAppInstallationJobDefinition(this, "job-app-installation")
				{
					Schedule = SPSchedule.FromString("every 5 minutes")
				}.Update();
			}
			if (base.JobDefinitions.GetValue(typeof(SPAppStatisticsProviderJobDefinition), SPAppStatisticsProviderJobDefinition.DefaultName) == null)
			{
				SPAppStatisticsProviderJobDefinition spappStatisticsProviderJobDefinition = new SPAppStatisticsProviderJobDefinition(this);
				spappStatisticsProviderJobDefinition.Update();
			}
			if (base.JobDefinitions.GetValue(typeof(SPAutoHostedAppInstanceCounterJobDefinition), "job-autohosted-appinstance-counter") == null)
			{
				new SPAutoHostedAppInstanceCounterJobDefinition(this, "job-autohosted-appinstance-counter")
				{
					Schedule = SPSchedule.FromString("weekly at sun 05:00:00")
				}.Update();
			}
			if (base.JobDefinitions.GetValue(typeof(SPProductVersionJobDefinition), SPProductVersionJobDefinition.RegularName) == null)
			{
				SPProductVersionJobDefinition spproductVersionJobDefinition = new SPProductVersionJobDefinition(base.Farm);
				spproductVersionJobDefinition.Update();
			}
			SPTimerRecycleJobDefinition sptimerRecycleJobDefinition = base.JobDefinitions.GetValue(typeof(SPTimerRecycleJobDefinition), "job-timer-recycle") as SPTimerRecycleJobDefinition;
			if (sptimerRecycleJobDefinition == null)
			{
				new SPTimerRecycleJobDefinition(this)
				{
					Schedule = SPSchedule.FromString("daily at 06:00:00")
				}.Update();
			}
			else if ((sptimerRecycleJobDefinition.Flags & 32) == 0)
			{
				sptimerRecycleJobDefinition.Flags |= 32;
				sptimerRecycleJobDefinition.Update(true);
			}
			SPDatabaseLocksJobDefinition spdatabaseLocksJobDefinition = base.JobDefinitions.GetValue(typeof(SPDatabaseLocksJobDefinition), "job-timer-locks") as SPDatabaseLocksJobDefinition;
			if (spdatabaseLocksJobDefinition == null)
			{
				spdatabaseLocksJobDefinition = new SPDatabaseLocksJobDefinition(this);
				spdatabaseLocksJobDefinition.Update(true);
			}
			else if ((spdatabaseLocksJobDefinition.Flags & 8) != 0)
			{
				spdatabaseLocksJobDefinition.Flags &= 16;
				spdatabaseLocksJobDefinition.Update(true);
			}
			if (base.JobDefinitions.GetValue(typeof(SPAppStateQueryJobDefinition), "job-spapp-statequery") == null)
			{
				new SPAppStateQueryJobDefinition("job-spapp-statequery")
				{
					Schedule = SPSchedule.FromString("hourly between 0 and 59")
				}.Update(true);
			}
			if (base.JobDefinitions.GetValue(typeof(SPInternalAppStateQueryJobDefinition), "job-internalspapp-statequery") == null)
			{
				new SPInternalAppStateQueryJobDefinition("job-internalspapp-statequery")
				{
					Schedule = SPSchedule.FromString("hourly between 0 and 59")
				}.Update(true);
			}
			if (base.JobDefinitions.GetValue(typeof(SPMachineKeyRotationJobDefinition), "job-config-machine-key-rotation") == null)
			{
				new SPMachineKeyRotationJobDefinition("job-config-machine-key-rotation")
				{
					Schedule = new SPWeeklySchedule
					{
						BeginDayOfWeek = DayOfWeek.Sunday,
						EndDayOfWeek = DayOfWeek.Sunday
					}
				}.Update(true);
			}
			if (base.JobDefinitions.GetValue(typeof(SPDatabaseWaitStatisticsJobDefinition), "job-usage-database-wait-statistics") == null)
			{
				SPDatabaseWaitStatisticsJobDefinition spdatabaseWaitStatisticsJobDefinition = new SPDatabaseWaitStatisticsJobDefinition(this);
				spdatabaseWaitStatisticsJobDefinition.Update();
			}
			if (!SPGlobal.IsSPO && base.JobDefinitions.GetValue(typeof(SPStartODLErrorLogUploadJobDefinition), "job-start-officedataloader-criticalerrorlogs-uploader") == null)
			{
				new SPStartODLErrorLogUploadJobDefinition("job-start-officedataloader-criticalerrorlogs-uploader", this)
				{
					Schedule = SPSchedule.FromString("hourly between 0 and 59"),
					IsDisabled = true
				}.Update();
			}
			SPUpgradeSessionCleanupJobDefinition spupgradeSessionCleanupJobDefinition = base.JobDefinitions.GetValue(typeof(SPUpgradeSessionCleanupJobDefinition), "job-upgrade-upgradesession-cleanup") as SPUpgradeSessionCleanupJobDefinition;
			if (spupgradeSessionCleanupJobDefinition == null)
			{
				new SPUpgradeSessionCleanupJobDefinition("job-upgrade-upgradesession-cleanup", this)
				{
					Schedule = SPSchedule.FromString("weekly at sun 01:00:00")
				}.Update();
			}
			SQLDBCheckTimerJob sqldbcheckTimerJob = base.JobDefinitions.GetValue(typeof(SQLDBCheckTimerJob), "job-SQLDBCheckTimerJob") as SQLDBCheckTimerJob;
			if (sqldbcheckTimerJob == null)
			{
				ULS.SendTraceTag(592488140U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Creating the SQLServiceConfigurationCheckTimerJob.");
				new SQLDBCheckTimerJob(this)
				{
					Schedule = SPSchedule.FromString("daily between 00:00:00 and 03:00:00")
				}.Update();
			}
			if (!SPKillSwitch.IsActivated(SPTimerService.EnableAppsTimerJob, "02/05/2018", "Enable apps timer job"))
			{
				SPAppInstallationJobDefinition spappInstallationJobDefinition = base.JobDefinitions.GetValue(typeof(SPAppInstallationJobDefinition), "job-app-installation") as SPAppInstallationJobDefinition;
				if (spappInstallationJobDefinition != null && spappInstallationJobDefinition.IsDisabled)
				{
					spappInstallationJobDefinition.IsDisabled = false;
					spappInstallationJobDefinition.Update();
				}
			}
			this.EnsureDefaultSearchProxyDefaultJobs();
			this.EnsureDefaultOverrideJobs();
		}

		// Token: 0x060074C6 RID: 29894 RVA: 0x0035AF20 File Offset: 0x00359120
		private void EnsureDefaultSearchProxyDefaultJobs()
		{
			if (!SPKillSwitch.IsActivated(new Guid("66312544-b950-4854-8a69-063c2589ccfc"), "9/4/2017", "SearchProxyDefaultJobsKillSwitch"))
			{
				string text = "Microsoft.Office.Server.Search.Administration.SearchServiceApplicationProxy, Microsoft.Office.Server.Search, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
				Type type = Type.GetType(text);
				if (type == null)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "Failed to get type \"{0}\"", new object[] { text });
					throw new SPException(text2);
				}
				MethodInfo method = type.GetMethod("EnsureDefaultTimerJobs", new Type[0]);
				if (method == null)
				{
					string text3 = string.Format(CultureInfo.InvariantCulture, "Failed to get method EnsureDefaultTimerJobs from \"{0}\"", new object[] { text });
					throw new SPException(text3);
				}
				method.Invoke(null, null);
			}
		}

		// Token: 0x060074C7 RID: 29895 RVA: 0x0035AFD3 File Offset: 0x003591D3
		private void SetDefaultUsageRetention()
		{
		}

		// Token: 0x060074C8 RID: 29896 RVA: 0x0035AFD5 File Offset: 0x003591D5
		private void AddDedicatedUsageTimerJob(string name, string jobName)
		{
			this.AddDedicatedUsageTimerJob(name, jobName, "every 1 minutes between 10 and 37");
		}

		// Token: 0x060074C9 RID: 29897 RVA: 0x0035AFE4 File Offset: 0x003591E4
		private void AddDedicatedUsageTimerJob(string name, string jobName, string jobScheduleString)
		{
			try
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Microsoft.Online.SharePoint.Common.{0}, Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new object[] { name });
				Type type = Type.GetType(text);
				if (SPUsageService.Local.JobDefinitions.GetValue(type, jobName) == null)
				{
					SPTimerService.UpdateJobByReflection(base.Farm.TimerService.JobDefinitions, jobName, text, new Type[] { typeof(SPUsageService) }, new object[] { SPUsageService.Local }, jobScheduleString);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17319519U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to provision {0} : {1}", new object[] { name, ex.Message });
			}
		}

		// Token: 0x060074CA RID: 29898 RVA: 0x0035B0B4 File Offset: 0x003592B4
		private void EnsureDefaultOverrideJobs()
		{
			string[] array = base.Farm.InitializationSettings.GetValueOrDefault<string>("TimerServiceJobOverrideAssemblies", string.Empty).Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				try
				{
					Assembly assembly = Assembly.Load(text);
					foreach (Type type in assembly.GetTypes())
					{
						if (type.IsSubclassOf(typeof(SPJobDefinition)) && !type.IsAbstract)
						{
							try
							{
								bool flag = false;
								foreach (SPJobDefinition spjobDefinition in base.JobDefinitions)
								{
									if (type == spjobDefinition.GetType())
									{
										flag = true;
										break;
									}
								}
								if (!flag)
								{
									Type[] array3 = new Type[] { base.GetType() };
									ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, array3, null);
									if (!(constructor == null))
									{
										object[] array4 = new object[] { this };
										try
										{
											SPJobDefinition spjobDefinition2 = constructor.Invoke(array4) as SPJobDefinition;
											spjobDefinition2.Update();
										}
										catch (Exception ex)
										{
											ULS.SendTraceTag(22299294U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Error instantiating timer job class [{0}] in assembly [{1}]: {2}", new object[] { type.FullName, text, ex });
										}
									}
								}
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(22299295U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Error ensuring installation of timer job class [{0}] in assembly [{1}]: {2}", new object[] { type.FullName, text, ex2 });
							}
						}
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(6358164U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "The override timer service job assembly [{0}] contained in unattend.txt could not be loaded: {1}", new object[] { text, ex3 });
				}
			}
		}

		// Token: 0x060074CB RID: 29899 RVA: 0x0035B314 File Offset: 0x00359514
		internal static void EnsureDefaultWebApplicationJobs(SPWebApplication webApplication)
		{
			if (webApplication == null)
			{
				throw new ArgumentNullException("webApplication");
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPImmediateAlertsJobDefinition), "job-immediate-alerts") == null)
			{
				SPImmediateAlertsJobDefinition spimmediateAlertsJobDefinition = new SPImmediateAlertsJobDefinition("job-immediate-alerts", webApplication);
				string text = "every 1 minutes between 0 and 59";
				spimmediateAlertsJobDefinition.Schedule = SPSchedule.FromString(text);
				spimmediateAlertsJobDefinition.Update(true);
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPDeadSiteDeleteJobDefinition), "job-dead-site-delete") == null)
			{
				new SPDeadSiteDeleteJobDefinition("job-dead-site-delete", webApplication)
				{
					Schedule = SPSchedule.FromString("weekly at sat 21:00:00"),
					IsDisabled = true
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPDiskQuotaWarningJobDefinition), "job-diskquota-warning") == null)
			{
				new SPDiskQuotaWarningJobDefinition("job-diskquota-warning", webApplication)
				{
					Schedule = SPSchedule.FromString("weekly at sat 22:00:00")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPChangeLogJobDefinition), "job-change-log-expiration") == null)
			{
				new SPChangeLogJobDefinition("job-change-log-expiration", webApplication)
				{
					Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00")
				}.Update();
			}
			else
			{
				SPChangeLogJobDefinition spchangeLogJobDefinition = webApplication.JobDefinitions.GetValue(typeof(SPChangeLogJobDefinition), "job-change-log-expiration") as SPChangeLogJobDefinition;
				if (spchangeLogJobDefinition != null)
				{
					spchangeLogJobDefinition.RefreshScheduleOverride();
				}
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPRecycleBinCleanupJobDefinition), "job-recycle-bin-cleanup") == null)
			{
				new SPRecycleBinCleanupJobDefinition("job-recycle-bin-cleanup", webApplication)
				{
					Schedule = SPSchedule.FromString("daily at 00:00:00")
				}.Update();
			}
			else
			{
				SPRecycleBinCleanupJobDefinition sprecycleBinCleanupJobDefinition = webApplication.JobDefinitions.GetValue(typeof(SPRecycleBinCleanupJobDefinition), "job-recycle-bin-cleanup") as SPRecycleBinCleanupJobDefinition;
				if (sprecycleBinCleanupJobDefinition != null)
				{
					sprecycleBinCleanupJobDefinition.RefreshScheduleOverride();
				}
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPActivitiesAutoCleanJobDefinition), "job-activities-autoclean") == null)
			{
				new SPActivitiesAutoCleanJobDefinition("job-activities-autoclean", webApplication)
				{
					Schedule = SPSchedule.FromString("weekly at sat 05:00:00")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPWorkflowAutoCleanJobDefinition), "job-workflow-autoclean") == null)
			{
				new SPWorkflowAutoCleanJobDefinition("job-workflow-autoclean", webApplication)
				{
					Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPWorkflowFailOverJobDefinition), "job-workflow-failover") == null)
			{
				new SPWorkflowFailOverJobDefinition("job-workflow-failover", webApplication)
				{
					Schedule = SPSchedule.FromString("every 15 minutes between 0 and 59")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPWorkflowJobDefinition), "job-workflow") != null)
			{
				SPJobDefinition spjobDefinition = (SPJobDefinition)webApplication.JobDefinitions.GetValue(typeof(SPWorkflowJobDefinition), "job-workflow");
				spjobDefinition.Delete();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPSiteInfoJobDefinition), "job-siteinfo") == null)
			{
				new SPSiteInfoJobDefinition("job-siteinfo", webApplication)
				{
					Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPWebInfoJobDefinition), "job-webinfo") == null)
			{
				new SPWebInfoJobDefinition("job-webinfo", webApplication)
				{
					Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPSiteDeletionJobDefinition), "job-site-deletion") == null)
			{
				new SPSiteDeletionJobDefinition("job-site-deletion", webApplication)
				{
					Schedule = SPSchedule.FromString("hourly between 0 and 59")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPFixSiteStorageMetricsJobDefinition), "job-fix-site-storage-metrics") == null)
			{
				new SPFixSiteStorageMetricsJobDefinition("job-fix-site-storage-metrics", webApplication)
				{
					Schedule = SPSchedule.FromString("hourly between 0 and 59"),
					FetchLimit = 25L
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPRecalculateThicketsJobDefinition), "job-recalc-thickets") == null)
			{
				new SPRecalculateThicketsJobDefinition("job-recalc-thickets", webApplication)
				{
					Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00"),
					FetchLimit = 25L
				}.Update();
			}
			else
			{
				SPRecalculateThicketsJobDefinition sprecalculateThicketsJobDefinition = webApplication.JobDefinitions.GetValue(typeof(SPRecalculateThicketsJobDefinition), "job-recalc-thickets") as SPRecalculateThicketsJobDefinition;
				if (sprecalculateThicketsJobDefinition != null)
				{
					sprecalculateThicketsJobDefinition.RefreshScheduleOverride();
				}
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPRepairThicketsJobDefinition), "job-repair-thickets") == null)
			{
				new SPRepairThicketsJobDefinition("job-repair-thickets", webApplication)
				{
					Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00"),
					FetchLimit = 100000L
				}.Update();
			}
			else
			{
				SPRepairThicketsJobDefinition sprepairThicketsJobDefinition = webApplication.JobDefinitions.GetValue(typeof(SPRepairThicketsJobDefinition), "job-repair-thickets") as SPRepairThicketsJobDefinition;
				if (sprepairThicketsJobDefinition != null)
				{
					sprepairThicketsJobDefinition.RefreshScheduleOverride();
				}
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPBulkOperationDetectionJobDefinition), "job-bulk-operation-detection") == null)
			{
				new SPBulkOperationDetectionJobDefinition("job-bulk-operation-detection", webApplication)
				{
					Schedule = SPSchedule.FromString("every 15 minutes between 0 and 59"),
					IsDisabled = true
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPRepairSiteJobDefinition), "job-repair-site") == null)
			{
				new SPRepairSiteJobDefinition("job-repair-site", webApplication)
				{
					Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPCleanupLimitedPermsJobDefinition), "job-cleanup-limited-perms") == null)
			{
				new SPCleanupLimitedPermsJobDefinition("job-cleanup-limited-perms", webApplication)
				{
					Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00"),
					FetchLimit = 5000L
				}.Update();
			}
			else
			{
				SPCleanupLimitedPermsJobDefinition spcleanupLimitedPermsJobDefinition = webApplication.JobDefinitions.GetValue(typeof(SPCleanupLimitedPermsJobDefinition), "job-cleanup-limited-perms") as SPCleanupLimitedPermsJobDefinition;
				if (spcleanupLimitedPermsJobDefinition != null)
				{
					spcleanupLimitedPermsJobDefinition.RefreshScheduleOverride();
				}
			}
			IEnumerable<string> jobNames = SPMultiInstanceJobDBSelector<SPAntivirusScanningChangeJob>.GetJobNames("job-antivirus-scanchange", 1);
			foreach (string text2 in jobNames)
			{
				if (webApplication.JobDefinitions.GetValue<SPAntivirusScanningChangeJob>(text2) == null)
				{
					new SPAntivirusScanningChangeJob(text2, webApplication)
					{
						Schedule = SPSchedule.FromString("hourly between 0 and 59"),
						IsDisabled = true
					}.Update();
				}
			}
			if (webApplication.JobDefinitions.GetValue<SPAntivirusScanningFullJob>("job-antivirus-scanfull") == null)
			{
				new SPAntivirusScanningFullJob("job-antivirus-scanfull", webApplication)
				{
					Schedule = SPSchedule.FromString("hourly between 0 and 59"),
					IsDisabled = true
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue<SPCompressionScanningFullJob>("job-compression-scanfull") == null)
			{
				new SPCompressionScanningFullJob("job-compression-scanfull", webApplication)
				{
					Schedule = SPSchedule.FromString("hourly between 0 and 59"),
					IsDisabled = true
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue<SPHighVolumeWriteAntivirusIncJob>("job-antivirus-hvscanchange") == null)
			{
				new SPHighVolumeWriteAntivirusIncJob("job-antivirus-hvscanchange", webApplication)
				{
					Schedule = SPSchedule.FromString("hourly between 0 and 59"),
					IsDisabled = true
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPAuditLogTrimmingJobDefinition), "job-audit-log-trimming") == null)
			{
				new SPAuditLogTrimmingJobDefinition("job-audit-log-trimming", webApplication)
				{
					Schedule = SPSchedule.FromString("monthly at 31 02:00:00")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPSolutionResourceUsageLogJobDefinition), "job-solution-resource-usage-log") == null)
			{
				new SPSolutionResourceUsageLogJobDefinition("job-solution-resource-usage-log", webApplication)
				{
					Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPSolutionResourceUsageUpdateJobDefinition), "job-solution-resource-usage-update") == null)
			{
				new SPSolutionResourceUsageUpdateJobDefinition("job-solution-resource-usage-update", webApplication)
				{
					Schedule = SPSchedule.FromString("every 15 minutes between 0 and 59")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPSolutionDailyResourceUsageJobDefinition), "job-solution-daily-resource-usage") == null)
			{
				new SPSolutionDailyResourceUsageJobDefinition("job-solution-daily-resource-usage", webApplication)
				{
					Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPUpgradeWorkItemJobDefinition), "job-upgrade-workitems") == null)
			{
				new SPUpgradeWorkItemJobDefinition(webApplication)
				{
					Schedule = SPSchedule.FromString("daily between 22:30:00 and 23:00:00")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPFileFragmentsTableCleanupJobDefinition), "job-filefragments-cleanup") == null)
			{
				new SPFileFragmentsTableCleanupJobDefinition("job-filefragments-cleanup", webApplication)
				{
					FetchLimit = 1000L,
					Schedule = SPSchedule.FromString("every 15 minutes between 0 and 59")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPStorageMetricsProcessingJobDefinition), "job-storage-metrics-processing") == null)
			{
				new SPStorageMetricsProcessingJobDefinition("job-storage-metrics-processing", webApplication)
				{
					Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPDeleteUpgradeEvalSiteJobDefinition), "job-delete-upgrade-eval-sites") == null)
			{
				new SPDeleteUpgradeEvalSiteJobDefinition("job-delete-upgrade-eval-sites", webApplication)
				{
					Schedule = SPSchedule.FromString("daily between 1:00:00 and 1:30:00")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPUpgradeSiteCollectionJobDefinition), "job-upgrade-sites") == null)
			{
				new SPUpgradeSiteCollectionJobDefinition("job-upgrade-sites", 10, webApplication)
				{
					Schedule = SPSchedule.FromString("every 10 minutes between 0 and 59")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPUpgradeSiteCollectionJobDefinition), "job-upgrade-sites-normal") == null)
			{
				new SPUpgradeSiteCollectionJobDefinition("job-upgrade-sites-normal", 127, webApplication)
				{
					Schedule = SPSchedule.FromString("hourly between 0 and 59")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPUpgradeSiteCollectionJobDefinition), "job-upgrade-sites-all") == null)
			{
				new SPUpgradeSiteCollectionJobDefinition("job-upgrade-sites-all", byte.MaxValue, webApplication)
				{
					Schedule = SPSchedule.FromString("daily between 00:00:00 and 02:00:00")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPOverQuotaNotificationJobDefinition), "job-quota-dailymessage") == null)
			{
				new SPOverQuotaNotificationJobDefinition("job-quota-dailymessage", webApplication)
				{
					Schedule = SPSchedule.FromString("daily between 00:00:00 and 00:30:00")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPOverQuotaSingleMessageJobDefinition), "job-quota-singlemessage") == null)
			{
				new SPOverQuotaSingleMessageJobDefinition("job-quota-singlemessage", webApplication)
				{
					Schedule = SPSchedule.FromString("hourly between 0 and 59")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPContentDatabaseManageAutoIndexesForLargeListsJobDefinition), "job-list-automatic-index-management") == null)
			{
				new SPContentDatabaseManageAutoIndexesForLargeListsJobDefinition("job-list-automatic-index-management", webApplication)
				{
					Schedule = SPSchedule.FromString("daily between 00:00:00 and 00:30:00")
				}.Update();
			}
			if (SPGlobal.IsSPO)
			{
				if (webApplication.JobDefinitions.GetValue(typeof(SPValidateABSDocStreams), "job-validate-docstreams-abs") == null)
				{
					new SPValidateABSDocStreams("job-validate-docstreams-abs", webApplication)
					{
						FetchLimit = 100L,
						JobRunTime = 240,
						IsDisabled = false,
						Schedule = SPSchedule.FromString("every 20 minutes between 0 and 59")
					}.Update();
				}
				if (webApplication.JobDefinitions.GetValue(typeof(SPOnboardTenantForBringYourOwnKeyJobDefinition), "job-byok-onboard-tenant") == null)
				{
					new SPOnboardTenantForBringYourOwnKeyJobDefinition("job-byok-onboard-tenant", webApplication)
					{
						Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59")
					}.Update();
				}
				if (webApplication.JobDefinitions.GetValue(typeof(SPOnboardSiteForBringYourOwnKeyJobDefinition), "job-byok-onboard-site") == null)
				{
					new SPOnboardSiteForBringYourOwnKeyJobDefinition("job-byok-onboard-site", webApplication)
					{
						Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59")
					}.Update();
				}
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPSiteMasterInvalidationJobDefinition), "job-site-master-invalidation") == null)
			{
				new SPSiteMasterInvalidationJobDefinition("job-site-master-invalidation", webApplication)
				{
					JobRunTime = 480,
					Schedule = SPSchedule.FromString("hourly between 0 and 59")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPFilePostProcessorJob), "job-file-post-processor") == null)
			{
				new SPFilePostProcessorJob("job-file-post-processor", webApplication)
				{
					Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPDeferredAclApplicationJobDefinition), "job-deferred-acl-application") == null)
			{
				new SPDeferredAclApplicationJobDefinition("job-deferred-acl-application", webApplication)
				{
					FetchLimit = 1000L,
					Schedule = SPSchedule.FromString("every 1 minutes")
				}.Update();
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPIdentityColumnMaintenanceJobDefinition), "job-identity-column-maintenance") == null)
			{
				new SPIdentityColumnMaintenanceJobDefinition("job-identity-column-maintenance", webApplication)
				{
					Schedule = SPSchedule.FromString("weekly at sat 05:00:00")
				}.Update();
			}
			if (SPGlobal.IsSPO && webApplication.JobDefinitions.GetValue(typeof(SPAverageResourceUtilizationLog), "job-collect-qds-utilization") == null)
			{
				new SPAverageResourceUtilizationLog("job-collect-qds-utilization", webApplication)
				{
					JobRunTime = 480,
					IsDisabled = false,
					Schedule = SPSchedule.FromString("hourly between 0 and 59")
				}.Update();
			}
			if (!SPKillSwitch.IsActivated(SPTimerService.m_GetManifestKillSwitch, "9/1/2016", "Only create the GetManifest Timer Job in DataCenter and not in any configs. This is to reduce traffic to the Manifest Service."))
			{
				if (SPGlobal.IsSPO)
				{
					string value = webApplication.Farm.InitializationSettings.GetValue<string>("Deployment_TargetEnvironment");
					if (!string.IsNullOrEmpty(value) && value.Equals("DataCenter", StringComparison.OrdinalIgnoreCase) && webApplication.JobDefinitions.GetValue(typeof(SPGetManifestsJobDefinition), "job-get-manifests") == null)
					{
						SPGetManifestsJobDefinition spgetManifestsJobDefinition = new SPGetManifestsJobDefinition("job-get-manifests");
						spgetManifestsJobDefinition.Update(true);
					}
				}
			}
			else if (webApplication.JobDefinitions.GetValue(typeof(SPGetManifestsJobDefinition), "job-get-manifests") == null)
			{
				SPGetManifestsJobDefinition spgetManifestsJobDefinition2 = new SPGetManifestsJobDefinition("job-get-manifests");
				spgetManifestsJobDefinition2.Update(true);
			}
			SPWebhookProcessingJobDefinition spwebhookProcessingJobDefinition = webApplication.JobDefinitions.GetValue(typeof(SPWebhookProcessingJobDefinition), "webhook-processing") as SPWebhookProcessingJobDefinition;
			if (spwebhookProcessingJobDefinition == null)
			{
				spwebhookProcessingJobDefinition = new SPWebhookProcessingJobDefinition("webhook-processing", webApplication);
				spwebhookProcessingJobDefinition.IsDisabled = false;
				if (!SPKillSwitch.IsActivated(SPTimerService.IncreaseWebhookProcessingJobFrequencyKillSwitch, "02/15/2017", "Increases the frequency of the webhook processing timer job to 1 minute."))
				{
					spwebhookProcessingJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
				}
				else
				{
					spwebhookProcessingJobDefinition.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
				}
				spwebhookProcessingJobDefinition.Update();
			}
			else if (!SPKillSwitch.IsActivated(SPTimerService.IncreaseWebhookProcessingJobFrequencyKillSwitch, "02/15/2017", "Increases the frequency of the webhook processing timer job to 1 minute.") && spwebhookProcessingJobDefinition.Schedule != SPSchedule.FromString("every 1 minutes between 0 and 59"))
			{
				spwebhookProcessingJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
				spwebhookProcessingJobDefinition.Update(true);
				ULS.SendTraceTag(21804317U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Succeeded increasing the frequency of the webhook processing timer job to 1 minute.");
			}
			if (webApplication.JobDefinitions.GetValue(typeof(SPAppInstallationQueueJobDefinition), "job-app-install-queue") == null)
			{
				new SPAppInstallationQueueJobDefinition("job-app-install-queue", webApplication)
				{
					IsDisabled = false,
					Schedule = SPSchedule.FromString("every 1 minutes")
				}.Update();
			}
			SPJobDefinition spjobDefinition2 = webApplication.JobDefinitions.GetValue(typeof(SPAsyncFeatureActivationJobDefinition), "job-async-feature-activation") as SPJobDefinition;
			if (spjobDefinition2 == null || spjobDefinition2.LockType != SPAsyncFeatureActivationJobDefinition.JobLockType)
			{
				if (spjobDefinition2 != null)
				{
					spjobDefinition2.Delete();
				}
				new SPAsyncFeatureActivationJobDefinition("job-async-feature-activation", webApplication)
				{
					Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59")
				}.Update();
			}
			spjobDefinition2 = webApplication.JobDefinitions.GetValue(typeof(SPAsyncFeatureActivationJobDefinition2), "job-async-feature-activation2") as SPJobDefinition;
			if (spjobDefinition2 == null || spjobDefinition2.LockType != SPAsyncFeatureActivationJobDefinition.JobLockType)
			{
				if (spjobDefinition2 != null)
				{
					spjobDefinition2.Delete();
				}
				new SPAsyncFeatureActivationJobDefinition2("job-async-feature-activation2", webApplication)
				{
					Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59")
				}.Update();
			}
			if (!SPKillSwitch.IsActivated(SPField.s_guidGradualIndex, "11/1/2017", "SNAP_GradualIndexTimerJob") && webApplication.JobDefinitions.GetValue(typeof(SPGradualIndexJobDefinition), SPGradualIndexJobDefinition.DefaultName) == null)
			{
				SPGradualIndexJobDefinition spgradualIndexJobDefinition = new SPGradualIndexJobDefinition(SPGradualIndexJobDefinition.DefaultName, webApplication);
				string text3 = string.Format(CultureInfo.InvariantCulture, "every {0} minutes between 0 and 59", new object[] { SPGradualIndexJobDefinition.DefaultIntervalInMinutes });
				spgradualIndexJobDefinition.Schedule = SPSchedule.FromString(text3);
				spgradualIndexJobDefinition.Update();
			}
			if (SPGlobal.IsSPO)
			{
				if (webApplication.JobDefinitions.GetValue(typeof(SPCreateUpgradeEvalSitesJobDefintion), "job-create-upgrade-eval-sites") == null)
				{
					new SPCreateUpgradeEvalSitesJobDefintion("job-create-upgrade-eval-sites", webApplication)
					{
						Schedule = SPSchedule.FromString("daily between 1:00:00 and 1:30:00")
					}.Update();
				}
				if (webApplication.JobDefinitions.GetValue(typeof(SPScheduleSiteCollectionUpgradeJobDefinition), "job-schedule-site-upgrade") == null)
				{
					new SPScheduleSiteCollectionUpgradeJobDefinition("job-schedule-site-upgrade", webApplication)
					{
						Schedule = SPSchedule.FromString("daily between 22:00:00 and 23:59:00")
					}.Update();
				}
				if (webApplication.JobDefinitions.GetValue(typeof(SPContentDatabasePostRegisterFixupJobDefinition), "job-post-register-fixup-contentdbs") == null)
				{
					new SPContentDatabasePostRegisterFixupJobDefinition("job-post-register-fixup-contentdbs", webApplication)
					{
						Schedule = SPSchedule.FromString("every 15 minutes between 0 and 59")
					}.Update();
				}
				if (webApplication.JobDefinitions.GetValue(typeof(SPQuotaRecalcJobDefinition), "job-quota-storageRecalc") == null)
				{
					new SPQuotaRecalcJobDefinition("job-quota-storageRecalc", webApplication)
					{
						Schedule = SPSchedule.FromString("hourly between 0 and 59")
					}.Update();
				}
				if (webApplication.JobDefinitions.GetValue(typeof(SPQuotaSubscriptionNotificationJobDefinition), "job-quota-subscription-notification") == null)
				{
					new SPQuotaSubscriptionNotificationJobDefinition("job-quota-subscription-notification", webApplication)
					{
						Schedule = SPSchedule.FromString("hourly between 0 and 59")
					}.Update();
				}
				if (webApplication.JobDefinitions.GetValue(typeof(SPQuotaCacheResetJobDefinition), "job-quota-cachereset") == null)
				{
					new SPQuotaCacheResetJobDefinition("job-quota-cachereset", webApplication)
					{
						Schedule = SPSchedule.FromString("every 1 minutes")
					}.Update();
				}
				if (webApplication.JobDefinitions.GetValue(typeof(SPRequestMoreQuotaJobDefinition), "job-quota-requestmore") == null)
				{
					new SPRequestMoreQuotaJobDefinition("job-quota-requestmore", webApplication)
					{
						Schedule = SPSchedule.FromString("every 30 minutes")
					}.Update();
				}
				if (webApplication.JobDefinitions.GetValue(typeof(SPMigrationJobDefinition), "job-migration") == null)
				{
					new SPMigrationJobDefinition("job-migration", webApplication)
					{
						Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59")
					}.Update();
				}
				if (webApplication.JobDefinitions.GetValue(typeof(SPMigrationXSiteJobDefinition), "job-migration") == null)
				{
					new SPMigrationXSiteJobDefinition("job-migration", webApplication)
					{
						Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59")
					}.Update();
				}
				SPTimerService.UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "AccessServicesGeoDrTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesGeoDrTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPService) }, new object[] { webApplication.Farm.TimerService }, null);
				SPTimerService.UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "AccessServicesDatabaseServerCapacityUpdateTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesDatabaseServerCapacityUpdateTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPService) }, new object[] { webApplication.Farm.TimerService }, null);
				SPTimerService.UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "AccessServicesDatabaseStorageCleanupTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesDatabaseStorageCleanupTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPService) }, new object[] { webApplication.Farm.TimerService }, null);
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "AccessServicesColdStorageTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesColdStorageTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, null);
				SPTimerService.UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "AccessServicesAppDetailsTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesAppDetailsTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPService) }, new object[] { webApplication.Farm.TimerService }, null);
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "AccessServicesOrphanAppDetectionTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesOrphanAppDetectionTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, null);
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "AccessServicesPackageAppTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesPackageAppTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, null);
				SPTimerService.UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "AccessServicesDatabaseCreationTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesDatabaseCreationTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPService) }, new object[] { webApplication.Farm.TimerService }, null);
				SPTimerService.UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "RefreshCachedGridManagerItems", "Microsoft.Online.SharePoint.Common.GridManagerSyncTimerJob, Microsoft.Online.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPService) }, new object[] { webApplication.Farm.TimerService }, "hourly between 0 and 59");
				string text4 = "job-cdnhealth";
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, text4, "Microsoft.Online.SharePoint.Common.CdnHealthJobDefinition, Microsoft.Online.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[]
				{
					typeof(string),
					typeof(SPWebApplication)
				}, new object[] { text4, webApplication }, "every 5 minutes between 0 and 59");
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "import-profile-properties-job", "Microsoft.Office.Server.ImportProfileProperties.SPImportProfilePropertiesJobDefinition, Microsoft.Office.Server.ImportProfileProperties, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, "every 5 minutes between 0 and 59");
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "AccessServicesTenantAppMoveTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesTenantAppMoveTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, null);
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "AccessServicesTenantMoveTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesTenantMoveTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, null);
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "AccessServicesTenantMoveCleanupStorageTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesTenantMoveCleanupStorageTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, null);
				SPTimerService.UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "AccessServicesTenantAppMoveWorkitemUpdateTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesTenantAppMoveWorkitemUpdateTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPService) }, new object[] { webApplication.Farm.TimerService }, null);
				SPTimerService.UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "AccessServicesTenantMoveTelemetryTimerJob", "Microsoft.Office.Access.Services.SPO.Timers.AccessServicesTenantMoveTelemetryTimerJob, Microsoft.Office.Access.Services.SPO, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPService) }, new object[] { webApplication.Farm.TimerService }, null);
				string text5 = "job-check-dbautosplit";
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, text5, "Microsoft.Online.SharePoint.Common.SharePoint.timerjobs.SPContentDatabaseAutoSplitTimer, Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[]
				{
					typeof(string),
					typeof(SPWebApplication)
				}, new object[] { text5, webApplication }, "daily between 10:00:00 and 16:00:00");
				string text6 = "job-spsearch-datacleanup";
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, text6, "Microsoft.Online.SharePoint.Common.SharePoint.timerjobs.SPSearchDataCleanupJobDefinition, Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[]
				{
					typeof(string),
					typeof(SPWebApplication)
				}, new object[] { text6, webApplication }, "daily between 02:00:00 and 03:00:00");
				string text7 = "job-spsearch-completenesscheck";
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, text7, "Microsoft.Online.SharePoint.Common.SharePoint.timerjobs.SPSearchCompletenessCheckJobDefinition, Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[]
				{
					typeof(string),
					typeof(SPWebApplication)
				}, new object[] { text7, webApplication }, "daily between 00:00:00 and 03:00:00");
				string text8 = "job-spsearch-fastchangingdocuments";
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, text8, "Microsoft.Online.SharePoint.Common.SharePoint.timerjobs.SPSearchDetectFastChangingDocumentsJobDefinition, Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[]
				{
					typeof(string),
					typeof(SPWebApplication)
				}, new object[] { text8, webApplication }, "hourly between 0 and 59");
				string text9 = "Microsoft.Online.SharePoint.Sync.SyncToADTimerJob, Microsoft.Online.SharePoint.SyncTimerJob, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
				Type type = Type.GetType(text9);
				if (type == null)
				{
					string text10 = string.Format(CultureInfo.InvariantCulture, "Failed to get type \"{0}\"", new object[] { text9 });
					throw new SPException(text10);
				}
				MethodInfo method = type.GetMethod("CreateSyncToADTimerJobs");
				method.Invoke(null, new object[] { webApplication });
				string value2 = webApplication.Farm.InitializationSettings.GetValue<string>("Deployment_TargetEnvironment");
				if (!string.IsNullOrEmpty(value2) && value2.Equals("DevBox", StringComparison.OrdinalIgnoreCase))
				{
					SPTimerService.DisableTimerJobsInOneBox(webApplication.Farm);
				}
				string text11 = "job-AkamaiDnsUpdateTimerJob";
				string text12 = "Microsoft.Online.SharePoint.Failover.DnsUpdateTimerJob, Microsoft.Online.SharePoint.Failover.DnsUpdateTimerJob, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
				SPTimerService.UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, text11, text12, new Type[] { typeof(SPService) }, new object[] { webApplication.Farm.TimerService }, "every 1 minutes between 0 and 59");
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "DarMaintenanceJob", "Microsoft.Office.CompliancePolicy.SharePoint.Internal.SPDarMaintenanceJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, "daily between 00:30:00 and 01:00:00");
				int num = 5;
				for (int i = 0; i < num; i++)
				{
					string text13 = "DarProcessingMuxJob" + ((i == 0) ? string.Empty : i.ToString(CultureInfo.InvariantCulture));
					SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, text13, "Microsoft.Office.CompliancePolicy.SharePoint.Internal.DarProcessingMuxJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[]
					{
						typeof(string),
						typeof(SPWebApplication)
					}, new object[] { text13, webApplication }, "every 10 minutes between 0 and 59");
					text13 = "HiPriPolicyProcessingMuxJob" + ((i == 0) ? string.Empty : i.ToString(CultureInfo.InvariantCulture));
					SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, text13, "Microsoft.Office.CompliancePolicy.SharePoint.Internal.HiPriPolicyProcessingMuxJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[]
					{
						typeof(string),
						typeof(SPWebApplication)
					}, new object[] { text13, webApplication }, "every 15 minutes between 0 and 59");
					text13 = "RetentionPolicyProcessingMuxJob" + ((i == 0) ? string.Empty : i.ToString(CultureInfo.InvariantCulture));
					SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, text13, "Microsoft.Office.CompliancePolicy.SharePoint.Internal.ExpirationProcessingMuxJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[]
					{
						typeof(string),
						typeof(SPWebApplication)
					}, new object[] { text13, webApplication }, "daily between 01:00:00 and 02:00:00");
				}
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "HoldSnapshotJob", "Microsoft.Office.RecordsManagement.Internal.HoldSnapshotJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, "daily between 00:30:00 and 01:00:00");
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "HoldValidationJob", "Microsoft.Office.RecordsManagement.Internal.HoldValidationJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, "hourly between 0 and 59");
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "UpdateListRetentionJob", "Microsoft.Office.CompliancePolicy.SharePoint.Internal.UpdateListRetentionJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, "daily between 01:30:00 and 02:00:00");
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "GlobalHoldStampingJob", "Microsoft.Office.CompliancePolicy.SharePoint.Internal.GlobalHoldStampingJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, "daily between 23:00:00 and 23:30:00");
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "PolicyEventsPurgingJob", "Microsoft.Office.CompliancePolicy.SharePoint.Internal.PolicyEventPurgingJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, "daily between 23:00:00 and 23:30:00");
				if (webApplication.JobDefinitions.GetValue(typeof(SPComplianceResetTagJobDefinition), "job-untag-deletedcompliancetags") == null)
				{
					new SPComplianceResetTagJobDefinition("job-untag-deletedcompliancetags", webApplication)
					{
						JobRunTime = 120,
						IsDisabled = false,
						Schedule = SPSchedule.FromString("daily between 00:30:00 and 01:00:00")
					}.Update();
				}
				string text14 = "Microsoft.Office.Server.UserProfiles.PersonalSiteQuotaRefreshJob, Microsoft.Office.Server.UserProfiles, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
				string text15 = "ODBQuotaRefreshJob";
				string text16 = "PersonalSiteQuotaRefreshJob";
				spjobDefinition2 = webApplication.Farm.TimerService.JobDefinitions.GetValue(Type.GetType(text14), text15) as SPJobDefinition;
				if (spjobDefinition2 != null)
				{
					spjobDefinition2.Delete();
				}
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, text16, text14, new Type[]
				{
					typeof(string),
					typeof(SPWebApplication)
				}, new object[] { text16, webApplication }, "hourly between 0 and 59");
				Type type2 = Type.GetType("Microsoft.Online.SharePoint.TenantWorkflowService, Microsoft.Online.SharePoint.Onboarding, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
				if (type2 == null)
				{
					throw new SPException("Failed to get job service type \"Microsoft.Online.SharePoint.TenantWorkflowService\"");
				}
				MethodInfo methodInfo = type2.GetMethod("CreateWorkflowJob", BindingFlags.Static | BindingFlags.Public);
				if (methodInfo == null)
				{
					throw new SPException("Failed to get service method \"Microsoft.Online.SharePoint.TenantWorkflowService.CreateWorkflowJob\"");
				}
				methodInfo.Invoke(null, null);
				Type type3 = Type.GetType("Microsoft.Online.SharePoint.TenantPostProvWorkflowService, Microsoft.Online.SharePoint.Onboarding, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
				if (type3 == null)
				{
					throw new SPException("Failed to get job service type \"Microsoft.Online.SharePoint.TenantPostProvWorkflowService\"");
				}
				methodInfo = type3.GetMethod("CreatePostProvWorkflowJob", BindingFlags.Static | BindingFlags.Public);
				if (methodInfo == null)
				{
					throw new SPException("Failed to get service method \"Microsoft.Online.SharePoint.TenantPostProvWorkflowService.CreatePostProvWorkflowJob\"");
				}
				methodInfo.Invoke(null, null);
				string text17 = "job-VerifyTenantConfiguredRoutingState";
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, text17, "Microsoft.Online.SharePoint.Common.VerifyTenantConfiguredRoutingStateJob, Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[]
				{
					typeof(string),
					typeof(SPWebApplication)
				}, new object[] { text17, webApplication }, "hourly between 0 and 59");
				string text18 = "job-ConfigureTenantRoutingState";
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, text18, "Microsoft.Online.SharePoint.Common.ConfigureTenantRoutingStateJob, Microsoft.Online.SharePoint.Common, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[]
				{
					typeof(string),
					typeof(SPWebApplication)
				}, new object[] { text18, webApplication }, "hourly between 0 and 59");
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "UnifiedPolicyFileSyncJobDefinition", "Microsoft.Office.CompliancePolicy.SharePoint.Internal.UnifiedPolicyFileSyncJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, "every 5 minutes");
				SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "UnifiedPolicyFileSyncUrgentJobDefinition", "Microsoft.Office.CompliancePolicy.SharePoint.Internal.UnifiedPolicyFileSyncUrgentJobDefinition, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, "every 15 minutes");
			}
			if (SPGlobal.IsSPO)
			{
				SPTimerService.UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "SCInsightsTimerJob", "Microsoft.Office.RecordsManagement.Internal.SCInsightsTimerJob, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPService) }, new object[] { webApplication.Farm.TimerService }, "daily between 02:00:00 and 02:30:00");
				SPTimerService.UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "ScheduledPrecannedInsightsQueries", "Microsoft.Office.RecordsManagement.Internal.ScheduledPrecannedInsightsQueries, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPService) }, new object[] { webApplication.Farm.TimerService }, "daily between 02:30:00 and 03:00:00");
				SPTimerService.UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "ScheduledComplianceTagActionInsightsJob", "Microsoft.Office.RecordsManagement.Internal.ScheduledComplianceTagActionInsightsJob, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPService) }, new object[] { webApplication.Farm.TimerService }, "daily between 03:00:00 and 03:30:00");
				SPTimerService.UpdateJobByReflection(webApplication.Farm.TimerService.JobDefinitions, "ScheduledRetentionInsightsJob", "Microsoft.Office.RecordsManagement.Internal.ScheduledRetentionInsightsJob, Microsoft.Office.Policy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPService) }, new object[] { webApplication.Farm.TimerService }, "daily between 03:30:00 and 04:00:00");
			}
			SPTimerService.UpdateJobByReflection(webApplication.JobDefinitions, "AccessServicesExportToSharePointListTimerJob", "Microsoft.Office.Access.Services.Timers.AccessServicesExportToSharePointListTimerJob, Microsoft.Office.Access.Services.Moss, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", new Type[] { typeof(SPWebApplication) }, new object[] { webApplication }, null);
			if (webApplication.JobDefinitions.GetValue(typeof(SPComplianceSyncDefaultTagWIJD), SPComplianceSyncDefaultTagWIJD.DefaultName) == null)
			{
				new SPComplianceSyncDefaultTagWIJD(SPComplianceSyncDefaultTagWIJD.DefaultName, webApplication)
				{
					IsDisabled = false,
					Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59")
				}.Update();
			}
			SPMicroserviceWorkItemJobDefinition spmicroserviceWorkItemJobDefinition = webApplication.JobDefinitions.GetValue(typeof(SPMicroserviceWorkItemJobDefinition), SPMicroserviceWorkItemJobDefinition.DefaultName) as SPMicroserviceWorkItemJobDefinition;
			if (spmicroserviceWorkItemJobDefinition == null)
			{
				spmicroserviceWorkItemJobDefinition = new SPMicroserviceWorkItemJobDefinition(webApplication);
				spmicroserviceWorkItemJobDefinition.IsDisabled = false;
				if (!SPKillSwitch.IsActivated(SPTimerService.MicroserviceTimerJobScheduleKillSwitch, "11/14/2017", "Run timer job every minute."))
				{
					spmicroserviceWorkItemJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
				}
				else
				{
					spmicroserviceWorkItemJobDefinition.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
				}
				spmicroserviceWorkItemJobDefinition.Update(true);
				return;
			}
			if (!SPKillSwitch.IsActivated(SPTimerService.MicroserviceTimerJobScheduleKillSwitch, "11/14/2017", "Run timer job every minute.") && spmicroserviceWorkItemJobDefinition.Schedule != SPSchedule.FromString("every 1 minutes between 0 and 59"))
			{
				spmicroserviceWorkItemJobDefinition.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
				spmicroserviceWorkItemJobDefinition.Update(true);
			}
		}

		// Token: 0x060074CC RID: 29900 RVA: 0x0035D688 File Offset: 0x0035B888
		private static void DeleteJobByReflection(SPJobDefinitionCollection jobDefinitions, string jobName, string jobTypeName)
		{
			Type type = Type.GetType(jobTypeName);
			if (type == null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Failed to get type \"{0}\"", new object[] { jobTypeName });
				ULS.SendTraceTag(24159046U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, text);
				return;
			}
			SPPersistedObject value = jobDefinitions.GetValue(type, jobName);
			if (value != null)
			{
				value.Delete();
				ULS.SendTraceTag(24159047U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Delete {0} of type: {1} Successfully.", new object[] { jobName, jobTypeName });
			}
		}

		// Token: 0x060074CD RID: 29901 RVA: 0x0035D718 File Offset: 0x0035B918
		internal static void UpdateJobByReflection(SPJobDefinitionCollection jobDefinitions, string jobName, string jobTypeName, Type[] ctorParamType, object[] ctorParam, string jobScheduleString = null)
		{
			Type type = Type.GetType(jobTypeName);
			if (type == null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Failed to get type \"{0}\"", new object[] { jobTypeName });
				throw new SPException(text);
			}
			if (jobDefinitions.GetValue(type, jobName) == null)
			{
				ConstructorInfo constructor = type.GetConstructor(ctorParamType);
				object obj = constructor.Invoke(ctorParam);
				if (jobScheduleString != null)
				{
					PropertyInfo property = type.GetProperty("Schedule");
					SPSchedule spschedule = SPSchedule.FromString(jobScheduleString);
					property.SetValue(obj, spschedule, null);
				}
				MethodInfo method = type.GetMethod("Update", new Type[0]);
				method.Invoke(obj, null);
			}
		}

		// Token: 0x060074CE RID: 29902 RVA: 0x0035D7C0 File Offset: 0x0035B9C0
		internal static void DisableTimerJobsInOneBox(SPFarm farm)
		{
			foreach (SPJobDefinition spjobDefinition in farm.TimerService.JobDefinitions)
			{
				try
				{
					if (spjobDefinition.DisplayName.IndexOf("SMART Monitor Job", StringComparison.OrdinalIgnoreCase) != -1 && !spjobDefinition.IsDisabled)
					{
						spjobDefinition.IsDisabled = true;
						spjobDefinition.Update();
					}
				}
				catch (Exception ex)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Exception occured during disabling job [{0}]. Exception={1}", new object[] { spjobDefinition.Name, ex });
					throw new SPException(text);
				}
			}
		}

		// Token: 0x060074CF RID: 29903 RVA: 0x0035D874 File Offset: 0x0035BA74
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
				ULS.SendTraceTag(35484800U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[CachedPartitioningBucketForBackEndServerAndDatabase.IsTimerServiceOnline] Failed to check if Timer Service is Online. Exception hit! [{0}]", new object[] { ex.ToString() });
				return false;
			}
			return true;
		}

		// Token: 0x060074D0 RID: 29904 RVA: 0x0035D8D0 File Offset: 0x0035BAD0
		internal List<SPServer> GetBackEndServerListRunningOnFarm()
		{
			List<SPServer> list = new List<SPServer>();
			try
			{
				if (SPFarm.Local != null && SPFarm.Local.Servers != null && SPFarm.Local.Servers.Count > 0)
				{
					foreach (SPServer spserver in SPFarm.Local.Servers)
					{
						SPTimerServiceInstance sptimerServiceInstance = null;
						if (spserver.ServiceInstances != null)
						{
							try
							{
								sptimerServiceInstance = spserver.ServiceInstances.GetValue<SPTimerServiceInstance>();
							}
							catch
							{
							}
						}
						if (sptimerServiceInstance != null && sptimerServiceInstance.Status == SPObjectStatus.Online && sptimerServiceInstance.AllowContentDatabaseJobs)
						{
							list.Add(spserver);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35484801U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.GetBackEndServerListRunningOnFarm] Exception hit! [{0}]", new object[] { ex.ToString() });
			}
			return list;
		}

		// Token: 0x060074D1 RID: 29905 RVA: 0x0035D9D8 File Offset: 0x0035BBD8
		internal List<SPContentDatabase> GetContentDatabaseListRunningOnFarm()
		{
			List<SPContentDatabase> list = new List<SPContentDatabase>();
			try
			{
				foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
				{
					if (spwebApplication != null)
					{
						foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
						{
							list.Add(spcontentDatabase);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35484802U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.GetContentDatabaseListRunningOnFarm] Exception hit! [{0}]", new object[] { ex.ToString() });
			}
			return list;
		}

		// Token: 0x0400435E RID: 17246
		internal static readonly Guid IncreaseWebhookProcessingJobFrequencyKillSwitch = new Guid("{23806EA2-6768-49AF-A91A-D9C8E895C73B}");

		// Token: 0x0400435F RID: 17247
		internal static readonly Guid SPRemoteMessageProcessingJobDefinitionKillSwitch = new Guid("{55d39491-e6cc-46f1-bd03-afa405f12fdd}");

		// Token: 0x04004360 RID: 17248
		internal static readonly Guid IncreaseOneNoteTimerJobFrequencyKillSwitch = new Guid("{C0F08732-0DE1-4A94-84D8-DFAC438CB3C9}");

		// Token: 0x04004361 RID: 17249
		internal static readonly Guid MicroserviceTimerJobScheduleKillSwitch = new Guid("2F30D13C-F8AF-46F6-82B9-1FD40A4E9A61");

		// Token: 0x04004362 RID: 17250
		private static readonly Guid EnableAppsTimerJob = new Guid("{F398C908-6640-43DB-9E1A-0B6C36684F49}");

		// Token: 0x04004363 RID: 17251
		private static readonly Guid RandomizeChangeLogSyncStartTimeKillSwitch = new Guid("3ed49585-49e1-46b2-a4b8-8491260c3291");

		// Token: 0x04004364 RID: 17252
		internal readonly char EXCLUSIONLIST_SEPARATOR = ',';

		// Token: 0x04004365 RID: 17253
		[Persisted]
		private string m_InitialSweepSchedule = "every 5 minutes between 0 and 59";

		// Token: 0x04004366 RID: 17254
		[Persisted]
		private string m_SweepSchedule = "hourly between 0 and 59";

		// Token: 0x04004367 RID: 17255
		[Persisted]
		private string m_LockRefreshSchedule = "every 15 minutes";

		// Token: 0x04004368 RID: 17256
		[Persisted]
		private int m_LockTimeout = 20;

		// Token: 0x04004369 RID: 17257
		[Persisted]
		private uint m_recycleWarningMinutes = 10U;

		// Token: 0x0400436A RID: 17258
		[Persisted]
		private int m_DatabaseAndTimerJobPartitioningConstant = 3;

		// Token: 0x0400436B RID: 17259
		[Persisted]
		private string m_ExclusionListForTimerJobToDatabasePartitioning = "job-migration";

		// Token: 0x0400436C RID: 17260
		[Persisted]
		private int m_DatabaseAndTimerJobPartitioningCacheDurationInMins = 30;

		// Token: 0x0400436D RID: 17261
		private CachedPartitioningBucketForBackEndServerAndDatabase m_CachedPartitioningBucketForBackEndServerAndDatabase;

		// Token: 0x0400436E RID: 17262
		private static readonly Guid m_GetManifestKillSwitch = new Guid("4eef48e9-111e-46e7-8a2f-2fc0330f17a7");

		// Token: 0x0400436F RID: 17263
		private static readonly Guid m_SPUnifiedAuditEntryNonAuditTimerJob = new Guid("1AE050AE-30BE-4338-AD5C-96006DCF676F");

		// Token: 0x04004370 RID: 17264
		private static readonly Guid m_SPSiphonEventCheckingTimerJob = new Guid("BB25420F-D3DD-41F2-8BF2-E4008D0036D0");
	}
}
