using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "96B053E0-4980-42B1-8CB2-4EFFEE328783", CollectionChildItemType = typeof(DraftTaskLink), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/TaskLinks")]
public class DraftTaskLinkCollection : TaskLinkCollection, IEnumerable<DraftTaskLink>, IEnumerable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/TaskLinks";

	private DraftTaskLinkCollection _original;

	private Lazy<Dictionary<Guid, DraftTaskLink>> _taskLinks;

	internal DraftTaskLinkCollection()
	{
		Func<Dictionary<Guid, DraftTaskLink>> valueFactory = () => (from r in base.ProjectData.Dependency.OfType<ProjectDataSet.DependencyRow>()
			where (!base.StartId.HasValue || base.StartId.Value == r.LINK_PRED_UID) && (!base.EndId.HasValue || base.EndId.Value == r.LINK_SUCC_UID)
			select r).ToDictionary((ProjectDataSet.DependencyRow r) => r.LINK_UID, (ProjectDataSet.DependencyRow r) => CreateTaskLink(r));
		_taskLinks = new Lazy<Dictionary<Guid, DraftTaskLink>>(valueFactory);
	}

	internal DraftTaskLinkCollection CreateFilteredCollection(Guid? startId, Guid? endId)
	{
		if (!startId.HasValue && !endId.HasValue)
		{
			return this;
		}
		DraftTaskLinkCollection draftTaskLinkCollection = new DraftTaskLinkCollection();
		draftTaskLinkCollection.ProjectEntity = base.ProjectEntity;
		draftTaskLinkCollection.ProjectData = base.ProjectData;
		draftTaskLinkCollection.StartId = startId;
		draftTaskLinkCollection.EndId = endId;
		draftTaskLinkCollection._original = this;
		return draftTaskLinkCollection;
	}

	private DraftTaskLink CreateTaskLink(ProjectDataSet.DependencyRow row)
	{
		DraftTaskLink draftTaskLink = new DraftTaskLink();
		draftTaskLink.ClientId = row.LINK_UID;
		draftTaskLink.Collection = this;
		draftTaskLink.ProjectData = base.ProjectData;
		draftTaskLink.DependencyRow = row;
		return draftTaskLink;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public DraftTaskLink GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public DraftTaskLink GetByGuid(Guid uid)
	{
		DraftTaskLink value = null;
		if (_original == null)
		{
			_taskLinks.Value.TryGetValue(uid, out value);
		}
		else
		{
			value = _original.GetByGuid(uid);
			if (!IncludeInFilter(value.Start, value.End))
			{
				value = null;
			}
		}
		return value;
	}

	public IEnumerator<DraftTaskLink> GetEnumerator()
	{
		IEnumerable<DraftTaskLink> source = ((_original == null) ? _taskLinks.Value.Values.AsEnumerable() : _original.Where((DraftTaskLink link) => IncludeInFilter(link.Start, link.End)));
		return source.OrderBy((DraftTaskLink t) => t.Start.TaskRow.GetValue<int>("TASK_ID")).GetEnumerator();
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
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public DraftTaskLink Add(TaskLinkCreationInformation parameters)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected I4, but got Unknown
		DraftTaskLink draftTaskLink = null;
		if (_original == null)
		{
			IDraftProject draftProject = GetDraftProject();
			bool flag = parameters.Id == default(Guid);
			if (flag)
			{
				parameters.Id = PSUtility.NewSequentialUid();
			}
			ProjectDataSet.DependencyRow dependencyRow = (flag ? null : base.ProjectData.Dependency.FindByLINK_UIDPROJ_UID(parameters.Id, draftProject.Id));
			if (dependencyRow == null)
			{
				dependencyRow = base.ProjectData.Dependency.NewDependencyRow();
				dependencyRow.PROJ_UID = draftProject.Id;
				dependencyRow.LINK_UID = parameters.Id;
				dependencyRow.LINK_TYPE = (int)parameters.DependencyType;
				dependencyRow.LINK_PRED_UID = parameters.StartId;
				dependencyRow.LINK_SUCC_UID = parameters.EndId;
				if (!string.IsNullOrWhiteSpace(parameters.LinkLagDuration))
				{
					if (!TryParseDuration(parameters.LinkLagDuration, out var duration))
					{
						throw new PJClientCallableException(PSErrorID.TaskLinkLagInvalid);
					}
					dependencyRow.LINK_LAG = duration.Value;
					dependencyRow.LINK_LAG_FMT = (byte)duration.Format;
				}
				base.ProjectData.Dependency.AddDependencyRow(dependencyRow);
				draftTaskLink = CreateTaskLink(dependencyRow);
				if (RESTfulCreateOperationContext.Current != null)
				{
					RESTfulCreateOperationContext.Current.Update(draftTaskLink);
				}
				draftProject.Snapshot(DraftProject.SnapshotType.AddTaskLink);
				if (RESTfulOperationContext.Current != null)
				{
					draftProject.Update();
				}
				if (_taskLinks.IsValueCreated)
				{
					_taskLinks.Value.Add(parameters.Id, draftTaskLink);
				}
			}
		}
		else if (IncludeInFilter(parameters.StartId, parameters.EndId))
		{
			draftTaskLink = _original.Add(parameters);
		}
		return draftTaskLink;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(DraftTaskLink TaskLink)
	{
		bool flag = false;
		if (_original == null)
		{
			Guid clientId = TaskLink.ClientId;
			flag = _taskLinks.Value.Remove(clientId);
			if (flag)
			{
				IDraftProject draftProject = GetDraftProject();
				ProjectDataSet.DependencyRow dependencyRow = base.ProjectData.Dependency.FindByLINK_UIDPROJ_UID(clientId, draftProject.Id);
				if (dependencyRow != null)
				{
					dependencyRow.Delete();
					draftProject.Snapshot(DraftProject.SnapshotType.DeleteTaskLink);
				}
			}
		}
		else if (IncludeInFilter(TaskLink.Start, TaskLink.End))
		{
			flag = _original.Remove(TaskLink);
		}
		return flag;
	}
}
