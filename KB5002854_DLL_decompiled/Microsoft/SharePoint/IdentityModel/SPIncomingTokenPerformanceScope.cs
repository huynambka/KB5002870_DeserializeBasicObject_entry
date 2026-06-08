using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPIncomingTokenPerformanceScope : IDisposable
{
	private const string MonitoredScopeSuffix = "Getting token from STS and setting Thread Identity";

	private string MonitoredScopeName { get; set; }

	private uint MonitoredScopeThreshold { get; set; }

	private SPOAuthPerformanceCounter RequestsPerformanceCounter { get; set; }

	private SPOAuthPerformanceCounter RequestsPerSecondPerformanceCounter { get; set; }

	private SPOAuthPerformanceCounter ExceedingRequestsPerformanceCounter { get; set; }

	private SPOAuthPerformanceCounter LatencyPerformanceCounter { get; set; }

	private SPMonitoredScope MonitoredScope { get; set; }

	public SPIncomingTokenPerformanceScope(SPIncomingTokenType tokenType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		Initialize(tokenType);
		MonitoredScope = new SPMonitoredScope(MonitoredScopeName, MonitoredScopeThreshold, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		Increment(RequestsPerSecondPerformanceCounter);
		Increment(RequestsPerformanceCounter);
	}

	private void Initialize(SPIncomingTokenType tokenType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		switch (tokenType - 1)
		{
		case 0:
			MonitoredScopeName = "[Marketplace] Getting token from STS and setting Thread Identity";
			MonitoredScopeThreshold = SPMonitoredScopeThreshold.Local.MarketplaceIncomingThreshold;
			RequestsPerSecondPerformanceCounter = SPOAuthPerformanceCounterSet.MarketplaceIncomingTokensRPS;
			LatencyPerformanceCounter = SPOAuthPerformanceCounterSet.MarketplaceIncomingTokensAverageLatency;
			RequestsPerformanceCounter = SPOAuthPerformanceCounterSet.MarketplaceIncomingTokensHitCount;
			ExceedingRequestsPerformanceCounter = SPOAuthPerformanceCounterSet.MarketplaceIncomingTokensExceedingHitCount;
			break;
		case 1:
			MonitoredScopeName = "[S2S] Getting token from STS and setting Thread Identity";
			MonitoredScopeThreshold = SPMonitoredScopeThreshold.Local.ServerToServerIncomingThreshold;
			RequestsPerSecondPerformanceCounter = SPOAuthPerformanceCounterSet.S2SIncomingTokensRPS;
			LatencyPerformanceCounter = SPOAuthPerformanceCounterSet.S2SIncomingTokensAverageLatency;
			RequestsPerformanceCounter = SPOAuthPerformanceCounterSet.S2SIncomingTokensHitCount;
			ExceedingRequestsPerformanceCounter = SPOAuthPerformanceCounterSet.S2SIncomingTokensExceedingHitCount;
			break;
		case 2:
			MonitoredScopeName = "[Loopback] Getting token from STS and setting Thread Identity";
			MonitoredScopeThreshold = SPMonitoredScopeThreshold.Local.LoopbackIncomingThreshold;
			RequestsPerSecondPerformanceCounter = SPOAuthPerformanceCounterSet.LoopbackIncomingTokensRPS;
			LatencyPerformanceCounter = SPOAuthPerformanceCounterSet.LoopbackIncomingTokensAverageLatency;
			RequestsPerformanceCounter = SPOAuthPerformanceCounterSet.LoopbackIncomingTokensHitCount;
			ExceedingRequestsPerformanceCounter = SPOAuthPerformanceCounterSet.LoopbackIncomingTokensExceedingHitCount;
			break;
		case 3:
			MonitoredScopeName = "[NativeFlow] Getting token from STS and setting Thread Identity";
			break;
		default:
			throw new ArgumentException(null, "tokenType");
		}
	}

	public void Dispose()
	{
		if (MonitoredScope.m_ExecutionTime.ElapsedTime > TimeSpan.FromMilliseconds(MonitoredScopeThreshold))
		{
			Increment(ExceedingRequestsPerformanceCounter);
		}
		Increment(LatencyPerformanceCounter, (long)MonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
		MonitoredScope.Dispose();
	}

	private void Increment(SPOAuthPerformanceCounter performanceCounter)
	{
		if (performanceCounter != null)
		{
			performanceCounter.Increment();
		}
	}

	private void Increment(SPOAuthPerformanceCounter performanceCounter, long value)
	{
		if (performanceCounter != null)
		{
			performanceCounter.Increment(value);
		}
	}
}
