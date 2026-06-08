using System;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientSideComponentMetadata : IClientSideComponentMetadata
{
	public SPClientSideComponentType Type { get; set; }

	public string Name { get; set; }

	public Guid Id { get; set; }

	public string Manifest { get; set; }

	public SPClientSideManifestType ManifestType { get; set; }

	public uint ManifestVersion { get; set; }

	public bool ReturnIfCustomScriptDisabled { get; set; }
}
