using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001625 RID: 5669
	internal class SPApplicationPrincipalInfoFromUserInfoTable
	{
		// Token: 0x17004692 RID: 18066
		// (get) Token: 0x0600E706 RID: 59142 RVA: 0x005AA35C File Offset: 0x005A855C
		// (set) Token: 0x0600E707 RID: 59143 RVA: 0x005AA364 File Offset: 0x005A8564
		public int Id { get; set; }

		// Token: 0x17004693 RID: 18067
		// (get) Token: 0x0600E708 RID: 59144 RVA: 0x005AA36D File Offset: 0x005A856D
		// (set) Token: 0x0600E709 RID: 59145 RVA: 0x005AA375 File Offset: 0x005A8575
		public string Title { get; set; }

		// Token: 0x17004694 RID: 18068
		// (get) Token: 0x0600E70A RID: 59146 RVA: 0x005AA37E File Offset: 0x005A857E
		// (set) Token: 0x0600E70B RID: 59147 RVA: 0x005AA386 File Offset: 0x005A8586
		public string Email { get; set; }

		// Token: 0x17004695 RID: 18069
		// (get) Token: 0x0600E70C RID: 59148 RVA: 0x005AA38F File Offset: 0x005A858F
		// (set) Token: 0x0600E70D RID: 59149 RVA: 0x005AA397 File Offset: 0x005A8597
		public bool IsActive { get; set; }

		// Token: 0x17004696 RID: 18070
		// (get) Token: 0x0600E70E RID: 59150 RVA: 0x005AA3A0 File Offset: 0x005A85A0
		// (set) Token: 0x0600E70F RID: 59151 RVA: 0x005AA3A8 File Offset: 0x005A85A8
		public byte[] STSToken { get; set; }

		// Token: 0x17004697 RID: 18071
		// (get) Token: 0x0600E710 RID: 59152 RVA: 0x005AA3B1 File Offset: 0x005A85B1
		// (set) Token: 0x0600E711 RID: 59153 RVA: 0x005AA3B9 File Offset: 0x005A85B9
		public int Flags { get; set; }
	}
}
