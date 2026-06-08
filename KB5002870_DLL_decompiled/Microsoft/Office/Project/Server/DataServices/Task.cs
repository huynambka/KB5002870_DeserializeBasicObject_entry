using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.Services.Common;

namespace Microsoft.Office.Project.Server.DataServices;

[CLSCompliant(false)]
[DataServiceKey(new string[] { "ProjectId", "TaskId" })]
[EntitySet("Tasks")]
public class Task : ProjectServerClientEntityBase, INotifyPropertyChanged
{
	private Guid? _ParentTaskId;

	private string _ParentTaskName;

	private Guid _ProjectId;

	private string _ProjectName;

	private decimal? _TaskActualCost;

	private decimal? _TaskActualDuration;

	private DateTime? _TaskActualFinishDate;

	private decimal? _TaskActualFixedCost;

	private decimal? _TaskActualOvertimeCost;

	private decimal? _TaskActualOvertimeWork;

	private decimal? _TaskActualRegularCost;

	private decimal? _TaskActualRegularWork;

	private DateTime? _TaskActualStartDate;

	private decimal? _TaskActualWork;

	private decimal? _TaskACWP;

	private decimal? _TaskBCWP;

	private decimal? _TaskBCWS;

	private decimal _TaskBudgetCost;

	private decimal _TaskBudgetWork;

	private int _TaskClientUniqueId;

	private decimal? _TaskCost;

	private decimal? _TaskCostVariance;

	private decimal? _TaskCPI;

	private DateTime _TaskCreatedDate;

	private int _TaskCreatedRevisionCounter;

	private decimal? _TaskCV;

	private decimal? _TaskCVP;

	private DateTime? _TaskDeadline;

	private DateTime? _TaskDeliverableFinishDate;

	private DateTime? _TaskDeliverableStartDate;

	private decimal? _TaskDuration;

	private bool _TaskDurationIsEstimated;

	private string _TaskDurationString;

	private decimal? _TaskDurationVariance;

	private decimal? _TaskEAC;

	private DateTime? _TaskEarlyFinish;

	private DateTime? _TaskEarlyStart;

	private DateTime? _TaskFinishDate;

	private string _TaskFinishDateString;

	private decimal? _TaskFinishVariance;

	private decimal? _TaskFixedCost;

	private Guid _TaskFixedCostAssignmentId;

	private decimal? _TaskFreeSlack;

	private string _TaskHyperLinkAddress;

	private string _TaskHyperLinkFriendlyName;

	private string _TaskHyperLinkSubAddress;

	private Guid _TaskId;

	private bool _TaskIgnoresResourceCalendar;

	private int? _TaskIndex;

	private bool _TaskIsActive;

	private bool? _TaskIsCritical;

	private bool _TaskIsEffortDriven;

	private bool _TaskIsExternal;

	private bool _TaskIsManuallyScheduled;

	private bool _TaskIsMarked;

	private bool? _TaskIsMilestone;

	private bool? _TaskIsOverallocated;

	private bool? _TaskIsProjectSummary;

	private bool _TaskIsRecurring;

	private bool? _TaskIsSummary;

	private DateTime? _TaskLateFinish;

	private DateTime? _TaskLateStart;

	private decimal? _TaskLevelingDelay;

	private DateTime _TaskModifiedDate;

	private int _TaskModifiedRevisionCounter;

	private string _TaskName;

	private short? _TaskOutlineLevel;

	private string _TaskOutlineNumber;

	private decimal? _TaskOvertimeCost;

	private decimal? _TaskOvertimeWork;

	private short? _TaskPercentCompleted;

	private short? _TaskPercentWorkCompleted;

	private short? _TaskPhysicalPercentCompleted;

	private short? _TaskPriority;

	private decimal? _TaskRegularCost;

	private decimal? _TaskRegularWork;

	private decimal? _TaskRemainingCost;

	private decimal? _TaskRemainingDuration;

	private decimal? _TaskRemainingOvertimeCost;

	private decimal? _TaskRemainingOvertimeWork;

	private decimal? _TaskRemainingRegularCost;

	private decimal? _TaskRemainingRegularWork;

	private decimal? _TaskRemainingWork;

	private decimal _TaskResourcePlanWork;

	private decimal? _TaskSPI;

	private DateTime? _TaskStartDate;

	private string _TaskStartDateString;

	private decimal? _TaskStartVariance;

