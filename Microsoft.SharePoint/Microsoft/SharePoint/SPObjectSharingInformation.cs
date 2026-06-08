using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E8A RID: 7818
	[ClientCallableType(ServerTypeId = "E7DAE9F6-8CA5-4286-92C8-61941D774C44", Name = "ObjectSharingInformation")]
	public class SPObjectSharingInformation
	{
		// Token: 0x06013510 RID: 79120 RVA: 0x00767C18 File Offset: 0x00765E18
		[ClientCallable]
		public List<SPObjectSharingInformationUser> GetSharedWithUsers()
		{
			return this.SharedWithUsers;
		}

		// Token: 0x17005DC0 RID: 24000
		// (get) Token: 0x06013511 RID: 79121 RVA: 0x00767C20 File Offset: 0x00765E20
		// (set) Token: 0x06013512 RID: 79122 RVA: 0x00767C28 File Offset: 0x00765E28
		private List<SPObjectSharingInformationUser> SharedWithUsers { get; set; }

		// Token: 0x17005DC1 RID: 24001
		// (get) Token: 0x06013513 RID: 79123 RVA: 0x00767C31 File Offset: 0x00765E31
		// (set) Token: 0x06013514 RID: 79124 RVA: 0x00767C39 File Offset: 0x00765E39
		[ClientCallableProperty(SetProperty = false)]
		internal SPObjectSharingInformationUserCollection SharedWithUsersCollection { get; private set; }

		// Token: 0x17005DC2 RID: 24002
		// (get) Token: 0x06013515 RID: 79125 RVA: 0x00767C42 File Offset: 0x00765E42
		// (set) Token: 0x06013516 RID: 79126 RVA: 0x00767C4A File Offset: 0x00765E4A
		[ClientCallableProperty(SetProperty = false)]
		public bool IsSharedWithCurrentUser { get; private set; }

		// Token: 0x17005DC3 RID: 24003
		// (get) Token: 0x06013517 RID: 79127 RVA: 0x00767C53 File Offset: 0x00765E53
		// (set) Token: 0x06013518 RID: 79128 RVA: 0x00767C5B File Offset: 0x00765E5B
		[ClientCallableProperty(SetProperty = false)]
		public bool IsSharedWithMany { get; private set; }

		// Token: 0x17005DC4 RID: 24004
		// (get) Token: 0x06013519 RID: 79129 RVA: 0x00767C64 File Offset: 0x00765E64
		// (set) Token: 0x0601351A RID: 79130 RVA: 0x00767C6C File Offset: 0x00765E6C
		[ClientCallableProperty(SetProperty = false)]
		public bool IsSharedWithSecurityGroup { get; private set; }

		// Token: 0x17005DC5 RID: 24005
		// (get) Token: 0x0601351B RID: 79131 RVA: 0x00767C75 File Offset: 0x00765E75
		// (set) Token: 0x0601351C RID: 79132 RVA: 0x00767C7D File Offset: 0x00765E7D
		[ClientCallableProperty(SetProperty = false)]
		public bool IsSharedWithGuest { get; private set; }

		// Token: 0x17005DC6 RID: 24006
		// (get) Token: 0x0601351D RID: 79133 RVA: 0x00767C86 File Offset: 0x00765E86
		// (set) Token: 0x0601351E RID: 79134 RVA: 0x00767C8E File Offset: 0x00765E8E
		[ClientCallableProperty(SetProperty = false)]
		public bool CanManagePermissions { get; private set; }

		// Token: 0x17005DC7 RID: 24007
		// (get) Token: 0x0601351F RID: 79135 RVA: 0x00767C97 File Offset: 0x00765E97
		// (set) Token: 0x06013520 RID: 79136 RVA: 0x00767C9F File Offset: 0x00765E9F
		[ClientCallableProperty(SetProperty = false)]
		public string AnonymousEditLink { get; private set; }

		// Token: 0x17005DC8 RID: 24008
		// (get) Token: 0x06013521 RID: 79137 RVA: 0x00767CA8 File Offset: 0x00765EA8
		// (set) Token: 0x06013522 RID: 79138 RVA: 0x00767CB0 File Offset: 0x00765EB0
		[ClientCallableProperty(SetProperty = false)]
		public string AnonymousViewLink { get; private set; }

		// Token: 0x17005DC9 RID: 24009
		// (get) Token: 0x06013523 RID: 79139 RVA: 0x00767CB9 File Offset: 0x00765EB9
		// (set) Token: 0x06013524 RID: 79140 RVA: 0x00767CC1 File Offset: 0x00765EC1
		[ClientCallableProperty(SetProperty = false)]
		public bool HasPendingAccessRequests { get; private set; }

		// Token: 0x17005DCA RID: 24010
		// (get) Token: 0x06013525 RID: 79141 RVA: 0x00767CCA File Offset: 0x00765ECA
		// (set) Token: 0x06013526 RID: 79142 RVA: 0x00767CD2 File Offset: 0x00765ED2
		[ClientCallableProperty(SetProperty = false)]
		public string PendingAccessRequestsLink { get; private set; }

		// Token: 0x17005DCB RID: 24011
		// (get) Token: 0x06013527 RID: 79143 RVA: 0x00767CDB File Offset: 0x00765EDB
		// (set) Token: 0x06013528 RID: 79144 RVA: 0x00767CE3 File Offset: 0x00765EE3
		[ClientCallableProperty(SetProperty = false)]
		public bool CanBeShared { get; private set; }

		// Token: 0x17005DCC RID: 24012
		// (get) Token: 0x06013529 RID: 79145 RVA: 0x00767CEC File Offset: 0x00765EEC
		// (set) Token: 0x0601352A RID: 79146 RVA: 0x00767CF4 File Offset: 0x00765EF4
		[ClientCallableProperty(SetProperty = false)]
		internal IEnumerable<SharingLinkInfo> SharingLinks { get; private set; }

		// Token: 0x17005DCD RID: 24013
		// (get) Token: 0x0601352B RID: 79147 RVA: 0x00767CFD File Offset: 0x00765EFD
		// (set) Token: 0x0601352C RID: 79148 RVA: 0x00767D05 File Offset: 0x00765F05
		[ClientCallableProperty(SetProperty = false)]
		public bool CanBeUnshared { get; private set; }

		// Token: 0x17005DCE RID: 24014
		// (get) Token: 0x0601352D RID: 79149 RVA: 0x00767D0E File Offset: 0x00765F0E
		// (set) Token: 0x0601352E RID: 79150 RVA: 0x00767D16 File Offset: 0x00765F16
		[ClientCallableProperty(SetProperty = false)]
		public bool IsFolder { get; private set; }

		// Token: 0x17005DCF RID: 24015
		// (get) Token: 0x0601352F RID: 79151 RVA: 0x00767D1F File Offset: 0x00765F1F
		// (set) Token: 0x06013530 RID: 79152 RVA: 0x00767D27 File Offset: 0x00765F27
		[ClientCallableProperty(SetProperty = false)]
		public ulong TotalFileCount { get; private set; }

		// Token: 0x06013531 RID: 79153 RVA: 0x00767D30 File Offset: 0x00765F30
		[ClientCallable]
		public static SPObjectSharingInformation GetListItemSharingInformation(Guid listID, int itemID, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests)
		{
			SPObjectSharingInformation spobjectSharingInformation = null;
			SPListItem splistItem = null;
			SPList byId = SPContext.Current.Web.Lists.GetById(listID);
			if (byId != null)
			{
				splistItem = byId.GetItemById(itemID);
			}
			if (splistItem != null)
			{
				spobjectSharingInformation = SPObjectSharingInformation.GetObjectSharingInformation(splistItem, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, false);
			}
			return spobjectSharingInformation;
		}

		// Token: 0x06013532 RID: 79154 RVA: 0x00767D78 File Offset: 0x00765F78
		[ClientCallable]
		public static SPObjectSharingInformation GetWebSharingInformation(bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests)
		{
			return SPObjectSharingInformation.GetObjectSharingInformation(SPContext.Current.Web, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, false);
		}

		// Token: 0x17005DD0 RID: 24016
		// (get) Token: 0x06013533 RID: 79155 RVA: 0x00767D92 File Offset: 0x00765F92
		// (set) Token: 0x06013534 RID: 79156 RVA: 0x00767D9A File Offset: 0x00765F9A
		[ClientCallableProperty(SetProperty = false)]
		public bool HasPermissionLevels { get; private set; }

		// Token: 0x06013535 RID: 79157 RVA: 0x00767DA4 File Offset: 0x00765FA4
		[ClientCallableMethod(RESTfulExtensionMethod = true)]
		public static SPObjectSharingInformation GetObjectSharingInformation(SPSecurableObject securableObject, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests, bool retrievePermissionLevels)
		{
			return SPObjectSharingInformation.GetObjectSharingInformation2(securableObject, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, retrievePermissionLevels, false);
		}

		// Token: 0x06013536 RID: 79158 RVA: 0x00767DC4 File Offset: 0x00765FC4
		[PoundPercentUnsafe(Message = "Use GetObjectSharingInformation with SPSecurableObject override", ID = "bea64922-a5b2-42b6-822f-f2e27eea2662")]
		[ClientCallable]
		internal static SPObjectSharingInformation GetObjectSharingInformationByUrl(string objectUrl, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests, bool retrievePermissionLevels)
		{
			return SPObjectSharingInformation.UnsafeGetObjectSharingInformationByUrl(objectUrl, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, retrievePermissionLevels, false);
		}

		// Token: 0x06013537 RID: 79159 RVA: 0x00767DE4 File Offset: 0x00765FE4
		[PoundPercentUnsafe(Message = "Use GetObjectSharingInformation2", ID = "f7ab1bb6-f2cd-417b-b607-d8d84af1593d")]
		internal static SPObjectSharingInformation UnsafeGetObjectSharingInformationByUrl(string objectUrl, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests, bool retrievePermissionLevels, bool bypassNoScriptCheck)
		{
			SharingInput sharingInput = SharingInput.UnsafeGetObjectSharingInput(objectUrl, bypassNoScriptCheck);
			SPContext.Current.RegisterForDisposal(sharingInput);
			return SPObjectSharingInformation.GetObjectSharingInformation2(sharingInput.Securable, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, retrievePermissionLevels, false);
		}

		// Token: 0x06013538 RID: 79160 RVA: 0x00767E1C File Offset: 0x0076601C
		[ClientCallable]
		public static SPObjectSharingInformation GetObjectSharingInformation2(SPSecurableObject securableObject, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests, bool retrievePermissionLevels, bool forceRetrievePermissionLevels)
		{
			return SPObjectSharingInformation.GetObjectSharingInformationInternal(securableObject, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, retrievePermissionLevels, forceRetrievePermissionLevels, true);
		}

		// Token: 0x06013539 RID: 79161 RVA: 0x007682FC File Offset: 0x007664FC
		internal static SPObjectSharingInformation GetObjectSharingInformationInternal(SPSecurableObject securableObject, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests, bool retrievePermissionLevels, bool forceRetrievePermissionLevels, bool updateSharedWithColumn = true)
		{
			SPObjectSharingInformation objectSharingInformation2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPObjectSharingInformation.GetObjectSharingInformation", TaggingUtilities.ReserveTag(18121549U), TaggingUtilities.ReserveTag(18121550U), TaggingUtilities.ReserveTag(18121551U), SPLogType.Engagement, null))
			{
				try
				{
					SPListItem listItem = securableObject as SPListItem;
					bool membersCanShare = false;
					bool flag = false;
					ulong num = 0UL;
					bool flag2 = listItem != null && listItem.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
					if (listItem != null && !flag2 && listItem.Web.MembersCanShare)
					{
						ULS.SendTraceTag(18706580U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation::GetObjectSharingInformationInternal: MembersCanShare is turned ON: {0} for site {1}.", new object[]
						{
							listItem.Web.MembersCanShare,
							listItem.Web.ID
						});
						SPStandardRoleInformation standardRoleDefinitions;
						using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
						{
							ULS.SendTraceTag(18471054U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPObjectSharingInformation::GetObjectSharingInformation(): Using FullMask to get standard roles.");
							standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(listItem.Web);
						}
						membersCanShare = SPMembersCanShareUtility.CheckSharingPermission(standardRoleDefinitions, listItem.Web.CurrentUser, listItem);
						ULS.SendTraceTag(18471055U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation::GetObjectSharingInformationInternal: returning membersCanShare as {0} for document {1} and user {2}.", new object[]
						{
							membersCanShare,
							listItem.ID,
							listItem.Web.CurrentUser
						});
					}
					securableObject.CheckPermissions(SPBasePermissions.Open);
					AccessInformationOptions accessInformationOptions = AccessInformationOptions.None;
					if (excludeCurrentUser)
					{
						accessInformationOptions |= AccessInformationOptions.ExcludeCurrentUser;
					}
					if (excludeSiteAdmin)
					{
						accessInformationOptions |= AccessInformationOptions.ExcludeSiteAdmin;
					}
					if (excludeSecurityGroups)
					{
						accessInformationOptions |= AccessInformationOptions.ExcludeSecurityGroups;
					}
					if (forceRetrievePermissionLevels && listItem == null && (securableObject.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions) || securableObject.DoesUserHavePermissions(SPBasePermissions.ManagePermissions)))
					{
						accessInformationOptions |= AccessInformationOptions.RetrievePermissionLevels;
					}
					SPWeb web = securableObject as SPWeb;
					if (web == null)
					{
						SPList splist = securableObject as SPList;
						if (splist != null)
						{
							web = splist.ParentWeb;
						}
						else if (listItem != null)
						{
							if (SPFileSystemObjectType.Folder == listItem.FileSystemObjectType)
							{
								flag = true;
								try
								{
									string progId = listItem.ProgId;
									if (progId != null && progId.Equals("OneNote.Notebook", StringComparison.OrdinalIgnoreCase))
									{
										flag = false;
									}
									else
									{
										string text = (string)listItem["SMTotalFileCount"];
										if (!string.IsNullOrEmpty(text) && !ulong.TryParse(text, out num))
										{
											ULS.SendTraceTag(17908869U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation.GetObjectSharingInformationInternal fail to parse {0}", new object[] { text });
										}
									}
								}
								catch (Exception ex)
								{
									ULS.SendExceptionTag(18356124U, ULSCat.msoulscat_WSS_DocumentSharing, ex, "SPObjectSharingInformation.GetObjectSharingInformationInternal getting SMTotalFileCount throws exception.", new object[0]);
								}
							}
							web = listItem.Web;
							splist = listItem.ParentList;
							if (retrievePermissionLevels && flag2)
							{
								if (SPDocumentSharingManager.IsDocumentSharingEnabled(splist))
								{
									accessInformationOptions |= AccessInformationOptions.RetrievePermissionLevels;
								}
								else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TeamSiteSharedWithDialogManagePermission))
								{
									accessInformationOptions |= AccessInformationOptions.RetrievePermissionLevels | AccessInformationOptions.RetrievePermissionLevelsForTeamSite;
								}
							}
							else if (forceRetrievePermissionLevels && (flag2 || membersCanShare))
							{
								accessInformationOptions |= AccessInformationOptions.RetrievePermissionLevels;
							}
						}
					}
					if (web == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18121552U), "Unable to get a web from the given securable object", null);
						throw new InvalidOperationException();
					}
					AccessInformation accessInformation = AccessInformation.ParseFromSecurableObject(securableObject, web, accessInformationOptions);
					SPObjectSharingInformation objectSharingInformation = new SPObjectSharingInformation();
					List<SPObjectSharingInformationUser> users = new List<SPObjectSharingInformationUser>();
					SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(membersCanShare, delegate
					{
						ULS.SendTraceTag(18706581U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation::GetObjectSharingInformationInternal: Current Identity is allowed to share:{0}. Trying to get list of users to share with.", new object[] { membersCanShare.ToString() });
						users = SPObjectSharingInformation.GetSharingInformationUsers(web, accessInformation, excludeCurrentUser, excludeSiteAdmin);
					});
					if (retrieveUserInfoDetails && users.Count > 0)
					{
						try
						{
							SPList splist2 = null;
							if (web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
							{
								splist2 = web.SiteUserInfoList;
							}
							if (splist2 != null)
							{
								ULS.SendTraceTag(18706582U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPObjectSharingInformation::GetObjectSharingInformationInternal: Attempting to update all user info details");
								SPObjectSharingInformation.UpdateUserInfoDetails(users, splist2);
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(7094478U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPObjectSharingInformation.GetObjectSharingInformation failed to retrieve user info details: {0}", new object[] { ex2 });
						}
					}
					bool showCompanyWideLinks = true;
					bool flag3 = true;
					if (SPWeb.IsOfficeClient2016Request())
					{
						SharingLinkKind defaultLinkKind = SPSharingSettingsManager.GetDefaultLinkKind(web, securableObject);
						if (defaultLinkKind == SharingLinkKind.Direct)
						{
							showCompanyWideLinks = false;
							flag3 = false;
						}
						else if (defaultLinkKind == SharingLinkKind.OrganizationEdit || defaultLinkKind == SharingLinkKind.OrganizationView)
						{
							flag3 = false;
						}
						ULS.SendTraceTag(25215641U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation::GetObjectSharingInformationInternal: Applying DefaultLinkType tenant policy {0} in request via Office 2016 client for document {1}.", new object[]
						{
							defaultLinkKind.ToString(),
							(listItem != null) ? listItem.UniqueId : Guid.Empty
						});
					}
					List<SharingLinkInfo> objectSharingLinks = new List<SharingLinkInfo>();
					bool companyWideSharingLinksEnabled = web.EnableCompanyWideSharingLinks;
					SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(membersCanShare, delegate
					{
						ULS.SendTraceTag(18706583U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation::GetObjectSharingInformationInternal: Current Identity is allowed to share:{0}. Trying to get correct item url", new object[] { membersCanShare.ToString() });
						if (listItem != null)
						{
							string text3 = SPObjectSharingInformation.GetDirectUrl(listItem, true);
							if (!string.IsNullOrEmpty(text3))
							{
								objectSharingLinks.Add(new SharingLinkInfo(SharingLinkKind.Direct, null)
								{
									ExpirationDateTime = null,
									Url = text3,
									AllowsAnonymousAccess = false,
									IsEditLink = false,
									IsActive = true,
									CreatedBy = null,
									CreatedDate = null,
									LastModifiedBy = null,
									LastModifiedDate = null
								});
							}
						}
						if (companyWideSharingLinksEnabled)
						{
							ULS.SendTraceTag(18706584U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation::GetObjectSharingInformationInternal: Trying to generate Company wide Sharing Link.");
							SharingLinkInfo sharingLinkInfo = null;
							SharingLinkInfo sharingLinkInfo2 = null;
							if (showCompanyWideLinks)
							{
								bool flag5 = false;
								try
								{
									string text3 = SPSharingByLinkHelper.GetSharingLink(securableObject, flag5, accessInformation.ElevatedRoleAssignments, SPShareByLinkHelper.SharingType.Organization, out sharingLinkInfo);
								}
								catch (Exception ex5)
								{
									ULS.SendTraceTag(25215642U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPObjectSharingInformation.GetObjectSharingInformation failed to retrieve Internal {0} link: {1}", new object[]
									{
										flag5 ? "edit" : "view",
										ex5
									});
								}
								flag5 = true;
								try
								{
									string text3 = SPSharingByLinkHelper.GetSharingLink(securableObject, flag5, accessInformation.ElevatedRoleAssignments, SPShareByLinkHelper.SharingType.Organization, out sharingLinkInfo2);
								}
								catch (Exception ex6)
								{
									ULS.SendTraceTag(8201743U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPObjectSharingInformation.GetObjectSharingInformation failed to retrieve Internal {0} link: {1}", new object[]
									{
										flag5 ? "edit" : "view",
										ex6
									});
								}
							}
							if (sharingLinkInfo != null)
							{
								objectSharingLinks.Add(sharingLinkInfo);
							}
							else
							{
								objectSharingLinks.Add(new SharingLinkInfo(SharingLinkKind.OrganizationView, null)
								{
									ExpirationDateTime = null,
									Url = null,
									AllowsAnonymousAccess = false,
									IsEditLink = false,
									IsActive = false,
									CreatedBy = null,
									CreatedDate = null,
									LastModifiedBy = null,
									LastModifiedDate = null
								});
							}
							if (sharingLinkInfo2 != null)
							{
								objectSharingLinks.Add(sharingLinkInfo2);
								return;
							}
							objectSharingLinks.Add(new SharingLinkInfo(SharingLinkKind.OrganizationEdit, null)
							{
								ExpirationDateTime = null,
								Url = null,
								AllowsAnonymousAccess = false,
								IsEditLink = true,
								IsActive = false,
								CreatedBy = null,
								CreatedDate = null,
								LastModifiedBy = null,
								LastModifiedDate = null
							});
						}
					});
					SharingLinkInfo anonymousEditLinkInfo = null;
					SharingLinkInfo anonymousViewLinkInfo = null;
					string anonymousEditLinkUrl = string.Empty;
					string anonymousViewLinkUrl = string.Empty;
					if ((flag2 || membersCanShare) && retrieveAnonymousLinks && flag3 && accessInformation.IsSharedWithGuest && listItem != null)
					{
						SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(membersCanShare, delegate
						{
							ULS.SendTraceTag(18706585U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation::GetObjectSharingInformationInternal: Trying to generate Company wide Sharing Link.");
							bool flag6 = false;
							try
							{
								anonymousViewLinkUrl = SPSharingByLinkHelper.GetSharingLink(securableObject, flag6, accessInformation.ElevatedRoleAssignments, SPShareByLinkHelper.SharingType.Default, out anonymousViewLinkInfo);
							}
							catch (Exception ex7)
							{
								ULS.SendTraceTag(25215642U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPObjectSharingInformation.GetObjectSharingInformation failed to retrieve Internal {0} link: {1}", new object[]
								{
									flag6 ? "edit" : "view",
									ex7
								});
							}
							flag6 = true;
							try
							{
								anonymousEditLinkUrl = SPSharingByLinkHelper.GetSharingLink(securableObject, flag6, accessInformation.ElevatedRoleAssignments, SPShareByLinkHelper.SharingType.Default, out anonymousEditLinkInfo);
							}
							catch (Exception ex8)
							{
								ULS.SendTraceTag(8201743U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPObjectSharingInformation.GetObjectSharingInformation failed to retrieve Internal {0} link: {1}", new object[]
								{
									flag6 ? "edit" : "view",
									ex8
								});
							}
						});
					}
					if (retrieveAnonymousLinks)
					{
						if (anonymousViewLinkInfo != null)
						{
							objectSharingLinks.Add(anonymousViewLinkInfo);
						}
						else
						{
							objectSharingLinks.Add(new SharingLinkInfo(SharingLinkKind.AnonymousView, null)
							{
								ExpirationDateTime = null,
								Url = null,
								AllowsAnonymousAccess = true,
								IsEditLink = false,
								IsActive = false,
								CreatedBy = null,
								CreatedDate = null,
								LastModifiedBy = null,
								LastModifiedDate = null
							});
						}
						if (anonymousEditLinkInfo != null)
						{
							objectSharingLinks.Add(anonymousEditLinkInfo);
						}
						else
						{
							objectSharingLinks.Add(new SharingLinkInfo(SharingLinkKind.AnonymousEdit, null)
							{
								ExpirationDateTime = null,
								Url = null,
								AllowsAnonymousAccess = true,
								IsEditLink = true,
								IsActive = false,
								CreatedBy = null,
								CreatedDate = null,
								LastModifiedBy = null,
								LastModifiedDate = null
							});
						}
					}
					bool flag4 = false;
					string text2 = string.Empty;
					if (checkForAccessRequests)
					{
						try
						{
							SPWeb firstUniqueAncestorWeb = web.FirstUniqueAncestorWeb;
							WebAccessRequestsPromptStatus webAccessRequestsPromptStatus = SPAccessRequestsUtility.GetWebAccessRequestsPromptStatus(firstUniqueAncestorWeb);
							if (webAccessRequestsPromptStatus.ShouldPromptUserForPendingAccessRequests)
							{
								flag4 = true;
								text2 = SPAccessRequestsUtility.GetUrlToPendingRequestsPage(firstUniqueAncestorWeb, SPAccessRequestsUtility.RequestsPageType.PendingRequestsAndInvitations);
							}
						}
						catch (Exception ex3)
						{
							ULS.SendTraceTag(7094481U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPObjectSharingInformation.GetObjectSharingInformation failed to retrieve pending access requests: {0}" + ex3);
						}
					}
					objectSharingInformation.SharedWithUsers = users;
					objectSharingInformation.SharedWithUsersCollection = new SPObjectSharingInformationUserCollection(users);
					objectSharingInformation.IsSharedWithCurrentUser = accessInformation.IsSharedWithCurrentUser;
					objectSharingInformation.IsSharedWithMany = accessInformation.IsSharedWithMany;
					objectSharingInformation.IsSharedWithSecurityGroup = accessInformation.IsSharedWithSecurityGroup;
					objectSharingInformation.IsSharedWithGuest = accessInformation.IsSharedWithGuest;
					SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(membersCanShare, delegate
					{
						objectSharingInformation.CanManagePermissions = securableObject.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
					});
					objectSharingInformation.SharingLinks = objectSharingLinks;
					objectSharingInformation.AnonymousEditLink = anonymousEditLinkUrl;
					objectSharingInformation.AnonymousViewLink = anonymousViewLinkUrl;
					objectSharingInformation.HasPendingAccessRequests = flag4;
					objectSharingInformation.PendingAccessRequestsLink = text2;
					objectSharingInformation.HasPermissionLevels = accessInformation.HasPermissionLevels;
					objectSharingInformation.CanBeShared = SPObjectSharingInformation.CanShareSecurableObject(securableObject);
					objectSharingInformation.CanBeUnshared = SPObjectSharingInformation.CanUnshareSecurableObject(securableObject);
					objectSharingInformation.IsFolder = flag;
					objectSharingInformation.TotalFileCount = num;
					spreliabilityMonitor.Success(null);
					objectSharingInformation2 = objectSharingInformation;
				}
				catch (Exception ex4)
				{
					spreliabilityMonitor.UnexpectedFailure(ex4, null);
					throw;
				}
			}
			return objectSharingInformation2;
		}

		// Token: 0x0601353A RID: 79162 RVA: 0x00768CDC File Offset: 0x00766EDC
		[PoundPercentUnsafe(Message = "", AlternateNotImplemented = true, ID = "b2b8b136-d6f3-4daf-9254-713526055772")]
		[ClientCallable]
		public static UserSharingCapabilities CanCurrentUserShare(string docId)
		{
			if (SPContext.Current != null)
			{
				return SPObjectSharingInformation.CanCurrentUserShareDocument(docId);
			}
			ULS.SendTraceTag(7094482U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPObjectSharingInformation.CanCurrentUserShare called when the SPContext.Current is null.");
			throw new NotSupportedException();
		}

		// Token: 0x0601353B RID: 79163 RVA: 0x00768D18 File Offset: 0x00766F18
		[ClientCallable]
		[PoundPercentUnsafe(Message = "", AlternateNotImplemented = true, ID = "2aa444dc-db91-4d20-82e4-6e7f3838d9f7")]
		internal static UserSharingCapabilities CanCurrentUserShareRemote(string docId)
		{
			UserSharingCapabilities userSharingCapabilities = UserSharingCapabilities.None;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPObjectSharingInformation.CanCurrentUserShareRemote", TaggingUtilities.ReserveTag(7094483U), TaggingUtilities.ReserveTag(7094484U), TaggingUtilities.ReserveTag(7094485U), SPLogType.Engagement, null))
			{
				if (SPContext.Current != null)
				{
					try
					{
						if (SPUtility.CheckSPMountPointSecurity(true, false))
						{
							userSharingCapabilities = SPObjectSharingInformation.CanCurrentUserShareDocument(docId, false);
						}
						goto IL_0078;
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7094486U), ex, null);
						throw;
					}
					goto IL_005C;
					IL_0078:
					return userSharingCapabilities;
				}
				IL_005C:
				spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7094488U), "SPObjectSharingInformation.CanCurrentUserShareRemote error: SPContext.Current is null", null);
				throw new InvalidOperationException();
			}
			return userSharingCapabilities;
		}

		// Token: 0x0601353C RID: 79164 RVA: 0x00768DC8 File Offset: 0x00766FC8
		[PoundPercentUnsafe(Message = "Use CanCurrentUserShareDocument(DocumentInformation)", ID = "b325caf4-13f0-4a0d-9c08-b49d2e69abd0")]
		internal static UserSharingCapabilities CanCurrentUserShareDocument(string docId)
		{
			return SPObjectSharingInformation.CanCurrentUserShareDocument(docId, true);
		}

		// Token: 0x0601353D RID: 79165 RVA: 0x00768DD4 File Offset: 0x00766FD4
		[PoundPercentUnsafe(Message = "Use CanCurrentUserShareDocument(DocumentInformation)", ID = "4d661a23-b508-4f49-8fe0-5932f066f67a")]
		internal static UserSharingCapabilities CanCurrentUserShareDocument(string docId, bool useContext)
		{
			UserSharingCapabilities userSharingCapabilities;
			using (DocumentInformation documentInformation = new DocumentInformation(docId, useContext, null))
			{
				userSharingCapabilities = SPObjectSharingInformation.CanCurrentUserShareDocument(documentInformation);
			}
			return userSharingCapabilities;
		}

		// Token: 0x0601353E RID: 79166 RVA: 0x00768E10 File Offset: 0x00767010
		internal static UserSharingCapabilities CanCurrentUserShareDocument(SPListItem listItem)
		{
			UserSharingCapabilities userSharingCapabilities;
			using (DocumentInformation documentInformation = new DocumentInformation(listItem))
			{
				userSharingCapabilities = SPObjectSharingInformation.CanCurrentUserShareDocument(documentInformation);
			}
			return userSharingCapabilities;
		}

		// Token: 0x0601353F RID: 79167 RVA: 0x00769110 File Offset: 0x00767310
		internal static UserSharingCapabilities CanCurrentUserShareDocument(DocumentInformation documentInfo)
		{
			UserSharingCapabilities result = UserSharingCapabilities.None;
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
			{
				if (documentInfo.IsShareByEmailAllowedBySettings)
				{
					result |= UserSharingCapabilities.CanShareExternally;
				}
			}
			else if (documentInfo.IsShareByEmailSupported && SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting() && documentInfo.IsExternalSharingAllowedByDLP)
			{
				result |= UserSharingCapabilities.CanShareExternally;
			}
			if (documentInfo.IsDocumentSharingSupported)
			{
				ISPShareableByLinkObject shareableByLinkObject = null;
				Role role = DocumentInformation.MapToRole(documentInfo.Securable.EffectiveBasePermissions);
				if (role == Role.Owner || documentInfo.MembersCanShare)
				{
					result |= UserSharingCapabilities.CanShareInternally;
					SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(documentInfo.MembersCanShare, delegate
					{
						if (documentInfo.IsShareByLinkSupported && documentInfo.ListItem != null)
						{
							shareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(documentInfo.ListItem);
							if (shareableByLinkObject != null)
							{
								if (shareableByLinkObject.CanGetSharingLink(false))
								{
									result |= UserSharingCapabilities.CanUseReadonlyLink;
								}
								if (shareableByLinkObject.CanManageSharingLink(false))
								{
									result |= UserSharingCapabilities.CanManageReadonlyLink;
								}
								if (shareableByLinkObject.CanGetSharingLink(true))
								{
									result |= UserSharingCapabilities.CanUseReadWriteLink;
								}
								if (shareableByLinkObject.CanManageSharingLink(true))
								{
									result |= UserSharingCapabilities.CanManageReadWriteLink;
								}
							}
						}
						if (documentInfo.Web.EnableCompanyWideSharingLinks && documentInfo.ListItem != null)
						{
							if (shareableByLinkObject == null)
							{
								shareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(documentInfo.ListItem);
							}
							if (shareableByLinkObject != null)
							{
								if (shareableByLinkObject.CanGetSharingLink(false, SPShareByLinkHelper.SharingType.Organization))
								{
									result |= UserSharingCapabilities.CanUseOrganizationReadonlyLink;
								}
								if (shareableByLinkObject.CanManageSharingLink(false, SPShareByLinkHelper.SharingType.Organization))
								{
									result |= UserSharingCapabilities.CanManageOrganizationReadonlyLink;
								}
								if (shareableByLinkObject.CanGetSharingLink(true, SPShareByLinkHelper.SharingType.Organization))
								{
									result |= UserSharingCapabilities.CanUseOrganizationReadWriteLink;
								}
								if (shareableByLinkObject.CanManageSharingLink(true, SPShareByLinkHelper.SharingType.Organization))
								{
									result |= UserSharingCapabilities.CanManageOrganizationReadWriteLink;
								}
							}
						}
						if (documentInfo.ListItem != null)
						{
							if (shareableByLinkObject == null)
							{
								shareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(documentInfo.ListItem);
							}
							if (shareableByLinkObject != null)
							{
								if (shareableByLinkObject.CanGetSharingLink(false, false, true, true))
								{
									result |= UserSharingCapabilities.CanUsePeopleSharingReadonlyLink;
								}
								if (shareableByLinkObject.CanManageSharingLink(false, false, true, true))
								{
									result |= UserSharingCapabilities.CanManagePeopleSharingReadonlyLink;
								}
								if (shareableByLinkObject.CanGetSharingLink(true, false, true, true))
								{
									result |= UserSharingCapabilities.CanUsePeopleSharingReadWriteLink;
								}
								if (shareableByLinkObject.CanManageSharingLink(true, false, true, true))
								{
									result |= UserSharingCapabilities.CanManagePeopleSharingReadWriteLink;
								}
							}
						}
					});
				}
			}
			return result;
		}

		// Token: 0x06013540 RID: 79168 RVA: 0x00769214 File Offset: 0x00767414
		internal static void GetCurrentUserSharingAbilites(SPListItem listItem, out SharingAbilities abilitiesMatrix, out UserSharingCapabilities usc)
		{
			abilitiesMatrix = null;
			usc = UserSharingCapabilities.None;
			abilitiesMatrix = SPSharingSettingsManager.GetSharingAbilites(listItem);
			if (abilitiesMatrix != null)
			{
				if (abilitiesMatrix.DirectSharingAbilities != null)
				{
					if (abilitiesMatrix.DirectSharingAbilities.CanAddInternalPrincipal != null && abilitiesMatrix.DirectSharingAbilities.CanAddInternalPrincipal.Enabled)
					{
						usc |= UserSharingCapabilities.CanShareInternally;
					}
					if (abilitiesMatrix.DirectSharingAbilities.CanAddExternalPrincipal != null && abilitiesMatrix.DirectSharingAbilities.CanAddExternalPrincipal.Enabled)
					{
						usc |= UserSharingCapabilities.CanShareExternally;
					}
				}
				if (abilitiesMatrix.AnonymousLinkAbilities != null)
				{
					if (abilitiesMatrix.AnonymousLinkAbilities.CanGetReadLink != null && abilitiesMatrix.AnonymousLinkAbilities.CanGetReadLink.Enabled)
					{
						usc |= UserSharingCapabilities.CanUseReadonlyLink;
					}
					if (abilitiesMatrix.AnonymousLinkAbilities.CanGetEditLink != null && abilitiesMatrix.AnonymousLinkAbilities.CanGetEditLink.Enabled)
					{
						usc |= UserSharingCapabilities.CanUseReadWriteLink;
					}
					if (abilitiesMatrix.AnonymousLinkAbilities.CanManageReadLink != null && abilitiesMatrix.AnonymousLinkAbilities.CanManageReadLink.Enabled)
					{
						usc |= UserSharingCapabilities.CanManageReadonlyLink;
					}
					if (abilitiesMatrix.AnonymousLinkAbilities.CanManageEditLink != null && abilitiesMatrix.AnonymousLinkAbilities.CanManageEditLink.Enabled)
					{
						usc |= UserSharingCapabilities.CanManageReadWriteLink;
					}
				}
				if (abilitiesMatrix.OrganizationLinkAbilities != null)
				{
					if (abilitiesMatrix.OrganizationLinkAbilities.CanGetReadLink != null && abilitiesMatrix.OrganizationLinkAbilities.CanGetReadLink.Enabled)
					{
						usc |= UserSharingCapabilities.CanUseOrganizationReadonlyLink;
					}
					if (abilitiesMatrix.OrganizationLinkAbilities.CanGetEditLink != null && abilitiesMatrix.OrganizationLinkAbilities.CanGetEditLink.Enabled)
					{
						usc |= UserSharingCapabilities.CanUseOrganizationReadWriteLink;
					}
					if (abilitiesMatrix.OrganizationLinkAbilities.CanManageReadLink != null && abilitiesMatrix.OrganizationLinkAbilities.CanManageReadLink.Enabled)
					{
						usc |= UserSharingCapabilities.CanManageOrganizationReadonlyLink;
					}
					if (abilitiesMatrix.OrganizationLinkAbilities.CanManageEditLink != null && abilitiesMatrix.OrganizationLinkAbilities.CanManageEditLink.Enabled)
					{
						usc |= UserSharingCapabilities.CanManageOrganizationReadWriteLink;
					}
				}
				if (abilitiesMatrix.PeopleSharingLinkAbilities != null)
				{
					if (abilitiesMatrix.PeopleSharingLinkAbilities.CanGetReadLink != null && abilitiesMatrix.PeopleSharingLinkAbilities.CanGetReadLink.Enabled)
					{
						usc |= UserSharingCapabilities.CanUsePeopleSharingReadonlyLink;
					}
					if (abilitiesMatrix.PeopleSharingLinkAbilities.CanGetEditLink != null && abilitiesMatrix.PeopleSharingLinkAbilities.CanGetEditLink.Enabled)
					{
						usc |= UserSharingCapabilities.CanUsePeopleSharingReadWriteLink;
					}
					if (abilitiesMatrix.PeopleSharingLinkAbilities.CanManageReadLink != null && abilitiesMatrix.PeopleSharingLinkAbilities.CanManageReadLink.Enabled)
					{
						usc |= UserSharingCapabilities.CanManagePeopleSharingReadonlyLink;
					}
					if (abilitiesMatrix.PeopleSharingLinkAbilities.CanManageEditLink != null && abilitiesMatrix.PeopleSharingLinkAbilities.CanManageEditLink.Enabled)
					{
						usc |= UserSharingCapabilities.CanManagePeopleSharingReadWriteLink;
					}
				}
			}
		}

		// Token: 0x06013541 RID: 79169 RVA: 0x007694A4 File Offset: 0x007676A4
		internal static bool CanShareSecurableObject(SPSecurableObject securableObject)
		{
			SPListItem splistItem = securableObject as SPListItem;
			if (splistItem != null && splistItem.FileSystemObjectType == SPFileSystemObjectType.Folder && !splistItem.ServerRedirected)
			{
				SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					SPSite site = splistItem.Web.Site;
					SPRoleDefinitionCollection roleDefinitions = site.RootWeb.RoleDefinitions;
					SPRoleDefinition byType = roleDefinitions.GetByType(SPRoleType.Guest);
					spbasePermissions = byType.BasePermissions;
				}
				if ((spbasePermissions & SPBasePermissions.ViewFormPages) != SPBasePermissions.ViewFormPages)
				{
					ULS.SendTraceTag(7094489U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPObjectSharingInformation.CanShareSecurableObject called. The folder cannot be shared as the flight is on, the folder is not server redirected and limited acess lockdown mode is on.");
					return false;
				}
			}
			return true;
		}

		// Token: 0x06013542 RID: 79170 RVA: 0x00769554 File Offset: 0x00767754
		internal static bool CanUnshareSecurableObject(SPSecurableObject securableObject)
		{
			SPListItem splistItem = securableObject as SPListItem;
			return splistItem != null && splistItem.FileSystemObjectType != SPFileSystemObjectType.Folder && splistItem.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
		}

		// Token: 0x06013543 RID: 79171 RVA: 0x0076958C File Offset: 0x0076778C
		internal static void GetUserInfoDetails(SPUser user, SPListItem userInfoListItem, out string fullName, out string pictureUrl, out string jobTitle, out string department, out string sipAddress, out bool isSiteAdmin, out bool isDomainGroup)
		{
			fullName = user.Name;
			pictureUrl = string.Empty;
			jobTitle = string.Empty;
			department = string.Empty;
			sipAddress = string.Empty;
			isSiteAdmin = false;
			isDomainGroup = user.Groups.User.IsDomainGroup;
			string text = string.Empty;
			if (userInfoListItem.Fields.ContainsField("Picture"))
			{
				text = (string)userInfoListItem["Picture"];
				if (!string.IsNullOrEmpty(text))
				{
					SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue(text);
					pictureUrl = spfieldUrlValue.Url;
				}
				if (string.IsNullOrEmpty(pictureUrl) || pictureUrl.EndsWith("person.gif", StringComparison.OrdinalIgnoreCase))
				{
					pictureUrl = string.Empty;
				}
			}
			if (userInfoListItem.Fields.ContainsField("JobTitle"))
			{
				jobTitle = (string)userInfoListItem["JobTitle"];
			}
			if (userInfoListItem.Fields.ContainsField("Department"))
			{
				department = (string)userInfoListItem["Department"];
			}
			if (userInfoListItem.Fields.ContainsField("SipAddress"))
			{
				sipAddress = (string)userInfoListItem["SipAddress"];
			}
			if (userInfoListItem.Fields.ContainsField("IsSiteAdmin"))
			{
				isSiteAdmin = (bool)userInfoListItem["IsSiteAdmin"];
			}
		}

		// Token: 0x06013544 RID: 79172 RVA: 0x007696CC File Offset: 0x007678CC
		private static void UpdateUserInfoDetails(List<SPObjectSharingInformationUser> users, SPList userInfoList)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\"/></OrderBy><Where><In><FieldRef Name=\"ID\"/><Values>");
			foreach (SPObjectSharingInformationUser spobjectSharingInformationUser in users)
			{
				stringBuilder.Append("<Value Type=\"Counter\">");
				stringBuilder.Append(spobjectSharingInformationUser.ID.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append("</Value>");
			}
			stringBuilder.Append("</Values></In></Where>");
			SPListItemCollection items = userInfoList.GetItems(new SPQuery
			{
				Query = stringBuilder.ToString(),
				ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"JobTitle\"/><FieldRef Name=\"Picture\"/><FieldRef Name=\"Department\"/><FieldRef Name=\"SipAddress\"/><FieldRef Name=\"IsSiteAdmin\"/>",
				ViewFieldsOnly = true,
				RowLimit = 100U
			});
			foreach (SPObjectSharingInformationUser spobjectSharingInformationUser2 in users)
			{
				if (spobjectSharingInformationUser2.User != null)
				{
					SPListItem itemById = items.GetItemById(spobjectSharingInformationUser2.ID);
					string text;
					string text2;
					string text3;
					string text4;
					string text5;
					bool flag;
					bool flag2;
					SPObjectSharingInformation.GetUserInfoDetails(spobjectSharingInformationUser2.User, itemById, out text, out text2, out text3, out text4, out text5, out flag, out flag2);
					spobjectSharingInformationUser2.Picture = text2;
					spobjectSharingInformationUser2.JobTitle = text3;
					spobjectSharingInformationUser2.Department = text4;
					spobjectSharingInformationUser2.SipAddress = text5;
					spobjectSharingInformationUser2.IsSiteAdmin = flag;
					spobjectSharingInformationUser2.IsDomainGroup = flag2;
					spobjectSharingInformationUser2.IsExternalUser = spobjectSharingInformationUser2.User.IsShareByEmailGuestUser;
				}
			}
		}

		// Token: 0x06013545 RID: 79173 RVA: 0x00769854 File Offset: 0x00767A54
		private static List<SPObjectSharingInformationUser> GetSharingInformationUsers(SPWeb web, AccessInformation accessInformation, bool excludeCurrentUser, bool excludeSiteAdmin)
		{
			Hashtable hashtable = new Hashtable();
			List<SPObjectSharingInformationUser> list = new List<SPObjectSharingInformationUser>();
			SPUser currentUser = web.CurrentUser;
			if (currentUser == null)
			{
				if (web.Site.ReadOnly)
				{
					ULS.SendTraceTag(7094490U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPObjectSharingInformation::GetSharingInformationUsers: web.CurrentUser is null because the site is readonly. Not adding the site administrators to the user collection.");
				}
				else
				{
					ULS.SendTraceTag(7094491U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPObjectSharingInformation::GetSharingInformationUsers: web.CurrentUser is null. Not adding the site administrators to the user collection.");
				}
			}
			else if (!excludeSiteAdmin && currentUser.IsSiteAuditor)
			{
				SPUserCollection siteAdministrators = web.SiteAdministrators;
				foreach (object obj in siteAdministrators)
				{
					SPUser spuser = (SPUser)obj;
					SPObjectSharingInformationUser spobjectSharingInformationUser = new SPObjectSharingInformationUser(spuser);
					if (!hashtable.Contains(spobjectSharingInformationUser.ID) && (!excludeCurrentUser || spobjectSharingInformationUser.ID != currentUser.ID))
					{
						hashtable.Add(spobjectSharingInformationUser.ID, spobjectSharingInformationUser);
						list.Add(spobjectSharingInformationUser);
					}
				}
			}
			foreach (SPObjectSharingInformationUser spobjectSharingInformationUser2 in accessInformation.Users)
			{
				if (!hashtable.Contains(spobjectSharingInformationUser2.ID))
				{
					hashtable.Add(spobjectSharingInformationUser2.ID, spobjectSharingInformationUser2);
					list.Add(spobjectSharingInformationUser2);
				}
			}
			ULS.SendTraceTag(18706586U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPObjectSharingInformation::GetSharingInformationUsers: Returning {0} List of Users shared with", new object[] { list.Count });
			return list;
		}

		// Token: 0x06013546 RID: 79174 RVA: 0x00769A00 File Offset: 0x00767C00
		internal static string GetDirectUrl(SPSecurableObject securable, bool bEncode)
		{
			SPListItem splistItem = (SPListItem)securable;
			if (splistItem != null)
			{
				return SPObjectSharingInformation.GetDirectUrl(splistItem, bEncode);
			}
			string text = string.Empty;
			SPWeb spweb = (SPWeb)securable;
			if (spweb != null)
			{
				text = SPUtility.GetFullUrl(spweb.Site, spweb.ServerRelativeUrl);
			}
			else
			{
				SPList splist = (SPList)securable;
				if (splist != null)
				{
					text = SPUtility.GetFullUrl(spweb.Site, splist.DefaultViewUrl);
				}
			}
			if (bEncode)
			{
				text = SPHttpUtility.UrlPathEncodeEx(text, true);
			}
			return text;
		}

		// Token: 0x06013547 RID: 79175 RVA: 0x00769A6C File Offset: 0x00767C6C
		internal static string GetDirectUrl(SPListItem item, bool bEncode)
		{
			string text = null;
			if (item.ParentList.BaseType != SPBaseType.DocumentLibrary && item.FileSystemObjectType != SPFileSystemObjectType.Folder)
			{
				text = SPUtility.GetFullUrl(item.Web.Site, SPObjectSharingInformation.GetDispFormUrl(item));
			}
			else if (!SPKillSwitch.IsActivated(SPObjectSharingInformation.OnenoteDotComOuterFrameKillSwitch, "5/10/2017", "use Onenote.com outer frame KillSwitch") && item.ProgId == "OneNote.Notebook" && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OneNoteDotComOuterFrame))
			{
				text = SPUtility.GetOneNoteDotComOuterFrame(item.Web, item.UniqueId, false);
			}
			else
			{
				Uri linkingUri = item.LinkingUri;
				if (linkingUri != null)
				{
					if (SPKillSwitch.IsActivated(SPObjectSharingInformation.EncodeLinkUriKillSwitch, "8/24/2018", "Decode/Encode LinkUri"))
					{
						text = linkingUri.ToString();
					}
					else
					{
						text = SPHttpUtility.UrlPathDecode(linkingUri.AbsoluteUri, true);
					}
				}
				if (string.IsNullOrEmpty(text) && SPSharingUtility.ShouldUseDownloadUrl(item))
				{
					text = item.DownloadUrl.ToString();
				}
				else
				{
					if (string.IsNullOrEmpty(text))
					{
						string decodedUrl = item.Web.GetServerRelativePathFromPath(item.Path).DecodedUrl;
						text = string.Empty;
						if (decodedUrl != null)
						{
							text = SPUtility.GetFullUrl(item.Web.Site, decodedUrl);
						}
					}
					Uri uri;
					if (Uri.TryCreate(text, UriKind.Absolute, out uri))
					{
						Uri uri2 = new Uri(SPHttpUtility.UrlPathEncode(text, false));
						Uri uri3 = UrlConvertHelper.ConvertSharingLinkUrlFormat(uri2, item);
						text = SPHttpUtility.UrlPathDecode(uri3.AbsoluteUri, true);
					}
				}
			}
			if (bEncode)
			{
				text = SPHttpUtility.UrlPathEncodeEx(text, true, true);
			}
			return text;
		}

		// Token: 0x06013548 RID: 79176 RVA: 0x00769BCC File Offset: 0x00767DCC
		private static string GetDispFormUrl(SPListItem item)
		{
			if (item != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(item.ParentList.DefaultDisplayFormUrl);
				stringBuilder.Append("?ID=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(item.ID.ToString(CultureInfo.InvariantCulture)));
				if (!SPKillSwitch.IsActivated(SPObjectSharingInformation.ForceModernFormUrlWhenPowerAppsEnabled, "08/31/2017", "Append param to list form URL to force modern rendering when PowerApps is enabled") && SPFormsSettings.HasPowerAppsFormActivated(item.ParentList))
				{
					stringBuilder.Append("&");
					stringBuilder.Append("pa");
					stringBuilder.Append("=1");
				}
				return stringBuilder.ToString();
			}
			return null;
		}

		// Token: 0x0400C9C8 RID: 51656
		private static Guid s_guidDocIdFeatureGuid = new Guid("{B50E3104-6812-424f-A011-CC90E6327318}");

		// Token: 0x0400C9C9 RID: 51657
		private static readonly Guid OnenoteDotComOuterFrameKillSwitch = new Guid("F35BDDA3-3144-46FD-8BC1-08D579AAC986");

		// Token: 0x0400C9CA RID: 51658
		private static readonly Guid EncodeLinkUriKillSwitch = new Guid("E469FB76-AACF-466E-90F8-B52AB902A6DA");

		// Token: 0x0400C9CB RID: 51659
		private static readonly Guid ForceModernFormUrlWhenPowerAppsEnabled = new Guid("80910952-7223-4e68-8391-dbebd173aa39");
	}
}
