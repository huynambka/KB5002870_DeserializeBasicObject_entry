using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Workflow;

[Flags]
[SubsetCallableType]
public enum SPWorkflowState
{
	None = 0,
	Locked = 1,
	Running = 2,
	Completed = 4,
	Cancelled = 8,
	Expiring = 0x10,
	Expired = 0x20,
	Faulting = 0x40,
	Terminated = 0x80,
	Suspended = 0x100,
	Orphaned = 0x200,
	HasNewEvents = 0x400,
	NotStarted = 0x800,
	All = 0xFFF
}
