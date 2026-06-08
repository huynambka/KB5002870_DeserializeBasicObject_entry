using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002083 RID: 8323
	[ClientCallableType(Name = "NewsItemMetaData", ServerTypeId = "97fd8a65-2b4d-4d93-a8bf-f2e9952ab5a0", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class SPNewsItemMetadata
	{
		// Token: 0x17006219 RID: 25113
		// (get) Token: 0x06014765 RID: 83813 RVA: 0x007ED1C4 File Offset: 0x007EB3C4
		// (set) Token: 0x06014766 RID: 83814 RVA: 0x007ED1CC File Offset: 0x007EB3CC
		[ClientCallable]
		internal string url { get; set; }

		// Token: 0x1700621A RID: 25114
		// (get) Token: 0x06014767 RID: 83815 RVA: 0x007ED1D5 File Offset: 0x007EB3D5
		// (set) Token: 0x06014768 RID: 83816 RVA: 0x007ED1DD File Offset: 0x007EB3DD
		[ClientCallable]
		internal Guid siteId { get; set; }

		// Token: 0x1700621B RID: 25115
		// (get) Token: 0x06014769 RID: 83817 RVA: 0x007ED1E6 File Offset: 0x007EB3E6
		// (set) Token: 0x0601476A RID: 83818 RVA: 0x007ED1EE File Offset: 0x007EB3EE
		[ClientCallable]
		internal Guid webId { get; set; }

		// Token: 0x1700621C RID: 25116
		// (get) Token: 0x0601476B RID: 83819 RVA: 0x007ED1F7 File Offset: 0x007EB3F7
		// (set) Token: 0x0601476C RID: 83820 RVA: 0x007ED1FF File Offset: 0x007EB3FF
		[ClientCallable]
		internal Guid uniqueId { get; set; }

		// Token: 0x1700621D RID: 25117
		// (get) Token: 0x0601476D RID: 83821 RVA: 0x007ED208 File Offset: 0x007EB408
		// (set) Token: 0x0601476E RID: 83822 RVA: 0x007ED210 File Offset: 0x007EB410
		[ClientCallable]
		internal string title { get; set; }

		// Token: 0x1700621E RID: 25118
		// (get) Token: 0x0601476F RID: 83823 RVA: 0x007ED219 File Offset: 0x007EB419
		// (set) Token: 0x06014770 RID: 83824 RVA: 0x007ED221 File Offset: 0x007EB421
		[ClientCallable]
		internal SPNewsItemType newsType { get; set; }

		// Token: 0x1700621F RID: 25119
		// (get) Token: 0x06014771 RID: 83825 RVA: 0x007ED22A File Offset: 0x007EB42A
		// (set) Token: 0x06014772 RID: 83826 RVA: 0x007ED232 File Offset: 0x007EB432
		[ClientCallable]
		internal string fileExtension { get; set; }

		// Token: 0x17006220 RID: 25120
		// (get) Token: 0x06014773 RID: 83827 RVA: 0x007ED23B File Offset: 0x007EB43B
		// (set) Token: 0x06014774 RID: 83828 RVA: 0x007ED243 File Offset: 0x007EB443
		[ClientCallable]
		internal string progId { get; set; }

		// Token: 0x06014775 RID: 83829 RVA: 0x007ED24C File Offset: 0x007EB44C
		internal SPNewsItemMetadata()
		{
		}

		// Token: 0x06014776 RID: 83830 RVA: 0x007ED254 File Offset: 0x007EB454
		internal SPNewsItemMetadata(string url)
		{
			this.url = url;
			this.siteId = Guid.Empty;
			this.webId = Guid.Empty;
			this.uniqueId = Guid.Empty;
			this.title = string.Empty;
			this.newsType = SPNewsItemType.Link;
			this.fileExtension = string.Empty;
			this.progId = string.Empty;
		}

		// Token: 0x06014777 RID: 83831 RVA: 0x007ED2B8 File Offset: 0x007EB4B8
		internal SPNewsItemMetadata(string url, Guid siteId, Guid webId, Guid uniqueId, string title, SPNewsItemType newsType, string fileExtension, string progId)
		{
			this.url = url;
			this.siteId = siteId;
			this.webId = webId;
			this.uniqueId = uniqueId;
			this.title = title;
			this.newsType = newsType;
			this.fileExtension = fileExtension;
			this.progId = progId;
		}
	}
}
