using System;

namespace Microsoft.Office.Project.DataEdit.Util;

internal interface ITimephasedInterval
{
	DateTime Start { get; set; }

	DateTime End { get; set; }
}
