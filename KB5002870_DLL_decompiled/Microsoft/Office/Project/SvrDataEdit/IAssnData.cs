using System;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.SvrDataEdit;

internal interface IAssnData
{
	ICustomFieldData CustomFields { get; }

	Guid assnGuid { get; set; }

	Guid taskGuid { get; set; }

	Guid projGuid { get; set; }

	Guid rscGuid { get; set; }

	Guid mgrGuid { get; set; }

	Guid ownerGuid { get; set; }

	double wrkTotal { get; set; }

	double wrkOvt { get; set; }

	double wrkRemaining { get; set; }

	double wrkRemainingOvt { get; set; }

	double wrkActual { get; set; }

	double wrkActualOvt { get; set; }

	double wrkRegular { get; set; }

	double wrkActualForSRA { get; set; }

	double wrkActualOvtForSRA { get; set; }

	DateTime dtStart { get; set; }

	DateTime dtFinish { get; set; }

	DateTime dtStop { get; set; }

	DateTime dtResume { get; set; }

	DateTime dtActualStart { get; set; }

	DateTime dtActualFinish { get; set; }

	RelTime durDelay { get; set; }

	double costTotal { get; set; }

	double costOvt { get; set; }

	double costRemaining { get; set; }

	double costRemainingOvt { get; set; }

	double costActual { get; set; }

	double costActualOvt { get; set; }

	double costRegular { get; set; }

	CturWork hwdtb { get; set; }

	CturWork hawdtb { get; set; }

	CturWork hawdtbOvt { get; set; }

	CturWork hawdtbForSRA { get; set; }

	CturWork hawdtbOvtForSRA { get; set; }

	CturCost hcostActual { get; set; }

	CturRate rateCost { get; set; }

	double workBudget { get; set; }

	double costBudget { get; set; }

	CturWork hWorkBudget { get; set; }

	CturCost hCostBudget { get; set; }

	ContourExceptions actualExcept { get; set; }

	ContourExceptions remainingExcept { get; set; }

	double units { get; set; }

	bool fMaterial { get; set; }

	RelTime levelingDelay { get; set; }

	bool fWork { get; set; }

	bool fCost { get; set; }

	short rateTable { get; set; }

	string name { get; set; }

	double pctWrkComplete { get; set; }

	bool fCostIsValid { get; set; }

	int trackingMode { get; set; }

	Guid assnStatus { get; set; }

	bool fUpdateNeeded { get; set; }

	string submitNote { get; set; }

	bool fIsDeleted { get; set; }

	bool fIsNew { get; set; }

	int approvalStatus { get; set; }

	bool fIsUpdated { get; set; }

	bool fIsInConflict { get; set; }

	bool fRemovedByRes { get; set; }

	bool fLockedByMgr { get; set; }

	short rateScale { get; set; }

	bool fIsConfirmed { get; set; }

	bool fNewAssn { get; set; }

	bool fResponsePending { get; set; }

	short bookingType { get; set; }

	int revisionCounter { get; set; }

	DateTime submittedOn { get; set; }

	int taskManagementFlags { get; set; }

	bool fIsDelegated { get; set; }

	bool fSysIgnoreResCal { get; set; }

	bool fIsOverallocated { get; set; }

	Baseline[] baselines { get; set; }

	void Copy(IAssnData data);
}
