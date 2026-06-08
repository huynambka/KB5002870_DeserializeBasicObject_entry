using System;
using System.Collections.Generic;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SharedResourceData : IRscData, ICustomFieldData
{
	private IResource _resource;

	private IResourceNodeConsistency _resourceNC;

	public Guid rscGuid
	{
		get
		{
			return _resource.Guid;
		}
		set
		{
			_resource.Guid = value;
		}
	}

	public Guid calGuid
	{
		get
		{
			return _resource.CalendarGuid;
		}
		set
		{
			_resource.CalendarGuid = value;
		}
	}

	public Guid entRscGuid
	{
		get
		{
			return _resourceNC.entRscGuid;
		}
		set
		{
			_resourceNC.entRscGuid = value;
		}
	}

	public Guid defaultOwnerGuid
	{
		get
		{
			return _resourceNC.defaultOwnerGuid;
		}
		set
		{
			_resourceNC.defaultOwnerGuid = value;
		}
	}

	public double wrkTotal
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_resource.Work);
		}
		set
		{
			_resource.Work = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_resource.OvertimeWork);
		}
		set
		{
			_resource.OvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkRemaining
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_resource.RemainingWork);
		}
		set
		{
			_resource.RemainingWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkRemainingOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_resource.RemainingOvertimeWork);
		}
		set
		{
			_resource.RemainingOvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkActual
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_resource.ActualWork);
		}
		set
		{
			_resource.ActualWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkActualOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_resource.ActualOvertimeWork);
		}
		set
		{
			_resource.ActualOvertimeWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double wrkRegular
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_resource.RegularWork);
		}
		set
		{
			_resource.RegularWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public DateTime dtStart
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_resource.Start);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_resource.Start = new AbsDateTime(value);
		}
	}

	public DateTime dtFinish
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return Convert.ToDataEdit.FromWebProj.Date(_resource.Finish);
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_resource.Finish = new AbsDateTime(value);
		}
	}

	public DateTime dtFrom
	{
		get
		{
			return _resourceNC.dtFrom;
		}
		set
		{
			_resourceNC.dtFrom = value;
		}
	}

	public DateTime dtTo
	{
		get
		{
			return _resourceNC.dtTo;
		}
		set
		{
			_resourceNC.dtTo = value;
		}
	}

	public double costTotal
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_resource.Cost);
		}
		set
		{
			_resource.Cost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_resource.OvertimeCost);
		}
		set
		{
			_resource.OvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costRemaining
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_resource.RemainingCost);
		}
		set
		{
			_resource.RemainingCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costRemainingOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_resource.RemainingOvertimeCost);
		}
		set
		{
			_resource.RemainingOvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costActual
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_resource.ActualCost);
		}
		set
		{
			_resource.ActualCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costActualOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_resource.ActualOvertimeCost);
		}
		set
		{
			_resource.ActualOvertimeCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double costRegular
	{
		get
		{
			return _resourceNC.costRegular;
		}
		set
		{
			_resourceNC.costRegular = value;
		}
	}

	public double rateStd
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Rate(_resource.StandardRate);
		}
		set
		{
			_resource.StandardRate = Convert.ToWebProj.FromDataEdit.Rate(value);
		}
	}

	public double rateOvt
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Rate(_resource.OvertimeRate);
		}
		set
		{
			_resource.OvertimeRate = Convert.ToWebProj.FromDataEdit.Rate(value);
		}
	}

	public double costPerUse
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_resource.CostPerUse);
		}
		set
		{
			_resource.CostPerUse = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public double unitsAvailable
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Units(_resource.MaxUnits);
		}
		set
		{
			_resource.MaxUnits = Convert.ToWebProj.FromDataEdit.Units(value);
		}
	}

	public CturRate rateTableA
	{
		get
		{
			return _resourceNC.rateTableA;
		}
		set
		{
			_resourceNC.rateTableA = value;
		}
	}

	public CturRate rateTableB
	{
		get
		{
			return _resourceNC.rateTableB;
		}
		set
		{
			_resourceNC.rateTableB = value;
		}
	}

	public CturRate rateTableC
	{
		get
		{
			return _resourceNC.rateTableC;
		}
		set
		{
			_resourceNC.rateTableC = value;
		}
	}

	public CturRate rateTableD
	{
		get
		{
			return _resourceNC.rateTableD;
		}
		set
		{
			_resourceNC.rateTableD = value;
		}
	}

	public CturRate rateTableE
	{
		get
		{
			return _resourceNC.rateTableE;
		}
		set
		{
			_resourceNC.rateTableE = value;
		}
	}

	public CturUnits hunits
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.ConvertWorkContourToCturUnits(_resource.Contour);
		}
		set
		{
			_resource.Contour = Convert.ToWebProj.FromDataEdit.ConvertCturUnitsToWorkContour(value);
		}
	}

	public int accrual
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected I4, but got Unknown
			return (int)_resource.AccrueAt;
		}
		set
		{
			_resource.AccrueAt = (Accrual)value;
		}
	}

	public string name
	{
		get
		{
			return _resourceNC.name;
		}
		set
		{
			_resourceNC.name = value;
		}
	}

	public string email
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string materialLabel
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public short type
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return (short)_resource.Type;
		}
		set
		{
			_resource.Type = (ResourceType)value;
		}
	}

	public bool isEnt
	{
		get
		{
			return _resourceNC.isEnt;
		}
		set
		{
			_resourceNC.isEnt = value;
		}
	}

	public bool fCostIsValid
	{
		get
		{
			return _resourceNC.fCostIsValid;
		}
		set
		{
			_resourceNC.fCostIsValid = value;
		}
	}

	public short bookingType
	{
		get
		{
			return _resourceNC.bookingType;
		}
		set
		{
			_resourceNC.bookingType = value;
		}
	}

	public bool isBudget
	{
		get
		{
			return _resource.IsBudget;
		}
		set
		{
			_resource.IsBudget = value;
		}
	}

	public double workBudget
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Work(_resource.BudgetWork);
		}
		set
		{
			_resource.BudgetWork = Convert.ToWebProj.FromDataEdit.Work(value);
		}
	}

	public double costBudget
	{
		get
		{
			return Convert.ToDataEdit.FromWebProj.Cost(_resource.BudgetCost);
		}
		set
		{
			_resource.BudgetCost = Convert.ToWebProj.FromDataEdit.Cost(value);
		}
	}

	public bool isTeam
	{
		get
		{
			return _resourceNC.isTeam;
		}
		set
		{
			_resourceNC.isTeam = value;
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

	public SharedResourceData(IResource resource, IResourceNodeConsistency resourceNC)
	{
		_resource = resource;
		_resourceNC = resourceNC;
	}

	public static SharedResourceData Create(IResource resource, IResourceNodeConsistency resourceNC)
	{
		if (resource == null || resourceNC == null)
		{
			return null;
		}
		return new SharedResourceData(resource, resourceNC);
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
