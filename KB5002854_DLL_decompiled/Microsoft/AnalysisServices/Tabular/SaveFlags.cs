using System;

namespace Microsoft.AnalysisServices.Tabular;

[Flags]
public enum SaveFlags
{
	Default = 0,
	DelayValidation = 1,
	ForceValidation = 2
}
