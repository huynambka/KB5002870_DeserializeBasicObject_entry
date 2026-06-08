using System;
using System.Threading;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal sealed class PcsPeriodicTask : DisposeBase
{
	public delegate void RunTask();

	private Timer m_timer;

	private string m_taskName;

	private RunTask m_task;

	private readonly TimeSpan m_period;

	private bool m_fRunningTask;

	private readonly object m_lock = new object();

	private bool m_fStopped;

	public PcsPeriodicTask(string taskName, RunTask task, TimeSpan interval, bool fStartImmediately)
	{
		m_taskName = taskName;
		m_period = interval;
		m_task = task;
		ULS.SendTraceTag(307486u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Created PeriodicTask: {0}, Interval:{1}, Immediate:{2}", taskName, interval, fStartImmediately);
		m_timer = new Timer(TimerTask, null, fStartImmediately ? TimeSpan.Zero : interval, interval);
	}

	protected sealed override void DisposeManaged()
	{
		m_fStopped = true;
		DisposeBase.DisposeMember(ref m_timer);
	}

	protected sealed override void DisposeUnmanaged()
	{
	}

	private void TimerTask(object state)
	{
		lock (m_lock)
		{
			if (m_fStopped || m_fRunningTask)
			{
				return;
			}
			m_fRunningTask = true;
		}
		DateTime utcNow = DateTime.UtcNow;
		try
		{
			m_task();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(307487u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "TimerTask {0}: Unhandled exception: {1}", m_taskName, ex);
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
		}
		DateTime utcNow2 = DateTime.UtcNow;
		m_fRunningTask = false;
		if (!(utcNow2 - utcNow > m_period))
		{
			return;
		}
		ULS.SendTraceTag(307488u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "TimerTask took longer than period. Name: {0}, Period: {1}, Time: {2}", m_taskName, m_period.ToString(), (utcNow2 - utcNow).ToString());
		lock (m_lock)
		{
			if (m_timer != null)
			{
				m_timer.Change(TimeSpan.Zero, m_period);
			}
		}
	}

	public void Stop()
	{
		m_fStopped = true;
	}
}
