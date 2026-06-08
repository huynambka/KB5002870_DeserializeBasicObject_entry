using System;
using System.Collections.Generic;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SharedTaskData : ITaskData, ICustomFieldData
{
	private ITask _task;

	private ITaskNodeConsistency _taskNC;

	public Guid taskGuid
	{
		get
		{
			return _task.Guid;
		}
		set
		{
			_task.Guid = value;
		}
	}

	public Guid calGuid
	{
		get
		{
			return _task.CalendarGuid;
		}
		set
		{
			_task.CalendarGuid = value;
		}
	}

	public double wrkTotal
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_task.Work);
		}
		set
		{
			_task.Work = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_task.OvertimeWork);
		}
		set
		{
			_task.OvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkRemaining
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_task.RemainingWork);
		}
		set
		{
			_task.RemainingWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkRemainingOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_task.RemainingOvertimeWork);
		}
		set
		{
			_task.RemainingOvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkActual
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_task.ActualWork);
		}
		set
		{
			_task.ActualWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkActualOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_task.ActualOvertimeWork);
		}
		set
		{
			_task.ActualOvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkRegular
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_task.RegularWork);
		}
		set
		{
			_task.RegularWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public DateTime dtStart
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_task.Start);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_task.Start = new AbsDateTime(value);
		}
	}

	public DateTime dtFinish
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_task.Finish);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_task.Finish = new AbsDateTime(value);
		}
	}

	public DateTime dtStop
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_task.Stop);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_task.Stop = new AbsDateTime(value);
		}
	}

	public DateTime dtResume
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_task.Resume);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_task.Resume = new AbsDateTime(value);
		}
	}

	public DateTime dtActualStart
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_task.ActualStart);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_task.ActualStart = new AbsDateTime(value);
		}
	}

	public DateTime dtActualFinish
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_task.ActualFinish);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_task.ActualFinish = new AbsDateTime(value);
		}
	}

	public DateTime dtConstraint
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(((TaskConstraint)(ref _task.Constraints[0])).Time);
		}
		set
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			((TaskConstraint)(ref _task.Constraints[0])).Time = new AbsDateTime(value);
			_taskNC.dtConstraint = value;
		}
	}

	public DateTime dtDeadline
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_task.Deadline);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_task.Deadline = new AbsDateTime(value);
		}
	}

	public RelTime durTotal
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Duration(_task.Duration);
		}
		set
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			_task.Duration = Convert.ToWebProj.FromDataEdit.Duration(value);
		}
	}

	public RelTime durActual
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Duration(_task.ActualDuration);
		}
		set
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			_task.ActualDuration = Convert.ToWebProj.FromDataEdit.Duration(value);
		}
	}

	public RelTime durRemaining
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Duration(_task.RemainingDuration);
		}
		set
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			_task.RemainingDuration = Convert.ToWebProj.FromDataEdit.Duration(value);
		}
	}

	public RelTime durDelay
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Duration(_task.LevelingDelay);
		}
		set
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			_task.LevelingDelay = Convert.ToWebProj.FromDataEdit.Duration(value);
		}
	}

	public double costTotal
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_task.Cost);
		}
		set
		{
			_task.Cost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_task.OvertimeCost);
		}
		set
		{
			_task.OvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costRemaining
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_task.RemainingCost);
		}
		set
		{
			_task.RemainingCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costRemainingOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_task.RemainingOvertimeCost);
		}
		set
		{
			_task.RemainingOvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costActual
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_task.ActualCost);
		}
		set
		{
			_task.ActualCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costActualOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_task.ActualOvertimeCost);
		}
		set
		{
			_task.ActualOvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costRegular
	{
		get
		{
			return _taskNC.costRegular;
		}
		set
		{
			_taskNC.costRegular = value;
		}
	}

	public Int64ContourEx hwdtb
	{
		get
		{
			return _taskNC.hwdtb;
		}
		set
		{
			_taskNC.hwdtb = value;
		}
	}

	public Int64ContourEx hawdtb
	{
		get
		{
			return _taskNC.hawdtb;
		}
		set
		{
			_taskNC.hawdtb = value;
		}
	}

	public short durFormat
	{
		get
		{
			return _taskNC.durFormat;
		}
		set
		{
			_taskNC.durFormat = value;
		}
	}

	public short consType
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			return (short)((TaskConstraint)(ref _task.Constraints[0])).Type;
		}
		set
		{
			((TaskConstraint)(ref _task.Constraints[0])).Type = (TaskConstraintType)value;
			_taskNC.consType = value;
		}
	}

	public string name
	{
		get
		{
			return _taskNC.name;
		}
		set
		{
			_taskNC.name = value;
		}
	}

	public double optindx
	{
		get
		{
			return _task.Id;
		}
		set
		{
			_task.Id = value;
		}
	}

	public bool fSummary
	{
		get
		{
			return _taskNC.fSummary;
		}
		set
		{
			_taskNC.fSummary = value;
		}
	}

	public short type
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return (short)_task.TaskType;
		}
		set
		{
			_task.TaskType = (TaskType)value;
		}
	}

	public bool fSubProj
	{
		get
		{
			return _taskNC.fSubProj;
		}
		set
		{
			_taskNC.fSubProj = value;
		}
	}

	public bool fMilestone
	{
		get
		{
			return _taskNC.fMilestone;
		}
		set
		{
			_taskNC.fMilestone = value;
		}
	}

	public bool fNull
	{
		get
		{
			return _taskNC.fNull;
		}
		set
		{
			_taskNC.fNull = value;
		}
	}

	public bool fElapsed
	{
		get
		{
			return _task.IsDurationElapsed;
		}
		set
		{
			_task.IsDurationElapsed = value;
		}
	}

	public Guid parentGuid
	{
		get
		{
			return _taskNC.parentGuid;
		}
		set
		{
			_taskNC.parentGuid = value;
		}
	}

	public double pctComplete
	{
		get
		{
			return _task.PercentComplete;
		}
		set
		{
			_task.PercentComplete = (int)value;
		}
	}

	public double pctWrkComplete
	{
		get
		{
			return _task.PercentWorkComplete;
		}
		set
		{
			_task.PercentWorkComplete = (int)value;
		}
	}

	public double phyPctComplete
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	public bool fAssnRollup
	{
		get
		{
			return _task.AssignmentRollup;
		}
		set
		{
			_task.AssignmentRollup = value;
		}
	}

	public bool fCostIsValid
	{
		get
		{
			return _taskNC.fCostIsValid;
		}
		set
		{
			_taskNC.fCostIsValid = value;
		}
	}

	public double fixedCost
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_task.FixedCost);
		}
		set
		{
			_task.FixedCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public short fixedCostAccrual
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return (short)_task.FixedCostAccrual;
		}
		set
		{
			_task.FixedCostAccrual = (Accrual)value;
		}
	}

	public ByteArray publishedNotes
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Guid publishedGuid
	{
		get
		{
			return _taskNC.publishedGuid;
		}
		set
		{
			_taskNC.publishedGuid = value;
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

	public bool EffortDriven
	{
		get
		{
			return _task.EffortDriven;
		}
		set
		{
			_task.EffortDriven = value;
		}
	}

	public bool Rolledup
	{
		get
		{
			return _task.Rolledup;
		}
		set
		{
			_task.Rolledup = value;
		}
	}

	public bool External
	{
		get
		{
			return _task.External;
		}
		set
		{
			_task.External = value;
		}
	}

	public bool LevelingAdjustsAssignment
	{
		get
		{
			return _task.LevelingAdjustsAssignment;
		}
		set
		{
			_task.LevelingAdjustsAssignment = value;
		}
	}

	public bool fIsMarked
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool fNewTask
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public short outlineLevel
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public string outlineNumber
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int displayId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int winprojUniqueId
	{
		get
		{
			return -1;
		}
		set
		{
		}
	}

	public string wbs
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool fIgnoreResourceCalendar
	{
		get
		{
			return _task.IgnoreResourceCalendar;
		}
		set
		{
			_task.IgnoreResourceCalendar = value;
		}
	}

	public double workBudget
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_task.BudgetWork);
		}
		set
		{
			_task.BudgetWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double costBudget
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_task.BudgetCost);
		}
		set
		{
			_task.BudgetCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public bool fFreeform
	{
		get
		{
			return _task.IsFreeform;
		}
		set
		{
			_task.IsFreeform = value;
		}
	}

	public bool fActive
	{
		get
		{
			return _task.IsActive;
		}
		set
		{
			_task.IsActive = value;
		}
	}

	public DateTime dtFreeformStart
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_task.FreeformStart);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_task.FreeformStart = new AbsDateTime(value);
		}
	}

	public DateTime dtFreeformFinish
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_task.FreeformFinish);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_task.FreeformFinish = new AbsDateTime(value);
		}
	}

	public RelTime durFreeform
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Duration(_task.FreeformDuration);
		}
		set
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			_task.FreeformDuration = Convert.ToWebProj.FromDataEdit.Duration(value);
		}
	}

	public string freeformStartString
	{
		get
		{
			return _taskNC.freeformStartString;
		}
		set
		{
			_taskNC.freeformStartString = value;
		}
	}

	public string freeformFinishString
	{
		get
		{
			return _taskNC.freeformFinishString;
		}
		set
		{
			_taskNC.freeformFinishString = value;
		}
	}

	public string freeformDurationString
	{
		get
		{
			return _taskNC.freeformDurationString;
		}
		set
		{
			_taskNC.freeformDurationString = value;
		}
	}

	public short durFreeformFormat
	{
		get
		{
			return _taskNC.durFreeformFormat;
		}
		set
		{
			_taskNC.durFreeformFormat = value;
		}
	}

	public Guid mgrGuid
	{
		get
		{
			return _taskNC.mgrGuid;
		}
		set
		{
			_taskNC.mgrGuid = value;
		}
	}

	public int Priority
	{
		get
		{
			return _task.Priority;
		}
		set
		{
			_task.Priority = value;
		}
	}

	public Baseline[] baselines
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool HasCustomFields => false;

	public SharedTaskData(ITask task, ITaskNodeConsistency taskNC)
	{
		_task = task;
		_taskNC = taskNC;
	}

	public static SharedTaskData Create(ITask task, ITaskNodeConsistency taskNC)
	{
		return new SharedTaskData(task, taskNC);
	}

	public object GetCustomFieldValue(Guid propertyID)
	{
		return null;
	}

	public void SetCustomFieldValue(Guid propertyID, object value, bool multivalued)
	{
	}

	public void CopyCustomFieldValuesTo(Dictionary<Guid, object> table)
	{
	}

	public void CopyCustomFieldNamesTo(Dictionary<Guid, string> table)
	{
	}

	public string GetCustomFieldName(Guid propertyID)
	{
		return null;
	}

	public void SetCustomFieldName(Guid propertyID, string propertyName)
	{
	}
}
