using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002084 RID: 8324
	[ClientCallableType(Name = "NewsItem", ServerTypeId = "e56c7408-c249-40f9-8209-e58c234c8403", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class SPNewsItem : SPNewsItemMetadata
	{
		// Token: 0x17006221 RID: 25121
		// (get) Token: 0x06014778 RID: 83832 RVA: 0x007ED308 File Offset: 0x007EB508
		// (set) Token: 0x06014779 RID: 83833 RVA: 0x007ED310 File Offset: 0x007EB510
		[ClientCallable]
		internal string pictureUrl { get; set; }

		// Token: 0x17006222 RID: 25122
		// (get) Token: 0x0601477A RID: 83834 RVA: 0x007ED319 File Offset: 0x007EB519
		// (set) Token: 0x0601477B RID: 83835 RVA: 0x007ED321 File Offset: 0x007EB521
		[ClientCallable]
		internal string caption { get; set; }

		// Token: 0x17006223 RID: 25123
		// (get) Token: 0x0601477C RID: 83836 RVA: 0x007ED32A File Offset: 0x007EB52A
		// (set) Token: 0x0601477D RID: 83837 RVA: 0x007ED332 File Offset: 0x007EB532
		[ClientCallable]
		internal int itemId { get; set; }

		// Token: 0x17006224 RID: 25124
		// (get) Token: 0x0601477E RID: 83838 RVA: 0x007ED33B File Offset: 0x007EB53B
		// (set) Token: 0x0601477F RID: 83839 RVA: 0x007ED343 File Offset: 0x007EB543
		[ClientCallable]
		internal string backupPictureUrl { get; set; }

		// Token: 0x17006225 RID: 25125
		// (get) Token: 0x06014780 RID: 83840 RVA: 0x007ED34C File Offset: 0x007EB54C
		// (set) Token: 0x06014781 RID: 83841 RVA: 0x007ED354 File Offset: 0x007EB554
		[ClientCallable]
		internal string pictureAltText { get; set; }

		// Token: 0x17006226 RID: 25126
		// (get) Token: 0x06014782 RID: 83842 RVA: 0x007ED35D File Offset: 0x007EB55D
		// (set) Token: 0x06014783 RID: 83843 RVA: 0x007ED365 File Offset: 0x007EB565
		[ClientCallable]
		internal string properties { get; set; }
	}
}
