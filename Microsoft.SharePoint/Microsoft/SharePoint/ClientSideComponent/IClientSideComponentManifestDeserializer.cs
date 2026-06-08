using System;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200104F RID: 4175
	public interface IClientSideComponentManifestDeserializer
	{
		// Token: 0x0600A94B RID: 43339
		SPClientSideComponentManifest Deserialize(string manifestJson, SPClientSideComponentType componentType, SPClientSideManifestType manifestType, uint manifestVersion);

		// Token: 0x0600A94C RID: 43340
		SPClientSideComponentManifest DeserializeComponent(string manifestJson, SPClientSideComponentType componentType, uint manifestVersion);

		// Token: 0x0600A94D RID: 43341
		SPClientSideMultiVersionManifest DeserializeContainer(string manifestJson, SPClientSideComponentType componentType, uint manifestVersion);
	}
}
