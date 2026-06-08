using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001270 RID: 4720
	internal struct AppPrincipalDefinition
	{
		// Token: 0x170037D9 RID: 14297
		// (get) Token: 0x0600BAD9 RID: 47833 RVA: 0x004BD35A File Offset: 0x004BB55A
		// (set) Token: 0x0600BADA RID: 47834 RVA: 0x004BD362 File Offset: 0x004BB562
		public string AppId { get; set; }

		// Token: 0x170037DA RID: 14298
		// (get) Token: 0x0600BADB RID: 47835 RVA: 0x004BD36B File Offset: 0x004BB56B
		// (set) Token: 0x0600BADC RID: 47836 RVA: 0x004BD373 File Offset: 0x004BB573
		public string Title { get; set; }

		// Token: 0x170037DB RID: 14299
		// (get) Token: 0x0600BADD RID: 47837 RVA: 0x004BD37C File Offset: 0x004BB57C
		// (set) Token: 0x0600BADE RID: 47838 RVA: 0x004BD384 File Offset: 0x004BB584
		public string AppRealm { get; set; }

		// Token: 0x170037DC RID: 14300
		// (get) Token: 0x0600BADF RID: 47839 RVA: 0x004BD38D File Offset: 0x004BB58D
		// (set) Token: 0x0600BAE0 RID: 47840 RVA: 0x004BD395 File Offset: 0x004BB595
		public string AppRedirectUrl { get; set; }

		// Token: 0x170037DD RID: 14301
		// (get) Token: 0x0600BAE1 RID: 47841 RVA: 0x004BD39E File Offset: 0x004BB59E
		// (set) Token: 0x0600BAE2 RID: 47842 RVA: 0x004BD3A6 File Offset: 0x004BB5A6
		public bool InternalApp { get; set; }

		// Token: 0x170037DE RID: 14302
		// (get) Token: 0x0600BAE3 RID: 47843 RVA: 0x004BD3AF File Offset: 0x004BB5AF
		// (set) Token: 0x0600BAE4 RID: 47844 RVA: 0x004BD3B7 File Offset: 0x004BB5B7
		public bool AutoDeployedApp { get; set; }

		// Token: 0x170037DF RID: 14303
		// (get) Token: 0x0600BAE5 RID: 47845 RVA: 0x004BD3C0 File Offset: 0x004BB5C0
		// (set) Token: 0x0600BAE6 RID: 47846 RVA: 0x004BD3C8 File Offset: 0x004BB5C8
		public string AppSecret { get; set; }

		// Token: 0x170037E0 RID: 14304
		// (get) Token: 0x0600BAE7 RID: 47847 RVA: 0x004BD3D1 File Offset: 0x004BB5D1
		// (set) Token: 0x0600BAE8 RID: 47848 RVA: 0x004BD3D9 File Offset: 0x004BB5D9
		public bool AllowAppOnlyPolicy { get; set; }
	}
}
