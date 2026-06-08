using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000699 RID: 1689
	internal sealed class SPAppRecycleTaskTree : SPAppTaskTree
	{
		// Token: 0x060042BC RID: 17084 RVA: 0x00210AFC File Offset: 0x0020ECFC
		internal SPAppRecycleTaskTree(SPGraph<SPAppDeploymentGroup> dgTree)
		{
			List<SPAppDeploymentGroup> nodes = dgTree.Nodes;
			List<SPAppTask> list = new List<SPAppTask>();
			foreach (SPAppDeploymentGroup spappDeploymentGroup in nodes)
			{
				list.Add(new SPAppTask(spappDeploymentGroup, SPAppTaskOperation.RestoreFromRecycleBin, true));
			}
			SPAppTask spappTask = new SPAppTask(new SPAppOnUninstallingCalloutTask(), SPAppTaskOperation.RestoreFromRecycleBin, true);
			SPAppTask spappTask2 = new SPAppTask(new FinalFixupTask(), SPAppTaskOperation.RestoreFromRecycleBin, true);
			List<Tuple<SPAppTask, SPAppTask>> list2 = SPAppTaskTree.GenerateDependenciesBetween(new ICollection<SPAppTask>[]
			{
				new SPAppTask[] { spappTask },
				new SPAppTask[] { spappTask2 },
				list
			});
			List<Tuple<SPAppTask, SPAppTask>> taskDepsFromDGDeps = SPAppTaskTree.GetTaskDepsFromDGDeps(list, dgTree.Arcs, false);
			list2.AddRange(taskDepsFromDGDeps);
			List<SPAppTask> list3 = new List<SPAppTask>();
			list3.AddRange(list);
			list3.Add(spappTask);
			list3.Add(spappTask2);
			this.dependencies = list2;
			this.tasks = list3;
		}
	}
}
