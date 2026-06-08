using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "007C628F-E1DD-4787-8BCD-7831952571F2")]
public abstract class Task : PJClientCallable
{
	internal Lazy<TaskCustomFieldProvider> _customFieldsProvider;

	private IDraftProject testHookDraftProject;

	private Lazy<Uri> _urlPath;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(102)
	{
		{ "TASK_START_DATE", "Start" },
		{ "TASK_FINISH_DATE", "Finish" },
		{ "TASK_DUR", "Duration" },
		{ "TASK_EVMETHOD", "UsePercentPhysicalWorkComplete" },
		{ "TASK_PRIORITY", "Priority" },
		{ "TASK_CONSTRAINT_TYPE", "ConstraintType" },
		{ "TaskCVP", "CostVariancePercentage" },
		{ "TASK_NAME", "Name" },
		{ "TASK_NOTES", "Notes" },
		{ "TASK_OUTLINE_LEVEL", "OutlineLevel" },
		{ "TASK_IS_MANUAL", "IsManual" },
		{ "CREATED_DATE", "Created" },
		{ "MOD_DATE", "Modified" },
		{ "TASK_ACT_COST", "ActualCost" },
		{ "TASK_ACT_DUR", "ActualDuration" },
		{ "TASK_ACT_FINISH", "ActualFinish" },
		{ "TASK_ACT_OVT_COST", "ActualOvertimeCost" },
		{ "TASK_ACT_OVT_WORK", "ActualOvertimeWork" },
		{ "TASK_ACT_START", "ActualStart" },
		{ "TASK_ACT_WORK", "ActualWork" },
		{ "TASK_ACWP", "ActualCostWorkPerformed" },
		{ "TASK_BCWP", "BudgetedCostWorkPerformed" },
		{ "TASK_BCWS", "BudgetedCostWorkScheduled" },
		{ "TASK_BUDGET_COST", "BudgetCost" },
		{ "TASK_BUDGET_WORK", "BudgetWork" },
		{ "TASK_COMPLETE_THROUGH", "Completion" },
		{ "TASK_CONSTRAINT_DATE", "ConstraintStartEnd" },
		{ "TASK_CONTACT", "Contact" },
		{ "TASK_COST", "Cost" },
		{ "TASK_COST_VAR", "CostVariance" },
		{ "TASK_CPI", "CostPerformanceIndex" },
		{ "TASK_DEADLINE", "Deadline" },
		{ "TASK_DUR_VAR", "DurationVariance" },
		{ "TASK_EAC", "EstimateAtCompletion" },
		{ "TASK_EARLY_FINISH", "EarliestFinish" },
		{ "TASK_EARLY_START", "EarliestStart" },
		{ "TASK_FINISH_SLACK", "FinishSlack" },
		{ "TASK_FINISH_VAR", "FinishVariance" },
		{ "TASK_FIXED_COST", "FixedCost" },
		{ "TASK_FIXED_COST_ACCRUAL", "FixedCostAccrual" },
		{ "TASK_FREE_SLACK", "FreeSlack" },
		{ "TASK_IS_ACTIVE", "IsActive" },
		{ "TASK_IS_CRITICAL", "IsCritical" },
		{ "TASK_IS_EFFORT_DRIVEN", "IsEffortDriven" },
		{ "TASK_IS_EXTERNAL", "IsExternalTask" },
		{ "TASK_EXT_TASK_UID", "ExternalTaskUid" },
		{ "TASK_EXT_PROJ_UID", "ExternalProjectUid" },
		{ "TASK_IS_FROM_FINISH_SUBPROJ", "IsSubProjectScheduledFromFinish" },
		{ "TASK_IS_MARKED", "IsMarked" },
		{ "TASK_IS_MILESTONE", "IsMilestone" },
		{ "TASK_IS_OVERALLOCATED", "IsOverAllocated" },
		{ "TASK_IS_READONLY_SUBPROJ", "IsSubProjectReadOnly" },
		{ "TASK_IS_RECURRING", "IsRecurring" },
		{ "TASK_IS_RECURRING_SUMMARY", "IsRecurringSummary" },
		{ "TASK_IS_ROLLED_UP", "IsRolledUp" },
		{ "TASK_IS_SUBPROJ", "IsSubProject" },
		{ "TASK_IS_SUMMARY", "IsSummary" },
		{ "TASK_LATE_FINISH", "LatestFinish" },
		{ "TASK_LATE_START", "LatestStart" },
		{ "TASK_LEVELING_ADJUSTS_ASSN", "LevelingAdjustsAssignments" },
		{ "TASK_LEVELING_CAN_SPLIT", "LevelingCanSplit" },
		{ "TASK_LEVELING_DELAY", "LevelingDelay" },
		{ "TASK_LOCKDOWN_BY_MANAGER", "IsLockedByManager" },
		{ "TASK_OUTLINE_NUM", "OutlinePosition" },
		{ "TASK_OVT_COST", "OvertimeCost" },
		{ "TASK_OVT_WORK", "OvertimeWork" },
		{ "TASK_PCT_COMP", "PercentComplete" },
		{ "TASK_PCT_WORK_COMP", "PercentWorkComplete" },
		{ "TASK_PHY_PCT_COMP", "PercentPhysicalWorkComplete" },
		{ "TASK_PRELEVELED_FINISH", "PreLevelingFinish" },
		{ "TASK_PRELEVELED_START", "PreLevelingStart" },
		{ "TASK_REG_WORK", "RegularWork" },
		{ "TASK_REM_COST", "RemainingCost" },
		{ "TASK_REM_DUR", "RemainingDuration" },
		{ "TASK_REM_OVT_COST", "RemainingOvertimeCost" },
		{ "TASK_REM_OVT_WORK", "RemainingOvertimeWork" },
		{ "TASK_REM_WORK", "RemainingWork" },
		{ "TASK_RESUME_DATE", "Resume" },
		{ "TASK_SCHED_DUR", "ScheduledDuration" },
		{ "TASK_SCHED_FINISH", "ScheduledFinish" },
		{ "TASK_SCHED_START", "ScheduledStart" },
		{ "TASK_SPI", "SchedulePerformanceIndex" },
		{ "TASK_START_SLACK", "StartSlack" },
		{ "TASK_START_VAR", "StartVariance" },
		{ "TASK_STOP_DATE", "Stop" },
		{ "TASK_SV", "ScheduleCostVariance" },
		{ "TASK_TCPI", "ToCompletePerformanceIndex" },
		{ "TASK_TOTAL_SLACK", "TotalSlack" },
		{ "TASK_TYPE", "TaskType" },
		{ "TASK_VAC", "CostVarianceAtCompletion" },
		{ "TASK_WBS", "WorkBreakdownStructure" },
		{ "TASK_WORK", "Work" },
		{ "TASK_WORK_VAR", "WorkVariance" },
		{ "TaskSVP", "ScheduleVariancePercentage" },
		{ "TB_COST", "BaselineCost" },
		{ "TB_DUR", "BaselineDuration" },
		{ "TB_FINISH", "BaselineFinish" },
		{ "TB_START", "BaselineStart" },
		{ "TB_WORK", "BaselineWork" },
		{ "TASK_IGNORES_RES_CAL", "IgnoreResourceCalendar" },
		{ "TASK_CV", "CurrentCostVariance" },
		{ "TASK_DUR_IS_EST", "IsDurationEstimate" }
	});

	internal TaskCollection Collection { get; set; }

	internal ProjectDataSet ProjectData { get; set; }

	internal ProjectDataSet.TaskRow TaskRow { get; set; }

	public Uri UrlPath => _urlPath.Value;

	public string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(Collection.ProjectEntity.Id, base.ClientId);

	internal string ObjectVersion => Collection.ProjectEntity.ObjectVersion;

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	protected override DurationFormatType DurFmt
	{
		get
		{
			if (!TaskRow.IsTASK_DUR_FMTNull())
			{
				return (DurationFormatType)TaskRow.TASK_DUR_FMT;
			}
			return base.DurFmt;
		}
	}

	protected override bool DurFmtIsEst
	{
		get
		{
			if (!TaskRow.IsTASK_DUR_IS_ESTNull())
			{
				return TaskRow.TASK_DUR_IS_EST;
			}
			return false;
		}
	}

	protected DateTime StartImpl
	{
		get
		{
			if (!TaskRow.IsTASK_START_DATENull())
			{
				return TaskRow.TASK_START_DATE;
			}
			return default(DateTime);
		}
		set
		{
			DateTime tASK_START_DATE = value;
			if (tASK_START_DATE.TimeOfDay.Ticks == 0)
			{
				tASK_START_DATE = tASK_START_DATE.Date.Add(GetDraftProject().DefaultStartTime.TimeOfDay);
			}
			TaskRow.TASK_START_DATE = tASK_START_DATE;
		}
	}

	protected DateTime FinishImpl
	{
		get
		{
			if (!TaskRow.IsTASK_FINISH_DATENull())
			{
				return TaskRow.TASK_FINISH_DATE;
			}
			return default(DateTime);
		}
		set
		{
			DateTime tASK_FINISH_DATE = value;
			if (tASK_FINISH_DATE.TimeOfDay.Ticks == 0)
			{
				tASK_FINISH_DATE = tASK_FINISH_DATE.Date.Add(GetDraftProject().DefaultFinishTime.TimeOfDay);
			}
			TaskRow.TASK_FINISH_DATE = tASK_FINISH_DATE;
		}
	}

	protected IDuration DurationBase
	{
		get
		{
			if (TaskRow.IsTASK_DURNull())
			{
				return null;
			}
			return CreateDuration(TaskRow.TASK_DUR, clearEstimated: false);
		}
		set
		{
			if (value == null)
			{
				TaskRow.SetTASK_DURNull();
				return;
			}
			TaskRow.TASK_DUR = value.Value;
			TaskRow.TASK_DUR_FMT = (byte)value.Format;
			TaskRow.TASK_DUR_IS_EST = Utilities.DurationIsEstimated(TaskRow.TASK_DUR_FMT);
		}
	}

	protected string DurationImpl
	{
		get
		{
			if (IsManualImpl && !TaskRow.IsTASK_DUR_TXTNull() && !string.IsNullOrWhiteSpace(TaskRow.TASK_DUR_TXT))
			{
				return TaskRow.TASK_DUR_TXT;
			}
			return FormatDuration(DurationBase);
		}
		set
		{
			if (TryParseDuration(value, out var duration))
			{
				DurationBase = duration;
			}
			else
			{
				TaskRow.TASK_DUR_TXT = value;
			}
		}
	}

	protected TimeSpan DurationTimeSpanImpl
	{
		get
		{
			IDuration durationBase = DurationBase;
			if (durationBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * durationBase.Value);
		}
		set
		{
			IDuration duration = null;
			if (value != default(TimeSpan))
			{
				int value2 = (int)(value.TotalSeconds / 6.0);
				duration = DurationBase;
				if (duration == null)
				{
					duration = CreateDuration(value2, clearEstimated: false);
				}
				else
				{
					duration.Value = value2;
				}
			}
			DurationBase = duration;
		}
	}

	protected int DurationMillisecondsImpl
	{
		get
		{
			TimeSpan durationTimeSpanImpl = DurationTimeSpanImpl;
			if (durationTimeSpanImpl == default(TimeSpan))
			{
				return 0;
			}
			return (int)durationTimeSpanImpl.TotalMilliseconds;
		}
		set
		{
			TimeSpan durationTimeSpanImpl = default(TimeSpan);
			if (value != 0)
			{
				durationTimeSpanImpl = new TimeSpan(0, 0, 0, 0, value);
			}
			DurationTimeSpanImpl = durationTimeSpanImpl;
		}
	}

	protected ConstraintType ConstraintTypeImpl
	{
		get
		{
			if (!TaskRow.IsTASK_CONSTRAINT_TYPENull())
			{
				return EnumConverter.ToEnumValue<ConstraintType>(TaskRow.TASK_CONSTRAINT_TYPE);
			}
			return ConstraintType.NotSpecified;
		}
		set
		{
			if (value == ConstraintType.NotSpecified)
			{
				TaskRow.SetTASK_CONSTRAINT_DATENull();
				TaskRow.TASK_CONSTRAINT_TYPE = (Collection.ProjectEntity.Published.ScheduledFromStart ? ((short)EnumConverter.ToInt(ConstraintType.AsSoonAsPossible)) : ((short)EnumConverter.ToInt(ConstraintType.AsLateAsPossible)));
			}
			else
			{
				TaskRow.TASK_CONSTRAINT_TYPE = (short)EnumConverter.ToInt(value);
			}
		}
	}

	[ClientCallableProperty]
	public int CostVariancePercentage
	{
		get
		{
			if (TaskRow.IsTaskCVPNull())
			{
				return 0;
			}
			if (TaskRow.TaskCVP > int.MaxValue || TaskRow.TaskCVP < int.MinValue)
			{
				if (TaskRow.TaskCVP <= 0)
				{
					return int.MinValue;
				}
				return int.MaxValue;
			}
			return (int)TaskRow.TaskCVP;
		}
	}

	protected SPUser StatusManagerImpl
	{
		get
		{
			if (!TaskRow.IsStatusManagerNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(TaskRow.StatusManager);
			}
			return null;
		}
		set
		{
			EnterpriseResource byUser = EnterpriseResourceCollection.Instance.GetByUser(value);
			if (byUser != null)
			{
				TaskRow.StatusManager = byUser.Id;
				return;
			}
			throw new PJClientCallableException(PSErrorID.TaskStatusManagerInvalid);
		}
	}

	protected Calendar CalendarImpl
	{
		get
		{
			if (!TaskRow.IsTASK_CAL_UIDNull())
			{
				return CalendarCollection.Instance.GetByGuid(TaskRow.TASK_CAL_UID);
			}
			return null;
		}
		set
		{
			if (value == null || value.Id == default(Guid))
			{
				TaskRow.SetTASK_CAL_UIDNull();
			}
			else
			{
				TaskRow.TASK_CAL_UID = value.Id;
			}
		}
	}

	protected bool UsePercentPhysicalWorkCompleteImpl
	{
		get
		{
			if (!TaskRow.IsTASK_EVMETHODNull())
			{
				return TaskRow.TASK_EVMETHOD == 1;
			}
			return false;
		}
		set
		{
			TaskRow.TASK_EVMETHOD = (value ? 1 : 0);
		}
	}

	[ClientCallableProperty]
	public PublishedProject SubProject
	{
		get
		{
			if (!IsSubProject || TaskRow.IsTASK_EXT_PROJ_UIDNull())
			{
				return null;
			}
			return ProjectCollection.Instance.GetByGuid(TaskRow.TASK_EXT_PROJ_UID);
		}
	}

	protected int PriorityImpl
	{
		get
		{
			if (!TaskRow.IsTASK_PRIORITYNull())
			{
				return TaskRow.TASK_PRIORITY;
			}
			return 0;
		}
		set
		{
			TaskRow.TASK_PRIORITY = value;
		}
	}

	protected string StartDateFreeForm
	{
		get
		{
			if (!IsManualImpl)
			{
				return ConvertDateToString(StartImpl);
			}
			if (TaskRow.IsTASK_START_TXTNull())
			{
				return null;
			}
			return TaskRow.TASK_START_TXT;
		}
		set
		{
			if (base.Converter.Date.TryParse(value, MissingTimeAction.None, out var result))
			{
				StartImpl = result;
				TaskRow.TASK_START_TXT = null;
				return;
			}
			if (IsManualImpl)
			{
				TaskRow.TASK_START_TXT = value;
				return;
			}
			throw new PJClientCallableException(PSErrorID.GeneralInvalidValue, "Cannot set a free form start date text because the task is not manual.");
		}
	}

	protected string FinishDateFreeForm
	{
		get
		{
			if (!IsManualImpl)
			{
				return ConvertDateToString(FinishImpl);
			}
			if (TaskRow.IsTASK_FINISH_TXTNull())
			{
				return null;
			}
			return TaskRow.TASK_FINISH_TXT;
		}
		set
		{
			if (base.Converter.Date.TryParse(value, MissingTimeAction.None, out var result))
			{
				FinishImpl = result;
				TaskRow.TASK_FINISH_TXT = null;
				return;
			}
			if (IsManualImpl)
			{
				TaskRow.TASK_FINISH_TXT = value;
				return;
			}
			throw new PJClientCallableException(PSErrorID.GeneralInvalidValue, "Cannot set a free form finish date text because the task is not manual.");
		}
	}

	public string[] CustomFieldNames => _customFieldsProvider.Value.FieldNames.ToArray();

	[ClientCallableProperty]
	public CustomFieldCollection CustomFields => _customFieldsProvider.Value.FieldCollection;

	protected string NameImpl
	{
		get
		{
			if (!TaskRow.IsTASK_NAMENull())
			{
				return TaskRow.TASK_NAME;
			}
			return null;
		}
		set
		{
			TaskRow.TASK_NAME = value;
		}
	}

	[ClientCallableProperty]
	public string Notes
	{
		get
		{
			if (!TaskRow.IsTASK_NOTESNull())
			{
				return TaskRow.TASK_NOTES;
			}
			return null;
		}
	}

	protected int OutlineLevelImpl
	{
		get
		{
			if (!TaskRow.IsTASK_OUTLINE_LEVELNull())
			{
				return TaskRow.TASK_OUTLINE_LEVEL;
			}
			return 1;
		}
		set
		{
			TaskRow.TASK_OUTLINE_LEVEL = value;
		}
	}

	protected bool IsManualImpl
	{
		get
		{
			if (!TaskRow.IsTASK_IS_MANUALNull())
			{
				return TaskRow.TASK_IS_MANUAL;
			}
			return false;
		}
		set
		{
			TaskRow.TASK_IS_MANUAL = value;
		}
	}

	[ClientCallableProperty]
	public DateTime Created
	{
		get
		{
			if (!TaskRow.IsCREATED_DATENull())
			{
				return TaskRow.CREATED_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime Modified
	{
		get
		{
			if (!TaskRow.IsMOD_DATENull())
			{
				return TaskRow.MOD_DATE;
			}
			return default(DateTime);
		}
	}

	protected double ActualCostImpl
	{
		get
		{
			if (!TaskRow.IsTASK_ACT_COSTNull())
			{
				return TaskRow.TASK_ACT_COST;
			}
			return 0.0;
		}
		set
		{
			TaskRow.TASK_ACT_COST = value;
		}
	}

	protected IDuration ActualDurationBase
	{
		get
		{
			if (TaskRow.IsTASK_ACT_DURNull())
			{
				return null;
			}
			return CreateDuration(TaskRow.TASK_ACT_DUR, clearEstimated: true);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ActualDurationTimeSpan
	{
		get
		{
			IDuration actualDurationBase = ActualDurationBase;
			if (actualDurationBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * actualDurationBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ActualDurationMilliseconds
	{
		get
		{
			TimeSpan actualDurationTimeSpan = ActualDurationTimeSpan;
			if (actualDurationTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)actualDurationTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string ActualDuration => FormatDuration(ActualDurationBase);

	protected DateTime ActualFinishImpl
	{
		get
		{
			if (!TaskRow.IsTASK_ACT_FINISHNull())
			{
				return TaskRow.TASK_ACT_FINISH;
			}
			return default(DateTime);
		}
		set
		{
			TaskRow.TASK_ACT_FINISH = value;
		}
	}

	[ClientCallableProperty]
	public double ActualOvertimeCost
	{
		get
		{
			if (!TaskRow.IsTASK_ACT_OVT_COSTNull())
			{
				return TaskRow.TASK_ACT_OVT_COST;
			}
			return 0.0;
		}
	}

	protected IWork ActualOvertimeWorkBase
	{
		get
		{
			if (TaskRow.IsTASK_ACT_OVT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = TaskRow.TASK_ACT_OVT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ActualOvertimeWorkTimeSpan
	{
		get
		{
			IWork actualOvertimeWorkBase = ActualOvertimeWorkBase;
			if (actualOvertimeWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * actualOvertimeWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ActualOvertimeWorkMilliseconds
	{
		get
		{
			TimeSpan actualOvertimeWorkTimeSpan = ActualOvertimeWorkTimeSpan;
			if (actualOvertimeWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)actualOvertimeWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string ActualOvertimeWork => FormatWork(ActualOvertimeWorkBase);

	protected DateTime ActualStartImpl
	{
		get
		{
			if (!TaskRow.IsTASK_ACT_STARTNull())
			{
				return TaskRow.TASK_ACT_START;
			}
			return default(DateTime);
		}
		set
		{
			TaskRow.TASK_ACT_START = value;
		}
	}

	protected IWork ActualWorkBase
	{
		get
		{
			if (TaskRow.IsTASK_ACT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = TaskRow.TASK_ACT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				TaskRow.SetTASK_ACT_WORKNull();
			}
			else
			{
				TaskRow.TASK_ACT_WORK = value.Value;
			}
		}
	}

	protected TimeSpan ActualWorkTimeSpanImpl
	{
		get
		{
			IWork actualWorkBase = ActualWorkBase;
			if (actualWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * actualWorkBase.Value);
		}
		set
		{
			IWork actualWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				actualWorkBase = work;
			}
			ActualWorkBase = actualWorkBase;
		}
	}

	protected int ActualWorkMillisecondsImpl
	{
		get
		{
			return (int)ActualWorkTimeSpanImpl.TotalMilliseconds;
		}
		set
		{
			ActualWorkTimeSpanImpl = new TimeSpan(0, 0, 0, 0, value);
		}
	}

	protected string ActualWorkImpl
	{
		get
		{
			return FormatWork(ActualWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			ActualWorkBase = work;
		}
	}

	[ClientCallableProperty]
	public double ActualCostWorkPerformed
	{
		get
		{
			if (!TaskRow.IsTASK_ACWPNull())
			{
				return TaskRow.TASK_ACWP;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double BudgetedCostWorkPerformed
	{
		get
		{
			if (!TaskRow.IsTASK_BCWPNull())
			{
				return TaskRow.TASK_BCWP;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double BudgetedCostWorkScheduled
	{
		get
		{
			if (!TaskRow.IsTASK_BCWSNull())
			{
				return TaskRow.TASK_BCWS;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double BudgetCost
	{
		get
		{
			if (!TaskRow.IsTASK_BUDGET_COSTNull())
			{
				return TaskRow.TASK_BUDGET_COST;
			}
			return 0.0;
		}
	}

	protected IWork BudgetWorkBase
	{
		get
		{
			if (TaskRow.IsTASK_BUDGET_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = TaskRow.TASK_BUDGET_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				TaskRow.SetTASK_BUDGET_WORKNull();
			}
			else
			{
				TaskRow.TASK_BUDGET_WORK = value.Value;
			}
		}
	}

	protected TimeSpan BudgetWorkTimeSpanImpl
	{
		get
		{
			IWork budgetWorkBase = BudgetWorkBase;
			if (budgetWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * budgetWorkBase.Value);
		}
		set
		{
			IWork budgetWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				budgetWorkBase = work;
			}
			BudgetWorkBase = budgetWorkBase;
		}
	}

	protected int BudgetWorkMillisecondsImpl
	{
		get
		{
			return (int)BudgetWorkTimeSpanImpl.TotalMilliseconds;
		}
		set
		{
			BudgetWorkTimeSpanImpl = new TimeSpan(0, 0, 0, 0, value);
		}
	}

	protected string BudgetWorkImpl
	{
		get
		{
			return FormatWork(BudgetWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			BudgetWorkBase = work;
		}
	}

	protected DateTime CompletionImpl
	{
		get
		{
			if (!TaskRow.IsTASK_COMPLETE_THROUGHNull())
			{
				return TaskRow.TASK_COMPLETE_THROUGH;
			}
			return default(DateTime);
		}
		set
		{
			TaskRow.TASK_COMPLETE_THROUGH = value;
		}
	}

	protected DateTime ConstraintStartEndImpl
	{
		get
		{
			if (!TaskRow.IsTASK_CONSTRAINT_DATENull())
			{
				return TaskRow.TASK_CONSTRAINT_DATE;
			}
			return default(DateTime);
		}
		set
		{
			TaskRow.TASK_CONSTRAINT_DATE = value;
		}
	}

	[ClientCallableProperty]
	public string Contact
	{
		get
		{
			if (!TaskRow.IsTASK_CONTACTNull())
			{
				return TaskRow.TASK_CONTACT;
			}
			return null;
		}
	}

	protected double CostImpl
	{
		get
		{
			if (!TaskRow.IsTASK_COSTNull())
			{
				return TaskRow.TASK_COST;
			}
			return 0.0;
		}
		set
		{
			TaskRow.TASK_COST = value;
		}
	}

	[ClientCallableProperty]
	public double CostVariance
	{
		get
		{
			if (!TaskRow.IsTASK_COST_VARNull())
			{
				return TaskRow.TASK_COST_VAR;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double CostPerformanceIndex
	{
		get
		{
			if (!TaskRow.IsTASK_CPINull())
			{
				return TaskRow.TASK_CPI;
			}
			return 0.0;
		}
	}

	protected DateTime DeadlineImpl
	{
		get
		{
			if (!TaskRow.IsTASK_DEADLINENull())
			{
				return TaskRow.TASK_DEADLINE;
			}
			return default(DateTime);
		}
		set
		{
			TaskRow.TASK_DEADLINE = value;
		}
	}

	protected IDuration DurationVarianceBase
	{
		get
		{
			if (TaskRow.IsTASK_DUR_VARNull())
			{
				return null;
			}
			return CreateDuration(TaskRow.TASK_DUR_VAR, clearEstimated: true);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan DurationVarianceTimeSpan
	{
		get
		{
			IDuration durationVarianceBase = DurationVarianceBase;
			if (durationVarianceBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * durationVarianceBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int DurationVarianceMilliseconds
	{
		get
		{
			TimeSpan durationVarianceTimeSpan = DurationVarianceTimeSpan;
			if (durationVarianceTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)durationVarianceTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string DurationVariance => FormatDuration(DurationVarianceBase);

	[ClientCallableProperty]
	public double EstimateAtCompletion
	{
		get
		{
			if (!TaskRow.IsTASK_EACNull())
			{
				return TaskRow.TASK_EAC;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public DateTime EarliestFinish
	{
		get
		{
			if (!TaskRow.IsTASK_EARLY_FINISHNull())
			{
				return TaskRow.TASK_EARLY_FINISH;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime EarliestStart
	{
		get
		{
			if (!TaskRow.IsTASK_EARLY_STARTNull())
			{
				return TaskRow.TASK_EARLY_START;
			}
			return default(DateTime);
		}
	}

	protected IDuration FinishSlackBase
	{
		get
		{
			if (TaskRow.IsTASK_FINISH_SLACKNull())
			{
				return null;
			}
			return CreateDuration(TaskRow.TASK_FINISH_SLACK, clearEstimated: true);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan FinishSlackTimeSpan
	{
		get
		{
			IDuration finishSlackBase = FinishSlackBase;
			if (finishSlackBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * finishSlackBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int FinishSlackMilliseconds
	{
		get
		{
			TimeSpan finishSlackTimeSpan = FinishSlackTimeSpan;
			if (finishSlackTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)finishSlackTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string FinishSlack => FormatDuration(FinishSlackBase);

	protected IDuration FinishVarianceBase
	{
		get
		{
			if (TaskRow.IsTASK_FINISH_VARNull())
			{
				return null;
			}
			return CreateDuration(TaskRow.TASK_FINISH_VAR, clearEstimated: true);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan FinishVarianceTimeSpan
	{
		get
		{
			IDuration finishVarianceBase = FinishVarianceBase;
			if (finishVarianceBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * finishVarianceBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int FinishVarianceMilliseconds
	{
		get
		{
			TimeSpan finishVarianceTimeSpan = FinishVarianceTimeSpan;
			if (finishVarianceTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)finishVarianceTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string FinishVariance => FormatDuration(FinishVarianceBase);

	protected double FixedCostImpl
	{
		get
		{
			if (!TaskRow.IsTASK_FIXED_COSTNull())
			{
				return TaskRow.TASK_FIXED_COST;
			}
			return 0.0;
		}
		set
		{
			TaskRow.TASK_FIXED_COST = value;
		}
	}

	[ClientCallableProperty]
	public FixedCostAccrual FixedCostAccrual
	{
		get
		{
			if (!TaskRow.IsTASK_FIXED_COST_ACCRUALNull())
			{
				return EnumConverter.ToEnumValue<FixedCostAccrual>(TaskRow.TASK_FIXED_COST_ACCRUAL);
			}
			return FixedCostAccrual.NotSpecified;
		}
	}

	protected IDuration FreeSlackBase
	{
		get
		{
			if (TaskRow.IsTASK_FREE_SLACKNull())
			{
				return null;
			}
			return CreateDuration(TaskRow.TASK_FREE_SLACK, clearEstimated: true);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan FreeSlackTimeSpan
	{
		get
		{
			IDuration freeSlackBase = FreeSlackBase;
			if (freeSlackBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * freeSlackBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int FreeSlackMilliseconds
	{
		get
		{
			TimeSpan freeSlackTimeSpan = FreeSlackTimeSpan;
			if (freeSlackTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)freeSlackTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string FreeSlack => FormatDuration(FreeSlackBase);

	protected bool IsActiveImpl
	{
		get
		{
			if (!TaskRow.IsTASK_IS_ACTIVENull())
			{
				return TaskRow.TASK_IS_ACTIVE;
			}
			return false;
		}
		set
		{
			TaskRow.TASK_IS_ACTIVE = value;
		}
	}

	[ClientCallableProperty]
	public bool IsCritical
	{
		get
		{
			if (!TaskRow.IsTASK_IS_CRITICALNull())
			{
				return TaskRow.TASK_IS_CRITICAL;
			}
			return false;
		}
	}

	protected bool IsEffortDrivenImpl
	{
		get
		{
			if (!TaskRow.IsTASK_IS_EFFORT_DRIVENNull())
			{
				return TaskRow.TASK_IS_EFFORT_DRIVEN;
			}
			return false;
		}
		set
		{
			TaskRow.TASK_IS_EFFORT_DRIVEN = value;
		}
	}

	[ClientCallableProperty]
	public bool IsExternalTask
	{
		get
		{
			if (!TaskRow.IsTASK_IS_EXTERNALNull())
			{
				return TaskRow.TASK_IS_EXTERNAL;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public Guid ExternalTaskUid
	{
		get
		{
			if (!TaskRow.IsTASK_EXT_TASK_UIDNull())
			{
				return TaskRow.TASK_EXT_TASK_UID;
			}
			return default(Guid);
		}
	}

	[ClientCallableProperty]
	public Guid ExternalProjectUid
	{
		get
		{
			if (!TaskRow.IsTASK_EXT_PROJ_UIDNull())
			{
				return TaskRow.TASK_EXT_PROJ_UID;
			}
			return default(Guid);
		}
	}

	[ClientCallableProperty]
	public bool IsSubProjectScheduledFromFinish
	{
		get
		{
			if (!TaskRow.IsTASK_IS_FROM_FINISH_SUBPROJNull())
			{
				return TaskRow.TASK_IS_FROM_FINISH_SUBPROJ;
			}
			return false;
		}
	}

	protected bool IsMarkedImpl
	{
		get
		{
			if (!TaskRow.IsTASK_IS_MARKEDNull())
			{
				return TaskRow.TASK_IS_MARKED;
			}
			return false;
		}
		set
		{
			TaskRow.TASK_IS_MARKED = value;
		}
	}

	protected bool IsMilestoneImpl
	{
		get
		{
			if (!TaskRow.IsTASK_IS_MILESTONENull())
			{
				return TaskRow.TASK_IS_MILESTONE;
			}
			return false;
		}
		set
		{
			TaskRow.TASK_IS_MILESTONE = value;
		}
	}

	[ClientCallableProperty]
	public bool IsOverAllocated
	{
		get
		{
			if (!TaskRow.IsTASK_IS_OVERALLOCATEDNull())
			{
				return TaskRow.TASK_IS_OVERALLOCATED;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool IsSubProjectReadOnly
	{
		get
		{
			if (!TaskRow.IsTASK_IS_READONLY_SUBPROJNull())
			{
				return TaskRow.TASK_IS_READONLY_SUBPROJ;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool IsRecurring
	{
		get
		{
			if (!TaskRow.IsTASK_IS_RECURRINGNull())
			{
				return TaskRow.TASK_IS_RECURRING;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool IsRecurringSummary
	{
		get
		{
			if (!TaskRow.IsTASK_IS_RECURRING_SUMMARYNull())
			{
				return TaskRow.TASK_IS_RECURRING_SUMMARY;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool IsRolledUp
	{
		get
		{
			if (!TaskRow.IsTASK_IS_ROLLED_UPNull())
			{
				return TaskRow.TASK_IS_ROLLED_UP;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool IsSubProject
	{
		get
		{
			if (!TaskRow.IsTASK_IS_SUBPROJNull())
			{
				return TaskRow.TASK_IS_SUBPROJ;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool IsSummary
	{
		get
		{
			if (!TaskRow.IsTASK_IS_SUMMARYNull())
			{
				return TaskRow.TASK_IS_SUMMARY;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public DateTime LatestFinish
	{
		get
		{
			if (!TaskRow.IsTASK_LATE_FINISHNull())
			{
				return TaskRow.TASK_LATE_FINISH;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime LatestStart
	{
		get
		{
			if (!TaskRow.IsTASK_LATE_STARTNull())
			{
				return TaskRow.TASK_LATE_START;
			}
			return default(DateTime);
		}
	}

	protected bool LevelingAdjustsAssignmentsImpl
	{
		get
		{
			if (!TaskRow.IsTASK_LEVELING_ADJUSTS_ASSNNull())
			{
				return TaskRow.TASK_LEVELING_ADJUSTS_ASSN;
			}
			return true;
		}
		set
		{
			TaskRow.TASK_LEVELING_ADJUSTS_ASSN = value;
		}
	}

	protected bool LevelingCanSplitImpl
	{
		get
		{
			if (!TaskRow.IsTASK_LEVELING_CAN_SPLITNull())
			{
				return TaskRow.TASK_LEVELING_CAN_SPLIT;
			}
			return false;
		}
		set
		{
			TaskRow.TASK_LEVELING_CAN_SPLIT = value;
		}
	}

	protected IDuration LevelingDelayBase
	{
		get
		{
			if (TaskRow.IsTASK_LEVELING_DELAYNull())
			{
				return null;
			}
			DurationFormatType format = (DurationFormatType)(TaskRow.IsTASK_LEVELING_DELAY_FMTNull() ? 8 : TaskRow.TASK_LEVELING_DELAY_FMT);
			return DurationConverter.CreateDuration(TaskRow.TASK_LEVELING_DELAY, format);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan LevelingDelayTimeSpan
	{
		get
		{
			IDuration levelingDelayBase = LevelingDelayBase;
			if (levelingDelayBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * levelingDelayBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int LevelingDelayMilliseconds
	{
		get
		{
			TimeSpan levelingDelayTimeSpan = LevelingDelayTimeSpan;
			if (levelingDelayTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)levelingDelayTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string LevelingDelay => FormatDuration(LevelingDelayBase);

	protected bool IsLockedByManagerImpl
	{
		get
		{
			return TaskRow.TASK_LOCKDOWN_BY_MANAGER;
		}
		set
		{
			TaskRow.TASK_LOCKDOWN_BY_MANAGER = value;
		}
	}

	[ClientCallableProperty]
	public string OutlinePosition
	{
		get
		{
			if (!TaskRow.IsTASK_OUTLINE_NUMNull())
			{
				return TaskRow.TASK_OUTLINE_NUM;
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public double OvertimeCost
	{
		get
		{
			if (!TaskRow.IsTASK_OVT_COSTNull())
			{
				return TaskRow.TASK_OVT_COST;
			}
			return 0.0;
		}
	}

	protected IWork OvertimeWorkBase
	{
		get
		{
			if (TaskRow.IsTASK_OVT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = TaskRow.TASK_OVT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan OvertimeWorkTimeSpan
	{
		get
		{
			IWork overtimeWorkBase = OvertimeWorkBase;
			if (overtimeWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * overtimeWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int OvertimeWorkMilliseconds
	{
		get
		{
			TimeSpan overtimeWorkTimeSpan = OvertimeWorkTimeSpan;
			if (overtimeWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)overtimeWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string OvertimeWork => FormatWork(OvertimeWorkBase);

	protected int PercentCompleteImpl
	{
		get
		{
			if (!TaskRow.IsTASK_PCT_COMPNull())
			{
				return TaskRow.TASK_PCT_COMP;
			}
			return 0;
		}
		set
		{
			TaskRow.TASK_PCT_COMP = value;
		}
	}

	[ClientCallableProperty]
	public int PercentWorkComplete
	{
		get
		{
			if (!TaskRow.IsTASK_PCT_WORK_COMPNull())
			{
				return TaskRow.TASK_PCT_WORK_COMP;
			}
			return 0;
		}
	}

	protected int PercentPhysicalWorkCompleteImpl
	{
		get
		{
			if (!TaskRow.IsTASK_PHY_PCT_COMPNull())
			{
				return TaskRow.TASK_PHY_PCT_COMP;
			}
			return 0;
		}
		set
		{
			TaskRow.TASK_PHY_PCT_COMP = value;
		}
	}

	[ClientCallableProperty]
	public DateTime PreLevelingFinish
	{
		get
		{
			if (!TaskRow.IsTASK_PRELEVELED_FINISHNull())
			{
				return TaskRow.TASK_PRELEVELED_FINISH;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime PreLevelingStart
	{
		get
		{
			if (!TaskRow.IsTASK_PRELEVELED_STARTNull())
			{
				return TaskRow.TASK_PRELEVELED_START;
			}
			return default(DateTime);
		}
	}

	protected IWork RegularWorkBase
	{
		get
		{
			if (TaskRow.IsTASK_REG_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = TaskRow.TASK_REG_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RegularWorkTimeSpan
	{
		get
		{
			IWork regularWorkBase = RegularWorkBase;
			if (regularWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * regularWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RegularWorkMilliseconds
	{
		get
		{
			TimeSpan regularWorkTimeSpan = RegularWorkTimeSpan;
			if (regularWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)regularWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string RegularWork => FormatWork(RegularWorkBase);

	[ClientCallableProperty]
	public double RemainingCost
	{
		get
		{
			if (!TaskRow.IsTASK_REM_COSTNull())
			{
				return TaskRow.TASK_REM_COST;
			}
			return 0.0;
		}
	}

	protected IDuration RemainingDurationBase
	{
		get
		{
			if (TaskRow.IsTASK_REM_DURNull())
			{
				return null;
			}
			return CreateDuration(TaskRow.TASK_REM_DUR, clearEstimated: true);
		}
		set
		{
			if (value == null)
			{
				TaskRow.SetTASK_REM_DURNull();
			}
			else
			{
				TaskRow.TASK_REM_DUR = value.Value;
			}
		}
	}

	protected TimeSpan RemainingDurationTimeSpanImpl
	{
		get
		{
			IDuration remainingDurationBase = RemainingDurationBase;
			if (remainingDurationBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * remainingDurationBase.Value);
		}
		set
		{
			IDuration duration = null;
			if (value != default(TimeSpan))
			{
				int value2 = (int)(value.TotalSeconds / 6.0);
				duration = RemainingDurationBase;
				if (duration == null)
				{
					duration = CreateDuration(value2, clearEstimated: true);
				}
				else
				{
					duration.Value = value2;
				}
			}
			RemainingDurationBase = duration;
		}
	}

	protected int RemainingDurationMillisecondsImpl
	{
		get
		{
			return (int)RemainingDurationTimeSpanImpl.TotalMilliseconds;
		}
		set
		{
			RemainingDurationTimeSpanImpl = new TimeSpan(0, 0, 0, 0, value);
		}
	}

	protected string RemainingDurationImpl
	{
		get
		{
			return FormatDuration(RemainingDurationBase);
		}
		set
		{
			TryParseDuration(value, out var duration);
			RemainingDurationBase = duration;
		}
	}

	[ClientCallableProperty]
	public double RemainingOvertimeCost
	{
		get
		{
			if (!TaskRow.IsTASK_REM_OVT_COSTNull())
			{
				return TaskRow.TASK_REM_OVT_COST;
			}
			return 0.0;
		}
	}

	protected IWork RemainingOvertimeWorkBase
	{
		get
		{
			if (TaskRow.IsTASK_REM_OVT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = TaskRow.TASK_REM_OVT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RemainingOvertimeWorkTimeSpan
	{
		get
		{
			IWork remainingOvertimeWorkBase = RemainingOvertimeWorkBase;
			if (remainingOvertimeWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * remainingOvertimeWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RemainingOvertimeWorkMilliseconds
	{
		get
		{
			TimeSpan remainingOvertimeWorkTimeSpan = RemainingOvertimeWorkTimeSpan;
			if (remainingOvertimeWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)remainingOvertimeWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string RemainingOvertimeWork => FormatWork(RemainingOvertimeWorkBase);

	protected IWork RemainingWorkBase
	{
		get
		{
			if (TaskRow.IsTASK_REM_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = TaskRow.TASK_REM_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RemainingWorkTimeSpan
	{
		get
		{
			IWork remainingWorkBase = RemainingWorkBase;
			if (remainingWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * remainingWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RemainingWorkMilliseconds
	{
		get
		{
			TimeSpan remainingWorkTimeSpan = RemainingWorkTimeSpan;
			if (remainingWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)remainingWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string RemainingWork => FormatWork(RemainingWorkBase);

	[ClientCallableProperty]
	public DateTime Resume
	{
		get
		{
			if (!TaskRow.IsTASK_RESUME_DATENull())
			{
				return TaskRow.TASK_RESUME_DATE;
			}
			return default(DateTime);
		}
	}

	protected IDuration ScheduledDurationBase
	{
		get
		{
			if (TaskRow.IsTASK_SCHED_DURNull())
			{
				return null;
			}
			DurationFormatType format = (TaskRow.IsTASK_SCHED_DUR_FMTNull() ? DurationFormatType.ElapsedDays : ((DurationFormatType)TaskRow.TASK_SCHED_DUR_FMT));
			return DurationConverter.CreateDuration(TaskRow.TASK_SCHED_DUR, format);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ScheduledDurationTimeSpan
	{
		get
		{
			IDuration scheduledDurationBase = ScheduledDurationBase;
			if (scheduledDurationBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * scheduledDurationBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ScheduledDurationMilliseconds
	{
		get
		{
			TimeSpan scheduledDurationTimeSpan = ScheduledDurationTimeSpan;
			if (scheduledDurationTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)scheduledDurationTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string ScheduledDuration => FormatDuration(ScheduledDurationBase);

	[ClientCallableProperty]
	public DateTime ScheduledFinish
	{
		get
		{
			if (!TaskRow.IsTASK_SCHED_FINISHNull())
			{
				return TaskRow.TASK_SCHED_FINISH;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime ScheduledStart
	{
		get
		{
			if (!TaskRow.IsTASK_SCHED_STARTNull())
			{
				return TaskRow.TASK_SCHED_START;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public double SchedulePerformanceIndex
	{
		get
		{
			if (!TaskRow.IsTASK_SPINull())
			{
				return TaskRow.TASK_SPI;
			}
			return 0.0;
		}
	}

	protected IDuration StartSlackBase
	{
		get
		{
			if (TaskRow.IsTASK_START_SLACKNull())
			{
				return null;
			}
			return CreateDuration(TaskRow.TASK_START_SLACK, clearEstimated: true);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan StartSlackTimeSpan
	{
		get
		{
			IDuration startSlackBase = StartSlackBase;
			if (startSlackBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * startSlackBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int StartSlackMilliseconds
	{
		get
		{
			TimeSpan startSlackTimeSpan = StartSlackTimeSpan;
			if (startSlackTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)startSlackTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string StartSlack => FormatDuration(StartSlackBase);

	protected IDuration StartVarianceBase
	{
		get
		{
			if (TaskRow.IsTASK_START_VARNull())
			{
				return null;
			}
			return CreateDuration(TaskRow.TASK_START_VAR, clearEstimated: true);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan StartVarianceTimeSpan
	{
		get
		{
			IDuration startVarianceBase = StartVarianceBase;
			if (startVarianceBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * startVarianceBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int StartVarianceMilliseconds
	{
		get
		{
			TimeSpan startVarianceTimeSpan = StartVarianceTimeSpan;
			if (startVarianceTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)startVarianceTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string StartVariance => FormatDuration(StartVarianceBase);

	[ClientCallableProperty]
	public DateTime Stop
	{
		get
		{
			if (!TaskRow.IsTASK_STOP_DATENull())
			{
				return TaskRow.TASK_STOP_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public double ScheduleCostVariance
	{
		get
		{
			if (!TaskRow.IsTASK_SVNull())
			{
				return TaskRow.TASK_SV;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double ToCompletePerformanceIndex
	{
		get
		{
			if (!TaskRow.IsTASK_TCPINull())
			{
				return TaskRow.TASK_TCPI;
			}
			return 0.0;
		}
	}

	protected IDuration TotalSlackBase
	{
		get
		{
			if (TaskRow.IsTASK_TOTAL_SLACKNull())
			{
				return null;
			}
			return CreateDuration(TaskRow.TASK_TOTAL_SLACK, clearEstimated: true);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan TotalSlackTimeSpan
	{
		get
		{
			IDuration totalSlackBase = TotalSlackBase;
			if (totalSlackBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * totalSlackBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int TotalSlackMilliseconds
	{
		get
		{
			TimeSpan totalSlackTimeSpan = TotalSlackTimeSpan;
			if (totalSlackTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)totalSlackTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string TotalSlack => FormatDuration(TotalSlackBase);

	protected TaskType TaskTypeImpl
	{
		get
		{
			if (TaskRow.IsTASK_TYPENull())
			{
				return (TaskType)0;
			}
			return (TaskType)TaskRow.TASK_TYPE;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected I4, but got Unknown
			if ((int)value == 0)
			{
				TaskRow.SetTASK_TYPENull();
			}
			else
			{
				TaskRow.TASK_TYPE = (int)value;
			}
		}
	}

	[ClientCallableProperty]
	public double CostVarianceAtCompletion
	{
		get
		{
			if (!TaskRow.IsTASK_VACNull())
			{
				return TaskRow.TASK_VAC;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public string WorkBreakdownStructure
	{
		get
		{
			if (!TaskRow.IsTASK_WBSNull())
			{
				return TaskRow.TASK_WBS;
			}
			return null;
		}
	}

	protected IWork WorkBase
	{
		get
		{
			if (TaskRow.IsTASK_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = TaskRow.TASK_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				TaskRow.SetTASK_WORKNull();
			}
			else
			{
				TaskRow.TASK_WORK = value.Value;
			}
		}
	}

	protected TimeSpan WorkTimeSpanImpl
	{
		get
		{
			IWork workBase = WorkBase;
			if (workBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * workBase.Value);
		}
		set
		{
			IWork workBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				workBase = work;
			}
			WorkBase = workBase;
		}
	}

	protected int WorkMillisecondsImpl
	{
		get
		{
			return (int)WorkTimeSpanImpl.TotalMilliseconds;
		}
		set
		{
			WorkTimeSpanImpl = new TimeSpan(0, 0, 0, 0, value);
		}
	}

	protected string WorkImpl
	{
		get
		{
			return FormatWork(WorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			WorkBase = work;
		}
	}

	protected IWork WorkVarianceBase
	{
		get
		{
			if (TaskRow.IsTASK_WORK_VARNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = TaskRow.TASK_WORK_VAR;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan WorkVarianceTimeSpan
	{
		get
		{
			IWork workVarianceBase = WorkVarianceBase;
			if (workVarianceBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * workVarianceBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int WorkVarianceMilliseconds
	{
		get
		{
			TimeSpan workVarianceTimeSpan = WorkVarianceTimeSpan;
			if (workVarianceTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)workVarianceTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string WorkVariance => FormatWork(WorkVarianceBase);

	[ClientCallableProperty]
	public int ScheduleVariancePercentage
	{
		get
		{
			if (!TaskRow.IsTaskSVPNull())
			{
				return TaskRow.TaskSVP;
			}
			return 0;
		}
	}

	[ClientCallableProperty]
	public double BaselineCost
	{
		get
		{
			if (!TaskRow.IsTB_COSTNull())
			{
				return TaskRow.TB_COST;
			}
			return 0.0;
		}
	}

	protected IDuration BaselineDurationBase
	{
		get
		{
			if (TaskRow.IsTB_DURNull())
			{
				return null;
			}
			DurationFormatType format = (DurationFormatType)(TaskRow.IsTB_DUR_FMTNull() ? 8 : TaskRow.TB_DUR_FMT);
			return DurationConverter.CreateDuration(TaskRow.TB_DUR, format);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan BaselineDurationTimeSpan
	{
		get
		{
			IDuration baselineDurationBase = BaselineDurationBase;
			if (baselineDurationBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * baselineDurationBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int BaselineDurationMilliseconds
	{
		get
		{
			TimeSpan baselineDurationTimeSpan = BaselineDurationTimeSpan;
			if (baselineDurationTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)baselineDurationTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string BaselineDuration => FormatDuration(BaselineDurationBase);

	[ClientCallableProperty]
	public DateTime BaselineFinish
	{
		get
		{
			if (!TaskRow.IsTB_FINISHNull())
			{
				return TaskRow.TB_FINISH;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime BaselineStart
	{
		get
		{
			if (!TaskRow.IsTB_STARTNull())
			{
				return TaskRow.TB_START;
			}
			return default(DateTime);
		}
	}

	protected IWork BaselineWorkBase
	{
		get
		{
			if (TaskRow.IsTB_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = TaskRow.TB_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan BaselineWorkTimeSpan
	{
		get
		{
			IWork baselineWorkBase = BaselineWorkBase;
			if (baselineWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * baselineWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int BaselineWorkMilliseconds
	{
		get
		{
			TimeSpan baselineWorkTimeSpan = BaselineWorkTimeSpan;
			if (baselineWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)baselineWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string BaselineWork => FormatWork(BaselineWorkBase);

	[ClientCallableProperty]
	public bool IgnoreResourceCalendar
	{
		get
		{
			if (!TaskRow.IsTASK_IGNORES_RES_CALNull())
			{
				return TaskRow.TASK_IGNORES_RES_CAL;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public double CurrentCostVariance
	{
		get
		{
			if (!TaskRow.IsTASK_CVNull())
			{
				return TaskRow.TASK_CV;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public bool IsDurationEstimate
	{
		get
		{
			if (!TaskRow.IsTASK_DUR_IS_ESTNull())
			{
				return TaskRow.TASK_DUR_IS_EST;
			}
			return false;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	protected Task()
		: this(null, null)
	{
	}

	internal Task(IDraftProject testHookDraftProject, TextConverter overrideConverter)
		: base(overrideConverter)
	{
		this.testHookDraftProject = testHookDraftProject;
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { Collection.UrlPath, base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_customFieldsProvider = new Lazy<TaskCustomFieldProvider>(() => new TaskCustomFieldProvider(base.ClientId, Collection.ProjectEntity.Id, ProjectData, this is DraftTask));
	}

	internal IDraftProject GetDraftProject()
	{
		if (testHookDraftProject != null)
		{
			return testHookDraftProject;
		}
		return (DraftProject)Collection.ProjectEntity;
	}

	protected override void ConfigureConverter(TextConverter converter)
	{
		base.ConfigureConverter(converter);
		Collection.ProjectEntity.OverrideCurrency(converter);
	}

	private string ConvertDateToString(DateTime date)
	{
		return base.Converter.Date.ToString(date);
	}

	public object GetCustomFieldValue(string fieldName)
	{
		object result = null;
		if (CustomField.TryParseName(fieldName, out var id) || LocalCustomField.TryParseName(fieldName, out id))
		{
			result = GetCustomFieldById(id);
		}
		return result;
	}

	public object GetCustomFieldById(Guid fieldId)
	{
		return _customFieldsProvider.Value[fieldId]?.Value;
	}
}
