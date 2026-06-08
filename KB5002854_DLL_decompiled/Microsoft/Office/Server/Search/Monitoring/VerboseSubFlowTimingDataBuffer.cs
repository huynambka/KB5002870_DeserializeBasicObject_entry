using System;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class VerboseSubFlowTimingDataBuffer : DataBuffer
{
	public Guid CorrelationId;

	public Guid TenantId;

	public string NodeName;

	public string ParentFlow;

	public string SubFlow;

	public string FlowCategory;

	public double SubFlowTimeMs;

	public int ContentSource;
}
