using System;

namespace Microsoft.SharePoint.Utilities;

internal class CobaltRequestUsageData
{
	public string DocumentPath { get; set; }

	public Guid ClientCorrelationId { get; set; }

	public long? OriginalFileSize { get; set; }

	public long? FinalFileSize { get; set; }

	public long? RoundtripMilliseconds { get; set; }

	public string EventName { get; set; }

	public byte[] CobaltTelemetry { get; set; }

	public uint? ClientScenarioFlags { get; set; }

	public string ContentRequestResult { get; set; }
}
