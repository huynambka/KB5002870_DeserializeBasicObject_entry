using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200069C RID: 1692
	internal sealed class SPAppUpgradeTaskTree : SPAppTaskTree
	{
		// Token: 0x060042BF RID: 17087 RVA: 0x00210EC4 File Offset: 0x0020F0C4
		internal SPAppUpgradeTaskTree(SPGraph<SPAppDeploymentGroup> oldDgTree, SPGraph<SPAppDeploymentGroup> newDgTree, SPAppInstance instance)
		{
			IEnumerable<SPAppDeploymentGroup> nodes = oldDgTree.Nodes;
			IEnumerable<SPAppDeploymentGroup> nodes2 = newDgTree.Nodes;
			IEnumerable<Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>> arcs = oldDgTree.Arcs;
			IEnumerable<Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>> arcs2 = newDgTree.Arcs;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPApp: GetUpgradeTaskTree", new object[0])))
			{
				List<Tuple<SPAppTask, SPAppTask>> list = new List<Tuple<SPAppTask, SPAppTask>>();
				Dictionary<Guid, SPAppDeploymentGroup> dictionary = new Dictionary<Guid, SPAppDeploymentGroup>();
				List<Guid> list2 = new List<Guid>();
				foreach (SPAppDeploymentGroup spappDeploymentGroup in nodes)
				{
					dictionary.Add(spappDeploymentGroup.DeploymentId, spappDeploymentGroup);
					list2.Add(spappDeploymentGroup.DeploymentId);
				}
				Dictionary<Guid, SPAppDeploymentGroup> dictionary2 = new Dictionary<Guid, SPAppDeploymentGroup>();
				List<Guid> list3 = new List<Guid>();
				foreach (SPAppDeploymentGroup spappDeploymentGroup2 in nodes2)
				{
					dictionary2.Add(spappDeploymentGroup2.DeploymentId, spappDeploymentGroup2);
					list3.Add(spappDeploymentGroup2.DeploymentId);
				}
				Dictionary<Guid, SPAppDeploymentGroup> removedParts = SPAppTaskTree.SetSubtract<Guid, SPAppDeploymentGroup>(dictionary, dictionary2);
				Dictionary<Guid, SPAppDeploymentGroup> dictionary3 = SPAppTaskTree.SetSubtract<Guid, SPAppDeploymentGroup>(dictionary2, dictionary);
				base.LogParts("These parts are new in this version and will have deploy called", removedParts);
				base.LogParts("These parts are not in this new version and will have rollback called", dictionary3);
				Dictionary<Guid, SPAppDeploymentGroup> dictionary4 = SPAppTaskTree.SetSubtract<Guid, SPAppDeploymentGroup>(dictionary, removedParts);
				Dictionary<Guid, SPAppDeploymentGroup> dictionary5 = SPAppTaskTree.SetSubtract<Guid, SPAppDeploymentGroup>(dictionary2, dictionary3);
				Dictionary<Guid, SPAppDeploymentGroup> unchangedTasksNewVersions = SPAppTaskTree.FingerprintIntersection(dictionary5, dictionary4);
				base.LogTasks("These tasks did not change between versions. Upgrade won't be called for them.", unchangedTasksNewVersions);
				Dictionary<Guid, SPAppDeploymentGroup> dictionary6 = SPAppTaskTree.SetSubtract<Guid, SPAppDeploymentGroup>(dictionary5, unchangedTasksNewVersions);
				base.LogTasks("These tasks did change between versions. Upgrade will be called for them.", dictionary6);
				ICollection<SPAppDeploymentGroup> values = dictionary6.Values;
				List<SPAppTask> list4;
				List<SPAppTask> list5;
				SPAppUpgradeTaskTree.GetQuotaManagementTasks(instance.App.Source, removedParts, dictionary3, dictionary5.Values, out list4, out list5);
				List<Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>> list6 = new List<Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>>(arcs);
				list6.RemoveAll((Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup> dep) => removedParts.ContainsKey(dep.Item1.DeploymentId) || removedParts.ContainsKey(dep.Item2.DeploymentId) || unchangedTasksNewVersions.ContainsKey(dep.Item2.DeploymentId) || unchangedTasksNewVersions.ContainsKey(dep.Item2.DeploymentId));
				Dictionary<Guid, SPAppTask> dictionary7 = new Dictionary<Guid, SPAppTask>();
				foreach (SPAppDeploymentGroup spappDeploymentGroup3 in nodes)
				{
					SPAppTaskOperation spappTaskOperation = SPAppTaskOperation.ReadOnly;
					dictionary7.Add(spappDeploymentGroup3.DeploymentId, new SPAppTask(spappDeploymentGroup3, spappTaskOperation, false));
				}
				Dictionary<Guid, SPAppTask> dictionary8 = new Dictionary<Guid, SPAppTask>();
				Dictionary<Guid, SPAppTask> dictionary9 = new Dictionary<Guid, SPAppTask>();
				foreach (SPAppDeploymentGroup spappDeploymentGroup4 in nodes2)
				{
					SPAppTaskOperation spappTaskOperation2 = SPAppTaskOperation.ReadOnly;
					if (spappDeploymentGroup4 is SPUserCodeSolutionDeploymentGroup || spappDeploymentGroup4.GetType().Name == "SPWorkflowDeploymentGroup")
					{
						dictionary9.Add(spappDeploymentGroup4.DeploymentId, new SPAppTask(spappDeploymentGroup4, spappTaskOperation2, true));
					}
					else
					{
						dictionary8.Add(spappDeploymentGroup4.DeploymentId, new SPAppTask(spappDeploymentGroup4, spappTaskOperation2, true));
					}
				}
				List<SPAppTask> list7 = new List<SPAppTask>();
				foreach (SPAppDeploymentGroup spappDeploymentGroup5 in nodes2)
				{
					if (dictionary3.ContainsKey(spappDeploymentGroup5.DeploymentId))
					{
						SPAppTaskOperation spappTaskOperation3 = SPAppTaskOperation.Deploy;
						list7.Add(new SPAppTask(spappDeploymentGroup5, spappTaskOperation3, false));
					}
					else if (!unchangedTasksNewVersions.ContainsKey(spappDeploymentGroup5.DeploymentId))
					{
						if (spappDeploymentGroup5 is SPCopyUpgradeAppDeploymentGroup)
						{
							SPAppTaskOperation spappTaskOperation4 = SPAppTaskOperation.CopyAndUpgrade;
							list7.Add(new SPAppTask(spappDeploymentGroup5, spappTaskOperation4, false));
						}
						else
						{
							SPAppTask spappTask = new SPAppTask(spappDeploymentGroup5, SPAppTaskOperation.CreateBackup, false);
							SPAppTask spappTask2 = new SPAppTask(spappDeploymentGroup5, SPAppTaskOperation.RestoreFromBackupAndUpgradeAndRemove, false);
							list7.Add(spappTask);
							list7.Add(spappTask2);
							list.Add(new Tuple<SPAppTask, SPAppTask>(spappTask2, spappTask));
							SPAppTask spappTask3 = new SPAppTask(spappDeploymentGroup5, SPAppTaskOperation.UpgradeOriginal, false);
							list7.Add(spappTask3);
							list.Add(new Tuple<SPAppTask, SPAppTask>(spappTask3, spappTask2));
						}
					}
				}
				List<SPAppTask> list8 = new List<SPAppTask>();
				foreach (SPAppDeploymentGroup spappDeploymentGroup6 in nodes)
				{
					SPAppTaskOperation spappTaskOperation5;
					if (removedParts.ContainsKey(spappDeploymentGroup6.DeploymentId))
					{
						spappTaskOperation5 = SPAppTaskOperation.Deploy;
					}
					else
					{
						if (unchangedTasksNewVersions.ContainsKey(spappDeploymentGroup6.DeploymentId))
						{
							continue;
						}
						if (spappDeploymentGroup6 is SPCopyUpgradeAppDeploymentGroup)
						{
							spappTaskOperation5 = SPAppTaskOperation.DeprovisionOriginal;
						}
						else
						{
							spappTaskOperation5 = SPAppTaskOperation.CreateBackup;
						}
					}
					list8.Add(new SPAppTask(spappDeploymentGroup6, spappTaskOperation5, true));
				}
				List<SPAppTask> upgradePartTasks = SPAppUpgradeTaskTree.GetUpgradePartTasks(values);
				List<SPAppTask> list9 = new List<SPAppTask>();
				list9.Add(new SPAppTask(new FinalFixupTask(), SPAppTaskOperation.Deploy, false));
				List<SPAppTask> list10 = new List<SPAppTask>();
				list10.Add(new SPAppTask(new SPAppOnUpgradedCalloutTask(), SPAppTaskOperation.Deploy, false));
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				foreach (SPAppDeploymentGroup spappDeploymentGroup7 in dictionary5.Values)
				{
					if (spappDeploymentGroup7 is SPUserCodeSolutionDeploymentGroup)
					{
						flag = true;
					}
				}
				foreach (SPAppDeploymentGroup spappDeploymentGroup8 in removedParts.Values)
				{
					if (spappDeploymentGroup8.GetType().Name == "SPWorkflowDeploymentGroup")
					{
						flag2 = true;
					}
				}
				foreach (SPAppDeploymentGroup spappDeploymentGroup9 in dictionary3.Values)
				{
					if (spappDeploymentGroup9.GetType().Name == "SPWorkflowDeploymentGroup")
					{
						flag3 = true;
					}
				}
				if (flag && flag2 && flag3)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_CantUpgradeWebAndDropAddWorkflow", new object[0]));
				}
				foreach (Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup> tuple in oldDgTree.Arcs)
				{
					SPAppDeploymentGroup item = tuple.Item2;
					SPAppDeploymentGroup item2 = tuple.Item1;
					if (removedParts.ContainsKey(item.DeploymentId) && dictionary5.ContainsKey(item2.DeploymentId))
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_CantUpgradeDependerWhenDependeeRemoved", new object[0]));
					}
				}
				list.AddRange(SPAppTaskTree.GenerateDependenciesBetween(new ICollection<SPAppTask>[] { list5, list8, dictionary9.Values, list10, dictionary8.Values, upgradePartTasks, list9, list7, list4, dictionary7.Values }));
				List<SPAppTask> list11 = new List<SPAppTask>();
				list11.AddRange(list8);
				list.AddRange(SPAppTaskTree.GetTaskDepsFromDGDeps(list8, arcs, true));
				list11.AddRange(upgradePartTasks);
				list.AddRange(SPAppTaskTree.GetTaskDepsFromDGDeps(upgradePartTasks, list6, false));
				list11.AddRange(list7);
				list.AddRange(SPAppTaskTree.GetTaskDepsFromDGDeps(list7, arcs2, false));
				list11.AddRange(dictionary8.Values);
				list11.AddRange(dictionary9.Values);
				List<SPAppTask> list12 = new List<SPAppTask>(dictionary8.Values);
				list12.AddRange(dictionary9.Values);
				list.AddRange(SPAppTaskTree.GetTaskDepsFromDGDeps(list12, arcs2, true));
				list11.AddRange(dictionary7.Values);
				list.AddRange(SPAppTaskTree.GetTaskDepsFromDGDeps(dictionary7.Values, arcs, false));
				list11.AddRange(list9);
				list11.AddRange(list10);
				list11.AddRange(list4);
				list11.AddRange(list5);
				this.tasks = list11;
				this.dependencies = list;
			}
		}

		// Token: 0x060042C0 RID: 17088 RVA: 0x00211730 File Offset: 0x0020F930
		private static List<SPAppTask> GetUpgradePartTasks(IEnumerable<SPAppDeploymentGroup> upgradeTasks)
		{
			List<SPAppTask> list = new List<SPAppTask>();
			foreach (SPAppDeploymentGroup spappDeploymentGroup in upgradeTasks)
			{
				if (spappDeploymentGroup is SPCopyUpgradeAppDeploymentGroup)
				{
					SPAppTaskOperation spappTaskOperation = SPAppTaskOperation.Swap;
					list.Add(new SPAppTask(spappDeploymentGroup, spappTaskOperation, false));
				}
			}
			return list;
		}

		// Token: 0x060042C1 RID: 17089 RVA: 0x00211790 File Offset: 0x0020F990
		private static void GetQuotaManagementTasks(SPAppSource appSource, Dictionary<Guid, SPAppDeploymentGroup> removedParts, Dictionary<Guid, SPAppDeploymentGroup> addedParts, ICollection<SPAppDeploymentGroup> upgradeTasks, out List<SPAppTask> preAddTasks, out List<SPAppTask> postRemoveTasks)
		{
			preAddTasks = new List<SPAppTask>();
			postRemoveTasks = new List<SPAppTask>();
			if (appSource == SPAppSource.Marketplace)
			{
				ULS.SendTraceTag(1979553U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppUpgradeTaskTree: GetQuotaManagementTasks: AppSource is not Marketplace, it is '{0}'. Not queuing any tasks.", new object[] { appSource.ToString() });
				return;
			}
			if (SPAppQuotaManagementTask.ContainsRemoteWebsiteOrDatabaseDeploymentGroup(upgradeTasks))
			{
				ULS.SendTraceTag(1979552U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppUpgradeTaskTree: GetQuotaManagementTasks: No deployment groups that consume resources are part of this upgrade. Not queuing any tasks.");
				return;
			}
			bool flag = SPAppQuotaManagementTask.ContainsRemoteWebsiteOrDatabaseDeploymentGroup(removedParts.Values);
			bool flag2 = SPAppQuotaManagementTask.ContainsRemoteWebsiteOrDatabaseDeploymentGroup(addedParts.Values);
			ULS.SendTraceTag(1979547U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppUpgradeTaskTree: GetQuotaManagementTasks: removingQuotaManagement='{0}', addingQuotaManagement='{1}'.", new object[] { flag, flag2 });
			if (!flag && flag2)
			{
				ULS.SendTraceTag(1979548U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppUpgradeTaskTree: GetQuotaManagementTasks: Queuing a QuotaManagement deploy task.");
				preAddTasks.Add(new SPAppTask(new SPAppQuotaManagementTask(), SPAppTaskOperation.Deploy, false));
				return;
			}
			if (flag && !flag2)
			{
				ULS.SendTraceTag(1979549U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppUpgradeTaskTree: GetQuotaManagementTasks: Queuing a QuotaManagement rollback task.");
				postRemoveTasks.Add(new SPAppTask(new SPAppQuotaManagementTask(), SPAppTaskOperation.Deploy, true));
				return;
			}
			ULS.SendTraceTag(1979551U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppUpgradeTaskTree: GetQuotaManagementTasks: Net resources consumed will stay the same during upgrade. Not queuing any tasks.");
		}
	}
}
