using System;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.SvrDataEdit;

[Serializable]
internal class RscData : CustomFieldData, IRscData, ICustomFieldData
{
	[NonSerialized]
	private Baseline[] _baselines;

	public Guid rscGuid { get; set; }

	public Guid calGuid { get; set; }

	public Guid entRscGuid { get; set; }

	public Guid defaultOwnerGuid { get; set; }

	public double wrkTotal { get; set; }

	public double wrkOvt { get; set; }

	public double wrkRemaining { get; set; }

	public double wrkRemainingOvt { get; set; }

	public double wrkActual { get; set; }

	public double wrkActualOvt { get; set; }

	public double wrkRegular { get; set; }

	public DateTime dtStart { get; set; }

	public DateTime dtFinish { get; set; }

	public DateTime dtFrom { get; set; }

	public DateTime dtTo { get; set; }

	public double costTotal { get; set; }

	public double costOvt { get; set; }

	public double costRemaining { get; set; }

	public double costRemainingOvt { get; set; }

	public double costActual { get; set; }

	public double costActualOvt { get; set; }

	public double costRegular { get; set; }

	public double rateStd { get; set; }

	public double rateOvt { get; set; }

	public double costPerUse { get; set; }

	public double unitsAvailable { get; set; }

	public CturRate rateTableA { get; set; }

	public CturRate rateTableB { get; set; }

	public CturRate rateTableC { get; set; }

	public CturRate rateTableD { get; set; }

	public CturRate rateTableE { get; set; }

	public CturUnits hunits { get; set; }

	public int accrual { get; set; }

	public string name { get; set; }

	public string email { get; set; }

	public string materialLabel { get; set; }

	public short type { get; set; }

	public bool isEnt { get; set; }

	public bool fCostIsValid { get; set; }

	public short bookingType { get; set; }

	public bool isTeam { get; set; }

	public bool isInactive { get; set; }

	public bool isBudget { get; set; }

	public double workBudget { get; set; }

	public double costBudget { get; set; }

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
}
