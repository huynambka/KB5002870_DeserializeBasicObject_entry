using System;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.SvrDataEdit;

[Serializable]
internal class ProjData : CustomFieldData, IProjData, ICustomFieldData
{
	public Guid projGuid { get; set; }

	public int projType { get; set; }

	public bool fSchedFromStart { get; set; }

	public DateTime dtStart { get; set; }

	public DateTime dtCurrent { get; set; }

	public DateTime dtStatus { get; set; }

	public DateTime dtFinish { get; set; }

	public Guid projCalendar { get; set; }

	public Guid baselineCalendar { get; set; }

	public string projName { get; set; }

	public int minsPerDay { get; set; }

	public int minsPerWeek { get; set; }

	public short daysPerMonth { get; set; }

	public DateTime defaultStartTime { get; set; }

	public DateTime defaultFinishTime { get; set; }

	public bool fMoveActualIfLater { get; set; }

	public bool fMoveRemainingToStatus { get; set; }

	public bool fMoveRemainingIfEarlier { get; set; }

	public bool fMoveActualToStatus { get; set; }

	public BasicCalendar defaultCalendar { get; set; }

	public short durFormat { get; set; }

	public short wrkFormat { get; set; }

	public bool fEffortDriven { get; set; }

	public bool fNewTasksEstimated { get; set; }

	public short fixedCostAccrual { get; set; }

	public short taskType { get; set; }

	public string currencySymbol { get; set; }

	public int currencyDigits { get; set; }

	public int currencyPosition { get; set; }

	public string currencyCode { get; set; }

	public bool tasksHonorConstraints { get; set; }

	public bool fEditableActualCosts { get; set; }

	public bool fActualCostSpreadToStatus { get; set; }

	public int trackingMode { get; set; }

	public Guid managerGuid { get; set; }

	public bool fNewTasksAreManual { get; set; }

	public bool isVisibilityMode
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int firstDayOfWeek { get; set; }

	public ProjData()
	{
		projGuid = PSUtility.NewSequentialUid();
		projName = "No name";
		fSchedFromStart = true;
		dtStart = WinConst.s_bad_date;
		dtCurrent = WinConst.s_bad_date;
		dtStatus = WinConst.s_bad_date;
		dtFinish = WinConst.s_bad_date;
		projCalendar = WinConst.s_bad_guid;
		baselineCalendar = WinConst.s_bad_guid;
		minsPerDay = 480;
		minsPerWeek = 2400;
		daysPerMonth = 20;
		defaultStartTime = new DateTime(2000, 1, 1, 8, 0, 0);
		defaultFinishTime = new DateTime(2000, 1, 1, 17, 0, 0);
		fMoveActualIfLater = false;
		fMoveRemainingToStatus = false;
		fMoveRemainingIfEarlier = false;
		fMoveActualToStatus = false;
		defaultCalendar = null;
		durFormat = 39;
		wrkFormat = 8;
		fEffortDriven = true;
		fNewTasksEstimated = true;
		fixedCostAccrual = 3;
		taskType = 0;
		fEditableActualCosts = false;
		fActualCostSpreadToStatus = false;
		trackingMode = 0;
		fNewTasksAreManual = false;
	}
}
