using System;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.SvrDataEdit;

internal interface IProjData : ICustomFieldData
{
	Guid projGuid { get; set; }

	int projType { get; set; }

	bool fSchedFromStart { get; set; }

	DateTime dtStart { get; set; }

	DateTime dtCurrent { get; set; }

	DateTime dtStatus { get; set; }

	DateTime dtFinish { get; set; }

	Guid projCalendar { get; set; }

	Guid baselineCalendar { get; set; }

	string projName { get; set; }

	int minsPerDay { get; set; }

	int minsPerWeek { get; set; }

	short daysPerMonth { get; set; }

	DateTime defaultStartTime { get; set; }

	DateTime defaultFinishTime { get; set; }

	bool fMoveActualIfLater { get; set; }

	bool fMoveRemainingToStatus { get; set; }

	bool fMoveRemainingIfEarlier { get; set; }

	bool fMoveActualToStatus { get; set; }

	short durFormat { get; set; }

	short wrkFormat { get; set; }

	bool fEffortDriven { get; set; }

	bool fNewTasksEstimated { get; set; }

	short fixedCostAccrual { get; set; }

	short taskType { get; set; }

	string currencySymbol { get; set; }

	int currencyDigits { get; set; }

	int currencyPosition { get; set; }

	string currencyCode { get; set; }

	bool tasksHonorConstraints { get; set; }

	int trackingMode { get; set; }

	Guid managerGuid { get; set; }

	bool fNewTasksAreManual { get; set; }

	int firstDayOfWeek { get; set; }

	BasicCalendar defaultCalendar { get; set; }

	bool fEditableActualCosts { get; set; }

	bool fActualCostSpreadToStatus { get; set; }

	bool isVisibilityMode { get; set; }
}
