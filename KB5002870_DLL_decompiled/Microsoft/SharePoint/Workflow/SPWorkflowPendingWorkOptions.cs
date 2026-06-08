using System;

namespace Microsoft.SharePoint.Workflow;

[Flags]
internal enum SPWorkflowPendingWorkOptions
{
	None = 0,
	RequireTransactionScope = 1,
	BeginNoTransactionScope = 2
}
