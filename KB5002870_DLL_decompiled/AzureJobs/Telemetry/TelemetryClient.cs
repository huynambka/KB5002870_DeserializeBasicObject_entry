using System;
using System.Collections.Generic;

namespace AzureJobs.Telemetry;

internal class TelemetryClient : ITelemetryClient
{
	public static ITelemetryClient Log = null;

	private static bool m_enabled;

	private TelemetryClient()
	{
		m_enabled = true;
	}

	public void Disable()
	{
		if (Log != null && m_enabled)
		{
			Log.Disable();
		}
	}

	public void Enable()
	{
		if (Log != null && m_enabled)
		{
			Log.Enable();
		}
	}

	public void Flush()
	{
		if (Log != null && m_enabled)
		{
			Log.Flush();
		}
	}

	public void TrackDependency(string dependency, string call, DateTimeOffset start, TimeSpan end, bool success)
	{
		if (Log != null && m_enabled)
		{
			Log.TrackDependency(dependency, call, start, end, success);
		}
	}

	public void TrackEvent(string name, Dictionary<string, string> properties, Dictionary<string, double> metrics)
	{
		if (Log != null && m_enabled)
		{
			Log.TrackEvent(name, properties, metrics);
		}
	}

	public void TrackException(Exception exception, Dictionary<string, string> properties, Dictionary<string, double> metrics)
	{
		if (Log != null && m_enabled)
		{
			Log.TrackException(exception, properties, metrics);
		}
	}

	public void TrackMetric(string name, double value, Dictionary<string, string> properties)
	{
		if (Log != null && m_enabled)
		{
			Log.TrackMetric(name, value, properties);
		}
	}

	public void TrackTrace(string message, TelemetryTraceLevel level, Dictionary<string, string> properties)
	{
		if (Log != null && m_enabled)
		{
			Log.TrackTrace(message, level, properties);
		}
	}
}
