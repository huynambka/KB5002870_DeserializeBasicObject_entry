using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E4E RID: 7758
	[ClientCallableType(Name = "SharePointSharingSettings", ServerTypeId = "07DBEBDF-94BC-4A22-843A-323551F64FAB", IsBeta = true)]
	internal class SharePointSharingSettings
	{
		// Token: 0x06013286 RID: 78470 RVA: 0x0075DFCE File Offset: 0x0075C1CE
		internal SharePointSharingSettings()
		{
			this.PickerProperties = new PickerSettings();
			this.PanelShowHideMoreOptionsVisible = true;
			this.PanelGivePermissionsVisible = true;
			this.IfsGivePermissionsVisible = true;
			this.divWelcomeMessageVisible = true;
		}

		// Token: 0x17005C91 RID: 23697
		// (get) Token: 0x06013287 RID: 78471 RVA: 0x0075DFFD File Offset: 0x0075C1FD
		// (set) Token: 0x06013288 RID: 78472 RVA: 0x0075E005 File Offset: 0x0075C205
		[ClientCallableProperty(SetProperty = false)]
		internal IEnumerable<string> GroupRoleDefinitionNamesLines { get; set; }

		// Token: 0x17005C92 RID: 23698
		// (get) Token: 0x06013289 RID: 78473 RVA: 0x0075E00E File Offset: 0x0075C20E
		// (set) Token: 0x0601328A RID: 78474 RVA: 0x0075E016 File Offset: 0x0075C216
		[ClientCallableProperty(SetProperty = false)]
		internal IEnumerable<string> GroupNameLines { get; set; }

		// Token: 0x17005C93 RID: 23699
		// (get) Token: 0x0601328B RID: 78475 RVA: 0x0075E01F File Offset: 0x0075C21F
		// (set) Token: 0x0601328C RID: 78476 RVA: 0x0075E027 File Offset: 0x0075C227
		[ClientCallableProperty(SetProperty = false)]
		internal IEnumerable<string> RoleDefinitionNameLines { get; set; }

		// Token: 0x17005C94 RID: 23700
		// (get) Token: 0x0601328D RID: 78477 RVA: 0x0075E030 File Offset: 0x0075C230
		// (set) Token: 0x0601328E RID: 78478 RVA: 0x0075E038 File Offset: 0x0075C238
		[ClientCallableProperty(SetProperty = false)]
		internal string AddToGroupModeName { get; set; }

		// Token: 0x17005C95 RID: 23701
		// (get) Token: 0x0601328F RID: 78479 RVA: 0x0075E041 File Offset: 0x0075C241
		// (set) Token: 0x06013290 RID: 78480 RVA: 0x0075E049 File Offset: 0x0075C249
		[ClientCallableProperty(SetProperty = false)]
		internal bool SharedWithEnabled { get; set; }

		// Token: 0x17005C96 RID: 23702
		// (get) Token: 0x06013291 RID: 78481 RVA: 0x0075E052 File Offset: 0x0075C252
		// (set) Token: 0x06013292 RID: 78482 RVA: 0x0075E05A File Offset: 0x0075C25A
		[ClientCallableProperty(SetProperty = false)]
		internal bool IsMobileView { get; set; }

		// Token: 0x17005C97 RID: 23703
		// (get) Token: 0x06013293 RID: 78483 RVA: 0x0075E063 File Offset: 0x0075C263
		// (set) Token: 0x06013294 RID: 78484 RVA: 0x0075E06B File Offset: 0x0075C26B
		[ClientCallableProperty(SetProperty = false)]
		internal bool TabbedDialogEnabled { get; set; }

		// Token: 0x17005C98 RID: 23704
		// (get) Token: 0x06013295 RID: 78485 RVA: 0x0075E074 File Offset: 0x0075C274
		// (set) Token: 0x06013296 RID: 78486 RVA: 0x0075E07C File Offset: 0x0075C27C
		[ClientCallableProperty(SetProperty = false)]
		internal int TabToShow { get; set; }

		// Token: 0x17005C99 RID: 23705
		// (get) Token: 0x06013297 RID: 78487 RVA: 0x0075E085 File Offset: 0x0075C285
		// (set) Token: 0x06013298 RID: 78488 RVA: 0x0075E08D File Offset: 0x0075C28D
		[ClientCallableProperty(SetProperty = false)]
		internal bool PanelGivePermissionsVisible { get; set; }

		// Token: 0x17005C9A RID: 23706
		// (get) Token: 0x06013299 RID: 78489 RVA: 0x0075E096 File Offset: 0x0075C296
		// (set) Token: 0x0601329A RID: 78490 RVA: 0x0075E09E File Offset: 0x0075C29E
		[ClientCallableProperty(SetProperty = false)]
		internal bool PanelShowHideMoreOptionsVisible { get; set; }

		// Token: 0x17005C9B RID: 23707
		// (get) Token: 0x0601329B RID: 78491 RVA: 0x0075E0A7 File Offset: 0x0075C2A7
		// (set) Token: 0x0601329C RID: 78492 RVA: 0x0075E0AF File Offset: 0x0075C2AF
		[ClientCallableProperty(SetProperty = false)]
		internal bool PanelSimplifiedRoleSelectorVisible { get; set; }

		// Token: 0x17005C9C RID: 23708
		// (get) Token: 0x0601329D RID: 78493 RVA: 0x0075E0B8 File Offset: 0x0075C2B8
		// (set) Token: 0x0601329E RID: 78494 RVA: 0x0075E0C0 File Offset: 0x0075C2C0
		[ClientCallableProperty(SetProperty = false)]
		internal string txtEmailSubjectText { get; set; }

		// Token: 0x17005C9D RID: 23709
		// (get) Token: 0x0601329F RID: 78495 RVA: 0x0075E0C9 File Offset: 0x0075C2C9
		// (set) Token: 0x060132A0 RID: 78496 RVA: 0x0075E0D1 File Offset: 0x0075C2D1
		[ClientCallableProperty(SetProperty = false)]
		internal PickerSettings PickerProperties { get; set; }

		// Token: 0x17005C9E RID: 23710
		// (get) Token: 0x060132A1 RID: 78497 RVA: 0x0075E0DA File Offset: 0x0075C2DA
		// (set) Token: 0x060132A2 RID: 78498 RVA: 0x0075E0E2 File Offset: 0x0075C2E2
		[ClientCallableProperty(SetProperty = false)]
		internal string SelectedGroup { get; set; }

		// Token: 0x17005C9F RID: 23711
		// (get) Token: 0x060132A3 RID: 78499 RVA: 0x0075E0EB File Offset: 0x0075C2EB
		// (set) Token: 0x060132A4 RID: 78500 RVA: 0x0075E0F3 File Offset: 0x0075C2F3
		[ClientCallableProperty(SetProperty = false)]
		internal string UserDisplayUrl { get; set; }

		// Token: 0x17005CA0 RID: 23712
		// (get) Token: 0x060132A5 RID: 78501 RVA: 0x0075E0FC File Offset: 0x0075C2FC
		// (set) Token: 0x060132A6 RID: 78502 RVA: 0x0075E104 File Offset: 0x0075C304
		[ClientCallableProperty(SetProperty = false)]
		internal string SharingCssLink { get; set; }

		// Token: 0x17005CA1 RID: 23713
		// (get) Token: 0x060132A7 RID: 78503 RVA: 0x0075E10D File Offset: 0x0075C30D
		// (set) Token: 0x060132A8 RID: 78504 RVA: 0x0075E115 File Offset: 0x0075C315
		[ClientCallableProperty(SetProperty = false)]
		internal IEnumerable<string> RequiredScriptFileLinks { get; set; }

		// Token: 0x0400C881 RID: 51329
		internal string Label_Aclinv_PageDescText;

		// Token: 0x0400C882 RID: 51330
		internal string chkRequireSignInText;

		// Token: 0x0400C883 RID: 51331
		internal bool SharedWithDlgCoreVisible;

		// Token: 0x0400C884 RID: 51332
		internal bool GetLinksDialogCoreVisible;

		// Token: 0x0400C885 RID: 51333
		internal bool tabsTDVisible;

		// Token: 0x0400C886 RID: 51334
		internal bool tabCenterVisible;

		// Token: 0x0400C887 RID: 51335
		internal bool divWelcomeMessageVisible;

		// Token: 0x0400C888 RID: 51336
		internal bool lnkGetLnkItemVisible;

		// Token: 0x0400C889 RID: 51337
		internal bool lnkSharedWithDlgItemVisible;

		// Token: 0x0400C88A RID: 51338
		internal bool cblRolesVisible;

		// Token: 0x0400C88B RID: 51339
		internal bool IntendedForSharing;

		// Token: 0x0400C88C RID: 51340
		internal bool ShouldShowLockdownSharingPage;

		// Token: 0x0400C88D RID: 51341
		internal string AddToGroupEmailSubjectLines;

		// Token: 0x0400C88E RID: 51342
		internal string AddToRoleEmailSubjectLines;

		// Token: 0x0400C88F RID: 51343
		internal bool PanelViewGroupPermVisible;

		// Token: 0x0400C890 RID: 51344
		internal bool ifsSendEmailVisible;

		// Token: 0x0400C891 RID: 51345
		internal bool IfsGivePermissionsVisible;

		// Token: 0x0400C892 RID: 51346
		internal bool RadAddToGroupEnabled;

		// Token: 0x0400C893 RID: 51347
		internal bool RadAddToRoleChecked;

		// Token: 0x0400C894 RID: 51348
		internal bool RadAddToGroupChecked;

		// Token: 0x0400C895 RID: 51349
		internal bool RadAddToRoleEnabled;
	}
}
