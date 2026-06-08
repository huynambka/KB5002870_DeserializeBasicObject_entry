using System;
using System.Threading;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Web.Common.RequestPipe;

public class TraceBuffer : IDisposable
{
	private bool _disposed;

	private ILoggingService _loggingService;

	private TraceRecord[] _traceRecords;

	private const int _maxTraceRecords = 10;

	private uint _index;

	private object _innerLock;

	private Timer _timer;

	private readonly long _timerIntervalInMs;

	public TraceBuffer(ILoggingService loggingService, long timerIntervalInMs)
	{
		_index = 0u;
		_innerLock = new object();
		_loggingService = loggingService;
		_traceRecords = new TraceRecord[10];
		_timerIntervalInMs = timerIntervalInMs;
		_timer = new Timer(OnTraceBufferTimer, null, -1, -1);
	}

	public void TraceTag(uint tag, LogCategory category, Level level, string formatString, params object[] data)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		lock (_innerLock)
		{
			if (_index == 0)
			{
				_timer.Change(_timerIntervalInMs, _timerIntervalInMs);
			}
			_traceRecords[checked(_index++)] = new TraceRecord(tag, category, level, formatString, data);
			if (_index >= 10)
			{
				OnTraceBufferTimer(null);
			}
		}
	}

	public void OnTraceBufferTimer(object obj)
	{
		lock (_innerLock)
		{
			if (_index != 0)
			{
				_loggingService.BatchTrace(_traceRecords, Convert.ToInt32(_index));
				_index = 0u;
			}
			_timer.Change(-1, -1);
		}
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && _timer != null)
			{
				_timer.Dispose();
			}
			_disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
