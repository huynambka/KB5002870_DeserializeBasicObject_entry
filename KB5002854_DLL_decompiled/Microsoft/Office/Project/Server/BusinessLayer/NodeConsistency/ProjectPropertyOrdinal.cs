using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

[ComVisible(false)]
internal enum ProjectPropertyOrdinal
{
	Guid,
	Current,
	MinutesPerDay,
	MoveActualIfLater,
	MoveRemainingToStatus,
	MoveRemainingIfEarlier,
	MoveActualToStatus,
	NewTasksAreManual,
	TaskType,
	FirstDayOfWeek,
	Count
}
