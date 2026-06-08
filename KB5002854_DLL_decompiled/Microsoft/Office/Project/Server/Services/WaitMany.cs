using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Services;

internal class WaitMany
{
	internal interface IWaitResult
	{
		void Signal(int handleIndex);
	}

	internal class WaitData
	{
		private IWaitResult _waitResult;

		private int _handleIndex;

		public WaitData(int handleIndex, IWaitResult waitResult)
		{
			_handleIndex = handleIndex;
			_waitResult = waitResult;
		}

		public void Signal()
		{
			ULS.SendTraceTag(1714779184u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[WaitMany] handle {0} signalled", _handleIndex);
			_waitResult.Signal(_handleIndex);
		}
	}

	internal class WaitResult : IWaitResult, IDisposable
	{
		private object _lockData = new object();

		private ManualResetEvent _waitHandle = new ManualResetEvent(initialState: false);

		private bool _signalOccurred;

		private int _signalledHandle;

		private bool _disposed;

		private string _disposedMessage;

		public int SignalledHandle
		{
			get
			{
				ThrowHelper.ThrowIfDisposed(_disposed, "WaitResult", _disposedMessage);
				lock (_lockData)
				{
					if (!_signalOccurred)
					{
						throw new InvalidOperationException("unexpected call: handle has not been set");
					}
					return _signalledHandle;
				}
			}
		}

		public bool WaitForSignal(TimeSpan timeout, bool exitContext)
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "WaitResult", _disposedMessage);
			return _waitHandle.WaitOne(timeout, exitContext);
		}

		public void Signal(int handleIndex)
		{
			lock (_lockData)
			{
				if (!_signalOccurred)
				{
					ULS.SendTraceTag(1714779185u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[WaitMany] handle {0} was first to signal", handleIndex);
					_signalOccurred = true;
					_signalledHandle = handleIndex;
					if (_waitHandle != null)
					{
						_waitHandle.Set();
					}
				}
			}
		}

		private void Dispose(bool disposing)
		{
			if (_disposed)
			{
				return;
			}
			if (disposing)
			{
				lock (_lockData)
				{
					if (_waitHandle != null)
					{
						_waitHandle.Close();
						_waitHandle = null;
					}
				}
			}
			_disposed = true;
			_disposedMessage = string.Format(CultureInfo.InvariantCulture, "dispose stacktrace = {0}, managed thread id = {1}", new object[2]
			{
				new StackTrace(),
				Thread.CurrentThread.ManagedThreadId
			});
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}
	}

	private sealed class WaitOnceForAllResult : IWaitResult, IDisposable
	{
		private readonly int _waitHandleCount;

		private int _completedWaitHandleCount;

		private object _lockObject = new object();

		private ManualResetEvent _waitAllHandle = new ManualResetEvent(initialState: false);

		private bool _disposed;

		private string _disposedMessage;

		public WaitOnceForAllResult(int waitHandleCount)
		{
			_waitHandleCount = waitHandleCount;
		}

