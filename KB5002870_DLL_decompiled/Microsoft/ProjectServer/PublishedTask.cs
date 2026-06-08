using System;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "9B8DC641-8EB1-4B21-9D3D-B9B1413C6BC8", ObjectIdentityPropertyName = "ObjectId", ObjectVersionPropertyName = "ObjectVersion", FactoryType = typeof(PublishedTaskObjectFactory), ObjectUrlPathPropertyName = "UrlPath", ExpandoFieldsPropertyName = "CustomFieldNames", GetExpandoFieldValueMethodName = "GetCustomFieldValue", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Tasks('{taskid}')")]
public class PublishedTask : Task, IEntityLinkable, IClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Tasks('{taskid}')";

	private Lazy<PublishedAssignmentCollection> _assignments;

	private Lazy<PublishedTaskLinkCollection> _predecessors;

	private Lazy<PublishedTaskLinkCollection> _successors;

	private Lazy<EntityLinksCollection> _entityLinks;

	private Lazy<TaskPlanLinksDataSet> _taskPlanLinkDataSet;

	[ClientCallableProperty]
	public PublishedTask Parent
	{
		get
		{
			if (!base.TaskRow.IsTASK_PARENT_UIDNull())
			{
				return ((PublishedTaskCollection)base.Collection).GetByGuid(base.TaskRow.TASK_PARENT_UID);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public PublishedAssignmentCollection Assignments => _assignments.Value;

	[ClientCallableProperty(Name = "EntityLinks", ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public EntityLinksCollection EntityLinks => _entityLinks.Value;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public TaskPlanLink TaskPlanLink => (from row in _taskPlanLinkDataSet.Value.TaskPlanLinks.OfType<TaskPlanLinksDataSet.TaskPlanLinksRow>()
		select MakeTaskPlanLinkObject(row)).FirstOrDefault();

	[ClientCallableProperty]
	public PublishedTaskLinkCollection Predecessors => _predecessors.Value;

	[ClientCallableProperty]
	public PublishedTaskLinkCollection Successors => _successors.Value;

	[ClientCallableProperty]
	public DateTime Start => base.StartImpl;

	[ClientCallableProperty]
	public string StartText => base.StartDateFreeForm;

	[ClientCallableProperty]
	public string FinishText => base.FinishDateFreeForm;

	[ClientCallableProperty]
	public DateTime Finish => base.FinishImpl;

	[ClientCallableProperty]
	public string Duration => base.DurationImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan DurationTimeSpan => base.DurationTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int DurationMilliseconds => base.DurationMillisecondsImpl;

	[ClientCallableProperty]
	public ConstraintType ConstraintType => base.ConstraintTypeImpl;

	[ClientCallableProperty]
	public SPUser StatusManager => base.StatusManagerImpl;

	[ClientCallableProperty]
	public Calendar Calendar => base.CalendarImpl;

	[ClientCallableProperty]
	public bool UsePercentPhysicalWorkComplete => base.UsePercentPhysicalWorkCompleteImpl;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = 1000)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
	[ClientCallableProperty]
	public int Priority => base.PriorityImpl;

	[ClientCallableProperty]
	public string Name => base.NameImpl;

	[ClientCallableProperty]
	public int OutlineLevel => base.OutlineLevelImpl;

	[ClientCallableProperty]
	public bool IsManual => base.IsManualImpl;

	[ClientCallableProperty]
	public double ActualCost => base.ActualCostImpl;

	[ClientCallableProperty]
	public DateTime ActualFinish => base.ActualFinishImpl;

	[ClientCallableProperty]
	public DateTime ActualStart => base.ActualStartImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ActualWorkTimeSpan => base.ActualWorkTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ActualWorkMilliseconds => base.ActualWorkMillisecondsImpl;

	[ClientCallableProperty]
	public string ActualWork => base.ActualWorkImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan BudgetWorkTimeSpan => base.BudgetWorkTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int BudgetWorkMilliseconds => base.BudgetWorkMillisecondsImpl;

	[ClientCallableProperty]
	public string BudgetWork => base.BudgetWorkImpl;

	[ClientCallableProperty]
	public DateTime Completion => base.CompletionImpl;

	[ClientCallableProperty]
	public DateTime ConstraintStartEnd => base.ConstraintStartEndImpl;

	[ClientCallableProperty]
	public double Cost => base.CostImpl;

	[ClientCallableProperty]
	public DateTime Deadline => base.DeadlineImpl;

	[ClientCallableProperty]
	public double FixedCost => base.FixedCostImpl;

	[ClientCallableProperty]
	public bool IsActive => base.IsActiveImpl;

	[ClientCallableProperty]
	public bool IsEffortDriven => base.IsEffortDrivenImpl;

	[ClientCallableProperty]
	public bool IsMarked => base.IsMarkedImpl;

	[ClientCallableProperty]
	public bool IsMilestone => base.IsMilestoneImpl;

	[ClientCallableProperty]
	public bool LevelingAdjustsAssignments => base.LevelingAdjustsAssignmentsImpl;

	[ClientCallableProperty]
	public bool LevelingCanSplit => base.LevelingCanSplitImpl;

	[ClientCallableProperty]
	public bool IsLockedByManager => base.IsLockedByManagerImpl;

	[ClientCallableProperty]
	public int PercentComplete => base.PercentCompleteImpl;

	[ClientCallableProperty]
	public int PercentPhysicalWorkComplete => base.PercentPhysicalWorkCompleteImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RemainingDurationTimeSpan => base.RemainingDurationTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RemainingDurationMilliseconds => base.RemainingDurationMillisecondsImpl;

	[ClientCallableProperty]
	public string RemainingDuration => base.RemainingDurationImpl;

	[ClientCallableProperty]
	public TaskType TaskType => base.TaskTypeImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan WorkTimeSpan => base.WorkTimeSpanImpl;

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int WorkMilliseconds => base.WorkMillisecondsImpl;

	[ClientCallableProperty]
	public string Work => base.WorkImpl;

	internal PublishedTask()
	{
		Func<PublishedAssignmentCollection> valueFactory = () => ((PublishedProject)base.Collection.ProjectEntity).Assignments.CreateFilteredCollection(null, base.ClientId);
		_assignments = new Lazy<PublishedAssignmentCollection>(valueFactory);
		_predecessors = new Lazy<PublishedTaskLinkCollection>(() => ((PublishedProject)base.Collection.ProjectEntity).TaskLinks.CreateFilteredCollection(null, base.ClientId));
		_successors = new Lazy<PublishedTaskLinkCollection>(() => ((PublishedProject)base.Collection.ProjectEntity).TaskLinks.CreateFilteredCollection(base.ClientId, null));
		_entityLinks = new Lazy<EntityLinksCollection>(() => new TaskEntityLinksCollection(this));
		_taskPlanLinkDataSet = new Lazy<TaskPlanLinksDataSet>(() => RetrieveTaskPlanLinkData());
	}

	[ClientCallableMethod(ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public TaskPlanLink AddTaskPlanLink(TaskPlanLinksCreationInformation parameters)
	{
		if (string.IsNullOrEmpty(parameters.PlanId) || parameters.GroupId == default(Guid))
		{
			throw new PJClientCallableException(PSErrorID.GeneralParameterCannotBeNull, "Must specify both PlanId and GroupId when creating a TaskPlan Link");
		}
		TaskPlanLinksDataSet taskPlanLinkDS = new TaskPlanLinksDataSet();
		TaskPlanLinksDataSet.TaskPlanLinksRow taskPlanLinksRow = taskPlanLinkDS.TaskPlanLinks.NewTaskPlanLinksRow();
		taskPlanLinksRow.PROJ_UID = base.Collection.ProjectEntity.Id;
		taskPlanLinksRow.TASK_UID = base.ClientId;
		taskPlanLinksRow.PLAN_UID = parameters.PlanId;
		taskPlanLinksRow.GROUP_UID = parameters.GroupId;
		taskPlanLinkDS.TaskPlanLinks.AddTaskPlanLinksRow(taskPlanLinksRow);
		TaskPlanLink result = MakeTaskPlanLinkObject(taskPlanLinksRow);
		if (RESTfulOperationContext.Current != null)
		{
			CallPSITag(23597895u, delegate(PSI psi)
			{
				psi.CSOMWebService.AddTaskPlanLink(taskPlanLinkDS);
			});
		}
		return result;
	}

	[ClientCallableMethod(ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public void DeleteTaskPlanLink()
	{
		CallPSITag(23597896u, delegate(PSI psi)
		{
			psi.CSOMWebService.DeleteTaskPlanLink(base.Collection.ProjectEntity.Id, base.ClientId);
		});
	}

	private TaskPlanLink MakeTaskPlanLinkObject(TaskPlanLinksDataSet.TaskPlanLinksRow row)
	{
		TaskPlanLink taskPlanLink = new TaskPlanLink();
		taskPlanLink.ParentTask = this;
		taskPlanLink.TaskPlanLinkRow = row;
		return taskPlanLink;
	}

	private TaskPlanLinksDataSet RetrieveTaskPlanLinkData()
	{
		return CallPSITag(23597897u, (PSI psi) => DataSetProvider.ReadTaskPlanLinksByTaskUid(base.ClientId, psi));
	}
}
