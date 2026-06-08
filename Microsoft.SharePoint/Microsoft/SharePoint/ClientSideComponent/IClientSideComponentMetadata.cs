using System;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200104D RID: 4173
	public interface IClientSideComponentMetadata
	{
		// Token: 0x17003357 RID: 13143
		// (get) Token: 0x0600A940 RID: 43328
		// (set) Token: 0x0600A941 RID: 43329
		Guid Id { get; set; }

		// Token: 0x17003358 RID: 13144
		// (get) Token: 0x0600A942 RID: 43330
		// (set) Token: 0x0600A943 RID: 43331
		SPClientSideManifestType ManifestType { get; set; }

		// Token: 0x17003359 RID: 13145
		// (get) Token: 0x0600A944 RID: 43332
		// (set) Token: 0x0600A945 RID: 43333
		uint ManifestVersion { get; set; }

		// Token: 0x1700335A RID: 13146
		// (get) Token: 0x0600A946 RID: 43334
		// (set) Token: 0x0600A947 RID: 43335
		SPClientSideComponentType Type { get; set; }

		// Token: 0x1700335B RID: 13147
		// (get) Token: 0x0600A948 RID: 43336
		// (set) Token: 0x0600A949 RID: 43337
		string Manifest { get; set; }
	}
}
