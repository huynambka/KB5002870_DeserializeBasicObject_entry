using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

internal class DocumentSharingKnownPrincipal : DocumentSharingPrincipal
{
	internal static int unresolvedPrincipalId = -1;

	private SPPrincipalInfo m_principalInfo;

	private SPPrincipal m_spPrincipal;

	private SPRoleDefinition m_spRoleDefinition;

	private string m_principalLoginName;

	private SPRoleAssignment m_principalRoleAssignment;

	private bool m_principalIsGroup;

	private bool m_validateExistingPermissions;

	public override UserSharingResult SharingResult => m_userSharingResult;

	public override string LoginName => m_principalLoginName;

	public SPRoleDefinition RoleDefinition => m_spRoleDefinition;

	public SPRoleAssignment RoleAssigment => m_principalRoleAssignment;

	internal bool IsIntendedForRemoval
	{
		get
		{
			if (base.SharingRole == Role.None)
			{
				return RoleDefinition == null;
			}
			return false;
		}
	}

	public bool IsGroup => m_principalIsGroup;

	public bool ValidateExistingPermissions => m_validateExistingPermissions;

	internal SPPrincipal SpPrincipal
	{
		get
		{
			return m_spPrincipal;
		}
		private set
		{
			if (value != null && value != m_spPrincipal)
			{
				m_spPrincipal = value;
				SetDerivedProperties(new SPRoleAssignment(SpPrincipal), SpPrincipal.LoginName, SpPrincipal is SPGroup);
			}
			else if (value == null && value != m_spPrincipal)
			{
				m_spPrincipal = null;
				SetDerivedProperties(null, null, isGroup: false);
			}
		}
	}

	internal SPPrincipalInfo PrincipalInfo
	{
		get
		{
			return m_principalInfo;
		}
		private set
		{
			if (value != null && value != m_principalInfo)
			{
				m_principalInfo = value;
				SetDerivedProperties(new SPRoleAssignment(PrincipalInfo.LoginName, PrincipalInfo.Email, PrincipalInfo.DisplayName, null), PrincipalInfo.LoginName, PrincipalInfo.IsSharePointGroup);
			}
			else if (value == null && value != PrincipalInfo)
			{
				SetDerivedProperties(null, null, isGroup: false);
			}
		}
	}

	public DocumentSharingKnownPrincipal(SPPrincipalInfo principalInfo, bool validateExistingPermissions, Role role, UserSharingResult userSharingResult)
		: base(role, userSharingResult)
	{
		SpPrincipal = null;
		PrincipalInfo = principalInfo;
		m_validateExistingPermissions = validateExistingPermissions;
	}

	public DocumentSharingKnownPrincipal(string principalLoginName, bool principalIsGroup, bool validateExistingPermissions, SPRoleDefinition principalRoleDefinition, SPRoleAssignment principalRoleAssignment)
		: base(Role.None, new UserSharingResult())
	{
		PrincipalInfo = null;
		SpPrincipal = null;
		m_spRoleDefinition = principalRoleDefinition;
		m_validateExistingPermissions = validateExistingPermissions;
		SetDerivedProperties(principalRoleAssignment, principalLoginName, principalIsGroup);
	}

	internal override void SetupEmailNotification(List<SPUser> editUsers, List<SPUser> viewUsers, List<string> externalLoginsForView, List<string> externalLoginsForEdit)
	{
		if (SpPrincipal is SPUser user)
		{
			AddToUserList(editUsers, viewUsers, user);
			return;
		}
		SPGroup sPGroup = SpPrincipal as SPGroup;
		try
		{
			if (sPGroup == null || !sPGroup.CanCurrentUserViewMembership)
			{
				return;
			}
			foreach (SPUser user2 in sPGroup.Users)
			{
				if (!string.IsNullOrEmpty(user2.Email))
				{
					AddToUserList(editUsers, viewUsers, user2);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23425248u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SetupEmailNotification: Unable to get group members. GroupId = {0}. Exception: {1}", sPGroup?.ID ?? (-1), ex);
		}
	}

	private void AddToUserList(List<SPUser> editUsers, List<SPUser> viewUsers, SPUser user)
	{
		if (base.SharingRole == Role.View)
		{
			viewUsers.Add(user);
		}
		else if (base.SharingRole == Role.Edit || base.SharingRole == Role.Owner)
		{
			editUsers.Add(user);
		}
	}

	internal void InitializeSecondPhase(SPPrincipal principal, SPRoleDefinition spRoleDefinition)
	{
		SpPrincipal = principal;
		m_spRoleDefinition = spRoleDefinition;
	}

	private void SetDerivedProperties(SPRoleAssignment roleAssignment, string loginName, bool isGroup)
	{
		m_principalRoleAssignment = roleAssignment;
		m_principalLoginName = loginName;
		m_principalIsGroup = isGroup;
	}
}
