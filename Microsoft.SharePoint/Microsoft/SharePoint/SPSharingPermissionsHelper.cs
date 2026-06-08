using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Groups;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.IR;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EDC RID: 7900
	internal static class SPSharingPermissionsHelper
	{
		// Token: 0x06013939 RID: 80185 RVA: 0x00792D18 File Offset: 0x00790F18
		internal static void GrantPermissionsBulk(SPWeb web, SPSecurableObject target, List<DocumentSharingKnownPrincipal> principals, SPUserCollection resolvedUsers, bool additivePermissions)
		{
			SPSharingPermissionsHelper.GrantPermissionsBulk(web, target, principals, resolvedUsers, additivePermissions, false);
		}

		// Token: 0x0601393A RID: 80186 RVA: 0x00792D28 File Offset: 0x00790F28
		internal static void GrantPermissionsBulk(SPWeb web, SPSecurableObject target, List<DocumentSharingKnownPrincipal> principals, SPUserCollection resolvedUsers, bool additivePermissions, bool propagateAcl)
		{
			SPSharingPermissionsHelper.CheckSystemAccount(principals);
			List<string> list = new List<string>();
			foreach (DocumentSharingKnownPrincipal documentSharingKnownPrincipal in principals)
			{
				if (!documentSharingKnownPrincipal.IsGroup && (resolvedUsers == null || resolvedUsers.GetByLoginNoThrow(documentSharingKnownPrincipal.LoginName) == null))
				{
					list.Add(documentSharingKnownPrincipal.LoginName);
				}
			}
			if (list.Count > 0)
			{
				if (resolvedUsers != null)
				{
					using (IEnumerator enumerator2 = resolvedUsers.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj = enumerator2.Current;
							SPUser spuser = (SPUser)obj;
							list.Add(spuser.LoginName);
						}
						goto IL_00C4;
					}
				}
				ULS.SendTraceTag(7094729U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Null resolvedUsers collection was provided");
				IL_00C4:
				resolvedUsers = web.AllUsers.GetCollectionCore(list.ToArray(), SPUserCollectionFlags.UCF_FetchExtToken | SPUserCollectionFlags.UCF_FetchSTSToken);
			}
			SPSharingPermissionsHelper.InitializePrincipalsAndRoleDefinitionsBulk(web, principals, resolvedUsers);
			SPSharingPermissionsHelper.HandleSufficientPermissionsOrBreakInheritanceBulk(target, principals, additivePermissions);
			if (!additivePermissions)
			{
				SPSharingPermissionsHelper.RemovePrincipalsRoleAssignmentsBulk(target, principals, propagateAcl);
			}
			List<SPBasePermissions> list2 = (propagateAcl ? SPSharingPermissionsHelper.GetRequiredPermissionsToPerformAclPropagation(web) : null);
			SPSharingPermissionsHelper.AddPrincipalsRoleAssignmentsBulk(target, principals, propagateAcl, list2, additivePermissions);
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("UpdateSharedWithFieldAndRSI", TaggingUtilities.ReserveTag(9183584U), TaggingUtilities.ReserveTag(9183585U), TaggingUtilities.ReserveTag(9183586U), SPLogType.Engagement, null))
			{
				try
				{
					List<SPPrincipal> list3 = null;
					List<SPPrincipal> list4 = null;
					SPSharingPermissionsHelper.DocumentSharingPrincipalsToSPPrincipals(principals, out list3, out list4);
					List<string> list5 = null;
					List<string> list6 = null;
					SPListItem splistItem = target as SPListItem;
					if (splistItem != null)
					{
						SPFieldUserValueCollection spfieldUserValueCollection = SPSharedWithHelper.AddPrincipalsToSharedWithField(web, target, list3, additivePermissions, out list5, out list6);
						if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharingHint))
						{
							SPSharedWithHelper.RemovePrincipalsFromSharedWithField(web, target, list4);
						}
						bool flag = false;
						if (additivePermissions)
						{
							if (spfieldUserValueCollection != null)
							{
								List<string> list7 = null;
								SPFieldUserValueCollection spfieldUserValueCollection2 = SPSharingPermissionsHelper.ExcludeGuestUsers(spfieldUserValueCollection, list5, list6, out list7);
								if (spfieldUserValueCollection2 != null)
								{
									try
									{
										flag = SPSharedWithUserCacheHelper.AddToSharedWithUserCache(web, splistItem, spfieldUserValueCollection2, list7);
										goto IL_0224;
									}
									catch (Exception ex)
									{
										spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(592978834U), ex, null);
										goto IL_0224;
									}
								}
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9183616U), "Skipping creating RSI item because there aren't any non-external users being shared with", null);
							}
							else
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9183617U), "No SharedWith users to add to RSI", null);
							}
						}
						else
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9183618U), "Operation is not adding new users to an item so no work to do with RSI", null);
						}
						IL_0224:
						if (splistItem.FileSystemObjectType == SPFileSystemObjectType.File)
						{
							SPFile file = splistItem.File;
							if (file == null)
							{
								ULS.SendTraceTag(7094730U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Could not get associated SPFile from list item {0}, web {1}.", new object[] { splistItem.UniqueId, web.ID });
							}
							else
							{
								file.VersionEvents.Add(SPFileVersionEventType.Share);
							}
						}
						if (flag)
						{
							spreliabilityMonitor.Success(null);
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9183619U), "Couldn't create or update item in RSI", null);
						}
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9183620U), "Invalid or null ListItem", null);
					}
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9183621U), ex2, null);
					throw;
				}
			}
		}

		// Token: 0x0601393B RID: 80187 RVA: 0x007930A0 File Offset: 0x007912A0
		private static void SendSharedWithInformation(SPSecurableObject target, List<DocumentSharingKnownPrincipal> principals)
		{
			if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceEntryPointsKillSwitch, "1/16/2018", "CILItemReferenceEntryPointsKillSwitch"))
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_EntryPoints, SPOperationId.ItemReference_EntryPoints_SPSharingPermissionsHelper);
				try
				{
					try
					{
						SPSharingPermissionsHelper.SendSharedWithInformationInternal(target, principals);
						itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23475939U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SendSharedWithInformation: Exception encountered while sending SharedWith information. Exception: {0}.", new object[] { ex });
						itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
					}
					return;
				}
				finally
				{
					SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "SendSharedWithInformation", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Sharing\\SPSharingPermissionsHelper.cs", 1554);
				}
			}
			try
			{
				SPSharingPermissionsHelper.SendSharedWithInformationInternal(target, principals);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(34997381U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SendSharedWithInformation: Exception encountered while sending SharedWith information. Exception: {0}.", new object[] { ex2 });
			}
		}

		// Token: 0x0601393C RID: 80188 RVA: 0x007931A4 File Offset: 0x007913A4
		private static void SendSharedWithInformationInternal(SPSecurableObject target, List<DocumentSharingKnownPrincipal> principals)
		{
			List<SPPrincipal> list;
			List<SPPrincipal> list2;
			SPSharingPermissionsHelper.DocumentSharingPrincipalsToSPPrincipals(principals, out list, out list2);
			SPListItem splistItem = target as SPListItem;
			ULS.SendTraceTag(22426338U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SendSharedWithInformationInternal: Item Reference entry point for sharing [{0}] to [{1}] users.", new object[]
			{
				(splistItem == null) ? "null---not a SPListItem" : splistItem.UniqueId.ToString(),
				list.Count
			});
		}

		// Token: 0x0601393D RID: 80189 RVA: 0x00793210 File Offset: 0x00791410
		private static void DocumentSharingPrincipalsToSPPrincipals(IList<DocumentSharingKnownPrincipal> documentSharingPrincipals, out List<SPPrincipal> sharedPrincipals, out List<SPPrincipal> unsharedPrincipals)
		{
			sharedPrincipals = new List<SPPrincipal>();
			unsharedPrincipals = new List<SPPrincipal>();
			foreach (DocumentSharingKnownPrincipal documentSharingKnownPrincipal in documentSharingPrincipals)
			{
				if (!documentSharingKnownPrincipal.PrincipalOperationAlreadyFailed && documentSharingKnownPrincipal.SharingResult.Status)
				{
					if (documentSharingKnownPrincipal.IsIntendedForRemoval)
					{
						unsharedPrincipals.Add(documentSharingKnownPrincipal.SpPrincipal);
					}
					else
					{
						sharedPrincipals.Add(documentSharingKnownPrincipal.SpPrincipal);
					}
				}
			}
		}

		// Token: 0x0601393E RID: 80190 RVA: 0x00793298 File Offset: 0x00791498
		private static SPFieldUserValueCollection ExcludeGuestUsers(SPFieldUserValueCollection sharedWithUsers, List<string> newlyAddedLoginNames, List<string> guestUserLoginNames, out List<string> newlyAddedLoginNamesNoGuestUsers)
		{
			SPFieldUserValueCollection spfieldUserValueCollection;
			using (new SPMonitoredScope("SPSharingPermissionsHelper.ExcludeGuestUsers: Exclude guest users", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				if (sharedWithUsers == null || newlyAddedLoginNames == null || guestUserLoginNames == null)
				{
					newlyAddedLoginNamesNoGuestUsers = newlyAddedLoginNames;
					spfieldUserValueCollection = sharedWithUsers;
				}
				else
				{
					SPFieldUserValueCollection spfieldUserValueCollection2 = new SPFieldUserValueCollection();
					newlyAddedLoginNamesNoGuestUsers = new List<string>();
					try
					{
						foreach (SPFieldUserValue spfieldUserValue in sharedWithUsers)
						{
							SPUser user = spfieldUserValue.User;
							if (user != null)
							{
								ULS.SendTraceTag(9197080U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingPermissionsHelper.ExcludeGuestUser. User is SPUser, which could be User or Security Group. Name:<name>'{0}'</name>, <name>LoginName:'{1}'</name>, isGuestUser:{2}, principalType:'{3}', Is Title and loginName the same? '{4}'", new object[]
								{
									user.Name,
									user.LoginName,
									user.IsShareByEmailGuestUser,
									user.PrincipalType,
									user.Name != null && user.Name.Equals(user.LoginName, StringComparison.InvariantCultureIgnoreCase)
								});
								if (!user.IsShareByEmailGuestUser)
								{
									spfieldUserValueCollection2.Add(spfieldUserValue);
								}
							}
							else
							{
								ULS.SendTraceTag(9197081U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingPermissionsHelper.ExcludeGuestUser. Not a SPUser, could be SharePoint group. Is Title and loginName the same? '{0}', <name>Title:'{1}'</name>, LoginName:<name>'{2}'</name>", new object[]
								{
									spfieldUserValue.Title != null && spfieldUserValue.Title.Equals(spfieldUserValue.LoginName, StringComparison.InvariantCultureIgnoreCase),
									spfieldUserValue.Title,
									spfieldUserValue.LoginName
								});
							}
						}
						foreach (string text in newlyAddedLoginNames)
						{
							if (!guestUserLoginNames.Contains(text))
							{
								newlyAddedLoginNamesNoGuestUsers.Add(text);
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(9046037U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Failed to exclude guest users, exception: {0}", new object[] { ex });
						throw;
					}
					spfieldUserValueCollection = spfieldUserValueCollection2;
				}
			}
			return spfieldUserValueCollection;
		}

		// Token: 0x0601393F RID: 80191 RVA: 0x007934F0 File Offset: 0x007916F0
		internal static void EnsureUniquePermissions(SPSecurableObject target, bool copyRoleAssignments = true)
		{
			if (target != null && !target.HasUniqueRoleAssignments)
			{
				target.BreakRoleInheritance(copyRoleAssignments);
			}
		}

		// Token: 0x06013940 RID: 80192 RVA: 0x00793504 File Offset: 0x00791704
		internal static void AddUsersToGroup(SPGroup group, List<SPUserInfo> userDetails, SPUserCollection resolvedUsers)
		{
			SPUser[] array = null;
			if (resolvedUsers != null && resolvedUsers.Count != 0)
			{
				array = new SPUser[resolvedUsers.Count];
				((ICollection)resolvedUsers).CopyTo(array, 0);
			}
			if (array == null && (userDetails == null || !userDetails.Any<SPUserInfo>()))
			{
				ULS.SendTraceTag(17326272U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "AddUsersToGroup: Skipping as there are no users to add.");
				return;
			}
			group.Users.AddCollection(userDetails.ToArray(), array);
			SPSharingPermissionsHelper.HandleGroupChangeAudit(SharePointAuditOperation.SharingSet, group, userDetails, resolvedUsers, null);
		}

		// Token: 0x06013941 RID: 80193 RVA: 0x00793574 File Offset: 0x00791774
		internal static void RemoveUsersFromGroup(SPGroup group, SPUserCollection groupUsers, List<SPUserInfo> userInfoList)
		{
			if (groupUsers == null || userInfoList.Count == 0)
			{
				return;
			}
			IList<SPUser> list = new List<SPUser>();
			List<string> list2 = new List<string>();
			foreach (SPUserInfo spuserInfo in userInfoList)
			{
				SPUser byLoginNoThrow = groupUsers.GetByLoginNoThrow(spuserInfo.LoginName);
				if (byLoginNoThrow != null)
				{
					list2.Add(spuserInfo.LoginName);
					list.Add(byLoginNoThrow);
				}
			}
			if (list2.Count > 0)
			{
				string[] array = list2.ToArray();
				groupUsers.RemoveCollection(array);
				SPSharingPermissionsHelper.HandleGroupChangeAudit(SharePointAuditOperation.SharingRevoked, group, null, null, list);
			}
		}

		// Token: 0x06013942 RID: 80194 RVA: 0x00793620 File Offset: 0x00791820
		private static void HandleGroupChangeAudit(SharePointAuditOperation operation, SPGroup group, IList<SPUserInfo> userDetails, SPUserCollection resolvedUsers, IList<SPUser> usersList)
		{
			if (!SPAuditLog.Enabled || SPAuditLog.ShouldSuppressAuditOperation(operation))
			{
				return;
			}
			if (group == null)
			{
				ULS.SendTraceTag(17326273U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleGroupChangeAudit: Current group is null.");
				return;
			}
			if (group.ParentWeb == null)
			{
				ULS.SendTraceTag(17326274U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleGroupChangeAudit: Current group is not associated to a web. Group: '{0}'.", new object[] { group.Name });
				return;
			}
			try
			{
				IList<AffectedPrincipal> list = new List<AffectedPrincipal>();
				if (userDetails != null && userDetails.Any<SPUserInfo>())
				{
					foreach (SPUserInfo spuserInfo in userDetails)
					{
						if (!string.IsNullOrEmpty(spuserInfo.LoginName))
						{
							AffectedPrincipal affectedPrincipal = new AffectedPrincipal(spuserInfo.LoginName);
							list.Add(affectedPrincipal);
						}
					}
				}
				if (resolvedUsers != null && 0 < resolvedUsers.Count)
				{
					foreach (object obj in resolvedUsers)
					{
						SPUser spuser = (SPUser)obj;
						if (spuser != null)
						{
							AffectedPrincipal affectedPrincipal2 = new AffectedPrincipal(spuser);
							list.Add(affectedPrincipal2);
						}
					}
				}
				if (usersList != null && 0 < usersList.Count)
				{
					foreach (SPUser spuser2 in usersList)
					{
						if (spuser2 != null)
						{
							AffectedPrincipal affectedPrincipal3 = new AffectedPrincipal(spuser2);
							list.Add(affectedPrincipal3);
						}
					}
				}
				if (list.Any<AffectedPrincipal>())
				{
					string text = ((SharePointAuditOperation.SharingSet == operation) ? "Added to group" : "Removed from group");
					SPAuditContext spauditContext = new SPAuditContext();
					spauditContext.EventData.Add(text, group.Name);
					SharePointSharingOperationAuditRecord.WriteItem(operation, group.ParentWeb, list, spauditContext, true, default(Guid));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17334410U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleGroupChangeAudit: Exception encountered for operation '{0}': '{1}'.", new object[]
				{
					operation,
					ex.ToString()
				});
			}
		}

		// Token: 0x06013943 RID: 80195 RVA: 0x0079387C File Offset: 0x00791A7C
		internal static bool PrincipalHasSufficientPermissions(SPSecurableObject target, DocumentSharingKnownPrincipal principal)
		{
			SPUser spuser = principal.SpPrincipal as SPUser;
			SPBasePermissions spbasePermissions;
			if (spuser != null)
			{
				spbasePermissions = target.GetUserEffectivePermissionsOptimized(spuser);
			}
			else
			{
				SPGroup spgroup = principal.SpPrincipal as SPGroup;
				if (spgroup != null)
				{
					spbasePermissions = SPSharingPermissionsHelper.GetCombinedPermissionsForPrincipal(target, principal.SpPrincipal);
				}
				else
				{
					spbasePermissions = target.GetUserEffectivePermissions(principal.LoginName);
				}
			}
			return (spbasePermissions & principal.RoleDefinition.BasePermissions) == principal.RoleDefinition.BasePermissions;
		}

		// Token: 0x06013944 RID: 80196 RVA: 0x007938E8 File Offset: 0x00791AE8
		internal static bool UserHasPermissions(SPUser user, SPBasePermissions targetPermissions, SPSecurableObject targetSecurable)
		{
			SPBasePermissions userEffectivePermissionsOptimized = targetSecurable.GetUserEffectivePermissionsOptimized(user);
			return (userEffectivePermissionsOptimized & targetPermissions) == targetPermissions;
		}

		// Token: 0x06013945 RID: 80197 RVA: 0x00793908 File Offset: 0x00791B08
		internal static bool PermissionsAreAtLeastContributorLevel(SPBasePermissions proposedPermissions)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.DeleteVersions | SPBasePermissions.ManagePersonalViews | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseDirectories | SPBasePermissions.BrowseUserInfo | SPBasePermissions.AddDelPrivateWebParts | SPBasePermissions.UpdatePersonalWebParts | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts | SPBasePermissions.EditMyUserInfo;
			return (proposedPermissions & spbasePermissions) == spbasePermissions;
		}

		// Token: 0x06013946 RID: 80198 RVA: 0x00793928 File Offset: 0x00791B28
		internal static bool RoleDefinitionIncludesEditAccess(SPRoleDefinition roleDefinition)
		{
			SPBasePermissions basePermissions = roleDefinition.BasePermissions;
			SPBasePermissions spbasePermissions = SPBasePermissions.EditListItems;
			return (basePermissions & spbasePermissions) == spbasePermissions;
		}

		// Token: 0x06013947 RID: 80199 RVA: 0x00793948 File Offset: 0x00791B48
		internal static bool UserNeedsExtraPermissions(SPSecurableObject target, string loginName, SPBasePermissions proposedPermissions)
		{
			SPBasePermissions userEffectivePermissions = target.GetUserEffectivePermissions(loginName);
			return (userEffectivePermissions & proposedPermissions) != proposedPermissions;
		}

		// Token: 0x06013948 RID: 80200 RVA: 0x0079396C File Offset: 0x00791B6C
		internal static bool GroupNeedsExtraPermissions(SPSecurableObject target, SPGroup group, SPBasePermissions proposedPermissions)
		{
			SPBasePermissions combinedPermissionsForPrincipal = SPSharingPermissionsHelper.GetCombinedPermissionsForPrincipal(target, group);
			return (combinedPermissionsForPrincipal & proposedPermissions) != proposedPermissions;
		}

		// Token: 0x06013949 RID: 80201 RVA: 0x00793998 File Offset: 0x00791B98
		internal static bool NeedsExtraPermissions(SPSecurableObject target, SPWeb web, List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPRoleDefinitionBindingCollection roleBindings)
		{
			bool flag = false;
			SPBasePermissions combinedPermissionsFromRoleBindings = SPSharingPermissionsHelper.GetCombinedPermissionsFromRoleBindings(roleBindings);
			List<string> list = new List<string>();
			list.AddRange(userInfoList.ConvertAll<string>((SPUserInfo user) => user.LoginName));
			list.AddRange(userList);
			foreach (string text in list)
			{
				if (SPSharingPermissionsHelper.UserNeedsExtraPermissions(target, text, combinedPermissionsFromRoleBindings))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				SPGroupCollection collection = web.SiteGroups.GetCollection(groupList.ToArray());
				foreach (object obj in collection)
				{
					SPGroup spgroup = (SPGroup)obj;
					if (SPSharingPermissionsHelper.GroupNeedsExtraPermissions(target, spgroup, combinedPermissionsFromRoleBindings))
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x0601394A RID: 80202 RVA: 0x00793A9C File Offset: 0x00791C9C
		internal static SPBasePermissions GetCombinedPermissionsForPrincipal(SPSecurableObject securable, SPPrincipal principal)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			if (principal != null)
			{
				SPRoleAssignmentCollection roleAssignments = securable.RoleAssignments;
				SPRoleAssignment sproleAssignment = roleAssignments.TryGetByPrincipalId(principal.ID);
				if (sproleAssignment != null)
				{
					SPRoleDefinitionBindingCollection roleDefinitionBindings = sproleAssignment.RoleDefinitionBindings;
					spbasePermissions = SPSharingPermissionsHelper.GetCombinedPermissionsFromRoleBindings(roleDefinitionBindings);
				}
			}
			return spbasePermissions;
		}

		// Token: 0x0601394B RID: 80203 RVA: 0x00793AD8 File Offset: 0x00791CD8
		internal static SPBasePermissions GetCombinedPermissionsFromRoleBindings(SPRoleDefinitionBindingCollection principalRoleBindings)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			if (principalRoleBindings != null)
			{
				foreach (object obj in principalRoleBindings)
				{
					SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj;
					spbasePermissions |= sproleDefinition.BasePermissions;
				}
			}
			return spbasePermissions;
		}

		// Token: 0x0601394C RID: 80204 RVA: 0x00793B38 File Offset: 0x00791D38
		internal static List<SPBasePermissions> GetRequiredPermissionsToPerformAclPropagation(SPWeb spWeb)
		{
			List<SPBasePermissions> list = new List<SPBasePermissions>();
			list.Add(SPBasePermissions.ManagePermissions);
			if (spWeb != null && SPUtility.IsCompatibilityLevel15Up && spWeb.MembersCanShare)
			{
				SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(spWeb);
				if (standardRoleDefinitions != null && standardRoleDefinitions.Editor != null)
				{
					list.Add(standardRoleDefinitions.Editor.BasePermissions);
				}
			}
			return list;
		}

		// Token: 0x0601394D RID: 80205 RVA: 0x00793B90 File Offset: 0x00791D90
		internal static bool DoesUserHavePermissions(SPUser user, SPSecurableObject securable, SPBasePermissions targetPermissions)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			bool flag = SPKillSwitch.IsActivated(SPSharingPermissionsHelper.FallbackToUserTokenKSId, "12/19/2017", "FallbackToUserToken.");
			bool flag2;
			try
			{
				if (user.ExtToken != null)
				{
					spbasePermissions = securable.GetUserEffectivePermissionsOptimized(user);
					ULS.SendTraceTag(24470729U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DoesUserHavePermissions: Using ExtToken. User = {0}. Permissions = {1}", new object[] { user.LoginName, spbasePermissions });
					if (!flag && (spbasePermissions & targetPermissions) == targetPermissions)
					{
						return true;
					}
				}
				if (!flag || spbasePermissions == SPBasePermissions.EmptyMask)
				{
					spbasePermissions = SPUtility.GetPermissionsCore(user.UserToken, securable, false, true).Permissions;
					ULS.SendTraceTag(24470730U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DoesUserHavePermissions: Using UserToken. User = {0}. Permissions = {1}", new object[] { user.LoginName, spbasePermissions });
				}
				flag2 = (spbasePermissions & targetPermissions) == targetPermissions;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24470732U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DoesUserHavePermissions: Failed to verify permissions of user. Login Name = {0}. Exception = {1}.", new object[] { user.LoginName, ex });
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x0601394E RID: 80206 RVA: 0x00793CA8 File Offset: 0x00791EA8
		internal static IEnumerable<SPRoleDefinition> GetAssociatedRoleDefinitions(SPWeb targetWeb, out int defaultRoleDefinitionId)
		{
			return SPSharingPermissionsHelper.GetAssociatedRoleDefinitions(targetWeb, false, out defaultRoleDefinitionId);
		}

		// Token: 0x0601394F RID: 80207 RVA: 0x00793CB4 File Offset: 0x00791EB4
		internal static IEnumerable<SPRoleDefinition> GetAssociatedRoleDefinitions(SPWeb targetWeb, bool usePredefinedRoles, out int defaultRoleDefinitionId)
		{
			List<SPRoleDefinition> list = new List<SPRoleDefinition>();
			SPRoleDefinition sproleDefinition = null;
			SPRoleDefinition sproleDefinition2 = null;
			SPRoleDefinition sproleDefinition3 = null;
			int num = -1;
			int num2 = -1;
			if (usePredefinedRoles)
			{
				num2 = SPDocumentSharingManager.GetRoleDefinitionIdFromWeb(targetWeb, Role.View);
				num = SPDocumentSharingManager.GetRoleDefinitionIdFromWeb(targetWeb, Role.Edit);
			}
			foreach (object obj in targetWeb.RoleDefinitions)
			{
				SPRoleDefinition sproleDefinition4 = (SPRoleDefinition)obj;
				if (sproleDefinition4.Type != SPRoleType.Guest && (!usePredefinedRoles || sproleDefinition4.Id == num || sproleDefinition4.Id == num2) && sproleDefinition4.Type != SPRoleType.System)
				{
					if (targetWeb.UseEditRole && sproleDefinition4.Type == SPRoleType.Editor)
					{
						sproleDefinition = sproleDefinition4;
					}
					if (sproleDefinition4.Type == SPRoleType.Contributor)
					{
						sproleDefinition2 = sproleDefinition4;
					}
					else if (sproleDefinition4.Type == SPRoleType.Reader)
					{
						sproleDefinition3 = sproleDefinition4;
					}
					list.Add(sproleDefinition4);
				}
			}
			if (usePredefinedRoles)
			{
				defaultRoleDefinitionId = num;
			}
			else
			{
				defaultRoleDefinitionId = ((sproleDefinition != null) ? sproleDefinition.Id : ((sproleDefinition2 != null) ? sproleDefinition2.Id : ((sproleDefinition3 != null) ? sproleDefinition3.Id : (-1))));
			}
			return list;
		}

		// Token: 0x06013950 RID: 80208 RVA: 0x00793DD0 File Offset: 0x00791FD0
		internal static SPRoleDefinition GetAssociatedDefaultRoleDefinition(SPWeb targetWeb, bool usePredefinedRoles)
		{
			SPRoleDefinition sproleDefinition = null;
			SPRoleDefinition sproleDefinition2 = null;
			SPRoleDefinition sproleDefinition3 = null;
			if (usePredefinedRoles)
			{
				return SPDocumentSharingManager.GetRoleDefinitionFromWeb(targetWeb, Role.Edit);
			}
			foreach (object obj in targetWeb.RoleDefinitions)
			{
				SPRoleDefinition sproleDefinition4 = (SPRoleDefinition)obj;
				if (sproleDefinition4.Type != SPRoleType.Guest)
				{
					if (targetWeb.UseEditRole && sproleDefinition4.Type == SPRoleType.Editor)
					{
						sproleDefinition = sproleDefinition4;
					}
					if (sproleDefinition4.Type == SPRoleType.Contributor)
					{
						sproleDefinition2 = sproleDefinition4;
					}
					else if (sproleDefinition4.Type == SPRoleType.Reader)
					{
						sproleDefinition3 = sproleDefinition4;
					}
				}
			}
			if (sproleDefinition != null)
			{
				return sproleDefinition;
			}
			if (sproleDefinition2 != null)
			{
				return sproleDefinition2;
			}
			if (sproleDefinition3 == null)
			{
				return null;
			}
			return sproleDefinition3;
		}

		// Token: 0x06013951 RID: 80209 RVA: 0x00793E80 File Offset: 0x00792080
		internal static void GetUserAndGroupInfoFromResolvedEntities(ArrayList resolvedEntities, out List<string> userLoginsList, out List<string> groupList, out List<string> externalUsersList, out List<SPUserInfo> userInfoList)
		{
			userLoginsList = new List<string>();
			groupList = new List<string>();
			externalUsersList = new List<string>();
			userInfoList = new List<SPUserInfo>();
			foreach (object obj in resolvedEntities)
			{
				PickerEntity pickerEntity = (PickerEntity)obj;
				if (PeopleEditor.FIsEntityFromAcceptAnyEmailAddress(pickerEntity))
				{
					externalUsersList.Add(pickerEntity.Key);
				}
				else if (pickerEntity.EntityData.ContainsKey(PeopleEditor.PeopleInfo.SPGroupId))
				{
					groupList.Add(pickerEntity.Key);
				}
				else if (SPKillSwitch.IsActivated(SPSharingPermissionsHelper.FixSharingInvitationIssueWithPendingUserKSId, "02/12/2018", "FixSharingInvitationIssueWithPendingUser") && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenGuestsInGroupHandlePendingUser) && PeopleEditor.FIsEntityPendingGuestUser(pickerEntity) && pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email] != null)
				{
					ULS.SendTraceTag(18163137U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Found Pending Guest User. Invite will be sent for the user '{0}'.", new object[] { pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email].ToString() });
					externalUsersList.Add(pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email].ToString());
				}
				else
				{
					userLoginsList.Add(pickerEntity.Key);
					SPUserInfo spuserInfo = default(SPUserInfo);
					spuserInfo.LoginName = pickerEntity.Key;
					spuserInfo.Email = (string)pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email];
					spuserInfo.Name = pickerEntity.DisplayText;
					spuserInfo.Notes = string.Empty;
					spuserInfo.IsExternalUser = PeopleEditor.FIsGuestUserEntity(pickerEntity);
					userInfoList.Add(spuserInfo);
				}
			}
		}

		// Token: 0x06013952 RID: 80210 RVA: 0x0079403C File Offset: 0x0079223C
		internal static bool ResolvedEntitiesContainGroup(ArrayList resolvedEntities)
		{
			List<string> list;
			List<string> list2;
			List<string> list3;
			List<SPUserInfo> list4;
			SPSharingPermissionsHelper.GetUserAndGroupInfoFromResolvedEntities(resolvedEntities, out list, out list2, out list3, out list4);
			return list2 != null && list2.Count > 0;
		}

		// Token: 0x06013953 RID: 80211 RVA: 0x0079406C File Offset: 0x0079226C
		internal static void InitializePrincipalsAndRoleDefinitionsBulk(SPWeb web, List<DocumentSharingKnownPrincipal> principals, SPUserCollection resolvedUsers)
		{
			ULS.SendTraceTag(7094731U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.InitializePrincipalsAndRoleDefinitionsBulk (first pass): Entering method with web.Url={1}", new object[] { "DocumentSharing", web.Url });
			List<string> list = new List<string>();
			foreach (DocumentSharingKnownPrincipal documentSharingKnownPrincipal in principals)
			{
				try
				{
					if (documentSharingKnownPrincipal.PrincipalOperationAlreadyFailed || documentSharingKnownPrincipal.SharingResult.Status)
					{
						ULS.SendTraceTag(7094732U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.InitializePrincipalsAndRoleDefinitionsBulk (first pass): Something failed for the current principal. PrincipalOperationAlreadyFailed={1}, SharingResult.User={2}, SharingResult.Status={3}", new object[]
						{
							"DocumentSharing",
							documentSharingKnownPrincipal.PrincipalOperationAlreadyFailed.ToString(),
							(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.User : string.Empty,
							(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.Status.ToString() : string.Empty
						});
					}
					else
					{
						SPPrincipal spprincipal = null;
						if (documentSharingKnownPrincipal.IsGroup)
						{
							spprincipal = web.SiteGroups[documentSharingKnownPrincipal.LoginName];
							ULS.SendTraceTag(7094733U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.InitializePrincipalsAndRoleDefinitionsBulk (first pass): Tried retrieving group from web's SiteGroups by LoginName:{1}. Group ID:{2}", new object[]
							{
								"DocumentSharing",
								documentSharingKnownPrincipal.LoginName,
								(spprincipal != null) ? spprincipal.ID.ToString() : "N/A"
							});
						}
						else
						{
							try
							{
								spprincipal = resolvedUsers.GetByLoginNoThrow(documentSharingKnownPrincipal.LoginName);
								ULS.SendTraceTag(7094734U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.InitializePrincipalsAndRoleDefinitionsBulk (first pass): [resolvedUsers.GetByLoginNoThrow] Tried retrieving group/user from resolvedUsers by LoginName:{1}. Principal ID:{2}", new object[]
								{
									"DocumentSharing",
									documentSharingKnownPrincipal.LoginName,
									(spprincipal != null) ? spprincipal.ID.ToString() : "N/A"
								});
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(7094735U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.InitializePrincipalsAndRoleDefinitionsBulk (first pass): user not found - {1}:{2}", new object[]
								{
									"DocumentSharing",
									ex.Message,
									ex.ToString()
								});
							}
							if (spprincipal == null)
							{
								try
								{
									SPSharingPermissionsHelper.AddUserToWeb(web, documentSharingKnownPrincipal.LoginName, documentSharingKnownPrincipal.PrincipalInfo);
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(7094736U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.InitializePrincipalsAndRoleDefinitionsBulk: user not added - {1}:{2}", new object[]
									{
										"DocumentSharing",
										ex2.Message,
										ex2.ToString()
									});
								}
								list.Add(documentSharingKnownPrincipal.LoginName);
								continue;
							}
						}
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OM_2381299_GroupSiteEmailResolve) && SPUnifiedGroup.IsUnifiedGroup(spprincipal) && spprincipal is SPUser)
						{
							SPUser spuser = spprincipal as SPUser;
							if (!SPUtility.IsValidEmailAddress(spuser.Email))
							{
								if (documentSharingKnownPrincipal.PrincipalInfo != null && SPUtility.IsValidEmailAddress(documentSharingKnownPrincipal.PrincipalInfo.Email))
								{
									spuser.Email = documentSharingKnownPrincipal.PrincipalInfo.Email;
									ULS.SendTraceTag(8761355U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}.InitializePrincipalsAndRoleDefinitionsBulk: Invalid e-mail address detected '{1}' for unified group: '{2}'. Fixed up address, using principal info, as '{3}'", new object[]
									{
										"DocumentSharing",
										spuser.Email,
										spuser.Name,
										documentSharingKnownPrincipal.PrincipalInfo.Email
									});
								}
								else
								{
									ULS.SendTraceTag(8761356U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}.InitializePrincipalsAndRoleDefinitionsBulk: Invalid e-mail address detected '{1}' for unified group: '{2}'. E-mail fixup failed.", new object[] { "DocumentSharing", spuser.Email, spuser.Name });
									ULS.SendTraceTag(8761357U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}.InitializePrincipalsAndRoleDefinitionsBulk: Invalid e-mail address also detected in the fallback Principal info: '{1}'", new object[]
									{
										"DocumentSharing",
										(documentSharingKnownPrincipal.PrincipalInfo != null) ? documentSharingKnownPrincipal.PrincipalInfo.Email : null
									});
								}
							}
							else
							{
								ULS.SendTraceTag(8761358U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.InitializePrincipalsAndRoleDefinitionsBulk: Unified group '{1}' has a valid e-mail address '{2}'.", new object[] { "DocumentSharing", spuser.Name, spuser.Email });
							}
						}
						SPRoleDefinition roleDefinition = SPSharingPermissionsHelper.GetRoleDefinition(web, documentSharingKnownPrincipal);
						documentSharingKnownPrincipal.InitializeSecondPhase(spprincipal, roleDefinition);
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(7094737U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.InitializePrincipalsAndRoleDefinitionsBulk: Caught an exception :  {1}", new object[] { "DocumentSharing", ex3 });
					documentSharingKnownPrincipal.SetSharingResultFailureAndMessage("InitializePrincipalsAndRoleDefinitionsBulk", ex3);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			SPUserCollection collection = web.SiteUsers.GetCollection(list.ToArray());
			foreach (DocumentSharingKnownPrincipal documentSharingKnownPrincipal2 in principals)
			{
				try
				{
					if (!documentSharingKnownPrincipal2.PrincipalOperationAlreadyFailed && !documentSharingKnownPrincipal2.SharingResult.Status && documentSharingKnownPrincipal2.SpPrincipal == null)
					{
						SPPrincipal spprincipal2 = null;
						if (!documentSharingKnownPrincipal2.IsGroup)
						{
							try
							{
								spprincipal2 = collection.GetByLoginNoThrow(documentSharingKnownPrincipal2.LoginName);
							}
							catch (Exception ex4)
							{
								ULS.SendTraceTag(7094738U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.InitializePrincipalsAndRoleDefinitionsBulk (second pass): user not found - {1}:{2}", new object[]
								{
									"DocumentSharing",
									ex4.Message,
									ex4.ToString()
								});
							}
							if (spprincipal2 == null)
							{
								ULS.SendTraceTag(7094739U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "{0}.InitializePrincipalsAndRoleDefinitionsBulk: user not created - {1}:{2}", new object[]
								{
									"DocumentSharing",
									SPResource.GetString("UserCreationFailure", new object[] { documentSharingKnownPrincipal2.LoginName })
								});
							}
						}
						SPRoleDefinition roleDefinition2 = SPSharingPermissionsHelper.GetRoleDefinition(web, documentSharingKnownPrincipal2);
						documentSharingKnownPrincipal2.InitializeSecondPhase(spprincipal2, roleDefinition2);
					}
				}
				catch (Exception ex5)
				{
					documentSharingKnownPrincipal2.SetSharingResultFailureAndMessage("InitializePrincipalsAndRoleDefinitionsBulk", ex5);
				}
			}
		}

		// Token: 0x06013954 RID: 80212 RVA: 0x007946D0 File Offset: 0x007928D0
		private static SPRoleDefinition GetRoleDefinition(SPWeb web, DocumentSharingKnownPrincipal principal)
		{
			SPRoleDefinition sproleDefinition;
			if (principal.RoleDefinition != null)
			{
				sproleDefinition = principal.RoleDefinition;
			}
			else
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
				{
					sproleDefinition = SPDocumentSharingManager.GetRoleDefinitionFromWeb(web, principal.SharingRole);
					if (sproleDefinition == null && principal.SharingRole == Role.Review)
					{
						SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(web);
						sproleDefinition = standardRoleDefinitions.EnsureReviewer();
					}
				}
			}
			return sproleDefinition;
		}

		// Token: 0x06013955 RID: 80213 RVA: 0x00794744 File Offset: 0x00792944
		private static void AddUserToWeb(SPWeb web, string loginName, SPPrincipalInfo pIn)
		{
			SPPrincipalInfo spprincipalInfo;
			if (pIn == null)
			{
				spprincipalInfo = SPUtility.ResolvePrincipalInternal(web, null, null, loginName, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.All, null, false, true);
			}
			else
			{
				spprincipalInfo = pIn;
			}
			if (spprincipalInfo == null)
			{
				ULS.SendTraceTag(7094740U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "{0}.AddUserToWeb: user not resolved - {1}:{2}", new object[]
				{
					"DocumentSharing",
					SPResource.GetString("UserCreationFailure", new object[] { loginName })
				});
				return;
			}
			if (spprincipalInfo.PrincipalId < 0)
			{
				web.SiteUsers.Add(spprincipalInfo.LoginName, spprincipalInfo.Email, spprincipalInfo.DisplayName, string.Empty, spprincipalInfo.OtherMails);
			}
		}

		// Token: 0x06013956 RID: 80214 RVA: 0x007947E8 File Offset: 0x007929E8
		private static void HandleSufficientPermissionsOrBreakInheritanceBulk(SPSecurableObject target, List<DocumentSharingKnownPrincipal> principals, bool additivePermissions)
		{
			bool flag = false;
			foreach (DocumentSharingKnownPrincipal documentSharingKnownPrincipal in principals)
			{
				try
				{
					if (documentSharingKnownPrincipal.PrincipalOperationAlreadyFailed || documentSharingKnownPrincipal.SharingResult.Status)
					{
						ULS.SendTraceTag(7094741U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.HandleSufficientPermissionsOrBreakInheritanceBulk: Something failed for the current principal. PrincipalOperationAlreadyFailed={1}, SharingResult.User={2}, SharingResult.Status={3}", new object[]
						{
							"DocumentSharing",
							documentSharingKnownPrincipal.PrincipalOperationAlreadyFailed,
							(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.User : string.Empty,
							(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.Status.ToString() : string.Empty
						});
					}
					else if (additivePermissions && documentSharingKnownPrincipal.ValidateExistingPermissions)
					{
						if (documentSharingKnownPrincipal.RoleDefinition == null)
						{
							ULS.SendTraceTag(20316565U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.HandleSufficientPermissionsOrBreakInheritanceBulk: The role definition is null, cannot check existing permissions. SharingRole = {1}, SharingResult.User=<name>{2}</name>, SharingResult.Status={3}, SharingResult.CurrentRole={4}", new object[]
							{
								"DocumentSharing",
								documentSharingKnownPrincipal.SharingRole,
								(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.User : string.Empty,
								(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.Status.ToString() : string.Empty,
								(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.CurrentRole.ToString() : string.Empty
							});
						}
						else
						{
							bool flag2 = false;
							using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
							{
								flag2 = SPSharingPermissionsHelper.PrincipalHasSufficientPermissions(target, documentSharingKnownPrincipal);
							}
							if (flag2)
							{
								documentSharingKnownPrincipal.SharingResult.CurrentRole = documentSharingKnownPrincipal.SharingRole;
								documentSharingKnownPrincipal.SharingResult.Status = true;
								documentSharingKnownPrincipal.InitializeShouldSendEmailNotification(true);
								ULS.SendTraceTag(7094742U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.HandleSufficientPermissionsOrBreakInheritanceBulk: Principal already has sufficient permissions for target, SharingResult.User={1}, SharingResult.Status={2}, SharingResult.CurrentRole={3}", new object[]
								{
									"DocumentSharing",
									(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.User : string.Empty,
									(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.Status.ToString() : string.Empty,
									(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.CurrentRole.ToString() : string.Empty
								});
							}
							else
							{
								flag = true;
							}
						}
					}
					else
					{
						flag = true;
					}
				}
				catch (Exception ex)
				{
					documentSharingKnownPrincipal.SetSharingResultFailureAndMessage("HandleSufficientPermissionsOrBreakInheritanceBulk", ex);
				}
			}
			if (flag)
			{
				SPSharingPermissionsHelper.EnsureUniquePermissions(target, true);
				ULS.SendTraceTag(7094743U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.RemoveRoleAssignment:Ensured unique permissions on the target", new object[] { "DocumentSharing" });
			}
		}

		// Token: 0x06013957 RID: 80215 RVA: 0x00794B08 File Offset: 0x00792D08
		private static void RemovePrincipalsRoleAssignmentsBulk(SPSecurableObject target, List<DocumentSharingKnownPrincipal> principals, bool propagateAcl)
		{
			using (new SPMonitoredScope("SPSharingPermissionsHelper.RemoveRoleAssignmentBulkHelper()"))
			{
				if (target.RoleAssignments != null && target.RoleAssignments.Count > 0)
				{
					Dictionary<int, DocumentSharingKnownPrincipal> dictionary = new Dictionary<int, DocumentSharingKnownPrincipal>();
					foreach (DocumentSharingKnownPrincipal documentSharingKnownPrincipal in principals)
					{
						if (!documentSharingKnownPrincipal.PrincipalOperationAlreadyFailed && !documentSharingKnownPrincipal.SharingResult.Status)
						{
							if (documentSharingKnownPrincipal.SpPrincipal != null)
							{
								try
								{
									if (target.RoleAssignments.TryGetByPrincipalId(documentSharingKnownPrincipal.SpPrincipal.ID) != null)
									{
										dictionary.Add(documentSharingKnownPrincipal.SpPrincipal.ID, documentSharingKnownPrincipal);
									}
									continue;
								}
								catch (ArgumentException ex)
								{
									ULS.SendTraceTag(7094744U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.RemoveRoleAssignment:{1}:{2}", new object[]
									{
										"DocumentSharing",
										ex.Message,
										ex.ToString()
									});
									continue;
								}
							}
							foreach (object obj in target.RoleAssignments)
							{
								SPRoleAssignment sproleAssignment = (SPRoleAssignment)obj;
								string text;
								if (sproleAssignment.Member is SPUser)
								{
									text = ((SPUser)sproleAssignment.Member).LoginName;
								}
								else
								{
									text = ((SPGroup)sproleAssignment.Member).Name;
								}
								if (text == documentSharingKnownPrincipal.LoginName)
								{
									dictionary.Add(documentSharingKnownPrincipal.PrincipalInfo.PrincipalId, documentSharingKnownPrincipal);
									break;
								}
							}
						}
					}
					foreach (KeyValuePair<int, DocumentSharingKnownPrincipal> keyValuePair in dictionary)
					{
						try
						{
							target.RoleAssignments.RemoveMembers(new int[] { keyValuePair.Key }, -1, !propagateAcl);
						}
						catch (Exception ex2)
						{
							keyValuePair.Value.SetSharingResultFailureAndMessage("RemoveRoleAssignmentBulkHelper", ex2);
						}
					}
				}
			}
		}

		// Token: 0x06013958 RID: 80216 RVA: 0x00794DAC File Offset: 0x00792FAC
		internal static void AddPrincipalsRoleAssignmentsBulk(SPSecurableObject target, List<DocumentSharingKnownPrincipal> principals, bool propagateAcl, List<SPBasePermissions> requiredPermsForPropagation, bool additivePermissions)
		{
			bool flag = false;
			bool flag2 = SPSharingUtility.ShouldAllowEveryoneClaim();
			bool flag3 = SPSharingUtility.ShouldAllowEveryoneExceptExternalUsersClaim();
			bool flag4 = SPSharingUtility.ShouldAllowAllUsersClaim();
			foreach (DocumentSharingKnownPrincipal documentSharingKnownPrincipal in principals)
			{
				try
				{
					if (additivePermissions || documentSharingKnownPrincipal.RoleDefinition != null)
					{
						if (!SPSharingUtility.IsClaimAllowed(documentSharingKnownPrincipal.LoginName, flag2, flag3, flag4))
						{
							flag = true;
							string text = ((documentSharingKnownPrincipal.SpPrincipal != null) ? documentSharingKnownPrincipal.SpPrincipal.Name : documentSharingKnownPrincipal.LoginName);
							throw SPSharingUtility.CreateClaimNotAllowedException(text);
						}
						if (!SPKillSwitch.IsActivated(SPSharingPermissionsHelper.CheckPrincipalCanBeSharedToOnODBKSId, "03/27/2018", "Checking user can be shared to on ODB on legacy office client API") && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AllowSelectUsersAccessToODBSetting))
						{
							SPWeb spwebFromSecurableObject = SPSharingUtility.GetSPWebFromSecurableObject(target);
							if (spwebFromSecurableObject != null && spwebFromSecurableObject.Site.SiteSubscription != null)
							{
								SPSiteSubscriptionSharingSettings sharingSettings = spwebFromSecurableObject.Site.SiteSubscription.SharingSettings;
								if (sharingSettings != null && !SPSharingSettingsManager.CheckPrincipalCanBeSharedToOnODB(spwebFromSecurableObject, sharingSettings, documentSharingKnownPrincipal))
								{
									ULS.SendTraceTag(36726348U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "AddPrincipalsRoleAssignmentsBulk: User/group {0} is not in allowed security group to have access to ODB.", new object[] { documentSharingKnownPrincipal.LoginName });
									throw new InvalidOperationException(SPResource.GetString("ClientPeoplePickerEmailBlockedForODBByAdmin", new object[0]))
									{
										Data = 
										{
											{
												ObjectSharingContext.ShareFailureKey,
												ObjectSharingContext.ShareFailure.SharingToBlockedUserOnODB
											},
											{
												ObjectSharingContext.ExpectedShareFailureKey,
												true
											}
										}
									};
								}
							}
						}
						SPSharingPermissionsHelper.HandleRoleAssignmentAudit(SharePointAuditOperation.SharingSet, target, documentSharingKnownPrincipal);
					}
					if (documentSharingKnownPrincipal.PrincipalOperationAlreadyFailed || documentSharingKnownPrincipal.SharingResult.Status)
					{
						ULS.SendTraceTag(7094745U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.AddPrincipalsRoleAssignmentsBulk: Something failed for the current principal. PrincipalOperationAlreadyFailed={1}, SharingResult.User={2}, SharingResult.Status={3}", new object[]
						{
							"DocumentSharing",
							documentSharingKnownPrincipal.PrincipalOperationAlreadyFailed,
							(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.User : string.Empty,
							(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.Status.ToString() : string.Empty
						});
					}
					else if (documentSharingKnownPrincipal.RoleDefinition != null)
					{
						SPRoleAssignment roleAssigment = documentSharingKnownPrincipal.RoleAssigment;
						roleAssigment.RoleDefinitionBindings.Add(documentSharingKnownPrincipal.RoleDefinition);
						target.RoleAssignments.Add(roleAssigment, propagateAcl, requiredPermsForPropagation);
						documentSharingKnownPrincipal.SharingResult.CurrentRole = documentSharingKnownPrincipal.SharingRole;
						documentSharingKnownPrincipal.SharingResult.Status = true;
						documentSharingKnownPrincipal.InitializeShouldSendEmailNotification(true);
						ULS.SendTraceTag(7094746U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.AddPrincipalsRoleAssignmentsBulk: Role assignment done for target, SharingResult.User={1}, SharingResult.Status={2}, SharingResult.CurrentRole={3}", new object[]
						{
							"DocumentSharing",
							(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.User : string.Empty,
							(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.Status.ToString() : string.Empty,
							(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.CurrentRole.ToString() : string.Empty
						});
					}
					else if (documentSharingKnownPrincipal.SharingRole != Role.None)
					{
						ULS.SendTraceTag(7094747U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.AddRoleAssignmentBulkHelper:{1}:{2}", new object[]
						{
							"DocumentSharing",
							SPResource.GetString("CouldNotMakeAUniqueRoleDefinitionName", new object[] { documentSharingKnownPrincipal.SharingRole.ToString() }),
							documentSharingKnownPrincipal.LoginName
						});
						documentSharingKnownPrincipal.SetSharingResultFailure();
						documentSharingKnownPrincipal.SharingResult.Message = "DocumentSharing: " + SPResource.GetString("CouldNotMakeAUniqueRoleDefinitionName", new object[] { documentSharingKnownPrincipal.SharingRole.ToString() }) + ": " + documentSharingKnownPrincipal.LoginName;
					}
					else
					{
						documentSharingKnownPrincipal.SharingResult.CurrentRole = documentSharingKnownPrincipal.SharingRole;
						documentSharingKnownPrincipal.SharingResult.Status = true;
						ULS.SendTraceTag(7094748U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.AddPrincipalsRoleAssignmentsBulk: Role assignment NOT changed for target, SharingResult.User={1}, SharingResult.Status={2}, SharingResult.CurrentRole={3}", new object[]
						{
							"DocumentSharing",
							(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.User : string.Empty,
							(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.Status.ToString() : string.Empty,
							(documentSharingKnownPrincipal.SharingResult != null) ? documentSharingKnownPrincipal.SharingResult.CurrentRole.ToString() : string.Empty
						});
					}
				}
				catch (Exception ex)
				{
					if (flag)
					{
						throw;
					}
					if (propagateAcl && !SPKillSwitch.IsActivated(SPSharingPermissionsHelper.RethrowTooManySubscopesExceptionKSId, "11/23/2017", "RethrowTooManySubscopesExceptionKSId"))
					{
						SPException ex2 = ex as SPException;
						if (ex2 != null && ex2.ErrorCode == -2147352566)
						{
							ULS.SendTraceTag(25798668U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}.AddPrincipalsRoleAssignmentsBulk: Cannot propagate ACL because the target object has too many child items. Exception: {1}", new object[] { "DocumentSharing", ex2 });
							throw;
						}
					}
					documentSharingKnownPrincipal.SetSharingResultFailureAndMessage("AddRoleAssignmentBulk", ex);
				}
			}
		}

		// Token: 0x06013959 RID: 80217 RVA: 0x0079531C File Offset: 0x0079351C
		private static void HandleRoleAssignmentAudit(SharePointAuditOperation operationType, SPSecurableObject target, DocumentSharingKnownPrincipal principal)
		{
			if (!SPAuditLog.Enabled || SPAuditLog.ShouldSuppressAuditOperation(operationType))
			{
				return;
			}
			if (principal == null || principal.PrincipalOperationAlreadyFailed)
			{
				ULS.SendTraceTag(17326275U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleRoleAssignmentAudit: Invalid principal encountered: '{0}'.", new object[] { (principal != null) ? principal.LoginName : string.Empty });
				return;
			}
			try
			{
				SPAuditContext spauditContext = new SPAuditContext();
				if (principal.RoleDefinition != null && SharePointAuditOperation.SharingRevoked != operationType)
				{
					spauditContext.EventData.Add("Permissions granted", principal.RoleDefinition.Name);
				}
				if (principal.SpPrincipal != null)
				{
					SharePointSharingOperationAuditRecord.WriteItem(operationType, target, principal.SpPrincipal, spauditContext);
				}
				else if (principal.RoleAssigment != null && principal.RoleAssigment.Member != null)
				{
					SharePointSharingOperationAuditRecord.WriteItem(operationType, target, principal.RoleAssigment.Member, spauditContext);
				}
				else if (!string.IsNullOrEmpty(principal.LoginName))
				{
					ULS.SendTraceTag(17326276U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "HandleRoleAssignmentAudit: Couldn't get SPPrincipal object. Operation: '{0}'. LoginName: '{1}'.", new object[] { operationType, principal.LoginName });
					SharePointSharingOperationAuditRecord.WriteItem(operationType, target, new AffectedPrincipal(principal.LoginName), spauditContext);
				}
				else
				{
					ULS.SendTraceTag(17326277U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleRoleAssignmentAudit: Invalid loginName. Operation: '{0}'.", new object[] { operationType });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17326278U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleRoleAssignmentAudit: Operation: '{0}'. Principal: '{1}'. Exception encountered: '{2}'.", new object[]
				{
					operationType,
					principal.LoginName,
					ex.ToString()
				});
			}
		}

		// Token: 0x0601395A RID: 80218 RVA: 0x007954C0 File Offset: 0x007936C0
		private static bool CheckSystemAccount(List<DocumentSharingKnownPrincipal> principals)
		{
			bool flag = false;
			if (principals != null)
			{
				foreach (DocumentSharingKnownPrincipal documentSharingKnownPrincipal in principals)
				{
					if (documentSharingKnownPrincipal.LoginName != null && documentSharingKnownPrincipal.LoginName.EndsWith("System", StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
					}
				}
				if (flag)
				{
					uint num = 24160033U;
					ULSCatBase msoulscat_WSS_DocumentSharing = ULSCat.msoulscat_WSS_DocumentSharing;
					ULSTraceLevel ulstraceLevel = ULSTraceLevel.Medium;
					string text = "Found system account in the input principals: {0}";
					object[] array = new object[1];
					array[0] = string.Join(", ", principals.Select<DocumentSharingKnownPrincipal, string>((DocumentSharingKnownPrincipal p) => p.LoginName));
					ULS.SendTraceTag(num, msoulscat_WSS_DocumentSharing, ulstraceLevel, text, array);
				}
			}
			return flag;
		}

		// Token: 0x0400CC49 RID: 52297
		internal const int UNDEFINED_ROLE = -1;

		// Token: 0x0400CC4A RID: 52298
		private static readonly Guid RethrowTooManySubscopesExceptionKSId = new Guid("ACBB012E-0D22-4D0C-8762-B21B6274AF37");

		// Token: 0x0400CC4B RID: 52299
		private static readonly Guid FallbackToUserTokenKSId = new Guid("676D48E5-27FF-45CC-8B87-C243D5245841");

		// Token: 0x0400CC4C RID: 52300
		private static readonly Guid FixSharingInvitationIssueWithPendingUserKSId = new Guid("C8CD7E76-D342-41B9-9F34-4AA7E103F86A");

		// Token: 0x0400CC4D RID: 52301
		private static readonly Guid CheckPrincipalCanBeSharedToOnODBKSId = new Guid("C36B9B71-CA61-44A2-94B9-455BAD5BA565");
	}
}
