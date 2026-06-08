using System;
using Microsoft.Office.Project.Scheduling;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "CD90B992-1932-4C4C-A4D8-299B9F9ED079", ObjectIdentityPropertyName = "ObjectId", ObjectVersionPropertyName = "ObjectVersion", FactoryType = typeof(DraftTaskLinkObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "RESTfulUpdate", PatchUpdateMethodClientName = "RESTfulUpdate", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/TaskLinks('{linkid}')")]
public class DraftTaskLink : TaskLink
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/TaskLinks('{linkid}')";

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	internal Guid StartId => default(Guid);

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	internal Guid EndId => default(Guid);

	[ClientCallableProperty]
	public DependencyType DependencyType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return base.DependencyTypeImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			base.DependencyTypeImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string LinkLagDuration
	{
		get
		{
			return base.LinkLagDurationImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.LinkLagDurationImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DraftTask Start => ((DraftProject)base.Collection.ProjectEntity).Tasks.GetByGuid(base.DependencyRow.LINK_PRED_UID);

	[ClientCallableProperty]
	public Guid PredecessorTaskId => base.DependencyRow.LINK_PRED_UID;

	[ClientCallableProperty]
	public DraftTask End => ((DraftProject)base.Collection.ProjectEntity).Tasks.GetByGuid(base.DependencyRow.LINK_SUCC_UID);

	[ClientCallableProperty]
	public Guid SuccessorTaskId => base.DependencyRow.LINK_SUCC_UID;

	internal DraftTaskLink()
	{
	}

	private IDraftProject GetDraftProject()
	{
		return (IDraftProject)base.Collection.ProjectEntity;
	}

	private void SnapshotUpdate()
	{
		GetDraftProject().Snapshot(DraftProject.SnapshotType.Update);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void RESTfulUpdate()
	{
		GetDraftProject().Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (((DraftTaskLinkCollection)base.Collection).Remove(this) && RESTfulOperationContext.Current != null)
		{
			RESTfulUpdate();
		}
	}
}
