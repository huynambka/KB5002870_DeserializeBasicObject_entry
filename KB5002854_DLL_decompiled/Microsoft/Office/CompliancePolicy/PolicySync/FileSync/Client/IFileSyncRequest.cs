using System;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

public interface IFileSyncRequest
{
	string ApplicationUserAgent { get; }

	string FileSyncDiagnosticsHeader { get; }

	string ClientCorrelationId { get; }

	Guid TenantId { get; }

	SyncFileType FileType { get; }

	Uri SyncSvcUrl { get; }

	string FileId { get; }
}
