using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001184 RID: 4484
	internal class AccessInformation
	{
		// Token: 0x170035EF RID: 13807
		// (get) Token: 0x0600B38E RID: 45966 RVA: 0x00482C92 File Offset: 0x00480E92
		private bool ExcludeCurrentUser
		{
			get
			{
				return (this.options & AccessInformationOptions.ExcludeCurrentUser) == AccessInformationOptions.ExcludeCurrentUser;
			}
		}

		// Token: 0x170035F0 RID: 13808
		// (get) Token: 0x0600B38F RID: 45967 RVA: 0x00482C9F File Offset: 0x00480E9F
		private bool ExcludeSiteAdmin
		{
			get
			{
				return (this.options & AccessInformationOptions.ExcludeSiteAdmin) == AccessInformationOptions.ExcludeSiteAdmin;
			}
		}

		// Token: 0x170035F1 RID: 13809
		// (get) Token: 0x0600B390 RID: 45968 RVA: 0x00482CAC File Offset: 0x00480EAC
		private bool ExcludeSecurityGroups
		{
			get
			{
				return (this.options & AccessInformationOptions.ExcludeSecurityGroups) == AccessInformationOptions.ExcludeSecurityGroups;
			}
		}

		// Token: 0x170035F2 RID: 13810
		// (get) Token: 0x0600B391 RID: 45969 RVA: 0x00482CB9 File Offset: 0x00480EB9
		private bool RetrievePermissionLevels
		{
			get
			{
				return (this.options & AccessInformationOptions.RetrievePermissionLevels) == AccessInformationOptions.RetrievePermissionLevels;
			}
		}

		// Token: 0x170035F3 RID: 13811
		// (get) Token: 0x0600B392 RID: 45970 RVA: 0x00482CC6 File Offset: 0x00480EC6
		private bool RetrievePermissionLevelsForTeamSite
		{
			get
			{
				return (this.options & AccessInformationOptions.RetrievePermissionLevelsForTeamSite) == AccessInformationOptions.RetrievePermissionLevelsForTeamSite;
			}
		}

		// Token: 0x170035F4 RID: 13812
		// (get) Token: 0x0600B393 RID: 45971 RVA: 0x00482CD5 File Offset: 0x00480ED5
		private bool ShareByLinkEnabled
		{
			get
			{
				if (this.shareByLinkEnabled == null)
				{
					this.shareByLinkEnabled = new bool?(this.currentWeb.Site.ShareByLinkEnabled);
				}
				return this.shareByLinkEnabled.Value;
			}
		}

		// Token: 0x170035F5 RID: 13813
		// (get) Token: 0x0600B394 RID: 45972 RVA: 0x00482D0A File Offset: 0x00480F0A
		private bool ShareByEmailEnabled
		{
			get
			{
				if (this.shareByEmailEnabled == null)
				{
					this.shareByEmailEnabled = new bool?(this.currentWeb.Site.ShareByEmailEnabled);
				}
				return this.shareByEmailEnabled.Value;
			}
		}

		// Token: 0x170035F6 RID: 13814
		// (get) Token: 0x0600B395 RID: 45973 RVA: 0x00482D3F File Offset: 0x00480F3F
		private bool AllowGuestUserSignIn
		{
			get
			{
				if (this.allowGuestUserSignIn == null)
				{
					this.allowGuestUserSignIn = new bool?(AccessInformation.IsGuestUserSignInEnabled(this.currentWeb.Site));
				}
				return this.allowGuestUserSignIn.Value;
			}
		}

		// Token: 0x0600B396 RID: 45974 RVA: 0x00482D74 File Offset: 0x00480F74
		private AccessInformation(SPSecurableObject securableObject, SPWeb web, AccessInformationOptions options)
		{
			this.isSharedWithCurrentUser = false;
			this.isSharedWithMany = false;
			this.isSharedWithGuest = false;
			this.doneCheckIsGuest = false;
			this.foundSecurityGroup = false;
			this.hasPermissionLevels = false;
			this.doneParsing = false;
			this.currentWeb = web;
			this.securableObject = securableObject;
			this.options = options;
			this.users = new Dictionary<int, SPObjectSharingInformationUser>();
			this.IdentifyCurrentUser();
		}

		// Token: 0x0600B397 RID: 45975 RVA: 0x00482DE0 File Offset: 0x00480FE0
		private bool UserIsRelevant(SPObjectSharingInformationUser sharedUser)
		{
			bool flag = true;
			SPUser user = sharedUser.User;
			bool flag2 = SPKillSwitch.IsActivated(AccessInformation.IncludeExternalSharedUsersWhenAllowedToSignInKillswitchId, "1/2/2018", "Sharing_IncludeExternalSharedUsersWhenAllowedToSignIn");
			if (user != null && !user.IsConfidential && !user.IsHidden)
			{
				bool flag3 = user.ID == 1073741823;
				bool flag4 = this.currentUser != null && user.ID == this.currentUser.ID;
				bool isDomainGroup = user.IsDomainGroup;
				bool isShareByLinkGuestUser = user.IsShareByLinkGuestUser;
				bool isShareByEmailGuestUser = user.IsShareByEmailGuestUser;
				bool isSiteAdmin = user.IsSiteAdmin;
				if (flag4)
				{
					this.isSharedWithCurrentUser = true;
				}
				if (isShareByLinkGuestUser && this.ShareByLinkEnabled && SPShareByLinkHelper.GetLinkType(user) == SPShareByLinkHelper.SharingType.Default)
				{
					this.isSharedWithGuest = true;
				}
				if (isDomainGroup)
				{
					this.foundSecurityGroup = true;
					this.isSharedWithMany = true;
				}
				if (flag3 || isShareByLinkGuestUser || (isDomainGroup && this.ExcludeSecurityGroups) || (flag4 && this.ExcludeCurrentUser) || (isSiteAdmin && this.ExcludeSiteAdmin) || (!flag2 && isShareByEmailGuestUser && !this.AllowGuestUserSignIn) || (flag2 && isShareByEmailGuestUser && !this.ShareByEmailEnabled))
				{
					flag = false;
				}
			}
			else if (!this.RetrievePermissionLevels || sharedUser.Principal.PrincipalType != SPPrincipalType.SharePointGroup)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600B398 RID: 45976 RVA: 0x00482F14 File Offset: 0x00481114
		private void IdentifyCurrentUser()
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext != null)
			{
				SPWeb web = spcontext.Web;
				if (web != null)
				{
					this.currentUser = web.CurrentUser;
				}
			}
		}

		// Token: 0x170035F7 RID: 13815
		// (get) Token: 0x0600B399 RID: 45977 RVA: 0x00482F40 File Offset: 0x00481140
		// (set) Token: 0x0600B39A RID: 45978 RVA: 0x00482F89 File Offset: 0x00481189
		private bool DoneParsing
		{
			get
			{
				bool flag = true;
				if (!this.doneParsing)
				{
					if (this.users.Count > 30 || (this.ExcludeSecurityGroups && this.foundSecurityGroup))
					{
						this.isSharedWithMany = true;
						this.doneParsing = true;
					}
					else
					{
						flag = false;
					}
				}
				return flag;
			}
			set
			{
				this.doneParsing = value;
			}
		}

		// Token: 0x0600B39B RID: 45979 RVA: 0x00482F94 File Offset: 0x00481194
		private void DoParse(SPSecurableObject securable)
		{
			if (!this.DoneParsing)
			{
				SPWeb spweb = this.currentWeb;
				if (spweb != null)
				{
					this.GetSharedUsers(spweb, securable, this.RetrievePermissionLevels);
				}
				this.DoneParsing = true;
			}
		}

		// Token: 0x0600B39C RID: 45980 RVA: 0x00482FC8 File Offset: 0x004811C8
		private SPRoleDefinition GetRoleDefinitionFromWebByRoleType(SPWeb web, SPRoleType roleType)
		{
			SPRoleDefinition sproleDefinition = null;
			foreach (object obj in web.RoleDefinitions)
			{
				SPRoleDefinition sproleDefinition2 = (SPRoleDefinition)obj;
				if (sproleDefinition2 != null && sproleDefinition2.Type == roleType)
				{
					sproleDefinition = sproleDefinition2;
					break;
				}
			}
			return sproleDefinition;
		}

		// Token: 0x0600B39D RID: 45981 RVA: 0x00483030 File Offset: 0x00481230
		private void UpdatePermissionDictionariesFromRoleAssignments(SPWeb web, SPRoleAssignmentCollection roleAssignments, Dictionary<int, AccessInformation.RolePermissionInformation> userIdToPermissionInfoMapping, Dictionary<int, List<int>> userIdToGroupIdsMapping)
		{
			SPRoleDefinition roleDefinitionFromWebByRoleType = this.GetRoleDefinitionFromWebByRoleType(web, SPRoleType.Contributor);
			SPRoleDefinition roleDefinitionFromWebByRoleType2 = this.GetRoleDefinitionFromWebByRoleType(web, SPRoleType.Reader);
			SPRoleDefinition roleDefinitionFromWebByRoleType3 = this.GetRoleDefinitionFromWebByRoleType(web, SPRoleType.Editor);
			SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(web);
			SPRoleDefinition sproleDefinition = ((standardRoleDefinitions != null) ? standardRoleDefinitions.Reviewer : null);
			if (roleDefinitionFromWebByRoleType2 == null || roleDefinitionFromWebByRoleType3 == null || roleDefinitionFromWebByRoleType == null)
			{
				return;
			}
			foreach (object obj in roleAssignments)
			{
				SPRoleAssignment sproleAssignment = (SPRoleAssignment)obj;
				SPPrincipal member = sproleAssignment.Member;
				if (member.PrincipalType == SPPrincipalType.SharePointGroup)
				{
					SPGroup spgroup = (SPGroup)member;
					foreach (object obj2 in spgroup.Users)
					{
						SPPrincipal spprincipal = (SPPrincipal)obj2;
						if (!userIdToGroupIdsMapping.ContainsKey(spprincipal.ID))
						{
							userIdToGroupIdsMapping[spprincipal.ID] = new List<int>();
						}
						userIdToGroupIdsMapping[spprincipal.ID].Add(spgroup.ID);
					}
				}
				SPRoleDefinitionBindingCollection roleDefinitionBindings = sproleAssignment.RoleDefinitionBindings;
				AccessInformation.RolePermissionInformation rolePermissionInformation = default(AccessInformation.RolePermissionInformation);
				List<string> list = new List<string>();
				foreach (object obj3 in roleDefinitionBindings)
				{
					SPRoleDefinition sproleDefinition2 = (SPRoleDefinition)obj3;
					if ((sproleDefinition2.BasePermissions & SPBasePermissions.ViewListItems) == SPBasePermissions.ViewListItems)
					{
						rolePermissionInformation.DisplayUser = true;
						list.Add(sproleDefinition2.Name);
						if (sproleDefinition2.Id == roleDefinitionFromWebByRoleType.Id || sproleDefinition2.Id == roleDefinitionFromWebByRoleType3.Id)
						{
							rolePermissionInformation.HasEditPermission = true;
						}
						else if (sproleDefinition2.Id == roleDefinitionFromWebByRoleType2.Id)
						{
							rolePermissionInformation.HasViewPermission = true;
						}
						else if (sproleDefinition != null && sproleDefinition2.Id == sproleDefinition.Id)
						{
							rolePermissionInformation.HasReviewPermission = true;
						}
						else
						{
							rolePermissionInformation.DisplayRoleNames = true;
						}
					}
				}
				if (rolePermissionInformation.DisplayUser && !member.IsHiddenInUI)
				{
					if (rolePermissionInformation.DisplayRoleNames)
					{
						rolePermissionInformation.CustomRoleName = string.Join(", ", list);
					}
					if (!userIdToPermissionInfoMapping.ContainsKey(member.ID))
					{
						userIdToPermissionInfoMapping.Add(member.ID, rolePermissionInformation);
					}
					else
					{
						userIdToPermissionInfoMapping[member.ID] = rolePermissionInformation;
					}
				}
			}
		}

		// Token: 0x0600B39E RID: 45982 RVA: 0x004832DC File Offset: 0x004814DC
		private void GetSharedUsersWithPermissionForTeamSite(SPWeb web, SPSecurableObject securable)
		{
			SPUserCollection spuserCollection = new SPUserCollection(web, null, securable, null, SPUserCollectionType.UCT_AllUsersInScopeExpanded);
			Dictionary<int, AccessInformation.RolePermissionInformation> dictionary = new Dictionary<int, AccessInformation.RolePermissionInformation>();
			Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
			SPRoleAssignmentCollection roleAssignments = securable.RoleAssignments;
			this.UpdatePermissionDictionariesFromRoleAssignments(web, roleAssignments, dictionary, dictionary2);
			foreach (object obj in spuserCollection)
			{
				SPUser spuser = (SPUser)obj;
				SPObjectSharingInformationUser spobjectSharingInformationUser = new SPObjectSharingInformationUser(spuser);
				if (this.UserIsRelevant(spobjectSharingInformationUser))
				{
					if (dictionary.ContainsKey(spuser.ID))
					{
						AccessInformation.RolePermissionInformation rolePermissionInformation = dictionary[spuser.ID];
						spobjectSharingInformationUser.HasEditPermission = rolePermissionInformation.HasEditPermission;
						spobjectSharingInformationUser.HasReviewPermission = rolePermissionInformation.HasReviewPermission;
						spobjectSharingInformationUser.HasViewPermission = rolePermissionInformation.HasViewPermission;
						spobjectSharingInformationUser.CustomRoleNames = rolePermissionInformation.CustomRoleName;
					}
					if (dictionary2.ContainsKey(spuser.ID))
					{
						foreach (int num in dictionary2[spuser.ID])
						{
							if (dictionary.ContainsKey(num))
							{
								AccessInformation.RolePermissionInformation rolePermissionInformation2 = dictionary[num];
								spobjectSharingInformationUser.HasEditPermission |= rolePermissionInformation2.HasEditPermission;
								spobjectSharingInformationUser.HasReviewPermission |= rolePermissionInformation2.HasReviewPermission;
								spobjectSharingInformationUser.HasViewPermission |= rolePermissionInformation2.HasViewPermission;
								if (rolePermissionInformation2.DisplayRoleNames)
								{
									if (!string.IsNullOrEmpty(spobjectSharingInformationUser.CustomRoleNames))
									{
										SPObjectSharingInformationUser spobjectSharingInformationUser2 = spobjectSharingInformationUser;
										spobjectSharingInformationUser2.CustomRoleNames += ", ";
									}
									SPObjectSharingInformationUser spobjectSharingInformationUser3 = spobjectSharingInformationUser;
									spobjectSharingInformationUser3.CustomRoleNames += rolePermissionInformation2.CustomRoleName;
								}
							}
						}
						spobjectSharingInformationUser.IsMemberOfGroup = true;
					}
					this.hasPermissionLevels = true;
					this.users[spuser.ID] = spobjectSharingInformationUser;
					if (this.DoneParsing)
					{
						break;
					}
				}
			}
		}

		// Token: 0x0600B39F RID: 45983 RVA: 0x00483700 File Offset: 0x00481900
		private void GetSharedUsers(SPWeb web, SPSecurableObject securable, bool retrievePermissionLevels)
		{
			SPRoleDefinition sproleDefinition = null;
			SPRoleDefinition sproleDefinition2 = null;
			SPRoleDefinition sproleDefinition3 = null;
			if (retrievePermissionLevels)
			{
				sproleDefinition = SPDocumentSharingManager.GetRoleDefinitionFromWeb(web, Role.Edit);
				sproleDefinition2 = SPDocumentSharingManager.GetRoleDefinitionFromWeb(web, Role.View);
				sproleDefinition3 = SPDocumentSharingManager.GetRoleDefinitionFromWeb(web, Role.Review);
				if (sproleDefinition == null || sproleDefinition2 == null)
				{
					retrievePermissionLevels = false;
				}
			}
			if (!retrievePermissionLevels)
			{
				SPUserCollection spuserCollection = new SPUserCollection(web, null, securable, null, SPUserCollectionType.UCT_AllUsersInScopeExpanded);
				using (IEnumerator enumerator = spuserCollection.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						SPUser spuser = (SPUser)obj;
						SPObjectSharingInformationUser spobjectSharingInformationUser = new SPObjectSharingInformationUser(spuser);
						if (this.UserIsRelevant(spobjectSharingInformationUser))
						{
							this.users[spuser.ID] = spobjectSharingInformationUser;
						}
						if (this.DoneParsing)
						{
							break;
						}
					}
					return;
				}
			}
			if (this.RetrievePermissionLevelsForTeamSite)
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AccessInformation.GetSharedUsers.RetrievePermissionLevelsForTeamSite", TaggingUtilities.ReserveTag(8153118U), TaggingUtilities.ReserveTag(8153119U), TaggingUtilities.ReserveTag(8153120U), SPLogType.Engagement, null))
				{
					try
					{
						this.GetSharedUsersWithPermissionForTeamSite(web, securable);
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8153121U), ex, null);
						throw;
					}
					return;
				}
			}
			SPRoleAssignmentCollection roleAssignments = securable.RoleAssignments;
			Hashtable usersHash = new Hashtable();
			foreach (object obj2 in roleAssignments)
			{
				SPRoleAssignment sproleAssignment = (SPRoleAssignment)obj2;
				SPPrincipal member = sproleAssignment.Member;
				SPRoleDefinitionBindingCollection roleDefinitionBindings = sproleAssignment.RoleDefinitionBindings;
				bool hasEditPermission = false;
				bool hasReviewPermission = false;
				bool hasViewPermission = false;
				bool displayRoleNames = false;
				bool flag = false;
				List<string> roleNames = new List<string>();
				foreach (object obj3 in roleDefinitionBindings)
				{
					SPRoleDefinition sproleDefinition4 = (SPRoleDefinition)obj3;
					if ((sproleDefinition4.BasePermissions & SPBasePermissions.ViewListItems) == SPBasePermissions.ViewListItems)
					{
						flag = true;
						roleNames.Add(sproleDefinition4.Name);
						if (sproleDefinition4.Id == sproleDefinition.Id)
						{
							hasEditPermission = true;
						}
						else if (sproleDefinition4.Id == sproleDefinition2.Id)
						{
							hasViewPermission = true;
						}
						else if (sproleDefinition3 != null && sproleDefinition4.Id == sproleDefinition3.Id)
						{
							hasReviewPermission = true;
						}
						else
						{
							displayRoleNames = true;
						}
					}
				}
				if (flag && !member.IsHiddenInUI && !usersHash.Contains(member.ID))
				{
					bool memberIsSharingLinkGroup = false;
					if (member.PrincipalType == SPPrincipalType.SharePointGroup)
					{
						SPGroup spgroup = (SPGroup)member;
						SPListItem splistItem = securable as SPListItem;
						if (splistItem != null)
						{
							ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(splistItem);
							AccessInformation.GetUsersFromSharingLinkGroups(ispshareableByLinkObject, spgroup, delegate(SPUserCollection groupUsers)
							{
								memberIsSharingLinkGroup = true;
								foreach (object obj4 in groupUsers)
								{
									SPPrincipal spprincipal = (SPPrincipal)obj4;
									if (!spprincipal.IsHiddenInUI && !usersHash.Contains(spprincipal.ID))
									{
										this.AddPrincipalToSharedWithUsersList(spprincipal, roleNames, displayRoleNames, hasEditPermission, hasViewPermission, hasReviewPermission);
										usersHash.Add(spprincipal.ID, spprincipal);
										if (this.DoneParsing)
										{
											break;
										}
									}
								}
							});
							AccessInformation.GetUsersFromParentSharingLinkGroups(ispshareableByLinkObject, spgroup, delegate(SPUserCollection groupUsers)
							{
								memberIsSharingLinkGroup = true;
								foreach (object obj5 in groupUsers)
								{
									SPPrincipal spprincipal2 = (SPPrincipal)obj5;
									if (!spprincipal2.IsHiddenInUI && !usersHash.Contains(spprincipal2.ID))
									{
										this.AddPrincipalToSharedWithUsersList(spprincipal2, roleNames, displayRoleNames, hasEditPermission, hasViewPermission, hasReviewPermission);
										usersHash.Add(spprincipal2.ID, spprincipal2);
										if (this.DoneParsing)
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
						this.AddPrincipalToSharedWithUsersList(member, roleNames, displayRoleNames, hasEditPermission, hasViewPermission, hasReviewPermission);
					}
					usersHash.Add(member.ID, member);
					if (this.DoneParsing)
					{
						break;
					}
				}
			}
			this.hasPermissionLevels = true;
		}

		// Token: 0x0600B3A0 RID: 45984 RVA: 0x00483B18 File Offset: 0x00481D18
		private void EnsureACLsAreParsed()
		{
			this.DoParse(this.securableObject);
		}

		// Token: 0x0600B3A1 RID: 45985 RVA: 0x00483BAC File Offset: 0x00481DAC
		private void CheckIsSharedWithGuest()
		{
			if (this.doneCheckIsGuest)
			{
				return;
			}
			if (this.isSharedWithGuest)
			{
				return;
			}
			SPListItem splistItem = this.securableObject as SPListItem;
			if (splistItem != null)
			{
				SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
				ISPShareableByLinkObject shareableObj = SPShareByLinkHelper.GetISPShareableByLinkObject(splistItem);
				if (shareableObj != null)
				{
					if (SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
					{
						SPShareCollection spshareCollection = SPSharingManager.OldGetSPShareCollection(shareableObj, SPShareCollectionQuerySettings.ActiveShares, null);
						bool flag;
						if (spshareCollection != null)
						{
							flag = spshareCollection.Any<SPShare>((SPShare p) => p.IsActive && p.AllowAnonymous);
						}
						else
						{
							flag = false;
						}
						this.isSharedWithGuest = flag;
					}
					else
					{
						SPSecurity.RunWithSystemSiteAndWeb(shareableObj.Web, delegate(SPSite systemSite, SPWeb systemWeb)
						{
							SPSharingManager spsharingManager = new SPSharingManager(systemWeb);
							SPShareCollection spshareCollection2 = spsharingManager.GetSPShareCollection(shareableObj, SPShareCollectionQuerySettings.ActiveShares);
							AccessInformation <>4__this = this;
							bool flag2;
							if (spshareCollection2 != null)
							{
								flag2 = spshareCollection2.Any<SPShare>((SPShare p) => p.IsActive && p.AllowAnonymous);
							}
							else
							{
								flag2 = false;
							}
							<>4__this.isSharedWithGuest = flag2;
						});
					}
					if (SPKillSwitch.IsActivated(SPShareByLinkImplementation.DisableLookUpOfObseleteAnonymousLinkKillSwitchId, "3/12/2018", "DisableLookUpOfObseleteAnonymousLink") && !this.isSharedWithGuest)
					{
						SPUser guestUserFromRoleAssignments = SPShareByLinkHelper.GetGuestUserFromRoleAssignments(false, shareableObj, SPShareByLinkHelper.SharingType.Default, this.ElevatedRoleAssignments, out spbasePermissions);
						if (guestUserFromRoleAssignments != null)
						{
							this.isSharedWithGuest = true;
						}
						else
						{
							SPUser guestUserFromRoleAssignments2 = SPShareByLinkHelper.GetGuestUserFromRoleAssignments(true, shareableObj, SPShareByLinkHelper.SharingType.Default, this.ElevatedRoleAssignments, out spbasePermissions);
							if (guestUserFromRoleAssignments2 != null)
							{
								this.isSharedWithGuest = true;
							}
						}
					}
				}
			}
			this.doneCheckIsGuest = true;
		}

		// Token: 0x0600B3A2 RID: 45986 RVA: 0x00483CE4 File Offset: 0x00481EE4
		private void AddPrincipalToSharedWithUsersList(SPPrincipal principal, List<string> roleNames, bool displayRoleNames, bool hasEditPermission, bool hasViewPermission, bool hasReviewPermission)
		{
			SPObjectSharingInformationUser spobjectSharingInformationUser = new SPObjectSharingInformationUser(principal);
			if (displayRoleNames)
			{
				spobjectSharingInformationUser.CustomRoleNames = string.Join(", ", roleNames);
			}
			else
			{
				spobjectSharingInformationUser.HasEditPermission = hasEditPermission;
				spobjectSharingInformationUser.HasViewPermission = hasViewPermission;
				spobjectSharingInformationUser.HasReviewPermission = hasReviewPermission;
			}
			if (this.UserIsRelevant(spobjectSharingInformationUser))
			{
				this.users[principal.ID] = spobjectSharingInformationUser;
			}
		}

		// Token: 0x0600B3A3 RID: 45987 RVA: 0x00483D44 File Offset: 0x00481F44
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
				ULS.SendTraceTag(34420509U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "AllowGuestUserSignIn flag is set to true");
			}
			else if (site.InternalShareByEmailEnabled)
			{
				siteEnabled = true;
				ULS.SendTraceTag(34420510U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "AllowGuestUserSignIn flag is set to false and InternalShareByEmailEnabled flag is true");
			}
			else
			{
				siteEnabled = false;
				ULS.SendTraceTag(34420511U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "AllowGuestUserSignIn flag is set to false and InternalShareByEmailEnabled flag is false");
			}
			tenantEnabled = SPCollaborationTypesHelper.IsExistingGuestUserSignInEnabledCached(siteSubscription, site.HostHeaderIsSiteName, site.ServerRelativeUrl, site.WebApplication);
			return tenantEnabled && siteEnabled;
		}

		// Token: 0x0600B3A4 RID: 45988 RVA: 0x00483DE4 File Offset: 0x00481FE4
		internal static bool IsGuestUserSignInEnabled(SPSite site)
		{
			bool flag = false;
			bool flag2 = false;
			return AccessInformation.IsGuestUserSignInEnabledLocal(site, out flag, out flag2);
		}

		// Token: 0x0600B3A5 RID: 45989 RVA: 0x00483E04 File Offset: 0x00482004
		internal static void ReobtainSecurableObjectAfterElevation(SPSecurableObject securable, Action<SPSecurableObject> delegateForElevatedSecurable)
		{
			SPListItem splistItem = securable as SPListItem;
			SPList splist;
			SPWeb spweb;
			if (splistItem != null)
			{
				splist = splistItem.ParentList;
				spweb = splist.ParentWeb;
			}
			else
			{
				splist = securable as SPList;
				if (splist != null)
				{
					spweb = splist.ParentWeb;
				}
				else
				{
					spweb = securable as SPWeb;
				}
			}
			if (spweb != null)
			{
				using (SPSite spsite = new SPSite(SPFarm.Local, new Uri(spweb.Site.Url), true, SPSecurity.GetDefaultUserToken()))
				{
					using (SPWeb spweb2 = spsite.OpenWeb(spweb.ID))
					{
						SPSecurableObject spsecurableObject;
						if (splist == null)
						{
							spsecurableObject = spweb2;
						}
						else
						{
							SPList splist2 = spweb2.Lists[splist.ID];
							if (splistItem == null)
							{
								spsecurableObject = splist2;
							}
							else
							{
								spsecurableObject = splist2.GetItemById(splistItem.ID);
							}
						}
						if (spsecurableObject != null)
						{
							delegateForElevatedSecurable(spsecurableObject);
						}
					}
					return;
				}
			}
			throw new NotSupportedException();
		}

		// Token: 0x0600B3A6 RID: 45990 RVA: 0x00483FBC File Offset: 0x004821BC
		internal static void GetUsersFromSharingLinkGroups(ISPShareableByLinkObject shareableObject, SPGroup group, Action<SPUserCollection> delegateForSharingLinkGroupUsers)
		{
			if (shareableObject != null && group != null && group.Hidden && (group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Organization, true))) || group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Organization, false))) || group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Default, true))) || group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Default, false))) || group.Name.StartsWith(SPSharingGroupProvider.GetSharingLinkGroupPartialName(shareableObject.UniqueId), StringComparison.OrdinalIgnoreCase)))
			{
				ULS.SendTraceTag(17671757U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AccessInformation::GetUsersFromSharingLinkGroups: Found sharing links group '{0}'. Starting to return users...", new object[] { group.Name });
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(shareableObject.Web.Site.ID))
					{
						using (SPWeb spweb = spsite.OpenWeb(shareableObject.Web.ServerRelativeUrl))
						{
							ULS.SendTraceTag(17671758U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AccessInformation::GetUsersFromSharingLinkGroups: Ensured ability to enumerate link groups.");
							SPGroup byName = spweb.SiteGroups.GetByName(group.Name);
							delegateForSharingLinkGroupUsers(byName.Users);
						}
					}
				});
			}
		}

		// Token: 0x0600B3A7 RID: 45991 RVA: 0x004841C0 File Offset: 0x004823C0
		internal static void GetUsersFromParentSharingLinkGroups(ISPShareableByLinkObject shareableObject, SPGroup group, Action<SPUserCollection> delegateForSharingLinkGroupUsers)
		{
			if (shareableObject != null && group != null && group.Hidden && group.Name.StartsWith(SPSharingGroupProvider.GetSharingLinkGroupPartialName(), StringComparison.OrdinalIgnoreCase) && !group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Organization, true))) && !group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Organization, false))) && !group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Default, true))) && !group.Name.Equals(SPSharingGroupProvider.GetOldFormatSharingLinkGroupName(shareableObject, SPShareByLinkHelper.DetermineLinkKind(SPShareByLinkHelper.SharingType.Default, false))) && !group.Name.StartsWith(SPSharingGroupProvider.GetSharingLinkGroupPartialName(shareableObject.UniqueId), StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(18954187U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AccessInformation::GetUsersFromParentSharingLinkGroups: Found sharing links group '{0}'. Starting to return users...", new object[] { group.Name });
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(shareableObject.Web.Site.ID))
					{
						using (SPWeb spweb = spsite.OpenWeb(shareableObject.Web.ServerRelativeUrl))
						{
							ULS.SendTraceTag(18954188U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AccessInformation::GetUsersFromParentSharingLinkGroups: Ensured ability to enumerate link groups.");
							SPGroup byName = spweb.SiteGroups.GetByName(group.Name);
							delegateForSharingLinkGroupUsers(byName.Users);
						}
					}
				});
			}
		}

		// Token: 0x170035F8 RID: 13816
		// (get) Token: 0x0600B3A8 RID: 45992 RVA: 0x00484329 File Offset: 0x00482529
		public bool IsSharedWithCurrentUser
		{
			get
			{
				this.EnsureACLsAreParsed();
				return this.isSharedWithCurrentUser;
			}
		}

		// Token: 0x170035F9 RID: 13817
		// (get) Token: 0x0600B3A9 RID: 45993 RVA: 0x00484337 File Offset: 0x00482537
		public bool IsSharedWithMany
		{
			get
			{
				this.EnsureACLsAreParsed();
				return this.isSharedWithMany;
			}
		}

		// Token: 0x170035FA RID: 13818
		// (get) Token: 0x0600B3AA RID: 45994 RVA: 0x00484345 File Offset: 0x00482545
		public bool IsSharedWithGuest
		{
			get
			{
				this.EnsureACLsAreParsed();
				this.CheckIsSharedWithGuest();
				return this.isSharedWithGuest;
			}
		}

		// Token: 0x170035FB RID: 13819
		// (get) Token: 0x0600B3AB RID: 45995 RVA: 0x00484359 File Offset: 0x00482559
		public bool IsSharedWithSecurityGroup
		{
			get
			{
				this.EnsureACLsAreParsed();
				return this.foundSecurityGroup;
			}
		}

		// Token: 0x170035FC RID: 13820
		// (get) Token: 0x0600B3AC RID: 45996 RVA: 0x00484367 File Offset: 0x00482567
		public bool HasPermissionLevels
		{
			get
			{
				this.EnsureACLsAreParsed();
				return this.hasPermissionLevels;
			}
		}

		// Token: 0x170035FD RID: 13821
		// (get) Token: 0x0600B3AD RID: 45997 RVA: 0x00484375 File Offset: 0x00482575
		public IEnumerable<SPObjectSharingInformationUser> Users
		{
			get
			{
				this.EnsureACLsAreParsed();
				return this.users.Values;
			}
		}

		// Token: 0x170035FE RID: 13822
		// (get) Token: 0x0600B3AE RID: 45998 RVA: 0x004843BC File Offset: 0x004825BC
		public SPRoleAssignmentCollection ElevatedRoleAssignments
		{
			get
			{
				if (!this.elevatedRoleAssignmentsInited)
				{
					if (!this.securableObject.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							AccessInformation.ReobtainSecurableObjectAfterElevation(this.securableObject, delegate(SPSecurableObject elevatedSecurable)
							{
								this.elevatedRoleAssignments = elevatedSecurable.RoleAssignments;
								int count2 = this.elevatedRoleAssignments.Count;
							});
						});
					}
					else
					{
						this.elevatedRoleAssignments = this.securableObject.RoleAssignments;
						int count = this.elevatedRoleAssignments.Count;
					}
					this.elevatedRoleAssignmentsInited = true;
				}
				return this.elevatedRoleAssignments;
			}
		}

		// Token: 0x0600B3AF RID: 45999 RVA: 0x0048442B File Offset: 0x0048262B
		public static AccessInformation ParseFromSecurableObject(SPSecurableObject securableObject, SPWeb web, AccessInformationOptions options)
		{
			return new AccessInformation(securableObject, web, options);
		}

		// Token: 0x040066E4 RID: 26340
		private const int MaxUserCount = 30;

		// Token: 0x040066E5 RID: 26341
		private static readonly Guid IncludeExternalSharedUsersWhenAllowedToSignInKillswitchId = new Guid("E8A56F1E-18FD-4C92-BF5B-616BDEBEF5E7");

		// Token: 0x040066E6 RID: 26342
		private bool? shareByLinkEnabled;

		// Token: 0x040066E7 RID: 26343
		private bool? shareByEmailEnabled;

		// Token: 0x040066E8 RID: 26344
		private bool? allowGuestUserSignIn;

		// Token: 0x040066E9 RID: 26345
		private bool elevatedRoleAssignmentsInited;

		// Token: 0x040066EA RID: 26346
		private SPRoleAssignmentCollection elevatedRoleAssignments;

		// Token: 0x040066EB RID: 26347
		private AccessInformationOptions options;

		// Token: 0x040066EC RID: 26348
		private SPSecurableObject securableObject;

		// Token: 0x040066ED RID: 26349
		private bool doneParsing;

		// Token: 0x040066EE RID: 26350
		private bool foundSecurityGroup;

		// Token: 0x040066EF RID: 26351
		private SPUser currentUser;

		// Token: 0x040066F0 RID: 26352
		private SPWeb currentWeb;

		// Token: 0x040066F1 RID: 26353
		private bool isSharedWithCurrentUser;

		// Token: 0x040066F2 RID: 26354
		private bool isSharedWithMany;

		// Token: 0x040066F3 RID: 26355
		private bool isSharedWithGuest;

		// Token: 0x040066F4 RID: 26356
		private bool doneCheckIsGuest;

		// Token: 0x040066F5 RID: 26357
		private Dictionary<int, SPObjectSharingInformationUser> users;

		// Token: 0x040066F6 RID: 26358
		private bool hasPermissionLevels;

		// Token: 0x02001185 RID: 4485
		private struct RolePermissionInformation
		{
			// Token: 0x170035FF RID: 13823
			// (get) Token: 0x0600B3B4 RID: 46004 RVA: 0x00484446 File Offset: 0x00482646
			// (set) Token: 0x0600B3B5 RID: 46005 RVA: 0x0048444E File Offset: 0x0048264E
			public bool DisplayUser { get; set; }

			// Token: 0x17003600 RID: 13824
			// (get) Token: 0x0600B3B6 RID: 46006 RVA: 0x00484457 File Offset: 0x00482657
			// (set) Token: 0x0600B3B7 RID: 46007 RVA: 0x0048445F File Offset: 0x0048265F
			public bool HasEditPermission { get; set; }

			// Token: 0x17003601 RID: 13825
			// (get) Token: 0x0600B3B8 RID: 46008 RVA: 0x00484468 File Offset: 0x00482668
			// (set) Token: 0x0600B3B9 RID: 46009 RVA: 0x00484470 File Offset: 0x00482670
			public bool HasReviewPermission { get; set; }

			// Token: 0x17003602 RID: 13826
			// (get) Token: 0x0600B3BA RID: 46010 RVA: 0x00484479 File Offset: 0x00482679
			// (set) Token: 0x0600B3BB RID: 46011 RVA: 0x00484481 File Offset: 0x00482681
			public bool HasViewPermission { get; set; }

			// Token: 0x17003603 RID: 13827
			// (get) Token: 0x0600B3BC RID: 46012 RVA: 0x0048448A File Offset: 0x0048268A
			// (set) Token: 0x0600B3BD RID: 46013 RVA: 0x00484492 File Offset: 0x00482692
			public bool DisplayRoleNames { get; set; }

			// Token: 0x17003604 RID: 13828
			// (get) Token: 0x0600B3BE RID: 46014 RVA: 0x0048449B File Offset: 0x0048269B
			// (set) Token: 0x0600B3BF RID: 46015 RVA: 0x004844A3 File Offset: 0x004826A3
			public string CustomRoleName { get; set; }
		}
	}
}
