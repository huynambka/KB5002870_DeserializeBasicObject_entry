using System;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001085 RID: 4229
	internal class SPClientSideComponentMetadata : IClientSideComponentMetadata
	{
		// Token: 0x170033DF RID: 13279
		// (get) Token: 0x0600AAF9 RID: 43769 RVA: 0x0044C2EF File Offset: 0x0044A4EF
		// (set) Token: 0x0600AAFA RID: 43770 RVA: 0x0044C2F7 File Offset: 0x0044A4F7
		public SPClientSideComponentType Type { get; set; }

		// Token: 0x170033E0 RID: 13280
		// (get) Token: 0x0600AAFB RID: 43771 RVA: 0x0044C300 File Offset: 0x0044A500
		// (set) Token: 0x0600AAFC RID: 43772 RVA: 0x0044C308 File Offset: 0x0044A508
		public string Name { get; set; }

		// Token: 0x170033E1 RID: 13281
		// (get) Token: 0x0600AAFD RID: 43773 RVA: 0x0044C311 File Offset: 0x0044A511
		// (set) Token: 0x0600AAFE RID: 43774 RVA: 0x0044C319 File Offset: 0x0044A519
		public Guid Id { get; set; }

		// Token: 0x170033E2 RID: 13282
		// (get) Token: 0x0600AAFF RID: 43775 RVA: 0x0044C322 File Offset: 0x0044A522
		// (set) Token: 0x0600AB00 RID: 43776 RVA: 0x0044C32A File Offset: 0x0044A52A
		public string Manifest { get; set; }

		// Token: 0x170033E3 RID: 13283
		// (get) Token: 0x0600AB01 RID: 43777 RVA: 0x0044C333 File Offset: 0x0044A533
		// (set) Token: 0x0600AB02 RID: 43778 RVA: 0x0044C33B File Offset: 0x0044A53B
		public SPClientSideManifestType ManifestType { get; set; }

		// Token: 0x170033E4 RID: 13284
		// (get) Token: 0x0600AB03 RID: 43779 RVA: 0x0044C344 File Offset: 0x0044A544
		// (set) Token: 0x0600AB04 RID: 43780 RVA: 0x0044C34C File Offset: 0x0044A54C
		public uint ManifestVersion { get; set; }

		// Token: 0x170033E5 RID: 13285
		// (get) Token: 0x0600AB05 RID: 43781 RVA: 0x0044C355 File Offset: 0x0044A555
		// (set) Token: 0x0600AB06 RID: 43782 RVA: 0x0044C35D File Offset: 0x0044A55D
		public bool ReturnIfCustomScriptDisabled { get; set; }
	}
}
