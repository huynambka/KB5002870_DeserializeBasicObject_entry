using System;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.SvrDataEdit;

internal interface IRscData : ICustomFieldData
{
	Guid rscGuid { get; set; }

	Guid calGuid { get; set; }

	Guid entRscGuid { get; set; }

	Guid defaultOwnerGuid { get; set; }

	double wrkTotal { get; set; }

	double wrkOvt { get; set; }

	double wrkRemaining { get; set; }

	double wrkRemainingOvt { get; set; }

	double wrkActual { get; set; }

	double wrkActualOvt { get; set; }

	double wrkRegular { get; set; }

	DateTime dtStart { get; set; }

	DateTime dtFinish { get; set; }

	DateTime dtFrom { get; set; }

	DateTime dtTo { get; set; }

	double costTotal { get; set; }

	double costOvt { get; set; }

	double costRemaining { get; set; }

	double costRemainingOvt { get; set; }

	double costActual { get; set; }

	double costActualOvt { get; set; }

	double costRegular { get; set; }

	double rateStd { get; set; }

	double rateOvt { get; set; }

	double costPerUse { get; set; }

	double unitsAvailable { get; set; }

	CturRate rateTableA { get; set; }

	CturRate rateTableB { get; set; }

	CturRate rateTableC { get; set; }

	CturRate rateTableD { get; set; }

	CturRate rateTableE { get; set; }

	CturUnits hunits { get; set; }

	int accrual { get; set; }

	string name { get; set; }

	string email { get; set; }

	string materialLabel { get; set; }

	short type { get; set; }

	bool isEnt { get; set; }

	bool fCostIsValid { get; set; }

	short bookingType { get; set; }

	bool isTeam { get; set; }

	bool isInactive { get; set; }

	bool isBudget { get; set; }

	double workBudget { get; set; }

	double costBudget { get; set; }

	Baseline[] baselines { get; set; }
}
