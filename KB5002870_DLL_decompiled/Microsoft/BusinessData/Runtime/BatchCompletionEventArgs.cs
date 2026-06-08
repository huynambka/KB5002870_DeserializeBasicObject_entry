using System;

namespace Microsoft.BusinessData.Runtime;

public abstract class BatchCompletionEventArgs : EventArgs
{
	public abstract bool AdvanceToNextBatch { get; set; }

	public abstract bool HasMoreBatches { get; }
}
