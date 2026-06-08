using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200106E RID: 4206
	[DataContract]
	public class SPClientSideWebPartManifestEntry
	{
		// Token: 0x170033BE RID: 13246
		// (get) Token: 0x0600AA51 RID: 43601 RVA: 0x004488E7 File Offset: 0x00446AE7
		// (set) Token: 0x0600AA52 RID: 43602 RVA: 0x004488EF File Offset: 0x00446AEF
		[DataMember(Name = "title")]
		public Dictionary<string, string> Title { get; set; }

		// Token: 0x170033BF RID: 13247
		// (get) Token: 0x0600AA53 RID: 43603 RVA: 0x004488F8 File Offset: 0x00446AF8
		// (set) Token: 0x0600AA54 RID: 43604 RVA: 0x00448900 File Offset: 0x00446B00
		[DataMember(Name = "description")]
		public Dictionary<string, string> Description { get; set; }

		// Token: 0x170033C0 RID: 13248
		// (get) Token: 0x0600AA55 RID: 43605 RVA: 0x00448909 File Offset: 0x00446B09
		// (set) Token: 0x0600AA56 RID: 43606 RVA: 0x00448911 File Offset: 0x00446B11
		[DataMember(Name = "officeFabricIconFontName")]
		public string OfficeFabricIconFontName { get; set; }

		// Token: 0x170033C1 RID: 13249
		// (get) Token: 0x0600AA57 RID: 43607 RVA: 0x0044891A File Offset: 0x00446B1A
		// (set) Token: 0x0600AA58 RID: 43608 RVA: 0x00448922 File Offset: 0x00446B22
		[DataMember(Name = "iconImageUrl")]
		public string IconImageUrl { get; set; }

		// Token: 0x170033C2 RID: 13250
		// (get) Token: 0x0600AA59 RID: 43609 RVA: 0x0044892B File Offset: 0x00446B2B
		// (set) Token: 0x0600AA5A RID: 43610 RVA: 0x00448933 File Offset: 0x00446B33
		[DataMember(Name = "groupId")]
		public string GroupId { get; set; }

		// Token: 0x170033C3 RID: 13251
		// (get) Token: 0x0600AA5B RID: 43611 RVA: 0x0044893C File Offset: 0x00446B3C
		// (set) Token: 0x0600AA5C RID: 43612 RVA: 0x00448944 File Offset: 0x00446B44
		[DataMember(Name = "group")]
		public Dictionary<string, string> Group { get; set; }

		// Token: 0x170033C4 RID: 13252
		// (get) Token: 0x0600AA5D RID: 43613 RVA: 0x0044894D File Offset: 0x00446B4D
		// (set) Token: 0x0600AA5E RID: 43614 RVA: 0x00448955 File Offset: 0x00446B55
		[DataMember(Name = "properties")]
		public Dictionary<string, object> Properties { get; set; }

		// Token: 0x0600AA5F RID: 43615 RVA: 0x00448960 File Offset: 0x00446B60
		internal SPClientSideWebPartManifestEntry DeepCopy()
		{
			SPClientSideWebPartManifestEntry spclientSideWebPartManifestEntry = new SPClientSideWebPartManifestEntry();
			if (this.Title != null)
			{
				spclientSideWebPartManifestEntry.Title = new Dictionary<string, string>(this.Title);
			}
			if (this.Description != null)
			{
				spclientSideWebPartManifestEntry.Description = new Dictionary<string, string>(this.Description);
			}
			spclientSideWebPartManifestEntry.OfficeFabricIconFontName = this.OfficeFabricIconFontName;
			spclientSideWebPartManifestEntry.IconImageUrl = this.IconImageUrl;
			spclientSideWebPartManifestEntry.GroupId = this.GroupId;
			if (this.Group != null)
			{
				spclientSideWebPartManifestEntry.Group = new Dictionary<string, string>(this.Group);
			}
			if (this.Properties != null)
			{
				spclientSideWebPartManifestEntry.Properties = new Dictionary<string, object>(this.Properties);
			}
			return spclientSideWebPartManifestEntry;
		}
	}
}
