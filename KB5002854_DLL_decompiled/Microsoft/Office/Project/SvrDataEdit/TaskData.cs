using System;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.SvrDataEdit;

[Serializable]
internal class TaskData : CustomFieldData, ITaskData, ICustomFieldData
{
	[NonSerialized]
	private Baseline[] _baselines;

	public Guid taskGuid { get; set; }

	public Guid calGuid { get; set; }

	public double wrkTotal { get; set; }

	public double wrkOvt { get; set; }

	public double wrkRemaining { get; set; }

	public double wrkRemainingOvt { get; set; }

	public double wrkActual { get; set; }

	public double wrkActualOvt { get; set; }

	public double wrkRegular { get; set; }

	public DateTime dtStart { get; set; }

	public DateTime dtFinish { get; set; }

	public DateTime dtStop { get; set; }

	public DateTime dtResume { get; set; }

	public DateTime dtActualStart { get; set; }

	public DateTime dtActualFinish { get; set; }

	public DateTime dtConstraint { get; set; }

	public DateTime dtDeadline { get; set; }

	public RelTime durTotal { get; set; }

	public RelTime durActual { get; set; }

	public RelTime durRemaining { get; set; }

	public RelTime durDelay { get; set; }

	public double costTotal { get; set; }

	public double costOvt { get; set; }

	public double costRemaining { get; set; }

	public double costRemainingOvt { get; set; }

	public double costActual { get; set; }

	public double costActualOvt { get; set; }

	public double costRegular { get; set; }

	public Int64ContourEx hwdtb { get; set; }

	public Int64ContourEx hawdtb { get; set; }

	public short durFormat { get; set; }

	public short consType { get; set; }

	public bool fSummary { get; set; }

	public string name { get; set; }

	public double optindx { get; set; }

	public short type { get; set; }

	public bool fSubProj { get; set; }

	public bool fMilestone { get; set; }

	public bool fNull { get; set; }

	public bool fElapsed { get; set; }

	public Guid parentGuid { get; set; }

	public double pctComplete { get; set; }

	public double pctWrkComplete { get; set; }

	public double phyPctComplete { get; set; }

	public bool fAssnRollup { get; set; }

	public bool fCostIsValid { get; set; }

	public double fixedCost { get; set; }

	public short fixedCostAccrual { get; set; }

	public ByteArray publishedNotes { get; set; }

	public Guid publishedGuid { get; set; }

	public bool fIsMarked { get; set; }

	public bool fNewTask { get; set; }

	public short outlineLevel { get; set; }

	public string outlineNumber { get; set; }

	public int displayId { get; set; }

	public int winprojUniqueId { get; set; }

	public string wbs { get; set; }

	public bool fIgnoreResourceCalendar { get; set; }

	public int linkedIssues { get; set; }

	public int linkedDocs { get; set; }

	public int linkedRisks { get; set; }

	public int linkedOther { get; set; }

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

	public bool fActive { get; set; }

	public bool fFreeform { get; set; }

	public DateTime dtFreeformStart { get; set; }

	public DateTime dtFreeformFinish { get; set; }

	public RelTime durFreeform { get; set; }

	public short durFreeformFormat { get; set; }

	public string freeformStartString { get; set; }

	public string freeformFinishString { get; set; }

	public string freeformDurationString { get; set; }

	public int Priority { get; set; }

	public bool EffortDriven { get; set; }

	public bool Rolledup { get; set; }

	public bool External { get; set; }

	public bool LevelingAdjustsAssignment { get; set; }

	public Guid mgrGuid { get; set; }
}
