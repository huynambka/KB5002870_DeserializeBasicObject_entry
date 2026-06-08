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

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x02003891 RID: 14481
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPAppPrincipalInfo
	{
		// Token: 0x0602183C RID: 137276 RVA: 0x00BB0A70 File Offset: 0x00BAEC70
		public SPAppPrincipalInfo(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			name = SPAppPrincipalInfo.NormalizeAppIdentifier(name);
			this.Name = name;
		}

		// Token: 0x0602183D RID: 137277 RVA: 0x00BB0A9C File Offset: 0x00BAEC9C
		public SPAppPrincipalInfo(SPAppPrincipalIdentifier appPrincipalIdentifier)
		{
			if (appPrincipalIdentifier == null)
			{
				throw new ArgumentNullException("appPrincipalIdentifier");
			}
			string encodedNameIdentifier = appPrincipalIdentifier.EncodedNameIdentifier;
			if (!SPClaimEncodingManager.IsEncodedClaim(encodedNameIdentifier))
			{
				ULS.SendTraceTag(3526882U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "The encodedNameIdentifier {0} is not encoded claim.", new object[] { encodedNameIdentifier });
				throw SPUtility.GetStandardArgumentException("appPrincipalIdentifier");
			}
			if (encodedNameIdentifier.IndexOf("<RealmPlaceHolder>", StringComparison.Ordinal) >= 0)
			{
				ULS.SendTraceTag(3526883U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "There is RealmPlaceHolder in encodedNameIdentifier {0}.", new object[] { encodedNameIdentifier });
				throw SPUtility.GetStandardArgumentException("appPrincipalIdentifier");
			}
			if (encodedNameIdentifier.IndexOf('@') < 0)
			{
				ULS.SendTraceTag(3526912U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "There is no RealmSeparator in encodedNameIdentifier {0}.", new object[] { encodedNameIdentifier });
				throw SPUtility.GetStandardArgumentException("appPrincipalIdentifier");
			}
			this.Name = SPAppPrincipalInfo.NormalizeAppIdentifier(appPrincipalIdentifier.EncodedNameIdentifier);
		}

		// Token: 0x1700A89F RID: 43167
		// (get) Token: 0x0602183E RID: 137278 RVA: 0x00BB0B7E File Offset: 0x00BAED7E
		// (set) Token: 0x0602183F RID: 137279 RVA: 0x00BB0B86 File Offset: 0x00BAED86
		public string Name { get; private set; }

		// Token: 0x1700A8A0 RID: 43168
		// (get) Token: 0x06021840 RID: 137280 RVA: 0x00BB0B8F File Offset: 0x00BAED8F
		// (set) Token: 0x06021841 RID: 137281 RVA: 0x00BB0B97 File Offset: 0x00BAED97
		public string Title { get; internal set; }

		// Token: 0x1700A8A1 RID: 43169
		// (get) Token: 0x06021842 RID: 137282 RVA: 0x00BB0BA0 File Offset: 0x00BAEDA0
		// (set) Token: 0x06021843 RID: 137283 RVA: 0x00BB0BA8 File Offset: 0x00BAEDA8
		public Uri RedirectUrl { get; internal set; }

		// Token: 0x1700A8A2 RID: 43170
		// (get) Token: 0x06021844 RID: 137284 RVA: 0x00BB0BB1 File Offset: 0x00BAEDB1
		// (set) Token: 0x06021845 RID: 137285 RVA: 0x00BB0BB9 File Offset: 0x00BAEDB9
		public string DelegateAppId { get; internal set; }

		// Token: 0x1700A8A3 RID: 43171
		// (get) Token: 0x06021846 RID: 137286 RVA: 0x00BB0BC2 File Offset: 0x00BAEDC2
		// (set) Token: 0x06021847 RID: 137287 RVA: 0x00BB0BD3 File Offset: 0x00BAEDD3
		internal bool IsInternalDirectoryOnlyApp
		{
			get
			{
				return (32 & this.Flag) != 0;
			}
			set
			{
				if (value)
				{
					this.Flag |= 32;
					return;
				}
				this.Flag &= -33;
			}
		}

		// Token: 0x1700A8A4 RID: 43172
		// (get) Token: 0x06021848 RID: 137288 RVA: 0x00BB0BF7 File Offset: 0x00BAEDF7
		internal bool IsLinkedToDevTenant
		{
			get
			{
				return (64 & this.Flag) != 0;
			}
		}

		// Token: 0x1700A8A5 RID: 43173
		// (get) Token: 0x06021849 RID: 137289 RVA: 0x00BB0C08 File Offset: 0x00BAEE08
		public ReadOnlyCollection<string> EndpointAuthorities
		{
			get
			{
				if (this.m_endpointAuthorities == null)
				{
					this.m_endpointAuthorities = new List<string>();
				}
				return this.m_endpointAuthorities.AsReadOnly();
			}
		}

		// Token: 0x0602184A RID: 137290 RVA: 0x00BB0C28 File Offset: 0x00BAEE28
		internal string GetCommaSeparatedEndpointAuthorities()
		{
			return SPAppPrincipalInfo.GetCommaSeparatedEndpointAuthorities(this.m_endpointAuthorities);
		}

		// Token: 0x0602184B RID: 137291 RVA: 0x00BB0C38 File Offset: 0x00BAEE38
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

		// Token: 0x0602184C RID: 137292 RVA: 0x00BB0C94 File Offset: 0x00BAEE94
		internal void SetEndpointAuthoritiesFromCommaSeparatedEndpointAuthorities(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				this.m_endpointAuthorities = null;
				return;
			}
			foreach (string text in value.Split(new char[] { ',' }))
			{
				string text2 = text.Trim();
				this.AddEndpointAuthority(text2);
			}
		}

		// Token: 0x0602184D RID: 137293 RVA: 0x00BB0CEC File Offset: 0x00BAEEEC
		internal static List<string> ParseCommaSeparatedEndpointAuthorities(string value)
		{
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(value))
			{
				foreach (string text in value.Split(new char[] { ',' }))
				{
					string text2 = text.Trim();
					if (!string.IsNullOrEmpty(text2))
					{
						list.Add(SPAppPrincipalInfo.GetEndpointAuthorityFromUrlOrEndpointAuthority(text2));
					}
				}
			}
			return list;
		}

		// Token: 0x0602184E RID: 137294 RVA: 0x00BB0D54 File Offset: 0x00BAEF54
		internal void AddEndpointAuthority(string value)
		{
			if (!string.IsNullOrWhiteSpace(value))
			{
				string endpointAuthorityFromUrlOrEndpointAuthority = SPAppPrincipalInfo.GetEndpointAuthorityFromUrlOrEndpointAuthority(value);
				if (endpointAuthorityFromUrlOrEndpointAuthority.IndexOf(',') >= 0)
				{
					throw SPUtility.GetStandardArgumentException("value");
				}
				if (this.m_endpointAuthorities == null)
				{
					this.m_endpointAuthorities = new List<string>();
				}
				this.m_endpointAuthorities.Add(endpointAuthorityFromUrlOrEndpointAuthority);
			}
		}

		// Token: 0x0602184F RID: 137295 RVA: 0x00BB0DA8 File Offset: 0x00BAEFA8
		internal void AddEndpointAuthorities(IEnumerable<string> authorities)
		{
			if (authorities == null)
			{
				throw new ArgumentNullException("authorities");
			}
			foreach (string text in authorities)
			{
				this.AddEndpointAuthority(text);
			}
		}

		// Token: 0x06021850 RID: 137296 RVA: 0x00BB0E00 File Offset: 0x00BAF000
		internal bool DoesEndpointMatchAuthority(Uri uri)
		{
			if (uri == null || !uri.IsAbsoluteUri || this.m_endpointAuthorities == null)
			{
				return false;
			}
			foreach (string text in this.m_endpointAuthorities)
			{
				if (string.Equals(text, uri.Authority, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06021851 RID: 137297 RVA: 0x00BB0E80 File Offset: 0x00BAF080
		internal void ClearEndpointAuthorities()
		{
			this.m_endpointAuthorities = new List<string>();
		}

		// Token: 0x06021852 RID: 137298 RVA: 0x00BB0E90 File Offset: 0x00BAF090
		internal bool IsAllowedRedirectUri(Uri uri, RedirectUriValidationOptions options)
		{
			if (uri == null || !uri.IsAbsoluteUri)
			{
				return false;
			}
			if ((((options & RedirectUriValidationOptions.AllowHttp) == RedirectUriValidationOptions.AllowHttp && uri.Scheme == Uri.UriSchemeHttp) || ((options & RedirectUriValidationOptions.AllowHttps) == RedirectUriValidationOptions.AllowHttps && uri.Scheme == Uri.UriSchemeHttps) || (options & RedirectUriValidationOptions.AllowAnyScheme) == RedirectUriValidationOptions.AllowAnyScheme) && this.m_endpointAuthorities != null)
			{
				for (int i = 0; i < this.m_endpointAuthorities.Count; i++)
				{
					if (string.Equals(this.m_endpointAuthorities[i], uri.Authority, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			return this.RedirectUrl != null && string.Equals(this.RedirectUrl.Authority, uri.Authority, StringComparison.OrdinalIgnoreCase) && string.Equals(this.RedirectUrl.Scheme, uri.Scheme, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06021853 RID: 137299 RVA: 0x00BB0F63 File Offset: 0x00BAF163
		internal bool IsAllowedRedirectUri(Uri uri)
		{
			return this.IsAllowedRedirectUri(uri, RedirectUriValidationOptions.AllowAnyScheme);
		}

		// Token: 0x1700A8A6 RID: 43174
		// (get) Token: 0x06021854 RID: 137300 RVA: 0x00BB0F6D File Offset: 0x00BAF16D
		// (set) Token: 0x06021855 RID: 137301 RVA: 0x00BB0F75 File Offset: 0x00BAF175
		internal int Flag { get; set; }

		// Token: 0x1700A8A7 RID: 43175
		// (get) Token: 0x06021856 RID: 137302 RVA: 0x00BB0F7E File Offset: 0x00BAF17E
		// (set) Token: 0x06021857 RID: 137303 RVA: 0x00BB0F86 File Offset: 0x00BAF186
		internal Guid SiteId { get; set; }

		// Token: 0x1700A8A8 RID: 43176
		// (get) Token: 0x06021858 RID: 137304 RVA: 0x00BB0F8F File Offset: 0x00BAF18F
		// (set) Token: 0x06021859 RID: 137305 RVA: 0x00BB0F97 File Offset: 0x00BAF197
		internal int SiteAppPrincipalId { get; set; }

		// Token: 0x1700A8A9 RID: 43177
		// (get) Token: 0x0602185A RID: 137306 RVA: 0x00BB0FA0 File Offset: 0x00BAF1A0
		// (set) Token: 0x0602185B RID: 137307 RVA: 0x00BB0FA8 File Offset: 0x00BAF1A8
		internal SPAppPrincipalInfoSource Source { get; set; }

		// Token: 0x0602185C RID: 137308 RVA: 0x00BB0FB4 File Offset: 0x00BAF1B4
		internal void CopyFrom(SPAppPrincipalInfo other)
		{
			if (this.Name != other.Name)
			{
				throw new InvalidOperationException();
			}
			this.Title = other.Title;
			this.RedirectUrl = other.RedirectUrl;
			this.m_endpointAuthorities = new List<string>();
			this.m_endpointAuthorities.AddRange(other.EndpointAuthorities);
			this.Flag = other.Flag;
			this.Source |= other.Source;
		}

		// Token: 0x0602185D RID: 137309 RVA: 0x00BB1030 File Offset: 0x00BAF230
		internal SPAppPrincipal ToAppPrincipal(SPServiceContext serviceContext)
		{
			SPAppPrincipalIdentityProvider identityProviderForEncodedAppIdentifier = SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(this.Name);
			string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(this.Name);
			return SPAppPrincipalManager.GetManager(serviceContext).LookupAppPrincipal(identityProviderForEncodedAppIdentifier, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(clientIdFromAppPrincipalEncodedClaim));
		}

		// Token: 0x0602185E RID: 137310 RVA: 0x00BB1069 File Offset: 0x00BAF269
		internal static string NormalizeAppIdentifier(string appId)
		{
			return SPAppPrincipalInfo.NormalizeAppIdentifier(null, appId, false);
		}

		// Token: 0x0602185F RID: 137311 RVA: 0x00BB1073 File Offset: 0x00BAF273
		internal static string NormalizeAppIdentifier(SPServiceContext serviceContext, string appId)
		{
			return SPAppPrincipalInfo.NormalizeAppIdentifier(serviceContext, appId, false);
		}

		// Token: 0x06021860 RID: 137312 RVA: 0x00BB1080 File Offset: 0x00BAF280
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
				SPAppPrincipalIdentityProvider spappPrincipalIdentityProvider = fallbackIdentityProvider;
				if (spappPrincipalIdentityProvider == null)
				{
					spappPrincipalIdentityProvider = SPAppPrincipalIdentityProvider.External;
				}
				string text = "<RealmPlaceHolder>";
				if (null != serviceContext)
				{
					text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
				}
				appId = spappPrincipalIdentityProvider.BuildEncodedClaimValue(appId, text);
			}
			return appId.ToLowerInvariant();
		}

		// Token: 0x06021861 RID: 137313 RVA: 0x00BB10E0 File Offset: 0x00BAF2E0
		internal static string NormalizeAppIdentifier(SPServiceContext serviceContext, string appId, bool useInternalProviderIfNotEncodedClaim)
		{
			SPAppPrincipalIdentityProvider spappPrincipalIdentityProvider = SPAppPrincipalIdentityProvider.External;
			if (useInternalProviderIfNotEncodedClaim && !SPClaimEncodingManager.IsEncodedClaim(appId))
			{
				spappPrincipalIdentityProvider = SPAppPrincipalIdentityProvider.Internal;
			}
			return SPAppPrincipalInfo.NormalizeAppIdentifier(serviceContext, appId, spappPrincipalIdentityProvider);
		}

		// Token: 0x06021862 RID: 137314 RVA: 0x00BB110C File Offset: 0x00BAF30C
		internal static SPAppPrincipalIdentityProvider GetIdentityProviderForEncodedAppIdentifier(string appId)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			SPAppPrincipalIdentityProvider spappPrincipalIdentityProvider = SPAppPrincipalIdentityProvider.External;
			if (SPClaimEncodingManager.IsEncodedClaim(appId))
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(appId);
				if (!string.IsNullOrEmpty(spclaim.OriginalIssuer) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.TrustedProvider, spclaim.OriginalIssuer))
				{
					string issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(spclaim.OriginalIssuer);
					if (string.Equals(issuerIdentifier, "ms.sp.int", StringComparison.OrdinalIgnoreCase))
					{
						spappPrincipalIdentityProvider = SPAppPrincipalIdentityProvider.Internal;
					}
					else if (string.Equals(issuerIdentifier, "ms.sp.ntv", StringComparison.OrdinalIgnoreCase))
					{
						spappPrincipalIdentityProvider = SPAppPrincipalIdentityProvider.Native;
					}
				}
			}
			return spappPrincipalIdentityProvider;
		}

		// Token: 0x06021863 RID: 137315 RVA: 0x00BB1194 File Offset: 0x00BAF394
		internal static bool IsInternalAppPrincipal(string appId)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			if (SPClaimEncodingManager.IsEncodedClaim(appId))
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(appId);
				if (!string.IsNullOrEmpty(spclaim.OriginalIssuer) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.TrustedProvider, spclaim.OriginalIssuer) && SPOriginalIssuers.GetIssuerIdentifier(spclaim.OriginalIssuer) == "ms.sp.int")
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06021864 RID: 137316 RVA: 0x00BB11F9 File Offset: 0x00BAF3F9
		internal static Uri CreateUri(string url)
		{
			if (string.IsNullOrWhiteSpace(url))
			{
				return null;
			}
			return new Uri(url, UriKind.Absolute);
		}

		// Token: 0x06021865 RID: 137317 RVA: 0x00BB120C File Offset: 0x00BAF40C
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

		// Token: 0x06021866 RID: 137318 RVA: 0x00BB1258 File Offset: 0x00BAF458
		internal void EnsureAppPrincipalRealm(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (this.Name.IndexOf("<RealmPlaceHolder>", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				SPServiceContext context = SPServiceContext.GetContext(web.Site);
				this.Name = SPAppPrincipalInfo.BuildEncodeClaim(this.Name, context);
			}
		}

		// Token: 0x06021867 RID: 137319 RVA: 0x00BB12A5 File Offset: 0x00BAF4A5
		internal void EnsureAppPrincipalRealm(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			if (this.Name.IndexOf("<RealmPlaceHolder>", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				this.Name = SPAppPrincipalInfo.BuildEncodeClaim(this.Name, serviceContext);
			}
		}

		// Token: 0x06021868 RID: 137320 RVA: 0x00BB12E4 File Offset: 0x00BAF4E4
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
			SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(appIdentifier);
			SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, spclaim.Value);
			string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
			spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents(spapplicationPrincipalName.ApplicationIdentifier, spapplicationPrincipalName.EndpointHostname, text);
			string text2 = spapplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationRealm);
			SPAppPrincipalIdentityProvider appPrincipalIdentityProviderForOriginalIssuer = SPAppPrincipalIdentityProvider.GetAppPrincipalIdentityProviderForOriginalIssuer(spclaim.OriginalIssuer);
			return appPrincipalIdentityProviderForOriginalIssuer.BuildEncodedClaimValue(text2);
		}

		// Token: 0x06021869 RID: 137321 RVA: 0x00BB1364 File Offset: 0x00BAF564
		internal static string GetClientIdFromAppPrincipalEncodedClaim(string encodedAppPrincipalClaim)
		{
			if (string.IsNullOrEmpty(encodedAppPrincipalClaim))
			{
				throw new ArgumentNullException("encodedAppPrincipalClaim");
			}
			if (SPClaimEncodingManager.IsEncodedClaim(encodedAppPrincipalClaim))
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(encodedAppPrincipalClaim);
				SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, spclaim.Value);
				return spapplicationPrincipalName.ApplicationIdentifier;
			}
			return encodedAppPrincipalClaim;
		}

		// Token: 0x0401B05B RID: 110683
		internal const string RealmPlaceHolder = "<RealmPlaceHolder>";

		// Token: 0x0401B05C RID: 110684
		private const char AuthoritySeparator = ',';

		// Token: 0x0401B05D RID: 110685
		internal const int InvalidSiteAppPrincipalId = 0;

		// Token: 0x0401B05E RID: 110686
		private List<string> m_endpointAuthorities;
	}
}
