using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal interface IProjectNodeConsistency
{
	bool IsDirty { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Project, 0, "guid", "PROJ_UID")]
	Guid guid { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Project, 1, "dtCurrent", "PROJ_INFO_CURRENT_DATE")]
	DateTime dtCurrent { get; set; }

	string projName { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Project, 2, "minsPerDay", "PROJ_OPT_MINUTES_PER_DAY")]
	int minsPerDay { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Project, 3, "fMoveActualIfLater", "PROJ_MOVE_ACTUAL_IF_LATER")]
	bool fMoveActualIfLater { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Project, 4, "fMoveRemainingToStatus", "PROJ_MOVE_REMAINING_TO_STATUS")]
	bool fMoveRemainingToStatus { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Project, 5, "fMoveRemainingIfEarlier", "PROJ_MOVE_REMAINING_IF_EARLIER")]
	bool fMoveRemainingIfEarlier { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Project, 6, "fMoveActualToStatus", "PROJ_MOVE_ACTUAL_TO_STATUS")]
	bool fMoveActualToStatus { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Project, 7, "fNewTasksAreManual", "PROJ_NEW_TASKS_ARE_MANUAL")]
	bool fNewTasksAreManual { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Project, 8, "taskType", "PROJ_OPT_DEF_TASK_TYPE")]
	short taskType { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Project, 9, "firstDayOfWeek", "PROJ_OPT_WEEK_START_DAY")]
	int firstDayOfWeek { get; set; }
}
