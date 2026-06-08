using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Assignments;

[Serializable]
internal class AssnNode : ProjNode, ICloneable
{
	private Guid m_taskGuid;

	private Guid m_rscGuid;

	private Guid m_projGuid;

	private Guid m_mgrGuid;

	private Guid m_ownerGuid;

	private double m_wrkTotal;

	private double m_wrkRemaining;

	private double m_wrkRemainingOvt;

	private double m_wrkActual;

	private double m_wrkActualOvt;

	private double m_wrkActualForSRA;

	private double m_wrkActualOvtForSRA;

	private DateTime m_dtStart;

	private DateTime m_dtFinish;

	private DateTime m_dtStop;

	private DateTime m_dtResume;

	private DateTime m_dtActualStart;

	private DateTime m_dtActualFinish;

	private RelTime m_durDelay;

	private double m_costTotal;

	private double m_costRemaining;

	private double m_costRemainingOvt;

	private double m_costActual;

	private double m_costActualOvt;

	private CturWork m_hwdtb;

	private CturWork m_hawdtb;

	private CturWork m_hawdtbOvt;

	private CturWork m_hawdtbForSRA;

	private CturWork m_hawdtbOvtForSRA;

	private CturCost m_hcostActual;

	private CturRate m_rateCost;

	private double m_budgetWork;

	private double m_budgetCost;

	private CturWork m_hWorkBudget;

	private CturCost m_hCostBudget;

	private ContourExceptions m_actualExcept;

	private ContourExceptions m_remainingExcept;

	private double m_units;

	private RelTime m_levelingDelay;

	private bool m_fMaterial;

	private bool m_fWork;

	private bool m_fCost;

	private short m_rateTable;

	private string m_name;

	private double m_pctWrkComplete;

	private bool m_fCostIsValid;

	private int m_trackingMode;

	private Guid m_assnStatus;

	private bool m_fUpdateNeeded;

	private string m_submitNote;

	private bool m_fIsDeleted;

	private bool m_fIsNew;

	private int m_approvalStatus;

	private bool m_fIsUpdated;

	private bool m_fIsInConflict;

	private bool m_fRemovedByRes;

	private bool m_fLockedByMgr;

	private short m_rateScale;

	private bool m_fIsConfirmed;

	private bool m_fNewAssn;

	private bool m_fResponsePending;

	private short m_bookingType;

	private bool m_fIsOverallocated;

	private DateTime m_submittedOn;

	private int m_revisionCounter;

	private bool m_fIsDelegated;

	private int m_taskManagementFlags;

	private bool m_fIsBaselinesLoaded;

	private Baseline[] m_baselines;

	private bool m_fCostIsEdited;

	private double m_wrkRegular;

	private double m_wrkOvertime;

	private double m_costRegular;

	private double m_costOvertime;

	private bool m_fEmptyCostTable;

	private bool m_fInternalIgnoreResourceCalendar;

	[NonSerialized]
	private WorkSpanFromAssnsCache m_workSpanFromAssnsCache;

	[NonSerialized]
	private CalendarFunctionality m_calCache;

	public Guid taskGuid
	{
		get
		{
			return m_taskGuid;
		}
		set
		{
			if (value != m_taskGuid)
			{
				SetDirty(2, fset: true);
				m_taskGuid = value;
				m_fInternalIgnoreResourceCalendar = false;
			}
		}
	}

	public Guid rscGuid
	{
		get
		{
			return m_rscGuid;
		}
		set
		{
			if (value != m_rscGuid)
			{
				SetDirty(3, fset: true);
				m_rscGuid = value;
				m_fInternalIgnoreResourceCalendar = false;
			}
		}
	}

