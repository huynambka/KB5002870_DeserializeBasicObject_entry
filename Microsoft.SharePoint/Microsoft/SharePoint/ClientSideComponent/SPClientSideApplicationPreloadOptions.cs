using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001055 RID: 4181
	[DataContract]
	public sealed class SPClientSideApplicationPreloadOptions
	{
		// Token: 0x1700335F RID: 13151
		// (get) Token: 0x0600A960 RID: 43360 RVA: 0x00447005 File Offset: 0x00445205
		// (set) Token: 0x0600A961 RID: 43361 RVA: 0x0044700D File Offset: 0x0044520D
		[DataMember(Name = "shouldPreloadWeb")]
		public bool ShouldPreloadWeb { get; set; }

		// Token: 0x17003360 RID: 13152
		// (get) Token: 0x0600A962 RID: 43362 RVA: 0x00447016 File Offset: 0x00445216
		// (set) Token: 0x0600A963 RID: 43363 RVA: 0x0044701E File Offset: 0x0044521E
		[DataMember(Name = "shouldPreloadUser")]
		public bool ShouldPreloadUser { get; set; }

		// Token: 0x17003361 RID: 13153
		// (get) Token: 0x0600A964 RID: 43364 RVA: 0x00447027 File Offset: 0x00445227
		// (set) Token: 0x0600A965 RID: 43365 RVA: 0x0044702F File Offset: 0x0044522F
		[DataMember(Name = "shouldPreloadList")]
		public bool ShouldPreloadList { get; set; }

		// Token: 0x17003362 RID: 13154
		// (get) Token: 0x0600A966 RID: 43366 RVA: 0x00447038 File Offset: 0x00445238
		// (set) Token: 0x0600A967 RID: 43367 RVA: 0x00447040 File Offset: 0x00445240
		[DataMember(Name = "shouldPreloadItem")]
		public bool ShouldPreloadItem { get; set; }

		// Token: 0x17003363 RID: 13155
		// (get) Token: 0x0600A968 RID: 43368 RVA: 0x00447049 File Offset: 0x00445249
		// (set) Token: 0x0600A969 RID: 43369 RVA: 0x00447051 File Offset: 0x00445251
		[DataMember(Name = "shouldPreloadQuickLaunch")]
		public bool ShouldPreloadQuickLaunch { get; set; }

		// Token: 0x17003364 RID: 13156
		// (get) Token: 0x0600A96A RID: 43370 RVA: 0x0044705A File Offset: 0x0044525A
		// (set) Token: 0x0600A96B RID: 43371 RVA: 0x00447062 File Offset: 0x00445262
		[DataMember(Name = "preloadListItemQueryOption")]
		public string PreloadListItemQueryOption { get; set; }

		// Token: 0x17003365 RID: 13157
		// (get) Token: 0x0600A96C RID: 43372 RVA: 0x0044706B File Offset: 0x0044526B
		// (set) Token: 0x0600A96D RID: 43373 RVA: 0x00447073 File Offset: 0x00445273
		[DataMember(Name = "preloadListItemProperties")]
		public string[] PreloadListItemProperties { get; set; }

		// Token: 0x17003366 RID: 13158
		// (get) Token: 0x0600A96E RID: 43374 RVA: 0x0044707C File Offset: 0x0044527C
		// (set) Token: 0x0600A96F RID: 43375 RVA: 0x00447084 File Offset: 0x00445284
		[DataMember(Name = "shouldPreloadPerfData")]
		public bool ShouldPreloadPerfData { get; set; }

		// Token: 0x0600A970 RID: 43376 RVA: 0x00447090 File Offset: 0x00445290
		internal SPClientSideApplicationPreloadOptions DeepCopy()
		{
			SPClientSideApplicationPreloadOptions spclientSideApplicationPreloadOptions = new SPClientSideApplicationPreloadOptions();
			spclientSideApplicationPreloadOptions.ShouldPreloadWeb = this.ShouldPreloadWeb;
			spclientSideApplicationPreloadOptions.ShouldPreloadUser = this.ShouldPreloadUser;
			spclientSideApplicationPreloadOptions.ShouldPreloadList = this.ShouldPreloadList;
			spclientSideApplicationPreloadOptions.ShouldPreloadItem = this.ShouldPreloadItem;
			spclientSideApplicationPreloadOptions.ShouldPreloadQuickLaunch = this.ShouldPreloadQuickLaunch;
			spclientSideApplicationPreloadOptions.PreloadListItemQueryOption = this.PreloadListItemQueryOption;
			spclientSideApplicationPreloadOptions.ShouldPreloadPerfData = this.ShouldPreloadPerfData;
			if (this.PreloadListItemProperties != null)
			{
				spclientSideApplicationPreloadOptions.PreloadListItemProperties = new string[this.PreloadListItemProperties.Length];
				this.PreloadListItemProperties.CopyTo(spclientSideApplicationPreloadOptions.PreloadListItemProperties, 0);
			}
			return spclientSideApplicationPreloadOptions;
		}
	}
}
