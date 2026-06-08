using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server;

internal static class ClaimsHelper
{
	internal const char ProviderPrefixSeparator = ':';

	public static bool IsWindowsIssuedClaim(string claimRepresentation)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		if (string.IsNullOrEmpty(claimRepresentation))
		{
			throw new ArgumentNullException("claimRepresentation");
		}
		SPClaim val = SPClaimProviderManager.Local.DecodeClaim(claimRepresentation);
		SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(val.OriginalIssuer);
		return (int)issuerType == 119;
	}

	public static bool IsWindowsIssuedClaim(IClaimsIdentity identity)
	{
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		return ((IEnumerable<Claim>)identity.Claims).Where((Claim claim) => SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claim.ClaimType) && SPClaim.EqualClaimValues(claim.Value, SPIdentityProviderTypes.Windows)).Any();
	}

	public static string GetEncodedClaimForUserIdentity(IIdentity identity)
	{
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		return SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim(identity);
	}

	public static bool IsEncodedClaim(string claimRepresentation)
	{
		if (string.IsNullOrEmpty(claimRepresentation))
		{
			return false;
		}
		return SPClaimProviderManager.IsEncodedClaim(claimRepresentation);
	}

	public static SPPrincipalInfo ResolveAccount(SPSite site, SPWeb web, string userIdentifier)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (web != null && site.ID != web.Site.ID)
		{
			throw new ArgumentException($"The passed in web is not part of the passed in site. [WebId={web.ID}][Web.SiteId={web.Site.ID}][SiteId={site.ID}]");
		}
		if (!site.WebApplication.UseClaimsAuthentication)
		{
			userIdentifier = ConvertAccountToNonClaims(userIdentifier);
		}
		SPPrincipalInfo val = SPUtility.ResolvePrincipal(web ?? site.RootWeb, userIdentifier, (SPPrincipalType)1, (SPPrincipalSource)15, (SPUserCollection)null, false);
		if (val == null)
		{
			throw new InvalidOperationException("Cannot resolve user account " + userIdentifier);
		}
		return val;
	}

	public static string ConvertAccountToNonClaims(string account)
	{
		if (string.IsNullOrEmpty(account))
		{
			throw new ArgumentNullException("account");
		}
		if (SPClaimProviderManager.IsEncodedClaim(account))
		{
			return SPClaimProviderManager.Local.DecodeClaim(account).Value;
		}
		return account;
	}

	public static string ConvertAccountFormat(string account)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(account))
		{
			throw new ArgumentNullException("account");
		}
		if (IsEncodedClaim(account))
		{
			return account;
		}
		SPClaim val = null;
		if (account.Contains(':'))
		{
			string accountPrefix = SPUtility.GetProviderName(account);
			string accountName = SPUtility.GetAccountName(account);
			SPTrustedLoginProviderCollection trustedLoginProviders = SPSecurityTokenServiceManager.Local.TrustedLoginProviders;
			SPTrustedLoginProvider providerByName = ((SPTrustedProviderCollection<SPTrustedLoginProvider>)(object)trustedLoginProviders).GetProviderByName(accountPrefix);
			if ((SPPersistedObject)(object)providerByName != (SPPersistedObject)null)
			{
				val = SPClaimProviderManager.CreateUserClaim(accountName, (SPOriginalIssuerType)116, ((SPPersistedObject)providerByName).Name);
			}
			else
			{
				IEnumerable<string> source = from providerName in GetFarmFormsMembershipProviderNames()
					where 0 == string.Compare(providerName, accountPrefix, StringComparison.OrdinalIgnoreCase)
					select providerName;
				if (!source.Any())
				{
					throw new ArgumentException("Could not find membership provider " + accountPrefix);
				}
				val = SPClaimProviderManager.CreateUserClaim(accountName, (SPOriginalIssuerType)102, source.First());
			}
		}
		else
		{
			SPIdentifierTypes val2 = (SPIdentifierTypes)1;
			val = SPClaimProviderManager.Local.ConvertIdentifierToClaim(account, val2);
		}
		return val.ToEncodedString();
	}

	internal static string GetIdentityAccount(IIdentity identity, SPWebApplication webApp)
	{
		if (identity == null)
		{
			ULS.SendTraceWithCallStackTag(17659793u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "GetIdentityAccount; identity must not be null");
			throw new ArgumentNullException("identity");
		}
		if (!identity.IsAuthenticated)
		{
			ULS.SendTraceWithCallStackTag(17659794u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "GetIdentityAccount; identity must not be Generic.");
			throw new ArgumentException("GetIdentityAccount; identity must not be Generic.");
		}
		string text = identity.Name;
		if (identity is IClaimsIdentity)
		{
			text = GetEncodedClaimForUserIdentity(identity);
			if (!webApp.UseClaimsAuthentication)
			{
				text = ConvertAccountToNonClaims(text);
			}
		}
		else if (identity is WindowsIdentity && webApp.UseClaimsAuthentication)
		{
			text = SPActiveDirectoryClaimProvider.CreateUserClaim(identity.Name).ToEncodedString();
		}
		return text;
	}

	internal static ISet<string> GetIdentityEncodedClaims(IIdentity identity)
	{
		ULS.SendTraceTag(17659795u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Entered GetIdentityEncodedClaims for Identity (name={0}, isAuthenticated={1}, authenticationType={2})", PIIUtility.FormatForPIIScrub(identity.Name), identity.IsAuthenticated, identity.AuthenticationType);
		IIdentity identity2 = identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity2 is IClaimsIdentity) ? identity2 : null);
		if (val != null)
		{
			return (from e in ((IEnumerable<Claim>)val.Claims).Select(delegate(Claim c)
				{
					//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
					//IL_00b2: Expected O, but got Unknown
					if (c.ClaimType.Equals(SPClaimTypes.UserIdentifier))
					{
						return SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim(identity);
					}
					if (c.ClaimType.Equals("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name") || c.ClaimType.Equals(SPClaimTypes.TokenReference) || c.ClaimType.Equals("http://schemas.microsoft.com/ws/2008/06/identity/claims/authenticationmethod") || c.ClaimType.Equals("http://schemas.microsoft.com/ws/2008/06/identity/claims/authenticationinstant"))
					{
						return (string)null;
					}
					string text = (SPOriginalIssuers.IsValidIssuer(c.OriginalIssuer) ? c.OriginalIssuer : SPOriginalIssuers.Format((SPOriginalIssuerType)99, c.OriginalIssuer));
					try
					{
						return SPClaimProviderManager.Local.EncodeClaim(new SPClaim(c.ClaimType, c.Value, c.ValueType, text));
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(17659796u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Failed to encode claim with claimType={0}", c.ClaimType);
						return (string)null;
					}
				})
				where !string.IsNullOrEmpty(e)
				select e).ToSet(StringComparer.OrdinalIgnoreCase);
		}
		if (identity is WindowsIdentity windowsIdentity)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			hashSet.Add(SPClaimProviderManager.Local.EncodeClaim(SPActiveDirectoryClaimProvider.CreateUserClaim(identity.Name)));
			HashSet<string> hashSet2 = hashSet;
			hashSet2.UnionWith(from si in windowsIdentity.Groups.OfType<SecurityIdentifier>()
				where si.IsAccountSid()
				select SPClaimProviderManager.Local.EncodeClaim(SPActiveDirectoryClaimProvider.CreateSecurityGroupClaim(si.ToString())));
			return hashSet2;
		}
		ULS.SendTraceTag(17659797u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Failed to retrieve claims for Identity (name={0}, isAuthenticated={1}, authenticationType={2})", PIIUtility.FormatForPIIScrub(identity.Name), identity.IsAuthenticated, identity.AuthenticationType);
		return null;
	}

	private static IEnumerable<string> GetFarmFormsMembershipProviderNames()
	{
		SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>();
		List<string> list = new List<string>();
		if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
		{
			foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)value.WebApplications)
			{
				foreach (SPIisSettings value2 in item.IisSettings.Values)
				{
					if (value2 != null && value2.UseClaimsAuthentication && value2.UseFormsClaimsAuthenticationProvider && !string.IsNullOrEmpty(value2.FormsClaimsAuthenticationProvider.MembershipProvider))
					{
						list.Add(value2.FormsClaimsAuthenticationProvider.MembershipProvider);
					}
				}
			}
		}
		return list.ToArray();
	}

	internal static string GetFormsAuthenticationProviderName(Uri context, SPUrlZone zone)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<SPUrlZone, SPIisSettings> iisSettings = SPWebApplication.Lookup(context).IisSettings;
		SPIisSettings val = iisSettings[zone];
		if (val != null && val.FormsClaimsAuthenticationProvider != null && val.UseClaimsAuthentication && val.UseFormsClaimsAuthenticationProvider)
		{
			return val.FormsClaimsAuthenticationProvider.MembershipProvider;
		}
		return string.Empty;
	}

	internal static bool IsIdentityClaim(SPClaim claim)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		bool result = false;
		SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(claim.OriginalIssuer);
		if (SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claim.ClaimType) && ((int)issuerType == 119 || (int)issuerType == 102))
		{
			result = true;
		}
		else if ((int)issuerType == 116)
		{
			string text = null;
			SPSecurityTokenServiceManager val = null;
			SPTrustedLoginProvider val2 = null;
			if ((text = SPOriginalIssuers.GetIssuerIdentifier(claim.OriginalIssuer)) != null && !string.IsNullOrEmpty(text) && !((SPPersistedObject)(object)(val = SPSecurityTokenServiceManager.Local) == (SPPersistedObject)null) && !((SPPersistedObject)(object)(val2 = ((SPTrustedProviderCollection<SPTrustedLoginProvider>)(object)val.TrustedLoginProviders).GetProviderByName(text)) == (SPPersistedObject)null) && SPClaimTypes.Equals(((SPLoginProviderBase)val2).IdentityClaimTypeInformation.MappedClaimType, claim.ClaimType))
			{
				result = true;
			}
		}
		return result;
	}

	public static string ToEncodedClaim(this SPUser user)
	{
		return SPClaimProviderManager.Local.EncodeClaim(SPClaimProviderManager.Local.ConvertSPUserToClaim(user));
	}

	public static bool IsIdentityClaim(this SPUser user)
	{
		return IsIdentityClaim(SPClaimProviderManager.Local.ConvertSPUserToClaim(user));
	}

	public static bool MatchesAuthnModeForSite(this SPUser user, SPSite site)
	{
		return site.WebApplication.UseClaimsAuthentication == SPClaimProviderManager.IsEncodedClaim(((SPPrincipal)user).LoginName);
	}
}
