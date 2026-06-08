using System.Collections.Generic;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services;

internal static class PerfCounter
{
	public enum PerfCounterType
	{
		Count,
		Rate,
		AverageTimer,
		AverageBase,
		SampleFraction
	}

	public struct PerfCounterMetadata
	{
		public string Id;

		public PerfCounterType Type;
	}

	private static class HostEnvironment
	{
		internal static ISimplePerfCounterAdapter PerfCounterAdapter => ApplicationHost.SessionHost.PerfCounterAdapter;
	}

	public enum PerfCounterId
	{
		EsEcsActiveSessions,
		EsEcsAverageSessionTime,
		EsEcsAverageSessionTimeBase,
		EsEcsSessionsPerSecond,
		EsEcsActiveRequests,
		EsEcsAverageRequestTime,
		EsEcsAverageRequestTimeBase,
		EsEcsRequestsPerSecond,
		EsEcsRequestsWithErrorsPerSecond,
		EsEcsCurrentSizeOfMemoryCache,
		EsEcsCurrentHealth,
		EsProxyRequestsPerSecond,
		EsProxyActiveRequests,
		EsProxyAverageRequestTime,
		EsProxyAverageRequestTimeBase
	}

	public static List<PerfCounterMetadata> PerfCounterMetadataMap;

	static PerfCounter()
	{
		PerfCounterMetadataMap = new List<PerfCounterMetadata>
		{
			new PerfCounterMetadata
			{
				Id = "AsEsEcsActiveSessions",
				Type = PerfCounterType.Count
			},
			new PerfCounterMetadata
			{
				Id = "AsEsEcsAverageSessionTime",
				Type = PerfCounterType.AverageTimer
			},
			new PerfCounterMetadata
			{
				Id = "AsEsEcsAverageSessionTimeBase",
				Type = PerfCounterType.AverageBase
			},
			new PerfCounterMetadata
			{
				Id = "AsEsEcsSessionsPerSecond",
				Type = PerfCounterType.Rate
			},
			new PerfCounterMetadata
			{
				Id = "AsEsEcsActiveRequests",
				Type = PerfCounterType.Count
			},
			new PerfCounterMetadata
			{
				Id = "EsEcsAverageRequestTime",
				Type = PerfCounterType.AverageTimer
			},
			new PerfCounterMetadata
			{
				Id = "AsEsEcsAverageRequestTimeBase",
				Type = PerfCounterType.AverageBase
			},
			new PerfCounterMetadata
			{
				Id = "AsEsEcsRequestsPerSecond",
				Type = PerfCounterType.Rate
			},
			new PerfCounterMetadata
			{
				Id = "AsEsEcsRequestsWithErrorsPerSecond",
				Type = PerfCounterType.Rate
			},
			new PerfCounterMetadata
			{
				Id = "AsEsEcsCurrentSizeOfMemoryCache",
				Type = PerfCounterType.Count
			},
			new PerfCounterMetadata
			{
				Id = "AsEsEcsCurrentHealth",
				Type = PerfCounterType.Count
			},
			new PerfCounterMetadata
			{
				Id = "AsEsProxyRequestsPerSecond",
				Type = PerfCounterType.Rate
			},
			new PerfCounterMetadata
			{
				Id = "AsEsProxyActiveRequests",
				Type = PerfCounterType.Count
			},
			new PerfCounterMetadata
			{
				Id = "AsEsProxyAverageRequestTime",
				Type = PerfCounterType.AverageTimer
			},
			new PerfCounterMetadata
			{
				Id = "AsEsProxyAverageRequestTimeBase",
				Type = PerfCounterType.AverageBase
			}
		};
	}

	public static void Set(PerfCounterId id, long value)
	{
		HostEnvironment.PerfCounterAdapter.Set(id, value);
	}

	public static void Increment(PerfCounterId id)
	{
		HostEnvironment.PerfCounterAdapter.Add(id, 1L);
	}

	public static void Decrement(PerfCounterId id)
	{
		HostEnvironment.PerfCounterAdapter.Add(id, -1L);
	}

	public static void Add(PerfCounterId id, long value)
	{
		HostEnvironment.PerfCounterAdapter.Add(id, value);
	}

	public static void Subtract(PerfCounterId id, long value)
	{
		HostEnvironment.PerfCounterAdapter.Add(id, -1 * value);
	}
}
