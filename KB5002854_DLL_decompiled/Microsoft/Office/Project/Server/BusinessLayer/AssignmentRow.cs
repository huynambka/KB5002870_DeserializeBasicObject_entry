using System;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class AssignmentRow : AssnData, IExternalDataContainer, IAssignment, ICloneable, ICustomFieldContainerRow
{
	private SchedulingDataAccess _data;

	private ByteArray _contourData;

	private bool _timephasedDataModified;

	private Guid _savedTaskID;

	private CustomFieldValueRow _customFields;

	public AssignmentExternalData ExternalData { get; set; }

	public override ICustomFieldData CustomFields => _customFields;

	public override Guid assnGuid
	{
		get
		{
			return ExternalData.Guid;
		}
		set
		{
			ExternalData.Guid = value;
		}
	}

	public override double costActual
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(ExternalData.ActualCost);
		}
		set
		{
			ExternalData.ActualCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public override double costActualOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(ExternalData.ActualOvertimeCost);
		}
		set
		{
			ExternalData.ActualOvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public override double costOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(ExternalData.OvertimeCost);
		}
		set
		{
			ExternalData.OvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public override double costRemaining
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(ExternalData.RemainingCost);
		}
		set
		{
			ExternalData.RemainingCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public override double costTotal
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(ExternalData.Cost);
		}
		set
		{
			ExternalData.Cost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public override DateTime dtActualFinish
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime actualFinish = ExternalData.ActualFinish;
			return ((AbsDateTime)(ref actualFinish)).ToDateTime();
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.ActualFinish = new AbsDateTime(value);
		}
	}

	public override DateTime dtActualStart
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime actualStart = ExternalData.ActualStart;
			return ((AbsDateTime)(ref actualStart)).ToDateTime();
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.ActualStart = new AbsDateTime(value);
		}
	}

	public override DateTime dtFinish
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime finish = ExternalData.Finish;
			return ((AbsDateTime)(ref finish)).ToDateTime();
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.Finish = new AbsDateTime(value);
		}
	}

	public override DateTime dtResume
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime resume = ExternalData.Resume;
			return ((AbsDateTime)(ref resume)).ToDateTime();
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.Resume = new AbsDateTime(value);
		}
	}

	public override DateTime dtStart
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime start = ExternalData.Start;
			return ((AbsDateTime)(ref start)).ToDateTime();
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.Start = new AbsDateTime(value);
		}
	}

	public override DateTime dtStop
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime stop = ExternalData.Stop;
			return ((AbsDateTime)(ref stop)).ToDateTime();
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.Stop = new AbsDateTime(value);
		}
	}

	public override RelTime durDelay
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ExternalData.Delay;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.Delay = value;
		}
	}

	public override bool fCost
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if (Resource != null)
			{
				return (int)Resource.Type == 2;
			}
			return false;
		}
		set
		{
		}
	}

	public override bool fMaterial
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if (Resource != null)
			{
				return (int)Resource.Type == 1;
			}
			return false;
		}
		set
		{
		}
	}

	public override bool fWork
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if (Resource != null)
			{
				return (int)Resource.Type == 0;
			}
			return false;
		}
		set
		{
		}
	}

	public ByteArray ContourData
	{
		get
		{
			return _contourData;
		}
		set
		{
			_contourData = value;
		}
	}

	public override short rateTable
	{
		get
		{
			return (short)ExternalData.CostRateTable;
		}
		set
		{
			ExternalData.CostRateTable = value;
		}
	}

	public IResource Resource => ((SchedulingEngineData)_data).Resources[AssignedResourceGuid];

	public override Guid rscGuid
	{
		get
		{
			return ExternalData.AssignedResourceGuid;
		}
		set
		{
			ExternalData.AssignedResourceGuid = value;
		}
	}

	public override Guid projGuid
	{
		get
		{
			return ExternalData.ProjectGuid;
		}
		set
		{
			ExternalData.ProjectGuid = value;
		}
	}

	public override Guid taskGuid
	{
		get
		{
			return ExternalData.TaskGuid;
		}
		set
		{
			ExternalData.TaskGuid = value;
		}
	}

	public bool TimephasedDataModified
	{
		get
		{
			return _timephasedDataModified;
		}
		set
		{
			_timephasedDataModified = value;
		}
	}

	public override double units
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Units(ExternalData.Units);
		}
		set
		{
			ExternalData.Units = Convert.ToWebProj.FromDataEdit.Units(value);
		}
	}

	public override double wrkActual
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(ExternalData.ActualWork);
		}
		set
		{
			ExternalData.ActualWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public override double wrkActualOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(ExternalData.ActualOvertimeWork);
		}
		set
		{
			ExternalData.ActualOvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public override double wrkOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(ExternalData.OvertimeWork);
		}
		set
		{
			ExternalData.OvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public override double wrkRegular
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(ExternalData.RegularWork);
		}
		set
		{
			ExternalData.RegularWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public override double wrkRemaining
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(ExternalData.RemainingWork);
		}
		set
		{
			ExternalData.RemainingWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public override double wrkRemainingOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(ExternalData.RemainingOvertimeWork);
		}
		set
		{
			ExternalData.RemainingOvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public override double wrkTotal
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(ExternalData.Work);
		}
		set
		{
			ExternalData.Work = Convert.ToWebProj.FromDataEdit.Work(value);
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

	public override bool fSysIgnoreResCal
	{
		get
		{
			return ExternalData.SysIgnoreResourceCalendar;
		}
		set
		{
			ExternalData.SysIgnoreResourceCalendar = value;
		}
	}

	public bool SysIgnoreResourceCalendar
	{
		get
		{
			return ExternalData.SysIgnoreResourceCalendar;
		}
		set
		{
			ExternalData.SysIgnoreResourceCalendar = value;
		}
	}

	public bool ActualContoursUseCalendars
	{
		get
		{
			return ExternalData.ActualContoursUseCalendars;
		}
		set
		{
			ExternalData.ActualContoursUseCalendars = value;
		}
	}

	public long ActualCost
	{
		get
		{
			return ExternalData.ActualCost;
		}
		set
		{
			ExternalData.ActualCost = value;
		}
	}

	public FixedCostContour ActualCostContour
	{
		get
		{
			return ExternalData.ActualCostContour;
		}
		set
		{
			ExternalData.ActualCostContour = value;
		}
	}

	public SimpleDateTimeException[] actualExceptions
	{
		get
		{
			return ExternalData.actualExceptions;
		}
		set
		{
			ExternalData.actualExceptions = value;
		}
	}

	public AbsDateTime ActualFinish
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ExternalData.ActualFinish;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.ActualFinish = value;
		}
	}

	public long ActualOvertimeCost
	{
		get
		{
			return ExternalData.ActualOvertimeCost;
		}
		set
		{
			ExternalData.ActualOvertimeCost = value;
		}
	}

	public long ActualOvertimeWork
	{
		get
		{
			return ExternalData.ActualOvertimeWork;
		}
		set
		{
			ExternalData.ActualOvertimeWork = value;
		}
	}

	public FixedWorkContour ActualOvertimeWorkContour
	{
		get
		{
			return ExternalData.ActualOvertimeWorkContour;
		}
		set
		{
			ExternalData.ActualOvertimeWorkContour = value;
		}
	}

	public AbsDateTime ActualStart
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ExternalData.ActualStart;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.ActualStart = value;
		}
	}

	public long ActualWork
	{
		get
		{
			return ExternalData.ActualWork;
		}
		set
		{
			ExternalData.ActualWork = value;
		}
	}

	public FixedWorkContour ActualWorkContour
	{
		get
		{
			return ExternalData.ActualWorkContour;
		}
		set
		{
			ExternalData.ActualWorkContour = value;
		}
	}

	public bool AssignAtRequestedUnits
	{
		get
		{
			return ExternalData.AssignAtRequestedUnits;
		}
		set
		{
			ExternalData.AssignAtRequestedUnits = value;
		}
	}

	public Guid AssignedProjectGuid
	{
		get
		{
			return ExternalData.AssignedProjectGuid;
		}
		set
		{
			ExternalData.AssignedProjectGuid = value;
		}
	}

	public Guid AssignedResourceGuid
	{
		get
		{
			return ExternalData.AssignedResourceGuid;
		}
		set
		{
			ExternalData.AssignedResourceGuid = value;
		}
	}

	public long BudgetCost
	{
		get
		{
			return ExternalData.BudgetCost;
		}
		set
		{
			ExternalData.BudgetCost = value;
		}
	}

	public FixedCostContour BudgetCostContour
	{
		get
		{
			return ExternalData.BudgetCostContour;
		}
		set
		{
			ExternalData.BudgetCostContour = value;
		}
	}

	public long BudgetWork
	{
		get
		{
			return ExternalData.BudgetWork;
		}
		set
		{
			ExternalData.BudgetWork = value;
		}
	}

	public FixedWorkContour BudgetWorkContour
	{
		get
		{
			return ExternalData.BudgetWorkContour;
		}
		set
		{
			ExternalData.BudgetWorkContour = value;
		}
	}

	public long Cost
	{
		get
		{
			return ExternalData.Cost;
		}
		set
		{
			ExternalData.Cost = value;
		}
	}

	public int CostRateTable
	{
		get
		{
			return ExternalData.CostRateTable;
		}
		set
		{
			ExternalData.CostRateTable = value;
		}
	}

	public int CrashNoOfHits
	{
		get
		{
			return ExternalData.CrashNoOfHits;
		}
		set
		{
			ExternalData.CrashNoOfHits = value;
		}
	}

	public long CrashOriginalEffort
	{
		get
		{
			return ExternalData.CrashOriginalEffort;
		}
		set
		{
			ExternalData.CrashOriginalEffort = value;
		}
	}

	public RelTime Delay
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ExternalData.Delay;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.Delay = value;
		}
	}

	public AbsDateTime Finish
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ExternalData.Finish;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.Finish = value;
		}
	}

	public Guid Guid
	{
		get
		{
			return ExternalData.Guid;
		}
		set
		{
			ExternalData.Guid = value;
		}
	}

	public HowToAssign HowToAssign
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ExternalData.HowToAssign;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.HowToAssign = value;
		}
	}

	public bool IsOverallocated
	{
		get
		{
			return ExternalData.IsOverallocated;
		}
		set
		{
			ExternalData.IsOverallocated = value;
		}
	}

	public RelTime LevelingDelay
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ExternalData.LevelingDelay;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.LevelingDelay = value;
		}
	}

	public int MaterialRateFormat
	{
		get
		{
			return ExternalData.MaterialRateFormat;
		}
		set
		{
			ExternalData.MaterialRateFormat = value;
		}
	}

	public long OriginalWork
	{
		get
		{
			return ExternalData.OriginalWork;
		}
		set
		{
			ExternalData.OriginalWork = value;
		}
	}

	public long OvertimeCost
	{
		get
		{
			return ExternalData.OvertimeCost;
		}
		set
		{
			ExternalData.OvertimeCost = value;
		}
	}

	public long OvertimeWork
	{
		get
		{
			return ExternalData.OvertimeWork;
		}
		set
		{
			ExternalData.OvertimeWork = value;
		}
	}

	public int PercentWorkComplete
	{
		get
		{
			return ExternalData.PercentWorkComplete;
		}
		set
		{
			ExternalData.PercentWorkComplete = value;
		}
	}

	public Guid ProjectGuid
	{
		get
		{
			return ExternalData.ProjectGuid;
		}
		set
		{
			ExternalData.ProjectGuid = value;
		}
	}

	public long RegularWork
	{
		get
		{
			return ExternalData.RegularWork;
		}
		set
		{
			ExternalData.RegularWork = value;
		}
	}

	public long RemainingCost
	{
		get
		{
			return ExternalData.RemainingCost;
		}
		set
		{
			ExternalData.RemainingCost = value;
		}
	}

	public long RemainingOvertimeCost
	{
		get
		{
			return ExternalData.RemainingOvertimeCost;
		}
		set
		{
			ExternalData.RemainingOvertimeCost = value;
		}
	}

	public long RemainingOvertimeWork
	{
		get
		{
			return ExternalData.RemainingOvertimeWork;
		}
		set
		{
			ExternalData.RemainingOvertimeWork = value;
		}
	}

	public long RemainingWork
	{
		get
		{
			return ExternalData.RemainingWork;
		}
		set
		{
			ExternalData.RemainingWork = value;
		}
	}

	public WorkContour RemainingWorkContour
	{
		get
		{
			return ExternalData.RemainingWorkContour;
		}
		set
		{
			ExternalData.RemainingWorkContour = value;
		}
	}

	public Guid RequestedProjectGuid
	{
		get
		{
			return ExternalData.RequestedProjectGuid;
		}
		set
		{
			ExternalData.RequestedProjectGuid = value;
		}
	}

	public Guid RequestedResourceGuid
	{
		get
		{
			return ExternalData.RequestedResourceGuid;
		}
		set
		{
			ExternalData.RequestedResourceGuid = value;
		}
	}

	public AbsDateTime Resume
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ExternalData.Resume;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.Resume = value;
		}
	}

	public Guid[] Skills
	{
		get
		{
			return ExternalData.Skills;
		}
		set
		{
			ExternalData.Skills = value;
		}
	}

	public AbsDateTime Start
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ExternalData.Start;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.Start = value;
		}
	}

	public AbsDateTime Stop
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ExternalData.Stop;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			ExternalData.Stop = value;
		}
	}

	public Guid TaskGuid
	{
		get
		{
			return ExternalData.TaskGuid;
		}
		set
		{
			ExternalData.TaskGuid = value;
		}
	}

	public double Units
	{
		get
		{
			return ExternalData.Units;
		}
		set
		{
			ExternalData.Units = value;
		}
	}

	public long Work
	{
		get
		{
			return ExternalData.Work;
		}
		set
		{
			ExternalData.Work = value;
		}
	}

	public event SchedulingDataChangeEventHandler DataChanging
	{
		add
		{
			ExternalData.DataChanging += value;
		}
		remove
		{
			ExternalData.DataChanging -= value;
		}
	}

	public AssignmentRow(SchedulingDataAccess data)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		_data = data;
		_customFields = new CustomFieldValueRow(_data, this);
		ExternalData = new AssignmentExternalData();
	}

	public IExternalData GetExternalData()
	{
		return (IExternalData)(object)ExternalData;
	}

	object ICloneable.Clone()
	{
		return CloneExternalData();
	}

	public IAssignment Clone()
	{
		return (IAssignment)(object)CloneExternalData();
	}

	private AssignmentExternalData CloneExternalData()
	{
		return ExternalData.Clone();
	}

	public void CopyTo(IAssignment data)
	{
		ExternalData.CopyTo(data);
	}

	public void OnDataChanging(SchedulingDataChangeEventArgs e)
	{
		ExternalData.OnDataChanging(e);
	}
}