	private Guid _TaskStatusManagerUID;

	private decimal? _TaskSV;

	private decimal? _TaskSVP;

	private decimal? _TaskTCPI;

	private decimal? _TaskTotalSlack;

	private decimal? _TaskVAC;

	private string _TaskWBS;

	private decimal? _TaskWork;

	private decimal? _TaskWorkVariance;

	private DataServiceCollection<Assignment> _Assignments = new DataServiceCollection<Assignment>((IEnumerable<Assignment>)null, (TrackingMode)0);

	private DataServiceCollection<AssignmentBaseline> _AssignmentsBaselines = new DataServiceCollection<AssignmentBaseline>((IEnumerable<AssignmentBaseline>)null, (TrackingMode)0);

	private DataServiceCollection<AssignmentBaselineTimephasedData> _AssignmentsBaselineTimephasedData = new DataServiceCollection<AssignmentBaselineTimephasedData>((IEnumerable<AssignmentBaselineTimephasedData>)null, (TrackingMode)0);

	private DataServiceCollection<TaskBaseline> _Baselines = new DataServiceCollection<TaskBaseline>((IEnumerable<TaskBaseline>)null, (TrackingMode)0);

	private DataServiceCollection<TaskBaselineTimephasedData> _BaselinesTimephasedDataSet = new DataServiceCollection<TaskBaselineTimephasedData>((IEnumerable<TaskBaselineTimephasedData>)null, (TrackingMode)0);

	private DataServiceCollection<Issue> _Issues = new DataServiceCollection<Issue>((IEnumerable<Issue>)null, (TrackingMode)0);

	private Project _Project;

	private DataServiceCollection<Risk> _Risks = new DataServiceCollection<Risk>((IEnumerable<Risk>)null, (TrackingMode)0);

	private DataServiceCollection<TaskTimephasedData> _TimephasedInfo = new DataServiceCollection<TaskTimephasedData>((IEnumerable<TaskTimephasedData>)null, (TrackingMode)0);

	public Guid? ParentTaskId
	{
		get
		{
			return _ParentTaskId;
		}
		set
		{
			_ParentTaskId = value;
			OnPropertyChanged("ParentTaskId");
		}
	}

	public string ParentTaskName
	{
		get
		{
			return _ParentTaskName;
		}
		set
		{
			_ParentTaskName = value;
			OnPropertyChanged("ParentTaskName");
		}
	}

	public Guid ProjectId
	{
		get
		{
			return _ProjectId;
		}
		set
		{
			_ProjectId = value;
			OnPropertyChanged("ProjectId");
		}
	}

	public string ProjectName
	{
		get
		{
			return _ProjectName;
		}
		set
		{
			_ProjectName = value;
			OnPropertyChanged("ProjectName");
		}
	}

	public decimal? TaskActualCost
	{
		get
		{
			return _TaskActualCost;
		}
		set
		{
			_TaskActualCost = value;
			OnPropertyChanged("TaskActualCost");
		}
	}

	public decimal? TaskActualDuration
	{
		get
		{
			return _TaskActualDuration;
		}
		set
		{
			_TaskActualDuration = value;
			OnPropertyChanged("TaskActualDuration");
		}
	}

	public DateTime? TaskActualFinishDate
	{
		get
		{
			return _TaskActualFinishDate;
		}
		set
		{
			_TaskActualFinishDate = value;
			OnPropertyChanged("TaskActualFinishDate");
		}
	}

	public decimal? TaskActualFixedCost
	{
		get
		{
			return _TaskActualFixedCost;
		}
		set
		{
			_TaskActualFixedCost = value;
			OnPropertyChanged("TaskActualFixedCost");
		}
	}

	public decimal? TaskActualOvertimeCost
	{
		get
		{
			return _TaskActualOvertimeCost;
		}
		set
		{
			_TaskActualOvertimeCost = value;
			OnPropertyChanged("TaskActualOvertimeCost");
		}
	}

	public decimal? TaskActualOvertimeWork
	{
		get
		{
			return _TaskActualOvertimeWork;
		}
		set
		{
			_TaskActualOvertimeWork = value;
			OnPropertyChanged("TaskActualOvertimeWork");
		}
	}

	public decimal? TaskActualRegularCost
	{
		get
		{
			return _TaskActualRegularCost;
		}
		set
		{
			_TaskActualRegularCost = value;
			OnPropertyChanged("TaskActualRegularCost");
		}
	}

