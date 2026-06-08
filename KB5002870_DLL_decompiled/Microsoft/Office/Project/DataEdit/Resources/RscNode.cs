using System;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Resources;

[Serializable]
internal class RscNode : ProjNode, ICloneable
{
	private Guid m_calGuid;

	private Guid m_defaultOwnerGuid;

	private double m_wrkTotal;

	private double m_wrkRemaining;

	private double m_wrkRemainingOvt;

	private double m_wrkActual;

	private double m_wrkActualOvt;

	private DateTime m_dtStart;

	private DateTime m_dtFinish;

	private DateTime m_dtFrom;

	private DateTime m_dtTo;

	private double m_costTotal;

	private double m_costRemaining;

	private double m_costRemainingOvt;

	private double m_costActual;

	private double m_costActualOvt;

	private double m_rateStd;

	private double m_rateOvt;

	private double m_costPerUse;

	private double m_unitsAvailable;

	private CturRate m_rateTableA;

	private CturRate m_rateTableB;

	private CturRate m_rateTableC;

	private CturRate m_rateTableD;

	private CturRate m_rateTableE;

	private CturUnits m_hunits;

	private short m_accrual;

	private string m_name;

	private string m_email;

	private string m_materialLabel;

	private short m_type;

	private bool m_isEnt;

	private bool m_fCostIsValid;

	private bool m_isTeam;

	private short m_bookingType;

	private bool m_isInactive;

	private bool m_isBudget;

	private double m_budgetWork;

	private double m_budgetCost;

	private bool m_fIsBaselinesLoaded;

	private Baseline[] m_baselines;

	private double m_wrkRegular;

	private double m_wrkOvertime;

	private double m_costRegular;

	private double m_costOvertime;

	public Guid calGuid
	{
		get
		{
			return m_calGuid;
		}
		set
		{
			if (value != m_calGuid)
			{
				SetDirty(2, fset: true);
				m_calGuid = value;
			}
		}
	}

	public Guid defaultOwnerGuid
	{
		get
		{
			return m_defaultOwnerGuid;
		}
		set
		{
			m_defaultOwnerGuid = value;
		}
	}

	public CturUnits hunits
	{
		get
		{
			return m_hunits;
		}
		set
		{
			m_hunits = value;
		}
	}

	public CturRate rateTableA
	{
		get
		{
			return m_rateTableA;
		}
		set
		{
			m_rateTableA = value;
			SetDirty(14, fset: true);
		}
	}

	public CturRate rateTableB
	{
		get
		{
			return m_rateTableB;
		}
		set
		{
			m_rateTableB = value;
			SetDirty(15, fset: true);
		}
	}

	public CturRate rateTableC
	{
		get
		{
			return m_rateTableC;
		}
		set
		{
			m_rateTableC = value;
			SetDirty(16, fset: true);
		}
	}

	public CturRate rateTableD
	{
		get
		{
			return m_rateTableD;
		}
		set
		{
			m_rateTableD = value;
			SetDirty(17, fset: true);
		}
	}

