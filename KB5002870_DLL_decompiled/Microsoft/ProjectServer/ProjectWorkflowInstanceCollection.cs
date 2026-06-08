using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "484a1b31-8bfa-43e5-848c-d08c759a8bcb", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(ProjectWorkflowInstance), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/ProjectServer/ProjectWorkflowInstances")]
public class ProjectWorkflowInstanceCollection : PJClientCallable, IQueryable<ProjectWorkflowInstance>, IEnumerable<ProjectWorkflowInstance>, IQueryable, IEnumerable
{
	internal const string UrlSegment = "ProjectWorkflowInstances";

	internal const string UrlPath = "ProjectServer/ProjectWorkflowInstances";

	internal const string SampleUrl = "{apiroot}/ProjectServer/ProjectWorkflowInstances";

	private Lazy<WorkflowDataSet> _workflowData;

	private Lazy<IDictionary<Guid, ProjectWorkflowInstance>> _workflowInstanceByInstanceId;

	private Lazy<IDictionary<Guid, ProjectWorkflowInstance>> _workflowInstanceByProjectId;

	private Lazy<WorkflowInstanceProvider> _instanceProvider;

	private WorkflowInstanceQueryProvider _provider;

	private Query<ProjectWorkflowInstance> _query;

	internal static ProjectWorkflowInstanceCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new ProjectWorkflowInstanceCollection()).Value;

	internal WorkflowInstanceProvider WorkflowInstanceProvider => _instanceProvider.Value;

	public Expression Expression
	{
		get
		{
			return _query.Expression;
		}
		internal set
		{
			_query = new Query<ProjectWorkflowInstance>(_provider, value);
			InitializeDataSource();
		}
	}

	public Type ElementType => typeof(ProjectWorkflowInstance);

	public IQueryProvider Provider => _provider;

	internal static void EnsureInstanceContainingProjects(Func<IEnumerable<Guid>> retrieveProjectUids)
	{
		PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new ProjectWorkflowInstanceCollection(retrieveProjectUids()));
	}

	private void InitializeDataSource()
	{
		if (_workflowData != null && _workflowData.IsValueCreated)
		{
			throw new InvalidOperationException("Cannot initialize ProjectWorkflowInstanceCollection once it has been enumerated.");
		}
		_workflowData = new Lazy<WorkflowDataSet>(() => _provider.GetDataSetForExpression(_query.Expression));
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public ProjectWorkflowInstance GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			Expression = _query.MakeWhereIdEquals(result);
			if (_workflowInstanceByInstanceId.Value.TryGetValue(result, out var value))
			{
				return value;
			}
		}
		return null;
	}

	internal ProjectWorkflowInstance GetByProject(Project project)
	{
		if (project != null && _workflowInstanceByProjectId.Value.TryGetValue(project.Id, out var value))
		{
			return value;
		}
		return null;
	}

	private ProjectWorkflowInstanceCollection()
	{
		_provider = new WorkflowInstanceQueryProvider(this);
		_query = new Query<ProjectWorkflowInstance>(_provider);
		InitializeDataSource();
		Func<IDictionary<Guid, ProjectWorkflowInstance>> valueFactory = () => (from row in _workflowData.Value.WorkflowInstance.OfType<WorkflowDataSet.WorkflowInstanceRow>()
			select CreateProjectWorkflowInstance(row)).ToDictionary((ProjectWorkflowInstance instance) => instance.ClientId);
		_workflowInstanceByInstanceId = new Lazy<IDictionary<Guid, ProjectWorkflowInstance>>(valueFactory);
		_workflowInstanceByProjectId = new Lazy<IDictionary<Guid, ProjectWorkflowInstance>>(() => _workflowData.Value.WorkflowInstance.OfType<WorkflowDataSet.WorkflowInstanceRow>().ToDictionary((WorkflowDataSet.WorkflowInstanceRow row) => row.PROJ_UID, (WorkflowDataSet.WorkflowInstanceRow row) => _workflowInstanceByInstanceId.Value[row.WORKFLOW_INSTANCE_UID]));
		_instanceProvider = new Lazy<WorkflowInstanceProvider>(() => new WorkflowInstanceProvider(_workflowInstanceByInstanceId.Value.Keys));
		ProjectCollection.EnsureInstanceContainsProjects(() => _workflowInstanceByProjectId.Value.Keys);
	}

	private ProjectWorkflowInstanceCollection(IEnumerable<Guid> projectIds)
		: this()
	{
		ProjectWorkflowInstanceCollection projectWorkflowInstanceCollection = this;
		Func<WorkflowDataSet> valueFactory = () => DataSetProvider.ReadWorkflowInstancesForProjects(projectWorkflowInstanceCollection.Context.PSI, projectIds.ToArray());
		_workflowData = new Lazy<WorkflowDataSet>(valueFactory);
	}

	private ProjectWorkflowInstance CreateProjectWorkflowInstance(WorkflowDataSet.WorkflowInstanceRow instanceRow)
	{
		return new ProjectWorkflowInstance(instanceRow, this);
	}

	public IEnumerator<ProjectWorkflowInstance> GetEnumerator()
	{
		return _workflowInstanceByInstanceId.Value.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
