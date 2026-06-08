using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200105A RID: 4186
	[DataContract]
	internal class SPClientSideFieldCustomizerManifest : SPClientSideExtensionManifest
	{
		// Token: 0x17003378 RID: 13176
		// (get) Token: 0x0600A99F RID: 43423 RVA: 0x00447562 File Offset: 0x00445762
		// (set) Token: 0x0600A9A0 RID: 43424 RVA: 0x0044756A File Offset: 0x0044576A
		[DataMember(Name = "embeddedScript")]
		public string EmbeddedScript { get; set; }

		// Token: 0x17003379 RID: 13177
		// (get) Token: 0x0600A9A1 RID: 43425 RVA: 0x00447573 File Offset: 0x00445773
		// (set) Token: 0x0600A9A2 RID: 43426 RVA: 0x0044757B File Offset: 0x0044577B
		[DataMember(Name = "legacyTemplateBased")]
		public bool LegacyTemplateBased { get; set; }

		// Token: 0x0600A9A3 RID: 43427 RVA: 0x00447584 File Offset: 0x00445784
		internal override SPClientSideComponentManifest DeepCopy()
		{
			SPClientSideComponentManifest spclientSideComponentManifest = new SPClientSideFieldCustomizerManifest();
			this.DeepCopyInternal(spclientSideComponentManifest);
			return spclientSideComponentManifest;
		}

		// Token: 0x0600A9A4 RID: 43428 RVA: 0x004475A0 File Offset: 0x004457A0
		protected override void DeepCopyInternal(SPClientSideComponentManifest deepCopy)
		{
			base.DeepCopyInternal(deepCopy);
			SPClientSideFieldCustomizerManifest spclientSideFieldCustomizerManifest = deepCopy as SPClientSideFieldCustomizerManifest;
			if (spclientSideFieldCustomizerManifest != null)
			{
				spclientSideFieldCustomizerManifest.EmbeddedScript = this.EmbeddedScript;
				spclientSideFieldCustomizerManifest.LegacyTemplateBased = this.LegacyTemplateBased;
			}
		}
	}
}
