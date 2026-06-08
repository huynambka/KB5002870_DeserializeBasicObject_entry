using System;
using System.Collections.Generic;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class ResourceRow : ResourceExternalData, IResource, ICloneable, IRscData, ICustomFieldData
{
	private short _bookingType;

	private double _costRegular;

	private Guid _defaultOwnerGuid;

	private DateTime _dtFrom;

	private DateTime _dtTo;

	private string _email;

	private string _materialLabel;

	private Guid _entRscGuid;

	private bool _fCostIsValid;

	private CturUnits _hunits;

	private bool _isEnt;

	private bool _isNew;

	private bool _isTeam;

	private string _name;

	private CturRate _rateTableA;

	private CturRate _rateTableB;

	private CturRate _rateTableC;

	private CturRate _rateTableD;

	private CturRate _rateTableE;

	public int accrual
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)((ResourceExternalData)this).AccrueAt;
		}
		set
		{
			((ResourceExternalData)this).AccrueAt = (Accrual)value;
		}
	}

	public short bookingType
	{
		get
		{
			return _bookingType;
		}
		set
		{
			_bookingType = value;
		}
	}

	public Guid calGuid
	{
		get
		{
			return ((ResourceExternalData)this).CalendarGuid;
		}
		set
		{
			((ResourceExternalData)this).CalendarGuid = value;
		}
	}

	public Guid defaultOwnerGuid
	{
		get
		{
			return _defaultOwnerGuid;
		}
		set
		{
			_defaultOwnerGuid = value;
		}
	}

	public double costActual
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(((ResourceExternalData)this).ActualCost);
		}
		set
		{
			((ResourceExternalData)this).ActualCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costActualOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(((ResourceExternalData)this).ActualOvertimeCost);
		}
		set
		{
			((ResourceExternalData)this).ActualOvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(((ResourceExternalData)this).OvertimeCost);
		}
		set
		{
			((ResourceExternalData)this).OvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costPerUse
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(((ResourceExternalData)this).CostPerUse);
		}
		set
		{
			((ResourceExternalData)this).CostPerUse = Convert.ToWebProj.FromDataEdit.Cost(value);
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
			return Convert.ToDataEdit.FromWebProj.Cost(((ResourceExternalData)this).RemainingCost);
		}
		set
		{
			((ResourceExternalData)this).RemainingCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costRemainingOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(((ResourceExternalData)this).RemainingOvertimeCost);
		}
		set
		{
			((ResourceExternalData)this).RemainingOvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costTotal
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(((ResourceExternalData)this).Cost);
		}
		set
		{
			((ResourceExternalData)this).Cost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public DateTime dtFinish
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime finish = ((ResourceExternalData)this).Finish;
			return ((AbsDateTime)(ref finish)).ToDateTime();
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((ResourceExternalData)this).Finish = new AbsDateTime(value);
		}
	}

	public DateTime dtFrom
	{
		get
		{
			return _dtFrom;
		}
		set
		{
			_dtFrom = value;
		}
	}

	public DateTime dtStart
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			AbsDateTime start = ((ResourceExternalData)this).Start;
			return ((AbsDateTime)(ref start)).ToDateTime();
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((ResourceExternalData)this).Start = new AbsDateTime(value);
		}
	}

	public DateTime dtTo
	{
		get
		{
			return _dtTo;
		}
		set
		{
			_dtTo = value;
		}
	}

	public string email
	{
		get
		{
			return _email;
		}
		set
		{
			_email = value;
		}
	}

	public string materialLabel
	{
		get
		{
			return _materialLabel;
		}
		set
		{
			_materialLabel = value;
		}
	}

	public Guid entRscGuid
	{
		get
		{
			return _entRscGuid;
		}
		set
		{
			_entRscGuid = value;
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

	public CturUnits hunits
	{
		get
		{
			return _hunits;
		}
		set
		{
			_hunits = value;
		}
	}

	public bool isEnt
	{
		get
		{
			return _isEnt;
		}
		set
		{
			_isEnt = value;
		}
	}

	public bool IsNew
	{
		get
		{
			return _isNew;
		}
		set
		{
			_isNew = value;
		}
	}

	public bool isTeam
	{
		get
		{
			return _isTeam;
		}
		set
		{
			_isTeam = value;
		}
	}

	public bool isInactive
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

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

	public double rateOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Rate(((ResourceExternalData)this).OvertimeRate);
		}
		set
		{
			((ResourceExternalData)this).OvertimeRate = Convert.ToWebProj.FromDataEdit.Rate(value);
		}
	}

	public double rateStd
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Rate(((ResourceExternalData)this).StandardRate);
		}
		set
		{
			((ResourceExternalData)this).StandardRate = Convert.ToWebProj.FromDataEdit.Rate(value);
		}
	}

	public CturRate rateTableA
	{
		get
		{
			return _rateTableA;
		}
		set
		{
			_rateTableA = value;
		}
	}

	public CturRate rateTableB
	{
		get
		{
			return _rateTableB;
		}
		set
		{
			_rateTableB = value;
		}
	}

	public CturRate rateTableC
	{
		get
		{
			return _rateTableC;
		}
		set
		{
			_rateTableC = value;
		}
	}

	public CturRate rateTableD
	{
		get
		{
			return _rateTableD;
		}
		set
		{
			_rateTableD = value;
		}
	}

	public CturRate rateTableE
	{
		get
		{
			return _rateTableE;
		}
		set
		{
			_rateTableE = value;
		}
	}

	public Guid rscGuid
	{
		get
		{
			return ((ResourceExternalData)this).Guid;
		}
		set
		{
			((ResourceExternalData)this).Guid = value;
		}
	}

	public short type
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return (short)((ResourceExternalData)this).Type;
		}
		set
		{
			((ResourceExternalData)this).Type = (ResourceType)value;
		}
	}

	public double unitsAvailable
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Units(((ResourceExternalData)this).MaxUnits);
		}
		set
		{
			((ResourceExternalData)this).MaxUnits = Convert.ToWebProj.FromDataEdit.Units(value);
		}
	}

	public double wrkActual
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(((ResourceExternalData)this).ActualWork);
		}
		set
		{
			((ResourceExternalData)this).ActualWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkActualOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(((ResourceExternalData)this).ActualOvertimeWork);
		}
		set
		{
			((ResourceExternalData)this).ActualOvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(((ResourceExternalData)this).OvertimeWork);
		}
		set
		{
			((ResourceExternalData)this).OvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkRegular
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(((ResourceExternalData)this).RegularWork);
		}
		set
		{
			((ResourceExternalData)this).RegularWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkRemaining
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(((ResourceExternalData)this).RemainingWork);
		}
		set
		{
			((ResourceExternalData)this).RemainingWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkRemainingOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(((ResourceExternalData)this).RemainingOvertimeWork);
		}
		set
		{
			((ResourceExternalData)this).RemainingOvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkTotal
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(((ResourceExternalData)this).Work);
		}
		set
		{
			((ResourceExternalData)this).Work = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public bool isBudget
	{
		get
		{
			return ((ResourceExternalData)this).IsBudget;
		}
		set
		{
			((ResourceExternalData)this).IsBudget = value;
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
