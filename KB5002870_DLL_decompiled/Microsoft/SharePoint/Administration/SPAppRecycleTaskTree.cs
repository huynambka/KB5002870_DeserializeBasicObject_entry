using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAppRecycleTaskTree : SPAppTaskTree
{
	internal SPAppRecycleTaskTree(SPGraph<SPAppDeploymentGroup> dgTree)
	{
		List<SPAppDeploymentGroup> nodes = dgTree.Nodes;
		List<SPAppTask> list = new List<SPAppTask>();
		foreach (SPAppDeploymentGroup item in nodes)
		{
			list.Add(new SPAppTask(item, SPAppTaskOperation.RestoreFromRecycleBin, isRollback: true));
		}
		SPAppTask sPAppTask = new SPAppTask(new SPAppOnUninstallingCalloutTask(), SPAppTaskOperation.RestoreFromRecycleBin, isRollback: true);
		SPAppTask sPAppTask2 = new SPAppTask(new FinalFixupTask(), SPAppTaskOperation.RestoreFromRecycleBin, isRollback: true);
		List<Tuple<SPAppTask, SPAppTask>> list2 = SPAppTaskTree.GenerateDependenciesBetween(new SPAppTask[1] { sPAppTask }, new SPAppTask[1] { sPAppTask2 }, list);
		List<Tuple<SPAppTask, SPAppTask>> taskDepsFromDGDeps = SPAppTaskTree.GetTaskDepsFromDGDeps(list, dgTree.Arcs, isRollback: false);
		list2.AddRange(taskDepsFromDGDeps);
		List<SPAppTask> list3 = new List<SPAppTask>();
		list3.AddRange(list);
		list3.Add(sPAppTask);
		list3.Add(sPAppTask2);
		dependencies = list2;
		tasks = list3;
	}
}
