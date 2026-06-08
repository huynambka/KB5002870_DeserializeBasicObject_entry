using System;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.SvrDataEdit;

internal interface ITaskData : ICustomFieldData
{
	Guid taskGuid { get; set; }

	Guid calGuid { get; set; }

	double wrkTotal { get; set; }

	double wrkOvt { get; set; }

	double wrkRemaining { get; set; }

	double wrkRemainingOvt { get; set; }

	double wrkActual { get; set; }

	double wrkActualOvt { get; set; }

	double wrkRegular { get; set; }

	DateTime dtStart { get; set; }

	DateTime dtFinish { get; set; }

	DateTime dtStop { get; set; }

	DateTime dtResume { get; set; }

	DateTime dtActualStart { get; set; }

	DateTime dtActualFinish { get; set; }

	DateTime dtConstraint { get; set; }

	DateTime dtDeadline { get; set; }

	RelTime durTotal { get; set; }

	RelTime durActual { get; set; }

	RelTime durRemaining { get; set; }

	RelTime durDelay { get; set; }

	double costTotal { get; set; }

	double costOvt { get; set; }

	double costRemaining { get; set; }

	double costRemainingOvt { get; set; }

	double costActual { get; set; }

	double costActualOvt { get; set; }

	double costRegular { get; set; }

	Int64ContourEx hwdtb { get; set; }

	Int64ContourEx hawdtb { get; set; }

	short durFormat { get; set; }

	short consType { get; set; }

	string name { get; set; }

	double optindx { get; set; }

	bool fSummary { get; set; }

	bool fNull { get; set; }

	short type { get; set; }

	bool fSubProj { get; set; }

	bool fMilestone { get; set; }

	bool fElapsed { get; set; }

	Guid parentGuid { get; set; }

	double pctComplete { get; set; }

	double pctWrkComplete { get; set; }

	double phyPctComplete { get; set; }

	bool fAssnRollup { get; set; }

	bool fCostIsValid { get; set; }

	double fixedCost { get; set; }

	short fixedCostAccrual { get; set; }

	ByteArray publishedNotes { get; set; }

	Guid publishedGuid { get; set; }

	bool fIsMarked { get; set; }

	bool fNewTask { get; set; }

	short outlineLevel { get; set; }

	string outlineNumber { get; set; }

	int displayId { get; set; }

	int winprojUniqueId { get; set; }

	string wbs { get; set; }

	bool fIgnoreResourceCalendar { get; set; }

	int linkedIssues { get; set; }

	int linkedDocs { get; set; }

	int linkedRisks { get; set; }

	int linkedOther { get; set; }

	double workBudget { get; set; }

	double costBudget { get; set; }

	bool fActive { get; set; }

	bool fFreeform { get; set; }

	DateTime dtFreeformStart { get; set; }

	DateTime dtFreeformFinish { get; set; }

	RelTime durFreeform { get; set; }

	short durFreeformFormat { get; set; }

	string freeformStartString { get; set; }

	string freeformFinishString { get; set; }

	string freeformDurationString { get; set; }

	int Priority { get; set; }

	bool EffortDriven { get; set; }

	bool Rolledup { get; set; }

	bool External { get; set; }

	bool LevelingAdjustsAssignment { get; set; }

	Guid mgrGuid { get; set; }

	Baseline[] baselines { get; set; }
}
