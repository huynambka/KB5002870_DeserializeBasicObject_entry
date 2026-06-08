using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class FlowLatencyDataBuffer : QueryDataBufferBase<AggregatedFlowLatencyDataBuffer, VerboseFlowLatencyDataBuffer>
{
	public List<VerboseOperatorLatencyDataBuffer> VerboseOperatorLatencies = new List<VerboseOperatorLatencyDataBuffer>();

	public override bool IsSizeGreaterThanThreshold
	{
		get
		{
			QueryHealthMonitoringSettings aggregatorSettings = TraceDiagnosticsProvider.GetAggregatorSettings(base.ApplicationId, "Overall");
			if (base.VerboseQueryTimings.Count > aggregatorSettings.BufferFlushThreshold || base.AggregatedQueryTimings.Count > aggregatorSettings.BufferFlushThreshold || VerboseOperatorLatencies.Count > aggregatorSettings.BufferFlushThreshold)
			{
				return true;
			}
			return false;
		}
	}
}
