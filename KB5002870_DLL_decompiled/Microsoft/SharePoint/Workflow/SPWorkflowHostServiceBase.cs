using System;
using System.IO;
using System.Threading;

namespace Microsoft.SharePoint.Workflow;

internal class SPWorkflowHostServiceBase : SPWorkflowHostService
{
	private SPWorkflowManager m_manager;

	private SPSite m_parentSite;

	private SPWeb m_parentWeb;

	private string m_hostId;

	private SPWorkflowEngine m_engine;

	private ManualResetEvent m_zeroHydratedInstances = new ManualResetEvent(initialState: true);

	private int m_trackingCount;

	private Guid m_lastTrackedInstance;

	public SPWorkflowEngine Engine => m_engine;

	public SPWorkflowManager Manager => m_manager;

	public SPSite ParentSite => m_parentSite;

	public SPWeb ParentWeb => m_parentWeb;

	public override string Id => m_hostId;

	public override bool IsGlobal => false;

	public override bool IsReentrant => false;

	internal SPWorkflowHostServiceBase(string hostId, SPSite parentSite, SPWeb parentWeb, SPWorkflowManager manager, SPWorkflowEngine engine)
	{
		if (manager == null || hostId == null || hostId.Length == 0 || parentSite == null)
		{
			throw new ArgumentException();
		}
		m_manager = manager;
		m_parentSite = parentSite;
		m_parentWeb = parentWeb;
		m_engine = engine;
		m_hostId = hostId;
	}

	public override SPWorkflowInstance CreateInstance(SPWorkflow workflow)
	{
		if (workflow == null)
		{
			return null;
		}
		lock (base.SyncRoot)
		{
			if (m_lastTrackedInstance == workflow.InstanceId)
			{
				return null;
			}
			int num = Interlocked.Increment(ref m_trackingCount);
			if (num == 1)
			{
				m_zeroHydratedInstances.Reset();
			}
			m_lastTrackedInstance = workflow.InstanceId;
		}
		return null;
	}

	public override void ReleaseInstance(Guid instanceId)
	{
		lock (base.SyncRoot)
		{
			if (!(m_lastTrackedInstance == Guid.Empty))
			{
				if (Interlocked.Decrement(ref m_trackingCount) == 0)
				{
					m_zeroHydratedInstances.Set();
				}
				m_lastTrackedInstance = Guid.Empty;
			}
		}
	}

	public override void TerminateInstance(Guid instanceId)
	{
	}

	public override bool WaitUntilInstanceIdle(SPWorkflowInstance workflow, TimeSpan timeOut)
	{
		return workflow.WaitUntilInstanceIdle(timeOut);
	}

	public override bool DehydrateInstance(SPWorkflowInstance workflow)
	{
		return false;
	}

	public override bool WaitUntilAllInstancesIdle(TimeSpan timeOut)
	{
		return m_zeroHydratedInstances.WaitOne(timeOut, exitContext: false);
	}

	public override bool Stop(TimeSpan timeOut)
	{
		return WaitUntilAllInstancesIdle(timeOut);
	}

	public SPWorkflow FetchRunningInstance(Guid instanceId)
	{
		return Manager.FetchRunningInstance(instanceId);
	}

	public virtual bool SaveInstanceData(Guid instanceId, Stream instanceStream, Stream activityDetails, DateTime wakeupTime, bool bWorkflowCompleted, bool bWorkflowSuspended, bool bWorkflowFaulting, bool bWorkflowTerminated, bool bWorkflowCanceled, bool unlockInstance)
	{
		return Manager.SaveInstanceData(instanceId, instanceStream, activityDetails, wakeupTime, bWorkflowCompleted, bWorkflowSuspended, bWorkflowFaulting, bWorkflowTerminated, bWorkflowCanceled, unlockInstance);
	}

	public virtual byte[] LoadInstanceData(Guid instanceId, ref bool compressedData)
	{
		return Manager.LoadInstanceData(instanceId, ref compressedData);
	}
}
