using System;

namespace Microsoft.SharePoint.PageInstrumentation
{
	// Token: 0x020038D1 RID: 14545
	public enum PageImpressionClickType
	{
		// Token: 0x0401B18A RID: 110986
		Unknown = -1,
		// Token: 0x0401B18B RID: 110987
		Navigation,
		// Token: 0x0401B18C RID: 110988
		Hover,
		// Token: 0x0401B18D RID: 110989
		HoverWithWAC,
		// Token: 0x0401B18E RID: 110990
		HoverSection,
		// Token: 0x0401B18F RID: 110991
		ActionOpen,
		// Token: 0x0401B190 RID: 110992
		ActionShare,
		// Token: 0x0401B191 RID: 110993
		Like,
		// Token: 0x0401B192 RID: 110994
		Unlike,
		// Token: 0x0401B193 RID: 110995
		Reply,
		// Token: 0x0401B194 RID: 110996
		CopyLink,
		// Token: 0x0401B195 RID: 110997
		FollowUp,
		// Token: 0x0401B196 RID: 110998
		LockThread,
		// Token: 0x0401B197 RID: 110999
		UnlockThread,
		// Token: 0x0401B198 RID: 111000
		Author
	}
}
