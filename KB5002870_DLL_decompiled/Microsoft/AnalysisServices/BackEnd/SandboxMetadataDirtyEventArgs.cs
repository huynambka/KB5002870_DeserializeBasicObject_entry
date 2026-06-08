using System;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class SandboxMetadataDirtyEventArgs : EventArgs
{
	private readonly DataModelingSandbox sandbox;

	private readonly SandboxMetadataDirtyReason reason;

	public DataModelingSandbox Sandbox => sandbox;

	public SandboxMetadataDirtyReason Reason => reason;

	public SandboxMetadataDirtyEventArgs(DataModelingSandbox dirtySandbox, SandboxMetadataDirtyReason dirtyReason)
	{
		sandbox = dirtySandbox;
		reason = dirtyReason;
	}
}
