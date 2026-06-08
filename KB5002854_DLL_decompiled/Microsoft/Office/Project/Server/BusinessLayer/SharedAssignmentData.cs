using System;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SharedAssignmentData : AssnData
{
	private IAssignment _assignment;

	private IAssignmentNodeConsistency _assignmentNC;

	private SchedulingData _schedulingData;

	private CturWork _hawdtb;

	private CturWork _hawdtbOvt;

	private bool _useLocalContours;

	public override Guid assnGuid
	{
		get
		{
			return _assignment.Guid;
		}
		set
		{
			_assignment.Guid = value;
		}
	}

	public override Guid taskGuid
	{
		get
		{
			return _assignment.TaskGuid;
		}
		set
		{
			_assignment.TaskGuid = value;
		}
	}

	public override Guid rscGuid
	{
		get
		{
			return _assignment.AssignedResourceGuid;
		}
		set
		{
			_assignment.AssignedResourceGuid = value;
		}
	}

	public override Guid projGuid
	{
		get
		{
			return _schedulingData.ProjectUid;
		}
		set
		{
		}
	}

	public override Guid mgrGuid
	{
		get
		{
			return _assignmentNC.mgrGuid;
		}
		set
		{
			_assignmentNC.mgrGuid = value;
		}
	}

	public override Guid ownerGuid
	{
		get
		{
			return _assignmentNC.ownerGuid;
		}
		set
		{
			_assignmentNC.ownerGuid = value;
		}
	}

	public override double wrkTotal
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_assignment.Work);
		}
		set
		{
			_assignment.Work = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public override double wrkOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_assignment.OvertimeWork);
		}
		set
		{
			_assignment.OvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public override double wrkRemaining
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_assignment.RemainingWork);
		}
		set
		{
			_assignment.RemainingWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public override double wrkRemainingOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_assignment.RemainingOvertimeWork);
		}
		set
		{
			_assignment.RemainingOvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public override double wrkActual
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_assignment.ActualWork);
		}
		set
		{
			_assignment.ActualWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public override double wrkActualOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_assignment.ActualOvertimeWork);
		}
		set
		{
			_assignment.ActualOvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public override double wrkActualForSRA
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	public override double wrkActualOvtForSRA
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	public override double wrkRegular
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_assignment.RegularWork);
		}
		set
		{
			_assignment.RegularWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public override DateTime dtStart
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_assignment.Start);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_assignment.Start = new AbsDateTime(value);
		}
	}

	public override DateTime dtFinish
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_assignment.Finish);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_assignment.Finish = new AbsDateTime(value);
		}
	}

	public override DateTime dtStop
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_assignment.Stop);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_assignment.Stop = new AbsDateTime(value);
		}
	}

	public override DateTime dtResume
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_assignment.Resume);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_assignment.Resume = new AbsDateTime(value);
		}
	}

	public override DateTime dtActualStart
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_assignment.ActualStart);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_assignment.ActualStart = new AbsDateTime(value);
		}
	}

	public override DateTime dtActualFinish
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_assignment.ActualFinish);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_assignment.ActualFinish = new AbsDateTime(value);
		}
	}

	public override RelTime durDelay
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Duration(_assignment.Delay);
		}
		set
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			_assignment.Delay = Convert.ToWebProj.FromDataEdit.Duration(value);
		}
	}

	public override double costTotal
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_assignment.Cost);
		}
		set
		{
			_assignment.Cost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public override double costOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_assignment.OvertimeCost);
		}
		set
		{
			_assignment.OvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public override double costRemaining
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_assignment.RemainingCost);
		}
		set
		{
			_assignment.RemainingCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public override double costRemainingOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_assignment.RemainingOvertimeCost);
		}
		set
		{
			_assignment.RemainingOvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public override double costActual
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_assignment.ActualCost);
		}
		set
		{
			_assignment.ActualCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public override double costActualOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_assignment.ActualOvertimeCost);
		}
		set
		{
			_assignment.ActualOvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public override double costRegular
	{
		get
		{
			return _assignmentNC.costRegular;
		}
		set
		{
			_assignmentNC.costRegular = value;
		}
	}

	public override CturWork hwdtb
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.ToCturWork(_assignment.RemainingWorkContour);
		}
		set
		{
			_assignment.RemainingWorkContour = Convert.ToWebProj.FromDataEdit.ToWorkContour(value);
			if (_assignment.RemainingOvertimeWork > 0)
			{
				_assignment.RemainingWorkContour = _assignment.RemainingWorkContour.AddScalar(_assignment.RemainingOvertimeWork);
			}
			_assignmentNC.ContourChanged(ProjectContourType.AssignmentRemainingWork);
		}
	}

	public override CturWork hawdtb
	{
		get
		{
			if (!_useLocalContours)
			{
				return Convert.ToDataEdit.FromWebProj.ToCturWork(_assignment.ActualWorkContour);
			}
			return _hawdtb;
		}
		set
		{
			_useLocalContours = false;
			_hawdtb = value;
			_assignmentNC.ContourChanged(ProjectContourType.AssignmentActualWork);
		}
	}

	public override CturWork hawdtbOvt
	{
		get
		{
			if (!_useLocalContours)
			{
				return Convert.ToDataEdit.FromWebProj.ToCturWork(_assignment.ActualOvertimeWorkContour);
			}
			return _hawdtbOvt;
		}
		set
		{
			_useLocalContours = false;
			_hawdtbOvt = value;
			_assignmentNC.ContourChanged(ProjectContourType.AssignmentActualOvertimeWork);
		}
	}

	public override CturWork hawdtbForSRA
	{
		get
		{
			return null;
		}
		set
		{
			_assignmentNC.ContourChanged(ProjectContourType.SummaryResourceActualWork);
		}
	}

	public override CturWork hawdtbOvtForSRA
	{
		get
		{
			return null;
		}
		set
		{
			_assignmentNC.ContourChanged(ProjectContourType.SummaryResourceActualOvertimeWork);
		}
	}

	public override double workBudget
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_assignment.BudgetWork);
		}
		set
		{
			_assignment.BudgetWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public override double costBudget
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_assignment.BudgetCost);
		}
		set
		{
			_assignment.BudgetCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public override CturWork hWorkBudget
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.ToCturWork(_assignment.BudgetWorkContour);
		}
		set
		{
			_assignment.BudgetWorkContour = value?.ToFixedWorkContour(((Int64Contour)value).startDate);
		}
	}

	public override CturCost hCostBudget
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.ToCturCost(_assignment.BudgetCostContour);
		}
		set
		{
			_assignment.BudgetCostContour = value?.ToFixedCostContour(((Int64Contour)value).startDate);
		}
	}

	public override CturCost hcostActual
	{
		get
		{
			return _assignmentNC.hcostActual;
		}
		set
		{
			_assignmentNC.hcostActual = value;
			_assignmentNC.ContourChanged(ProjectContourType.AssignmentActualCost);
		}
	}

	public override CturRate rateCost
	{
		get
		{
			return _assignmentNC.rateCost;
		}
		set
		{
			_assignmentNC.rateCost = value;
		}
	}

	public override ContourExceptions actualExcept
	{
		get
		{
			return new ContourExceptions(_assignment.actualExceptions);
		}
		set
		{
			if (value != null)
			{
				_assignment.actualExceptions = value.ExceptionArray;
			}
			else
			{
				_assignment.actualExceptions = null;
			}
			_assignmentNC.actualExcept = value;
		}
	}

	public override ContourExceptions remainingExcept
	{
		get
		{
			return _assignmentNC.remainingExcept;
		}
		set
		{
			_assignmentNC.remainingExcept = value;
		}
	}

	public override double units
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Units(_assignment.Units);
		}
		set
		{
			_assignment.Units = Convert.ToWebProj.FromDataEdit.Units(value);
		}
	}

	public override bool fMaterial
	{
		get
		{
			return _assignmentNC.fMaterial;
		}
		set
		{
			_assignmentNC.fMaterial = value;
		}
	}

	public override RelTime levelingDelay
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _assignmentNC.levelingDelay;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			_assignmentNC.levelingDelay = value;
		}
	}

	public override bool fWork
	{
		get
		{
			return _assignmentNC.fWork;
		}
		set
		{
			_assignmentNC.fWork = value;
		}
	}

	public override bool fCost
	{
		get
		{
			return _assignmentNC.fCost;
		}
		set
		{
			_assignmentNC.fCost = value;
		}
	}

	public override short rateTable
	{
		get
		{
			return (short)_assignment.CostRateTable;
		}
		set
		{
			_assignment.CostRateTable = value;
		}
	}

	public override string name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override double pctWrkComplete
	{
		get
		{
			return _assignment.PercentWorkComplete;
		}
		set
		{
			_assignment.PercentWorkComplete = (int)value;
		}
	}

	public override bool fCostIsValid
	{
		get
		{
			return _assignmentNC.fCostIsValid;
		}
		set
		{
			_assignmentNC.fCostIsValid = value;
		}
	}

	public override short rateScale
	{
		get
		{
			return (short)_assignment.MaterialRateFormat;
		}
		set
		{
			_assignment.MaterialRateFormat = value;
		}
	}

	public override int trackingMode
	{
		get
		{
			return _assignmentNC.trackingMode;
		}
		set
		{
			_assignmentNC.trackingMode = value;
		}
	}

	public override Guid assnStatus
	{
		get
		{
			return Guid.Empty;
		}
		set
		{
		}
	}

	public override bool fUpdateNeeded
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override string submitNote
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override bool fIsDeleted
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool fIsNew
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override int approvalStatus
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public override bool fIsUpdated
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool fIsInConflict
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool fRemovedByRes
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool fLockedByMgr
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool fIsConfirmed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool fNewAssn
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool fResponsePending
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override short bookingType
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public override int revisionCounter
	{
		get
		{
			return -1;
		}
		set
		{
		}
	}

	public override DateTime submittedOn
	{
		get
		{
			return WinConst.s_bad_date;
		}
		set
		{
		}
	}

	public override int taskManagementFlags
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public override bool fIsDelegated
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override Baseline[] baselines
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

	public SharedAssignmentData(IAssignment assignment, IAssignmentNodeConsistency assignmentNC, SchedulingData schedulingData)
	{
		_assignment = assignment;
		_assignmentNC = assignmentNC;
		_schedulingData = schedulingData;
	}

	public static SharedAssignmentData Create(IAssignment assignment, IAssignmentNodeConsistency assignmentNC, SchedulingData schedulingData)
	{
		return new SharedAssignmentData(assignment, assignmentNC, schedulingData);
	}

	public void SyncActualWorkContours(SchedulingEngineData data)
	{
		if (_hawdtb != null || _hawdtbOvt != null)
		{
			SyncActualWorkContours(data, _assignment, _assignmentNC.actualExcept, _hawdtb, null, _hawdtbOvt, null);
		}
		else
		{
			IAssignment assignment = _assignment;
			FixedWorkContour actualWorkContour = (_assignment.ActualOvertimeWorkContour = null);
			assignment.ActualWorkContour = actualWorkContour;
		}
		_hawdtb = (_hawdtbOvt = null);
		_useLocalContours = false;
	}

	public static void SyncActualWorkContours(SchedulingEngineData data, IAssignment assignment, ContourExceptions actualExcept, CturWork hawdtb, CturWork hawdtbForSRA, CturWork hawdtbOvt, CturWork hawdtbOvtForSRA)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (hawdtb != null || hawdtbForSRA != null || hawdtbOvt != null || hawdtbOvtForSRA != null)
		{
			if (hawdtbOvt != null)
			{
				assignment.ActualOvertimeWorkContour = Convert.ToWebProj.FromDataEdit.ToFixedWorkContour(assignment.Start, hawdtbOvt);
			}
			else if (hawdtbOvtForSRA != null)
			{
				assignment.ActualOvertimeWorkContour = Convert.ToWebProj.FromDataEdit.ToFixedWorkContour(assignment.Start, hawdtbOvtForSRA);
			}
			else
			{
				assignment.ActualOvertimeWorkContour = null;
			}
			if (hawdtb != null)
			{
				assignment.ActualWorkContour = Convert.ToWebProj.FromDataEdit.ToFixedWorkContour(assignment.Start, hawdtb);
			}
			else if (hawdtbForSRA != null)
			{
				assignment.ActualWorkContour = Convert.ToWebProj.FromDataEdit.ToFixedWorkContour(assignment.Start, hawdtbForSRA);
			}
			else
			{
				assignment.ActualWorkContour = null;
			}
			assignment.ActualContoursUseCalendars = true;
		}
		else
		{
			FixedWorkContour actualWorkContour = (assignment.ActualOvertimeWorkContour = null);
			assignment.ActualWorkContour = actualWorkContour;
		}
		if (assignment.ActualOvertimeWorkContour != null)
		{
			if (assignment.ActualWorkContour == null)
			{
				assignment.ActualWorkContour = assignment.ActualOvertimeWorkContour.Scale(1.0);
			}
			else
			{
				assignment.ActualWorkContour = assignment.ActualWorkContour.Add(assignment.ActualOvertimeWorkContour, false);
			}
		}
		if (actualExcept != null)
		{
			assignment.actualExceptions = actualExcept.ExceptionArray;
		}
	}
}
