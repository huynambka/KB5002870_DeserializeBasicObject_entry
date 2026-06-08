using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{F562770D-C45C-4080-9B5D-CDDEC7D1FC15}", ValueObject = true, Name = "ProvisionedMigrationContainersInfo")]
[SubsetCallableType]
public class SPProvisionedMigrationContainersInfo
{
	[ClientCallable]
	public Uri DataContainerUri { get; set; }

	[ClientCallable]
	public Uri MetadataContainerUri { get; set; }

	[ClientCallable]
	public byte[] EncryptionKey { get; set; }
}
