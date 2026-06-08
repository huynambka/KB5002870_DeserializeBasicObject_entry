using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPOAuthPerformanceCounterSet
{
	public static SPOAuthPerformanceCounter MarketplaceOutgoingTokensHitCount => GetCounterOrCreate(PCID.Marketplace_Outgoing_Hit_Count);

	public static SPOAuthPerformanceCounter MarketplaceOutgoingTokensExceedingHitCount => GetCounterOrCreate(PCID.Marketplace_Outgoing_Exceeding_Hit_Count);

	public static SPOAuthPerformanceCounter MarketplaceOutgoingTokensRPS => GetCounterOrCreate(PCID.Marketplace_Outgoing_RPS);

	public static SPOAuthPerformanceCounter MarketplaceOutgoingTokensAverageLatency => GetCounterOrCreate(PCID.Marketplace_Outgoing_Avg_Latency);

	public static SPOAuthPerformanceCounter S2SIncomingTokensHitCount => GetCounterOrCreate(PCID.S2S_Incoming_Hit_Count);

	public static SPOAuthPerformanceCounter S2SIncomingTokensExceedingHitCount => GetCounterOrCreate(PCID.S2S_Incoming_Exceeding_Hit_Count);

	public static SPOAuthPerformanceCounter S2SIncomingTokensRPS => GetCounterOrCreate(PCID.S2S_Incoming_RPS);

	public static SPOAuthPerformanceCounter S2SIncomingTokensAverageLatency => GetCounterOrCreate(PCID.S2S_Incoming_Avg_Latency);

	public static SPOAuthPerformanceCounter MarketplaceIncomingTokensHitCount => GetCounterOrCreate(PCID.Marketplace_Incoming_Hit_Count);

	public static SPOAuthPerformanceCounter MarketplaceIncomingTokensExceedingHitCount => GetCounterOrCreate(PCID.Marketplace_Incoming_Exceeding_Hit_Count);

	public static SPOAuthPerformanceCounter MarketplaceIncomingTokensRPS => GetCounterOrCreate(PCID.Marketplace_Incoming_RPS);

	public static SPOAuthPerformanceCounter MarketplaceIncomingTokensAverageLatency => GetCounterOrCreate(PCID.Marketplace_Incoming_Avg_Latency);

	public static SPOAuthPerformanceCounter LoopbackIncomingTokensHitCount => GetCounterOrCreate(PCID.Loopback_Incoming_Hit_Count);

	public static SPOAuthPerformanceCounter LoopbackIncomingTokensExceedingHitCount => GetCounterOrCreate(PCID.Loopback_Incoming_Exceeding_Hit_Count);

	public static SPOAuthPerformanceCounter LoopbackIncomingTokensRPS => GetCounterOrCreate(PCID.Loopback_Incoming_RPS);

	public static SPOAuthPerformanceCounter LoopbackIncomingTokensAverageLatency => GetCounterOrCreate(PCID.Loopback_Incoming_Avg_Latency);

	private static SPOAuthPerformanceCounter GetCounterOrCreate(PCIDBase pcid)
	{
		return new SPOAuthPerformanceCounter(pcid);
	}
}
