using System;

namespace Microsoft.SharePoint.Workflow;

[Flags]
internal enum SPWorkflowRunOptionsInternal
{
	Synchronous = 1,
	AllowThrottle = 2,
	Asynchronous = 4,
	IsStarting = 0x100,
	ProcessNewEvents = 0x200,
	ProcessNoEvents = 0x400,
	CreateOnlyDefault = 0x406
}
