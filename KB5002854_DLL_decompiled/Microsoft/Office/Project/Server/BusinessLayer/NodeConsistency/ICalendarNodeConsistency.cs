using System;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal interface ICalendarNodeConsistency
{
	bool IsDirty { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Calendar, 0, "guid", "CAL_UID")]
	Guid guid { get; set; }

	BasicCalendar calInfo { get; set; }

	string calendarName { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Calendar, 1, "baseCalGuid", "CAL_BASE_UID")]
	Guid baseCalGuid { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Calendar, 2, "fIsBase", "CAL_IS_BASE_CAL")]
	bool fIsBase { get; set; }

	bool fIsBaseline { get; set; }

	bool fIsResCal { get; set; }

	bool fHasResChanges { get; set; }
}
