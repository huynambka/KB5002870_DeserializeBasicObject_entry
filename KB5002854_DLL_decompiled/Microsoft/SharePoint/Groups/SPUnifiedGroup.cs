using System;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Groups;

public static class SPUnifiedGroup
{
	private const string LAST_GROUP_SITE_PRIVACY_UPDATED = "LastGroupSitePrivacyUpdated";

	private static readonly Guid SetGroupSitePrivacyReliabilityFixesKillSwitch = new Guid("CA24DCEC-39D8-4147-9EBB-2BDE0D27BC6A");

	internal static bool IsUnifiedGroup(PickerEntity entity)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(6334337u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsUnifiedGroup: Supplied picker entity was null. Throwing exception.");
			throw new ArgumentNullException("entity");
		}
		bool result = false;
		if (entity.Claim == null)
		{
			ULS.SendTraceTag(6334338u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsUnifiedGroup: Supplied picker entity claim was null.");
		}
		else
		{
			result = FederatedDirectoryUtilities.IsClaimResolvableByFederatedDirectoryClaimProvider(entity.Claim);
			ULS.SendTraceTag(6334339u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "IsUnifiedGroup: Checked if the supplied entity was a unified group. Picker entity claim: '{0}' Unified group: '{1}'.", entity.Claim.ToString(full: true), result.ToString(CultureInfo.InvariantCulture));
		}
		return result;
	}

