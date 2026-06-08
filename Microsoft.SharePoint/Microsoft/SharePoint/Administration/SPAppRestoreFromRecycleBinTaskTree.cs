using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000697 RID: 1687
	internal sealed class SPAppRestoreFromRecycleBinTaskTree : SPAppTaskTree
	{
		// Token: 0x060042BA RID: 17082 RVA: 0x00210850 File Offset: 0x0020EA50
		internal SPAppRestoreFromRecycleBinTaskTree(SPGraph<SPAppDeploymentGroup> dgTree)
		{
			List<SPAppTask> list = new List<SPAppTask>();
			foreach (SPAppDeploymentGroup spappDeploymentGroup in dgTree.Nodes)
			{
				list.Add(new SPAppTask(spappDeploymentGroup, SPAppTaskOperation.RestoreFromRecycleBin, false));
			}
			SPAppTask spappTask = new SPAppTask(new SPAppOnInstalledCalloutTask(), SPAppTaskOperation.RestoreFromRecycleBin, false);
			SPAppTask spappTask2 = new SPAppTask(new FinalFixupTask(), SPAppTaskOperation.RestoreFromRecycleBin, false);
			List<Tuple<SPAppTask, SPAppTask>> list2 = SPAppTaskTree.GenerateDependenciesBetween(new ICollection<SPAppTask>[]
			{
				new SPAppTask[] { spappTask },
				list,
				new SPAppTask[] { spappTask2 }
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
