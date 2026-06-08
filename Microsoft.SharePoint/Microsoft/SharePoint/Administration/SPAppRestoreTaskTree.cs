using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200069B RID: 1691
	internal sealed class SPAppRestoreTaskTree : SPAppTaskTree
	{
		// Token: 0x060042BE RID: 17086 RVA: 0x00210CF8 File Offset: 0x0020EEF8
		internal SPAppRestoreTaskTree(SPGraph<SPAppDeploymentGroup> dgTree, bool isDisable)
		{
			List<SPAppDeploymentGroup> nodes = dgTree.Nodes;
			List<Task> list = new List<Task>();
			foreach (SPAppDeploymentGroup spappDeploymentGroup in nodes)
			{
				list.Add(spappDeploymentGroup);
			}
			SPAppTask spappTask = null;
			if (isDisable)
			{
				spappTask = new SPAppTask(new PostDisableTask(), SPAppTaskOperation.Deploy, true);
			}
			List<SPAppTask> list2 = new List<SPAppTask>();
			foreach (Task task in list)
			{
				list2.Add(new SPAppTask(task, SPAppTaskOperation.Restore, isDisable));
			}
			List<SPAppTask> list3 = new List<SPAppTask>();
			list3.AddRange(list2);
			List<Tuple<SPAppTask, SPAppTask>> list4;
			if (isDisable)
			{
				list3.Add(spappTask);
				list4 = SPAppTaskTree.GenerateDependenciesBetween(new ICollection<SPAppTask>[]
				{
					new SPAppTask[] { spappTask },
					list2
				});
			}
			else
			{
				list4 = SPAppTaskTree.GenerateDependenciesBetween(new ICollection<SPAppTask>[] { list2 });
			}
			bool flag = !isDisable;
			List<Tuple<SPAppTask, SPAppTask>> taskDepsFromDGDeps = SPAppTaskTree.GetTaskDepsFromDGDeps(list2, dgTree.Arcs, flag);
			list4.AddRange(taskDepsFromDGDeps);
			this.tasks = list3;
			this.dependencies = list4;
		}
	}
}