	public decimal? TaskActualRegularWork
	{
		get
		{
			return _TaskActualRegularWork;
		}
		set
		{
			_TaskActualRegularWork = value;
			OnPropertyChanged("TaskActualRegularWork");
		}
	}

	public DateTime? TaskActualStartDate
	{
		get
		{
			return _TaskActualStartDate;
		}
		set
		{
			_TaskActualStartDate = value;
			OnPropertyChanged("TaskActualStartDate");
		}
	}

	public decimal? TaskActualWork
	{
		get
		{
			return _TaskActualWork;
		}
		set
		{
			_TaskActualWork = value;
			OnPropertyChanged("TaskActualWork");
		}
	}

	public decimal? TaskACWP
	{
		get
		{
			return _TaskACWP;
		}
		set
		{
			_TaskACWP = value;
			OnPropertyChanged("TaskACWP");
		}
	}

	public decimal? TaskBCWP
	{
		get
		{
			return _TaskBCWP;
		}
		set
		{
			_TaskBCWP = value;
			OnPropertyChanged("TaskBCWP");
		}
	}

	public decimal? TaskBCWS
	{
		get
		{
			return _TaskBCWS;
		}
		set
		{
			_TaskBCWS = value;
			OnPropertyChanged("TaskBCWS");
		}
	}

	public decimal TaskBudgetCost
	{
		get
		{
			return _TaskBudgetCost;
		}
		set
		{
			_TaskBudgetCost = value;
			OnPropertyChanged("TaskBudgetCost");
		}
	}

	public decimal TaskBudgetWork
	{
		get
		{
			return _TaskBudgetWork;
		}
		set
		{
			_TaskBudgetWork = value;
			OnPropertyChanged("TaskBudgetWork");
		}
	}

	public int TaskClientUniqueId
	{
		get
		{
			return _TaskClientUniqueId;
		}
		set
		{
			_TaskClientUniqueId = value;
			OnPropertyChanged("TaskClientUniqueId");
		}
	}

	public decimal? TaskCost
	{
		get
		{
			return _TaskCost;
		}
		set
		{
			_TaskCost = value;
			OnPropertyChanged("TaskCost");
		}
	}

	public decimal? TaskCostVariance
	{
		get
		{
			return _TaskCostVariance;
		}
		set
		{
			_TaskCostVariance = value;
			OnPropertyChanged("TaskCostVariance");
		}
	}

	public decimal? TaskCPI
	{
		get
		{
			return _TaskCPI;
		}
		set
		{
			_TaskCPI = value;
			OnPropertyChanged("TaskCPI");
		}
	}

	public DateTime TaskCreatedDate
	{
		get
		{
			return _TaskCreatedDate;
		}
		set
		{
			_TaskCreatedDate = value;
			OnPropertyChanged("TaskCreatedDate");
		}
	}

	public int TaskCreatedRevisionCounter
	{
		get
		{
			return _TaskCreatedRevisionCounter;
		}
		set
		{
			_TaskCreatedRevisionCounter = value;
			OnPropertyChanged("TaskCreatedRevisionCounter");
		}
	}

	public decimal? TaskCV
	{
		get
		{
			return _TaskCV;
		}
		set
		{
			_TaskCV = value;
			OnPropertyChanged("TaskCV");
		}
	}

	public decimal? TaskCVP
	{
		get
		{
			return _TaskCVP;
		}
		set
		{
			_TaskCVP = value;
			OnPropertyChanged("TaskCVP");
		}
	}

	public DateTime? TaskDeadline
	{
		get
		{
			return _TaskDeadline;
		}
		set
		{
			_TaskDeadline = value;
			OnPropertyChanged("TaskDeadline");
		}
	}

	public DateTime? TaskDeliverableFinishDate
	{
		get
		{
			return _TaskDeliverableFinishDate;
		}
		set
		{
			_TaskDeliverableFinishDate = value;
			OnPropertyChanged("TaskDeliverableFinishDate");
		}
	}

	public DateTime? TaskDeliverableStartDate
	{
		get
		{
			return _TaskDeliverableStartDate;
		}
		set
		{
			_TaskDeliverableStartDate = value;
			OnPropertyChanged("TaskDeliverableStartDate");
		}
	}

