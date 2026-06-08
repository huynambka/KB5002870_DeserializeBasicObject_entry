using System;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDistributedCacheTelemetryData : IDisposable
{
	private int _objectSize;

	private double _duration;

	private CacheOperation _op;

	private Stopwatch _stopWatch = new Stopwatch();

	private string _usage = string.Empty;

	private string _key = string.Empty;

	private bool _isDevDashEnabled;

	private string _methodName = string.Empty;

	private string _stackTrace = string.Empty;

	private int _numberOfObjectsRequested;

	private int _numberOfObjectsReturned;

	private static double s_TicksPerMillisecond = (double)Stopwatch.Frequency / 1000.0;

	private string _failedRequestEndPoint = string.Empty;

	internal string UsageName
	{
		get
		{
			return _usage;
		}
		set
		{
			_usage = value;
		}
	}

	internal string Key
	{
		get
		{
			return _key;
		}
		set
		{
			if (_isDevDashEnabled)
			{
				_key = value;
			}
		}
	}

	internal string MethodName
	{
		get
		{
			return _methodName;
		}
		set
		{
			_methodName = value;
		}
	}

	internal double Duration => _duration;

	public int ObjectSize
	{
		get
		{
			return _objectSize;
		}
		set
		{
			_objectSize = value;
		}
	}

	public CacheOperation OpType
	{
		get
		{
			return _op;
		}
		set
		{
			_op = value;
		}
	}

	internal string CallStack => _stackTrace;

	internal int NumberOfObjectsRequested
	{
		get
		{
			return _numberOfObjectsRequested;
		}
		set
		{
			_numberOfObjectsRequested = value;
		}
	}

	internal int NumberOfObjectsReturned
	{
		get
		{
			return _numberOfObjectsReturned;
		}
		set
		{
			_numberOfObjectsReturned = value;
		}
	}

	internal string FailedRequestEndPoint
	{
		get
		{
			return _failedRequestEndPoint;
		}
		set
		{
			_failedRequestEndPoint = value;
		}
	}

	public SPDistributedCacheTelemetryData(bool isDevDashEnabled)
	{
		_isDevDashEnabled = isDevDashEnabled;
		_stopWatch.Start();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	private void Dispose(bool disposing)
	{
		_stopWatch.Stop();
		_duration = (double)_stopWatch.ElapsedTicks / s_TicksPerMillisecond;
		if (_isDevDashEnabled && SPMonitoredScope.Current != null)
		{
			_stackTrace = new StackTrace(6).ToString();
		}
		SPDistributedCacheCounter.AddDataToScope(this, SPMonitoredScope.Current);
		WriteUsageEntry();
		if (disposing)
		{
			GC.SuppressFinalize(this);
		}
	}

	private void WriteUsageEntry()
	{
		SPDistributedCacheUsageEntry sPDistributedCacheUsageEntry = new SPDistributedCacheUsageEntry();
		sPDistributedCacheUsageEntry.DistributedCacheName = _usage;
		sPDistributedCacheUsageEntry.DistributedCacheApiName = _methodName;
		sPDistributedCacheUsageEntry.DistributedCacheApiDuration = (long)_duration;
		sPDistributedCacheUsageEntry.DistributedCacheObjectSize = _objectSize;
		sPDistributedCacheUsageEntry.DistributedCacheFailedRequestEndPoint = _failedRequestEndPoint;
		switch (_op)
		{
		case CacheOperation.Read:
		case CacheOperation.Miss:
			sPDistributedCacheUsageEntry.DistributedCacheMisses = _numberOfObjectsRequested - _numberOfObjectsReturned;
			sPDistributedCacheUsageEntry.DistributedCacheHits = _numberOfObjectsReturned;
			sPDistributedCacheUsageEntry.DistributedCacheObjectsRequested = _numberOfObjectsRequested;
			break;
		case CacheOperation.ReadFailure:
			sPDistributedCacheUsageEntry.DistributedCacheObjectsRequested = _numberOfObjectsRequested;
			sPDistributedCacheUsageEntry.DistributedCacheFailures = 1L;
			break;
		case CacheOperation.WriteFailure:
			sPDistributedCacheUsageEntry.DistributedCacheFailures = 1L;
			break;
		}
		SPDistributedCacheCallUsageManager.WriteUsageEntry(sPDistributedCacheUsageEntry);
	}
}
