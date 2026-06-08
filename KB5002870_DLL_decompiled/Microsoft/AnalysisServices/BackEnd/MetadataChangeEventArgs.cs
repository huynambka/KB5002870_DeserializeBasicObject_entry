using System;

namespace Microsoft.AnalysisServices.BackEnd;

public class MetadataChangeEventArgs : EventArgs
{
	public DataModelingSandbox Sandbox { get; private set; }

	public MetadataChangeEventArgs(DataModelingSandbox sandbox)
	{
		Sandbox = sandbox;
	}
}