	public decimal? TaskDuration
	{
		get
		{
			return _TaskDuration;
		}
		set
		{
			_TaskDuration = value;
			OnPropertyChanged("TaskDuration");
		}
	}

	public bool TaskDurationIsEstimated
	{
		get
		{
			return _TaskDurationIsEstimated;
		}
		set
		{
			_TaskDurationIsEstimated = value;
			OnPropertyChanged("TaskDurationIsEstimated");
		}
	}

	public string TaskDurationString
	{
		get
		{
			return _TaskDurationString;
		}
		set
		{
			_TaskDurationString = value;
			OnPropertyChanged("TaskDurationString");
		}
	}

	public decimal? TaskDurationVariance
	{
		get
		{
			return _TaskDurationVariance;
		}
		set
		{
			_TaskDurationVariance = value;
			OnPropertyChanged("TaskDurationVariance");
		}
	}

	public decimal? TaskEAC
	{
		get
		{
			return _TaskEAC;
		}
		set
		{
			_TaskEAC = value;
			OnPropertyChanged("TaskEAC");
		}
	}

	public DateTime? TaskEarlyFinish
	{
		get
		{
			return _TaskEarlyFinish;
		}
		set
		{
			_TaskEarlyFinish = value;
			OnPropertyChanged("TaskEarlyFinish");
		}
	}

	public DateTime? TaskEarlyStart
	{
		get
		{
			return _TaskEarlyStart;
		}
		set
		{
			_TaskEarlyStart = value;
			OnPropertyChanged("TaskEarlyStart");
		}
	}

	public DateTime? TaskFinishDate
	{
		get
		{
			return _TaskFinishDate;
		}
		set
		{
			_TaskFinishDate = value;
			OnPropertyChanged("TaskFinishDate");
		}
	}

	public string TaskFinishDateString
	{
		get
		{
			return _TaskFinishDateString;
		}
		set
		{
			_TaskFinishDateString = value;
			OnPropertyChanged("TaskFinishDateString");
		}
	}

	public decimal? TaskFinishVariance
	{
		get
		{
			return _TaskFinishVariance;
		}
		set
		{
			_TaskFinishVariance = value;
			OnPropertyChanged("TaskFinishVariance");
		}
	}

	public decimal? TaskFixedCost
	{
		get
		{
			return _TaskFixedCost;
		}
		set
		{
			_TaskFixedCost = value;
			OnPropertyChanged("TaskFixedCost");
		}
	}

	public Guid TaskFixedCostAssignmentId
	{
		get
		{
			return _TaskFixedCostAssignmentId;
		}
		set
		{
			_TaskFixedCostAssignmentId = value;
			OnPropertyChanged("TaskFixedCostAssignmentId");
		}
	}

	public decimal? TaskFreeSlack
	{
		get
		{
			return _TaskFreeSlack;
		}
		set
		{
			_TaskFreeSlack = value;
			OnPropertyChanged("TaskFreeSlack");
		}
	}

	public string TaskHyperLinkAddress
	{
		get
		{
			return _TaskHyperLinkAddress;
		}
		set
		{
			_TaskHyperLinkAddress = value;
			OnPropertyChanged("TaskHyperLinkAddress");
		}
	}

	public string TaskHyperLinkFriendlyName
	{
		get
		{
			return _TaskHyperLinkFriendlyName;
		}
		set
		{
			_TaskHyperLinkFriendlyName = value;
			OnPropertyChanged("TaskHyperLinkFriendlyName");
		}
	}

	public string TaskHyperLinkSubAddress
	{
		get
		{
			return _TaskHyperLinkSubAddress;
		}
		set
		{
			_TaskHyperLinkSubAddress = value;
			OnPropertyChanged("TaskHyperLinkSubAddress");
		}
	}

	public Guid TaskId
	{
		get
		{
			return _TaskId;
		}
		set
		{
			_TaskId = value;
			OnPropertyChanged("TaskId");
		}
	}

	public bool TaskIgnoresResourceCalendar
	{
		get
		{
			return _TaskIgnoresResourceCalendar;
		}
		set
		{
			_TaskIgnoresResourceCalendar = value;
			OnPropertyChanged("TaskIgnoresResourceCalendar");
		}
	}

	public int? TaskIndex
	{
		get
		{
			return _TaskIndex;
		}
		set
		{
			_TaskIndex = value;
			OnPropertyChanged("TaskIndex");
		}
	}

