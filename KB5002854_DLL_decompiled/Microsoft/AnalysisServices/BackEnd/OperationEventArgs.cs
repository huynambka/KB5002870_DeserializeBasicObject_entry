using System;

namespace Microsoft.AnalysisServices.BackEnd;

public class OperationEventArgs : EventArgs
{
	internal DataModelingSandbox.OperationType OperationType { get; private set; }

	public bool Cancellable { get; private set; }

	internal OperationEventArgs(DataModelingSandbox.OperationType type, bool cancellable)
	{
		OperationType = type;
		Cancellable = cancellable;
	}
}
