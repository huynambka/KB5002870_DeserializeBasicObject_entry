using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Tasks;

[Serializable]
internal class TaskNode : ProjNode
{
	private Guid m_calGuid;

	private double m_wrkTotal;

	private double m_wrkRemaining;

	private double m_wrkRemainingOvt;

	private double m_wrkActual;

	private double m_wrkActualOvt;

	private DateTime m_dtStart;

	private DateTime m_dtFinish;

	private DateTime m_dtStop;

	private DateTime m_dtResume;

	private DateTime m_dtActualStart;

	private DateTime m_dtActualFinish;

	private DateTime m_dtConstraint;

	private DateTime m_dtDeadline;

	private RelTime m_durTotal;

	private RelTime m_durActual;

	private RelTime m_durRemaining;

	private RelTime m_durDelay;

	private double m_costTotal;

	private double m_costRemaining;

	private double m_costRemainingOvt;

	private double m_costActual;

	private double m_costActualOvt;

	private CturWork m_hwdtb;

	private CturWork m_hawdtb;

	private short m_durFormat;

	private short m_consType;

	private string m_name;

	private double m_optindx;

	private bool m_fSummary;

	private short m_type;

	private bool m_fSubProj;

	private bool m_fMilestone;

	private bool m_fElapsed;

	private Guid m_parentGuid;

	private double m_pctComplete;

	private double m_pctWrkComplete;

	private double m_phyPctComplete;

	private bool m_fAssnRollup;

	private bool m_fCostIsValid;

	private double m_fixedCost;

	private short m_fixedCostAccrual;

	private ByteArray m_publishedNotes;

	private Guid m_publishedGuid;

	private bool m_fIsMarked;

	private bool m_fNewTask;

	private short m_outlineLevel;

	private string m_outlineNumber;

	private int m_displayId;

	private int m_winprojUniqueId = -1;

	private string m_wbs;

	private bool m_fIgnoreResourceCalendar;

	private int m_Priority;

	private bool m_fRolledup;

	private bool m_fEffortDriven;

	private bool m_fLevelingAdjustsAssignment;

	private bool m_fExternal;

	private Guid m_mgrGuid;

	private bool m_fIsBaselinesLoaded;

	[NonSerialized]
	private Baseline[] m_baselines;

	private bool m_fOvertimeValid;

	private bool m_fFixedDur;

	private bool m_fFixedWork;

	private bool m_fADurValid;

	private bool m_fResumeValid;

	private bool m_fHasRealAssn;

	private double m_wrkRegular;

	private double m_wrkOvertime;

	private double m_costRegular;

	private double m_costOvertime;

	private double m_budgetWork;

	private double m_budgetCost;

	private int m_linkedIssues;

	private int m_linkedDocs;

	private int m_linkedRisks;

	private int m_linkedOther;

	private bool m_fActive;

	private bool m_fFreeform;

	private DateTime m_dtFreeformStart;

	private DateTime m_dtFreeformFinish;

	private RelTime m_durFreeform;

	private short m_durFreeformFormat;

	private string m_freeformStartString;

	private string m_freeformFinishString;

	private string m_freeformDurationString;

	public Guid calGuid
	{
		get
		{
			return m_calGuid;
		}
		set
		{
			if (!value.Equals(m_calGuid))
			{
				SetDirty(2, fset: true);
				m_calGuid = value;
			}
		}
	}

	public bool HasTaskCalendar
	{
		get
		{
			if (!fElapsed)
			{
				if (calGuid != Guid.Empty)
				{
					return calGuid != WinConst.s_null_guid;
				}
				return false;
			}
			return true;
		}
	}

	public bool IgnoreResourceCalendar => m_fIgnoreResourceCalendar;

	public bool IsProjectSummaryTask => base.guid == parentGuid;

	public double wrkTotal
	{
		get
		{
			return m_wrkTotal;
		}
		set
		{
			if (value != m_wrkTotal)
			{
				SetDirty(4, fset: true);
				m_wrkTotal = value;
			}
		}
	}

	public double wrkRemaining
	{
		get
		{
			return m_wrkRemaining;
		}
		set
		{
			if (value != m_wrkRemaining)
			{
				SetDirty(6, fset: true);
				m_wrkRemaining = value;
			}
		}
	}

