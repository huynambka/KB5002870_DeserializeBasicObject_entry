using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020014DF RID: 5343
	[Flags]
	internal enum SPListPropertyFlags2 : long
	{
		// Token: 0x04008907 RID: 35079
		ParserDisabled = 1L,
		// Token: 0x04008908 RID: 35080
		CrawlNonDefaultViews = 2L,
		// Token: 0x04008909 RID: 35081
		HasRestrictedItem = 4L,
		// Token: 0x0400890A RID: 35082
		FileSavePostProcessingEnabled = 8L,
		// Token: 0x0400890B RID: 35083
		NewExperience = 16L,
		// Token: 0x0400890C RID: 35084
		ClassicExperience = 32L,
		// Token: 0x0400890D RID: 35085
		ExemptFromBlockDownloadOfNonViewableFiles = 64L,
		// Token: 0x0400890E RID: 35086
		InvalidFlags = -1L
	}
}
