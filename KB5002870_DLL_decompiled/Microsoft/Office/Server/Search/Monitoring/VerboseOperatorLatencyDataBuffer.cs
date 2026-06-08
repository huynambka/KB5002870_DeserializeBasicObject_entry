using System;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class VerboseOperatorLatencyDataBuffer : DataBuffer
{
	public Guid CorrelationId;

	public int TimeMs;

	public string QueryTerms;

	public string FlowName;

	public string OperatorName;
}
