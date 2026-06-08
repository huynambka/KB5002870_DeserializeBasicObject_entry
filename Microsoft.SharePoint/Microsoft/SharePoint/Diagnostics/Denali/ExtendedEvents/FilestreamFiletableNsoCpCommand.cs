using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002783 RID: 10115
	internal enum FilestreamFiletableNsoCpCommand
	{
		// Token: 0x0400F916 RID: 63766
		EnumerateDirectory = 10,
		// Token: 0x0400F917 RID: 63767
		Fsctl = 7,
		// Token: 0x0400F918 RID: 63768
		GetLogicalFileName = 14,
		// Token: 0x0400F919 RID: 63769
		GetPhysicalFileName,
		// Token: 0x0400F91A RID: 63770
		Last = 17,
		// Token: 0x0400F91B RID: 63771
		None = 0,
		// Token: 0x0400F91C RID: 63772
		PostCleanup = 4,
		// Token: 0x0400F91D RID: 63773
		PostClose = 6,
		// Token: 0x0400F91E RID: 63774
		PostCreate = 2,
		// Token: 0x0400F91F RID: 63775
		PreCleanup,
		// Token: 0x0400F920 RID: 63776
		PreClose = 5,
		// Token: 0x0400F921 RID: 63777
		PreCreate = 1,
		// Token: 0x0400F922 RID: 63778
		QueryFSInfo = 13,
		// Token: 0x0400F923 RID: 63779
		QueryInfo = 8,
		// Token: 0x0400F924 RID: 63780
		QuerySecurity = 11,
		// Token: 0x0400F925 RID: 63781
		SetInfo = 9,
		// Token: 0x0400F926 RID: 63782
		SetSecurity = 12,
		// Token: 0x0400F927 RID: 63783
		WriteCompletion = 16
	}
}
