using System;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

[Flags]
internal enum DocRecordsCacheTimerStatus
{
	Stopped = 1,
	Running = 2,
	NeedChange = 4
}