	public bool TaskIsActive
	{
		get
		{
			return _TaskIsActive;
		}
		set
		{
			_TaskIsActive = value;
			OnPropertyChanged("TaskIsActive");
		}
	}

	public bool? TaskIsCritical
	{
		get
		{
			return _TaskIsCritical;
		}
		set
		{
			_TaskIsCritical = value;
			OnPropertyChanged("TaskIsCritical");
		}
	}

	public bool TaskIsEffortDriven
	{
		get
		{
			return _TaskIsEffortDriven;
		}
		set
		{
			_TaskIsEffortDriven = value;
			OnPropertyChanged("TaskIsEffortDriven");
		}
	}

	public bool TaskIsExternal
	{
		get
		{
			return _TaskIsExternal;
		}
		set
		{
			_TaskIsExternal = value;
			OnPropertyChanged("TaskIsExternal");
		}
	}

	public bool TaskIsManuallyScheduled
	{
		get
		{
			return _TaskIsManuallyScheduled;
		}
		set
		{
			_TaskIsManuallyScheduled = value;
			OnPropertyChanged("TaskIsManuallyScheduled");
		}
	}

	public bool TaskIsMarked
	{
		get
		{
			return _TaskIsMarked;
		}
		set
		{
			_TaskIsMarked = value;
			OnPropertyChanged("TaskIsMarked");
		}
	}

	public bool? TaskIsMilestone
	{
		get
		{
			return _TaskIsMilestone;
		}
		set
		{
			_TaskIsMilestone = value;
			OnPropertyChanged("TaskIsMilestone");
		}
	}

	public bool? TaskIsOverallocated
	{
		get
		{
			return _TaskIsOverallocated;
		}
		set
		{
			_TaskIsOverallocated = value;
			OnPropertyChanged("TaskIsOverallocated");
		}
	}

	public bool? TaskIsProjectSummary
	{
		get
		{
			return _TaskIsProjectSummary;
		}
		set
		{
			_TaskIsProjectSummary = value;
			OnPropertyChanged("TaskIsProjectSummary");
		}
	}

	public bool TaskIsRecurring
	{
		get
		{
			return _TaskIsRecurring;
		}
		set
		{
			_TaskIsRecurring = value;
			OnPropertyChanged("TaskIsRecurring");
		}
	}

	public bool? TaskIsSummary
	{
		get
		{
			return _TaskIsSummary;
		}
		set
		{
			_TaskIsSummary = value;
			OnPropertyChanged("TaskIsSummary");
		}
	}

	public DateTime? TaskLateFinish
	{
		get
		{
			return _TaskLateFinish;
		}
		set
		{
			_TaskLateFinish = value;
			OnPropertyChanged("TaskLateFinish");
		}
	}

	public DateTime? TaskLateStart
	{
		get
		{
			return _TaskLateStart;
		}
		set
		{
			_TaskLateStart = value;
			OnPropertyChanged("TaskLateStart");
		}
	}

	public decimal? TaskLevelingDelay
	{
		get
		{
			return _TaskLevelingDelay;
		}
		set
		{
			_TaskLevelingDelay = value;
			OnPropertyChanged("TaskLevelingDelay");
		}
	}

	public DateTime TaskModifiedDate
	{
		get
		{
			return _TaskModifiedDate;
		}
		set
		{
			_TaskModifiedDate = value;
			OnPropertyChanged("TaskModifiedDate");
		}
	}

	public int TaskModifiedRevisionCounter
	{
		get
		{
			return _TaskModifiedRevisionCounter;
		}
		set
		{
			_TaskModifiedRevisionCounter = value;
			OnPropertyChanged("TaskModifiedRevisionCounter");
		}
	}

	public string TaskName
	{
		get
		{
			return _TaskName;
		}
		set
		{
			_TaskName = value;
			OnPropertyChanged("TaskName");
		}
	}

	public short? TaskOutlineLevel
	{
		get
		{
			return _TaskOutlineLevel;
		}
		set
		{
			_TaskOutlineLevel = value;
			OnPropertyChanged("TaskOutlineLevel");
		}
	}

	public string TaskOutlineNumber
	{
		get
		{
			return _TaskOutlineNumber;
		}
		set
		{
			_TaskOutlineNumber = value;
			OnPropertyChanged("TaskOutlineNumber");
		}
	}

