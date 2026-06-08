using System;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

public interface ISyncFileEnvelope
{
	Guid TenantId { get; }

	SyncFileType FileType { get; }

	DateTime TimeStamp { get; }

	string FileId { get; }
}
