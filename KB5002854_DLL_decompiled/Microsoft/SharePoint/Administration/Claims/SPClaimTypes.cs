using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPClaimTypes
{
	public static string UserIdentifier => "http://schemas.microsoft.com/sharepoint/2009/08/claims/userid";

	public static string UserLogonName => "http://schemas.microsoft.com/sharepoint/2009/08/claims/userlogonname";

	public static string IdentityProvider => "http://schemas.microsoft.com/sharepoint/2009/08/claims/identityprovider";

	public static string DistributionListClaimType => "http://schemas.microsoft.com/sharepoint/2009/08/claims/distributionlistsid";

	public static string FarmId => "http://schemas.microsoft.com/sharepoint/2009/08/claims/farmid";

	public static string IsAuthenticated => "http://sharepoint.microsoft.com/claims/2009/08/isauthenticated";

	public static string ApplicationTokenCacheKey => "http://sharepoint.microsoft.com/claims/2011/12/applicationtokencachekey";

	public static string TokenReference => "http://sharepoint.microsoft.com/claims/2009/08/tokenreference";

	public static string ProviderUserKey => "http://sharepoint.microsoft.com/claims/2009/08/provideruserkey";

	public static string ProofKey => "http://sharepoint.microsoft.com/claims/2011/08/proofkey";

	public static string NameId => "http://schemas.microsoft.com/office/2012/01/nameid";

	public static string UserPrincipalName => "http://schemas.microsoft.com/office/2012/01/upn";

	public static string SMTP => "http://schemas.microsoft.com/office/2012/01/smtp";

	public static string SIP => "http://schemas.microsoft.com/office/2012/01/sip";

	public static string NameIdIssuer => "http://schemas.microsoft.com/office/2012/01/nameidissuer";

	public static string ClaimProviderContext => "http://sharepoint.microsoft.com/claims/2012/02/claimprovidercontext";

	public static string ModernGroupClaimType => "http://schemas.microsoft.com/office/2013/10/unifiedgroupid";

	public static string FederatedDirectoryUserId => "http://schemas.microsoft.com/office/2013/08/federateddirectoryuserid";

	public static string AuthenticationValidFromUtc => "http://schemas.microsoft.com/sharepoint/online/2014/06/claims/authenticationvalidfromutc";

	public static string AuthenticationInstantUtc => "http://schemas.microsoft.com/sharepoint/online/2014/06/claims/AuthenticationInstantutc";

	public static string CookieAuthenticationValidFromUtc => "http://schemas.microsoft.com/sharepoint/online/2014/06/claims/cookieauthenticationvalidfromutc";

	public static string SPFormOperation => "http://schemas.microsoft.com/sharepoint/online/2015/02/claims/spformoperation";

	public static string AlternativeNameId => "http://schemas.microsoft.com/office/2012/01/altnameid";

	public static string AlternativeNameIdIssuer => "http://schemas.microsoft.com/office/2012/01/altnameidissuer";

	public static string ReleaseProgram => "http://schemas.microsoft.com/office/2015/06/releaseprogram";

	public static string GroupObjectId => "http://schemas.microsoft.com/office/2015/11/groupobjectid";

	public static string Sharing => "http://schemas.microsoft.com/sharepoint/2016/06/claims/sharing";

	public static string UserObjectId => "http://schemas.microsoft.com/office/2016/06/userobjectid";

	public static string Actor
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://schemas.xmlsoap.org/ws/2009/09/identity/claims/actor";
			}
			return "http://schemas.xmlsoap.org/ws/2009/09/identity/claims/actor";
		}
	}

	public static string DenyOnlyPrimaryGroupSid
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://schemas.microsoft.com/ws/2008/06/identity/claims/denyonlyprimarygroupsid";
			}
			return "http://schemas.microsoft.com/ws/2008/06/identity/claims/denyonlyprimarygroupsid";
		}
	}

	public static string GroupSid
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid";
			}
			return "http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid";
		}
	}

	public static string PrimaryGroupSid
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarygroupsid";
			}
			return "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarygroupsid";
		}
	}

	public static string PrimarySid
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarysid";
			}
			return "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarysid";
		}
	}

	public static string WindowsAccountName
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowsaccountname";
			}
			return "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowsaccountname";
		}
	}

	public static string Role
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
			}
			return "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
		}
	}

	public static string NameIdentifier
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier";
			}
			return "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier";
		}
	}

	public static string DefaultNameClaimType
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name";
			}
			return "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name";
		}
	}

	public static string SPUserPolicyAttributes => "http://schemas.microsoft.com/sharepoint/online/2017/12/claims/spuserpolicyattributes";

	public static bool IsValid(string claimType)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36320590u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimType", claimType);
		bool result = true;
		int num = claimType.LastIndexOf('/');
		if (num == -1 || num == 1 || claimType.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			result = false;
		}
		else
		{
			string text = claimType.Substring(0, num);
			string value = claimType.Substring(num + 1);
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(value) || text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				result = false;
			}
		}
		return result;
	}

	public static bool Equals(string claimTypeOne, string claimTypeTwo)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36320591u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimTypeOne", claimTypeOne);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36320592u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimTypeTwo", claimTypeTwo);
		return string.Equals(claimTypeOne, claimTypeTwo, StringComparison.Ordinal);
	}
}
