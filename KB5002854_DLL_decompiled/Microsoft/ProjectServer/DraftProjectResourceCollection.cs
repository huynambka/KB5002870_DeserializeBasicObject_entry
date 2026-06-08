using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "21317BD3-C5FC-431D-8283-F4AC2C508C63", CollectionChildItemType = typeof(DraftProjectResource), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/ProjectResources")]
public class DraftProjectResourceCollection : ProjectResourceCollection, IEnumerable<DraftProjectResource>, IEnumerable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/ProjectResources";

	private Lazy<Dictionary<Guid, DraftProjectResource>> _resources;

	internal DraftProjectResourceCollection()
	{
		Func<Dictionary<Guid, DraftProjectResource>> valueFactory = () => base.ProjectData.ProjectResource.OfType<ProjectDataSet.ProjectResourceRow>().ToDictionary((ProjectDataSet.ProjectResourceRow r) => r.RES_UID, (ProjectDataSet.ProjectResourceRow r) => CreateProjectResource(r));
		_resources = new Lazy<Dictionary<Guid, DraftProjectResource>>(valueFactory);
	}

	private DraftProjectResource CreateProjectResource(ProjectDataSet.ProjectResourceRow row)
	{
		DraftProjectResource draftProjectResource = new DraftProjectResource();
		draftProjectResource.ClientId = row.RES_UID;
		draftProjectResource.Collection = this;
		draftProjectResource.ProjectData = base.ProjectData;
		draftProjectResource.ProjectResourceRow = row;
		return draftProjectResource;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public DraftProjectResource GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public DraftProjectResource GetByGuid(Guid uid)
	{
		_resources.Value.TryGetValue(uid, out var value);
		return value;
	}

	public IEnumerator<DraftProjectResource> GetEnumerator()
	{
		return _resources.Value.Values.OrderBy((DraftProjectResource r) => r.Name, StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true)).GetEnumerator();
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
	public DraftProjectResource Add(ProjectResourceCreationInformation parameters)
	{
		DraftProjectResource draftProjectResource = null;
		bool flag = parameters.Id == default(Guid);
		if (flag)
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		IDraftProject draftProject = GetDraftProject();
		ProjectDataSet.ProjectResourceRow projectResourceRow = (flag ? null : base.ProjectData.ProjectResource.FindByRES_UIDPROJ_UID(parameters.Id, draftProject.Id));
		if (projectResourceRow == null)
		{
			projectResourceRow = base.ProjectData.ProjectResource.NewProjectResourceRow();
			projectResourceRow.PROJ_UID = draftProject.Id;
			projectResourceRow.PROJ_NAME = draftProject.Name;
			projectResourceRow.RES_UID = parameters.Id;
			projectResourceRow.RES_NAME = parameters.Name;
			if (!string.IsNullOrWhiteSpace(parameters.Account))
			{
				projectResourceRow.WRES_ACCOUNT = parameters.Account;
			}
			if (!string.IsNullOrWhiteSpace(parameters.Email))
			{
				projectResourceRow.WRES_EMAIL = parameters.Email;
			}
			if (!string.IsNullOrWhiteSpace(parameters.Notes))
			{
				projectResourceRow.RES_NOTES = parameters.Notes;
			}
			base.ProjectData.ProjectResource.AddProjectResourceRow(projectResourceRow);
			draftProjectResource = CreateProjectResource(projectResourceRow);
			if (RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(draftProjectResource);
			}
			draftProject.Snapshot(DraftProject.SnapshotType.AddProjectResource);
			if (RESTfulOperationContext.Current != null)
			{
				draftProject.Update();
			}
			if (_resources.IsValueCreated)
			{
				_resources.Value.Add(parameters.Id, draftProjectResource);
			}
		}
		return draftProjectResource;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been created but not yet published, or it has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public DraftProjectResource AddEnterpriseResource(EnterpriseResource resource)
	{
		QueueJob createdQueueJob;
		return AddEnterpriseResourceInternal(resource, out createdQueueJob);
	}

	private DraftProjectResource AddEnterpriseResourceInternal(EnterpriseResource resource, out QueueJob createdQueueJob)
	{
		DraftProjectResource draftProjectResource = null;
		createdQueueJob = null;
		IDraftProject draftProject = GetDraftProject();
		ProjectDataSet.ProjectResourceRow projectResourceRow = base.ProjectData.ProjectResource.FindByRES_UIDPROJ_UID(resource.Id, draftProject.Id);
		if (projectResourceRow == null)
		{
			projectResourceRow = base.ProjectData.ProjectResource.NewProjectResourceRow();
			projectResourceRow.PROJ_UID = draftProject.Id;
			projectResourceRow.PROJ_NAME = draftProject.Name;
			projectResourceRow.RES_UID = resource.Id;
			projectResourceRow.RES_NAME = resource.Name;
			projectResourceRow.RES_IS_ENTERPRISE_RESOURCE = true;
			base.ProjectData.ProjectResource.AddProjectResourceRow(projectResourceRow);
			draftProject.Snapshot(DraftProject.SnapshotType.UpdateProjectTeam);
			draftProjectResource = CreateProjectResource(projectResourceRow);
			if (RESTfulOperationContext.Current != null)
			{
				createdQueueJob = draftProject.Update();
			}
			if (_resources.IsValueCreated)
			{
				_resources.Value.Add(resource.Id, draftProjectResource);
			}
		}
		return draftProjectResource;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been created but not yet published, or it has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ReturnObjectIdentity = false, ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public QueueJob AddEnterpriseResourceById(Guid resourceId)
	{
		EnterpriseResource byId = EnterpriseResourceCollection.Instance.GetById(resourceId.ToString());
		AddEnterpriseResourceInternal(byId, out var createdQueueJob);
		return createdQueueJob;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(DraftProjectResource resource)
	{
		bool flag = false;
		Guid clientId = resource.ClientId;
		flag = _resources.Value.Remove(clientId);
		if (flag)
		{
			IDraftProject draftProject = GetDraftProject();
			ProjectDataSet.ProjectResourceRow projectResourceRow = base.ProjectData.ProjectResource.FindByRES_UIDPROJ_UID(clientId, draftProject.Id);
			if (projectResourceRow != null)
			{
				DraftProject.SnapshotType type = ((!projectResourceRow.IsRES_IS_ENTERPRISE_RESOURCENull() && projectResourceRow.RES_IS_ENTERPRISE_RESOURCE) ? DraftProject.SnapshotType.UpdateProjectTeam : DraftProject.SnapshotType.DeleteProjectResource);
				projectResourceRow.Delete();
				draftProject.Snapshot(type);
			}
		}
		return flag;
	}
}
