using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "E3344236-B586-4346-BBF8-1A123F4F7734", CollectionChildItemType = typeof(DraftTask), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/Tasks")]
public class DraftTaskCollection : TaskCollection, IEnumerable<DraftTask>, IEnumerable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/Tasks";

	private static readonly Guid RemoveBLValidationFromCSOMTaskCreation_KillSwitch = new Guid("5db124bf-f46a-4bad-b6f5-9125fd91fd6c");

	private Lazy<Dictionary<Guid, DraftTask>> _tasks;

	internal DraftTaskCollection()
	{
		Func<Dictionary<Guid, DraftTask>> valueFactory = () => (from r in base.ProjectData.Task.OfType<ProjectDataSet.TaskRow>()
			where r.IsTASK_PARENT_UIDNull() || r.TASK_PARENT_UID != r.TASK_UID
			select r).ToDictionary((ProjectDataSet.TaskRow r) => r.TASK_UID, (ProjectDataSet.TaskRow r) => CreateTask(r));
		_tasks = new Lazy<Dictionary<Guid, DraftTask>>(valueFactory);
	}

	private DraftTask CreateTask(ProjectDataSet.TaskRow row)
	{
		DraftTask draftTask = new DraftTask();
		draftTask.ClientId = row.TASK_UID;
		draftTask.Collection = this;
		draftTask.ProjectData = base.ProjectData;
		draftTask.TaskRow = row;
		return draftTask;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public DraftTask GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public DraftTask GetByGuid(Guid uid)
	{
		_tasks.Value.TryGetValue(uid, out var value);
		return value;
	}

	public IEnumerator<DraftTask> GetEnumerator()
	{
		return _tasks.Value.Values.OrderBy((DraftTask t) => t.TaskRow.GetValue<int>("TASK_ID")).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private IDraftProject GetDraftProject()
	{
		return (IDraftProject)base.ProjectEntity;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "An invalid object identifier was specified in the TaskCreationInformation parameters.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10000)]
	[ClientCallableExceptionConstraint(FixedId = "d", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public DraftTask Add(TaskCreationInformation parameters)
	{
		DraftTask result = null;
		bool flag = parameters.Id == default(Guid);
		if (flag)
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		IDraftProject draftProject = GetDraftProject();
		ProjectDataSet.TaskRow taskRow = (flag ? null : base.ProjectData.Task.FindByTASK_UIDPROJ_UID(parameters.Id, draftProject.Id));
		if (taskRow != null)
		{
			return result;
		}
		taskRow = base.ProjectData.Task.NewTaskRow();
		taskRow.PROJ_UID = draftProject.Id;
		taskRow.PROJ_NAME = draftProject.Name;
		taskRow.PROJ_TYPE = (int)draftProject.ProjectType;
		taskRow.TASK_UID = parameters.Id;
		taskRow.TASK_NAME = parameters.Name;
		if (SPKillSwitch.IsActivated(RemoveBLValidationFromCSOMTaskCreation_KillSwitch, "1/4/2017", "ProjectServer_RemoveBLValidationFromCSOMTaskCreation"))
		{
			if (parameters.AddAfterId != default(Guid))
			{
				if (parameters.AddAfterId == base.ProjectEntity.SummaryTaskId)
				{
					taskRow.AddPosition = 0;
				}
				else
				{
					DraftTask byGuid = GetByGuid(parameters.AddAfterId);
					if (byGuid == null)
					{
						throw new PJClientCallableException(PSErrorID.GeneralItemDoesNotExist);
					}
					if (parameters.ParentId == default(Guid))
					{
						taskRow.TASK_OUTLINE_LEVEL = byGuid.OutlineLevel;
					}
					else
					{
						if (parameters.ParentId != base.ProjectEntity.SummaryTaskId)
						{
							DraftTask draftTask = byGuid;
							while (draftTask != null && parameters.ParentId != draftTask.Id)
							{
								draftTask = draftTask.Parent;
							}
							if (draftTask == null)
							{
								throw new PJClientCallableException(PSErrorID.TaskAddPositionInvalid);
							}
							taskRow.TASK_OUTLINE_LEVEL = draftTask.OutlineLevel + 1;
						}
						taskRow.TASK_PARENT_UID = parameters.ParentId;
					}
					taskRow.AddPosition = 1;
					taskRow.AddAfterTaskUID = parameters.AddAfterId;
				}
			}
			else if (parameters.ParentId != default(Guid) && parameters.ParentId != base.ProjectEntity.SummaryTaskId)
			{
				if (RESTfulOperationContext.Current == null)
				{
					DraftTask byGuid2 = GetByGuid(parameters.ParentId);
					if (byGuid2 == null)
					{
						throw new PJClientCallableException(PSErrorID.GeneralItemDoesNotExist);
					}
					taskRow.TASK_OUTLINE_LEVEL = byGuid2.OutlineLevel + 1;
				}
				taskRow.TASK_PARENT_UID = parameters.ParentId;
			}
			else
			{
				taskRow.AddPosition = 2;
			}
		}
		else if (parameters.AddAfterId != default(Guid))
		{
			if (parameters.AddAfterId == base.ProjectEntity.SummaryTaskId)
			{
				taskRow.AddPosition = 0;
			}
			else
			{
				if (parameters.ParentId != default(Guid))
				{
					taskRow.TASK_PARENT_UID = parameters.ParentId;
				}
				taskRow.AddPosition = 1;
				taskRow.AddAfterTaskUID = parameters.AddAfterId;
			}
		}
		else if (parameters.ParentId != default(Guid) && parameters.ParentId != base.ProjectEntity.SummaryTaskId)
		{
			taskRow.AddPosition = 1;
			taskRow.TASK_PARENT_UID = parameters.ParentId;
		}
		else
		{
			taskRow.AddPosition = 2;
		}
		if (!string.IsNullOrWhiteSpace(parameters.Notes))
		{
			taskRow.TASK_NOTES = parameters.Notes;
		}
		if (parameters.Start != default(DateTime))
		{
			taskRow.TASK_START_DATE = parameters.Start.Date.Add(draftProject.DefaultStartTime.TimeOfDay);
		}
		if (parameters.Finish != default(DateTime))
		{
			taskRow.TASK_FINISH_DATE = parameters.Finish.Date.Add(draftProject.DefaultFinishTime.TimeOfDay);
		}
		if (!string.IsNullOrWhiteSpace(parameters.Duration) && TryParseDuration(parameters.Duration, out var duration))
		{
			taskRow.TASK_DUR = duration.Value;
			taskRow.TASK_DUR_FMT = (byte)duration.Format;
		}
		taskRow.TASK_IS_MANUAL = parameters.IsManual;
		if (parameters.StatusManager != null)
		{
			EnterpriseResource enterpriseResource = null;
			enterpriseResource = EnterpriseResourceCollection.Instance.GetByUser(parameters.StatusManager);
			if (enterpriseResource == null)
			{
				throw new PJClientCallableException(PSErrorID.TaskStatusManagerInvalid);
			}
			taskRow.StatusManager = enterpriseResource.Id;
		}
		base.ProjectData.Task.AddTaskRow(taskRow);
		result = CreateTask(taskRow);
		if (RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(result);
		}
		draftProject.Snapshot(DraftProject.SnapshotType.AddTask);
		if (RESTfulOperationContext.Current != null)
		{
			draftProject.Update();
		}
		if (_tasks.IsValueCreated)
		{
			_tasks.Value.Add(parameters.Id, result);
		}
		return result;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(DraftTask task)
	{
		bool flag = false;
		Guid clientId = task.ClientId;
		flag = _tasks.Value.Remove(clientId);
		if (flag)
		{
			IDraftProject draftProject = GetDraftProject();
			ProjectDataSet.TaskRow taskRow = base.ProjectData.Task.FindByTASK_UIDPROJ_UID(clientId, draftProject.Id);
			if (taskRow != null)
			{
				taskRow.Delete();
				draftProject.Snapshot(DraftProject.SnapshotType.DeleteTask);
			}
		}
		return flag;
	}
}
