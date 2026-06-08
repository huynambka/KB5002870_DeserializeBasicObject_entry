using System;
using System.Reflection;
using System.Threading;

namespace Microsoft.SharePoint.Workflow;

internal class SPWinOeWorkflow : SPWorkflowInstanceBase
{
	private Type m_scheduleType;

	private SPWinOeHostServices m_winOeHost;

	private SPWinOeEngine m_WinOeEngine;

	private SPWorkflow m_workflow;

	private Assembly m_assembly;

	private SPPendingWorkBatch m_pendingWorkBatch;

	private bool m_hasLock;

	private int m_threadId;

	public Type ScheduleType => m_scheduleType;

	public SPPendingWorkBatch PendingWorkBatch
	{
		get
		{
			if (m_pendingWorkBatch == null)
			{
				m_pendingWorkBatch = new SPPendingWorkBatch(this, m_workflow.ParentWeb.Site);
			}
			return m_pendingWorkBatch;
		}
	}

	public SPWeb ParentWeb => m_workflow.ParentWeb;

	public int ThreadId => m_threadId;

	public SPWinOeWorkflow(Type scheduleType, Assembly assembly, SPWorkflowHostService host, SPWorkflowEngine engine, SPWorkflow workflow)
		: base(host, engine, workflow)
	{
		m_winOeHost = host as SPWinOeHostServices;
		m_WinOeEngine = engine as SPWinOeEngine;
		if (m_winOeHost == null || m_WinOeEngine == null)
		{
			throw new ArgumentNullException("host");
		}
		m_scheduleType = scheduleType;
		m_workflow = workflow;
		m_assembly = assembly;
		m_hasLock = false;
		m_threadId = Thread.CurrentThread.ManagedThreadId;
	}

	public override void Dispose()
	{
		try
		{
			EndProcessing();
		}
		finally
		{
			base.Dispose();
		}
	}

	public bool BeginProcessing()
	{
		if (m_winOeHost != null)
		{
			m_hasLock = null != m_winOeHost.AcquireInstanceLock(this);
		}
		return m_hasLock;
	}

	public void EndProcessing()
	{
		bool hasLock = m_hasLock;
		m_hasLock = false;
		if (m_winOeHost != null && hasLock)
		{
			m_winOeHost.ReleaseInstanceLock(this);
		}
	}
}
