using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200069A RID: 1690
	internal sealed class SPAppSecretRollTaskTree : SPAppTaskTree
	{
		// Token: 0x060042BD RID: 17085 RVA: 0x00210C08 File Offset: 0x0020EE08
		internal SPAppSecretRollTaskTree(List<SPAppDeploymentGroup> deploymentGroups, Guid appInstanceId, Guid siteId, bool overwrite)
		{
			List<Task> list = new List<Task>();
			foreach (SPAppDeploymentGroup spappDeploymentGroup in deploymentGroups)
			{
				ISecretRoll secretRoll = spappDeploymentGroup as ISecretRoll;
				if (secretRoll != null)
				{
					list.Add(spappDeploymentGroup);
				}
			}
			List<SPAppTask> list2 = new List<SPAppTask>();
			foreach (Task task in list)
			{
				if (!overwrite)
				{
					list2.Add(new SPAppTask(task, SPAppTaskOperation.SecretRoll, true));
				}
				else
				{
					list2.Add(new SPAppTask(task, SPAppTaskOperation.SecretRollOverwrite, true));
				}
			}
			List<Tuple<SPAppTask, SPAppTask>> list3 = SPAppTaskTree.GenerateDependenciesBetween(new ICollection<SPAppTask>[] { list2 });
			this.tasks = list2;
			this.dependencies = list3;
		}
	}
}
