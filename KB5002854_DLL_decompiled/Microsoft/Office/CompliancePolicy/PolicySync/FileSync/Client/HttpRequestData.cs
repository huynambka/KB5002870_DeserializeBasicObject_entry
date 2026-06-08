using System;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

internal class HttpRequestData
{
	public Uri RequestUri { get; set; }

	public string Token { get; set; }

	public string UserAgent { get; set; }

	public string FileSyncDiagnosticsHeader { get; set; }

	public string ClientCorrelationId { get; set; }
}