	public Guid projGuid
	{
		get
		{
			return m_projGuid;
		}
		set
		{
			if (value != m_projGuid)
			{
				SetDirty(4, fset: true);
				m_projGuid = value;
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
			if (value != m_mgrGuid)
			{
				SetDirty(5, fset: true);
				m_mgrGuid = value;
			}
		}
	}

	public Guid ownerGuid
	{
		get
		{
			return m_ownerGuid;
		}
		set
		{
			if (value != m_ownerGuid)
			{
				SetDirty(56, fset: true);
				m_ownerGuid = value;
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
			if ((value != null && ((Int64Contour)value).SegmentCount != 0) || (m_hwdtb != null && ((Int64Contour)m_hwdtb).SegmentCount != 0))
			{
				SetDirty(25, fset: true);
			}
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
			if ((value != null && ((Int64Contour)value).SegmentCount != 0) || (m_hawdtb != null && ((Int64Contour)m_hawdtb).SegmentCount != 0))
			{
				SetDirty(26, fset: true);
			}
			m_hawdtb = value;
		}
	}

	public CturWork actualOvtWorkContour
	{
		get
		{
			return m_hawdtbOvt;
		}
		set
		{
			if ((value != null && ((Int64Contour)value).SegmentCount != 0) || (m_hawdtbOvt != null && ((Int64Contour)m_hawdtbOvt).SegmentCount != 0))
			{
				SetDirty(27, fset: true);
			}
			m_hawdtbOvt = value;
		}
	}

	public CturWork actualWorkContourForSRA
	{
		get
		{
			return m_hawdtbForSRA;
		}
		set
		{
			m_hawdtbForSRA = value;
			SetDirty(38, fset: true);
		}
	}

	public CturWork actualOvtWorkContourForSRA
	{
		get
		{
			return m_hawdtbOvtForSRA;
		}
		set
		{
			m_hawdtbOvtForSRA = value;
			SetDirty(39, fset: true);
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
			SetDirty(59, fset: true);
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
			SetDirty(60, fset: true);
		}
	}

	public CturWork hWorkBudget
	{
		get
		{
			return m_hWorkBudget;
		}
		set
		{
			m_hWorkBudget = value;
			SetDirty(61, fset: true);
		}
	}

	public CturCost hCostBudget
	{
		get
		{
			return m_hCostBudget;
		}
		set
		{
			m_hCostBudget = value;
			SetDirty(62, fset: true);
		}
	}

	public CturCost actualCostContour
	{
		get
		{
			return m_hcostActual;
		}
		set
		{
			m_hcostActual = value;
			SetDirty(30, fset: true);
		}
	}

	public CturRate rateCost
	{
		get
		{
			return m_rateCost;
		}
		set
		{
			m_rateCost = value;
		}
	}

	public ContourExceptions actualExceptions
	{
		get
		{
			return m_actualExcept;
		}
		set
		{
			if ((value != null && value.NumExceptions != 0) || (m_actualExcept != null && m_actualExcept.NumExceptions != 0))
			{
				SetDirty(31, fset: true);
			}
			m_actualExcept = value;
		}
	}

	public ContourExceptions exceptions
	{
		get
		{
			ULS.ShipAssertTag(926315887u, ULSCat.msoulscat_PS_ProjectOperations, actualExceptions == null || actualExceptions.NumExceptions == 0 || remainingExceptions == null || remainingExceptions.NumExceptions == 0);
			if (actualExceptions != null && actualExceptions.NumExceptions != 0)
			{
				return actualExceptions;
			}
			return remainingExceptions;
		}
	}

	public ContourExceptions remainingExceptions
	{
		get
		{
			return m_remainingExcept;
		}
		set
		{
			m_remainingExcept = value;
			SetDirty(31, fset: true);
		}
	}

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
				SetDirty(6, fset: true);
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
				SetDirty(8, fset: true);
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
				SetDirty(9, fset: true);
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
				SetDirty(10, fset: true);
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
				SetDirty(11, fset: true);
				m_wrkActualOvt = value;
			}
		}
	}

	public double wrkActualForSRA
	{
		get
		{
			return m_wrkActualForSRA;
		}
		set
		{
			if (value != m_wrkActualForSRA)
			{
				SetDirty(36, fset: true);
				m_wrkActualForSRA = value;
			}
		}
	}

	public double wrkActualOvtForSRA
	{
		get
		{
			return m_wrkActualOvtForSRA;
		}
		set
		{
			if (value != m_wrkActualOvtForSRA)
			{
				SetDirty(37, fset: true);
				m_wrkActualOvtForSRA = value;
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
				SetDirty(12, fset: true);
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
				SetDirty(13, fset: true);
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
				SetDirty(14, fset: true);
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
				SetDirty(15, fset: true);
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
				SetDirty(16, fset: true);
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
				SetDirty(17, fset: true);
				m_dtActualFinish = value;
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
				SetDirty(18, fset: true);
				m_durDelay = value;
			}
		}
	}

	public RelTime levelingDelay
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_levelingDelay;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (value != m_levelingDelay)
			{
				m_levelingDelay = value;
				SetDirty(44, fset: true);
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
				fEmptyCostTable = m_costTotal == 0.0;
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

	public bool fMaterial
	{
		get
		{
			return m_fMaterial;
		}
		set
		{
			m_fMaterial = value;
		}
	}

	public bool fWork
	{
		get
		{
			return m_fWork;
		}
		set
		{
			m_fWork = value;
		}
	}

	public bool fCost
	{
		get
		{
			return m_fCost;
		}
		set
		{
			m_fCost = value;
		}
	}

	public short rateTable
	{
		get
		{
			return m_rateTable;
		}
		set
		{
			if (value != m_rateTable)
			{
				SetDirty(32, fset: true);
				m_rateTable = value;
			}
		}
	}

	public double units
	{
		get
		{
			return m_units;
		}
		set
		{
			SetDirty(35, fset: true);
			m_units = value;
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
				SetDirty(28, fset: true);
			}
		}
	}

	public bool fCostIsEdited
	{
		get
		{
			if (m_fCostIsEdited)
			{
				return !m_fCost;
			}
			return false;
		}
		set
		{
			if (value != m_fCostIsEdited)
			{
				m_fCostIsEdited = value;
				SetDirty(29, fset: true);
			}
		}
	}

	public bool fEmptyCostTable
	{
		get
		{
			return m_fEmptyCostTable;
		}
		set
		{
			if (value != m_fEmptyCostTable)
			{
				m_fEmptyCostTable = value;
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
				SetDirty(42, fset: true);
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
				SetDirty(7, fset: true);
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
				SetDirty(43, fset: true);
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
				SetDirty(33, fset: true);
				m_name = value;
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
				SetDirty(34, fset: true);
			}
		}
	}

	public bool SysIgnoreResourceCalendar => m_fInternalIgnoreResourceCalendar;

	public int TrackingMode
	{
		get
		{
			return m_trackingMode;
		}
		set
		{
			if (value != m_trackingMode)
			{
				m_trackingMode = value;
				SetDirty(40, fset: true);
			}
		}
	}

	public int taskManagementFlags
	{
		get
		{
			return m_taskManagementFlags;
		}
		set
		{
			if (value != m_taskManagementFlags)
			{
				m_taskManagementFlags = value;
				SetDirty(63, fset: true);
			}
		}
	}

	public bool fIsDelegated
	{
		get
		{
			return m_fIsDelegated;
		}
		set
		{
			if (value != m_fIsDelegated)
			{
				m_fIsDelegated = value;
				SetDirty(64, fset: true);
			}
		}
	}

	public Guid AssnStatus
	{
		get
		{
			return m_assnStatus;
		}
		set
		{
			if (value != m_assnStatus)
			{
				m_assnStatus = value;
				SetDirty(41, fset: true);
			}
		}
	}

	public bool fUpdateNeeded
	{
		get
		{
			return m_fUpdateNeeded;
		}
		set
		{
			if (value != m_fUpdateNeeded)
			{
				m_fUpdateNeeded = value;
				SetDirty(46, fset: true);
			}
		}
	}

	public string submitNote
	{
		get
		{
			return m_submitNote;
		}
		set
		{
			if (value != m_submitNote)
			{
				m_submitNote = value;
				SetDirty(47, fset: true);
			}
		}
	}

	public bool fIsDeleted
	{
		get
		{
			return m_fIsDeleted;
		}
		set
		{
			if (value != m_fIsDeleted)
			{
				m_fIsDeleted = value;
				SetDirty(48, fset: true);
			}
		}
	}

	public bool fIsNew
	{
		get
		{
			return m_fIsNew;
		}
		set
		{
			if (value != m_fIsNew)
			{
				m_fIsNew = value;
				SetDirty(49, fset: true);
				m_fNewAssn = value;
				SetDirty(57, fset: true);
			}
		}
	}

	public int approvalStatus
	{
		get
		{
			return m_approvalStatus;
		}
		set
		{
			if (value != m_approvalStatus)
			{
				m_approvalStatus = value;
				SetDirty(50, fset: true);
			}
		}
	}

	public bool fIsUpdated
	{
		get
		{
			return m_fIsUpdated;
		}
		set
		{
			if (value != m_fIsUpdated)
			{
				m_fIsUpdated = value;
				SetDirty(51, fset: true);
			}
		}
	}

	public bool fIsInConflict
	{
		get
		{
			return m_fIsInConflict;
		}
		set
		{
			if (value != m_fIsInConflict)
			{
				m_fIsInConflict = value;
				SetDirty(52, fset: true);
			}
		}
	}

	public bool fRemovedByRes
	{
		get
		{
			return m_fRemovedByRes;
		}
		set
		{
			if (value != m_fRemovedByRes)
			{
				m_fRemovedByRes = value;
				SetDirty(53, fset: true);
			}
		}
	}

	public bool fLockedByMgr
	{
		get
		{
			return m_fLockedByMgr;
		}
		set
		{
			if (value != m_fLockedByMgr)
			{
				m_fLockedByMgr = value;
				SetDirty(54, fset: true);
			}
		}
	}

	public short rateScale
	{
		get
		{
			return m_rateScale;
		}
		set
		{
			if (value != m_rateScale)
			{
				m_rateScale = value;
				SetDirty(45, fset: true);
			}
		}
	}

	public bool fIsConfirmed
	{
		get
		{
			return m_fIsConfirmed;
		}
		set
		{
			if (value != m_fIsConfirmed)
			{
				m_fIsConfirmed = value;
				SetDirty(55, fset: true);
			}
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

	public bool fNewAssn
	{
		get
		{
			return m_fNewAssn;
		}
		set
		{
			if (value != m_fNewAssn)
			{
				m_fNewAssn = value;
				SetDirty(57, fset: true);
				m_fIsNew = value;
				SetDirty(49, fset: true);
			}
		}
	}

	public short bookingType
	{
		get
		{
			return m_bookingType;
		}
		set
		{
			m_bookingType = value;
		}
	}

	public bool fIsOverallocated
	{
		get
		{
			return m_fIsOverallocated;
		}
		set
		{
			m_fIsOverallocated = value;
		}
	}

	public DateTime submittedOn
	{
		get
		{
			return m_submittedOn;
		}
		set
		{
			m_submittedOn = value;
		}
	}

	public int revisionCounter
	{
		get
		{
			return m_revisionCounter;
		}
		set
		{
			m_revisionCounter = value;
		}
	}

	public WorkSpanFromAssnsCache workSpanFromAssnsCache
	{
		get
		{
			return m_workSpanFromAssnsCache;
		}
		set
		{
			m_workSpanFromAssnsCache = value;
		}
	}

	public CalendarFunctionality calCache
	{
		get
		{
			return m_calCache;
		}
		set
		{
			m_calCache = value;
		}
	}

	public AssnNode(Guid guid)
		: base(3, guid, 77)
	{
		ClearAssn();
	}

	public void ClearAssn()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		m_dtStart = WinConst.s_bad_date;
		m_dtFinish = WinConst.s_bad_date;
		m_dtStop = WinConst.s_bad_date;
		m_dtResume = WinConst.s_bad_date;
		m_dtActualStart = WinConst.s_bad_date;
		m_dtActualFinish = WinConst.s_bad_date;
		m_units = 10000.0;
		m_levelingDelay = WinConst.s_zero_duration;
		m_hwdtb = null;
		m_hawdtb = null;
		m_hawdtbOvt = null;
		m_hcostActual = null;
		m_hawdtbForSRA = null;
		m_hawdtbOvtForSRA = null;
		m_budgetWork = 0.0;
		m_budgetCost = 0.0;
		m_hWorkBudget = null;
		m_hCostBudget = null;
		m_actualExcept = null;
		m_remainingExcept = null;
		m_fCostIsValid = true;
		m_fCostIsEdited = false;
		m_fEmptyCostTable = true;
		m_fMaterial = false;
		m_fWork = true;
		m_fCost = false;
		m_rateTable = 0;
		m_wrkTotal = 0.0;
		m_wrkRemaining = 0.0;
		m_wrkRemainingOvt = 0.0;
		m_wrkActual = 0.0;
		m_wrkActualOvt = 0.0;
		m_wrkActualForSRA = 0.0;
		m_wrkActualOvtForSRA = 0.0;
		m_trackingMode = 0;
		m_assnStatus = Guid.Empty;
		m_fUpdateNeeded = false;
		m_submitNote = null;
		m_fIsDeleted = false;
		m_fIsNew = false;
		m_approvalStatus = 0;
		m_fIsUpdated = false;
		m_fIsInConflict = false;
		m_fRemovedByRes = false;
		m_fLockedByMgr = false;
		m_rateScale = 0;
		m_fIsConfirmed = false;
		m_fIsBaselinesLoaded = false;
		m_baselines = null;
		m_fNewAssn = false;
		m_fResponsePending = false;
		m_bookingType = 0;
		m_submittedOn = WinConst.s_bad_date;
		m_revisionCounter = -1;
		m_fIsDelegated = false;
		m_taskManagementFlags = 0;
	}

	public AssnNode(IAssnData data)
		: base(3, data.assnGuid, 77)
	{
		SetAssnData(data);
	}

	public void SetAssnData(IAssnData data)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		m_taskGuid = data.taskGuid;
		m_rscGuid = data.rscGuid;
		m_projGuid = data.projGuid;
		m_mgrGuid = data.mgrGuid;
		m_ownerGuid = data.ownerGuid;
		m_name = data.name;
		m_wrkActual = data.wrkActual;
		m_wrkActualForSRA = data.wrkActualForSRA;
		m_wrkActualOvt = data.wrkActualOvt;
		m_wrkActualOvtForSRA = data.wrkActualOvtForSRA;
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
		m_durDelay = data.durDelay;
		m_costActual = data.costActual;
		m_costActualOvt = data.costActualOvt;
		m_costOvertime = data.costOvt;
		m_costRegular = data.costRegular;
		m_costRemaining = data.costRemaining;
		m_costRemainingOvt = data.costRemainingOvt;
		m_costTotal = data.costTotal;
		m_hwdtb = data.hwdtb;
		m_hawdtb = data.hawdtb;
		m_hawdtbOvt = data.hawdtbOvt;
		m_hawdtbForSRA = data.hawdtbForSRA;
		m_hawdtbOvtForSRA = data.hawdtbOvtForSRA;
		m_hcostActual = data.hcostActual;
		m_rateCost = data.rateCost;
		m_budgetWork = data.workBudget;
		m_budgetCost = data.costBudget;
		m_hWorkBudget = data.hWorkBudget;
		m_hCostBudget = data.hCostBudget;
		m_actualExcept = data.actualExcept;
		m_remainingExcept = data.remainingExcept;
		m_units = data.units;
		m_levelingDelay = data.levelingDelay;
		m_fMaterial = data.fMaterial;
		m_fWork = data.fWork;
		m_fCost = data.fCost;
		m_rateTable = data.rateTable;
		m_pctWrkComplete = data.pctWrkComplete;
		m_fCostIsValid = data.fCostIsValid;
		m_fCostIsEdited = false;
		m_trackingMode = data.trackingMode;
		m_assnStatus = data.assnStatus;
		m_fUpdateNeeded = data.fUpdateNeeded;
		m_submitNote = data.submitNote;
		m_fIsDeleted = data.fIsDeleted;
		m_fIsNew = data.fIsNew;
		m_approvalStatus = data.approvalStatus;
		m_fIsUpdated = data.fIsUpdated;
		m_fIsInConflict = data.fIsInConflict;
		m_fRemovedByRes = data.fRemovedByRes;
		m_fLockedByMgr = data.fLockedByMgr;
		m_fEmptyCostTable = costTotal == 0.0;
		m_rateScale = data.rateScale;
		m_fIsConfirmed = data.fIsConfirmed;
		CopyCustomFieldsTo(data.CustomFields);
		m_baselines = data.baselines;
		m_fIsBaselinesLoaded = m_baselines != null;
		m_fNewAssn = data.fNewAssn;
		m_fResponsePending = data.fResponsePending;
		m_bookingType = data.bookingType;
		m_submittedOn = data.submittedOn;
		m_revisionCounter = data.revisionCounter;
		m_fIsDelegated = data.fIsDelegated;
		m_taskManagementFlags = data.taskManagementFlags;
		m_fIsOverallocated = data.fIsOverallocated;
		m_fInternalIgnoreResourceCalendar = false;
		SetDirtyAll(fset: false);
	}

	public void GetAssnData(IAssnData data)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		data.assnGuid = base.guid;
		data.taskGuid = m_taskGuid;
		data.rscGuid = m_rscGuid;
		data.projGuid = m_projGuid;
		data.mgrGuid = m_mgrGuid;
		data.ownerGuid = m_ownerGuid;
		data.name = m_name;
		data.wrkActual = m_wrkActual;
		data.wrkActualForSRA = m_wrkActualForSRA;
		data.wrkActualOvt = m_wrkActualOvt;
		data.wrkActualOvtForSRA = m_wrkActualOvtForSRA;
		data.wrkOvt = m_wrkOvertime;
		data.wrkRegular = m_wrkRegular;
		data.wrkRemaining = m_wrkRemaining;
		data.wrkRemainingOvt = m_wrkRemainingOvt;
		data.wrkTotal = m_wrkTotal;
		data.dtStart = m_dtStart;
		data.dtFinish = m_dtFinish;
		data.dtStop = m_dtStop;
		data.dtResume = m_dtResume;
		data.dtActualStart = m_dtActualStart;
		data.dtActualFinish = m_dtActualFinish;
		data.durDelay = m_durDelay;
		data.costActual = m_costActual;
		data.costActualOvt = m_costActualOvt;
		data.costOvt = m_costOvertime;
		data.costRemaining = m_costRemaining;
		data.costRemainingOvt = m_costRemainingOvt;
		data.costRegular = m_costRegular;
		data.costTotal = m_costTotal;
		data.hwdtb = m_hwdtb;
		data.hawdtb = m_hawdtb;
		data.hawdtbOvt = m_hawdtbOvt;
		data.hawdtbForSRA = m_hawdtbForSRA;
		data.hawdtbOvtForSRA = m_hawdtbOvtForSRA;
		data.hcostActual = m_hcostActual;
		data.rateCost = m_rateCost;
		data.workBudget = m_budgetWork;
		data.costBudget = m_budgetCost;
		data.hWorkBudget = m_hWorkBudget;
		data.hCostBudget = m_hCostBudget;
		data.actualExcept = m_actualExcept;
		data.remainingExcept = m_remainingExcept;
		data.units = m_units;
		data.levelingDelay = m_levelingDelay;
		data.fMaterial = m_fMaterial;
		data.fWork = m_fWork;
		data.fCost = m_fCost;
		data.rateTable = m_rateTable;
		data.levelingDelay = m_levelingDelay;
		data.pctWrkComplete = m_pctWrkComplete;
		data.fCostIsValid = m_fCostIsValid;
		data.trackingMode = m_trackingMode;
		data.assnStatus = m_assnStatus;
		data.fUpdateNeeded = m_fUpdateNeeded;
		data.submitNote = m_submitNote;
		data.fIsDeleted = m_fIsDeleted;
		data.fIsNew = m_fIsNew;
		data.approvalStatus = m_approvalStatus;
		data.fIsUpdated = m_fIsUpdated;
		data.fIsInConflict = m_fIsInConflict;
		data.fRemovedByRes = m_fRemovedByRes;
		data.fLockedByMgr = m_fLockedByMgr;
		data.rateScale = m_rateScale;
		data.fIsConfirmed = m_fIsConfirmed;
		data.baselines = m_baselines;
		data.fNewAssn = m_fNewAssn;
		data.fResponsePending = m_fResponsePending;
		data.bookingType = m_bookingType;
		data.submittedOn = m_submittedOn;
		data.revisionCounter = m_revisionCounter;
		data.fIsDelegated = m_fIsDelegated;
		data.taskManagementFlags = m_taskManagementFlags;
		data.fIsOverallocated = m_fIsOverallocated;
		foreach (KeyValuePair<Guid, object> customFieldValue in base.CustomFieldValues)
		{
			data.CustomFields.SetCustomFieldValue(customFieldValue.Key, customFieldValue.Value, multivalued: false);
		}
	}

	public IAssnData GetAssnData()
	{
		IAssnData assnData = new AssnData();
		GetAssnData(assnData);
		return assnData;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public AssnNode Clone()
	{
		return (AssnNode)MemberwiseClone();
	}

	public void SetAssnBaselines(IAssnData data)
	{
		m_baselines = data.baselines;
		m_fIsBaselinesLoaded = true;
	}

	public bool HasStarted()
	{
		bool result = false;
		if (!CommonFunc.IsBadDate(dtActualStart))
		{
			result = true;
		}
		return result;
	}

	public bool HasFinished()
	{
		return !CommonFunc.IsBadDate(dtActualFinish);
	}

	public Baseline GetBaseline(short i)
	{
		if (m_baselines != null && i >= 0 && i <= 10)
		{
			return m_baselines[i];
		}
		return null;
	}

	public void SetInternalIgnoreResourceCalendar(AssnCntr assnCntr, bool ignoreResourceCalendar)
	{
		if (ignoreResourceCalendar != m_fInternalIgnoreResourceCalendar)
		{
			m_fInternalIgnoreResourceCalendar = ignoreResourceCalendar;
			assnCntr.AdjustAnyInternalIgnoreResourceCalendar(ignoreResourceCalendar);
		}
	}
}
