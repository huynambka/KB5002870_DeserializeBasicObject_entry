using System;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

internal class AffectedPrincipal
{
	internal const string DefaultLoginName = "<Name not available>";

	internal static readonly AffectedPrincipal Anonymous = new AffectedPrincipal(SPSecurity.IdentityLoggingInfo.AnonymousLoggingInfo.Name, Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.Anonymous);

	public string LoginName { get; private set; }

	public Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType Type { get; private set; }

	public int PrincipalId { get; private set; }

	public AffectedPrincipal()
	{
		PrincipalId = 0;
		LoginName = null;
		Type = Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.NotAvailable;
		UpdatePrincipalInfo(null);
	}

	public AffectedPrincipal(SPPrincipal principal)
	{
		if (principal == null)
		{
			throw new ArgumentNullException("principal");
		}
		PrincipalId = 0;
		UpdatePrincipalInfo(principal);
	}

	public AffectedPrincipal(string loginName, Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType type)
	{
		if (string.IsNullOrEmpty(loginName))
		{
			throw new ArgumentNullException("loginName");
		}
		PrincipalId = 0;
		if (SPGuestSharingHelper.IsAnonymousGuestUsername(loginName))
		{
			LoginName = Anonymous.LoginName;
			Type = Anonymous.Type;
		}
		else if (SPShareByLinkHelper.IsShareByLinkUser(loginName))
		{
			LoginName = Anonymous.LoginName;
			Type = Anonymous.Type;
		}
		else
		{
			LoginName = loginName;
			Type = type;
		}
	}

	public AffectedPrincipal(int principalId)
	{
		PrincipalId = principalId;
		LoginName = string.Empty;
		Type = Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.NotAvailable;
		UpdatePrincipalInfo(null);
	}

	public AffectedPrincipal(string loginName)
	{
		if (string.IsNullOrEmpty(loginName))
		{
			throw new ArgumentNullException("loginName");
		}
		PrincipalId = 0;
		if (SPGuestSharingHelper.IsAnonymousGuestUsername(loginName))
		{
			LoginName = Anonymous.LoginName;
			Type = Anonymous.Type;
		}
		else if (SPShareByLinkHelper.IsShareByLinkUser(loginName))
		{
			LoginName = Anonymous.LoginName;
			Type = Anonymous.Type;
		}
		else
		{
			LoginName = loginName;
			Type = Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.NotAvailable;
		}
	}

	private static string GetLoginName(SPPrincipal principal)
	{
		string empty = string.Empty;
		if (principal == null)
		{
			return empty;
		}
		if (principal is SPUser { IsDomainGroup: not false })
		{
			return principal.Name;
		}
		return principal.LoginName;
	}

	private static Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType GetType(SPPrincipal principal)
	{
		if (principal == null)
		{
			return Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.NotAvailable;
		}
		bool isGuest = false;
		bool isShareByLinkUser = false;
		if (principal is SPUser sPUser)
		{
			isGuest = sPUser.IsShareByEmailGuestUser;
			isShareByLinkUser = sPUser.IsShareByLinkGuestUser;
		}
		return GetType(principal.PrincipalType, isGuest, isShareByLinkUser);
	}

	private static Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType GetType(SPPrincipalType principalType, bool isGuest, bool isShareByLinkUser)
	{
		Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType targetUserOrGroupType = Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.NotAvailable;
		if (isGuest)
		{
			return Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.Guest;
		}
		if (isShareByLinkUser)
		{
			return Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.Anonymous;
		}
		return principalType switch
		{
			SPPrincipalType.User => Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.Member, 
			SPPrincipalType.DistributionList => Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.Guest, 
			SPPrincipalType.SecurityGroup => Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.SecurityGroup, 
			SPPrincipalType.SharePointGroup => Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.SharePointGroup, 
			_ => Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.NotAvailable, 
		};
	}

	private void UpdatePrincipalInfo(SPPrincipal principal)
	{
		if (principal != null)
		{
			Type = GetType(principal);
			if (Type == Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.Anonymous)
			{
				LoginName = Anonymous.LoginName;
			}
			else
			{
				LoginName = GetLoginName(principal);
			}
			PrincipalId = 0;
		}
		else if (PrincipalId > 0)
		{
			if (string.IsNullOrEmpty(LoginName))
			{
				LoginName = "<Name not available>";
			}
			Type = Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.NotAvailable;
		}
		else if (string.IsNullOrEmpty(LoginName))
		{
			LoginName = "<Name not available>";
			Type = Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.NotAvailable;
			ULS.SendTraceTag(17326209u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "UpdatePrincipalInfo: Invalid PrincipalId: '{0}'.", PrincipalId);
		}
	}
}
