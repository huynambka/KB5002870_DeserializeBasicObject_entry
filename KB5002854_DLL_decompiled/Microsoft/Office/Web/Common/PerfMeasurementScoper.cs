using System;

namespace Microsoft.Office.Web.Common;

public class PerfMeasurementScoper : IPerfMeasurementScoper, IDisposable
{
	private bool _isSuccessful;

	public IPerfMeasurement PerfMeasurement { get; private set; }

	public long ElapsedMilliseconds => PerfMeasurement.ElapsedMilliseconds;

	public bool IsSuccessful
	{
		get
		{
			return _isSuccessful;
		}
		set
		{
			_isSuccessful = value;
			PerfMeasurement.SetLogExtras(value, 0L);
		}
	}

	public PerfMeasurementScoper(IPerfMeasurement perfMeasurement)
	{
		PerfMeasurement = perfMeasurement;
		PerfMeasurement.Start();
	}

	public void Dispose()
	{
		PerfMeasurement.End();
		GC.SuppressFinalize(this);
	}

	public void SetLogInfo(bool isSuccessful, string extraLogInfo)
	{
		_isSuccessful = isSuccessful;
		PerfMeasurement.SetLogExtras(isSuccessful, 0L, extraLogInfo);
	}

	public void SetLogInfo(bool isSuccessful, long size)
	{
		_isSuccessful = isSuccessful;
		PerfMeasurement.SetLogExtras(isSuccessful, size);
	}

	public void SetLogInfo(bool isSuccessful, long size, string extraInfo)
	{
		_isSuccessful = isSuccessful;
		PerfMeasurement.SetLogExtras(isSuccessful, size, extraInfo);
	}
}
