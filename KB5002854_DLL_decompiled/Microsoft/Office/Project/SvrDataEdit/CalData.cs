using System;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.SvrDataEdit;

[Serializable]
internal class CalData : ICalData
{
	public Guid calGuid { get; set; }

	public BasicCalendar calInfo { get; set; }

	public bool fIsBase { get; set; }

	public bool fIsBaseline { get; set; }

	public bool fIsResCal { get; set; }

	public bool fHasResChanges { get; set; }
}
