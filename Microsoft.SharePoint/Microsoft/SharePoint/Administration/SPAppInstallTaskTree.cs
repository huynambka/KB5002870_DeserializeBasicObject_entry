using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000696 RID: 1686
	internal sealed class SPAppInstallTaskTree : SPAppTaskTree
	{
		// Token: 0x060042B9 RID: 17081 RVA: 0x00210690 File Offset: 0x0020E890
		internal SPAppInstallTaskTree(SPGraph<SPAppDeploymentGroup> dgTree, SPAppInstance instance)
		{
			List<Task> list = new List<Task>();
			foreach (SPAppDeploymentGroup spappDeploymentGroup in dgTree.Nodes)
			{
				list.Add(spappDeploymentGroup);
			}
			SPAppTask spappTask = new SPAppTask(new SPAppOnInstalledCalloutTask(), SPAppTaskOperation.Deploy, false);
			SPAppTask spappTask2 = new SPAppTask(new FinalFixupTask(), SPAppTaskOperation.Deploy, false);
			SPAppTask spappTask3 = new SPAppTask(new SPAppPrincipalAccessTokenTask(), SPAppTaskOperation.Deploy, false);
			List<SPAppTask> list2 = new List<SPAppTask>();
			if (SPAppQuotaManagementTask.IsTaskNeededForInstallOrUninstall(dgTree.Nodes, instance.App.Source))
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
				new SPAppTask[] { spappTask2, spappTask3 },
				list3,
				list2
			});
			List<Tuple<SPAppTask, SPAppTask>> taskDepsFromDGDeps = SPAppTaskTree.GetTaskDepsFromDGDeps(list3, dgTree.Arcs, false);
			list4.AddRange(taskDepsFromDGDeps);
			List<SPAppTask> list5 = new List<SPAppTask>();
			list5.AddRange(list3);
			list5.Add(spappTask);
			list5.Add(spappTask2);
			list5.Add(spappTask3);
			list5.AddRange(list2);
			this.tasks = list5;
			this.dependencies = list4;
		}
	}
}
