using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPTimerJobAsyncResult : IAsyncResult, IDisposable
{
	private bool m_IsWaiting;

	private bool m_IsCompleted;

	private bool m_CallbackExecuted;

	private Guid m_JobDefinitionId;

	private DateTime m_EndWaitTimeUtc;

	private SPTimerJobWaitHandle m_WaitHandle;

	private AsyncCallback m_Callback;

	private object m_State;

	private object m_SetupLock = new object();

	private object m_CallbackLock = new object();

	private Exception m_FirstLoggedException;

	public object AsyncState => m_State;

	public bool CompletedSynchronously => false;

	public WaitHandle AsyncWaitHandle => m_WaitHandle;

	public bool IsCompleted
	{
		get
		{
			if (!m_IsCompleted && SPJobDefinition.JobHasCompleted(m_JobDefinitionId))
			{
				m_IsCompleted = true;
			}
			return m_IsCompleted;
		}
	}

	private SPTimerJobAsyncResult(SPJobDefinition jobDefinition, TimeSpan timeout, AsyncCallback callback, object state)
	{
		if (null == jobDefinition)
		{
			throw new ArgumentNullException("jobDefinition");
		}
		if (jobDefinition.IsRecurring)
		{
			throw new InvalidOperationException();
		}
		m_JobDefinitionId = jobDefinition.Id;
		m_EndWaitTimeUtc = DateTime.UtcNow.Add(timeout);
		m_IsCompleted = false;
		m_Callback = callback;
		m_State = state;
		m_WaitHandle = new SPTimerJobWaitHandle(this);
	}

	public static SPTimerJobAsyncResult Create(SPJobDefinition jobDefinition, TimeSpan timeout, AsyncCallback callback, object state)
	{
		SPTimerJobAsyncResult sPTimerJobAsyncResult = new SPTimerJobAsyncResult(jobDefinition, timeout, callback, state);
		ULS.SendTraceTag(1647932725u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SPTimerJobAsyncResult '{0}': Created SPTimerJobAsyncResult.", jobDefinition.Id.ToString());
		if (sPTimerJobAsyncResult.m_Callback != null)
		{
			sPTimerJobAsyncResult.AsyncWaitForCompletion();
		}
		return sPTimerJobAsyncResult;
	}

	public void End()
	{
		ULS.SendTraceTag(1647932726u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SPTimerJobAsyncResult '{0}': SPTimerJobAsyncResult.End() invoked.", m_JobDefinitionId.ToString());
		if (!IsCompleted)
		{
			ULS.SendTraceTag(1647932727u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SPTimerJobAsyncResult '{0}': Timer job has not completed.  Blocking until job completes.", m_JobDefinitionId.ToString());
			if (!m_IsWaiting)
			{
				lock (m_SetupLock)
				{
					if (!m_IsWaiting)
					{
						WaitForCompletion(m_State);
					}
					else
					{
						TimeSpan timeout = CalculateTimeOut();
						AsyncWaitHandle.WaitOne(timeout, exitContext: false);
					}
				}
			}
			else
			{
				TimeSpan timeout2 = CalculateTimeOut();
				AsyncWaitHandle.WaitOne(timeout2, exitContext: false);
			}
		}
		if (m_FirstLoggedException != null)
		{
			throw m_FirstLoggedException;
		}
	}

	internal void AsyncWaitForCompletion()
	{
		if (m_IsWaiting)
		{
			return;
		}
		lock (m_SetupLock)
		{
			if (!m_IsWaiting)
			{
				ThreadPool.QueueUserWorkItem(WaitForCompletion);
				Thread.MemoryBarrier();
				m_IsWaiting = true;
				ULS.SendTraceTag(1647932728u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SPTimerJobAsyncResult '{0}': Background thread created.  Actively waiting for job completion.", m_JobDefinitionId.ToString());
			}
		}
	}

	private void WaitForCompletion(object state)
	{
		try
		{
			SPJobDefinition sPJobDefinition = SPFarm.LocalOrThrow.GetObject(m_JobDefinitionId) as SPJobDefinition;
			if (null != sPJobDefinition)
			{
				TimeSpan timeout = CalculateTimeOut();
				sPJobDefinition.WaitForCompletion(timeout);
			}
			ExecuteCallback();
			m_WaitHandle.Set();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1647932729u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SPTimerJobAsyncResult '{0}': An error occurred while waiting for completion: {1}", m_JobDefinitionId.ToString(), ex.ToString());
			if (m_FirstLoggedException == null)
			{
				m_FirstLoggedException = ex;
				m_WaitHandle.Set();
			}
		}
	}

	private TimeSpan CalculateTimeOut()
	{
		TimeSpan result = m_EndWaitTimeUtc.Subtract(DateTime.UtcNow);
		if (result.CompareTo(TimeSpan.Zero) < 0)
		{
			result = TimeSpan.Zero;
		}
		return result;
	}

	private void ExecuteCallback()
	{
		if (m_CallbackExecuted)
		{
			return;
		}
		lock (m_CallbackLock)
		{
			if (m_CallbackExecuted)
			{
				return;
			}
			if (m_Callback != null)
			{
				try
				{
					m_Callback(this);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1647932769u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SPTimerJobAsyncResult '{0}': Exception thrown while executing completion callback: {1}", m_JobDefinitionId.ToString(), ex.ToString());
				}
			}
			m_CallbackExecuted = true;
		}
	}

	public void Dispose()
	{
		if (m_WaitHandle != null)
		{
			((IDisposable)m_WaitHandle).Dispose();
			m_WaitHandle = null;
		}
	}
}
