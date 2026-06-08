using System;
using System.Threading;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public sealed class TaskThread : IDisposable
{
	public delegate void RunTask();

	private Thread _thread;

	private volatile bool _stop;

	private AutoResetEvent _updateEvent = new AutoResetEvent(initialState: false);

	private AutoResetEvent _stoppedEvent = new AutoResetEvent(initialState: false);

	private RunTask _callback;

	private ApartmentState _initApartmentState;

	public TaskThread(RunTask callback)
		: this(callback, ApartmentState.MTA)
	{
	}

	public TaskThread(RunTask callback, ApartmentState initApartmentState)
	{
		if (callback == null)
		{
			throw new ArgumentNullException();
		}
		_callback = callback;
		_initApartmentState = initApartmentState;
	}

	public void Start()
	{
		if (_thread == null)
		{
			_thread = new Thread(Run);
			_thread.SetApartmentState(_initApartmentState);
			_thread.Start();
		}
	}

	public void Stop()
	{
		if (_thread != null)
		{
			_stop = true;
			_updateEvent.Set();
			_stoppedEvent.WaitOne();
			_thread = null;
		}
	}

	public void SignalCompleted()
	{
		if (_thread != null)
		{
			_stop = true;
			_updateEvent.Set();
			_thread = null;
		}
	}

	private void Run()
	{
		while (!_stop)
		{
			try
			{
				_callback();
			}
			catch (Exception ex)
			{
				Log.ShipAssertTag(2004447604u, (LogCategory)684, false, "Task thread crashed {0}", ex);
				if (ExceptionUtils.IsFatalException(ex))
				{
					throw;
				}
			}
			try
			{
				_updateEvent.WaitOne();
			}
			catch (ObjectDisposedException)
			{
			}
			catch (NullReferenceException)
			{
			}
		}
		try
		{
			if (_stoppedEvent != null)
			{
				_stoppedEvent.Set();
			}
		}
		catch (ObjectDisposedException)
		{
		}
		catch (NullReferenceException)
		{
		}
	}

	public void OnEvent()
	{
		_updateEvent.Set();
	}

	public void Dispose()
	{
		if (_updateEvent != null)
		{
			_updateEvent.Close();
			_updateEvent = null;
		}
		if (_stoppedEvent != null)
		{
			_stoppedEvent.Close();
			_stoppedEvent = null;
		}
	}
}
