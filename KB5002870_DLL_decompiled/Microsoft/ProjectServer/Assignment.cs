using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "AACED30F-E1E9-484F-B262-AE4E62B3359A")]
public abstract class Assignment : PJClientCallable
{
	internal Lazy<AssignmentCustomFieldProvider> _customFieldsProvider;

	private Lazy<Uri> _urlPath;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(53)
	{
		{ "ASSN_UNITS", "ResourceCapacity" },
		{ "ASSN_BOOKING_TYPE", "DefaultBookingType" },
		{ "ASSN_RES_TYPE", "IsWorkResource" },
		{ "AB_COST", "BaselineCost" },
		{ "AB_COST_PER_USE", "BaselineCostPerUse" },
		{ "AB_FINISH", "BaselineFinish" },
		{ "AB_START", "BaselineStart" },
		{ "AB_WORK", "BaselineWork" },
		{ "ASSN_ACT_COST", "ActualCost" },
		{ "ASSN_ACT_FINISH", "ActualFinish" },
		{ "ASSN_ACT_OVT_COST", "ActualOvertimeCost" },
		{ "ASSN_ACT_OVT_WORK", "ActualOvertimeWork" },
		{ "ASSN_ACT_START", "ActualStart" },
		{ "ASSN_ACT_WORK", "ActualWork" },
		{ "ASSN_ACWP", "ActualCostWorkPerformed" },
		{ "ASSN_BCWP", "BudgetedCostWorkPerformed" },
		{ "ASSN_BCWS", "BudgetedCostWorkScheduled" },
		{ "ASSN_BUDGET_COST", "BudgetedCost" },
		{ "ASSN_BUDGET_WORK", "BudgetedWork" },
		{ "ASSN_COST", "Cost" },
		{ "ASSN_COST_RATE_TABLE", "CostRateTable" },
		{ "ASSN_COST_VAR", "CostVariance" },
		{ "ASSN_CV", "CurrentCostVariance" },
		{ "ASSN_DELAY", "Delay" },
		{ "ASSN_FINISH_DATE", "Finish" },
		{ "ASSN_FINISH_VAR", "FinishVariance" },
		{ "ASSN_IS_CONFIRMED", "IsConfirmed" },
		{ "ASSN_IS_OVERALLOCATED", "IsOverAllocated" },
		{ "ASSN_IS_PUBLISHED", "IsPublished" },
		{ "ASSN_LEVELING_DELAY", "LevelingDelay" },
		{ "ASSN_NOTES", "Notes" },
		{ "ASSN_OVT_COST", "OvertimeCost" },
		{ "ASSN_OVT_WORK", "OvertimeWork" },
		{ "ASSN_PCT_WORK_COMPLETE", "PercentWorkComplete" },
		{ "ASSN_REG_WORK", "RegularWork" },
		{ "ASSN_REM_COST", "RemainingCost" },
		{ "ASSN_REM_OVT_COST", "RemainingOvertimeCost" },
		{ "ASSN_REM_OVT_WORK", "RemainingOvertimeWork" },
		{ "ASSN_REM_WORK", "RemainingWork" },
		{ "ASSN_RESPONSE_PENDING", "IsResponsePending" },
		{ "ASSN_RESUME_DATE", "Resume" },
		{ "ASSN_START_DATE", "Start" },
		{ "ASSN_START_VAR", "StartVariance" },
		{ "ASSN_STOP_DATE", "Stop" },
		{ "ASSN_SV", "ScheduleCostVariance" },
		{ "ASSN_UPDATE_NEEDED", "IsUpdateNeeded" },
		{ "ASSN_VAC", "CostVarianceAtCompletion" },
		{ "ASSN_WORK", "Work" },
		{ "ASSN_WORK_VAR", "WorkVariance" },
		{ "CREATED_DATE", "Created" },
		{ "MOD_DATE", "Modified" },
		{ "WASSN_LOCKDOWN_BY_MANAGER", "IsLockedByManager" },
		{ "ASSN_WORK_CONTOUR", "WorkContourType" }
	});

	internal AssignmentCollection Collection { get; set; }

	internal ProjectDataSet ProjectData { get; set; }

	internal ProjectDataSet.AssignmentRow AssignmentRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(Collection.ProjectEntity.Id, base.ClientId);

	internal string ObjectVersion => Collection.ProjectEntity.ObjectVersion;

	internal bool IsProjectSummaryTaskAssignment
	{
		get
		{
			ProjectDataSet.TaskRow taskRow = ProjectData.Task.FindByTASK_UIDPROJ_UID(AssignmentRow.TASK_UID, AssignmentRow.PROJ_UID);
			if (taskRow != null && !taskRow.IsTASK_PARENT_UIDNull())
			{
				return taskRow.TASK_UID == taskRow.TASK_PARENT_UID;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	protected SPUser OwnerImpl
	{
		get
		{
			SPUser result = null;
			if (!AssignmentRow.IsRES_UID_OWNERNull())
			{
				UsersCollection.Instance.GetSPUserByResourceUid(AssignmentRow.RES_UID_OWNER);
			}
			return result;
		}
		set
		{
			EnterpriseResource byUser = EnterpriseResourceCollection.Instance.GetByUser(value);
			if (byUser == null)
			{
				AssignmentRow.SetRES_UID_OWNERNull();
			}
			else
			{
				AssignmentRow.RES_UID_OWNER = byUser.Id;
			}
		}
	}

	protected double ResourceCapacityImpl
	{
		get
		{
			if (!AssignmentRow.IsASSN_UNITSNull())
			{
				return AssignmentRow.ASSN_UNITS / 10000.0;
			}
			return 1.0;
		}
		set
		{
			AssignmentRow.ASSN_UNITS = value * 10000.0;
		}
	}

	protected BookingType DefaultBookingTypeImpl
	{
		get
		{
			if (!AssignmentRow.IsASSN_BOOKING_TYPENull())
			{
				return EnumConverter.ToEnumValue<BookingType>(AssignmentRow.ASSN_BOOKING_TYPE);
			}
			return BookingType.NotSpecified;
		}
	}

	protected bool IsWorkResourceImpl
	{
		get
		{
			if (!AssignmentRow.IsASSN_RES_TYPENull())
			{
				return AssignmentRow.ASSN_RES_TYPE;
			}
			return false;
		}
	}

	public string[] CustomFieldNames => _customFieldsProvider.Value.FieldNames.ToArray();

	[ClientCallableProperty]
	public CustomFieldCollection CustomFields => _customFieldsProvider.Value.FieldCollection;

	[ClientCallableProperty]
	public double BaselineCost
	{
		get
		{
			if (!AssignmentRow.IsAB_COSTNull())
			{
				return AssignmentRow.AB_COST;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double BaselineCostPerUse
	{
		get
		{
			if (!AssignmentRow.IsAB_COST_PER_USENull())
			{
				return AssignmentRow.AB_COST_PER_USE;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public DateTime BaselineFinish
	{
		get
		{
			if (!AssignmentRow.IsAB_FINISHNull())
			{
				return AssignmentRow.AB_FINISH;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime BaselineStart
	{
		get
		{
			if (!AssignmentRow.IsAB_STARTNull())
			{
				return AssignmentRow.AB_START;
			}
			return default(DateTime);
		}
	}

	protected IWork BaselineWorkBase
	{
		get
		{
			if (AssignmentRow.IsAB_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = AssignmentRow.AB_WORK;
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

	protected double ActualCostImpl
	{
		get
		{
			if (!AssignmentRow.IsASSN_ACT_COSTNull())
			{
				return AssignmentRow.ASSN_ACT_COST;
			}
			return 0.0;
		}
		set
		{
			AssignmentRow.ASSN_ACT_COST = value;
		}
	}

	protected DateTime ActualFinishImpl
	{
		get
		{
			if (!AssignmentRow.IsASSN_ACT_FINISHNull())
			{
				return AssignmentRow.ASSN_ACT_FINISH;
			}
			return default(DateTime);
		}
		set
		{
			AssignmentRow.ASSN_ACT_FINISH = value;
		}
	}

	[ClientCallableProperty]
	public double ActualOvertimeCost
	{
		get
		{
			if (!AssignmentRow.IsASSN_ACT_OVT_COSTNull())
			{
				return AssignmentRow.ASSN_ACT_OVT_COST;
			}
			return 0.0;
		}
	}

	protected IWork ActualOvertimeWorkBase
	{
		get
		{
			if (AssignmentRow.IsASSN_ACT_OVT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = AssignmentRow.ASSN_ACT_OVT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_ACT_OVT_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_ACT_OVT_WORK = value.Value;
			}
		}
	}

	protected TimeSpan ActualOvertimeWorkTimeSpanImpl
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
		set
		{
			IWork actualOvertimeWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				actualOvertimeWorkBase = work;
			}
			ActualOvertimeWorkBase = actualOvertimeWorkBase;
		}
	}

	protected int ActualOvertimeWorkMillisecondsImpl
	{
		get
		{
			return (int)ActualOvertimeWorkTimeSpanImpl.TotalMilliseconds;
		}
		set
		{
			ActualOvertimeWorkTimeSpanImpl = new TimeSpan(0, 0, 0, 0, value);
		}
	}

	protected string ActualOvertimeWorkImpl
	{
		get
		{
			return FormatWork(ActualOvertimeWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			ActualOvertimeWorkBase = work;
		}
	}

	protected DateTime ActualStartImpl
	{
		get
		{
			if (!AssignmentRow.IsASSN_ACT_STARTNull())
			{
				return AssignmentRow.ASSN_ACT_START;
			}
			return default(DateTime);
		}
		set
		{
			AssignmentRow.ASSN_ACT_START = value;
		}
	}

	protected IWork ActualWorkBase
	{
		get
		{
			if (AssignmentRow.IsASSN_ACT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = AssignmentRow.ASSN_ACT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_ACT_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_ACT_WORK = value.Value;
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
			if (!AssignmentRow.IsASSN_ACWPNull())
			{
				return AssignmentRow.ASSN_ACWP;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double BudgetedCostWorkPerformed
	{
		get
		{
			if (!AssignmentRow.IsASSN_BCWPNull())
			{
				return AssignmentRow.ASSN_BCWP;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double BudgetedCostWorkScheduled
	{
		get
		{
			if (!AssignmentRow.IsASSN_BCWSNull())
			{
				return AssignmentRow.ASSN_BCWS;
			}
			return 0.0;
		}
	}

	protected double BudgetedCostImpl
	{
		get
		{
			if (!AssignmentRow.IsASSN_BUDGET_COSTNull())
			{
				return AssignmentRow.ASSN_BUDGET_COST;
			}
			return 0.0;
		}
		set
		{
			AssignmentRow.ASSN_BUDGET_COST = value;
		}
	}

	protected IWork BudgetedWorkBase
	{
		get
		{
			if (AssignmentRow.IsASSN_BUDGET_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = AssignmentRow.ASSN_BUDGET_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_BUDGET_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_BUDGET_WORK = value.Value;
			}
		}
	}

	protected TimeSpan BudgetedWorkTimeSpanImpl
	{
		get
		{
			IWork budgetedWorkBase = BudgetedWorkBase;
			if (budgetedWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * budgetedWorkBase.Value);
		}
		set
		{
			IWork budgetedWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				budgetedWorkBase = work;
			}
			BudgetedWorkBase = budgetedWorkBase;
		}
	}

	protected int BudgetedWorkMillisecondsImpl
	{
		get
		{
			return (int)BudgetedWorkTimeSpanImpl.TotalMilliseconds;
		}
		set
		{
			BudgetedWorkTimeSpanImpl = new TimeSpan(0, 0, 0, 0, value);
		}
	}

	protected string BudgetedWorkImpl
	{
		get
		{
			return FormatWork(BudgetedWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			BudgetedWorkBase = work;
		}
	}

	protected double CostImpl
	{
		get
		{
			if (!AssignmentRow.IsASSN_COSTNull())
			{
				return AssignmentRow.ASSN_COST;
			}
			return 0.0;
		}
		set
		{
			AssignmentRow.ASSN_COST = value;
		}
	}

	protected CostRateTableName CostRateTableImpl
	{
		get
		{
			if (!AssignmentRow.IsASSN_COST_RATE_TABLENull())
			{
				return (CostRateTableName)AssignmentRow.ASSN_COST_RATE_TABLE;
			}
			return CostRateTableName.A;
		}
		set
		{
			if (value == CostRateTableName.A)
			{
				AssignmentRow.SetASSN_COST_RATE_TABLENull();
			}
			else
			{
				AssignmentRow.ASSN_COST_RATE_TABLE = (int)value;
			}
		}
	}

	[ClientCallableProperty]
	public double CostVariance
	{
		get
		{
			if (!AssignmentRow.IsASSN_COST_VARNull())
			{
				return AssignmentRow.ASSN_COST_VAR;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double CurrentCostVariance
	{
		get
		{
			if (!AssignmentRow.IsASSN_CVNull())
			{
				return AssignmentRow.ASSN_CV;
			}
			return 0.0;
		}
	}

	protected IDuration DelayBase
	{
		get
		{
			if (AssignmentRow.IsASSN_DELAYNull())
			{
				return null;
			}
			DurationFormatType format = (AssignmentRow.IsASSN_DELAY_FMTNull() ? DurFmt : ((DurationFormatType)AssignmentRow.ASSN_DELAY_FMT));
			return DurationConverter.CreateDuration(AssignmentRow.ASSN_DELAY, format);
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_DELAYNull();
				return;
			}
			AssignmentRow.ASSN_DELAY = value.Value;
			AssignmentRow.ASSN_DELAY_FMT = (short)value.Format;
		}
	}

	protected TimeSpan DelayTimeSpanImpl
	{
		get
		{
			IDuration delayBase = DelayBase;
			if (delayBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * delayBase.Value);
		}
		set
		{
			IDuration duration = null;
			if (value != default(TimeSpan))
			{
				int value2 = (int)(value.TotalSeconds / 6.0);
				duration = DelayBase;
				if (duration == null)
				{
					DurationFormatType format = (AssignmentRow.IsASSN_DELAY_FMTNull() ? DurFmt : ((DurationFormatType)AssignmentRow.ASSN_DELAY_FMT));
					duration = DurationConverter.CreateDuration(value2, format);
				}
				else
				{
					duration.Value = value2;
				}
			}
			DelayBase = duration;
		}
	}

	protected int DelayMillisecondsImpl
	{
		get
		{
			return (int)DelayTimeSpanImpl.TotalMilliseconds;
		}
		set
		{
			DelayTimeSpanImpl = new TimeSpan(0, 0, 0, 0, value);
		}
	}

	protected string DelayImpl
	{
		get
		{
			return FormatDuration(DelayBase);
		}
		set
		{
			TryParseDuration(value, out var duration);
			DelayBase = duration;
		}
	}

	[ClientCallableProperty]
	public DateTime Finish
	{
		get
		{
			if (!AssignmentRow.IsASSN_FINISH_DATENull())
			{
				return AssignmentRow.ASSN_FINISH_DATE;
			}
			return default(DateTime);
		}
	}

	protected IDuration FinishVarianceBase
	{
		get
		{
			if (AssignmentRow.IsASSN_FINISH_VARNull())
			{
				return null;
			}
			return CreateDuration(AssignmentRow.ASSN_FINISH_VAR, clearEstimated: true);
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

	[ClientCallableProperty]
	public bool IsConfirmed
	{
		get
		{
			if (!AssignmentRow.IsASSN_IS_CONFIRMEDNull())
			{
				return AssignmentRow.ASSN_IS_CONFIRMED;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool IsOverAllocated
	{
		get
		{
			if (!AssignmentRow.IsASSN_IS_OVERALLOCATEDNull())
			{
				return AssignmentRow.ASSN_IS_OVERALLOCATED;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool IsPublished
	{
		get
		{
			if (!AssignmentRow.IsASSN_IS_PUBLISHEDNull())
			{
				return AssignmentRow.ASSN_IS_PUBLISHED;
			}
			return false;
		}
	}

	protected IDuration LevelingDelayBase
	{
		get
		{
			if (AssignmentRow.IsASSN_LEVELING_DELAYNull())
			{
				return null;
			}
			return CreateDuration(AssignmentRow.ASSN_LEVELING_DELAY, clearEstimated: true);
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

	[ClientCallableProperty]
	public string Notes
	{
		get
		{
			if (!AssignmentRow.IsASSN_NOTESNull())
			{
				return AssignmentRow.ASSN_NOTES;
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public double OvertimeCost
	{
		get
		{
			if (!AssignmentRow.IsASSN_OVT_COSTNull())
			{
				return AssignmentRow.ASSN_OVT_COST;
			}
			return 0.0;
		}
	}

	protected IWork OvertimeWorkBase
	{
		get
		{
			if (AssignmentRow.IsASSN_OVT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = AssignmentRow.ASSN_OVT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_OVT_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_OVT_WORK = value.Value;
			}
		}
	}

	protected TimeSpan OvertimeWorkTimeSpanImpl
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
		set
		{
			IWork overtimeWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				overtimeWorkBase = work;
			}
			OvertimeWorkBase = overtimeWorkBase;
		}
	}

	protected int OvertimeWorkMillisecondsImpl
	{
		get
		{
			return (int)OvertimeWorkTimeSpanImpl.TotalMilliseconds;
		}
		set
		{
			OvertimeWorkTimeSpanImpl = new TimeSpan(0, 0, 0, 0, value);
		}
	}

	protected string OvertimeWorkImpl
	{
		get
		{
			return FormatWork(OvertimeWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			OvertimeWorkBase = work;
		}
	}

	protected int PercentWorkCompleteImpl
	{
		get
		{
			if (!AssignmentRow.IsASSN_PCT_WORK_COMPLETENull())
			{
				return AssignmentRow.ASSN_PCT_WORK_COMPLETE;
			}
			return 0;
		}
		set
		{
			AssignmentRow.ASSN_PCT_WORK_COMPLETE = value;
		}
	}

	protected IWork RegularWorkBase
	{
		get
		{
			if (AssignmentRow.IsASSN_REG_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = AssignmentRow.ASSN_REG_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_REG_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_REG_WORK = value.Value;
			}
		}
	}

	protected TimeSpan RegularWorkTimeSpanImpl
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
		set
		{
			IWork regularWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				regularWorkBase = work;
			}
			RegularWorkBase = regularWorkBase;
		}
	}

	protected int RegularWorkMillisecondsImpl
	{
		get
		{
			return (int)RegularWorkTimeSpanImpl.TotalMilliseconds;
		}
		set
		{
			RegularWorkTimeSpanImpl = new TimeSpan(0, 0, 0, 0, value);
		}
	}

	protected string RegularWorkImpl
	{
		get
		{
			return FormatWork(RegularWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			RegularWorkBase = work;
		}
	}

	[ClientCallableProperty]
	public double RemainingCost
	{
		get
		{
			if (!AssignmentRow.IsASSN_REM_COSTNull())
			{
				return AssignmentRow.ASSN_REM_COST;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public double RemainingOvertimeCost
	{
		get
		{
			if (!AssignmentRow.IsASSN_REM_OVT_COSTNull())
			{
				return AssignmentRow.ASSN_REM_OVT_COST;
			}
			return 0.0;
		}
	}

	protected IWork RemainingOvertimeWorkBase
	{
		get
		{
			if (AssignmentRow.IsASSN_REM_OVT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = AssignmentRow.ASSN_REM_OVT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_REM_OVT_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_REM_OVT_WORK = value.Value;
			}
		}
	}

	protected TimeSpan RemainingOvertimeWorkTimeSpanImpl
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
		set
		{
			IWork remainingOvertimeWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				remainingOvertimeWorkBase = work;
			}
			RemainingOvertimeWorkBase = remainingOvertimeWorkBase;
		}
	}

	protected int RemainingOvertimeWorkMillisecondsImpl
	{
		get
		{
			return (int)RemainingOvertimeWorkTimeSpanImpl.TotalMilliseconds;
		}
		set
		{
			RemainingOvertimeWorkTimeSpanImpl = new TimeSpan(0, 0, 0, 0, value);
		}
	}

	protected string RemainingOvertimeWorkImpl
	{
		get
		{
			return FormatWork(RemainingOvertimeWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			RemainingOvertimeWorkBase = work;
		}
	}

	protected IWork RemainingWorkBase
	{
		get
		{
			if (AssignmentRow.IsASSN_REM_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = AssignmentRow.ASSN_REM_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_REM_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_REM_WORK = value.Value;
			}
		}
	}

	protected TimeSpan RemainingWorkTimeSpanImpl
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
		set
		{
			IWork remainingWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				remainingWorkBase = work;
			}
			RemainingWorkBase = remainingWorkBase;
		}
	}

	protected int RemainingWorkMillisecondsImpl
	{
		get
		{
			return (int)RemainingWorkTimeSpanImpl.TotalMilliseconds;
		}
		set
		{
			RemainingWorkTimeSpanImpl = new TimeSpan(0, 0, 0, 0, value);
		}
	}

	protected string RemainingWorkImpl
	{
		get
		{
			return FormatWork(RemainingWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			RemainingWorkBase = work;
		}
	}

	[ClientCallableProperty]
	public bool IsResponsePending
	{
		get
		{
			if (!AssignmentRow.IsASSN_RESPONSE_PENDINGNull())
			{
				return AssignmentRow.ASSN_RESPONSE_PENDING;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public DateTime Resume
	{
		get
		{
			if (!AssignmentRow.IsASSN_RESUME_DATENull())
			{
				return AssignmentRow.ASSN_RESUME_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime Start
	{
		get
		{
			if (!AssignmentRow.IsASSN_START_DATENull())
			{
				return AssignmentRow.ASSN_START_DATE;
			}
			return default(DateTime);
		}
	}

	protected IDuration StartVarianceBase
	{
		get
		{
			if (AssignmentRow.IsASSN_START_VARNull())
			{
				return null;
			}
			return CreateDuration(AssignmentRow.ASSN_START_VAR, clearEstimated: true);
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
			if (!AssignmentRow.IsASSN_STOP_DATENull())
			{
				return AssignmentRow.ASSN_STOP_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public double ScheduleCostVariance
	{
		get
		{
			if (!AssignmentRow.IsASSN_SVNull())
			{
				return AssignmentRow.ASSN_SV;
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public bool IsUpdateNeeded
	{
		get
		{
			if (!AssignmentRow.IsASSN_UPDATE_NEEDEDNull())
			{
				return AssignmentRow.ASSN_UPDATE_NEEDED;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public double CostVarianceAtCompletion
	{
		get
		{
			if (!AssignmentRow.IsASSN_VACNull())
			{
				return AssignmentRow.ASSN_VAC;
			}
			return 0.0;
		}
	}

	protected IWork WorkBase
	{
		get
		{
			if (AssignmentRow.IsASSN_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = AssignmentRow.ASSN_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_WORK = value.Value;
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
			if (AssignmentRow.IsASSN_WORK_VARNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = AssignmentRow.ASSN_WORK_VAR;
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
	public DateTime Created
	{
		get
		{
			if (!AssignmentRow.IsCREATED_DATENull())
			{
				return AssignmentRow.CREATED_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime Modified
	{
		get
		{
			if (!AssignmentRow.IsMOD_DATENull())
			{
				return AssignmentRow.MOD_DATE;
			}
			return default(DateTime);
		}
	}

	protected bool IsLockedByManagerImpl
	{
		get
		{
			return AssignmentRow.WASSN_LOCKDOWN_BY_MANAGER;
		}
		set
		{
			AssignmentRow.WASSN_LOCKDOWN_BY_MANAGER = value;
		}
	}

	[ClientCallableProperty]
	public Microsoft.Office.Project.Server.Library.Assignment.WorkContourType WorkContourType
	{
		get
		{
			if (!AssignmentRow.IsASSN_WORK_CONTOURNull())
			{
				return (Microsoft.Office.Project.Server.Library.Assignment.WorkContourType)AssignmentRow.ASSN_WORK_CONTOUR;
			}
			return Microsoft.Office.Project.Server.Library.Assignment.WorkContourType.Flat;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	protected Assignment()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { Collection.UrlPath, base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_customFieldsProvider = new Lazy<AssignmentCustomFieldProvider>(() => new AssignmentCustomFieldProvider(base.ClientId, Collection.ProjectEntity.Id, ProjectData, this is DraftAssignment));
	}

	protected override void ConfigureConverter(TextConverter converter)
	{
		base.ConfigureConverter(converter);
		Collection.ProjectEntity.OverrideCurrency(converter);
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
