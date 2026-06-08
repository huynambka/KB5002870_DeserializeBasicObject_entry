using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Groups;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E1A RID: 7706
	internal abstract class DocumentSharingPrincipal
	{
		// Token: 0x17005B7D RID: 23421
		// (get) Token: 0x06012FA4 RID: 77732 RVA: 0x0074D3D3 File Offset: 0x0074B5D3
		// (set) Token: 0x06012FA5 RID: 77733 RVA: 0x0074D3DB File Offset: 0x0074B5DB
		public bool PrincipalOperationAlreadyFailed
		{
			get
			{
				return this.m_principalOperationAlreadyFailed;
			}
			set
			{
				this.m_principalOperationAlreadyFailed = value;
			}
		}

		// Token: 0x06012FA6 RID: 77734 RVA: 0x0074D3E4 File Offset: 0x0074B5E4
		protected DocumentSharingPrincipal(Role role, UserSharingResult userSharingResult)
		{
			this.m_role = role;
			this.m_userSharingResult = userSharingResult;
			this.m_sendEmailNotification = false;
		}

		// Token: 0x17005B7E RID: 23422
		// (get) Token: 0x06012FA7 RID: 77735 RVA: 0x0074D401 File Offset: 0x0074B601
		public Role SharingRole
		{
			get
			{
				return this.m_role;
			}
		}

		// Token: 0x17005B7F RID: 23423
		// (get) Token: 0x06012FA8 RID: 77736
		public abstract UserSharingResult SharingResult { get; }

		// Token: 0x17005B80 RID: 23424
		// (get) Token: 0x06012FA9 RID: 77737 RVA: 0x0074D409 File Offset: 0x0074B609
		public bool ShouldSendEmailNotification
		{
			get
			{
				return this.m_sendEmailNotification;
			}
		}

		// Token: 0x06012FAA RID: 77738 RVA: 0x0074D411 File Offset: 0x0074B611
		public void InitializeShouldSendEmailNotification(bool shouldSendEmailNotification)
		{
			this.m_sendEmailNotification = shouldSendEmailNotification;
		}

		// Token: 0x06012FAB RID: 77739
		internal abstract void SetupEmailNotification(List<SPUser> editUsers, List<SPUser> viewUsers, List<string> externalLoginsForView, List<string> externalLoginsForEdit);

		// Token: 0x17005B81 RID: 23425
		// (get) Token: 0x06012FAC RID: 77740
		public abstract string LoginName { get; }

		// Token: 0x06012FAD RID: 77741 RVA: 0x0074D41A File Offset: 0x0074B61A
		public void SetSharingResultFailure()
		{
			this.SharingResult.Status = false;
			this.PrincipalOperationAlreadyFailed = true;
		}

		// Token: 0x06012FAE RID: 77742 RVA: 0x0074D430 File Offset: 0x0074B630
		public void SetSharingResultFailureAndMessage(string functionName, Exception Ex)
		{
			this.SetSharingResultFailure();
			ULS.SendTraceTag(7094432U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.{1}:{2}:{3}", new object[]
			{
				"DocumentSharing",
				functionName,
				Ex.Message,
				Ex.ToString()
			});
			this.SharingResult.Message = "DocumentSharing: " + SPResource.GetString("PermissionGrantingFailure", new object[] { this.LoginName }) + ": " + Ex.Message;
		}

		// Token: 0x06012FAF RID: 77743 RVA: 0x0074D4BC File Offset: 0x0074B6BC
		public static void ConstructLists(SPWeb web, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, SPUserCollection resolvedUsers, bool guestSignInRequired, bool includeAnonymousLinksInNotification, out List<DocumentSharingKnownPrincipal> knownUsersList, out List<DocumentSharingUnknownPrincipal> unknownUsersList)
		{
			knownUsersList = new List<DocumentSharingKnownPrincipal>();
			unknownUsersList = new List<DocumentSharingUnknownPrincipal>();
			for (int i = 0; i < userRoleAssignments.Count; i++)
			{
				string userId = userRoleAssignments[i].UserId;
				Role role = userRoleAssignments[i].Role;
				UserSharingResult userSharingResult = new UserSharingResult();
				userSharingResult.User = userId;
				SPPrincipalInfo spprincipalInfo = null;
				SPPrincipalSource spprincipalSource = SPPrincipalSource.All;
				SPUser byLoginNoThrow = resolvedUsers.GetByLoginNoThrow(userId);
				if (byLoginNoThrow != null)
				{
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OM_2381299_GroupSiteEmailResolve) && SPUnifiedGroup.IsUnifiedGroup(byLoginNoThrow) && !SPUtility.IsValidEmailAddress(byLoginNoThrow.Email))
					{
						spprincipalSource ^= SPPrincipalSource.UserInfoList;
						ULS.SendTraceTag(8761354U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}:ConstructLists:Skipped resolving unified group via UserInfo in order to get the correct Email address:[LoginName={1}], [ID={2}], [Email={3}]", new object[] { "DocumentSharing", byLoginNoThrow.LoginName, byLoginNoThrow.ID, byLoginNoThrow.Email });
					}
					else
					{
						ULS.SendTraceTag(7094434U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}:ConstructLists:Resolved user:[LoginName={1}], [ID={2}], [Email={3}]", new object[] { "DocumentSharing", byLoginNoThrow.LoginName, byLoginNoThrow.ID, byLoginNoThrow.Email });
						spprincipalInfo = new SPPrincipalInfo(MatchType.AccountName, SPPrincipalType.User, byLoginNoThrow.LoginName, byLoginNoThrow.ID, byLoginNoThrow.Email, string.Empty, string.Empty, byLoginNoThrow.Name, string.Empty, string.Empty, byLoginNoThrow.IsShareByEmailGuestUser);
					}
				}
				if (spprincipalInfo == null)
				{
					try
					{
						SPPrincipalType spprincipalType = SPPrincipalType.User | SPPrincipalType.SecurityGroup | SPPrincipalType.SharePointGroup;
						string[] array = null;
						if (web != null)
						{
							HashSet<string> hashSet = new HashSet<string>(SPClaimEntityTypes.ConvertFromPrincipalType(web, spprincipalType));
							hashSet.Remove(SPClaimEntityTypes.System);
							array = hashSet.ToArray<string>();
						}
						spprincipalInfo = SPUtility.ResolvePrincipal(web, userId, spprincipalType, array, spprincipalSource, null, false);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(7094464U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "{0}.ConstructLists:{1}:{2}", new object[]
						{
							"DocumentSharing",
							ex.Message,
							ex.ToString()
						});
					}
				}
				if (spprincipalInfo == null)
				{
					userSharingResult.IsUserKnown = false;
					unknownUsersList.Add(new DocumentSharingUnknownPrincipal(role, userSharingResult, guestSignInRequired, includeAnonymousLinksInNotification));
					ULS.SendTraceTag(7094465U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}:ConstructLists:ResolvePrincipal failed. User is an unknown principal:[User={1}]", new object[] { "DocumentSharing", userId });
				}
				else
				{
					userSharingResult.IsUserKnown = true;
					userSharingResult.DisplayName = spprincipalInfo.DisplayName;
					userSharingResult.Email = spprincipalInfo.Email;
					knownUsersList.Add(new DocumentSharingKnownPrincipal(spprincipalInfo, validateExistingPermissions, role, userSharingResult));
				}
			}
		}

		// Token: 0x06012FB0 RID: 77744 RVA: 0x0074D75C File Offset: 0x0074B95C
		public static void AssignAllowedPermissions(SPSite site, bool isUserKnown, UserSharingResult result)
		{
			if (isUserKnown || site.ShareByEmailEnabled)
			{
				result.m_AllowedRoles.Add(Role.Edit);
				result.m_AllowedRoles.Add(Role.View);
				ULS.SendTraceTag(7094466U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}:AssignAllowedPermissions:Added Edit and View roles to the UserSharingResult object.", new object[] { "DocumentSharing" });
				return;
			}
			result.m_AllowedRoles.Add(Role.None);
			ULS.SendTraceTag(7094467U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}:AssignAllowedPermissions:Added no roles ('None') to the UserSharingResult object. IsUserKnown:{1}, SPSite.ShareByEmailEnabled:{2}.", new object[] { "DocumentSharing", isUserKnown, site.ShareByEmailEnabled });
		}

		// Token: 0x0400C70C RID: 50956
		protected readonly Role m_role;

		// Token: 0x0400C70D RID: 50957
		protected readonly UserSharingResult m_userSharingResult;

		// Token: 0x0400C70E RID: 50958
		private bool m_sendEmailNotification;

		// Token: 0x0400C70F RID: 50959
		private bool m_principalOperationAlreadyFailed;
	}
}
