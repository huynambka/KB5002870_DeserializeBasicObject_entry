using System;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

internal class SyncFileEnvelope : ISyncFileEnvelope
{
	public Guid TenantId { get; set; }

	public SyncFileType FileType { get; set; }

	public DateTime TimeStamp { get; set; }

	public string FileId { get; set; }
}
