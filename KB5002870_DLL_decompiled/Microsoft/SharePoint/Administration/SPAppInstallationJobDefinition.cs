using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAppInstallationJobDefinition : SPWorkItemJobDefinition
{
	internal const string DefaultName = "job-app-installation";

	private static bool fileSystemWatcherInitialized = false;

	private static object fileSystemWatcherInitializeLock = new object();

	private static Semaphore taskExecutorOuterSemaphore = new Semaphore(2, 2);

	private static object taskExecutorInnerLock = new object();

	private static FileSystemWatcher timerServiceMonitoringWatcher = null;

	internal bool priorityOnly;

	internal static bool AutoExecute = true;

	internal static Guid AppUninstallFromRecycleBinWIType => new Guid("639dc91d-be63-4253-a3d1-c9537436ffb1");

	public override string DisplayName => SPResource.GetString("AppLifecycleOM_InstallationJobDefinitionDisplayName");

	public override string Description => SPResource.GetString("AppLifecycleOM_InstallationJobDefinitionDescription");

	public override bool AutoDeleteWorkItemWhenException => false;

	public SPAppInstallationJobDefinition()
	{
	}

	internal SPAppInstallationJobDefinition(SPService parentService, string jobName)
		: base(jobName, parentService)
	{
	}

	public override Guid WorkItemType()
	{
		return AppUninstallFromRecycleBinWIType;
	}

	internal static bool CheckForPermissionsToSchedule()
	{
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		SPService timerService = localOrThrow.TimerService;
		if (null == timerService)
		{
			return false;
		}
		return timerService.PersistedStoreProvider.DoesCurrentUserHaveWritePermission(null);
	}

	private static void RunNowThisMachine(Guid contentDatabaseId)
	{
		SPAppFileSystemUtility.ElevateToTouchAppInstallationTimerJobMonitoredFile(contentDatabaseId);
	}

	public static void ScheduleNow(Guid contentDatabaseId, SPWeb web)
	{
		if (web != null)
		{
			web.Site.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPAppInstallationQueueJobDefinition.SPAppInstallationQueueWorkItemType, Guid.Empty, web.ID, web.Site.ID, 0, fSetWebId: true, Guid.Empty, Guid.Empty, 0, null, contentDatabaseId.ToString(), Guid.Empty, useExponentialRetryBackOff: false, noAdminCheck: true);
			return;
		}
		ULS.SendTraceTag(1597788u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Touching monitor to run now. contentDatabaseId {0}", contentDatabaseId);
		RunNowThisMachine(contentDatabaseId);
		ULS.SendTraceTag(1597789u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Touched monitor to run now. contentDatabaseId {0}", contentDatabaseId);
	}

	public override void Execute(SPJobState jobState)
	{
		EnsureFileSystemWatcher();
		ExecuteInternal(priorityOnly);
		base.Execute(jobState);
	}

	private static void ExecuteInternal(bool priorityDatabasesOnly)
	{
		ULS.SendTraceTag(1597792u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: ExecuteInternal - AutoExecute {0}, priorityDatabasesOnly {1}", AutoExecute, priorityDatabasesOnly);
		if (!AutoExecute)
		{
			return;
		}
		ULS.SendTraceTag(1597793u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} wants outer semaphore", Thread.CurrentThread.ManagedThreadId);
		if (taskExecutorOuterSemaphore.WaitOne(0))
		{
			bool flag = false;
			try
			{
				ULS.SendTraceTag(1597794u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} has outer semaphore, wants inner semaphore", Thread.CurrentThread.ManagedThreadId);
				lock (taskExecutorInnerLock)
				{
					try
					{
						ULS.SendTraceTag(1597795u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} has both semaphores", Thread.CurrentThread.ManagedThreadId);
						TaskExecutor taskExecutor = new TaskExecutor();
						taskExecutor.RunAllQueuedTasks(priorityDatabasesOnly);
						ULS.SendTraceTag(1597824u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} finished with its TaskExecutor", Thread.CurrentThread.ManagedThreadId);
					}
					finally
					{
						ULS.SendTraceTag(1597825u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} wants to release the outer semaphore", Thread.CurrentThread.ManagedThreadId);
						int num = taskExecutorOuterSemaphore.Release();
						flag = true;
						ULS.SendTraceTag(1597826u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} has released the outer sempahore; Release returned {1}", Thread.CurrentThread.ManagedThreadId, num);
					}
					ULS.SendTraceTag(1597827u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} wants to release the inner semaphore", Thread.CurrentThread.ManagedThreadId);
				}
				ULS.SendTraceTag(1597828u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} has released the inner semaphore", Thread.CurrentThread.ManagedThreadId);
				return;
			}
			finally
			{
				if (!flag)
				{
					taskExecutorOuterSemaphore.Release();
				}
			}
		}
		ULS.SendTraceTag(1597829u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ExecuteInternal - Thread {0} could not get an outer semaphore; two other threads must have them", Thread.CurrentThread.ManagedThreadId);
	}

	private static void EnsureFileSystemWatcher()
	{
		ULS.SendTraceTag(1597830u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: EnsureFileSystemWatcher - Ensuring watcher");
		if (fileSystemWatcherInitialized)
		{
			return;
		}
		lock (fileSystemWatcherInitializeLock)
		{
			if (!fileSystemWatcherInitialized)
			{
				ULS.SendTraceTag(1597831u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppInstallationJobDefinition: EnsureFileSystemWatcher - Creating watcher");
				InitializeFileSystemWatcher();
				fileSystemWatcherInitialized = true;
			}
		}
	}

	private static void InitializeFileSystemWatcher()
	{
		SPAppFileSystemUtility.ElevateToCreateAppInstallationTimerJobMonitoredFolderIfNotExists();
		timerServiceMonitoringWatcher = new FileSystemWatcher(SPAppFileSystemUtility.AppInstallationTimerJobMonitoredFileFolderPath, "*.txt");
		timerServiceMonitoringWatcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime;
		timerServiceMonitoringWatcher.Changed += OnChanged;
		timerServiceMonitoringWatcher.Created += OnChanged;
		timerServiceMonitoringWatcher.Error += OnError;
		timerServiceMonitoringWatcher.EnableRaisingEvents = true;
	}

	private static void OnChanged(object source, FileSystemEventArgs e)
	{
		try
		{
			ULS.SendTraceTag(1597832u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: OnChanged");
			string name = e.Name;
			ULS.SendTraceTag(2143304u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: OnChanged - changed file is {0}", name);
			string input = name.Substring(0, name.Length - 4);
			Guid.TryParse(input, out var result);
			TaskExecutor.PrioritizeDatabase(result);
			RunFromFileSystemWatcher(priorityOnly: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1597833u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppInstallationJobDefinition: OnChanged - Failed to retrieve and execute job definition. Exception: {0}", ex.ToString());
		}
	}

	internal static void OnError(object source, ErrorEventArgs e)
	{
		try
		{
			ULS.SendTraceTag(2220936u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: OnError");
			ULS.SendTraceTag(2220937u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: OnError - source exception: {0}", e.GetException().ToString());
			RunFromFileSystemWatcher(priorityOnly: false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2220938u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppInstallationJobDefinition: Error - Failed to retrieve and execute job definition. Exception: {0}", ex.ToString());
		}
	}

	private static void RunFromFileSystemWatcher(bool priorityOnly)
	{
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		SPTimerService timerService = localOrThrow.TimerService;
		if (timerService == null)
		{
			ULS.SendTraceTag(2143303u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppInstallationJobDefinition: RunFromFileSystemWatcher - Timer service unavailable");
			return;
		}
		SPJobDefinitionCollection jobDefinitions = timerService.JobDefinitions;
		SPPersistedObject value = jobDefinitions.GetValue(typeof(SPAppInstallationJobDefinition), "job-app-installation");
		SPAppInstallationJobDefinition sPAppInstallationJobDefinition = (SPAppInstallationJobDefinition)value;
		try
		{
			sPAppInstallationJobDefinition.priorityOnly = priorityOnly;
			SPTimerJobInvokeInternal.InvokeAdminCmdLineJob(sPAppInstallationJobDefinition);
		}
		finally
		{
			sPAppInstallationJobDefinition.priorityOnly = false;
		}
	}

	protected override bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
	{
		ULS.SendTraceTag(4215959u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppInstallationJobDefinition: ProcessWorkItems: Processing {0} recycle bin retention work items for app instances.", workItems.Count);
		foreach (SPWorkItem workItem in workItems)
		{
			ULS.SendTraceTag(4215960u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: ProcessWorkItems: The retention period for app instance {0} has expired. Uninstalling the app on site {1}", workItem.ItemGuid, workItem.SiteId);
			using SPSite sPSite = new SPSite(workItem.SiteId);
			Guid itemGuid = workItem.ItemGuid;
			SPAppInstance instance = null;
			if (SPAppCatalog.TryGetAppInstance(sPSite, itemGuid, out instance))
			{
				try
				{
					if (instance.Status == SPAppInstanceStatus.Recycled)
					{
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPPLATCheckInstalledAppBeforeUninstall))
						{
							ULS.SendTraceTag(17884420u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: ProcessWorkItems: Check installed app instances before uninstalling app instance. Site Id: '{0}', App Product id: '{1}', App instance id: '{2}'.", sPSite.ID, instance.App.ProductId, itemGuid);
							SPWeb web = sPSite.OpenWeb(instance.WebId);
							if (SPAppCatalog.GetAppInstancesByProductId(web, instance.ProductId).Count > 0)
							{
								SPUserEngagement.WriteLog("TimerJobUninstallDisabledIfAppInstalled", new Dictionary<string, object>
								{
									{ "Site Id", sPSite.ID },
									{
										"Product ID",
										instance.App.ProductId
									},
									{ "App Instance to remove Id", itemGuid }
								});
								ULS.SendTraceTag(17884421u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: ProcessWorkItems: Timer Job uninstall disabled if app is installed. Site Id: '{0}', App Product id: '{1}', App instance id: '{2}'.", sPSite.ID, instance.App.ProductId, itemGuid);
								workItem.Delete();
							}
							else
							{
								UninstallApp(itemGuid, instance, sPSite);
							}
						}
						else if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPPLATDontUninstallAppAfterRetentionPeriod))
						{
							ULS.SendTraceTag(17884422u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: ProcessWorkItems: App uninstall disabled for retention period job. Site Id: '{0}', App Product id: '{1}', App instance id: '{2}'.", sPSite.ID, instance.App.ProductId, itemGuid);
						}
						else
						{
							UninstallApp(itemGuid, instance, sPSite);
						}
					}
					else
					{
						ULS.SendTraceTag(4215962u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppInstallationJobDefinition: ProcessWorkItems: The retention period for app instance {0} has expired, but the app instance on site {1} is not in the recycled state. Cancelling retention work for this app instance.", itemGuid, workItem.SiteId);
						workItem.Delete();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4215963u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppInstallationJobDefinition: ProcessWorkItems: The retention period for app instance {0} for site {1} has expired, but the app instance failed to uninstall with exception {2}", itemGuid, workItem.SiteId, ex);
				}
			}
			else
			{
				ULS.SendTraceTag(4215964u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppInstallationJobDefinition: ProcessWorkItems: The retention period for app instance {0} has expired, but the app instance could not be found on site {1}", itemGuid, workItem.SiteId);
				workItem.Delete();
			}
		}
		return false;
	}

	private void UninstallApp(Guid appInstanceId, SPAppInstance appInstance, SPSite site)
	{
		ULS.SendTraceTag(4215961u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppInstallationJobDefinition: ProcessWorkItems: Found the app instance {0} and it is recycled and the retention period has expired. Uninstalling the app instance.", appInstanceId);
		SPApp.SuperuserUninstall(appInstance, site.ID, site.SqlSession, site.ContentDatabaseId);
	}
}
