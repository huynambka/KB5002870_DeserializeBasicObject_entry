using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EDA RID: 7898
	internal class SPSharingHelper
	{
		// Token: 0x0601390F RID: 80143 RVA: 0x00791082 File Offset: 0x0078F282
		public SPSharingHelper(AclUIMode uiMode, SPSecurableObject securable, HttpRequest request, SPWeb web, bool additivePermission)
			: this(uiMode, securable, request, web, additivePermission, -1)
		{
		}

		// Token: 0x06013910 RID: 80144 RVA: 0x00791092 File Offset: 0x0078F292
		public SPSharingHelper(AclUIMode uiMode, SPSecurableObject securable, SPWeb web, bool additivePermission, int groupId)
			: this(uiMode, securable, null, web, additivePermission, groupId)
		{
		}

		// Token: 0x06013911 RID: 80145 RVA: 0x007910A4 File Offset: 0x0078F2A4
		private SPSharingHelper(AclUIMode uiMode, SPSecurableObject securable, HttpRequest request, SPWeb web, bool additivePermission, int groupId)
		{
			this.m_auim = uiMode;
			this.m_securable = securable;
			this.m_request = request;
			this.m_Web = web;
			this.m_additivePermission = additivePermission;
			this.m_groupId = groupId;
			SPListItem splistItem = this.m_securable as SPListItem;
			if (splistItem != null && this.TargetWeb.ID != splistItem.Web.ID)
			{
				ULS.SendTraceTag(7094658U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingHelper::SPSharingHelper() TargetWeb.ID and item.Web.ID don't match.");
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17005EC5 RID: 24261
		// (get) Token: 0x06013912 RID: 80146 RVA: 0x00791146 File Offset: 0x0078F346
		internal bool HasDefaultGroups
		{
			get
			{
				return this.MemberGroup != null || this.VisitorGroup != null || this.OwnerGroup != null;
			}
		}

		// Token: 0x17005EC6 RID: 24262
		// (get) Token: 0x06013913 RID: 80147 RVA: 0x00791166 File Offset: 0x0078F366
		public SPGroup MemberGroup
		{
			get
			{
				if (this.m_memberGroup == null && SPMembersCanShareUtility.TryGetDefaultMemberGroup(this.TargetWeb, out this.m_memberGroup))
				{
					this.m_memberUsers = this.m_memberGroup.Users;
				}
				return this.m_memberGroup;
			}
		}

		// Token: 0x17005EC7 RID: 24263
		// (get) Token: 0x06013914 RID: 80148 RVA: 0x0079119A File Offset: 0x0078F39A
		public SPGroup VisitorGroup
		{
			get
			{
				if (this.m_visitorGroup == null && SPMembersCanShareUtility.TryGetDefaultGroup(this.TargetWeb, "vti_associatevisitorgroup", out this.m_visitorGroup))
				{
					this.m_visitorUsers = this.m_visitorGroup.Users;
				}
				return this.m_visitorGroup;
			}
		}

		// Token: 0x17005EC8 RID: 24264
		// (get) Token: 0x06013915 RID: 80149 RVA: 0x007911D3 File Offset: 0x0078F3D3
		public SPGroup OwnerGroup
		{
			get
			{
				if (this.m_ownerGroup == null && SPMembersCanShareUtility.TryGetDefaultGroup(this.TargetWeb, "vti_associateownergroup", out this.m_ownerGroup))
				{
					this.m_ownerUsers = this.m_ownerGroup.Users;
				}
				return this.m_ownerGroup;
			}
		}

		// Token: 0x17005EC9 RID: 24265
		// (get) Token: 0x06013916 RID: 80150 RVA: 0x0079120C File Offset: 0x0078F40C
		internal SPStandardRoleInformation StandardRoles
		{
			get
			{
				if (this.m_standardRoles == null)
				{
					this.m_standardRoles = SPStandardRoleInformation.GetStandardRoleDefinitions(this.TargetWeb);
				}
				return this.m_standardRoles;
			}
		}

		// Token: 0x17005ECA RID: 24266
		// (get) Token: 0x06013917 RID: 80151 RVA: 0x0079122D File Offset: 0x0078F42D
		private SPWeb Web
		{
			get
			{
				return this.m_Web;
			}
		}

		// Token: 0x17005ECB RID: 24267
		// (get) Token: 0x06013918 RID: 80152 RVA: 0x00791235 File Offset: 0x0078F435
		private SPSecurableObject Securable
		{
			get
			{
				return this.m_securable;
			}
		}

		// Token: 0x17005ECC RID: 24268
		// (get) Token: 0x06013919 RID: 80153 RVA: 0x0079123D File Offset: 0x0078F43D
		public bool CanGrantPermission
		{
			get
			{
				return (this.TargetSecurable.HasUniqueRoleAssignments || this.CanAssignUniquePermissions) && this.TargetSecurable.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
			}
		}

		// Token: 0x17005ECD RID: 24269
		// (get) Token: 0x0601391A RID: 80154 RVA: 0x00791267 File Offset: 0x0078F467
		public SPSecurableObject TargetSecurable
		{
			get
			{
				if (this.m_TargetSecurable == null)
				{
					this.m_TargetSecurable = this.FirstUniqueSecurableIfDistinctFromSecurable;
					if (this.m_TargetSecurable == null)
					{
						this.m_TargetSecurable = this.Securable;
					}
				}
				return this.m_TargetSecurable;
			}
		}

		// Token: 0x0601391B RID: 80155 RVA: 0x00791298 File Offset: 0x0078F498
		public void InitListAndItemInListOrDocLib(out SPList list, out SPListItem item)
		{
			switch (this.m_auim)
			{
			case AclUIMode.LIST:
				item = null;
				list = this.Securable as SPList;
				return;
			case AclUIMode.DOCLIB:
				item = null;
				list = this.Securable as SPList;
				return;
			case AclUIMode.DOCUMENT:
			case AclUIMode.DOCLIBFOLDER:
				item = this.Securable as SPListItem;
				list = item.ParentList;
				return;
			case AclUIMode.FOLDER:
			case AclUIMode.LISTITEM:
				item = this.Securable as SPListItem;
				list = item.ParentList;
				return;
			}
			item = null;
			list = null;
		}

		// Token: 0x17005ECE RID: 24270
		// (get) Token: 0x0601391C RID: 80156 RVA: 0x0079132A File Offset: 0x0078F52A
		public bool AddToGroupMode
		{
			get
			{
				return SPUtility.IsCompatibilityLevel15Up && this.GroupId != 0;
			}
		}

		// Token: 0x17005ECF RID: 24271
		// (get) Token: 0x0601391D RID: 80157 RVA: 0x00791341 File Offset: 0x0078F541
		public int GroupId
		{
			get
			{
				if (this.m_groupId == -1)
				{
					if (this.m_request != null)
					{
						this.m_groupId = SPRequestParameterUtility.TryGetValue<int>(this.m_request, "GroupId");
					}
					if (this.m_groupId < 0)
					{
						this.m_groupId = 0;
					}
				}
				return this.m_groupId;
			}
		}

		// Token: 0x17005ED0 RID: 24272
		// (get) Token: 0x0601391E RID: 80158 RVA: 0x00791380 File Offset: 0x0078F580
		public SPWeb TargetWeb
		{
			get
			{
				if (this.m_TargetWeb == null)
				{
					this.m_TargetWeb = this.FirstUniqueSecurableIfDistinctFromSecurable as SPWeb;
					if (this.m_TargetWeb == null)
					{
						SPListItem splistItem = this.FirstUniqueSecurableIfDistinctFromSecurable as SPListItem;
						if (splistItem != null)
						{
							this.m_TargetWeb = splistItem.ParentList.ParentWeb.GetFirstUniqueAncestorWeb(true);
						}
						else
						{
							SPList splist = this.FirstUniqueSecurableIfDistinctFromSecurable as SPList;
							if (splist != null)
							{
								this.m_TargetWeb = splist.ParentWeb.GetFirstUniqueAncestorWeb(true);
							}
						}
					}
					if (this.m_TargetWeb == null)
					{
						this.m_TargetWeb = this.Web;
					}
				}
				return this.m_TargetWeb;
			}
		}

		// Token: 0x17005ED1 RID: 24273
		// (get) Token: 0x0601391F RID: 80159 RVA: 0x00791414 File Offset: 0x0078F614
		public SPSecurableObject FirstUniqueSecurableIfDistinctFromSecurable
		{
			get
			{
				if (!this.m_firstUniqueAncestorSet)
				{
					this.m_firstUniqueAncestor = null;
					if (SPUtility.IsCompatibilityLevel15Up && !this.AddToGroupMode && !this.CanAssignUniquePermissions)
					{
						this.m_firstUniqueAncestor = this.Securable.FirstUniqueAncestorSecurableObject;
					}
					this.m_firstUniqueAncestorSet = true;
				}
				return this.m_firstUniqueAncestor;
			}
		}

		// Token: 0x17005ED2 RID: 24274
		// (get) Token: 0x06013920 RID: 80160 RVA: 0x00791468 File Offset: 0x0078F668
		public bool CanAssignUniquePermissions
		{
			get
			{
				if (!this.m_canAssignUniquePermissionsSet)
				{
					if (SPUtility.IsCompatibilityLevel15Up)
					{
						bool hasUniqueRoleAssignments = this.Securable.HasUniqueRoleAssignments;
						if (this.m_auim == AclUIMode.WEB && hasUniqueRoleAssignments)
						{
							this.m_canAssignUniquePermissions = true;
						}
						else
						{
							SPList splist = null;
							SPListItem splistItem = null;
							this.InitListAndItemInListOrDocLib(out splist, out splistItem);
							this.m_canAssignUniquePermissions = splist != null && (this.m_auim == AclUIMode.DOCLIB || this.m_auim == AclUIMode.DOCLIBFOLDER || this.m_auim == AclUIMode.DOCUMENT || this.m_auim == AclUIMode.FOLDER || this.m_auim == AclUIMode.LISTITEM || (this.m_auim == AclUIMode.LIST && hasUniqueRoleAssignments));
						}
					}
					this.m_canAssignUniquePermissionsSet = true;
				}
				return this.m_canAssignUniquePermissions;
			}
		}

		// Token: 0x17005ED3 RID: 24275
		// (get) Token: 0x06013921 RID: 80161 RVA: 0x0079150C File Offset: 0x0078F70C
		public bool MembersCanShareMode
		{
			get
			{
				if (this.m_membersCanShareMode == null)
				{
					if (SPUtility.IsCompatibilityLevel15Up && this.m_additivePermission && !this.AddToGroupMode && !this.CanGrantPermission && this.TargetWeb.MembersCanShare)
					{
						if (this.m_auim == AclUIMode.WEB)
						{
							if (SPMembersCanShareUtility.CanMembersShareWebs(this.TargetWeb))
							{
								this.m_membersCanShareMode = new bool?(true);
								ULS.SendTraceTag(7094661U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPSharingHelper::MembersCanShareMode_get(): returning m_membersCanShareMode as {0} for web {1} and user {2}.", new object[]
								{
									this.m_membersCanShareMode,
									this.TargetWeb.ID,
									this.Web.CurrentUser.ID
								});
							}
							else
							{
								this.m_membersCanShareMode = new bool?(false);
								ULS.SendTraceTag(7094662U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPSharingHelper::MembersCanShareMode_get(): returning m_membersCanShareMode as {0} for web {1} and user {2}.", new object[]
								{
									this.m_membersCanShareMode,
									this.TargetWeb.ID,
									this.Web.CurrentUser.ID
								});
							}
						}
						else if (this.m_auim == AclUIMode.DOCUMENT || this.m_auim == AclUIMode.DOCLIBFOLDER || ObjectSharingContext.IsSharingListItemHelper(this.m_auim))
						{
							SPListItem splistItem = this.m_securable as SPListItem;
							if (splistItem != null && this.TargetWeb.ID == splistItem.Web.ID && splistItem.Web.MembersCanShare)
							{
								SPStandardRoleInformation standardRoles;
								using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
								{
									standardRoles = this.StandardRoles;
									ULS.SendTraceTag(18471056U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingHelper::MembersCanShareMode_get(): Using Full Mask to get StandardRoles.");
								}
								this.m_membersCanShareMode = new bool?(SPMembersCanShareUtility.CheckSharingPermission(standardRoles, this.TargetWeb.CurrentUser, splistItem));
								ULS.SendTraceTag(7094663U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::MembersCanShareMode_get(): returning m_membersCanShareMode as {0} for document {1} and user {2}.", new object[]
								{
									this.m_membersCanShareMode,
									(this.TargetSecurable as SPListItem).ID,
									this.Web.CurrentUser.ID
								});
							}
							else
							{
								this.m_membersCanShareMode = new bool?(false);
								ULS.SendTraceTag(7094665U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingHelper::MembersCanShareMode_get(): returning m_membersCanShareMode as false since the item web and the context web do not match AND/OR the item web doesn't have membersCanShare turned on.");
							}
						}
						else
						{
							this.m_membersCanShareMode = new bool?(false);
							ULS.SendTraceTag(7094666U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPSharingHelper::MembersCanShareMode_get(): returning m_membersCanShareMode as FALSE since we're dealing with an object that is not a SPWeb or a document.");
						}
					}
					else
					{
						this.m_membersCanShareMode = new bool?(false);
						ULS.SendTraceTag(7094667U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPSharingHelper::MembersCanShareMode_get(): returning m_membersCanShareMode as FALSE");
					}
				}
				return this.m_membersCanShareMode == true;
			}
		}

		// Token: 0x06013922 RID: 80162 RVA: 0x0079180C File Offset: 0x0078FA0C
		public void EnforceNoAdditionalManagePermissionsInScope()
		{
			if ((SPSecurity.PermissionsAdded.Permissions & SPBasePermissions.ManagePermissions) != SPBasePermissions.EmptyMask)
			{
				throw new UnauthorizedAccessException();
			}
		}

		// Token: 0x06013923 RID: 80163 RVA: 0x0079182C File Offset: 0x0078FA2C
		public bool TryGetFirstAssociatedGroupId(Dictionary<int, bool> referencedGroupDict, out int firstAssociatedGroupId)
		{
			firstAssociatedGroupId = -1;
			bool flag = false;
			string webPropertyFromPropertyBag = this.GetWebPropertyFromPropertyBag("vti_associatemembergroup");
			int num = -1;
			if (SPMembersCanShareUtility.TryGetGroupIdFromStr(webPropertyFromPropertyBag, referencedGroupDict, out num))
			{
				firstAssociatedGroupId = num;
				flag = true;
			}
			else
			{
				string webPropertyFromPropertyBag2 = this.GetWebPropertyFromPropertyBag("vti_associatevisitorgroup");
				int num2 = -1;
				if (SPMembersCanShareUtility.TryGetGroupIdFromStr(webPropertyFromPropertyBag2, referencedGroupDict, out num2))
				{
					firstAssociatedGroupId = num2;
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06013924 RID: 80164 RVA: 0x0079187F File Offset: 0x0078FA7F
		private string GetWebPropertyFromPropertyBag(string key)
		{
			return this.TargetWeb.AllProperties[key] as string;
		}

		// Token: 0x06013925 RID: 80165 RVA: 0x00791898 File Offset: 0x0078FA98
		public void PrepareStrategyForMembersCanShare(SharingStrategy strategy, SPSharingHelper.PrepareStandardRolesStrategyForDocumentSharing callback, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUsers, bool includeAnonymousLink, bool sendWelcomeEmailChecked, string emailBody)
		{
			this.PrepareStrategyForMembersCanShare(strategy, callback, userInfoList, groupList, resolvedUsers, includeAnonymousLink, sendWelcomeEmailChecked, emailBody, false);
		}

		// Token: 0x06013926 RID: 80166 RVA: 0x007918BC File Offset: 0x0078FABC
		public void PrepareStrategyForMembersCanShare(SharingStrategy strategy, SPSharingHelper.PrepareStandardRolesStrategyForDocumentSharing callback, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUsers, bool includeAnonymousLink, bool sendWelcomeEmailChecked, string emailBody, bool propagateAcl)
		{
			SPGroup spgroup;
			SPMembersCanShareUtility.TryGetDefaultMemberGroup(this.TargetWeb, out spgroup);
			if (this.m_auim == AclUIMode.WEB && spgroup != null && spgroup.AllowMembersEditMembership && spgroup.ContainsCurrentUser)
			{
				ULS.SendTraceTag(7094668U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::PrepareStrategyForMembersCanShare() Reusing PrepareStrategyForGroupSharing for sharing sites as a member", new object[] { this.m_auim });
				this.PrepareStrategyForGroupSharing(strategy, spgroup, userInfoList, groupList, resolvedUsers);
				return;
			}
			if (this.m_auim != AclUIMode.DOCUMENT && this.m_auim != AclUIMode.DOCLIBFOLDER && !ObjectSharingContext.IsSharingListItemHelper(this.m_auim))
			{
				ULS.SendTraceTag(7094670U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::PrepareStrategyForMembersCanShare() This strategy cannot be used when the object being shared is {0}", new object[] { this.m_auim });
				throw new InvalidOperationException(SPResource.GetString("MembersCanShareStrategyException", new object[0]));
			}
			ULS.SendTraceTag(7094669U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::PrepareStrategyForMembersCanShare() Reusing PrepareStandardRolesStrategyForDocumentSharing for sharing documents as a member", new object[] { this.m_auim });
			if (callback != null)
			{
				callback(strategy, userInfoList, groupList, resolvedUsers, sendWelcomeEmailChecked, emailBody, includeAnonymousLink, propagateAcl);
				return;
			}
		}

		// Token: 0x06013927 RID: 80167 RVA: 0x00791C08 File Offset: 0x0078FE08
		public void PrepareStrategyForGroupSharing(SharingStrategy strategy, SPGroup group, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUserCollection)
		{
			this.EnforceNoAdditionalManagePermissionsInScope();
			strategy.State[SharingStrategy.GroupKey] = group;
			strategy.PerformSharing = delegate
			{
				bool flag = false;
				uint num;
				uint num2;
				uint num3;
				uint num4;
				string text;
				if (this.MembersCanShareMode)
				{
					num = TaggingUtilities.ReserveTag(7094671U);
					num2 = TaggingUtilities.ReserveTag(7094672U);
					num3 = TaggingUtilities.ReserveTag(7094673U);
					num4 = TaggingUtilities.ReserveTag(7094674U);
					text = "MembersCanShare Sites";
				}
				else
				{
					num = TaggingUtilities.ReserveTag(7094675U);
					num2 = TaggingUtilities.ReserveTag(7094676U);
					num3 = TaggingUtilities.ReserveTag(7094677U);
					num4 = TaggingUtilities.ReserveTag(7094678U);
					text = "Sharing - Add an user to a group.";
				}
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor(text, num, num2, num3, SPLogType.Engagement, null))
				{
					try
					{
						if (groupList.Count != 0)
						{
							flag = true;
							throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SharePointCannotBeNested", new object[0]));
						}
						if (!this.m_additivePermission)
						{
							if (this.OwnerGroup != group)
							{
								SPSharingPermissionsHelper.RemoveUsersFromGroup(group, this.m_ownerUsers, userInfoList);
							}
							if (this.MemberGroup != group)
							{
								SPSharingPermissionsHelper.RemoveUsersFromGroup(group, this.m_memberUsers, userInfoList);
							}
							if (this.VisitorGroup != group)
							{
								SPSharingPermissionsHelper.RemoveUsersFromGroup(group, this.m_visitorUsers, userInfoList);
							}
						}
						if (group != null)
						{
							SPSharingPermissionsHelper.AddUsersToGroup(group, userInfoList, resolvedUserCollection);
							strategy.State[SharingStrategy.UsersAddedToGroupKey] = resolvedUserCollection;
						}
						if (this.MembersCanShareMode)
						{
							this.AuditLogAddToGroupAction(group, userInfoList, resolvedUserCollection);
						}
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex)
					{
						if (flag)
						{
							spreliabilityMonitor.ExpectedFailure(num4, "Expected failure when adding a SharePoint Group to another SharePoint Group", null);
						}
						else
						{
							SharingMonitoringHelper.LogMonitoringFailure(spreliabilityMonitor, ex);
						}
						throw;
					}
				}
			};
		}

		// Token: 0x06013928 RID: 80168 RVA: 0x00791D60 File Offset: 0x0078FF60
		public void HandleSiteGroupSharing(List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUsers, SPGroup group, ArrayList pickerEntities, string emailBody, bool sendWelcomeEmail)
		{
			SharingStrategy strategy = SharingStrategy.EstablishStrategy(this.Securable, ObjectType.WEB, null, null, null, null, null, false);
			if (this.MembersCanShareMode)
			{
				this.PrepareStrategyForMembersCanShare(strategy, null, userInfoList, groupList, resolvedUsers, false, sendWelcomeEmail, emailBody);
				ULS.SendTraceTag(7094679U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "HandleInternalSiteSharing - Sharing strategy used: PrepareStrategyForMembersCanShare ");
			}
			else
			{
				if (group == null && this.m_additivePermission)
				{
					ULS.SendTraceTag(7094681U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "HandleInternalSiteSharing -- cannot share site");
					throw new UnauthorizedAccessException(SPResource.GetString("NoPermissionMessage", new object[0]));
				}
				this.PrepareStrategyForGroupSharing(strategy, group, userInfoList, groupList, resolvedUsers);
				ULS.SendTraceTag(7094680U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "HandleInternalSiteSharing - Sharing strategy used: PrepareStrategyForGroupSharing ");
			}
			if (sendWelcomeEmail && strategy.SendResourceMail == null)
			{
				strategy.SendResourceMail = delegate
				{
					string text = null;
					if (strategy.State.ContainsKey(SharingStrategy.AnonymousLinkKey))
					{
						text = strategy.State[SharingStrategy.AnonymousLinkKey] as string;
					}
					ULS.SendTraceTag(7094682U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "HandleInternalSiteSharing - Calling SendResourceIsAvailableNotification");
					if (!string.IsNullOrWhiteSpace(text))
					{
						ULS.SendTraceTag(24241220U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "HandleInternalSiteSharing - Found anonymous link for site sharing. Will fall back to old API.");
					}
					if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail) && string.IsNullOrWhiteSpace(text))
					{
						this.SendResourceIsAvailableNotification(pickerEntities, resolvedUsers, null, emailBody, null);
						return;
					}
					this.SendResourceIsAvailableNotification(pickerEntities, resolvedUsers, null, emailBody, text);
				};
			}
			strategy.IsDeferred = false;
			strategy.ForInternalUsers = true;
			SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(this.MembersCanShareMode, delegate
			{
				strategy.Share();
			});
		}

		// Token: 0x06013929 RID: 80169 RVA: 0x00791EAC File Offset: 0x007900AC
		public SPGroup SharingGroup(Role role)
		{
			SPGroup spgroup = null;
			if (role == Role.Edit)
			{
				spgroup = this.MemberGroup;
			}
			else if (role == Role.View)
			{
				spgroup = this.VisitorGroup;
			}
			else if (role == Role.Owner)
			{
				spgroup = this.OwnerGroup;
			}
			return spgroup;
		}

		// Token: 0x0601392A RID: 80170 RVA: 0x00791F28 File Offset: 0x00790128
		public void SendResourceIsAvailableNotification(ArrayList pickerEntities, SPUserCollection resolvedUsers, List<int> userIdNotificationExclusionList, string message, string anonymousLink)
		{
			this.SendResourceIsAvailableNotification(pickerEntities, resolvedUsers, userIdNotificationExclusionList, message, delegate(List<SPUser> mailToSPUsers, List<string> mailToExternalUsers)
			{
				SPSharingEmailHelper.SendResourceIsAvailableNotification(this.TargetWeb, this.Securable, message, mailToSPUsers, mailToExternalUsers, anonymousLink, null, true, null, null, true, false);
			});
		}

		// Token: 0x0601392B RID: 80171 RVA: 0x00791FB4 File Offset: 0x007901B4
		internal void SendResourceIsAvailableNotification(ArrayList pickerEntities, SPUserCollection resolvedUsers, List<int> userIdNotificationExclusionList, string message, SharingLinkInfo sharingLinkInfo)
		{
			this.SendResourceIsAvailableNotification(pickerEntities, resolvedUsers, userIdNotificationExclusionList, message, delegate(List<SPUser> mailToSPUsers, List<string> mailToExternalUsers)
			{
				SPSharingEmailHelper.SendResourceIsAvailableNotification(this.TargetWeb, this.Securable, sharingLinkInfo, message, null, true, mailToSPUsers, mailToExternalUsers, null);
			});
		}

		// Token: 0x0601392C RID: 80172 RVA: 0x00791FFC File Offset: 0x007901FC
		private void SendResourceIsAvailableNotification(ArrayList pickerEntities, SPUserCollection resolvedUsers, List<int> userIdNotificationExclusionList, string message, Action<List<SPUser>, List<string>> sendNotificationAction)
		{
			List<SPUser> list;
			List<string> list2;
			this.ConstructRecipientsLists(pickerEntities, resolvedUsers, SPSharingEmailHelper.AccessRequestEmailImprovementsEnabled() ? userIdNotificationExclusionList : null, out list, out list2);
			if (list.Count == 0 && list2.Count == 0)
			{
				ULS.SendTraceTag(24241221U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::SendResourceIsAvailableNotification was called with mailToSPUsers.Count == 0 and mailToExternalUsers.Count == 0. This could mean that the users may not have been correctly resolved. Aborting sending email since I cannot find any users.");
				return;
			}
			sendNotificationAction(list, list2);
		}

		// Token: 0x0601392D RID: 80173 RVA: 0x00792098 File Offset: 0x00790298
		internal void SendResourceLink(ArrayList pickerEntities, SPUserCollection resolvedUsers, IList<string> externalEmailAddresses, string message, string resourceLink)
		{
			this.SendResourceLink(pickerEntities, resolvedUsers, externalEmailAddresses, message, delegate(List<SPUser> mailToSPUsers, List<string> emailAddresses)
			{
				SPSharingEmailHelper.SendResourceIsAvailableNotification(this.TargetWeb, this.Securable, message, mailToSPUsers, emailAddresses, null, null, true, null, resourceLink, false, false);
			});
		}

		// Token: 0x0601392E RID: 80174 RVA: 0x00792128 File Offset: 0x00790328
		internal void SendResourceLink(ArrayList pickerEntities, SPUserCollection resolvedUsers, IList<string> externalEmailAddresses, string message, SharingLinkInfo sharingLinkInfo, string clickThroughId = null)
		{
			this.SendResourceLink(pickerEntities, resolvedUsers, externalEmailAddresses, message, delegate(List<SPUser> mailToSPUsers, List<string> emailAddresses)
			{
				SPSharingEmailHelper.SendResourceIsAvailableNotification(this.TargetWeb, this.Securable, sharingLinkInfo, message, null, true, mailToSPUsers, emailAddresses, clickThroughId);
			});
		}

		// Token: 0x0601392F RID: 80175 RVA: 0x00792178 File Offset: 0x00790378
		private void SendResourceLink(ArrayList pickerEntities, SPUserCollection resolvedUsers, IList<string> externalEmailAddresses, string message, Action<List<SPUser>, List<string>> sendResoruceLinkAction)
		{
			List<SPUser> list;
			List<string> list2;
			this.ConstructRecipientsLists(pickerEntities, resolvedUsers, null, out list, out list2);
			if (externalEmailAddresses != null)
			{
				list2.AddRange(externalEmailAddresses);
			}
			if (list.Count == 0 && list2.Count == 0)
			{
				ULS.SendTraceTag(24241222U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::SendResourceLink was called with mailToSPUsers.Count == 0 and mailToExternalUsers.Count == 0.");
				return;
			}
			sendResoruceLinkAction(list, list2);
		}

		// Token: 0x06013930 RID: 80176 RVA: 0x007921EC File Offset: 0x007903EC
		private void ConstructRecipientsLists(ArrayList pickerEntities, SPUserCollection resolvedUsers, List<int> userIdNotificationExclusionList, out List<SPUser> mailToSPUsers, out List<string> mailToExternalUsers)
		{
			mailToSPUsers = new List<SPUser>();
			mailToExternalUsers = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in pickerEntities)
			{
				PickerEntity pickerEntity = (PickerEntity)obj;
				this.AddToMailToList(mailToSPUsers, mailToExternalUsers, userIdNotificationExclusionList, pickerEntity, resolvedUsers);
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
			{
				foreach (object obj2 in pickerEntities)
				{
					PickerEntity pickerEntity2 = (PickerEntity)obj2;
					stringBuilder.Append((pickerEntity2.EntityData[PeopleEditor.PeopleInfo.Email] as string) + ";");
				}
				ULS.SendTraceTag(7094683U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::SendResourceIsAvailableNotification: Picker entities email addresses after AddToMailToList(): '{0}'", new object[] { stringBuilder.ToString() });
				stringBuilder.Clear();
				foreach (object obj3 in resolvedUsers)
				{
					SPUser spuser = (SPUser)obj3;
					if (string.IsNullOrEmpty(spuser.Email) && spuser.IsShareByEmailGuestUser)
					{
						using (IEnumerator enumerator4 = pickerEntities.GetEnumerator())
						{
							while (enumerator4.MoveNext())
							{
								PickerEntity entity = (PickerEntity)enumerator4.Current;
								if (entity.Key.Equals(spuser.LoginName))
								{
									string text = entity.EntityData[PeopleEditor.PeopleInfo.OtherMails] as string;
									if (!string.IsNullOrEmpty(text))
									{
										SPUser spuser2 = mailToSPUsers.Where<SPUser>((SPUser c) => c.LoginName.Equals(entity.Key)).FirstOrDefault<SPUser>();
										if (spuser2 != null)
										{
											spuser2.Email = text;
										}
										stringBuilder.Append(text.FirstOrDefault<char>() + ";");
										ULS.SendTraceTag(21362142U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::SendResourceIsAvailableNotification: Other mail address for resolved external user '{0}' in picker entities is set with value '{1}'.", new object[] { entity.Key, text });
										break;
									}
									ULS.SendTraceTag(21362143U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::SendResourceIsAvailableNotification: Other mail address for resolved external user {0} in picker entities is not set", new object[] { entity.Key });
									stringBuilder.Append(spuser.Email + ";");
									break;
								}
							}
							continue;
						}
					}
					stringBuilder.Append(spuser.Email + ";");
				}
				ULS.SendTraceTag(7094684U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::SendResourceIsAvailableNotification: Resolved users email addresses after AddToMailToList(): '{0}'", new object[] { stringBuilder.ToString() });
				stringBuilder.Clear();
				foreach (SPUser spuser3 in mailToSPUsers)
				{
					stringBuilder.Append(spuser3.Email + ";");
				}
				ULS.SendTraceTag(7094685U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::SendResourceIsAvailableNotification: MailTo SPUsers email addresses after AddToMailToList(): '{0}'", new object[] { stringBuilder.ToString() });
				ULS.SendTraceTag(7094686U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::SendResourceIsAvailableNotification: MailTo External Users email addresses after AddToMailToList(): '{0}'", new object[] { string.Join(";", mailToExternalUsers.ToArray()) });
				stringBuilder.Clear();
				foreach (SPUser spuser4 in mailToSPUsers)
				{
					stringBuilder.Append(spuser4.Email + ";");
				}
				ULS.SendTraceTag(7094687U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::SendResourceIsAvailableNotification: mailToSPUser email addresses: '{0}'", new object[] { stringBuilder.ToString() });
			}
		}

		// Token: 0x06013931 RID: 80177 RVA: 0x007926A8 File Offset: 0x007908A8
		private void AddToMailToList(List<SPUser> mailToUserList, List<string> externalEmails, List<int> userIdNotificationExclusionList, PickerEntity entity, SPUserCollection resolvedUserCollection)
		{
			if (!PeopleEditor.FIsEntityFromAcceptAnyEmailAddress(entity))
			{
				if (!entity.EntityData.ContainsKey(PeopleEditor.PeopleInfo.SPGroupId))
				{
					int num = -1;
					bool flag = false;
					if (int.TryParse(entity.EntityLookupId, out num))
					{
						SPUser spuser = null;
						try
						{
							spuser = resolvedUserCollection.GetByID(num);
							flag = true;
							ULS.SendTraceTag(7094689U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingPermissionsHelper::AddToMailToList(): Found user with login '{0}'", new object[] { string.IsNullOrEmpty(spuser.LoginName) ? "[[No Value]]" : spuser.LoginName });
						}
						catch (SPException ex)
						{
							object obj = entity.EntityData[PeopleEditor.PeopleInfo.Email];
							ULS.SendExceptionTag(7094690U, ULSCat.msoulscat_WSS_General, ex, "SPSharingHelper::AddToMailToList(): User with userid='{0}' was not found by ID in the userCollection in memory. This maybe because they were just added to the site user info list.", new object[] { num });
						}
						if (!flag && !string.IsNullOrWhiteSpace(entity.Key))
						{
							spuser = resolvedUserCollection.GetByLoginNoThrow(entity.Key);
							if (spuser != null)
							{
								flag = true;
								ULS.SendTraceTag(7094691U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingPermissionsHelper::AddToMailToList(): Found user with login '{0}' by login", new object[] { string.IsNullOrEmpty(spuser.LoginName) ? "[[No Value]]" : spuser.LoginName });
							}
							else
							{
								ULS.SendTraceTag(7094720U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingPermissionsHelper::AddToMailToList(): User with login='{0}' was not found by login in the userCollection in memory.", new object[] { (entity.Key == null) ? "[[No Value]]" : entity.Key });
							}
						}
						if (!flag)
						{
							string text = entity.EntityData[PeopleEditor.PeopleInfo.Email] as string;
							if (!string.IsNullOrWhiteSpace(text))
							{
								try
								{
									spuser = resolvedUserCollection.GetByEmail(text);
									flag = true;
								}
								catch (SPException ex2)
								{
									ULS.SendExceptionTag(7094721U, ULSCat.msoulscat_WSS_General, ex2, "SPSharingHelper::AddToMailToList(): User with userid='{0}' and userEmail='{1}' was not found by EMAIL in the userCollection in memory. This maybe because they were just added to the site user info list.", new object[] { num, text });
								}
								if (!flag)
								{
									try
									{
										spuser = this.Web.SiteUsers.GetByEmail(text);
										flag = true;
									}
									catch (SPException ex3)
									{
										string text2 = entity.EntityData[PeopleEditor.PeopleInfo.DisplayName] as string;
										ULS.SendExceptionTag(7094722U, ULSCat.msoulscat_WSS_General, ex3, "SPSharingHelper::AddToMailToList(): User with display name='{0}' was not found by in the site user info list.", new object[] { string.IsNullOrEmpty(text2) ? "[[No Value]]" : text2 });
									}
								}
							}
						}
						if (spuser != null)
						{
							if (userIdNotificationExclusionList == null || !userIdNotificationExclusionList.Contains(spuser.ID))
							{
								mailToUserList.Add(spuser);
							}
							else
							{
								ULS.SendTraceTag(7094723U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingHelper::AddToMailToList: Filtered out the following user from the MailTo receipients list: " + spuser.LoginName);
							}
						}
						else
						{
							string text3 = entity.EntityData[PeopleEditor.PeopleInfo.Email] as string;
							ULS.SendTraceTag(7094724U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::AddToMailToList User enitity with id='{0}' and picker email='{1}' has NO email address associated. Cannot add the user to the resolved users list to send emails to.", new object[]
							{
								entity.EntityLookupId,
								string.IsNullOrEmpty(text3) ? "[[No Value]]" : text3
							});
						}
					}
					if (flag)
					{
						return;
					}
					string text4 = (string)entity.EntityData[PeopleEditor.PeopleInfo.Email];
					ULS.SendTraceTag(7094725U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::AddToMailToList(): User with display name='{0}' and picker email='{1}' not found by in this site. Trying to send email as external user.", new object[]
					{
						entity.EntityData[PeopleEditor.PeopleInfo.DisplayName] as string,
						text4
					});
					if (!string.IsNullOrEmpty(text4))
					{
						externalEmails.Add(text4);
						return;
					}
					ULS.SendTraceTag(7094726U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::AddToMailToList Couldn't resolve enitity with id='{0}' and picker email='{1}' to an SPUser. Also couldn't find an email address associated with the user entity. Cannot add the user to the resolved users list to send emails to.", new object[]
					{
						entity.EntityLookupId,
						entity.EntityData[PeopleEditor.PeopleInfo.Email] as string
					});
					return;
				}
				else
				{
					string text5 = entity.EntityData[PeopleEditor.PeopleInfo.SPGroupId] as string;
					if (text5 == null)
					{
						return;
					}
					try
					{
						SPGroup byID = this.TargetWeb.SiteGroups.GetByID(int.Parse(text5, CultureInfo.InvariantCulture));
						foreach (object obj2 in byID.Users)
						{
							SPUser spuser2 = (SPUser)obj2;
							if (!string.IsNullOrEmpty(spuser2.Email))
							{
								mailToUserList.Add(spuser2);
							}
							else
							{
								ULS.SendTraceTag(7094727U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::AddToMailToList User enitity with id='{0}' and picker email='{1}' has NO email address associated. Cannot add the user to the resolved users list to send emails to.", new object[]
								{
									entity.EntityLookupId,
									entity.EntityData[PeopleEditor.PeopleInfo.Email] as string
								});
							}
						}
						return;
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(19968161U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingHelper::AddToMailToList: Unable to expand group members. GroupId = [{0}]. Exception: {1}", new object[] { text5, ex4 });
						return;
					}
				}
			}
			ULS.SendTraceTag(7094728U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::AddToMailToList User enitity with name='{0}' and picker email='{1}' has is INVALIDATED. Can't send email to that.", new object[]
			{
				entity.DisplayText,
				entity.EntityData[PeopleEditor.PeopleInfo.Email] as string
			});
		}

		// Token: 0x17005ED4 RID: 24276
		// (get) Token: 0x06013932 RID: 80178 RVA: 0x00792BD8 File Offset: 0x00790DD8
		// (set) Token: 0x06013933 RID: 80179 RVA: 0x00792BE0 File Offset: 0x00790DE0
		public SPAuditItemType AuditEventType { get; set; }

		// Token: 0x06013934 RID: 80180 RVA: 0x00792BEC File Offset: 0x00790DEC
		public void AuditLogAddToGroupAction(SPGroup group, List<SPUserInfo> userInfoList, SPUserCollection resolvedUserCollection)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPUserInfo spuserInfo in userInfoList)
			{
				stringBuilder.Append(spuserInfo.LoginName + ", ");
			}
			foreach (object obj in resolvedUserCollection)
			{
				SPUser spuser = (SPUser)obj;
				stringBuilder.Append(spuser.LoginName + ", ");
			}
			SPAudit.WriteAuditEvent(this.TargetWeb, this.TargetWeb.Url, this.AuditEventType, SPAuditEventType.SecGroupMemberAdd, "SHAREPOINT", "SPSharingHelper.CS_MEMBERSCANSHARE", string.Format(CultureInfo.InvariantCulture, "<Sharer>{0}</Sharer><Sharees>{1}</Sharees><GroupID>{2}</GroupID>", new object[]
			{
				this.TargetWeb.CurrentUser,
				stringBuilder.ToString(),
				group.ID
			}));
		}

		// Token: 0x0400CC34 RID: 52276
		private AclUIMode m_auim;

		// Token: 0x0400CC35 RID: 52277
		private bool? m_membersCanShareMode = null;

		// Token: 0x0400CC36 RID: 52278
		private SPSecurableObject m_TargetSecurable;

		// Token: 0x0400CC37 RID: 52279
		private SPSecurableObject m_securable;

		// Token: 0x0400CC38 RID: 52280
		private SPSecurableObject m_firstUniqueAncestor;

		// Token: 0x0400CC39 RID: 52281
		private int m_groupId = -1;

		// Token: 0x0400CC3A RID: 52282
		private bool m_additivePermission = true;

		// Token: 0x0400CC3B RID: 52283
		private bool m_canAssignUniquePermissionsSet;

		// Token: 0x0400CC3C RID: 52284
		private bool m_canAssignUniquePermissions;

		// Token: 0x0400CC3D RID: 52285
		private bool m_firstUniqueAncestorSet;

		// Token: 0x0400CC3E RID: 52286
		private SPWeb m_TargetWeb;

		// Token: 0x0400CC3F RID: 52287
		private SPStandardRoleInformation m_standardRoles;

		// Token: 0x0400CC40 RID: 52288
		private SPWeb m_Web;

		// Token: 0x0400CC41 RID: 52289
		private HttpRequest m_request;

		// Token: 0x0400CC42 RID: 52290
		private SPGroup m_memberGroup;

		// Token: 0x0400CC43 RID: 52291
		private SPGroup m_visitorGroup;

		// Token: 0x0400CC44 RID: 52292
		private SPGroup m_ownerGroup;

		// Token: 0x0400CC45 RID: 52293
		private SPUserCollection m_memberUsers;

		// Token: 0x0400CC46 RID: 52294
		private SPUserCollection m_visitorUsers;

		// Token: 0x0400CC47 RID: 52295
		private SPUserCollection m_ownerUsers;

		// Token: 0x02001EDB RID: 7899
		// (Invoke) Token: 0x06013936 RID: 80182
		public delegate void PrepareStandardRolesStrategyForDocumentSharing(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUsers, bool sendWelcomeEmail, string emailBody, bool includeAnonymousLink, bool propagateAcl);
	}
}
