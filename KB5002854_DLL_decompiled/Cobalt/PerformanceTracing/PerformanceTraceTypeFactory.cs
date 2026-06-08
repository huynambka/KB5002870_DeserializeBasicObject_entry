using System;

namespace Cobalt.PerformanceTracing;

public static class PerformanceTraceTypeFactory
{
	public static PerformanceTrace CreateInstance(PerformanceTraceType value, PerformanceTraceElement arg0)
	{
		return value switch
		{
			PerformanceTraceType.Timeline => new TimelinePerformanceTrace(arg0), 
			PerformanceTraceType.Aggregated => new AggregatedPerformanceTrace(arg0), 
			_ => throw new ArgumentException(), 
		};
	}

	public static PerformanceTraceType GetTypeId(Type type)
	{
		if (type == typeof(TimelinePerformanceTrace))
		{
			return PerformanceTraceType.Timeline;
		}
		if (type == typeof(AggregatedPerformanceTrace))
		{
			return PerformanceTraceType.Aggregated;
		}
		throw new ArgumentException();
	}

	public static PerformanceTraceType GetTypeId(PerformanceTrace obj)
	{
		if (obj is TimelinePerformanceTrace)
		{
			return PerformanceTraceType.Timeline;
		}
		if (obj is AggregatedPerformanceTrace)
		{
			return PerformanceTraceType.Aggregated;
		}
		throw new ArgumentException();
	}

	public static Type EnumToType(PerformanceTraceType value)
	{
		return value switch
		{
			PerformanceTraceType.Timeline => typeof(TimelinePerformanceTrace), 
			PerformanceTraceType.Aggregated => typeof(AggregatedPerformanceTrace), 
			_ => throw new ArgumentException(), 
		};
	}
}
