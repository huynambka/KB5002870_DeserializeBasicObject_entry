using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal class SPSharingHelper
{
	public delegate void PrepareStandardRolesStrategyForDocumentSharing(SharingStrategy strategy, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUsers, bool sendWelcomeEmail, string emailBody, bool includeAnonymousLink, bool propagateAcl);

	private AclUIMode m_auim;

	private bool? m_membersCanShareMode = null;

	private SPSecurableObject m_TargetSecurable;

	private SPSecurableObject m_securable;

	private SPSecurableObject m_firstUniqueAncestor;

	private int m_groupId = -1;

	private bool m_additivePermission = true;

	private bool m_canAssignUniquePermissionsSet;

	private bool m_canAssignUniquePermissions;

	private bool m_firstUniqueAncestorSet;

	private SPWeb m_TargetWeb;

	private SPStandardRoleInformation m_standardRoles;

	private SPWeb m_Web;

	private HttpRequest m_request;

	private SPGroup m_memberGroup;

	private SPGroup m_visitorGroup;

	private SPGroup m_ownerGroup;

	private SPUserCollection m_memberUsers;

	private SPUserCollection m_visitorUsers;

	private SPUserCollection m_ownerUsers;

	internal bool HasDefaultGroups
	{
		get
		{
			if (MemberGroup == null && VisitorGroup == null)
			{
				return OwnerGroup != null;
			}
			return true;
		}
	}

	public SPGroup MemberGroup
	{
		get
		{
			if (m_memberGroup == null && SPMembersCanShareUtility.TryGetDefaultMemberGroup(TargetWeb, out m_memberGroup))
			{
				m_memberUsers = m_memberGroup.Users;
			}
			return m_memberGroup;
		}
	}

	public SPGroup VisitorGroup
	{
		get
		{
			if (m_visitorGroup == null && SPMembersCanShareUtility.TryGetDefaultGroup(TargetWeb, "vti_associatevisitorgroup", out m_visitorGroup))
			{
				m_visitorUsers = m_visitorGroup.Users;
			}
			return m_visitorGroup;
		}
	}

	public SPGroup OwnerGroup
	{
		get
		{
			if (m_ownerGroup == null && SPMembersCanShareUtility.TryGetDefaultGroup(TargetWeb, "vti_associateownergroup", out m_ownerGroup))
			{
				m_ownerUsers = m_ownerGroup.Users;
			}
			return m_ownerGroup;
		}
	}

	internal SPStandardRoleInformation StandardRoles
	{
		get
		{
			if (m_standardRoles == null)
			{
				m_standardRoles = SPStandardRoleInformation.GetStandardRoleDefinitions(TargetWeb);
			}
			return m_standardRoles;
		}
	}

	private SPWeb Web => m_Web;

	private SPSecurableObject Securable => m_securable;

	public bool CanGrantPermission
	{
		get
		{
			if (TargetSecurable.HasUniqueRoleAssignments || CanAssignUniquePermissions)
			{
				return TargetSecurable.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
			}
			return false;
		}
	}

	public SPSecurableObject TargetSecurable
	{
		get
		{
			if (m_TargetSecurable == null)
			{
				m_TargetSecurable = FirstUniqueSecurableIfDistinctFromSecurable;
				if (m_TargetSecurable == null)
				{
					m_TargetSecurable = Securable;
				}
			}
			return m_TargetSecurable;
		}
	}

	public bool AddToGroupMode
	{
		get
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				return GroupId != 0;
			}
			return false;
		}
	}

	public int GroupId
	{
		get
		{
			if (m_groupId == -1)
			{
				if (m_request != null)
				{
					m_groupId = SPRequestParameterUtility.TryGetValue<int>(m_request, "GroupId");
				}
				if (m_groupId < 0)
				{
					m_groupId = 0;
				}
			}
			return m_groupId;
		}
	}

	public SPWeb TargetWeb
	{
		get
		{
			if (m_TargetWeb == null)
			{
				m_TargetWeb = FirstUniqueSecurableIfDistinctFromSecurable as SPWeb;
				if (m_TargetWeb == null)
				{
					if (FirstUniqueSecurableIfDistinctFromSecurable is SPListItem sPListItem)
					{
						m_TargetWeb = sPListItem.ParentList.ParentWeb.GetFirstUniqueAncestorWeb(bFetchMetaInfo: true);
					}
					else if (FirstUniqueSecurableIfDistinctFromSecurable is SPList sPList)
					{
						m_TargetWeb = sPList.ParentWeb.GetFirstUniqueAncestorWeb(bFetchMetaInfo: true);
					}
				}
				if (m_TargetWeb == null)
				{
					m_TargetWeb = Web;
				}
			}
			return m_TargetWeb;
		}
	}

	public SPSecurableObject FirstUniqueSecurableIfDistinctFromSecurable
	{
		get
		{
			if (!m_firstUniqueAncestorSet)
			{
				m_firstUniqueAncestor = null;
				if (SPUtility.IsCompatibilityLevel15Up && !AddToGroupMode && !CanAssignUniquePermissions)
				{
					m_firstUniqueAncestor = Securable.FirstUniqueAncestorSecurableObject;
				}
				m_firstUniqueAncestorSet = true;
			}
			return m_firstUniqueAncestor;
		}
	}

	public bool CanAssignUniquePermissions
	{
		get
		{
			if (!m_canAssignUniquePermissionsSet)
			{
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					bool hasUniqueRoleAssignments = Securable.HasUniqueRoleAssignments;
					if (m_auim == AclUIMode.WEB && hasUniqueRoleAssignments)
					{
						m_canAssignUniquePermissions = true;
					}
					else
					{
						SPList list = null;
						SPListItem item = null;
						InitListAndItemInListOrDocLib(out list, out item);
						m_canAssignUniquePermissions = list != null && (m_auim == AclUIMode.DOCLIB || m_auim == AclUIMode.DOCLIBFOLDER || m_auim == AclUIMode.DOCUMENT || m_auim == AclUIMode.FOLDER || m_auim == AclUIMode.LISTITEM || (m_auim == AclUIMode.LIST && hasUniqueRoleAssignments));
					}
				}
				m_canAssignUniquePermissionsSet = true;
			}
			return m_canAssignUniquePermissions;
		}
	}

	public bool MembersCanShareMode
	{
		get
		{
			if (!m_membersCanShareMode.HasValue)
			{
				if (SPUtility.IsCompatibilityLevel15Up && m_additivePermission && !AddToGroupMode && !CanGrantPermission && TargetWeb.MembersCanShare)
				{
					if (m_auim == AclUIMode.WEB)
					{
						if (SPMembersCanShareUtility.CanMembersShareWebs(TargetWeb))
						{
							m_membersCanShareMode = true;
							ULS.SendTraceTag(7094661u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPSharingHelper::MembersCanShareMode_get(): returning m_membersCanShareMode as {0} for web {1} and user {2}.", m_membersCanShareMode, TargetWeb.ID, Web.CurrentUser.ID);
						}
						else
						{
							m_membersCanShareMode = false;
							ULS.SendTraceTag(7094662u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPSharingHelper::MembersCanShareMode_get(): returning m_membersCanShareMode as {0} for web {1} and user {2}.", m_membersCanShareMode, TargetWeb.ID, Web.CurrentUser.ID);
						}
					}
					else if (m_auim == AclUIMode.DOCUMENT || m_auim == AclUIMode.DOCLIBFOLDER || ObjectSharingContext.IsSharingListItemHelper(m_auim))
					{
						if (m_securable is SPListItem sPListItem && TargetWeb.ID == sPListItem.Web.ID && sPListItem.Web.MembersCanShare)
						{
							SPStandardRoleInformation standardRoles;
							using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
							{
								standardRoles = StandardRoles;
								ULS.SendTraceTag(18471056u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingHelper::MembersCanShareMode_get(): Using Full Mask to get StandardRoles.");
							}
							m_membersCanShareMode = SPMembersCanShareUtility.CheckSharingPermission(standardRoles, TargetWeb.CurrentUser, sPListItem);
							ULS.SendTraceTag(7094663u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::MembersCanShareMode_get(): returning m_membersCanShareMode as {0} for document {1} and user {2}.", m_membersCanShareMode, (TargetSecurable as SPListItem).ID, Web.CurrentUser.ID);
						}
						else
						{
							m_membersCanShareMode = false;
							ULS.SendTraceTag(7094665u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingHelper::MembersCanShareMode_get(): returning m_membersCanShareMode as false since the item web and the context web do not match AND/OR the item web doesn't have membersCanShare turned on.");
						}
					}
					else
					{
						m_membersCanShareMode = false;
						ULS.SendTraceTag(7094666u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPSharingHelper::MembersCanShareMode_get(): returning m_membersCanShareMode as FALSE since we're dealing with an object that is not a SPWeb or a document.");
					}
				}
				else
				{
					m_membersCanShareMode = false;
					ULS.SendTraceTag(7094667u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPSharingHelper::MembersCanShareMode_get(): returning m_membersCanShareMode as FALSE");
				}
			}
			return m_membersCanShareMode == true;
		}
	}

	public SPAuditItemType AuditEventType { get; set; }

	public SPSharingHelper(AclUIMode uiMode, SPSecurableObject securable, HttpRequest request, SPWeb web, bool additivePermission)
		: this(uiMode, securable, request, web, additivePermission, -1)
	{
	}

	public SPSharingHelper(AclUIMode uiMode, SPSecurableObject securable, SPWeb web, bool additivePermission, int groupId)
		: this(uiMode, securable, null, web, additivePermission, groupId)
	{
	}

	private SPSharingHelper(AclUIMode uiMode, SPSecurableObject securable, HttpRequest request, SPWeb web, bool additivePermission, int groupId)
	{
		m_auim = uiMode;
		m_securable = securable;
		m_request = request;
		m_Web = web;
		m_additivePermission = additivePermission;
		m_groupId = groupId;
		if (m_securable is SPListItem sPListItem && TargetWeb.ID != sPListItem.Web.ID)
		{
			ULS.SendTraceTag(7094658u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingHelper::SPSharingHelper() TargetWeb.ID and item.Web.ID don't match.");
			throw new InvalidOperationException();
		}
	}

	public void InitListAndItemInListOrDocLib(out SPList list, out SPListItem item)
	{
		switch (m_auim)
		{
		case AclUIMode.DOCUMENT:
		case AclUIMode.DOCLIBFOLDER:
			item = Securable as SPListItem;
			list = item.ParentList;
			break;
		case AclUIMode.DOCLIB:
			item = null;
			list = Securable as SPList;
			break;
		case AclUIMode.FOLDER:
		case AclUIMode.LISTITEM:
			item = Securable as SPListItem;
			list = item.ParentList;
			break;
		case AclUIMode.LIST:
			item = null;
			list = Securable as SPList;
			break;
		default:
			item = null;
			list = null;
			break;
		}
	}

	public void EnforceNoAdditionalManagePermissionsInScope()
	{
		if ((SPSecurity.PermissionsAdded.Permissions & SPBasePermissions.ManagePermissions) != 0)
		{
			throw new UnauthorizedAccessException();
		}
	}

	public bool TryGetFirstAssociatedGroupId(Dictionary<int, bool> referencedGroupDict, out int firstAssociatedGroupId)
	{
		firstAssociatedGroupId = -1;
		bool result = false;
		string webPropertyFromPropertyBag = GetWebPropertyFromPropertyBag("vti_associatemembergroup");
		int groupId = -1;
		if (SPMembersCanShareUtility.TryGetGroupIdFromStr(webPropertyFromPropertyBag, referencedGroupDict, out groupId))
		{
			firstAssociatedGroupId = groupId;
			result = true;
		}
		else
		{
			string webPropertyFromPropertyBag2 = GetWebPropertyFromPropertyBag("vti_associatevisitorgroup");
			int groupId2 = -1;
			if (SPMembersCanShareUtility.TryGetGroupIdFromStr(webPropertyFromPropertyBag2, referencedGroupDict, out groupId2))
			{
				firstAssociatedGroupId = groupId2;
				result = true;
			}
		}
		return result;
	}

	private string GetWebPropertyFromPropertyBag(string key)
	{
		return TargetWeb.AllProperties[key] as string;
	}

	public void PrepareStrategyForMembersCanShare(SharingStrategy strategy, PrepareStandardRolesStrategyForDocumentSharing callback, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUsers, bool includeAnonymousLink, bool sendWelcomeEmailChecked, string emailBody)
	{
		PrepareStrategyForMembersCanShare(strategy, callback, userInfoList, groupList, resolvedUsers, includeAnonymousLink, sendWelcomeEmailChecked, emailBody, propagateAcl: false);
	}

	public void PrepareStrategyForMembersCanShare(SharingStrategy strategy, PrepareStandardRolesStrategyForDocumentSharing callback, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUsers, bool includeAnonymousLink, bool sendWelcomeEmailChecked, string emailBody, bool propagateAcl)
	{
		SPMembersCanShareUtility.TryGetDefaultMemberGroup(TargetWeb, out var memberGroup);
		if (m_auim == AclUIMode.WEB && memberGroup != null && memberGroup.AllowMembersEditMembership && memberGroup.ContainsCurrentUser)
		{
			ULS.SendTraceTag(7094668u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::PrepareStrategyForMembersCanShare() Reusing PrepareStrategyForGroupSharing for sharing sites as a member", m_auim);
			PrepareStrategyForGroupSharing(strategy, memberGroup, userInfoList, groupList, resolvedUsers);
			return;
		}
		if (m_auim == AclUIMode.DOCUMENT || m_auim == AclUIMode.DOCLIBFOLDER || ObjectSharingContext.IsSharingListItemHelper(m_auim))
		{
			ULS.SendTraceTag(7094669u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::PrepareStrategyForMembersCanShare() Reusing PrepareStandardRolesStrategyForDocumentSharing for sharing documents as a member", m_auim);
			callback?.Invoke(strategy, userInfoList, groupList, resolvedUsers, sendWelcomeEmailChecked, emailBody, includeAnonymousLink, propagateAcl);
			return;
		}
		ULS.SendTraceTag(7094670u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::PrepareStrategyForMembersCanShare() This strategy cannot be used when the object being shared is {0}", m_auim);
		throw new InvalidOperationException(SPResource.GetString("MembersCanShareStrategyException"));
	}

	public void PrepareStrategyForGroupSharing(SharingStrategy strategy, SPGroup group, List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUserCollection)
	{
		EnforceNoAdditionalManagePermissionsInScope();
		strategy.State[SharingStrategy.GroupKey] = group;
		strategy.PerformSharing = delegate
		{
			bool flag = false;
			uint startTag;
			uint successTag;
			uint unexpectedFailureTag;
			uint tag;
			string scenarioName;
			if (MembersCanShareMode)
			{
				startTag = TaggingUtilities.ReserveTag(7094671u);
				successTag = TaggingUtilities.ReserveTag(7094672u);
				unexpectedFailureTag = TaggingUtilities.ReserveTag(7094673u);
				tag = TaggingUtilities.ReserveTag(7094674u);
				scenarioName = "MembersCanShare Sites";
			}
			else
			{
				startTag = TaggingUtilities.ReserveTag(7094675u);
				successTag = TaggingUtilities.ReserveTag(7094676u);
				unexpectedFailureTag = TaggingUtilities.ReserveTag(7094677u);
				tag = TaggingUtilities.ReserveTag(7094678u);
				scenarioName = "Sharing - Add an user to a group.";
			}
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag);
			try
			{
				if (groupList.Count != 0)
				{
					flag = true;
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SharePointCannotBeNested"));
				}
				if (!m_additivePermission)
				{
					if (OwnerGroup != group)
					{
						SPSharingPermissionsHelper.RemoveUsersFromGroup(group, m_ownerUsers, userInfoList);
					}
					if (MemberGroup != group)
					{
						SPSharingPermissionsHelper.RemoveUsersFromGroup(group, m_memberUsers, userInfoList);
					}
					if (VisitorGroup != group)
					{
						SPSharingPermissionsHelper.RemoveUsersFromGroup(group, m_visitorUsers, userInfoList);
					}
				}
				if (group != null)
				{
					SPSharingPermissionsHelper.AddUsersToGroup(group, userInfoList, resolvedUserCollection);
					strategy.State[SharingStrategy.UsersAddedToGroupKey] = resolvedUserCollection;
				}
				if (MembersCanShareMode)
				{
					AuditLogAddToGroupAction(group, userInfoList, resolvedUserCollection);
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				if (flag)
				{
					sPReliabilityMonitor.ExpectedFailure(tag, "Expected failure when adding a SharePoint Group to another SharePoint Group");
				}
				else
				{
					SharingMonitoringHelper.LogMonitoringFailure(sPReliabilityMonitor, ex);
				}
				throw;
			}
		};
	}

	public void HandleSiteGroupSharing(List<SPUserInfo> userInfoList, List<string> groupList, SPUserCollection resolvedUsers, SPGroup group, ArrayList pickerEntities, string emailBody, bool sendWelcomeEmail)
	{
		SharingStrategy strategy = SharingStrategy.EstablishStrategy(Securable, ObjectType.WEB, null, null, null, null, null, useSharingAPI: false);
		if (MembersCanShareMode)
		{
			PrepareStrategyForMembersCanShare(strategy, null, userInfoList, groupList, resolvedUsers, includeAnonymousLink: false, sendWelcomeEmail, emailBody);
			ULS.SendTraceTag(7094679u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "HandleInternalSiteSharing - Sharing strategy used: PrepareStrategyForMembersCanShare ");
		}
		else
		{
			if (group == null && m_additivePermission)
			{
				ULS.SendTraceTag(7094681u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "HandleInternalSiteSharing -- cannot share site");
				throw new UnauthorizedAccessException(SPResource.GetString("NoPermissionMessage"));
			}
			PrepareStrategyForGroupSharing(strategy, group, userInfoList, groupList, resolvedUsers);
			ULS.SendTraceTag(7094680u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "HandleInternalSiteSharing - Sharing strategy used: PrepareStrategyForGroupSharing ");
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
				ULS.SendTraceTag(7094682u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "HandleInternalSiteSharing - Calling SendResourceIsAvailableNotification");
				if (!string.IsNullOrWhiteSpace(text))
				{
					ULS.SendTraceTag(24241220u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "HandleInternalSiteSharing - Found anonymous link for site sharing. Will fall back to old API.");
				}
				if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail) && string.IsNullOrWhiteSpace(text))
				{
					SendResourceIsAvailableNotification(pickerEntities, resolvedUsers, (List<int>)null, emailBody, (SharingLinkInfo)null);
				}
				else
				{
					SendResourceIsAvailableNotification(pickerEntities, resolvedUsers, null, emailBody, text);
				}
			};
		}
		strategy.IsDeferred = false;
		strategy.ForInternalUsers = true;
		SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShareMode, delegate
		{
			strategy.Share();
		});
	}

	public SPGroup SharingGroup(Role role)
	{
		SPGroup result = null;
		switch (role)
		{
		case Role.Edit:
			result = MemberGroup;
			break;
		case Role.View:
			result = VisitorGroup;
			break;
		case Role.Owner:
			result = OwnerGroup;
			break;
		}
		return result;
	}

	public void SendResourceIsAvailableNotification(ArrayList pickerEntities, SPUserCollection resolvedUsers, List<int> userIdNotificationExclusionList, string message, string anonymousLink)
	{
		SendResourceIsAvailableNotification(pickerEntities, resolvedUsers, userIdNotificationExclusionList, message, delegate(List<SPUser> mailToSPUsers, List<string> mailToExternalUsers)
		{
			SPSharingEmailHelper.SendResourceIsAvailableNotification(TargetWeb, Securable, message, mailToSPUsers, mailToExternalUsers, anonymousLink, null, ccSender: true);
		});
	}

	internal void SendResourceIsAvailableNotification(ArrayList pickerEntities, SPUserCollection resolvedUsers, List<int> userIdNotificationExclusionList, string message, SharingLinkInfo sharingLinkInfo)
	{
		SendResourceIsAvailableNotification(pickerEntities, resolvedUsers, userIdNotificationExclusionList, message, delegate(List<SPUser> mailToSPUsers, List<string> mailToExternalUsers)
		{
			SPSharingEmailHelper.SendResourceIsAvailableNotification(TargetWeb, Securable, sharingLinkInfo, message, null, ccSender: true, mailToSPUsers, mailToExternalUsers);
		});
	}

	private void SendResourceIsAvailableNotification(ArrayList pickerEntities, SPUserCollection resolvedUsers, List<int> userIdNotificationExclusionList, string message, Action<List<SPUser>, List<string>> sendNotificationAction)
	{
		bool flag = SPSharingEmailHelper.AccessRequestEmailImprovementsEnabled();
		ConstructRecipientsLists(pickerEntities, resolvedUsers, flag ? userIdNotificationExclusionList : null, out var mailToSPUsers, out var mailToExternalUsers);
		if (mailToSPUsers.Count == 0 && mailToExternalUsers.Count == 0)
		{
			ULS.SendTraceTag(24241221u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::SendResourceIsAvailableNotification was called with mailToSPUsers.Count == 0 and mailToExternalUsers.Count == 0. This could mean that the users may not have been correctly resolved. Aborting sending email since I cannot find any users.");
		}
		else
		{
			sendNotificationAction(mailToSPUsers, mailToExternalUsers);
		}
	}

	internal void SendResourceLink(ArrayList pickerEntities, SPUserCollection resolvedUsers, IList<string> externalEmailAddresses, string message, string resourceLink)
	{
		SendResourceLink(pickerEntities, resolvedUsers, externalEmailAddresses, message, delegate(List<SPUser> mailToSPUsers, List<string> emailAddresses)
		{
			SPSharingEmailHelper.SendResourceIsAvailableNotification(TargetWeb, Securable, message, mailToSPUsers, emailAddresses, null, null, ccSender: true, null, resourceLink, includeFollowLink: false);
		});
	}

	internal void SendResourceLink(ArrayList pickerEntities, SPUserCollection resolvedUsers, IList<string> externalEmailAddresses, string message, SharingLinkInfo sharingLinkInfo, string clickThroughId = null)
	{
		SendResourceLink(pickerEntities, resolvedUsers, externalEmailAddresses, message, delegate(List<SPUser> mailToSPUsers, List<string> emailAddresses)
		{
			SPSharingEmailHelper.SendResourceIsAvailableNotification(TargetWeb, Securable, sharingLinkInfo, message, null, ccSender: true, mailToSPUsers, emailAddresses, clickThroughId);
		});
	}

	private void SendResourceLink(ArrayList pickerEntities, SPUserCollection resolvedUsers, IList<string> externalEmailAddresses, string message, Action<List<SPUser>, List<string>> sendResoruceLinkAction)
	{
		ConstructRecipientsLists(pickerEntities, resolvedUsers, null, out var mailToSPUsers, out var mailToExternalUsers);
		if (externalEmailAddresses != null)
		{
			mailToExternalUsers.AddRange(externalEmailAddresses);
		}
		if (mailToSPUsers.Count == 0 && mailToExternalUsers.Count == 0)
		{
			ULS.SendTraceTag(24241222u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::SendResourceLink was called with mailToSPUsers.Count == 0 and mailToExternalUsers.Count == 0.");
		}
		else
		{
			sendResoruceLinkAction(mailToSPUsers, mailToExternalUsers);
		}
	}

	private void ConstructRecipientsLists(ArrayList pickerEntities, SPUserCollection resolvedUsers, List<int> userIdNotificationExclusionList, out List<SPUser> mailToSPUsers, out List<string> mailToExternalUsers)
	{
		mailToSPUsers = new List<SPUser>();
		mailToExternalUsers = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (PickerEntity pickerEntity2 in pickerEntities)
		{
			AddToMailToList(mailToSPUsers, mailToExternalUsers, userIdNotificationExclusionList, pickerEntity2, resolvedUsers);
		}
		if (!ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
		{
			return;
		}
		foreach (PickerEntity pickerEntity3 in pickerEntities)
		{
			stringBuilder.Append((pickerEntity3.EntityData[PeopleEditor.PeopleInfo.Email] as string) + ";");
		}
		ULS.SendTraceTag(7094683u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::SendResourceIsAvailableNotification: Picker entities email addresses after AddToMailToList(): '{0}'", stringBuilder.ToString());
		stringBuilder.Clear();
		foreach (SPUser resolvedUser in resolvedUsers)
		{
			if (string.IsNullOrEmpty(resolvedUser.Email) && resolvedUser.IsShareByEmailGuestUser)
			{
				foreach (PickerEntity entity2 in pickerEntities)
				{
					if (!entity2.Key.Equals(resolvedUser.LoginName))
					{
						continue;
					}
					string text = entity2.EntityData[PeopleEditor.PeopleInfo.OtherMails] as string;
					if (!string.IsNullOrEmpty(text))
					{
						SPUser sPUser2 = mailToSPUsers.Where((SPUser c) => c.LoginName.Equals(entity2.Key)).FirstOrDefault();
						if (sPUser2 != null)
						{
							sPUser2.Email = text;
						}
						stringBuilder.Append(text.FirstOrDefault() + ";");
						ULS.SendTraceTag(21362142u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::SendResourceIsAvailableNotification: Other mail address for resolved external user '{0}' in picker entities is set with value '{1}'.", entity2.Key, text);
					}
					else
					{
						ULS.SendTraceTag(21362143u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::SendResourceIsAvailableNotification: Other mail address for resolved external user {0} in picker entities is not set", entity2.Key);
						stringBuilder.Append(resolvedUser.Email + ";");
					}
					break;
				}
			}
			else
			{
				stringBuilder.Append(resolvedUser.Email + ";");
			}
		}
		ULS.SendTraceTag(7094684u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::SendResourceIsAvailableNotification: Resolved users email addresses after AddToMailToList(): '{0}'", stringBuilder.ToString());
		stringBuilder.Clear();
		foreach (SPUser mailToSPUser in mailToSPUsers)
		{
			stringBuilder.Append(mailToSPUser.Email + ";");
		}
		ULS.SendTraceTag(7094685u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::SendResourceIsAvailableNotification: MailTo SPUsers email addresses after AddToMailToList(): '{0}'", stringBuilder.ToString());
		ULS.SendTraceTag(7094686u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::SendResourceIsAvailableNotification: MailTo External Users email addresses after AddToMailToList(): '{0}'", string.Join(";", mailToExternalUsers.ToArray()));
		stringBuilder.Clear();
		foreach (SPUser mailToSPUser2 in mailToSPUsers)
		{
			stringBuilder.Append(mailToSPUser2.Email + ";");
		}
		ULS.SendTraceTag(7094687u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::SendResourceIsAvailableNotification: mailToSPUser email addresses: '{0}'", stringBuilder.ToString());
	}

	private void AddToMailToList(List<SPUser> mailToUserList, List<string> externalEmails, List<int> userIdNotificationExclusionList, PickerEntity entity, SPUserCollection resolvedUserCollection)
	{
		if (!PeopleEditor.FIsEntityFromAcceptAnyEmailAddress(entity))
		{
			if (!entity.EntityData.ContainsKey(PeopleEditor.PeopleInfo.SPGroupId))
			{
				int result = -1;
				bool flag = false;
				if (int.TryParse(entity.EntityLookupId, out result))
				{
					SPUser sPUser = null;
					try
					{
						sPUser = resolvedUserCollection.GetByID(result);
						flag = true;
						ULS.SendTraceTag(7094689u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingPermissionsHelper::AddToMailToList(): Found user with login '{0}'", string.IsNullOrEmpty(sPUser.LoginName) ? "[[No Value]]" : sPUser.LoginName);
					}
					catch (SPException ex)
					{
						_ = entity.EntityData[PeopleEditor.PeopleInfo.Email];
						ULS.SendExceptionTag(7094690u, ULSCat.msoulscat_WSS_General, ex, "SPSharingHelper::AddToMailToList(): User with userid='{0}' was not found by ID in the userCollection in memory. This maybe because they were just added to the site user info list.", result);
					}
					if (!flag && !string.IsNullOrWhiteSpace(entity.Key))
					{
						sPUser = resolvedUserCollection.GetByLoginNoThrow(entity.Key);
						if (sPUser != null)
						{
							flag = true;
							ULS.SendTraceTag(7094691u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingPermissionsHelper::AddToMailToList(): Found user with login '{0}' by login", string.IsNullOrEmpty(sPUser.LoginName) ? "[[No Value]]" : sPUser.LoginName);
						}
						else
						{
							ULS.SendTraceTag(7094720u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingPermissionsHelper::AddToMailToList(): User with login='{0}' was not found by login in the userCollection in memory.", (entity.Key == null) ? "[[No Value]]" : entity.Key);
						}
					}
					if (!flag)
					{
						string text = entity.EntityData[PeopleEditor.PeopleInfo.Email] as string;
						if (!string.IsNullOrWhiteSpace(text))
						{
							try
							{
								sPUser = resolvedUserCollection.GetByEmail(text);
								flag = true;
							}
							catch (SPException ex2)
							{
								ULS.SendExceptionTag(7094721u, ULSCat.msoulscat_WSS_General, ex2, "SPSharingHelper::AddToMailToList(): User with userid='{0}' and userEmail='{1}' was not found by EMAIL in the userCollection in memory. This maybe because they were just added to the site user info list.", result, text);
							}
							if (!flag)
							{
								try
								{
									sPUser = Web.SiteUsers.GetByEmail(text);
									flag = true;
								}
								catch (SPException ex3)
								{
									string text2 = entity.EntityData[PeopleEditor.PeopleInfo.DisplayName] as string;
									ULS.SendExceptionTag(7094722u, ULSCat.msoulscat_WSS_General, ex3, "SPSharingHelper::AddToMailToList(): User with display name='{0}' was not found by in the site user info list.", string.IsNullOrEmpty(text2) ? "[[No Value]]" : text2);
								}
							}
						}
					}
					if (sPUser != null)
					{
						if (userIdNotificationExclusionList == null || !userIdNotificationExclusionList.Contains(sPUser.ID))
						{
							mailToUserList.Add(sPUser);
						}
						else
						{
							ULS.SendTraceTag(7094723u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingHelper::AddToMailToList: Filtered out the following user from the MailTo receipients list: " + sPUser.LoginName);
						}
					}
					else
					{
						string text3 = entity.EntityData[PeopleEditor.PeopleInfo.Email] as string;
						ULS.SendTraceTag(7094724u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::AddToMailToList User enitity with id='{0}' and picker email='{1}' has NO email address associated. Cannot add the user to the resolved users list to send emails to.", entity.EntityLookupId, string.IsNullOrEmpty(text3) ? "[[No Value]]" : text3);
					}
				}
				if (!flag)
				{
					string text4 = (string)entity.EntityData[PeopleEditor.PeopleInfo.Email];
					ULS.SendTraceTag(7094725u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingHelper::AddToMailToList(): User with display name='{0}' and picker email='{1}' not found by in this site. Trying to send email as external user.", entity.EntityData[PeopleEditor.PeopleInfo.DisplayName] as string, text4);
					if (!string.IsNullOrEmpty(text4))
					{
						externalEmails.Add(text4);
						return;
					}
					ULS.SendTraceTag(7094726u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::AddToMailToList Couldn't resolve enitity with id='{0}' and picker email='{1}' to an SPUser. Also couldn't find an email address associated with the user entity. Cannot add the user to the resolved users list to send emails to.", entity.EntityLookupId, entity.EntityData[PeopleEditor.PeopleInfo.Email] as string);
				}
			}
			else
			{
				if (!(entity.EntityData[PeopleEditor.PeopleInfo.SPGroupId] is string text5))
				{
					return;
				}
				try
				{
					SPGroup byID = TargetWeb.SiteGroups.GetByID(int.Parse(text5, CultureInfo.InvariantCulture));
					foreach (SPUser user in byID.Users)
					{
						if (!string.IsNullOrEmpty(user.Email))
						{
							mailToUserList.Add(user);
							continue;
						}
						ULS.SendTraceTag(7094727u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::AddToMailToList User enitity with id='{0}' and picker email='{1}' has NO email address associated. Cannot add the user to the resolved users list to send emails to.", entity.EntityLookupId, entity.EntityData[PeopleEditor.PeopleInfo.Email] as string);
					}
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(19968161u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingHelper::AddToMailToList: Unable to expand group members. GroupId = [{0}]. Exception: {1}", text5, ex4);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(7094728u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingHelper::AddToMailToList User enitity with name='{0}' and picker email='{1}' has is INVALIDATED. Can't send email to that.", entity.DisplayText, entity.EntityData[PeopleEditor.PeopleInfo.Email] as string);
		}
	}

	public void AuditLogAddToGroupAction(SPGroup group, List<SPUserInfo> userInfoList, SPUserCollection resolvedUserCollection)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPUserInfo userInfo in userInfoList)
		{
			stringBuilder.Append(userInfo.LoginName + ", ");
		}
		foreach (SPUser item in resolvedUserCollection)
		{
			stringBuilder.Append(item.LoginName + ", ");
		}
		SPAudit.WriteAuditEvent(TargetWeb, TargetWeb.Url, AuditEventType, SPAuditEventType.SecGroupMemberAdd, "SHAREPOINT", "SPSharingHelper.CS_MEMBERSCANSHARE", string.Format(CultureInfo.InvariantCulture, "<Sharer>{0}</Sharer><Sharees>{1}</Sharees><GroupID>{2}</GroupID>", new object[3]
		{
			TargetWeb.CurrentUser,
			stringBuilder.ToString(),
			group.ID
		}));
	}
}
