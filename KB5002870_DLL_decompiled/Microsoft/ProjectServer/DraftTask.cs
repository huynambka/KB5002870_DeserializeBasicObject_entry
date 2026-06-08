using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "E2ABE8FC-B8D6-4149-85A8-ACB96EF6174B", ObjectIdentityPropertyName = "ObjectId", ObjectVersionPropertyName = "ObjectVersion", FactoryType = typeof(DraftTaskObjectFactory), ObjectUrlPathPropertyName = "UrlPath", ExpandoFieldsPropertyName = "CustomFieldNames", GetExpandoFieldValueMethodName = "GetCustomFieldValue", PutUpdateMethodClientName = "RESTfulUpdate", PatchUpdateMethodClientName = "RESTfulUpdate", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/Tasks('{taskid}')")]
public class DraftTask : Task
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft/Tasks('{taskid}')";

	private Lazy<DraftAssignmentCollection> _assignments;

	private Lazy<DraftTaskLinkCollection> _predecessors;

	private Lazy<DraftTaskLinkCollection> _successors;

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	internal Guid AddAfterId => default(Guid);

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	internal Guid ParentId => default(Guid);

	[ClientCallableProperty]
	public DraftTask Parent
	{
		get
		{
			if (!base.TaskRow.IsTASK_PARENT_UIDNull())
			{
				return ((DraftTaskCollection)base.Collection).GetByGuid(base.TaskRow.TASK_PARENT_UID);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public DraftAssignmentCollection Assignments => _assignments.Value;

	[ClientCallableProperty]
	public DraftTaskLinkCollection Predecessors => _predecessors.Value;

	[ClientCallableProperty]
	public DraftTaskLinkCollection Successors => _successors.Value;

	[ClientCallableProperty]
	public DateTime Start
	{
		get
		{
			return base.StartImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.StartImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DateTime Finish
	{
		get
		{
			return base.FinishImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.FinishImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string StartText
	{
		get
		{
			return base.StartDateFreeForm;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.StartDateFreeForm = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string FinishText
	{
		get
		{
			return base.FinishDateFreeForm;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.FinishDateFreeForm = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string Duration
	{
		get
		{
			return base.DurationImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DurationImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan DurationTimeSpan
	{
		get
		{
			return base.DurationTimeSpanImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DurationTimeSpanImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int DurationMilliseconds
	{
		get
		{
			return base.DurationMillisecondsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DurationMillisecondsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public ConstraintType ConstraintType
	{
		get
		{
			return base.ConstraintTypeImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ConstraintTypeImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public SPUser StatusManager
	{
		get
		{
			return base.StatusManagerImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.StatusManagerImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public Calendar Calendar
	{
		get
		{
			return base.CalendarImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CalendarImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool UsePercentPhysicalWorkComplete
	{
		get
		{
			return base.UsePercentPhysicalWorkCompleteImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.UsePercentPhysicalWorkCompleteImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = 1000)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
	[ClientCallableProperty]
	public int Priority
	{
		get
		{
			return base.PriorityImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.PriorityImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			return base.NameImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.NameImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public int OutlineLevel
	{
		get
		{
			return base.OutlineLevelImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.OutlineLevelImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool IsManual
	{
		get
		{
			return base.IsManualImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.IsManualImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public double ActualCost
	{
		get
		{
			return base.ActualCostImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualCostImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DateTime ActualFinish
	{
		get
		{
			return base.ActualFinishImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualFinishImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DateTime ActualStart
	{
		get
		{
			return base.ActualStartImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualStartImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ActualWorkTimeSpan
	{
		get
		{
			return base.ActualWorkTimeSpanImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualWorkTimeSpanImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ActualWorkMilliseconds
	{
		get
		{
			return base.ActualWorkMillisecondsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualWorkMillisecondsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string ActualWork
	{
		get
		{
			return base.ActualWorkImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ActualWorkImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan BudgetWorkTimeSpan
	{
		get
		{
			return base.BudgetWorkTimeSpanImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.BudgetWorkTimeSpanImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int BudgetWorkMilliseconds
	{
		get
		{
			return base.BudgetWorkMillisecondsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.BudgetWorkMillisecondsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string BudgetWork
	{
		get
		{
			return base.BudgetWorkImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.BudgetWorkImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DateTime Completion
	{
		get
		{
			return base.CompletionImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CompletionImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DateTime ConstraintStartEnd
	{
		get
		{
			return base.ConstraintStartEndImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ConstraintStartEndImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public double Cost
	{
		get
		{
			return base.CostImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CostImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DateTime Deadline
	{
		get
		{
			return base.DeadlineImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DeadlineImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public double FixedCost
	{
		get
		{
			return base.FixedCostImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.FixedCostImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool IsActive
	{
		get
		{
			return base.IsActiveImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.IsActiveImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool IsEffortDriven
	{
		get
		{
			return base.IsEffortDrivenImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.IsEffortDrivenImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool IsMarked
	{
		get
		{
			return base.IsMarkedImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.IsMarkedImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool IsMilestone
	{
		get
		{
			return base.IsMilestoneImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.IsMilestoneImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool LevelingAdjustsAssignments
	{
		get
		{
			return base.LevelingAdjustsAssignmentsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.LevelingAdjustsAssignmentsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool LevelingCanSplit
	{
		get
		{
			return base.LevelingCanSplitImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.LevelingCanSplitImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool IsLockedByManager
	{
		get
		{
			return base.IsLockedByManagerImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.IsLockedByManagerImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public int PercentComplete
	{
		get
		{
			return base.PercentCompleteImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.PercentCompleteImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public int PercentPhysicalWorkComplete
	{
		get
		{
			return base.PercentPhysicalWorkCompleteImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.PercentPhysicalWorkCompleteImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RemainingDurationTimeSpan
	{
		get
		{
			return base.RemainingDurationTimeSpanImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.RemainingDurationTimeSpanImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RemainingDurationMilliseconds
	{
		get
		{
			return base.RemainingDurationMillisecondsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.RemainingDurationMillisecondsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string RemainingDuration
	{
		get
		{
			return base.RemainingDurationImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.RemainingDurationImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public TaskType TaskType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return base.TaskTypeImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			base.TaskTypeImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan WorkTimeSpan
	{
		get
		{
			return base.WorkTimeSpanImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.WorkTimeSpanImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int WorkMilliseconds
	{
		get
		{
			return base.WorkMillisecondsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.WorkMillisecondsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string Work
	{
		get
		{
			return base.WorkImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.WorkImpl = value;
			SnapshotUpdate();
		}
	}

	internal DraftTask()
		: this(null, null)
	{
	}

	internal DraftTask(IDraftProject testHookDraftProject, TextConverter overrideConverter)
		: base(testHookDraftProject, overrideConverter)
	{
		Func<DraftAssignmentCollection> valueFactory = () => GetDraftProject().Assignments.CreateFilteredCollection(null, base.ClientId);
		_assignments = new Lazy<DraftAssignmentCollection>(valueFactory);
		_predecessors = new Lazy<DraftTaskLinkCollection>(() => GetDraftProject().TaskLinks.CreateFilteredCollection(null, base.ClientId));
		_successors = new Lazy<DraftTaskLinkCollection>(() => GetDraftProject().TaskLinks.CreateFilteredCollection(base.ClientId, null));
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableMethod(SetExpandoFieldValueIndexer = true)]
	public void SetCustomFieldValue(string fieldName, object value)
	{
		if (CustomField.TryParseName(fieldName, out var id) || LocalCustomField.TryParseName(fieldName, out id))
		{
			SetCustomFieldById(id, value);
		}
	}

	public void SetCustomFieldById(Guid fieldId, object value)
	{
		_customFieldsProvider.Value[fieldId].Value = value;
		GetDraftProject().Snapshot(DraftProject.SnapshotType.Update);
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

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The draft project should be brand new or still checked out when Update is called.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "One or more of the types provided in the dictionary is not a valid project custom field type.", ErrorType = typeof(PJClientCallableException), ErrorCode = 11500)]
	[ClientCallableMethod(CheckObjectVersion = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public QueueJob UpdateCustomFields(Dictionary<string, object> customFieldDictionary)
	{
		if (customFieldDictionary != null)
		{
			foreach (KeyValuePair<string, object> item in customFieldDictionary)
			{
				string text = ((item.Value != null && item.Value.GetType() != null && item.Value.GetType().FullName != null) ? item.Value.GetType().FullName : "");
				switch (text)
				{
				case "System.Boolean":
				case "System.DateTime":
				case "System.Decimal":
				case "System.Double":
				case "System.Int16":
				case "System.Int32":
				case "System.Int64":
				case "System.String":
					break;
				default:
					ULS.SendTraceTag(0u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "UpdateCustomFields: Incorrect data type passed: {0}", text);
					throw new PJClientCallableException(PSErrorID.CustomFieldInvalidPropertyType);
				}
				ULS.SendTraceTag(0u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Attempting to update task's custom field {0} with type {1}", item.Key, text);
				SetCustomFieldValue(item.Key, item.Value);
			}
			return GetDraftProject().Update();
		}
		ULS.SendTraceTag(0u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "UpdateCustomFields: customFieldDictionary is null");
		throw new PJClientCallableException(PSErrorID.CustomFieldInvalidPropertyType);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (((DraftTaskCollection)base.Collection).Remove(this) && RESTfulOperationContext.Current != null)
		{
			RESTfulUpdate();
		}
	}
}
