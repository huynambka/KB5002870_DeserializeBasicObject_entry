using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Session;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

internal class SPShare
{
	internal static readonly Guid ReducePrincipalLookupsKillswitchId = new Guid("3D02FF01-4769-4E59-AEF8-59F5E66A2F25");

	private static readonly Guid CentralizeInviteeAdditionCodeKillswitchId = new Guid("BDEFC4C8-C092-4585-B17D-F86D69F2565A");

	private static readonly Guid ProvidesReviewAccessKillSwitchId = new Guid("0F33A4EE-0BFE-47DA-A729-9B621A8E5992");

	private static readonly Guid SharingPasswordHashType = new Guid("064BBC9C-AFDE-4739-BF3A-438E212492CC");

	private bool storedSinceCreated;

	private bool storedSinceModified;

	private SPShareFlags? m_unDirtiedFlagsValue;

	private int? m_unDirtiedSharingGroupIdValue;

	private int? m_unDirtiedSharingGroupRoleDefinitionIdValue;

	private int? m_unDirtiedSharingGuestPrincipalIdValue;

	private int? m_unDirtiedSharingGuestPrincipalRoleDefinitionIdValue;

	private SPWeb m_sharedObjectWeb;

	private Guid m_id;

	private Guid m_sharedObjectUniqueId;

	private SPSharedObjectType m_sharedObjectType;

	private ISPShareableByLinkObject m_sharedObject;

	private SharingLinkKind m_shareKind;

	private string m_authKey;

	private int m_createdById;

	private DateTime? m_createdDate;

	private int m_lastModifiedById;

	private DateTime? m_lastModifiedDate;

	private SPShareFlags m_flags;

	private int m_sharingGroupId;

	private int m_sharingGroupRoleDefinitionId;

	private int m_guestPrincipalId;

	private int m_guestPrincipalRoleDefinitionId;

	private SPGroup m_sharingGroup;

	private SPRoleDefinition m_sharingGroupRoleDefinition;

	private SPPrincipal m_guestPrincipal;

	private SPRoleDefinition m_guestPrincipalRoleDefinition;

	private bool m_hasLinkClaim;

	private bool m_isActive;

	private bool m_isDeleted;

	private DateTime? m_expirationDateTime;

	private DateTime? m_expirationModifiedDateTime;

	private SPUser currentUser;

	private string m_passwordHash;

	private DateTime? m_passwordLastChanged;

	private int m_passwordLastChangedById;

	private List<Invitee> m_invitees;

	private List<int> m_priorAssociatedUsers;

	private SPSharingManager m_sharingManager;

	private SPSharingStorage m_sharingStorage;

	private bool reducePrincipalLookupsKillswitchActive = SPKillSwitch.IsActivated(ReducePrincipalLookupsKillswitchId, "3/7/2018", "Sharing_ReducePrincipalLookups");

	private Dictionary<int, SPUser> m_userCache;

	private SPSharingStorage SharingStorage
	{
		get
		{
			if (m_sharingStorage == null)
			{
				m_sharingStorage = ((m_sharingManager != null) ? m_sharingManager.SharingStorage : new SPSharingStorage(null));
			}
			return m_sharingStorage;
		}
	}

	private Dictionary<int, SPUser> UserCache
	{
		get
		{
			if (m_userCache == null)
			{
				m_userCache = ((m_sharingManager != null) ? m_sharingManager.UserCache : new Dictionary<int, SPUser>());
			}
			return m_userCache;
		}
	}

	internal SPShareFlags StoredFlagsValue => m_unDirtiedFlagsValue ?? m_flags;

	internal int StoredSharingGroupIdValue => m_unDirtiedSharingGroupIdValue ?? m_sharingGroupId;

	internal int StoredSharingGroupRoleDefinitionIdValue => m_unDirtiedSharingGroupRoleDefinitionIdValue ?? m_sharingGroupRoleDefinitionId;

	internal int StoredSharingGuestPrincipalIdValue => m_unDirtiedSharingGuestPrincipalIdValue ?? GuestPrincipalId;

	internal int StoredSharingGuestPrincipalRoleDefinitionIdValue => m_unDirtiedSharingGuestPrincipalRoleDefinitionIdValue ?? GuestPrincipalRoleDefinitionId;

	public Guid Id => m_id;

	public string AuthKey => m_authKey;

	public SPSite Site
	{
		get
		{
			if (Web != null)
			{
				return Web.Site;
			}
			return null;
		}
	}

	public SPWeb Web
	{
		get
		{
			if (m_sharedObjectWeb == null && m_sharedObject != null)
			{
				m_sharedObjectWeb = m_sharedObject.Web;
			}
			return m_sharedObjectWeb;
		}
	}

	public SPList List
	{
		get
		{
			if (SharedObject.Item != null)
			{
				return SharedObject.Item.ParentList;
			}
			return null;
		}
	}

	public Guid ShareableObjectUniqueId => m_sharedObjectUniqueId;

	public SPSharedObjectType SharedObjectType => m_sharedObjectType;

