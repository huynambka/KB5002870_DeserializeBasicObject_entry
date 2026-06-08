using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAppInstallTaskTree : SPAppTaskTree
{
	internal SPAppInstallTaskTree(SPGraph<SPAppDeploymentGroup> dgTree, SPAppInstance instance)
	{
		List<Task> list = new List<Task>();
		foreach (SPAppDeploymentGroup node in dgTree.Nodes)
		{
			list.Add(node);
		}
		SPAppTask sPAppTask = new SPAppTask(new SPAppOnInstalledCalloutTask(), SPAppTaskOperation.Deploy, isRollback: false);
		SPAppTask sPAppTask2 = new SPAppTask(new FinalFixupTask(), SPAppTaskOperation.Deploy, isRollback: false);
		SPAppTask sPAppTask3 = new SPAppTask(new SPAppPrincipalAccessTokenTask(), SPAppTaskOperation.Deploy, isRollback: false);
		List<SPAppTask> list2 = new List<SPAppTask>();
		if (SPAppQuotaManagementTask.IsTaskNeededForInstallOrUninstall(dgTree.Nodes, instance.App.Source))
		{
			list2.Add(new SPAppTask(new SPAppQuotaManagementTask(), SPAppTaskOperation.Deploy, isRollback: false));
		}
		list2.Add(new SPAppTask(new SPAppRuntimeMetadataManagementTask(), SPAppTaskOperation.Deploy, isRollback: false));
		List<SPAppTask> list3 = new List<SPAppTask>();
		foreach (Task item in list)
		{
			list3.Add(new SPAppTask(item, SPAppTaskOperation.Deploy, isRollback: false));
		}
		List<Tuple<SPAppTask, SPAppTask>> list4 = SPAppTaskTree.GenerateDependenciesBetween(new SPAppTask[1] { sPAppTask }, new SPAppTask[2] { sPAppTask2, sPAppTask3 }, list3, list2);
		List<Tuple<SPAppTask, SPAppTask>> taskDepsFromDGDeps = SPAppTaskTree.GetTaskDepsFromDGDeps(list3, dgTree.Arcs, isRollback: false);
		list4.AddRange(taskDepsFromDGDeps);
		List<SPAppTask> list5 = new List<SPAppTask>();
		list5.AddRange(list3);
		list5.Add(sPAppTask);
		list5.Add(sPAppTask2);
		list5.Add(sPAppTask3);
		list5.AddRange(list2);
		tasks = list5;
		dependencies = list4;
	}
}
