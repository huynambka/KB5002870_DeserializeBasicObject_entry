using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAppRestoreTaskTree : SPAppTaskTree
{
	internal SPAppRestoreTaskTree(SPGraph<SPAppDeploymentGroup> dgTree, bool isDisable)
	{
		List<SPAppDeploymentGroup> nodes = dgTree.Nodes;
		List<Task> list = new List<Task>();
		foreach (SPAppDeploymentGroup item in nodes)
		{
			list.Add(item);
		}
		SPAppTask sPAppTask = null;
		if (isDisable)
		{
			sPAppTask = new SPAppTask(new PostDisableTask(), SPAppTaskOperation.Deploy, isRollback: true);
		}
		List<SPAppTask> list2 = new List<SPAppTask>();
		foreach (Task item2 in list)
		{
			list2.Add(new SPAppTask(item2, SPAppTaskOperation.Restore, isDisable));
		}
		List<SPAppTask> list3 = new List<SPAppTask>();
		list3.AddRange(list2);
		List<Tuple<SPAppTask, SPAppTask>> list4;
		if (isDisable)
		{
			list3.Add(sPAppTask);
			list4 = SPAppTaskTree.GenerateDependenciesBetween(new SPAppTask[1] { sPAppTask }, list2);
		}
		else
		{
			list4 = SPAppTaskTree.GenerateDependenciesBetween(list2);
		}
		bool isRollback = !isDisable;
		List<Tuple<SPAppTask, SPAppTask>> taskDepsFromDGDeps = SPAppTaskTree.GetTaskDepsFromDGDeps(list2, dgTree.Arcs, isRollback);
		list4.AddRange(taskDepsFromDGDeps);
		tasks = list3;
		dependencies = list4;
	}
}