	internal static bool IsUnifiedGroup(SPPrincipal principal)
	{
		if (principal == null)
		{
			ULS.SendTraceTag(6334340u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsUnifiedGroup: Supplied SPPrincipal was null. Throwing exception.");
			throw new ArgumentNullException("principal");
		}
		return IsUnifiedGroup(principal.LoginName);
	}

	internal static bool IsUnifiedGroup(string loginName)
	{
		bool result = false;
		if (string.IsNullOrEmpty(loginName))
		{
			ULS.SendTraceTag(6334341u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsUnifiedGroup: Supplied SPPrincipal login name was null or empty. LoginName: '{0}'.", loginName ?? "Null");
		}
		else
		{
			try
			{
				SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(loginName);
				if (sPClaim == null)
				{
					ULS.SendTraceTag(6334342u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsUnifiedGroup: SPClaimEncodingManager.DecodeClaim returned a null claim. Will return false. SPPrincipal login name: '{0}'.", loginName);
				}
				else
				{
					result = FederatedDirectoryUtilities.IsClaimResolvableByFederatedDirectoryClaimProvider(sPClaim);
					ULS.SendTraceTag(6334343u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "IsUnifiedGroup: Checked if the supplied SPPrincipal was a unified group. SPPrincipal login name: '{0}' Claim: '{1}' Unified group: '{2}'.", loginName, sPClaim.ToString(full: true), result.ToString(CultureInfo.InvariantCulture));
				}
			}
			catch (Exception ex)
			{
				result = false;
				ULS.SendTraceTag(6334344u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsUnifiedGroup: Caught exception decoding claim. Will return false. SPPrincipal login name: '{0}' Exception: '{1}'.", loginName, ex.ToString());
			}
		}
		return result;
	}

	internal static bool SetSPSitePermissions(SPSite site, string everyonePrincipalLoginName, UnifiedGroupVisibilityType visibilityType, Guid groupId, string groupDisplayName, bool visitorsNotMembers = false, string groupNotes = "")
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (string.IsNullOrEmpty(everyonePrincipalLoginName))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "everyonePrincipalLoginName"), "everyonePrincipalLoginName");
		}
		if (groupId == Guid.Empty)
		{
			ULS.SendTraceTag(5871064u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, "The supplied group ID was the empty GUID.");
		}
		if (string.IsNullOrEmpty(groupDisplayName))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "groupDisplayName"), "groupDisplayName");
		}
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb == null)
		{
			ULS.SendTraceTag(5871065u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "SPSite root web was null. Site URL: {0}", site.Url);
			return false;
		}
		rootWeb.CreateDefaultAssociatedGroups(null, null, rootWeb.Title);
		SPGroup associatedOwnerGroup = rootWeb.AssociatedOwnerGroup;
		SPGroup associatedMemberGroup = rootWeb.AssociatedMemberGroup;
		SPGroup associatedVisitorGroup = rootWeb.AssociatedVisitorGroup;
		if (associatedOwnerGroup == null || associatedMemberGroup == null || associatedVisitorGroup == null)
		{
			ULS.SendTraceTag(5871066u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "An SPSite built in group was null. Cannot complete the setup of the group site. Url: {0}. Owners: {1} Members: {2} Visitors: {3}", site.Url, (associatedOwnerGroup == null) ? "Null" : "Present", (associatedMemberGroup == null) ? "Null" : "Present", (associatedVisitorGroup == null) ? "Null" : "Present");
			return false;
		}
		string groupLinkLoginName = GetGroupLinkLoginName(UserToGroupLinkType.Member, groupId);
		if (string.IsNullOrEmpty(groupLinkLoginName))
		{
			ULS.SendTraceTag(5871067u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Member login name was null or empty. Cannot complete the setup of the group site. Url: {0}. Login: {1}", site.Url, (groupLinkLoginName == null) ? "Null" : "Empty");
			return false;
		}
		if (visitorsNotMembers)
		{
			if (associatedMemberGroup.Users.GetByLoginNoThrow(groupLinkLoginName) != null)
			{
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836678u), ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "ReadOnlyGroupMembers: Removing members claim for group {0} from the Members SPGroup of web {1}", groupId, site.Url);
				associatedMemberGroup.Users.Remove(groupLinkLoginName);
			}
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836679u), ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Setting members claim for group {0} in the Visitors SPGroup of web {1}", groupId, site.Url);
			associatedVisitorGroup.Users.Add(groupLinkLoginName, null, groupDisplayName, groupNotes);
		}
		else
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836680u), ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Setting members claim for group {0} in the Members SPGroup of web {1}", groupId, site.Url);
			associatedMemberGroup.Users.Add(groupLinkLoginName, null, groupDisplayName, groupNotes);
		}
		string groupLinkLoginName2 = GetGroupLinkLoginName(UserToGroupLinkType.Owner, groupId);
		if (string.IsNullOrEmpty(groupLinkLoginName2))
		{
			ULS.SendTraceTag(5871068u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Owner login name was null or empty. Cannot complete the setup of the group site. Url: {0}. Login: {1}", site.Url, (groupLinkLoginName2 == null) ? "Null" : "Empty");
			return false;
		}
		associatedOwnerGroup.Users.Add(groupLinkLoginName2, null, groupDisplayName, groupNotes);
		SPUser byLoginNoThrow = associatedOwnerGroup.Users.GetByLoginNoThrow(groupLinkLoginName2);
		if (byLoginNoThrow == null)
		{
			ULS.SendTraceTag(5871069u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Could not get owner user although we just created it. Cannot complete the setup of the group site. Url: {0}. Login: {1}", site.Url, groupLinkLoginName2);
			return false;
		}
		byLoginNoThrow.IsHidden = true;
		byLoginNoThrow.Update();
		site.Owner = byLoginNoThrow;
		ULS.SendTraceTag(6386122u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "Assigning site collection owner. Url: {0}. Login: {1}.", site.Url, byLoginNoThrow);
		return TrySetGroupSitePrivacy(site, everyonePrincipalLoginName, visibilityType, visitorsNotMembers);
	}

	internal static bool TrySetGroupSitePrivacy(SPSite site, string everyonePrincipalLoginName, UnifiedGroupVisibilityType visibilityType, bool visitorsNotMembers)
	{
		bool result = false;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TrySetGroupSitePrivacy", TaggingUtilities.ReserveTag(17637404u), TaggingUtilities.ReserveTag(17637405u), TaggingUtilities.ReserveTag(17637406u)))
		{
			try
			{
				SPWeb rootWeb = site.RootWeb;
				if (!SPKillSwitch.IsActivated(SetGroupSitePrivacyReliabilityFixesKillSwitch, "03/14/2018", "SetGroupSitePrivacyReliabilityFixes"))
				{
					rootWeb.CreateDefaultAssociatedGroups(null, null, rootWeb.Title);
				}
				SPGroup associatedMemberGroup = rootWeb.AssociatedMemberGroup;
				SPGroup associatedVisitorGroup = rootWeb.AssociatedVisitorGroup;
				SPUser sPUser = rootWeb.EnsureUser(everyonePrincipalLoginName);
				if (sPUser == null)
				{
					ULS.SendTraceTag(17637407u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "The supplied 'everyone' principal login was not found in the group SPSite. Cannot complete the setup of the group site. Url: {0}. Everyone login: {1}", site.Url, everyonePrincipalLoginName);
					result = false;
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17637408u), "TrySetGroupSitePrivacy: could not find 'everyone' user " + everyonePrincipalLoginName);
				}
				else
				{
					switch (visibilityType)
					{
					case UnifiedGroupVisibilityType.Private:
						EnsureUserNotInSPGroup(associatedMemberGroup, sPUser);
						EnsureUserNotInSPGroup(associatedVisitorGroup, sPUser);
						rootWeb.Site.IsPrivateGroup = true;
						rootWeb.AllProperties["GroupType"] = "Private";
						SetLastGroupSitePrivacyUpdated(site);
						rootWeb.Update();
						result = true;
						sPReliabilityMonitor.Success();
						break;
					case UnifiedGroupVisibilityType.Public:
						if (visitorsNotMembers)
						{
							associatedVisitorGroup.AddUser(sPUser);
							EnsureUserNotInSPGroup(associatedMemberGroup, sPUser);
						}
						else
						{
							associatedMemberGroup.AddUser(sPUser);
							EnsureUserNotInSPGroup(associatedVisitorGroup, sPUser);
						}
						rootWeb.Site.IsPrivateGroup = false;
						rootWeb.AllProperties["GroupType"] = "Public";
						SetLastGroupSitePrivacyUpdated(site);
						rootWeb.Update();
						result = true;
						sPReliabilityMonitor.Success();
						break;
					default:
						ULS.SendTraceTag(17637409u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Received an unexpected unified group visibility type. Don't know what rights to grant to the 'everyone' user. Url: {0}. Visibility type: {1} Everyone login: {2}", site.Url, visibilityType.ToString(), everyonePrincipalLoginName);
						result = false;
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17637410u), "TrySetGroupSitePrivacy: unknown visibilityType " + visibilityType);
						break;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(17637411u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ex);
				result = false;
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17637440u), "TrySetGroupSitePrivacy: unknown failure");
				Type type = ex.GetType();
				if (type.Equals(typeof(StackOverflowException)) || type.Equals(typeof(OutOfMemoryException)) || type.Equals(typeof(InvalidProgramException)) || type.Equals(typeof(ThreadAbortException)))
				{
					throw;
				}
			}
		}
		return result;
	}

	internal static DateTime GetLastGroupSitePrivacyUpdated(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		string text = rootWeb.AllProperties["LastGroupSitePrivacyUpdated"] as string;
		if (!string.IsNullOrEmpty(text) && long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture.NumberFormat, out var result))
		{
			return new DateTime(result, DateTimeKind.Utc);
		}
		return DateTime.MinValue;
	}

	internal static void SetLastGroupSitePrivacyUpdated(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		string value = DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture.NumberFormat);
		rootWeb.AllProperties["LastGroupSitePrivacyUpdated"] = value;
	}

	private static void EnsureUserNotInSPGroup(SPGroup group, SPUser user)
	{
		if (!SPKillSwitch.IsActivated(SetGroupSitePrivacyReliabilityFixesKillSwitch, "03/14/2018", "SetGroupSitePrivacyReliabilityFixes") && group == null)
		{
			ULS.SendTraceTag(36549638u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.High, "Invalid SPGroup");
			throw new ArgumentNullException("group");
		}
		if (!SPKillSwitch.IsActivated(SetGroupSitePrivacyReliabilityFixesKillSwitch, "03/14/2018", "SetGroupSitePrivacyReliabilityFixes") && user == null)
		{
			ULS.SendTraceTag(36549639u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.High, "Invalid SPUser");
			throw new ArgumentNullException("user");
		}
		if (group.Users.GetByIDNoThrow(user.ID) != null)
		{
			ULS.SendTraceTag(17637441u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "Removing user {0} from group {1}", user.ToString(), group.ToString());
			group.RemoveUser(user);
		}
		else
		{
			ULS.SendTraceTag(17637442u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "User {0} was not in group {1}", user.ToString(), group.ToString());
		}
	}

	internal static SPClaim GetClaim(Guid groupId, UserToGroupLinkType linkType)
	{
		string claimValue = GetClaimValue(groupId, linkType);
		if (string.IsNullOrEmpty(claimValue))
		{
			ULS.SendTraceTag(5871072u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "SPClaim value is null or empty. Returning a null SPClaim. GroupId: {0} Link type: {1} SPClaim value: {2}", groupId.ToString(), linkType.ToString(), (claimValue == null) ? "Null" : "Empty");
			return null;
		}
		return new SPClaim(FederatedDirectoryUtilities.UnifiedGroupClaimType, claimValue, FederatedDirectoryUtilities.UnifiedGroupClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, FederatedDirectoryUtilities.ClaimProviderInternalName));
	}

	internal static bool TryParseClaim(SPClaim groupLinkClaim, out Guid groupId, out UserToGroupLinkType linkType)
	{
		groupId = Guid.Empty;
		linkType = UserToGroupLinkType.Member;
		try
		{
			if (groupLinkClaim == null)
			{
				ULS.SendTraceTag(5871073u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Supplied claim is null.");
				return false;
			}
			string issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(groupLinkClaim.OriginalIssuer);
			if (groupLinkClaim.ClaimType != FederatedDirectoryUtilities.UnifiedGroupClaimType || !SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.ClaimProvider, groupLinkClaim.OriginalIssuer) || !string.Equals(issuerIdentifier, FederatedDirectoryUtilities.ClaimProviderInternalName, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(5871074u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Supplied claim has an unexpected type or original issuer. Claim: {0}", groupLinkClaim.ToString(full: true));
				return false;
			}
			if (string.IsNullOrEmpty(groupLinkClaim.Value))
			{
				ULS.SendTraceTag(5871075u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "SPClaim value is null or empty! Claim: '{0}' Value: {1}", groupLinkClaim.ToString(full: true), (groupLinkClaim.Value == null) ? "Null" : "Empty");
				return false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5871104u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Caught exception parsing claim. Claim: {0} Exception: {1}", groupLinkClaim.ToString(full: true), ex.ToString());
			return false;
		}
		return TryParseClaim(groupLinkClaim.Value, out groupId, out linkType);
	}

	internal static bool TryParseClaim(string groupLinkClaimValue, out Guid groupId, out UserToGroupLinkType linkType)
	{
		groupId = Guid.Empty;
		linkType = UserToGroupLinkType.Member;
		try
		{
			if (string.IsNullOrEmpty(groupLinkClaimValue))
			{
				ULS.SendTraceTag(5871105u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Supplied claim value is null or empty. Claim value: {0}", (groupLinkClaimValue == null) ? "Null" : "Empty");
				return false;
			}
			if (!groupLinkClaimValue.Contains('_'.ToString()))
			{
				if (!Guid.TryParse(groupLinkClaimValue, out groupId))
				{
					ULS.SendTraceTag(5871106u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "Unified group claim value is not a GUID so this claim does not represent a unified group link. Returning false. Claim: '{0}'", groupLinkClaimValue);
					return false;
				}
				linkType = UserToGroupLinkType.Member;
				ULS.SendTraceTag(5871107u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Successfully parsed group ID out of membership claim value. Claim: '{0}' Group ID: {1} Link Type: {2}", groupLinkClaimValue, groupId.ToString(), linkType.ToString());
				return true;
			}
			string[] array = groupLinkClaimValue.Split('_');
			if (array == null || array.Length != 2)
			{
				ULS.SendTraceTag(5871108u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Unified group claim tuple is malformed. Claim: '{0}'", groupLinkClaimValue);
				return false;
			}
			if (!Guid.TryParse(array[0], out groupId))
			{
				ULS.SendTraceTag(5871109u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Failed to parse GUID out of claim value tuple. Claim: '{0}'", groupLinkClaimValue);
				return false;
			}
			if (!Constants.ClaimValueToLinkTypeMap.ContainsKey(array[1]))
			{
				ULS.SendTraceTag(5871110u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Failed to parse link type out of claim value tuple. Claim: '{0}'", groupLinkClaimValue);
				return false;
			}
			linkType = Constants.ClaimValueToLinkTypeMap[array[1]];
			if (!Constants.LinkTypeToFederatedDirectoryLinkTypeMap.ContainsKey(linkType))
			{
				ULS.SendTraceTag(6333153u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "TryParseClaim: Output link type is not in the link type map. Returning false. Claim: '{0}' Group ID: {1} Link Type: {2}", groupLinkClaimValue, groupId.ToString(), linkType.ToString());
				return false;
			}
			ULS.SendTraceTag(5871111u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Successfully parsed group ID and link type out of claim value tuple. Claim: '{0}' Group ID: {1} Link Type: {2}", groupLinkClaimValue, groupId.ToString(), linkType.ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5871112u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Caught exception parsing claim. Claim: {0} Exception: {1}", groupLinkClaimValue, ex.ToString());
			return false;
		}
		return true;
	}

	public static string GetGroupLinkLoginName(UserToGroupLinkType linkType, Guid groupId)
	{
		SPClaim claim = GetClaim(groupId, linkType);
		if (claim == null)
		{
			ULS.SendTraceTag(5871113u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Group claim was null. Group Id: {0} Link Type: {1}", groupId.ToString(), linkType.ToString());
			return null;
		}
		return SPClaimEncodingManager.EncodeClaim(claim);
	}

	private static string GetClaimValue(Guid groupId, UserToGroupLinkType linkType)
	{
		if (groupId == Guid.Empty)
		{
			ULS.SendTraceTag(5871114u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, "Supplied group ID is the empty GUID. Link type: {0}", linkType.ToString());
		}
		string empty = string.Empty;
		if (linkType == UserToGroupLinkType.Member)
		{
			return groupId.ToString();
		}
		if (!Constants.LinkTypeToClaimValueMap.ContainsKey(linkType))
		{
			ULS.SendTraceTag(5871116u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Link type map does not contain an entry for the supplied link type. Link type: {0} Group Id: {1}", linkType.ToString(), groupId.ToString());
			return null;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3]
		{
			groupId.ToString(),
			'_'.ToString(),
			Constants.LinkTypeToClaimValueMap[linkType]
		});
	}
}
