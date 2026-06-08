using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200127E RID: 4734
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAppRequestContext
	{
		// Token: 0x0600BB9E RID: 48030 RVA: 0x004C15CC File Offset: 0x004BF7CC
		private SPAppRequestContext(string appIdentifier, bool isAppOnlyRequest, string appPrincipalPerms)
		{
			if (string.IsNullOrEmpty(appIdentifier))
			{
				throw new ArgumentNullException("appIdentifier");
			}
			this.m_originalAppIdentifier = SPAppPrincipalInfo.NormalizeAppIdentifier(SPServiceContext.Current, appIdentifier);
			SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(this.m_originalAppIdentifier);
			this.m_isAppOnlyRequest = isAppOnlyRequest;
			this.m_appPrincipalPerms = appPrincipalPerms;
		}

		// Token: 0x0600BB9F RID: 48031 RVA: 0x004C1620 File Offset: 0x004BF820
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
			this.m_originalAppIdentifier = appDomainId;
			this.m_hostHeaderAppRequestUrl = hostHeaderAppRequestUrl;
			this.m_appSiteLookupInfo = appSiteLookupInfo;
			this.m_appPrincipalPerms = string.Empty;
		}

		// Token: 0x170037FF RID: 14335
		// (get) Token: 0x0600BBA0 RID: 48032 RVA: 0x004C1688 File Offset: 0x004BF888
		public string AppIdentifier
		{
			get
			{
				if (this.HostHeaderAppPrincipal)
				{
					if (string.IsNullOrEmpty(this.m_resolvedHostHeaderAppIdentifier))
					{
						ULS.SendTraceTag(1401605U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The host header app principal {0} has not been resolved. RequestUri={1}. Issuing another query to resolve name.", new object[]
						{
							this.m_originalAppIdentifier,
							this.m_hostHeaderAppRequestUrl.ToString()
						});
						this.SetResolvedHostHeaderAppIdentifier(this.ResolveAppPrincipalFromAppWebDomainId());
					}
					return this.m_resolvedHostHeaderAppIdentifier;
				}
				return this.m_originalAppIdentifier;
			}
		}

		// Token: 0x17003800 RID: 14336
		// (get) Token: 0x0600BBA1 RID: 48033 RVA: 0x004C16F8 File Offset: 0x004BF8F8
		public SPAppPrincipalIdentityProvider AppPrincipalIdentityProvider
		{
			get
			{
				return SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(this.AppIdentifier);
			}
		}

		// Token: 0x17003801 RID: 14337
		// (get) Token: 0x0600BBA2 RID: 48034 RVA: 0x004C1705 File Offset: 0x004BF905
		public string ClientId
		{
			get
			{
				return SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(this.AppIdentifier);
			}
		}

		// Token: 0x17003802 RID: 14338
		// (get) Token: 0x0600BBA3 RID: 48035 RVA: 0x004C1712 File Offset: 0x004BF912
		internal string OriginalAppIdentifier
		{
			get
			{
				return this.m_originalAppIdentifier;
			}
		}

		// Token: 0x17003803 RID: 14339
		// (get) Token: 0x0600BBA4 RID: 48036 RVA: 0x004C171A File Offset: 0x004BF91A
		// (set) Token: 0x0600BBA5 RID: 48037 RVA: 0x004C1722 File Offset: 0x004BF922
		internal bool TenantPermissionsInited
		{
			get
			{
				return this.m_tenantPermissionsInited;
			}
			set
			{
				this.m_tenantPermissionsInited = value;
			}
		}

		// Token: 0x17003804 RID: 14340
		// (get) Token: 0x0600BBA6 RID: 48038 RVA: 0x004C172B File Offset: 0x004BF92B
		internal bool HostHeaderAppPrincipal
		{
			get
			{
				return this.m_hostHeaderAppRequestUrl != null;
			}
		}

		// Token: 0x17003805 RID: 14341
		// (get) Token: 0x0600BBA7 RID: 48039 RVA: 0x004C1739 File Offset: 0x004BF939
		internal bool HasResolvedHostHeaderAppIdentifier
		{
			get
			{
				return !this.HostHeaderAppPrincipal || !string.IsNullOrEmpty(this.m_resolvedHostHeaderAppIdentifier);
			}
		}

		// Token: 0x17003806 RID: 14342
		// (get) Token: 0x0600BBA8 RID: 48040 RVA: 0x004C1753 File Offset: 0x004BF953
		internal SPAppSiteLookupInfoRequestContainer AppSiteLookupInfo
		{
			get
			{
				return this.m_appSiteLookupInfo;
			}
		}

		// Token: 0x17003807 RID: 14343
		// (get) Token: 0x0600BBA9 RID: 48041 RVA: 0x004C175B File Offset: 0x004BF95B
		// (set) Token: 0x0600BBAA RID: 48042 RVA: 0x004C1763 File Offset: 0x004BF963
		internal string AppPrincipalPermission
		{
			get
			{
				return this.m_appPrincipalPerms;
			}
			set
			{
				this.m_appPrincipalPerms = value;
			}
		}

		// Token: 0x0600BBAB RID: 48043 RVA: 0x004C176C File Offset: 0x004BF96C
		internal SPAppPrincipalToken CreateAppPrincipalToken()
		{
			SPAppPrincipalToken spappPrincipalToken = this.m_appPrincipalToken;
			if (spappPrincipalToken == null)
			{
				if (this.HostHeaderAppPrincipal)
				{
					if (this.HasResolvedHostHeaderAppIdentifier)
					{
						spappPrincipalToken = SPAppPrincipalToken.FromAppPrincipalName(this.AppIdentifier, this.m_appPrincipalPerms);
					}
					else
					{
						spappPrincipalToken = SPAppPrincipalToken.FromHostHeaderName(this.OriginalAppIdentifier, this.m_appPrincipalPerms);
					}
				}
				else
				{
					spappPrincipalToken = SPAppPrincipalToken.FromAppPrincipalName(this.AppIdentifier, this.m_appPrincipalPerms);
				}
				this.m_appPrincipalToken = spappPrincipalToken;
			}
			return spappPrincipalToken;
		}

		// Token: 0x0600BBAC RID: 48044 RVA: 0x004C17D8 File Offset: 0x004BF9D8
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
			SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
			if (spappRequestContext != null && spappRequestContext.HostHeaderAppPrincipal && !spappRequestContext.HasResolvedHostHeaderAppIdentifier)
			{
				ULS.SendTraceTag(1401606U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "The host header web request's app principal name {0} is not resolved after SPWeb has been initialized. Checking whether site has host header app principal token", new object[] { spappRequestContext.OriginalAppIdentifier });
				if (site.AppPrincipalToken != null && site.AppPrincipalToken.OriginalIsHostHeaderAppPrincipal && site.ID == spappRequestContext.m_appSiteLookupInfo.SiteId && string.Compare(site.AppPrincipalToken.OriginalName, spappRequestContext.OriginalAppIdentifier, StringComparison.OrdinalIgnoreCase) == 0)
				{
					bool flag;
					int num;
					string requestAppPrincipalName = request.GetRequestAppPrincipalName(requestUrl, out flag, out num);
					if (flag)
					{
						ULS.SendTraceTag(1401607U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The host header web request's app principal name {0} is not resolved after SPWeb has been initialized.", new object[] { spappRequestContext.OriginalAppIdentifier });
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "HostHeaderAppPrincipalNotFound", new object[] { spappRequestContext.OriginalAppIdentifier }));
					}
					if (string.IsNullOrEmpty(requestAppPrincipalName))
					{
						ULS.SendTraceTag(1401608U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The host header web request's app principal name {0} is not resolved after SPWeb has been initialized. The resolved name is empty.", new object[] { spappRequestContext.OriginalAppIdentifier });
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "HostHeaderAppPrincipalNotFound", new object[] { spappRequestContext.OriginalAppIdentifier }));
					}
					spappRequestContext.SetResolvedHostHeaderAppIdentifier(requestAppPrincipalName);
					site.AppPrincipalToken.SiteIdAppPrincipalIdDictionary[site.ID] = num;
				}
				else
				{
					ULS.SendTraceTag(1401609U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Do not set the resolved app principal name as the site id or app principal token do not match.");
				}
			}
			if (site.AppPrincipalToken != null && !site.AppPrincipalToken.SiteIdAppPrincipalIdDictionary.ContainsKey(site.ID))
			{
				bool flag2;
				int num2;
				request.GetRequestAppPrincipalName(requestUrl, out flag2, out num2);
				site.AppPrincipalToken.SiteIdAppPrincipalIdDictionary[site.ID] = num2;
			}
		}

		// Token: 0x0600BBAD RID: 48045 RVA: 0x004C19D8 File Offset: 0x004BFBD8
		internal static void SetResolvedHostHeaderAppIdentifierIfNecessary(Guid siteId, string originalHostHeaderAppPrincipalName, string appPrinicipalName)
		{
			if (string.IsNullOrEmpty(appPrinicipalName))
			{
				throw new ArgumentNullException("appPrinicipalName");
			}
			SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
			if (spappRequestContext != null && spappRequestContext.HostHeaderAppPrincipal && !spappRequestContext.HasResolvedHostHeaderAppIdentifier && spappRequestContext.AppSiteLookupInfo.SiteId == siteId && string.Compare(spappRequestContext.OriginalAppIdentifier, originalHostHeaderAppPrincipalName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				ULS.SendTraceTag(1401610U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Set the resolved app principal name to {0}.", new object[] { appPrinicipalName });
				spappRequestContext.SetResolvedHostHeaderAppIdentifier(appPrinicipalName);
			}
		}

		// Token: 0x0600BBAE RID: 48046 RVA: 0x004C1A5C File Offset: 0x004BFC5C
		private void SetResolvedHostHeaderAppIdentifier(string appIdentifier)
		{
			ULS.SendTraceTag(1401611U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Set the resolved app principal name to {0}. It's original value is {1}", new object[] { appIdentifier, this.OriginalAppIdentifier });
			this.m_resolvedHostHeaderAppIdentifier = SPAppPrincipalInfo.NormalizeAppIdentifier(SPServiceContext.Current, appIdentifier);
			if (this.m_appPrincipalToken != null)
			{
				this.m_appPrincipalToken.SetResolvedHostHeaderAppIdentifier(this.m_resolvedHostHeaderAppIdentifier);
			}
		}

		// Token: 0x0600BBAF RID: 48047 RVA: 0x004C1AC0 File Offset: 0x004BFCC0
		private string ResolveAppPrincipalFromAppWebDomainId()
		{
			SPContentDatabase spcontentDatabase = SPWebService.ContentService.WebApplications[this.m_appSiteLookupInfo.ApplicationId].ContentDatabases[this.m_appSiteLookupInfo.DatabaseId];
			SqlParameter sqlParameter;
			string text2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecResolveAppPrincipalNameFromHostName(new Guid?(this.m_appSiteLookupInfo.SiteId), this.OriginalAppIdentifier, out sqlParameter))
			{
				spcontentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue != 0)
				{
					ULS.SendTraceTag(1401612U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Cannot resolve app principal from web domain id {0}. The RequestUrl={1}. SiteId={2}, ReturnValue={3}", new object[]
					{
						this.OriginalAppIdentifier,
						this.m_hostHeaderAppRequestUrl.ToString(),
						this.m_appSiteLookupInfo.SiteId.ToString(),
						spsqlCommand.ReturnValue.ToString(CultureInfo.InvariantCulture)
					});
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "HostHeaderAppPrincipalNotFound", new object[] { this.OriginalAppIdentifier }));
				}
				string text = sqlParameter.Value as string;
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(1401613U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The output value is not valid string. Cannot resolve app principal from web domain id {0}. The request url is {1}. SiteId is {2}", new object[]
					{
						this.OriginalAppIdentifier,
						this.m_hostHeaderAppRequestUrl.ToString(),
						this.m_appSiteLookupInfo.SiteId.ToString()
					});
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "HostHeaderAppPrincipalNotFound", new object[] { this.OriginalAppIdentifier }));
				}
				text2 = text;
			}
			return text2;
		}

		// Token: 0x0600BBB0 RID: 48048 RVA: 0x004C1C94 File Offset: 0x004BFE94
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
			SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
			if (spappRequestContext == null)
			{
				bool flag = false;
				if (HttpContext.Current != null)
				{
					flag = SPApplicationRequestHelper.IncomingOAuthIdentityType(HttpContext.Current) == SPIncomingOAuthIdentityType.ApplicationOnly;
				}
				ULS.SendTraceTag(3526928U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Set app request context to be {0}, isAppOnlyRequest={1}.", new object[] { appPrincipalIdentifier, flag });
				spappRequestContext = new SPAppRequestContext(appPrincipalIdentifier, flag, string.Empty);
				if (SPApplicationRequestHelper.IsWorkflowRequest(HttpContext.Current))
				{
					spappRequestContext.EnsureTenantPermissions(SPServiceContext.GetContext(HttpContext.Current), false, true);
				}
				SPThreadContext.Items["_Microsoft.SharePoint.SPAppRequestContext_"] = spappRequestContext;
				SPAppPrincipalToken spappPrincipalToken = spappRequestContext.CreateAppPrincipalToken();
				SPSecurity.SetCurrentAppPrincipalToken(spappPrincipalToken);
				return spappRequestContext;
			}
			if (string.Equals(spappRequestContext.AppIdentifier, appPrincipalIdentifier, StringComparison.OrdinalIgnoreCase))
			{
				return spappRequestContext;
			}
			ULS.SendTraceTag(3526927U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "There is already an app request context whose app identifier is {0} and it's different from the input {1}.", new object[] { spappRequestContext.AppIdentifier, appPrincipalIdentifier });
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestContextAlreadyExists", new object[] { spappRequestContext.AppIdentifier, appPrincipalIdentifier }));
		}

		// Token: 0x0600BBB1 RID: 48049 RVA: 0x004C1DCC File Offset: 0x004BFFCC
		internal static SPAppRequestContext InitCurrent(HttpContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			SPAppRequestContext spappRequestContext = null;
			if (SPApplicationRequestHelper.IsApplicationRequest(context) && !SPUtility.IsAuthenticatedWopiRequest())
			{
				IClaimsIdentity claimsIdentityFromContext = SPSecurityContext.GetClaimsIdentityFromContext();
				if (claimsIdentityFromContext == null)
				{
					ULS.SendTraceTag(1401614U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The request is OAuth request, but there is no claims identity.");
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoClaimsIdentity", new object[0]));
				}
				IClaimsIdentity claimsIdentity;
				if (SPConfigUtility.IsCodeEnabled(ExpFeatureId.OauthTokenActorNotMatchVelocityCacheAccessDeniedBugFix, SPConfigUtility.FlightEnvironment.OnPremAndSPO))
				{
					ULS.SendTraceTag(7873604U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Trying to get app identity from incoming token.");
					claimsIdentity = SPSecurity.GetIncomingAppIdentity();
				}
				else
				{
					ULS.SendTraceTag(7873605U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Trying to get app identity from logged in actor.");
					claimsIdentity = claimsIdentityFromContext.Actor;
					if (claimsIdentity == null)
					{
						ULS.SendTraceTag(7873606U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Can't find app identity from logged in actor. Trying to get app identity from incoming token.");
						claimsIdentity = SPSecurity.GetIncomingAppIdentity();
					}
				}
				if (claimsIdentity == null)
				{
					ULS.SendTraceTag(1401615U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The request is OAuth request, but there is no app identity.");
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoAppInformation", new object[0]));
				}
				bool flag = SPApplicationRequestHelper.IncomingOAuthIdentityType(context) == SPIncomingOAuthIdentityType.ApplicationOnly;
				string userIdentifierEncodedClaim = SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim(claimsIdentity.Name);
				string text = string.Empty;
				SPIncomingApplicationContext withoutCreating = SPThreadContext.GetWithoutCreating<SPIncomingApplicationContext>();
				if (withoutCreating != null)
				{
					if (string.IsNullOrWhiteSpace(withoutCreating.Context))
					{
						ULS.SendTraceTag(4764558U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "There are no app permissions as part of the token", new object[] { text });
						if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EvoStsAppOnlyTokens, null, null))
						{
							throw new UnauthorizedAccessException();
						}
					}
					else
					{
						ULS.SendTraceTag(4764559U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "App Permissions from the incoming token are '{0}'", new object[] { withoutCreating.Context });
						if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EvoStsAppOnlyTokens, null, null))
						{
							text = SPAppPermissionProvider.TransformPermissionsFromToken(withoutCreating.Context);
							ULS.SendTraceTag(7448159U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "App Permissions from after transformation is '{0}'", new object[] { text });
						}
						else
						{
							text = withoutCreating.Context;
							text = text.Trim();
						}
					}
				}
				ULS.SendTraceTag(1703947U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "OAuth app principal Name={0}, IsAppOnlyRequest={1}, UserIdentityName={2}, ClaimsCount={3}", new object[]
				{
					userIdentifierEncodedClaim,
					flag,
					claimsIdentityFromContext.Name,
					claimsIdentityFromContext.Claims.Count
				});
				spappRequestContext = new SPAppRequestContext(userIdentifierEncodedClaim, flag, text);
				if (SPApplicationRequestHelper.IsWorkflowRequest(context))
				{
					spappRequestContext.EnsureTenantPermissions(SPServiceContext.GetContext(context), false, true);
				}
			}
			else
			{
				bool flag2 = context.User != null && context.User.Identity != null && context.User.Identity.IsAuthenticated;
				if (flag2 && SPAppRequestContext.HasClientIdHeader(context))
				{
					ULS.SendTraceTag(3526930U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Non-IsApplicationRequest, but there is {0} header with value {1}. Throw UnauthorizedAccessException.", new object[]
					{
						"X-SP-ClientId",
						context.Request.Headers["X-SP-ClientId"]
					});
					throw new UnauthorizedAccessException();
				}
				IClaimsIdentity claimsIdentity2 = null;
				if (flag2)
				{
					claimsIdentity2 = context.User.Identity as IClaimsIdentity;
				}
				string text2 = ((claimsIdentity2 == null) ? string.Empty : claimsIdentity2.Name);
				string text3 = "OAuth request. ";
				if (!SPApplicationRequestHelper.IsOAuthRequest(context))
				{
					text3 = "Non-" + text3;
				}
				ULS.SendTraceTag(1579218U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, text3 + "IsAuthenticated={0}, UserIdentityName={1}, ClaimsCount={2}", new object[]
				{
					flag2,
					text2,
					(claimsIdentity2 == null) ? 0 : claimsIdentity2.Claims.Count
				});
				string text4 = null;
				if (SPUtility.IsAppWebUrl3(SPAlternateUrl.ContextUri, ref text4))
				{
					ISPSiteLookupInfo ispsiteLookupInfo = SPSiteCache.LookupHostHeaderSite(SPAlternateUrl.ContextUri, SPFarm.Local);
					SPAppSiteLookupInfoRequestContainer spappSiteLookupInfoRequestContainer = ispsiteLookupInfo as SPAppSiteLookupInfoRequestContainer;
					if (spappSiteLookupInfoRequestContainer == null)
					{
						ULS.SendTraceTag(1579219U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Cannot find site lookup information for request url {0}.", new object[] { SPAlternateUrl.ContextUri.ToString() });
						if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatAppSiteNotFound))
						{
							throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "CannotFindSiteByUrl", new object[] { SPAlternateUrl.ContextUri.ToString() }));
						}
						SPUtilityInternal.SendResponse(context, 404, "404 File not found", "text/plain", null, false);
					}
					if (context.User == null || context.User.Identity == null || !context.User.Identity.IsAuthenticated)
					{
						ULS.SendTraceTag(1579220U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Anonymous request to host header web. Do not need to set AppRequestContext. AppWebDomainId={0}", new object[] { text4 });
					}
					else
					{
						ULS.SendTraceTag(1401618U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "HostHeader web request. AppWebDomainId={0}", new object[] { text4 });
						if (SPUtility.IsRequestToAuthPage(context))
						{
							Uri contextUri = SPAlternateUrl.GetContextUri(context);
							if (null == contextUri)
							{
								ULS.SendTraceTag(6128286U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The request is for an app web and is requesting an auth page. AppWebDomainId of {0} will not be set on the context. Request URI is unknown.", new object[] { text4 });
							}
							else
							{
								ULS.SendTraceTag(6128287U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The request is for an app web and is requesting an auth page. AppWebDomainId of {0} will not be set on the context. Request is: {1}.", new object[]
								{
									text4,
									contextUri.ToString()
								});
							}
						}
						else
						{
							spappRequestContext = new SPAppRequestContext(SPAlternateUrl.ContextUri, text4, spappSiteLookupInfoRequestContainer);
						}
					}
				}
			}
			SPThreadContext.Items["_Microsoft.SharePoint.SPAppRequestContext_"] = spappRequestContext;
			return spappRequestContext;
		}

		// Token: 0x17003808 RID: 14344
		// (get) Token: 0x0600BBB2 RID: 48050 RVA: 0x004C2328 File Offset: 0x004C0528
		public static SPAppRequestContext Current
		{
			get
			{
				SPAppRequestContext spappRequestContext = null;
				if (!SPThreadContext.Items.Contains("_Microsoft.SharePoint.SPAppRequestContext_"))
				{
					if (HttpContext.Current != null)
					{
						spappRequestContext = SPAppRequestContext.InitCurrent(HttpContext.Current);
					}
					SPThreadContext.Items["_Microsoft.SharePoint.SPAppRequestContext_"] = spappRequestContext;
				}
				else
				{
					spappRequestContext = SPThreadContext.Items["_Microsoft.SharePoint.SPAppRequestContext_"] as SPAppRequestContext;
				}
				return spappRequestContext;
			}
		}

		// Token: 0x17003809 RID: 14345
		// (get) Token: 0x0600BBB3 RID: 48051 RVA: 0x004C2382 File Offset: 0x004C0582
		internal static string CurrentAppId
		{
			get
			{
				if (SPKillSwitch.IsActivated(SPAppRequestContext.DemandShapingScoreKillSwitchId, "05/31/2017", "SPO_DemandShaping_Create Demand Shaping Monitors"))
				{
					return null;
				}
				if (SPAppRequestContext.IsInitialized && SPAppRequestContext.Current != null)
				{
					return SPAppRequestContext.Current.AppIdentifier;
				}
				return null;
			}
		}

		// Token: 0x1700380A RID: 14346
		// (get) Token: 0x0600BBB4 RID: 48052 RVA: 0x004C23B8 File Offset: 0x004C05B8
		internal static string CurrentAppTitle
		{
			get
			{
				if (SPKillSwitch.IsActivated(SPAppRequestContext.DemandShapingScoreKillSwitchId, "05/31/2017", "SPO_DemandShaping_Create Demand Shaping Monitors"))
				{
					return null;
				}
				if (SPAppRequestContext.IsInitialized && SPAppRequestContext.Current != null && SPServiceContext.Current != null)
				{
					return SPAppRequestContext.Current.GetAppPrincipalInfo(SPServiceContext.Current).Title;
				}
				return null;
			}
		}

		// Token: 0x1700380B RID: 14347
		// (get) Token: 0x0600BBB5 RID: 48053 RVA: 0x004C240E File Offset: 0x004C060E
		internal static bool IsInitialized
		{
			get
			{
				return SPThreadContext.Items.Contains("_Microsoft.SharePoint.SPAppRequestContext_");
			}
		}

		// Token: 0x0600BBB6 RID: 48054 RVA: 0x004C241F File Offset: 0x004C061F
		internal static SPAppRequestContext PeekCurrent()
		{
			return SPThreadContext.Items["_Microsoft.SharePoint.SPAppRequestContext_"] as SPAppRequestContext;
		}

		// Token: 0x0600BBB7 RID: 48055 RVA: 0x004C2435 File Offset: 0x004C0635
		internal static void SetCurrent(SPAppRequestContext appRequestContext)
		{
			SPThreadContext.Items["_Microsoft.SharePoint.SPAppRequestContext_"] = appRequestContext;
		}

		// Token: 0x0600BBB8 RID: 48056 RVA: 0x004C2447 File Offset: 0x004C0647
		internal SPAppPrincipalInfo GetAppPrincipalInfo(SPServiceContext serviceContext)
		{
			if (serviceContext == null)
			{
				throw new ArgumentNullException("serviceContext");
			}
			this.EnsureTenantPermissions(serviceContext, true);
			return this.m_tenantPermissions.AppPrincipal;
		}

		// Token: 0x0600BBB9 RID: 48057 RVA: 0x004C2471 File Offset: 0x004C0671
		internal SPAppPrincipalInstallationMetadata GetAppPrincipalInstallationMetadata(SPServiceContext serviceContext)
		{
			if (serviceContext == null)
			{
				throw new ArgumentNullException("serviceContext");
			}
			this.EnsureTenantPermissions(serviceContext, true);
			return this.m_tenantPermissions.InstallationMetadata;
		}

		// Token: 0x0600BBBA RID: 48058 RVA: 0x004C249C File Offset: 0x004C069C
		public SPAppPrincipal GetAppPrincipal(SPServiceContext serviceContext)
		{
			if (serviceContext == null)
			{
				throw new ArgumentNullException("serviceContext");
			}
			this.EnsureTenantPermissions(serviceContext, true);
			if (this.m_appPrincipal == null)
			{
				this.m_appPrincipal = this.m_tenantPermissions.AppPrincipal.ToAppPrincipal(serviceContext);
			}
			return this.m_appPrincipal;
		}

		// Token: 0x0600BBBB RID: 48059 RVA: 0x004C24EB File Offset: 0x004C06EB
		public bool HasFullControl(SPServiceContext serviceContext)
		{
			if (serviceContext == null)
			{
				throw new ArgumentNullException("serviceContext");
			}
			this.EnsureTenantPermissions(serviceContext, true);
			return this.m_tenantPermissions.HasFullControl;
		}

		// Token: 0x0600BBBC RID: 48060 RVA: 0x004C2515 File Offset: 0x004C0715
		public bool IsAppEnabled(SPServiceContext serviceContext)
		{
			if (serviceContext == null)
			{
				throw new ArgumentNullException("serviceContext");
			}
			this.EnsureTenantPermissions(serviceContext, true);
			return 0 == (this.m_tenantPermissions.AppPrincipal.Flag & 1);
		}

		// Token: 0x1700380C RID: 14348
		// (get) Token: 0x0600BBBD RID: 48061 RVA: 0x004C2549 File Offset: 0x004C0749
		public bool IsAppOnlyRequest
		{
			get
			{
				return this.m_isAppOnlyRequest;
			}
		}

		// Token: 0x0600BBBE RID: 48062 RVA: 0x004C256C File Offset: 0x004C076C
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
			this.EnsureTenantPermissions(serviceContext, true);
			if ((this.m_tenantPermissions.AppPrincipal.Flag & 1) != 0)
			{
				return null;
			}
			return this.m_tenantPermissions.Permissions.FirstOrDefault<SPAppPrincipalTenantPermissionInfo>((SPAppPrincipalTenantPermissionInfo p) => p.ProviderTypeId == permissionProviderId);
		}

		// Token: 0x0600BBBF RID: 48063 RVA: 0x004C25F2 File Offset: 0x004C07F2
		internal SPAppPrincipalWithTenantPermissions EnsureTenantPermissions(SPServiceContext serviceContext, bool throwIfAppNotExits)
		{
			return this.EnsureTenantPermissions(serviceContext, throwIfAppNotExits, false);
		}

		// Token: 0x0600BBC0 RID: 48064 RVA: 0x004C2600 File Offset: 0x004C0800
		private SPAppPrincipalWithTenantPermissions EnsureTenantPermissions(SPServiceContext serviceContext, bool throwIfAppNotExits, bool allowFullReset)
		{
			if (!this.m_tenantPermissionsInited)
			{
				AppRegistration appRegistration = new AppRegistration(serviceContext);
				this.m_tenantPermissions = appRegistration.GetAppPermissions(this.AppIdentifier, null, throwIfAppNotExits, !this.HostHeaderAppPrincipal, allowFullReset, this.m_appPrincipalPerms);
				if (allowFullReset)
				{
					if (this.m_tenantPermissions != null)
					{
						this.m_originalAppIdentifier = this.m_tenantPermissions.AppPrincipal.Name;
					}
					this.m_resolvedHostHeaderAppIdentifier = null;
					this.m_appPrincipal = null;
					this.m_appPrincipalToken = null;
				}
				this.m_siteSubscriptionId = serviceContext.SiteSubscriptionId;
				this.m_tenantPermissionsInited = true;
			}
			else if (!this.m_siteSubscriptionId.Equals(serviceContext.SiteSubscriptionId))
			{
				ULS.SendTraceTag(1622723U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The subscriptions are not same. The stored subscription id is {0}, the request subscription id is {1}.", new object[]
				{
					this.m_siteSubscriptionId.ToString(),
					serviceContext.SiteSubscriptionId.ToString()
				});
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "CrossSiteSubscriptionAccessNotAllowed", new object[0]));
			}
			if (throwIfAppNotExits && this.m_tenantPermissions == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppNotExists", new object[] { this.AppIdentifier }));
			}
			return this.m_tenantPermissions;
		}

		// Token: 0x0600BBC1 RID: 48065 RVA: 0x004C2732 File Offset: 0x004C0932
		internal static void InvalidateCurrent()
		{
			SPThreadContext.Items.Remove("_Microsoft.SharePoint.SPAppRequestContext_");
		}

		// Token: 0x0600BBC2 RID: 48066 RVA: 0x004C2743 File Offset: 0x004C0943
		private static bool HasClientIdHeader(HttpContext context)
		{
			return context != null && context.Request != null && context.Request.Headers != null && !string.IsNullOrEmpty(context.Request.Headers["X-SP-ClientId"]);
		}

		// Token: 0x04006E5D RID: 28253
		private const string SPAppRequestContextThreadContextKey = "_Microsoft.SharePoint.SPAppRequestContext_";

		// Token: 0x04006E5E RID: 28254
		private static readonly Guid throwUnauthorizedWhenTenantPermissionsNotFoundKillSwitch = new Guid("{D5240D53-E5E3-4893-9597-5C8EC7F1C1DF}");

		// Token: 0x04006E5F RID: 28255
		internal static readonly Guid DemandShapingScoreKillSwitchId = new Guid("b160ed96-ad87-4666-8399-166ffb2bae74");

		// Token: 0x04006E60 RID: 28256
		private bool m_tenantPermissionsInited;

		// Token: 0x04006E61 RID: 28257
		private SPAppPrincipalWithTenantPermissions m_tenantPermissions;

		// Token: 0x04006E62 RID: 28258
		private SPSiteSubscriptionIdentifier m_siteSubscriptionId;

		// Token: 0x04006E63 RID: 28259
		private string m_originalAppIdentifier;

		// Token: 0x04006E64 RID: 28260
		private Uri m_hostHeaderAppRequestUrl;

		// Token: 0x04006E65 RID: 28261
		private string m_resolvedHostHeaderAppIdentifier;

		// Token: 0x04006E66 RID: 28262
		private SPAppSiteLookupInfoRequestContainer m_appSiteLookupInfo;

		// Token: 0x04006E67 RID: 28263
		private bool m_isAppOnlyRequest;

		// Token: 0x04006E68 RID: 28264
		private SPAppPrincipal m_appPrincipal;

		// Token: 0x04006E69 RID: 28265
		private string m_appPrincipalPerms;

		// Token: 0x04006E6A RID: 28266
		private SPAppPrincipalToken m_appPrincipalToken;
	}
}
