using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Host;

internal static class UlsMapping
{
	private static Dictionary<PerfCounter.PerfCounterId, PCID> _mapPerfCounterIdToUlsPerfCounterId = new Dictionary<PerfCounter.PerfCounterId, PCID>
	{
		{
			PerfCounter.PerfCounterId.EsEcsActiveSessions,
			PCID.AsEsEcsActiveSessions
		},
		{
			PerfCounter.PerfCounterId.EsEcsAverageSessionTime,
			PCID.AsEsEcsAverageSessionTime
		},
		{
			PerfCounter.PerfCounterId.EsEcsAverageSessionTimeBase,
			PCID.AsEsEcsAverageSessionTimeBase
		},
		{
			PerfCounter.PerfCounterId.EsEcsSessionsPerSecond,
			PCID.AsEsEcsSessionsPerSecond
		},
		{
			PerfCounter.PerfCounterId.EsEcsActiveRequests,
			PCID.AsEsEcsActiveRequests
		},
		{
			PerfCounter.PerfCounterId.EsEcsAverageRequestTime,
			PCID.AsEsEcsAverageRequestTime
		},
		{
			PerfCounter.PerfCounterId.EsEcsAverageRequestTimeBase,
			PCID.AsEsEcsAverageRequestTimeBase
		},
		{
			PerfCounter.PerfCounterId.EsEcsRequestsPerSecond,
			PCID.AsEsEcsRequestsPerSecond
		},
		{
			PerfCounter.PerfCounterId.EsEcsRequestsWithErrorsPerSecond,
			PCID.AsEsEcsRequestsWithErrorsPerSecond
		},
		{
			PerfCounter.PerfCounterId.EsEcsCurrentSizeOfMemoryCache,
			PCID.AsEsEcsCurrentSizeOfMemoryCache
		},
		{
			PerfCounter.PerfCounterId.EsEcsCurrentHealth,
			PCID.AsEsEcsCurrentHealth
		},
		{
			PerfCounter.PerfCounterId.EsProxyRequestsPerSecond,
			PCID.AsEsProxyRequestsPerSecond
		},
		{
			PerfCounter.PerfCounterId.EsProxyActiveRequests,
			PCID.AsEsProxyActiveRequests
		},
		{
			PerfCounter.PerfCounterId.EsProxyAverageRequestTime,
			PCID.AsEsProxyAverageRequestTime
		},
		{
			PerfCounter.PerfCounterId.EsProxyAverageRequestTimeBase,
			PCID.AsEsProxyAverageRequestTimeBase
		}
	};

	internal static PCID PerfCounterIdToUlsPerfCounterId(PerfCounter.PerfCounterId id)
	{
		if (!_mapPerfCounterIdToUlsPerfCounterId.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}
}
