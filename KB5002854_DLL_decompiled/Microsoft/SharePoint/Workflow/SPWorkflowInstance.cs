using System;
using System.IO;
using System.Threading;

namespace Microsoft.SharePoint.Workflow;

internal abstract class SPWorkflowInstance : IDisposable
{
	private bool m_disposed;

	public abstract Guid InstanceId { get; }

	public abstract Guid TaskListId { get; }

	public abstract Guid HistoryListId { get; }

	public abstract SPList TaskList { get; }

	public abstract SPList HistoryList { get; }

	public abstract SPWorkflowState State { get; }

	public abstract SPWorkflowEngine WorkflowEngine { get; }

	public abstract SPWorkflowHostService WorkflowHostServices { get; }

	public object SyncRoot => this;

	internal Type GetEventDispatchType(SPWorkflowEvent workflowEvent)
	{
		return GetType();
	}

	internal string GetEventMethodName(SPWorkflowEvent workflowEvent)
	{
		return workflowEvent.EventName;
	}

	public abstract bool WaitUntilInstanceIdle(TimeSpan timeOut);

	public abstract bool ProcessMoreEvents();

	public abstract void DoneProcessingEvents();

	public abstract void TerminateProcessing();

	public abstract void Hydrate();

	public abstract ManualResetEvent Dehydrate();

	public abstract bool IsHydrated();

	public virtual Stream Serialize()
	{
		return null;
	}

	public virtual void Deserialize(Stream stream)
	{
	}

	public virtual void Dispose()
	{
		if (!m_disposed)
		{
			m_disposed = true;
		}
	}
}
