using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000677 RID: 1655
	internal sealed class SPAppInstallationJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x06004167 RID: 16743 RVA: 0x0020A9EC File Offset: 0x00208BEC
		internal static Guid AppUninstallFromRecycleBinWIType
		{
			get
			{
				return new Guid("639dc91d-be63-4253-a3d1-c9537436ffb1");
			}
		}

		// Token: 0x06004168 RID: 16744 RVA: 0x0020A9F8 File Offset: 0x00208BF8
		public SPAppInstallationJobDefinition()
		{
		}

		// Token: 0x06004169 RID: 16745 RVA: 0x0020AA00 File Offset: 0x00208C00
		internal SPAppInstallationJobDefinition(SPService parentService, string jobName)
			: base(jobName, parentService)
		{
		}

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x0600416A RID: 16746 RVA: 0x0020AA0A File Offset: 0x00208C0A
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("AppLifecycleOM_InstallationJobDefinitionDisplayName", new object[0]);
			}
		}

		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x0600416B RID: 16747 RVA: 0x0020AA1C File Offset: 0x00208C1C
		public override string Description
		{
			get
			{
				return SPResource.GetString("AppLifecycleOM_InstallationJobDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x0600416C RID: 16748 RVA: 0x0020AA2E File Offset: 0x00208C2E
		public override Guid WorkItemType()
		{
			return SPAppInstallationJobDefinition.AppUninstallFromRecycleBinWIType;
		}

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x0600416D RID: 16749 RVA: 0x0020AA35 File Offset: 0x00208C35
		public override bool AutoDeleteWorkItemWhenException
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600416E RID: 16750 RVA: 0x0020AA38 File Offset: 0x00208C38
		internal static bool CheckForPermissionsToSchedule()
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			SPService timerService = localOrThrow.TimerService;
			return !(null == timerService) && timerService.PersistedStoreProvider.DoesCurrentUserHaveWritePermission(null);
		}

		// Token: 0x0600416F RID: 16751 RVA: 0x0020AA69 File Offset: 0x00208C69
		private static void RunNowThisMachine(Guid contentDatabaseId)
		{
			SPAppFileSystemUtility.ElevateToTouchAppInstallationTimerJobMonitoredFile(contentDatabaseId);
		}

		// Token: 0x06004170 RID: 16752 RVA: 0x0020AA74 File Offset: 0x00208C74
		public static void ScheduleNow(Guid contentDatabaseId, SPWeb web)
		{
			if (web != null)
			{
				web.Site.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPAppInstallationQueueJobDefinition.SPAppInstallationQueueWorkItemType, Guid.Empty, new Guid?(web.ID), web.Site.ID, 0, true, new Guid?(Guid.Empty), new Guid?(Guid.Empty), 0, null, contentDatabaseId.ToString(), new Guid?(Guid.Empty), false, true);
				return;
			}
			ULS.SendTraceTag(1597788U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Touching monitor to run now. contentDatabaseId {0}", new object[] { contentDatabaseId });
			SPAppInstallationJobDefinition.RunNowThisMachine(contentDatabaseId);
			ULS.SendTraceTag(1597789U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Touched monitor to run now. contentDatabaseId {0}", new object[] { contentDatabaseId });
		}

		// Token: 0x06004171 RID: 16753 RVA: 0x0020AB40 File Offset: 0x00208D40
		public override void Execute(SPJobState jobState)
		{
			SPAppInstallationJobDefinition.EnsureFileSystemWatcher();
			SPAppInstallationJobDefinition.ExecuteInternal(this.priorityOnly);
			base.Execute(jobState);
		}

		// Token: 0x06004172 RID: 16754 RVA: 0x0020AB5C File Offset: 0x00208D5C
		private static void ExecuteInternal(bool priorityDatabasesOnly)
		{
			ULS.SendTraceTag(1597792U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: ExecuteInternal - AutoExecute {0}, priorityDatabasesOnly {1}", new object[]
			{
				SPAppInstallationJobDefinition.AutoExecute,
				priorityDatabasesOnly
			});
			if (SPAppInstallationJobDefinition.AutoExecute)
			{
				ULS.SendTraceTag(1597793U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} wants outer semaphore", new object[] { Thread.CurrentThread.ManagedThreadId });
				if (SPAppInstallationJobDefinition.taskExecutorOuterSemaphore.WaitOne(0))
				{
					bool flag = false;
					try
					{
						ULS.SendTraceTag(1597794U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} has outer semaphore, wants inner semaphore", new object[] { Thread.CurrentThread.ManagedThreadId });
						lock (SPAppInstallationJobDefinition.taskExecutorInnerLock)
						{
							try
							{
								ULS.SendTraceTag(1597795U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} has both semaphores", new object[] { Thread.CurrentThread.ManagedThreadId });
								TaskExecutor taskExecutor = new TaskExecutor();
								taskExecutor.RunAllQueuedTasks(priorityDatabasesOnly);
								ULS.SendTraceTag(1597824U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} finished with its TaskExecutor", new object[] { Thread.CurrentThread.ManagedThreadId });
							}
							finally
							{
								ULS.SendTraceTag(1597825U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} wants to release the outer semaphore", new object[] { Thread.CurrentThread.ManagedThreadId });
								int num = SPAppInstallationJobDefinition.taskExecutorOuterSemaphore.Release();
								flag = true;
								ULS.SendTraceTag(1597826U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} has released the outer sempahore; Release returned {1}", new object[]
								{
									Thread.CurrentThread.ManagedThreadId,
									num
								});
							}
							ULS.SendTraceTag(1597827U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} wants to release the inner semaphore", new object[] { Thread.CurrentThread.ManagedThreadId });
						}
						ULS.SendTraceTag(1597828U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} has released the inner semaphore", new object[] { Thread.CurrentThread.ManagedThreadId });
						return;
					}
					finally
					{
						if (!flag)
						{
							SPAppInstallationJobDefinition.taskExecutorOuterSemaphore.Release();
						}
					}
				}
				ULS.SendTraceTag(1597829U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} could not get an outer semaphore; two other threads must have them", new object[] { Thread.CurrentThread.ManagedThreadId });
			}
		}

		// Token: 0x06004173 RID: 16755 RVA: 0x0020AE2C File Offset: 0x0020902C
		private static void EnsureFileSystemWatcher()
		{
			ULS.SendTraceTag(1597830U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: EnsureFileSystemWatcher - Ensuring watcher");
			if (!SPAppInstallationJobDefinition.fileSystemWatcherInitialized)
			{
				lock (SPAppInstallationJobDefinition.fileSystemWatcherInitializeLock)
				{
					if (!SPAppInstallationJobDefinition.fileSystemWatcherInitialized)
					{
						ULS.SendTraceTag(1597831U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppInstallationJobDefinition: EnsureFileSystemWatcher - Creating watcher");
						SPAppInstallationJobDefinition.InitializeFileSystemWatcher();
						SPAppInstallationJobDefinition.fileSystemWatcherInitialized = true;
					}
				}
			}
		}

		// Token: 0x06004174 RID: 16756 RVA: 0x0020AEAC File Offset: 0x002090AC
		private static void InitializeFileSystemWatcher()
		{
			SPAppFileSystemUtility.ElevateToCreateAppInstallationTimerJobMonitoredFolderIfNotExists();
			SPAppInstallationJobDefinition.timerServiceMonitoringWatcher = new FileSystemWatcher(SPAppFileSystemUtility.AppInstallationTimerJobMonitoredFileFolderPath, "*.txt");
			SPAppInstallationJobDefinition.timerServiceMonitoringWatcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime;
			SPAppInstallationJobDefinition.timerServiceMonitoringWatcher.Changed += SPAppInstallationJobDefinition.OnChanged;
			SPAppInstallationJobDefinition.timerServiceMonitoringWatcher.Created += SPAppInstallationJobDefinition.OnChanged;
			SPAppInstallationJobDefinition.timerServiceMonitoringWatcher.Error += SPAppInstallationJobDefinition.OnError;
			SPAppInstallationJobDefinition.timerServiceMonitoringWatcher.EnableRaisingEvents = true;
		}

		// Token: 0x06004175 RID: 16757 RVA: 0x0020AF2C File Offset: 0x0020912C
		private static void OnChanged(object source, FileSystemEventArgs e)
		{
			try
			{
				ULS.SendTraceTag(1597832U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: OnChanged");
				string name = e.Name;
				ULS.SendTraceTag(2143304U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: OnChanged - changed file is {0}", new object[] { name });
				string text = name.Substring(0, name.Length - 4);
				Guid guid;
				Guid.TryParse(text, out guid);
				TaskExecutor.PrioritizeDatabase(guid);
				SPAppInstallationJobDefinition.RunFromFileSystemWatcher(true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1597833U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppInstallationJobDefinition: OnChanged - Failed to retrieve and execute job definition. Exception: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06004176 RID: 16758 RVA: 0x0020AFE0 File Offset: 0x002091E0
		internal static void OnError(object source, ErrorEventArgs e)
		{
			try
			{
				ULS.SendTraceTag(2220936U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: OnError");
				ULS.SendTraceTag(2220937U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: OnError - source exception: {0}", new object[] { e.GetException().ToString() });
				SPAppInstallationJobDefinition.RunFromFileSystemWatcher(false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2220938U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppInstallationJobDefinition: Error - Failed to retrieve and execute job definition. Exception: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06004177 RID: 16759 RVA: 0x0020B074 File Offset: 0x00209274
		private static void RunFromFileSystemWatcher(bool priorityOnly)
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			SPTimerService timerService = localOrThrow.TimerService;
			if (timerService == null)
			{
				ULS.SendTraceTag(2143303U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppInstallationJobDefinition: RunFromFileSystemWatcher - Timer service unavailable");
				return;
			}
			SPJobDefinitionCollection jobDefinitions = timerService.JobDefinitions;
			SPPersistedObject value = jobDefinitions.GetValue(typeof(SPAppInstallationJobDefinition), "job-app-installation");
			SPAppInstallationJobDefinition spappInstallationJobDefinition = (SPAppInstallationJobDefinition)value;
			try
			{
				spappInstallationJobDefinition.priorityOnly = priorityOnly;
				SPTimerJobInvokeInternal.InvokeAdminCmdLineJob(spappInstallationJobDefinition);
			}
			finally
			{
				spappInstallationJobDefinition.priorityOnly = false;
			}
		}

		// Token: 0x06004178 RID: 16760 RVA: 0x0020B100 File Offset: 0x00209300
		protected override bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
		{
			ULS.SendTraceTag(4215959U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ProcessWorkItems: Processing {0} recycle bin retention work items for app instances.", new object[] { workItems.Count });
			foreach (object obj in workItems)
			{
				SPWorkItem spworkItem = (SPWorkItem)obj;
				ULS.SendTraceTag(4215960U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: ProcessWorkItems: The retention period for app instance {0} has expired. Uninstalling the app on site {1}", new object[] { spworkItem.ItemGuid, spworkItem.SiteId });
				using (SPSite spsite = new SPSite(spworkItem.SiteId))
				{
					Guid itemGuid = spworkItem.ItemGuid;
					SPAppInstance spappInstance = null;
					if (SPAppCatalog.TryGetAppInstance(spsite, itemGuid, out spappInstance))
					{
						try
						{
							if (spappInstance.Status == SPAppInstanceStatus.Recycled)
							{
								if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPPLATCheckInstalledAppBeforeUninstall))
								{
									ULS.SendTraceTag(17884420U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: ProcessWorkItems: Check installed app instances before uninstalling app instance. Site Id: '{0}', App Product id: '{1}', App instance id: '{2}'.", new object[]
									{
										spsite.ID,
										spappInstance.App.ProductId,
										itemGuid
									});
									SPWeb spweb = spsite.OpenWeb(spappInstance.WebId);
									bool flag = SPAppCatalog.GetAppInstancesByProductId(spweb, spappInstance.ProductId).Count > 0;
									if (flag)
									{
										SPUserEngagement.WriteLog("TimerJobUninstallDisabledIfAppInstalled", new Dictionary<string, object>
										{
											{ "Site Id", spsite.ID },
											{
												"Product ID",
												spappInstance.App.ProductId
											},
											{ "App Instance to remove Id", itemGuid }
										});
										ULS.SendTraceTag(17884421U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: ProcessWorkItems: Timer Job uninstall disabled if app is installed. Site Id: '{0}', App Product id: '{1}', App instance id: '{2}'.", new object[]
										{
											spsite.ID,
											spappInstance.App.ProductId,
											itemGuid
										});
										spworkItem.Delete();
									}
									else
									{
										this.UninstallApp(itemGuid, spappInstance, spsite);
									}
								}
								else if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPPLATDontUninstallAppAfterRetentionPeriod))
								{
									ULS.SendTraceTag(17884422U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: ProcessWorkItems: App uninstall disabled for retention period job. Site Id: '{0}', App Product id: '{1}', App instance id: '{2}'.", new object[]
									{
										spsite.ID,
										spappInstance.App.ProductId,
										itemGuid
									});
								}
								else
								{
									this.UninstallApp(itemGuid, spappInstance, spsite);
								}
							}
							else
							{
								ULS.SendTraceTag(4215962U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppInstallationJobDefinition: ProcessWorkItems: The retention period for app instance {0} has expired, but the app instance on site {1} is not in the recycled state. Cancelling retention work for this app instance.", new object[] { itemGuid, spworkItem.SiteId });
								spworkItem.Delete();
							}
							continue;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(4215963U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppInstallationJobDefinition: ProcessWorkItems: The retention period for app instance {0} for site {1} has expired, but the app instance failed to uninstall with exception {2}", new object[] { itemGuid, spworkItem.SiteId, ex });
							continue;
						}
					}
					ULS.SendTraceTag(4215964U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppInstallationJobDefinition: ProcessWorkItems: The retention period for app instance {0} has expired, but the app instance could not be found on site {1}", new object[] { itemGuid, spworkItem.SiteId });
					spworkItem.Delete();
				}
			}
			return false;
		}

		// Token: 0x06004179 RID: 16761 RVA: 0x0020B4B4 File Offset: 0x002096B4
		private void UninstallApp(Guid appInstanceId, SPAppInstance appInstance, SPSite site)
		{
			ULS.SendTraceTag(4215961U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: ProcessWorkItems: Found the app instance {0} and it is recycled and the retention period has expired. Uninstalling the app instance.", new object[] { appInstanceId });
			SPApp.SuperuserUninstall(appInstance, site.ID, site.SqlSession, site.ContentDatabaseId);
		}

		// Token: 0x04002A0B RID: 10763
		internal const string DefaultName = "job-app-installation";

		// Token: 0x04002A0C RID: 10764
		private static bool fileSystemWatcherInitialized = false;

		// Token: 0x04002A0D RID: 10765
		private static object fileSystemWatcherInitializeLock = new object();

		// Token: 0x04002A0E RID: 10766
		private static Semaphore taskExecutorOuterSemaphore = new Semaphore(2, 2);

		// Token: 0x04002A0F RID: 10767
		private static object taskExecutorInnerLock = new object();

		// Token: 0x04002A10 RID: 10768
		private static FileSystemWatcher timerServiceMonitoringWatcher = null;

		// Token: 0x04002A11 RID: 10769
		internal bool priorityOnly;

		// Token: 0x04002A12 RID: 10770
		internal static bool AutoExecute = true;
	}
}