	public double wrkRemainingOvt
	{
		get
		{
			return m_wrkRemainingOvt;
		}
		set
		{
			if (value != m_wrkRemainingOvt)
			{
				SetDirty(7, fset: true);
				m_wrkRemainingOvt = value;
			}
		}
	}

	public double wrkActual
	{
		get
		{
			return m_wrkActual;
		}
		set
		{
			if (value != m_wrkActual)
			{
				SetDirty(8, fset: true);
				m_wrkActual = value;
			}
		}
	}

	public double wrkActualOvt
	{
		get
		{
			return m_wrkActualOvt;
		}
		set
		{
			if (value != m_wrkActualOvt)
			{
				SetDirty(9, fset: true);
				m_wrkActualOvt = value;
			}
		}
	}

	public CturWork remainingWorkContour
	{
		get
		{
			return m_hwdtb;
		}
		set
		{
			m_hwdtb = value;
		}
	}

	public CturWork actualWorkContour
	{
		get
		{
			return m_hawdtb;
		}
		set
		{
			m_hawdtb = value;
		}
	}

	public short durFormat
	{
		get
		{
			return m_durFormat;
		}
		set
		{
			if (value != m_durFormat)
			{
				SetDirty(74, fset: true);
				m_durFormat = value;
			}
		}
	}

	public DateTime dtStart
	{
		get
		{
			return m_dtStart;
		}
		set
		{
			if (value != m_dtStart)
			{
				SetDirty(65, fset: true);
				m_dtStart = value;
			}
		}
	}

	public DateTime dtFinish
	{
		get
		{
			return m_dtFinish;
		}
		set
		{
			if (value != m_dtFinish)
			{
				SetDirty(66, fset: true);
				m_dtFinish = value;
			}
		}
	}

	public DateTime dtStop
	{
		get
		{
			return m_dtStop;
		}
		set
		{
			if (value != m_dtStop)
			{
				SetDirty(12, fset: true);
				m_dtStop = value;
			}
		}
	}

	public DateTime dtResume
	{
		get
		{
			return m_dtResume;
		}
		set
		{
			if (value != m_dtResume)
			{
				SetDirty(13, fset: true);
				m_dtResume = value;
			}
		}
	}

	public DateTime dtActualStart
	{
		get
		{
			return m_dtActualStart;
		}
		set
		{
			if (value != m_dtActualStart)
			{
				SetDirty(14, fset: true);
				m_dtActualStart = value;
			}
		}
	}

	public DateTime dtActualFinish
	{
		get
		{
			return m_dtActualFinish;
		}
		set
		{
			if (value != m_dtActualFinish)
			{
				SetDirty(15, fset: true);
				m_dtActualFinish = value;
			}
		}
	}