	public decimal? TaskOvertimeCost
	{
		get
		{
			return _TaskOvertimeCost;
		}
		set
		{
			_TaskOvertimeCost = value;
			OnPropertyChanged("TaskOvertimeCost");
		}
	}

	public decimal? TaskOvertimeWork
	{
		get
		{
			return _TaskOvertimeWork;
		}
		set
		{
			_TaskOvertimeWork = value;
			OnPropertyChanged("TaskOvertimeWork");
		}
	}

	public short? TaskPercentCompleted
	{
		get
		{
			return _TaskPercentCompleted;
		}
		set
		{
			_TaskPercentCompleted = value;
			OnPropertyChanged("TaskPercentCompleted");
		}
	}

	public short? TaskPercentWorkCompleted
	{
		get
		{
			return _TaskPercentWorkCompleted;
		}
		set
		{
			_TaskPercentWorkCompleted = value;
			OnPropertyChanged("TaskPercentWorkCompleted");
		}
	}

	public short? TaskPhysicalPercentCompleted
	{
		get
		{
			return _TaskPhysicalPercentCompleted;
		}
		set
		{
			_TaskPhysicalPercentCompleted = value;
			OnPropertyChanged("TaskPhysicalPercentCompleted");
		}
	}

	public short? TaskPriority
	{
		get
		{
			return _TaskPriority;
		}
		set
		{
			_TaskPriority = value;
			OnPropertyChanged("TaskPriority");
		}
	}

	public decimal? TaskRegularCost
	{
		get
		{
			return _TaskRegularCost;
		}
		set
		{
			_TaskRegularCost = value;
			OnPropertyChanged("TaskRegularCost");
		}
	}

	public decimal? TaskRegularWork
	{
		get
		{
			return _TaskRegularWork;
		}
		set
		{
			_TaskRegularWork = value;
			OnPropertyChanged("TaskRegularWork");
		}
	}

	public decimal? TaskRemainingCost
	{
		get
		{
			return _TaskRemainingCost;
		}
		set
		{
			_TaskRemainingCost = value;
			OnPropertyChanged("TaskRemainingCost");
		}
	}

	public decimal? TaskRemainingDuration
	{
		get
		{
			return _TaskRemainingDuration;
		}
		set
		{
			_TaskRemainingDuration = value;
			OnPropertyChanged("TaskRemainingDuration");
		}
	}

	public decimal? TaskRemainingOvertimeCost
	{
		get
		{
			return _TaskRemainingOvertimeCost;
		}
		set
		{
			_TaskRemainingOvertimeCost = value;
			OnPropertyChanged("TaskRemainingOvertimeCost");
		}
	}

	public decimal? TaskRemainingOvertimeWork
	{
		get
		{
			return _TaskRemainingOvertimeWork;
		}
		set
		{
			_TaskRemainingOvertimeWork = value;
			OnPropertyChanged("TaskRemainingOvertimeWork");
		}
	}

	public decimal? TaskRemainingRegularCost
	{
		get
		{
			return _TaskRemainingRegularCost;
		}
		set
		{
			_TaskRemainingRegularCost = value;
			OnPropertyChanged("TaskRemainingRegularCost");
		}
	}

	public decimal? TaskRemainingRegularWork
	{
		get
		{
			return _TaskRemainingRegularWork;
		}
		set
		{
			_TaskRemainingRegularWork = value;
			OnPropertyChanged("TaskRemainingRegularWork");
		}
	}

	public decimal? TaskRemainingWork
	{
		get
		{
			return _TaskRemainingWork;
		}
		set
		{
			_TaskRemainingWork = value;
			OnPropertyChanged("TaskRemainingWork");
		}
	}

	public decimal TaskResourcePlanWork
	{
		get
		{
			return _TaskResourcePlanWork;
		}
		set
		{
			_TaskResourcePlanWork = value;
			OnPropertyChanged("TaskResourcePlanWork");
		}
	}

	public decimal? TaskSPI
	{
		get
		{
			return _TaskSPI;
		}
		set
		{
			_TaskSPI = value;
			OnPropertyChanged("TaskSPI");
		}
	}

	public DateTime? TaskStartDate
	{
		get
		{
			return _TaskStartDate;
		}
		set
		{
			_TaskStartDate = value;
			OnPropertyChanged("TaskStartDate");
		}
	}

	public string TaskStartDateString
	{
		get
		{
			return _TaskStartDateString;
		}
		set
		{
			_TaskStartDateString = value;
			OnPropertyChanged("TaskStartDateString");
		}
	}

