namespace Microsoft.SharePoint.ClientSideComponent;

public interface IClientSideComponentManifestDeserializer
{
	SPClientSideComponentManifest Deserialize(string manifestJson, SPClientSideComponentType componentType, SPClientSideManifestType manifestType, uint manifestVersion);

	SPClientSideComponentManifest DeserializeComponent(string manifestJson, SPClientSideComponentType componentType, uint manifestVersion);

	SPClientSideMultiVersionManifest DeserializeContainer(string manifestJson, SPClientSideComponentType componentType, uint manifestVersion);
}
