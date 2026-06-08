using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAppUpgradeTaskTree : SPAppTaskTree
{
	internal SPAppUpgradeTaskTree(SPGraph<SPAppDeploymentGroup> oldDgTree, SPGraph<SPAppDeploymentGroup> newDgTree, SPAppInstance instance)
	{
		IEnumerable<SPAppDeploymentGroup> nodes = oldDgTree.Nodes;
		IEnumerable<SPAppDeploymentGroup> nodes2 = newDgTree.Nodes;
		IEnumerable<Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>> arcs = oldDgTree.Arcs;
		IEnumerable<Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>> arcs2 = newDgTree.Arcs;
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPApp: GetUpgradeTaskTree")))
		{
			List<Tuple<SPAppTask, SPAppTask>> list = new List<Tuple<SPAppTask, SPAppTask>>();
			Dictionary<Guid, SPAppDeploymentGroup> dictionary = new Dictionary<Guid, SPAppDeploymentGroup>();
			List<Guid> list2 = new List<Guid>();
			foreach (SPAppDeploymentGroup item3 in nodes)
			{
				dictionary.Add(item3.DeploymentId, item3);
				list2.Add(item3.DeploymentId);
			}
			Dictionary<Guid, SPAppDeploymentGroup> dictionary2 = new Dictionary<Guid, SPAppDeploymentGroup>();
			List<Guid> list3 = new List<Guid>();
			foreach (SPAppDeploymentGroup item4 in nodes2)
			{
				dictionary2.Add(item4.DeploymentId, item4);
				list3.Add(item4.DeploymentId);
			}
			Dictionary<Guid, SPAppDeploymentGroup> removedParts = SPAppTaskTree.SetSubtract(dictionary, dictionary2);
			Dictionary<Guid, SPAppDeploymentGroup> dictionary3 = SPAppTaskTree.SetSubtract(dictionary2, dictionary);
			LogParts("These parts are new in this version and will have deploy called", removedParts);
			LogParts("These parts are not in this new version and will have rollback called", dictionary3);
			Dictionary<Guid, SPAppDeploymentGroup> partsToRemove = SPAppTaskTree.SetSubtract(dictionary, removedParts);
			Dictionary<Guid, SPAppDeploymentGroup> dictionary4 = SPAppTaskTree.SetSubtract(dictionary2, dictionary3);
			Dictionary<Guid, SPAppDeploymentGroup> unchangedTasksNewVersions = SPAppTaskTree.FingerprintIntersection(dictionary4, partsToRemove);
			LogTasks("These tasks did not change between versions. Upgrade won't be called for them.", unchangedTasksNewVersions);
			Dictionary<Guid, SPAppDeploymentGroup> dictionary5 = SPAppTaskTree.SetSubtract(dictionary4, unchangedTasksNewVersions);
			LogTasks("These tasks did change between versions. Upgrade will be called for them.", dictionary5);
			ICollection<SPAppDeploymentGroup> values = dictionary5.Values;
			GetQuotaManagementTasks(instance.App.Source, removedParts, dictionary3, dictionary4.Values, out var preAddTasks, out var postRemoveTasks);
			List<Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>> list4 = new List<Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>>(arcs);
			list4.RemoveAll((Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup> dep) => removedParts.ContainsKey(dep.Item1.DeploymentId) || removedParts.ContainsKey(dep.Item2.DeploymentId) || unchangedTasksNewVersions.ContainsKey(dep.Item2.DeploymentId) || unchangedTasksNewVersions.ContainsKey(dep.Item2.DeploymentId));
			Dictionary<Guid, SPAppTask> dictionary6 = new Dictionary<Guid, SPAppTask>();
			foreach (SPAppDeploymentGroup item5 in nodes)
			{
				SPAppTaskOperation operation = SPAppTaskOperation.ReadOnly;
				dictionary6.Add(item5.DeploymentId, new SPAppTask(item5, operation, isRollback: false));
			}
			Dictionary<Guid, SPAppTask> dictionary7 = new Dictionary<Guid, SPAppTask>();
			Dictionary<Guid, SPAppTask> dictionary8 = new Dictionary<Guid, SPAppTask>();
			foreach (SPAppDeploymentGroup item6 in nodes2)
			{
				SPAppTaskOperation operation2 = SPAppTaskOperation.ReadOnly;
				if (item6 is SPUserCodeSolutionDeploymentGroup || item6.GetType().Name == "SPWorkflowDeploymentGroup")
				{
					dictionary8.Add(item6.DeploymentId, new SPAppTask(item6, operation2, isRollback: true));
				}
				else
				{
					dictionary7.Add(item6.DeploymentId, new SPAppTask(item6, operation2, isRollback: true));
				}
			}
			List<SPAppTask> list5 = new List<SPAppTask>();
			foreach (SPAppDeploymentGroup item7 in nodes2)
			{
				if (dictionary3.ContainsKey(item7.DeploymentId))
				{
					SPAppTaskOperation operation3 = SPAppTaskOperation.Deploy;
					list5.Add(new SPAppTask(item7, operation3, isRollback: false));
				}
				else if (!unchangedTasksNewVersions.ContainsKey(item7.DeploymentId))
				{
					if (item7 is SPCopyUpgradeAppDeploymentGroup)
					{
						SPAppTaskOperation operation4 = SPAppTaskOperation.CopyAndUpgrade;
						list5.Add(new SPAppTask(item7, operation4, isRollback: false));
						continue;
					}
					SPAppTask sPAppTask = new SPAppTask(item7, SPAppTaskOperation.CreateBackup, isRollback: false);
					SPAppTask sPAppTask2 = new SPAppTask(item7, SPAppTaskOperation.RestoreFromBackupAndUpgradeAndRemove, isRollback: false);
					list5.Add(sPAppTask);
					list5.Add(sPAppTask2);
					list.Add(new Tuple<SPAppTask, SPAppTask>(sPAppTask2, sPAppTask));
					SPAppTask sPAppTask3 = new SPAppTask(item7, SPAppTaskOperation.UpgradeOriginal, isRollback: false);
					list5.Add(sPAppTask3);
					list.Add(new Tuple<SPAppTask, SPAppTask>(sPAppTask3, sPAppTask2));
				}
			}
			List<SPAppTask> list6 = new List<SPAppTask>();
			foreach (SPAppDeploymentGroup item8 in nodes)
			{
				SPAppTaskOperation operation5;
				if (removedParts.ContainsKey(item8.DeploymentId))
				{
					operation5 = SPAppTaskOperation.Deploy;
				}
				else
				{
					if (unchangedTasksNewVersions.ContainsKey(item8.DeploymentId))
					{
						continue;
					}
					operation5 = ((!(item8 is SPCopyUpgradeAppDeploymentGroup)) ? SPAppTaskOperation.CreateBackup : SPAppTaskOperation.DeprovisionOriginal);
				}
				list6.Add(new SPAppTask(item8, operation5, isRollback: true));
			}
			List<SPAppTask> upgradePartTasks = GetUpgradePartTasks(values);
			List<SPAppTask> list7 = new List<SPAppTask>
			{
				new SPAppTask(new FinalFixupTask(), SPAppTaskOperation.Deploy, isRollback: false)
			};
			List<SPAppTask> list8 = new List<SPAppTask>
			{
				new SPAppTask(new SPAppOnUpgradedCalloutTask(), SPAppTaskOperation.Deploy, isRollback: false)
			};
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			foreach (SPAppDeploymentGroup value in dictionary4.Values)
			{
				if (value is SPUserCodeSolutionDeploymentGroup)
				{
					flag = true;
				}
			}
			foreach (SPAppDeploymentGroup value2 in removedParts.Values)
			{
				if (value2.GetType().Name == "SPWorkflowDeploymentGroup")
				{
					flag2 = true;
				}
			}
			foreach (SPAppDeploymentGroup value3 in dictionary3.Values)
			{
				if (value3.GetType().Name == "SPWorkflowDeploymentGroup")
				{
					flag3 = true;
				}
			}
			if (flag && flag2 && flag3)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_CantUpgradeWebAndDropAddWorkflow"));
			}
			foreach (Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup> arc in oldDgTree.Arcs)
			{
				SPAppDeploymentGroup item = arc.Item2;
				SPAppDeploymentGroup item2 = arc.Item1;
				if (removedParts.ContainsKey(item.DeploymentId) && dictionary4.ContainsKey(item2.DeploymentId))
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_CantUpgradeDependerWhenDependeeRemoved"));
				}
			}
			list.AddRange(SPAppTaskTree.GenerateDependenciesBetween(postRemoveTasks, list6, dictionary8.Values, list8, dictionary7.Values, upgradePartTasks, list7, list5, preAddTasks, dictionary6.Values));
			List<SPAppTask> list9 = new List<SPAppTask>();
			list9.AddRange(list6);
			list.AddRange(SPAppTaskTree.GetTaskDepsFromDGDeps(list6, arcs, isRollback: true));
			list9.AddRange(upgradePartTasks);
			list.AddRange(SPAppTaskTree.GetTaskDepsFromDGDeps(upgradePartTasks, list4, isRollback: false));
			list9.AddRange(list5);
			list.AddRange(SPAppTaskTree.GetTaskDepsFromDGDeps(list5, arcs2, isRollback: false));
			list9.AddRange(dictionary7.Values);
			list9.AddRange(dictionary8.Values);
			List<SPAppTask> list10 = new List<SPAppTask>(dictionary7.Values);
			list10.AddRange(dictionary8.Values);
			list.AddRange(SPAppTaskTree.GetTaskDepsFromDGDeps(list10, arcs2, isRollback: true));
			list9.AddRange(dictionary6.Values);
			list.AddRange(SPAppTaskTree.GetTaskDepsFromDGDeps(dictionary6.Values, arcs, isRollback: false));
			list9.AddRange(list7);
			list9.AddRange(list8);
			list9.AddRange(preAddTasks);
			list9.AddRange(postRemoveTasks);
			tasks = list9;
			dependencies = list;
		}
	}

	private static List<SPAppTask> GetUpgradePartTasks(IEnumerable<SPAppDeploymentGroup> upgradeTasks)
	{
		List<SPAppTask> list = new List<SPAppTask>();
		foreach (SPAppDeploymentGroup upgradeTask in upgradeTasks)
		{
			if (upgradeTask is SPCopyUpgradeAppDeploymentGroup)
			{
				SPAppTaskOperation operation = SPAppTaskOperation.Swap;
				list.Add(new SPAppTask(upgradeTask, operation, isRollback: false));
			}
		}
		return list;
	}

	private static void GetQuotaManagementTasks(SPAppSource appSource, Dictionary<Guid, SPAppDeploymentGroup> removedParts, Dictionary<Guid, SPAppDeploymentGroup> addedParts, ICollection<SPAppDeploymentGroup> upgradeTasks, out List<SPAppTask> preAddTasks, out List<SPAppTask> postRemoveTasks)
	{
		preAddTasks = new List<SPAppTask>();
		postRemoveTasks = new List<SPAppTask>();
		if (appSource != SPAppSource.Marketplace)
		{
			if (!SPAppQuotaManagementTask.ContainsRemoteWebsiteOrDatabaseDeploymentGroup(upgradeTasks))
			{
				bool flag = SPAppQuotaManagementTask.ContainsRemoteWebsiteOrDatabaseDeploymentGroup(removedParts.Values);
				bool flag2 = SPAppQuotaManagementTask.ContainsRemoteWebsiteOrDatabaseDeploymentGroup(addedParts.Values);
				ULS.SendTraceTag(1979547u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppUpgradeTaskTree: GetQuotaManagementTasks: removingQuotaManagement='{0}', addingQuotaManagement='{1}'.", flag, flag2);
				if (!flag && flag2)
				{
					ULS.SendTraceTag(1979548u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppUpgradeTaskTree: GetQuotaManagementTasks: Queuing a QuotaManagement deploy task.");
					preAddTasks.Add(new SPAppTask(new SPAppQuotaManagementTask(), SPAppTaskOperation.Deploy, isRollback: false));
				}
				else if (flag && !flag2)
				{
					ULS.SendTraceTag(1979549u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppUpgradeTaskTree: GetQuotaManagementTasks: Queuing a QuotaManagement rollback task.");
					postRemoveTasks.Add(new SPAppTask(new SPAppQuotaManagementTask(), SPAppTaskOperation.Deploy, isRollback: true));
				}
				else
				{
					ULS.SendTraceTag(1979551u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppUpgradeTaskTree: GetQuotaManagementTasks: Net resources consumed will stay the same during upgrade. Not queuing any tasks.");
				}
			}
			else
			{
				ULS.SendTraceTag(1979552u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppUpgradeTaskTree: GetQuotaManagementTasks: No deployment groups that consume resources are part of this upgrade. Not queuing any tasks.");
			}
		}
		else
		{
			ULS.SendTraceTag(1979553u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppUpgradeTaskTree: GetQuotaManagementTasks: AppSource is not Marketplace, it is '{0}'. Not queuing any tasks.", appSource.ToString());
		}
	}
}
