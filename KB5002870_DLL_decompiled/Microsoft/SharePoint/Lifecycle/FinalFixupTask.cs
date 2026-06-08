using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle;

internal sealed class FinalFixupTask : IsolationInvariantTask
{
	internal const string RecycleBinItemId = "RecycleBinItemId";

	internal const string CleanupWorkItemId = "CleanupWorkItemId";

	private FinalFixupTaskState state = new FinalFixupTaskState();

	protected override ITaskData TaskState
	{
		get
		{
			return state;
		}
		set
		{
			state = (FinalFixupTaskState)value;
		}
	}

	public override int GetEstimatedDurationMinutes()
	{
		return 60;
	}

	public override TaskSuccess Rollback()
	{
		PushContentDBErrorToContext();
		SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		if (sPSite != null)
		{
			using (sPSite)
			{
				SPWeb sPWeb = null;
				try
				{
					sPWeb = sPSite.OpenWeb(base.WebId);
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(2242690u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "FinalFixupTask: Rollback: Web '{0}' is not found, skipping rollback", base.WebId);
				}
				if (sPWeb != null)
				{
					using (sPWeb)
					{
						RemoveQuickLaunchLinkIfExists(sPWeb);
					}
				}
				SPDeveloperData.RemoveFromDraftApps(sPSite, base.AppInstanceId);
			}
		}
		using (SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream()))
		{
			IEnumerable<SPAppTask> allTasksForJob = SprocWrappers.GetAllTasksForJob(TaskContext.Current.Session, base.JobId, base.SiteId);
			List<Task> list = new List<Task>();
			foreach (SPAppTask item in allTasksForJob)
			{
				if (item.Operation == SPAppTaskOperation.Deploy || item.Operation == SPAppTaskOperation.CopyAndUpgrade || item.Operation == SPAppTaskOperation.RestoreFromBackupAndUpgradeAndRemove)
				{
					AddUniqueTasks(list, new Task[1] { item.Task });
				}
			}
			SPGraph<SPAppDeploymentGroup> deploymentGroups = sPAppPackage.DeploymentGroups;
			foreach (SPAppDeploymentGroup node in deploymentGroups.Nodes)
			{
				node.AppInstanceId = base.AppInstanceId;
				node.SiteId = base.SiteId;
			}
			IEnumerable<Task> dependencyDestinationsInPackage = GetDependencyDestinationsInPackage(sPAppPackage, sPAppPackage.DeploymentGroups.Nodes);
			AddUniqueTasks(list, dependencyDestinationsInPackage);
			FinalRollbackTasks(list);
			ULS.SendTraceTag(2466632u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Rollback: Completed Fixup");
		}
		RestoreFromRecycleBin();
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	internal static IEnumerable<Task> GetDependencyDestinationsInPackage(SPAppPackage appPackage, IEnumerable<Task> tasks)
	{
		List<Task> list = new List<Task>();
		foreach (SPAppDeploymentGroupDependency dependency in appPackage.Dependencies)
		{
			IEnumerable<Task> destinationTasks = dependency.GetDestinationTasks(tasks);
			AddUniqueTasks(list, destinationTasks);
		}
		return list;
	}

	internal static IEnumerable<Task> ExchangeDependenciesInPackage(SPAppPackage appPackage, IEnumerable<Task> tasks)
	{
		List<Task> list = new List<Task>();
		foreach (SPAppDeploymentGroupDependency dependency in appPackage.Dependencies)
		{
			IEnumerable<Task> destinationTasks = dependency.GetDestinationTasks(tasks);
			dependency.Exchange(tasks);
			AddUniqueTasks(list, destinationTasks);
		}
		return list;
	}

	private static void AddUniqueTasks(List<Task> aggregated, IEnumerable<Task> incremental)
	{
		foreach (Task item in incremental)
		{
			bool flag = false;
			foreach (Task item2 in aggregated)
			{
				if (item.IsolationKey == item2.IsolationKey)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				aggregated.Add(item);
			}
		}
	}

	internal void FinalDeployTasks(IEnumerable<Task> tasks)
	{
		Dictionary<string, ITokenValue> dictionary = new Dictionary<string, ITokenValue>();
		foreach (Task task in tasks)
		{
			if (task is IFinalDeploy finalDeploy)
			{
				finalDeploy.FinalDeploy();
			}
			if (!(task is ITokenSource tokenSource))
			{
				continue;
			}
			foreach (KeyValuePair<string, ITokenValue> token in tokenSource.GetTokens())
			{
				dictionary.Add(token.Key, token.Value);
			}
		}
		CommitTokens(dictionary);
		foreach (Task task2 in tasks)
		{
			if (task2 is ITokenDestination tokenDestination)
			{
				tokenDestination.SetTokens(dictionary);
			}
		}
	}

	internal void FinalRollbackTasks(IEnumerable<Task> tasks)
	{
		foreach (Task task in tasks)
		{
			if (task is IFinalDeploy finalDeploy)
			{
				finalDeploy.FinalRollback();
			}
		}
	}

	private void CommitTokens(Dictionary<string, ITokenValue> tokens)
	{
		PushContentDBErrorToContext();
		using (SPSite sPSite = new SPSite(base.SiteId))
		{
			foreach (KeyValuePair<string, ITokenValue> token in tokens)
			{
				string key = token.Key;
				ITokenValue value = token.Value;
				if (value is StringTokenValue stringTokenValue)
				{
					ULS.SendTraceTag(2143307u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "FinalFixupTask: CommitTokens: Storing string token {0} = {1}", key, stringTokenValue.Value);
					SprocWrappers.SetAppRuntimeSubstitutionString(sPSite.SqlSession, base.AppInstanceId, key, stringTokenValue.Value, sPSite.ID);
				}
				else
				{
					WebIdTokenValue webIdTokenValue = value as WebIdTokenValue;
					ULS.SendTraceTag(2143308u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "FinalFixupTask: CommitTokens: Storing webId token {0} = {1}", key, webIdTokenValue.Value);
					SprocWrappers.SetAppRuntimeSubstitutionWebId(sPSite.SqlSession, base.AppInstanceId, key, webIdTokenValue.Value, sPSite.ID);
				}
			}
			ULS.SendTraceTag(2143309u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: CommitTokens: Marking metadata Installed");
			SprocWrappers.SetAppRuntimeMetadataInstalled(sPSite.SqlSession, base.AppInstanceId, installed: true, base.SiteId);
		}
		PopErrorFromContext();
	}

	public override TaskSuccess Deploy()
	{
		PushContentDBErrorToContext();
		using (SPSite sPSite = new SPSite(base.SiteId))
		{
			using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream());
			IEnumerable<SPAppTask> allTasksForJob = SprocWrappers.GetAllTasksForJob(sPSite.SqlSession, base.JobId, sPSite.ID);
			List<Task> list = new List<Task>();
			foreach (SPAppTask item in allTasksForJob)
			{
				if ((item.Operation == SPAppTaskOperation.Deploy || item.Operation == SPAppTaskOperation.CopyAndUpgrade || item.Operation == SPAppTaskOperation.RestoreFromBackupAndUpgradeAndRemove) && !item.IsRollback)
				{
					list.Add(item.Task);
				}
			}
			IEnumerable<SPAppDeploymentGroup> nodes = sPAppPackage.DeploymentGroups.Nodes;
			foreach (SPAppDeploymentGroup item2 in nodes)
			{
				item2.AppInstanceId = base.AppInstanceId;
				item2.SiteId = base.SiteId;
			}
			List<Task> list2 = new List<Task>(list);
			AddUniqueTasks(list2, sPAppPackage.DeploymentGroups.Nodes);
			IEnumerable<Task> incremental = ExchangeDependenciesInPackage(sPAppPackage, list2);
			SPAppManifest appManifest = sPAppPackage.AppManifest;
			AddUniqueTasks(list, incremental);
			FinalDeployTasks(list);
			SPAppInstance.SetLaunchUrlById(appManifest.StartPageUrl, base.SiteId, base.AppInstanceId);
			SPAppInstance.SetSettingsPageUrlById(appManifest.SettingsPageUrl, base.SiteId, base.AppInstanceId);
			SPDeveloperData sPDeveloperData = null;
			using (SPWeb web = sPSite.OpenWeb(base.WebId))
			{
				sPDeveloperData = SPDeveloperData.GetSPDeveloperData(sPSite, web);
			}
			sPDeveloperData?.AddToDraftApps(base.AppInstanceId);
			ULS.SendTraceTag(2143310u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Deploy: Completed Fixup");
		}
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	private void RemoveQuickLaunchLinkIfExists(SPWeb targetWeb)
	{
		PushContentDBErrorToContext();
		SPNavigation navigation = targetWeb.Navigation;
		SPNavigationNodeCollection quickLaunch = navigation.QuickLaunch;
		if (quickLaunch != null)
		{
			string value = "LaunchApp('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.AppInstanceId.ToString("D"));
			string value2 = "LaunchApp(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.AppInstanceId.ToString("D"));
			foreach (SPNavigationNode item in quickLaunch)
			{
				if (item.Url.StartsWith(value, StringComparison.OrdinalIgnoreCase) || item.Url.StartsWith(value2, StringComparison.OrdinalIgnoreCase))
				{
					item.Delete();
				}
			}
		}
		else
		{
			ULS.SendTraceTag(312966u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Task {0} of type {1} in job {2} could not find QuickLaunch on web {3} during rollback for instance {4}. This may be because a template is not applied to this site.", base.DatabaseTaskId, GetType().FullName, base.JobId, targetWeb.Url, base.AppInstanceId);
		}
		PopErrorFromContext();
	}

	public override TaskSuccess Recycle()
	{
		ULS.SendTraceTag(4215968u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Recycle: Started Fixup for app instance {0}", base.AppInstanceId);
		using (SPSite sPSite = new SPSite(base.SiteId))
		{
			using SPWeb sPWeb = sPSite.OpenWeb(base.WebId);
			SPAppInstance appInstance = SPAppCatalog.GetAppInstance(sPWeb, base.AppInstanceId);
			string appInstallationProperty = GetAppInstallationProperty("RecycleBinItemId");
			if (string.IsNullOrEmpty(appInstallationProperty))
			{
				ULS.SendTraceTag(4215969u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Recycle: Adding app instance {0} to the recycle bin", base.AppInstanceId);
				SetAppInstallationProperty("RecycleBinItemId", SprocWrappers.RecycleApp(sPWeb.Site.SqlSession, appInstance.Id, appInstance.Title, sPWeb.Site.ID, sPWeb.ID, (base.User == null) ? sPWeb.CurrentUser.ID : base.User.ID).ToString());
				ULS.SendTraceTag(4215970u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Recycle: Added app instance {0} to the recycle bin", base.AppInstanceId);
			}
			string appInstallationProperty2 = GetAppInstallationProperty("CleanupWorkItemId");
			if (string.IsNullOrEmpty(appInstallationProperty2))
			{
				ULS.SendTraceTag(4215971u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Recycle: Adding retention work item from scheduled work items table for app: {0} on web {1}", base.AppInstanceId, sPWeb.ID);
				SPWorkItemCollection sPWorkItemCollection = new SPWorkItemCollection(sPSite, sPWeb, null, SPAppInstallationJobDefinition.AppUninstallFromRecycleBinWIType, Guid.Empty);
				SPWorkItem sPWorkItem = sPWorkItemCollection.Add(DateTime.UtcNow.AddDays(sPSite.WebApplication.RecycleBinRetentionPeriod), Guid.NewGuid(), SPAppInstallationJobDefinition.AppUninstallFromRecycleBinWIType, 1, Guid.NewGuid(), base.AppInstanceId, rememberWebId: false, (base.User == null) ? sPWeb.CurrentUser.ID : base.User.ID, null, null, inProgress: false);
				SetAppInstallationProperty("CleanupWorkItemId", sPWorkItem.Id.ToString());
				ULS.SendTraceTag(4216000u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Recycle: Added retention work item from scheduled work items table for app: {0} on web {1}", base.AppInstanceId, sPWeb.ID);
			}
		}
		ULS.SendTraceTag(4216001u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Recycle: Completed Fixup for app instance {0}", base.AppInstanceId);
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess RestoreFromRecycleBin()
	{
		ULS.SendTraceTag(4216002u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: RestoreFromRecycleBin: Restoring app instance {0} from the recycle bin", base.AppInstanceId);
		SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		if (sPSite != null)
		{
			using (sPSite)
			{
				string appInstallationProperty = GetAppInstallationProperty("RecycleBinItemId");
				if (!string.IsNullOrEmpty(appInstallationProperty))
				{
					Guid recycleBinItemId = Guid.Parse(appInstallationProperty);
					ULS.SendTraceTag(4216003u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: RestoreFromRecycleBin: Removing app instance {0}'s recycle bin item from the recycle bin", base.AppInstanceId);
					SprocWrappers.RestoreAppFromRecycleBin(sPSite.SqlSession, recycleBinItemId);
					SetAppInstallationProperty("RecycleBinItemId", null);
					ULS.SendTraceTag(4216004u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: RestoreFromRecycleBin: Removed app instance {0}'s recycle bin item from the recycle bin", base.AppInstanceId);
				}
				ULS.SendTraceTag(4216005u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: RestoreFromRecycleBin: Removing retention work item from scheduled work items table for app: {0} on site {1}", base.AppInstanceId, sPSite.ID);
				string appInstallationProperty2 = GetAppInstallationProperty("CleanupWorkItemId");
				if (!string.IsNullOrEmpty(appInstallationProperty2))
				{
					Guid workItemId = Guid.Parse(appInstallationProperty2);
					SPWorkItemCollection sPWorkItemCollection = new SPWorkItemCollection(sPSite, SPAppInstallationJobDefinition.AppUninstallFromRecycleBinWIType);
					if (sPWorkItemCollection.Contains(workItemId))
					{
						sPWorkItemCollection.DeleteWorkItem(sPSite.ID, workItemId);
						ULS.SendTraceTag(4216006u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: RestoreFromRecycleBin: Removed retention work item from scheduled work items table for app: {0} on site {1}", base.AppInstanceId, sPSite.ID);
					}
					SetAppInstallationProperty("CleanupWorkItemId", null);
				}
			}
		}
		ULS.SendTraceTag(4216007u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: RestoreFromRecycleBin: Restored app instance {0} from the recycle bin", base.AppInstanceId);
		return new BooleanTaskSuccess(s: true);
	}
}
