using System;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class SandboxModifiedEventArgs : EventArgs
{
	public DataModelingSandbox sandbox { get; private set; }

	public SandboxModifiedEventArgs(DataModelingSandbox sandbox)
	{
		this.sandbox = sandbox;
	}
}
