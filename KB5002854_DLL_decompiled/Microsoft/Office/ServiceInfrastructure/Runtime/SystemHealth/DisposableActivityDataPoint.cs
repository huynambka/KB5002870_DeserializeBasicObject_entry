using System;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

internal sealed class DisposableActivityDataPoint : IActivityDataPoint, IDisposable, IAvailabilityDataPoint
{
	private readonly IActivity _activity;

	public string Name
	{
		get
		{
			return _activity.DataPoint.Name;
		}
		set
		{
			_activity.DataPoint.Name = value;
		}
	}

	public DateTime StartTime
	{
		get
		{
			return _activity.DataPoint.StartTime;
		}
		set
		{
			_activity.DataPoint.StartTime = value;
		}
	}

	public DateTime EndTime
	{
		get
		{
			return _activity.DataPoint.EndTime;
		}
		set
		{
			_activity.DataPoint.EndTime = value;
		}
	}

	public SystemHealthDataSource DataSourceKind
	{
		get
		{
			return _activity.DataPoint.DataSourceKind;
		}
		set
		{
			_activity.DataPoint.DataSourceKind = value;
		}
	}

	public TimeSpan Duration => _activity.DataPoint.Duration;

	public bool Success
	{
		get
		{
			return _activity.DataPoint.Success;
		}
		set
		{
			_activity.DataPoint.Success = value;
		}
	}

	public int? ErrorCode
	{
		get
		{
			return _activity.DataPoint.ErrorCode;
		}
		set
		{
			_activity.DataPoint.ErrorCode = value;
		}
	}

	public string Version => _activity.DataPoint.Version;

	public string Diagnostics
	{
		get
		{
			return _activity.DataPoint.Diagnostics;
		}
		set
		{
			_activity.DataPoint.Diagnostics = value;
		}
	}

	public Guid SessionId
	{
		get
		{
			return _activity.DataPoint.SessionId;
		}
		set
		{
			_activity.DataPoint.SessionId = value;
		}
	}

	public string FlightId
	{
		get
		{
			return _activity.DataPoint.FlightId;
		}
		set
		{
			_activity.DataPoint.FlightId = value;
		}
	}

	public string DataContext
	{
		get
		{
			return _activity.DataPoint.DataContext;
		}
		set
		{
			_activity.DataPoint.DataContext = value;
		}
	}

	public string Client
	{
		get
		{
			return _activity.DataPoint.Client;
		}
		set
		{
			_activity.DataPoint.Client = value;
		}
	}

	public string EndPoint
	{
		get
		{
			return _activity.DataPoint.EndPoint;
		}
		set
		{
			_activity.DataPoint.EndPoint = value;
		}
	}

	internal DisposableActivityDataPoint(IActivity activity)
	{
		_activity = activity;
	}

	internal void Complete()
	{
		_activity.Complete();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing)
		{
			Complete();
		}
	}
}