	public decimal? TaskStartVariance
	{
		get
		{
			return _TaskStartVariance;
		}
		set
		{
			_TaskStartVariance = value;
			OnPropertyChanged("TaskStartVariance");
		}
	}

	public Guid TaskStatusManagerUID
	{
		get
		{
			return _TaskStatusManagerUID;
		}
		set
		{
			_TaskStatusManagerUID = value;
			OnPropertyChanged("TaskStatusManagerUID");
		}
	}

	public decimal? TaskSV
	{
		get
		{
			return _TaskSV;
		}
		set
		{
			_TaskSV = value;
			OnPropertyChanged("TaskSV");
		}
	}

	public decimal? TaskSVP
	{
		get
		{
			return _TaskSVP;
		}
		set
		{
			_TaskSVP = value;
			OnPropertyChanged("TaskSVP");
		}
	}

	public decimal? TaskTCPI
	{
		get
		{
			return _TaskTCPI;
		}
		set
		{
			_TaskTCPI = value;
			OnPropertyChanged("TaskTCPI");
		}
	}

	public decimal? TaskTotalSlack
	{
		get
		{
			return _TaskTotalSlack;
		}
		set
		{
			_TaskTotalSlack = value;
			OnPropertyChanged("TaskTotalSlack");
		}
	}

	public decimal? TaskVAC
	{
		get
		{
			return _TaskVAC;
		}
		set
		{
			_TaskVAC = value;
			OnPropertyChanged("TaskVAC");
		}
	}

	public string TaskWBS
	{
		get
		{
			return _TaskWBS;
		}
		set
		{
			_TaskWBS = value;
			OnPropertyChanged("TaskWBS");
		}
	}

	public decimal? TaskWork
	{
		get
		{
			return _TaskWork;
		}
		set
		{
			_TaskWork = value;
			OnPropertyChanged("TaskWork");
		}
	}

	public decimal? TaskWorkVariance
	{
		get
		{
			return _TaskWorkVariance;
		}
		set
		{
			_TaskWorkVariance = value;
			OnPropertyChanged("TaskWorkVariance");
		}
	}

	public DataServiceCollection<Assignment> Assignments
	{
		get
		{
			return _Assignments;
		}
		set
		{
			_Assignments = value;
			OnPropertyChanged("Assignments");
		}
	}

	public DataServiceCollection<AssignmentBaseline> AssignmentsBaselines
	{
		get
		{
			return _AssignmentsBaselines;
		}
		set
		{
			_AssignmentsBaselines = value;
			OnPropertyChanged("AssignmentsBaselines");
		}
	}

	public DataServiceCollection<AssignmentBaselineTimephasedData> AssignmentsBaselineTimephasedData
	{
		get
		{
			return _AssignmentsBaselineTimephasedData;
		}
		set
		{
			_AssignmentsBaselineTimephasedData = value;
			OnPropertyChanged("AssignmentsBaselineTimephasedData");
		}
	}

	public DataServiceCollection<TaskBaseline> Baselines
	{
		get
		{
			return _Baselines;
		}
		set
		{
			_Baselines = value;
			OnPropertyChanged("Baselines");
		}
	}

	public DataServiceCollection<TaskBaselineTimephasedData> BaselinesTimephasedDataSet
	{
		get
		{
			return _BaselinesTimephasedDataSet;
		}
		set
		{
			_BaselinesTimephasedDataSet = value;
			OnPropertyChanged("BaselinesTimephasedDataSet");
		}
	}

	public DataServiceCollection<Issue> Issues
	{
		get
		{
			return _Issues;
		}
		set
		{
			_Issues = value;
			OnPropertyChanged("Issues");
		}
	}

	public Project Project
	{
		get
		{
			return _Project;
		}
		set
		{
			_Project = value;
			OnPropertyChanged("Project");
		}
	}

	public DataServiceCollection<Risk> Risks
	{
		get
		{
			return _Risks;
		}
		set
		{
			_Risks = value;
			OnPropertyChanged("Risks");
		}
	}

	public DataServiceCollection<TaskTimephasedData> TimephasedInfo
	{
		get
		{
			return _TimephasedInfo;
		}
		set
		{
			_TimephasedInfo = value;
			OnPropertyChanged("TimephasedInfo");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}
}
