using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001498 RID: 5272
	[Flags]
	[SubsetCallableType]
	public enum SPViewFlags : long
	{
		// Token: 0x04008702 RID: 34562
		None = 0L,
		// Token: 0x04008703 RID: 34563
		Html = 1L,
		// Token: 0x04008704 RID: 34564
		ClientModified = 2L,
		// Token: 0x04008705 RID: 34565
		TabularView = 4L,
		// Token: 0x04008706 RID: 34566
		Hidden = 8L,
		// Token: 0x04008707 RID: 34567
		LockWeb = 16L,
		// Token: 0x04008708 RID: 34568
		ReadOnly = 32L,
		// Token: 0x04008709 RID: 34569
		FailIfEmpty = 64L,
		// Token: 0x0400870A RID: 34570
		FreeForm = 128L,
		// Token: 0x0400870B RID: 34571
		FileDialog = 256L,
		// Token: 0x0400870C RID: 34572
		FileDialogTemplates = 512L,
		// Token: 0x0400870D RID: 34573
		AggregationView = 1024L,
		// Token: 0x0400870E RID: 34574
		Grid = 2048L,
		// Token: 0x0400870F RID: 34575
		Recursive = 4096L,
		// Token: 0x04008710 RID: 34576
		RecurrenceRowset = 8192L,
		// Token: 0x04008711 RID: 34577
		Contributor = 16384L,
		// Token: 0x04008712 RID: 34578
		Moderator = 32768L,
		// Token: 0x04008713 RID: 34579
		Threaded = 65536L,
		// Token: 0x04008714 RID: 34580
		Chart = 131072L,
		// Token: 0x04008715 RID: 34581
		Personal = 262144L,
		// Token: 0x04008716 RID: 34582
		Calendar = 524288L,
		// Token: 0x04008717 RID: 34583
		Default = 1048576L,
		// Token: 0x04008718 RID: 34584
		FilesOnly = 2097152L,
		// Token: 0x04008719 RID: 34585
		Ordered = 4194304L,
		// Token: 0x0400871A RID: 34586
		Mobile = 8388608L,
		// Token: 0x0400871B RID: 34587
		DefaultMobile = 16777216L,
		// Token: 0x0400871C RID: 34588
		IncludeVersions = 33554432L,
		// Token: 0x0400871D RID: 34589
		Gantt = 67108864L,
		// Token: 0x0400871E RID: 34590
		IncludeRootFolder = 134217728L,
		// Token: 0x0400871F RID: 34591
		DefaultViewForContentType = 268435456L,
		// Token: 0x04008720 RID: 34592
		HideUnapproved = 536870912L,
		// Token: 0x04008721 RID: 34593
		RequiresClientIntegration = 1073741824L,
		// Token: 0x04008722 RID: 34594
		Unknown = 2147483648L
	}
}
