using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{6B7EF931-D5BF-4213-BFB1-509278A9CABF}", ValueObject = true, Name = "CopyMigrationInfo")]
[SubsetCallableType]
public class SPCopyMigrationInfo
{
	[ClientCallable]
	public Uri JobQueueUri { get; set; }

	[ClientCallable]
	public Guid JobId { get; set; }

	[ClientCallable]
	public byte[] EncryptionKey { get; set; }
}
