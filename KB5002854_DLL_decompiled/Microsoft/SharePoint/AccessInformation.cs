using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class AccessInformation
{
	private struct RolePermissionInformation
	{
		public bool DisplayUser { get; set; }

		public bool HasEditPermission { get; set; }

		public bool HasReviewPermission { get; set; }

		public bool HasViewPermission { get; set; }

		public bool DisplayRoleNames { get; set; }

		public string CustomRoleName { get; set; }
	}

	private const int MaxUserCount = 30;

	private static readonly Guid IncludeExternalSharedUsersWhenAllowedToSignInKillswitchId = new Guid("E8A56F1E-18FD-4C92-BF5B-616BDEBEF5E7");

	private bool? shareByLinkEnabled;

	private bool? shareByEmailEnabled;

	private bool? allowGuestUserSignIn;

	private bool elevatedRoleAssignmentsInited;

	private SPRoleAssignmentCollection elevatedRoleAssignments;

	private AccessInformationOptions options;

	private SPSecurableObject securableObject;

	private bool doneParsing;

	private bool foundSecurityGroup;

	private SPUser currentUser;

	private SPWeb currentWeb;

	private bool isSharedWithCurrentUser;

	private bool isSharedWithMany;

	private bool isSharedWithGuest;

	private bool doneCheckIsGuest;

	private Dictionary<int, SPObjectSharingInformationUser> users;

	private bool hasPermissionLevels;

	private bool ExcludeCurrentUser => (options & AccessInformationOptions.ExcludeCurrentUser) == AccessInformationOptions.ExcludeCurrentUser;

	private bool ExcludeSiteAdmin => (options & AccessInformationOptions.ExcludeSiteAdmin) == AccessInformationOptions.ExcludeSiteAdmin;

	private bool ExcludeSecurityGroups => (options & AccessInformationOptions.ExcludeSecurityGroups) == AccessInformationOptions.ExcludeSecurityGroups;

	private bool RetrievePermissionLevels => (options & AccessInformationOptions.RetrievePermissionLevels) == AccessInformationOptions.RetrievePermissionLevels;

	private bool RetrievePermissionLevelsForTeamSite => (options & AccessInformationOptions.RetrievePermissionLevelsForTeamSite) == AccessInformationOptions.RetrievePermissionLevelsForTeamSite;

	private bool ShareByLinkEnabled
	{
		get
		{
			if (!shareByLinkEnabled.HasValue)
			{
				shareByLinkEnabled = currentWeb.Site.ShareByLinkEnabled;
			}
			return shareByLinkEnabled.Value;
		}
	}

	private bool ShareByEmailEnabled
	{
		get
		{
			if (!shareByEmailEnabled.HasValue)
			{
				shareByEmailEnabled = currentWeb.Site.ShareByEmailEnabled;
			}
			return shareByEmailEnabled.Value;
		}
	}

	private bool AllowGuestUserSignIn
	{
		get
		{
			if (!allowGuestUserSignIn.HasValue)
			{
				allowGuestUserSignIn = IsGuestUserSignInEnabled(currentWeb.Site);
			}
			return allowGuestUserSignIn.Value;
		}
	}

	private bool DoneParsing
	{
		get
		{
			bool result = true;
			if (!doneParsing)
			{
				if (users.Count > 30 || (ExcludeSecurityGroups && foundSecurityGroup))
				{
					isSharedWithMany = true;
					doneParsing = true;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}
		set
		{
			doneParsing = value;
		}
	}

	public bool IsSharedWithCurrentUser
	{
		get
		{
			EnsureACLsAreParsed();
			return isSharedWithCurrentUser;
		}
	}

	public bool IsSharedWithMany
	{
		get
		{
			EnsureACLsAreParsed();
			return isSharedWithMany;
		}
	}

	public bool IsSharedWithGuest
	{
		get
		{
			EnsureACLsAreParsed();
			CheckIsSharedWithGuest();
			return isSharedWithGuest;
		}
	}

	public bool IsSharedWithSecurityGroup
	{
		get
		{
			EnsureACLsAreParsed();
			return foundSecurityGroup;
		}
	}

	public bool HasPermissionLevels
	{
		get
		{
			EnsureACLsAreParsed();
			return hasPermissionLevels;
		}
	}

	public IEnumerable<SPObjectSharingInformationUser> Users
	{
		get
		{
			EnsureACLsAreParsed();
			return users.Values;
		}
	}

	public SPRoleAssignmentCollection ElevatedRoleAssignments
	{
		get
		{
			if (!elevatedRoleAssignmentsInited)
			{
				if (!securableObject.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						ReobtainSecurableObjectAfterElevation(securableObject, delegate(SPSecurableObject elevatedSecurable)
						{
							elevatedRoleAssignments = elevatedSecurable.RoleAssignments;
							_ = elevatedRoleAssignments.Count;
						});
					});
				}
				else
				{
					elevatedRoleAssignments = securableObject.RoleAssignments;
					_ = elevatedRoleAssignments.Count;
				}
				elevatedRoleAssignmentsInited = true;
			}
			return elevatedRoleAssignments;
		}
	}

	private AccessInformation(SPSecurableObject securableObject, SPWeb web, AccessInformationOptions options)
	{
		isSharedWithCurrentUser = false;
		isSharedWithMany = false;
		isSharedWithGuest = false;
		doneCheckIsGuest = false;
		foundSecurityGroup = false;
		hasPermissionLevels = false;
		doneParsing = false;
		currentWeb = web;
		this.securableObject = securableObject;
		this.options = options;
		users = new Dictionary<int, SPObjectSharingInformationUser>();
		IdentifyCurrentUser();
	}

	private bool UserIsRelevant(SPObjectSharingInformationUser sharedUser)
	{
		bool result = true;
		SPUser user = sharedUser.User;
		bool flag = SPKillSwitch.IsActivated(IncludeExternalSharedUsersWhenAllowedToSignInKillswitchId, "1/2/2018", "Sharing_IncludeExternalSharedUsersWhenAllowedToSignIn");
		if (user != null && !user.IsConfidential && !user.IsHidden)
		{
			bool flag2 = user.ID == 1073741823;
			bool flag3 = currentUser != null && user.ID == currentUser.ID;
			bool isDomainGroup = user.IsDomainGroup;
			bool isShareByLinkGuestUser = user.IsShareByLinkGuestUser;
			bool isShareByEmailGuestUser = user.IsShareByEmailGuestUser;
			bool isSiteAdmin = user.IsSiteAdmin;
			if (flag3)
			{
				isSharedWithCurrentUser = true;
			}
			if (isShareByLinkGuestUser && ShareByLinkEnabled && SPShareByLinkHelper.GetLinkType(user) == SPShareByLinkHelper.SharingType.Default)
			{
				isSharedWithGuest = true;
			}
			if (isDomainGroup)
			{
				foundSecurityGroup = true;
				isSharedWithMany = true;
			}
			if (flag2 || isShareByLinkGuestUser || (isDomainGroup && ExcludeSecurityGroups) || (flag3 && ExcludeCurrentUser) || (isSiteAdmin && ExcludeSiteAdmin) || (!flag && isShareByEmailGuestUser && !AllowGuestUserSignIn) || (flag && isShareByEmailGuestUser && !ShareByEmailEnabled))
			{
				result = false;
			}
		}
		else if (!RetrievePermissionLevels || sharedUser.Principal.PrincipalType != SPPrincipalType.SharePointGroup)
		{
			result = false;
		}
		return result;
	}

	private void IdentifyCurrentUser()
	{
		SPContext current = SPContext.Current;
		if (current != null)
		{
			SPWeb web = current.Web;
			if (web != null)
			{
				currentUser = web.CurrentUser;
			}
		}
	}

	private void DoParse(SPSecurableObject securable)
	{
		if (!DoneParsing)
		{
			SPWeb sPWeb = currentWeb;
			if (sPWeb != null)
			{
				GetSharedUsers(sPWeb, securable, RetrievePermissionLevels);
			}
			DoneParsing = true;
		}
	}

	private SPRoleDefinition GetRoleDefinitionFromWebByRoleType(SPWeb web, SPRoleType roleType)
	{
		SPRoleDefinition result = null;
		foreach (SPRoleDefinition roleDefinition in web.RoleDefinitions)
		{
			if (roleDefinition != null && roleDefinition.Type == roleType)
			{
				result = roleDefinition;
				break;
			}
		}
		return result;
	}

	private void UpdatePermissionDictionariesFromRoleAssignments(SPWeb web, SPRoleAssignmentCollection roleAssignments, Dictionary<int, RolePermissionInformation> userIdToPermissionInfoMapping, Dictionary<int, List<int>> userIdToGroupIdsMapping)
	{
		SPRoleDefinition roleDefinitionFromWebByRoleType = GetRoleDefinitionFromWebByRoleType(web, SPRoleType.Contributor);
		SPRoleDefinition roleDefinitionFromWebByRoleType2 = GetRoleDefinitionFromWebByRoleType(web, SPRoleType.Reader);
		SPRoleDefinition roleDefinitionFromWebByRoleType3 = GetRoleDefinitionFromWebByRoleType(web, SPRoleType.Editor);
		SPRoleDefinition sPRoleDefinition = SPStandardRoleInformation.GetStandardRoleDefinitions(web)?.Reviewer;
		if (roleDefinitionFromWebByRoleType2 == null || roleDefinitionFromWebByRoleType3 == null || roleDefinitionFromWebByRoleType == null)
		{
			return;
		}
		foreach (SPRoleAssignment roleAssignment in roleAssignments)
		{
			SPPrincipal member = roleAssignment.Member;
			if (member.PrincipalType == SPPrincipalType.SharePointGroup)
			{
				SPGroup sPGroup = (SPGroup)member;
				foreach (SPPrincipal user in sPGroup.Users)
				{
					if (!userIdToGroupIdsMapping.ContainsKey(user.ID))
					{
						userIdToGroupIdsMapping[user.ID] = new List<int>();
					}
					userIdToGroupIdsMapping[user.ID].Add(sPGroup.ID);
				}
			}
			SPRoleDefinitionBindingCollection roleDefinitionBindings = roleAssignment.RoleDefinitionBindings;
			RolePermissionInformation value = default(RolePermissionInformation);
			List<string> list = new List<string>();
			foreach (SPRoleDefinition item in roleDefinitionBindings)
			{
				if ((item.BasePermissions & SPBasePermissions.ViewListItems) == SPBasePermissions.ViewListItems)
				{
					value.DisplayUser = true;
					list.Add(item.Name);
					if (item.Id == roleDefinitionFromWebByRoleType.Id || item.Id == roleDefinitionFromWebByRoleType3.Id)
					{
						value.HasEditPermission = true;
					}
					else if (item.Id == roleDefinitionFromWebByRoleType2.Id)
					{
						value.HasViewPermission = true;
					}
					else if (sPRoleDefinition != null && item.Id == sPRoleDefinition.Id)
					{
						value.HasReviewPermission = true;
					}
					else
					{
						value.DisplayRoleNames = true;
					}
				}
			}
			if (value.DisplayUser && !member.IsHiddenInUI)
			{
				if (value.DisplayRoleNames)
				{
					value.CustomRoleName = string.Join(", ", list);
				}
				if (!userIdToPermissionInfoMapping.ContainsKey(member.ID))
				{
					userIdToPermissionInfoMapping.Add(member.ID, value);
				}
				else
				{
					userIdToPermissionInfoMapping[member.ID] = value;
				}
			}
		}
	}

	private void GetSharedUsersWithPermissionForTeamSite(SPWeb web, SPSecurableObject securable)
	{
		SPUserCollection sPUserCollection = new SPUserCollection(web, null, securable, null, SPUserCollectionType.UCT_AllUsersInScopeExpanded);
		Dictionary<int, RolePermissionInformation> dictionary = new Dictionary<int, RolePermissionInformation>();
		Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
		SPRoleAssignmentCollection roleAssignments = securable.RoleAssignments;
		UpdatePermissionDictionariesFromRoleAssignments(web, roleAssignments, dictionary, dictionary2);
		foreach (SPUser item in sPUserCollection)
		{
			SPObjectSharingInformationUser sPObjectSharingInformationUser = new SPObjectSharingInformationUser(item);
			if (!UserIsRelevant(sPObjectSharingInformationUser))
			{
				continue;
			}
			if (dictionary.ContainsKey(item.ID))
			{
				RolePermissionInformation rolePermissionInformation = dictionary[item.ID];
				sPObjectSharingInformationUser.HasEditPermission = rolePermissionInformation.HasEditPermission;
				sPObjectSharingInformationUser.HasReviewPermission = rolePermissionInformation.HasReviewPermission;
				sPObjectSharingInformationUser.HasViewPermission = rolePermissionInformation.HasViewPermission;
				sPObjectSharingInformationUser.CustomRoleNames = rolePermissionInformation.CustomRoleName;
			}
			if (dictionary2.ContainsKey(item.ID))
			{
				foreach (int item2 in dictionary2[item.ID])
				{
					if (!dictionary.ContainsKey(item2))
					{
						continue;
					}
					RolePermissionInformation rolePermissionInformation2 = dictionary[item2];
					sPObjectSharingInformationUser.HasEditPermission |= rolePermissionInformation2.HasEditPermission;
					sPObjectSharingInformationUser.HasReviewPermission |= rolePermissionInformation2.HasReviewPermission;
					sPObjectSharingInformationUser.HasViewPermission |= rolePermissionInformation2.HasViewPermission;
					if (rolePermissionInformation2.DisplayRoleNames)
					{
						if (!string.IsNullOrEmpty(sPObjectSharingInformationUser.CustomRoleNames))
						{
							sPObjectSharingInformationUser.CustomRoleNames += ", ";
						}
						sPObjectSharingInformationUser.CustomRoleNames += rolePermissionInformation2.CustomRoleName;
					}
				}
				sPObjectSharingInformationUser.IsMemberOfGroup = true;
			}
			hasPermissionLevels = true;
			users[item.ID] = sPObjectSharingInformationUser;
			if (DoneParsing)
			{
				break;
			}
		}
	}

	private void GetSharedUsers(SPWeb web, SPSecurableObject securable, bool retrievePermissionLevels)
	{
		SPRoleDefinition sPRoleDefinition = null;
		SPRoleDefinition sPRoleDefinition2 = null;
		SPRoleDefinition sPRoleDefinition3 = null;
		if (retrievePermissionLevels)
		{
			sPRoleDefinition = SPDocumentSharingManager.GetRoleDefinitionFromWeb(web, Role.Edit);
			sPRoleDefinition2 = SPDocumentSharingManager.GetRoleDefinitionFromWeb(web, Role.View);
			sPRoleDefinition3 = SPDocumentSharingManager.GetRoleDefinitionFromWeb(web, Role.Review);
			if (sPRoleDefinition == null || sPRoleDefinition2 == null)
			{
				retrievePermissionLevels = false;
			}
		}
		if (!retrievePermissionLevels)
		{
			SPUserCollection sPUserCollection = new SPUserCollection(web, null, securable, null, SPUserCollectionType.UCT_AllUsersInScopeExpanded);
			{
				foreach (SPUser item2 in sPUserCollection)
				{
					SPObjectSharingInformationUser sPObjectSharingInformationUser = new SPObjectSharingInformationUser(item2);
					if (UserIsRelevant(sPObjectSharingInformationUser))
					{
						users[item2.ID] = sPObjectSharingInformationUser;
					}
					if (DoneParsing)
					{
						break;
					}
				}
				return;
			}
		}
		if (RetrievePermissionLevelsForTeamSite)
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AccessInformation.GetSharedUsers.RetrievePermissionLevelsForTeamSite", TaggingUtilities.ReserveTag(8153118u), TaggingUtilities.ReserveTag(8153119u), TaggingUtilities.ReserveTag(8153120u)))
			{
				try
				{
					GetSharedUsersWithPermissionForTeamSite(web, securable);
					sPReliabilityMonitor.Success();
					return;
				}
				catch (Exception ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8153121u), ex);
					throw;
				}
			}
		}
		SPRoleAssignmentCollection roleAssignments = securable.RoleAssignments;
		Hashtable usersHash = new Hashtable();
		foreach (SPRoleAssignment item3 in roleAssignments)
		{
			SPPrincipal member = item3.Member;
			SPRoleDefinitionBindingCollection roleDefinitionBindings = item3.RoleDefinitionBindings;
			bool hasEditPermission = false;
			bool hasReviewPermission = false;
			bool hasViewPermission = false;
			bool displayRoleNames = false;
			bool flag = false;
			List<string> roleNames = new List<string>();
			foreach (SPRoleDefinition item4 in roleDefinitionBindings)
			{
				if ((item4.BasePermissions & SPBasePermissions.ViewListItems) == SPBasePermissions.ViewListItems)
				{
					flag = true;
					roleNames.Add(item4.Name);
					if (item4.Id == sPRoleDefinition.Id)
					{
						hasEditPermission = true;
					}
					else if (item4.Id == sPRoleDefinition2.Id)
					{
						hasViewPermission = true;
					}
					else if (sPRoleDefinition3 != null && item4.Id == sPRoleDefinition3.Id)
					{
						hasReviewPermission = true;
					}
					else
					{
						displayRoleNames = true;
					}
				}
			}
			if (!flag || member.IsHiddenInUI || usersHash.Contains(member.ID))
			{
				continue;
			}
			bool memberIsSharingLinkGroup = false;
			if (member.PrincipalType == SPPrincipalType.SharePointGroup)
			{
				SPGroup sPGroup = (SPGroup)member;
				if (securable is SPListItem item)
				{
					ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(item);
					GetUsersFromSharingLinkGroups(iSPShareableByLinkObject, sPGroup, delegate(SPUserCollection groupUsers)
					{
						memberIsSharingLinkGroup = true;
						foreach (SPPrincipal groupUser in groupUsers)
						{
							if (!groupUser.IsHiddenInUI && !usersHash.Contains(groupUser.ID))
							{
								AddPrincipalToSharedWithUsersList(groupUser, roleNames, displayRoleNames, hasEditPermission, hasViewPermission, hasReviewPermission);
								usersHash.Add(groupUser.ID, groupUser);
								if (DoneParsing)
								{
									break;
								}
							}
						}
					});
					GetUsersFromParentSharingLinkGroups(iSPShareableByLinkObject, sPGroup, delegate(SPUserCollection groupUsers)
					{
						memberIsSharingLinkGroup = true;
						foreach (SPPrincipal groupUser2 in groupUsers)
						{
							if (!groupUser2.IsHiddenInUI && !usersHash.Contains(groupUser2.ID))
							{
								AddPrincipalToSharedWithUsersList(groupUser2, roleNames, displayRoleNames, hasEditPermission, hasViewPermission, hasReviewPermission);
								usersHash.Add(groupUser2.ID, groupUser2);
								if (DoneParsing)
								{
									break;
								}
							}
						}
					});
				}
			}
			if (!memberIsSharingLinkGroup)
			{
				AddPrincipalToSharedWithUsersList(member, roleNames, displayRoleNames, hasEditPermission, hasViewPermission, hasReviewPermission);
			}
			usersHash.Add(member.ID, member);
			if (DoneParsing)
			{
				break;
			}
		}
		hasPermissionLevels = true;
	}

	private void EnsureACLsAreParsed()
	{
		DoParse(securableObject);
	}

	private void CheckIsSharedWithGuest()
	{
		if (doneCheckIsGuest || isSharedWithGuest)
		{
			return;
		}
		if (securableObject is SPListItem item)
		{
			SPBasePermissions permissions = SPBasePermissions.EmptyMask;
			ISPShareableByLinkObject shareableObj = SPShareByLinkHelper.GetISPShareableByLinkObject(item);
			if (shareableObj != null)
			{
				if (SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
				{
					isSharedWithGuest = SPSharingManager.OldGetSPShareCollection(shareableObj)?.Any((SPShare p) => p.IsActive && p.AllowAnonymous) ?? false;
				}
				else
				{
					SPSecurity.RunWithSystemSiteAndWeb(shareableObj.Web, delegate(SPSite systemSite, SPWeb systemWeb)
					{
						SPSharingManager sPSharingManager = new SPSharingManager(systemWeb);
						SPShareCollection sPShareCollection = sPSharingManager.GetSPShareCollection(shareableObj);
						isSharedWithGuest = sPShareCollection?.Any((SPShare p) => p.IsActive && p.AllowAnonymous) ?? false;
					});
				}
				if (SPKillSwitch.IsActivated(SPShareByLinkImplementation.DisableLookUpOfObseleteAnonymousLinkKillSwitchId, "3/12/2018", "DisableLookUpOfObseleteAnonymousLink") && !isSharedWithGuest)
				{
					SPUser guestUserFromRoleAssignments = SPShareByLinkHelper.GetGuestUserFromRoleAssignments(isReadWrite: false, shareableObj, SPShareByLinkHelper.SharingType.Default, ElevatedRoleAssignments, out permissions);
					if (guestUserFromRoleAssignments != null)
					{
						isSharedWithGuest = true;
					}
					else
					{
						SPUser guestUserFromRoleAssignments2 = SPShareByLinkHelper.GetGuestUserFromRoleAssignments(isReadWrite: true, shareableObj, SPShareByLinkHelper.SharingType.Default, ElevatedRoleAssignments, out permissions);
						if (guestUserFromRoleAssignments2 != null)
						{
							isSharedWithGuest = true;
						}
					}
				}
			}
		}
		doneCheckIsGuest = true;
	}

	private void AddPrincipalToSharedWithUsersList(SPPrincipal principal, List<string> roleNames, bool displayRoleNames, bool hasEditPermission, bool hasViewPermission, bool hasReviewPermission)
	{
		SPObjectSharingInformationUser sPObjectSharingInformationUser = new SPObjectSharingInformationUser(principal);
		if (displayRoleNames)
		{
			sPObjectSharingInformationUser.CustomRoleNames = string.Join(", ", roleNames);
		}
		else
		{
			sPObjectSharingInformationUser.HasEditPermission = hasEditPermission;
			sPObjectSharingInformationUser.HasViewPermission = hasViewPermission;
			sPObjectSharingInformationUser.HasReviewPermission = hasReviewPermission;
		}
		if (UserIsRelevant(sPObjectSharingInformationUser))
		{
			users[principal.ID] = sPObjectSharingInformationUser;
		}
	}

	private static bool IsGuestUserSignInEnabledLocal(SPSite site, out bool tenantEnabled, out bool siteEnabled)
	{
		tenantEnabled = false;
		siteEnabled = false;
		if (site == null)
		{
			return false;
		}
		SPSiteSubscription siteSubscription = site.SiteSubscription;
		if (site.AllowGuestUserSignIn)
		{
			siteEnabled = true;
			ULS.SendTraceTag(34420509u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "AllowGuestUserSignIn flag is set to true");
		}
		else if (site.InternalShareByEmailEnabled)
		{
			siteEnabled = true;
			ULS.SendTraceTag(34420510u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "AllowGuestUserSignIn flag is set to false and InternalShareByEmailEnabled flag is true");
		}
		else
		{
			siteEnabled = false;
			ULS.SendTraceTag(34420511u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "AllowGuestUserSignIn flag is set to false and InternalShareByEmailEnabled flag is false");
		}
		tenantEnabled = SPCollaborationTypesHelper.IsExistingGuestUserSignInEnabledCached(siteSubscription, site.HostHeaderIsSiteName, site.ServerRelativeUrl, site.WebApplication);
		if (tenantEnabled)
		{
			return siteEnabled;
		}
		return false;
	}

	internal static bool IsGuestUserSignInEnabled(SPSite site)
	{
		bool tenantEnabled = false;
		bool siteEnabled = false;
		return IsGuestUserSignInEnabledLocal(site, out tenantEnabled, out siteEnabled);
	}

	internal static void ReobtainSecurableObjectAfterElevation(SPSecurableObject securable, Action<SPSecurableObject> delegateForElevatedSecurable)
	{
		SPListItem sPListItem = securable as SPListItem;
		SPList sPList = null;
		SPWeb sPWeb = null;
		if (sPListItem != null)
		{
			sPList = sPListItem.ParentList;
			sPWeb = sPList.ParentWeb;
		}
		else
		{
			sPList = securable as SPList;
			sPWeb = ((sPList == null) ? (securable as SPWeb) : sPList.ParentWeb);
		}
		if (sPWeb != null)
		{
			using (SPSite sPSite = new SPSite(SPFarm.Local, new Uri(sPWeb.Site.Url), contextSite: true, SPSecurity.GetDefaultUserToken()))
			{
				using SPWeb sPWeb2 = sPSite.OpenWeb(sPWeb.ID);
				SPSecurableObject sPSecurableObject = null;
				if (sPList == null)
				{
					sPSecurableObject = sPWeb2;
				}
				else
				{
					SPList sPList2 = sPWeb2.Lists[sPList.ID];
					sPSecurableObject = ((sPListItem != null) ? ((SPSecurableObject)sPList2.GetItemById(sPListItem.ID)) : ((SPSecurableObject)sPList2));
				}
				if (sPSecurableObject != null)
				{
					delegateForElevatedSecurable(sPSecurableObject);
				}
				return;
			}
		}
		throw new NotSupportedException();
	}

	internal static void GetUsersFromSharingLinkGroups(ISPShareableByLinkObject shareableObject, SPGroup group, Action<SPUserCollection> delegateForSharingLinkGroupUsers)
	{
		if (shareableObject == null || group == null || !group.Hidden || (!group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Organization, isReadWrite: true))) && !group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Organization, isReadWrite: false))) && !group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Default, isReadWrite: true))) && !group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Default, isReadWrite: false))) && !group.Name.StartsWith(SPSharingGroupProvider.GetSharingLinkGroupPartialName(shareableObject.UniqueId), StringComparison.OrdinalIgnoreCase)))
		{
			return;
		}
		ULS.SendTraceTag(17671757u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AccessInformation::GetUsersFromSharingLinkGroups: Found sharing links group '{0}'. Starting to return users...", group.Name);
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(shareableObject.Web.Site.ID);
			using SPWeb sPWeb = sPSite.OpenWeb(shareableObject.Web.ServerRelativeUrl);
			ULS.SendTraceTag(17671758u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AccessInformation::GetUsersFromSharingLinkGroups: Ensured ability to enumerate link groups.");
			SPGroup byName = sPWeb.SiteGroups.GetByName(group.Name);
			delegateForSharingLinkGroupUsers(byName.Users);
		});
	}

	internal static void GetUsersFromParentSharingLinkGroups(ISPShareableByLinkObject shareableObject, SPGroup group, Action<SPUserCollection> delegateForSharingLinkGroupUsers)
	{
		if (shareableObject == null || group == null || !group.Hidden || !group.Name.StartsWith(SPSharingGroupProvider.GetSharingLinkGroupPartialName(), StringComparison.OrdinalIgnoreCase) || group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Organization, isReadWrite: true))) || group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Organization, isReadWrite: false))) || group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Default, isReadWrite: true))) || group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Default, isReadWrite: false))) || group.Name.StartsWith(SPSharingGroupProvider.GetSharingLinkGroupPartialName(shareableObject.UniqueId), StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		ULS.SendTraceTag(18954187u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AccessInformation::GetUsersFromParentSharingLinkGroups: Found sharing links group '{0}'. Starting to return users...", group.Name);
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(shareableObject.Web.Site.ID);
			using SPWeb sPWeb = sPSite.OpenWeb(shareableObject.Web.ServerRelativeUrl);
			ULS.SendTraceTag(18954188u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AccessInformation::GetUsersFromParentSharingLinkGroups: Ensured ability to enumerate link groups.");
			SPGroup byName = sPWeb.SiteGroups.GetByName(group.Name);
			delegateForSharingLinkGroupUsers(byName.Users);
		});
	}

	public static AccessInformation ParseFromSecurableObject(SPSecurableObject securableObject, SPWeb web, AccessInformationOptions options)
	{
		return new AccessInformation(securableObject, web, options);
	}
}