	public ISPShareableByLinkObject SharedObject
	{
		get
		{
			if (m_sharedObject == null)
			{
				if (m_sharedObjectType == SPSharedObjectType.Unknown)
				{
					SPFile file = Web.GetFile(m_sharedObjectUniqueId);
					if (file.Exists)
					{
						m_sharedObject = file;
					}
					else
					{
						SPFolder folder = Web.GetFolder(m_sharedObjectUniqueId);
						if (folder.Exists)
						{
							m_sharedObject = folder;
						}
					}
				}
				else
				{
					switch (m_sharedObjectType)
					{
					case SPSharedObjectType.File:
					{
						SPFile file2 = Web.GetFile(m_sharedObjectUniqueId);
						if (file2.Exists)
						{
							m_sharedObject = file2;
						}
						break;
					}
					case SPSharedObjectType.Folder:
					{
						SPFolder folder2 = Web.GetFolder(m_sharedObjectUniqueId);
						if (folder2.Exists)
						{
							m_sharedObject = folder2;
						}
						break;
					}
					}
				}
			}
			if (m_sharedObject == null)
			{
				ULS.SendTraceTag(19522973u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Shared object could not be resolved. It is possible this share represents a object that no longer exists and should be removed.");
			}
			return m_sharedObject;
		}
	}

	public SharingLinkKind ShareKind => m_shareKind;

	internal int SharingGroupId => m_sharingGroupId;

	public SPGroup SharingGroup
	{
		get
		{
			if (m_sharingGroup == null)
			{
				if (!m_isDeleted)
				{
					m_sharingGroup = SPSharingGroupProvider.EnsureSharingGroup(this);
				}
				if (m_sharingGroupId == 0)
				{
					m_unDirtiedSharingGroupIdValue = m_sharingGroupId;
					storedSinceModified = false;
				}
				if (m_sharingGroup != null)
				{
					m_sharingGroupId = m_sharingGroup.ID;
				}
			}
			return m_sharingGroup;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (m_sharingGroup != null && !NoGroupLifecyleManagement && m_sharingGroupId != value.ID)
			{
				throw new ArgumentException("Cannot change group on shares that self manage group lifecycle", "value");
			}
			if (m_sharingGroupId != value.ID)
			{
				m_unDirtiedSharingGroupIdValue = m_sharingGroupId;
				storedSinceModified = false;
				m_sharingGroup = value;
				m_sharingGroupId = value.ID;
			}
		}
	}

	internal int SharingGroupRoleDefinitionId => m_sharingGroupRoleDefinitionId;

	public SPRoleDefinition SharingGroupRoleDefinition
	{
		get
		{
			if (m_sharingGroupRoleDefinition == null)
			{
				m_sharingGroupRoleDefinition = Web.RoleDefinitions.GetById(m_sharingGroupRoleDefinitionId);
			}
			return m_sharingGroupRoleDefinition;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (m_shareKind != SharingLinkKind.Flexible && m_shareKind != SharingLinkKind.Direct && m_sharingGroupRoleDefinitionId != value.Id)
			{
				throw new ArgumentException("Cannot change roles on legacy shares", "value");
			}
			if (m_sharingGroupRoleDefinitionId != value.Id)
			{
				if (!m_unDirtiedSharingGroupRoleDefinitionIdValue.HasValue)
				{
					m_unDirtiedSharingGroupRoleDefinitionIdValue = m_sharingGroupRoleDefinitionId;
				}
				if (!m_unDirtiedSharingGuestPrincipalRoleDefinitionIdValue.HasValue)
				{
					m_unDirtiedSharingGuestPrincipalRoleDefinitionIdValue = GuestPrincipalRoleDefinitionId;
				}
				storedSinceModified = false;
				m_sharingGroupRoleDefinition = value;
				m_sharingGroupRoleDefinitionId = value.Id;
				m_guestPrincipalRoleDefinition = null;
				m_guestPrincipalRoleDefinitionId = 0;
			}
		}
	}

	internal int GuestPrincipalId
	{
		get
		{
			if (m_guestPrincipal == null)
			{
				m_guestPrincipal = SPLinkClaimPrincipalProvider.GetLinkClaim(this);
				m_guestPrincipalId = ((m_guestPrincipal != null) ? m_guestPrincipal.ID : 0);
			}
			return m_guestPrincipalId;
		}
	}

	public SPPrincipal GuestPrincipal
	{
		get
		{
			if (m_guestPrincipal == null)
			{
				m_guestPrincipal = SPLinkClaimPrincipalProvider.GetLinkClaim(this);
				m_guestPrincipalId = ((m_guestPrincipal != null) ? m_guestPrincipal.ID : 0);
			}
			return m_guestPrincipal;
		}
		internal set
		{
			if (m_guestPrincipal != null && m_hasLinkClaim)
			{
				throw new ArgumentException("Cannot change guest principal once set to an actual link claim principal", "value");
			}
			if (value != null)
			{
				m_guestPrincipal = value;
				m_guestPrincipalId = value.ID;
			}
		}
	}

	internal bool HasLinkClaim => m_hasLinkClaim;

	public List<Invitee> Invitees
	{
		get
		{
			if (m_invitees == null)
			{
				m_invitees = new List<Invitee>();
			}
			return m_invitees;
		}
	}

	internal bool HasExternalGuestInvitees
	{
		get
		{
			if (Invitees.Count > 0)
			{
				return Invitees.Any((Invitee invitee) => invitee.Type == InviteeType.EmailInvitee || (invitee.Type == InviteeType.UserInvitee && ((UserInvitee)invitee).IsShareByEmailGuest));
			}
			return false;
		}
	}

	internal bool HasOnlyExternalGuestInvitees
	{
		get
		{
			if (Invitees.Count > 0)
			{
				return !Invitees.Any((Invitee invitee) => invitee.Type == InviteeType.GroupInvitee || (invitee.Type == InviteeType.UserInvitee && !((UserInvitee)invitee).IsShareByEmailGuest));
			}
			return false;
		}
	}

	internal bool HasOnlyGroupInvitees
	{
		get
		{
			if (Invitees.Count > 0)
			{
				return !Invitees.Any((Invitee invitee) => invitee.Type == InviteeType.EmailInvitee || invitee.Type == InviteeType.UserInvitee);
			}
			return false;
		}
	}

	public List<int> PriorAssociatedUsers
	{
		get
		{
			if (m_priorAssociatedUsers == null)
			{
				m_priorAssociatedUsers = new List<int>();
			}
			return m_priorAssociatedUsers;
		}
	}

	public bool RequiresPassword => !string.IsNullOrEmpty(m_passwordHash);

	internal string PasswordHash => m_passwordHash;

	public DateTime? PasswordLastChanged => m_passwordLastChanged;

	internal int PasswordLastChangedById => m_passwordLastChangedById;

	public SPUser PasswordLastChangedBy
	{
		get
		{
			SPUser userToReturn = null;
			if (reducePrincipalLookupsKillswitchActive)
			{
				if (m_passwordLastChangedById <= 0)
				{
					return null;
				}
				return Web.SiteUsers.GetByIDNoThrow(m_passwordLastChangedById);
			}
			if (m_passwordLastChangedById > 0)
			{
				TryGetShareUserWithCache(m_passwordLastChangedById, out userToReturn);
			}
			return userToReturn;
		}
	}

	public Role GuestPrincipalSharingRole => SPLinkClaimPrincipalProvider.GetRoleForLinkClaim(this);

	internal int GuestPrincipalRoleDefinitionId
	{
		get
		{
			if (m_guestPrincipalRoleDefinition == null && GuestPrincipal != null)
			{
				m_guestPrincipalRoleDefinition = SPLinkClaimPrincipalProvider.GetRoleDefinitionForLinkClaim(this);
				if (m_guestPrincipalRoleDefinition != null)
				{
					m_guestPrincipalRoleDefinitionId = m_guestPrincipalRoleDefinition.Id;
				}
			}
			return m_guestPrincipalRoleDefinitionId;
		}
	}

	public SPRoleDefinition GuestPrincipalRoleDefinition
	{
		get
		{
			if (m_guestPrincipalRoleDefinition == null && GuestPrincipal != null)
			{
				m_guestPrincipalRoleDefinition = SPLinkClaimPrincipalProvider.GetRoleDefinitionForLinkClaim(this);
				if (m_guestPrincipalRoleDefinition != null)
				{
					m_guestPrincipalRoleDefinitionId = m_guestPrincipalRoleDefinition.Id;
				}
			}
			return m_guestPrincipalRoleDefinition;
		}
	}

	internal int CreatedById => m_createdById;

	public SPUser CreatedBy
	{
		get
		{
			SPUser userToReturn = null;
			if (reducePrincipalLookupsKillswitchActive)
			{
				if (m_createdById <= 0)
				{
					return null;
				}
				return Web.SiteUsers.GetByIDNoThrow(m_createdById);
			}
			if (m_createdById > 0)
			{
				TryGetShareUserWithCache(m_createdById, out userToReturn);
			}
			return userToReturn;
		}
	}

	internal int LastModifiedById => m_lastModifiedById;

	public SPUser LastModifiedBy
	{
		get
		{
			SPUser userToReturn = null;
			if (reducePrincipalLookupsKillswitchActive)
			{
				if (m_lastModifiedById <= 0)
				{
					return null;
				}
				return Web.SiteUsers.GetByIDNoThrow(m_lastModifiedById);
			}
			if (m_lastModifiedById > 0)
			{
				TryGetShareUserWithCache(m_lastModifiedById, out userToReturn);
			}
			return userToReturn;
		}
	}

	public DateTime? CreatedDate => m_createdDate;

	public DateTime? LastModifiedDate => m_lastModifiedDate;

	public DateTime? ExpirationDateTime
	{
		get
		{
			if (ShareKind == SharingLinkKind.OrganizationEdit || ShareKind == SharingLinkKind.OrganizationView)
			{
				return null;
			}
			return m_expirationDateTime;
		}
		set
		{
			DateTime? expiration = value;
			if (AllowAnonymous)
			{
				SPShareByLinkHelper.EnsureAnonymousLinkExpiration(Site.SiteSubscription, ref expiration);
			}
			if (ShareKind == SharingLinkKind.OrganizationEdit || ShareKind == SharingLinkKind.OrganizationView)
			{
				expiration = null;
			}
			if (m_expirationDateTime != expiration)
			{
				m_expirationDateTime = expiration;
				m_expirationModifiedDateTime = DateTime.UtcNow;
				storedSinceModified = false;
			}
		}
	}

	public DateTime? ExpirationModifiedDateTime => m_expirationModifiedDateTime;

	public bool IsActive => m_isActive;

	public bool IsDeleted => m_isDeleted;

	public bool IsDirty
	{
		get
		{
			if (storedSinceCreated)
			{
				return !storedSinceModified;
			}
			return true;
		}
	}

	public bool ProvidesEditAccess
	{
		get
		{
			if (ShareKind != SharingLinkKind.AnonymousEdit && ShareKind != SharingLinkKind.OrganizationEdit)
			{
				return (SharingGroupRoleDefinition.BasePermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems;
			}
			return true;
		}
	}

	public bool ProvidesReviewAccess
	{
		get
		{
			if (!SPKillSwitch.IsActivated(ProvidesReviewAccessKillSwitchId, "3/9/2018", "SPShare_ProvidesReviewAccessKillSwitch"))
			{
				return (SharingGroupRoleDefinition.BasePermissions & SPBasePermissions.ReviewListItems) == SPBasePermissions.ReviewListItems;
			}
			return false;
		}
	}

	public SPShareFlags Flags => m_flags;

	public bool AllowAnonymous
	{
		get
		{
			return GetFlagValue(SPShareFlags.AllowAnonymous);
		}
		set
		{
			if (!m_unDirtiedSharingGuestPrincipalIdValue.HasValue)
			{
				m_unDirtiedSharingGuestPrincipalIdValue = GuestPrincipalId;
			}
			if (!m_unDirtiedSharingGuestPrincipalRoleDefinitionIdValue.HasValue)
			{
				m_unDirtiedSharingGuestPrincipalRoleDefinitionIdValue = GuestPrincipalRoleDefinitionId;
			}
			UpdateFlagValue(SPShareFlags.AllowAnonymous, value);
		}
	}

	public bool AllowExternalUsers
	{
		get
		{
			return GetFlagValue(SPShareFlags.AllowExternalUsers);
		}
		set
		{
			UpdateFlagValue(SPShareFlags.AllowExternalUsers, value);
		}
	}

	public bool LinkGrantsShareMembership
	{
		get
		{
			return GetFlagValue(SPShareFlags.LinkGrantsShareMembership);
		}
		set
		{
			UpdateFlagValue(SPShareFlags.LinkGrantsShareMembership, value);
		}
	}

	public bool NoGroupLifecyleManagement
	{
		get
		{
			return GetFlagValue(SPShareFlags.NoGroupLifecyleManagement);
		}
		private set
		{
			UpdateFlagValue(SPShareFlags.NoGroupLifecyleManagement, value);
		}
	}

	public bool RestrictShareMembership
	{
		get
		{
			return GetFlagValue(SPShareFlags.RestrictShareMembership);
		}
		set
		{
			UpdateFlagValue(SPShareFlags.RestrictShareMembership, value);
		}
	}

	public bool RedirectToModernPreviewer
	{
		get
		{
			return GetFlagValue(SPShareFlags.RedirectToModernPreviewer);
		}
		set
		{
			UpdateFlagValue2(SPShareFlags.RedirectToModernPreviewer, value);
		}
	}

	public bool NoACLPropagation
	{
		get
		{
			return GetFlagValue(SPShareFlags.NoACLPropagation);
		}
		set
		{
			UpdateFlagValue2(SPShareFlags.NoACLPropagation, value);
		}
	}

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
		m_sharingManager = sharingManager;
		SharingLinkKind shareKind = settings.ShareKind;
		SPGroup sPGroup = settings.Group;
		SPRoleDefinition roleDefinition = settings.RoleDefinition;
		DateTime? expirationDateTime = settings.ExpirationDateTime;
		string authKey = settings.AuthKey;
		bool hasLinkClaim = settings.HasLinkClaim;
		bool allowAnonymousAccess = settings.AllowAnonymousAccess;
		bool allowExternalUserAccess = settings.AllowExternalUserAccess;
		bool restrictShareMembership = settings.RestrictShareMembership;
		List<Invitee> invitees = settings.Invitees;
		bool preventACLPropagation = settings.PreventACLPropagation;
		m_id = Guid.NewGuid();
		m_shareKind = shareKind;
		m_sharedObjectType = SPSharingManager.GetObjectType(sharedObject);
		if (m_sharedObjectType == SPSharedObjectType.Unknown)
		{
			throw new ArgumentException("sharedObject is not a supported shareable by link type", "sharedObject");
		}
		m_sharedObjectUniqueId = sharedObject.UniqueId;
		m_sharedObject = sharedObject;
		if (sPGroup != null && (shareKind == SharingLinkKind.Flexible || shareKind == SharingLinkKind.Direct))
		{
			m_sharingGroup = sPGroup;
			m_sharingGroupId = sPGroup.ID;
			NoGroupLifecyleManagement = true;
		}
		if (roleDefinition == null && shareKind == SharingLinkKind.Flexible)
		{
			throw new ArgumentException("settings does not contain a valid role which is required for flexible shares", "settings");
		}
		if (roleDefinition != null && (shareKind == SharingLinkKind.Flexible || shareKind == SharingLinkKind.Direct))
		{
			m_sharingGroupRoleDefinition = roleDefinition;
			m_sharingGroupRoleDefinitionId = m_sharingGroupRoleDefinition.Id;
		}
		if (shareKind == SharingLinkKind.Flexible)
		{
			AllowExternalUsers = allowExternalUserAccess;
			NoACLPropagation = preventACLPropagation;
			if (SPKillSwitch.IsActivated(CentralizeInviteeAdditionCodeKillswitchId, "2/18/2018", "Sharing_CentralizeInviteeAdditionCode") && invitees != null)
			{
				if (m_invitees == null)
				{
					m_invitees = new List<Invitee>();
				}
				InviteeTypeAndUniqueIdentifierComparer comparer = new InviteeTypeAndUniqueIdentifierComparer();
				foreach (Invitee item in invitees)
				{
					if (!m_invitees.Contains(item, comparer))
					{
						m_invitees.Add(item);
					}
				}
			}
			else
			{
				AddInviteesToList(invitees);
			}
			if (restrictShareMembership)
			{
				AllowAnonymous = false;
				RestrictShareMembership = true;
			}
			else
			{
				AllowAnonymous = allowAnonymousAccess;
				RestrictShareMembership = false;
			}
		}
		if (expirationDateTime.HasValue)
		{
			switch (shareKind)
			{
			case SharingLinkKind.AnonymousView:
			case SharingLinkKind.AnonymousEdit:
			case SharingLinkKind.Flexible:
				m_expirationDateTime = expirationDateTime;
				m_expirationModifiedDateTime = DateTime.UtcNow;
				break;
			}
		}
		m_authKey = authKey;
		m_hasLinkClaim = hasLinkClaim;
		currentUser = settings.CurrentUser ?? ((SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null) ? SPContext.Current.Web.CurrentUser : null);
		m_lastModifiedById = (m_createdById = ((currentUser != null) ? currentUser.ID : 0));
		UpdateRolesAndFlags();
		if (!m_hasLinkClaim && AllowAnonymous && m_sharedObjectType == SPSharedObjectType.Folder && m_sharedObject.Item != null && !m_sharedObject.Item.ServerRedirected)
		{
			m_hasLinkClaim = true;
			storedSinceModified = false;
		}
		m_isActive = false;
		m_isDeleted = false;
	}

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
		m_sharingManager = sharingManager;
		m_sharedObjectType = SPSharingManager.GetObjectType(sharedObject);
		m_sharedObjectUniqueId = sharedObject.UniqueId;
		m_sharedObject = sharedObject;
		m_sharedObjectWeb = sharedObject.Web;
		SetCommonValuesOnDeserialization(shareId, authKey, shareKind, createdById, modifiedById, createdDate, lastModifiedDate, isActive, isDeleted, flags, sharingGroupId, sharingGroupRoleDefinitionId, expirationDate, expirationModified, hasLinkClaim, passwordHash, passwordLastChanged, passwordLastChangedById, invitees, priorAssociatedUsers);
	}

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
		m_sharingManager = sharingManager;
		m_sharedObject = null;
		m_sharedObjectUniqueId = objectUniqueId;
		m_sharedObjectType = objectType;
		m_sharedObjectWeb = web;
		SetCommonValuesOnDeserialization(shareId, authKey, shareKind, createdById, modifiedById, createdDate, lastModifiedDate, isActive, isDeleted, flags, sharingGroupId, sharingGroupRoleDefinitionId, expirationDate, expirationModified, hasLinkClaim, passwordHash, passwordLastChanged, passwordLastChangedById, invitees, priorAssociatedUsers);
	}

	internal bool Delete(SPWeb systemWeb = null)
	{
		if (!m_isDeleted)
		{
			bool isActive = m_isActive;
			bool isDeleted = m_isDeleted;
			m_isActive = false;
			m_isDeleted = true;
			if (!Update(systemWeb))
			{
				m_isActive = isActive;
				m_isDeleted = isDeleted;
				return false;
			}
		}
		return true;
	}

	internal bool TryGetShareUserWithCache(int userId, out SPUser userToReturn)
	{
		userToReturn = null;
		if (userId > 0)
		{
			if (!UserCache.TryGetValue(userId, out userToReturn))
			{
				userToReturn = Web.SiteUsers.GetByIDNoThrow(userId);
				if (userToReturn != null)
				{
					UserCache.Add(userId, userToReturn);
				}
			}
			else
			{
				ULS.SendTraceTag(36574433u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "User lookup was reduced by cache hit UserId:{0}", userId);
			}
		}
		return userToReturn != null;
	}

	public bool Activate(SPWeb systemWeb = null)
	{
		if (m_isDeleted)
		{
			return false;
		}
		bool isActive = m_isActive;
		m_isActive = true;
		if (!Update(systemWeb))
		{
			m_isActive = isActive;
			return false;
		}
		return true;
	}

	public bool Deactivate(SPWeb systemWeb = null)
	{
		bool isActive = m_isActive;
		m_isActive = false;
		if (!Update(systemWeb))
		{
			m_isActive = isActive;
			return false;
		}
		return true;
	}

	public bool SetPassword(string password, SPWeb systemWeb)
	{
		int passwordLastChangedById = ((currentUser != null) ? currentUser.ID : ((SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null) ? SPContext.Current.Web.CurrentUser.ID : 0));
		if (string.IsNullOrEmpty(password))
		{
			if (m_passwordHash != null)
			{
				m_passwordHash = null;
				storedSinceModified = false;
				m_passwordLastChangedById = passwordLastChangedById;
				m_passwordLastChanged = DateTime.UtcNow;
			}
		}
		else
		{
			byte[] array = m_id.ToByteArray();
			byte[] bytes = Encoding.UTF8.GetBytes(password);
			byte[] array2 = new byte[bytes.Length + array.Length];
			int num = 0;
			Array.Copy(array, 0, array2, num, array.Length);
			num += array.Length;
			Array.Copy(bytes, 0, array2, num, bytes.Length);
			string text = Web.GenerateHash(array2, SharingPasswordHashType, DateTime.MaxValue);
			if (!SPUtility.CryptSafeEquals(m_passwordHash, text))
			{
				m_passwordHash = text;
				storedSinceModified = false;
				m_passwordLastChangedById = passwordLastChangedById;
				m_passwordLastChanged = DateTime.UtcNow;
				InvalidateExistingLinkClaimAssociations();
				TransferCurrentGroupMembershipToPriorAssociations(systemWeb);
			}
		}
		return true;
	}

	private void InvalidateExistingLinkClaimAssociations()
	{
		if (m_hasLinkClaim)
		{
			SPSiteSessionStore sPSiteSessionStore = new SPSiteSessionStore(Site);
			sPSiteSessionStore.RemoveFromAllSessions(SiteSessionItemCategory.SharingLinkClaim, Id);
		}
	}

	private void TransferCurrentGroupMembershipToPriorAssociations(SPWeb systemWeb)
	{
		SPGroup sPGroup = ((systemWeb != null) ? systemWeb.SiteGroups.GetByID(SharingGroup.ID) : SharingGroup);
		List<string> list = new List<string>();
		foreach (SPUser user in sPGroup.Users)
		{
			PriorAssociatedUsers.Add(user.ID);
			list.Add(user.LoginName);
		}
		sPGroup.Users.RemoveCollection(list.ToArray());
	}

	internal void AddInviteesToList(List<Invitee> inviteesToAdd)
	{
		if (inviteesToAdd == null)
		{
			return;
		}
		if (m_invitees == null)
		{
			m_invitees = new List<Invitee>();
		}
		InviteeTypeAndUniqueIdentifierComparer comparer = new InviteeTypeAndUniqueIdentifierComparer();
		foreach (Invitee item in inviteesToAdd)
		{
			if (!m_invitees.Contains(item, comparer))
			{
				m_invitees.Add(item);
			}
		}
		if (m_shareKind == SharingLinkKind.Flexible && m_invitees.Any((Invitee invitee) => invitee.Type == InviteeType.EmailInvitee || (invitee.Type == InviteeType.UserInvitee && ((UserInvitee)invitee).IsShareByEmailGuest)))
		{
			AllowExternalUsers = true;
		}
	}

	internal void RemoveInviteesFromListAndSharingGroupMemberships(SPWeb systemWeb, List<Invitee> inviteesToRemove, out List<Invitee> inviteesRemoved, out List<SPUser> usersRemovedFromGroup)
	{
		inviteesRemoved = new List<Invitee>();
		usersRemovedFromGroup = new List<SPUser>();
		SPGroup sPGroup = ((systemWeb != null) ? systemWeb.SiteGroups.GetByID(SharingGroup.ID) : SharingGroup);
		List<string> list = new List<string>();
		if (sPGroup != null)
		{
			foreach (Invitee item in inviteesToRemove)
			{
				SPUser userFromInvitee = GetUserFromInvitee(item);
				if (userFromInvitee == null)
				{
					continue;
				}
				try
				{
					if (sPGroup.Users.GetByIDNoThrow(userFromInvitee.ID) != null)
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
		if (list.Count > 0)
		{
			sPGroup.Users.RemoveCollection(list.ToArray());
		}
		foreach (Invitee item2 in inviteesToRemove)
		{
			if (Invitees != null && Invitees.Contains(item2))
			{
				inviteesRemoved.Add(item2);
				Invitees.Remove(item2);
			}
		}
	}

	internal SPUser GetUserFromInvitee(Invitee invitee)
	{
		SPUser userToReturn = null;
		if (invitee == null)
		{
			return null;
		}
		switch (invitee.Type)
		{
		case InviteeType.EmailInvitee:
			try
			{
				userToReturn = Web.SiteUsers.GetByEmailCore(((EmailInvitee)invitee).EmailAddress, bNoThrow: true);
				if (!reducePrincipalLookupsKillswitchActive && userToReturn != null && !UserCache.ContainsKey(userToReturn.ID))
				{
					UserCache.Add(userToReturn.ID, userToReturn);
				}
			}
			catch (Exception)
			{
				userToReturn = null;
			}
			break;
		case InviteeType.UserInvitee:
			try
			{
				int principalId2 = ((UserInvitee)invitee).PrincipalId;
				if (reducePrincipalLookupsKillswitchActive)
				{
					userToReturn = Web.SiteUsers.GetByIDNoThrow(principalId2);
				}
				else if (principalId2 > 0)
				{
					TryGetShareUserWithCache(principalId2, out userToReturn);
				}
			}
			catch (Exception)
			{
				userToReturn = null;
			}
			break;
		case InviteeType.GroupInvitee:
			try
			{
				int principalId = ((GroupInvitee)invitee).PrincipalId;
				if (reducePrincipalLookupsKillswitchActive)
				{
					userToReturn = Web.SiteUsers.GetByIDNoThrow(principalId);
				}
				else if (principalId > 0)
				{
					TryGetShareUserWithCache(principalId, out userToReturn);
				}
			}
			catch (Exception)
			{
				userToReturn = null;
			}
			break;
		}
		return userToReturn;
	}

	public bool ValidatePassword(string password)
	{
		if (string.IsNullOrEmpty(password))
		{
			if (string.IsNullOrEmpty(m_passwordHash))
			{
				return true;
			}
			return false;
		}
		if (string.IsNullOrEmpty(m_passwordHash))
		{
			return false;
		}
		byte[] array = m_id.ToByteArray();
		byte[] bytes = Encoding.UTF8.GetBytes(password);
		byte[] array2 = new byte[bytes.Length + array.Length];
		int num = 0;
		Array.Copy(array, 0, array2, num, array.Length);
		num += array.Length;
		Array.Copy(bytes, 0, array2, num, bytes.Length);
		return Web.ValidateHash(m_passwordHash, array2, SharingPasswordHashType, DateTime.MaxValue);
	}

	public bool Update(SPWeb systemWeb = null)
	{
		bool flag = false;
		int num = ((currentUser != null) ? currentUser.ID : ((SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null) ? SPContext.Current.Web.CurrentUser.ID : 0));
		if (!m_hasLinkClaim && AllowAnonymous && m_sharedObjectType == SPSharedObjectType.Folder && m_sharedObject != null && m_sharedObject.Item != null && !m_sharedObject.Item.ServerRedirected)
		{
			m_hasLinkClaim = true;
			storedSinceModified = false;
		}
		if (!storedSinceCreated)
		{
			if (m_createdById == 0)
			{
				m_createdById = num;
			}
			m_createdDate = DateTime.UtcNow;
			if (m_lastModifiedById == 0)
			{
				m_lastModifiedById = num;
			}
			if (m_sharingGroup == null && m_isActive)
			{
				m_sharingGroup = SPSharingGroupProvider.EnsureSharingGroup(this, systemWeb);
				m_sharingGroupId = m_sharingGroup.ID;
			}
			m_lastModifiedDate = m_createdDate;
			if (string.IsNullOrEmpty(m_authKey) && m_isActive)
			{
				byte[] authKeyBytes = SPGuestSharingHandler.AcquireShareTokenAsBytes();
				m_authKey = SPShareTokenConverter.GetAuthKeyStringFromBytes(authKeyBytes);
			}
			flag = (storedSinceCreated = ((!m_isDeleted) ? SharingStorage.AddShare(this, systemWeb) : (m_shareKind == SharingLinkKind.Direct || m_shareKind == SharingLinkKind.Flexible || m_shareKind == SharingLinkKind.Uninitialized || SharingStorage.DeleteShare(this, systemWeb))));
		}
		else
		{
			if (string.IsNullOrEmpty(m_authKey) && m_isActive && !m_isDeleted)
			{
				byte[] authKeyBytes2 = SPGuestSharingHandler.AcquireShareTokenAsBytes();
				m_authKey = SPShareTokenConverter.GetAuthKeyStringFromBytes(authKeyBytes2);
			}
			m_lastModifiedById = num;
			m_lastModifiedDate = DateTime.UtcNow;
			flag = ((!m_isDeleted) ? SharingStorage.UpdateShare(this, systemWeb) : SharingStorage.DeleteShare(this, systemWeb));
		}
		if (flag)
		{
			storedSinceModified = true;
			m_unDirtiedFlagsValue = null;
			m_unDirtiedSharingGroupIdValue = null;
			m_unDirtiedSharingGroupRoleDefinitionIdValue = null;
			m_unDirtiedSharingGuestPrincipalIdValue = null;
			m_unDirtiedSharingGuestPrincipalRoleDefinitionIdValue = null;
		}
		return flag;
	}

	public SPPrincipal GetGuestPrincipalUsingSystemWeb(SPWeb systemWeb)
	{
		if (m_guestPrincipal == null)
		{
			m_guestPrincipal = SPLinkClaimPrincipalProvider.GetLinkClaim(this, systemWeb);
			m_guestPrincipalId = ((m_guestPrincipal != null) ? m_guestPrincipal.ID : 0);
		}
		return m_guestPrincipal;
	}

	public SPGroup GetSharingGroupUsingSystemWeb(SPWeb systemWeb)
	{
		if (m_sharingGroup == null)
		{
			if (!m_isDeleted)
			{
				m_sharingGroup = SPSharingGroupProvider.EnsureSharingGroup(this, systemWeb);
			}
			if (m_sharingGroupId == 0)
			{
				m_unDirtiedSharingGroupIdValue = m_sharingGroupId;
				storedSinceModified = false;
			}
			if (m_sharingGroup != null)
			{
				m_sharingGroupId = m_sharingGroup.ID;
			}
		}
		return m_sharingGroup;
	}

	private bool GetFlagValue(SPShareFlags flag)
	{
		return (m_flags & flag) == flag;
	}

	private bool GetFlagValueFromShareFlags(SPShareFlags flag, SPShareFlags? flags)
	{
		if (flags.HasValue)
		{
			return (flags & flag) == flag;
		}
		return false;
	}

	private void SetCommonValuesOnDeserialization(Guid shareId, string authKey, SharingLinkKind shareKind, int createdById, int modifiedById, DateTime? createdDate, DateTime? lastModifiedDate, bool isActive, bool isDeleted, SPShareFlags flags, int sharingGroupId, int sharingGroupRoleDefinitionId, DateTime? expirationDate, DateTime? expirationModified, bool hasLinkClaim, string passwordHash, DateTime? passwordHashLastChanged, int passwordHashLastChangedById, List<Invitee> invitees, List<int> priorAssociatedUsers)
	{
		m_id = shareId;
		m_shareKind = shareKind;
		m_authKey = authKey;
		m_createdById = createdById;
		m_createdDate = createdDate;
		m_lastModifiedById = modifiedById;
		m_lastModifiedDate = lastModifiedDate;
		m_isActive = isActive;
		m_isDeleted = isDeleted;
		m_flags = flags;
		m_sharingGroupId = sharingGroupId;
		m_sharingGroupRoleDefinitionId = sharingGroupRoleDefinitionId;
		m_expirationDateTime = expirationDate;
		m_expirationModifiedDateTime = expirationModified;
		m_hasLinkClaim = hasLinkClaim;
		m_passwordHash = passwordHash;
		m_passwordLastChanged = passwordHashLastChanged;
		m_passwordLastChangedById = passwordHashLastChangedById;
		m_invitees = invitees;
		m_priorAssociatedUsers = priorAssociatedUsers;
		UpdateRolesAndFlags();
		storedSinceCreated = true;
		storedSinceModified = true;
		if (!m_hasLinkClaim && AllowAnonymous && m_sharedObjectType == SPSharedObjectType.Folder && m_sharedObject != null && m_sharedObject.Item != null && !m_sharedObject.Item.ServerRedirected)
		{
			m_hasLinkClaim = true;
			storedSinceModified = false;
		}
		if ((shareKind == SharingLinkKind.OrganizationEdit || shareKind == SharingLinkKind.OrganizationView) && expirationDate.HasValue)
		{
			m_expirationDateTime = null;
			m_expirationModifiedDateTime = DateTime.UtcNow;
			storedSinceModified = false;
		}
	}

	private void UpdateFlagValue(SPShareFlags flag, bool state)
	{
		if (m_shareKind != SharingLinkKind.Flexible)
		{
			throw new ArgumentException($"Cannot update flags on {m_shareKind.ToString()} shares", "flag");
		}
		UpdateFlagValue2(flag, state);
	}

	private void UpdateFlagValue2(SPShareFlags flag, bool state)
	{
		if (GetFlagValue(flag) != state)
		{
			if (!m_unDirtiedFlagsValue.HasValue)
			{
				m_unDirtiedFlagsValue = m_flags;
			}
			storedSinceModified = false;
			m_flags = (state ? (m_flags | flag) : (m_flags & ~flag));
		}
	}

	private void UpdateRolesAndFlags()
	{
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(Web);
			switch (m_shareKind)
			{
			case SharingLinkKind.AnonymousView:
				UpdateFlagValue2(SPShareFlags.AllowAnonymous, state: true);
				UpdateFlagValue2(SPShareFlags.AllowExternalUsers, state: false);
				UpdateFlagValue2(SPShareFlags.NoGroupLifecyleManagement, state: false);
				UpdateFlagValue2(SPShareFlags.LinkGrantsShareMembership, state: true);
				m_sharingGroupRoleDefinition = standardRoleDefinitions.Reader;
				m_sharingGroupRoleDefinitionId = m_sharingGroupRoleDefinition.Id;
				break;
			case SharingLinkKind.AnonymousEdit:
				UpdateFlagValue2(SPShareFlags.AllowAnonymous, state: true);
				UpdateFlagValue2(SPShareFlags.AllowExternalUsers, state: false);
				UpdateFlagValue2(SPShareFlags.NoGroupLifecyleManagement, state: false);
				UpdateFlagValue2(SPShareFlags.LinkGrantsShareMembership, state: true);
				m_sharingGroupRoleDefinition = standardRoleDefinitions.Editor;
				m_sharingGroupRoleDefinitionId = m_sharingGroupRoleDefinition.Id;
				break;
			case SharingLinkKind.OrganizationView:
				UpdateFlagValue2(SPShareFlags.AllowAnonymous, state: false);
				UpdateFlagValue2(SPShareFlags.AllowExternalUsers, state: false);
				UpdateFlagValue2(SPShareFlags.NoGroupLifecyleManagement, state: false);
				UpdateFlagValue2(SPShareFlags.LinkGrantsShareMembership, state: true);
				m_sharingGroupRoleDefinition = standardRoleDefinitions.Reader;
				m_sharingGroupRoleDefinitionId = m_sharingGroupRoleDefinition.Id;
				break;
			case SharingLinkKind.OrganizationEdit:
				UpdateFlagValue2(SPShareFlags.AllowAnonymous, state: false);
				UpdateFlagValue2(SPShareFlags.AllowExternalUsers, state: false);
				UpdateFlagValue2(SPShareFlags.NoGroupLifecyleManagement, state: false);
				UpdateFlagValue2(SPShareFlags.LinkGrantsShareMembership, state: true);
				m_sharingGroupRoleDefinition = standardRoleDefinitions.Editor;
				m_sharingGroupRoleDefinitionId = m_sharingGroupRoleDefinition.Id;
				break;
			case SharingLinkKind.Direct:
				UpdateFlagValue2(SPShareFlags.AllowAnonymous, state: false);
				UpdateFlagValue2(SPShareFlags.AllowExternalUsers, state: true);
				UpdateFlagValue2(SPShareFlags.NoGroupLifecyleManagement, state: false);
				UpdateFlagValue2(SPShareFlags.LinkGrantsShareMembership, state: false);
				m_sharingGroupRoleDefinition = null;
				m_sharingGroupRoleDefinitionId = 0;
				break;
			case SharingLinkKind.Uninitialized:
				m_sharingGroupRoleDefinition = null;
				m_sharingGroupRoleDefinitionId = 0;
				break;
			}
		}
	}
}
