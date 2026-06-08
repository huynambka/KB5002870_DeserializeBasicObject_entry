using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "edc01722-025d-432a-bed1-4a2aa1faf069", ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful), DeleteMethodClientName = "DeleteObject")]
public class TaskPlanLink : PJClientCallable
{
	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(5)
	{
		{ "PROJ_UID", "ProjectId" },
		{ "TASK_UID", "TaskId" },
		{ "GROUP_UID", "GroupId" },
		{ "PLAN_UID", "PlanId" },
		{ "CREATED_DATE", "Created" }
	});

	internal TaskPlanLinksDataSet.TaskPlanLinksRow TaskPlanLinkRow { get; set; }

	internal PublishedTask ParentTask { get; set; }

	[ClientCallableProperty]
	public string Id => PlanId;

	[ClientCallableProperty]
	public Guid ProjectId => TaskPlanLinkRow.PROJ_UID;

	[ClientCallableProperty]
	public Guid TaskId => TaskPlanLinkRow.TASK_UID;

	[ClientCallableProperty]
	public Guid GroupId => TaskPlanLinkRow.GROUP_UID;

	[ClientCallableProperty]
	public string PlanId => TaskPlanLinkRow.PLAN_UID;

	[ClientCallableProperty]
	public DateTime Created
	{
		get
		{
			if (!TaskPlanLinkRow.IsCREATED_DATENull())
			{
				return TaskPlanLinkRow.CREATED_DATE;
			}
			return default(DateTime);
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	[ClientCallableMethod]
	public void DeleteObject()
	{
		ParentTask.DeleteTaskPlanLink();
	}
}
