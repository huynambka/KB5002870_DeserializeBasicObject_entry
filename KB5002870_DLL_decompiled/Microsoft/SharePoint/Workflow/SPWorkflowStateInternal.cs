using System;

namespace Microsoft.SharePoint.Workflow;

[Flags]
internal enum SPWorkflowStateInternal
{
	HasWakeupTime = 0x1000
}
