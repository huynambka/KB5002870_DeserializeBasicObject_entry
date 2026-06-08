using System;

namespace Microsoft.AnalysisServices.Common.Utils;

[Flags]
public enum TomSelectionFlags
{
	tomSelStartActive = 1,
	tomSelAtEOL = 2,
	tomSelOvertype = 4,
	tomSelActive = 8,
	tomSelReplace = 0x10
}
