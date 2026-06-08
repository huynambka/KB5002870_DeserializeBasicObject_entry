using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Access.Services.BackgroundTasks;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class ExcelServerThreadPool : IThreadPool
{
	internal sealed class ExecutionState : MandatoryDisposeObject
	{
		private ExcelServerRegionalSettings m_regionalSettings;

		private ExcelServerRegionalSettings m_previousSettings;

		private OperationContext m_operationContext;

		private OperationContext m_previousOperationContext;

		private IHostExecutionContext m_hostContext;

		private IDisposable m_hostContextScope;

		private WaitCallback m_cachedWaitCallback;

		private WaitOrTimerCallback m_cachedWaitOrTimerCallback;

		private object m_callerState;

		private ManagedContextBase m_context;

		private ExecutionContext m_executionContext;

		private uint m_previousThreadLCID;

		private bool m_contextUsed;

		private WaitCallback m_precreatedInternalCallback;

		internal object CallerState => m_callerState;

		public ExecutionState()
		{
			m_precreatedInternalCallback = QueueUserWorkItemCallback;
		}

		internal void SetCallbackInformation(WaitOrTimerCallback callback)
		{
			m_cachedWaitOrTimerCallback = callback;
			RuntimeHelpers.PrepareDelegate(callback);
		}

		internal void SetCallbackInformation(WaitCallback callback, object callerState)
		{
			m_cachedWaitCallback = callback;
			m_callerState = callerState;
			RuntimeHelpers.PrepareDelegate(callback);
		}

		internal void InheritExecutionContext()
		{
			m_executionContext = ExecutionContext.Capture().CreateCopy();
			m_precreatedInternalCallback = QueueUserWorktItemCallbackWithExecutionContext;
		}

		internal void InheritRegionalSettings()
		{
			m_regionalSettings = ExcelServerRegionalSettings.Current.Clone();
		}

		internal void InheritOperationContext()
		{
			m_operationContext = OperationContext.Current;
		}

		internal void InheritHostContext()
		{
			m_hostContext = ApplicationHost.SessionHost.CaptureExecutionContext();
		}

		internal void InheritManagedContext()
		{
			InheritManagedContext(null);
		}

		internal void InheritManagedContext(ManagedContextBase context)
		{
			if (context == null)
			{
				context = ManagedContextBase.Current;
			}
			if (context != null)
			{
				m_context = context.Clone();
				m_context.PreprepareContext();
			}
		}

		internal WaitCallback GetQueueUserItemDelegate()
		{
			return m_precreatedInternalCallback;
		}

		[PreJit]
		internal void RegisterWaitForSingleObjectCallback(object state, bool timedOut)
		{
			ManagedContextBase.SetContext(m_context);
			try
			{
				InitializeThreadRegionalSettings();
				InitializeOperationContext();
				InitializeHostContext();
				m_cachedWaitOrTimerCallback(state, timedOut);
			}
			finally
			{
				CleanUpThread();
			}
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (!m_contextUsed && m_context != null)
			{
				m_context.Dispose();
				m_context = null;
			}
		}

		private void CleanUpThread()
		{
			ManagedContextBase.ResetContext();
			RestoreHostContext();
			RestoreOperationContext();
			RestoreThreadRegionalSettings();
			Dispose();
		}

		[PreJit]
		private void QueueUserWorkItemCallback(object state)
		{
			ManagedContextBase.SetContext(m_context);
			try
			{
				m_contextUsed = true;
				InitializeThreadRegionalSettings();
				InitializeOperationContext();
				InitializeHostContext();
				if (m_context != null)
				{
					m_context.ExecutionStarted();
				}
				m_cachedWaitCallback(state);
			}
			finally
			{
				if (m_context != null)
				{
					m_context.ExecutionEnded();
				}
				CleanUpThread();
			}
		}

		[PreJit]
		private void QueueUserWorktItemCallbackWithExecutionContext(object state)
		{
			ExecutionContext.Run(m_executionContext, QueueUserWorkItemCallback, state);
		}

		[PreJit]
		private void InitializeThreadRegionalSettings()
		{
			m_previousSettings = ExcelServerRegionalSettings.Detach();
			m_previousThreadLCID = SafeNativeMethods.GetThreadLocale();
			ExcelServerRegionalSettings.Current = m_regionalSettings;
		}

		[PreJit]
		private void InitializeOperationContext()
		{
			m_previousOperationContext = OperationContext.Current;
			OperationContext.Current = m_operationContext;
		}

		[PreJit]
		private void InitializeHostContext()
		{
			if (m_hostContext != null)
			{
				m_hostContextScope = m_hostContext.Inherit();
			}
		}

		[PreJit]
		private void RestoreThreadRegionalSettings()
		{
			if (m_previousSettings != null)
			{
				ExcelServerRegionalSettings.Attach(m_previousSettings);
				SafeNativeMethods.SetThreadLocale(m_previousThreadLCID);
			}
		}

		[PreJit]
		private void RestoreOperationContext()
		{
			if (m_previousOperationContext != null)
			{
				OperationContext.Current = m_previousOperationContext;
			}
		}

		[PreJit]
		private void RestoreHostContext()
		{
			if (m_hostContextScope != null)
			{
				m_hostContextScope.Dispose();
				m_hostContextScope = null;
			}
		}
	}

	private sealed class ThreadCleanupTask : BackgroundTask
	{
		public override void Execute()
		{
			ProcessWorkerItemQueue();
			base.TaskSite.SetNextExecutionTime(TimeSpan.FromSeconds(5.0));
		}
	}

	private static Queue<ExecutionState> s_workItemQueue = new Queue<ExecutionState>();

	private static object s_workItemQueueLock = new object();

	private static ThreadCleanupTask s_cleanupTask = new ThreadCleanupTask();

	private static ExcelServerThreadPool s_instance = new ExcelServerThreadPool();

	internal static ExcelServerThreadPool Instance => s_instance;

	public void Queue(WaitCallback callback, object callerState, ManagedContextBase context)
	{
		QueueUserWorkItem(callback, callerState, context);
	}

	internal static void RegisterWithBackgroundTaskManager(BackgroundTaskManager manager)
	{
		manager.RegisterTask("ExcelServerThreadPool.QueueConsiderate", s_cleanupTask, TaskModel.Shared);
	}

	internal static void QueueUserWorkItem(WaitCallback callback)
	{
		QueueUserWorkItem(callback, (object)null, (ManagedContextBase)null);
	}

	internal static void QueueUserWorkItem(WaitCallback callback, object state)
	{
		QueueUserWorkItem(callback, state, (ManagedContextBase)null);
	}

	internal static void QueueUserWorkItem(WaitCallback callback, ManagedContextBase context)
	{
		QueueUserWorkItem(callback, null, context);
	}

	internal static void QueueUserWorkItem(WaitCallback callback, object callerState, ManagedContextBase context)
	{
		ExecutionState executionState = new ExecutionState();
		executionState.InheritRegionalSettings();
		executionState.InheritOperationContext();
		executionState.InheritHostContext();
		executionState.InheritManagedContext(context);
		executionState.SetCallbackInformation(callback, callerState);
		PrivateQueueUserWorkItem(executionState);
	}

	internal static void QueueUserWorkItem(WaitCallback callback, object callerState, ExecutionState executionState)
	{
		executionState.SetCallbackInformation(callback, callerState);
		PrivateQueueUserWorkItem(executionState);
	}

	internal static ExecutionState CreateDeferredQueuableExecutionState()
	{
		return CreateDeferredQueuableExecutionState(null);
	}

	internal static ExecutionState CreateDeferredQueuableExecutionState(ManagedContextBase context)
	{
		ExecutionState executionState = new ExecutionState();
		executionState.InheritRegionalSettings();
		executionState.InheritOperationContext();
		executionState.InheritHostContext();
		executionState.InheritExecutionContext();
		executionState.InheritManagedContext(context);
		return executionState;
	}

	internal static void QueueConsiderateWorkItem(WaitCallback callback, object state)
	{
		ExecutionState executionState = new ExecutionState();
		executionState.InheritExecutionContext();
		executionState.InheritRegionalSettings();
		executionState.InheritOperationContext();
		executionState.InheritHostContext();
		executionState.InheritManagedContext();
		executionState.SetCallbackInformation(callback, state);
		lock (s_workItemQueueLock)
		{
			s_workItemQueue.Enqueue(executionState);
			if (!DebugManager.IsBehaviorOverridden(DebugManager.BehaviorChange.AlwaysDeferConsiderateItems))
			{
				UnsafeProcessWorkerItemQueue();
			}
		}
	}

	internal static void ProcessWorkerItemQueue()
	{
		lock (s_workItemQueueLock)
		{
			UnsafeProcessWorkerItemQueue();
		}
	}

	internal static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callback, object state, int millisecondsTimeoutInterval, bool executeOnlyOnce)
	{
		ExecutionState executionState = new ExecutionState();
		executionState.InheritRegionalSettings();
		executionState.InheritOperationContext();
		executionState.InheritHostContext();
		executionState.InheritManagedContext();
		executionState.SetCallbackInformation(callback);
		return ThreadPool.RegisterWaitForSingleObject(waitObject, executionState.RegisterWaitForSingleObjectCallback, state, millisecondsTimeoutInterval, executeOnlyOnce);
	}

	internal static void LogThreadPoolThreadStatus()
	{
		try
		{
			ThreadPool.GetAvailableThreads(out var workerThreads, out var completionPortThreads);
			ThreadPool.GetMinThreads(out var workerThreads2, out completionPortThreads);
			ULS.SendTraceTag(78404u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ThreadPool status: Available Worker Threads:{0}. Min worker threads:{1}", workerThreads, workerThreads2);
		}
		catch (OutOfMemoryException)
		{
		}
	}

	[Conditional("DEBUG")]
	private static void CheckBackgroundTaskManagerConnection()
	{
	}

	private static bool PrivateQueueUserWorkItem(ExecutionState threadPoolExecutionState)
	{
		return ThreadPool.QueueUserWorkItem(threadPoolExecutionState.GetQueueUserItemDelegate(), threadPoolExecutionState.CallerState);
	}

	private static bool UnsafeProcessWorkerItemQueue()
	{
		try
		{
			if (s_workItemQueue.Count == 0)
			{
				return true;
			}
			ThreadPool.GetAvailableThreads(out var workerThreads, out var completionPortThreads);
			ThreadPool.GetMinThreads(out var workerThreads2, out completionPortThreads);
			try
			{
				ULS.SendTraceTag(78406u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServerThreadPool.UnsafeProcessWorkerItemQueue: Available Worker Threads:{0}. Min worker threads:{1}", workerThreads, workerThreads2);
			}
			catch (OutOfMemoryException)
			{
			}
			for (; workerThreads > workerThreads2 && s_workItemQueue.Count > 0; workerThreads--)
			{
				ExecutionState threadPoolExecutionState = s_workItemQueue.Peek();
				try
				{
					if (!PrivateQueueUserWorkItem(threadPoolExecutionState))
					{
						break;
					}
					s_workItemQueue.Dequeue();
					continue;
				}
				catch (Exception ex2)
				{
					HelperMethods.HandleShutdown(ex2);
					throw;
				}
			}
		}
		catch (OutOfMemoryException)
		{
			ULS.SendTraceTag(78407u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelServerThreadPool.UnsafeProcessWorkItemQueue: Got an OOM when trying to queue.");
		}
		return s_workItemQueue.Count == 0;
	}
}
