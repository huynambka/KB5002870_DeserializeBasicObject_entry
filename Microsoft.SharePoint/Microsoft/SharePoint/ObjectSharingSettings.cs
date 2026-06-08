using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E4D RID: 7757
	[ClientCallableType(Name = "ObjectSharingSettings", ServerTypeId = "9CA08AFE-29FA-4FAF-86AF-5BCB06E41969", IsBeta = true)]
	internal class ObjectSharingSettings
	{
		// Token: 0x06013237 RID: 78391 RVA: 0x0075DCDC File Offset: 0x0075BEDC
		internal ObjectSharingSettings()
		{
			this.SharePointSettings = new SharePointSharingSettings();
			this.SimplifiedRoles = new Dictionary<string, string>();
			this.PermissionInformationCollection = new List<SharingPermissionInformation>();
			this.SharingPermissions = new SPSharingPermissionInformationCollection(this.PermissionInformationCollection);
			this.GroupsList = new Dictionary<string, string>();
			this.Roles = new Dictionary<string, string>();
		}

		// Token: 0x17005C6A RID: 23658
		// (get) Token: 0x06013238 RID: 78392 RVA: 0x0075DD37 File Offset: 0x0075BF37
		// (set) Token: 0x06013239 RID: 78393 RVA: 0x0075DD3F File Offset: 0x0075BF3F
		[ClientCallableProperty(SetProperty = false)]
		internal string WebUrl { get; set; }

		// Token: 0x17005C6B RID: 23659
		// (get) Token: 0x0601323A RID: 78394 RVA: 0x0075DD48 File Offset: 0x0075BF48
		// (set) Token: 0x0601323B RID: 78395 RVA: 0x0075DD50 File Offset: 0x0075BF50
		[ClientCallableProperty(SetProperty = false)]
		internal Guid ListId { get; set; }

		// Token: 0x17005C6C RID: 23660
		// (get) Token: 0x0601323C RID: 78396 RVA: 0x0075DD59 File Offset: 0x0075BF59
		// (set) Token: 0x0601323D RID: 78397 RVA: 0x0075DD61 File Offset: 0x0075BF61
		[ClientCallableProperty(SetProperty = false)]
		internal string ItemId { get; set; }

		// Token: 0x17005C6D RID: 23661
		// (get) Token: 0x0601323E RID: 78398 RVA: 0x0075DD6A File Offset: 0x0075BF6A
		// (set) Token: 0x0601323F RID: 78399 RVA: 0x0075DD72 File Offset: 0x0075BF72
		[ClientCallableProperty(SetProperty = false)]
		internal string ItemName { get; set; }

		// Token: 0x17005C6E RID: 23662
		// (get) Token: 0x06013240 RID: 78400 RVA: 0x0075DD7B File Offset: 0x0075BF7B
		// (set) Token: 0x06013241 RID: 78401 RVA: 0x0075DD83 File Offset: 0x0075BF83
		[ClientCallableProperty(SetProperty = false)]
		internal string ItemUrl { get; set; }

		// Token: 0x17005C6F RID: 23663
		// (get) Token: 0x06013242 RID: 78402 RVA: 0x0075DD8C File Offset: 0x0075BF8C
		// (set) Token: 0x06013243 RID: 78403 RVA: 0x0075DD94 File Offset: 0x0075BF94
		[ClientCallableProperty(SetProperty = false)]
		internal SPObjectSharingInformation ObjectSharingInformation { get; set; }

		// Token: 0x17005C70 RID: 23664
		// (get) Token: 0x06013244 RID: 78404 RVA: 0x0075DD9D File Offset: 0x0075BF9D
		// (set) Token: 0x06013245 RID: 78405 RVA: 0x0075DDA5 File Offset: 0x0075BFA5
		[ClientCallableProperty(SetProperty = false)]
		internal bool AccessRequestMode { get; set; }

		// Token: 0x17005C71 RID: 23665
		// (get) Token: 0x06013246 RID: 78406 RVA: 0x0075DDAE File Offset: 0x0075BFAE
		// (set) Token: 0x06013247 RID: 78407 RVA: 0x0075DDB6 File Offset: 0x0075BFB6
		[ClientCallableProperty(SetProperty = false)]
		internal bool PermissionsOnlyMode { get; set; }

		// Token: 0x17005C72 RID: 23666
		// (get) Token: 0x06013248 RID: 78408 RVA: 0x0075DDBF File Offset: 0x0075BFBF
		// (set) Token: 0x06013249 RID: 78409 RVA: 0x0075DDC7 File Offset: 0x0075BFC7
		[ClientCallableProperty(SetProperty = false)]
		internal string InheritingWebLink { get; set; }

		// Token: 0x17005C73 RID: 23667
		// (get) Token: 0x0601324A RID: 78410 RVA: 0x0075DDD0 File Offset: 0x0075BFD0
		// (set) Token: 0x0601324B RID: 78411 RVA: 0x0075DDD8 File Offset: 0x0075BFD8
		[ClientCallableProperty(SetProperty = false)]
		internal bool ShareByEmailEnabled { get; set; }

		// Token: 0x17005C74 RID: 23668
		// (get) Token: 0x0601324C RID: 78412 RVA: 0x0075DDE1 File Offset: 0x0075BFE1
		// (set) Token: 0x0601324D RID: 78413 RVA: 0x0075DDE9 File Offset: 0x0075BFE9
		[ClientCallableProperty(SetProperty = false)]
		internal bool IsGuestUser { get; set; }

		// Token: 0x17005C75 RID: 23669
		// (get) Token: 0x0601324E RID: 78414 RVA: 0x0075DDF2 File Offset: 0x0075BFF2
		// (set) Token: 0x0601324F RID: 78415 RVA: 0x0075DDFA File Offset: 0x0075BFFA
		[ClientCallableProperty(SetProperty = false)]
		internal bool HasEditRole { get; set; }

		// Token: 0x17005C76 RID: 23670
		// (get) Token: 0x06013250 RID: 78416 RVA: 0x0075DE03 File Offset: 0x0075C003
		// (set) Token: 0x06013251 RID: 78417 RVA: 0x0075DE0B File Offset: 0x0075C00B
		[ClientCallableProperty(SetProperty = false)]
		internal bool HasReadRole { get; set; }

		// Token: 0x17005C77 RID: 23671
		// (get) Token: 0x06013252 RID: 78418 RVA: 0x0075DE14 File Offset: 0x0075C014
		// (set) Token: 0x06013253 RID: 78419 RVA: 0x0075DE1C File Offset: 0x0075C01C
		[ClientCallableProperty(SetProperty = false)]
		internal bool IsPictureLibrary { get; set; }

		// Token: 0x17005C78 RID: 23672
		// (get) Token: 0x06013254 RID: 78420 RVA: 0x0075DE25 File Offset: 0x0075C025
		// (set) Token: 0x06013255 RID: 78421 RVA: 0x0075DE2D File Offset: 0x0075C02D
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanShareFolder { get; set; }

		// Token: 0x17005C79 RID: 23673
		// (get) Token: 0x06013256 RID: 78422 RVA: 0x0075DE36 File Offset: 0x0075C036
		// (set) Token: 0x06013257 RID: 78423 RVA: 0x0075DE3E File Offset: 0x0075C03E
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanSendEmail { get; set; }

		// Token: 0x17005C7A RID: 23674
		// (get) Token: 0x06013258 RID: 78424 RVA: 0x0075DE47 File Offset: 0x0075C047
		// (set) Token: 0x06013259 RID: 78425 RVA: 0x0075DE4F File Offset: 0x0075C04F
		[ClientCallableProperty(SetProperty = false)]
		internal SharingLinkKind DefaultShareLinkType { get; set; }

		// Token: 0x17005C7B RID: 23675
		// (get) Token: 0x0601325A RID: 78426 RVA: 0x0075DE58 File Offset: 0x0075C058
		// (set) Token: 0x0601325B RID: 78427 RVA: 0x0075DE60 File Offset: 0x0075C060
		[ClientCallableProperty(SetProperty = false)]
		internal Role DefaultShareLinkPermission { get; set; }

		// Token: 0x17005C7C RID: 23676
		// (get) Token: 0x0601325C RID: 78428 RVA: 0x0075DE69 File Offset: 0x0075C069
		// (set) Token: 0x0601325D RID: 78429 RVA: 0x0075DE71 File Offset: 0x0075C071
		[ClientCallableProperty(SetProperty = false)]
		internal bool SupportsAclPropagation { get; set; }

		// Token: 0x17005C7D RID: 23677
		// (get) Token: 0x0601325E RID: 78430 RVA: 0x0075DE7A File Offset: 0x0075C07A
		// (set) Token: 0x0601325F RID: 78431 RVA: 0x0075DE82 File Offset: 0x0075C082
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanCurrentUserShareInternally { get; set; }

		// Token: 0x17005C7E RID: 23678
		// (get) Token: 0x06013260 RID: 78432 RVA: 0x0075DE8B File Offset: 0x0075C08B
		// (set) Token: 0x06013261 RID: 78433 RVA: 0x0075DE93 File Offset: 0x0075C093
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanCurrentUserShareExternally { get; set; }

		// Token: 0x17005C7F RID: 23679
		// (get) Token: 0x06013262 RID: 78434 RVA: 0x0075DE9C File Offset: 0x0075C09C
		// (set) Token: 0x06013263 RID: 78435 RVA: 0x0075DEA4 File Offset: 0x0075C0A4
		[ClientCallableProperty(SetProperty = false)]
		internal bool BlockPeoplePickerAndSharing { get; set; }

		// Token: 0x17005C80 RID: 23680
		// (get) Token: 0x06013264 RID: 78436 RVA: 0x0075DEAD File Offset: 0x0075C0AD
		// (set) Token: 0x06013265 RID: 78437 RVA: 0x0075DEB5 File Offset: 0x0075C0B5
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanCurrentUserRetrieveReadonlyLink { get; set; }

		// Token: 0x17005C81 RID: 23681
		// (get) Token: 0x06013266 RID: 78438 RVA: 0x0075DEBE File Offset: 0x0075C0BE
		// (set) Token: 0x06013267 RID: 78439 RVA: 0x0075DEC6 File Offset: 0x0075C0C6
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanCurrentUserManageReadonlyLink { get; set; }

		// Token: 0x17005C82 RID: 23682
		// (get) Token: 0x06013268 RID: 78440 RVA: 0x0075DECF File Offset: 0x0075C0CF
		// (set) Token: 0x06013269 RID: 78441 RVA: 0x0075DED7 File Offset: 0x0075C0D7
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanCurrentUserRetrieveReadWriteLink { get; set; }

		// Token: 0x17005C83 RID: 23683
		// (get) Token: 0x0601326A RID: 78442 RVA: 0x0075DEE0 File Offset: 0x0075C0E0
		// (set) Token: 0x0601326B RID: 78443 RVA: 0x0075DEE8 File Offset: 0x0075C0E8
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanCurrentUserManageReadWriteLink { get; set; }

		// Token: 0x17005C84 RID: 23684
		// (get) Token: 0x0601326C RID: 78444 RVA: 0x0075DEF1 File Offset: 0x0075C0F1
		// (set) Token: 0x0601326D RID: 78445 RVA: 0x0075DEF9 File Offset: 0x0075C0F9
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanCurrentUserRetrieveOrganizationReadonlyLink { get; set; }

		// Token: 0x17005C85 RID: 23685
		// (get) Token: 0x0601326E RID: 78446 RVA: 0x0075DF02 File Offset: 0x0075C102
		// (set) Token: 0x0601326F RID: 78447 RVA: 0x0075DF0A File Offset: 0x0075C10A
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanCurrentUserManageOrganizationReadonlyLink { get; set; }

		// Token: 0x17005C86 RID: 23686
		// (get) Token: 0x06013270 RID: 78448 RVA: 0x0075DF13 File Offset: 0x0075C113
		// (set) Token: 0x06013271 RID: 78449 RVA: 0x0075DF1B File Offset: 0x0075C11B
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanCurrentUserRetrieveOrganizationReadWriteLink { get; set; }

		// Token: 0x17005C87 RID: 23687
		// (get) Token: 0x06013272 RID: 78450 RVA: 0x0075DF24 File Offset: 0x0075C124
		// (set) Token: 0x06013273 RID: 78451 RVA: 0x0075DF2C File Offset: 0x0075C12C
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanCurrentUserManageOrganizationReadWriteLink { get; set; }

		// Token: 0x17005C88 RID: 23688
		// (get) Token: 0x06013274 RID: 78452 RVA: 0x0075DF35 File Offset: 0x0075C135
		// (set) Token: 0x06013275 RID: 78453 RVA: 0x0075DF3D File Offset: 0x0075C13D
		[ClientCallableProperty(SetProperty = false)]
		internal bool CanSendLink { get; set; }

		// Token: 0x17005C89 RID: 23689
		// (get) Token: 0x06013276 RID: 78454 RVA: 0x0075DF46 File Offset: 0x0075C146
		// (set) Token: 0x06013277 RID: 78455 RVA: 0x0075DF4E File Offset: 0x0075C14E
		[ClientCallableProperty(SetProperty = false)]
		internal bool ShowExternalSharingWarning { get; set; }

		// Token: 0x17005C8A RID: 23690
		// (get) Token: 0x06013278 RID: 78456 RVA: 0x0075DF57 File Offset: 0x0075C157
		// (set) Token: 0x06013279 RID: 78457 RVA: 0x0075DF5F File Offset: 0x0075C15F
		[ClientCallableProperty(SetProperty = false)]
		internal SPSharingPermissionInformationCollection SharingPermissions { get; set; }

		// Token: 0x17005C8B RID: 23691
		// (get) Token: 0x0601327A RID: 78458 RVA: 0x0075DF68 File Offset: 0x0075C168
		// (set) Token: 0x0601327B RID: 78459 RVA: 0x0075DF70 File Offset: 0x0075C170
		[ClientCallableProperty(SetProperty = false)]
		internal IDictionary<string, string> SimplifiedRoles { get; set; }

		// Token: 0x17005C8C RID: 23692
		// (get) Token: 0x0601327C RID: 78460 RVA: 0x0075DF79 File Offset: 0x0075C179
		// (set) Token: 0x0601327D RID: 78461 RVA: 0x0075DF81 File Offset: 0x0075C181
		[ClientCallableProperty(SetProperty = false)]
		internal IDictionary<string, string> GroupsList { get; set; }

		// Token: 0x17005C8D RID: 23693
		// (get) Token: 0x0601327E RID: 78462 RVA: 0x0075DF8A File Offset: 0x0075C18A
		// (set) Token: 0x0601327F RID: 78463 RVA: 0x0075DF92 File Offset: 0x0075C192
		[ClientCallableProperty(SetProperty = false)]
		internal IDictionary<string, string> Roles { get; set; }

		// Token: 0x17005C8E RID: 23694
		// (get) Token: 0x06013280 RID: 78464 RVA: 0x0075DF9B File Offset: 0x0075C19B
		// (set) Token: 0x06013281 RID: 78465 RVA: 0x0075DFA3 File Offset: 0x0075C1A3
		[ClientCallableProperty(SetProperty = false)]
		internal SharePointSharingSettings SharePointSettings { get; set; }

		// Token: 0x17005C8F RID: 23695
		// (get) Token: 0x06013282 RID: 78466 RVA: 0x0075DFAC File Offset: 0x0075C1AC
		// (set) Token: 0x06013283 RID: 78467 RVA: 0x0075DFB4 File Offset: 0x0075C1B4
		[ClientCallableProperty(SetProperty = false)]
		internal bool IsUserSiteAdmin { get; set; }

		// Token: 0x17005C90 RID: 23696
		// (get) Token: 0x06013284 RID: 78468 RVA: 0x0075DFBD File Offset: 0x0075C1BD
		// (set) Token: 0x06013285 RID: 78469 RVA: 0x0075DFC5 File Offset: 0x0075C1C5
		[ClientCallableProperty(SetProperty = false)]
		internal int RequiredAnonymousLinkExpirationInDays { get; set; }

		// Token: 0x0400C859 RID: 51289
		internal List<SharingPermissionInformation> PermissionInformationCollection;
	}
}
