using System;
using System.Collections.Generic;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Docs;

[Serializable]
internal class DocNode : ProjNode, ICloneable
{
	private Guid m_docGuid;

	private string m_projName;

	private bool m_fSchedFromStart;

	private DateTime m_dtStart;

	private DateTime m_dtCurrent;

	private DateTime m_dtStatus;

	private DateTime m_dtFinish;

	private Guid m_projCalendar;

	private Guid m_baselineCalendar;

	private Guid m_elapsedCalendar;

	private bool m_fApplyLogOnLoad;

	private bool m_fLoadChangeLogOnLoad;

	private bool m_fEditableActualCosts;

	private bool m_fActualCostSpreadToStatus;

	private int m_minsPerDay;

	private bool m_fNewTasksAreManual;

	private int m_minsPerWeek;

	private short m_daysPerMonth;

	private DateTime m_defaultStartTime;

	private DateTime m_defaultFinishTime;

	private bool m_fMoveActualIfLater;

	private bool m_fMoveRemainingToStatus;

	private bool m_fMoveRemainingIfEarlier;

	private bool m_fMoveActualToStatus;

	private short m_durFormat;

	private short m_wrkFormat;

	private bool m_fEffortDriven;

	private bool m_fNewTasksEstimated;

	private short m_fixedCostAccrual;

	private short m_taskType;

	private string m_currencySymbol;

	private int m_currencyDigits;

	private int m_currencyPosition;

	private string m_currencyCode;

	private int m_trackingMode;

	private Guid m_managerGuid;

	public Guid docGuid => m_docGuid;

	public string projName
	{
		get
		{
			return m_projName;
		}
		set
		{
			if (value != m_projName)
			{
				SetDirty(2, fset: true);
				m_projName = value;
			}
		}
	}

	public bool fSchedFromStart
	{
		get
		{
			return m_fSchedFromStart;
		}
		set
		{
			if (value != m_fSchedFromStart)
			{
				SetDirty(29, fset: true);
				m_fSchedFromStart = value;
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
				SetDirty(33, fset: true);
				m_dtStart = value;
			}
		}
	}

	public DateTime dtCurrent
	{
		get
		{
			return m_dtCurrent;
		}
		set
		{
			if (value != m_dtCurrent)
			{
				SetDirty(19, fset: true);
				m_dtCurrent = value;
			}
		}
	}

	public DateTime dtStatus
	{
		get
		{
			return m_dtStatus;
		}
		set
		{
			if (value != m_dtStatus)
			{
				SetDirty(34, fset: true);
				m_dtStatus = value;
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
				SetDirty(26, fset: true);
				m_dtFinish = value;
			}
		}
	}

	public Guid projCalendar
	{
		get
		{
			return m_projCalendar;
		}
		set
		{
			if (value != m_projCalendar)
			{
				SetDirty(5, fset: true);
				m_projCalendar = value;
			}
		}
	}

	public Guid baselineCalendar
	{
		get
		{
			return m_baselineCalendar;
		}
		set
		{
			if (value != m_baselineCalendar)
			{
				SetDirty(52, fset: true);
				m_baselineCalendar = value;
			}
		}
	}

	public Guid elapsedCalendar
	{
		get
		{
			return m_elapsedCalendar;
		}
		set
		{
			if (value != m_elapsedCalendar)
			{
				SetDirty(53, fset: true);
				m_elapsedCalendar = value;
			}
		}
	}

	public bool ApplyLogOnLoad
	{
		get
		{
			return m_fApplyLogOnLoad;
		}
		set
		{
			if (value != m_fApplyLogOnLoad)
			{
				SetDirty(54, fset: true);
				m_fApplyLogOnLoad = value;
			}
		}
	}

	public bool LoadChangeLogOnLoad
	{
		get
		{
			return m_fLoadChangeLogOnLoad;
		}
		set
		{
			if (value != m_fLoadChangeLogOnLoad)
			{
				SetDirty(55, fset: true);
				m_fLoadChangeLogOnLoad = value;
			}
		}
	}

	public bool fEditableActualCosts
	{
		get
		{
			return m_fEditableActualCosts;
		}
		set
		{
			if (value != m_fEditableActualCosts)
			{
				SetDirty(12, fset: true);
				m_fEditableActualCosts = value;
			}
		}
	}

	public bool fActualCostSpreadToStatus
	{
		get
		{
			return m_fActualCostSpreadToStatus;
		}
		set
		{
			if (value != m_fActualCostSpreadToStatus)
			{
				SetDirty(31, fset: true);
				m_fActualCostSpreadToStatus = value;
			}
		}
	}

