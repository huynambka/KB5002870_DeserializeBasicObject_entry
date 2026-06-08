using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Packaging;

internal class SPSearchConfigDependency : SPAppDeploymentGroupDependency
{
	internal ISearchConfigDestination Destination { get; set; }

	internal ISearchConfigSource Source { get; set; }

	internal SPSearchConfigDependency(ISearchConfigSource searchConfigSource, ISearchConfigDestination searchConfigDestination)
	{
		Source = searchConfigSource;
		Destination = searchConfigDestination;
	}

	internal override void Exchange()
	{
		Guid searchConfigWebId = Source.GetSearchConfigWebId();
		Destination.SetSearchConfigWebId(searchConfigWebId);
	}

	internal override void Exchange(IEnumerable<Task> tasks)
	{
		Type type = Source.GetType();
		Type type2 = Destination.GetType();
		ISearchConfigSource searchConfigSource = null;
		ISearchConfigDestination searchConfigDestination = null;
		foreach (Task task in tasks)
		{
			Type type3 = task.GetType();
			if (type3.Equals(type))
			{
				searchConfigSource = (ISearchConfigSource)task;
			}
			else if (type3.Equals(type2))
			{
				searchConfigDestination = (ISearchConfigDestination)task;
			}
		}
		if (searchConfigSource != null)
		{
			Guid searchConfigWebId = searchConfigSource.GetSearchConfigWebId();
			searchConfigDestination.SetSearchConfigWebId(searchConfigWebId);
		}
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
