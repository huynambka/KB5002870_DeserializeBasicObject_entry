using System;
using Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public sealed class PolicyFileSyncRequest : IFileSyncRequest
{
	private readonly string applicationUserAgent;

	private readonly string fileSyncDiagnosticsHeader;

	private readonly string clientCorrelationId;

	private readonly Guid tenantId;

	private readonly SyncFileType fileType;

	private readonly Uri syncSvcUrl;

	private readonly string fileId;

	public string ApplicationUserAgent => applicationUserAgent;

	public string FileSyncDiagnosticsHeader => fileSyncDiagnosticsHeader;

	public string ClientCorrelationId => clientCorrelationId;

	public Guid TenantId => tenantId;

	public SyncFileType FileType => fileType;

	public Uri SyncSvcUrl => syncSvcUrl;

	public string FileId => fileId;

	public PolicyFileSyncRequest(string applicationUserAgent, string fileSyncDiagnosticHeader, string clientCorrelationId, Guid tenantId, SyncFileType fileType, Uri syncSvcUrl, string fileId)
	{
		this.applicationUserAgent = applicationUserAgent;
		fileSyncDiagnosticsHeader = fileSyncDiagnosticHeader;
		this.clientCorrelationId = clientCorrelationId;
		this.tenantId = tenantId;
		this.fileType = fileType;
		this.syncSvcUrl = syncSvcUrl;
		this.fileId = fileId;
	}
}
