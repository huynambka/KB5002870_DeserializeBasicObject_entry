using System;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class ResetSandboxUpdatedEventArgs : EventArgs
{
	public string AssociatedWorkbookName { get; set; }

	public DateTime PreviousResetTime { get; set; }

	public ResetSandboxUpdatedEventArgs(string workbookName, DateTime previousResetTime)
	{
		AssociatedWorkbookName = workbookName;
		PreviousResetTime = previousResetTime;
	}
}
