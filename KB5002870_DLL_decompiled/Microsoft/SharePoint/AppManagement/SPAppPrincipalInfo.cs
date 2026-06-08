using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.AppManagement;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPAppPrincipalInfo
{
	internal const string RealmPlaceHolder = "<RealmPlaceHolder>";

	private const char AuthoritySeparator = ',';

	internal const int InvalidSiteAppPrincipalId = 0;

	private List<string> m_endpointAuthorities;

	public string Name { get; private set; }

	public string Title { get; internal set; }

	public Uri RedirectUrl { get; internal set; }

	public string DelegateAppId { get; internal set; }

	internal bool IsInternalDirectoryOnlyApp
	{
		get
		{
			return (0x20 & Flag) != 0;
		}
		set
		{
			if (value)
			{
				Flag |= 32;
			}
			else
			{
				Flag &= -33;
			}
		}
	}

	internal bool IsLinkedToDevTenant => (0x40 & Flag) != 0;

	public ReadOnlyCollection<string> EndpointAuthorities
	{
		get
		{
			if (m_endpointAuthorities == null)
			{
				m_endpointAuthorities = new List<string>();
			}
			return m_endpointAuthorities.AsReadOnly();
		}
	}

	internal int Flag { get; set; }

	internal Guid SiteId { get; set; }

	internal int SiteAppPrincipalId { get; set; }

	internal SPAppPrincipalInfoSource Source { get; set; }

	public SPAppPrincipalInfo(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		name = NormalizeAppIdentifier(name);
		Name = name;
	}

	public SPAppPrincipalInfo(SPAppPrincipalIdentifier appPrincipalIdentifier)
	{
		if (appPrincipalIdentifier == null)
		{
			throw new ArgumentNullException("appPrincipalIdentifier");
		}
		string encodedNameIdentifier = appPrincipalIdentifier.EncodedNameIdentifier;
		if (!SPClaimEncodingManager.IsEncodedClaim(encodedNameIdentifier))
		{
			ULS.SendTraceTag(3526882u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "The encodedNameIdentifier {0} is not encoded claim.", encodedNameIdentifier);
			throw SPUtility.GetStandardArgumentException("appPrincipalIdentifier");
		}
		if (encodedNameIdentifier.IndexOf("<RealmPlaceHolder>", StringComparison.Ordinal) >= 0)
		{
			ULS.SendTraceTag(3526883u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "There is RealmPlaceHolder in encodedNameIdentifier {0}.", encodedNameIdentifier);
			throw SPUtility.GetStandardArgumentException("appPrincipalIdentifier");
		}
		if (encodedNameIdentifier.IndexOf('@') < 0)
		{
			ULS.SendTraceTag(3526912u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "There is no RealmSeparator in encodedNameIdentifier {0}.", encodedNameIdentifier);
			throw SPUtility.GetStandardArgumentException("appPrincipalIdentifier");
		}
		Name = NormalizeAppIdentifier(appPrincipalIdentifier.EncodedNameIdentifier);
	}

	internal string GetCommaSeparatedEndpointAuthorities()
	{
		return GetCommaSeparatedEndpointAuthorities(m_endpointAuthorities);
	}

	internal static string GetCommaSeparatedEndpointAuthorities(IList<string> endpointAuthorities)
	{
		if (endpointAuthorities == null || endpointAuthorities.Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < endpointAuthorities.Count; i++)
		{
			stringBuilder.Append(endpointAuthorities[i]);
			if (i != endpointAuthorities.Count - 1)
			{
				stringBuilder.Append(',');
			}
		}
		return stringBuilder.ToString();
	}

	internal void SetEndpointAuthoritiesFromCommaSeparatedEndpointAuthorities(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			m_endpointAuthorities = null;
			return;
		}
		string[] array = value.Split(',');
		foreach (string text in array)
		{
			string value2 = text.Trim();
			AddEndpointAuthority(value2);
		}
	}

	internal static List<string> ParseCommaSeparatedEndpointAuthorities(string value)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(value))
		{
			string[] array = value.Split(',');
			foreach (string text in array)
			{
				string value2 = text.Trim();
				if (!string.IsNullOrEmpty(value2))
				{
					list.Add(GetEndpointAuthorityFromUrlOrEndpointAuthority(value2));
				}
			}
		}
		return list;
	}

	internal void AddEndpointAuthority(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			string endpointAuthorityFromUrlOrEndpointAuthority = GetEndpointAuthorityFromUrlOrEndpointAuthority(value);
			if (endpointAuthorityFromUrlOrEndpointAuthority.IndexOf(',') >= 0)
			{
				throw SPUtility.GetStandardArgumentException("value");
			}
			if (m_endpointAuthorities == null)
			{
				m_endpointAuthorities = new List<string>();
			}
			m_endpointAuthorities.Add(endpointAuthorityFromUrlOrEndpointAuthority);
		}
	}

	internal void AddEndpointAuthorities(IEnumerable<string> authorities)
	{
		if (authorities == null)
		{
			throw new ArgumentNullException("authorities");
		}
		foreach (string authority in authorities)
		{
			AddEndpointAuthority(authority);
		}
	}

	internal bool DoesEndpointMatchAuthority(Uri uri)
	{
		if (uri == null || !uri.IsAbsoluteUri || m_endpointAuthorities == null)
		{
			return false;
		}
		foreach (string endpointAuthority in m_endpointAuthorities)
		{
			if (string.Equals(endpointAuthority, uri.Authority, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	internal void ClearEndpointAuthorities()
	{
		m_endpointAuthorities = new List<string>();
	}

	internal bool IsAllowedRedirectUri(Uri uri, RedirectUriValidationOptions options)
	{
		if (uri == null || !uri.IsAbsoluteUri)
		{
			return false;
		}
		if ((((options & RedirectUriValidationOptions.AllowHttp) == RedirectUriValidationOptions.AllowHttp && uri.Scheme == Uri.UriSchemeHttp) || ((options & RedirectUriValidationOptions.AllowHttps) == RedirectUriValidationOptions.AllowHttps && uri.Scheme == Uri.UriSchemeHttps) || (options & RedirectUriValidationOptions.AllowAnyScheme) == RedirectUriValidationOptions.AllowAnyScheme) && m_endpointAuthorities != null)
		{
			for (int i = 0; i < m_endpointAuthorities.Count; i++)
			{
				if (string.Equals(m_endpointAuthorities[i], uri.Authority, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		if (RedirectUrl != null && string.Equals(RedirectUrl.Authority, uri.Authority, StringComparison.OrdinalIgnoreCase) && string.Equals(RedirectUrl.Scheme, uri.Scheme, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	internal bool IsAllowedRedirectUri(Uri uri)
	{
		return IsAllowedRedirectUri(uri, RedirectUriValidationOptions.AllowAnyScheme);
	}

	internal void CopyFrom(SPAppPrincipalInfo other)
	{
		if (Name != other.Name)
		{
			throw new InvalidOperationException();
		}
		Title = other.Title;
		RedirectUrl = other.RedirectUrl;
		m_endpointAuthorities = new List<string>();
		m_endpointAuthorities.AddRange(other.EndpointAuthorities);
		Flag = other.Flag;
		Source |= other.Source;
	}

	internal SPAppPrincipal ToAppPrincipal(SPServiceContext serviceContext)
	{
		SPAppPrincipalIdentityProvider identityProviderForEncodedAppIdentifier = GetIdentityProviderForEncodedAppIdentifier(Name);
		string clientIdFromAppPrincipalEncodedClaim = GetClientIdFromAppPrincipalEncodedClaim(Name);
		return SPAppPrincipalManager.GetManager(serviceContext).LookupAppPrincipal(identityProviderForEncodedAppIdentifier, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(clientIdFromAppPrincipalEncodedClaim));
	}

	internal static string NormalizeAppIdentifier(string appId)
	{
		return NormalizeAppIdentifier(null, appId, useInternalProviderIfNotEncodedClaim: false);
	}

	internal static string NormalizeAppIdentifier(SPServiceContext serviceContext, string appId)
	{
		return NormalizeAppIdentifier(serviceContext, appId, useInternalProviderIfNotEncodedClaim: false);
	}

	private static string NormalizeAppIdentifier(SPServiceContext serviceContext, string appId, SPAppPrincipalIdentityProvider fallbackIdentityProvider)
	{
		if (string.IsNullOrEmpty(appId))
		{
			return appId;
		}
		if (null == serviceContext)
		{
			serviceContext = SPServiceContext.Current;
		}
		if (!SPClaimEncodingManager.IsEncodedClaim(appId))
		{
			SPAppPrincipalIdentityProvider sPAppPrincipalIdentityProvider = fallbackIdentityProvider;
			if (sPAppPrincipalIdentityProvider == null)
			{
				sPAppPrincipalIdentityProvider = SPAppPrincipalIdentityProvider.External;
			}
			string realm = "<RealmPlaceHolder>";
			if (null != serviceContext)
			{
				realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
			}
			appId = sPAppPrincipalIdentityProvider.BuildEncodedClaimValue(appId, realm);
		}
		return appId.ToLowerInvariant();
	}

	internal static string NormalizeAppIdentifier(SPServiceContext serviceContext, string appId, bool useInternalProviderIfNotEncodedClaim)
	{
		SPAppPrincipalIdentityProvider fallbackIdentityProvider = SPAppPrincipalIdentityProvider.External;
		if (useInternalProviderIfNotEncodedClaim && !SPClaimEncodingManager.IsEncodedClaim(appId))
		{
			fallbackIdentityProvider = SPAppPrincipalIdentityProvider.Internal;
		}
		return NormalizeAppIdentifier(serviceContext, appId, fallbackIdentityProvider);
	}

	internal static SPAppPrincipalIdentityProvider GetIdentityProviderForEncodedAppIdentifier(string appId)
	{
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		SPAppPrincipalIdentityProvider result = SPAppPrincipalIdentityProvider.External;
		if (SPClaimEncodingManager.IsEncodedClaim(appId))
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(appId);
			if (!string.IsNullOrEmpty(sPClaim.OriginalIssuer) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.TrustedProvider, sPClaim.OriginalIssuer))
			{
				string issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(sPClaim.OriginalIssuer);
				if (string.Equals(issuerIdentifier, "ms.sp.int", StringComparison.OrdinalIgnoreCase))
				{
					result = SPAppPrincipalIdentityProvider.Internal;
				}
				else if (string.Equals(issuerIdentifier, "ms.sp.ntv", StringComparison.OrdinalIgnoreCase))
				{
					result = SPAppPrincipalIdentityProvider.Native;
				}
			}
		}
		return result;
	}

	internal static bool IsInternalAppPrincipal(string appId)
	{
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		if (SPClaimEncodingManager.IsEncodedClaim(appId))
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(appId);
			if (!string.IsNullOrEmpty(sPClaim.OriginalIssuer) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.TrustedProvider, sPClaim.OriginalIssuer) && SPOriginalIssuers.GetIssuerIdentifier(sPClaim.OriginalIssuer) == "ms.sp.int")
			{
				return true;
			}
		}
		return false;
	}

	internal static Uri CreateUri(string url)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return null;
		}
		return new Uri(url, UriKind.Absolute);
	}

	internal static string GetEndpointAuthorityFromUrlOrEndpointAuthority(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentNullException("value");
		}
		if (value.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || value.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
		{
			Uri uri = new Uri(value, UriKind.Absolute);
			return uri.Authority;
		}
		return value;
	}

	internal void EnsureAppPrincipalRealm(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (Name.IndexOf("<RealmPlaceHolder>", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			SPServiceContext context = SPServiceContext.GetContext(web.Site);
			Name = BuildEncodeClaim(Name, context);
		}
	}

	internal void EnsureAppPrincipalRealm(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (Name.IndexOf("<RealmPlaceHolder>", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			Name = BuildEncodeClaim(Name, serviceContext);
		}
	}

	internal static string BuildEncodeClaim(string appIdentifier, SPServiceContext serviceContext)
	{
		if (string.IsNullOrEmpty(appIdentifier))
		{
			throw new ArgumentNullException("appIdentifier");
		}
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(appIdentifier);
		SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, sPClaim.Value);
		string realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
		sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents(sPApplicationPrincipalName.ApplicationIdentifier, sPApplicationPrincipalName.EndpointHostname, realm);
		string nameIdentifier = sPApplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationRealm);
		SPAppPrincipalIdentityProvider appPrincipalIdentityProviderForOriginalIssuer = SPAppPrincipalIdentityProvider.GetAppPrincipalIdentityProviderForOriginalIssuer(sPClaim.OriginalIssuer);
		return appPrincipalIdentityProviderForOriginalIssuer.BuildEncodedClaimValue(nameIdentifier);
	}

	internal static string GetClientIdFromAppPrincipalEncodedClaim(string encodedAppPrincipalClaim)
	{
		if (string.IsNullOrEmpty(encodedAppPrincipalClaim))
		{
			throw new ArgumentNullException("encodedAppPrincipalClaim");
		}
		if (SPClaimEncodingManager.IsEncodedClaim(encodedAppPrincipalClaim))
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(encodedAppPrincipalClaim);
			SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, sPClaim.Value);
			return sPApplicationPrincipalName.ApplicationIdentifier;
		}
		return encodedAppPrincipalClaim;
	}
}
