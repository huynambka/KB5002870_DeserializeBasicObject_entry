using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000698 RID: 1688
	internal sealed class SPAppUninstallTaskTree : SPAppTaskTree
	{
		// Token: 0x060042BB RID: 17083 RVA: 0x00210958 File Offset: 0x0020EB58
		internal SPAppUninstallTaskTree(SPGraph<SPAppDeploymentGroup> dgTree, SPAppInstance instance)
		{
			List<SPAppDeploymentGroup> nodes = dgTree.Nodes;
			List<Task> list = new List<Task>();
			foreach (SPAppDeploymentGroup spappDeploymentGroup in nodes)
			{
				list.Add(spappDeploymentGroup);
			}
			SPAppTask spappTask = new SPAppTask(new SPAppOnUninstallingCalloutTask(), SPAppTaskOperation.Deploy, false);
			SPAppTask spappTask2 = new SPAppTask(new FinalFixupTask(), SPAppTaskOperation.Deploy, false);
			List<SPAppTask> list2 = new List<SPAppTask>();
			if (SPAppQuotaManagementTask.IsTaskNeededForInstallOrUninstall(nodes, instance.App.Source))
			{
				list2.Add(new SPAppTask(new SPAppQuotaManagementTask(), SPAppTaskOperation.Deploy, false));
			}
			list2.Add(new SPAppTask(new SPAppRuntimeMetadataManagementTask(), SPAppTaskOperation.Deploy, false));
			List<SPAppTask> list3 = new List<SPAppTask>();
			foreach (Task task in list)
			{
				list3.Add(new SPAppTask(task, SPAppTaskOperation.Deploy, false));
			}
			List<Tuple<SPAppTask, SPAppTask>> list4 = SPAppTaskTree.GenerateDependenciesBetween(new ICollection<SPAppTask>[]
			{
				new SPAppTask[] { spappTask },
				new SPAppTask[] { spappTask2 },
				list3,
				list2
			});
			List<Tuple<SPAppTask, SPAppTask>> taskDepsFromDGDeps = SPAppTaskTree.GetTaskDepsFromDGDeps(list3, dgTree.Arcs, false);
			list4.AddRange(taskDepsFromDGDeps);
			List<SPAppTask> list5 = new List<SPAppTask>();
			list5.AddRange(list3);
			list5.Add(spappTask);
			list5.Add(spappTask2);
			list5.AddRange(list2);
			this.tasks = list5;
			this.dependencies = list4;
		}
	}
}
