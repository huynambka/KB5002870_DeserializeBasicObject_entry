using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Comments.Migration
{
	// Token: 0x0200116B RID: 4459
	internal class CommentImportData
	{
		// Token: 0x17003597 RID: 13719
		// (get) Token: 0x0600B268 RID: 45672 RVA: 0x0047CAFF File Offset: 0x0047ACFF
		// (set) Token: 0x0600B269 RID: 45673 RVA: 0x0047CB07 File Offset: 0x0047AD07
		internal int Id { get; set; }

		// Token: 0x17003598 RID: 13720
		// (get) Token: 0x0600B26A RID: 45674 RVA: 0x0047CB10 File Offset: 0x0047AD10
		// (set) Token: 0x0600B26B RID: 45675 RVA: 0x0047CB18 File Offset: 0x0047AD18
		internal int ParentId { get; set; }

		// Token: 0x17003599 RID: 13721
		// (get) Token: 0x0600B26C RID: 45676 RVA: 0x0047CB21 File Offset: 0x0047AD21
		// (set) Token: 0x0600B26D RID: 45677 RVA: 0x0047CB29 File Offset: 0x0047AD29
		internal byte[] Data { get; set; }

		// Token: 0x1700359A RID: 13722
		// (get) Token: 0x0600B26E RID: 45678 RVA: 0x0047CB32 File Offset: 0x0047AD32
		// (set) Token: 0x0600B26F RID: 45679 RVA: 0x0047CB3A File Offset: 0x0047AD3A
		internal int UserId { get; set; }

		// Token: 0x1700359B RID: 13723
		// (get) Token: 0x0600B270 RID: 45680 RVA: 0x0047CB43 File Offset: 0x0047AD43
		// (set) Token: 0x0600B271 RID: 45681 RVA: 0x0047CB4B File Offset: 0x0047AD4B
		internal DateTime CreatedDate { get; set; }

		// Token: 0x1700359C RID: 13724
		// (get) Token: 0x0600B272 RID: 45682 RVA: 0x0047CB54 File Offset: 0x0047AD54
		// (set) Token: 0x0600B273 RID: 45683 RVA: 0x0047CB5C File Offset: 0x0047AD5C
		internal DateTime LatestReplyDate { get; set; }

		// Token: 0x1700359D RID: 13725
		// (get) Token: 0x0600B274 RID: 45684 RVA: 0x0047CB65 File Offset: 0x0047AD65
		// (set) Token: 0x0600B275 RID: 45685 RVA: 0x0047CB6D File Offset: 0x0047AD6D
		internal int UIVersion { get; set; }

		// Token: 0x1700359E RID: 13726
		// (get) Token: 0x0600B276 RID: 45686 RVA: 0x0047CB76 File Offset: 0x0047AD76
		// (set) Token: 0x0600B277 RID: 45687 RVA: 0x0047CB7E File Offset: 0x0047AD7E
		internal int ReplyCount { get; set; }

		// Token: 0x1700359F RID: 13727
		// (get) Token: 0x0600B278 RID: 45688 RVA: 0x0047CB87 File Offset: 0x0047AD87
		// (set) Token: 0x0600B279 RID: 45689 RVA: 0x0047CB8F File Offset: 0x0047AD8F
		internal int LikeCount { get; set; }

		// Token: 0x170035A0 RID: 13728
		// (get) Token: 0x0600B27A RID: 45690 RVA: 0x0047CB98 File Offset: 0x0047AD98
		// (set) Token: 0x0600B27B RID: 45691 RVA: 0x0047CBA0 File Offset: 0x0047ADA0
		internal string Location { get; set; }

		// Token: 0x170035A1 RID: 13729
		// (get) Token: 0x0600B27C RID: 45692 RVA: 0x0047CBA9 File Offset: 0x0047ADA9
		// (set) Token: 0x0600B27D RID: 45693 RVA: 0x0047CBB1 File Offset: 0x0047ADB1
		internal int? ModifiedBy { get; set; }

		// Token: 0x170035A2 RID: 13730
		// (get) Token: 0x0600B27E RID: 45694 RVA: 0x0047CBBA File Offset: 0x0047ADBA
		// (set) Token: 0x0600B27F RID: 45695 RVA: 0x0047CBC2 File Offset: 0x0047ADC2
		internal DateTime? ModifiedDate { get; set; }

		// Token: 0x170035A3 RID: 13731
		// (get) Token: 0x0600B280 RID: 45696 RVA: 0x0047CBCB File Offset: 0x0047ADCB
		// (set) Token: 0x0600B281 RID: 45697 RVA: 0x0047CBD3 File Offset: 0x0047ADD3
		internal List<SPCommentList.LikeData> LikedByData { get; set; }
	}
}
