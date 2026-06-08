using System;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal abstract class SPBackgroundFileFiller : IDisposable
{
	private enum Status
	{
		Paused,
		Filling,
		ShuttingDown
	}

	private SPCoordinatedStreamBuffer m_csb;

	private int m_cbPageSize;

	private object m_lock;

	private volatile Exception m_exception;

	private volatile Status m_status;

	private volatile AutoResetEvent m_areShutdown;

	private SPDiagnosticsState m_diagState;

	private SPBackgroundFillerManager m_fillMgr;

	private IDisposable m_scope;

	protected SPDiagnosticsState DiagnosticsState => m_diagState;

	protected SPMonitoredScope ForegroundScope => m_scope as SPMonitoredScope;

	protected SPCoordinatedStreamBuffer StreamBuffer => m_csb;

	internal SPBackgroundFileFiller(string scopeName, SPMonitoredScope parentScope, SPBackgroundFillerManager fillerMgr, SPDiagnosticsState diagState, int pageSize, SPCoordinatedStreamBuffer csb)
	{
		m_cbPageSize = pageSize;
		m_csb = csb;
		m_lock = new object();
		m_exception = null;
		m_status = Status.Paused;
		m_areShutdown = null;
		m_diagState = diagState;
		m_fillMgr = fillerMgr;
		if (m_fillMgr != null)
		{
			m_fillMgr.AddRef();
		}
		if (parentScope == null)
		{
			parentScope = SPMonitoredScope.GetCurrentNotLike("Filler");
		}
		m_scope = SPMonitoredScopeFactory.CreateWithSpecificParent(4736198u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, scopeName, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, parentScope, new SPExecutionTimeCounter(2147483647u), new SPSqlQueryCounter(15), new SPCPUCycleCounter());
	}

	protected IDisposable SetDiagnosticsInThread()
	{
		return new SPAsyncThreadDiagnosticsContext(m_diagState);
	}

	internal void Fill()
	{
		Status status = Status.Paused;
		Exception ex = null;
		try
		{
			lock (m_lock)
			{
				status = m_status;
				ex = m_exception;
				if (status == Status.Paused && ex == null)
				{
					m_status = Status.Filling;
				}
			}
		}
		finally
		{
			if (status == Status.Paused && ex == null && m_fillMgr != null)
			{
				m_fillMgr.Increment();
			}
		}
		if (ex != null)
		{
			throw ex;
		}
		if (status == Status.Paused)
		{
			DoNextOperation();
		}
	}

	internal virtual void Pause()
	{
		Status status = Status.Paused;
		try
		{
			lock (m_lock)
			{
				status = m_status;
				if (m_status == Status.Filling)
				{
					m_status = Status.Paused;
				}
			}
		}
		finally
		{
			if (status == Status.Filling && m_fillMgr != null)
			{
				m_fillMgr.Decrement();
			}
		}
	}

	protected void DoNextOperation()
	{
		Status status = Status.Paused;
		lock (m_lock)
		{
			status = m_status;
		}
		switch (status)
		{
		case Status.Filling:
			FillNextChunk();
			return;
		case Status.ShuttingDown:
		{
			AutoResetEvent autoResetEvent = null;
			lock (m_lock)
			{
				autoResetEvent = m_areShutdown;
				m_areShutdown = null;
			}
			try
			{
				if (m_csb != null)
				{
					m_csb.DoneFilling();
					m_csb = null;
				}
			}
			finally
			{
				autoResetEvent?.Set();
			}
			break;
		}
		}
		m_csb?.WakeForError();
	}

	private void FillNextChunk()
	{
		SPInterval nextNeededInterval = m_csb.GetNextNeededInterval(m_cbPageSize);
		if (!nextNeededInterval.IsEmpty)
		{
			long offsetLeft = nextNeededInterval.OffsetLeft;
			long num = nextNeededInterval.OffsetRight;
			if (num > offsetLeft + m_cbPageSize)
			{
				num = offsetLeft + m_cbPageSize;
			}
			nextNeededInterval = SPInterval.FromEndpoints(offsetLeft, num);
			StartNextFill(nextNeededInterval);
		}
		else
		{
			Pause();
			DoNextOperation();
		}
	}

	public virtual void Dispose()
	{
		Status status = Status.Paused;
		bool flag = false;
		AutoResetEvent autoResetEvent = new AutoResetEvent(initialState: false);
		try
		{
			try
			{
				lock (m_lock)
				{
					status = m_status;
					if (status != Status.ShuttingDown)
					{
						m_status = Status.ShuttingDown;
						if (m_areShutdown == null)
						{
							m_areShutdown = autoResetEvent;
							flag = true;
						}
					}
				}
			}
			finally
			{
				if (status == Status.Filling && m_fillMgr != null)
				{
					m_fillMgr.Decrement();
				}
			}
			if (status == Status.Paused)
			{
				DoNextOperation();
			}
		}
		finally
		{
			if (flag)
			{
				autoResetEvent.WaitOne();
			}
			autoResetEvent.Close();
			if (m_fillMgr != null)
			{
				m_fillMgr.Release();
				m_fillMgr = null;
			}
		}
		if (m_scope != null)
		{
			m_scope.Dispose();
			m_scope = null;
		}
	}

	protected void RecordException(Exception e)
	{
		try
		{
			if (e.Message != SPConstants.BlobConcurrencyExceptionMessage)
			{
				ULS.SendTraceTag(846756457u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Background file fill operation caught exception: {0}", e.ToString());
				if (Environment.HasShutdownStarted)
				{
					ULS.SendTraceTag(9204417u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Shutdown started during background file fill operation");
				}
				RecordAdditionalInformationForException(e);
			}
			else
			{
				ULS.SendTraceTag(6325133u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Background file fill operation failed because the file was updated during the read: {0}", e.ToString());
			}
			lock (m_lock)
			{
				m_exception = e;
			}
			Pause();
			DoNextOperation();
		}
		catch (Exception ex)
		{
			try
			{
				ULS.SendTraceTag(1731227760u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "RecordException caught an unexpected exception {0}", ex.ToString());
			}
			catch
			{
			}
		}
	}

	protected abstract void StartNextFill(SPInterval iNext);

	protected virtual void RecordAdditionalInformationForException(Exception e)
	{
	}

	protected static int GetAppropriateByteArraySize(int chunkSize)
	{
		if (chunkSize < 64320)
		{
			return chunkSize;
		}
		return 64320;
	}
}
