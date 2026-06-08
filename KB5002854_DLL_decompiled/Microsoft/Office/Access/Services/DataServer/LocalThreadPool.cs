using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class LocalThreadPool : IThreadPool
{
	internal class PendingWorkItemsExceededArgs : EventArgs
	{
		private WaitCallback m_waitCallback;

		private object m_userState;

		internal object UserState => m_userState;

		internal WaitCallback WaitCallback => m_waitCallback;

		internal PendingWorkItemsExceededArgs(WaitCallback callback, object userState)
		{
			m_waitCallback = callback;
			m_userState = userState;
		}
	}

	internal sealed class AcquisitionToken : IDisposable
	{
		private LocalThreadPool m_localThreadPool;

		private bool m_pending;

		private bool m_acquired;

		private int m_id;

		internal bool Pending => m_pending;

		private LocalThreadPool LocalThreadPool => m_localThreadPool;

		internal AcquisitionToken(LocalThreadPool pool, bool pending)
		{
			m_localThreadPool = pool;
			m_pending = pending;
			m_id = MandatoryDisposeObject.ConstructorCode(typeof(AcquisitionToken));
			GC.SuppressFinalize(this);
		}

		public void Dispose()
		{
			Release();
		}

		internal void UnsafeAcquire()
		{
			m_acquired = true;
			LocalThreadPool.IncrementCurrentThreads(this);
			GC.ReRegisterForFinalize(this);
		}

		internal void Release()
		{
			m_acquired = false;
			LocalThreadPool.DecremenetCurrentThreads(this);
			GC.SuppressFinalize(this);
		}
	}

	private sealed class ExecutionInfo
	{
		private LocalThreadPool m_threadPool;

		private WaitCallback m_callback;

		private object m_userState;

		private ExcelServerThreadPool.ExecutionState m_executionState;

		private AcquisitionToken m_acquisitionToken;

		internal AcquisitionToken AcquisitionToken
		{
			get
			{
				return m_acquisitionToken;
			}
			set
			{
				m_acquisitionToken = value;
			}
		}

		internal ExcelServerThreadPool.ExecutionState ExecutionState
		{
			get
			{
				return m_executionState;
			}
			set
			{
				m_executionState = value;
			}
		}

		internal WaitCallback WaitCallback
		{
			get
			{
				return m_callback;
			}
			set
			{
				m_callback = value;
			}
		}

		internal object UserState
		{
			get
			{
				return m_userState;
			}
			set
			{
				m_userState = value;
			}
		}

		private LocalThreadPool ThreadPool => m_threadPool;

		internal ExecutionInfo(LocalThreadPool threadPool)
		{
			m_threadPool = threadPool;
		}

		[PreJit]
		internal void ExecuteCallback(object state)
		{
			try
			{
				ULS.SendTraceTag(78600u, UlsInformation.CalculationServer, ULSTraceLevel.VerboseEx, "ExecutionInfo.ExecuteCallback: Starting... (Execution belongs to LocalThreadPool '{0}')", ThreadPool);
				WaitCallback(UserState);
				ThreadComplete(AcquisitionToken);
				ULS.SendTraceTag(78601u, UlsInformation.CalculationServer, ULSTraceLevel.VerboseEx, "ExecutionInfo.ExecuteCallback: Complete...");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(78603u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "LocalThreadPool.ExecutionInfo.ExecuteCallback: Died inside a critical method. Error was:{0}", ex);
				throw;
			}
		}
	}

	private int m_maxThreads;

	private int m_currentThreads;

	private LockInfo m_lock = new LockInfo();

	private Queue<ExecutionInfo> m_pendingItems = new Queue<ExecutionInfo>();

	private string m_name;

	private int? m_maxPending;

	internal string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	internal int MaxThreads
	{
		get
		{
			return m_maxThreads;
		}
		set
		{
			m_maxThreads = value;
		}
	}

	internal int? MaxPending
	{
		get
		{
			return m_maxPending;
		}
		set
		{
			m_maxPending = value;
		}
	}

	internal int CurrentThreads => m_currentThreads;

	private int MaxPendingInternal => m_maxPending.HasValue ? m_maxPending.Value : int.MaxValue;

	internal event EventHandler<PendingWorkItemsExceededArgs> OnPendingWorkItemsExceeded;

	internal LocalThreadPool(int maxThreads, string name)
		: this(maxThreads, name, null)
	{
	}

	internal LocalThreadPool(int maxThreads, string name, int? maxPending)
	{
		m_maxThreads = maxThreads;
		m_name = name;
		m_maxPending = maxPending;
	}

	public override string ToString()
	{
		try
		{
			using (new ExcelServerLock(m_lock))
			{
				return string.Format(CultureInfo.InvariantCulture, "LocalThreadPool {{Name='{0}', MaxThreads={1}, Current Threads={2}, Pending={3}}}", Name, MaxThreads, CurrentThreads, m_pendingItems.Count);
			}
		}
		catch (OutOfMemoryException)
		{
			return "Outofmemory";
		}
	}

	public void Queue(WaitCallback callback, object callerState, ManagedContextBase context)
	{
		QueueUserWorkItem(callback, callerState, context);
	}

	internal void QueueUserWorkItem(WaitCallback callback, object callerState, ManagedContextBase context)
	{
		QueueUserWorkItem(callback, callerState, context, allowCallerControl: false);
	}

	internal AcquisitionToken QueueUserWorkItem(WaitCallback callback, object callerState, ManagedContextBase context, bool allowCallerControl)
	{
		int maxThreads = MaxThreads;
		int maxPendingInternal = MaxPendingInternal;
		bool flag = false;
		ExecutionInfo executionInfo = new ExecutionInfo(this);
		executionInfo.UserState = callerState;
		executionInfo.WaitCallback = callback;
		using (new ExcelServerLock(m_lock))
		{
			ULS.SendTraceTag(78559u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "LocalThreadPool.QueueUserWorkItem: {0}", this);
			if (CurrentThreads >= maxThreads)
			{
				ULS.SendTraceTag(78560u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "LocalThreadPool.QueueUserWorkItem: Deferring a call because current thread-count ({0}) is over or at the max ({1})", CurrentThreads, maxThreads);
				if (m_pendingItems.Count >= maxPendingInternal)
				{
					ULS.SendTraceTag(78561u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "LocalThreadPool.QueueUserWorkItem: Pending item list exceeded. Calling event now.");
					FirePendingWorkItemsExceeded(callback, callerState);
					ULS.SendTraceTag(78562u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "LocalThreadPool.QueueUserWorkItem: Fired the event that says that the maximum pending items have been exceeded and the call has not been thrown from. Continuing.");
				}
				ExcelServerThreadPool.ExecutionState executionState = ExcelServerThreadPool.CreateDeferredQueuableExecutionState(context);
				executionInfo.ExecutionState = executionState;
				flag = true;
			}
			executionInfo.AcquisitionToken = new AcquisitionToken(this, flag);
			if (flag)
			{
				m_pendingItems.Enqueue(executionInfo);
			}
			else
			{
				executionInfo.AcquisitionToken.UnsafeAcquire();
			}
		}
		AcquisitionToken result = null;
		if (!flag)
		{
			if (allowCallerControl)
			{
				ULS.SendTraceTag(78563u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "LocalThreadPool.QueueUserWorkItem: Local threadpool has allowCallerControl==true. Running call on this thread.");
				result = executionInfo.AcquisitionToken;
			}
			else
			{
				ULS.SendTraceTag(78592u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "LocalThreadPool.QueueUserWorkItem: Queuing a work item immediatly - there are enough thread slots available.");
				try
				{
					ExcelServerThreadPool.QueueUserWorkItem(executionInfo.ExecuteCallback, null, context);
				}
				catch (Exception)
				{
					executionInfo.AcquisitionToken.Release();
					throw;
				}
			}
		}
		return result;
	}

	[PreJit]
	private static void ThreadComplete(AcquisitionToken token)
	{
		token.Release();
	}

	private void IncrementCurrentThreads(AcquisitionToken token)
	{
		m_currentThreads++;
	}

	private void DecremenetCurrentThreads(AcquisitionToken token)
	{
		int maxThreads = MaxThreads;
		ExcelServerLock.TryEnter(m_lock);
		try
		{
			m_currentThreads--;
			while (CurrentThreads < maxThreads && m_pendingItems.Count > 0)
			{
				try
				{
					ULS.SendTraceTag(78595u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "LocalThreadPool.ThreadComplete: {0}", this);
				}
				catch (OutOfMemoryException)
				{
				}
				ExecutionInfo executionInfo = m_pendingItems.Dequeue();
				executionInfo.AcquisitionToken.UnsafeAcquire();
				try
				{
					ExcelServerThreadPool.QueueUserWorkItem(executionInfo.ExecuteCallback, null, executionInfo.ExecutionState);
				}
				catch (Exception)
				{
					executionInfo.AcquisitionToken.Release();
					throw;
				}
			}
		}
		finally
		{
			ExcelServerLock.Exit(m_lock);
		}
	}

	private void FirePendingWorkItemsExceeded(WaitCallback waitCallback, object userState)
	{
		if (this.OnPendingWorkItemsExceeded != null)
		{
			this.OnPendingWorkItemsExceeded(this, new PendingWorkItemsExceededArgs(waitCallback, userState));
		}
	}
}
