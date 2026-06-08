using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(Name = "WebSharingManager", ServerTypeId = "A187F049-F067-42CD-977B-79E85EA2A9FA")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPWebSharingManager
{
	private static void UpdateWebSharingForGroup(SPGroup group, Role role, bool additivePermission, SPSharingHelper sharingHelper, List<UserRoleAssignment> userRoleAssignments, SPWeb web, bool sendServerManagedNotification, string customMessage, List<UserSharingResult> results, List<DocumentSharingUnknownPrincipal> allExternalUsers)
	{
		if (group != null || (!additivePermission && !sharingHelper.MembersCanShareMode))
		{
			List<UserRoleAssignment> list = new List<UserRoleAssignment>();
			foreach (UserRoleAssignment userRoleAssignment in userRoleAssignments)
			{
				if (userRoleAssignment.Role == role)
				{
					list.Add(userRoleAssignment);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			List<string> list2 = new List<string>();
			for (int i = 0; i < list.Count; i++)
			{
				list2.Add(list[i].UserId);
			}
			SPUserCollection collectionCore = web.AllUsers.GetCollectionCore(list2.ToArray(), SPUserCollectionFlags.UCF_FetchExtToken | SPUserCollectionFlags.UCF_FetchSTSToken | SPUserCollectionFlags.UCF_IgnoreNonNormalizedUser);
			DocumentSharingPrincipal.ConstructLists(web, list, validateExistingPermissions: false, collectionCore, guestSignInRequired: true, includeAnonymousLinksInNotification: false, out var knownUsersList, out var unknownUsersList);
			List<SPUserInfo> list3 = new List<SPUserInfo>();
			List<string> groupList = new List<string>();
			ArrayList arrayList = new ArrayList();
			foreach (DocumentSharingKnownPrincipal item in knownUsersList)
			{
				if (!item.IsGroup)
				{
					list3.Add(new SPUserInfo
					{
						Email = item.PrincipalInfo.Email,
						LoginName = item.PrincipalInfo.LoginName,
						Name = item.PrincipalInfo.DisplayName
					});
				}
				PickerEntity pickerEntity = new PickerEntity();
				pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email] = item.PrincipalInfo.Email;
				arrayList.Add(pickerEntity);
				item.SharingResult.Status = false;
				item.SharingResult.CurrentRole = role;
				results.Add(item.SharingResult);
			}
			sharingHelper.HandleSiteGroupSharing(list3, groupList, collectionCore, group, arrayList, customMessage, sendServerManagedNotification);
			foreach (DocumentSharingKnownPrincipal item2 in knownUsersList)
			{
				if (!item2.IsGroup)
				{
					item2.SharingResult.Status = true;
					if (!userRoleAssignments.Remove(new UserRoleAssignment(item2.SharingResult.User, role)))
					{
						ULS.SendTraceTag(7094749u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "How is that possible? We can't delete user {0} from userRoleAssignments list. ", item2.SharingResult.User);
					}
				}
			}
			allExternalUsers.AddRange(unknownUsersList);
		}
		else
		{
			ULS.SendTraceTag(7094750u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "NOOP for UpdateWebSharingForGroup: we're trying to do additive web sharing yet role is set to NONE");
		}
	}

	[ClientCallable]
	public static bool CanMemberShare(SPWeb web)
	{
		SPSharingHelper sPSharingHelper = new SPSharingHelper(AclUIMode.WEB, web, null, web, additivePermission: true);
		return sPSharingHelper.MembersCanShareMode;
	}

	private static void RecordSuccess(SPWeb web)
	{
		ULS.SendTraceTag(7094751u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "UpdateWebSharingInfo: success for Web" + web.Url);
	}

	[ClientCallable]
	public static List<UserSharingResult> UpdateWebSharingInformation(SPWeb web, List<UserRoleAssignment> userRoleAssignments, bool sendServerManagedNotification, string customMessage, bool additivePermission, bool allowExternalSharing)
	{
		if (userRoleAssignments == null || userRoleAssignments.Count == 0 || web.ID != SPContext.Current.Web.ID)
		{
			throw new ArgumentException(SPResource.GetString("InvalidRoleAssignments"));
		}
		ULS.SendTraceTag(7094752u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "UpdateWebSharingInfo: begin for Web" + web.Url);
		SPSharingHelper sPSharingHelper = new SPSharingHelper(AclUIMode.WEB, web, null, web, additivePermission);
		SPWeb targetWeb = sPSharingHelper.TargetWeb;
		List<UserSharingResult> results = new List<UserSharingResult>();
		if (!sPSharingHelper.CanGrantPermission && !sPSharingHelper.MembersCanShareMode)
		{
			ULS.SendTraceTag(7094753u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "{0}.ChangePermissions:The caller has no permission to manage permissions.", "WebSharingCSOM");
			RecordSuccess(web);
			return results;
		}
		try
		{
			List<DocumentSharingUnknownPrincipal> list = new List<DocumentSharingUnknownPrincipal>();
			if ((sPSharingHelper.MembersCanShareMode && additivePermission) || (sPSharingHelper.MemberGroup != null && sPSharingHelper.VisitorGroup != null && sPSharingHelper.OwnerGroup != null))
			{
				foreach (Role value in Enum.GetValues(typeof(Role)))
				{
					if ((value == Role.Edit || !sPSharingHelper.MembersCanShareMode) && (value != Role.None || !additivePermission))
					{
						UpdateWebSharingForGroup(sPSharingHelper.SharingGroup(value), value, additivePermission, sPSharingHelper, userRoleAssignments, targetWeb, sendServerManagedNotification, customMessage, results, list);
					}
				}
				if (userRoleAssignments.Count == 0 || (userRoleAssignments.Count == list.Count && !allowExternalSharing))
				{
					foreach (DocumentSharingUnknownPrincipal item in list)
					{
						results.Add(item.SharingResult);
					}
					RecordSuccess(web);
					return results;
				}
			}
			if (userRoleAssignments.Count > 0)
			{
				bool localMembersCanShare = sPSharingHelper.MembersCanShareMode;
				if (localMembersCanShare)
				{
					foreach (UserRoleAssignment userRoleAssignment in userRoleAssignments)
					{
						if (userRoleAssignment.Role == Role.Owner)
						{
							throw new InvalidOperationException(SPResource.GetString("SharingMethodNotSupported", "UpdateWebSharingInformation"));
						}
					}
				}
				SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(localMembersCanShare, delegate
				{
					if (localMembersCanShare)
					{
						foreach (UserRoleAssignment userRoleAssignment2 in userRoleAssignments)
						{
							SPAudit.WriteAuditEvent(web, web.Url, SPAuditItemType.Web, SPAuditEventType.SecGroupMemberAdd, "WebSharingManager.cs", "SPWebSharingManager.UpdateWebSharingInformation", string.Format(CultureInfo.InvariantCulture, "<Sharer>{0}</Sharer><Sharees>{1}</Sharees><Role>{2}</Role>", new object[3]
							{
								web.CurrentUser.ID,
								userRoleAssignment2.UserId,
								userRoleAssignment2.Role
							}));
						}
					}
					if (!SPDocumentSharingManager.ChangePermissions(web, targetWeb, userRoleAssignments, validateExistingPermissions: false, null, additivePermission, guestSignInRequired: true, results, sendServerManagedNotification, customMessage, includeAnonymousLinksInNotification: false, allowExternalSharing))
					{
						throw new UnauthorizedAccessException(SPResource.GetString("NoPermissionMessage"));
					}
					RecordSuccess(web);
				});
			}
			else
			{
				ULS.SendTraceTag(7094754u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "UserRoleAssignments are empty, yet we didn't succeed sharing for Web" + web.Url);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7094755u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPWebSharingManager::UpdateWebSharingInfo: Web Sharing error {0}:{1}", ex.Message, ex.ToString());
			throw;
		}
		return results;
	}
}
