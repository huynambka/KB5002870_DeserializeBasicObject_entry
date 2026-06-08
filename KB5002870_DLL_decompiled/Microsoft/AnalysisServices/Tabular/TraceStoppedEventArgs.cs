using System;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class TraceStoppedEventArgs : EventArgs
{
	private TraceStopCause stopCause;

	private Exception exception;

	public TraceStopCause StopCause => stopCause;

	public Exception Exception => exception;

	internal TraceStoppedEventArgs(TraceStopCause stopCause, Exception exception)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		this.stopCause = stopCause;
		this.exception = exception;
	}
}
