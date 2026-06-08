using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Likes;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x02001174 RID: 4468
	internal class SPCommentInformation
	{
		// Token: 0x170035D1 RID: 13777
		// (get) Token: 0x0600B2EF RID: 45807 RVA: 0x0047DF28 File Offset: 0x0047C128
		// (set) Token: 0x0600B2F0 RID: 45808 RVA: 0x0047DF30 File Offset: 0x0047C130
		internal int Id { get; set; }

		// Token: 0x170035D2 RID: 13778
		// (get) Token: 0x0600B2F1 RID: 45809 RVA: 0x0047DF39 File Offset: 0x0047C139
		// (set) Token: 0x0600B2F2 RID: 45810 RVA: 0x0047DF41 File Offset: 0x0047C141
		internal string Text { get; set; }

		// Token: 0x170035D3 RID: 13779
		// (get) Token: 0x0600B2F3 RID: 45811 RVA: 0x0047DF4A File Offset: 0x0047C14A
		// (set) Token: 0x0600B2F4 RID: 45812 RVA: 0x0047DF52 File Offset: 0x0047C152
		internal int OwnerId { get; set; }

		// Token: 0x170035D4 RID: 13780
		// (get) Token: 0x0600B2F5 RID: 45813 RVA: 0x0047DF5B File Offset: 0x0047C15B
		// (set) Token: 0x0600B2F6 RID: 45814 RVA: 0x0047DF63 File Offset: 0x0047C163
		internal SPPrincipalInfo OwnerInfo { get; set; }

		// Token: 0x170035D5 RID: 13781
		// (get) Token: 0x0600B2F7 RID: 45815 RVA: 0x0047DF6C File Offset: 0x0047C16C
		// (set) Token: 0x0600B2F8 RID: 45816 RVA: 0x0047DF74 File Offset: 0x0047C174
		internal SPListItem CommentedItem { get; set; }

		// Token: 0x170035D6 RID: 13782
		// (get) Token: 0x0600B2F9 RID: 45817 RVA: 0x0047DF7D File Offset: 0x0047C17D
		// (set) Token: 0x0600B2FA RID: 45818 RVA: 0x0047DF85 File Offset: 0x0047C185
		internal DateTime CreatedDate { get; set; }

		// Token: 0x170035D7 RID: 13783
		// (get) Token: 0x0600B2FB RID: 45819 RVA: 0x0047DF8E File Offset: 0x0047C18E
		// (set) Token: 0x0600B2FC RID: 45820 RVA: 0x0047DF96 File Offset: 0x0047C196
		internal DateTime LatestReplyDate { get; set; }

		// Token: 0x170035D8 RID: 13784
		// (get) Token: 0x0600B2FD RID: 45821 RVA: 0x0047DF9F File Offset: 0x0047C19F
		// (set) Token: 0x0600B2FE RID: 45822 RVA: 0x0047DFA7 File Offset: 0x0047C1A7
		internal int ParentId { get; set; }

		// Token: 0x170035D9 RID: 13785
		// (get) Token: 0x0600B2FF RID: 45823 RVA: 0x0047DFB0 File Offset: 0x0047C1B0
		// (set) Token: 0x0600B300 RID: 45824 RVA: 0x0047DFB8 File Offset: 0x0047C1B8
		internal bool IsReply { get; set; }

		// Token: 0x170035DA RID: 13786
		// (get) Token: 0x0600B301 RID: 45825 RVA: 0x0047DFC1 File Offset: 0x0047C1C1
		// (set) Token: 0x0600B302 RID: 45826 RVA: 0x0047DFC9 File Offset: 0x0047C1C9
		internal int ReplyCount { get; set; }

		// Token: 0x170035DB RID: 13787
		// (get) Token: 0x0600B303 RID: 45827 RVA: 0x0047DFD2 File Offset: 0x0047C1D2
		// (set) Token: 0x0600B304 RID: 45828 RVA: 0x0047DFDA File Offset: 0x0047C1DA
		internal int? ModifiedByUserId { get; set; }

		// Token: 0x170035DC RID: 13788
		// (get) Token: 0x0600B305 RID: 45829 RVA: 0x0047DFE3 File Offset: 0x0047C1E3
		// (set) Token: 0x0600B306 RID: 45830 RVA: 0x0047DFEB File Offset: 0x0047C1EB
		internal SPPrincipalInfo ModifiedBy { get; set; }

		// Token: 0x170035DD RID: 13789
		// (get) Token: 0x0600B307 RID: 45831 RVA: 0x0047DFF4 File Offset: 0x0047C1F4
		// (set) Token: 0x0600B308 RID: 45832 RVA: 0x0047DFFC File Offset: 0x0047C1FC
		internal DateTime? ModifiedDate { get; set; }

		// Token: 0x170035DE RID: 13790
		// (get) Token: 0x0600B309 RID: 45833 RVA: 0x0047E005 File Offset: 0x0047C205
		// (set) Token: 0x0600B30A RID: 45834 RVA: 0x0047E00D File Offset: 0x0047C20D
		internal int UIVersion { get; set; }

		// Token: 0x170035DF RID: 13791
		// (get) Token: 0x0600B30B RID: 45835 RVA: 0x0047E016 File Offset: 0x0047C216
		// (set) Token: 0x0600B30C RID: 45836 RVA: 0x0047E01E File Offset: 0x0047C21E
		internal string Location { get; set; }

		// Token: 0x170035E0 RID: 13792
		// (get) Token: 0x0600B30D RID: 45837 RVA: 0x0047E027 File Offset: 0x0047C227
		// (set) Token: 0x0600B30E RID: 45838 RVA: 0x0047E02F File Offset: 0x0047C22F
		internal int LikeCount { get; set; }

		// Token: 0x170035E1 RID: 13793
		// (get) Token: 0x0600B30F RID: 45839 RVA: 0x0047E038 File Offset: 0x0047C238
		// (set) Token: 0x0600B310 RID: 45840 RVA: 0x0047E040 File Offset: 0x0047C240
		internal bool IsLikedByUser { get; set; }

		// Token: 0x170035E2 RID: 13794
		// (get) Token: 0x0600B311 RID: 45841 RVA: 0x0047E049 File Offset: 0x0047C249
		// (set) Token: 0x0600B312 RID: 45842 RVA: 0x0047E051 File Offset: 0x0047C251
		internal IList<SPCommentInformation> Replies { get; set; }

		// Token: 0x170035E3 RID: 13795
		// (get) Token: 0x0600B313 RID: 45843 RVA: 0x0047E05A File Offset: 0x0047C25A
		// (set) Token: 0x0600B314 RID: 45844 RVA: 0x0047E062 File Offset: 0x0047C262
		internal IList<SPLikeInformation> LikedBy { get; set; }

		// Token: 0x170035E4 RID: 13796
		// (get) Token: 0x0600B315 RID: 45845 RVA: 0x0047E06B File Offset: 0x0047C26B
		// (set) Token: 0x0600B316 RID: 45846 RVA: 0x0047E073 File Offset: 0x0047C273
		internal List<SPCommentList.LikeData> LikedByData { get; set; }

		// Token: 0x170035E5 RID: 13797
		// (get) Token: 0x0600B317 RID: 45847 RVA: 0x0047E07C File Offset: 0x0047C27C
		// (set) Token: 0x0600B318 RID: 45848 RVA: 0x0047E084 File Offset: 0x0047C284
		internal IList<string> RecentReplyIds { get; set; }

		// Token: 0x170035E6 RID: 13798
		// (get) Token: 0x0600B319 RID: 45849 RVA: 0x0047E08D File Offset: 0x0047C28D
		// (set) Token: 0x0600B31A RID: 45850 RVA: 0x0047E095 File Offset: 0x0047C295
		internal SPComment ParentComment { get; set; }
	}
}
