using System;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.SvrDataEdit;

internal interface ICalData
{
	Guid calGuid { get; set; }

	BasicCalendar calInfo { get; set; }

	bool fIsBase { get; set; }

	bool fIsBaseline { get; set; }

	bool fIsResCal { get; set; }

	bool fHasResChanges { get; set; }
}
