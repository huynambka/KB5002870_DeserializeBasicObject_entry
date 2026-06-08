using System;
using System.Globalization;
using System.IdentityModel.Claims;
using System.IdentityModel.Tokens;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPFormsOriginalIssuerBuilder : SPOriginalIssuerBuilder
{
	private string m_MembershipProviderName;

	private string m_RoleProviderName;

	public string MembershipProvider => m_MembershipProviderName;

	public string RoleProvider => m_RoleProviderName;

	public SPFormsOriginalIssuerBuilder(RequestSecurityToken token)
		: base(token)
	{
		SetProviderNames();
	}

	public override string GetOriginalIssuer(string claimType = null)
	{
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (string.IsNullOrWhiteSpace(claimType))
		{
			throw new ArgumentException(null, "claimType");
		}
		return OriginalIssuerForFormsPrincipal(claimType);
	}

	public static bool IsFormsRequest(string identityProviderClaimValue, string authenticationType)
	{
		if (authenticationType == null)
		{
			throw new ArgumentNullException("authenticationType");
		}
		if (string.IsNullOrWhiteSpace(authenticationType))
		{
			throw new ArgumentException(null, "authenticationType");
		}
		bool result = false;
		if (string.Equals("Forms", authenticationType, StringComparison.OrdinalIgnoreCase) || string.Equals(SPIdentityProviders.GetIdentityProviderType(identityProviderClaimValue), SPIdentityProviderTypes.Forms, StringComparison.Ordinal))
		{
			result = true;
		}
		return result;
	}

	internal static string CreateOriginalIssuerFromContext(Uri contextUri, string claimType)
	{
		if (null == contextUri)
		{
			throw new ArgumentNullException("contextUri");
		}
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (string.IsNullOrWhiteSpace("claimType"))
		{
			throw new ArgumentException(null, "claimType");
		}
		string result = "";
		SPFormsAuthenticationProvider formsAuthenticationProviderFromContext = GetFormsAuthenticationProviderFromContext(contextUri);
		if (SPClaimTypes.Equals(claimType, SPClaimTypes.Role))
		{
			result = SPOriginalIssuers.Format((SPOriginalIssuerType)102, formsAuthenticationProviderFromContext.RoleProvider);
		}
		else if (SPClaimTypes.Equals(claimType, ClaimTypes.Name) || SPClaimTypes.Equals(claimType, SPClaimTypes.UserLogonName))
		{
			result = SPOriginalIssuers.Format((SPOriginalIssuerType)102, formsAuthenticationProviderFromContext.MembershipProvider);
		}
		return result;
	}

	private string OriginalIssuerForFormsPrincipal(string claimType)
	{
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (string.IsNullOrWhiteSpace("claimType"))
		{
			throw new ArgumentException(null, "claimType");
		}
		string result = "";
		if (SPClaimTypes.Equals(claimType, SPClaimTypes.Role))
		{
			result = SPOriginalIssuers.Format((SPOriginalIssuerType)102, RoleProvider);
		}
		else if (SPClaimTypes.Equals(claimType, ClaimTypes.Name) || SPClaimTypes.Equals(claimType, SPClaimTypes.UserLogonName) || SPClaimTypes.Equals(claimType, SPClaimTypes.ProviderUserKey))
		{
			result = SPOriginalIssuers.Format((SPOriginalIssuerType)102, MembershipProvider);
		}
		return result;
	}

	private void SetProviderNames()
	{
		if (base.RequestToken == null)
		{
			ULS.SendTraceTag(832204u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFormsOriginalIssuerBuilder: SetProviderNames! RequestToken is null.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "RequestTokenMustBePresent", new object[0]));
		}
		if (!(base.RequestToken.OnBehalfOf.GetSecurityToken() is UserNameSecurityToken token))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "SecurityTokenIsInvalidType", new object[2]
			{
				base.RequestToken.OnBehalfOf.GetSecurityToken().GetType().ToString(),
				"UserNameSecurityToken"
			}));
		}
		string membershipProviderName = SPFormsUserNameSecurityTokenHandler.GetMembershipProviderName(token);
		string roleProviderName = SPFormsUserNameSecurityTokenHandler.GetRoleProviderName(token);
		ValidateFormsAuthProviderNames(((WSTrustMessage)base.RequestToken).AppliesTo.Uri, membershipProviderName, roleProviderName);
		m_MembershipProviderName = membershipProviderName;
		m_RoleProviderName = roleProviderName;
	}

	private void ValidateFormsAuthProviderNames(Uri context, string membershipProvider, string roleProvider)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (membershipProvider == null)
		{
			throw new ArgumentNullException("membershipProvider");
		}
		if (string.IsNullOrWhiteSpace(membershipProvider))
		{
			throw new ArgumentException(null, "membershipProvider");
		}
		if (membershipProvider == null)
		{
			throw new ArgumentNullException("membershipProvider");
		}
		SPFormsAuthenticationProvider formsAuthenticationProviderFromContext = GetFormsAuthenticationProviderFromContext(context);
		if (membershipProvider != formsAuthenticationProviderFromContext.MembershipProvider)
		{
			throw new ArgumentException(null, "membershipProvider");
		}
		if (string.IsNullOrEmpty(roleProvider) != string.IsNullOrEmpty(formsAuthenticationProviderFromContext.RoleProvider) && !string.Equals(roleProvider, formsAuthenticationProviderFromContext.RoleProvider))
		{
			throw new ArgumentException(null, "roleProvider");
		}
	}

	private static SPFormsAuthenticationProvider GetFormsAuthenticationProviderFromContext(Uri context)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(context);
		if (settingsForContext == null)
		{
			ULS.SendTraceTag(2205123u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Could not get SPIisSettings for url '{0}'.", new object[1] { context });
			throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "IISSettingsNotFound", new object[0]), "context");
		}
		if (!settingsForContext.UseClaimsAuthentication || !settingsForContext.UseFormsClaimsAuthenticationProvider)
		{
			ULS.SendTraceTag(2205124u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Not in claims forms auth for url '{0}'.", new object[1] { context });
			throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "FormsNotEnabledForContext", new object[0]), "context");
		}
		return settingsForContext.FormsClaimsAuthenticationProvider;
	}
}
