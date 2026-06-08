using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Web.Security;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPWindowsClaimsAuthenticationHttpModule : IHttpModule
{
	private const string roleManagerModuleName = "RoleManager";

	internal const string rgchMSSearch = "MS Search";

	private static readonly Guid UseUtilityLoadForSiteSubscription = new Guid("CE7AE541-ACBF-4204-88B1-68E01F1A1C05");

	public void Dispose()
	{
	}

	public void Init(HttpApplication context)
	{
		if (context != null)
		{
			context.AuthenticateRequest += AuthenticateRequest;
			context.PostAuthenticateRequest += PostAuthenticateRequest;
			if (context.Modules["RoleManager"] is RoleManagerModule roleManagerModule)
			{
				roleManagerModule.GetRoles += SPRoleManagerModuleEvents.GetRoles;
			}
		}
	}

	private void AuthenticateRequest(object sender, EventArgs e)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		ULS.SendTraceTag(2160784u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPWinClaimsAuth.OnAuthenticateRequest: Start");
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SharedAccessSpeedup) && SPRequestModule.SkipAuthForThisRequest())
		{
			ULS.SendTraceTag(6304769u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Request for a file {0} that doesn't need auth. Skipping Authentication phase.", new object[1] { HttpContext.Current.Request.Path });
			return;
		}
		HttpApplication httpApplication = sender as HttpApplication;
		HttpContext context = httpApplication.Context;
		SPFederationAuthenticationModule fam = FederatedAuthentication.WSFederationAuthenticationModule as SPFederationAuthenticationModule;
		SessionAuthenticationModule sessionAuthenticationModule = FederatedAuthentication.SessionAuthenticationModule;
		if (!IsClaimsMode((WSFederationAuthenticationModule)(object)fam))
		{
			ULS.SendTraceTag(1431181u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Claims windows auth module is registed but we are not in claims mode.");
		}
		else
		{
			if (ForceSignoutIfWindowsIdentityIsNeededButMissing(context, sessionAuthenticationModule))
			{
				return;
			}
			SPClaimsCounterScope val = new SPClaimsCounterScope();
			try
			{
				using WindowsIdentity windowsIdentity = GetWindowsIdentityFromContext(context);
				if (windowsIdentity == null)
				{
					ULS.SendTraceTag(1431182u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "No windows identity for request url '{0}' so no action taken.", new object[1] { SPAlternateUrl.ContextUri });
					return;
				}
				bool windowsOnly = false;
				if (!IsForceWindowsMode(context, (WSFederationAuthenticationModule)(object)fam, sessionAuthenticationModule, out windowsOnly))
				{
					ULS.SendTraceTag(1431183u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Not in a situation where the request url '{0}' is forcing windows auth so no action taken.", new object[1] { SPAlternateUrl.ContextUri });
					return;
				}
				SessionSecurityToken sessionSecurityToken = null;
				if (HttpContext.Current.Request.ServerVariables["AUTH_FORCE_WINDOWS_MODE_NOCACHE"] != null)
				{
					ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Cache entry is marked as invalid so ignoring.");
				}
				else
				{
					sessionSecurityToken = GetTokenFromCache(context, windowsIdentity);
				}
				bool writeCookie = ShouldWriteCookie(windowsOnly, sessionSecurityToken);
				PerformClaimsAuthenticationForUser(context, fam, sessionAuthenticationModule, windowsIdentity, sessionSecurityToken, writeCookie);
				NameValueCollection serverVariables = context.Request.ServerVariables;
				if (serverVariables["LOGON_USER"] != null)
				{
					serverVariables["LOGON_USER"] = ((IPrincipal)sessionAuthenticationModule.ContextSessionSecurityToken.ClaimsPrincipal).Identity.Name;
					ULS.SendTraceTag(1431184u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Updating header '{0}' with value '{1}' for the request url '{2}'.", new object[3]
					{
						"LOGON_USER",
						serverVariables["LOGON_USER"],
						SPAlternateUrl.ContextUri
					});
				}
				SPWindowsTokenCacheServiceProxy.CacheHandleIfNeeded(windowsIdentity);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			ULS.SendTraceTag(2160785u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPWinClaimsAuth.OnAuthenticateRequest: End");
		}
	}

	private bool ShouldWriteCookie(bool windowsOnly, SessionSecurityToken sessionSecurityToken)
	{
		bool flag = false;
		if (windowsOnly)
		{
			ULS.SendTraceTag(19400084u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ShouldWriteCookie: 'false'. WindowsOnly: 'true'.");
			return false;
		}
		if (sessionSecurityToken == null)
		{
			ULS.SendTraceTag(19400085u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ShouldWriteCookie: 'false'. SessionSecurityToken: 'null'.");
			return false;
		}
		Claim singleClaim;
		if ((singleClaim = SPSessionSecurityTokenExtensions.GetSingleClaim(sessionSecurityToken, SPClaimTypes.TokenReference)) == null)
		{
			ULS.SendTraceTag(19400086u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ShouldWriteCookie: 'false'. TokenReference: 'null'.");
			return false;
		}
		if (string.IsNullOrEmpty(singleClaim.Value))
		{
			ULS.SendTraceTag(19400087u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ShouldWriteCookie: 'false'. TokenReferenceValue: 'null'.");
			return false;
		}
		ULS.SendTraceTag(19400088u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ShouldWriteCookie: 'true'.");
		return true;
	}

	private void PostAuthenticateRequest(object sender, EventArgs e)
	{
		ULS.SendTraceTag(2160786u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPWinClaimsAuth.PostAuthenticateRequest: Start");
		bool flag = false;
		HttpApplication httpApplication = sender as HttpApplication;
		HttpContext context = httpApplication.Context;
		if (!context.User.Identity.IsAuthenticated)
		{
			Uri contextUri = SPAlternateUrl.ContextUri;
			SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(contextUri);
			if (settingsForContext != null && !settingsForContext.OnlyUseWindowsClaimsAuthenticationProvider && context.Request.Headers["X-FORMS_BASED_AUTH_ACCEPTED"] != null && context.Request.Headers["X-FORMS_BASED_AUTH_ACCEPTED"].Equals("f", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(1431185u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Multiauth SPWebApplication with widnows enabled and MS-OFBA accepted was set to false for the request url '{0}'.", new object[1] { contextUri });
				flag = true;
			}
		}
		if (flag)
		{
			SPUtility.SendAccessDeniedHeader((Exception)new UnauthorizedAccessException());
		}
		ULS.SendTraceTag(2160787u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPWinClaimsAuth.PostAuthenticateRequest: End");
	}

	internal static bool IsWindowsIdentityNeededAndMissing(HttpContext context, NTAccount ntAccount)
	{
		return IsWindowsIdentityNeededAndMissing(context, ntAccount, null);
	}

	private static bool IsWindowsIdentityNeededAndMissing(HttpContext context, NTAccount ntAccount, IClaimsIdentity iclaimsIdentity)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		bool flag = false;
		if (!context.Request.Url.AbsoluteUri.Contains(".aspx") && !context.Request.Url.AbsoluteUri.Contains(".asmx") && !context.Request.Url.AbsoluteUri.Contains(".svc"))
		{
			return false;
		}
		if (iclaimsIdentity != null && !SPWindowsTokenCacheServiceProxy.IsUserHandleNeededAndCached(iclaimsIdentity))
		{
			return true;
		}
		if (null != ntAccount && !SPWindowsTokenCacheServiceProxy.IsUserHandleNeededAndCached(ntAccount))
		{
			return true;
		}
		return false;
	}

	private bool ForceSignoutIfWindowsIdentityIsNeededButMissing(HttpContext context, SessionAuthenticationModule sam)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (sam == null)
		{
			throw new ArgumentNullException("sam");
		}
		bool result = false;
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val != null && (context.Request.Url.AbsoluteUri.Contains(".aspx") || context.Request.Url.AbsoluteUri.Contains(".asmx") || context.Request.Url.AbsoluteUri.Contains(".svc")) && !SPWindowsTokenCacheServiceProxy.IsUserHandleNeededAndCached(val))
		{
			ULS.SendTraceTag(1431186u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Forcing the signout of '{0}' because the request url '{1}' needs a windows identity and we don't have it cached.", new object[2]
			{
				((IIdentity)val).Name,
				SPAlternateUrl.ContextUri
			});
			result = true;
			sam.SignOut();
			context.Items["ForcedSignout"] = true;
		}
		return result;
	}

	private SessionSecurityToken GetTokenFromCache(HttpContext context, WindowsIdentity windowsIdentity)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (windowsIdentity == null)
		{
			throw new ArgumentNullException("windowsIdentity");
		}
		SessionSecurityToken val = null;
		SPTokenCache current = SPTokenCache.Current;
		if (current == null)
		{
			ULS.SendTraceTag(1431187u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SessionSecurityTokenHandler is missing for request url '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
		}
		else
		{
			string value = windowsIdentity.User.Value;
			SPClaim val2 = SPActiveDirectoryClaimProvider.CreateUserKeyClaim(value);
			string identity = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(val2.ClaimType, val2.Value, val2.ValueType, val2.OriginalIssuer);
			val = (SessionSecurityToken)((!SPKillSwitch.IsActivated(UseUtilityLoadForSiteSubscription, "7/24/2017", "Use the SPUtility to load the site subscription from URI.")) ? /*isinst with value type is only supported in some contexts*/: /*isinst with value type is only supported in some contexts*/);
			if (val == null)
			{
				ULS.SendTraceTag(1431188u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Claims Windows Sign-In: User '{0}' for request url '{1}' does not have a cached SessionSecurityToken.", new object[2]
				{
					windowsIdentity.Name,
					SPAlternateUrl.ContextUri
				});
			}
			else
			{
				ULS.SendTraceTag(1431189u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Claims Windows Sign-In: User '{0}' for request url '{1}' has cached SessionSecurityToken for request url '{1}'.", new object[2]
				{
					windowsIdentity.Name,
					SPAlternateUrl.ContextUri
				});
			}
		}
		return val;
	}

	private void PerformClaimsAuthenticationForUser(HttpContext context, SPFederationAuthenticationModule fam, SessionAuthenticationModule sam, WindowsIdentity windowsIdentity, SessionSecurityToken sessionSecurityToken, bool writeCookie)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (windowsIdentity == null)
		{
			throw new ArgumentNullException("windowsIdentity");
		}
		if (sessionSecurityToken != null)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					try
					{
						SPThreadContext.Items["SPTokenCacheDontCacheToken"] = true;
						ULS.SendTraceTag(1431190u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Claims Windows Sign-In: For user '{0}' on request url '{1}' using cached token for authenticationession.", new object[2]
						{
							windowsIdentity.Name,
							SPAlternateUrl.ContextUri
						});
						sam.AuthenticateSessionSecurityToken(sessionSecurityToken, writeCookie);
					}
					finally
					{
						SPThreadContext.Items["SPTokenCacheDontCacheToken"] = null;
					}
				};
			}
			SecurityContext.RunAsProcess(val);
			return;
		}
		using (windowsIdentity.Impersonate())
		{
			SecurityToken securityToken = GetSecurityTokenForCurrentWindowsIdentity(context);
			SecurityContext.RunAsProcess((CodeToRunElevated)delegate
			{
				securityToken = SPSecurityContext.GetSecurityToken((GenericXmlSecurityToken)securityToken);
				ULS.SendTraceTag(1431191u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Claims Windows Sign-In: Siginging in the the user '{0}' for request url '{1}'.", new object[2]
				{
					windowsIdentity.Name,
					SPAlternateUrl.ContextUri
				});
				fam.SetPrincipalAndWriteSessionToken(securityToken, SPSessionTokenWriteType.WriteDefaultCookie);
				ULS.SendTraceTag(1431192u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Claims Windows Sign-In: Successfully signed-in the the user '{0}' for request url '{1}'.", new object[2]
				{
					windowsIdentity.Name,
					SPAlternateUrl.ContextUri
				});
			});
		}
	}

	private static bool IsWindowsClaimsAuthOnlyContext(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.Request == null)
		{
			throw new ArgumentException(null, "context");
		}
		bool result = false;
		SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri);
		if (settingsForContext == null)
		{
			ULS.SendTraceTag(1431193u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Could not get SPIisSettings for for request url '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
			throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "IISSettingsNotFound", new object[0]), "context");
		}
		if (settingsForContext.UseWindowsClaimsAuthenticationProvider)
		{
			ULS.SendTraceTag(1431194u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "We are in claims windows only mode for for request url '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
			result = settingsForContext.OnlyUseWindowsClaimsAuthenticationProvider;
		}
		return result;
	}

	private static bool RequestQueryStringHasReturnUrlKey(HttpRequest request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		bool result = false;
		string[] allKeys = request.QueryString.AllKeys;
		foreach (string a in allKeys)
		{
			if (string.Equals(a, SPGlobal.strReturnUrl, StringComparison.OrdinalIgnoreCase))
			{
				result = true;
				ULS.SendTraceTag(1431195u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Found '{0}' query string key in query string for request url '{1}'.", new object[2]
				{
					SPGlobal.strReturnUrl,
					SPAlternateUrl.ContextUri
				});
				break;
			}
		}
		return result;
	}

	private static bool ReturnUrlIsAuthenticatePage(string returnUrl)
	{
		bool flag = false;
		if (string.IsNullOrEmpty(returnUrl))
		{
			ULS.SendTraceTag(1431196u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Return url is empty or null and thus not the '{0}' page.", new object[1] { "Authenticate.aspx" });
		}
		else
		{
			Uri uri = new Uri(returnUrl, UriKind.RelativeOrAbsolute);
			if (!uri.IsAbsoluteUri)
			{
				uri = new Uri(new Uri("http://localhost/"), uri);
			}
			if (!string.IsNullOrEmpty(uri.AbsolutePath))
			{
				flag = uri.AbsolutePath.EndsWith("Authenticate.aspx", StringComparison.OrdinalIgnoreCase);
			}
			ULS.SendTraceTag(1431197u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Return url '{0}' is{1} for the '{2}' page.", new object[3]
			{
				uri,
				flag ? string.Empty : " not",
				"Authenticate.aspx"
			});
		}
		return flag;
	}

	internal static string RequestedPageLocation(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		string text = null;
		string text2 = null;
		string text3 = null;
		bool flag = false;
		if (SPRequestParameterUtility.IsNotNull(context.Request))
		{
			text2 = SPRequestParameterUtility.GetValue<string>(context.Request, SPGlobal.strReturnUrl);
			text3 = SPRequestParameterUtility.GetValue<string>(context.Request, "Source");
			flag = !string.IsNullOrEmpty(text3);
		}
		if (ReturnUrlIsAuthenticatePage(text2) && flag)
		{
			text = text3;
		}
		else if (!string.IsNullOrEmpty(text2))
		{
			text = text2;
		}
		else if (RequestQueryStringHasReturnUrlKey(context.Request) && flag)
		{
			text = text3;
		}
		else if (IsWindowsClaimsAuthOnlyContext(context))
		{
			text = SPAlternateUrl.ContextUri.AbsoluteUri;
		}
		if (text == null)
		{
			text = SPSecurityContext.GetSafeAppliesToFromHttpContext().AbsoluteUri;
		}
		return text;
	}

	private static Uri AppliesTo(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		Uri result = null;
		Uri webApplicationUriForHttpContext = SPClaimProviderManager.GetWebApplicationUriForHttpContext();
		if (null == webApplicationUriForHttpContext)
		{
			ULS.SendTraceTag(1764781362u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Could not determine a valid web application/zone for '{0}'.", new object[1] { "Authenticate.aspx" });
			throw new InvalidOperationException();
		}
		string text = RequestedPageLocation(context);
		Uri result2 = null;
		if (Uri.TryCreate(SPHttpUtility.UrlKeyValueDecode(text), UriKind.RelativeOrAbsolute, out result2))
		{
			if (result2.IsAbsoluteUri)
			{
				result2 = new Uri(result2.GetComponents(UriComponents.Path, UriFormat.SafeUnescaped), UriKind.Relative);
			}
			result = new Uri(webApplicationUriForHttpContext, result2);
		}
		return result;
	}

	private static SecurityToken GetSecurityTokenForCurrentWindowsIdentity(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		Uri uri = AppliesTo(context);
		return SPSecurityContext.SecurityTokenForLegacyLoginContext(uri);
	}

	private WindowsIdentity GetWindowsIdentityFromContext(HttpContext context)
	{
		if (context == null || context.Request == null)
		{
			return null;
		}
		WindowsIdentity result = null;
		string text = context.Request.ServerVariables["LOGON_USER"];
		string text2 = context.Request.ServerVariables["AUTH_TYPE"];
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && !string.Equals(text2, "Federation", StringComparison.OrdinalIgnoreCase))
		{
			IIdentity identity = Thread.CurrentPrincipal.Identity;
			IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
			if (val != null && ((IIdentity)val).IsAuthenticated)
			{
				ULS.SendTraceTag(34177813u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Can't instantiate WindowsIdentity for user <name>'{0}'</name> and authentication type '{1}'. ClaimsIdentity IsAuthenticated '{2}'", new object[3]
				{
					text,
					text2,
					((IIdentity)val).IsAuthenticated
				});
			}
			else
			{
				HttpWorkerRequest httpWorkerRequest = ((IServiceProvider)context).GetService(typeof(HttpWorkerRequest)) as HttpWorkerRequest;
				if (httpWorkerRequest != null)
				{
					try
					{
						result = new WindowsIdentity(httpWorkerRequest.GetUserToken(), text2, WindowsAccountType.Normal, isAuthenticated: true);
						ULS.SendTraceTag(34177814u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Successfully instantiate WindowsIdentity for user <name>'{0}'</name> and authentication type '{1}'.", new object[2] { text, text2 });
					}
					catch
					{
						ULS.SendTraceTag(1731488057u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Can't instantiate WindowsIdentity for user <name>'{0}'</name> and authentication type '{1}'.", new object[2] { text, text2 });
						result = null;
					}
				}
				else
				{
					ULS.SendTraceTag(34177815u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Can't instantiate WindowsIdentity for user <name>'{0}'</name> and authentication type '{1}'. Http worker request '{2}'", new object[3] { text, text2, httpWorkerRequest });
				}
			}
		}
		else
		{
			ULS.SendTraceTag(34177816u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Can't instantiate WindowsIdentity for user <name>'{0}'</name> and authentication type '{1}'.", new object[2] { text, text2 });
		}
		return result;
	}

	private static bool IsClaimsMode(WSFederationAuthenticationModule fam)
	{
		bool flag = false;
		if (fam == null)
		{
			ULS.SendTraceTag(1431198u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "The WSFederationAuthenticationModule is not registed.");
			return false;
		}
		return true;
	}

	internal static bool IsForceWindowsMode(HttpContext context, WSFederationAuthenticationModule fam, SessionAuthenticationModule sam, out bool windowsOnly)
	{
		bool flag = false;
		SPIisSettings val = null;
		windowsOnly = false;
		if (fam == null || sam == null)
		{
			ULS.SendTraceTag(1431199u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Neither the WSFederationAuthenticationModule or the SessionAuthenticationModule are registed.");
			flag = false;
		}
		else if (context.Request.ServerVariables["AUTH_FORCE_WINDOWS_MODE"] != null)
		{
			ULS.SendTraceTag(1431200u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "We are in the cache miss pipeline.");
			flag = true;
		}
		else if (context.Request.Url.AbsolutePath.StartsWith("/_windows", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1431201u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Request to the /_windows/ auth page.");
			flag = true;
		}
		else if (context.Items["ForcedSignout"] == null && (sam.CookieHandler.Read() != null || fam.CanReadSignInResponse(context.Request)))
		{
			ULS.SendTraceTag(1681013111u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Detected FedAuth cookie to use, skipped.");
			flag = false;
		}
		else if ((val = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri)) == null)
		{
			ULS.SendTraceTag(1431202u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Couldn't get SPIisSettings for request url '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
			flag = false;
		}
		else if (!val.UseClaimsAuthentication)
		{
			ULS.SendTraceTag(1431203u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Not in claims mode.");
			flag = false;
		}
		else if (!val.UseWindowsClaimsAuthenticationProvider)
		{
			ULS.SendTraceTag(1431232u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Not in claims mode or not in windows claims mode.");
			flag = false;
		}
		else if (context.Request.Url.AbsolutePath.StartsWith("/_login", StringComparison.OrdinalIgnoreCase))
		{
			flag = false;
		}
		else if (context.Request.UserAgent != null && context.Request.UserAgent.Contains("MS Search"))
		{
			ULS.SendTraceTag(1681013112u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Detected Search Crawler, proceeding with short-circuited NTLM-based login.");
			flag = true;
		}
		else if (context.Request.Url.AbsolutePath.EndsWith(".asmx", StringComparison.OrdinalIgnoreCase) || context.Request.Url.AbsolutePath.EndsWith(".svc", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(7910808u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Detected ASMX web service requests, proceeding with short-circuited NTLM-based login (Using URL absolute path).");
			flag = true;
		}
		else if (!val.UseWindowsClaimsAuthenticationProvider || !val.OnlyUseWindowsClaimsAuthenticationProvider)
		{
			flag = ((context.Request.Headers["X-FORMS_BASED_AUTH_ACCEPTED"] != null && context.Request.Headers["X-FORMS_BASED_AUTH_ACCEPTED"].Equals("f", StringComparison.OrdinalIgnoreCase)) ? true : false);
		}
		else
		{
			ULS.SendTraceTag(1431234u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "Windows only claims auth enabled, proceeding with short-circuited NTLM-based login.");
			flag = true;
		}
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOnPremOAuthCookieExchange))
		{
			if (val == null && (val = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri)) == null)
			{
				ULS.SendTraceTag(1644432u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Couldn't get SPIisSettings for request url '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
				windowsOnly = false;
			}
			else if (val.UseWindowsClaimsAuthenticationProvider && 1 == val.ClaimsAuthenticationProviders.Count())
			{
				windowsOnly = true;
			}
			else
			{
				windowsOnly = false;
			}
		}
		else if (SPUtility.IsClaimsWindowsAuthenticationOnly(SPAlternateUrl.ContextUri))
		{
			windowsOnly = true;
		}
		else
		{
			windowsOnly = false;
		}
		return flag;
	}
}