		public bool WaitForSignal(TimeSpan timeout, bool exitContext)
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "WaitOnceForAllResult", _disposedMessage);
			if (_waitAllHandle.WaitOne(timeout, exitContext))
			{
				if (_completedWaitHandleCount == _waitHandleCount)
				{
					return true;
				}
				return false;
			}
			return false;
		}

		public void Signal(int handleIndex)
		{
			lock (_lockObject)
			{
				_completedWaitHandleCount++;
				if (_completedWaitHandleCount == _waitHandleCount && _waitAllHandle != null)
				{
					_waitAllHandle.Set();
				}
			}
		}

		private void Dispose(bool disposing)
		{
			if (_disposed)
			{
				return;
			}
			if (disposing)
			{
				lock (_lockObject)
				{
					if (_waitAllHandle != null)
					{
						_waitAllHandle.Dispose();
						_waitAllHandle = null;
					}
				}
			}
			_disposed = true;
			_disposedMessage = string.Format(CultureInfo.InvariantCulture, "dispose stacktrace = {0}, managed thread id = {1}", new object[2]
			{
				new StackTrace(),
				Thread.CurrentThread.ManagedThreadId
			});
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}
	}

	public static bool WaitAny(WaitHandle[] waitHandles, out int signalledWaitHandleIndex)
	{
		return WaitAny(waitHandles, -1, out signalledWaitHandleIndex);
	}

	public static bool WaitAny(WaitHandle[] waitHandles, int millisecondsTimeout, out int signalledWaitHandleIndex)
	{
		return WaitAny(waitHandles, millisecondsTimeout, exitContext: false, out signalledWaitHandleIndex);
	}

	public static bool WaitAny(WaitHandle[] waitHandles, TimeSpan timeout, out int signalledWaitHandleIndex)
	{
		return WaitAny(waitHandles, timeout, exitContext: false, out signalledWaitHandleIndex);
	}

	public static bool WaitAny(WaitHandle[] waitHandles, int millisecondsTimeout, bool exitContext, out int signalledWaitHandleIndex)
	{
		return WaitAny(waitHandles, new TimeSpan(0, 0, 0, 0, millisecondsTimeout), exitContext, out signalledWaitHandleIndex);
	}

	public static bool WaitAny(WaitHandle[] waitHandles, TimeSpan timeout, bool exitContext, out int signalledWaitHandleIndex)
	{
		signalledWaitHandleIndex = -1;
		if (waitHandles == null)
		{
			throw new ArgumentNullException("waitHandles");
		}
		foreach (WaitHandle waitHandle in waitHandles)
		{
			if (waitHandle == null)
			{
				throw new ArgumentException("waitHandles contained null handle");
			}
			if (!(waitHandle is ManualResetEvent) && !(waitHandle is ProcessWaitHandle))
			{
				throw new ArgumentException("WaitMany cannot correctly handle arguments that are not ManualResetEvents");
			}
		}
		int num = waitHandles.Length;
		if (num <= 64)
		{
			ULS.SendTraceTag(1714778999u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[WaitMany] using WaitHandle.WaitAny to wait on {0} handles ", num);
			int num2 = WaitHandle.WaitAny(waitHandles, timeout, exitContext);
			if (num2 == 258)
			{
				return false;
			}
			signalledWaitHandleIndex = num2;
			return true;
		}
		ULS.SendTraceTag(1714779000u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[WaitMany] starting to wait on {0} handles", num);
		RegisteredWaitHandle[] array = new RegisteredWaitHandle[num];
		try
		{
			using WaitResult waitResult = new WaitResult();
			for (int j = 0; j < num; j++)
			{
				WaitData state = new WaitData(j, waitResult);
				array[j] = ThreadPool.RegisterWaitForSingleObject(waitHandles[j], WaitProc, state, -1, executeOnlyOnce: true);
			}
			if (waitResult.WaitForSignal(timeout, exitContext))
			{
				int signalledHandle = waitResult.SignalledHandle;
				ULS.SendTraceTag(1714779001u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[WaitMany] handle {0} being returned", signalledHandle);
				signalledWaitHandleIndex = signalledHandle;
				return true;
			}
			ULS.SendTraceTag(1714779002u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[WaitMany] timeout occurred");
			return false;
		}
		finally
		{
			RegisteredWaitHandle[] array2 = array;
			for (int k = 0; k < array2.Length; k++)
			{
				array2[k]?.Unregister(null);
			}
		}
	}

	private static void WaitProc(object state, bool timedOut)
	{
		if (state is WaitData waitData)
		{
			waitData.Signal();
		}
	}

	public static bool WaitOnceForAll(WaitHandle[] waitHandles, TimeSpan timeout, bool exitContext)
	{
		if (waitHandles == null || waitHandles.Length == 0)
		{
			throw new ArgumentNullException("waitHandles", "waitHandles is null or empty");
		}
		foreach (WaitHandle waitHandle in waitHandles)
		{
			if (waitHandle == null)
			{
				throw new ArgumentException("waitHandles contained null handle");
			}
			if (!(waitHandle is ManualResetEvent) && !(waitHandle is ProcessWaitHandle))
			{
				throw new ArgumentException("WaitOnceForAll cannot correctly handle arguments that are not ManualResetEvents");
			}
		}
		int num = waitHandles.Length;
		ULS.SendTraceTag(1832347509u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[WaitMany] starting to wait once for all on {0} handles", num);
		RegisteredWaitHandle[] array = new RegisteredWaitHandle[num];
		try
		{
			using WaitOnceForAllResult waitOnceForAllResult = new WaitOnceForAllResult(num);
			for (int j = 0; j < num; j++)
			{
				WaitData state = new WaitData(j, waitOnceForAllResult);
				array[j] = ThreadPool.RegisterWaitForSingleObject(waitHandles[j], WaitProc, state, -1, executeOnlyOnce: true);
			}
			return waitOnceForAllResult.WaitForSignal(timeout, exitContext);
		}
		finally
		{
			RegisteredWaitHandle[] array2 = array;
			for (int k = 0; k < array2.Length; k++)
			{
				array2[k]?.Unregister(null);
			}
		}
	}
}
