using System;

namespace Microsoft.SharePoint.ClientSideComponent;

public interface IClientSideComponentMetadata
{
	Guid Id { get; set; }

	SPClientSideManifestType ManifestType { get; set; }

	uint ManifestVersion { get; set; }

	SPClientSideComponentType Type { get; set; }

	string Manifest { get; set; }
}
