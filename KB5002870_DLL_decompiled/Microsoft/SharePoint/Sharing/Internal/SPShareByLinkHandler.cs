using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.IR;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing.Internal;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPShareByLinkHandler : SPSharingLinkHandler
{
	private class SPShareHandler
	{
		private const string MembershipProviderName = "membership";

		private readonly SPSharingLinkParsedParameters m_parsedParameters;

		private readonly SPWeb m_contextWeb;

		private bool m_isValidated;

		private bool m_isAnonymousLink;

		private bool m_isFolder;

		private bool m_isReadWrite;

		private bool m_isWopiSupported;

		private DateTime m_expirationTime = DateTime.MinValue;

		private SPShareByLinkHelper.SharingType m_type;

		private SharingLinkKind m_linkKind;

		private bool m_requiresAdditionalInteraction;

		private bool m_authenticateAsEmailAuth;

		private bool m_authenticatedUsingEmailAuth;

		private bool m_preventRedemption;

		private ISPShareableByLinkObject m_shareableObject;

		private SPShare m_activeShare;

		private SPGroup m_sharingGroup;

		private int m_guestUserId;

		private SPUserToken m_guestUserToken;

		private SPUser m_signedInEmailAuthGuestReplacementForCurrentUser;

		private string m_invitationCheckedAddress = string.Empty;

		private string m_accountShouldSignInAs = string.Empty;

		private SPSharingManager sharingManager;

		private static readonly Guid ItemReferenceDisableSendSharedWithInformationInSPShareByLinkHandler = new Guid("8C9CD394-C076-4C07-BDFA-FC990F128DF0");

		private static readonly Guid IsSharingLinksEnabledCheckKillswitchId = new Guid("95BC05D0-AE93-42BE-8436-293A9A091FDF");

		private static readonly Guid PeopleSharingLinkLookupTenantUserBeforeTOAACodeKillswitchId = new Guid("A8E1B0D2-BDBF-4279-B8F9-7BDA390DEFAA");

		private static readonly Guid PreventAddingUserToSharingLinkGroupIfAlreadyHasAccessToGroupKillswitchId = new Guid("B37FB3B0-AD09-4A19-ABE8-982DDB181793");

		private static readonly Guid PreventAddingUserToSharingLinkGroupIfGroupIsNotEffectiveKillswitchId = new Guid("DDE8EC41-8E75-4015-A3AE-823F448349AD");

		private static readonly Guid AllowSharingLinkCreatorToUsePSLTheyCreatedKillswitchId = new Guid("BFAE97C3-7CE1-4842-A744-387AEB746FFC");

		private static readonly Guid AllowPSLWithNoInviteesKillswitchId = new Guid("3A9D3E65-AE8B-4739-B586-C444AB1D34B3");

		private static readonly Guid AllowSignInFallbackIfGroupIsInvitedKillswitchId = new Guid("B96B84D7-CBEA-43E0-8C14-4F429E8FB3F5");

		private static readonly Guid UseOrdinalInviteeComparisonsKillswitchId = new Guid("04F39E6A-06B2-4F9C-AB5E-C099457D2FFE");

		private static readonly Guid UseCorrectErrorsForTOAACodeFailuresKillswitchId = new Guid("B3999A8F-9FE8-498A-99F7-1FBDC8495310");

		private static readonly Guid PreventSelfHealingSharingPrincipalAccessKillswitchId = new Guid("4625CF41-0F6E-46C2-88AF-85992E16A7A4");

		private static readonly Guid SkipEmailCheckIfOnlyGroupsInvitedKillswitchId = new Guid("8AD15924-A7AE-48E4-B95B-FDB460D6E061");

		internal ErrorReason Error { get; set; }

		internal SharingLinkKind LinkKind
		{
			get
			{
				if (m_linkKind == SharingLinkKind.Uninitialized)
				{
					if (ParsedParameters.IsShareTokenEnabledLink)
					{
						EnsureInitLinkKindTypeAndWriteState();
					}
					else
					{
						m_linkKind = SPShareByLinkHelper.DetermineLinkKind(m_type, m_isReadWrite);
					}
				}
				return m_linkKind;
			}
		}

		internal bool RequiresPassword
		{
			get
			{
				if (!ParsedParameters.IsShareByLinkRequest)
				{
					return false;
				}
				if (GetStoredShare() != null)
				{
					return m_activeShare.RequiresPassword;
				}
				return false;
			}
		}

		internal bool RequiresAdditionalInteraction => m_requiresAdditionalInteraction;

		internal bool RestrictShareMembership
		{
			get
			{
				if (!ParsedParameters.IsShareByLinkRequest)
				{
					return false;
				}
				if (GetStoredShare() != null)
				{
					return m_activeShare.RestrictShareMembership;
				}
				return false;
			}
		}

		internal bool IsReviewLink
		{
			get
			{
				if (!ParsedParameters.IsShareByLinkRequest)
				{
					return false;
				}
				if (GetStoredShare() != null)
				{
					return m_activeShare.ProvidesReviewAccess;
				}
				return false;
			}
		}

		internal bool HasExternalGuestInvitees
		{
			get
			{
				if (!ParsedParameters.IsShareByLinkRequest)
				{
					return false;
				}
				if (GetStoredShare() != null)
				{
					return m_activeShare.HasExternalGuestInvitees;
				}
				return false;
			}
		}

		internal bool IsReadWriteRequest
		{
			get
			{
				if (ParsedParameters.IsShareTokenEnabledLink)
				{
					EnsureInitLinkKindTypeAndWriteState();
				}
				return m_isReadWrite;
			}
		}

		internal Guid ShareId
		{
			get
			{
				if (!ParsedParameters.IsShareByLinkRequest)
				{
					ULS.SendTraceTag(24966792u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ShareId: Not share by link request.");
					throw new InvalidOperationException();
				}
				Guid result = Guid.Empty;
				if (GetStoredShare() != null)
				{
					result = m_activeShare.Id;
				}
				return result;
			}
		}

		internal bool IsAnonymousLink
		{
			get
			{
				if (ParsedParameters.IsShareByLinkRequest)
				{
					if (ParsedParameters.IsShareTokenEnabledLink)
					{
						if (GetStoredShare() != null)
						{
							m_isAnonymousLink = m_activeShare.AllowAnonymous;
						}
					}
					else
					{
						m_isAnonymousLink = m_type == SPShareByLinkHelper.SharingType.Default;
					}
				}
				return m_isAnonymousLink;
			}
		}

		internal DateTime Expiration
		{
			get
			{
				if (ParsedParameters.IsShareByLinkRequest)
				{
					if (m_expirationTime == DateTime.MinValue)
					{
						if (ParsedParameters.IsShareTokenEnabledLink && GetStoredShare() != null)
						{
							m_expirationTime = m_activeShare.ExpirationDateTime ?? DateTime.MaxValue;
						}
						else
						{
							m_expirationTime = DateTime.MaxValue;
						}
					}
				}
				else
				{
					m_expirationTime = DateTime.MaxValue;
				}
				return m_expirationTime;
			}
		}

		internal string InvitationCheckedAddress => m_invitationCheckedAddress;

		internal bool AuthenticateAsEmailAuth => m_authenticateAsEmailAuth;

		internal SPShareByLinkHelper.SharingType NotValidatedSharingType
		{
			get
			{
				if (ParsedParameters.IsShareTokenEnabledLink)
				{
					EnsureInitLinkKindTypeAndWriteState();
				}
				return m_type;
			}
		}

		internal string AccountShouldSignInAs => m_accountShouldSignInAs;

		internal int GuestUserId => m_guestUserId;

		internal SPUserToken GuestUserToken => m_guestUserToken;

		internal SPShare ActiveShare
		{
			get
			{
				if (m_activeShare == null)
				{
					GetStoredShare();
				}
				return m_activeShare;
			}
		}

		private SPWeb ContextWeb => m_contextWeb;

		internal bool IsLinkClaimAnonymousLink
		{
			get
			{
				if (m_activeShare.AllowAnonymous)
				{
					return m_activeShare.HasLinkClaim;
				}
				return false;
			}
		}

		internal bool IsNonLinkClaimAnonymousLink
		{
			get
			{
				if (ActiveShare != null && ActiveShare.AllowAnonymous)
				{
					return !ActiveShare.HasLinkClaim;
				}
				return false;
			}
		}

		internal bool IsValidAnonymousFolderLink
		{
			get
			{
				if (!m_isValidated)
				{
					ULS.SendTraceTag(24966795u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.IsValidAnonymousFolderLink: Not valid for use.");
					throw new InvalidOperationException();
				}
				if (IsAnonymousLink && m_isFolder && !m_isWopiSupported)
				{
					return !string.IsNullOrEmpty(ParsedParameters.AuthKey);
				}
				return false;
			}
		}

		internal SPListItem Item => ShareableObject.Item;

		private SPSharingLinkParsedParameters ParsedParameters => m_parsedParameters;

		private ISPShareableByLinkObject ShareableObject
		{
			get
			{
				if (!m_isValidated)
				{
					ULS.SendTraceTag(24966796u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ShareableObject: Not validated yet.");
				}
				return m_shareableObject;
			}
		}

		internal Guid SharedObjectUniqueId => ParsedParameters.SharedObject.UniqueId;

		internal SPShareByLinkHelper.SharingType SharingType => m_type;

		internal bool IsWopiSupported => m_isWopiSupported;

		internal SPShareHandler(SPWeb contextWeb, SPSharingLinkParsedParameters parsedParameters)
		{
			if (contextWeb == null)
			{
				throw new ArgumentNullException("contextWeb");
			}
			if (parsedParameters == null)
			{
				throw new ArgumentNullException("parsedParameters");
			}
			m_contextWeb = contextWeb;
			m_parsedParameters = parsedParameters;
			Error = ParsedParameters.ParsingError;
			m_expirationTime = parsedParameters.ExpirationTime;
			m_isFolder = parsedParameters.SharedObject.IsFolder;
			m_isReadWrite = parsedParameters.IsReadWrite;
			m_linkKind = parsedParameters.LinkKind;
			m_type = parsedParameters.SharingType;
			m_signedInEmailAuthGuestReplacementForCurrentUser = null;
		}

		private bool CurrentUserHasExplicitAccessToShare(SPShare share)
		{
			return WebCurrentUserHasExplicitAccessToShare(ContextWeb, share);
		}

		private bool WebCurrentUserHasExplicitAccessToShare(SPWeb web, SPShare share)
		{
			if (web == null || share == null)
			{
				ULS.SendTraceTag(36262466u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "WebCurrentUserHasExplicitAccessToShare: cannot perform check, web or share is null");
				return false;
			}
			bool result = false;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					SPGroup byIDNoThrow = web.SiteGroups.GetByIDNoThrow(share.SharingGroupId);
					if (byIDNoThrow != null)
					{
						result = byIDNoThrow.ExplicitlyContainsCurrentUser;
					}
				}
				catch (UnauthorizedAccessException)
				{
					result = false;
				}
			}
			return result;
		}

		private bool CurrentUserHasEffectiveAccessToShare(SPShare share)
		{
			return WebCurrentUserHasEffectiveAccessToShare(ContextWeb, share);
		}

		private bool WebCurrentUserHasEffectiveAccessToShare(SPWeb web, SPShare share)
		{
			if (web == null || share == null)
			{
				ULS.SendTraceTag(36262467u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "WebCurrentUserHasEffectiveAccessToShare: cannot perform check, web or share is null");
				return false;
			}
			bool result = false;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					SPGroup byIDNoThrow = web.SiteGroups.GetByIDNoThrow(share.SharingGroupId);
					if (byIDNoThrow != null)
					{
						result = byIDNoThrow.ContainsCurrentUser;
					}
				}
				catch (UnauthorizedAccessException)
				{
					result = false;
				}
			}
			return result;
		}

		internal bool ShouldGivePermissionsToCurrentUser()
		{
			if (!SPShareByLinkHelper.LinkClaimAnonymousLinkUseSessionFlightEnabled())
			{
				return ShouldGivePermissionsToCurrentUser_Obselete();
			}
			if (!m_isValidated)
			{
				ULS.SendTraceTag(24966798u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShouldGivePermissionsToCurrentUser: IsValidated=false.");
				return false;
			}
			bool isUserAuthenticated = SPUtilityInternal.IsUserAuthenticated;
			bool flag = isUserAuthenticated && SPGuestSharingHandler.IsCurrentUserAnonymousGuest();
			if (!isUserAuthenticated)
			{
				if (!ActiveShare.AllowAnonymous)
				{
					SPUtility.EnsureAuthentication();
					return true;
				}
				if (IsNonLinkClaimAnonymousLink)
				{
					ULS.SendTraceTag(24966800u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShouldGivePermissionsToCurrentUser = false. Non-linkclaim (legacy) anonymous link. No user signed in.");
					return false;
				}
				return true;
			}
			if (!flag)
			{
				return true;
			}
			if (IsLinkClaimAnonymousLink)
			{
				return true;
			}
			ULS.SendTraceTag(24966801u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShouldGivePermissionsToCurrentUser = false. IsLinkClaimAnonymousLink is false. User is logged in as anonymous guest.");
			return false;
		}

		internal bool ShouldGivePermissionsToCurrentUser_Obselete()
		{
			bool result = true;
			if (!m_isValidated)
			{
				ULS.SendTraceTag(24966802u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ShouldGivePermissionsToCurrentUser: IsValidated: '{0}'.", m_isValidated);
				return false;
			}
			if (m_type == SPShareByLinkHelper.SharingType.Organization || (m_activeShare != null && !m_activeShare.AllowAnonymous && !m_authenticatedUsingEmailAuth))
			{
				try
				{
					SPUtility.EnsureAuthentication();
				}
				catch (ThreadAbortException ex)
				{
					if (HttpContext.Current.Response.StatusCode == 401)
					{
						ULS.SendTraceTag(24966803u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ShouldGivePermissionsToCurrentUser: User not authenticated.");
						Error = ErrorReason.NotAuthenticated;
						ex.Data.Add(typeof(ErrorReason), ErrorReason.NotAuthenticated);
					}
					throw;
				}
			}
			if (SPUtilityInternal.IsUserAuthenticated && SPGuestSharingHandler.IsCurrentUserAnonymousGuest() && !IsValidAnonymousFolderLink)
			{
				result = false;
			}
			return result;
		}

		internal bool EnsureCurrentUserAccessToItem(SPWeb adminWeb, out bool userAddedToLinkGroup)
		{
			userAddedToLinkGroup = false;
			if (SPShareByLinkHelper.LinkClaimAnonymousLinkUseSessionFlightEnabled())
			{
				if (!ShouldGivePermissionsToCurrentUser())
				{
					ULS.SendTraceTag(24966804u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: Cannot give permissions to current user.");
					Error = ErrorReason.EnsureUserAccessToItemDenied;
					return false;
				}
			}
			else
			{
				if (!m_isValidated || (!SPUtilityInternal.IsUserAuthenticated && !IsValidAnonymousFolderLink) || SPContext.Current == null)
				{
					ULS.SendTraceTag(24966805u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: Can't ensure access to item. IsValidated: '{0}', SharingType: '{1}', IsUserAuthenticated: '{2}', SPContext.Current '{3}'.", m_isValidated, SharingType, SPUtilityInternal.IsUserAuthenticated, (SPContext.Current == null) ? "null" : "Initialized");
					return false;
				}
				if (!ShouldGivePermissionsToCurrentUser())
				{
					ULS.SendTraceTag(24966806u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: Cannot give permissions to current user.");
					Error = ErrorReason.EnsureUserAccessToItemDenied;
					return false;
				}
			}
			if (Item == null)
			{
				ULS.SendTraceTag(24966807u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: No item to ensure access for the user.");
				return false;
			}
			SPWeb sPWeb = ((Item.ParentList != null && Item.ParentList.ParentWeb != null) ? Item.ParentList.ParentWeb : null);
			if (sPWeb == null)
			{
				ULS.SendTraceTag(24966808u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: The SPWeb object for the file item is null.");
				return false;
			}
			if (!SPUtilityInternal.IsUserAuthenticated || SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
			{
				if (SPShareByLinkHelper.LinkClaimAnonymousLinkUseSessionFlightEnabled() && IsLinkClaimAnonymousLink)
				{
					return EnsureAnonymousGuestUserSessionAccessToItem(sPWeb);
				}
				if (IsValidAnonymousFolderLink)
				{
					return EnsureAnonymousGuestUserSessionAccessToItem(sPWeb);
				}
				ULS.SendTraceTag(24966809u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: IsValidAnonymousFolderLink=false, access will not be granted to anonymous guest user.");
				return false;
			}
			if (!SPKillSwitch.IsActivated(AllowSharingLinkCreatorToUsePSLTheyCreatedKillswitchId, "2/16/2018", "Sharing_AllowSharingLinkCreatorToUsePSLTheyCreated") && m_preventRedemption)
			{
				return true;
			}
			bool flag = false;
			bool userAddedToGroup = false;
			flag = EnsureCurrentUserAccessToItemInternal(adminWeb, out userAddedToGroup);
			userAddedToLinkGroup = userAddedToGroup;
			return flag;
		}

		private bool EnsureCurrentUserAccessToItemInternal(SPWeb adminWeb, out bool userAddedToGroup)
		{
			SPUser sPUser = ContextWeb?.CurrentUser;
			string text = null;
			if (m_signedInEmailAuthGuestReplacementForCurrentUser != null)
			{
				sPUser = m_signedInEmailAuthGuestReplacementForCurrentUser;
			}
			text = ((sPUser == null) ? SPUtility.GetLoginNameFromCurrentUserIdentity(SPContext.Current) : sPUser.LoginName);
			bool flag = false;
			_ = IsReadWriteRequest;
			SPPrincipalInfo sPPrincipalInfo = null;
			bool flag2 = false;
			userAddedToGroup = false;
			bool allowUnsafeUpdates = adminWeb.AllowUnsafeUpdates;
			try
			{
				adminWeb.AllowUnsafeUpdates = true;
				ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(adminWeb, ShareableObject.UniqueId, m_isFolder);
				m_sharingGroup = EnsureSharingGroup(adminWeb, iSPShareableByLinkObject);
				if (m_sharingGroup != null)
				{
					flag2 = ((!SPKillSwitch.IsActivated(PreventSelfHealingSharingPrincipalAccessKillswitchId, "3/2/2018", "Sharing_PreventSelfHealingSharingPrincipalAccess")) ? SPShareByLinkHelper.CheckSharingPrincipalSecurableAccess(adminWeb, iSPShareableByLinkObject.Item, m_sharingGroup, (!IsReadWriteRequest) ? Role.View : Role.Edit) : SPShareByLinkHelper.EnsureSharingPrincipalSecurableAccess(adminWeb, iSPShareableByLinkObject.Item, m_sharingGroup, (!IsReadWriteRequest) ? Role.View : Role.Edit));
				}
				if (SPKillSwitch.IsActivated(PreventAddingUserToSharingLinkGroupIfAlreadyHasAccessToGroupKillswitchId, "2/5/2018", "Sharing_PreventAddingUserToSharingLinkGroupIfAlreadyHasAccessToGroup"))
				{
					if (sPUser == null)
					{
						sPUser = adminWeb.SiteUsers.GetByLoginNoThrow(text);
					}
					if (sPUser != null)
					{
						if (m_sharingGroup != null)
						{
							flag = m_sharingGroup.Users.GetByIDNoThrow(sPUser.ID) != null;
							flag = flag && flag2;
						}
						else
						{
							flag = false;
						}
					}
				}
				else if (m_sharingGroup == null)
				{
					flag = false;
				}
				else if (!m_sharingGroup.ContainsCurrentUser)
				{
					if (sPUser == null)
					{
						sPUser = adminWeb.SiteUsers.GetByLoginNoThrow(text);
					}
					if (sPUser != null)
					{
						flag = m_sharingGroup.Users.GetByIDNoThrow(sPUser.ID) != null;
						flag = flag && flag2;
					}
				}
				else
				{
					flag = flag2;
				}
				if (!SPKillSwitch.IsActivated(PreventAddingUserToSharingLinkGroupIfGroupIsNotEffectiveKillswitchId, "2/5/2018", "Sharing_PreventAddingUserToSharingLinkGroupIfGroupIsNotEffective") && !flag2)
				{
					if (m_sharingGroup == null)
					{
						ULS.SendTraceTag(35733985u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: Sharing group could not be ensured.");
					}
					else
					{
						ULS.SendTraceTag(35733986u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: Sharing group '{0}' is not on the ACL.", m_sharingGroup.Name);
					}
					Error = ErrorReason.EnsureUserAccessToItemFailed;
				}
				else if (!flag)
				{
					bool flag3 = false;
					if (sPUser != null)
					{
						flag3 = sPUser.IsShareByEmailGuestUser;
					}
					else
					{
						sPPrincipalInfo = GetPrincipalInfo(adminWeb, text);
						flag3 = sPPrincipalInfo?.IsShareByEmailGuestUser ?? false;
					}
					bool flag4 = false;
					if (m_activeShare != null)
					{
						flag4 = m_activeShare.AllowExternalUsers;
						if (sPPrincipalInfo != null)
						{
							flag4 = false;
						}
					}
					if (!flag3 || flag4)
					{
						flag = (userAddedToGroup = GrantPermissionsToUser(adminWeb, text, sPUser, sPPrincipalInfo));
					}
					else
					{
						ULS.SendTraceTag(24966810u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: Cannot give permissions to external users.");
						Error = ErrorReason.ExternalUserAccessingCSL;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24966811u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.EnsureCurrentUserAccessToItem: Unexpected exception. Exception: '{0}'.", ex);
				Error = ErrorReason.EnsureUserAccessToItemFailed;
			}
			finally
			{
				adminWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			return flag;
		}

		private bool ValidateAuthKey(SPWeb adminWeb, SharingLinkKind linkKind, SPReliabilityMonitor monitor)
		{
			if (string.IsNullOrEmpty(ParsedParameters.AuthKey))
			{
				ULS.SendTraceTag(24966812u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateAuthKey: Auth key emtpy.");
				return false;
			}
			if (!ValidateShareableObject(adminWeb))
			{
				ULS.SendTraceTag(24966813u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateAuthKey: Object is not shareable.");
				return false;
			}
			if (sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
			{
				sharingManager = new SPSharingManager(adminWeb);
			}
			if (m_activeShare == null)
			{
				SPShare sPShare = ((sharingManager == null) ? SPSharingManager.OldGetSPShareByAuthKey(m_shareableObject, ParsedParameters.AuthKey) : sharingManager.GetSPShareByAuthKey(m_shareableObject, ParsedParameters.AuthKey));
				if (sPShare != null && sPShare.IsActive)
				{
					ULS.SendTraceTag(24966814u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateAuthKey: Found share.");
					m_activeShare = sPShare;
				}
			}
			if (m_activeShare != null)
			{
				if (IsLinkClaimAnonymousLink)
				{
					ULS.SendTraceTag(24966815u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateAuthKey: Link claim based anonymous link. Getting the link guest user from AuthKey.");
					byte[] authKeyBytesFromString = SPShareTokenConverter.GetAuthKeyBytesFromString(m_activeShare.AuthKey);
					SPUser anonymousGuestUser = SPGuestSharingHandler.GetAnonymousGuestUser(adminWeb, authKeyBytesFromString);
					if (anonymousGuestUser == null)
					{
						string text = "SPShareByLinkHandler.ValidateAuthKey: Anonymous guest user not found.";
						ULS.SendTraceTag(24966816u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
						monitor.ExpectedFailure(20547082u, text);
						Error = ErrorReason.NoGuestUser;
						return false;
					}
					m_guestUserId = anonymousGuestUser.ID;
					m_guestUserToken = anonymousGuestUser.UserToken;
					ULS.SendTraceTag(24966817u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateAuthKey: Anonymous guest user found. UserId: '{0}'.", m_guestUserId);
					return true;
				}
				ULS.SendTraceTag(24966818u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateAuthKey: Not a link claim anonymous link.");
				return true;
			}
			string text2 = "SPShareByLinkHandler.ValidateAuthKey: AuthKey is different from active share. It is probably an old deleted or disabled sharing link.";
			ULS.SendTraceTag(24966819u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text2);
			monitor.ExpectedFailure(20256856u, text2);
			Error = ErrorReason.AuthKeyDifferentFromActiveLink;
			ULS.SendTraceTag(24966848u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateAuthKey: Validation failed.");
			return false;
		}

		private bool ValidateGuestAccessToken(SPWeb adminWeb, int groupId, SPReliabilityMonitor monitor)
		{
			if (string.IsNullOrEmpty(ParsedParameters.GuestAccessToken))
			{
				return false;
			}
			int userId = 0;
			if (m_type != SPShareByLinkHelper.SharingType.Organization)
			{
				SPUser sPUser = null;
				string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(m_isReadWrite, SharedObjectUniqueId, m_type);
				sPUser = adminWeb.SiteUsers.GetByLoginNoThrow(guestUserLogin);
				if (sPUser == null)
				{
					string text = "SPShareByLinkHandler.ValidateGuestAccessToken: Guest user not found, document was probably unshared or the admin deleted the user manually";
					ULS.SendTraceTag(24966849u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
					monitor.ExpectedFailure(20256860u, text);
					Error = ErrorReason.NoGuestUser;
					return false;
				}
				m_guestUserId = sPUser.ID;
				m_guestUserToken = sPUser.UserToken;
				userId = sPUser.ID;
			}
			if (ParsedParameters.TokenSchemaRevision > 0 && ValidateSharingGroup(adminWeb))
			{
				groupId = m_sharingGroup.ID;
			}
			if (!SPShareByLinkHelper.ValidateGuestAccessToken(adminWeb, ParsedParameters.GuestAccessToken, ParsedParameters.UniqueIdString, userId, groupId, Expiration, isPreAuthUrl: false))
			{
				if (DateTime.UtcNow > Expiration)
				{
					string text = "SPShareByLinkHandler.ValidateGuestAccessToken: Invalid guest access token, link has expired";
					ULS.SendTraceTag(24966850u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
					monitor.ExpectedFailure(20256862u, text);
					Error = ErrorReason.LinkExpired;
				}
				else
				{
					string text = "SPShareByLinkHandler.ValidateGuestAccessToken: Invalid guest access token, document was probably unshared or someone is trying invalid URLs";
					ULS.SendTraceTag(24966851u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
					monitor.ExpectedFailure(20256864u, text);
					Error = ErrorReason.InvalidHash;
				}
				return false;
			}
			return true;
		}

		internal bool ValidateToken(SPWeb adminWeb, out ISPShareableByLinkObject sharedObject)
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPShareByLinkHandler.ValidateToken", 20256865u, 20256866u, 20256867u);
			sharedObject = m_shareableObject;
			if (!ParsedParameters.IsShareByLinkRequest)
			{
				ULS.SendTraceTag(24966852u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateToken: Not share by link request.");
				throw new InvalidOperationException();
			}
			if (sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
			{
				sharingManager = new SPSharingManager(adminWeb);
			}
			int groupId = 0;
			if (ParsedParameters.IsShareTokenEnabledLink)
			{
				if (GetStoredShareByAuthKey(adminWeb, SharedObjectUniqueId, m_isFolder, ParsedParameters.AuthKey) == null)
				{
					string text = "SPShareByLinkHandler.ValidateToken: Share specified by Share Token could not be found";
					ULS.SendTraceTag(24966854u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
					sPReliabilityMonitor.ExpectedFailure(20509859u, text);
					Error = ErrorReason.NoValidLink;
					return false;
				}
				if (!ValidateShareableObject(adminWeb))
				{
					string text = "SPShareByLinkHandler.ValidateToken: Shared object not found";
					ULS.SendTraceTag(24966853u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
					sPReliabilityMonitor.ExpectedFailure(20509857u, text);
					Error = ErrorReason.ItemNotFound;
					return false;
				}
				m_linkKind = m_activeShare.ShareKind;
				m_expirationTime = m_activeShare.ExpirationDateTime ?? DateTime.MaxValue;
				GetShareTypeAndAccessLevel(m_activeShare, out m_type, out m_isReadWrite);
				if (m_activeShare.AllowAnonymous && (!m_shareableObject.IsContainer || m_shareableObject.Item == null || m_shareableObject.Item.ServerRedirected) && !m_activeShare.HasLinkClaim)
				{
					string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(m_isReadWrite, SharedObjectUniqueId, m_type);
					SPUser byLoginNoThrow = adminWeb.SiteUsers.GetByLoginNoThrow(guestUserLogin);
					m_guestUserId = byLoginNoThrow.ID;
					m_guestUserToken = byLoginNoThrow.UserToken;
				}
			}
			if (m_activeShare != null && !SPKillSwitch.IsActivated(IsSharingLinksEnabledCheckKillswitchId, "8/14/2017", "IsSharingLinksEnabled Check"))
			{
				if (!IsSharingLinksEnabled(adminWeb, m_activeShare, sPReliabilityMonitor))
				{
					return false;
				}
			}
			else if (m_type == SPShareByLinkHelper.SharingType.Organization)
			{
				bool flag = false;
				if (!adminWeb.EnableCompanyWideSharingLinks)
				{
					string text = "SPShareByLinkHandler.ValidateToken: Requested Organization link while CompanyWideSharingLinks is DISABLED.";
					ULS.SendTraceTag(24966855u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, text);
					sPReliabilityMonitor.ExpectedFailure(20256897u, text);
					Error = ErrorReason.CSLDisabled;
					return false;
				}
			}
			else if (!adminWeb.Site.ShareByLinkEnabled)
			{
				string text = "SPShareByLinkHandler.ValidateToken: Sharing disabled at SPSite level - SPSite.ShareByLinkEnabled is false";
				ULS.SendTraceTag(24966856u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
				sPReliabilityMonitor.ExpectedFailure(20256899u, text);
				Error = ErrorReason.SharingDisabled;
				return false;
			}
			if (!ValidateGuestAccessToken(adminWeb, groupId, sPReliabilityMonitor) && !ValidateAuthKey(adminWeb, LinkKind, sPReliabilityMonitor))
			{
				string text = "SPShareByLinkHandler.ValidateToken: Could not validate Token or AuthKey";
				sPReliabilityMonitor.ExpectedFailure(20256900u, text);
				return false;
			}
			ULS.SendTraceTag(24966857u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler::ValidateToken - Validate sharing link token using sharing objects.");
			if (!ValidateShareableObject(adminWeb))
			{
				sPReliabilityMonitor.ExpectedFailure(20256902u, "SPShareByLinkHandler.ValidateToken: Could not validate the shareable object.");
				return false;
			}
			if (string.IsNullOrEmpty(ParsedParameters.AuthKey))
			{
				if (LinkKind != SharingLinkKind.Uninitialized && LinkKind != SharingLinkKind.Flexible && LinkKind != SharingLinkKind.Direct && m_activeShare == null)
				{
					SPShareCollection sPShareCollection = ((sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(m_shareableObject, LinkKind, SPShareCollectionQuerySettings.ActiveInactiveAndDeletedShares) : sharingManager.GetSPShareCollection(m_shareableObject, LinkKind, SPShareCollectionQuerySettings.ActiveInactiveAndDeletedShares));
					SPShare sPShare = null;
					if (sPShareCollection != null && sPShareCollection.Any())
					{
						sPShare = sPShareCollection.FirstOrDefault();
					}
					if (sPShare != null && sPShare.IsActive)
					{
						m_activeShare = sPShare;
					}
				}
			}
			else if (m_activeShare == null)
			{
				SPShare sPShare2 = ((sharingManager == null) ? SPSharingManager.OldGetSPShareByAuthKey(m_shareableObject, ParsedParameters.AuthKey) : sharingManager.GetSPShareByAuthKey(m_shareableObject, ParsedParameters.AuthKey));
				if (sPShare2 != null && sPShare2.IsActive)
				{
					m_activeShare = sPShare2;
				}
			}
			if (m_activeShare == null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "SPShareByLinkHandler.ValidateToken: No valid {0} {1} link found", new object[2]
				{
					(m_type == SPShareByLinkHelper.SharingType.Default) ? "Anonymous" : "Organization",
					m_isReadWrite ? "edit" : "read"
				});
				ULS.SendTraceTag(24966858u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, text);
				sPReliabilityMonitor.ExpectedFailure(20256904u, text);
				Error = ErrorReason.NoValidLink;
				return false;
			}
			if (!SPShareByLinkHelper.ValidateExpiration(adminWeb.Site.SiteSubscription, m_activeShare))
			{
				string text = "SPShareByLinkHandler.ValidateToken: failed expiration validation";
				ULS.SendTraceTag(24966859u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, text);
				sPReliabilityMonitor.ExpectedFailure(20256906u, text);
				Error = ErrorReason.FailedAdminRequiredExpiration;
				return false;
			}
			m_isValidated = true;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("LinkKind", m_activeShare.ShareKind);
			dictionary.Add("ShareId", m_activeShare.Id);
			Dictionary<string, object> properties = dictionary;
			sPReliabilityMonitor.Success(properties);
			sharedObject = m_shareableObject;
			return true;
		}

		private bool IsSharingLinksEnabled(SPWeb adminWeb, SPShare activeShare, SPReliabilityMonitor monitor)
		{
			if (activeShare.ShareKind == SharingLinkKind.OrganizationView || activeShare.ShareKind == SharingLinkKind.OrganizationEdit)
			{
				if (adminWeb.EnableCompanyWideSharingLinks)
				{
					return true;
				}
				string text = "IsSharingLinksEnabledOnSite: Requested Organization link while CompanyWideSharingLinks is DISABLED.";
				ULS.SendTraceTag(24966860u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, text);
				monitor.ExpectedFailure(24262529u, text);
				Error = ErrorReason.CSLDisabled;
				return false;
			}
			if (activeShare.AllowAnonymous)
			{
				if (adminWeb.Site.ShareByLinkEnabled)
				{
					return true;
				}
				string text = "IsSharingLinksEnabledOnSite: Sharing disabled at SPSite level - SPSite.ShareByLinkEnabled is false";
				ULS.SendTraceTag(24966861u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
				monitor.ExpectedFailure(24262531u, text);
				Error = ErrorReason.SharingDisabled;
				return false;
			}
			if (activeShare.AllowExternalUsers)
			{
				if (activeShare.HasOnlyExternalGuestInvitees)
				{
					ULS.SendTraceTag(24966862u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "IsSharingLinksEnabledOnSite: HasOnlyExternalGuestInvitees is true");
					return AreExternalGuestsAllowed(adminWeb, isEmailAuthGuest: false, monitor);
				}
				return true;
			}
			ULS.SendTraceTag(24966863u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "IsSharingLinksEnabledOnSite: Unexpected code path. SPShare.Id is [{0}]", activeShare.Id);
			return true;
		}

		private bool AreExternalGuestsAllowed(SPWeb web, bool isEmailAuthGuest = false, SPReliabilityMonitor monitor = null)
		{
			SPCollaborationTypes siteEffectiveCollaborationType = SPSharingSettingsManager.GetSiteEffectiveCollaborationType(web.Site);
			if (siteEffectiveCollaborationType == SPCollaborationTypes.Extranet || siteEffectiveCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink || (!isEmailAuthGuest && siteEffectiveCollaborationType == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly))
			{
				return true;
			}
			string text = "IsSharingLinksEnabledOnSite: AllowExternalUsers disabled at SPSite level. siteEffectiveCollaborationType=" + siteEffectiveCollaborationType;
			ULS.SendTraceTag(24966864u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
			monitor?.ExpectedFailure(24262535u, text);
			Error = ErrorReason.SharingDisabled;
			return false;
		}

		internal bool ReInitAndValidateShareableObject(SPWeb web, out ISPShareableByLinkObject sharedObject)
		{
			m_shareableObject = null;
			bool result = ValidateShareableObject(web);
			sharedObject = m_shareableObject;
			return result;
		}

		internal bool ValidateShareableObject(SPWeb web, out ISPShareableByLinkObject sharedObject)
		{
			bool result = ValidateShareableObject(web);
			sharedObject = m_shareableObject;
			return result;
		}

		internal static ISPShareableByLinkObject OpenLinkObject(SPWeb web, SPSharingLinkObjectParam objectParam, bool isForceDownload, out bool isWopiSupported)
		{
			ISPShareableByLinkObject iSPShareableByLinkObject = null;
			isWopiSupported = false;
			ULS.SendTraceTag(35673443u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.OpenLinkObject: Opening link object.");
			try
			{
				if (objectParam.IsFolder)
				{
					SPFolder folder = web.GetFolder(objectParam.UniqueId);
					iSPShareableByLinkObject = folder;
					if (!isForceDownload && web.Site.WebApplication.UseClaimsAuthentication)
					{
						string progId = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(folder) ? "OneNote.Notebook" : folder.ProgID);
						isWopiSupported = SPWOPIHost.IsWOPIEnabled(string.Empty, progId, SPWOPIAction.Default, isShareByLinkRequest: true);
					}
				}
				else
				{
					SPFile file = web.GetFile(objectParam.UniqueId);
					iSPShareableByLinkObject = file;
					if (!isForceDownload && web.Site.WebApplication.UseClaimsAuthentication)
					{
						isWopiSupported = SPWOPIHost.IsWOPIEnabled(Path.GetExtension(file.Name), string.Empty, SPWOPIAction.Default, isShareByLinkRequest: true);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35673472u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.OpenLinkObject: Exception encountered while validating object. Exception: '{0}'.", ex);
				return null;
			}
			return iSPShareableByLinkObject;
		}

		private bool ValidateShareableObject(SPWeb web)
		{
			if (m_shareableObject == null)
			{
				m_shareableObject = OpenLinkObject(web, ParsedParameters.SharedObject, ParsedParameters.IsForceDownloadUrl, out m_isWopiSupported);
			}
			Error = ((m_shareableObject == null) ? ErrorReason.ItemNotFound : Error);
			if (m_shareableObject == null)
			{
				ULS.SendTraceTag(24966867u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateShareableObject: The shareable object is null.");
			}
			return m_shareableObject != null;
		}

		private void EnsureInitLinkKindTypeAndWriteState()
		{
			if (GetStoredShare() != null)
			{
				m_linkKind = m_activeShare.ShareKind;
				GetShareTypeAndAccessLevel(m_activeShare, out m_type, out m_isReadWrite);
			}
		}

		private SPShare GetStoredShare()
		{
			if (!ParsedParameters.IsShareByLinkRequest)
			{
				ULS.SendTraceTag(24966868u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShare: Not share by link request.");
				throw new InvalidOperationException("Not a share by link request");
			}
			if (m_activeShare == null)
			{
				SPSecurity.RunWithElevatedSiteAndWeb(ContextWeb, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
				{
					if (string.IsNullOrEmpty(ParsedParameters.AuthKey))
					{
						GetStoredShareByLinkKind(elevatedWeb, SharedObjectUniqueId, m_isFolder, m_linkKind);
					}
					else
					{
						GetStoredShareByAuthKey(elevatedWeb, SharedObjectUniqueId, m_isFolder, ParsedParameters.AuthKey);
					}
				});
			}
			return m_activeShare;
		}

		private SPShare GetStoredShareByLinkKind(SPWeb elevatedWeb, Guid objectUniqueId, bool objectIsFolder, SharingLinkKind linkKind)
		{
			if (!ParsedParameters.IsShareByLinkRequest)
			{
				ULS.SendTraceTag(24966869u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByLinkKind: Not share by link request.");
				throw new InvalidOperationException("Not a share by link request");
			}
			if (elevatedWeb == null)
			{
				ULS.SendTraceTag(24966870u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByLinkKind: The elevatedWeb is null.");
				throw new ArgumentNullException("elevatedWeb");
			}
			if (objectUniqueId == Guid.Empty)
			{
				ULS.SendTraceTag(24966871u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByLinkKind: The elevatedWeb is null or empty.");
				throw new ArgumentNullException("objectUniqueId");
			}
			if (linkKind == SharingLinkKind.Uninitialized)
			{
				ULS.SendTraceTag(24966872u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByLinkKind: The linkKind is not intialized.");
				throw new InvalidOperationException("linkKind cannot be Uninitialized");
			}
			if (sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
			{
				sharingManager = new SPSharingManager(elevatedWeb);
			}
			if (m_activeShare == null)
			{
				ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(elevatedWeb, objectUniqueId, objectIsFolder);
				SPShare sPShare = null;
				SPShareCollection sPShareCollection = ((sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(iSPShareableByLinkObject, linkKind, SPShareCollectionQuerySettings.ActiveInactiveAndDeletedShares) : sharingManager.GetSPShareCollection(iSPShareableByLinkObject, linkKind, SPShareCollectionQuerySettings.ActiveInactiveAndDeletedShares));
				if (sPShareCollection != null && sPShareCollection.Any())
				{
					sPShare = sPShareCollection.FirstOrDefault();
				}
				if (sPShare != null && sPShare.IsActive)
				{
					m_activeShare = sPShare;
				}
			}
			return m_activeShare;
		}

		private SPShare GetStoredShareByAuthKey(SPWeb elevatedWeb, Guid objectUniqueId, bool objectIsFolder, string authKey)
		{
			if (!ParsedParameters.IsShareByLinkRequest)
			{
				ULS.SendTraceTag(24966873u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByAuthKey: Not share by link request.");
				throw new InvalidOperationException("Not a share by link request");
			}
			if (elevatedWeb == null)
			{
				ULS.SendTraceTag(24966874u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByAuthKey: The elevatedWeb is null.");
				throw new ArgumentNullException("elevatedWeb");
			}
			if (sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
			{
				sharingManager = new SPSharingManager(elevatedWeb);
			}
			if (objectUniqueId == Guid.Empty)
			{
				ULS.SendTraceTag(24966875u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByAuthKey: The elevatedWeb is null or empty.");
				throw new ArgumentNullException("objectUniqueId");
			}
			if (string.IsNullOrEmpty(ParsedParameters.AuthKey))
			{
				ULS.SendTraceTag(24966876u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GetStoredShareByAuthKey: The auth is null or empty.");
				throw new ArgumentNullException("authKey");
			}
			if (m_activeShare == null)
			{
				ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(elevatedWeb, objectUniqueId, objectIsFolder);
				SPShare sPShare = ((sharingManager == null) ? SPSharingManager.OldGetSPShareByAuthKey(iSPShareableByLinkObject, authKey) : sharingManager.GetSPShareByAuthKey(iSPShareableByLinkObject, authKey));
				if (sPShare != null && sPShare.IsActive)
				{
					m_activeShare = sPShare;
				}
			}
			return m_activeShare;
		}

		private void GetShareTypeAndAccessLevel(SPShare share, out SPShareByLinkHelper.SharingType sharingType, out bool isWriteAccess)
		{
			SharingLinkKind shareKind = share.ShareKind;
			sharingType = SPShareByLinkHelper.SharingType.Default;
			isWriteAccess = false;
			switch (shareKind)
			{
			case SharingLinkKind.AnonymousEdit:
				sharingType = SPShareByLinkHelper.SharingType.Default;
				isWriteAccess = true;
				break;
			case SharingLinkKind.AnonymousView:
				sharingType = SPShareByLinkHelper.SharingType.Default;
				isWriteAccess = false;
				break;
			case SharingLinkKind.OrganizationEdit:
				sharingType = SPShareByLinkHelper.SharingType.Organization;
				isWriteAccess = true;
				break;
			case SharingLinkKind.OrganizationView:
				sharingType = SPShareByLinkHelper.SharingType.Organization;
				isWriteAccess = false;
				break;
			case SharingLinkKind.Flexible:
				if (share.AllowAnonymous)
				{
					sharingType = SPShareByLinkHelper.SharingType.Default;
				}
				else if (share.LinkGrantsShareMembership)
				{
					sharingType = SPShareByLinkHelper.SharingType.Organization;
				}
				isWriteAccess = SPSharingPermissionsHelper.RoleDefinitionIncludesEditAccess(share.SharingGroupRoleDefinition);
				break;
			}
		}

		private SPGroup EnsureSharingGroup(SPWeb adminWeb, ISPShareableByLinkObject shareableObject)
		{
			if (!ParsedParameters.IsShareByLinkRequest)
			{
				ULS.SendTraceTag(24966939u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.EnsureSharingGroup: Not share by link request.");
				throw new InvalidOperationException();
			}
			if (m_sharingGroup != null)
			{
				return m_sharingGroup;
			}
			if (sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
			{
				sharingManager = new SPSharingManager(adminWeb);
			}
			if (m_activeShare == null)
			{
				if (string.IsNullOrEmpty(ParsedParameters.AuthKey))
				{
					SPShareCollection sPShareCollection = ((sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(shareableObject, LinkKind) : sharingManager.GetSPShareCollection(shareableObject, LinkKind));
					if (sPShareCollection != null && sPShareCollection.Any())
					{
						m_activeShare = sPShareCollection.FirstOrDefault();
					}
				}
				else
				{
					SPShare sPShare = ((sharingManager == null) ? SPSharingManager.OldGetSPShareByAuthKey(shareableObject, ParsedParameters.AuthKey) : sharingManager.GetSPShareByAuthKey(shareableObject, ParsedParameters.AuthKey));
					if (sPShare != null && sPShare.IsActive)
					{
						m_activeShare = sPShare;
					}
				}
			}
			if (m_activeShare != null)
			{
				m_sharingGroup = m_activeShare.SharingGroup;
			}
			return m_sharingGroup;
		}

		private bool ValidateSharingGroup(SPWeb adminWeb)
		{
			if (!ParsedParameters.IsShareByLinkRequest)
			{
				ULS.SendTraceTag(24966940u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateSharingGroup: Not share by link request.");
				throw new InvalidOperationException();
			}
			if (sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
			{
				sharingManager = new SPSharingManager(adminWeb);
			}
			if (!ValidateShareableObject(adminWeb))
			{
				return false;
			}
			if (m_activeShare == null)
			{
				if (string.IsNullOrEmpty(ParsedParameters.AuthKey))
				{
					if (LinkKind != SharingLinkKind.Uninitialized && LinkKind != SharingLinkKind.Flexible && LinkKind != SharingLinkKind.Direct)
					{
						SPShareCollection sPShareCollection = ((sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(m_shareableObject, LinkKind) : sharingManager.GetSPShareCollection(m_shareableObject, LinkKind));
						if (sPShareCollection != null && sPShareCollection.Any())
						{
							m_activeShare = sPShareCollection.FirstOrDefault();
						}
					}
				}
				else
				{
					SPShare sPShare = ((sharingManager == null) ? SPSharingManager.OldGetSPShareByAuthKey(m_shareableObject, ParsedParameters.AuthKey) : sharingManager.GetSPShareByAuthKey(m_shareableObject, ParsedParameters.AuthKey));
					if (sPShare != null && sPShare.IsActive)
					{
						m_activeShare = sPShare;
					}
				}
			}
			if (m_activeShare != null && m_activeShare.SharingGroup != null)
			{
				m_sharingGroup = m_activeShare.SharingGroup;
				return true;
			}
			return false;
		}

		private bool GrantPermissionsToUser(SPWeb adminWeb, string userLoginName, SPUser user, SPPrincipalInfo principalInfo)
		{
			bool flag = false;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SharingType", SharingType);
			dictionary.Add("IsReadWrite", IsReadWriteRequest);
			Dictionary<string, object> properties = dictionary;
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPShareByLinkHandler.GrantPermissionsToUser()", 20256923u, 20256924u, 20256925u, SPLogType.Engagement, properties))
			{
				try
				{
					bool sharingLinksGroupReady = false;
					flag = AddUserToSharingLinkGroup(adminWeb, user, principalInfo, userLoginName, out sharingLinksGroupReady);
					if (flag)
					{
						ULS.SendTraceTag(24966941u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GrantPermissionsToUser: Item Reference entry point for sharing item with UniqueId [{0}].", Item.UniqueId);
						if (Item.ParentList != null && Item.ParentList.ParentWeb != null && Item.ParentList.ParentWeb.RoleAssignments != null && Item.ParentList.ParentWeb.RoleAssignments.TryGetByPrincipalId(m_sharingGroup.ID) == null)
						{
							if (user != null)
							{
								SPUserUtility.AddToLimitedAccessSystemGroup(adminWeb, Item, user);
							}
							else
							{
								SPUserUtility.AddToLimitedAccessSystemGroup(adminWeb, Item, adminWeb.SiteUsers.GetByLoginNoThrow(principalInfo.LoginName));
							}
						}
						sPReliabilityMonitor.Success();
					}
					else
					{
						string message = string.Format(CultureInfo.InvariantCulture, "SPShareByLinkHandler.GrantPermissionsToUser: Failed to grant user permissions to document. User: '{0}', Permission: '{1}', DocumentId: '{2}'.", new object[3]
						{
							userLoginName,
							IsReadWriteRequest ? "Contributor" : "Reader",
							Item.UniqueId
						});
						Error = ErrorReason.GrantPermissionsToUserFailure;
						sPReliabilityMonitor.UnexpectedFailure(20256926u, message);
					}
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(24966943u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GrantPermissionsToUser: Exception encountered while granting permissions. User: '{0}', Exception: '{1}'.", userLoginName, ex);
					Error = ErrorReason.GrantPermissionsToUserFailure;
					sPReliabilityMonitor.UnexpectedFailure(20256928u, ex);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(24966944u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.GrantPermissionsToUser: Exception encountered while granting permissions. User: '{0}', Exception: '{1}'", userLoginName, ex2);
					Error = ErrorReason.GrantPermissionsToUserFailure;
					sPReliabilityMonitor.UnexpectedFailure(ex2);
				}
			}
			return flag;
		}

		private bool EnsureAnonymousGuestUserSessionAccessToItem(SPWeb itemWeb)
		{
			if (!IsAnonymousLink)
			{
				throw new InvalidOperationException("Should not ensure anonymous user access against non-anonymous link.");
			}
			throw new NotImplementedException("Not supported in on-premise version.");
		}

		private void SendSharedWithInformation(SPWeb adminWeb, SPUser user, SPPrincipalInfo principalInfo)
		{
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceEntryPointsKillSwitch, "1/16/2018", "CILItemReferenceEntryPointsKillSwitch"))
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_EntryPoints, SPOperationId.ItemReference_EntryPoints_SPShareHandler);
				try
				{
					SendSharedWithInformationInternal(adminWeb, user, principalInfo);
					((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24966947u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SendSharedWithInformation: Exception encountered while sending SharedWith information. Exception: {0}.", ex);
					((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
					return;
				}
				finally
				{
					SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "SendSharedWithInformation", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Sharing\\SPShareHandler.cs", 2857);
				}
			}
			try
			{
				SendSharedWithInformationInternal(adminWeb, user, principalInfo);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(34997380u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SendSharedWithInformation: Exception encountered while sending SharedWith information. Exception: {0}.", ex2);
			}
		}

		private void SendSharedWithInformationInternal(SPWeb adminWeb, SPUser user, SPPrincipalInfo principalInfo)
		{
			SPUser sPUser = user;
			if (sPUser == null)
			{
				ULS.SendTraceTag(24966976u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SendSharedWithInformationInternal: the user is null.");
				if (principalInfo != null)
				{
					sPUser = adminWeb.Users.GetByLoginNoThrow(principalInfo.LoginName);
					if (sPUser == null)
					{
						ULS.SendTraceTag(24966977u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Can not get user by login [{0}], fall back to email [{1}].", principalInfo.LoginName, principalInfo.Email);
						sPUser = adminWeb.Users.GetByEmail(principalInfo.Email);
					}
				}
			}
			if (sPUser == null)
			{
				ULS.SendTraceTag(24966978u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SendSharedWithInformationInternal: Can not get a SPUser, so skip sending message.");
			}
		}

		private bool AddUserToSharingLinkGroup(SPWeb adminWeb, SPUser currentUser, SPPrincipalInfo principalInfo, string currentUserLoginName, out bool sharingLinksGroupReady)
		{
			sharingLinksGroupReady = false;
			bool result = false;
			ULS.SendTraceTag(24966979u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPShareByLinkHandler.AddUserToSharingLinkGroup: Ensuring the hidden sharing links group and its role assignment.");
			bool allowUnsafeUpdates = adminWeb.AllowUnsafeUpdates;
			bool allowUnsafeUpdates2 = Item.Web.AllowUnsafeUpdates;
			try
			{
				if (sharingManager == null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
				{
					sharingManager = new SPSharingManager(adminWeb);
				}
				adminWeb.AllowUnsafeUpdates = true;
				Item.Web.AllowUnsafeUpdates = true;
				string empty = string.Empty;
				if (m_sharingGroup == null)
				{
					if (m_shareableObject == null && !ValidateShareableObject(adminWeb))
					{
						return false;
					}
					if (m_activeShare == null)
					{
						if (string.IsNullOrEmpty(ParsedParameters.AuthKey))
						{
							SPShareCollection sPShareCollection = ((sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(m_shareableObject, LinkKind) : sharingManager.GetSPShareCollection(m_shareableObject, LinkKind));
							if (sPShareCollection != null && sPShareCollection.Any())
							{
								m_activeShare = sPShareCollection.FirstOrDefault();
							}
						}
						else
						{
							SPShare sPShare = ((sharingManager == null) ? SPSharingManager.OldGetSPShareByAuthKey(m_shareableObject, ParsedParameters.AuthKey) : sharingManager.GetSPShareByAuthKey(m_shareableObject, ParsedParameters.AuthKey));
							if (sPShare != null && sPShare.IsActive)
							{
								m_activeShare = sPShare;
							}
						}
					}
					if (m_activeShare != null && m_activeShare.SharingGroup != null)
					{
						m_sharingGroup = m_activeShare.SharingGroup;
					}
				}
				if (m_sharingGroup != null)
				{
					empty = m_activeShare.SharingGroup.Name;
					bool allowUnsafeUpdates3 = m_sharingGroup.ParentWeb.AllowUnsafeUpdates;
					try
					{
						m_sharingGroup.ParentWeb.AllowUnsafeUpdates = true;
						if (SPKillSwitch.IsActivated(PreventSelfHealingSharingPrincipalAccessKillswitchId, "3/2/2018", "Sharing_PreventSelfHealingSharingPrincipalAccess"))
						{
							sharingLinksGroupReady = SPShareByLinkHelper.EnsureSharingPrincipalSecurableAccess(adminWeb, Item, m_sharingGroup, (!IsReadWriteRequest) ? Role.View : Role.Edit);
						}
						else
						{
							sharingLinksGroupReady = SPShareByLinkHelper.CheckSharingPrincipalSecurableAccess(adminWeb, Item, m_sharingGroup, (!IsReadWriteRequest) ? Role.View : Role.Edit);
						}
						if (sharingLinksGroupReady)
						{
							if (currentUser != null)
							{
								ULS.SendTraceTag(24966980u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.AddUserToSharingLinkGroup: Attempting to add user to sharing links group. User: '{0}', Group: '{1}'.", currentUser.LoginName, empty);
								if (currentUser.IsShareByLinkGuestUser || SPGuestSharingHelper.IsAnonymousGuestUsername(currentUser.LoginName))
								{
									ULS.SendTraceTag(25031177u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.AddUserToSharingLinkGroup: Cannot add anonymous user to sharing link group.", currentUser.LoginName);
									throw new InvalidOperationException("Cannot add anonymous user to sharing link group.");
								}
								SPGroup byID = adminWeb.SiteGroups.GetByID(m_sharingGroup.ID);
								byID.Users.AddUser(currentUser);
								ULS.SendTraceTag(24966981u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.AddUserToSharingLinkGroup: User was added to sharing links group. User: '{0}', Group: '{1}'.", currentUser.LoginName, empty);
							}
							else
							{
								ULS.SendTraceTag(24966982u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.AddUserToSharingLinkGroup: Attempting to add user to sharing links group. User: '{0}', Group: '{1}'.", principalInfo.LoginName, empty);
								SPGroup byID2 = adminWeb.SiteGroups.GetByID(m_sharingGroup.ID);
								byID2.Users.Add(principalInfo.LoginName, principalInfo.Email, principalInfo.DisplayName, string.Empty);
								ULS.SendTraceTag(24966983u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.AddUserToSharingLinkGroup: User was added to sharing links group via PrincipalInfo. User: '{0}', Group: '{1}'.", principalInfo.LoginName, empty);
							}
							result = true;
						}
						else
						{
							ULS.SendTraceTag(24966984u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.AddUserToSharingLinkGroup: Sharing links group was not ready on the ACL, user not added to group");
						}
					}
					finally
					{
						m_sharingGroup.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates3;
					}
				}
				else
				{
					ULS.SendTraceTag(24966985u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.AddUserToSharingLinkGroup: Sharing links group was not found, user not added to group");
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(24966986u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.AddUserToSharingLinkGroup: Exception encountered while granting group permissions. User: '{0}', Message: '{1}'.", currentUserLoginName, ex.Message);
			}
			finally
			{
				Item.Web.AllowUnsafeUpdates = allowUnsafeUpdates2;
				adminWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			return result;
		}

		private bool AssignRoleToUser(SPWeb adminWeb, string userLoginName)
		{
			bool result = false;
			List<UserSharingResult> list = new List<UserSharingResult>();
			Role role = ((!IsReadWriteRequest) ? Role.View : Role.Edit);
			List<UserRoleAssignment> list2 = new List<UserRoleAssignment>();
			list2.Add(new UserRoleAssignment(userLoginName, role));
			bool allowUnsafeUpdates = adminWeb.AllowUnsafeUpdates;
			bool allowUnsafeUpdates2 = Item.Web.AllowUnsafeUpdates;
			try
			{
				adminWeb.AllowUnsafeUpdates = true;
				Item.Web.AllowUnsafeUpdates = true;
				bool flag = SPDocumentSharingManager.ChangePermissions(adminWeb, Item, list2, validateExistingPermissions: true, null, additivePermission: true, guestSignInRequired: false, list, sendServerManagedNotification: false, null, includeAnonymousLinksInNotification: false, propagateAcl: false);
				if (flag && list.Count == 1 && list[0].Status)
				{
					result = true;
					SPAudit.WriteAuditEvent(adminWeb, adminWeb.Url, SPAuditItemType.Document, SPAuditEventType.SecRoleBindUpdate, "GuestAccess", "GuestAccess.EnsureUserAccessToFileItem", string.Format(CultureInfo.InvariantCulture, "<Sharer>System Account</Sharer><Sharees>{0}</Sharees><Role>{1}</Role>", new object[2]
					{
						userLoginName,
						(!IsReadWriteRequest) ? Role.View : Role.Edit
					}));
				}
				else
				{
					ULS.SendTraceTag(24966987u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.AssignRoleToUser: Failed to grant permission to signed in user. Result: '{0}', UpdateResults.Count: '{1}', SharingStatus: '{2}'.", flag, list.Count, (list.Count > 0) ? list[0].Status.ToString() : "N/A");
				}
			}
			finally
			{
				Item.Web.AllowUnsafeUpdates = allowUnsafeUpdates2;
				adminWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			return result;
		}

		private static SPPrincipalInfo GetPrincipalInfo(SPWeb web, string userLoginName)
		{
			SPPrincipalInfo result = null;
			try
			{
				result = SPUtility.ResolvePrincipal(web, userLoginName, SPPrincipalType.All, SPPrincipalSource.All, null, inputIsEmailOnly: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24966988u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.GetPrincipalInfo: Exception encountered while resolving principal. UserName: '{0}', Message: '{1}'.", userLoginName, ex.Message);
			}
			return result;
		}
	}

	internal const int SharingLinkSessionExpirationInDays = 7;

	private bool m_isValidated;

	private bool m_isWopiSupported;

	private bool m_isVisioWebAccessSupported;

	private SPWOPIAction m_wopiAction;

	private Uri m_redirectLink;

	private Uri m_previewerUrl;

	private Uri m_unifiedAppUrl;

	private SPSite m_guestUserSite;

	private SPWeb m_guestUserTargetWeb;

	private SPSite m_adminSite;

	private SPWeb m_adminWeb;

	private bool m_hasFullGuestUserPermissions;

	private ISPShareableByLinkObject m_linkTarget;

	private SPShareHandler m_shareHandler;

	private bool disposedValue;

	internal override SPWeb WebAsUser
	{
		get
		{
			if (!m_isValidated || m_guestUserTargetWeb == null)
			{
				ULS.SendTraceTag(21591255u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.WebAsUser: Not valid for use.");
				throw new InvalidOperationException();
			}
			return m_guestUserTargetWeb;
		}
	}

	protected internal override ErrorReason Error
	{
		get
		{
			return m_shareHandler.Error;
		}
		protected set
		{
			m_shareHandler.Error = value;
		}
	}

	internal override bool IsWOPISupported
	{
		get
		{
			if (!m_isValidated)
			{
				ULS.SendTraceTag(21591256u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.IsWOPISupported: Not valid for use.");
				throw new InvalidOperationException();
			}
			return m_isWopiSupported;
		}
	}

	internal override bool IsDownloadSupported
	{
		get
		{
			if (!m_isValidated)
			{
				ULS.SendTraceTag(21591257u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.IsDownloadSupported: Not valid for use.");
				throw new InvalidOperationException();
			}
			return true;
		}
	}

	internal override object FileOrFolderObjectAsUser
	{
		get
		{
			if (!m_isValidated)
			{
				ULS.SendTraceTag(21591261u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.FileOrFolderObjectAsUser: Not valid for use.");
				throw new InvalidOperationException();
			}
			if (base.LinkTargetParam.IsFolder)
			{
				return LinkTarget as SPFolder;
			}
			return LinkTarget as SPFile;
		}
	}

	internal string LinkTargetName
	{
		get
		{
			if (LinkTarget != null && LinkTarget.Item != null)
			{
				return LinkTarget.Item.Name;
			}
			return string.Empty;
		}
	}

	internal string LinkTargetProgId
	{
		get
		{
			if (LinkTarget != null && LinkTarget.Item != null)
			{
				return LinkTarget.Item.ProgId;
			}
			return string.Empty;
		}
	}

	internal bool IsMySiteDocumentLibrary
	{
		get
		{
			if (LinkTarget != null && LinkTarget.Item != null && LinkTarget.Item.ParentList != null)
			{
				return LinkTarget.Item.ParentList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary;
			}
			return false;
		}
	}

	internal string AccountShouldSignInAs => m_shareHandler.AccountShouldSignInAs;

	internal bool AuthenticateAsEmailAuth => m_shareHandler.AuthenticateAsEmailAuth;

	internal override DateTime Expiration => m_shareHandler.Expiration;

	internal override bool IsAnonymousLink => m_shareHandler.IsAnonymousLink;

	internal override bool IsReadWriteRequest => m_shareHandler.IsReadWriteRequest;

	internal override bool IsReviewLink => m_shareHandler.IsReviewLink;

	internal override SharingLinkKind LinkKind => m_shareHandler.LinkKind;

	internal override SPShareByLinkHelper.SharingType NotValidatedSharingType => m_shareHandler.NotValidatedSharingType;

	internal override bool RequiresPassword => m_shareHandler.RequiresPassword;

	internal override bool RequiresAdditionalInteraction => m_shareHandler.RequiresAdditionalInteraction;

	internal override bool RestrictShareMembership => m_shareHandler.RestrictShareMembership;

	internal override bool HasExternalGuestInvitees => m_shareHandler.HasExternalGuestInvitees;

	internal override Guid ShareId => m_shareHandler.ShareId;

	internal override string InvitationCheckedAddress => m_shareHandler.InvitationCheckedAddress;

	private SPShare ActiveShare => m_shareHandler.ActiveShare;

	private bool IsDeepLink
	{
		get
		{
			if (SPShareByLinkHelper.SharingLinkSupportsDeepLinkFlightEnabled() && base.SharedObjectParam.IsFolder && !base.LinkTargetParam.Equals(base.SharedObjectParam))
			{
				return !m_shareHandler.IsNonLinkClaimAnonymousLink;
			}
			return false;
		}
	}

	private bool IsPreviewerFlightEnabled
	{
		get
		{
			SPContext current = SPContext.Current;
			if (current != null)
			{
				if (m_isWopiSupported)
				{
					return RedirectToPreviewerForWopiFiles();
				}
				bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(current, ExpFeatureId.CSLsRedirectToPreviewer);
				bool result = VariantConfiguration.IsExpFeatureToggleEnabled(current, ExpFeatureId.NewLinksGoToPreviewer) && ActiveShare.RedirectToModernPreviewer;
				if (!flag)
				{
					return result;
				}
				return true;
			}
			return false;
		}
	}

	private bool IsVisioWebAccessSuported => m_isVisioWebAccessSupported;

	private Uri LinkingUri => LinkTargetItem.File.LinkingUri;

	private ISPShareableByLinkObject LinkTarget => m_linkTarget;

	private SPListItem LinkTargetItem
	{
		get
		{
			if (LinkTarget != null)
			{
				return LinkTarget.Item;
			}
			ULS.SendTraceTag(25002591u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.LinkTargetItem: called when this.LinkTarget is null.");
			return null;
		}
	}

	private Uri PreviewerUrl
	{
		get
		{
			if (!m_isValidated)
			{
				ULS.SendTraceTag(21591266u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.PreviewerUrl: Not valid for use.");
				throw new InvalidOperationException();
			}
			if (m_previewerUrl == null)
			{
				m_previewerUrl = SPSharingUtility.PreviewerUrlForItem(LinkTarget.Item);
				m_previewerUrl = AppendWacDataList(m_previewerUrl);
			}
			return m_previewerUrl;
		}
	}

	private Uri RedirectUrl
	{
		get
		{
			if (!m_isValidated)
			{
				ULS.SendTraceTag(21591265u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.RedirectUrl: Not valid for use.");
				throw new InvalidOperationException();
			}
			return m_redirectLink;
		}
	}

	private bool ShouldUsePreviewerUrl
	{
		get
		{
			if (!m_isValidated)
			{
				ULS.SendTraceTag(22053833u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.UsePreviewerUrl: Not valid for use.");
				throw new InvalidOperationException();
			}
			if (!UseUnifiedAppUrl && IsPreviewerFlightEnabled && !base.ParsedParameters.IsForceDownloadUrl && !base.LinkTargetParam.IsFolder && m_hasFullGuestUserPermissions)
			{
				return PreviewerUrl != null;
			}
			return false;
		}
	}

	private bool UseUnifiedAppUrl
	{
		get
		{
			string ext = Path.GetExtension(LinkTargetItem.Url).TrimStart('.');
			if (!SPWOPIHost.ToDocAspxKillSwitchCheck(null, ext, LinkTargetItem.ProgId, addMobileCheck: true))
			{
				return SPWOPIHost.UnifiedAppEnabled(ext, LinkTargetItem.ProgId, SPWOPIHost.UnifiedAppAction(LinkTargetItem, (WopiAction == SPWOPIAction.Default) ? SPWOPIAction.Edit : WopiAction));
			}
			return true;
		}
	}

	private Uri UnifiedAppUrl
	{
		get
		{
			if (!m_isValidated)
			{
				ULS.SendTraceTag(25010585u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.UnifiedAppUrl: Not valid for use.");
				throw new InvalidOperationException();
			}
			if (m_unifiedAppUrl == null)
			{
				if (!SPWOPIHost.TryGetDocAspxUri(LinkTargetItem, SPWOPIHost.UnifiedAppAction(LinkTargetItem, WopiAction), out m_unifiedAppUrl))
				{
					ULS.SendTraceTag(25010586u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.UnifiedAppUrl: Failed to generate Unified App Url");
				}
				m_unifiedAppUrl = AppendWacDataList(m_unifiedAppUrl);
			}
			return m_unifiedAppUrl;
		}
	}

	private SPWOPIAction WopiAction
	{
		get
		{
			if (!m_isValidated)
			{
				ULS.SendTraceTag(21591260u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.WopiAction: Not valid for use.");
				throw new InvalidOperationException();
			}
			return m_wopiAction;
		}
	}

	internal SPShareByLinkHandler(HttpContext context, SPSharingLinkParsedParameters parsedParameters)
		: base(context, parsedParameters)
	{
		if (parsedParameters.IsFormsEnabledLink || parsedParameters.IsPreAuthUrl)
		{
			throw new InvalidOperationException("SPShareByLinkHandler does not support Forms link, nor PreAuthUrl.");
		}
		ResetFlags();
		Initialize();
	}

	internal SPShareByLinkHandler(HttpContext context, SPWeb contextWeb, SPSharingLinkParsedParameters parsedParameters)
		: base(context, contextWeb, parsedParameters)
	{
		if (parsedParameters.IsFormsEnabledLink || parsedParameters.IsPreAuthUrl)
		{
			throw new InvalidOperationException("SPShareByLinkHandler does not support Forms link, nor PreAuthUrl.");
		}
		ResetFlags();
		Initialize();
	}

	private void ResetFlags()
	{
		m_isValidated = false;
		m_isWopiSupported = false;
		m_isVisioWebAccessSupported = false;
		m_redirectLink = null;
		m_previewerUrl = null;
		m_linkTarget = null;
		if (m_guestUserSite != null)
		{
			m_guestUserSite.Close();
			m_guestUserSite = null;
		}
		m_guestUserTargetWeb = null;
		if (m_adminSite != null)
		{
			m_adminSite.Close();
			m_adminSite = null;
		}
		m_adminWeb = null;
		m_hasFullGuestUserPermissions = false;
	}

	private bool Initialize()
	{
		m_shareHandler = new SPShareHandler(base.ContextWeb, base.ParsedParameters);
		return true;
	}

	protected override void Dispose(bool disposing)
	{
		if (!disposedValue)
		{
			if (disposing)
			{
				ResetFlags();
			}
			disposedValue = true;
		}
	}

	internal override bool ValidateForRedirect(SPShareByLinkHandlerExtendedParameters extendedParameters = null)
	{
		ULS.SendTraceTag(21591298u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateForRedirect: Redirect scenario validation.");
		if (!base.ParsedParameters.IsShareByLinkRequest)
		{
			ULS.SendTraceTag(20256836u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForRedirect: Not a valid share by link request.");
			return false;
		}
		if (base.ContextWeb == null)
		{
			ULS.SendTraceTag(20256837u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateForRedirect: No context web.");
			Error = ErrorReason.NoContextWeb;
			return false;
		}
		string url = base.ContextWeb.Site.Url;
		Guid iD = base.ContextWeb.ID;
		bool flag = true;
		if (m_adminSite == null)
		{
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				m_adminSite = new SPSite(url, SPUserToken.SystemAccount);
				m_adminWeb = m_adminSite.OpenWeb(iD);
			}
		}
		return m_isValidated = ValidateForRedirect(m_adminWeb, extendedParameters);
	}

	private bool ValidateForRedirect(SPWeb adminWeb, SPShareByLinkHandlerExtendedParameters extendedParameters)
	{
		bool allowUnsafeUpdates = adminWeb.AllowUnsafeUpdates;
		try
		{
			adminWeb.AllowUnsafeUpdates = true;
			ISPShareableByLinkObject sharedObject = null;
			if (!m_shareHandler.ValidateToken(adminWeb, out sharedObject))
			{
				ULS.SendTraceTag(20256838u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForRedirect: Invalid token.");
				return false;
			}
			if (IsDeepLink)
			{
				m_linkTarget = SPShareHandler.OpenLinkObject(adminWeb, base.LinkTargetParam, base.IsForceDownloadUrl, out m_isWopiSupported);
				if (m_linkTarget == null)
				{
					Error = ErrorReason.ItemNotFound;
					ULS.SendTraceTag(35673437u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateForRedirect: The link target object is null.");
					return false;
				}
				if (!IsLinkTargetDescendantOf(sharedObject))
				{
					Error = ErrorReason.ItemNotFound;
					ULS.SendTraceTag(35673438u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateForRedirect: The link target is not a descendant of the shared object.");
					return false;
				}
			}
			else
			{
				if (!m_shareHandler.ValidateShareableObject(adminWeb, out sharedObject))
				{
					return false;
				}
				m_linkTarget = sharedObject;
				m_isWopiSupported = m_shareHandler.IsWopiSupported;
			}
			if (!ValidateDocumentInternal(adminWeb))
			{
				ULS.SendTraceTag(20256839u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForRedirect: Unable to validate document - document deleted, sharing disabled, permissions changed, etc.");
				return false;
			}
			int userId = (ActiveShare.AllowAnonymous ? m_shareHandler.GuestUserId : 0);
			int groupId = 0;
			if (ActiveShare.SharingGroup != null)
			{
				groupId = ActiveShare.SharingGroup.ID;
				if (ActiveShare.IsDirty)
				{
					ActiveShare.Update();
				}
			}
			m_hasFullGuestUserPermissions = UserHasPermissions(SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs);
			if (IsDeepLink)
			{
				string wopiFrameUrl = null;
				SPResourcePath serverRelativePath = null;
				if (m_isWopiSupported && ActiveShare.AllowAnonymous)
				{
					m_wopiAction = SPWOPIHost.GetWOPIActionFromUrl(base.ParsedParameters.Url);
				}
				else
				{
					m_wopiAction = SPWOPIAction.Default;
				}
				if (IsDocumentSupportedForWOPI(out wopiFrameUrl, out serverRelativePath))
				{
					m_redirectLink = new Uri(wopiFrameUrl);
				}
				else
				{
					if (m_isWopiSupported)
					{
						ULS.SendTraceTag(35673439u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForRedirect: Unsupported folder, folder's progid changed, WOPI registration removed, etc.");
						Error = ErrorReason.UnsupportedFolder;
						m_redirectLink = null;
						return false;
					}
					m_redirectLink = serverRelativePath.ToUri(UriKind.Relative);
				}
			}
			else if (m_isWopiSupported)
			{
				if (ActiveShare.AllowAnonymous)
				{
					m_wopiAction = SPWOPIHost.GetWOPIActionFromUrl(base.ParsedParameters.Url);
				}
				else
				{
					m_wopiAction = SPWOPIAction.Default;
				}
				NameValueCollection wacDataList = WopiOM.ParseWacDataList(base.Context.Request.QueryString, includeEmbedPageParams: true);
				if (ActiveShare != null && m_shareHandler.IsLinkClaimAnonymousLink)
				{
					if (SPShareByLinkHelper.GenerateShareTokenURLsFlightEnabled())
					{
						m_redirectLink = SPLinkUriBuilder.MakeShareTokenLinkUri(ActiveShare, SPLinkUriBuilder.TargetPages.WOPIFramePage, m_wopiAction);
					}
					else
					{
						m_redirectLink = SPLinkUriBuilder.MakeAuthKeyLinkUri(adminWeb, m_shareHandler.IsReadWriteRequest, base.SharedObjectParam.IsFolder, base.SharedObjectParam.UniqueId, Expiration, m_shareHandler.SharingType, ActiveShare.AuthKey, SPLinkUriBuilder.TargetPages.WOPIFramePage, m_wopiAction);
					}
					m_redirectLink = AppendWacDataList(m_redirectLink);
				}
				else
				{
					m_redirectLink = SPShareByLinkHelper.FormWOPILink(adminWeb, m_shareHandler.IsReadWriteRequest, base.SharedObjectParam.IsFolder, base.SharedObjectParam.UniqueId, userId, Expiration, m_wopiAction, m_shareHandler.SharingType, wacDataList);
				}
			}
			else if (!base.SharedObjectParam.IsFolder)
			{
				m_redirectLink = RedirectUrlForFile(adminWeb, userId, groupId);
			}
			else
			{
				if (!base.SharedObjectParam.IsFolder || m_isWopiSupported)
				{
					ULS.SendTraceTag(20256840u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForRedirect: Unsupported folder, folder's progid changed, WOPI registration removed, etc.");
					Error = ErrorReason.UnsupportedFolder;
					m_redirectLink = null;
					return false;
				}
				string fullUrl = SPUtility.GetFullUrl(adminWeb.Site, adminWeb.GetServerRelativeUrlFromUrl(LinkTarget.Item.Path, includeQueryString: true, canonicalizeUrl: false).DecodedUrl);
				string uriString = SPHttpUtility.UrlPathEncode(fullUrl, allowHashParameter: false);
				m_redirectLink = new Uri(uriString);
			}
		}
		finally
		{
			adminWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		return true;
	}

	internal override bool ValidateForOpen(bool bypassWopiCheck = false)
	{
		ULS.SendTraceTag(21591299u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateForOpen: Open scenario validation.");
		if (!base.ParsedParameters.IsShareByLinkRequest)
		{
			ULS.SendTraceTag(20256841u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForOpen: Not a valid share by link request.");
			return false;
		}
		if (base.ContextWeb == null)
		{
			ULS.SendTraceTag(20256842u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateForOpen: No context web.");
			return false;
		}
		if (!base.LinkTargetParam.Equals(base.SharedObjectParam))
		{
			ULS.SendTraceTag(35673440u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateForOpen: Do not support  context web.");
			return false;
		}
		Guid siteId = base.ContextWeb.Site.ID;
		Guid webId = base.ContextWeb.ID;
		bool success = false;
		ISPShareableByLinkObject sharedObject = null;
		if (SPUtilityInternal.IsUserAuthenticated)
		{
			_ = base.ContextWeb.CurrentUser;
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using (SPSite sPSite = new SPSite(siteId))
			{
				SPWeb sPWeb = sPSite.OpenWeb(webId);
				bool allowUnsafeUpdates = sPWeb.AllowUnsafeUpdates;
				try
				{
					sPWeb.AllowUnsafeUpdates = true;
					if (!m_shareHandler.ValidateToken(sPWeb, out sharedObject))
					{
						ULS.SendTraceTag(20256843u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForOpen: Invalid token.");
						return;
					}
				}
				finally
				{
					sPWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
			success = true;
		});
		if (!success)
		{
			return false;
		}
		try
		{
			m_guestUserSite = new SPSite(siteId, m_shareHandler.GuestUserToken);
			m_guestUserTargetWeb = m_guestUserSite.OpenWeb(webId);
			m_linkTarget = SPShareHandler.OpenLinkObject(m_guestUserTargetWeb, base.LinkTargetParam, base.IsForceDownloadUrl, out m_isWopiSupported);
			if (m_linkTarget == null)
			{
				Error = ErrorReason.ItemNotFound;
				ULS.SendTraceTag(35673441u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateForOpen: The link target object is null.");
				return false;
			}
			if (!ValidateDocumentInternal(m_guestUserTargetWeb))
			{
				ULS.SendTraceTag(20256844u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForOpen: Unable to open document as guest user - he probably doesn't have permissions.");
				return false;
			}
			if (!bypassWopiCheck && base.SharedObjectParam.IsFolder && !m_isWopiSupported)
			{
				ULS.SendTraceTag(20256845u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForOpen: Unsupported folder, folder's progid changed or WOPI registration removed.");
				return false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20256846u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateForOpen: Unable to open document as guest user - he probably doesn't have permissions. Ex: {0}", ex);
			return false;
		}
		m_isValidated = true;
		return true;
	}

	private bool IsDocumentSupportedForWOPI(out string wopiFrameUrl, out SPResourcePath serverRelativePath)
	{
		wopiFrameUrl = null;
		serverRelativePath = null;
		if (LinkTargetItem == null)
		{
			return false;
		}
		string text = null;
		string text2 = null;
		if (base.LinkTargetParam.IsFolder)
		{
			if (!(LinkTarget is SPFolder sPFolder))
			{
				return false;
			}
			serverRelativePath = sPFolder.ServerRelativePath;
			text = sPFolder.Name;
			text2 = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(sPFolder) ? "OneNote.Notebook" : sPFolder.ProgID);
		}
		else
		{
			if (!(LinkTarget is SPFile sPFile))
			{
				return false;
			}
			serverRelativePath = sPFile.ServerRelativePath;
			text = sPFile.Name;
			text2 = sPFile.ProgID;
		}
		if (m_isWopiSupported && SPWOPIHost.IsWOPIEnabled(Path.GetExtension(text), text2, m_wopiAction))
		{
			wopiFrameUrl = SPWOPIHost.GetFrameUrl(LinkTargetItem, m_wopiAction);
			wopiFrameUrl = AppendWacDataList(wopiFrameUrl);
			return true;
		}
		return false;
	}

	private bool ShouldUseDownloadUrl(out Uri downloadUrl)
	{
		downloadUrl = null;
		if (SPSharingUtility.ShouldUseDownloadUrl(LinkTargetItem))
		{
			downloadUrl = LinkTargetItem.DownloadUrl;
			return true;
		}
		return false;
	}

	private void WriteSharePointAuditRecord()
	{
		SharePointAuditOperation operation;
		if (LinkKind == SharingLinkKind.OrganizationEdit || LinkKind == SharingLinkKind.OrganizationView)
		{
			operation = SharePointAuditOperation.CompanyLinkUsed;
		}
		else if (LinkKind == SharingLinkKind.AnonymousEdit || LinkKind == SharingLinkKind.AnonymousView)
		{
			operation = SharePointAuditOperation.AnonymousLinkUsed;
		}
		else
		{
			if (LinkKind != SharingLinkKind.Flexible)
			{
				ULS.SendTraceTag(35005149u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Auditing doesn't support logging on the use of this type of link, {0}.", LinkKind.ToString());
				return;
			}
			operation = SharePointAuditOperation.SecureLinkUsed;
		}
		SPAuditContext sPAuditContext = null;
		sPAuditContext = new SPAuditContext();
		if (!SPUtilityInternal.IsUserAuthenticated || SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
		{
			sPAuditContext.SetCurrentUserAsAnonymous();
		}
		else
		{
			SPSecurity.IdentityLoggingInfo currentIdentityLoggingInfo = SPSecurity.GetCurrentIdentityLoggingInfo();
			if (currentIdentityLoggingInfo != null)
			{
				sPAuditContext.CurrentUserName = currentIdentityLoggingInfo.Name;
				sPAuditContext.CurrentUserKey = currentIdentityLoggingInfo.UserKey;
			}
		}
		SharePointSharingOperationAuditRecord.WriteItem(operation, LinkTargetItem, null, sPAuditContext, ignoreSystemAccount: false);
	}

	internal override bool EnsureCurrentUserAccessToItem(out bool userAddedToLinkGroup)
	{
		return m_shareHandler.EnsureCurrentUserAccessToItem(m_adminWeb, out userAddedToLinkGroup);
	}

	internal override SPSharingLinkRedirectInfo PrepareRedirect()
	{
		if (!m_isValidated)
		{
			throw new InvalidOperationException("Validate should be called before this.");
		}
		SPSharingLinkRedirectInfo sPSharingLinkRedirectInfo = new SPSharingLinkRedirectInfo();
		sPSharingLinkRedirectInfo.Target = SPSharingLinkRedirectTarget.ErrorPage;
		if (ShouldRedirectToLoginPage())
		{
			sPSharingLinkRedirectInfo.Target = SPSharingLinkRedirectTarget.LoginPage;
			return sPSharingLinkRedirectInfo;
		}
		try
		{
			bool flag = false;
			bool flag2 = m_shareHandler.ShouldGivePermissionsToCurrentUser();
			Uri uri = RedirectUrl;
			if (uri != null)
			{
				SPRedirectFlags sPRedirectFlags = SPRedirectFlags.Trusted | SPRedirectFlags.DoNotInitWeb;
				string text = null;
				string text2 = null;
				bool flag3 = false;
				if ((!SPShareByLinkHelper.LinkClaimAnonymousLinkUseSessionFlightEnabled()) ? ((SPUtilityInternal.IsUserAuthenticated && SPContext.Current != null && flag2) || m_shareHandler.IsValidAnonymousFolderLink) : flag2)
				{
					string text3 = null;
					string wopiFrameUrl = null;
					bool flag4 = false;
					bool userAddedToLinkGroup = false;
					SPResourcePath serverRelativePath = null;
					IsDocumentSupportedForWOPI(out wopiFrameUrl, out serverRelativePath);
					text3 = SPResourcePath.GetDecodedUrlOrDefault(serverRelativePath);
					if (EnsureCurrentUserAccessToItem(out userAddedToLinkGroup))
					{
						sPRedirectFlags = SPRedirectFlags.Static | SPRedirectFlags.DoNotInitWeb;
						if (UseUnifiedAppUrl && !base.IsForceDownloadUrl && UnifiedAppUrl != null)
						{
							uri = UnifiedAppUrl;
						}
						else if (ShouldUsePreviewerUrl)
						{
							sPRedirectFlags |= SPRedirectFlags.DoNotEncodeUrl;
							uri = PreviewerUrl;
							text = uri.GetLeftPart(UriPartial.Path);
							text2 = uri.Query.TrimStart('?');
						}
						else if (!string.IsNullOrEmpty(wopiFrameUrl))
						{
							uri = new Uri(wopiFrameUrl);
						}
						else if (IsVisioWebAccessSuported && !base.IsForceDownloadUrl)
						{
							uri = LinkingUri;
							text = SPHttpUtility.UrlPathDecode(uri.GetLeftPart(UriPartial.Path), allowHashParameter: true);
							text2 = uri.Query.TrimStart('?');
						}
						else
						{
							if (ActiveShare.RedirectToModernPreviewer && !base.LinkTargetParam.IsFolder)
							{
								SPListTemplateType sPListTemplateType = SPListTemplateType.InvalidType;
								if (LinkTargetItem != null && LinkTargetItem.ParentList != null)
								{
									sPListTemplateType = LinkTargetItem.ParentList.BaseTemplate;
								}
								ULS.SendTraceTag(36741261u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler:PrepareRedirect: Share created after redirect to previewer flight enabled, but going to download experience.UserWillHavePermissions: {0}, ProgId: {1}, ParentList Template: {2}, WopiAction: {3}", m_hasFullGuestUserPermissions, LinkTargetProgId, sPListTemplateType, WopiAction);
							}
							if (ShouldUseDownloadUrl(out var downloadUrl))
							{
								text = downloadUrl.GetLeftPart(UriPartial.Path);
								text2 = downloadUrl.Query.TrimStart('?');
							}
							else
							{
								sPRedirectFlags |= SPRedirectFlags.DoNotEncodeUrl;
								text = SPHttpUtility.UrlPathEncode(text3, allowHashParameter: false);
								text2 = null;
							}
						}
					}
					else if (LinkKind == SharingLinkKind.OrganizationEdit || LinkKind == SharingLinkKind.OrganizationView)
					{
						flag = true;
						ULS.SendTraceTag(23120079u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GuestAccess.aspx:OnLoad - [Company-Shareable-Links] Logged in user does not have '{0}' access, redirecting to the error page. Object URL: {1}", IsReadWriteRequest ? "Edit" : "Read", text3);
					}
				}
				if (!flag)
				{
					if (text == null)
					{
						sPRedirectFlags |= SPRedirectFlags.DoNotEncodeUrl;
						text = uri.GetLeftPart(UriPartial.Path);
						text2 = uri.Query.TrimStart('?');
					}
					string text4 = "slrid=" + ULS.CorrelationGetVisibleID().ToString();
					text2 = ((text2 != null) ? (text2 + "&" + text4) : text4);
					WriteSharePointAuditRecord();
					sPSharingLinkRedirectInfo.Target = ((!flag) ? SPSharingLinkRedirectTarget.ResourcePage : SPSharingLinkRedirectTarget.ErrorPage);
					sPSharingLinkRedirectInfo.UrlWithoutQueryString = text;
					sPSharingLinkRedirectInfo.QueryString = text2;
					sPSharingLinkRedirectInfo.RedirectFlags = sPRedirectFlags;
					return sPSharingLinkRedirectInfo;
				}
			}
		}
		catch (SPException ex)
		{
			if (ex.ErrorCode != -2147023080)
			{
				throw;
			}
			sPSharingLinkRedirectInfo.Target = SPSharingLinkRedirectTarget.ErrorPage;
			Error = ErrorReason.SessionsOverQuota;
		}
		return sPSharingLinkRedirectInfo;
	}

	private bool ValidateDocumentInternal(SPWeb web)
	{
		if (!base.ParsedParameters.IsShareByLinkRequest)
		{
			ULS.SendTraceTag(21591307u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateDocumentInternal: Not share by link request.");
			throw new InvalidOperationException();
		}
		if (LinkTarget == null)
		{
			ULS.SendTraceTag(25002592u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateDocumentInternal: LinkTarget is null.");
			throw new InvalidOperationException("LinkTarget is null.");
		}
		if (IsAnonymousLink && base.LinkTargetParam.IsFolder && !m_isWopiSupported && !string.IsNullOrEmpty(base.ParsedParameters.AuthKey))
		{
			ULS.SendTraceTag(21591308u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateDocumentInternal: Anonymous link folder is enabled.");
			return true;
		}
		SPListItem sPListItem = ((LinkTarget != null) ? LinkTarget.Item : null);
		if (sPListItem == null)
		{
			ULS.SendTraceTag(20256919u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateDocumentInternal: this.LinkTarget.Item is null.");
			Error = ErrorReason.ItemIsNull;
			return false;
		}
		if (IsAnonymousLink)
		{
			SPBasePermissions sPBasePermissions = (SPBasePermissions)(m_shareHandler.IsReadWriteRequest ? 4 : 1);
			if (m_shareHandler.GuestUserToken == null)
			{
				ULS.SendTraceTag(21591309u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.ValidateDocumentInternal: User token is missing.");
			}
			SPBasePermissions permissions;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
			{
				permissions = SPUtility.GetPermissions(m_shareHandler.GuestUserToken, sPListItem);
			}
			if ((permissions & sPBasePermissions) != sPBasePermissions)
			{
				ULS.SendTraceTag(20256920u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.ValidateDocumentInternal: Guest user doesn't have permissions, document was probably unshared or someone is trying invalid URLs. Asking: '{0}', Has: '{1}'.", sPBasePermissions, permissions);
				Error = ErrorReason.GuestUserInvalidPermissions;
				return false;
			}
			ULS.SendTraceTag(21591310u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ValidateDocumentInternal: User has permissions. Asking: '{0}', Has: '{1}'.", sPBasePermissions, permissions);
		}
		return true;
	}

	private Uri RedirectUrlForFile(SPWeb web, int userId, int groupId)
	{
		if (LinkTarget != null && LinkTarget.Item != null && LinkTarget.Item.File != null && web != null && Regex.IsMatch(Path.GetExtension(LinkTarget.Item.File.Name), "(vsdm|vsdx|vdw)$", RegexOptions.IgnoreCase))
		{
			m_isVisioWebAccessSupported = true;
		}
		if (ActiveShare != null && m_shareHandler.IsLinkClaimAnonymousLink)
		{
			if (SPShareByLinkHelper.GenerateShareTokenURLsFlightEnabled())
			{
				return SPLinkUriBuilder.MakeShareTokenLinkUri(ActiveShare, SPLinkUriBuilder.TargetPages.DownloadPage);
			}
			return SPLinkUriBuilder.MakeAuthKeyLinkUri(web, m_shareHandler.IsReadWriteRequest, base.SharedObjectParam.IsFolder, base.SharedObjectParam.UniqueId, Expiration, m_shareHandler.SharingType, ActiveShare.AuthKey, SPLinkUriBuilder.TargetPages.DownloadPage);
		}
		return SPShareByLinkHelper.FormDownloadLink(web, m_shareHandler.IsReadWriteRequest, base.SharedObjectParam.IsFolder, base.SharedObjectParam.UniqueId, userId, groupId, Expiration, m_shareHandler.SharingType);
	}

	private bool RedirectToPreviewerForWopiFiles()
	{
		SPContext current = SPContext.Current;
		bool flag = false;
		if ((WopiAction == SPWOPIAction.View || WopiAction == SPWOPIAction.Default) && current != null && LinkTarget != null && LinkTarget.Item != null && LinkTarget.Item.ParentList != null && (LinkTarget.Item.ParentList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary || VariantConfiguration.IsExpFeatureToggleEnabled(current, ExpFeatureId.EnableWrsPreviewOutsideODB)) && LinkTarget != null && LinkTarget.Web != null)
		{
			SPWeb web = LinkTarget.Web;
			string text = LinkTarget.ProgID;
			if (text == null)
			{
				text = string.Empty;
			}
			SPUtility.GetIconAndControl(web, LinkTarget.Item.Url, text, IconSize.Size16, out var _, out var _, out var strOpenApp);
			switch (strOpenApp)
			{
			case "ms-word":
				return VariantConfiguration.IsExpFeatureToggleEnabled(current, ExpFeatureId.EnableWordWrsPreview);
			case "ms-powerpoint":
				return VariantConfiguration.IsExpFeatureToggleEnabled(current, ExpFeatureId.EnablePowerPointWrsPreview);
			case "ms-excel":
				return VariantConfiguration.IsExpFeatureToggleEnabled(current, ExpFeatureId.EnableOneUpExcelPreview);
			case "ms-visio":
			case "onenote|UsePlain":
			case "ms-access":
			case "ms-project":
			case "ms-publisher":
			case "":
				return false;
			default:
				ULS.SendTraceTag(22053834u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.UsePreviewerForWopiFiles: Encountered an unknown open app string: '{0}'.", strOpenApp);
				return false;
			}
		}
		return false;
	}

	private string AppendWacDataList(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return url;
		}
		return AppendWacDataList(new Uri(url)).AbsoluteUri;
	}

	private Uri AppendWacDataList(Uri url)
	{
		NameValueCollection wacDataList = WopiOM.ParseWacDataList(base.Context.Request.QueryString, includeEmbedPageParams: true);
		return AppendWacDataList(url, wacDataList);
	}

	private Uri AppendWacDataList(Uri url, NameValueCollection wacDataList)
	{
		if (url == null || wacDataList == null || wacDataList.Count == 0)
		{
			return url;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string empty = string.Empty;
		foreach (string key in wacDataList.Keys)
		{
			empty = ((stringBuilder.Length == 0) ? "{0}={1}" : "&{0}={1}");
			stringBuilder.AppendFormat(empty, SPHttpUtility.UrlKeyValueEncode(key), SPHttpUtility.UrlKeyValueEncode(wacDataList[key]));
		}
		UriBuilder uriBuilder = new UriBuilder(url);
		if (uriBuilder.Query.Length > 1)
		{
			uriBuilder.Query = uriBuilder.Query.Substring(1) + "&" + stringBuilder.ToString();
		}
		else
		{
			uriBuilder.Query = stringBuilder.ToString();
		}
		return uriBuilder.Uri;
	}

	private bool ShouldRedirectToLoginPage()
	{
		if (ActiveShare != null && !ActiveShare.AllowAnonymous && (!SPUtilityInternal.IsUserAuthenticated || SPGuestSharingHandler.IsCurrentUserAnonymousGuest()))
		{
			return true;
		}
		return false;
	}

	private bool UserHasPermissions(SPBasePermissions permissionMask)
	{
		if (SPUtilityInternal.IsUserAuthenticated && base.ContextWeb.DoesUserHavePermissions(permissionMask))
		{
			return true;
		}
		bool flag = false;
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.Open | SPBasePermissions.EnumeratePermissions))
		{
			SPRoleDefinition byType = base.ContextWeb.RoleDefinitions.GetByType(SPRoleType.Guest);
			return (byType.BasePermissions & permissionMask) == permissionMask;
		}
	}

	private bool IsLinkTargetDescendantOf(ISPShareableByLinkObject sharedObject)
	{
		SPFolder sPFolder = m_linkTarget as SPFolder;
		if (sPFolder == null)
		{
			sPFolder = ((SPFile)m_linkTarget).ParentFolder;
		}
		while (sPFolder != null && sPFolder.UniqueId != sharedObject.UniqueId && (sPFolder.ParentFolder == null || !(sPFolder.UniqueId == sPFolder.ParentFolder.UniqueId)))
		{
			sPFolder = sPFolder.ParentFolder;
		}
		if (sPFolder != null)
		{
			return sPFolder.UniqueId == sharedObject.UniqueId;
		}
		return false;
	}
}