	public RelTime durTotal
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_durTotal;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (value != m_durTotal)
			{
				SetDirty(67, fset: true);
				m_durTotal = value;
			}
		}
	}

	public RelTime durActual
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_durActual;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (value != m_durActual)
			{
				SetDirty(30, fset: true);
				m_durActual = value;
			}
		}
	}

	public RelTime durRemaining
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_durRemaining;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (value != m_durRemaining)
			{
				SetDirty(31, fset: true);
				m_durRemaining = value;
			}
		}
	}

	public RelTime durDelay
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_durDelay;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (value != m_durDelay)
			{
				SetDirty(16, fset: true);
				m_durDelay = value;
			}
		}
	}

	public DateTime dtConstraint
	{
		get
		{
			return m_dtConstraint;
		}
		set
		{
			if (value != m_dtConstraint)
			{
				SetDirty(17, fset: true);
				m_dtConstraint = value;
			}
		}
	}

	public DateTime dtDeadline
	{
		get
		{
			return m_dtDeadline;
		}
		set
		{
			if (value != m_dtDeadline)
			{
				SetDirty(18, fset: true);
				m_dtDeadline = value;
			}
		}
	}

	public double costTotal
	{
		get
		{
			return m_costTotal;
		}
		set
		{
			if (value != m_costTotal)
			{
				SetDirty(19, fset: true);
				m_costTotal = value;
			}
		}
	}

	public double costRemaining
	{
		get
		{
			return m_costRemaining;
		}
		set
		{
			if (value != m_costRemaining)
			{
				SetDirty(21, fset: true);
				m_costRemaining = value;
			}
		}
	}

	public double costRemainingOvt
	{
		get
		{
			return m_costRemainingOvt;
		}
		set
		{
			if (value != m_costRemainingOvt)
			{
				SetDirty(22, fset: true);
				m_costRemainingOvt = value;
			}
		}
	}

	public double costActual
	{
		get
		{
			return m_costActual;
		}
		set
		{
			if (value != m_costActual)
			{
				SetDirty(23, fset: true);
				m_costActual = value;
			}
		}
	}

	public double costActualOvt
	{
		get
		{
			return m_costActualOvt;
		}
		set
		{
			if (value != m_costActualOvt)
			{
				SetDirty(24, fset: true);
				m_costActualOvt = value;
			}
		}
	}

	public short consType
	{
		get
		{
			return m_consType;
		}
		set
		{
			if (value != m_consType)
			{
				SetDirty(3, fset: true);
				m_consType = value;
			}
		}
	}

	public string name
	{
		get
		{
			return m_name;
		}
		set
		{
			if (string.Compare(value, m_name, StringComparison.Ordinal) != 0)
			{
				SetDirty(27, fset: true);
				m_name = value;
			}
		}
	}

	public double optindx
	{
		get
		{
			return m_optindx;
		}
		set
		{
			if (m_optindx != value)
			{
				SetDirty(28, fset: true);
				m_optindx = value;
			}
		}
	}

	public bool fSummary
	{
		get
		{
			return m_fSummary;
		}
		set
		{
			if (m_fSummary != value)
			{
				SetDirty(71, fset: true);
				m_fSummary = value;
			}
		}
	}

	public bool fCostIsValid
	{
		get
		{
			return m_fCostIsValid;
		}
		set
		{
			if (value != m_fCostIsValid)
			{
				m_fCostIsValid = value;
				SetDirty(33, fset: true);
			}
		}
	}

	public ByteArray publishedNotes
	{
		get
		{
			return m_publishedNotes;
		}
		set
		{
			if (value != m_publishedNotes)
			{
				m_publishedNotes = value;
				SetDirty(42, fset: true);
			}
		}
	}

	public Guid publishedGuid
	{
		get
		{
			return m_publishedGuid;
		}
		set
		{
			if (value != m_publishedGuid)
			{
				m_publishedGuid = value;
				SetDirty(43, fset: true);
			}
		}
	}

	public bool fIsMarked
	{
		get
		{
			return m_fIsMarked;
		}
		set
		{
			if (value != m_fIsMarked)
			{
				m_fIsMarked = value;
				SetDirty(45, fset: true);
			}
		}
	}

	public bool fNewTask
	{
		get
		{
			return m_fNewTask;
		}
		set
		{
			if (value != m_fNewTask)
			{
				m_fNewTask = value;
				SetDirty(46, fset: true);
			}
		}
	}

	public short outlineLevel
	{
		get
		{
			return m_outlineLevel;
		}
		set
		{
			if (value != m_outlineLevel)
			{
				m_outlineLevel = value;
				SetDirty(47, fset: true);
			}
		}
	}

	public string outlineNumber
	{
		get
		{
			return m_outlineNumber;
		}
		set
		{
			if (value != m_outlineNumber)
			{
				m_outlineNumber = value;
				SetDirty(48, fset: true);
			}
		}
	}

	public int displayId
	{
		get
		{
			return m_displayId;
		}
		set
		{
			if (value != m_displayId)
			{
				m_displayId = value;
				SetDirty(49, fset: true);
			}
		}
	}

	public int winprojUniqueId
	{
		get
		{
			return m_winprojUniqueId;
		}
		set
		{
			if (value != m_winprojUniqueId)
			{
				m_winprojUniqueId = value;
				SetDirty(52, fset: true);
			}
		}
	}

	public string wbs
	{
		get
		{
			return m_wbs;
		}
		set
		{
			if (value != m_wbs)
			{
				m_wbs = value;
				SetDirty(53, fset: true);
			}
		}
	}

	public double pctComplete
	{
		get
		{
			return m_pctComplete;
		}
		set
		{
			if (value != m_pctComplete)
			{
				m_pctComplete = value;
				SetDirty(34, fset: true);
			}
		}
	}

	public double pctWrkComplete
	{
		get
		{
			return m_pctWrkComplete;
		}
		set
		{
			if (value != m_pctWrkComplete)
			{
				m_pctWrkComplete = value;
				SetDirty(35, fset: true);
			}
		}
	}

	public double phyPctComplete
	{
		get
		{
			return m_phyPctComplete;
		}
		set
		{
			if (value != m_phyPctComplete)
			{
				m_phyPctComplete = value;
				SetDirty(36, fset: true);
			}
		}
	}

	public bool fAssnRollup
	{
		get
		{
			return m_fAssnRollup;
		}
		set
		{
			if (value != m_fAssnRollup)
			{
				m_fAssnRollup = value;
				SetDirty(37, fset: true);
			}
		}
	}

	public bool Rolledup
	{
		set
		{
			if (value != m_fRolledup)
			{
				m_fRolledup = value;
				SetDirty(72, fset: true);
			}
		}
	}

	public bool EffortDriven
	{
		get
		{
			return m_fEffortDriven;
		}
		set
		{
			if (value != m_fEffortDriven)
			{
				m_fEffortDriven = value;
				SetDirty(55, fset: true);
			}
		}
	}

	public bool External
	{
		set
		{
			if (value != m_fExternal)
			{
				m_fExternal = value;
				SetDirty(73, fset: true);
			}
		}
	}

	public bool LevelingAdjustsAssignment
	{
		set
		{
			if (value != m_fLevelingAdjustsAssignment)
			{
				m_fLevelingAdjustsAssignment = value;
				SetDirty(59, fset: true);
			}
		}
	}

	public Guid mgrGuid
	{
		get
		{
			return m_mgrGuid;
		}
		set
		{
			m_mgrGuid = value;
		}
	}

	public bool fOvertimeValid
	{
		get
		{
			return m_fOvertimeValid;
		}
		set
		{
			m_fOvertimeValid = value;
		}
	}

	public bool fSubProj
	{
		get
		{
			return m_fSubProj;
		}
		set
		{
			m_fSubProj = value;
		}
	}

	public IEnumerable<AssnNode> taskAssns { get; private set; }

	public short type
	{
		get
		{
			return m_type;
		}
		set
		{
			if (value != m_type)
			{
				m_type = value;
				m_fFixedDur = m_type == 1;
				m_fFixedWork = m_type == 2;
				SetDirty(41, fset: true);
			}
		}
	}

	public Guid parentGuid
	{
		get
		{
			return m_parentGuid;
		}
		set
		{
			if (value != m_parentGuid)
			{
				m_parentGuid = value;
				SetDirty(44, fset: true);
			}
		}
	}

	public bool fMilestone
	{
		get
		{
			return m_fMilestone;
		}
		set
		{
			if (value != m_fMilestone)
			{
				m_fMilestone = value;
				SetDirty(54, fset: true);
			}
		}
	}

	public bool fElapsed
	{
		get
		{
			return m_fElapsed;
		}
		set
		{
			if (value != m_fElapsed)
			{
				m_fElapsed = value;
				SetDirty(38, fset: true);
			}
		}
	}

	public bool fFixedDur => m_fFixedDur;

	public bool fFixedWork => m_fFixedWork;

	public bool fADurValid
	{
		get
		{
			return m_fADurValid;
		}
		set
		{
			if (m_fADurValid != value)
			{
				m_fADurValid = value;
			}
		}
	}

	public bool fResumeValid
	{
		get
		{
			return m_fResumeValid;
		}
		set
		{
			if (m_fResumeValid != value)
			{
				m_fResumeValid = value;
			}
		}
	}

	public double fixedCost
	{
		get
		{
			return m_fixedCost;
		}
		set
		{
			if (m_fixedCost != value)
			{
				SetDirty(25, fset: true);
				m_fixedCost = value;
			}
		}
	}

	public short fixedCostAccrual
	{
		get
		{
			return m_fixedCostAccrual;
		}
		set
		{
			if (m_fixedCostAccrual != value)
			{
				SetDirty(26, fset: true);
				m_fixedCostAccrual = value;
			}
		}
	}

	public double wrkRegular
	{
		get
		{
			return m_wrkRegular;
		}
		set
		{
			if (value != m_wrkRegular)
			{
				SetDirty(39, fset: true);
				m_wrkRegular = value;
			}
		}
	}

	public double wrkOvertime
	{
		get
		{
			return m_wrkOvertime;
		}
		set
		{
			if (value != m_wrkOvertime)
			{
				SetDirty(5, fset: true);
				m_wrkOvertime = value;
			}
		}
	}

	public double costRegular
	{
		get
		{
			return m_costRegular;
		}
		set
		{
			if (value != m_costRegular)
			{
				SetDirty(40, fset: true);
				m_costRegular = value;
			}
		}
	}

	public double costOvertime
	{
		get
		{
			return m_costOvertime;
		}
		set
		{
			if (value != m_costOvertime)
			{
				SetDirty(20, fset: true);
				m_costOvertime = value;
			}
		}
	}

	public double budgetWork
	{
		get
		{
			return m_budgetWork;
		}
		set
		{
			m_budgetWork = value;
			SetDirty(50, fset: true);
		}
	}

	public double budgetCost
	{
		get
		{
			return m_budgetCost;
		}
		set
		{
			m_budgetCost = value;
			SetDirty(51, fset: true);
		}
	}

	public bool fIsBaselinesLoaded
	{
		get
		{
			return m_fIsBaselinesLoaded;
		}
		set
		{
			m_fIsBaselinesLoaded = value;
		}
	}

	public bool fActive
	{
		get
		{
			return m_fActive;
		}
		set
		{
			if (value != m_fActive)
			{
				m_fActive = value;
				SetDirty(63, fset: true);
			}
		}
	}

	public bool fFreeform
	{
		get
		{
			return m_fFreeform;
		}
		set
		{
			if (value != m_fFreeform)
			{
				m_fFreeform = value;
				SetDirty(64, fset: true);
			}
		}
	}

	public string freeformStartString
	{
		get
		{
			return m_freeformStartString;
		}
		set
		{
			if (value != m_freeformStartString)
			{
				m_freeformStartString = value;
				SetDirty(68, fset: true);
			}
		}
	}

	public bool fFreeformStartStringNull => m_freeformStartString == null;

	public string freeformFinishString
	{
		get
		{
			return m_freeformFinishString;
		}
		set
		{
			if (value != m_freeformFinishString)
			{
				m_freeformFinishString = value;
				SetDirty(69, fset: true);
			}
		}
	}

	public bool fFreeformFinishStringNull => m_freeformFinishString == null;

	public string freeformDurationString
	{
		get
		{
			return m_freeformDurationString;
		}
		set
		{
			if (value != m_freeformDurationString)
			{
				m_freeformDurationString = value;
				SetDirty(70, fset: true);
			}
		}
	}

	public bool fFreeformDurationStringNull => m_freeformDurationString == null;

	public DateTime dtFreeformStart
	{
		get
		{
			return m_dtFreeformStart;
		}
		set
		{
			if (value != m_dtFreeformStart)
			{
				m_dtFreeformStart = value;
				SetDirty(10, fset: true);
			}
		}
	}

	public int Priority
	{
		get
		{
			return m_Priority;
		}
		set
		{
			if (value != m_Priority)
			{
				m_Priority = value;
				SetDirty(61, fset: true);
			}
		}
	}

	public DateTime dtFreeformFinish
	{
		get
		{
			return m_dtFreeformFinish;
		}
		set
		{
			if (value != m_dtFreeformFinish)
			{
				m_dtFreeformFinish = value;
				SetDirty(11, fset: true);
			}
		}
	}

	public RelTime durFreeform
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_durFreeform;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (value != m_durFreeform)
			{
				m_durFreeform = value;
				SetDirty(29, fset: true);
			}
		}
	}

	public short durFreeformFormat
	{
		get
		{
			return m_durFreeformFormat;
		}
		set
		{
			if (value != m_durFreeformFormat)
			{
				m_durFreeformFormat = value;
				SetDirty(32, fset: true);
			}
		}
	}

	public bool fHasRealAssn
	{
		get
		{
			return m_fHasRealAssn;
		}
		set
		{
			m_fHasRealAssn = value;
		}
	}

	public TaskNode(Guid guid)
		: base(1, guid, 76)
	{
	}

	public TaskNode(ITaskData data)
		: base(1, data.taskGuid, 76)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		m_calGuid = data.calGuid;
		m_wrkActual = data.wrkActual;
		m_wrkActualOvt = data.wrkActualOvt;
		m_wrkOvertime = data.wrkOvt;
		m_wrkRegular = data.wrkRegular;
		m_wrkRemaining = data.wrkRemaining;
		m_wrkRemainingOvt = data.wrkRemainingOvt;
		m_wrkTotal = data.wrkTotal;
		m_dtStart = data.dtStart;
		m_dtFinish = data.dtFinish;
		m_dtStop = data.dtStop;
		m_dtResume = data.dtResume;
		m_dtActualStart = data.dtActualStart;
		m_dtActualFinish = data.dtActualFinish;
		m_dtConstraint = data.dtConstraint;
		m_dtDeadline = data.dtDeadline;
		m_durTotal = data.durTotal;
		m_durActual = data.durActual;
		m_durRemaining = data.durRemaining;
		m_durDelay = data.durDelay;
		m_costActual = data.costActual;
		m_costActualOvt = data.costActualOvt;
		m_costOvertime = data.costOvt;
		m_costRegular = data.costRegular;
		m_costRemaining = data.costRemaining;
		m_costRemainingOvt = data.costRemainingOvt;
		m_costTotal = data.costTotal;
		m_hwdtb = (CturWork)data.hwdtb;
		m_hawdtb = (CturWork)data.hawdtb;
		m_durFormat = data.durFormat;
		m_consType = data.consType;
		m_name = data.name;
		m_optindx = data.optindx;
		m_fSummary = data.fSummary;
		m_type = data.type;
		m_fFixedDur = m_type == 1;
		m_fFixedWork = m_type == 2;
		m_fSubProj = data.fSubProj;
		m_fMilestone = data.fMilestone;
		m_fElapsed = data.fElapsed;
		m_parentGuid = data.parentGuid;
		m_pctComplete = data.pctComplete;
		m_pctWrkComplete = data.pctWrkComplete;
		m_phyPctComplete = data.phyPctComplete;
		m_fAssnRollup = data.fAssnRollup;
		m_fCostIsValid = data.fCostIsValid;
		m_fixedCost = data.fixedCost;
		m_fixedCostAccrual = data.fixedCostAccrual;
		m_publishedNotes = data.publishedNotes;
		m_publishedGuid = data.publishedGuid;
		m_fIsMarked = data.fIsMarked;
		m_fNewTask = data.fNewTask;
		m_outlineLevel = data.outlineLevel;
		m_outlineNumber = data.outlineNumber;
		m_displayId = data.displayId;
		m_winprojUniqueId = data.winprojUniqueId;
		m_wbs = data.wbs;
		m_fIgnoreResourceCalendar = data.fIgnoreResourceCalendar;
		m_linkedIssues = data.linkedIssues;
		m_linkedDocs = data.linkedDocs;
		m_linkedRisks = data.linkedRisks;
		m_linkedOther = data.linkedOther;
		m_budgetWork = data.workBudget;
		m_budgetCost = data.costBudget;
		m_baselines = data.baselines;
		m_fActive = data.fActive;
		m_fFreeform = data.fFreeform;
		m_dtFreeformStart = data.dtFreeformStart;
		m_dtFreeformFinish = data.dtFreeformFinish;
		m_durFreeform = data.durFreeform;
		m_durFreeformFormat = data.durFreeformFormat;
		m_freeformStartString = data.freeformStartString;
		m_freeformFinishString = data.freeformFinishString;
		m_freeformDurationString = data.freeformDurationString;
		m_Priority = data.Priority;
		m_fEffortDriven = data.EffortDriven;
		m_fRolledup = data.Rolledup;
		m_fExternal = data.External;
		m_fLevelingAdjustsAssignment = data.LevelingAdjustsAssignment;
		m_fIsBaselinesLoaded = m_baselines != null;
		m_fADurValid = true;
		m_fResumeValid = true;
		m_mgrGuid = data.mgrGuid;
		CopyCustomFieldsTo(data);
		SetDirtyAll(fset: false);
	}

	public void GetTaskData(ITaskData data)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		data.taskGuid = base.guid;
		data.calGuid = calGuid;
		data.wrkActual = wrkActual;
		data.wrkActualOvt = wrkActualOvt;
		data.wrkOvt = wrkOvertime;
		data.wrkRegular = wrkRegular;
		data.wrkRemaining = wrkRemaining;
		data.wrkRemainingOvt = wrkRemainingOvt;
		data.wrkTotal = wrkTotal;
		data.dtStart = dtStart;
		data.dtFinish = dtFinish;
		data.dtStop = dtStop;
		data.dtResume = dtResume;
		data.dtActualStart = dtActualStart;
		data.dtActualFinish = dtActualFinish;
		data.dtConstraint = dtConstraint;
		data.durTotal = durTotal;
		data.durActual = durActual;
		data.durRemaining = durRemaining;
		data.durDelay = durDelay;
		data.costActual = costActual;
		data.costActualOvt = costActualOvt;
		data.costOvt = costOvertime;
		data.costRegular = costRegular;
		data.costRemaining = costRemaining;
		data.costRemainingOvt = costRemainingOvt;
		data.costTotal = costTotal;
		data.hwdtb = remainingWorkContour;
		data.hawdtb = actualWorkContour;
		data.durFormat = durFormat;
		data.consType = consType;
		data.name = name;
		data.optindx = optindx;
		data.fSummary = fSummary;
		data.type = type;
		data.fSubProj = fSubProj;
		data.fMilestone = fMilestone;
		data.fElapsed = fElapsed;
		data.parentGuid = parentGuid;
		data.pctComplete = pctComplete;
		data.pctWrkComplete = pctWrkComplete;
		data.phyPctComplete = m_phyPctComplete;
		data.fAssnRollup = fAssnRollup;
		data.fCostIsValid = fCostIsValid;
		data.fixedCost = fixedCost;
		data.fixedCostAccrual = fixedCostAccrual;
		data.publishedNotes = m_publishedNotes;
		data.publishedGuid = m_publishedGuid;
		data.fIsMarked = m_fIsMarked;
		data.fNewTask = m_fNewTask;
		data.outlineLevel = m_outlineLevel;
		data.outlineNumber = m_outlineNumber;
		data.displayId = m_displayId;
		data.winprojUniqueId = m_winprojUniqueId;
		data.wbs = m_wbs;
		data.fIgnoreResourceCalendar = m_fIgnoreResourceCalendar;
		data.linkedIssues = m_linkedIssues;
		data.linkedDocs = m_linkedDocs;
		data.linkedRisks = m_linkedRisks;
		data.linkedOther = m_linkedOther;
		data.workBudget = m_budgetWork;
		data.costBudget = m_budgetCost;
		data.baselines = m_baselines;
		data.fActive = m_fActive;
		data.fFreeform = m_fFreeform;
		data.dtFreeformStart = m_dtFreeformStart;
		data.dtFreeformFinish = m_dtFreeformFinish;
		data.durFreeform = m_durFreeform;
		data.durFreeformFormat = m_durFreeformFormat;
		data.freeformStartString = m_freeformStartString;
		data.freeformFinishString = m_freeformFinishString;
		data.freeformDurationString = m_freeformDurationString;
		data.dtDeadline = m_dtDeadline;
		data.Priority = m_Priority;
		data.Rolledup = m_fRolledup;
		data.EffortDriven = m_fEffortDriven;
		data.External = m_fExternal;
		data.LevelingAdjustsAssignment = m_fLevelingAdjustsAssignment;
		data.mgrGuid = m_mgrGuid;
		foreach (KeyValuePair<Guid, object> customFieldValue in base.CustomFieldValues)
		{
			data.SetCustomFieldValue(customFieldValue.Key, customFieldValue.Value, multivalued: false);
		}
	}

	public ITaskData GetTaskData()
	{
		ITaskData taskData = new TaskData();
		GetTaskData(taskData);
		return taskData;
	}

	public void SetTaskBaselines(ITaskData data)
	{
		m_baselines = data.baselines;
		m_fIsBaselinesLoaded = true;
		if (m_baselines != null)
		{
			for (short num = 0; num <= 10; num++)
			{
				GetBaseline(num);
			}
		}
	}

	public override string ToString()
	{
		return name;
	}

	public void WithAssns(IEnumerable<AssnNode> taskAssns, Action action)
	{
		IEnumerable<AssnNode> enumerable = this.taskAssns;
		if (enumerable != null)
		{
			Func<StringBuilder, Guid, StringBuilder> func = (StringBuilder s, Guid g) => ((s.Length == 0) ? s : s.Append(", ")).Append(g);
			ULS.SendTraceTag(1731475041u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Unexpected nested call to TaskNode.WithAssns.  Previous assignment list: [{0}].  This assignment list: [{1}]", enumerable.Select((AssnNode a) => a.guid).Aggregate(new StringBuilder(), func), taskAssns.Select((AssnNode a) => a.guid).Aggregate(new StringBuilder(), func));
		}
		this.taskAssns = taskAssns;
		try
		{
			action();
		}
		finally
		{
			this.taskAssns = enumerable;
		}
	}

	public Baseline GetBaseline(short i)
	{
		if (m_baselines != null && i >= 0 && i <= 10)
		{
			return m_baselines[i];
		}
		return null;
	}
}
