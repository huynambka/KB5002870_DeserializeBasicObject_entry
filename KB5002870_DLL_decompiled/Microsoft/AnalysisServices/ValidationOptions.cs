using System;

namespace Microsoft.AnalysisServices;

[Flags]
public enum ValidationOptions
{
	None = 0,
	DoNotValidateBindings = 1,
	AddDetails = 2,
	AddWarnings = 4,
	AddMessages = 8
}
