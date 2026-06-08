using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Groups;
using Microsoft.SharePoint.IR;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal static class SPSharingPermissionsHelper
{
	internal const int UNDEFINED_ROLE = -1;

	private static readonly Guid RethrowTooManySubscopesExceptionKSId = new Guid("ACBB012E-0D22-4D0C-8762-B21B6274AF37");

	private static readonly Guid FallbackToUserTokenKSId = new Guid("676D48E5-27FF-45CC-8B87-C243D5245841");

	private static readonly Guid FixSharingInvitationIssueWithPendingUserKSId = new Guid("C8CD7E76-D342-41B9-9F34-4AA7E103F86A");

	private static readonly Guid CheckPrincipalCanBeSharedToOnODBKSId = new Guid("C36B9B71-CA61-44A2-94B9-455BAD5BA565");

	internal static void GrantPermissionsBulk(SPWeb web, SPSecurableObject target, List<DocumentSharingKnownPrincipal> principals, SPUserCollection resolvedUsers, bool additivePermissions)
	{
		GrantPermissionsBulk(web, target, principals, resolvedUsers, additivePermissions, propagateAcl: false);
	}

	internal static void GrantPermissionsBulk(SPWeb web, SPSecurableObject target, List<DocumentSharingKnownPrincipal> principals, SPUserCollection resolvedUsers, bool additivePermissions, bool propagateAcl)
	{
		CheckSystemAccount(principals);
		List<string> list = new List<string>();
		foreach (DocumentSharingKnownPrincipal principal in principals)
		{
			if (principal.IsGroup)
			{
				continue;
			}
			if (resolvedUsers != null)
			{
				SPUser byLoginNoThrow = resolvedUsers.GetByLoginNoThrow(principal.LoginName);
				if (byLoginNoThrow != null)
				{
					continue;
				}
			}
			list.Add(principal.LoginName);
		}
		if (list.Count > 0)
		{
			if (resolvedUsers != null)
			{
				foreach (SPUser resolvedUser in resolvedUsers)
				{
					list.Add(resolvedUser.LoginName);
				}
			}
			else
			{
				ULS.SendTraceTag(7094729u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "Null resolvedUsers collection was provided");
			}
			resolvedUsers = web.AllUsers.GetCollectionCore(list.ToArray(), SPUserCollectionFlags.UCF_FetchExtToken | SPUserCollectionFlags.UCF_FetchSTSToken);
		}
		InitializePrincipalsAndRoleDefinitionsBulk(web, principals, resolvedUsers);
		HandleSufficientPermissionsOrBreakInheritanceBulk(target, principals, additivePermissions);
		if (!additivePermissions)
		{
			RemovePrincipalsRoleAssignmentsBulk(target, principals, propagateAcl);
		}
		List<SPBasePermissions> requiredPermsForPropagation = (propagateAcl ? GetRequiredPermissionsToPerformAclPropagation(web) : null);
		AddPrincipalsRoleAssignmentsBulk(target, principals, propagateAcl, requiredPermsForPropagation, additivePermissions);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UpdateSharedWithFieldAndRSI", TaggingUtilities.ReserveTag(9183584u), TaggingUtilities.ReserveTag(9183585u), TaggingUtilities.ReserveTag(9183586u));
		try
		{
			List<SPPrincipal> sharedPrincipals = null;
			List<SPPrincipal> unsharedPrincipals = null;
			DocumentSharingPrincipalsToSPPrincipals(principals, out sharedPrincipals, out unsharedPrincipals);
			List<string> newlyAddedLoginNames = null;
			List<string> guestUserLoginNames = null;
			SPListItem sPListItem = target as SPListItem;
			SPFieldUserValueCollection sPFieldUserValueCollection = null;
			if (sPListItem != null)
			{
				sPFieldUserValueCollection = SPSharedWithHelper.AddPrincipalsToSharedWithField(web, target, sharedPrincipals, additivePermissions, out newlyAddedLoginNames, out guestUserLoginNames);
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharingHint))
				{
					SPSharedWithHelper.RemovePrincipalsFromSharedWithField(web, target, unsharedPrincipals);
				}
				bool flag = false;
				if (additivePermissions)
				{
					if (sPFieldUserValueCollection != null)
					{
						List<string> newlyAddedLoginNamesNoGuestUsers = null;
						SPFieldUserValueCollection sPFieldUserValueCollection2 = ExcludeGuestUsers(sPFieldUserValueCollection, newlyAddedLoginNames, guestUserLoginNames, out newlyAddedLoginNamesNoGuestUsers);
						if (sPFieldUserValueCollection2 != null)
						{
							try
							{
								flag = SPSharedWithUserCacheHelper.AddToSharedWithUserCache(web, sPListItem, sPFieldUserValueCollection2, newlyAddedLoginNamesNoGuestUsers);
							}
							catch (Exception ex)
							{
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(592978834u), ex);
							}
						}
						else
						{
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9183616u), "Skipping creating RSI item because there aren't any non-external users being shared with");
						}
					}
					else
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9183617u), "No SharedWith users to add to RSI");
					}
				}
				else
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9183618u), "Operation is not adding new users to an item so no work to do with RSI");
				}
				if (sPListItem.FileSystemObjectType == SPFileSystemObjectType.File)
				{
					SPFile file = sPListItem.File;
					if (file == null)
					{
						ULS.SendTraceTag(7094730u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Could not get associated SPFile from list item {0}, web {1}.", sPListItem.UniqueId, web.ID);
					}
					else
					{
						file.VersionEvents.Add(SPFileVersionEventType.Share);
					}
				}
				if (flag)
				{
					sPReliabilityMonitor.Success();
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9183619u), "Couldn't create or update item in RSI");
				}
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9183620u), "Invalid or null ListItem");
			}
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9183621u), ex2);
			throw;
		}
	}

	private static void SendSharedWithInformation(SPSecurableObject target, List<DocumentSharingKnownPrincipal> principals)
	{
		if (!SPKillSwitch.IsActivated(ItemReferenceUtil.CILItemReferenceEntryPointsKillSwitch, "1/16/2018", "CILItemReferenceEntryPointsKillSwitch"))
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_EntryPoints, SPOperationId.ItemReference_EntryPoints_SPSharingPermissionsHelper);
			try
			{
				SendSharedWithInformationInternal(target, principals);
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23475939u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SendSharedWithInformation: Exception encountered while sending SharedWith information. Exception: {0}.", ex);
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
				return;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "SendSharedWithInformation", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Sharing\\SPSharingPermissionsHelper.cs", 1554);
			}
		}
		try
		{
			SendSharedWithInformationInternal(target, principals);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(34997381u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SendSharedWithInformation: Exception encountered while sending SharedWith information. Exception: {0}.", ex2);
		}
	}

	private static void SendSharedWithInformationInternal(SPSecurableObject target, List<DocumentSharingKnownPrincipal> principals)
	{
		DocumentSharingPrincipalsToSPPrincipals(principals, out var sharedPrincipals, out var _);
		SPListItem sPListItem = target as SPListItem;
		ULS.SendTraceTag(22426338u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SendSharedWithInformationInternal: Item Reference entry point for sharing [{0}] to [{1}] users.", (sPListItem == null) ? "null---not a SPListItem" : sPListItem.UniqueId.ToString(), sharedPrincipals.Count);
	}

	private static void DocumentSharingPrincipalsToSPPrincipals(IList<DocumentSharingKnownPrincipal> documentSharingPrincipals, out List<SPPrincipal> sharedPrincipals, out List<SPPrincipal> unsharedPrincipals)
	{
		sharedPrincipals = new List<SPPrincipal>();
		unsharedPrincipals = new List<SPPrincipal>();
		foreach (DocumentSharingKnownPrincipal documentSharingPrincipal in documentSharingPrincipals)
		{
			if (!documentSharingPrincipal.PrincipalOperationAlreadyFailed && documentSharingPrincipal.SharingResult.Status)
			{
				if (documentSharingPrincipal.IsIntendedForRemoval)
				{
					unsharedPrincipals.Add(documentSharingPrincipal.SpPrincipal);
				}
				else
				{
					sharedPrincipals.Add(documentSharingPrincipal.SpPrincipal);
				}
			}
		}
	}

	private static SPFieldUserValueCollection ExcludeGuestUsers(SPFieldUserValueCollection sharedWithUsers, List<string> newlyAddedLoginNames, List<string> guestUserLoginNames, out List<string> newlyAddedLoginNamesNoGuestUsers)
	{
		using (new SPMonitoredScope("SPSharingPermissionsHelper.ExcludeGuestUsers: Exclude guest users", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			if (sharedWithUsers == null || newlyAddedLoginNames == null || guestUserLoginNames == null)
			{
				newlyAddedLoginNamesNoGuestUsers = newlyAddedLoginNames;
				return sharedWithUsers;
			}
			SPFieldUserValueCollection sPFieldUserValueCollection = new SPFieldUserValueCollection();
			newlyAddedLoginNamesNoGuestUsers = new List<string>();
			try
			{
				foreach (SPFieldUserValue sharedWithUser in sharedWithUsers)
				{
					SPUser user = sharedWithUser.User;
					if (user != null)
					{
						ULS.SendTraceTag(9197080u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingPermissionsHelper.ExcludeGuestUser. User is SPUser, which could be User or Security Group. Name:<name>'{0}'</name>, <name>LoginName:'{1}'</name>, isGuestUser:{2}, principalType:'{3}', Is Title and loginName the same? '{4}'", user.Name, user.LoginName, user.IsShareByEmailGuestUser, user.PrincipalType, user.Name != null && user.Name.Equals(user.LoginName, StringComparison.InvariantCultureIgnoreCase));
						if (!user.IsShareByEmailGuestUser)
						{
							sPFieldUserValueCollection.Add(sharedWithUser);
						}
					}
					else
					{
						ULS.SendTraceTag(9197081u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingPermissionsHelper.ExcludeGuestUser. Not a SPUser, could be SharePoint group. Is Title and loginName the same? '{0}', <name>Title:'{1}'</name>, LoginName:<name>'{2}'</name>", sharedWithUser.Title != null && sharedWithUser.Title.Equals(sharedWithUser.LoginName, StringComparison.InvariantCultureIgnoreCase), sharedWithUser.Title, sharedWithUser.LoginName);
					}
				}
				foreach (string newlyAddedLoginName in newlyAddedLoginNames)
				{
					if (!guestUserLoginNames.Contains(newlyAddedLoginName))
					{
						newlyAddedLoginNamesNoGuestUsers.Add(newlyAddedLoginName);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9046037u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Failed to exclude guest users, exception: {0}", ex);
				throw;
			}
			return sPFieldUserValueCollection;
		}
	}

	internal static void EnsureUniquePermissions(SPSecurableObject target, bool copyRoleAssignments = true)
	{
		if (target != null && !target.HasUniqueRoleAssignments)
		{
			target.BreakRoleInheritance(copyRoleAssignments);
		}
	}

	internal static void AddUsersToGroup(SPGroup group, List<SPUserInfo> userDetails, SPUserCollection resolvedUsers)
	{
		SPUser[] array = null;
		if (resolvedUsers != null && resolvedUsers.Count != 0)
		{
			array = new SPUser[resolvedUsers.Count];
			((ICollection)resolvedUsers).CopyTo((Array)array, 0);
		}
		if (array == null && (userDetails == null || !userDetails.Any()))
		{
			ULS.SendTraceTag(17326272u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "AddUsersToGroup: Skipping as there are no users to add.");
			return;
		}
		group.Users.AddCollection(userDetails.ToArray(), array);
		HandleGroupChangeAudit(SharePointAuditOperation.SharingSet, group, userDetails, resolvedUsers, null);
	}

	internal static void RemoveUsersFromGroup(SPGroup group, SPUserCollection groupUsers, List<SPUserInfo> userInfoList)
	{
		if (groupUsers == null || userInfoList.Count == 0)
		{
			return;
		}
		IList<SPUser> list = new List<SPUser>();
		List<string> list2 = new List<string>();
		foreach (SPUserInfo userInfo in userInfoList)
		{
			SPUser byLoginNoThrow = groupUsers.GetByLoginNoThrow(userInfo.LoginName);
			if (byLoginNoThrow != null)
			{
				list2.Add(userInfo.LoginName);
				list.Add(byLoginNoThrow);
			}
		}
		if (list2.Count > 0)
		{
			string[] removeUsersLoginNames = list2.ToArray();
			groupUsers.RemoveCollection(removeUsersLoginNames);
			HandleGroupChangeAudit(SharePointAuditOperation.SharingRevoked, group, null, null, list);
		}
	}

	private static void HandleGroupChangeAudit(SharePointAuditOperation operation, SPGroup group, IList<SPUserInfo> userDetails, SPUserCollection resolvedUsers, IList<SPUser> usersList)
	{
		if (!SPAuditLog.Enabled || SPAuditLog.ShouldSuppressAuditOperation(operation))
		{
			return;
		}
		if (group == null)
		{
			ULS.SendTraceTag(17326273u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleGroupChangeAudit: Current group is null.");
			return;
		}
		if (group.ParentWeb == null)
		{
			ULS.SendTraceTag(17326274u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleGroupChangeAudit: Current group is not associated to a web. Group: '{0}'.", group.Name);
			return;
		}
		try
		{
			IList<AffectedPrincipal> list = new List<AffectedPrincipal>();
			if (userDetails != null && userDetails.Any())
			{
				foreach (SPUserInfo userDetail in userDetails)
				{
					if (!string.IsNullOrEmpty(userDetail.LoginName))
					{
						AffectedPrincipal item = new AffectedPrincipal(userDetail.LoginName);
						list.Add(item);
					}
				}
			}
			if (resolvedUsers != null && 0 < resolvedUsers.Count)
			{
				foreach (SPUser resolvedUser in resolvedUsers)
				{
					if (resolvedUser != null)
					{
						AffectedPrincipal item2 = new AffectedPrincipal(resolvedUser);
						list.Add(item2);
					}
				}
			}
			if (usersList != null && 0 < usersList.Count)
			{
				foreach (SPUser users in usersList)
				{
					if (users != null)
					{
						AffectedPrincipal item3 = new AffectedPrincipal(users);
						list.Add(item3);
					}
				}
			}
			if (list.Any())
			{
				string propertyName = ((SharePointAuditOperation.SharingSet == operation) ? "Added to group" : "Removed from group");
				SPAuditContext sPAuditContext = new SPAuditContext();
				sPAuditContext.EventData.Add(propertyName, group.Name);
				SharePointSharingOperationAuditRecord.WriteItem(operation, group.ParentWeb, list, sPAuditContext);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17334410u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleGroupChangeAudit: Exception encountered for operation '{0}': '{1}'.", operation, ex.ToString());
		}
	}

	internal static bool PrincipalHasSufficientPermissions(SPSecurableObject target, DocumentSharingKnownPrincipal principal)
	{
		SPBasePermissions sPBasePermissions = ((!(principal.SpPrincipal is SPUser user)) ? ((!(principal.SpPrincipal is SPGroup)) ? target.GetUserEffectivePermissions(principal.LoginName) : GetCombinedPermissionsForPrincipal(target, principal.SpPrincipal)) : target.GetUserEffectivePermissionsOptimized(user));
		return (sPBasePermissions & principal.RoleDefinition.BasePermissions) == principal.RoleDefinition.BasePermissions;
	}

	internal static bool UserHasPermissions(SPUser user, SPBasePermissions targetPermissions, SPSecurableObject targetSecurable)
	{
		bool flag = false;
		SPBasePermissions userEffectivePermissionsOptimized = targetSecurable.GetUserEffectivePermissionsOptimized(user);
		return (userEffectivePermissionsOptimized & targetPermissions) == targetPermissions;
	}

	internal static bool PermissionsAreAtLeastContributorLevel(SPBasePermissions proposedPermissions)
	{
		SPBasePermissions sPBasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.DeleteVersions | SPBasePermissions.ManagePersonalViews | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseDirectories | SPBasePermissions.BrowseUserInfo | SPBasePermissions.AddDelPrivateWebParts | SPBasePermissions.UpdatePersonalWebParts | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts | SPBasePermissions.EditMyUserInfo;
		return (proposedPermissions & sPBasePermissions) == sPBasePermissions;
	}

	internal static bool RoleDefinitionIncludesEditAccess(SPRoleDefinition roleDefinition)
	{
		SPBasePermissions basePermissions = roleDefinition.BasePermissions;
		SPBasePermissions sPBasePermissions = SPBasePermissions.EditListItems;
		return (basePermissions & sPBasePermissions) == sPBasePermissions;
	}

	internal static bool UserNeedsExtraPermissions(SPSecurableObject target, string loginName, SPBasePermissions proposedPermissions)
	{
		bool flag = false;
		SPBasePermissions userEffectivePermissions = target.GetUserEffectivePermissions(loginName);
		return (userEffectivePermissions & proposedPermissions) != proposedPermissions;
	}

	internal static bool GroupNeedsExtraPermissions(SPSecurableObject target, SPGroup group, SPBasePermissions proposedPermissions)
	{
		bool flag = false;
		SPBasePermissions combinedPermissionsForPrincipal = GetCombinedPermissionsForPrincipal(target, group);
		return (combinedPermissionsForPrincipal & proposedPermissions) != proposedPermissions;
	}

	internal static bool NeedsExtraPermissions(SPSecurableObject target, SPWeb web, List<SPUserInfo> userInfoList, List<string> userList, List<string> groupList, SPRoleDefinitionBindingCollection roleBindings)
	{
		bool flag = false;
		SPBasePermissions combinedPermissionsFromRoleBindings = GetCombinedPermissionsFromRoleBindings(roleBindings);
		List<string> list = new List<string>();
		list.AddRange(userInfoList.ConvertAll((SPUserInfo user) => user.LoginName));
		list.AddRange(userList);
		foreach (string item in list)
		{
			if (UserNeedsExtraPermissions(target, item, combinedPermissionsFromRoleBindings))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			SPGroupCollection collection = web.SiteGroups.GetCollection(groupList.ToArray());
			foreach (SPGroup item2 in collection)
			{
				if (GroupNeedsExtraPermissions(target, item2, combinedPermissionsFromRoleBindings))
				{
					flag = true;
					break;
				}
			}
		}
		return flag;
	}

	internal static SPBasePermissions GetCombinedPermissionsForPrincipal(SPSecurableObject securable, SPPrincipal principal)
	{
		SPBasePermissions result = SPBasePermissions.EmptyMask;
		if (principal != null)
		{
			SPRoleAssignmentCollection roleAssignments = securable.RoleAssignments;
			SPRoleAssignment sPRoleAssignment = roleAssignments.TryGetByPrincipalId(principal.ID);
			if (sPRoleAssignment != null)
			{
				SPRoleDefinitionBindingCollection roleDefinitionBindings = sPRoleAssignment.RoleDefinitionBindings;
				result = GetCombinedPermissionsFromRoleBindings(roleDefinitionBindings);
			}
		}
		return result;
	}

	internal static SPBasePermissions GetCombinedPermissionsFromRoleBindings(SPRoleDefinitionBindingCollection principalRoleBindings)
	{
		SPBasePermissions sPBasePermissions = SPBasePermissions.EmptyMask;
		if (principalRoleBindings != null)
		{
			foreach (SPRoleDefinition principalRoleBinding in principalRoleBindings)
			{
				sPBasePermissions |= principalRoleBinding.BasePermissions;
			}
		}
		return sPBasePermissions;
	}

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

	internal static bool DoesUserHavePermissions(SPUser user, SPSecurableObject securable, SPBasePermissions targetPermissions)
	{
		SPBasePermissions sPBasePermissions = SPBasePermissions.EmptyMask;
		bool flag = SPKillSwitch.IsActivated(FallbackToUserTokenKSId, "12/19/2017", "FallbackToUserToken.");
		try
		{
			if (user.ExtToken != null)
			{
				sPBasePermissions = securable.GetUserEffectivePermissionsOptimized(user);
				ULS.SendTraceTag(24470729u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DoesUserHavePermissions: Using ExtToken. User = {0}. Permissions = {1}", user.LoginName, sPBasePermissions);
				if (!flag && (sPBasePermissions & targetPermissions) == targetPermissions)
				{
					return true;
				}
			}
			if (!flag || sPBasePermissions == SPBasePermissions.EmptyMask)
			{
				sPBasePermissions = SPUtility.GetPermissionsCore(user.UserToken, securable, getAssignments: false, useCache: true).Permissions;
				ULS.SendTraceTag(24470730u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DoesUserHavePermissions: Using UserToken. User = {0}. Permissions = {1}", user.LoginName, sPBasePermissions);
			}
			return (sPBasePermissions & targetPermissions) == targetPermissions;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24470732u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DoesUserHavePermissions: Failed to verify permissions of user. Login Name = {0}. Exception = {1}.", user.LoginName, ex);
			return false;
		}
	}

	internal static IEnumerable<SPRoleDefinition> GetAssociatedRoleDefinitions(SPWeb targetWeb, out int defaultRoleDefinitionId)
	{
		return GetAssociatedRoleDefinitions(targetWeb, usePredefinedRoles: false, out defaultRoleDefinitionId);
	}

	internal static IEnumerable<SPRoleDefinition> GetAssociatedRoleDefinitions(SPWeb targetWeb, bool usePredefinedRoles, out int defaultRoleDefinitionId)
	{
		List<SPRoleDefinition> list = new List<SPRoleDefinition>();
		SPRoleDefinition sPRoleDefinition = null;
		SPRoleDefinition sPRoleDefinition2 = null;
		SPRoleDefinition sPRoleDefinition3 = null;
		int num = -1;
		int num2 = -1;
		if (usePredefinedRoles)
		{
			num2 = SPDocumentSharingManager.GetRoleDefinitionIdFromWeb(targetWeb, Role.View);
			num = SPDocumentSharingManager.GetRoleDefinitionIdFromWeb(targetWeb, Role.Edit);
		}
		foreach (SPRoleDefinition roleDefinition in targetWeb.RoleDefinitions)
		{
			if (roleDefinition.Type != SPRoleType.Guest && (!usePredefinedRoles || roleDefinition.Id == num || roleDefinition.Id == num2) && roleDefinition.Type != SPRoleType.System)
			{
				if (targetWeb.UseEditRole && roleDefinition.Type == SPRoleType.Editor)
				{
					sPRoleDefinition = roleDefinition;
				}
				if (roleDefinition.Type == SPRoleType.Contributor)
				{
					sPRoleDefinition2 = roleDefinition;
				}
				else if (roleDefinition.Type == SPRoleType.Reader)
				{
					sPRoleDefinition3 = roleDefinition;
				}
				list.Add(roleDefinition);
			}
		}
		if (usePredefinedRoles)
		{
			defaultRoleDefinitionId = num;
		}
		else
		{
			defaultRoleDefinitionId = sPRoleDefinition?.Id ?? sPRoleDefinition2?.Id ?? sPRoleDefinition3?.Id ?? (-1);
		}
		return list;
	}

	internal static SPRoleDefinition GetAssociatedDefaultRoleDefinition(SPWeb targetWeb, bool usePredefinedRoles)
	{
		SPRoleDefinition sPRoleDefinition = null;
		SPRoleDefinition sPRoleDefinition2 = null;
		SPRoleDefinition sPRoleDefinition3 = null;
		if (usePredefinedRoles)
		{
			return SPDocumentSharingManager.GetRoleDefinitionFromWeb(targetWeb, Role.Edit);
		}
		foreach (SPRoleDefinition roleDefinition in targetWeb.RoleDefinitions)
		{
			if (roleDefinition.Type != SPRoleType.Guest)
			{
				if (targetWeb.UseEditRole && roleDefinition.Type == SPRoleType.Editor)
				{
					sPRoleDefinition = roleDefinition;
				}
				if (roleDefinition.Type == SPRoleType.Contributor)
				{
					sPRoleDefinition2 = roleDefinition;
				}
				else if (roleDefinition.Type == SPRoleType.Reader)
				{
					sPRoleDefinition3 = roleDefinition;
				}
			}
		}
		if (sPRoleDefinition == null)
		{
			if (sPRoleDefinition2 == null)
			{
				if (sPRoleDefinition3 == null)
				{
					return null;
				}
				return sPRoleDefinition3;
			}
			return sPRoleDefinition2;
		}
		return sPRoleDefinition;
	}

	internal static void GetUserAndGroupInfoFromResolvedEntities(ArrayList resolvedEntities, out List<string> userLoginsList, out List<string> groupList, out List<string> externalUsersList, out List<SPUserInfo> userInfoList)
	{
		userLoginsList = new List<string>();
		groupList = new List<string>();
		externalUsersList = new List<string>();
		userInfoList = new List<SPUserInfo>();
		foreach (PickerEntity resolvedEntity in resolvedEntities)
		{
			if (PeopleEditor.FIsEntityFromAcceptAnyEmailAddress(resolvedEntity))
			{
				externalUsersList.Add(resolvedEntity.Key);
				continue;
			}
			if (resolvedEntity.EntityData.ContainsKey(PeopleEditor.PeopleInfo.SPGroupId))
			{
				groupList.Add(resolvedEntity.Key);
				continue;
			}
			if (SPKillSwitch.IsActivated(FixSharingInvitationIssueWithPendingUserKSId, "02/12/2018", "FixSharingInvitationIssueWithPendingUser") && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenGuestsInGroupHandlePendingUser) && PeopleEditor.FIsEntityPendingGuestUser(resolvedEntity) && resolvedEntity.EntityData[PeopleEditor.PeopleInfo.Email] != null)
			{
				ULS.SendTraceTag(18163137u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Found Pending Guest User. Invite will be sent for the user '{0}'.", resolvedEntity.EntityData[PeopleEditor.PeopleInfo.Email].ToString());
				externalUsersList.Add(resolvedEntity.EntityData[PeopleEditor.PeopleInfo.Email].ToString());
				continue;
			}
			userLoginsList.Add(resolvedEntity.Key);
			SPUserInfo item = new SPUserInfo
			{
				LoginName = resolvedEntity.Key,
				Email = (string)resolvedEntity.EntityData[PeopleEditor.PeopleInfo.Email],
				Name = resolvedEntity.DisplayText,
				Notes = string.Empty,
				IsExternalUser = PeopleEditor.FIsGuestUserEntity(resolvedEntity)
			};
			userInfoList.Add(item);
		}
	}

	internal static bool ResolvedEntitiesContainGroup(ArrayList resolvedEntities)
	{
		bool flag = false;
		GetUserAndGroupInfoFromResolvedEntities(resolvedEntities, out var _, out var groupList, out var _, out var _);
		return groupList != null && groupList.Count > 0;
	}

	internal static void InitializePrincipalsAndRoleDefinitionsBulk(SPWeb web, List<DocumentSharingKnownPrincipal> principals, SPUserCollection resolvedUsers)
	{
		ULS.SendTraceTag(7094731u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.InitializePrincipalsAndRoleDefinitionsBulk (first pass): Entering method with web.Url={1}", "DocumentSharing", web.Url);
		List<string> list = new List<string>();
		foreach (DocumentSharingKnownPrincipal principal in principals)
		{
			try
			{
				if (principal.PrincipalOperationAlreadyFailed || principal.SharingResult.Status)
				{
					ULS.SendTraceTag(7094732u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.InitializePrincipalsAndRoleDefinitionsBulk (first pass): Something failed for the current principal. PrincipalOperationAlreadyFailed={1}, SharingResult.User={2}, SharingResult.Status={3}", "DocumentSharing", principal.PrincipalOperationAlreadyFailed.ToString(), (principal.SharingResult != null) ? principal.SharingResult.User : string.Empty, (principal.SharingResult != null) ? principal.SharingResult.Status.ToString() : string.Empty);
					continue;
				}
				SPPrincipal sPPrincipal = null;
				if (principal.IsGroup)
				{
					sPPrincipal = web.SiteGroups[principal.LoginName];
					ULS.SendTraceTag(7094733u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.InitializePrincipalsAndRoleDefinitionsBulk (first pass): Tried retrieving group from web's SiteGroups by LoginName:{1}. Group ID:{2}", "DocumentSharing", principal.LoginName, (sPPrincipal != null) ? sPPrincipal.ID.ToString() : "N/A");
					goto IL_0267;
				}
				try
				{
					sPPrincipal = resolvedUsers.GetByLoginNoThrow(principal.LoginName);
					ULS.SendTraceTag(7094734u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.InitializePrincipalsAndRoleDefinitionsBulk (first pass): [resolvedUsers.GetByLoginNoThrow] Tried retrieving group/user from resolvedUsers by LoginName:{1}. Principal ID:{2}", "DocumentSharing", principal.LoginName, (sPPrincipal != null) ? sPPrincipal.ID.ToString() : "N/A");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7094735u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.InitializePrincipalsAndRoleDefinitionsBulk (first pass): user not found - {1}:{2}", "DocumentSharing", ex.Message, ex.ToString());
				}
				if (sPPrincipal != null)
				{
					goto IL_0267;
				}
				try
				{
					AddUserToWeb(web, principal.LoginName, principal.PrincipalInfo);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(7094736u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.InitializePrincipalsAndRoleDefinitionsBulk: user not added - {1}:{2}", "DocumentSharing", ex2.Message, ex2.ToString());
				}
				list.Add(principal.LoginName);
				goto end_IL_004e;
				IL_0267:
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OM_2381299_GroupSiteEmailResolve) && SPUnifiedGroup.IsUnifiedGroup(sPPrincipal) && sPPrincipal is SPUser)
				{
					SPUser sPUser = sPPrincipal as SPUser;
					if (!SPUtility.IsValidEmailAddress(sPUser.Email))
					{
						if (principal.PrincipalInfo != null && SPUtility.IsValidEmailAddress(principal.PrincipalInfo.Email))
						{
							sPUser.Email = principal.PrincipalInfo.Email;
							ULS.SendTraceTag(8761355u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}.InitializePrincipalsAndRoleDefinitionsBulk: Invalid e-mail address detected '{1}' for unified group: '{2}'. Fixed up address, using principal info, as '{3}'", "DocumentSharing", sPUser.Email, sPUser.Name, principal.PrincipalInfo.Email);
						}
						else
						{
							ULS.SendTraceTag(8761356u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}.InitializePrincipalsAndRoleDefinitionsBulk: Invalid e-mail address detected '{1}' for unified group: '{2}'. E-mail fixup failed.", "DocumentSharing", sPUser.Email, sPUser.Name);
							ULS.SendTraceTag(8761357u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}.InitializePrincipalsAndRoleDefinitionsBulk: Invalid e-mail address also detected in the fallback Principal info: '{1}'", "DocumentSharing", (principal.PrincipalInfo != null) ? principal.PrincipalInfo.Email : null);
						}
					}
					else
					{
						ULS.SendTraceTag(8761358u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.InitializePrincipalsAndRoleDefinitionsBulk: Unified group '{1}' has a valid e-mail address '{2}'.", "DocumentSharing", sPUser.Name, sPUser.Email);
					}
				}
				SPRoleDefinition roleDefinition = GetRoleDefinition(web, principal);
				principal.InitializeSecondPhase(sPPrincipal, roleDefinition);
				end_IL_004e:;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(7094737u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.InitializePrincipalsAndRoleDefinitionsBulk: Caught an exception :  {1}", "DocumentSharing", ex3);
				principal.SetSharingResultFailureAndMessage("InitializePrincipalsAndRoleDefinitionsBulk", ex3);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		SPUserCollection collection = web.SiteUsers.GetCollection(list.ToArray());
		foreach (DocumentSharingKnownPrincipal principal2 in principals)
		{
			try
			{
				if (principal2.PrincipalOperationAlreadyFailed || principal2.SharingResult.Status || principal2.SpPrincipal != null)
				{
					continue;
				}
				SPPrincipal sPPrincipal2 = null;
				if (!principal2.IsGroup)
				{
					try
					{
						sPPrincipal2 = collection.GetByLoginNoThrow(principal2.LoginName);
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(7094738u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.InitializePrincipalsAndRoleDefinitionsBulk (second pass): user not found - {1}:{2}", "DocumentSharing", ex4.Message, ex4.ToString());
					}
					if (sPPrincipal2 == null)
					{
						ULS.SendTraceTag(7094739u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "{0}.InitializePrincipalsAndRoleDefinitionsBulk: user not created - {1}:{2}", "DocumentSharing", SPResource.GetString("UserCreationFailure", principal2.LoginName));
					}
				}
				SPRoleDefinition roleDefinition2 = GetRoleDefinition(web, principal2);
				principal2.InitializeSecondPhase(sPPrincipal2, roleDefinition2);
			}
			catch (Exception ex5)
			{
				principal2.SetSharingResultFailureAndMessage("InitializePrincipalsAndRoleDefinitionsBulk", ex5);
			}
		}
	}

	private static SPRoleDefinition GetRoleDefinition(SPWeb web, DocumentSharingKnownPrincipal principal)
	{
		SPRoleDefinition sPRoleDefinition;
		if (principal.RoleDefinition != null)
		{
			sPRoleDefinition = principal.RoleDefinition;
		}
		else
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
			{
				sPRoleDefinition = SPDocumentSharingManager.GetRoleDefinitionFromWeb(web, principal.SharingRole);
				if (sPRoleDefinition == null && principal.SharingRole == Role.Review)
				{
					SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(web);
					sPRoleDefinition = standardRoleDefinitions.EnsureReviewer();
				}
			}
		}
		return sPRoleDefinition;
	}

	private static void AddUserToWeb(SPWeb web, string loginName, SPPrincipalInfo pIn)
	{
		SPPrincipalInfo sPPrincipalInfo = ((pIn != null) ? pIn : SPUtility.ResolvePrincipalInternal(web, null, null, loginName, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.All, null, inputIsEmailOnly: false, alwaysAddWindowsResolver: true));
		if (sPPrincipalInfo == null)
		{
			ULS.SendTraceTag(7094740u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "{0}.AddUserToWeb: user not resolved - {1}:{2}", "DocumentSharing", SPResource.GetString("UserCreationFailure", loginName));
		}
		else if (sPPrincipalInfo.PrincipalId < 0)
		{
			web.SiteUsers.Add(sPPrincipalInfo.LoginName, sPPrincipalInfo.Email, sPPrincipalInfo.DisplayName, string.Empty, sPPrincipalInfo.OtherMails);
		}
	}

	private static void HandleSufficientPermissionsOrBreakInheritanceBulk(SPSecurableObject target, List<DocumentSharingKnownPrincipal> principals, bool additivePermissions)
	{
		bool flag = false;
		foreach (DocumentSharingKnownPrincipal principal in principals)
		{
			try
			{
				if (principal.PrincipalOperationAlreadyFailed || principal.SharingResult.Status)
				{
					ULS.SendTraceTag(7094741u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.HandleSufficientPermissionsOrBreakInheritanceBulk: Something failed for the current principal. PrincipalOperationAlreadyFailed={1}, SharingResult.User={2}, SharingResult.Status={3}", "DocumentSharing", principal.PrincipalOperationAlreadyFailed, (principal.SharingResult != null) ? principal.SharingResult.User : string.Empty, (principal.SharingResult != null) ? principal.SharingResult.Status.ToString() : string.Empty);
				}
				else if (additivePermissions && principal.ValidateExistingPermissions)
				{
					if (principal.RoleDefinition == null)
					{
						ULS.SendTraceTag(20316565u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.HandleSufficientPermissionsOrBreakInheritanceBulk: The role definition is null, cannot check existing permissions. SharingRole = {1}, SharingResult.User=<name>{2}</name>, SharingResult.Status={3}, SharingResult.CurrentRole={4}", "DocumentSharing", principal.SharingRole, (principal.SharingResult != null) ? principal.SharingResult.User : string.Empty, (principal.SharingResult != null) ? principal.SharingResult.Status.ToString() : string.Empty, (principal.SharingResult != null) ? principal.SharingResult.CurrentRole.ToString() : string.Empty);
						continue;
					}
					bool flag2 = false;
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
					{
						flag2 = PrincipalHasSufficientPermissions(target, principal);
					}
					if (flag2)
					{
						principal.SharingResult.CurrentRole = principal.SharingRole;
						principal.SharingResult.Status = true;
						principal.InitializeShouldSendEmailNotification(shouldSendEmailNotification: true);
						ULS.SendTraceTag(7094742u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.HandleSufficientPermissionsOrBreakInheritanceBulk: Principal already has sufficient permissions for target, SharingResult.User={1}, SharingResult.Status={2}, SharingResult.CurrentRole={3}", "DocumentSharing", (principal.SharingResult != null) ? principal.SharingResult.User : string.Empty, (principal.SharingResult != null) ? principal.SharingResult.Status.ToString() : string.Empty, (principal.SharingResult != null) ? principal.SharingResult.CurrentRole.ToString() : string.Empty);
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			catch (Exception ex)
			{
				principal.SetSharingResultFailureAndMessage("HandleSufficientPermissionsOrBreakInheritanceBulk", ex);
			}
		}
		if (flag)
		{
			EnsureUniquePermissions(target);
			ULS.SendTraceTag(7094743u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.RemoveRoleAssignment:Ensured unique permissions on the target", "DocumentSharing");
		}
	}

	private static void RemovePrincipalsRoleAssignmentsBulk(SPSecurableObject target, List<DocumentSharingKnownPrincipal> principals, bool propagateAcl)
	{
		using (new SPMonitoredScope("SPSharingPermissionsHelper.RemoveRoleAssignmentBulkHelper()"))
		{
			if (target.RoleAssignments == null || target.RoleAssignments.Count <= 0)
			{
				return;
			}
			Dictionary<int, DocumentSharingKnownPrincipal> dictionary = new Dictionary<int, DocumentSharingKnownPrincipal>();
			foreach (DocumentSharingKnownPrincipal principal in principals)
			{
				if (principal.PrincipalOperationAlreadyFailed || principal.SharingResult.Status)
				{
					continue;
				}
				if (principal.SpPrincipal != null)
				{
					try
					{
						if (target.RoleAssignments.TryGetByPrincipalId(principal.SpPrincipal.ID) != null)
						{
							dictionary.Add(principal.SpPrincipal.ID, principal);
						}
					}
					catch (ArgumentException ex)
					{
						ULS.SendTraceTag(7094744u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.RemoveRoleAssignment:{1}:{2}", "DocumentSharing", ex.Message, ex.ToString());
					}
					continue;
				}
				foreach (SPRoleAssignment roleAssignment in target.RoleAssignments)
				{
					string text = null;
					text = ((!(roleAssignment.Member is SPUser)) ? ((SPGroup)roleAssignment.Member).Name : ((SPUser)roleAssignment.Member).LoginName);
					if (text == principal.LoginName)
					{
						dictionary.Add(principal.PrincipalInfo.PrincipalId, principal);
						break;
					}
				}
			}
			foreach (KeyValuePair<int, DocumentSharingKnownPrincipal> item in dictionary)
			{
				try
				{
					target.RoleAssignments.RemoveMembers(new int[1] { item.Key }, -1, !propagateAcl);
				}
				catch (Exception ex2)
				{
					item.Value.SetSharingResultFailureAndMessage("RemoveRoleAssignmentBulkHelper", ex2);
				}
			}
		}
	}

	internal static void AddPrincipalsRoleAssignmentsBulk(SPSecurableObject target, List<DocumentSharingKnownPrincipal> principals, bool propagateAcl, List<SPBasePermissions> requiredPermsForPropagation, bool additivePermissions)
	{
		bool flag = false;
		bool allowEveryoneClaim = SPSharingUtility.ShouldAllowEveryoneClaim();
		bool allowEEEUClaim = SPSharingUtility.ShouldAllowEveryoneExceptExternalUsersClaim();
		bool allowAllUsersClaim = SPSharingUtility.ShouldAllowAllUsersClaim();
		foreach (DocumentSharingKnownPrincipal principal in principals)
		{
			try
			{
				if (additivePermissions || principal.RoleDefinition != null)
				{
					if (!SPSharingUtility.IsClaimAllowed(principal.LoginName, allowEveryoneClaim, allowEEEUClaim, allowAllUsersClaim))
					{
						flag = true;
						string username = ((principal.SpPrincipal != null) ? principal.SpPrincipal.Name : principal.LoginName);
						throw SPSharingUtility.CreateClaimNotAllowedException(username);
					}
					if (!SPKillSwitch.IsActivated(CheckPrincipalCanBeSharedToOnODBKSId, "03/27/2018", "Checking user can be shared to on ODB on legacy office client API") && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AllowSelectUsersAccessToODBSetting))
					{
						SPWeb sPWebFromSecurableObject = SPSharingUtility.GetSPWebFromSecurableObject(target);
						if (sPWebFromSecurableObject != null && sPWebFromSecurableObject.Site.SiteSubscription != null)
						{
							SPSiteSubscriptionSharingSettings sharingSettings = sPWebFromSecurableObject.Site.SiteSubscription.SharingSettings;
							if (sharingSettings != null && !SPSharingSettingsManager.CheckPrincipalCanBeSharedToOnODB(sPWebFromSecurableObject, sharingSettings, principal))
							{
								ULS.SendTraceTag(36726348u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "AddPrincipalsRoleAssignmentsBulk: User/group {0} is not in allowed security group to have access to ODB.", principal.LoginName);
								InvalidOperationException ex = new InvalidOperationException(SPResource.GetString("ClientPeoplePickerEmailBlockedForODBByAdmin"));
								ex.Data.Add(ObjectSharingContext.ShareFailureKey, ObjectSharingContext.ShareFailure.SharingToBlockedUserOnODB);
								ex.Data.Add(ObjectSharingContext.ExpectedShareFailureKey, true);
								throw ex;
							}
						}
					}
					HandleRoleAssignmentAudit(SharePointAuditOperation.SharingSet, target, principal);
				}
				if (principal.PrincipalOperationAlreadyFailed || principal.SharingResult.Status)
				{
					ULS.SendTraceTag(7094745u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.AddPrincipalsRoleAssignmentsBulk: Something failed for the current principal. PrincipalOperationAlreadyFailed={1}, SharingResult.User={2}, SharingResult.Status={3}", "DocumentSharing", principal.PrincipalOperationAlreadyFailed, (principal.SharingResult != null) ? principal.SharingResult.User : string.Empty, (principal.SharingResult != null) ? principal.SharingResult.Status.ToString() : string.Empty);
				}
				else if (principal.RoleDefinition != null)
				{
					SPRoleAssignment sPRoleAssignment = null;
					sPRoleAssignment = principal.RoleAssigment;
					sPRoleAssignment.RoleDefinitionBindings.Add(principal.RoleDefinition);
					target.RoleAssignments.Add(sPRoleAssignment, propagateAcl, requiredPermsForPropagation);
					principal.SharingResult.CurrentRole = principal.SharingRole;
					principal.SharingResult.Status = true;
					principal.InitializeShouldSendEmailNotification(shouldSendEmailNotification: true);
					ULS.SendTraceTag(7094746u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.AddPrincipalsRoleAssignmentsBulk: Role assignment done for target, SharingResult.User={1}, SharingResult.Status={2}, SharingResult.CurrentRole={3}", "DocumentSharing", (principal.SharingResult != null) ? principal.SharingResult.User : string.Empty, (principal.SharingResult != null) ? principal.SharingResult.Status.ToString() : string.Empty, (principal.SharingResult != null) ? principal.SharingResult.CurrentRole.ToString() : string.Empty);
				}
				else if (principal.SharingRole != Role.None)
				{
					ULS.SendTraceTag(7094747u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.AddRoleAssignmentBulkHelper:{1}:{2}", "DocumentSharing", SPResource.GetString("CouldNotMakeAUniqueRoleDefinitionName", principal.SharingRole.ToString()), principal.LoginName);
					principal.SetSharingResultFailure();
					principal.SharingResult.Message = "DocumentSharing: " + SPResource.GetString("CouldNotMakeAUniqueRoleDefinitionName", principal.SharingRole.ToString()) + ": " + principal.LoginName;
				}
				else
				{
					principal.SharingResult.CurrentRole = principal.SharingRole;
					principal.SharingResult.Status = true;
					ULS.SendTraceTag(7094748u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.AddPrincipalsRoleAssignmentsBulk: Role assignment NOT changed for target, SharingResult.User={1}, SharingResult.Status={2}, SharingResult.CurrentRole={3}", "DocumentSharing", (principal.SharingResult != null) ? principal.SharingResult.User : string.Empty, (principal.SharingResult != null) ? principal.SharingResult.Status.ToString() : string.Empty, (principal.SharingResult != null) ? principal.SharingResult.CurrentRole.ToString() : string.Empty);
				}
			}
			catch (Exception ex2)
			{
				if (flag)
				{
					throw;
				}
				if (propagateAcl && !SPKillSwitch.IsActivated(RethrowTooManySubscopesExceptionKSId, "11/23/2017", "RethrowTooManySubscopesExceptionKSId") && ex2 is SPException { ErrorCode: -2147352566 } ex3)
				{
					ULS.SendTraceTag(25798668u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}.AddPrincipalsRoleAssignmentsBulk: Cannot propagate ACL because the target object has too many child items. Exception: {1}", "DocumentSharing", ex3);
					throw;
				}
				principal.SetSharingResultFailureAndMessage("AddRoleAssignmentBulk", ex2);
			}
		}
	}

	private static void HandleRoleAssignmentAudit(SharePointAuditOperation operationType, SPSecurableObject target, DocumentSharingKnownPrincipal principal)
	{
		if (!SPAuditLog.Enabled || SPAuditLog.ShouldSuppressAuditOperation(operationType))
		{
			return;
		}
		if (principal == null || principal.PrincipalOperationAlreadyFailed)
		{
			ULS.SendTraceTag(17326275u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleRoleAssignmentAudit: Invalid principal encountered: '{0}'.", (principal != null) ? principal.LoginName : string.Empty);
			return;
		}
		try
		{
			SPAuditContext sPAuditContext = new SPAuditContext();
			if (principal.RoleDefinition != null && SharePointAuditOperation.SharingRevoked != operationType)
			{
				sPAuditContext.EventData.Add("Permissions granted", principal.RoleDefinition.Name);
			}
			if (principal.SpPrincipal != null)
			{
				SharePointSharingOperationAuditRecord.WriteItem(operationType, target, principal.SpPrincipal, sPAuditContext);
			}
			else if (principal.RoleAssigment != null && principal.RoleAssigment.Member != null)
			{
				SharePointSharingOperationAuditRecord.WriteItem(operationType, target, principal.RoleAssigment.Member, sPAuditContext);
			}
			else if (!string.IsNullOrEmpty(principal.LoginName))
			{
				ULS.SendTraceTag(17326276u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "HandleRoleAssignmentAudit: Couldn't get SPPrincipal object. Operation: '{0}'. LoginName: '{1}'.", operationType, principal.LoginName);
				SharePointSharingOperationAuditRecord.WriteItem(operationType, target, new AffectedPrincipal(principal.LoginName), sPAuditContext);
			}
			else
			{
				ULS.SendTraceTag(17326277u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleRoleAssignmentAudit: Invalid loginName. Operation: '{0}'.", operationType);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17326278u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleRoleAssignmentAudit: Operation: '{0}'. Principal: '{1}'. Exception encountered: '{2}'.", operationType, principal.LoginName, ex.ToString());
		}
	}

	private static bool CheckSystemAccount(List<DocumentSharingKnownPrincipal> principals)
	{
		bool flag = false;
		if (principals != null)
		{
			foreach (DocumentSharingKnownPrincipal principal in principals)
			{
				if (principal.LoginName != null && principal.LoginName.EndsWith("System", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(24160033u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Found system account in the input principals: {0}", string.Join(", ", principals.Select((DocumentSharingKnownPrincipal p) => p.LoginName)));
			}
		}
		return flag;
	}
}
