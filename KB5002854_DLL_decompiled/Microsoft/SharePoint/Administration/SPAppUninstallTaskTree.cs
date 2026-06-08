using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAppUninstallTaskTree : SPAppTaskTree
{
	internal SPAppUninstallTaskTree(SPGraph<SPAppDeploymentGroup> dgTree, SPAppInstance instance)
	{
		List<SPAppDeploymentGroup> nodes = dgTree.Nodes;
		List<Task> list = new List<Task>();
		foreach (SPAppDeploymentGroup item in nodes)
		{
			list.Add(item);
		}
		SPAppTask sPAppTask = new SPAppTask(new SPAppOnUninstallingCalloutTask(), SPAppTaskOperation.Deploy, isRollback: false);
		SPAppTask sPAppTask2 = new SPAppTask(new FinalFixupTask(), SPAppTaskOperation.Deploy, isRollback: false);
		List<SPAppTask> list2 = new List<SPAppTask>();
		if (SPAppQuotaManagementTask.IsTaskNeededForInstallOrUninstall(nodes, instance.App.Source))
		{
			list2.Add(new SPAppTask(new SPAppQuotaManagementTask(), SPAppTaskOperation.Deploy, isRollback: false));
		}
		list2.Add(new SPAppTask(new SPAppRuntimeMetadataManagementTask(), SPAppTaskOperation.Deploy, isRollback: false));
		List<SPAppTask> list3 = new List<SPAppTask>();
		foreach (Task item2 in list)
		{
			list3.Add(new SPAppTask(item2, SPAppTaskOperation.Deploy, isRollback: false));
		}
		List<Tuple<SPAppTask, SPAppTask>> list4 = SPAppTaskTree.GenerateDependenciesBetween(new SPAppTask[1] { sPAppTask }, new SPAppTask[1] { sPAppTask2 }, list3, list2);
		List<Tuple<SPAppTask, SPAppTask>> taskDepsFromDGDeps = SPAppTaskTree.GetTaskDepsFromDGDeps(list3, dgTree.Arcs, isRollback: false);
		list4.AddRange(taskDepsFromDGDeps);
		List<SPAppTask> list5 = new List<SPAppTask>();
		list5.AddRange(list3);
		list5.Add(sPAppTask);
		list5.Add(sPAppTask2);
		list5.AddRange(list2);
		tasks = list5;
		dependencies = list4;
	}
}
