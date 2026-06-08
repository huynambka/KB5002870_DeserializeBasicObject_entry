using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Session;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E9D RID: 7837
	internal class SPShare
	{
		// Token: 0x17005DDA RID: 24026
		// (get) Token: 0x060135A4 RID: 79268 RVA: 0x00770525 File Offset: 0x0076E725
		private SPSharingStorage SharingStorage
		{
			get
			{
				if (this.m_sharingStorage == null)
				{
					this.m_sharingStorage = ((this.m_sharingManager != null) ? this.m_sharingManager.SharingStorage : new SPSharingStorage(null));
				}
				return this.m_sharingStorage;
			}
		}

		// Token: 0x17005DDB RID: 24027
		// (get) Token: 0x060135A5 RID: 79269 RVA: 0x00770556 File Offset: 0x0076E756
		private Dictionary<int, SPUser> UserCache
		{
			get
			{
				if (this.m_userCache == null)
				{
					this.m_userCache = ((this.m_sharingManager != null) ? this.m_sharingManager.UserCache : new Dictionary<int, SPUser>());
				}
				return this.m_userCache;
			}
		}

		// Token: 0x17005DDC RID: 24028
		// (get) Token: 0x060135A6 RID: 79270 RVA: 0x00770588 File Offset: 0x0076E788
		internal SPShareFlags StoredFlagsValue
		{
			get
			{
				SPShareFlags? unDirtiedFlagsValue = this.m_unDirtiedFlagsValue;
				if (unDirtiedFlagsValue == null)
				{
					return this.m_flags;
				}
				return unDirtiedFlagsValue.GetValueOrDefault();
			}
		}

		// Token: 0x17005DDD RID: 24029
		// (get) Token: 0x060135A7 RID: 79271 RVA: 0x007705B4 File Offset: 0x0076E7B4
		internal int StoredSharingGroupIdValue
		{
			get
			{
				int? unDirtiedSharingGroupIdValue = this.m_unDirtiedSharingGroupIdValue;
				if (unDirtiedSharingGroupIdValue == null)
				{
					return this.m_sharingGroupId;
				}
				return unDirtiedSharingGroupIdValue.GetValueOrDefault();
			}
		}

		// Token: 0x17005DDE RID: 24030
		// (get) Token: 0x060135A8 RID: 79272 RVA: 0x007705E0 File Offset: 0x0076E7E0
		internal int StoredSharingGroupRoleDefinitionIdValue
		{
			get
			{
				int? unDirtiedSharingGroupRoleDefinitionIdValue = this.m_unDirtiedSharingGroupRoleDefinitionIdValue;
				if (unDirtiedSharingGroupRoleDefinitionIdValue == null)
				{
					return this.m_sharingGroupRoleDefinitionId;
				}
				return unDirtiedSharingGroupRoleDefinitionIdValue.GetValueOrDefault();
			}
		}

		// Token: 0x17005DDF RID: 24031
		// (get) Token: 0x060135A9 RID: 79273 RVA: 0x0077060C File Offset: 0x0076E80C
		internal int StoredSharingGuestPrincipalIdValue
		{
			get
			{
				int? unDirtiedSharingGuestPrincipalIdValue = this.m_unDirtiedSharingGuestPrincipalIdValue;
				if (unDirtiedSharingGuestPrincipalIdValue == null)
				{
					return this.GuestPrincipalId;
				}
				return unDirtiedSharingGuestPrincipalIdValue.GetValueOrDefault();
			}
		}

		// Token: 0x17005DE0 RID: 24032
		// (get) Token: 0x060135AA RID: 79274 RVA: 0x00770638 File Offset: 0x0076E838
		internal int StoredSharingGuestPrincipalRoleDefinitionIdValue
		{
			get
			{
				int? unDirtiedSharingGuestPrincipalRoleDefinitionIdValue = this.m_unDirtiedSharingGuestPrincipalRoleDefinitionIdValue;
				if (unDirtiedSharingGuestPrincipalRoleDefinitionIdValue == null)
				{
					return this.GuestPrincipalRoleDefinitionId;
				}
				return unDirtiedSharingGuestPrincipalRoleDefinitionIdValue.GetValueOrDefault();
			}
		}

		// Token: 0x17005DE1 RID: 24033
		// (get) Token: 0x060135AB RID: 79275 RVA: 0x00770663 File Offset: 0x0076E863
		public Guid Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17005DE2 RID: 24034
		// (get) Token: 0x060135AC RID: 79276 RVA: 0x0077066B File Offset: 0x0076E86B
		public string AuthKey
		{
			get
			{
				return this.m_authKey;
			}
		}

		// Token: 0x17005DE3 RID: 24035
		// (get) Token: 0x060135AD RID: 79277 RVA: 0x00770673 File Offset: 0x0076E873
		public SPSite Site
		{
			get
			{
				if (this.Web != null)
				{
					return this.Web.Site;
				}
				return null;
			}
		}

		// Token: 0x17005DE4 RID: 24036
		// (get) Token: 0x060135AE RID: 79278 RVA: 0x0077068A File Offset: 0x0076E88A
		public SPWeb Web
		{
			get
			{
				if (this.m_sharedObjectWeb == null && this.m_sharedObject != null)
				{
					this.m_sharedObjectWeb = this.m_sharedObject.Web;
				}
				return this.m_sharedObjectWeb;
			}
		}

		// Token: 0x17005DE5 RID: 24037
		// (get) Token: 0x060135AF RID: 79279 RVA: 0x007706B3 File Offset: 0x0076E8B3
		public SPList List
		{
			get
			{
				if (this.SharedObject.Item != null)
				{
					return this.SharedObject.Item.ParentList;
				}
				return null;
			}
		}

		// Token: 0x17005DE6 RID: 24038
		// (get) Token: 0x060135B0 RID: 79280 RVA: 0x007706D4 File Offset: 0x0076E8D4
		public Guid ShareableObjectUniqueId
		{
			get
			{
				return this.m_sharedObjectUniqueId;
			}
		}

		// Token: 0x17005DE7 RID: 24039
		// (get) Token: 0x060135B1 RID: 79281 RVA: 0x007706DC File Offset: 0x0076E8DC
		public SPSharedObjectType SharedObjectType
		{
			get
			{
				return this.m_sharedObjectType;
			}
		}

		// Token: 0x17005DE8 RID: 24040
		// (get) Token: 0x060135B2 RID: 79282 RVA: 0x007706E4 File Offset: 0x0076E8E4
		public ISPShareableByLinkObject SharedObject
		{
			get
			{
				if (this.m_sharedObject == null)
				{
					if (this.m_sharedObjectType == SPSharedObjectType.Unknown)
					{
						SPFile file = this.Web.GetFile(this.m_sharedObjectUniqueId);
						if (file.Exists)
						{
							this.m_sharedObject = file;
						}
						else
						{
							SPFolder folder = this.Web.GetFolder(this.m_sharedObjectUniqueId);
							if (folder.Exists)
							{
								this.m_sharedObject = folder;
							}
						}
					}
					else
					{
						switch (this.m_sharedObjectType)
						{
						case SPSharedObjectType.File:
						{
							SPFile file2 = this.Web.GetFile(this.m_sharedObjectUniqueId);
							if (file2.Exists)
							{
								this.m_sharedObject = file2;
							}
							break;
						}
						case SPSharedObjectType.Folder:
						{
							SPFolder folder2 = this.Web.GetFolder(this.m_sharedObjectUniqueId);
							if (folder2.Exists)
							{
								this.m_sharedObject = folder2;
							}
							break;
						}
						}
					}
				}
				if (this.m_sharedObject == null)
				{
					ULS.SendTraceTag(19522973U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Shared object could not be resolved. It is possible this share represents a object that no longer exists and should be removed.");
				}
				return this.m_sharedObject;
			}
		}

		// Token: 0x17005DE9 RID: 24041
		// (get) Token: 0x060135B3 RID: 79283 RVA: 0x007707D0 File Offset: 0x0076E9D0
		public SharingLinkKind ShareKind
		{
			get
			{
				return this.m_shareKind;
			}
		}

		// Token: 0x17005DEA RID: 24042
		// (get) Token: 0x060135B4 RID: 79284 RVA: 0x007707D8 File Offset: 0x0076E9D8
		internal int SharingGroupId
		{
			get
			{
				return this.m_sharingGroupId;
			}
		}

		// Token: 0x17005DEB RID: 24043
		// (get) Token: 0x060135B5 RID: 79285 RVA: 0x007707E0 File Offset: 0x0076E9E0
		// (set) Token: 0x060135B6 RID: 79286 RVA: 0x0077084C File Offset: 0x0076EA4C
		public SPGroup SharingGroup
		{
			get
			{
				if (this.m_sharingGroup == null)
				{
					if (!this.m_isDeleted)
					{
						this.m_sharingGroup = SPSharingGroupProvider.EnsureSharingGroup(this, null);
					}
					if (this.m_sharingGroupId == 0)
					{
						this.m_unDirtiedSharingGroupIdValue = new int?(this.m_sharingGroupId);
						this.storedSinceModified = false;
					}
					if (this.m_sharingGroup != null)
					{
						this.m_sharingGroupId = this.m_sharingGroup.ID;
					}
				}
				return this.m_sharingGroup;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.m_sharingGroup != null && !this.NoGroupLifecyleManagement && this.m_sharingGroupId != value.ID)
				{
					throw new ArgumentException("Cannot change group on shares that self manage group lifecycle", "value");
				}
				if (this.m_sharingGroupId != value.ID)
				{
					this.m_unDirtiedSharingGroupIdValue = new int?(this.m_sharingGroupId);
					this.storedSinceModified = false;
					this.m_sharingGroup = value;
					this.m_sharingGroupId = value.ID;
				}
			}
		}

		// Token: 0x17005DEC RID: 24044
		// (get) Token: 0x060135B7 RID: 79287 RVA: 0x007708CE File Offset: 0x0076EACE
		internal int SharingGroupRoleDefinitionId
		{
			get
			{
				return this.m_sharingGroupRoleDefinitionId;
			}
		}

		// Token: 0x17005DED RID: 24045
		// (get) Token: 0x060135B8 RID: 79288 RVA: 0x007708D6 File Offset: 0x0076EAD6
		// (set) Token: 0x060135B9 RID: 79289 RVA: 0x00770904 File Offset: 0x0076EB04
		public SPRoleDefinition SharingGroupRoleDefinition
		{
			get
			{
				if (this.m_sharingGroupRoleDefinition == null)
				{
					this.m_sharingGroupRoleDefinition = this.Web.RoleDefinitions.GetById(this.m_sharingGroupRoleDefinitionId);
				}
				return this.m_sharingGroupRoleDefinition;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.m_shareKind != SharingLinkKind.Flexible && this.m_shareKind != SharingLinkKind.Direct && this.m_sharingGroupRoleDefinitionId != value.Id)
				{
					throw new ArgumentException("Cannot change roles on legacy shares", "value");
				}
				if (this.m_sharingGroupRoleDefinitionId != value.Id)
				{
					if (this.m_unDirtiedSharingGroupRoleDefinitionIdValue == null)
					{
						this.m_unDirtiedSharingGroupRoleDefinitionIdValue = new int?(this.m_sharingGroupRoleDefinitionId);
					}
					if (this.m_unDirtiedSharingGuestPrincipalRoleDefinitionIdValue == null)
					{
						this.m_unDirtiedSharingGuestPrincipalRoleDefinitionIdValue = new int?(this.GuestPrincipalRoleDefinitionId);
					}
					this.storedSinceModified = false;
					this.m_sharingGroupRoleDefinition = value;
					this.m_sharingGroupRoleDefinitionId = value.Id;
					this.m_guestPrincipalRoleDefinition = null;
					this.m_guestPrincipalRoleDefinitionId = 0;
				}
			}
		}

		// Token: 0x17005DEE RID: 24046
		// (get) Token: 0x060135BA RID: 79290 RVA: 0x007709C1 File Offset: 0x0076EBC1
		internal int GuestPrincipalId
		{
			get
			{
				if (this.m_guestPrincipal == null)
				{
					this.m_guestPrincipal = SPLinkClaimPrincipalProvider.GetLinkClaim(this, null);
					this.m_guestPrincipalId = ((this.m_guestPrincipal != null) ? this.m_guestPrincipal.ID : 0);
				}
				return this.m_guestPrincipalId;
			}
		}

		// Token: 0x17005DEF RID: 24047
		// (get) Token: 0x060135BB RID: 79291 RVA: 0x007709FA File Offset: 0x0076EBFA
		// (set) Token: 0x060135BC RID: 79292 RVA: 0x00770A33 File Offset: 0x0076EC33
		public SPPrincipal GuestPrincipal
		{
			get
			{
				if (this.m_guestPrincipal == null)
				{
					this.m_guestPrincipal = SPLinkClaimPrincipalProvider.GetLinkClaim(this, null);
					this.m_guestPrincipalId = ((this.m_guestPrincipal != null) ? this.m_guestPrincipal.ID : 0);
				}
				return this.m_guestPrincipal;
			}
			internal set
			{
				if (this.m_guestPrincipal != null && this.m_hasLinkClaim)
				{
					throw new ArgumentException("Cannot change guest principal once set to an actual link claim principal", "value");
				}
				if (value != null)
				{
					this.m_guestPrincipal = value;
					this.m_guestPrincipalId = value.ID;
				}
			}
		}

		// Token: 0x17005DF0 RID: 24048
		// (get) Token: 0x060135BD RID: 79293 RVA: 0x00770A6B File Offset: 0x0076EC6B
		internal bool HasLinkClaim
		{
			get
			{
				return this.m_hasLinkClaim;
			}
		}

		// Token: 0x17005DF1 RID: 24049
		// (get) Token: 0x060135BE RID: 79294 RVA: 0x00770A73 File Offset: 0x0076EC73
		public List<Invitee> Invitees
		{
			get
			{
				if (this.m_invitees == null)
				{
					this.m_invitees = new List<Invitee>();
				}
				return this.m_invitees;
			}
		}

		// Token: 0x17005DF2 RID: 24050
		// (get) Token: 0x060135BF RID: 79295 RVA: 0x00770AB1 File Offset: 0x0076ECB1
		internal bool HasExternalGuestInvitees
		{
			get
			{
				if (this.Invitees.Count > 0)
				{
					return this.Invitees.Any<Invitee>((Invitee invitee) => invitee.Type == InviteeType.EmailInvitee || (invitee.Type == InviteeType.UserInvitee && ((UserInvitee)invitee).IsShareByEmailGuest));
				}
				return false;
			}
		}

		// Token: 0x17005DF3 RID: 24051
		// (get) Token: 0x060135C0 RID: 79296 RVA: 0x00770B11 File Offset: 0x0076ED11
		internal bool HasOnlyExternalGuestInvitees
		{
			get
			{
				if (this.Invitees.Count > 0)
				{
					return !this.Invitees.Any<Invitee>((Invitee invitee) => invitee.Type == InviteeType.GroupInvitee || (invitee.Type == InviteeType.UserInvitee && !((UserInvitee)invitee).IsShareByEmailGuest));
				}
				return false;
			}
		}

		// Token: 0x17005DF4 RID: 24052
		// (get) Token: 0x060135C1 RID: 79297 RVA: 0x00770B64 File Offset: 0x0076ED64
		internal bool HasOnlyGroupInvitees
		{
			get
			{
				if (this.Invitees.Count > 0)
				{
					return !this.Invitees.Any<Invitee>((Invitee invitee) => invitee.Type == InviteeType.EmailInvitee || invitee.Type == InviteeType.UserInvitee);
				}
				return false;
			}
		}

		// Token: 0x17005DF5 RID: 24053
		// (get) Token: 0x060135C2 RID: 79298 RVA: 0x00770BA1 File Offset: 0x0076EDA1
		public List<int> PriorAssociatedUsers
		{
			get
			{
				if (this.m_priorAssociatedUsers == null)
				{
					this.m_priorAssociatedUsers = new List<int>();
				}
				return this.m_priorAssociatedUsers;
			}
		}

		// Token: 0x17005DF6 RID: 24054
		// (get) Token: 0x060135C3 RID: 79299 RVA: 0x00770BBC File Offset: 0x0076EDBC
		public bool RequiresPassword
		{
			get
			{
				return !string.IsNullOrEmpty(this.m_passwordHash);
			}
		}

		// Token: 0x17005DF7 RID: 24055
		// (get) Token: 0x060135C4 RID: 79300 RVA: 0x00770BCC File Offset: 0x0076EDCC
		internal string PasswordHash
		{
			get
			{
				return this.m_passwordHash;
			}
		}

		// Token: 0x17005DF8 RID: 24056
		// (get) Token: 0x060135C5 RID: 79301 RVA: 0x00770BD4 File Offset: 0x0076EDD4
		public DateTime? PasswordLastChanged
		{
			get
			{
				return this.m_passwordLastChanged;
			}
		}

		// Token: 0x17005DF9 RID: 24057
		// (get) Token: 0x060135C6 RID: 79302 RVA: 0x00770BDC File Offset: 0x0076EDDC
		internal int PasswordLastChangedById
		{
			get
			{
				return this.m_passwordLastChangedById;
			}
		}

		// Token: 0x17005DFA RID: 24058
		// (get) Token: 0x060135C7 RID: 79303 RVA: 0x00770BE4 File Offset: 0x0076EDE4
		public SPUser PasswordLastChangedBy
		{
			get
			{
				SPUser spuser = null;
				if (!this.reducePrincipalLookupsKillswitchActive)
				{
					if (this.m_passwordLastChangedById > 0)
					{
						this.TryGetShareUserWithCache(this.m_passwordLastChangedById, out spuser);
					}
					return spuser;
				}
				if (this.m_passwordLastChangedById <= 0)
				{
					return null;
				}
				return this.Web.SiteUsers.GetByIDNoThrow(this.m_passwordLastChangedById);
			}
		}

		// Token: 0x17005DFB RID: 24059
		// (get) Token: 0x060135C8 RID: 79304 RVA: 0x00770C36 File Offset: 0x0076EE36
		public Role GuestPrincipalSharingRole
		{
			get
			{
				return SPLinkClaimPrincipalProvider.GetRoleForLinkClaim(this);
			}
		}

		// Token: 0x17005DFC RID: 24060
		// (get) Token: 0x060135C9 RID: 79305 RVA: 0x00770C3E File Offset: 0x0076EE3E
		internal int GuestPrincipalRoleDefinitionId
		{
			get
			{
				if (this.m_guestPrincipalRoleDefinition == null && this.GuestPrincipal != null)
				{
					this.m_guestPrincipalRoleDefinition = SPLinkClaimPrincipalProvider.GetRoleDefinitionForLinkClaim(this);
					if (this.m_guestPrincipalRoleDefinition != null)
					{
						this.m_guestPrincipalRoleDefinitionId = this.m_guestPrincipalRoleDefinition.Id;
					}
				}
				return this.m_guestPrincipalRoleDefinitionId;
			}
		}

		// Token: 0x17005DFD RID: 24061
		// (get) Token: 0x060135CA RID: 79306 RVA: 0x00770C7B File Offset: 0x0076EE7B
		public SPRoleDefinition GuestPrincipalRoleDefinition
		{
			get
			{
				if (this.m_guestPrincipalRoleDefinition == null && this.GuestPrincipal != null)
				{
					this.m_guestPrincipalRoleDefinition = SPLinkClaimPrincipalProvider.GetRoleDefinitionForLinkClaim(this);
					if (this.m_guestPrincipalRoleDefinition != null)
					{
						this.m_guestPrincipalRoleDefinitionId = this.m_guestPrincipalRoleDefinition.Id;
					}
				}
				return this.m_guestPrincipalRoleDefinition;
			}
		}

		// Token: 0x17005DFE RID: 24062
		// (get) Token: 0x060135CB RID: 79307 RVA: 0x00770CB8 File Offset: 0x0076EEB8
		internal int CreatedById
		{
			get
			{
				return this.m_createdById;
			}
		}

		// Token: 0x17005DFF RID: 24063
		// (get) Token: 0x060135CC RID: 79308 RVA: 0x00770CC0 File Offset: 0x0076EEC0
		public SPUser CreatedBy
		{
			get
			{
				SPUser spuser = null;
				if (!this.reducePrincipalLookupsKillswitchActive)
				{
					if (this.m_createdById > 0)
					{
						this.TryGetShareUserWithCache(this.m_createdById, out spuser);
					}
					return spuser;
				}
				if (this.m_createdById <= 0)
				{
					return null;
				}
				return this.Web.SiteUsers.GetByIDNoThrow(this.m_createdById);
			}
		}

		// Token: 0x17005E00 RID: 24064
		// (get) Token: 0x060135CD RID: 79309 RVA: 0x00770D12 File Offset: 0x0076EF12
		internal int LastModifiedById
		{
			get
			{
				return this.m_lastModifiedById;
			}
		}

		// Token: 0x17005E01 RID: 24065
		// (get) Token: 0x060135CE RID: 79310 RVA: 0x00770D1C File Offset: 0x0076EF1C
		public SPUser LastModifiedBy
		{
			get
			{
				SPUser spuser = null;
				if (!this.reducePrincipalLookupsKillswitchActive)
				{
					if (this.m_lastModifiedById > 0)
					{
						this.TryGetShareUserWithCache(this.m_lastModifiedById, out spuser);
					}
					return spuser;
				}
				if (this.m_lastModifiedById <= 0)
				{
					return null;
				}
				return this.Web.SiteUsers.GetByIDNoThrow(this.m_lastModifiedById);
			}
		}

		// Token: 0x17005E02 RID: 24066
		// (get) Token: 0x060135CF RID: 79311 RVA: 0x00770D6E File Offset: 0x0076EF6E
		public DateTime? CreatedDate
		{
			get
			{
				return this.m_createdDate;
			}
		}

		// Token: 0x17005E03 RID: 24067
		// (get) Token: 0x060135D0 RID: 79312 RVA: 0x00770D76 File Offset: 0x0076EF76
		public DateTime? LastModifiedDate
		{
			get
			{
				return this.m_lastModifiedDate;
			}
		}

		// Token: 0x17005E04 RID: 24068
		// (get) Token: 0x060135D1 RID: 79313 RVA: 0x00770D80 File Offset: 0x0076EF80
		// (set) Token: 0x060135D2 RID: 79314 RVA: 0x00770DB0 File Offset: 0x0076EFB0
		public DateTime? ExpirationDateTime
		{
			get
			{
				if (this.ShareKind == SharingLinkKind.OrganizationEdit || this.ShareKind == SharingLinkKind.OrganizationView)
				{
					return null;
				}
				return this.m_expirationDateTime;
			}
			set
			{
				DateTime? dateTime = value;
				if (this.AllowAnonymous)
				{
					SPShareByLinkHelper.EnsureAnonymousLinkExpiration(this.Site.SiteSubscription, ref dateTime);
				}
				if (this.ShareKind == SharingLinkKind.OrganizationEdit || this.ShareKind == SharingLinkKind.OrganizationView)
				{
					dateTime = null;
				}
				if (this.m_expirationDateTime != dateTime)
				{
					this.m_expirationDateTime = dateTime;
					this.m_expirationModifiedDateTime = new DateTime?(DateTime.UtcNow);
					this.storedSinceModified = false;
				}
			}
		}

		// Token: 0x17005E05 RID: 24069
		// (get) Token: 0x060135D3 RID: 79315 RVA: 0x00770E4E File Offset: 0x0076F04E
		public DateTime? ExpirationModifiedDateTime
		{
			get
			{
				return this.m_expirationModifiedDateTime;
			}
		}

		// Token: 0x17005E06 RID: 24070
		// (get) Token: 0x060135D4 RID: 79316 RVA: 0x00770E56 File Offset: 0x0076F056
		public bool IsActive
		{
			get
			{
				return this.m_isActive;
			}
		}

		// Token: 0x17005E07 RID: 24071
		// (get) Token: 0x060135D5 RID: 79317 RVA: 0x00770E5E File Offset: 0x0076F05E
		public bool IsDeleted
		{
			get
			{
				return this.m_isDeleted;
			}
		}

		// Token: 0x17005E08 RID: 24072
		// (get) Token: 0x060135D6 RID: 79318 RVA: 0x00770E66 File Offset: 0x0076F066
		public bool IsDirty
		{
			get
			{
				return !this.storedSinceCreated || !this.storedSinceModified;
			}
		}

		// Token: 0x17005E09 RID: 24073
		// (get) Token: 0x060135D7 RID: 79319 RVA: 0x00770E7B File Offset: 0x0076F07B
		public bool ProvidesEditAccess
		{
			get
			{
				return this.ShareKind == SharingLinkKind.AnonymousEdit || this.ShareKind == SharingLinkKind.OrganizationEdit || (this.SharingGroupRoleDefinition.BasePermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems;
			}
		}

		// Token: 0x17005E0A RID: 24074
		// (get) Token: 0x060135D8 RID: 79320 RVA: 0x00770EA3 File Offset: 0x0076F0A3
		public bool ProvidesReviewAccess
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPShare.ProvidesReviewAccessKillSwitchId, "3/9/2018", "SPShare_ProvidesReviewAccessKillSwitch") && (this.SharingGroupRoleDefinition.BasePermissions & SPBasePermissions.ReviewListItems) == SPBasePermissions.ReviewListItems;
			}
		}

		// Token: 0x17005E0B RID: 24075
		// (get) Token: 0x060135D9 RID: 79321 RVA: 0x00770ED7 File Offset: 0x0076F0D7
		public SPShareFlags Flags
		{
			get
			{
				return this.m_flags;
			}
		}

		// Token: 0x17005E0C RID: 24076
		// (get) Token: 0x060135DA RID: 79322 RVA: 0x00770EDF File Offset: 0x0076F0DF
		// (set) Token: 0x060135DB RID: 79323 RVA: 0x00770EEC File Offset: 0x0076F0EC
		public bool AllowAnonymous
		{
			get
			{
				return this.GetFlagValue(SPShareFlags.AllowAnonymous);
			}
			set
			{
				if (this.m_unDirtiedSharingGuestPrincipalIdValue == null)
				{
					this.m_unDirtiedSharingGuestPrincipalIdValue = new int?(this.GuestPrincipalId);
				}
				if (this.m_unDirtiedSharingGuestPrincipalRoleDefinitionIdValue == null)
				{
					this.m_unDirtiedSharingGuestPrincipalRoleDefinitionIdValue = new int?(this.GuestPrincipalRoleDefinitionId);
				}
				this.UpdateFlagValue(SPShareFlags.AllowAnonymous, value);
			}
		}

		// Token: 0x17005E0D RID: 24077
		// (get) Token: 0x060135DC RID: 79324 RVA: 0x00770F3E File Offset: 0x0076F13E
		// (set) Token: 0x060135DD RID: 79325 RVA: 0x00770F48 File Offset: 0x0076F148
		public bool AllowExternalUsers
		{
			get
			{
				return this.GetFlagValue(SPShareFlags.AllowExternalUsers);
			}
			set
			{
				this.UpdateFlagValue(SPShareFlags.AllowExternalUsers, value);
			}
		}

		// Token: 0x17005E0E RID: 24078
		// (get) Token: 0x060135DE RID: 79326 RVA: 0x00770F53 File Offset: 0x0076F153
		// (set) Token: 0x060135DF RID: 79327 RVA: 0x00770F5D File Offset: 0x0076F15D
		public bool LinkGrantsShareMembership
		{
			get
			{
				return this.GetFlagValue(SPShareFlags.LinkGrantsShareMembership);
			}
			set
			{
				this.UpdateFlagValue(SPShareFlags.LinkGrantsShareMembership, value);
			}
		}

		// Token: 0x17005E0F RID: 24079
		// (get) Token: 0x060135E0 RID: 79328 RVA: 0x00770F68 File Offset: 0x0076F168
		// (set) Token: 0x060135E1 RID: 79329 RVA: 0x00770F72 File Offset: 0x0076F172
		public bool NoGroupLifecyleManagement
		{
			get
			{
				return this.GetFlagValue(SPShareFlags.NoGroupLifecyleManagement);
			}
			private set
			{
				this.UpdateFlagValue(SPShareFlags.NoGroupLifecyleManagement, value);
			}
		}

		// Token: 0x17005E10 RID: 24080
		// (get) Token: 0x060135E2 RID: 79330 RVA: 0x00770F7D File Offset: 0x0076F17D
		// (set) Token: 0x060135E3 RID: 79331 RVA: 0x00770F88 File Offset: 0x0076F188
		public bool RestrictShareMembership
		{
			get
			{
				return this.GetFlagValue(SPShareFlags.RestrictShareMembership);
			}
			set
			{
				this.UpdateFlagValue(SPShareFlags.RestrictShareMembership, value);
			}
		}

		// Token: 0x17005E11 RID: 24081
		// (get) Token: 0x060135E4 RID: 79332 RVA: 0x00770F94 File Offset: 0x0076F194
		// (set) Token: 0x060135E5 RID: 79333 RVA: 0x00770FA2 File Offset: 0x0076F1A2
		public bool RedirectToModernPreviewer
		{
			get
			{
				return this.GetFlagValue(SPShareFlags.RedirectToModernPreviewer);
			}
			set
			{
				this.UpdateFlagValue2(SPShareFlags.RedirectToModernPreviewer, value);
			}
		}

		// Token: 0x17005E12 RID: 24082
		// (get) Token: 0x060135E6 RID: 79334 RVA: 0x00770FB1 File Offset: 0x0076F1B1
		// (set) Token: 0x060135E7 RID: 79335 RVA: 0x00770FBF File Offset: 0x0076F1BF
		public bool NoACLPropagation
		{
			get
			{
				return this.GetFlagValue(SPShareFlags.NoACLPropagation);
			}
			set
			{
				this.UpdateFlagValue2(SPShareFlags.NoACLPropagation, value);
			}
		}

		// Token: 0x060135E8 RID: 79336 RVA: 0x00770FD0 File Offset: 0x0076F1D0
		public SPShare(SPSharingManager sharingManager, ISPShareableByLinkObject sharedObject, SPShareSettings settings)
		{
			if (sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
			{
				throw new ArgumentNullException("sharingManager");
			}
			if (sharedObject == null)
			{
				throw new ArgumentNullException("sharedObject");
			}
			if (settings == null)
			{
				throw new ArgumentNullException("settings");
			}
			this.m_sharingManager = sharingManager;
			SharingLinkKind shareKind = settings.ShareKind;
			SPGroup group = settings.Group;
			SPRoleDefinition roleDefinition = settings.RoleDefinition;
			DateTime? expirationDateTime = settings.ExpirationDateTime;
			string authKey = settings.AuthKey;
			bool hasLinkClaim = settings.HasLinkClaim;
			bool allowAnonymousAccess = settings.AllowAnonymousAccess;
			bool allowExternalUserAccess = settings.AllowExternalUserAccess;
			bool restrictShareMembership = settings.RestrictShareMembership;
			List<Invitee> invitees = settings.Invitees;
			bool preventACLPropagation = settings.PreventACLPropagation;
			this.m_id = Guid.NewGuid();
			this.m_shareKind = shareKind;
			this.m_sharedObjectType = SPSharingManager.GetObjectType(sharedObject);
			if (this.m_sharedObjectType == SPSharedObjectType.Unknown)
			{
				throw new ArgumentException("sharedObject is not a supported shareable by link type", "sharedObject");
			}
			this.m_sharedObjectUniqueId = sharedObject.UniqueId;
			this.m_sharedObject = sharedObject;
			if (group != null && (shareKind == SharingLinkKind.Flexible || shareKind == SharingLinkKind.Direct))
			{
				this.m_sharingGroup = group;
				this.m_sharingGroupId = group.ID;
				this.NoGroupLifecyleManagement = true;
			}
			if (roleDefinition == null && shareKind == SharingLinkKind.Flexible)
			{
				throw new ArgumentException("settings does not contain a valid role which is required for flexible shares", "settings");
			}
			if (roleDefinition != null && (shareKind == SharingLinkKind.Flexible || shareKind == SharingLinkKind.Direct))
			{
				this.m_sharingGroupRoleDefinition = roleDefinition;
				this.m_sharingGroupRoleDefinitionId = this.m_sharingGroupRoleDefinition.Id;
			}
			if (shareKind == SharingLinkKind.Flexible)
			{
				this.AllowExternalUsers = allowExternalUserAccess;
				this.NoACLPropagation = preventACLPropagation;
				if (SPKillSwitch.IsActivated(SPShare.CentralizeInviteeAdditionCodeKillswitchId, "2/18/2018", "Sharing_CentralizeInviteeAdditionCode") && invitees != null)
				{
					if (this.m_invitees == null)
					{
						this.m_invitees = new List<Invitee>();
					}
					InviteeTypeAndUniqueIdentifierComparer inviteeTypeAndUniqueIdentifierComparer = new InviteeTypeAndUniqueIdentifierComparer();
					using (List<Invitee>.Enumerator enumerator = invitees.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Invitee invitee = enumerator.Current;
							if (!this.m_invitees.Contains(invitee, inviteeTypeAndUniqueIdentifierComparer))
							{
								this.m_invitees.Add(invitee);
							}
						}
						goto IL_01F2;
					}
				}
				this.AddInviteesToList(invitees);
				IL_01F2:
				if (restrictShareMembership)
				{
					this.AllowAnonymous = false;
					this.RestrictShareMembership = true;
				}
				else
				{
					this.AllowAnonymous = allowAnonymousAccess;
					this.RestrictShareMembership = false;
				}
			}
			if (expirationDateTime != null && (shareKind == SharingLinkKind.AnonymousEdit || shareKind == SharingLinkKind.AnonymousView || shareKind == SharingLinkKind.Flexible))
			{
				this.m_expirationDateTime = expirationDateTime;
				this.m_expirationModifiedDateTime = new DateTime?(DateTime.UtcNow);
			}
			this.m_authKey = authKey;
			this.m_hasLinkClaim = hasLinkClaim;
			this.currentUser = settings.CurrentUser ?? ((SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null) ? SPContext.Current.Web.CurrentUser : null);
			int num = ((this.currentUser != null) ? this.currentUser.ID : 0);
			this.m_createdById = num;
			this.m_lastModifiedById = num;
			this.UpdateRolesAndFlags();
			if (!this.m_hasLinkClaim && this.AllowAnonymous && this.m_sharedObjectType == SPSharedObjectType.Folder && this.m_sharedObject.Item != null && !this.m_sharedObject.Item.ServerRedirected)
			{
				this.m_hasLinkClaim = true;
				this.storedSinceModified = false;
			}
			this.m_isActive = false;
			this.m_isDeleted = false;
		}

		// Token: 0x060135E9 RID: 79337 RVA: 0x00771308 File Offset: 0x0076F508
		internal SPShare(SPSharingManager sharingManager, ISPShareableByLinkObject sharedObject, Guid shareId, string authKey, SharingLinkKind shareKind, int createdById, int modifiedById, DateTime? createdDate, DateTime? lastModifiedDate, bool isActive, bool isDeleted, SPShareFlags flags, int sharingGroupId, int sharingGroupRoleDefinitionId, DateTime? expirationDate, DateTime? expirationModified, bool hasLinkClaim, string passwordHash, DateTime? passwordLastChanged, int passwordLastChangedById, List<Invitee> invitees, List<int> priorAssociatedUsers)
		{
			if (sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
			{
				throw new ArgumentNullException("sharingManager");
			}
			if (sharedObject == null)
			{
				throw new ArgumentNullException("sharedObject");
			}
			this.m_sharingManager = sharingManager;
			this.m_sharedObjectType = SPSharingManager.GetObjectType(sharedObject);
			this.m_sharedObjectUniqueId = sharedObject.UniqueId;
			this.m_sharedObject = sharedObject;
			this.m_sharedObjectWeb = sharedObject.Web;
			this.SetCommonValuesOnDeserialization(shareId, authKey, shareKind, createdById, modifiedById, createdDate, lastModifiedDate, isActive, isDeleted, flags, sharingGroupId, sharingGroupRoleDefinitionId, expirationDate, expirationModified, hasLinkClaim, passwordHash, passwordLastChanged, passwordLastChangedById, invitees, priorAssociatedUsers);
		}

		// Token: 0x060135EA RID: 79338 RVA: 0x007713B8 File Offset: 0x0076F5B8
		internal SPShare(SPSharingManager sharingManager, SPWeb web, Guid objectUniqueId, SPSharedObjectType objectType, Guid shareId, string authKey, SharingLinkKind shareKind, int createdById, int modifiedById, DateTime? createdDate, DateTime? lastModifiedDate, bool isActive, bool isDeleted, SPShareFlags flags, int sharingGroupId, int sharingGroupRoleDefinitionId, DateTime? expirationDate, DateTime? expirationModified, bool hasLinkClaim, string passwordHash, DateTime? passwordLastChanged, int passwordLastChangedById, List<Invitee> invitees, List<int> priorAssociatedUsers)
		{
			if (sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
			{
				throw new ArgumentNullException("sharingManager");
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.m_sharingManager = sharingManager;
			this.m_sharedObject = null;
			this.m_sharedObjectUniqueId = objectUniqueId;
			this.m_sharedObjectType = objectType;
			this.m_sharedObjectWeb = web;
			this.SetCommonValuesOnDeserialization(shareId, authKey, shareKind, createdById, modifiedById, createdDate, lastModifiedDate, isActive, isDeleted, flags, sharingGroupId, sharingGroupRoleDefinitionId, expirationDate, expirationModified, hasLinkClaim, passwordHash, passwordLastChanged, passwordLastChangedById, invitees, priorAssociatedUsers);
		}

		// Token: 0x060135EB RID: 79339 RVA: 0x0077145C File Offset: 0x0076F65C
		internal bool Delete(SPWeb systemWeb = null)
		{
			if (!this.m_isDeleted)
			{
				bool isActive = this.m_isActive;
				bool isDeleted = this.m_isDeleted;
				this.m_isActive = false;
				this.m_isDeleted = true;
				if (!this.Update(systemWeb))
				{
					this.m_isActive = isActive;
					this.m_isDeleted = isDeleted;
					return false;
				}
			}
			return true;
		}

		// Token: 0x060135EC RID: 79340 RVA: 0x007714A8 File Offset: 0x0076F6A8
		internal bool TryGetShareUserWithCache(int userId, out SPUser userToReturn)
		{
			userToReturn = null;
			if (userId > 0)
			{
				if (!this.UserCache.TryGetValue(userId, out userToReturn))
				{
					userToReturn = this.Web.SiteUsers.GetByIDNoThrow(userId);
					if (userToReturn != null)
					{
						this.UserCache.Add(userId, userToReturn);
					}
				}
				else
				{
					ULS.SendTraceTag(36574433U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "User lookup was reduced by cache hit UserId:{0}", new object[] { userId });
				}
			}
			return userToReturn != null;
		}

		// Token: 0x060135ED RID: 79341 RVA: 0x00771524 File Offset: 0x0076F724
		public bool Activate(SPWeb systemWeb = null)
		{
			if (this.m_isDeleted)
			{
				return false;
			}
			bool isActive = this.m_isActive;
			this.m_isActive = true;
			if (!this.Update(systemWeb))
			{
				this.m_isActive = isActive;
				return false;
			}
			return true;
		}

		// Token: 0x060135EE RID: 79342 RVA: 0x0077155C File Offset: 0x0076F75C
		public bool Deactivate(SPWeb systemWeb = null)
		{
			bool isActive = this.m_isActive;
			this.m_isActive = false;
			if (!this.Update(systemWeb))
			{
				this.m_isActive = isActive;
				return false;
			}
			return true;
		}

		// Token: 0x060135EF RID: 79343 RVA: 0x0077158C File Offset: 0x0076F78C
		public bool SetPassword(string password, SPWeb systemWeb)
		{
			int num = ((this.currentUser != null) ? this.currentUser.ID : ((SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null) ? SPContext.Current.Web.CurrentUser.ID : 0));
			if (string.IsNullOrEmpty(password))
			{
				if (this.m_passwordHash != null)
				{
					this.m_passwordHash = null;
					this.storedSinceModified = false;
					this.m_passwordLastChangedById = num;
					this.m_passwordLastChanged = new DateTime?(DateTime.UtcNow);
				}
			}
			else
			{
				byte[] array = this.m_id.ToByteArray();
				byte[] bytes = Encoding.UTF8.GetBytes(password);
				byte[] array2 = new byte[bytes.Length + array.Length];
				int num2 = 0;
				Array.Copy(array, 0, array2, num2, array.Length);
				num2 += array.Length;
				Array.Copy(bytes, 0, array2, num2, bytes.Length);
				string text = this.Web.GenerateHash(array2, SPShare.SharingPasswordHashType, DateTime.MaxValue);
				if (!SPUtility.CryptSafeEquals(this.m_passwordHash, text))
				{
					this.m_passwordHash = text;
					this.storedSinceModified = false;
					this.m_passwordLastChangedById = num;
					this.m_passwordLastChanged = new DateTime?(DateTime.UtcNow);
					this.InvalidateExistingLinkClaimAssociations();
					this.TransferCurrentGroupMembershipToPriorAssociations(systemWeb);
				}
			}
			return true;
		}

		// Token: 0x060135F0 RID: 79344 RVA: 0x007716CC File Offset: 0x0076F8CC
		private void InvalidateExistingLinkClaimAssociations()
		{
			if (this.m_hasLinkClaim)
			{
				SPSiteSessionStore spsiteSessionStore = new SPSiteSessionStore(this.Site);
				spsiteSessionStore.RemoveFromAllSessions(SiteSessionItemCategory.SharingLinkClaim, this.Id);
			}
		}

		// Token: 0x060135F1 RID: 79345 RVA: 0x007716FC File Offset: 0x0076F8FC
		private void TransferCurrentGroupMembershipToPriorAssociations(SPWeb systemWeb)
		{
			SPGroup spgroup = ((systemWeb != null) ? systemWeb.SiteGroups.GetByID(this.SharingGroup.ID) : this.SharingGroup);
			List<string> list = new List<string>();
			foreach (object obj in spgroup.Users)
			{
				SPUser spuser = (SPUser)obj;
				this.PriorAssociatedUsers.Add(spuser.ID);
				list.Add(spuser.LoginName);
			}
			spgroup.Users.RemoveCollection(list.ToArray());
		}

		// Token: 0x060135F2 RID: 79346 RVA: 0x007717CC File Offset: 0x0076F9CC
		internal void AddInviteesToList(List<Invitee> inviteesToAdd)
		{
			if (inviteesToAdd != null)
			{
				if (this.m_invitees == null)
				{
					this.m_invitees = new List<Invitee>();
				}
				InviteeTypeAndUniqueIdentifierComparer inviteeTypeAndUniqueIdentifierComparer = new InviteeTypeAndUniqueIdentifierComparer();
				foreach (Invitee invitee2 in inviteesToAdd)
				{
					if (!this.m_invitees.Contains(invitee2, inviteeTypeAndUniqueIdentifierComparer))
					{
						this.m_invitees.Add(invitee2);
					}
				}
				if (this.m_shareKind == SharingLinkKind.Flexible)
				{
					if (this.m_invitees.Any<Invitee>((Invitee invitee) => invitee.Type == InviteeType.EmailInvitee || (invitee.Type == InviteeType.UserInvitee && ((UserInvitee)invitee).IsShareByEmailGuest)))
					{
						this.AllowExternalUsers = true;
					}
				}
			}
		}

		// Token: 0x060135F3 RID: 79347 RVA: 0x00771888 File Offset: 0x0076FA88
		internal void RemoveInviteesFromListAndSharingGroupMemberships(SPWeb systemWeb, List<Invitee> inviteesToRemove, out List<Invitee> inviteesRemoved, out List<SPUser> usersRemovedFromGroup)
		{
			inviteesRemoved = new List<Invitee>();
			usersRemovedFromGroup = new List<SPUser>();
			SPGroup spgroup = ((systemWeb != null) ? systemWeb.SiteGroups.GetByID(this.SharingGroup.ID) : this.SharingGroup);
			List<string> list = new List<string>();
			if (spgroup != null)
			{
				foreach (Invitee invitee in inviteesToRemove)
				{
					SPUser userFromInvitee = this.GetUserFromInvitee(invitee);
					if (userFromInvitee != null)
					{
						try
						{
							if (spgroup.Users.GetByIDNoThrow(userFromInvitee.ID) != null)
							{
								list.Add(userFromInvitee.LoginName);
								usersRemovedFromGroup.Add(userFromInvitee);
							}
						}
						catch (Exception)
						{
						}
					}
				}
			}
			if (list.Count > 0)
			{
				spgroup.Users.RemoveCollection(list.ToArray());
			}
			foreach (Invitee invitee2 in inviteesToRemove)
			{
				if (this.Invitees != null && this.Invitees.Contains(invitee2))
				{
					inviteesRemoved.Add(invitee2);
					this.Invitees.Remove(invitee2);
				}
			}
		}

		// Token: 0x060135F4 RID: 79348 RVA: 0x007719D0 File Offset: 0x0076FBD0
		internal SPUser GetUserFromInvitee(Invitee invitee)
		{
			SPUser spuser = null;
			if (invitee == null)
			{
				return null;
			}
			switch (invitee.Type)
			{
			case InviteeType.UserInvitee:
				break;
			case InviteeType.GroupInvitee:
				goto IL_00B8;
			case InviteeType.EmailInvitee:
				try
				{
					spuser = this.Web.SiteUsers.GetByEmailCore(((EmailInvitee)invitee).EmailAddress, true);
					if (!this.reducePrincipalLookupsKillswitchActive && spuser != null && !this.UserCache.ContainsKey(spuser.ID))
					{
						this.UserCache.Add(spuser.ID, spuser);
					}
					return spuser;
				}
				catch (Exception)
				{
					return null;
				}
				break;
			default:
				return spuser;
			}
			try
			{
				int principalId = ((UserInvitee)invitee).PrincipalId;
				if (this.reducePrincipalLookupsKillswitchActive)
				{
					spuser = this.Web.SiteUsers.GetByIDNoThrow(principalId);
				}
				else if (principalId > 0)
				{
					this.TryGetShareUserWithCache(principalId, out spuser);
				}
				return spuser;
			}
			catch (Exception)
			{
				return null;
			}
			try
			{
				IL_00B8:
				int principalId2 = ((GroupInvitee)invitee).PrincipalId;
				if (this.reducePrincipalLookupsKillswitchActive)
				{
					spuser = this.Web.SiteUsers.GetByIDNoThrow(principalId2);
				}
				else if (principalId2 > 0)
				{
					this.TryGetShareUserWithCache(principalId2, out spuser);
				}
			}
			catch (Exception)
			{
				spuser = null;
			}
			return spuser;
		}

		// Token: 0x060135F5 RID: 79349 RVA: 0x00771AFC File Offset: 0x0076FCFC
		public bool ValidatePassword(string password)
		{
			if (string.IsNullOrEmpty(password))
			{
				return string.IsNullOrEmpty(this.m_passwordHash);
			}
			if (string.IsNullOrEmpty(this.m_passwordHash))
			{
				return false;
			}
			byte[] array = this.m_id.ToByteArray();
			byte[] bytes = Encoding.UTF8.GetBytes(password);
			byte[] array2 = new byte[bytes.Length + array.Length];
			int num = 0;
			Array.Copy(array, 0, array2, num, array.Length);
			num += array.Length;
			Array.Copy(bytes, 0, array2, num, bytes.Length);
			return this.Web.ValidateHash(this.m_passwordHash, array2, SPShare.SharingPasswordHashType, DateTime.MaxValue);
		}

		// Token: 0x060135F6 RID: 79350 RVA: 0x00771B94 File Offset: 0x0076FD94
		public bool Update(SPWeb systemWeb = null)
		{
			int num = ((this.currentUser != null) ? this.currentUser.ID : ((SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null) ? SPContext.Current.Web.CurrentUser.ID : 0));
			if (!this.m_hasLinkClaim && this.AllowAnonymous && this.m_sharedObjectType == SPSharedObjectType.Folder && this.m_sharedObject != null && this.m_sharedObject.Item != null && !this.m_sharedObject.Item.ServerRedirected)
			{
				this.m_hasLinkClaim = true;
				this.storedSinceModified = false;
			}
			bool flag;
			if (!this.storedSinceCreated)
			{
				if (this.m_createdById == 0)
				{
					this.m_createdById = num;
				}
				this.m_createdDate = new DateTime?(DateTime.UtcNow);
				if (this.m_lastModifiedById == 0)
				{
					this.m_lastModifiedById = num;
				}
				if (this.m_sharingGroup == null && this.m_isActive)
				{
					this.m_sharingGroup = SPSharingGroupProvider.EnsureSharingGroup(this, systemWeb);
					this.m_sharingGroupId = this.m_sharingGroup.ID;
				}
				this.m_lastModifiedDate = this.m_createdDate;
				if (string.IsNullOrEmpty(this.m_authKey) && this.m_isActive)
				{
					byte[] array = SPGuestSharingHandler.AcquireShareTokenAsBytes();
					this.m_authKey = SPShareTokenConverter.GetAuthKeyStringFromBytes(array);
				}
				if (this.m_isDeleted)
				{
					flag = this.m_shareKind == SharingLinkKind.Direct || this.m_shareKind == SharingLinkKind.Flexible || this.m_shareKind == SharingLinkKind.Uninitialized || this.SharingStorage.DeleteShare(this, systemWeb);
				}
				else
				{
					flag = this.SharingStorage.AddShare(this, systemWeb);
				}
				this.storedSinceCreated = flag;
			}
			else
			{
				if (string.IsNullOrEmpty(this.m_authKey) && this.m_isActive && !this.m_isDeleted)
				{
					byte[] array2 = SPGuestSharingHandler.AcquireShareTokenAsBytes();
					this.m_authKey = SPShareTokenConverter.GetAuthKeyStringFromBytes(array2);
				}
				this.m_lastModifiedById = num;
				this.m_lastModifiedDate = new DateTime?(DateTime.UtcNow);
				if (this.m_isDeleted)
				{
					flag = this.SharingStorage.DeleteShare(this, systemWeb);
				}
				else
				{
					flag = this.SharingStorage.UpdateShare(this, systemWeb);
				}
			}
			if (flag)
			{
				this.storedSinceModified = true;
				this.m_unDirtiedFlagsValue = null;
				this.m_unDirtiedSharingGroupIdValue = null;
				this.m_unDirtiedSharingGroupRoleDefinitionIdValue = null;
				this.m_unDirtiedSharingGuestPrincipalIdValue = null;
				this.m_unDirtiedSharingGuestPrincipalRoleDefinitionIdValue = null;
			}
			return flag;
		}

		// Token: 0x060135F7 RID: 79351 RVA: 0x00771DDC File Offset: 0x0076FFDC
		public SPPrincipal GetGuestPrincipalUsingSystemWeb(SPWeb systemWeb)
		{
			if (this.m_guestPrincipal == null)
			{
				this.m_guestPrincipal = SPLinkClaimPrincipalProvider.GetLinkClaim(this, systemWeb);
				this.m_guestPrincipalId = ((this.m_guestPrincipal != null) ? this.m_guestPrincipal.ID : 0);
			}
			return this.m_guestPrincipal;
		}

		// Token: 0x060135F8 RID: 79352 RVA: 0x00771E18 File Offset: 0x00770018
		public SPGroup GetSharingGroupUsingSystemWeb(SPWeb systemWeb)
		{
			if (this.m_sharingGroup == null)
			{
				if (!this.m_isDeleted)
				{
					this.m_sharingGroup = SPSharingGroupProvider.EnsureSharingGroup(this, systemWeb);
				}
				if (this.m_sharingGroupId == 0)
				{
					this.m_unDirtiedSharingGroupIdValue = new int?(this.m_sharingGroupId);
					this.storedSinceModified = false;
				}
				if (this.m_sharingGroup != null)
				{
					this.m_sharingGroupId = this.m_sharingGroup.ID;
				}
			}
			return this.m_sharingGroup;
		}

		// Token: 0x060135F9 RID: 79353 RVA: 0x00771E81 File Offset: 0x00770081
		private bool GetFlagValue(SPShareFlags flag)
		{
			return (this.m_flags & flag) == flag;
		}

		// Token: 0x060135FA RID: 79354 RVA: 0x00771E90 File Offset: 0x00770090
		private bool GetFlagValueFromShareFlags(SPShareFlags flag, SPShareFlags? flags)
		{
			return flags != null && (flags & flag) == flag;
		}

		// Token: 0x060135FB RID: 79355 RVA: 0x00771EE8 File Offset: 0x007700E8
		private void SetCommonValuesOnDeserialization(Guid shareId, string authKey, SharingLinkKind shareKind, int createdById, int modifiedById, DateTime? createdDate, DateTime? lastModifiedDate, bool isActive, bool isDeleted, SPShareFlags flags, int sharingGroupId, int sharingGroupRoleDefinitionId, DateTime? expirationDate, DateTime? expirationModified, bool hasLinkClaim, string passwordHash, DateTime? passwordHashLastChanged, int passwordHashLastChangedById, List<Invitee> invitees, List<int> priorAssociatedUsers)
		{
			this.m_id = shareId;
			this.m_shareKind = shareKind;
			this.m_authKey = authKey;
			this.m_createdById = createdById;
			this.m_createdDate = createdDate;
			this.m_lastModifiedById = modifiedById;
			this.m_lastModifiedDate = lastModifiedDate;
			this.m_isActive = isActive;
			this.m_isDeleted = isDeleted;
			this.m_flags = flags;
			this.m_sharingGroupId = sharingGroupId;
			this.m_sharingGroupRoleDefinitionId = sharingGroupRoleDefinitionId;
			this.m_expirationDateTime = expirationDate;
			this.m_expirationModifiedDateTime = expirationModified;
			this.m_hasLinkClaim = hasLinkClaim;
			this.m_passwordHash = passwordHash;
			this.m_passwordLastChanged = passwordHashLastChanged;
			this.m_passwordLastChangedById = passwordHashLastChangedById;
			this.m_invitees = invitees;
			this.m_priorAssociatedUsers = priorAssociatedUsers;
			this.UpdateRolesAndFlags();
			this.storedSinceCreated = true;
			this.storedSinceModified = true;
			if (!this.m_hasLinkClaim && this.AllowAnonymous && this.m_sharedObjectType == SPSharedObjectType.Folder && this.m_sharedObject != null && this.m_sharedObject.Item != null && !this.m_sharedObject.Item.ServerRedirected)
			{
				this.m_hasLinkClaim = true;
				this.storedSinceModified = false;
			}
			if ((shareKind == SharingLinkKind.OrganizationEdit || shareKind == SharingLinkKind.OrganizationView) && expirationDate != null)
			{
				this.m_expirationDateTime = null;
				this.m_expirationModifiedDateTime = new DateTime?(DateTime.UtcNow);
				this.storedSinceModified = false;
			}
		}

		// Token: 0x060135FC RID: 79356 RVA: 0x00772028 File Offset: 0x00770228
		private void UpdateFlagValue(SPShareFlags flag, bool state)
		{
			if (this.m_shareKind != SharingLinkKind.Flexible)
			{
				throw new ArgumentException(string.Format("Cannot update flags on {0} shares", this.m_shareKind.ToString()), "flag");
			}
			this.UpdateFlagValue2(flag, state);
		}

		// Token: 0x060135FD RID: 79357 RVA: 0x00772060 File Offset: 0x00770260
		private void UpdateFlagValue2(SPShareFlags flag, bool state)
		{
			if (this.GetFlagValue(flag) != state)
			{
				if (this.m_unDirtiedFlagsValue == null)
				{
					this.m_unDirtiedFlagsValue = new SPShareFlags?(this.m_flags);
				}
				this.storedSinceModified = false;
				this.m_flags = (state ? (this.m_flags | flag) : (this.m_flags & ~flag));
			}
		}

		// Token: 0x060135FE RID: 79358 RVA: 0x007720B8 File Offset: 0x007702B8
		private void UpdateRolesAndFlags()
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(this.Web);
				switch (this.m_shareKind)
				{
				case SharingLinkKind.Uninitialized:
					this.m_sharingGroupRoleDefinition = null;
					this.m_sharingGroupRoleDefinitionId = 0;
					break;
				case SharingLinkKind.Direct:
					this.UpdateFlagValue2(SPShareFlags.AllowAnonymous, false);
					this.UpdateFlagValue2(SPShareFlags.AllowExternalUsers, true);
					this.UpdateFlagValue2(SPShareFlags.NoGroupLifecyleManagement, false);
					this.UpdateFlagValue2(SPShareFlags.LinkGrantsShareMembership, false);
					this.m_sharingGroupRoleDefinition = null;
					this.m_sharingGroupRoleDefinitionId = 0;
					break;
				case SharingLinkKind.OrganizationView:
					this.UpdateFlagValue2(SPShareFlags.AllowAnonymous, false);
					this.UpdateFlagValue2(SPShareFlags.AllowExternalUsers, false);
					this.UpdateFlagValue2(SPShareFlags.NoGroupLifecyleManagement, false);
					this.UpdateFlagValue2(SPShareFlags.LinkGrantsShareMembership, true);
					this.m_sharingGroupRoleDefinition = standardRoleDefinitions.Reader;
					this.m_sharingGroupRoleDefinitionId = this.m_sharingGroupRoleDefinition.Id;
					break;
				case SharingLinkKind.OrganizationEdit:
					this.UpdateFlagValue2(SPShareFlags.AllowAnonymous, false);
					this.UpdateFlagValue2(SPShareFlags.AllowExternalUsers, false);
					this.UpdateFlagValue2(SPShareFlags.NoGroupLifecyleManagement, false);
					this.UpdateFlagValue2(SPShareFlags.LinkGrantsShareMembership, true);
					this.m_sharingGroupRoleDefinition = standardRoleDefinitions.Editor;
					this.m_sharingGroupRoleDefinitionId = this.m_sharingGroupRoleDefinition.Id;
					break;
				case SharingLinkKind.AnonymousView:
					this.UpdateFlagValue2(SPShareFlags.AllowAnonymous, true);
					this.UpdateFlagValue2(SPShareFlags.AllowExternalUsers, false);
					this.UpdateFlagValue2(SPShareFlags.NoGroupLifecyleManagement, false);
					this.UpdateFlagValue2(SPShareFlags.LinkGrantsShareMembership, true);
					this.m_sharingGroupRoleDefinition = standardRoleDefinitions.Reader;
					this.m_sharingGroupRoleDefinitionId = this.m_sharingGroupRoleDefinition.Id;
					break;
				case SharingLinkKind.AnonymousEdit:
					this.UpdateFlagValue2(SPShareFlags.AllowAnonymous, true);
					this.UpdateFlagValue2(SPShareFlags.AllowExternalUsers, false);
					this.UpdateFlagValue2(SPShareFlags.NoGroupLifecyleManagement, false);
					this.UpdateFlagValue2(SPShareFlags.LinkGrantsShareMembership, true);
					this.m_sharingGroupRoleDefinition = standardRoleDefinitions.Editor;
					this.m_sharingGroupRoleDefinitionId = this.m_sharingGroupRoleDefinition.Id;
					break;
				}
			}
		}

		// Token: 0x0400CA0C RID: 51724
		internal static readonly Guid ReducePrincipalLookupsKillswitchId = new Guid("3D02FF01-4769-4E59-AEF8-59F5E66A2F25");

		// Token: 0x0400CA0D RID: 51725
		private static readonly Guid CentralizeInviteeAdditionCodeKillswitchId = new Guid("BDEFC4C8-C092-4585-B17D-F86D69F2565A");

		// Token: 0x0400CA0E RID: 51726
		private static readonly Guid ProvidesReviewAccessKillSwitchId = new Guid("0F33A4EE-0BFE-47DA-A729-9B621A8E5992");

		// Token: 0x0400CA0F RID: 51727
		private static readonly Guid SharingPasswordHashType = new Guid("064BBC9C-AFDE-4739-BF3A-438E212492CC");

		// Token: 0x0400CA10 RID: 51728
		private bool storedSinceCreated;

		// Token: 0x0400CA11 RID: 51729
		private bool storedSinceModified;

		// Token: 0x0400CA12 RID: 51730
		private SPShareFlags? m_unDirtiedFlagsValue;

		// Token: 0x0400CA13 RID: 51731
		private int? m_unDirtiedSharingGroupIdValue;

		// Token: 0x0400CA14 RID: 51732
		private int? m_unDirtiedSharingGroupRoleDefinitionIdValue;

		// Token: 0x0400CA15 RID: 51733
		private int? m_unDirtiedSharingGuestPrincipalIdValue;

		// Token: 0x0400CA16 RID: 51734
		private int? m_unDirtiedSharingGuestPrincipalRoleDefinitionIdValue;

		// Token: 0x0400CA17 RID: 51735
		private SPWeb m_sharedObjectWeb;

		// Token: 0x0400CA18 RID: 51736
		private Guid m_id;

		// Token: 0x0400CA19 RID: 51737
		private Guid m_sharedObjectUniqueId;

		// Token: 0x0400CA1A RID: 51738
		private SPSharedObjectType m_sharedObjectType;

		// Token: 0x0400CA1B RID: 51739
		private ISPShareableByLinkObject m_sharedObject;

		// Token: 0x0400CA1C RID: 51740
		private SharingLinkKind m_shareKind;

		// Token: 0x0400CA1D RID: 51741
		private string m_authKey;

		// Token: 0x0400CA1E RID: 51742
		private int m_createdById;

		// Token: 0x0400CA1F RID: 51743
		private DateTime? m_createdDate;

		// Token: 0x0400CA20 RID: 51744
		private int m_lastModifiedById;

		// Token: 0x0400CA21 RID: 51745
		private DateTime? m_lastModifiedDate;

		// Token: 0x0400CA22 RID: 51746
		private SPShareFlags m_flags;

		// Token: 0x0400CA23 RID: 51747
		private int m_sharingGroupId;

		// Token: 0x0400CA24 RID: 51748
		private int m_sharingGroupRoleDefinitionId;

		// Token: 0x0400CA25 RID: 51749
		private int m_guestPrincipalId;

		// Token: 0x0400CA26 RID: 51750
		private int m_guestPrincipalRoleDefinitionId;

		// Token: 0x0400CA27 RID: 51751
		private SPGroup m_sharingGroup;

		// Token: 0x0400CA28 RID: 51752
		private SPRoleDefinition m_sharingGroupRoleDefinition;

		// Token: 0x0400CA29 RID: 51753
		private SPPrincipal m_guestPrincipal;

		// Token: 0x0400CA2A RID: 51754
		private SPRoleDefinition m_guestPrincipalRoleDefinition;

		// Token: 0x0400CA2B RID: 51755
		private bool m_hasLinkClaim;

		// Token: 0x0400CA2C RID: 51756
		private bool m_isActive;

		// Token: 0x0400CA2D RID: 51757
		private bool m_isDeleted;

		// Token: 0x0400CA2E RID: 51758
		private DateTime? m_expirationDateTime;

		// Token: 0x0400CA2F RID: 51759
		private DateTime? m_expirationModifiedDateTime;

		// Token: 0x0400CA30 RID: 51760
		private SPUser currentUser;

		// Token: 0x0400CA31 RID: 51761
		private string m_passwordHash;

		// Token: 0x0400CA32 RID: 51762
		private DateTime? m_passwordLastChanged;

		// Token: 0x0400CA33 RID: 51763
		private int m_passwordLastChangedById;

		// Token: 0x0400CA34 RID: 51764
		private List<Invitee> m_invitees;

		// Token: 0x0400CA35 RID: 51765
		private List<int> m_priorAssociatedUsers;

		// Token: 0x0400CA36 RID: 51766
		private SPSharingManager m_sharingManager;

		// Token: 0x0400CA37 RID: 51767
		private SPSharingStorage m_sharingStorage;

		// Token: 0x0400CA38 RID: 51768
		private bool reducePrincipalLookupsKillswitchActive = SPKillSwitch.IsActivated(SPShare.ReducePrincipalLookupsKillswitchId, "3/7/2018", "Sharing_ReducePrincipalLookups");

		// Token: 0x0400CA39 RID: 51769
		private Dictionary<int, SPUser> m_userCache;
	}
}
