using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006E2 RID: 1762
	internal sealed class FinalFixupTask : IsolationInvariantTask
	{
		// Token: 0x060044C7 RID: 17607 RVA: 0x0021DF75 File Offset: 0x0021C175
		public override int GetEstimatedDurationMinutes()
		{
			return 60;
		}

		// Token: 0x060044C8 RID: 17608 RVA: 0x0021DF7C File Offset: 0x0021C17C
		public override TaskSuccess Rollback()
		{
			base.PushContentDBErrorToContext();
			SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
			if (spsite != null)
			{
				using (spsite)
				{
					SPWeb spweb = null;
					try
					{
						spweb = spsite.OpenWeb(base.WebId);
					}
					catch (FileNotFoundException)
					{
						ULS.SendTraceTag(2242690U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "FinalFixupTask: Rollback: Web '{0}' is not found, skipping rollback", new object[] { base.WebId });
					}
					if (spweb != null)
					{
						using (spweb)
						{
							this.RemoveQuickLaunchLinkIfExists(spweb);
						}
					}
					SPDeveloperData.RemoveFromDraftApps(spsite, base.AppInstanceId);
				}
			}
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
			{
				IEnumerable<SPAppTask> allTasksForJob = SprocWrappers.GetAllTasksForJob(TaskContext.Current.Session, base.JobId, base.SiteId);
				List<Task> list = new List<Task>();
				foreach (SPAppTask spappTask in allTasksForJob)
				{
					if (spappTask.Operation == SPAppTaskOperation.Deploy || spappTask.Operation == SPAppTaskOperation.CopyAndUpgrade || spappTask.Operation == SPAppTaskOperation.RestoreFromBackupAndUpgradeAndRemove)
					{
						FinalFixupTask.AddUniqueTasks(list, new Task[] { spappTask.Task });
					}
				}
				SPGraph<SPAppDeploymentGroup> deploymentGroups = spappPackage.DeploymentGroups;
				foreach (SPAppDeploymentGroup spappDeploymentGroup in deploymentGroups.Nodes)
				{
					spappDeploymentGroup.AppInstanceId = base.AppInstanceId;
					spappDeploymentGroup.SiteId = base.SiteId;
				}
				IEnumerable<Task> dependencyDestinationsInPackage = FinalFixupTask.GetDependencyDestinationsInPackage(spappPackage, spappPackage.DeploymentGroups.Nodes);
				FinalFixupTask.AddUniqueTasks(list, dependencyDestinationsInPackage);
				this.FinalRollbackTasks(list);
				ULS.SendTraceTag(2466632U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Rollback: Completed Fixup");
			}
			this.RestoreFromRecycleBin();
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x060044C9 RID: 17609 RVA: 0x0021E1F4 File Offset: 0x0021C3F4
		internal static IEnumerable<Task> GetDependencyDestinationsInPackage(SPAppPackage appPackage, IEnumerable<Task> tasks)
		{
			List<Task> list = new List<Task>();
			foreach (SPAppDeploymentGroupDependency spappDeploymentGroupDependency in appPackage.Dependencies)
			{
				IEnumerable<Task> destinationTasks = spappDeploymentGroupDependency.GetDestinationTasks(tasks);
				FinalFixupTask.AddUniqueTasks(list, destinationTasks);
			}
			return list;
		}

		// Token: 0x060044CA RID: 17610 RVA: 0x0021E250 File Offset: 0x0021C450
		internal static IEnumerable<Task> ExchangeDependenciesInPackage(SPAppPackage appPackage, IEnumerable<Task> tasks)
		{
			List<Task> list = new List<Task>();
			foreach (SPAppDeploymentGroupDependency spappDeploymentGroupDependency in appPackage.Dependencies)
			{
				IEnumerable<Task> destinationTasks = spappDeploymentGroupDependency.GetDestinationTasks(tasks);
				spappDeploymentGroupDependency.Exchange(tasks);
				FinalFixupTask.AddUniqueTasks(list, destinationTasks);
			}
			return list;
		}

		// Token: 0x060044CB RID: 17611 RVA: 0x0021E2B4 File Offset: 0x0021C4B4
		private static void AddUniqueTasks(List<Task> aggregated, IEnumerable<Task> incremental)
		{
			foreach (Task task in incremental)
			{
				bool flag = false;
				foreach (Task task2 in aggregated)
				{
					if (task.IsolationKey == task2.IsolationKey)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					aggregated.Add(task);
				}
			}
		}

		// Token: 0x060044CC RID: 17612 RVA: 0x0021E350 File Offset: 0x0021C550
		internal void FinalDeployTasks(IEnumerable<Task> tasks)
		{
			Dictionary<string, ITokenValue> dictionary = new Dictionary<string, ITokenValue>();
			foreach (Task task in tasks)
			{
				IFinalDeploy finalDeploy = task as IFinalDeploy;
				if (finalDeploy != null)
				{
					finalDeploy.FinalDeploy();
				}
				ITokenSource tokenSource = task as ITokenSource;
				if (tokenSource != null)
				{
					foreach (KeyValuePair<string, ITokenValue> keyValuePair in tokenSource.GetTokens())
					{
						dictionary.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
			}
			this.CommitTokens(dictionary);
			foreach (Task task2 in tasks)
			{
				ITokenDestination tokenDestination = task2 as ITokenDestination;
				if (tokenDestination != null)
				{
					tokenDestination.SetTokens(dictionary);
				}
			}
		}

		// Token: 0x060044CD RID: 17613 RVA: 0x0021E45C File Offset: 0x0021C65C
		internal void FinalRollbackTasks(IEnumerable<Task> tasks)
		{
			foreach (Task task in tasks)
			{
				IFinalDeploy finalDeploy = task as IFinalDeploy;
				if (finalDeploy != null)
				{
					finalDeploy.FinalRollback();
				}
			}
		}

		// Token: 0x060044CE RID: 17614 RVA: 0x0021E4B0 File Offset: 0x0021C6B0
		private void CommitTokens(Dictionary<string, ITokenValue> tokens)
		{
			base.PushContentDBErrorToContext();
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				foreach (KeyValuePair<string, ITokenValue> keyValuePair in tokens)
				{
					string key = keyValuePair.Key;
					ITokenValue value = keyValuePair.Value;
					StringTokenValue stringTokenValue = value as StringTokenValue;
					if (stringTokenValue != null)
					{
						ULS.SendTraceTag(2143307U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "FinalFixupTask: CommitTokens: Storing string token {0} = {1}", new object[] { key, stringTokenValue.Value });
						SprocWrappers.SetAppRuntimeSubstitutionString(spsite.SqlSession, base.AppInstanceId, key, stringTokenValue.Value, spsite.ID);
					}
					else
					{
						WebIdTokenValue webIdTokenValue = value as WebIdTokenValue;
						ULS.SendTraceTag(2143308U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "FinalFixupTask: CommitTokens: Storing webId token {0} = {1}", new object[] { key, webIdTokenValue.Value });
						SprocWrappers.SetAppRuntimeSubstitutionWebId(spsite.SqlSession, base.AppInstanceId, key, webIdTokenValue.Value, spsite.ID);
					}
				}
				ULS.SendTraceTag(2143309U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: CommitTokens: Marking metadata Installed");
				SprocWrappers.SetAppRuntimeMetadataInstalled(spsite.SqlSession, base.AppInstanceId, true, base.SiteId);
			}
			base.PopErrorFromContext();
		}

		// Token: 0x060044CF RID: 17615 RVA: 0x0021E640 File Offset: 0x0021C840
		public override TaskSuccess Deploy()
		{
			base.PushContentDBErrorToContext();
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
				{
					IEnumerable<SPAppTask> allTasksForJob = SprocWrappers.GetAllTasksForJob(spsite.SqlSession, base.JobId, spsite.ID);
					List<Task> list = new List<Task>();
					foreach (SPAppTask spappTask in allTasksForJob)
					{
						if ((spappTask.Operation == SPAppTaskOperation.Deploy || spappTask.Operation == SPAppTaskOperation.CopyAndUpgrade || spappTask.Operation == SPAppTaskOperation.RestoreFromBackupAndUpgradeAndRemove) && !spappTask.IsRollback)
						{
							list.Add(spappTask.Task);
						}
					}
					IEnumerable<SPAppDeploymentGroup> nodes = spappPackage.DeploymentGroups.Nodes;
					foreach (SPAppDeploymentGroup spappDeploymentGroup in nodes)
					{
						spappDeploymentGroup.AppInstanceId = base.AppInstanceId;
						spappDeploymentGroup.SiteId = base.SiteId;
					}
					List<Task> list2 = new List<Task>(list);
					FinalFixupTask.AddUniqueTasks(list2, spappPackage.DeploymentGroups.Nodes);
					IEnumerable<Task> enumerable = FinalFixupTask.ExchangeDependenciesInPackage(spappPackage, list2);
					SPAppManifest appManifest = spappPackage.AppManifest;
					FinalFixupTask.AddUniqueTasks(list, enumerable);
					this.FinalDeployTasks(list);
					SPAppInstance.SetLaunchUrlById(appManifest.StartPageUrl, base.SiteId, base.AppInstanceId);
					SPAppInstance.SetSettingsPageUrlById(appManifest.SettingsPageUrl, base.SiteId, base.AppInstanceId);
					SPDeveloperData spdeveloperData = null;
					using (SPWeb spweb = spsite.OpenWeb(base.WebId))
					{
						spdeveloperData = SPDeveloperData.GetSPDeveloperData(spsite, spweb);
					}
					if (spdeveloperData != null)
					{
						spdeveloperData.AddToDraftApps(base.AppInstanceId);
					}
					ULS.SendTraceTag(2143310U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Deploy: Completed Fixup");
				}
			}
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x170012E3 RID: 4835
		// (get) Token: 0x060044D0 RID: 17616 RVA: 0x0021E89C File Offset: 0x0021CA9C
		// (set) Token: 0x060044D1 RID: 17617 RVA: 0x0021E8A4 File Offset: 0x0021CAA4
		protected override ITaskData TaskState
		{
			get
			{
				return this.state;
			}
			set
			{
				this.state = (FinalFixupTaskState)value;
			}
		}

		// Token: 0x060044D2 RID: 17618 RVA: 0x0021E8B4 File Offset: 0x0021CAB4
		private void RemoveQuickLaunchLinkIfExists(SPWeb targetWeb)
		{
			base.PushContentDBErrorToContext();
			SPNavigation navigation = targetWeb.Navigation;
			SPNavigationNodeCollection quickLaunch = navigation.QuickLaunch;
			if (quickLaunch != null)
			{
				string text = "LaunchApp('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.AppInstanceId.ToString("D"));
				string text2 = "LaunchApp(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.AppInstanceId.ToString("D"));
				using (IEnumerator enumerator = quickLaunch.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						SPNavigationNode spnavigationNode = (SPNavigationNode)obj;
						if (spnavigationNode.Url.StartsWith(text, StringComparison.OrdinalIgnoreCase) || spnavigationNode.Url.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
						{
							spnavigationNode.Delete();
						}
					}
					goto IL_0127;
				}
			}
			ULS.SendTraceTag(312966U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Task {0} of type {1} in job {2} could not find QuickLaunch on web {3} during rollback for instance {4}. This may be because a template is not applied to this site.", new object[]
			{
				base.DatabaseTaskId,
				base.GetType().FullName,
				base.JobId,
				targetWeb.Url,
				base.AppInstanceId
			});
			IL_0127:
			base.PopErrorFromContext();
		}

		// Token: 0x060044D3 RID: 17619 RVA: 0x0021EA00 File Offset: 0x0021CC00
		public override TaskSuccess Recycle()
		{
			ULS.SendTraceTag(4215968U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Recycle: Started Fixup for app instance {0}", new object[] { base.AppInstanceId });
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(base.WebId))
				{
					SPAppInstance appInstance = SPAppCatalog.GetAppInstance(spweb, base.AppInstanceId);
					string appInstallationProperty = base.GetAppInstallationProperty("RecycleBinItemId");
					if (string.IsNullOrEmpty(appInstallationProperty))
					{
						ULS.SendTraceTag(4215969U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Recycle: Adding app instance {0} to the recycle bin", new object[] { base.AppInstanceId });
						base.SetAppInstallationProperty("RecycleBinItemId", SprocWrappers.RecycleApp(spweb.Site.SqlSession, appInstance.Id, appInstance.Title, spweb.Site.ID, spweb.ID, (base.User == null) ? spweb.CurrentUser.ID : base.User.ID).ToString());
						ULS.SendTraceTag(4215970U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Recycle: Added app instance {0} to the recycle bin", new object[] { base.AppInstanceId });
					}
					string appInstallationProperty2 = base.GetAppInstallationProperty("CleanupWorkItemId");
					if (string.IsNullOrEmpty(appInstallationProperty2))
					{
						ULS.SendTraceTag(4215971U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Recycle: Adding retention work item from scheduled work items table for app: {0} on web {1}", new object[] { base.AppInstanceId, spweb.ID });
						SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(spsite, spweb, null, SPAppInstallationJobDefinition.AppUninstallFromRecycleBinWIType, Guid.Empty);
						SPWorkItem spworkItem = spworkItemCollection.Add(DateTime.UtcNow.AddDays((double)spsite.WebApplication.RecycleBinRetentionPeriod), Guid.NewGuid(), SPAppInstallationJobDefinition.AppUninstallFromRecycleBinWIType, 1, Guid.NewGuid(), base.AppInstanceId, false, (base.User == null) ? spweb.CurrentUser.ID : base.User.ID, null, null, false);
						base.SetAppInstallationProperty("CleanupWorkItemId", spworkItem.Id.ToString());
						ULS.SendTraceTag(4216000U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Recycle: Added retention work item from scheduled work items table for app: {0} on web {1}", new object[] { base.AppInstanceId, spweb.ID });
					}
				}
			}
			ULS.SendTraceTag(4216001U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: Recycle: Completed Fixup for app instance {0}", new object[] { base.AppInstanceId });
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x060044D4 RID: 17620 RVA: 0x0021ECE8 File Offset: 0x0021CEE8
		public override TaskSuccess RestoreFromRecycleBin()
		{
			ULS.SendTraceTag(4216002U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: RestoreFromRecycleBin: Restoring app instance {0} from the recycle bin", new object[] { base.AppInstanceId });
			SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
			if (spsite != null)
			{
				using (spsite)
				{
					string appInstallationProperty = base.GetAppInstallationProperty("RecycleBinItemId");
					if (!string.IsNullOrEmpty(appInstallationProperty))
					{
						Guid guid = Guid.Parse(appInstallationProperty);
						ULS.SendTraceTag(4216003U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: RestoreFromRecycleBin: Removing app instance {0}'s recycle bin item from the recycle bin", new object[] { base.AppInstanceId });
						SprocWrappers.RestoreAppFromRecycleBin(spsite.SqlSession, guid);
						base.SetAppInstallationProperty("RecycleBinItemId", null);
						ULS.SendTraceTag(4216004U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: RestoreFromRecycleBin: Removed app instance {0}'s recycle bin item from the recycle bin", new object[] { base.AppInstanceId });
					}
					ULS.SendTraceTag(4216005U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: RestoreFromRecycleBin: Removing retention work item from scheduled work items table for app: {0} on site {1}", new object[] { base.AppInstanceId, spsite.ID });
					string appInstallationProperty2 = base.GetAppInstallationProperty("CleanupWorkItemId");
					if (!string.IsNullOrEmpty(appInstallationProperty2))
					{
						Guid guid2 = Guid.Parse(appInstallationProperty2);
						SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(spsite, SPAppInstallationJobDefinition.AppUninstallFromRecycleBinWIType);
						if (spworkItemCollection.Contains(guid2))
						{
							spworkItemCollection.DeleteWorkItem(spsite.ID, guid2);
							ULS.SendTraceTag(4216006U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: RestoreFromRecycleBin: Removed retention work item from scheduled work items table for app: {0} on site {1}", new object[] { base.AppInstanceId, spsite.ID });
						}
						base.SetAppInstallationProperty("CleanupWorkItemId", null);
					}
				}
			}
			ULS.SendTraceTag(4216007U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinalFixupTask: RestoreFromRecycleBin: Restored app instance {0} from the recycle bin", new object[] { base.AppInstanceId });
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x04002BA2 RID: 11170
		internal const string RecycleBinItemId = "RecycleBinItemId";

		// Token: 0x04002BA3 RID: 11171
		internal const string CleanupWorkItemId = "CleanupWorkItemId";

		// Token: 0x04002BA4 RID: 11172
		private FinalFixupTaskState state = new FinalFixupTaskState();
	}
}