	public CturRate rateTableE
	{
		get
		{
			return m_rateTableE;
		}
		set
		{
			m_rateTableE = value;
			SetDirty(18, fset: true);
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
				SetDirty(10, fset: true);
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
				SetDirty(11, fset: true);
				m_dtFinish = value;
			}
		}
	}

	public DateTime dtFrom
	{
		get
		{
			return m_dtFrom;
		}
		set
		{
			if (value != m_dtFrom)
			{
				SetDirty(12, fset: true);
				m_dtFrom = value;
			}
		}
	}

	public DateTime dtTo
	{
		get
		{
			return m_dtTo;
		}
		set
		{
			if (value != m_dtTo)
			{
				SetDirty(13, fset: true);
				m_dtTo = value;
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

	public double rateStd
	{
		get
		{
			return m_rateStd;
		}
		set
		{
			if (value != m_rateStd)
			{
				SetDirty(27, fset: true);
				m_rateStd = value;
			}
		}
	}

	public double rateOvt
	{
		get
		{
			return m_rateOvt;
		}
		set
		{
			if (value != m_rateOvt)
			{
				SetDirty(28, fset: true);
				m_rateOvt = value;
			}
		}
	}

	public double costPerUse
	{
		get
		{
			return m_costPerUse;
		}
		set
		{
			if (value != m_costPerUse)
			{
				SetDirty(29, fset: true);
				m_costPerUse = value;
			}
		}
	}

	public double unitsAvailable
	{
		get
		{
			return m_unitsAvailable;
		}
		set
		{
			if (value != m_unitsAvailable)
			{
				SetDirty(30, fset: true);
				m_unitsAvailable = value;
			}
		}
	}

	public short accrual
	{
		get
		{
			return m_accrual;
		}
		set
		{
			if (value != m_accrual)
			{
				SetDirty(26, fset: true);
				m_accrual = value;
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
				SetDirty(31, fset: true);
				m_name = value;
			}
		}
	}

	public string email
	{
		get
		{
			return m_email;
		}
		set
		{
			if (string.Compare(value, m_email, StringComparison.Ordinal) != 0)
			{
				SetDirty(32, fset: true);
				m_email = value;
			}
		}
	}

	public string materialLabel
	{
		get
		{
			return m_materialLabel;
		}
		set
		{
			if (string.Compare(value, m_materialLabel, StringComparison.Ordinal) != 0)
			{
				SetDirty(40, fset: true);
				m_materialLabel = value;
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

	public short bookingType
	{
		get
		{
			return m_bookingType;
		}
		set
		{
			if (value != m_bookingType)
			{
				m_bookingType = value;
				SetDirty(36, fset: true);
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
				SetDirty(34, fset: true);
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
				SetDirty(35, fset: true);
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

	public short type
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	public bool isEnt
	{
		get
		{
			return m_isEnt;
		}
		set
		{
			if (value != m_isEnt)
			{
				SetDirty(3, fset: true);
				m_isEnt = value;
			}
		}
	}

	public bool isBudget
	{
		get
		{
			return m_isBudget;
		}
		set
		{
			m_isBudget = value;
			SetDirty(37, fset: true);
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
			SetDirty(38, fset: true);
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
			SetDirty(39, fset: true);
		}
	}

	public bool isInactive => m_isInactive;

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

	public RscNode(Guid guid)
		: base(2, guid, 59)
	{
		m_fCostIsValid = true;
		m_accrual = 3;
	}

	public RscNode(IRscData data)
		: base(2, data.rscGuid, 59)
	{
		m_calGuid = data.calGuid;
		m_defaultOwnerGuid = data.defaultOwnerGuid;
		m_wrkTotal = data.wrkTotal;
		m_wrkRemaining = data.wrkRemaining;
		m_wrkRemainingOvt = data.wrkRemainingOvt;
		m_wrkActual = data.wrkActual;
		m_wrkActualOvt = data.wrkActualOvt;
		m_dtStart = data.dtStart;
		m_dtFinish = data.dtFinish;
		m_dtFrom = data.dtFrom;
		m_dtTo = data.dtTo;
		m_costTotal = data.costTotal;
		m_costRemaining = data.costRemaining;
		m_costRemainingOvt = data.costRemainingOvt;
		m_costActual = data.costActual;
		m_costActualOvt = data.costActualOvt;
		m_rateStd = data.rateStd;
		m_rateOvt = data.rateOvt;
		m_costPerUse = data.costPerUse;
		m_unitsAvailable = data.unitsAvailable;
		m_rateTableA = data.rateTableA;
		m_rateTableB = data.rateTableB;
		m_rateTableC = data.rateTableC;
		m_rateTableD = data.rateTableD;
		m_rateTableE = data.rateTableE;
		m_hunits = data.hunits;
		m_accrual = (short)data.accrual;
		m_name = data.name;
		m_email = data.email;
		m_materialLabel = data.materialLabel;
		m_type = data.type;
		m_isEnt = data.isEnt;
		m_fCostIsValid = data.fCostIsValid;
		m_bookingType = data.bookingType;
		m_isBudget = data.isBudget;
		m_budgetWork = data.workBudget;
		m_budgetCost = data.costBudget;
		m_baselines = data.baselines;
		m_fIsBaselinesLoaded = m_baselines != null;
		m_isTeam = data.isTeam;
		m_isInactive = data.isInactive;
		SetDirtyAll(fset: false);
	}

	public void GetRscData(IRscData data)
	{
		data.rscGuid = base.guid;
		data.calGuid = m_calGuid;
		data.defaultOwnerGuid = m_defaultOwnerGuid;
		data.wrkTotal = m_wrkTotal;
		data.wrkRemaining = m_wrkRemaining;
		data.wrkRemainingOvt = m_wrkRemainingOvt;
		data.wrkActual = m_wrkActual;
		data.wrkActualOvt = m_wrkActualOvt;
		data.dtStart = m_dtStart;
		data.dtFinish = m_dtFinish;
		data.dtFrom = m_dtFrom;
		data.dtTo = m_dtTo;
		data.costTotal = m_costTotal;
		data.costRemaining = m_costRemaining;
		data.costRemainingOvt = m_costRemainingOvt;
		data.costActual = m_costActual;
		data.costActualOvt = m_costActualOvt;
		data.rateStd = m_rateStd;
		data.rateOvt = m_rateOvt;
		data.costPerUse = m_costPerUse;
		data.unitsAvailable = m_unitsAvailable;
		data.rateTableA = m_rateTableA;
		data.rateTableB = m_rateTableB;
		data.rateTableC = m_rateTableC;
		data.rateTableD = m_rateTableD;
		data.rateTableE = m_rateTableE;
		data.hunits = m_hunits;
		data.accrual = m_accrual;
		data.name = m_name;
		data.email = m_email;
		data.type = m_type;
		data.isEnt = m_isEnt;
		data.fCostIsValid = m_fCostIsValid;
		data.bookingType = m_bookingType;
		data.isBudget = m_isBudget;
		data.workBudget = m_budgetWork;
		data.costBudget = m_budgetCost;
		data.baselines = m_baselines;
		data.isTeam = m_isTeam;
		data.isInactive = m_isInactive;
	}

	public void SetResourceBaselines(IRscData data)
	{
		m_baselines = data.baselines;
		m_fIsBaselinesLoaded = true;
	}

	public IRscData GetRscData()
	{
		IRscData rscData = new RscData();
		GetRscData(rscData);
		return rscData;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public RscNode Clone()
	{
		RscNode rscNode = (RscNode)MemberwiseClone();
		rscNode.guid = PSUtility.NewSequentialUid();
		rscNode.name = m_name;
		if (rateTableA != null)
		{
			rscNode.rateTableA = rateTableA.Clone();
		}
		if (rateTableB != null)
		{
			rscNode.rateTableB = rateTableB.Clone();
		}
		if (rateTableC != null)
		{
			rscNode.rateTableC = rateTableC.Clone();
		}
		if (rateTableD != null)
		{
			rscNode.rateTableD = rateTableD.Clone();
		}
		if (rateTableE != null)
		{
			rscNode.rateTableE = rateTableE.Clone();
		}
		if (rscNode.m_hunits != null)
		{
			rscNode.m_hunits = m_hunits.Clone();
		}
		return rscNode;
	}

	public override string ToString()
	{
		return name;
	}

	public Baseline GetBaseline(short i)
	{
		if (m_baselines != null && i >= 0 && i <= 10)
		{
			return m_baselines[i];
		}
		return null;
	}

	public bool HasRateTable(short rateTable)
	{
		if (type == 2)
		{
			return false;
		}
		bool result = false;
		switch (rateTable)
		{
		case 0:
			result = rateTableA != null;
			break;
		case 1:
			result = rateTableB != null;
			break;
		case 2:
			result = rateTableC != null;
			break;
		case 3:
			result = rateTableD != null;
			break;
		case 4:
			result = rateTableE != null;
			break;
		default:
			ULS.ShipAssertTag(926316660u, ULSCat.msoulscat_PS_ProjectOperations, false, "wrong rate table number");
			break;
		}
		return result;
	}
}
