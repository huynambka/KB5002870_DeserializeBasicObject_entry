using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.IdentityModel.Tokens;
using System.Net;
using System.Security.Permissions;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

[ClientCallableType(Name = "NativeClient", ServerTypeId = "{5B5B3A87-6976-4485-96A7-55A324AF6CE0}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPOAuthNativeClientAuthenticationService
{
	internal class SPOAuthNativeClientAuthenticationServiceEndPoints
	{
		internal const string CookieEndPointRelativeUri = "/_api/SP.OAuth.NativeClient/Authenticate";

		public Uri CookieUri { get; set; }
	}

	internal class SPOAuthNativeClientAuthenticationServiceHeader
	{
		public const string CookieUriRequiredHeader = "X-MS-CookieUri-Requested";

		public const string FeatureVersionHeader = "X-FeatureVersion";
	}

	internal class SPOAuthNativeClientAuthenticationServiceHeaderValue
	{
		public const string TrueString = "t";

		public const string FalseString = "f";

		public const string Version_Zero = "0";

		public const string Version_One = "1";
	}

	internal class SPIIdentityContextDiagnostics
	{
		public IIdentityContext IdentityContext { get; private set; }

		public string ActorNameId { get; private set; }

		private SPIIdentityContextDiagnostics()
		{
		}

		public static SPIIdentityContextDiagnostics Create(IIdentityContext identityContext)
		{
			if (identityContext == null)
			{
				throw new ArgumentNullException("identityContext");
			}
			ClaimsIdentityCollection identity = identityContext.Identity;
			SPIdentityClaimSet sPIdentityClaimSet = null;
			Claim val = null;
			string text = string.Empty;
			IClaimsIdentity val2;
			if (identity == null || identity.Count == 0)
			{
				ULS.SendTraceTag(6148448u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPIIdentityContextDiagnostics: Couldn't find a single identity.");
			}
			else if ((val2 = identity[0]) == null)
			{
				ULS.SendTraceTag(6148449u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPIIdentityContextDiagnostics: Identity is null.");
			}
			else if (val2.Actor == null)
			{
				ULS.SendTraceTag(6148450u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPIIdentityContextDiagnostics: Actor is null.");
			}
			else if ((sPIdentityClaimSet = SPIdentityClaimSet.CreateFromClaimsIdentity(val2)) == null)
			{
				ULS.SendTraceTag(6148451u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPIIdentityContextDiagnostics: Couldn't read actor claims.");
			}
			else if ((val = sPIdentityClaimSet.NameId) == null)
			{
				ULS.SendTraceTag(6148480u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPIIdentityContextDiagnostics: Actor nameid claim is null.");
			}
			else
			{
				text = val.Value;
				ULS.SendTraceTag(6148481u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIIdentityContextDiagnostics: Actor name id claim value is '{0}'.", text);
			}
			SPIIdentityContextDiagnostics sPIIdentityContextDiagnostics = new SPIIdentityContextDiagnostics();
			sPIIdentityContextDiagnostics.IdentityContext = identityContext;
			sPIIdentityContextDiagnostics.ActorNameId = text;
			return sPIIdentityContextDiagnostics;
		}

		public override string ToString()
		{
			return $"[IdentityType: {IdentityContext.IdentityType.ToString()}, TokenType: {IdentityContext.TokenType.ToString()}, Actor: {ActorNameId}]";
		}
	}

	private const string microsoftTeamsClientAppId = "1fec8e78-bce4-4aaf-ab1b-5451cc387264";

	private const string microsoftTeamsWebClientAppId = "5e3ce6c0-2b1f-4285-8d4b-75ee78787346";

	internal const string OutlookUserAgentPrefix = "Microsoft Office Outlook";

	internal static readonly Guid MsTeamsAppIdKillSwitch = new Guid("07aa5688-79c8-41c9-8b29-9d8602903115");

	internal static SPOAuthNativeClientAuthenticationServiceEndPoints EndPointsForCurrentRequestOrThrow
	{
		get
		{
			if (null == SPAlternateUrl.ContextUri)
			{
				ULS.SendTraceTag(4478223u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPAlternateUrl.ContextUri is not available.");
				throw new InvalidOperationException();
			}
			SPOAuthNativeClientAuthenticationServiceEndPoints sPOAuthNativeClientAuthenticationServiceEndPoints = new SPOAuthNativeClientAuthenticationServiceEndPoints();
			Uri siteCollectionUri = GetSiteCollectionUri(SPAlternateUrl.ContextUri);
			if (null != siteCollectionUri)
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthSupportFilesDomain))
				{
					Uri contextUri = SPAlternateUrl.ContextUri;
					if (Uri.Compare(siteCollectionUri, contextUri, UriComponents.Host, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0)
					{
						ULS.SendTraceTag(25523156u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeFlowHandler: Using primaryUri to build the native client authentication endpoint.");
						sPOAuthNativeClientAuthenticationServiceEndPoints.CookieUri = new Uri(siteCollectionUri.AbsoluteUri.TrimEnd('/') + "/_api/SP.OAuth.NativeClient/Authenticate");
					}
					else
					{
						ULS.SendTraceTag(25523157u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler: Using alternateUri to build the native client authentication endpoint.");
						sPOAuthNativeClientAuthenticationServiceEndPoints.CookieUri = new Uri(contextUri.Scheme + Uri.SchemeDelimiter + contextUri.Host + "/_api/SP.OAuth.NativeClient/Authenticate");
					}
				}
				else
				{
					sPOAuthNativeClientAuthenticationServiceEndPoints.CookieUri = new Uri(siteCollectionUri.AbsoluteUri.TrimEnd('/') + "/_api/SP.OAuth.NativeClient/Authenticate");
				}
			}
			else
			{
				ULS.SendTraceTag(5010721u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler: Couldn't construct Cookie Uri");
			}
			return sPOAuthNativeClientAuthenticationServiceEndPoints;
		}
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public SPOAuthNativeClientAuthenticationService()
	{
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public void Authenticate()
	{
		try
		{
			ULS.SendTraceTag(4478226u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler: OAuthNativeAuthenticationFlow Feature is ON.");
			if (IsCallerAuthorized())
			{
				SetResponseCookies();
			}
			else
			{
				SendUserImpersonationRequired();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6657625u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler: Authenticate() threw an exception. e:{0}", ex.ToString());
			ClientServiceException ex2 = new ClientServiceException();
			ex2.ErrorInformation = new ErrorInformation();
			ex2.ErrorInformation.HttpStatusCode = HttpStatusCode.Forbidden;
			throw ex2;
		}
	}

	public static bool IsServiceRequest()
	{
		return IsServiceRequest(null);
	}

	public static bool IsServiceRequest(HttpRequest request)
	{
		bool flag = false;
		Uri contextUri = SPAlternateUrl.ContextUri;
		if (!contextUri.AbsolutePath.EndsWith("/_api/SP.OAuth.NativeClient/Authenticate", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(4850659u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeClient:IsServiceRequest: No, Uri doesn't have cookie endpoint uri. Actual Path: '{0}'.", contextUri.AbsolutePath);
			flag = false;
		}
		else if (request != null && string.IsNullOrEmpty(request.Headers[HttpRequestHeader.Authorization.ToString()]))
		{
			ULS.SendTraceTag(4850688u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeClient:IsServiceRequest: No, Authorization Header is empty.");
			flag = false;
		}
		else if (!IsCallerAuthorized())
		{
			ULS.SendTraceTag(4850689u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeClient:IsServiceRequest: No, Caller was not authorized to use this endpoint.");
			flag = false;
		}
		else
		{
			ULS.SendTraceTag(4850690u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeClient:IsServiceRequest: Yes.");
			flag = true;
		}
		ULS.SendTraceTag(4850691u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Request to uri '{0}' is{1} a service request.", contextUri.GetLeftPart(UriPartial.Path), flag ? string.Empty : " not ");
		return flag;
	}

	internal static bool IsOutlookClient(HttpContext httpContext)
	{
		bool result = false;
		if (httpContext == null)
		{
			throw new ArgumentNullException("httpContext");
		}
		HttpRequest request = httpContext.Request;
		if (request == null)
		{
			ULS.SendTraceTag(37065377u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "httpContext is null.");
			return false;
		}
		string userAgent = request.UserAgent;
		if (string.IsNullOrEmpty(userAgent))
		{
			ULS.SendTraceTag(37065378u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "User-Agent is empty");
			result = false;
		}
		else if (userAgent.ToLower().Contains("Microsoft Office Outlook".ToLower()))
		{
			ULS.SendTraceTag(37065379u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "User-Agent contains '{0}'.", "Microsoft Office Outlook");
			result = true;
		}
		return result;
	}

	private static Uri GetSiteCollectionUri(Uri requestUri)
	{
		if (null == requestUri)
		{
			throw new ArgumentNullException("requestUri");
		}
		Uri requestUri2 = requestUri;
		Guid applicationId = Guid.Empty;
		Guid contentDatabaseId = Guid.Empty;
		Guid siteId = Guid.Empty;
		Guid siteSubscriptionId = Guid.Empty;
		bool lookupRequiredContext = false;
		bool hostHeaderIsSiteName = false;
		bool appWebRequest = false;
		string appHostHeaderRedirectDomain = null;
		string appSiteDomainPrefix = null;
		string subscriptionName = null;
		string appSiteDomainId = null;
		Uri primaryUri = null;
		try
		{
			SPFarm local = SPFarm.Local;
			SPSite.LookupSiteInfo(local, contextSite: false, swapSchemeForPathBasedSites: false, ref requestUri2, out lookupRequiredContext, out applicationId, out contentDatabaseId, out siteId, out siteSubscriptionId, out SPUrlZone _, out string _, out hostHeaderIsSiteName, out appWebRequest, out appHostHeaderRedirectDomain, out appSiteDomainPrefix, out subscriptionName, out appSiteDomainId, out primaryUri);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(4478228u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "LookupSiteInfo failed for {0}", requestUri2.ToString());
		}
		return primaryUri;
	}

	private static bool IsCallerAuthorized()
	{
		bool flag = false;
		string empty = string.Empty;
		SPIncomingApplicationContext withoutCreating;
		if ((withoutCreating = SPThreadContext.GetWithoutCreating<SPIncomingApplicationContext>()) == null)
		{
			ULS.SendTraceTag(4478229u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: No, No application context is set. Is this an OAuth Native Client Call?.");
		}
		else if (string.IsNullOrWhiteSpace(empty = withoutCreating.Context))
		{
			ULS.SendTraceTag(4478230u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: No, No application context string is set. Does the app have user impersonation scope?.");
		}
		else if (SPConfigUtility.IsCodeEnabled(ExpFeatureId.AuthZenNativeClientUserImpersonationScopeMismatch, SPConfigUtility.FlightEnvironment.OnPremAndSPO) && !(flag = empty.IndexOf("user_impersonation", StringComparison.OrdinalIgnoreCase) >= 0))
		{
			ULS.SendTraceTag(7864737u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: No, Client context doesn't have user impersonation rights. Expected: '*{0}', Found: '{1}'.", "user_impersonation", empty);
		}
		else if (!SPConfigUtility.IsCodeEnabled(ExpFeatureId.AuthZenNativeClientUserImpersonationScopeMismatch, SPConfigUtility.FlightEnvironment.OnPremAndSPO) && !(flag = empty.Equals("user_impersonation", StringComparison.OrdinalIgnoreCase)))
		{
			ULS.SendTraceTag(4478231u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: No, Client context doesn't have user impersonation rights. Expected: '{0}', Found: '{1}'.", "user_impersonation", empty);
		}
		else if (SPConfigUtility.IsCodeEnabled(ExpFeatureId.AuthZenAcceptUserImpersonationScope, SPConfigUtility.FlightEnvironment.OnPremAndSPO) && !(flag = IsCurrentAppRequestNativeClientUsingTokenContext()))
		{
			ULS.SendTraceTag(6148444u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: No, Not a native flow request using token context.");
		}
		else if (!SPConfigUtility.IsCodeEnabled(ExpFeatureId.AuthZenAcceptUserImpersonationScope, SPConfigUtility.FlightEnvironment.OnPremAndSPO) && !(flag = IsCurrentAppRequestNativeClient()))
		{
			ULS.SendTraceTag(4478232u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: No, Not a native flow request");
		}
		else
		{
			ULS.SendTraceTag(4478233u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeFlowHandler:IsCallerAuthorized: Yes");
			flag = true;
		}
		if (SPConfigUtility.IsCodeEnabled(ExpFeatureId.AuthZenAllowMicrosofTeamsToken, SPConfigUtility.FlightEnvironment.OnPremAndSPO))
		{
			if (SPKillSwitch.IsActivated(MsTeamsAppIdKillSwitch, "4/16/2018", "Use of SPIncomingApplicationContext"))
			{
				if (!flag && !string.IsNullOrEmpty(withoutCreating.AppId))
				{
					ULS.SendTraceTag(34996898u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: AppId = {0}.", withoutCreating.AppId);
					flag = withoutCreating.AppId.Equals("1fec8e78-bce4-4aaf-ab1b-5451cc387264", StringComparison.OrdinalIgnoreCase) || withoutCreating.AppId.Equals("5e3ce6c0-2b1f-4285-8d4b-75ee78787346", StringComparison.OrdinalIgnoreCase);
					if (flag)
					{
						ULS.SendTraceTag(34996899u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: true since AppId = {0} overrides the permissions.", withoutCreating.AppId);
					}
				}
			}
			else if (!flag)
			{
				if (SPAppRequestContext.Current != null && !string.IsNullOrEmpty(SPAppRequestContext.Current.ClientId))
				{
					string clientId = SPAppRequestContext.Current.ClientId;
					ULS.SendTraceTag(36983774u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: AppId = {0}.", clientId);
					flag = clientId.Equals("1fec8e78-bce4-4aaf-ab1b-5451cc387264", StringComparison.OrdinalIgnoreCase) || clientId.Equals("5e3ce6c0-2b1f-4285-8d4b-75ee78787346", StringComparison.OrdinalIgnoreCase);
					if (flag)
					{
						ULS.SendTraceTag(36983775u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: true since AppId = {0} overrides the permissions.", clientId);
					}
				}
				else
				{
					ULS.SendTraceTag(36983776u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: Unable for find CurrentAppId.");
				}
			}
		}
		return flag;
	}

	public static bool IsFedAuthCookieRequest()
	{
		bool result = false;
		try
		{
			ULS.SendTraceTag(21804238u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsFedAuthCookieRequest: Get FedAuth cookie parameter from query string.");
			string value = HttpUtility.ParseQueryString(SPAlternateUrl.ContextUri.Query).Get("FedAuthCookie");
			bool.TryParse(value, out result);
		}
		catch (ArgumentNullException)
		{
			ULS.SendTraceTag(21586970u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsFedAuthCookieRequest: Query string argument is null.");
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(21586971u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler:IsFedAuthCookieRequest: Some unkown exception {0}.", ex2.ToString());
		}
		return result;
	}

	private static bool IsCurrentAppRequestNativeClientUsingTokenContext()
	{
		bool result = false;
		IIdentityContext withoutCreating = SPThreadContext.GetWithoutCreating<IIdentityContext>();
		if (withoutCreating == null)
		{
			ULS.SendTraceTag(6148445u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsNativeFlowApp: No, no identity context set on the thread.");
		}
		else if (withoutCreating.TokenType != SPIncomingTokenType.NativeFlow)
		{
			ULS.SendTraceTag(6148446u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsNativeFlowApp: No, token type is not native flow. It's {0}.", withoutCreating.TokenType.ToString());
		}
		else
		{
			ULS.SendTraceTag(6148447u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeFlowHandler:IsNativeFlowApp: Yes");
			result = true;
		}
		return result;
	}

	private static bool IsCurrentAppRequestNativeClient()
	{
		bool result = false;
		string appIdentifier;
		SPAppPrincipalIdentityProvider identityProviderForEncodedAppIdentifier;
		if (SPAppRequestContext.Current == null)
		{
			ULS.SendTraceTag(4478234u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsNativeFlowApp: No, not an application request.");
		}
		else if (string.IsNullOrWhiteSpace(appIdentifier = SPAppRequestContext.Current.AppIdentifier))
		{
			ULS.SendTraceTag(4478235u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsNativeFlowApp: No, No app identifier associated with incoming application request.");
		}
		else if ((identityProviderForEncodedAppIdentifier = SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(appIdentifier)) == null)
		{
			ULS.SendTraceTag(4478236u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsNativeFlowApp: No, couldn't determine AppPrincipalIdentityProvider for incoming app request.");
		}
		else if (!(result = identityProviderForEncodedAppIdentifier == SPAppPrincipalIdentityProvider.Native))
		{
			ULS.SendTraceTag(4478237u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsNativeFlowApp: No, AppPrincipalIdentityProvider is of type: '{0}'.", identityProviderForEncodedAppIdentifier.IdentityProviderType.ToString());
		}
		else
		{
			ULS.SendTraceTag(4478238u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeFlowHandler:IsNativeFlowApp: Yes");
			result = true;
		}
		return result;
	}

	private void ValidateBrowserSignIn()
	{
		ULS.SendTraceTag(23651994u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:SetResponseCookies: Validate browser sign in allowed before issuing the cookie.");
		IIdentityContext withoutCreating = SPThreadContext.GetWithoutCreating<IIdentityContext>();
		if (withoutCreating == null)
		{
			ULS.SendTraceTag(23651995u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler:SetResponseCookies: Cannot find IIdentityContext on current thread.");
			throw new InvalidOperationException();
		}
		SecurityToken securityToken = withoutCreating.SecurityToken;
		if (securityToken == null)
		{
			ULS.SendTraceTag(23651996u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler:SetResponseCookies: Cannot find identityToken on current thread.");
			throw new InvalidOperationException();
		}
		IClaimsIdentity claimsIdentityFromSecurityToken = SPSecurityContext.GetClaimsIdentityFromSecurityToken(securityToken);
		if (claimsIdentityFromSecurityToken == null)
		{
			ULS.SendTraceTag(23651997u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler:SetResponseCookies: Cannot find claimIdentity on current thread.");
			throw new InvalidOperationException();
		}
		Claim singleClaim = claimsIdentityFromSecurityToken.Claims.GetSingleClaim(SPServerToServerProtocolConstants.ControlsClaimType);
		if (singleClaim == null)
		{
			ULS.SendTraceTag(23651998u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:SetResponseCookies: Controls claim does not exist on incoming token, so skip browser singin validation.");
			return;
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		string[] array = javaScriptSerializer.Deserialize<string[]>(singleClaim.Value);
		string[] array2 = array;
		foreach (string a in array2)
		{
			if (string.Equals(a, SPServerToServerProtocolConstants.NoBrowserSignIn, StringComparison.InvariantCultureIgnoreCase))
			{
				string text = $"No-Cookie Claim does exist, don't issue the cookie.";
				ULS.SendTraceTag(23651999u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler: SetResponseCookies: {0}", text);
				throw new InvalidOperationException();
			}
		}
	}

	private void SetResponseCookies()
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected O, but got Unknown
		IIdentityContext withoutCreating = SPThreadContext.GetWithoutCreating<IIdentityContext>();
		if (withoutCreating == null)
		{
			ULS.SendTraceTag(4478239u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler:SetResponseCookies: Cannot find IIdentityContext on current thread.");
			throw new InvalidOperationException();
		}
		SecurityToken identityToken = withoutCreating.SecurityToken;
		Uri appliesTo = SPAlternateUrl.ContextUri;
		SPAuthenticationSessionAttributes? sessionAttributes = default(SPAuthenticationSessionAttributes?);
		ref SPAuthenticationSessionAttributes? reference = ref sessionAttributes;
		reference = SPAuthenticationSessionAttributes.IsSmartClient | withoutCreating.SessionAttributes;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenValidateBrowserSignin))
		{
			ValidateBrowserSignIn();
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenNativeClientFedAuthCookie) && IsFedAuthCookieRequest())
		{
			ULS.SendTraceTag(21804239u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:SetResponseCookies: Fed Auth cookie request, set session attribute to browser.");
			ref SPAuthenticationSessionAttributes? reference2 = ref sessionAttributes;
			reference2 = SPAuthenticationSessionAttributes.IsBrowser | withoutCreating.SessionAttributes;
		}
		SecurityContext.RunAsProcess(delegate
		{
			identityToken = SPSecurityContext.SecurityTokenForNativeApplicationAuthentication(appliesTo, identityToken, SPFormsAuthenticationOption.None, sessionAttributes, canStoreTokenReference: true);
		});
		IClaimsIdentity claimsIdentityFromSecurityToken = SPSecurityContext.GetClaimsIdentityFromSecurityToken(identityToken);
		if (identityToken is GenericXmlSecurityToken token)
		{
			identityToken = SPSecurityContext.GetSecurityToken(token);
		}
		claimsIdentityFromSecurityToken.BootstrapToken = identityToken;
		SessionSecurityToken val = new SessionSecurityToken((IClaimsPrincipal)new ClaimsPrincipal((IEnumerable<IClaimsIdentity>)(object)new IClaimsIdentity[1] { claimsIdentityFromSecurityToken }), (string)null, (DateTime?)identityToken.ValidFrom, (DateTime?)identityToken.ValidTo);
		SessionAuthenticationModule sessionAuthenticationModule = FederatedAuthentication.SessionAuthenticationModule;
		sessionAuthenticationModule.AuthenticateSessionSecurityToken(val, true);
	}

	private static void SendUserImpersonationRequired()
	{
		IIdentityContext withoutCreating = SPThreadContext.GetWithoutCreating<IIdentityContext>();
		SPIncomingApplicationContext withoutCreating2 = SPThreadContext.GetWithoutCreating<SPIncomingApplicationContext>();
		ULS.SendTraceTag(4478240u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Monitorable, "SPOAuthNativeFlowHandler: Sending 403 response since caller doesn't have User_Impersonation scope. Token Scope: '{0}', Diagnostics:[{1}]", (withoutCreating2 != null) ? withoutCreating2.Context : "", (withoutCreating != null) ? SPIIdentityContextDiagnostics.Create(withoutCreating).ToString() : "");
		ClientServiceException ex = new ClientServiceException();
		ex.ErrorInformation = new ErrorInformation();
		ex.ErrorInformation.HttpStatusCode = HttpStatusCode.Forbidden;
		throw ex;
	}

	internal static bool RequestRequiresCookieEndPoint(HttpRequest httpRequest)
	{
		if (httpRequest == null)
		{
			throw new ArgumentNullException("httpRequest");
		}
		bool result = false;
		NameValueCollection headers = httpRequest.Headers;
		string empty = string.Empty;
		if (headers == null)
		{
			ULS.SendTraceTag(4478241u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeFlowHandler: No request headers. Cookie Uri not required.");
			result = false;
		}
		else if (string.IsNullOrWhiteSpace(empty = headers["X-MS-CookieUri-Requested"]))
		{
			ULS.SendTraceTag(4478242u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeFlowHandler: No cookie required header present.");
			result = false;
		}
		else if (string.Equals(empty, "t", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(4478243u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeFlowHandler: Cookie-required-header is present with value True. Will include cookie_uri in 401 bearer challenge.");
			result = true;
		}
		return result;
	}

	internal static bool IsCurrentAppRequestSupportTenantURI(HttpRequest httpRequest)
	{
		if (httpRequest == null)
		{
			throw new ArgumentNullException("httpRequest");
		}
		bool result = false;
		NameValueCollection headers = httpRequest.Headers;
		string empty = string.Empty;
		if (headers == null)
		{
			ULS.SendTraceTag(6946820u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler: Native client HttpRequest is NULL.");
			result = false;
		}
		else if (string.IsNullOrWhiteSpace(empty = headers["X-FeatureVersion"]))
		{
			ULS.SendTraceTag(6946821u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler: No feature version header present.");
			result = false;
		}
		else if (string.Equals(empty, "0", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(6946822u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler: Current client request CommonURI in Authorization End Point.");
			result = false;
		}
		else if (string.Equals(empty, "1", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(6946823u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler: Current client request TenantURI in Authorization End Point.");
			result = true;
		}
		return result;
	}
}
