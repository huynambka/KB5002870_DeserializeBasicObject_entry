using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "E7DAE9F6-8CA5-4286-92C8-61941D774C44", Name = "ObjectSharingInformation")]
public class SPObjectSharingInformation
{
	private static Guid s_guidDocIdFeatureGuid = new Guid("{B50E3104-6812-424f-A011-CC90E6327318}");

	private static readonly Guid OnenoteDotComOuterFrameKillSwitch = new Guid("F35BDDA3-3144-46FD-8BC1-08D579AAC986");

	private static readonly Guid EncodeLinkUriKillSwitch = new Guid("E469FB76-AACF-466E-90F8-B52AB902A6DA");

	private static readonly Guid ForceModernFormUrlWhenPowerAppsEnabled = new Guid("80910952-7223-4e68-8391-dbebd173aa39");

	private List<SPObjectSharingInformationUser> SharedWithUsers { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal SPObjectSharingInformationUserCollection SharedWithUsersCollection { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsSharedWithCurrentUser { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsSharedWithMany { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsSharedWithSecurityGroup { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsSharedWithGuest { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool CanManagePermissions { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string AnonymousEditLink { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string AnonymousViewLink { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool HasPendingAccessRequests { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public string PendingAccessRequestsLink { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool CanBeShared { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal IEnumerable<SharingLinkInfo> SharingLinks { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool CanBeUnshared { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsFolder { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public ulong TotalFileCount { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool HasPermissionLevels { get; private set; }

	[ClientCallable]
	public List<SPObjectSharingInformationUser> GetSharedWithUsers()
	{
		return SharedWithUsers;
	}

	[ClientCallable]
	public static SPObjectSharingInformation GetListItemSharingInformation(Guid listID, int itemID, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests)
	{
		SPObjectSharingInformation result = null;
		SPListItem sPListItem = null;
		SPList byId = SPContext.Current.Web.Lists.GetById(listID);
		if (byId != null)
		{
			sPListItem = byId.GetItemById(itemID);
		}
		if (sPListItem != null)
		{
			result = GetObjectSharingInformation(sPListItem, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, retrievePermissionLevels: false);
		}
		return result;
	}

	[ClientCallable]
	public static SPObjectSharingInformation GetWebSharingInformation(bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests)
	{
		return GetObjectSharingInformation(SPContext.Current.Web, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, retrievePermissionLevels: false);
	}

	[ClientCallableMethod(RESTfulExtensionMethod = true)]
	public static SPObjectSharingInformation GetObjectSharingInformation(SPSecurableObject securableObject, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests, bool retrievePermissionLevels)
	{
		return GetObjectSharingInformation2(securableObject, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, retrievePermissionLevels, forceRetrievePermissionLevels: false);
	}

	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use GetObjectSharingInformation with SPSecurableObject override", ID = "bea64922-a5b2-42b6-822f-f2e27eea2662")]
	internal static SPObjectSharingInformation GetObjectSharingInformationByUrl(string objectUrl, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests, bool retrievePermissionLevels)
	{
		return UnsafeGetObjectSharingInformationByUrl(objectUrl, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, retrievePermissionLevels, bypassNoScriptCheck: false);
	}

	[PoundPercentUnsafe(Message = "Use GetObjectSharingInformation2", ID = "f7ab1bb6-f2cd-417b-b607-d8d84af1593d")]
	internal static SPObjectSharingInformation UnsafeGetObjectSharingInformationByUrl(string objectUrl, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests, bool retrievePermissionLevels, bool bypassNoScriptCheck)
	{
		SharingInput sharingInput = SharingInput.UnsafeGetObjectSharingInput(objectUrl, bypassNoScriptCheck);
		SPContext.Current.RegisterForDisposal(sharingInput);
		return GetObjectSharingInformation2(sharingInput.Securable, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, retrievePermissionLevels, forceRetrievePermissionLevels: false);
	}

	[ClientCallable]
	public static SPObjectSharingInformation GetObjectSharingInformation2(SPSecurableObject securableObject, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests, bool retrievePermissionLevels, bool forceRetrievePermissionLevels)
	{
		return GetObjectSharingInformationInternal(securableObject, excludeCurrentUser, excludeSiteAdmin, excludeSecurityGroups, retrieveAnonymousLinks, retrieveUserInfoDetails, checkForAccessRequests, retrievePermissionLevels, forceRetrievePermissionLevels);
	}

	internal static SPObjectSharingInformation GetObjectSharingInformationInternal(SPSecurableObject securableObject, bool excludeCurrentUser, bool excludeSiteAdmin, bool excludeSecurityGroups, bool retrieveAnonymousLinks, bool retrieveUserInfoDetails, bool checkForAccessRequests, bool retrievePermissionLevels, bool forceRetrievePermissionLevels, bool updateSharedWithColumn = true)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPObjectSharingInformation.GetObjectSharingInformation", TaggingUtilities.ReserveTag(18121549u), TaggingUtilities.ReserveTag(18121550u), TaggingUtilities.ReserveTag(18121551u));
		try
		{
			SPListItem listItem = securableObject as SPListItem;
			bool membersCanShare = false;
			bool isFolder = false;
			ulong result = 0uL;
			bool flag = listItem != null && listItem.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
			if (listItem != null && !flag && listItem.Web.MembersCanShare)
			{
				ULS.SendTraceTag(18706580u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation::GetObjectSharingInformationInternal: MembersCanShare is turned ON: {0} for site {1}.", listItem.Web.MembersCanShare, listItem.Web.ID);
				SPStandardRoleInformation standardRoleDefinitions;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					ULS.SendTraceTag(18471054u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPObjectSharingInformation::GetObjectSharingInformation(): Using FullMask to get standard roles.");
					standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(listItem.Web);
				}
				membersCanShare = SPMembersCanShareUtility.CheckSharingPermission(standardRoleDefinitions, listItem.Web.CurrentUser, listItem);
				ULS.SendTraceTag(18471055u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation::GetObjectSharingInformationInternal: returning membersCanShare as {0} for document {1} and user {2}.", membersCanShare, listItem.ID, listItem.Web.CurrentUser);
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
				if (securableObject is SPList sPList)
				{
					web = sPList.ParentWeb;
				}
				else if (listItem != null)
				{
					if (SPFileSystemObjectType.Folder == listItem.FileSystemObjectType)
					{
						isFolder = true;
						try
						{
							string progId = listItem.ProgId;
							if (progId != null && progId.Equals("OneNote.Notebook", StringComparison.OrdinalIgnoreCase))
							{
								isFolder = false;
							}
							else
							{
								string text = (string)listItem["SMTotalFileCount"];
								if (!string.IsNullOrEmpty(text) && !ulong.TryParse(text, out result))
								{
									ULS.SendTraceTag(17908869u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation.GetObjectSharingInformationInternal fail to parse {0}", text);
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendExceptionTag(18356124u, ULSCat.msoulscat_WSS_DocumentSharing, ex, "SPObjectSharingInformation.GetObjectSharingInformationInternal getting SMTotalFileCount throws exception.");
						}
					}
					web = listItem.Web;
					SPList parentList = listItem.ParentList;
					if (retrievePermissionLevels && flag)
					{
						if (SPDocumentSharingManager.IsDocumentSharingEnabled(parentList))
						{
							accessInformationOptions |= AccessInformationOptions.RetrievePermissionLevels;
						}
						else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TeamSiteSharedWithDialogManagePermission))
						{
							accessInformationOptions |= AccessInformationOptions.RetrievePermissionLevels | AccessInformationOptions.RetrievePermissionLevelsForTeamSite;
						}
					}
					else if (forceRetrievePermissionLevels && (flag || membersCanShare))
					{
						accessInformationOptions |= AccessInformationOptions.RetrievePermissionLevels;
					}
				}
			}
			if (web == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18121552u), "Unable to get a web from the given securable object");
				throw new InvalidOperationException();
			}
			AccessInformation accessInformation = AccessInformation.ParseFromSecurableObject(securableObject, web, accessInformationOptions);
			SPObjectSharingInformation objectSharingInformation = new SPObjectSharingInformation();
			List<SPObjectSharingInformationUser> users = new List<SPObjectSharingInformationUser>();
			SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(membersCanShare, delegate
			{
				ULS.SendTraceTag(18706581u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation::GetObjectSharingInformationInternal: Current Identity is allowed to share:{0}. Trying to get list of users to share with.", membersCanShare.ToString());
				users = GetSharingInformationUsers(web, accessInformation, excludeCurrentUser, excludeSiteAdmin);
			});
			if (retrieveUserInfoDetails && users.Count > 0)
			{
				try
				{
					SPList sPList2 = null;
					if (web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
					{
						sPList2 = web.SiteUserInfoList;
					}
					if (sPList2 != null)
					{
						ULS.SendTraceTag(18706582u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPObjectSharingInformation::GetObjectSharingInformationInternal: Attempting to update all user info details");
						UpdateUserInfoDetails(users, sPList2);
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(7094478u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPObjectSharingInformation.GetObjectSharingInformation failed to retrieve user info details: {0}", ex2);
				}
			}
			bool showCompanyWideLinks = true;
			bool flag2 = true;
			if (SPWeb.IsOfficeClient2016Request())
			{
				SharingLinkKind defaultLinkKind = SPSharingSettingsManager.GetDefaultLinkKind(web, securableObject);
				switch (defaultLinkKind)
				{
				case SharingLinkKind.Direct:
					showCompanyWideLinks = false;
					flag2 = false;
					break;
				case SharingLinkKind.OrganizationView:
				case SharingLinkKind.OrganizationEdit:
					flag2 = false;
					break;
				}
				ULS.SendTraceTag(25215641u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation::GetObjectSharingInformationInternal: Applying DefaultLinkType tenant policy {0} in request via Office 2016 client for document {1}.", defaultLinkKind.ToString(), (listItem != null) ? listItem.UniqueId : Guid.Empty);
			}
			List<SharingLinkInfo> objectSharingLinks = new List<SharingLinkInfo>();
			bool companyWideSharingLinksEnabled = web.EnableCompanyWideSharingLinks;
			SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(membersCanShare, delegate
			{
				ULS.SendTraceTag(18706583u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation::GetObjectSharingInformationInternal: Current Identity is allowed to share:{0}. Trying to get correct item url", membersCanShare.ToString());
				string text2 = null;
				if (listItem != null)
				{
					text2 = GetDirectUrl(listItem, bEncode: true);
					if (!string.IsNullOrEmpty(text2))
					{
						objectSharingLinks.Add(new SharingLinkInfo(SharingLinkKind.Direct)
						{
							ExpirationDateTime = null,
							Url = text2,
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
					ULS.SendTraceTag(18706584u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation::GetObjectSharingInformationInternal: Trying to generate Company wide Sharing Link.");
					SharingLinkInfo sharingLinkInfo = null;
					SharingLinkInfo sharingLinkInfo2 = null;
					if (showCompanyWideLinks)
					{
						bool flag3 = false;
						try
						{
							text2 = SPSharingByLinkHelper.GetSharingLink(securableObject, flag3, accessInformation.ElevatedRoleAssignments, SPShareByLinkHelper.SharingType.Organization, out sharingLinkInfo);
						}
						catch (Exception ex5)
						{
							ULS.SendTraceTag(25215642u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPObjectSharingInformation.GetObjectSharingInformation failed to retrieve Internal {0} link: {1}", flag3 ? "edit" : "view", ex5);
						}
						flag3 = true;
						try
						{
							text2 = SPSharingByLinkHelper.GetSharingLink(securableObject, flag3, accessInformation.ElevatedRoleAssignments, SPShareByLinkHelper.SharingType.Organization, out sharingLinkInfo2);
						}
						catch (Exception ex6)
						{
							ULS.SendTraceTag(8201743u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPObjectSharingInformation.GetObjectSharingInformation failed to retrieve Internal {0} link: {1}", flag3 ? "edit" : "view", ex6);
						}
					}
					if (sharingLinkInfo != null)
					{
						objectSharingLinks.Add(sharingLinkInfo);
					}
					else
					{
						objectSharingLinks.Add(new SharingLinkInfo(SharingLinkKind.OrganizationView)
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
					}
					else
					{
						objectSharingLinks.Add(new SharingLinkInfo(SharingLinkKind.OrganizationEdit)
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
				}
			});
			SharingLinkInfo anonymousEditLinkInfo = null;
			SharingLinkInfo anonymousViewLinkInfo = null;
			string anonymousEditLinkUrl = string.Empty;
			string anonymousViewLinkUrl = string.Empty;
			if ((flag || membersCanShare) && retrieveAnonymousLinks && flag2 && accessInformation.IsSharedWithGuest && listItem != null)
			{
				SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(membersCanShare, delegate
				{
					ULS.SendTraceTag(18706585u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPObjectSharingInformation::GetObjectSharingInformationInternal: Trying to generate Company wide Sharing Link.");
					bool flag3 = false;
					try
					{
						anonymousViewLinkUrl = SPSharingByLinkHelper.GetSharingLink(securableObject, flag3, accessInformation.ElevatedRoleAssignments, SPShareByLinkHelper.SharingType.Default, out anonymousViewLinkInfo);
					}
					catch (Exception ex5)
					{
						ULS.SendTraceTag(25215642u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPObjectSharingInformation.GetObjectSharingInformation failed to retrieve Internal {0} link: {1}", flag3 ? "edit" : "view", ex5);
					}
					flag3 = true;
					try
					{
						anonymousEditLinkUrl = SPSharingByLinkHelper.GetSharingLink(securableObject, flag3, accessInformation.ElevatedRoleAssignments, SPShareByLinkHelper.SharingType.Default, out anonymousEditLinkInfo);
					}
					catch (Exception ex6)
					{
						ULS.SendTraceTag(8201743u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPObjectSharingInformation.GetObjectSharingInformation failed to retrieve Internal {0} link: {1}", flag3 ? "edit" : "view", ex6);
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
					objectSharingLinks.Add(new SharingLinkInfo(SharingLinkKind.AnonymousView)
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
					objectSharingLinks.Add(new SharingLinkInfo(SharingLinkKind.AnonymousEdit)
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
			bool hasPendingAccessRequests = false;
			string pendingAccessRequestsLink = string.Empty;
			if (checkForAccessRequests)
			{
				try
				{
					SPWeb firstUniqueAncestorWeb = web.FirstUniqueAncestorWeb;
					WebAccessRequestsPromptStatus webAccessRequestsPromptStatus = SPAccessRequestsUtility.GetWebAccessRequestsPromptStatus(firstUniqueAncestorWeb);
					if (webAccessRequestsPromptStatus.ShouldPromptUserForPendingAccessRequests)
					{
						hasPendingAccessRequests = true;
						pendingAccessRequestsLink = SPAccessRequestsUtility.GetUrlToPendingRequestsPage(firstUniqueAncestorWeb, SPAccessRequestsUtility.RequestsPageType.PendingRequestsAndInvitations);
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(7094481u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPObjectSharingInformation.GetObjectSharingInformation failed to retrieve pending access requests: {0}" + ex3);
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
			objectSharingInformation.HasPendingAccessRequests = hasPendingAccessRequests;
			objectSharingInformation.PendingAccessRequestsLink = pendingAccessRequestsLink;
			objectSharingInformation.HasPermissionLevels = accessInformation.HasPermissionLevels;
			objectSharingInformation.CanBeShared = CanShareSecurableObject(securableObject);
			objectSharingInformation.CanBeUnshared = CanUnshareSecurableObject(securableObject);
			objectSharingInformation.IsFolder = isFolder;
			objectSharingInformation.TotalFileCount = result;
			sPReliabilityMonitor.Success();
			return objectSharingInformation;
		}
		catch (Exception ex4)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex4);
			throw;
		}
	}

	[ClientCallable]
	[PoundPercentUnsafe(Message = "", AlternateNotImplemented = true, ID = "b2b8b136-d6f3-4daf-9254-713526055772")]
	public static UserSharingCapabilities CanCurrentUserShare(string docId)
	{
		UserSharingCapabilities userSharingCapabilities = UserSharingCapabilities.None;
		if (SPContext.Current != null)
		{
			return CanCurrentUserShareDocument(docId);
		}
		ULS.SendTraceTag(7094482u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPObjectSharingInformation.CanCurrentUserShare called when the SPContext.Current is null.");
		throw new NotSupportedException();
	}

	[ClientCallable]
	[PoundPercentUnsafe(Message = "", AlternateNotImplemented = true, ID = "2aa444dc-db91-4d20-82e4-6e7f3838d9f7")]
	internal static UserSharingCapabilities CanCurrentUserShareRemote(string docId)
	{
		UserSharingCapabilities result = UserSharingCapabilities.None;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPObjectSharingInformation.CanCurrentUserShareRemote", TaggingUtilities.ReserveTag(7094483u), TaggingUtilities.ReserveTag(7094484u), TaggingUtilities.ReserveTag(7094485u)))
		{
			if (SPContext.Current == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7094488u), "SPObjectSharingInformation.CanCurrentUserShareRemote error: SPContext.Current is null");
				throw new InvalidOperationException();
			}
			try
			{
				if (SPUtility.CheckSPMountPointSecurity(bThrow: true))
				{
					result = CanCurrentUserShareDocument(docId, useContext: false);
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7094486u), ex);
				throw;
			}
		}
		return result;
	}

	[PoundPercentUnsafe(Message = "Use CanCurrentUserShareDocument(DocumentInformation)", ID = "b325caf4-13f0-4a0d-9c08-b49d2e69abd0")]
	internal static UserSharingCapabilities CanCurrentUserShareDocument(string docId)
	{
		return CanCurrentUserShareDocument(docId, useContext: true);
	}

	[PoundPercentUnsafe(Message = "Use CanCurrentUserShareDocument(DocumentInformation)", ID = "4d661a23-b508-4f49-8fe0-5932f066f67a")]
	internal static UserSharingCapabilities CanCurrentUserShareDocument(string docId, bool useContext)
	{
		using DocumentInformation documentInfo = new DocumentInformation(docId, useContext);
		return CanCurrentUserShareDocument(documentInfo);
	}

	internal static UserSharingCapabilities CanCurrentUserShareDocument(SPListItem listItem)
	{
		using DocumentInformation documentInfo = new DocumentInformation(listItem);
		return CanCurrentUserShareDocument(documentInfo);
	}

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
							if (shareableByLinkObject.CanGetSharingLink(isReadWrite: false))
							{
								result |= UserSharingCapabilities.CanUseReadonlyLink;
							}
							if (shareableByLinkObject.CanManageSharingLink(isReadWrite: false))
							{
								result |= UserSharingCapabilities.CanManageReadonlyLink;
							}
							if (shareableByLinkObject.CanGetSharingLink(isReadWrite: true))
							{
								result |= UserSharingCapabilities.CanUseReadWriteLink;
							}
							if (shareableByLinkObject.CanManageSharingLink(isReadWrite: true))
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
							if (shareableByLinkObject.CanGetSharingLink(isReadWrite: false, SPShareByLinkHelper.SharingType.Organization))
							{
								result |= UserSharingCapabilities.CanUseOrganizationReadonlyLink;
							}
							if (shareableByLinkObject.CanManageSharingLink(isReadWrite: false, SPShareByLinkHelper.SharingType.Organization))
							{
								result |= UserSharingCapabilities.CanManageOrganizationReadonlyLink;
							}
							if (shareableByLinkObject.CanGetSharingLink(isReadWrite: true, SPShareByLinkHelper.SharingType.Organization))
							{
								result |= UserSharingCapabilities.CanUseOrganizationReadWriteLink;
							}
							if (shareableByLinkObject.CanManageSharingLink(isReadWrite: true, SPShareByLinkHelper.SharingType.Organization))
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
							if (shareableByLinkObject.CanGetSharingLink(allowEditing: false, allowAnonymousAccess: false, allowExternalUserAccess: true, peopleSharingLink: true))
							{
								result |= UserSharingCapabilities.CanUsePeopleSharingReadonlyLink;
							}
							if (shareableByLinkObject.CanManageSharingLink(allowEditing: false, allowAnonymousAccess: false, allowExternalUserAccess: true, peopleSharingLink: true))
							{
								result |= UserSharingCapabilities.CanManagePeopleSharingReadonlyLink;
							}
							if (shareableByLinkObject.CanGetSharingLink(allowEditing: true, allowAnonymousAccess: false, allowExternalUserAccess: true, peopleSharingLink: true))
							{
								result |= UserSharingCapabilities.CanUsePeopleSharingReadWriteLink;
							}
							if (shareableByLinkObject.CanManageSharingLink(allowEditing: true, allowAnonymousAccess: false, allowExternalUserAccess: true, peopleSharingLink: true))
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

	internal static void GetCurrentUserSharingAbilites(SPListItem listItem, out SharingAbilities abilitiesMatrix, out UserSharingCapabilities usc)
	{
		abilitiesMatrix = null;
		usc = UserSharingCapabilities.None;
		abilitiesMatrix = SPSharingSettingsManager.GetSharingAbilites(listItem);
		if (abilitiesMatrix == null)
		{
			return;
		}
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

	internal static bool CanShareSecurableObject(SPSecurableObject securableObject)
	{
		if (securableObject is SPListItem { FileSystemObjectType: SPFileSystemObjectType.Folder, ServerRedirected: false } sPListItem)
		{
			SPBasePermissions sPBasePermissions = SPBasePermissions.EmptyMask;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				SPSite site = sPListItem.Web.Site;
				SPRoleDefinitionCollection roleDefinitions = site.RootWeb.RoleDefinitions;
				SPRoleDefinition byType = roleDefinitions.GetByType(SPRoleType.Guest);
				sPBasePermissions = byType.BasePermissions;
			}
			if ((sPBasePermissions & SPBasePermissions.ViewFormPages) != SPBasePermissions.ViewFormPages)
			{
				ULS.SendTraceTag(7094489u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPObjectSharingInformation.CanShareSecurableObject called. The folder cannot be shared as the flight is on, the folder is not server redirected and limited acess lockdown mode is on.");
				return false;
			}
		}
		return true;
	}

	internal static bool CanUnshareSecurableObject(SPSecurableObject securableObject)
	{
		if (!(securableObject is SPListItem sPListItem))
		{
			return false;
		}
		if (sPListItem.FileSystemObjectType == SPFileSystemObjectType.Folder)
		{
			return false;
		}
		if (!sPListItem.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
		{
			return false;
		}
		return true;
	}

	internal static void GetUserInfoDetails(SPUser user, SPListItem userInfoListItem, out string fullName, out string pictureUrl, out string jobTitle, out string department, out string sipAddress, out bool isSiteAdmin, out bool isDomainGroup)
	{
		fullName = user.Name;
		pictureUrl = string.Empty;
		jobTitle = string.Empty;
		department = string.Empty;
		sipAddress = string.Empty;
		isSiteAdmin = false;
		isDomainGroup = user.Groups.User.IsDomainGroup;
		string empty = string.Empty;
		if (userInfoListItem.Fields.ContainsField("Picture"))
		{
			empty = (string)userInfoListItem["Picture"];
			if (!string.IsNullOrEmpty(empty))
			{
				SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue(empty);
				pictureUrl = sPFieldUrlValue.Url;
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

	private static void UpdateUserInfoDetails(List<SPObjectSharingInformationUser> users, SPList userInfoList)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\"/></OrderBy><Where><In><FieldRef Name=\"ID\"/><Values>");
		foreach (SPObjectSharingInformationUser user in users)
		{
			stringBuilder.Append("<Value Type=\"Counter\">");
			stringBuilder.Append(user.ID.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append("</Value>");
		}
		stringBuilder.Append("</Values></In></Where>");
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = stringBuilder.ToString();
		sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"JobTitle\"/><FieldRef Name=\"Picture\"/><FieldRef Name=\"Department\"/><FieldRef Name=\"SipAddress\"/><FieldRef Name=\"IsSiteAdmin\"/>";
		sPQuery.ViewFieldsOnly = true;
		sPQuery.RowLimit = 100u;
		SPListItemCollection items = userInfoList.GetItems(sPQuery);
		foreach (SPObjectSharingInformationUser user2 in users)
		{
			if (user2.User != null)
			{
				SPListItem itemById = items.GetItemById(user2.ID);
				GetUserInfoDetails(user2.User, itemById, out var _, out var pictureUrl, out var jobTitle, out var department, out var sipAddress, out var isSiteAdmin, out var isDomainGroup);
				user2.Picture = pictureUrl;
				user2.JobTitle = jobTitle;
				user2.Department = department;
				user2.SipAddress = sipAddress;
				user2.IsSiteAdmin = isSiteAdmin;
				user2.IsDomainGroup = isDomainGroup;
				user2.IsExternalUser = user2.User.IsShareByEmailGuestUser;
			}
		}
	}

	private static List<SPObjectSharingInformationUser> GetSharingInformationUsers(SPWeb web, AccessInformation accessInformation, bool excludeCurrentUser, bool excludeSiteAdmin)
	{
		Hashtable hashtable = new Hashtable();
		List<SPObjectSharingInformationUser> list = new List<SPObjectSharingInformationUser>();
		SPUser currentUser = web.CurrentUser;
		if (currentUser == null)
		{
			if (web.Site.ReadOnly)
			{
				ULS.SendTraceTag(7094490u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPObjectSharingInformation::GetSharingInformationUsers: web.CurrentUser is null because the site is readonly. Not adding the site administrators to the user collection.");
			}
			else
			{
				ULS.SendTraceTag(7094491u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPObjectSharingInformation::GetSharingInformationUsers: web.CurrentUser is null. Not adding the site administrators to the user collection.");
			}
		}
		else if (!excludeSiteAdmin && currentUser.IsSiteAuditor)
		{
			SPUserCollection siteAdministrators = web.SiteAdministrators;
			foreach (SPUser item in siteAdministrators)
			{
				SPObjectSharingInformationUser sPObjectSharingInformationUser = new SPObjectSharingInformationUser(item);
				if (!hashtable.Contains(sPObjectSharingInformationUser.ID) && (!excludeCurrentUser || sPObjectSharingInformationUser.ID != currentUser.ID))
				{
					hashtable.Add(sPObjectSharingInformationUser.ID, sPObjectSharingInformationUser);
					list.Add(sPObjectSharingInformationUser);
				}
			}
		}
		foreach (SPObjectSharingInformationUser user in accessInformation.Users)
		{
			if (!hashtable.Contains(user.ID))
			{
				hashtable.Add(user.ID, user);
				list.Add(user);
			}
		}
		ULS.SendTraceTag(18706586u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPObjectSharingInformation::GetSharingInformationUsers: Returning {0} List of Users shared with", list.Count);
		return list;
	}

	internal static string GetDirectUrl(SPSecurableObject securable, bool bEncode)
	{
		SPListItem sPListItem = (SPListItem)securable;
		if (sPListItem != null)
		{
			return GetDirectUrl(sPListItem, bEncode);
		}
		string text = string.Empty;
		SPWeb sPWeb = (SPWeb)securable;
		if (sPWeb != null)
		{
			text = SPUtility.GetFullUrl(sPWeb.Site, sPWeb.ServerRelativeUrl);
		}
		else
		{
			SPList sPList = (SPList)securable;
			if (sPList != null)
			{
				text = SPUtility.GetFullUrl(sPWeb.Site, sPList.DefaultViewUrl);
			}
		}
		if (bEncode)
		{
			text = SPHttpUtility.UrlPathEncodeEx(text, allowHashParameter: true);
		}
		return text;
	}

	internal static string GetDirectUrl(SPListItem item, bool bEncode)
	{
		string text = null;
		if (item.ParentList.BaseType != SPBaseType.DocumentLibrary && item.FileSystemObjectType != SPFileSystemObjectType.Folder)
		{
			text = SPUtility.GetFullUrl(item.Web.Site, GetDispFormUrl(item));
		}
		else if (!SPKillSwitch.IsActivated(OnenoteDotComOuterFrameKillSwitch, "5/10/2017", "use Onenote.com outer frame KillSwitch") && item.ProgId == "OneNote.Notebook" && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OneNoteDotComOuterFrame))
		{
			text = SPUtility.GetOneNoteDotComOuterFrame(item.Web, item.UniqueId, addUrlPrefix: false);
		}
		else
		{
			Uri linkingUri = item.LinkingUri;
			if (linkingUri != null)
			{
				text = ((!SPKillSwitch.IsActivated(EncodeLinkUriKillSwitch, "8/24/2018", "Decode/Encode LinkUri")) ? SPHttpUtility.UrlPathDecode(linkingUri.AbsoluteUri, allowHashParameter: true) : linkingUri.ToString());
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
				if (Uri.TryCreate(text, UriKind.Absolute, out var _))
				{
					Uri sharingLinkUrl = new Uri(SPHttpUtility.UrlPathEncode(text, allowHashParameter: false));
					Uri uri = UrlConvertHelper.ConvertSharingLinkUrlFormat(sharingLinkUrl, item);
					text = SPHttpUtility.UrlPathDecode(uri.AbsoluteUri, allowHashParameter: true);
				}
			}
		}
		if (bEncode)
		{
			text = SPHttpUtility.UrlPathEncodeEx(text, allowHashParameter: true, encodeUnicodeCharacters: true);
		}
		return text;
	}

	private static string GetDispFormUrl(SPListItem item)
	{
		if (item != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(item.ParentList.DefaultDisplayFormUrl);
			stringBuilder.Append("?ID=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(item.ID.ToString(CultureInfo.InvariantCulture)));
			if (!SPKillSwitch.IsActivated(ForceModernFormUrlWhenPowerAppsEnabled, "08/31/2017", "Append param to list form URL to force modern rendering when PowerApps is enabled") && SPFormsSettings.HasPowerAppsFormActivated(item.ParentList))
			{
				stringBuilder.Append("&");
				stringBuilder.Append("pa");
				stringBuilder.Append("=1");
			}
			return stringBuilder.ToString();
		}
		return null;
	}
}
