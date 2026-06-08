using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001059 RID: 4185
	[DataContract]
	internal class SPClientSideExtensionManifest : SPClientSideComponentManifest
	{
		// Token: 0x17003377 RID: 13175
		// (get) Token: 0x0600A99A RID: 43418 RVA: 0x00447502 File Offset: 0x00445702
		// (set) Token: 0x0600A99B RID: 43419 RVA: 0x0044750A File Offset: 0x0044570A
		[DataMember(Name = "extensionType")]
		public SPExtensionType ExtensionType { get; set; }

		// Token: 0x0600A99C RID: 43420 RVA: 0x00447514 File Offset: 0x00445714
		internal override SPClientSideComponentManifest DeepCopy()
		{
			SPClientSideComponentManifest spclientSideComponentManifest = new SPClientSideExtensionManifest();
			this.DeepCopyInternal(spclientSideComponentManifest);
			return spclientSideComponentManifest;
		}

		// Token: 0x0600A99D RID: 43421 RVA: 0x00447530 File Offset: 0x00445730
		protected override void DeepCopyInternal(SPClientSideComponentManifest deepCopy)
		{
			base.DeepCopyInternal(deepCopy);
			SPClientSideExtensionManifest spclientSideExtensionManifest = deepCopy as SPClientSideExtensionManifest;
			if (spclientSideExtensionManifest != null)
			{
				spclientSideExtensionManifest.ExtensionType = this.ExtensionType;
			}
		}
	}
}
