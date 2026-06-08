using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "8D842010-5471-4748-AB8A-ED6DF0494F3D", CollectionChildItemType = typeof(PublishedProject), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/Projects")]
public class ProjectCollection : PJClientCallable, IQueryable<PublishedProject>, IEnumerable<PublishedProject>, IQueryable, IEnumerable
{
	internal const string UrlSegment = "Projects";

	internal const string UrlPath = "ProjectServer/Projects";

	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects";

	private IProjectCollectionDataProvider _dataProvider;

	private List<DraftProject> _pending;

	private Dictionary<Guid, PublishedProject> _deleted;

	internal static ProjectCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new ProjectCollection()).Value;

	public Expression Expression => _dataProvider.Expression;

	public Type ElementType => _dataProvider.ElementType;

	public IQueryProvider Provider => _dataProvider.Provider;

	internal static void EnsureInstanceContainsProjects(Func<IEnumerable<Guid>> projectUidsRetrievalDelegate)
	{
		PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new ProjectCollection(projectUidsRetrievalDelegate()));
	}

	private ProjectCollection()
	{
		_ = PJClientCallable<UpdateTracker>.CurrentMethod;
		if (KillSwitch.CSOMWorkflowImprovementsKillSwitch_IsActivated)
		{
			_dataProvider = new ProjectsCollectionIncrementalDataProvider(base.Context.LanguageCulture);
		}
		else
		{
			_dataProvider = new ProjectsCollectionIncrementalDataProviderV2(base.Context.LanguageCulture);
		}
		_pending = new List<DraftProject>();
		_deleted = new Dictionary<Guid, PublishedProject>();
	}

	private ProjectCollection(IEnumerable<Guid> projectUids)
		: this()
	{
		_dataProvider.RetrieveDataForProjects(projectUids.ToArray());
	}

	internal static PublishedProject CreatePublishedProject(IProjectCollectionDataProvider dataProvider, ProjectDataSet.ProjectRow row, bool isUnpublished)
	{
		if (row != null)
		{
			PublishedProject publishedProject = new PublishedProject();
			publishedProject.ClientId = row.PROJ_UID;
			publishedProject.StatusRow = row;
			publishedProject.IsUnpublished = isUnpublished;
			publishedProject.LazyDraftRow = new Lazy<ProjectDataSet.ProjectRow>(() => isUnpublished ? row : dataProvider.GetDraftRowById(row.PROJ_UID));
			return publishedProject;
		}
		throw new PJClientCallableException(PSErrorID.ProjectNotFound);
	}

	internal static bool CheckBasicProjectAppPermission(bool write, Guid projectId, bool throwError = true)
	{
		AppPermissions.Right right = AppPermissions.Right.Write;
		if (!write)
		{
			right |= AppPermissions.Right.Read;
		}
		if (!AppPermission.Check(AppPermissions.Scope.BasicProjectAll, right) && (projectId == default(Guid) || !AppPermission.Check(AppPermissions.Scope.BasicProjectSpecific, right, projectId)))
		{
			if (throwError)
			{
				throw new PJClientCallableException(PSErrorID.GeneralSecurityAccessDenied);
			}
			return false;
		}
		return true;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public PublishedProject GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return RESTfulGetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public PublishedProject GetByGuid(Guid uid)
	{
		return _dataProvider.GetByGuid(uid);
	}

	internal PublishedProject RESTfulGetByGuid(Guid uid)
	{
		PublishedProject publishedProject = GetByGuid(uid);
		if (publishedProject == null && RESTfulOperationContext.Current != null)
		{
			publishedProject = GetDeletedPlaceholder(uid);
		}
		return publishedProject;
	}

	internal PublishedProject GetDeletedPlaceholder(Guid uid)
	{
		if (!_deleted.TryGetValue(uid, out var value))
		{
			PublishedProject publishedProject = new PublishedProject(isDeletedPlaceholder: true);
			publishedProject.ClientId = uid;
			value = publishedProject;
			_deleted.Add(uid, value);
		}
		return value;
	}

	public IEnumerator<PublishedProject> GetEnumerator()
	{
		return _dataProvider.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The list specified in parameters.TaskList is not compatible with importing as a project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 32503)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "The web containing the list specified in parameters.TaskList is already associated with a project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 32504)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public PublishedProject Add(ProjectCreationInformation parameters)
	{
		CheckBasicProjectAppPermission(write: true, default(Guid));
		if (parameters.TaskList != null)
		{
			CheckTaskListParameter(parameters.TaskList);
		}
		else if (parameters.WebId != default(Guid) && parameters.ListId != default(Guid))
		{
			SPWeb val = base.Context.Site.OpenWeb(parameters.WebId);
			try
			{
				CheckTaskListParameter(val.Lists[parameters.ListId]);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		PublishedProject publishedProject = null;
		bool flag = parameters.Id == default(Guid);
		if (flag)
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		if (flag || GetByGuid(parameters.Id) == null)
		{
			ProjectDataSet ds = new ProjectDataSet();
			ProjectDataSet.ProjectRow projectRow = ds.Project.NewProjectRow();
			projectRow.PROJ_UID = parameters.Id;
			projectRow.PROJ_NAME = parameters.Name;
			projectRow.PROJ_TYPE = 0;
			if (parameters.EnterpriseProjectTypeId != default(Guid))
			{
				projectRow.ENTERPRISE_PROJECT_TYPE_UID = parameters.EnterpriseProjectTypeId;
			}
			if (parameters.Start != default(DateTime))
			{
				projectRow.PROJ_INFO_START_DATE = parameters.Start;
			}
			if (!string.IsNullOrWhiteSpace(parameters.Description))
			{
				projectRow.WPROJ_DESCRIPTION = parameters.Description;
			}
			ds.Project.AddProjectRow(projectRow);
			publishedProject = CreatePublishedProject(_dataProvider, projectRow, isUnpublished: true);
			publishedProject.LazyProjectData = new Lazy<ProjectDataSet>(() => ds);
			publishedProject.StatusRow = null;
			if (parameters.TaskList != null)
			{
				publishedProject.WebId = parameters.TaskList.ParentWeb.ID;
				publishedProject.ListId = parameters.TaskList.ID;
			}
			DraftProject draft = publishedProject.Draft;
			if (RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(draft);
			}
			_pending.Add(draft);
			if (!publishedProject.IsImportedPlaceholder)
			{
				((IDraftProject)draft).Snapshot(DraftProject.SnapshotType.AddProject);
			}
			if (RESTfulOperationContext.Current != null)
			{
				draft.Update();
			}
			_dataProvider.Add(parameters.Id, publishedProject);
		}
		return publishedProject;
	}

	private void CheckTaskListParameter(SPList taskList)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		if (!((SPSecurableObject)taskList).DoesUserHavePermissions((SPBasePermissions)1) || taskList.ParentWeb == null || !((SPSecurableObject)taskList.ParentWeb).DoesUserHavePermissions((SPBasePermissions)131072))
		{
			throw new PJClientCallableException(PSErrorID.GeneralSecurityAccessDenied);
		}
		if ((int)taskList.BaseTemplate != 171)
		{
			throw new PJClientCallableException(PSErrorID.CSOMTaskListIncompatibleWithImport);
		}
		Guid[] source = CallPSITag(2215959u, (PSI psi) => psi.CSOMWebService.AdminGetUsedWorkspacesIds());
		if (source.Contains(taskList.ParentWeb.ID))
		{
			throw new PJClientCallableException(PSErrorID.CSOMProjectSiteInUse);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(PublishedProject project)
	{
		bool flag = false;
		Guid clientId = project.ClientId;
		CheckBasicProjectAppPermission(write: true, clientId);
		flag = _dataProvider.Remove(project);
		if (flag)
		{
			DraftProject draftProject = project.CheckOut();
			if (draftProject != null)
			{
				((IDraftProject)draftProject).Snapshot(DraftProject.SnapshotType.DeleteProject);
				if (!_pending.Remove(draftProject))
				{
					_pending.Add(draftProject);
				}
			}
		}
		return flag;
	}

	internal void OnDraftUpdated(DraftProject draft)
	{
		_pending.Remove(draft);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The draft project should be brand new or still checked out when Validate is called.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void Validate()
	{
		foreach (DraftProject item in _pending)
		{
			item.Validate();
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The draft project should be brand new or still checked out when Update is called.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public QueueJob Update()
	{
		QueueJob queueJob = null;
		if (_pending.Any())
		{
			List<DraftProject> pending = _pending;
			_pending = new List<DraftProject>();
			foreach (DraftProject item in pending)
			{
				QueueJob queueJob2 = item.Update();
				if (queueJob == null || queueJob2.JobState != QueueConstants.JobState.Success)
				{
					queueJob = queueJob2;
				}
			}
		}
		return queueJob;
	}
}
