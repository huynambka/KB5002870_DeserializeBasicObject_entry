using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Packaging;

internal class SPConnectionStringDependency : SPAppDeploymentGroupDependency
{
	internal IConnectionStringDestination Destination { get; set; }

	internal IConnectionStringSource Source { get; set; }

	internal SPConnectionStringDependency(IConnectionStringSource connectionStringSource, IConnectionStringDestination connectionStringDestination)
	{
		Source = connectionStringSource;
		Destination = connectionStringDestination;
	}

	internal override void Exchange()
	{
		Source.GetConnectionStringParts(out var sssTargetAppId, out var databaseName, out var serverReferenceId);
		Destination.SetConnectionStringParts(sssTargetAppId, databaseName, serverReferenceId);
	}

	internal override void Exchange(IEnumerable<Task> tasks)
	{
		Type type = Source.GetType();
		Type type2 = Destination.GetType();
		IConnectionStringSource connectionStringSource = null;
		IConnectionStringDestination connectionStringDestination = null;
		foreach (Task task in tasks)
		{
			Type type3 = task.GetType();
			if (type3.Equals(type))
			{
				connectionStringSource = (IConnectionStringSource)task;
			}
			else if (type3.Equals(type2))
			{
				connectionStringDestination = (IConnectionStringDestination)task;
			}
		}
		connectionStringSource.GetConnectionStringParts(out var sssTargetAppId, out var databaseName, out var serverReferenceId);
		connectionStringDestination.SetConnectionStringParts(sssTargetAppId, databaseName, serverReferenceId);
	}

	internal override IEnumerable<Task> GetDestinationTasks(IEnumerable<Task> tasks)
	{
		List<Task> list = new List<Task>();
		Type type = Destination.GetType();
		foreach (Task task in tasks)
		{
			Type type2 = task.GetType();
			if (type2.Equals(type))
			{
				list.Add(task);
			}
		}
		return list;
	}
}
