using System;
using System.Collections.Concurrent;
using System.Threading;

namespace Microsoft.Office.Web.Common.RequestPipe;

public class AppChannelSynchronizationContext : SynchronizationContext, IDisposable
{
	private struct Task
	{
		public SendOrPostCallback Callback;

		public object State;

		public ManualResetEventSlim WaitHandle;
	}

	private TaskThread _thread;

	private readonly ConcurrentQueue<Task> _tasks = new ConcurrentQueue<Task>();

	private bool _fDisposed;

	public AppChannelSynchronizationContext()
	{
		_thread = new TaskThread(RunTask, ApartmentState.STA);
		_thread.Start();
	}

	public void RunTask()
	{
		Task result;
		while (_tasks.TryDequeue(out result))
		{
			result.Callback(result.State);
			if (result.WaitHandle != null)
			{
				result.WaitHandle.Set();
			}
		}
	}

	public override void Post(SendOrPostCallback d, object state)
	{
		if (_fDisposed)
		{
			throw new ObjectDisposedException("AppChannelSynchronizationContext");
		}
		if (d == null)
		{
			throw new ArgumentNullException("d");
		}
		Task item = new Task
		{
			Callback = d,
			State = state,
			WaitHandle = null
		};
		_tasks.Enqueue(item);
		_thread.OnEvent();
	}

	public override void Send(SendOrPostCallback d, object state)
	{
		if (_fDisposed)
		{
			throw new ObjectDisposedException("AppChannelSynchronizationContext");
		}
		if (d == null)
		{
			throw new ArgumentNullException("d");
		}
		using ManualResetEventSlim manualResetEventSlim = new ManualResetEventSlim();
		Task item = new Task
		{
			Callback = d,
			State = state,
			WaitHandle = manualResetEventSlim
		};
		_tasks.Enqueue(item);
		_thread.OnEvent();
		manualResetEventSlim.Wait();
	}

	public void Dispose()
	{
		Dispose(fDisposing: true);
		GC.SuppressFinalize(this);
	}

	public void Dispose(bool fDisposing)
	{
		if (_fDisposed)
		{
			return;
		}
		if (fDisposing)
		{
			TaskThread thread = _thread;
			if (thread != null)
			{
				thread.Stop();
				thread.Dispose();
				_thread = null;
			}
		}
		_fDisposed = true;
	}
}
