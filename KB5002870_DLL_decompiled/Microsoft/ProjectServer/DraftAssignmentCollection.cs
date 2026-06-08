using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "FC63C328-5967-4990-A5A9-0C3E3C702B99", CollectionChildItemType = typeof(DraftAssignment), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/Assignments")]
public class DraftAssignmentCollection : AssignmentCollection, IEnumerable<DraftAssignment>, IEnumerable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/Assignments";

	private DraftAssignmentCollection _original;

	private Lazy<Dictionary<Guid, DraftAssignment>> _assignments;

	internal DraftAssignmentCollection()
	{
		Func<Dictionary<Guid, DraftAssignment>> valueFactory = () => (from r in base.ProjectData.Assignment.OfType<ProjectDataSet.AssignmentRow>()
			where (!base.ResId.HasValue || base.ResId.Value == r.RES_UID) && (!base.TaskId.HasValue || base.TaskId.Value == r.TASK_UID)
			select CreateAssignment(r)).ToDictionary((DraftAssignment a) => a.AssignmentRow.ASSN_UID);
		_assignments = new Lazy<Dictionary<Guid, DraftAssignment>>(valueFactory);
	}

	internal DraftAssignmentCollection CreateFilteredCollection(Guid? resId, Guid? taskId)
	{
		if (!resId.HasValue && !taskId.HasValue)
		{
			return this;
		}
		DraftAssignmentCollection draftAssignmentCollection = new DraftAssignmentCollection();
		draftAssignmentCollection.ProjectEntity = base.ProjectEntity;
		draftAssignmentCollection.ProjectData = base.ProjectData;
		draftAssignmentCollection.ResId = resId;
		draftAssignmentCollection.TaskId = taskId;
		draftAssignmentCollection._original = this;
		draftAssignmentCollection._assignments = null;
		return draftAssignmentCollection;
	}

	private DraftAssignment CreateAssignment(ProjectDataSet.AssignmentRow row)
	{
		DraftAssignment draftAssignment = new DraftAssignment();
		draftAssignment.ClientId = row.ASSN_UID;
		draftAssignment.Collection = this;
		draftAssignment.ProjectData = base.ProjectData;
		draftAssignment.AssignmentRow = row;
		return draftAssignment;
	}

	private bool IncludeInFilter(DraftAssignment assn)
	{
		if (assn == null || !assn.IsProjectSummaryTaskAssignment || assn.Resource == null)
		{
			return IncludeInFilter(assn.Resource, assn.Task);
		}
		return IncludeInFilter(assn.Resource.Id, assn.AssignmentRow.TASK_UID);
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public DraftAssignment GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public DraftAssignment GetByGuid(Guid uid)
	{
		DraftAssignment value = null;
		if (_original == null)
		{
			_assignments.Value.TryGetValue(uid, out value);
		}
		else
		{
			value = _original.GetByGuid(uid);
			if (!IncludeInFilter(value))
			{
				value = null;
			}
		}
		return value;
	}

	public IEnumerator<DraftAssignment> GetEnumerator()
	{
		IEnumerable<DraftAssignment> source = ((_original == null) ? _assignments.Value.Values.AsEnumerable() : _original.Where((DraftAssignment assn) => IncludeInFilter(assn)));
		return source.OrderBy((DraftAssignment a) => (a.Task != null) ? a.Task.TaskRow.GetValue<int>("TASK_ID") : 0).ThenBy((DraftAssignment a) => a.Resource.Name, StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true)).GetEnumerator();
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
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "d", Condition = "A non-budget resource cannot be assigned to the Project Summary Task.", ErrorType = typeof(PJClientCallableException), ErrorCode = 136)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public DraftAssignment Add(AssignmentCreationInformation parameters)
	{
		DraftAssignment draftAssignment = null;
		if (_original == null)
		{
			IDraftProject draftProject = GetDraftProject();
			bool flag = parameters.Id == default(Guid);
			if (flag)
			{
				parameters.Id = PSUtility.NewSequentialUid();
			}
			ProjectDataSet.AssignmentRow assignmentRow = (flag ? null : base.ProjectData.Assignment.FindByASSN_UIDPROJ_UID(parameters.Id, draftProject.Id));
			if (assignmentRow == null)
			{
				assignmentRow = base.ProjectData.Assignment.NewAssignmentRow();
				assignmentRow.PROJ_UID = draftProject.Id;
				assignmentRow.PROJ_NAME = draftProject.Name;
				assignmentRow.ASSN_UID = parameters.Id;
				assignmentRow.TASK_UID = parameters.TaskId;
				assignmentRow.RES_UID = parameters.ResourceId;
				if (parameters.Start != default(DateTime))
				{
					assignmentRow.ASSN_START_DATE = parameters.Start;
				}
				if (parameters.Finish != default(DateTime))
				{
					assignmentRow.ASSN_FINISH_DATE = parameters.Finish;
				}
				if (!string.IsNullOrWhiteSpace(parameters.Notes))
				{
					assignmentRow.ASSN_NOTES = parameters.Notes;
				}
				base.ProjectData.Assignment.AddAssignmentRow(assignmentRow);
				draftAssignment = CreateAssignment(assignmentRow);
				if (RESTfulCreateOperationContext.Current != null)
				{
					RESTfulCreateOperationContext.Current.Update(draftAssignment);
				}
				draftProject.Snapshot(DraftProject.SnapshotType.AddAssignment);
				if (RESTfulOperationContext.Current != null)
				{
					draftProject.Update();
				}
				if (_assignments.IsValueCreated)
				{
					_assignments.Value.Add(parameters.Id, draftAssignment);
				}
			}
		}
		else if (IncludeInFilter(parameters.ResourceId, parameters.TaskId))
		{
			draftAssignment = _original.Add(parameters);
		}
		return draftAssignment;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(DraftAssignment assignment)
	{
		bool flag = false;
		if (_original == null)
		{
			Guid clientId = assignment.ClientId;
			flag = _assignments.Value.Remove(clientId);
			if (flag)
			{
				IDraftProject draftProject = GetDraftProject();
				ProjectDataSet.AssignmentRow assignmentRow = base.ProjectData.Assignment.FindByASSN_UIDPROJ_UID(clientId, draftProject.Id);
				if (assignmentRow != null)
				{
					assignmentRow.Delete();
					draftProject.Snapshot(DraftProject.SnapshotType.DeleteAssignment);
				}
			}
		}
		else if (IncludeInFilter(assignment))
		{
			flag = _original.Remove(assignment);
		}
		return flag;
	}
}
