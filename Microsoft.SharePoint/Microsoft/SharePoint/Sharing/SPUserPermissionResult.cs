using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EE5 RID: 7909
	internal class SPUserPermissionResult
	{
		// Token: 0x17005EFD RID: 24317
		// (get) Token: 0x060139EE RID: 80366 RVA: 0x0079B700 File Offset: 0x00799900
		// (set) Token: 0x060139EF RID: 80367 RVA: 0x0079B708 File Offset: 0x00799908
		internal string InputEntity { get; set; }

		// Token: 0x17005EFE RID: 24318
		// (get) Token: 0x060139F0 RID: 80368 RVA: 0x0079B711 File Offset: 0x00799911
		// (set) Token: 0x060139F1 RID: 80369 RVA: 0x0079B719 File Offset: 0x00799919
		internal string ResolvedEntity { get; set; }

		// Token: 0x17005EFF RID: 24319
		// (get) Token: 0x060139F2 RID: 80370 RVA: 0x0079B722 File Offset: 0x00799922
		// (set) Token: 0x060139F3 RID: 80371 RVA: 0x0079B72A File Offset: 0x0079992A
		internal bool HasAccess { get; set; }

		// Token: 0x17005F00 RID: 24320
		// (get) Token: 0x060139F4 RID: 80372 RVA: 0x0079B733 File Offset: 0x00799933
		// (set) Token: 0x060139F5 RID: 80373 RVA: 0x0079B73B File Offset: 0x0079993B
		internal Role Role { get; set; }

		// Token: 0x17005F01 RID: 24321
		// (get) Token: 0x060139F6 RID: 80374 RVA: 0x0079B744 File Offset: 0x00799944
		// (set) Token: 0x060139F7 RID: 80375 RVA: 0x0079B74C File Offset: 0x0079994C
		internal SPUser User { get; set; }

		// Token: 0x17005F02 RID: 24322
		// (get) Token: 0x060139F8 RID: 80376 RVA: 0x0079B755 File Offset: 0x00799955
		// (set) Token: 0x060139F9 RID: 80377 RVA: 0x0079B75D File Offset: 0x0079995D
		internal string Provider { get; set; }

		// Token: 0x17005F03 RID: 24323
		// (get) Token: 0x060139FA RID: 80378 RVA: 0x0079B766 File Offset: 0x00799966
		internal EntityPermission Permission
		{
			get
			{
				return new EntityPermission(this);
			}
		}
	}
}
