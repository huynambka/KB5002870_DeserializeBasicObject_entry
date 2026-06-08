using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E33 RID: 7731
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "C6DA9A62-B159-43B8-8C38-144F3E70D14F", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class SharingLinkAbilities
	{
		// Token: 0x17005BEF RID: 23535
		// (get) Token: 0x0601311E RID: 78110 RVA: 0x0075BD47 File Offset: 0x00759F47
		// (set) Token: 0x0601311F RID: 78111 RVA: 0x0075BD4F File Offset: 0x00759F4F
		[ClientCallableProperty(Name = "canGetReadLink", SetProperty = false)]
		internal SharingAbilityStatus CanGetReadLink { get; set; }

		// Token: 0x17005BF0 RID: 23536
		// (get) Token: 0x06013120 RID: 78112 RVA: 0x0075BD58 File Offset: 0x00759F58
		// (set) Token: 0x06013121 RID: 78113 RVA: 0x0075BD60 File Offset: 0x00759F60
		[ClientCallableProperty(Name = "canGetEditLink", SetProperty = false)]
		internal SharingAbilityStatus CanGetEditLink { get; set; }

		// Token: 0x17005BF1 RID: 23537
		// (get) Token: 0x06013122 RID: 78114 RVA: 0x0075BD69 File Offset: 0x00759F69
		// (set) Token: 0x06013123 RID: 78115 RVA: 0x0075BD71 File Offset: 0x00759F71
		[ClientCallableProperty(Name = "canManageReadLink", SetProperty = false)]
		internal SharingAbilityStatus CanManageReadLink { get; set; }

		// Token: 0x17005BF2 RID: 23538
		// (get) Token: 0x06013124 RID: 78116 RVA: 0x0075BD7A File Offset: 0x00759F7A
		// (set) Token: 0x06013125 RID: 78117 RVA: 0x0075BD82 File Offset: 0x00759F82
		[ClientCallableProperty(Name = "canManageEditLink", SetProperty = false)]
		internal SharingAbilityStatus CanManageEditLink { get; set; }

		// Token: 0x17005BF3 RID: 23539
		// (get) Token: 0x06013126 RID: 78118 RVA: 0x0075BD8B File Offset: 0x00759F8B
		// (set) Token: 0x06013127 RID: 78119 RVA: 0x0075BD93 File Offset: 0x00759F93
		[ClientCallableProperty(Name = "canHaveExternalUsers", SetProperty = false)]
		internal SharingAbilityStatus CanHaveExternalUsers { get; set; }

		// Token: 0x17005BF4 RID: 23540
		// (get) Token: 0x06013128 RID: 78120 RVA: 0x0075BD9C File Offset: 0x00759F9C
		// (set) Token: 0x06013129 RID: 78121 RVA: 0x0075BDA4 File Offset: 0x00759FA4
		[ClientCallableProperty(Name = "linkExpiration", SetProperty = false)]
		internal SharingLinkExpirationAbilityStatus LinkExpiration { get; set; }

		// Token: 0x17005BF5 RID: 23541
		// (get) Token: 0x0601312A RID: 78122 RVA: 0x0075BDAD File Offset: 0x00759FAD
		// (set) Token: 0x0601312B RID: 78123 RVA: 0x0075BDB5 File Offset: 0x00759FB5
		[ClientCallableProperty(Name = "passwordProtected", SetProperty = false)]
		internal SharingLinkPasswordAbilityStatus PasswordProtected { get; set; }
	}
}