	public int minsPerDay
	{
		get
		{
			return m_minsPerDay;
		}
		set
		{
			if (value != m_minsPerDay)
			{
				SetDirty(41, fset: true);
				m_minsPerDay = value;
			}
		}
	}

	public int minsPerWeek
	{
		get
		{
			return m_minsPerWeek;
		}
		set
		{
			m_minsPerWeek = value;
		}
	}

	public short daysPerMonth
	{
		get
		{
			return m_daysPerMonth;
		}
		set
		{
			m_daysPerMonth = value;
		}
	}

	public DateTime defaultStartTime
	{
		get
		{
			return m_defaultStartTime;
		}
		set
		{
			m_defaultStartTime = value;
		}
	}

	public DateTime defaultFinishTime
	{
		get
		{
			return m_defaultFinishTime;
		}
		set
		{
			m_defaultFinishTime = value;
		}
	}

	public bool fMoveActualIfLater
	{
		get
		{
			return m_fMoveActualIfLater;
		}
		set
		{
			if (value != m_fMoveActualIfLater)
			{
				SetDirty(44, fset: true);
				m_fMoveActualIfLater = value;
			}
		}
	}

	public bool fMoveRemainingToStatus
	{
		get
		{
			return m_fMoveRemainingToStatus;
		}
		set
		{
			if (value != m_fMoveRemainingToStatus)
			{
				SetDirty(47, fset: true);
				m_fMoveRemainingToStatus = value;
			}
		}
	}

	public bool fMoveRemainingIfEarlier
	{
		get
		{
			return m_fMoveRemainingIfEarlier;
		}
		set
		{
			if (value != m_fMoveRemainingIfEarlier)
			{
				SetDirty(46, fset: true);
				m_fMoveRemainingIfEarlier = value;
			}
		}
	}

	public bool fMoveActualToStatus
	{
		get
		{
			return m_fMoveActualToStatus;
		}
		set
		{
			if (value != m_fMoveActualToStatus)
			{
				SetDirty(45, fset: true);
				m_fMoveActualToStatus = value;
			}
		}
	}

