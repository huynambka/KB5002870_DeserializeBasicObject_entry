using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EA9 RID: 7849
	internal class SPShareSettings
	{
		// Token: 0x060136BF RID: 79551 RVA: 0x00778A7C File Offset: 0x00776C7C
		public SPShareSettings(SharingLinkKind shareKind)
		{
			this.ShareKind = shareKind;
			this.ShareId = null;
			this.UpdateVariablesForLegacyKinds();
		}

		// Token: 0x060136C0 RID: 79552 RVA: 0x00778AAB File Offset: 0x00776CAB
		public SPShareSettings(SharingLinkKind shareKind, Guid shareId)
		{
			this.ShareKind = shareKind;
			this.ShareId = new Guid?(shareId);
			this.UpdateVariablesForLegacyKinds();
		}

		// Token: 0x17005E57 RID: 24151
		// (get) Token: 0x060136C1 RID: 79553 RVA: 0x00778ACC File Offset: 0x00776CCC
		// (set) Token: 0x060136C2 RID: 79554 RVA: 0x00778AD4 File Offset: 0x00776CD4
		public Guid? ShareId { get; set; }

		// Token: 0x17005E58 RID: 24152
		// (get) Token: 0x060136C3 RID: 79555 RVA: 0x00778ADD File Offset: 0x00776CDD
		// (set) Token: 0x060136C4 RID: 79556 RVA: 0x00778AE5 File Offset: 0x00776CE5
		public SharingLinkKind ShareKind { get; private set; }

		// Token: 0x17005E59 RID: 24153
		// (get) Token: 0x060136C5 RID: 79557 RVA: 0x00778AEE File Offset: 0x00776CEE
		// (set) Token: 0x060136C6 RID: 79558 RVA: 0x00778AF6 File Offset: 0x00776CF6
		public SPUser CurrentUser { get; set; }

		// Token: 0x17005E5A RID: 24154
		// (get) Token: 0x060136C7 RID: 79559 RVA: 0x00778AFF File Offset: 0x00776CFF
		// (set) Token: 0x060136C8 RID: 79560 RVA: 0x00778B07 File Offset: 0x00776D07
		public SPGroup Group { get; set; }

		// Token: 0x17005E5B RID: 24155
		// (get) Token: 0x060136C9 RID: 79561 RVA: 0x00778B10 File Offset: 0x00776D10
		// (set) Token: 0x060136CA RID: 79562 RVA: 0x00778B18 File Offset: 0x00776D18
		public SPRoleDefinition RoleDefinition { get; set; }

		// Token: 0x17005E5C RID: 24156
		// (get) Token: 0x060136CB RID: 79563 RVA: 0x00778B21 File Offset: 0x00776D21
		// (set) Token: 0x060136CC RID: 79564 RVA: 0x00778B29 File Offset: 0x00776D29
		public DateTime? ExpirationDateTime { get; set; }

		// Token: 0x17005E5D RID: 24157
		// (get) Token: 0x060136CD RID: 79565 RVA: 0x00778B32 File Offset: 0x00776D32
		// (set) Token: 0x060136CE RID: 79566 RVA: 0x00778B3A File Offset: 0x00776D3A
		public string AuthKey { get; set; }

		// Token: 0x17005E5E RID: 24158
		// (get) Token: 0x060136CF RID: 79567 RVA: 0x00778B43 File Offset: 0x00776D43
		// (set) Token: 0x060136D0 RID: 79568 RVA: 0x00778B4B File Offset: 0x00776D4B
		public bool HasLinkClaim { get; set; }

		// Token: 0x17005E5F RID: 24159
		// (get) Token: 0x060136D1 RID: 79569 RVA: 0x00778B54 File Offset: 0x00776D54
		// (set) Token: 0x060136D2 RID: 79570 RVA: 0x00778B5C File Offset: 0x00776D5C
		public bool AllowAnonymousAccess { get; set; }

		// Token: 0x17005E60 RID: 24160
		// (get) Token: 0x060136D3 RID: 79571 RVA: 0x00778B65 File Offset: 0x00776D65
		// (set) Token: 0x060136D4 RID: 79572 RVA: 0x00778B6D File Offset: 0x00776D6D
		public bool AllowExternalUserAccess { get; set; }

		// Token: 0x17005E61 RID: 24161
		// (get) Token: 0x060136D5 RID: 79573 RVA: 0x00778B76 File Offset: 0x00776D76
		// (set) Token: 0x060136D6 RID: 79574 RVA: 0x00778B7E File Offset: 0x00776D7E
		public bool RestrictShareMembership { get; set; }

		// Token: 0x17005E62 RID: 24162
		// (get) Token: 0x060136D7 RID: 79575 RVA: 0x00778B87 File Offset: 0x00776D87
		// (set) Token: 0x060136D8 RID: 79576 RVA: 0x00778B8F File Offset: 0x00776D8F
		public List<Invitee> Invitees { get; set; }

		// Token: 0x17005E63 RID: 24163
		// (get) Token: 0x060136D9 RID: 79577 RVA: 0x00778B98 File Offset: 0x00776D98
		// (set) Token: 0x060136DA RID: 79578 RVA: 0x00778BA0 File Offset: 0x00776DA0
		public bool UpdatePassword { get; set; }

		// Token: 0x17005E64 RID: 24164
		// (get) Token: 0x060136DB RID: 79579 RVA: 0x00778BA9 File Offset: 0x00776DA9
		// (set) Token: 0x060136DC RID: 79580 RVA: 0x00778BB1 File Offset: 0x00776DB1
		public string Password { get; set; }

		// Token: 0x17005E65 RID: 24165
		// (get) Token: 0x060136DD RID: 79581 RVA: 0x00778BBA File Offset: 0x00776DBA
		// (set) Token: 0x060136DE RID: 79582 RVA: 0x00778BC2 File Offset: 0x00776DC2
		public List<Invitee> InviteesToRemove { get; set; }

		// Token: 0x17005E66 RID: 24166
		// (get) Token: 0x060136DF RID: 79583 RVA: 0x00778BCB File Offset: 0x00776DCB
		// (set) Token: 0x060136E0 RID: 79584 RVA: 0x00778BD3 File Offset: 0x00776DD3
		internal bool PreventACLPropagation { get; set; }

		// Token: 0x060136E1 RID: 79585 RVA: 0x00778BDC File Offset: 0x00776DDC
		private void UpdateVariablesForLegacyKinds()
		{
			switch (this.ShareKind)
			{
			case SharingLinkKind.OrganizationView:
			case SharingLinkKind.OrganizationEdit:
				this.AllowAnonymousAccess = false;
				return;
			case SharingLinkKind.AnonymousView:
			case SharingLinkKind.AnonymousEdit:
				this.AllowAnonymousAccess = true;
				return;
			default:
				return;
			}
		}
	}
}
