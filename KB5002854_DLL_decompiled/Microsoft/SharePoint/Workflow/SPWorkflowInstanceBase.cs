using System;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

internal class SPWorkflowInstanceBase : SPWorkflowInstance, IDisposable
{
	protected ManualResetEvent m_DoneProcessingEvents = new ManualResetEvent(initialState: false);

	private SPWorkflow m_workflow;

	private SPWorkflowEngine m_engine;

	private SPWorkflowHostService m_host;

	private bool m_disposed;

	private bool m_processingTerminated;

	private bool m_dehydrated = true;

	public SPList ParentList => m_workflow.ParentList;

	public SPListItem ParentItem => m_workflow.ParentItem;

	public SPWorkflowAssociation ParentAssociation => m_workflow.ParentAssociation;

	public Guid ListId => m_workflow.ListId;

	public Guid SiteId => m_workflow.SiteId;

	public Guid WebId => m_workflow.WebId;

	public int ItemId => m_workflow.ItemId;

	public Guid ItemGuid => m_workflow.ItemGuid;

	public int Author => m_workflow.Author;

	public SPUser OwnerUser => m_workflow.OwnerUser;

	public SPUser AuthorUser => m_workflow.AuthorUser;

	public DateTime Modified => m_workflow.Modified;

	public DateTime Created => m_workflow.Created;

	internal SPWorkflowPendingEventCollection PendingEvents => m_workflow.PendingEvents;

	public bool IsLocked => m_workflow.IsLocked;

	public bool IsCompleted => m_workflow.IsCompleted;

	public bool HasNewEvents => m_workflow.HasNewEvents;

	public override Guid InstanceId => m_workflow.InstanceId;

	public override SPWorkflowState State => m_workflow.InternalState;

	public override Guid TaskListId => m_workflow.TaskListId;

	public override Guid HistoryListId => m_workflow.HistoryListId;

	public override SPList TaskList => m_workflow.TaskList;

	public override SPList HistoryList => m_workflow.HistoryList;

	public override SPWorkflowHostService WorkflowHostServices => m_host;

	public override SPWorkflowEngine WorkflowEngine => m_engine;

	public SPWorkflowInstanceBase(SPWorkflowHostService host, SPWorkflowEngine engine, SPWorkflow workflow)
	{
		if (engine == null || workflow == null)
		{
			throw new ArgumentNullException("workflow");
		}
		m_host = host;
		m_engine = engine;
		m_workflow = workflow;
		SPWorkflowManager.CheckTrackHttpContextWorkflow(this);
	}

	public int GetReservedItemId(SPList list, Guid taskId)
	{
		return m_workflow.GetReservedItemId(list, taskId, createNew: true);
	}

	public override void Hydrate()
	{
		lock (base.SyncRoot)
		{
			m_dehydrated = false;
			m_DoneProcessingEvents.Reset();
		}
	}

	public override bool IsHydrated()
	{
		return !m_dehydrated;
	}

	public override ManualResetEvent Dehydrate()
	{
		if (!m_dehydrated)
		{
			bool flag = false;
			lock (base.SyncRoot)
			{
				if (!m_dehydrated)
				{
					m_dehydrated = true;
					flag = true;
					if (WorkflowHostServices != null)
					{
						m_DoneProcessingEvents.Reset();
					}
				}
			}
			if (flag && WorkflowHostServices != null && !WorkflowHostServices.DehydrateInstance(this))
			{
				m_DoneProcessingEvents.Set();
			}
		}
		else
		{
			m_DoneProcessingEvents.Set();
		}
		return m_DoneProcessingEvents;
	}

	public override bool ProcessMoreEvents()
	{
		bool result = false;
		lock (base.SyncRoot)
		{
			if (!m_disposed && !m_dehydrated)
			{
				if (m_workflow.CanFetchInstanceData && !m_workflow.IsLocked)
				{
					m_workflow.MakeDirty();
				}
				if (m_workflow.HasInstanceData && m_workflow.IsLocked && m_workflow.ProcessMoreEvents())
				{
					m_DoneProcessingEvents.Reset();
					result = true;
				}
			}
		}
		return result;
	}

	public override void DoneProcessingEvents()
	{
		m_dehydrated = m_dehydrated | m_processingTerminated | IsCompleted;
		m_DoneProcessingEvents.Set();
	}

	public override void TerminateProcessing()
	{
		m_processingTerminated = true;
	}

	public override bool WaitUntilInstanceIdle(TimeSpan timeout)
	{
		return m_DoneProcessingEvents.WaitOne(timeout, exitContext: false);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Dispose()
	{
		try
		{
			if (m_disposed)
			{
				return;
			}
			bool flag = false;
			lock (base.SyncRoot)
			{
				if (!m_disposed)
				{
					flag = true;
					m_disposed = true;
				}
			}
			if (!flag)
			{
				return;
			}
			SPWorkflowManager.CheckReleaseHttpContextWorkflow(this);
			TimeSpan timeout = new TimeSpan(0, 1, 0);
			ManualResetEvent manualResetEvent = Dehydrate();
			manualResetEvent.WaitOne(timeout, exitContext: false);
			if (m_host != null)
			{
				m_host.ReleaseInstance(InstanceId);
			}
			if (m_host != null && !m_host.IsReentrant)
			{
				if (m_host is IDisposable disposable)
				{
					disposable.Dispose();
				}
				m_host = null;
			}
			if (m_engine != null && !m_engine.IsReentrant)
			{
				if (m_engine is IDisposable disposable2)
				{
					disposable2.Dispose();
				}
				m_engine = null;
			}
			m_DoneProcessingEvents.Set();
		}
		finally
		{
			base.Dispose();
		}
	}
}