	public bool fNewTasksAreManual
	{
		get
		{
			return m_fNewTasksAreManual;
		}
		set
		{
			if (value != m_fNewTasksAreManual)
			{
				SetDirty(57, fset: true);
				m_fNewTasksAreManual = value;
			}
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
				SetDirty(25, fset: true);
				m_durFormat = value;
			}
		}
	}

	public short wrkFormat
	{
		get
		{
			return m_wrkFormat;
		}
		set
		{
			if (value != m_wrkFormat)
			{
				SetDirty(36, fset: true);
				m_wrkFormat = value;
			}
		}
	}

	public bool fEffortDriven
	{
		get
		{
			return m_fEffortDriven;
		}
		set
		{
			if (value != m_fEffortDriven)
			{
				SetDirty(18, fset: true);
				m_fEffortDriven = value;
			}
		}
	}

	public bool fNewTasksEstimated
	{
		get
		{
			return m_fNewTasksEstimated;
		}
		set
		{
			if (value != m_fNewTasksEstimated)
			{
				SetDirty(37, fset: true);
				m_fNewTasksEstimated = value;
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
			if (value != m_fixedCostAccrual)
			{
				SetDirty(20, fset: true);
				m_fixedCostAccrual = value;
			}
		}
	}

	public short taskType
	{
		get
		{
			return m_taskType;
		}
		set
		{
			if (value != m_taskType)
			{
				SetDirty(23, fset: true);
				m_taskType = value;
			}
		}
	}

	public string currencySymbol
	{
		get
		{
			return m_currencySymbol;
		}
		set
		{
			if (value != m_currencySymbol)
			{
				SetDirty(16, fset: true);
				m_currencySymbol = value;
			}
		}
	}

	public int currencyDigits
	{
		get
		{
			return m_currencyDigits;
		}
		set
		{
			if (value != m_currencyDigits)
			{
				SetDirty(14, fset: true);
				m_currencyDigits = value;
			}
		}
	}

	public int currencyPosition
	{
		get
		{
			return m_currencyPosition;
		}
		set
		{
			if (value != m_currencyPosition)
			{
				SetDirty(15, fset: true);
				m_currencyPosition = value;
			}
		}
	}

	public string currencyCode
	{
		get
		{
			return m_currencyCode;
		}
		set
		{
			if (value != m_currencyCode)
			{
				SetDirty(17, fset: true);
				m_currencyCode = value;
			}
		}
	}

	public int trackingMode
	{
		get
		{
			return m_trackingMode;
		}
		set
		{
			if (value != m_trackingMode)
			{
				SetDirty(24, fset: true);
				m_trackingMode = value;
			}
		}
	}

	public Guid managerGuid
	{
		get
		{
			return m_managerGuid;
		}
		set
		{
			if (value != m_managerGuid)
			{
				SetDirty(50, fset: true);
				m_managerGuid = value;
			}
		}
	}

	public DocNode(Guid guid)
		: base(7, guid, 58)
	{
	}

	public DocNode(IProjData data)
		: base(7, data.projGuid, 58)
	{
		m_docGuid = data.projGuid;
		m_projName = data.projName;
		m_fSchedFromStart = data.fSchedFromStart;
		m_dtStart = data.dtStart;
		m_dtCurrent = data.dtCurrent;
		m_dtStatus = data.dtStatus;
		m_dtFinish = data.dtFinish;
		m_projCalendar = data.projCalendar;
		m_baselineCalendar = data.baselineCalendar;
		m_minsPerDay = data.minsPerDay;
		if (m_minsPerDay == 0)
		{
			m_minsPerDay = 480;
		}
		m_minsPerWeek = data.minsPerWeek;
		m_daysPerMonth = data.daysPerMonth;
		m_defaultStartTime = data.defaultStartTime;
		m_defaultFinishTime = data.defaultFinishTime;
		m_fMoveActualIfLater = data.fMoveActualIfLater;
		m_fMoveRemainingToStatus = data.fMoveRemainingToStatus;
		m_fMoveRemainingIfEarlier = data.fMoveRemainingIfEarlier;
		m_fMoveActualToStatus = data.fMoveActualToStatus;
		m_fEditableActualCosts = data.fEditableActualCosts;
		m_fActualCostSpreadToStatus = data.fActualCostSpreadToStatus;
		m_durFormat = data.durFormat;
		m_wrkFormat = data.wrkFormat;
		m_fEffortDriven = data.fEffortDriven;
		m_fNewTasksEstimated = data.fNewTasksEstimated;
		m_fixedCostAccrual = data.fixedCostAccrual;
		m_taskType = data.taskType;
		m_currencySymbol = data.currencySymbol;
		m_currencyDigits = data.currencyDigits;
		m_currencyPosition = data.currencyPosition;
		m_currencyCode = data.currencyCode;
		m_trackingMode = data.trackingMode;
		m_managerGuid = data.managerGuid;
		m_fNewTasksAreManual = data.fNewTasksAreManual;
		CopyCustomFieldsTo(data);
	}

	public void GetDocData(IProjData data)
	{
		data.projGuid = m_docGuid;
		data.projName = m_projName;
		data.fSchedFromStart = m_fSchedFromStart;
		data.dtStart = m_dtStart;
		data.dtCurrent = m_dtCurrent;
		data.dtStatus = m_dtStatus;
		data.dtFinish = m_dtFinish;
		data.projCalendar = m_projCalendar;
		data.baselineCalendar = m_baselineCalendar;
		data.minsPerDay = m_minsPerDay;
		data.minsPerWeek = m_minsPerWeek;
		data.daysPerMonth = m_daysPerMonth;
		data.defaultStartTime = m_defaultStartTime;
		data.defaultFinishTime = m_defaultFinishTime;
		data.fMoveActualIfLater = m_fMoveActualIfLater;
		data.fMoveRemainingToStatus = m_fMoveRemainingToStatus;
		data.fMoveRemainingIfEarlier = m_fMoveRemainingIfEarlier;
		data.fMoveActualToStatus = m_fMoveActualToStatus;
		data.fEditableActualCosts = m_fEditableActualCosts;
		data.fActualCostSpreadToStatus = m_fActualCostSpreadToStatus;
		data.durFormat = m_durFormat;
		data.wrkFormat = m_wrkFormat;
		data.fEffortDriven = m_fEffortDriven;
		data.fNewTasksEstimated = m_fNewTasksEstimated;
		data.fixedCostAccrual = m_fixedCostAccrual;
		data.taskType = m_taskType;
		data.currencySymbol = m_currencySymbol;
		data.currencyDigits = m_currencyDigits;
		data.currencyPosition = m_currencyPosition;
		data.currencyCode = m_currencyCode;
		data.trackingMode = m_trackingMode;
		data.managerGuid = m_managerGuid;
		data.fNewTasksAreManual = m_fNewTasksAreManual;
		foreach (KeyValuePair<Guid, object> customFieldValue in base.CustomFieldValues)
		{
			data.SetCustomFieldValue(customFieldValue.Key, customFieldValue.Value, multivalued: false);
		}
	}

	public IProjData GetDocData()
	{
		IProjData projData = new ProjData();
		GetDocData(projData);
		return projData;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public DocNode Clone()
	{
		return (DocNode)MemberwiseClone();
	}
}
