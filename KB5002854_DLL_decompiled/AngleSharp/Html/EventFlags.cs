using System;

namespace AngleSharp.Html;

[Flags]
internal enum EventFlags
{
	None = 0,
	StopPropagation = 1,
	StopImmediatePropagation = 2,
	Canceled = 4,
	Initialized = 8,
	Dispatch = 0x10
}
