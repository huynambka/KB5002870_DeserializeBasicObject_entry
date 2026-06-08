using System;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimephasedPeriod : ITimephasedInterval
{
	internal int Index { get; set; }

	public DateTime Start { get; set; }

	public DateTime End { get; set; }
}
