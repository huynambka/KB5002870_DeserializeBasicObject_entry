using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "D9B3228F-072B-4C87-99B6-72778AABEDC4", CollectionChildItemType = typeof(PublishedTask), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Tasks")]
public class PublishedTaskCollection : TaskCollection, IEnumerable<PublishedTask>, IEnumerable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Tasks";

	private Lazy<Dictionary<Guid, PublishedTask>> _tasks;

	internal PublishedTaskCollection()
	{
		Func<Dictionary<Guid, PublishedTask>> valueFactory = () => (from r in base.ProjectData.Task.OfType<ProjectDataSet.TaskRow>()
			where r.IsTASK_PARENT_UIDNull() || r.TASK_PARENT_UID != r.TASK_UID
			select r).ToDictionary((ProjectDataSet.TaskRow r) => r.TASK_UID, (ProjectDataSet.TaskRow r) => CreateTask(r));
		_tasks = new Lazy<Dictionary<Guid, PublishedTask>>(valueFactory);
	}

	private PublishedTask CreateTask(ProjectDataSet.TaskRow row)
	{
		PublishedTask publishedTask = new PublishedTask();
		publishedTask.ClientId = row.TASK_UID;
		publishedTask.Collection = this;
		publishedTask.ProjectData = base.ProjectData;
		publishedTask.TaskRow = row;
		return publishedTask;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public PublishedTask GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public PublishedTask GetByGuid(Guid uid)
	{
		_tasks.Value.TryGetValue(uid, out var value);
		return value;
	}

	public IEnumerator<PublishedTask> GetEnumerator()
	{
		return _tasks.Value.Values.OrderBy((PublishedTask t) => t.TaskRow.GetValue<int>("TASK_ID")).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
