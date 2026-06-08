using System;

namespace Microsoft.AnalysisServices.Common.Utils;

[Flags]
public enum TomGetPoint
{
	TA_RIGHT = 2,
	TA_CENTER = 6,
	TA_BOTTOM = 8,
	TA_BASELINE = 0x18,
	tomStart = 0x20
}
