using System;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class VerboseFlowLatencyDataBuffer : DataBuffer
{
	public Guid CorrelationId;

	public int TimeMs;

	public string FlowName;

	public string QueryTerms;
}
