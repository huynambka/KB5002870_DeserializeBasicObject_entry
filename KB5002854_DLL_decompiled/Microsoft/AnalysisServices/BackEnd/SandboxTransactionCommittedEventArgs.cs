using System;

namespace Microsoft.AnalysisServices.BackEnd;

public class SandboxTransactionCommittedEventArgs : EventArgs
{
	public SandboxTransactionImpact Impact { get; private set; }

	internal SandboxTransactionCommittedEventArgs()
	{
	}

	internal SandboxTransactionCommittedEventArgs(SandboxTransactionImpact transImpact)
	{
		Impact = transImpact;
	}
}
