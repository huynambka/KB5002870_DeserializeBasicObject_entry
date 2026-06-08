using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200106D RID: 4205
	[DataContract]
	public sealed class SPClientSideWebPartManifest : SPClientSideComponentManifest
	{
		// Token: 0x170033B6 RID: 13238
		// (get) Token: 0x0600AA3E RID: 43582 RVA: 0x00448709 File Offset: 0x00446909
		// (set) Token: 0x0600AA3F RID: 43583 RVA: 0x00448711 File Offset: 0x00446911
		[DataMember(Name = "preconfiguredEntries")]
		public SPClientSideWebPartManifestEntry[] PreConfiguredEntries { get; set; }

		// Token: 0x170033B7 RID: 13239
		// (get) Token: 0x0600AA40 RID: 43584 RVA: 0x0044871A File Offset: 0x0044691A
		// (set) Token: 0x0600AA41 RID: 43585 RVA: 0x00448722 File Offset: 0x00446922
		[DataMember(Name = "disabledOnClassicSharepoint")]
		public bool DisabledOnClassicSharePoint { get; set; }

		// Token: 0x170033B8 RID: 13240
		// (get) Token: 0x0600AA42 RID: 43586 RVA: 0x0044872B File Offset: 0x0044692B
		// (set) Token: 0x0600AA43 RID: 43587 RVA: 0x00448733 File Offset: 0x00446933
		[DataMember(Name = "searchablePropertyNames")]
		public string[] SearchablePropertyNames { get; set; }

		// Token: 0x170033B9 RID: 13241
		// (get) Token: 0x0600AA44 RID: 43588 RVA: 0x0044873C File Offset: 0x0044693C
		// (set) Token: 0x0600AA45 RID: 43589 RVA: 0x00448744 File Offset: 0x00446944
		[DataMember(Name = "linkPropertyNames")]
		public string[] LinkPropertyNames { get; set; }

		// Token: 0x170033BA RID: 13242
		// (get) Token: 0x0600AA46 RID: 43590 RVA: 0x0044874D File Offset: 0x0044694D
		// (set) Token: 0x0600AA47 RID: 43591 RVA: 0x00448755 File Offset: 0x00446955
		[DataMember(Name = "imageLinkPropertyNames")]
		public string[] ImageLinkPropertyNames { get; set; }

		// Token: 0x170033BB RID: 13243
		// (get) Token: 0x0600AA48 RID: 43592 RVA: 0x0044875E File Offset: 0x0044695E
		// (set) Token: 0x0600AA49 RID: 43593 RVA: 0x00448766 File Offset: 0x00446966
		[DataMember(Name = "hiddenFromToolbox")]
		public bool HiddenFromToolbox { get; set; }

		// Token: 0x170033BC RID: 13244
		// (get) Token: 0x0600AA4A RID: 43594 RVA: 0x0044876F File Offset: 0x0044696F
		// (set) Token: 0x0600AA4B RID: 43595 RVA: 0x00448777 File Offset: 0x00446977
		[DataMember(Name = "supportsFullBleed")]
		public bool SupportsFullBleed { get; set; }

		// Token: 0x170033BD RID: 13245
		// (get) Token: 0x0600AA4C RID: 43596 RVA: 0x00448780 File Offset: 0x00446980
		// (set) Token: 0x0600AA4D RID: 43597 RVA: 0x00448788 File Offset: 0x00446988
		[DataMember(Name = "requiredCapabilities")]
		public SPClientSideWebPartCapabilityCollection RequiredCapabilities { get; set; }

		// Token: 0x0600AA4E RID: 43598 RVA: 0x00448794 File Offset: 0x00446994
		internal override SPClientSideComponentManifest DeepCopy()
		{
			SPClientSideWebPartManifest spclientSideWebPartManifest = new SPClientSideWebPartManifest();
			this.DeepCopyInternal(spclientSideWebPartManifest);
			return spclientSideWebPartManifest;
		}

		// Token: 0x0600AA4F RID: 43599 RVA: 0x004487B0 File Offset: 0x004469B0
		protected override void DeepCopyInternal(SPClientSideComponentManifest deepCopy)
		{
			base.DeepCopyInternal(deepCopy);
			SPClientSideWebPartManifest spclientSideWebPartManifest = deepCopy as SPClientSideWebPartManifest;
			if (spclientSideWebPartManifest != null)
			{
				spclientSideWebPartManifest.DisabledOnClassicSharePoint = this.DisabledOnClassicSharePoint;
				spclientSideWebPartManifest.HiddenFromToolbox = this.HiddenFromToolbox;
				spclientSideWebPartManifest.SupportsFullBleed = this.SupportsFullBleed;
				if (this.PreConfiguredEntries != null)
				{
					spclientSideWebPartManifest.PreConfiguredEntries = new SPClientSideWebPartManifestEntry[this.PreConfiguredEntries.Length];
					for (int i = 0; i < this.PreConfiguredEntries.Length; i++)
					{
						spclientSideWebPartManifest.PreConfiguredEntries[i] = this.PreConfiguredEntries[i].DeepCopy();
					}
				}
				if (!SPClientSideWebPartCapabilityCollection.IsCapabilityModelKillSwitchActivated() && this.RequiredCapabilities != null)
				{
					spclientSideWebPartManifest.RequiredCapabilities = this.RequiredCapabilities.DeepCopy();
				}
				if (this.SearchablePropertyNames != null)
				{
					spclientSideWebPartManifest.SearchablePropertyNames = new string[this.SearchablePropertyNames.Length];
					this.SearchablePropertyNames.CopyTo(spclientSideWebPartManifest.SearchablePropertyNames, 0);
				}
				if (this.LinkPropertyNames != null)
				{
					spclientSideWebPartManifest.LinkPropertyNames = new string[this.LinkPropertyNames.Length];
					this.LinkPropertyNames.CopyTo(spclientSideWebPartManifest.LinkPropertyNames, 0);
				}
				if (this.ImageLinkPropertyNames != null)
				{
					spclientSideWebPartManifest.ImageLinkPropertyNames = new string[this.ImageLinkPropertyNames.Length];
					this.ImageLinkPropertyNames.CopyTo(spclientSideWebPartManifest.ImageLinkPropertyNames, 0);
				}
			}
		}
	}
}
