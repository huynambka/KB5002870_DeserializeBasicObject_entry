using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAppSecretRollTaskTree : SPAppTaskTree
{
	internal SPAppSecretRollTaskTree(List<SPAppDeploymentGroup> deploymentGroups, Guid appInstanceId, Guid siteId, bool overwrite)
	{
		List<Task> list = new List<Task>();
		foreach (SPAppDeploymentGroup deploymentGroup in deploymentGroups)
		{
			if (deploymentGroup is ISecretRoll)
			{
				list.Add(deploymentGroup);
			}
		}
		List<SPAppTask> list2 = new List<SPAppTask>();
		foreach (Task item in list)
		{
			if (!overwrite)
			{
				list2.Add(new SPAppTask(item, SPAppTaskOperation.SecretRoll, isRollback: true));
			}
			else
			{
				list2.Add(new SPAppTask(item, SPAppTaskOperation.SecretRollOverwrite, isRollback: true));
			}
		}
		List<Tuple<SPAppTask, SPAppTask>> list3 = SPAppTaskTree.GenerateDependenciesBetween(list2);
		tasks = list2;
		dependencies = list3;
	}
}
