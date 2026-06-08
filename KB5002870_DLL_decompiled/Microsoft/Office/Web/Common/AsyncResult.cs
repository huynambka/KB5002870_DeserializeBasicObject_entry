using System;
using System.Threading;
using Microsoft.Office.Ofc.Threading;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class AsyncResult<T> : DisposableObjectBase, IAsyncResultBase<T>, IAsyncResult, IDisposable
{
	private readonly AsyncCallback _callback;

	private readonly object _state;

	private ManualResetEvent _waitHandle;

	private T _result;

	private Exception _exception;

	private volatile bool _completed;

	private volatile bool _completedSynchronously;

	private volatile bool _disposed;

	private readonly Alarm _timeoutAlarm;

	private readonly Guid _correlationId;

	public object AsyncState => _state;

	public WaitHandle AsyncWaitHandle
	{
		get
		{
			ValidateNotDisposed();
			if (_waitHandle == null)
			{
				ManualResetEvent manualResetEvent = new ManualResetEvent(_completed);
				if (Interlocked.CompareExchange(ref _waitHandle, manualResetEvent, null) == null)
				{
					if (_completed)
					{
						manualResetEvent.Set();
					}
				}
				else
				{
					manualResetEvent.Close();
				}
			}
			return _waitHandle;
		}
	}

	public bool CompletedSynchronously => _completedSynchronously;

	public Guid CorrelationId => _correlationId;

	public bool IsCompleted => _completed;

	public T Result
	{
		get
		{
			if (_exception != null)
			{
				if (!string.IsNullOrEmpty(_exception.StackTrace))
				{
					Log.TraceTag(3220771u, (LogCategory)684, Log.Level.Info, "AsyncResult::get_Result - Rethrowing already thrown exception {0}", _exception);
				}
				throw _exception;
			}
			return _result;
		}
	}

	public AsyncResult(AsyncCallback callback, object state)
		: this(callback, state, TimeSpan.FromMinutes(5.0))
	{
	}

	public AsyncResult(AsyncCallback callback, object state, TimeSpan timeout)
		: this(callback, state, timeout, Alarm.DefaultDelayQueue)
	{
	}

	public AsyncResult(AsyncCallback callback, object state, TimeSpan timeout, IDelayQueue delayQueue)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		_callback = ((callback == null) ? null : callback);
		_state = ((state == null) ? null : state);
		_waitHandle = null;
		_result = default(T);
		_exception = null;
		_completed = false;
		_completedSynchronously = false;
		if (timeout > TimeSpan.Zero)
		{
			_timeoutAlarm = new Alarm(timeout, (Action<object>)OnTimeoutAlarm, (object)timeout, delayQueue);
			_correlationId = Log.CorrelationGet();
		}
		else
		{
			Log.TraceTag(1591196u, (LogCategory)684, Log.Level.Verbose, "AsyncResult::AsyncResult - Zero/Negative timeout specified. Timeout disabled");
			_timeoutAlarm = null;
		}
	}

	private void OnTimeoutAlarm(object state)
	{
		using (new CorrelationStarter(_correlationId))
		{
			try
			{
				Log.TraceTag(1591197u, (LogCategory)684, Log.Level.Warning, "AsyncResult::OnTimeoutAlarm");
				SetCompleted(new TimeoutException($"AsyncResult operation exceeded timeout of {(TimeSpan)state}"));
			}
			catch (Exception ex)
			{
				Log.TraceTag(1591198u, (LogCategory)684, Log.Level.Error, "AsyncResult::OnTimeoutAlarm - unhandled exception {0}", ex);
				if (ExceptionUtils.IsFatalException(ex))
				{
					throw;
				}
			}
		}
	}

	public virtual IAsyncResult SetCompleted(T result)
	{
		return SetCompleted(result, null, completedSynchronously: false);
	}

	public IAsyncResult SetCompleted(T result, bool completedSynchronously)
	{
		return SetCompleted(result, null, completedSynchronously);
	}

	public virtual IAsyncResult SetCompleted(Exception e)
	{
		return SetCompleted(default(T), e, completedSynchronously: false);
	}

	public IAsyncResult SetCompleted(Exception e, bool completedSynchronously)
	{
		return SetCompleted(default(T), e, completedSynchronously);
	}

	public IAsyncResult SetCompleted(T result, Exception e, bool completedSynchronously)
	{
		if (_completed)
		{
			string empty = string.Empty;
			Log.ShipAssertTag(1986620769u, (LogCategory)684, false, "SetCompleted() can be called only once. Previously completed by:\n{0}", empty);
			return this;
		}
		if (_timeoutAlarm != null)
		{
			_timeoutAlarm.Dispose();
		}
		ValidateNotDisposed();
		if (e != null)
		{
			_exception = e;
			if (!string.IsNullOrEmpty(_exception.StackTrace))
			{
				Log.TraceTag(3220800u, (LogCategory)684, Log.Level.Info, "AsyncResult::SetCompleted - Completed with unthrown exception {0}", _exception);
			}
		}
		if (result != null)
		{
			_result = result;
		}
		_completed = true;
		_completedSynchronously = completedSynchronously;
		if (_waitHandle != null)
		{
			_waitHandle.Set();
		}
		if (_callback != null)
		{
			try
			{
				_callback(this);
			}
			catch (Exception ex)
			{
				if (ex is InvalidOperationException)
				{
					throw;
				}
				if (ExceptionUtils.IsFatalException(ex))
				{
					Log.TraceTag(1752266803u, (LogCategory)684, Log.Level.Warning, "Fatal exception received from an async callback: {0}", ex);
					throw;
				}
				Log.ShipAssertTag(2020571504u, (LogCategory)684, false, "Exception received from a async callback {0}", ex);
				throw new InvalidOperationException("Async callback threw exception (check inner exception)", ex);
			}
		}
		return this;
	}

	private void ValidateNotDisposed()
	{
		if (_disposed)
		{
			Log.ShipAssertTag(2885381u, (LogCategory)684, condition: false, "AsyncResult being used after disposal");
			throw new ObjectDisposedException("AsyncResult disposed");
		}
	}

	public T WaitForCompletion()
	{
		ValidateNotDisposed();
		if (!IsCompleted)
		{
			AsyncWaitHandle.WaitOne();
		}
		Exception exception = _exception;
		T result = _result;
		Dispose();
		if (exception != null)
		{
			throw exception;
		}
		return result;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			WaitHandle waitHandle = _waitHandle;
			if (waitHandle != null)
			{
				waitHandle.Close();
				_waitHandle = null;
			}
			if (_timeoutAlarm != null)
			{
				_timeoutAlarm.Dispose();
			}
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
			_disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	~AsyncResult()
	{
		Dispose(disposing: false);
	}
}
