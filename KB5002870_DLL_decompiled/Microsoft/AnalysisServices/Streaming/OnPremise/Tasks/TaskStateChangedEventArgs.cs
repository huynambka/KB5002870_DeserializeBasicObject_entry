using System;

namespace Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

internal class TaskStateChangedEventArgs : EventArgs
{
	private TaskState newState;

	private TaskStopReason stopReason;

	public TaskState NewState => newState;

	public TaskStopReason StopReason => stopReason;

	public TaskStateChangedEventArgs(TaskState newState)
	{
		this.newState = newState;
		stopReason = TaskStopReason.NotStopped;
	}

	public TaskStateChangedEventArgs(TaskState newState, TaskStopReason stopReason)
	{
		this.newState = newState;
		this.stopReason = stopReason;
	}
}
