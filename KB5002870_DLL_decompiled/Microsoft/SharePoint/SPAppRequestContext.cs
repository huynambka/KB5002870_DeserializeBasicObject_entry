using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppRequestContext
{
	private const string SPAppRequestContextThreadContextKey = "_Microsoft.SharePoint.SPAppRequestContext_";

	private static readonly Guid throwUnauthorizedWhenTenantPermissionsNotFoundKillSwitch = new Guid("{D5240D53-E5E3-4893-9597-5C8EC7F1C1DF}");

	internal static readonly Guid DemandShapingScoreKillSwitchId = new Guid("b160ed96-ad87-4666-8399-166ffb2bae74");

	private bool m_tenantPermissionsInited;

	private SPAppPrincipalWithTenantPermissions m_tenantPermissions;

	private SPSiteSubscriptionIdentifier m_siteSubscriptionId;

	private string m_originalAppIdentifier;

	private Uri m_hostHeaderAppRequestUrl;

	private string m_resolvedHostHeaderAppIdentifier;

	private SPAppSiteLookupInfoRequestContainer m_appSiteLookupInfo;

	private bool m_isAppOnlyRequest;

	private SPAppPrincipal m_appPrincipal;

	private string m_appPrincipalPerms;

	private SPAppPrincipalToken m_appPrincipalToken;

	public string AppIdentifier
	{
		get
		{
			if (HostHeaderAppPrincipal)
			{
				if (string.IsNullOrEmpty(m_resolvedHostHeaderAppIdentifier))
				{
					ULS.SendTraceTag(1401605u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The host header app principal {0} has not been resolved. RequestUri={1}. Issuing another query to resolve name.", m_originalAppIdentifier, m_hostHeaderAppRequestUrl.ToString());
					SetResolvedHostHeaderAppIdentifier(ResolveAppPrincipalFromAppWebDomainId());
				}
				return m_resolvedHostHeaderAppIdentifier;
			}
			return m_originalAppIdentifier;
		}
	}

	public SPAppPrincipalIdentityProvider AppPrincipalIdentityProvider => SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(AppIdentifier);

	public string ClientId => SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(AppIdentifier);

	internal string OriginalAppIdentifier => m_originalAppIdentifier;

	internal bool TenantPermissionsInited
	{
		get
		{
			return m_tenantPermissionsInited;
		}
		set
		{
			m_tenantPermissionsInited = value;
		}
	}

	internal bool HostHeaderAppPrincipal => m_hostHeaderAppRequestUrl != null;

	internal bool HasResolvedHostHeaderAppIdentifier
	{
		get
		{
			if (HostHeaderAppPrincipal)
			{
				return !string.IsNullOrEmpty(m_resolvedHostHeaderAppIdentifier);
			}
			return true;
		}
	}

	internal SPAppSiteLookupInfoRequestContainer AppSiteLookupInfo => m_appSiteLookupInfo;

	internal string AppPrincipalPermission
	{
		get
		{
			return m_appPrincipalPerms;
		}
		set
		{
			m_appPrincipalPerms = value;
		}
	}

	public static SPAppRequestContext Current
	{
		get
		{
			SPAppRequestContext sPAppRequestContext = null;
			if (!SPThreadContext.Items.Contains("_Microsoft.SharePoint.SPAppRequestContext_"))
			{
				if (HttpContext.Current != null)
				{
					sPAppRequestContext = InitCurrent(HttpContext.Current);
				}
				SPThreadContext.Items["_Microsoft.SharePoint.SPAppRequestContext_"] = sPAppRequestContext;
			}
			else
			{
				sPAppRequestContext = SPThreadContext.Items["_Microsoft.SharePoint.SPAppRequestContext_"] as SPAppRequestContext;
			}
			return sPAppRequestContext;
		}
	}

	internal static string CurrentAppId
	{
		get
		{
			if (!SPKillSwitch.IsActivated(DemandShapingScoreKillSwitchId, "05/31/2017", "SPO_DemandShaping_Create Demand Shaping Monitors"))
			{
				if (IsInitialized && Current != null)
				{
					return Current.AppIdentifier;
				}
				return null;
			}
			return null;
		}
	}

	internal static string CurrentAppTitle
	{
		get
		{
			if (!SPKillSwitch.IsActivated(DemandShapingScoreKillSwitchId, "05/31/2017", "SPO_DemandShaping_Create Demand Shaping Monitors"))
			{
				if (IsInitialized && Current != null && SPServiceContext.Current != null)
				{
					return Current.GetAppPrincipalInfo(SPServiceContext.Current).Title;
				}
				return null;
			}
			return null;
		}
	}

	internal static bool IsInitialized => SPThreadContext.Items.Contains("_Microsoft.SharePoint.SPAppRequestContext_");

	public bool IsAppOnlyRequest => m_isAppOnlyRequest;

	private SPAppRequestContext(string appIdentifier, bool isAppOnlyRequest, string appPrincipalPerms)
	{
		if (string.IsNullOrEmpty(appIdentifier))
		{
			throw new ArgumentNullException("appIdentifier");
		}
		m_originalAppIdentifier = SPAppPrincipalInfo.NormalizeAppIdentifier(SPServiceContext.Current, appIdentifier);
		SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(m_originalAppIdentifier);
		m_isAppOnlyRequest = isAppOnlyRequest;
		m_appPrincipalPerms = appPrincipalPerms;
	}

	private SPAppRequestContext(Uri hostHeaderAppRequestUrl, string appDomainId, SPAppSiteLookupInfoRequestContainer appSiteLookupInfo)
	{
		if (hostHeaderAppRequestUrl == null)
		{
			throw new ArgumentNullException("hostHeaderAppRequestUrl");
		}
		if (string.IsNullOrEmpty(appDomainId))
		{
			throw new ArgumentNullException("appDomainId");
		}
		if (appSiteLookupInfo == null)
		{
			throw new ArgumentNullException("appSiteLookupInfo");
		}
		m_originalAppIdentifier = appDomainId;
		m_hostHeaderAppRequestUrl = hostHeaderAppRequestUrl;
		m_appSiteLookupInfo = appSiteLookupInfo;
		m_appPrincipalPerms = string.Empty;
	}

	internal SPAppPrincipalToken CreateAppPrincipalToken()
	{
		SPAppPrincipalToken sPAppPrincipalToken = m_appPrincipalToken;
		if (sPAppPrincipalToken == null)
		{
			sPAppPrincipalToken = (m_appPrincipalToken = ((!HostHeaderAppPrincipal) ? SPAppPrincipalToken.FromAppPrincipalName(AppIdentifier, m_appPrincipalPerms) : ((!HasResolvedHostHeaderAppIdentifier) ? SPAppPrincipalToken.FromHostHeaderName(OriginalAppIdentifier, m_appPrincipalPerms) : SPAppPrincipalToken.FromAppPrincipalName(AppIdentifier, m_appPrincipalPerms))));
		}
		return sPAppPrincipalToken;
	}

	internal static void SetResolvedHostHeaderAppIdentifierIfNecessary(SPSite site, SPRequest request, string requestUrl)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		SPAppRequestContext sPAppRequestContext = PeekCurrent();
		if (sPAppRequestContext != null && sPAppRequestContext.HostHeaderAppPrincipal && !sPAppRequestContext.HasResolvedHostHeaderAppIdentifier)
		{
			ULS.SendTraceTag(1401606u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "The host header web request's app principal name {0} is not resolved after SPWeb has been initialized. Checking whether site has host header app principal token", sPAppRequestContext.OriginalAppIdentifier);
			if (site.AppPrincipalToken != null && site.AppPrincipalToken.OriginalIsHostHeaderAppPrincipal && site.ID == sPAppRequestContext.m_appSiteLookupInfo.SiteId && string.Compare(site.AppPrincipalToken.OriginalName, sPAppRequestContext.OriginalAppIdentifier, StringComparison.OrdinalIgnoreCase) == 0)
			{
				bool pbIsHostHeaderAppPrincipal;
				int plSiteAppPrincipalId;
				string requestAppPrincipalName = request.GetRequestAppPrincipalName(requestUrl, out pbIsHostHeaderAppPrincipal, out plSiteAppPrincipalId);
				if (pbIsHostHeaderAppPrincipal)
				{
					ULS.SendTraceTag(1401607u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The host header web request's app principal name {0} is not resolved after SPWeb has been initialized.", sPAppRequestContext.OriginalAppIdentifier);
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "HostHeaderAppPrincipalNotFound", sPAppRequestContext.OriginalAppIdentifier));
				}
				if (string.IsNullOrEmpty(requestAppPrincipalName))
				{
					ULS.SendTraceTag(1401608u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The host header web request's app principal name {0} is not resolved after SPWeb has been initialized. The resolved name is empty.", sPAppRequestContext.OriginalAppIdentifier);
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "HostHeaderAppPrincipalNotFound", sPAppRequestContext.OriginalAppIdentifier));
				}
				sPAppRequestContext.SetResolvedHostHeaderAppIdentifier(requestAppPrincipalName);
				site.AppPrincipalToken.SiteIdAppPrincipalIdDictionary[site.ID] = plSiteAppPrincipalId;
			}
			else
			{
				ULS.SendTraceTag(1401609u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Do not set the resolved app principal name as the site id or app principal token do not match.");
			}
		}
		if (site.AppPrincipalToken != null && !site.AppPrincipalToken.SiteIdAppPrincipalIdDictionary.ContainsKey(site.ID))
		{
			request.GetRequestAppPrincipalName(requestUrl, out var _, out var plSiteAppPrincipalId2);
			site.AppPrincipalToken.SiteIdAppPrincipalIdDictionary[site.ID] = plSiteAppPrincipalId2;
		}
	}

	internal static void SetResolvedHostHeaderAppIdentifierIfNecessary(Guid siteId, string originalHostHeaderAppPrincipalName, string appPrinicipalName)
	{
		if (string.IsNullOrEmpty(appPrinicipalName))
		{
			throw new ArgumentNullException("appPrinicipalName");
		}
		SPAppRequestContext sPAppRequestContext = PeekCurrent();
		if (sPAppRequestContext != null && sPAppRequestContext.HostHeaderAppPrincipal && !sPAppRequestContext.HasResolvedHostHeaderAppIdentifier && sPAppRequestContext.AppSiteLookupInfo.SiteId == siteId && string.Compare(sPAppRequestContext.OriginalAppIdentifier, originalHostHeaderAppPrincipalName, StringComparison.OrdinalIgnoreCase) == 0)
		{
			ULS.SendTraceTag(1401610u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Set the resolved app principal name to {0}.", appPrinicipalName);
			sPAppRequestContext.SetResolvedHostHeaderAppIdentifier(appPrinicipalName);
		}
	}

	private void SetResolvedHostHeaderAppIdentifier(string appIdentifier)
	{
		ULS.SendTraceTag(1401611u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Set the resolved app principal name to {0}. It's original value is {1}", appIdentifier, OriginalAppIdentifier);
		m_resolvedHostHeaderAppIdentifier = SPAppPrincipalInfo.NormalizeAppIdentifier(SPServiceContext.Current, appIdentifier);
		if (m_appPrincipalToken != null)
		{
			m_appPrincipalToken.SetResolvedHostHeaderAppIdentifier(m_resolvedHostHeaderAppIdentifier);
		}
	}

	private string ResolveAppPrincipalFromAppWebDomainId()
	{
		SPContentDatabase sPContentDatabase = SPWebService.ContentService.WebApplications[m_appSiteLookupInfo.ApplicationId].ContentDatabases[m_appSiteLookupInfo.DatabaseId];
		SqlParameter AppPrincipalName;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecResolveAppPrincipalNameFromHostName(m_appSiteLookupInfo.SiteId, OriginalAppIdentifier, out AppPrincipalName);
		sPContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			ULS.SendTraceTag(1401612u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Cannot resolve app principal from web domain id {0}. The RequestUrl={1}. SiteId={2}, ReturnValue={3}", OriginalAppIdentifier, m_hostHeaderAppRequestUrl.ToString(), m_appSiteLookupInfo.SiteId.ToString(), sPSqlCommand.ReturnValue.ToString(CultureInfo.InvariantCulture));
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "HostHeaderAppPrincipalNotFound", OriginalAppIdentifier));
		}
		string text = AppPrincipalName.Value as string;
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(1401613u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The output value is not valid string. Cannot resolve app principal from web domain id {0}. The request url is {1}. SiteId is {2}", OriginalAppIdentifier, m_hostHeaderAppRequestUrl.ToString(), m_appSiteLookupInfo.SiteId.ToString());
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "HostHeaderAppPrincipalNotFound", OriginalAppIdentifier));
		}
		return text;
	}

	public static SPAppRequestContext InitCurrent(string appPrincipalIdentifier)
	{
		if (string.IsNullOrEmpty(appPrincipalIdentifier))
		{
			throw new ArgumentNullException("appPrincipalIdentifier");
		}
		if (!SPClaimEncodingManager.IsEncodedClaim(appPrincipalIdentifier))
		{
			throw SPUtility.GetStandardArgumentException("appPrincipalIdentifier");
		}
		SPAppRequestContext sPAppRequestContext = PeekCurrent();
		if (sPAppRequestContext != null)
		{
			if (string.Equals(sPAppRequestContext.AppIdentifier, appPrincipalIdentifier, StringComparison.OrdinalIgnoreCase))
			{
				return sPAppRequestContext;
			}
			ULS.SendTraceTag(3526927u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "There is already an app request context whose app identifier is {0} and it's different from the input {1}.", sPAppRequestContext.AppIdentifier, appPrincipalIdentifier);
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestContextAlreadyExists", sPAppRequestContext.AppIdentifier, appPrincipalIdentifier));
		}
		bool flag = false;
		if (HttpContext.Current != null)
		{
			flag = SPApplicationRequestHelper.IncomingOAuthIdentityType(HttpContext.Current) == SPIncomingOAuthIdentityType.ApplicationOnly;
		}
		ULS.SendTraceTag(3526928u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Set app request context to be {0}, isAppOnlyRequest={1}.", appPrincipalIdentifier, flag);
		sPAppRequestContext = new SPAppRequestContext(appPrincipalIdentifier, flag, string.Empty);
		if (SPApplicationRequestHelper.IsWorkflowRequest(HttpContext.Current))
		{
			sPAppRequestContext.EnsureTenantPermissions(SPServiceContext.GetContext(HttpContext.Current), throwIfAppNotExits: false, allowFullReset: true);
		}
		SPThreadContext.Items["_Microsoft.SharePoint.SPAppRequestContext_"] = sPAppRequestContext;
		SPAppPrincipalToken currentAppPrincipalToken = sPAppRequestContext.CreateAppPrincipalToken();
		SPSecurity.SetCurrentAppPrincipalToken(currentAppPrincipalToken);
		return sPAppRequestContext;
	}

	internal static SPAppRequestContext InitCurrent(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		SPAppRequestContext sPAppRequestContext = null;
		if (SPApplicationRequestHelper.IsApplicationRequest(context) && !SPUtility.IsAuthenticatedWopiRequest())
		{
			IClaimsIdentity claimsIdentityFromContext = SPSecurityContext.GetClaimsIdentityFromContext();
			if (claimsIdentityFromContext == null)
			{
				ULS.SendTraceTag(1401614u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The request is OAuth request, but there is no claims identity.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoClaimsIdentity"));
			}
			IClaimsIdentity val = null;
			if (SPConfigUtility.IsCodeEnabled(ExpFeatureId.OauthTokenActorNotMatchVelocityCacheAccessDeniedBugFix, SPConfigUtility.FlightEnvironment.OnPremAndSPO))
			{
				ULS.SendTraceTag(7873604u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Trying to get app identity from incoming token.");
				val = SPSecurity.GetIncomingAppIdentity();
			}
			else
			{
				ULS.SendTraceTag(7873605u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Trying to get app identity from logged in actor.");
				val = claimsIdentityFromContext.Actor;
				if (val == null)
				{
					ULS.SendTraceTag(7873606u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Can't find app identity from logged in actor. Trying to get app identity from incoming token.");
					val = SPSecurity.GetIncomingAppIdentity();
				}
			}
			if (val == null)
			{
				ULS.SendTraceTag(1401615u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The request is OAuth request, but there is no app identity.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoAppInformation"));
			}
			bool flag = SPApplicationRequestHelper.IncomingOAuthIdentityType(context) == SPIncomingOAuthIdentityType.ApplicationOnly;
			string userIdentifierEncodedClaim = SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim(((IIdentity)val).Name);
			string text = string.Empty;
			SPIncomingApplicationContext withoutCreating = SPThreadContext.GetWithoutCreating<SPIncomingApplicationContext>();
			if (withoutCreating != null)
			{
				if (string.IsNullOrWhiteSpace(withoutCreating.Context))
				{
					ULS.SendTraceTag(4764558u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "There are no app permissions as part of the token", text);
					if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EvoStsAppOnlyTokens, null, null))
					{
						throw new UnauthorizedAccessException();
					}
				}
				else
				{
					ULS.SendTraceTag(4764559u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "App Permissions from the incoming token are '{0}'", withoutCreating.Context);
					if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EvoStsAppOnlyTokens, null, null))
					{
						text = SPAppPermissionProvider.TransformPermissionsFromToken(withoutCreating.Context);
						ULS.SendTraceTag(7448159u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "App Permissions from after transformation is '{0}'", text);
					}
					else
					{
						text = withoutCreating.Context;
						text = text.Trim();
					}
				}
			}
			ULS.SendTraceTag(1703947u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "OAuth app principal Name={0}, IsAppOnlyRequest={1}, UserIdentityName={2}, ClaimsCount={3}", userIdentifierEncodedClaim, flag, ((IIdentity)claimsIdentityFromContext).Name, claimsIdentityFromContext.Claims.Count);
			sPAppRequestContext = new SPAppRequestContext(userIdentifierEncodedClaim, flag, text);
			if (SPApplicationRequestHelper.IsWorkflowRequest(context))
			{
				sPAppRequestContext.EnsureTenantPermissions(SPServiceContext.GetContext(context), throwIfAppNotExits: false, allowFullReset: true);
			}
		}
		else
		{
			bool flag2 = context.User != null && context.User.Identity != null && context.User.Identity.IsAuthenticated;
			if (flag2 && HasClientIdHeader(context))
			{
				ULS.SendTraceTag(3526930u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Non-IsApplicationRequest, but there is {0} header with value {1}. Throw UnauthorizedAccessException.", "X-SP-ClientId", context.Request.Headers["X-SP-ClientId"]);
				throw new UnauthorizedAccessException();
			}
			IClaimsIdentity val2 = null;
			if (flag2)
			{
				IIdentity identity = context.User.Identity;
				val2 = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
			}
			string text2 = ((val2 == null) ? string.Empty : ((IIdentity)val2).Name);
			string text3 = "OAuth request. ";
			if (!SPApplicationRequestHelper.IsOAuthRequest(context))
			{
				text3 = "Non-" + text3;
			}
			ULS.SendTraceTag(1579218u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, text3 + "IsAuthenticated={0}, UserIdentityName={1}, ClaimsCount={2}", flag2, text2, (val2 != null) ? val2.Claims.Count : 0);
			string appWebDomainId = null;
			if (SPUtility.IsAppWebUrl3(SPAlternateUrl.ContextUri, ref appWebDomainId))
			{
				ISPSiteLookupInfo iSPSiteLookupInfo = SPSiteCache.LookupHostHeaderSite(SPAlternateUrl.ContextUri, SPFarm.Local);
				SPAppSiteLookupInfoRequestContainer sPAppSiteLookupInfoRequestContainer = iSPSiteLookupInfo as SPAppSiteLookupInfoRequestContainer;
				if (sPAppSiteLookupInfoRequestContainer == null)
				{
					ULS.SendTraceTag(1579219u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Cannot find site lookup information for request url {0}.", SPAlternateUrl.ContextUri.ToString());
					if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatAppSiteNotFound))
					{
						throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotFindSiteByUrl", SPAlternateUrl.ContextUri.ToString()));
					}
					SPUtilityInternal.SendResponse(context, 404, "404 File not found", "text/plain");
				}
				if (context.User == null || context.User.Identity == null || !context.User.Identity.IsAuthenticated)
				{
					ULS.SendTraceTag(1579220u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Anonymous request to host header web. Do not need to set AppRequestContext. AppWebDomainId={0}", appWebDomainId);
				}
				else
				{
					ULS.SendTraceTag(1401618u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "HostHeader web request. AppWebDomainId={0}", appWebDomainId);
					if (SPUtility.IsRequestToAuthPage(context))
					{
						Uri contextUri = SPAlternateUrl.GetContextUri(context);
						if (null == contextUri)
						{
							ULS.SendTraceTag(6128286u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The request is for an app web and is requesting an auth page. AppWebDomainId of {0} will not be set on the context. Request URI is unknown.", appWebDomainId);
						}
						else
						{
							ULS.SendTraceTag(6128287u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The request is for an app web and is requesting an auth page. AppWebDomainId of {0} will not be set on the context. Request is: {1}.", appWebDomainId, contextUri.ToString());
						}
					}
					else
					{
						sPAppRequestContext = new SPAppRequestContext(SPAlternateUrl.ContextUri, appWebDomainId, sPAppSiteLookupInfoRequestContainer);
					}
				}
			}
		}
		SPThreadContext.Items["_Microsoft.SharePoint.SPAppRequestContext_"] = sPAppRequestContext;
		return sPAppRequestContext;
	}

	internal static SPAppRequestContext PeekCurrent()
	{
		return SPThreadContext.Items["_Microsoft.SharePoint.SPAppRequestContext_"] as SPAppRequestContext;
	}

	internal static void SetCurrent(SPAppRequestContext appRequestContext)
	{
		SPThreadContext.Items["_Microsoft.SharePoint.SPAppRequestContext_"] = appRequestContext;
	}

	internal SPAppPrincipalInfo GetAppPrincipalInfo(SPServiceContext serviceContext)
	{
		if (serviceContext == null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		EnsureTenantPermissions(serviceContext, throwIfAppNotExits: true);
		return m_tenantPermissions.AppPrincipal;
	}

	internal SPAppPrincipalInstallationMetadata GetAppPrincipalInstallationMetadata(SPServiceContext serviceContext)
	{
		if (serviceContext == null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		EnsureTenantPermissions(serviceContext, throwIfAppNotExits: true);
		return m_tenantPermissions.InstallationMetadata;
	}

	public SPAppPrincipal GetAppPrincipal(SPServiceContext serviceContext)
	{
		if (serviceContext == null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		EnsureTenantPermissions(serviceContext, throwIfAppNotExits: true);
		if (m_appPrincipal == null)
		{
			m_appPrincipal = m_tenantPermissions.AppPrincipal.ToAppPrincipal(serviceContext);
		}
		return m_appPrincipal;
	}

	public bool HasFullControl(SPServiceContext serviceContext)
	{
		if (serviceContext == null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		EnsureTenantPermissions(serviceContext, throwIfAppNotExits: true);
		return m_tenantPermissions.HasFullControl;
	}

	public bool IsAppEnabled(SPServiceContext serviceContext)
	{
		if (serviceContext == null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		EnsureTenantPermissions(serviceContext, throwIfAppNotExits: true);
		return 0 == (m_tenantPermissions.AppPrincipal.Flag & 1);
	}

	public SPAppPrincipalTenantPermissionInfo GetTenantPermissionInfo(SPServiceContext serviceContext, Guid permissionProviderId)
	{
		if (serviceContext == null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (permissionProviderId == Guid.Empty)
		{
			throw SPUtility.GetStandardArgumentException("permissionProviderId");
		}
		EnsureTenantPermissions(serviceContext, throwIfAppNotExits: true);
		if ((m_tenantPermissions.AppPrincipal.Flag & 1) != 0)
		{
			return null;
		}
		return m_tenantPermissions.Permissions.FirstOrDefault((SPAppPrincipalTenantPermissionInfo p) => p.ProviderTypeId == permissionProviderId);
	}

	internal SPAppPrincipalWithTenantPermissions EnsureTenantPermissions(SPServiceContext serviceContext, bool throwIfAppNotExits)
	{
		return EnsureTenantPermissions(serviceContext, throwIfAppNotExits, allowFullReset: false);
	}

	private SPAppPrincipalWithTenantPermissions EnsureTenantPermissions(SPServiceContext serviceContext, bool throwIfAppNotExits, bool allowFullReset)
	{
		if (!m_tenantPermissionsInited)
		{
			AppRegistration appRegistration = new AppRegistration(serviceContext);
			m_tenantPermissions = appRegistration.GetAppPermissions(AppIdentifier, null, throwIfAppNotExits, !HostHeaderAppPrincipal, allowFullReset, m_appPrincipalPerms);
			if (allowFullReset)
			{
				if (m_tenantPermissions != null)
				{
					m_originalAppIdentifier = m_tenantPermissions.AppPrincipal.Name;
				}
				m_resolvedHostHeaderAppIdentifier = null;
				m_appPrincipal = null;
				m_appPrincipalToken = null;
			}
			m_siteSubscriptionId = serviceContext.SiteSubscriptionId;
			m_tenantPermissionsInited = true;
		}
		else if (!m_siteSubscriptionId.Equals(serviceContext.SiteSubscriptionId))
		{
			ULS.SendTraceTag(1622723u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The subscriptions are not same. The stored subscription id is {0}, the request subscription id is {1}.", m_siteSubscriptionId.ToString(), serviceContext.SiteSubscriptionId.ToString());
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "CrossSiteSubscriptionAccessNotAllowed"));
		}
		if (throwIfAppNotExits && m_tenantPermissions == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppNotExists", AppIdentifier));
		}
		return m_tenantPermissions;
	}

	internal static void InvalidateCurrent()
	{
		SPThreadContext.Items.Remove("_Microsoft.SharePoint.SPAppRequestContext_");
	}

	private static bool HasClientIdHeader(HttpContext context)
	{
		if (context != null && context.Request != null && context.Request.Headers != null)
		{
			return !string.IsNullOrEmpty(context.Request.Headers["X-SP-ClientId"]);
		}
		return false;
	}
}
