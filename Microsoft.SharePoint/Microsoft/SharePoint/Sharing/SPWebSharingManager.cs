using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EE8 RID: 7912
	[ClientCallableType(Name = "WebSharingManager", ServerTypeId = "A187F049-F067-42CD-977B-79E85EA2A9FA")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPWebSharingManager
	{
		// Token: 0x06013A05 RID: 80389 RVA: 0x0079BB7C File Offset: 0x00799D7C
		private static void UpdateWebSharingForGroup(SPGroup group, Role role, bool additivePermission, SPSharingHelper sharingHelper, List<UserRoleAssignment> userRoleAssignments, SPWeb web, bool sendServerManagedNotification, string customMessage, List<UserSharingResult> results, List<DocumentSharingUnknownPrincipal> allExternalUsers)
		{
			if (group == null && (additivePermission || sharingHelper.MembersCanShareMode))
			{
				ULS.SendTraceTag(7094750U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "NOOP for UpdateWebSharingForGroup: we're trying to do additive web sharing yet role is set to NONE");
				return;
			}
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
			List<DocumentSharingKnownPrincipal> list3;
			List<DocumentSharingUnknownPrincipal> list4;
			DocumentSharingPrincipal.ConstructLists(web, list, false, collectionCore, true, false, out list3, out list4);
			List<SPUserInfo> list5 = new List<SPUserInfo>();
			List<string> list6 = new List<string>();
			ArrayList arrayList = new ArrayList();
			foreach (DocumentSharingKnownPrincipal documentSharingKnownPrincipal in list3)
			{
				if (!documentSharingKnownPrincipal.IsGroup)
				{
					list5.Add(new SPUserInfo
					{
						Email = documentSharingKnownPrincipal.PrincipalInfo.Email,
						LoginName = documentSharingKnownPrincipal.PrincipalInfo.LoginName,
						Name = documentSharingKnownPrincipal.PrincipalInfo.DisplayName
					});
				}
				PickerEntity pickerEntity = new PickerEntity();
				pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email] = documentSharingKnownPrincipal.PrincipalInfo.Email;
				arrayList.Add(pickerEntity);
				documentSharingKnownPrincipal.SharingResult.Status = false;
				documentSharingKnownPrincipal.SharingResult.CurrentRole = role;
				results.Add(documentSharingKnownPrincipal.SharingResult);
			}
			sharingHelper.HandleSiteGroupSharing(list5, list6, collectionCore, group, arrayList, customMessage, sendServerManagedNotification);
			foreach (DocumentSharingKnownPrincipal documentSharingKnownPrincipal2 in list3)
			{
				if (!documentSharingKnownPrincipal2.IsGroup)
				{
					documentSharingKnownPrincipal2.SharingResult.Status = true;
					if (!userRoleAssignments.Remove(new UserRoleAssignment(documentSharingKnownPrincipal2.SharingResult.User, role)))
					{
						ULS.SendTraceTag(7094749U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "How is that possible? We can't delete user {0} from userRoleAssignments list. ", new object[] { documentSharingKnownPrincipal2.SharingResult.User });
					}
				}
			}
			allExternalUsers.AddRange(list4);
		}

		// Token: 0x06013A06 RID: 80390 RVA: 0x0079BE14 File Offset: 0x0079A014
		[ClientCallable]
		public static bool CanMemberShare(SPWeb web)
		{
			SPSharingHelper spsharingHelper = new SPSharingHelper(AclUIMode.WEB, web, null, web, true);
			return spsharingHelper.MembersCanShareMode;
		}

		// Token: 0x06013A07 RID: 80391 RVA: 0x0079BE32 File Offset: 0x0079A032
		private static void RecordSuccess(SPWeb web)
		{
			ULS.SendTraceTag(7094751U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "UpdateWebSharingInfo: success for Web" + web.Url);
		}

		// Token: 0x06013A08 RID: 80392 RVA: 0x0079BFCC File Offset: 0x0079A1CC
		[ClientCallable]
		public static List<UserSharingResult> UpdateWebSharingInformation(SPWeb web, List<UserRoleAssignment> userRoleAssignments, bool sendServerManagedNotification, string customMessage, bool additivePermission, bool allowExternalSharing)
		{
			if (userRoleAssignments == null || userRoleAssignments.Count == 0 || web.ID != SPContext.Current.Web.ID)
			{
				throw new ArgumentException(SPResource.GetString("InvalidRoleAssignments", new object[0]));
			}
			ULS.SendTraceTag(7094752U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "UpdateWebSharingInfo: begin for Web" + web.Url);
			SPSharingHelper spsharingHelper = new SPSharingHelper(AclUIMode.WEB, web, null, web, additivePermission);
			SPWeb targetWeb = spsharingHelper.TargetWeb;
			List<UserSharingResult> results = new List<UserSharingResult>();
			if (!spsharingHelper.CanGrantPermission && !spsharingHelper.MembersCanShareMode)
			{
				ULS.SendTraceTag(7094753U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Monitorable, "{0}.ChangePermissions:The caller has no permission to manage permissions.", new object[] { "WebSharingCSOM" });
				SPWebSharingManager.RecordSuccess(web);
				return results;
			}
			try
			{
				List<DocumentSharingUnknownPrincipal> list = new List<DocumentSharingUnknownPrincipal>();
				if ((spsharingHelper.MembersCanShareMode && additivePermission) || (spsharingHelper.MemberGroup != null && spsharingHelper.VisitorGroup != null && spsharingHelper.OwnerGroup != null))
				{
					foreach (object obj in Enum.GetValues(typeof(Role)))
					{
						Role role = (Role)obj;
						if ((role == Role.Edit || !spsharingHelper.MembersCanShareMode) && (role != Role.None || !additivePermission))
						{
							SPWebSharingManager.UpdateWebSharingForGroup(spsharingHelper.SharingGroup(role), role, additivePermission, spsharingHelper, userRoleAssignments, targetWeb, sendServerManagedNotification, customMessage, results, list);
						}
					}
					if (userRoleAssignments.Count == 0 || (userRoleAssignments.Count == list.Count && !allowExternalSharing))
					{
						foreach (DocumentSharingUnknownPrincipal documentSharingUnknownPrincipal in list)
						{
							results.Add(documentSharingUnknownPrincipal.SharingResult);
						}
						SPWebSharingManager.RecordSuccess(web);
						return results;
					}
				}
				if (userRoleAssignments.Count > 0)
				{
					bool localMembersCanShare = spsharingHelper.MembersCanShareMode;
					if (localMembersCanShare)
					{
						foreach (UserRoleAssignment userRoleAssignment in userRoleAssignments)
						{
							if (userRoleAssignment.Role == Role.Owner)
							{
								throw new InvalidOperationException(SPResource.GetString("SharingMethodNotSupported", new object[] { "UpdateWebSharingInformation" }));
							}
						}
					}
					SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(localMembersCanShare, delegate
					{
						if (localMembersCanShare)
						{
							foreach (UserRoleAssignment userRoleAssignment2 in userRoleAssignments)
							{
								SPAudit.WriteAuditEvent(web, web.Url, SPAuditItemType.Web, SPAuditEventType.SecGroupMemberAdd, "WebSharingManager.cs", "SPWebSharingManager.UpdateWebSharingInformation", string.Format(CultureInfo.InvariantCulture, "<Sharer>{0}</Sharer><Sharees>{1}</Sharees><Role>{2}</Role>", new object[]
								{
									web.CurrentUser.ID,
									userRoleAssignment2.UserId,
									userRoleAssignment2.Role
								}));
							}
						}
						if (!SPDocumentSharingManager.ChangePermissions(web, targetWeb, userRoleAssignments, false, null, additivePermission, true, results, sendServerManagedNotification, customMessage, false, allowExternalSharing))
						{
							throw new UnauthorizedAccessException(SPResource.GetString("NoPermissionMessage", new object[0]));
						}
						SPWebSharingManager.RecordSuccess(web);
					});
				}
				else
				{
					ULS.SendTraceTag(7094754U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "UserRoleAssignments are empty, yet we didn't succeed sharing for Web" + web.Url);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7094755U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPWebSharingManager::UpdateWebSharingInfo: Web Sharing error {0}:{1}", new object[]
				{
					ex.Message,
					ex.ToString()
				});
				throw;
			}
			return results;
		}
	}
}
