using System;

namespace Microsoft.AnalysisServices.Turtle;

[Flags]
public enum UpdateFlags
{
	None = 0,
	ThrowOnError = 1,
	NoModelRefresh = 2,
	TriggerSequencePoint = 4,
	ForceSequencePoint = 8
}
