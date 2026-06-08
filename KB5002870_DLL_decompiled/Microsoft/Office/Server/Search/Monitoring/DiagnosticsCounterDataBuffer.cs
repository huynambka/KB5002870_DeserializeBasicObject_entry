namespace Microsoft.Office.Server.Search.Monitoring;

internal class DiagnosticsCounterDataBuffer : QueryDataBufferBase<AggregatedDiagnosticsCounterDataBuffer, DataBuffer>
{
	public override bool IsSizeGreaterThanThreshold
	{
		get
		{
			QueryHealthMonitoringSettings aggregatorSettings = TraceDiagnosticsProvider.GetAggregatorSettings(base.ApplicationId, "Overall");
			if (base.VerboseQueryTimings.Count > aggregatorSettings.BufferFlushThreshold || base.AggregatedQueryTimings.Count > aggregatorSettings.BufferFlushThreshold)
			{
				return true;
			}
			return false;
		}
	}
}
