using System;
using System.Threading;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public static class PerfCounter
{
	private static readonly Lazy<IGetSetPerfCounterAdapter> _getSetAdapter = new Lazy<IGetSetPerfCounterAdapter>(() => HostEnvironment.PerfCounterAdapter as IGetSetPerfCounterAdapter, LazyThreadSafetyMode.PublicationOnly);

	public static void Set(PerfCounterId id, long value)
	{
		HostEnvironment.PerfCounterAdapter.Set(id, value);
	}

	public static void Set(PerfCounterId id, string instanceName, long value)
	{
		(_getSetAdapter.Value ?? throw new NotSupportedException("Current environment does not provide this functionality")).Set(id, instanceName, value);
	}

	public static void Increment(PerfCounterId id)
	{
		HostEnvironment.PerfCounterAdapter.Add(id, 1L);
	}

	public static void Increment(PerfCounterId id, string instanceName)
	{
		Add(id, instanceName, 1L);
	}

	public static void Decrement(PerfCounterId id)
	{
		HostEnvironment.PerfCounterAdapter.Add(id, -1L);
	}

	public static void Decrement(PerfCounterId id, string instanceName)
	{
		Add(id, instanceName, -1L);
	}

	public static void Add(PerfCounterId id, long value)
	{
		HostEnvironment.PerfCounterAdapter.Add(id, value);
	}

	public static void Add(PerfCounterId id, string instanceName, long value)
	{
		(_getSetAdapter.Value ?? throw new NotSupportedException("Current environment does not provide this functionality")).Add(id, instanceName, value);
	}

	public static void Subtract(PerfCounterId id, long value)
	{
		HostEnvironment.PerfCounterAdapter.Add(id, checked(-1 * value));
	}

	public static void Subtract(PerfCounterId id, string instanceName, long value)
	{
		Add(id, instanceName, checked(-1 * value));
	}

	public static void AddToAverage(PerfCounterId counterId, long value, PerfCounterId baseCounterId)
	{
		AddToAverage(counterId, value, null, baseCounterId, 1L);
	}

	public static void AddToAverage(PerfCounterId counterId, long value, PerfCounterId baseCounterId, long baseIncrement)
	{
		AddToAverage(counterId, value, null, baseCounterId, baseIncrement);
	}

	public static void AddToAverage(PerfCounterId counterId, long value, string instanceName, PerfCounterId baseCounterId)
	{
		AddToAverage(counterId, value, instanceName, baseCounterId, 1L);
	}

	public static void AddToAverage(PerfCounterId counterId, long value, string instanceName, PerfCounterId baseCounterId, long baseIncrement)
	{
		if (baseIncrement < 0)
		{
			throw new ArgumentOutOfRangeException("baseIncrement", baseIncrement, "Value must be non-negative");
		}
		if (baseIncrement == 0L)
		{
			if (value != 0L)
			{
				throw new ArgumentOutOfRangeException("baseIncrement", "baseIncrement is 0 but value is non-zero");
			}
		}
		else if (instanceName == null)
		{
			Add(counterId, value);
			Add(baseCounterId, baseIncrement);
		}
		else
		{
			Add(counterId, instanceName, value);
			Add(baseCounterId, instanceName, baseIncrement);
		}
	}

	public static void UpdateSampleFraction(PerfCounterId numeratorId, long numeratorValue, PerfCounterId denominatorId, long denominatorValue)
	{
		UpdateSampleFraction(numeratorId, numeratorValue, denominatorId, denominatorValue, null);
	}

	public static void UpdateSampleFraction(PerfCounterId numeratorId, long numeratorValue, PerfCounterId denominatorId, long denominatorValue, string instanceName)
	{
		if (numeratorValue < 0)
		{
			throw new ArgumentOutOfRangeException("numeratorValue", numeratorValue, "Value must be non-negative");
		}
		if (denominatorValue < 0)
		{
			throw new ArgumentOutOfRangeException("denominatorValue", denominatorValue, "Value must be non-negative");
		}
		if (denominatorValue == 0L)
		{
			if (numeratorValue != 0L)
			{
				throw new ArgumentOutOfRangeException("denominatorValue", "Numerator was specified, but denominator was zero");
			}
		}
		else if (instanceName == null)
		{
			Add(numeratorId, numeratorValue);
			Add(denominatorId, denominatorValue);
		}
		else
		{
			Add(numeratorId, instanceName, numeratorValue);
			Add(denominatorId, instanceName, denominatorValue);
		}
	}

	public static bool SetCorrelationId(IPerfCorrelatable perfCorrelation)
	{
		return HostEnvironment.PerfCounterAdapter.SetCorrelationId(perfCorrelation);
	}
}
