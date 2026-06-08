using System;
using System.Diagnostics;

namespace Microsoft.Office.Web.Common;

public class OperationPerfMeasurement : IPerfMeasurement
{
	protected const string PerfMeasurementPrefix = "PerfMeasurement";

	protected readonly string _operation;

	protected Stopwatch _stopwatch;

	protected DateTime _startTime;

	protected bool _wasStarted;

	protected bool _hasError;

	protected string _rootOperation;

	public bool IsSuccessful { get; set; }

	public string ExtraLogInfo { get; set; }

	public long Size { get; set; }

	public long ElapsedMilliseconds => _stopwatch.ElapsedMilliseconds;

	public bool IsRunning => _stopwatch.IsRunning;

	public virtual string MeasuredInfoForLog => "";

	public virtual bool DontLogOnEnd => false;

	public virtual bool AllowNestedMeasurement => false;

	public OperationPerfMeasurement(string operation, bool isSuccessfulDefault = true, string rootOperation = null)
	{
		_hasError = false;
		_operation = operation;
		_stopwatch = new Stopwatch();
		_rootOperation = rootOperation;
		IsSuccessful = isSuccessfulDefault;
		Size = 0L;
		ExtraLogInfo = null;
	}

	public void Start()
	{
		if (_stopwatch.IsRunning && !AllowNestedMeasurement)
		{
			_hasError = true;
			Log.ShipAssertTag(4031378u, (LogCategory)385, false, "{0}: Calling Start for measurement {1} when already measuring. Performing no-op.", "PerfMeasurement", _operation);
		}
		else
		{
			OnStart();
			_wasStarted = true;
		}
	}

	public void End(bool shouldLog)
	{
		if (!_stopwatch.IsRunning)
		{
			Log.ShipAssertTag(4031379u, (LogCategory)385, false, "{0}: Calling End for measurement {1} before calling Start. Performing no-op.", "PerfMeasurement", _operation);
			return;
		}
		OnEnd();
		if (!DontLogOnEnd && shouldLog)
		{
			LogToUls();
		}
	}

	public void End()
	{
		End(shouldLog: true);
	}

	public void LogToUls()
	{
		if (_stopwatch.IsRunning || !_wasStarted)
		{
			Log.ShipAssertTag(4031380u, (LogCategory)385, false, "{0}: Logging measurement {1} before correctly calling Start and End. Performing no-op.", "PerfMeasurement", _operation);
		}
		else
		{
			LogToUlsInternal();
		}
	}

	public void SetLogExtras(bool isSuccessful = true, long size = 0L, string extraLogInfo = null)
	{
		IsSuccessful = isSuccessful;
		Size = size;
		ExtraLogInfo = extraLogInfo;
	}

	public virtual void OnStart()
	{
		_startTime = DateTime.UtcNow;
		_stopwatch.Reset();
		_stopwatch.Start();
	}

	public virtual void OnEnd()
	{
		_stopwatch.Stop();
	}

	public virtual void LogToUlsInternal()
	{
		PerfLogger.TraceOperation(Log.Level.Info, _operation, !_hasError && IsSuccessful, _rootOperation, _startTime, _stopwatch.ElapsedMilliseconds, Size, (ExtraLogInfo + " " + MeasuredInfoForLog).Trim());
	}
}
