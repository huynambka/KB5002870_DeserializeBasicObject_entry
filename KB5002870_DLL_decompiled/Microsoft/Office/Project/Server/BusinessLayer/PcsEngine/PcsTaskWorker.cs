using System;
using System.Threading;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal class PcsTaskWorker : DisposeBase
{
	public delegate void TaskDelegate();

	private readonly TaskDelegate m_task;

	private int m_numTasks;

	private volatile bool m_fStopped;

	public PcsTaskWorker(TaskDelegate task)
	{
		if (task == null)
		{
			throw new ArgumentNullException("task");
		}
		m_task = task;
	}

	public void OnEvent()
	{
		if (!m_fStopped)
		{
			int num = Interlocked.Increment(ref m_numTasks);
			if (num == 1)
			{
				ThreadPool.QueueUserWorkItem(PerformTasksCallback);
			}
			else if (num <= 0)
			{
				ULS.SendTraceTag(307526u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "TaskWorker::OnEvent - negative or zero tasks left after OnEvent");
			}
		}
	}

	private void PerformTasksCallback(object obj)
	{
		while (true)
		{
			int num = Thread.VolatileRead(ref m_numTasks);
			if (num <= 0)
			{
				ULS.SendTraceTag(307527u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "TaskWorker::PerformTasksCallback - negative or zero numtasks.");
				break;
			}
			for (int i = 0; i < num; i++)
			{
				if (m_fStopped)
				{
					break;
				}
				try
				{
					m_task();
				}
				catch (ThreadAbortException ex)
				{
					ULS.SendTraceTag(3249606u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "PerformTasksCallback: received thread abort: {0}", ex);
				}
				catch (Exception ex2)
				{
					ULS.ShipAssertTag(307528u, ULSCat.msoulscat_PS_ProjectCalcService, false, "Timer Task thread crashed {0}", ex2);
					if (ExceptionUtils.IsFatalException(ex2))
					{
						throw;
					}
				}
			}
			int num2 = Interlocked.Add(ref m_numTasks, -num);
			if (num2 == 0)
			{
				break;
			}
			if (num2 < 0)
			{
				ULS.SendTraceTag(307529u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "TaskWorker::PErformTasksCallback - negative numtasks");
			}
		}
	}

	protected sealed override void DisposeManaged()
	{
		m_fStopped = true;
	}

	protected sealed override void DisposeUnmanaged()
	{
	}

	public void Stop()
	{
		m_fStopped = true;
	}
}
