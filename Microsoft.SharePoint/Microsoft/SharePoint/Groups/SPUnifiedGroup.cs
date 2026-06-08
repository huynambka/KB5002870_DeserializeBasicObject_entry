using System;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Groups
{
	// Token: 0x02001ACF RID: 6863
	public static class SPUnifiedGroup
	{
		// Token: 0x060111E8 RID: 70120 RVA: 0x006A1E9C File Offset: 0x006A009C
		internal static bool IsUnifiedGroup(PickerEntity entity)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(6334337U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsUnifiedGroup: Supplied picker entity was null. Throwing exception.");
				throw new ArgumentNullException("entity");
			}
			bool flag = false;
			if (entity.Claim == null)
			{
				ULS.SendTraceTag(6334338U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsUnifiedGroup: Supplied picker entity claim was null.");
			}
			else
			{
				flag = FederatedDirectoryUtilities.IsClaimResolvableByFederatedDirectoryClaimProvider(entity.Claim);
				ULS.SendTraceTag(6334339U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "IsUnifiedGroup: Checked if the supplied entity was a unified group. Picker entity claim: '{0}' Unified group: '{1}'.", new object[]
				{
					entity.Claim.ToString(true),
					flag.ToString(CultureInfo.InvariantCulture)
				});
			}
			return flag;
		}

		// Token: 0x060111E9 RID: 70121 RVA: 0x006A1F38 File Offset: 0x006A0138
		internal static bool IsUnifiedGroup(SPPrincipal principal)
		{
			if (principal == null)
			{
				ULS.SendTraceTag(6334340U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsUnifiedGroup: Supplied SPPrincipal was null. Throwing exception.");
				throw new ArgumentNullException("principal");
			}
			return SPUnifiedGroup.IsUnifiedGroup(principal.LoginName);
		}

		// Token: 0x060111EA RID: 70122 RVA: 0x006A1F78 File Offset: 0x006A0178
		internal static bool IsUnifiedGroup(string loginName)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(loginName))
			{
				ULS.SendTraceTag(6334341U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsUnifiedGroup: Supplied SPPrincipal login name was null or empty. LoginName: '{0}'.", new object[] { loginName ?? "Null" });
			}
			else
			{
				try
				{
					SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(loginName);
					if (spclaim == null)
					{
						ULS.SendTraceTag(6334342U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsUnifiedGroup: SPClaimEncodingManager.DecodeClaim returned a null claim. Will return false. SPPrincipal login name: '{0}'.", new object[] { loginName });
					}
					else
					{
						flag = FederatedDirectoryUtilities.IsClaimResolvableByFederatedDirectoryClaimProvider(spclaim);
						ULS.SendTraceTag(6334343U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "IsUnifiedGroup: Checked if the supplied SPPrincipal was a unified group. SPPrincipal login name: '{0}' Claim: '{1}' Unified group: '{2}'.", new object[]
						{
							loginName,
							spclaim.ToString(true),
							flag.ToString(CultureInfo.InvariantCulture)
						});
					}
				}
				catch (Exception ex)
				{
					flag = false;
					ULS.SendTraceTag(6334344U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "IsUnifiedGroup: Caught exception decoding claim. Will return false. SPPrincipal login name: '{0}' Exception: '{1}'.", new object[]
					{
						loginName,
						ex.ToString()
					});
				}
			}
			return flag;
		}

		// Token: 0x060111EB RID: 70123 RVA: 0x006A2080 File Offset: 0x006A0280
		internal static bool SetSPSitePermissions(SPSite site, string everyonePrincipalLoginName, UnifiedGroupVisibilityType visibilityType, Guid groupId, string groupDisplayName, bool visitorsNotMembers = false, string groupNotes = "")
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (string.IsNullOrEmpty(everyonePrincipalLoginName))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "everyonePrincipalLoginName" }), "everyonePrincipalLoginName");
			}
			if (groupId == Guid.Empty)
			{
				ULS.SendTraceTag(5871064U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, "The supplied group ID was the empty GUID.");
			}
			if (string.IsNullOrEmpty(groupDisplayName))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "groupDisplayName" }), "groupDisplayName");
			}
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb == null)
			{
				ULS.SendTraceTag(5871065U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "SPSite root web was null. Site URL: {0}", new object[] { site.Url });
				return false;
			}
			rootWeb.CreateDefaultAssociatedGroups(null, null, rootWeb.Title);
			SPGroup associatedOwnerGroup = rootWeb.AssociatedOwnerGroup;
			SPGroup associatedMemberGroup = rootWeb.AssociatedMemberGroup;
			SPGroup associatedVisitorGroup = rootWeb.AssociatedVisitorGroup;
			if (associatedOwnerGroup == null || associatedMemberGroup == null || associatedVisitorGroup == null)
			{
				ULS.SendTraceTag(5871066U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "An SPSite built in group was null. Cannot complete the setup of the group site. Url: {0}. Owners: {1} Members: {2} Visitors: {3}", new object[]
				{
					site.Url,
					(associatedOwnerGroup == null) ? "Null" : "Present",
					(associatedMemberGroup == null) ? "Null" : "Present",
					(associatedVisitorGroup == null) ? "Null" : "Present"
				});
				return false;
			}
			string groupLinkLoginName = SPUnifiedGroup.GetGroupLinkLoginName(UserToGroupLinkType.Member, groupId);
			if (string.IsNullOrEmpty(groupLinkLoginName))
			{
				ULS.SendTraceTag(5871067U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Member login name was null or empty. Cannot complete the setup of the group site. Url: {0}. Login: {1}", new object[]
				{
					site.Url,
					(groupLinkLoginName == null) ? "Null" : "Empty"
				});
				return false;
			}
			if (visitorsNotMembers)
			{
				if (associatedMemberGroup.Users.GetByLoginNoThrow(groupLinkLoginName) != null)
				{
					ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836678U), ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "ReadOnlyGroupMembers: Removing members claim for group {0} from the Members SPGroup of web {1}", new object[] { groupId, site.Url });
					associatedMemberGroup.Users.Remove(groupLinkLoginName);
				}
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836679U), ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Setting members claim for group {0} in the Visitors SPGroup of web {1}", new object[] { groupId, site.Url });
				associatedVisitorGroup.Users.Add(groupLinkLoginName, null, groupDisplayName, groupNotes);
			}
			else
			{
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836680U), ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Setting members claim for group {0} in the Members SPGroup of web {1}", new object[] { groupId, site.Url });
				associatedMemberGroup.Users.Add(groupLinkLoginName, null, groupDisplayName, groupNotes);
			}
			string groupLinkLoginName2 = SPUnifiedGroup.GetGroupLinkLoginName(UserToGroupLinkType.Owner, groupId);
			if (string.IsNullOrEmpty(groupLinkLoginName2))
			{
				ULS.SendTraceTag(5871068U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Owner login name was null or empty. Cannot complete the setup of the group site. Url: {0}. Login: {1}", new object[]
				{
					site.Url,
					(groupLinkLoginName2 == null) ? "Null" : "Empty"
				});
				return false;
			}
			associatedOwnerGroup.Users.Add(groupLinkLoginName2, null, groupDisplayName, groupNotes);
			SPUser byLoginNoThrow = associatedOwnerGroup.Users.GetByLoginNoThrow(groupLinkLoginName2);
			if (byLoginNoThrow == null)
			{
				ULS.SendTraceTag(5871069U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Could not get owner user although we just created it. Cannot complete the setup of the group site. Url: {0}. Login: {1}", new object[] { site.Url, groupLinkLoginName2 });
				return false;
			}
			byLoginNoThrow.IsHidden = true;
			byLoginNoThrow.Update();
			site.Owner = byLoginNoThrow;
			ULS.SendTraceTag(6386122U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "Assigning site collection owner. Url: {0}. Login: {1}.", new object[] { site.Url, byLoginNoThrow });
			return SPUnifiedGroup.TrySetGroupSitePrivacy(site, everyonePrincipalLoginName, visibilityType, visitorsNotMembers);
		}

		// Token: 0x060111EC RID: 70124 RVA: 0x006A2430 File Offset: 0x006A0630
		internal static bool TrySetGroupSitePrivacy(SPSite site, string everyonePrincipalLoginName, UnifiedGroupVisibilityType visibilityType, bool visitorsNotMembers)
		{
			bool flag = false;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("TrySetGroupSitePrivacy", TaggingUtilities.ReserveTag(17637404U), TaggingUtilities.ReserveTag(17637405U), TaggingUtilities.ReserveTag(17637406U), SPLogType.Engagement, null))
			{
				try
				{
					SPWeb rootWeb = site.RootWeb;
					if (!SPKillSwitch.IsActivated(SPUnifiedGroup.SetGroupSitePrivacyReliabilityFixesKillSwitch, "03/14/2018", "SetGroupSitePrivacyReliabilityFixes"))
					{
						rootWeb.CreateDefaultAssociatedGroups(null, null, rootWeb.Title);
					}
					SPGroup associatedMemberGroup = rootWeb.AssociatedMemberGroup;
					SPGroup associatedVisitorGroup = rootWeb.AssociatedVisitorGroup;
					SPUser spuser = rootWeb.EnsureUser(everyonePrincipalLoginName);
					if (spuser == null)
					{
						ULS.SendTraceTag(17637407U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "The supplied 'everyone' principal login was not found in the group SPSite. Cannot complete the setup of the group site. Url: {0}. Everyone login: {1}", new object[] { site.Url, everyonePrincipalLoginName });
						flag = false;
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17637408U), "TrySetGroupSitePrivacy: could not find 'everyone' user " + everyonePrincipalLoginName, null);
					}
					else
					{
						switch (visibilityType)
						{
						case UnifiedGroupVisibilityType.Public:
							if (visitorsNotMembers)
							{
								associatedVisitorGroup.AddUser(spuser);
								SPUnifiedGroup.EnsureUserNotInSPGroup(associatedMemberGroup, spuser);
							}
							else
							{
								associatedMemberGroup.AddUser(spuser);
								SPUnifiedGroup.EnsureUserNotInSPGroup(associatedVisitorGroup, spuser);
							}
							rootWeb.Site.IsPrivateGroup = new bool?(false);
							rootWeb.AllProperties["GroupType"] = "Public";
							SPUnifiedGroup.SetLastGroupSitePrivacyUpdated(site);
							rootWeb.Update();
							flag = true;
							spreliabilityMonitor.Success(null);
							goto IL_01FC;
						case UnifiedGroupVisibilityType.Private:
							SPUnifiedGroup.EnsureUserNotInSPGroup(associatedMemberGroup, spuser);
							SPUnifiedGroup.EnsureUserNotInSPGroup(associatedVisitorGroup, spuser);
							rootWeb.Site.IsPrivateGroup = new bool?(true);
							rootWeb.AllProperties["GroupType"] = "Private";
							SPUnifiedGroup.SetLastGroupSitePrivacyUpdated(site);
							rootWeb.Update();
							flag = true;
							spreliabilityMonitor.Success(null);
							goto IL_01FC;
						}
						ULS.SendTraceTag(17637409U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Received an unexpected unified group visibility type. Don't know what rights to grant to the 'everyone' user. Url: {0}. Visibility type: {1} Everyone login: {2}", new object[]
						{
							site.Url,
							visibilityType.ToString(),
							everyonePrincipalLoginName
						});
						flag = false;
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17637410U), "TrySetGroupSitePrivacy: unknown visibilityType " + visibilityType.ToString(), null);
					}
					IL_01FC:;
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(17637411U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ex);
					flag = false;
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17637440U), "TrySetGroupSitePrivacy: unknown failure", null);
					Type type = ex.GetType();
					if (type.Equals(typeof(StackOverflowException)) || type.Equals(typeof(OutOfMemoryException)) || type.Equals(typeof(InvalidProgramException)) || type.Equals(typeof(ThreadAbortException)))
					{
						throw;
					}
				}
			}
			return flag;
		}

		// Token: 0x060111ED RID: 70125 RVA: 0x006A2704 File Offset: 0x006A0904
		internal static DateTime GetLastGroupSitePrivacyUpdated(SPSite site)
		{
			SPWeb rootWeb = site.RootWeb;
			string text = rootWeb.AllProperties["LastGroupSitePrivacyUpdated"] as string;
			long num;
			if (!string.IsNullOrEmpty(text) && long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture.NumberFormat, out num))
			{
				return new DateTime(num, DateTimeKind.Utc);
			}
			return DateTime.MinValue;
		}

		// Token: 0x060111EE RID: 70126 RVA: 0x006A2758 File Offset: 0x006A0958
		internal static void SetLastGroupSitePrivacyUpdated(SPSite site)
		{
			SPWeb rootWeb = site.RootWeb;
			string text = DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture.NumberFormat);
			rootWeb.AllProperties["LastGroupSitePrivacyUpdated"] = text;
		}

		// Token: 0x060111EF RID: 70127 RVA: 0x006A27A0 File Offset: 0x006A09A0
		private static void EnsureUserNotInSPGroup(SPGroup group, SPUser user)
		{
			if (!SPKillSwitch.IsActivated(SPUnifiedGroup.SetGroupSitePrivacyReliabilityFixesKillSwitch, "03/14/2018", "SetGroupSitePrivacyReliabilityFixes") && group == null)
			{
				ULS.SendTraceTag(36549638U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.High, "Invalid SPGroup");
				throw new ArgumentNullException("group");
			}
			if (!SPKillSwitch.IsActivated(SPUnifiedGroup.SetGroupSitePrivacyReliabilityFixesKillSwitch, "03/14/2018", "SetGroupSitePrivacyReliabilityFixes") && user == null)
			{
				ULS.SendTraceTag(36549639U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.High, "Invalid SPUser");
				throw new ArgumentNullException("user");
			}
			if (group.Users.GetByIDNoThrow(user.ID) != null)
			{
				ULS.SendTraceTag(17637441U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "Removing user {0} from group {1}", new object[]
				{
					user.ToString(),
					group.ToString()
				});
				group.RemoveUser(user);
				return;
			}
			ULS.SendTraceTag(17637442U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "User {0} was not in group {1}", new object[]
			{
				user.ToString(),
				group.ToString()
			});
		}

		// Token: 0x060111F0 RID: 70128 RVA: 0x006A289C File Offset: 0x006A0A9C
		internal static SPClaim GetClaim(Guid groupId, UserToGroupLinkType linkType)
		{
			string claimValue = SPUnifiedGroup.GetClaimValue(groupId, linkType);
			if (string.IsNullOrEmpty(claimValue))
			{
				ULS.SendTraceTag(5871072U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "SPClaim value is null or empty. Returning a null SPClaim. GroupId: {0} Link type: {1} SPClaim value: {2}", new object[]
				{
					groupId.ToString(),
					linkType.ToString(),
					(claimValue == null) ? "Null" : "Empty"
				});
				return null;
			}
			return new SPClaim(FederatedDirectoryUtilities.UnifiedGroupClaimType, claimValue, FederatedDirectoryUtilities.UnifiedGroupClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, FederatedDirectoryUtilities.ClaimProviderInternalName));
		}

		// Token: 0x060111F1 RID: 70129 RVA: 0x006A2928 File Offset: 0x006A0B28
		internal static bool TryParseClaim(SPClaim groupLinkClaim, out Guid groupId, out UserToGroupLinkType linkType)
		{
			groupId = Guid.Empty;
			linkType = UserToGroupLinkType.Member;
			try
			{
				if (groupLinkClaim == null)
				{
					ULS.SendTraceTag(5871073U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Supplied claim is null.");
					return false;
				}
				string issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(groupLinkClaim.OriginalIssuer);
				if (groupLinkClaim.ClaimType != FederatedDirectoryUtilities.UnifiedGroupClaimType || !SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.ClaimProvider, groupLinkClaim.OriginalIssuer) || !string.Equals(issuerIdentifier, FederatedDirectoryUtilities.ClaimProviderInternalName, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(5871074U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Supplied claim has an unexpected type or original issuer. Claim: {0}", new object[] { groupLinkClaim.ToString(true) });
					return false;
				}
				if (string.IsNullOrEmpty(groupLinkClaim.Value))
				{
					ULS.SendTraceTag(5871075U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "SPClaim value is null or empty! Claim: '{0}' Value: {1}", new object[]
					{
						groupLinkClaim.ToString(true),
						(groupLinkClaim.Value == null) ? "Null" : "Empty"
					});
					return false;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5871104U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Caught exception parsing claim. Claim: {0} Exception: {1}", new object[]
				{
					groupLinkClaim.ToString(true),
					ex.ToString()
				});
				return false;
			}
			return SPUnifiedGroup.TryParseClaim(groupLinkClaim.Value, out groupId, out linkType);
		}

		// Token: 0x060111F2 RID: 70130 RVA: 0x006A2A7C File Offset: 0x006A0C7C
		internal static bool TryParseClaim(string groupLinkClaimValue, out Guid groupId, out UserToGroupLinkType linkType)
		{
			groupId = Guid.Empty;
			linkType = UserToGroupLinkType.Member;
			try
			{
				if (string.IsNullOrEmpty(groupLinkClaimValue))
				{
					ULS.SendTraceTag(5871105U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Supplied claim value is null or empty. Claim value: {0}", new object[] { (groupLinkClaimValue == null) ? "Null" : "Empty" });
					return false;
				}
				if (!groupLinkClaimValue.Contains('_'.ToString()))
				{
					if (!Guid.TryParse(groupLinkClaimValue, out groupId))
					{
						ULS.SendTraceTag(5871106U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "Unified group claim value is not a GUID so this claim does not represent a unified group link. Returning false. Claim: '{0}'", new object[] { groupLinkClaimValue });
						return false;
					}
					linkType = UserToGroupLinkType.Member;
					ULS.SendTraceTag(5871107U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Successfully parsed group ID out of membership claim value. Claim: '{0}' Group ID: {1} Link Type: {2}", new object[]
					{
						groupLinkClaimValue,
						groupId.ToString(),
						linkType.ToString()
					});
					return true;
				}
				else
				{
					string[] array = groupLinkClaimValue.Split(new char[] { '_' });
					if (array == null || array.Length != 2)
					{
						ULS.SendTraceTag(5871108U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Unified group claim tuple is malformed. Claim: '{0}'", new object[] { groupLinkClaimValue });
						return false;
					}
					if (!Guid.TryParse(array[0], out groupId))
					{
						ULS.SendTraceTag(5871109U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Failed to parse GUID out of claim value tuple. Claim: '{0}'", new object[] { groupLinkClaimValue });
						return false;
					}
					if (!Constants.ClaimValueToLinkTypeMap.ContainsKey(array[1]))
					{
						ULS.SendTraceTag(5871110U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Failed to parse link type out of claim value tuple. Claim: '{0}'", new object[] { groupLinkClaimValue });
						return false;
					}
					linkType = Constants.ClaimValueToLinkTypeMap[array[1]];
					if (!Constants.LinkTypeToFederatedDirectoryLinkTypeMap.ContainsKey(linkType))
					{
						ULS.SendTraceTag(6333153U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "TryParseClaim: Output link type is not in the link type map. Returning false. Claim: '{0}' Group ID: {1} Link Type: {2}", new object[]
						{
							groupLinkClaimValue,
							groupId.ToString(),
							linkType.ToString()
						});
						return false;
					}
					ULS.SendTraceTag(5871111U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Successfully parsed group ID and link type out of claim value tuple. Claim: '{0}' Group ID: {1} Link Type: {2}", new object[]
					{
						groupLinkClaimValue,
						groupId.ToString(),
						linkType.ToString()
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5871112U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Caught exception parsing claim. Claim: {0} Exception: {1}", new object[]
				{
					groupLinkClaimValue,
					ex.ToString()
				});
				return false;
			}
			return true;
		}

		// Token: 0x060111F3 RID: 70131 RVA: 0x006A2D30 File Offset: 0x006A0F30
		public static string GetGroupLinkLoginName(UserToGroupLinkType linkType, Guid groupId)
		{
			SPClaim claim = SPUnifiedGroup.GetClaim(groupId, linkType);
			if (claim == null)
			{
				ULS.SendTraceTag(5871113U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Group claim was null. Group Id: {0} Link Type: {1}", new object[]
				{
					groupId.ToString(),
					linkType.ToString()
				});
				return null;
			}
			return SPClaimEncodingManager.EncodeClaim(claim);
		}

		// Token: 0x060111F4 RID: 70132 RVA: 0x006A2D90 File Offset: 0x006A0F90
		private static string GetClaimValue(Guid groupId, UserToGroupLinkType linkType)
		{
			if (groupId == Guid.Empty)
			{
				ULS.SendTraceTag(5871114U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, "Supplied group ID is the empty GUID. Link type: {0}", new object[] { linkType.ToString() });
			}
			string text = string.Empty;
			if (linkType == UserToGroupLinkType.Member)
			{
				text = groupId.ToString();
			}
			else
			{
				if (!Constants.LinkTypeToClaimValueMap.ContainsKey(linkType))
				{
					ULS.SendTraceTag(5871116U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Link type map does not contain an entry for the supplied link type. Link type: {0} Group Id: {1}", new object[]
					{
						linkType.ToString(),
						groupId.ToString()
					});
					return null;
				}
				text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[]
				{
					groupId.ToString(),
					'_'.ToString(),
					Constants.LinkTypeToClaimValueMap[linkType]
				});
			}
			return text;
		}

		// Token: 0x0400B527 RID: 46375
		private const string LAST_GROUP_SITE_PRIVACY_UPDATED = "LastGroupSitePrivacyUpdated";

		// Token: 0x0400B528 RID: 46376
		private static readonly Guid SetGroupSitePrivacyReliabilityFixesKillSwitch = new Guid("CA24DCEC-39D8-4147-9EBB-2BDE0D27BC6A");
	}
}
