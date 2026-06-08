using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAppRestoreFromRecycleBinTaskTree : SPAppTaskTree
{
	internal SPAppRestoreFromRecycleBinTaskTree(SPGraph<SPAppDeploymentGroup> dgTree)
	{
		List<SPAppTask> list = new List<SPAppTask>();
		foreach (SPAppDeploymentGroup node in dgTree.Nodes)
		{
			list.Add(new SPAppTask(node, SPAppTaskOperation.RestoreFromRecycleBin, isRollback: false));
		}
		SPAppTask sPAppTask = new SPAppTask(new SPAppOnInstalledCalloutTask(), SPAppTaskOperation.RestoreFromRecycleBin, isRollback: false);
		SPAppTask sPAppTask2 = new SPAppTask(new FinalFixupTask(), SPAppTaskOperation.RestoreFromRecycleBin, isRollback: false);
		List<Tuple<SPAppTask, SPAppTask>> list2 = SPAppTaskTree.GenerateDependenciesBetween(new SPAppTask[1] { sPAppTask }, list, new SPAppTask[1] { sPAppTask2 });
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
