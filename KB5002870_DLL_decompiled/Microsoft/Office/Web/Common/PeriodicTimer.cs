using System;
using System.Diagnostics;
using System.Threading;
using Microsoft.Office.ServiceInfrastructure.Runtime.Settings;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public sealed class PeriodicTimer : IDisposable
{
	private const LogCategory LogCategory = (LogCategory)385;

	public static readonly TimeSpan NonPeriodicTimerInterval = TimeSpan.FromMilliseconds(-1.0);

	private Timer _timer;

	private bool _disposed;

	private readonly Action _action;

	private IOsiSetting<int> _intervalSetting;

	private IOsiSetting<TimeSpan> _intervalTimeSpanSetting;

	private readonly string _intervalSettingName;

	private readonly PeriodicTimerSettingType _intervalSettingType;

	private readonly object _timerChangeLock = new object();

	private DateTime _lastFired = DateTime.MinValue;

	public PeriodicTimer(Action action, string intervalSettingName, PeriodicTimerSettingType intervalSettingType)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (string.IsNullOrEmpty(intervalSettingName))
		{
			throw new ArgumentNullException("intervalSettingName");
		}
		if (!Config.TryGetValue<int>(intervalSettingName, out var _))
		{
			throw new ArgumentOutOfRangeException("intervalSettingName", intervalSettingName, "Provided setting name " + intervalSettingName + " does not represent a valid Int32 setting");
		}
		if (intervalSettingType == PeriodicTimerSettingType.Unknown)
		{
			throw new ArgumentOutOfRangeException("intervalSettingType", "Setting type may not be Unknown");
		}
		_action = action;
		_intervalSettingName = intervalSettingName;
		_intervalSettingType = intervalSettingType;
		Config.OnSettingChanged += IntervalSettingChanged;
	}

	public PeriodicTimer(Action action, IOsiSetting<int> intervalSetting, PeriodicTimerSettingType intervalSettingType)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (intervalSetting == null)
		{
			throw new ArgumentNullException("intervalSetting");
		}
		if (intervalSettingType == PeriodicTimerSettingType.Unknown)
		{
			throw new ArgumentOutOfRangeException("intervalSettingType", "Setting type may not be Unknown");
		}
		_action = action;
		_intervalSetting = intervalSetting;
		_intervalSettingType = intervalSettingType;
		_intervalSetting.OnChanged += IntervalSettingChanged;
	}

	public PeriodicTimer(Action action, IOsiSetting<TimeSpan> intervalSetting)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (intervalSetting == null)
		{
			throw new ArgumentNullException("intervalSetting");
		}
		_action = action;
		_intervalTimeSpanSetting = intervalSetting;
		_intervalTimeSpanSetting.OnChanged += IntervalSettingChanged;
	}

	private void IntervalSettingChanged(object sender, SettingChangedEventArgs e)
	{
		if (_intervalSetting == null && _intervalTimeSpanSetting == null && !StringComparer.OrdinalIgnoreCase.Equals(e.Name, _intervalSettingName))
		{
			return;
		}
		TimeSpan? interval = GetInterval();
		if (!interval.HasValue)
		{
			Log.TraceTag(5793570u, (LogCategory)385, Log.Level.Warning, "Cannot determine timer interval, ignoring interval setting change");
			return;
		}
		lock (_timerChangeLock)
		{
			TimeSpan timeSpan = _lastFired + interval.Value - DateTime.UtcNow;
			if (timeSpan < TimeSpan.Zero)
			{
				Log.TraceTag(5793571u, (LogCategory)385, Log.Level.Info, "Setting change suggests timer should have already fired, firing immediately");
				_timer.Change(TimeSpan.Zero, NonPeriodicTimerInterval);
				return;
			}
			_timer.Change(timeSpan, NonPeriodicTimerInterval);
			Log.TraceTag(5793600u, (LogCategory)385, Log.Level.Info, "Setting change suggests timer should fire every {0}, based on last execution time the next callback will be in {1}", interval.Value, timeSpan);
		}
	}

	private void TimerCallback(object state)
	{
		_lastFired = DateTime.UtcNow;
		Stopwatch stopwatch = Stopwatch.StartNew();
		using (new CorrelationStarter())
		{
			try
			{
				_action();
			}
			catch (Exception ex)
			{
				ExceptionReporting.ReportExceptionTag(5793601u, (LogCategory)385, ex, "Unhandled exception from periodic timer task: {0}", ex);
				if (ExceptionUtils.IsFatalException(ex))
				{
					throw;
				}
			}
			TimeSpan? interval = GetInterval();
			if (!interval.HasValue)
			{
				lock (_timerChangeLock)
				{
					Log.TraceTag(5793602u, (LogCategory)385, Log.Level.Warning, "No interval was determined, disabling timer");
					_timer.Dispose();
					_timer = null;
					return;
				}
			}
			lock (_timerChangeLock)
			{
				if (_timer == null)
				{
					Log.TraceTag(5793603u, (LogCategory)385, Log.Level.Verbose, "Timer object is null, we've been disabled");
					return;
				}
				stopwatch.Stop();
				TimeSpan timeSpan = interval.Value - stopwatch.Elapsed;
				if (timeSpan < TimeSpan.Zero)
				{
					Log.TraceTag(5793604u, (LogCategory)385, Log.Level.Warning, "Execution time ({0}) exceeded interval ({1}), restarting immediately", stopwatch.Elapsed, interval.Value);
					_timer.Change(TimeSpan.Zero, NonPeriodicTimerInterval);
				}
				else
				{
					_timer.Change(timeSpan, NonPeriodicTimerInterval);
					Log.TraceTag(5793605u, (LogCategory)385, Log.Level.Verbose, "Periodic timer iteration completed in {0}, next execution is in {1}", stopwatch.Elapsed, timeSpan);
				}
			}
		}
	}

	public void StartNow()
	{
		StartIn(TimeSpan.Zero);
	}

	public void StartDelayed()
	{
		TimeSpan? interval = GetInterval();
		if (!interval.HasValue)
		{
			throw new InvalidOperationException("Unable to determine timer interval, cannot start delayed");
		}
		StartIn(interval.Value);
	}

	public void StartIn(TimeSpan theFuture)
	{
		if (theFuture < TimeSpan.Zero)
		{
			throw new ArgumentOutOfRangeException("theFuture", "Cannot request timer to start in the past");
		}
		lock (_timerChangeLock)
		{
			if (_disposed)
			{
				throw new ObjectDisposedException("Timer has already been Disposed");
			}
			if (_timer != null)
			{
				throw new InvalidOperationException("Timer was already started");
			}
			_timer = new Timer(TimerCallback, null, theFuture, NonPeriodicTimerInterval);
		}
		Log.TraceTag(5793606u, (LogCategory)385, Log.Level.Verbose, "First timer iteration to start in {0}", theFuture);
	}

	public void Stop()
	{
		lock (_timerChangeLock)
		{
			if (_timer == null)
			{
				Log.TraceTag(5793607u, (LogCategory)385, Log.Level.Info, "Stop() was called on a non-running PeriodicTimer");
				return;
			}
			Log.TraceTag(5793608u, (LogCategory)385, Log.Level.Info, "Stopping timer per outside request");
			_timer.Dispose();
			_timer = null;
		}
	}

	public void Dispose()
	{
		lock (_timerChangeLock)
		{
			_disposed = true;
			if (_timer != null)
			{
				_timer.Dispose();
				_timer = null;
			}
			if (_intervalSetting != null)
			{
				_intervalSetting.OnChanged -= IntervalSettingChanged;
			}
			if (_intervalTimeSpanSetting != null)
			{
				_intervalTimeSpanSetting.OnChanged -= IntervalSettingChanged;
			}
			else
			{
				Config.OnSettingChanged -= IntervalSettingChanged;
			}
		}
	}

	private TimeSpan? GetInterval()
	{
		if (_intervalTimeSpanSetting != null)
		{
			return _intervalTimeSpanSetting.CurrentValue;
		}
		int num = ((_intervalSetting == null) ? Config.GetValue(_intervalSettingName, -1) : _intervalSetting.CurrentValue);
		if (num < 0)
		{
			Log.TraceTag(5793609u, (LogCategory)385, Log.Level.Warning, "Interval Setting {0} has returned an unexpected value ({1})", (_intervalSetting == null) ? _intervalSettingName : _intervalSetting.BrsName, num);
			return null;
		}
		switch (_intervalSettingType)
		{
		case PeriodicTimerSettingType.Days:
			return TimeSpan.FromDays(num);
		case PeriodicTimerSettingType.Hours:
			return TimeSpan.FromHours(num);
		case PeriodicTimerSettingType.Minutes:
			return TimeSpan.FromMinutes(num);
		case PeriodicTimerSettingType.Seconds:
			return TimeSpan.FromSeconds(num);
		case PeriodicTimerSettingType.Milliseconds:
			return TimeSpan.FromMilliseconds(num);
		default:
			Log.TraceTag(5793610u, (LogCategory)385, Log.Level.Error, "Unknown periodic timer setting type {0} provided, cannot supply value", _intervalSettingType);
			return null;
		}
	}

	public static PeriodicTimer StartNow(Action action, string intervalSettingName, PeriodicTimerSettingType intervalSettingType)
	{
		PeriodicTimer periodicTimer = new PeriodicTimer(action, intervalSettingName, intervalSettingType);
		try
		{
			periodicTimer.StartNow();
			return periodicTimer;
		}
		catch
		{
			periodicTimer.Dispose();
			throw;
		}
	}

	public static PeriodicTimer StartNow(Action action, IOsiSetting<int> intervalSetting, PeriodicTimerSettingType intervalSettingType)
	{
		PeriodicTimer periodicTimer = new PeriodicTimer(action, intervalSetting, intervalSettingType);
		try
		{
			periodicTimer.StartNow();
			return periodicTimer;
		}
		catch
		{
			periodicTimer.Dispose();
			throw;
		}
	}

	public static PeriodicTimer StartNow(Action action, IOsiSetting<TimeSpan> intervalSetting)
	{
		PeriodicTimer periodicTimer = new PeriodicTimer(action, intervalSetting);
		try
		{
			periodicTimer.StartNow();
			return periodicTimer;
		}
		catch
		{
			periodicTimer.Dispose();
			throw;
		}
	}
}
