using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class TaskRow : TaskExternalData, ITask, ICloneable, ITaskData, ICustomFieldData
{
	[NonSerialized]
	private Baseline[] _baselines;

	[NonSerialized]
	private TaskBaseline[] _taskBaselines;

	private double _costRegular;

	private SchedulingDataAccess _data;

	private short _durFormat;

	private bool _fAssnRollup;

	private bool _fCostIsValid;

	private bool _fIsMarked;

	private bool _fNewTask;

	private short _outlineLevel;

	private string _outlineNumber;

	private int _displayId;

	private bool _fMilestone;

	private bool _fNull;

	private bool _fSubProj;

	private bool _fSummary;

	private Int64ContourEx _hawdtb;

	private Int64ContourEx _hwdtb;

	private string _name;

	private int _rowColor;

	private double _phyPctComplete;

	private RelTime _previousDuration;

	private AbsDateTime _previousStart;

	private AbsDateTime _previousFinish;

	private int _previousPercentComplete;

	private AbsDateTime _previousCompleteThrough;

	[NonSerialized]
	private ProjectRow _project;

	private ByteArray _publishedNotes;

	private Guid _savedTaskID;

	private int _winprojUniqueId;

	private string _wbs;

	private string _freeformStartString;

	private string _freeformFinishString;

	private string _freeformDurationString;

	private short _durFreeformFormat;

	private Guid _mgrGuid;

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double BaselineCost => GetBaselineCost(0);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public RelTime BaselineDuration => GetBaselineDuration(0);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime BaselineFinish => GetBaselineFinish(0);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double BaselineFixedCost => GetBaselineFixedCost(0);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public Accrual BaselineFixedCostAccrual => GetBaselineFixedCostAccrual(0);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime BaselineStart => GetBaselineStart(0);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double BaselineWork => GetBaselineWork(0);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double BaselineBudgetWork => GetBaselineBudgetWork(0);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double BaselineBudgetCost => GetBaselineBudgetCost(0);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime BaselineCommitmentStart => GetBaselineCommitmentStart(0);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime BaselineCommitmentFinish => GetBaselineCommitmentFinish(0);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline1Cost => GetBaselineCost(1);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public RelTime Baseline1Duration => GetBaselineDuration(1);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline1Finish => GetBaselineFinish(1);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline1FixedCost => GetBaselineFixedCost(1);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public Accrual Baseline1FixedCostAccrual => GetBaselineFixedCostAccrual(1);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline1Start => GetBaselineStart(1);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline1Work => GetBaselineWork(1);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline1BudgetWork => GetBaselineBudgetWork(1);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline1BudgetCost => GetBaselineBudgetCost(1);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline1CommitmentStart => GetBaselineCommitmentStart(1);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline1CommitmentFinish => GetBaselineCommitmentFinish(1);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline2Cost => GetBaselineCost(2);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public RelTime Baseline2Duration => GetBaselineDuration(2);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline2Finish => GetBaselineFinish(2);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline2FixedCost => GetBaselineFixedCost(2);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public Accrual Baseline2FixedCostAccrual => GetBaselineFixedCostAccrual(2);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline2Start => GetBaselineStart(2);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline2Work => GetBaselineWork(2);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline2BudgetWork => GetBaselineBudgetWork(2);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline2BudgetCost => GetBaselineBudgetCost(2);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline2CommitmentStart => GetBaselineCommitmentStart(2);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline2CommitmentFinish => GetBaselineCommitmentFinish(2);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline3Cost => GetBaselineCost(3);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public RelTime Baseline3Duration => GetBaselineDuration(3);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline3Finish => GetBaselineFinish(3);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline3FixedCost => GetBaselineFixedCost(3);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public Accrual Baseline3FixedCostAccrual => GetBaselineFixedCostAccrual(3);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline3Start => GetBaselineStart(3);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline3Work => GetBaselineWork(3);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline3BudgetWork => GetBaselineBudgetWork(3);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline3BudgetCost => GetBaselineBudgetCost(3);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline3CommitmentStart => GetBaselineCommitmentStart(3);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline3CommitmentFinish => GetBaselineCommitmentFinish(3);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline4Cost => GetBaselineCost(4);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public RelTime Baseline4Duration => GetBaselineDuration(4);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline4Finish => GetBaselineFinish(4);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline4FixedCost => GetBaselineFixedCost(4);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public Accrual Baseline4FixedCostAccrual => GetBaselineFixedCostAccrual(4);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline4Start => GetBaselineStart(4);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline4Work => GetBaselineWork(4);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline4BudgetWork => GetBaselineBudgetWork(4);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline4BudgetCost => GetBaselineBudgetCost(4);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline4CommitmentStart => GetBaselineCommitmentStart(4);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline4CommitmentFinish => GetBaselineCommitmentFinish(4);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline5Cost => GetBaselineCost(5);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public RelTime Baseline5Duration => GetBaselineDuration(5);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline5Finish => GetBaselineFinish(5);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline5FixedCost => GetBaselineFixedCost(5);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public Accrual Baseline5FixedCostAccrual => GetBaselineFixedCostAccrual(5);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline5Start => GetBaselineStart(5);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline5Work => GetBaselineWork(5);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline5BudgetWork => GetBaselineBudgetWork(5);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline5BudgetCost => GetBaselineBudgetCost(5);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline5CommitmentStart => GetBaselineCommitmentStart(5);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline5CommitmentFinish => GetBaselineCommitmentFinish(5);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline6Cost => GetBaselineCost(6);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public RelTime Baseline6Duration => GetBaselineDuration(6);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline6Finish => GetBaselineFinish(6);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline6FixedCost => GetBaselineFixedCost(6);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public Accrual Baseline6FixedCostAccrual => GetBaselineFixedCostAccrual(6);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline6Start => GetBaselineStart(6);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline6Work => GetBaselineWork(6);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline6BudgetWork => GetBaselineBudgetWork(6);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline6BudgetCost => GetBaselineBudgetCost(6);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline6CommitmentStart => GetBaselineCommitmentStart(6);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline6CommitmentFinish => GetBaselineCommitmentFinish(6);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline7Cost => GetBaselineCost(7);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public RelTime Baseline7Duration => GetBaselineDuration(7);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline7Finish => GetBaselineFinish(7);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline7FixedCost => GetBaselineFixedCost(7);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public Accrual Baseline7FixedCostAccrual => GetBaselineFixedCostAccrual(7);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline7Start => GetBaselineStart(7);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline7Work => GetBaselineWork(7);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline7BudgetWork => GetBaselineBudgetWork(7);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline7BudgetCost => GetBaselineBudgetCost(7);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline7CommitmentStart => GetBaselineCommitmentStart(7);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline7CommitmentFinish => GetBaselineCommitmentFinish(7);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline8Cost => GetBaselineCost(8);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public RelTime Baseline8Duration => GetBaselineDuration(8);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline8Finish => GetBaselineFinish(8);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline8FixedCost => GetBaselineFixedCost(8);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public Accrual Baseline8FixedCostAccrual => GetBaselineFixedCostAccrual(8);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline8Start => GetBaselineStart(8);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline8Work => GetBaselineWork(8);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline8BudgetWork => GetBaselineBudgetWork(8);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline8BudgetCost => GetBaselineBudgetCost(8);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline8CommitmentStart => GetBaselineCommitmentStart(8);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline8CommitmentFinish => GetBaselineCommitmentFinish(8);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline9Cost => GetBaselineCost(9);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public RelTime Baseline9Duration => GetBaselineDuration(9);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline9Finish => GetBaselineFinish(9);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline9FixedCost => GetBaselineFixedCost(9);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public Accrual Baseline9FixedCostAccrual => GetBaselineFixedCostAccrual(9);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline9Start => GetBaselineStart(9);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline9Work => GetBaselineWork(9);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline9BudgetWork => GetBaselineBudgetWork(9);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline9BudgetCost => GetBaselineBudgetCost(9);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline9CommitmentStart => GetBaselineCommitmentStart(9);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline9CommitmentFinish => GetBaselineCommitmentFinish(9);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline10Cost => GetBaselineCost(10);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public RelTime Baseline10Duration => GetBaselineDuration(10);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline10Finish => GetBaselineFinish(10);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline10FixedCost => GetBaselineFixedCost(10);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public Accrual Baseline10FixedCostAccrual => GetBaselineFixedCostAccrual(10);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline10Start => GetBaselineStart(10);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline10Work => GetBaselineWork(10);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline10BudgetWork => GetBaselineBudgetWork(10);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double Baseline10BudgetCost => GetBaselineBudgetCost(10);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline10CommitmentStart => GetBaselineCommitmentStart(10);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime Baseline10CommitmentFinish => GetBaselineCommitmentFinish(10);

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public string CurrencyCode
	{
		get
		{
			if (!EnsureProject())
			{
				return null;
			}
			return _project.currencyCode;
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double ActualOvertimeWorkProtected
	{
		get
		{
			return _data.ProtectedActuals ? ((TaskExternalData)this).ActualOvertimeWork : 0;
		}
		set
		{
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double ActualWorkProtected
	{
		get
		{
			return _data.ProtectedActuals ? ((TaskExternalData)this).ActualWork : 0;
		}
		set
		{
		}
	}

	public Baseline[] baselines
	{
		get
		{
			return _baselines;
		}
		set
		{
			_baselines = value;
		}
	}

	public TaskBaseline[] taskBaselines
	{
		get
		{
			return _taskBaselines;
		}
		set
		{
			_taskBaselines = value;
		}
	}

	public Guid calGuid
	{
		get
		{
			return ((TaskExternalData)this).CalendarGuid;
		}
		set
		{
			((TaskExternalData)this).CalendarGuid = value;
		}
	}

	public short consType
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return (short)((TaskConstraint)(ref ((TaskExternalData)this).Constraints[0])).Type;
		}
		set
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (((TaskExternalData)this).Constraints == null || ((TaskExternalData)this).Constraints.Length == 0)
			{
				((TaskExternalData)this).Constraints[0] = default(TaskConstraint);
			}
			((TaskConstraint)(ref ((TaskExternalData)this).Constraints[0])).Type = (TaskConstraintType)value;
		}
	}

	public double costActual
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(((TaskExternalData)this).ActualCost);
		}
		set
		{
			((TaskExternalData)this).ActualCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costActualOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(((TaskExternalData)this).ActualOvertimeCost);
		}
		set
		{
			((TaskExternalData)this).ActualOvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(((TaskExternalData)this).OvertimeCost);
		}
		set
		{
			((TaskExternalData)this).OvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costRegular
	{
		get
		{
			return _costRegular;
		}
		set
		{
			_costRegular = value;
		}
	}

	public double costRemaining
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(((TaskExternalData)this).RemainingCost);
		}
		set
		{
			((TaskExternalData)this).RemainingCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costRemainingOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(((TaskExternalData)this).RemainingOvertimeCost);
		}
		set
		{
			((TaskExternalData)this).RemainingOvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costTotal
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(((TaskExternalData)this).Cost);
		}
		set
		{
			((TaskExternalData)this).Cost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public DateTime dtActualFinish
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime actualFinish = ((TaskExternalData)this).ActualFinish;
			return ((AbsDateTime)(ref actualFinish)).ToDateTime();
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((TaskExternalData)this).ActualFinish = new AbsDateTime(value);
		}
	}

	public DateTime dtActualStart
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime actualStart = ((TaskExternalData)this).ActualStart;
			return ((AbsDateTime)(ref actualStart)).ToDateTime();
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((TaskExternalData)this).ActualStart = new AbsDateTime(value);
		}
	}

	public DateTime dtConstraint
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime time = ((TaskConstraint)(ref ((TaskExternalData)this).Constraints[0])).Time;
			return ((AbsDateTime)(ref time)).ToDateTime();
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			((TaskConstraint)(ref ((TaskExternalData)this).Constraints[0])).Time = new AbsDateTime(value);
		}
	}

	public DateTime dtDeadline
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime deadline = ((TaskExternalData)this).Deadline;
			return ((AbsDateTime)(ref deadline)).ToDateTime();
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((TaskExternalData)this).Deadline = new AbsDateTime(value);
		}
	}

	public DateTime dtFinish
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime finish = ((TaskExternalData)this).Finish;
			return ((AbsDateTime)(ref finish)).ToDateTime();
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((TaskExternalData)this).Finish = new AbsDateTime(value);
		}
	}

	public DateTime dtResume
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime resume = ((TaskExternalData)this).Resume;
			return ((AbsDateTime)(ref resume)).ToDateTime();
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((TaskExternalData)this).Resume = new AbsDateTime(value);
		}
	}

	public DateTime dtStart
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime start = ((TaskExternalData)this).Start;
			return ((AbsDateTime)(ref start)).ToDateTime();
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((TaskExternalData)this).Start = new AbsDateTime(value);
		}
	}

	public DateTime dtStop
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime stop = ((TaskExternalData)this).Stop;
			return ((AbsDateTime)(ref stop)).ToDateTime();
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((TaskExternalData)this).Stop = new AbsDateTime(value);
		}
	}

	public RelTime durActual
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TaskExternalData)this).ActualDuration;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TaskExternalData)this).ActualDuration = value;
		}
	}

	public RelTime durDelay
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TaskExternalData)this).LevelingDelay;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TaskExternalData)this).LevelingDelay = value;
		}
	}

	public short durFormat
	{
		get
		{
			return _durFormat;
		}
		set
		{
			_durFormat = value;
		}
	}

	public RelTime durRemaining
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TaskExternalData)this).RemainingDuration;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TaskExternalData)this).RemainingDuration = value;
		}
	}

	public RelTime durTotal
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TaskExternalData)this).Duration;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TaskExternalData)this).Duration = value;
		}
	}

	public bool fAssnRollup
	{
		get
		{
			return _fAssnRollup;
		}
		set
		{
			_fAssnRollup = value;
		}
	}

	public bool fCostIsValid
	{
		get
		{
			return _fCostIsValid;
		}
		set
		{
			_fCostIsValid = value;
		}
	}

	public bool fElapsed
	{
		get
		{
			return ((TaskExternalData)this).IsDurationElapsed;
		}
		set
		{
			((TaskExternalData)this).IsDurationElapsed = value;
		}
	}

	public bool fIsMarked
	{
		get
		{
			return _fIsMarked;
		}
		set
		{
			_fIsMarked = value;
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public bool fNewTask
	{
		get
		{
			return _fNewTask;
		}
		set
		{
			_fNewTask = value;
		}
	}

	public short outlineLevel
	{
		get
		{
			return _outlineLevel;
		}
		set
		{
			_outlineLevel = value;
		}
	}

	public string outlineNumber
	{
		get
		{
			return _outlineNumber;
		}
		set
		{
			_outlineNumber = value;
		}
	}

	public int displayId
	{
		get
		{
			return _displayId;
		}
		set
		{
			_displayId = value;
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public int winprojUniqueId
	{
		get
		{
			return _winprojUniqueId;
		}
		set
		{
			_winprojUniqueId = value;
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public string wbs
	{
		get
		{
			return _wbs;
		}
		set
		{
			_wbs = value;
		}
	}

	public bool fIgnoreResourceCalendar
	{
		get
		{
			return ((TaskExternalData)this).IgnoreResourceCalendar;
		}
		set
		{
			((TaskExternalData)this).IgnoreResourceCalendar = value;
		}
	}

	public double fixedCost
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(((TaskExternalData)this).FixedCost);
		}
		set
		{
			((TaskExternalData)this).FixedCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public short fixedCostAccrual
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return (short)((TaskExternalData)this).FixedCostAccrual;
		}
		set
		{
			((TaskExternalData)this).FixedCostAccrual = (Accrual)value;
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public bool fMilestone
	{
		get
		{
			return _fMilestone;
		}
		set
		{
			_fMilestone = value;
		}
	}

	public bool fSubProj
	{
		get
		{
			return _fSubProj;
		}
		set
		{
			_fSubProj = value;
		}
	}

	public bool fNull
	{
		get
		{
			return _fNull;
		}
		set
		{
			_fNull = value;
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public bool fSummary
	{
		get
		{
			return _fSummary;
		}
		set
		{
			_fSummary = value;
		}
	}

	public bool HasCustomFields => false;

	public bool IsDummy
	{
		get
		{
			if (((TaskExternalData)this).ParentOutlineGuid == WinConst.s_bad_guid)
			{
				return !_fSummary;
			}
			return false;
		}
	}

	public override bool IsDatelessPlaceholder
	{
		get
		{
			if (fFreeform && freeformStartString != null)
			{
				return freeformFinishString != null;
			}
			return false;
		}
		set
		{
			throw new NotSupportedException("IsDatelessPlaceholder is a read-only property on TaskRow");
		}
	}

	public override bool IsPlaceHolder
	{
		get
		{
			if (fFreeform)
			{
				if (freeformDurationString == null && freeformStartString == null)
				{
					return freeformFinishString != null;
				}
				return true;
			}
			return false;
		}
		set
		{
			throw new NotSupportedException("IsPlaceHolder is a read-only property on TaskRow");
		}
	}

	public override bool IsMilestone
	{
		get
		{
			return fMilestone;
		}
		set
		{
			fMilestone = value;
		}
	}

	public Int64ContourEx hawdtb
	{
		get
		{
			return _hawdtb;
		}
		set
		{
			_hawdtb = value;
		}
	}

	public Int64ContourEx hwdtb
	{
		get
		{
			return _hwdtb;
		}
		set
		{
			_hwdtb = value;
		}
	}

	public int linkedDocs
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int linkedIssues
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int linkedOther
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int linkedRisks
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public string name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public double optindx
	{
		get
		{
			return ((TaskExternalData)this).Id;
		}
		set
		{
			((TaskExternalData)this).Id = value;
		}
	}

	public Guid parentGuid
	{
		get
		{
			return ((TaskExternalData)this).ParentOutlineGuid;
		}
		set
		{
			((TaskExternalData)this).ParentOutlineGuid = value;
		}
	}

	public double pctComplete
	{
		get
		{
			return ((TaskExternalData)this).PercentComplete;
		}
		set
		{
			((TaskExternalData)this).PercentComplete = (int)value;
		}
	}

	public double pctWrkComplete
	{
		get
		{
			return ((TaskExternalData)this).PercentWorkComplete;
		}
		set
		{
			((TaskExternalData)this).PercentWorkComplete = (int)value;
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public double phyPctComplete
	{
		get
		{
			return _phyPctComplete;
		}
		set
		{
			_phyPctComplete = value;
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public int RowColor
	{
		get
		{
			return _rowColor;
		}
		set
		{
			_rowColor = value;
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public RelTime PreviousDuration
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _previousDuration;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_previousDuration = value;
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime PreviousStart
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _previousStart;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_previousStart = value;
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime PreviousFinish
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _previousFinish;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_previousFinish = value;
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public int PreviousPercentComplete
	{
		get
		{
			return _previousPercentComplete;
		}
		set
		{
			_previousPercentComplete = value;
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public AbsDateTime PreviousCompleteThrough
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _previousCompleteThrough;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_previousCompleteThrough = value;
		}
	}

	public Guid publishedGuid
	{
		get
		{
			return ((TaskExternalData)this).Guid;
		}
		set
		{
		}
	}

	[SchedulingData(/*Could not decode attribute arguments.*/)]
	public ByteArray publishedNotes
	{
		get
		{
			return _publishedNotes;
		}
		set
		{
			_publishedNotes = value;
		}
	}

	public Guid taskGuid
	{
		get
		{
			return ((TaskExternalData)this).Guid;
		}
		set
		{
			((TaskExternalData)this).Guid = value;
		}
	}

	public short type
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return (short)((TaskExternalData)this).TaskType;
		}
		set
		{
			((TaskExternalData)this).TaskType = (TaskType)value;
		}
	}

	public double wrkActual
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(((TaskExternalData)this).ActualWork);
		}
		set
		{
			((TaskExternalData)this).ActualWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkActualOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(((TaskExternalData)this).ActualOvertimeWork);
		}
		set
		{
			((TaskExternalData)this).ActualOvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(((TaskExternalData)this).OvertimeWork);
		}
		set
		{
			((TaskExternalData)this).OvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkRegular
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(((TaskExternalData)this).RegularWork);
		}
		set
		{
			((TaskExternalData)this).RegularWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkRemaining
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(((TaskExternalData)this).RemainingWork);
		}
		set
		{
			((TaskExternalData)this).RemainingWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkRemainingOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(((TaskExternalData)this).RemainingOvertimeWork);
		}
		set
		{
			((TaskExternalData)this).RemainingOvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkTotal
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(((TaskExternalData)this).Work);
		}
		set
		{
			((TaskExternalData)this).Work = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double workBudget
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	public double costBudget
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	public bool fActive
	{
		get
		{
			return ((TaskExternalData)this).IsActive;
		}
		set
		{
			((TaskExternalData)this).IsActive = value;
		}
	}

	public bool fFreeform
	{
		get
		{
			return ((TaskExternalData)this).IsFreeform;
		}
		set
		{
			((TaskExternalData)this).IsFreeform = value;
		}
	}

	public DateTime dtFreeformStart
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime freeformStart = ((TaskExternalData)this).FreeformStart;
			return ((AbsDateTime)(ref freeformStart)).ToDateTime();
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((TaskExternalData)this).FreeformStart = new AbsDateTime(value);
		}
	}

	public DateTime dtFreeformFinish
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime freeformFinish = ((TaskExternalData)this).FreeformFinish;
			return ((AbsDateTime)(ref freeformFinish)).ToDateTime();
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((TaskExternalData)this).FreeformFinish = new AbsDateTime(value);
		}
	}

	public RelTime durFreeform
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ((TaskExternalData)this).FreeformDuration;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			((TaskExternalData)this).FreeformDuration = value;
		}
	}

	public string freeformStartString
	{
		get
		{
			return _freeformStartString;
		}
		set
		{
			_freeformStartString = value;
		}
	}

	public string freeformFinishString
	{
		get
		{
			return _freeformFinishString;
		}
		set
		{
			_freeformFinishString = value;
		}
	}

	public string freeformDurationString
	{
		get
		{
			return _freeformDurationString;
		}
		set
		{
			_freeformDurationString = value;
		}
	}

	public short durFreeformFormat
	{
		get
		{
			return _durFreeformFormat;
		}
		set
		{
			_durFreeformFormat = value;
		}
	}

	public Guid mgrGuid
	{
		get
		{
			return _mgrGuid;
		}
		set
		{
			_mgrGuid = value;
		}
	}

	internal Guid SavedTaskGuid
	{
		get
		{
			return _savedTaskID;
		}
		set
		{
			_savedTaskID = value;
		}
	}

	private static ITask PopulateDefaultValuesOnTask(ITask task, IProjData projData)
	{
		task.Estimated = projData.fNewTasksEstimated;
		task.EffortDriven = projData.fEffortDriven;
		task.Priority = 500;
		task.LevelingAdjustsAssignment = true;
		task.ProjectGuid = projData.projGuid;
		return task;
	}

	public static ITask GetDefaultValues(IProjData projData)
	{
		return PopulateDefaultValuesOnTask((ITask)(object)new TaskRow(), projData);
	}

	private TaskRow()
	{
	}

	public TaskRow(SchedulingDataAccess data, ProjectRow project)
	{
		_data = data;
		if (project != null)
		{
			_project = project;
			PopulateDefaultValuesOnTask((ITask)(object)this, project);
			((TaskExternalData)this).Id = ((ISchedulingEngineDataTable)((SchedulingEngineData)data).Tasks).Count + 1;
		}
	}

	private bool EnsureProject()
	{
		if (_project == null || ((ProjectExternalData)_project).Guid != ((TaskExternalData)this).ProjectGuid)
		{
			_project = ((SchedulingEngineData)_data).Projects[((TaskExternalData)this).ProjectGuid] as ProjectRow;
		}
		return _project != null;
	}

	private double GetBaselineCost(short baselineNum)
	{
		if (_taskBaselines != null && baselineNum < _taskBaselines.Length && _taskBaselines[baselineNum] != null)
		{
			return _taskBaselines[baselineNum].cost;
		}
		return 0.0;
	}

	private RelTime GetBaselineDuration(short baselineNum)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (_taskBaselines != null && baselineNum < _taskBaselines.Length && _taskBaselines[baselineNum] != null)
		{
			return _taskBaselines[baselineNum].duration;
		}
		return WinConst.s_zero_duration;
	}

	private AbsDateTime GetBaselineFinish(short baselineNum)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (_taskBaselines != null && baselineNum < _taskBaselines.Length && _taskBaselines[baselineNum] != null)
		{
			return _taskBaselines[baselineNum].finish;
		}
		return AbsDateTime.op_Implicit(WinConst.s_bad_date);
	}

	private double GetBaselineFixedCost(short baselineNum)
	{
		if (_taskBaselines != null && baselineNum < _taskBaselines.Length && _taskBaselines[baselineNum] != null)
		{
			return _taskBaselines[baselineNum].fixedCost;
		}
		return 0.0;
	}

	private Accrual GetBaselineFixedCostAccrual(short baselineNum)
	{
		if (_taskBaselines != null && baselineNum < _taskBaselines.Length && _taskBaselines[baselineNum] != null)
		{
			return (Accrual)_taskBaselines[baselineNum].fixedCostAccrual;
		}
		return (Accrual)1;
	}

	private AbsDateTime GetBaselineStart(short baselineNum)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (_taskBaselines != null && baselineNum < _taskBaselines.Length && _taskBaselines[baselineNum] != null)
		{
			return _taskBaselines[baselineNum].start;
		}
		return AbsDateTime.op_Implicit(WinConst.s_bad_date);
	}

	private double GetBaselineWork(short baselineNum)
	{
		if (_taskBaselines != null && baselineNum < _taskBaselines.Length && _taskBaselines[baselineNum] != null)
		{
			return _taskBaselines[baselineNum].work;
		}
		return 0.0;
	}

	private double GetBaselineBudgetWork(short baselineNum)
	{
		if (_taskBaselines != null && baselineNum < _taskBaselines.Length && _taskBaselines[baselineNum] != null)
		{
			return _taskBaselines[baselineNum].budgetWork;
		}
		return 0.0;
	}

	private double GetBaselineBudgetCost(short baselineNum)
	{
		if (_taskBaselines != null && baselineNum < _taskBaselines.Length && _taskBaselines[baselineNum] != null)
		{
			return _taskBaselines[baselineNum].budgetCost;
		}
		return 0.0;
	}

	private AbsDateTime GetBaselineCommitmentStart(short baselineNum)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (_taskBaselines != null && baselineNum < _taskBaselines.Length && _taskBaselines[baselineNum] != null)
		{
			return _taskBaselines[baselineNum].commitmentStart;
		}
		return AbsDateTime.op_Implicit(WinConst.s_bad_date);
	}

	private AbsDateTime GetBaselineCommitmentFinish(short baselineNum)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (_taskBaselines != null && baselineNum < _taskBaselines.Length && _taskBaselines[baselineNum] != null)
		{
			return _taskBaselines[baselineNum].commitmentFinish;
		}
		return AbsDateTime.op_Implicit(WinConst.s_bad_date);
	}

	public object GetCustomFieldValue(Guid propertyID)
	{
		return _data.GetCustomFieldValue(((TaskExternalData)this).Guid, propertyID);
	}

	public void SetCustomFieldValue(Guid propertyID, object value, bool multivalued)
	{
		_data.SetCustomFieldValue(((TaskExternalData)this).Guid, propertyID, value, multivalued);
	}

	public void CopyCustomFieldValuesTo(Dictionary<Guid, object> table)
	{
		_data.GetTaskCustomFieldValues(((TaskExternalData)this).ProjectGuid, ((TaskExternalData)this).Guid, table);
	}

	public void CopyCustomFieldNamesTo(Dictionary<Guid, string> table)
	{
	}

	public string GetCustomFieldName(Guid propertyID)
	{
		return _data.GetCustomFieldName(propertyID);
	}

	public void SetCustomFieldName(Guid propertyID, string propertyName)
	{
		_data.SetCustomFieldName(propertyID, propertyName);
	}
}
