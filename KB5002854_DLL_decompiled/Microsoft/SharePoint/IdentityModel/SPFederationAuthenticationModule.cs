using System;
using System.Globalization;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.ServiceModel;
using System.ServiceModel.Security;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

public class SPFederationAuthenticationModule : WSFederationAuthenticationModule
{
	public static SPFederationAuthenticationModule Current
	{
		get
		{
			SPFederationAuthenticationModule sPFederationAuthenticationModule = null;
			return FederatedAuthentication.WSFederationAuthenticationModule as SPFederationAuthenticationModule;
		}
	}

	private bool IsIdentityLocallyIssued(IClaimsIdentity identity)
	{
		if (identity == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160661u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule: The identity is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("identity");
		}
		bool result = false;
		if (identity.Claims.Count == 0)
		{
			string text2 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160662u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule: The identity has zero claims. Stack: '{0}'.", new object[1] { text2 });
			throw new InvalidOperationException();
		}
		if (string.Equals(identity.Claims[0].Issuer, "SharePoint", StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		return result;
	}

	private void ExchangeArgumentTrustedThirdPartySessionSecurityTokenForLocalToken(SecurityToken thirdPartyToken, SessionSecurityTokenCreatedEventArgs arguments)
	{
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Expected O, but got Unknown
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Expected O, but got Unknown
		if (thirdPartyToken == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160663u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule: The thirdPartyToken is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("thirdPartyToken");
		}
		if (arguments == null)
		{
			string text2 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160664u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule: The arguments is null. Stack: '{0}'.", new object[1] { text2 });
			throw new ArgumentNullException("arguments");
		}
		ULS.SendTraceTag(1430997u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Claims Saml Sign-In: Received trusted third party token. Attempting to get equivalent local token.");
		SecurityToken securityToken = null;
		Uri uri = null;
		try
		{
			uri = SPClaimProviderManager.GetWebApplicationUriForHttpContext();
			securityToken = SPSecurityContext.SecurityTokenForOnBehalfOfContext(uri, thirdPartyToken);
		}
		catch (FaultException ex)
		{
			if (ex.Code == null || !("TrustedMissingIdentityClaim" == ex.Code.Name))
			{
				string text3 = SPUtility.ExceptionTraceString((Exception)ex, ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
				ULS.SendTraceTag(1430999u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Claims Saml Sign-In: Could not get local token for trusted third party token. FaultException: '{0}'. Stack: '{1}'.", new object[2] { ex, text3 });
				throw;
			}
			ULS.SendTraceTag(1430998u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Claims Saml Sign-In: Received saml is invalid. Could not find identity claim. Failed to get local token. Redirecting to error page.");
			string text4 = ((WSFederationAuthenticationModule)this).GetReturnUrlFromResponse(HttpContext.Current.Request);
			if (string.IsNullOrEmpty(text4))
			{
				text4 = uri.ToString();
			}
			else if (!SPUtility.IsAbsoluteUrl(text4))
			{
				Uri uri2 = new Uri(uri, new Uri(text4, UriKind.RelativeOrAbsolute));
				text4 = uri2.ToString();
			}
			Uri uri3 = new Uri("/_login/default.aspx?errorCode=TrustedMissingIdentityClaimSource=" + SPHttpUtility.UrlKeyValueEncode(text4), UriKind.Relative);
			ULS.SendTraceTag(2160665u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Claims Saml Sign-In: Redirecting to error page '{0}'.", new object[1] { uri3.ToString() });
			SPUtility.Redirect(uri3.ToString(), (SPRedirectFlags)133, HttpContext.Current);
		}
		catch (Exception ex2)
		{
			string text5 = SPUtility.ExceptionTraceString(ex2, ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(1431000u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Claims Saml Sign-In: Could not get local token for trusted third party token. Exception: '{0}'. Stack: '{1}'.", new object[2] { ex2, text5 });
			throw;
		}
		GenericXmlSecurityToken genericXmlSecurityToken = null;
		if (securityToken == null)
		{
			ULS.SendTraceTag(1431001u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Claims Saml Sign-In: Could not get local token from trusted third party token.");
			return;
		}
		if (!(securityToken is GenericXmlSecurityToken genericXmlSecurityToken2))
		{
			ULS.SendTraceTag(1431002u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Claims Saml Sign-In: Could not get generic token from token. TokenType: '{0}'.", new object[1] { securityToken.GetType().Name });
			return;
		}
		if ((securityToken = SPSecurityContext.GetSecurityToken(genericXmlSecurityToken2)) == null)
		{
			ULS.SendTraceTag(1431003u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Claims Saml Sign-In: Could not get token from generic token.");
			return;
		}
		ULS.SendTraceTag(1431004u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Claims Saml Sign-In: Signing in user from third party trusted token.");
		ClaimsIdentityCollection val = FederatedAuthentication.ServiceConfiguration.SecurityTokenHandlers.ValidateToken(securityToken);
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		SessionSecurityToken val2 = new SessionSecurityToken((IClaimsPrincipal)new ClaimsPrincipal(val), (string)null, (DateTime?)securityToken.ValidFrom, (DateTime?)securityToken.ValidTo);
		val2.IsPersistent = !local.UseSessionCookies;
		arguments.SessionToken = val2;
	}

	internal static IClaimsPrincipal AuthenticateUser(SecurityToken securityToken)
	{
		ULS.SendTraceTag(21516320u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule.AuthenticateUser: Start.");
		IClaimsPrincipal val = null;
		IClaimsPrincipal principalFromToken = GetPrincipalFromToken(securityToken);
		string text = null;
		if (HttpContext.Current != null)
		{
			text = HttpContext.Current.Request.RawUrl;
		}
		ULS.SendTraceTag(21516321u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule: Calling authentication manager.");
		ServiceConfiguration serviceConfiguration = FederatedAuthentication.ServiceConfiguration;
		val = serviceConfiguration.ClaimsAuthenticationManager.Authenticate(text, principalFromToken);
		ULS.SendTraceTag(21516322u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule.AuthenticateUser: End.");
		return val;
	}

	internal static IClaimsPrincipal GetPrincipalFromToken(SecurityToken securityToken)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		if (securityToken == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160666u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule: The securityToken is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("securityToken");
		}
		if (securityToken.SecurityKeys != null && securityToken.SecurityKeys.Count != 0)
		{
			string text2 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160667u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule: The securityToken is not a bearer token. Stack: '{0}'.", new object[1] { text2 });
			throw new SecurityTokenException("Bearer token required.");
		}
		ULS.SendTraceTag(21516323u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule: Getting principal from token.");
		ClaimsPrincipal val = null;
		if (securityToken is GenericXmlSecurityToken genericXmlSecurityToken)
		{
			ULS.SendTraceTag(21516352u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule: Transforming generic xml token to token object.");
			securityToken = SPSecurityContext.GetSecurityToken(genericXmlSecurityToken);
		}
		if (securityToken == null)
		{
			string text3 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(6173704u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule: Could not get securityToken as GenericXmlSecurityToken. Stack: '{0}'.", new object[1] { text3 });
		}
		ServiceConfiguration serviceConfiguration = FederatedAuthentication.ServiceConfiguration;
		ULS.SendTraceTag(21516353u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule: Validating token.");
		ClaimsIdentityCollection val2 = serviceConfiguration.SecurityTokenHandlers.ValidateToken(securityToken);
		return (IClaimsPrincipal)new ClaimsPrincipal(val2);
	}

	public void SetPrincipalAndWriteSessionToken(SecurityToken securityToken)
	{
		SetPrincipalAndWriteSessionTokenWithOptions(securityToken, SPSessionTokenWriteType.WriteDefaultCookie);
	}

	public void SetPrincipalAndWriteSessionToken(SecurityToken securityToken, SPSessionTokenWriteType writeOperationType)
	{
		if (SPSessionTokenWriteType.WritePersistentCookie == writeOperationType && SPSecurityTokenServiceManager.Local.UseSessionCookies)
		{
			throw new ArgumentException(null, "writeOperationType");
		}
		SetPrincipalAndWriteSessionTokenWithOptions(securityToken, writeOperationType);
	}

	internal void SetPrincipalAndWriteSessionTokenWithOptions(SecurityToken securityToken, SPSessionTokenWriteType writeOperationType)
	{
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		if (securityToken == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160668u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.SetPrincipalAndWriteSessionToken: The securityToken is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("securityToken");
		}
		SecurityTokenHandler obj = ((HttpModuleBase)this).ServiceConfiguration.SecurityTokenHandlers[typeof(SessionSecurityToken)];
		SessionSecurityTokenHandler val = (SessionSecurityTokenHandler)(object)((obj is SessionSecurityTokenHandler) ? obj : null);
		if (val == null)
		{
			string text2 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160669u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.SetPrincipalAndWriteSessionToken: The sessionTokenHandler is null. Stack: '{0}'.", new object[1] { text2 });
			throw new SecurityTokenException(SPResource.GetString("SecurityTokenHandlerMissing", new object[1] { "SessionSecurityToken" }));
		}
		if (!(FederatedAuthentication.SessionAuthenticationModule is SPSessionAuthenticationModule sPSessionAuthenticationModule))
		{
			string text3 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160670u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.SetPrincipalAndWriteSessionToken: The SAM is null. Stack: '{0}'.", new object[1] { text3 });
			throw new SecurityTokenException(SPResource.GetString("SecurityTokenHandlerMissing", new object[1] { "SessionSecurityToken" }));
		}
		if (securityToken is GenericXmlSecurityToken genericXmlSecurityToken)
		{
			ULS.SendTraceTag(21516354u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule: Transforming generic xml token to token object.");
			securityToken = SPSecurityContext.GetSecurityToken(genericXmlSecurityToken);
		}
		bool isPersistent = SPSessionTokenWriteType.WritePersistentCookie == writeOperationType;
		if (SPSessionTokenWriteType.WriteDefaultCookie == writeOperationType)
		{
			isPersistent = !SPSecurityTokenServiceManager.Local.UseSessionCookies;
		}
		else if (SPSessionTokenWriteType.WriteSessionCookie == writeOperationType)
		{
			isPersistent = false;
		}
		IClaimsPrincipal val2 = AuthenticateUser(securityToken);
		ULS.SendTraceTag(21516355u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule: Building session security token.");
		SessionSecurityToken val3 = new SessionSecurityToken(val2, (string)null, (DateTime?)securityToken.ValidFrom, (DateTime?)securityToken.ValidTo);
		val3.IsPersistent = isPersistent;
		SessionSecurityTokenCreatedEventArgs e = new SessionSecurityTokenCreatedEventArgs(val3);
		e.WriteSessionCookie = SPSessionTokenWriteType.NoCookie != writeOperationType;
		((WSFederationAuthenticationModule)this).OnSessionSecurityTokenCreated(e);
		((SessionAuthenticationModule)sPSessionAuthenticationModule).AuthenticateSessionSecurityToken(e.SessionToken, e.WriteSessionCookie);
	}

	public override bool IsSignInResponse(HttpRequest request)
	{
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		if (request == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160671u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.IsSignInResponse: The request is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("request");
		}
		bool flag = false;
		SessionAuthenticationModule val = null;
		if (!string.Equals(request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1431005u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "FAM: Request method is not a POST request so FAM is ignoring it. HttpMethod: '{0}'.", new object[1] { request.HttpMethod });
			flag = false;
		}
		else if (request.IsAuthenticated)
		{
			ULS.SendTraceTag(1431006u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "FAM: Request is already authenticated so FAM is ignoring it.");
			flag = false;
		}
		else if (!string.IsNullOrEmpty(request.ServerVariables["LOGON_USER"]))
		{
			ULS.SendTraceTag(1431007u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "FAM: Request has identity so FAM is ignoring it.");
			flag = false;
		}
		else if ((val = FederatedAuthentication.SessionAuthenticationModule) == null)
		{
			ULS.SendTraceTag(1431008u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "FAM: SessionAuthenticationModule is missing for request.");
			flag = false;
		}
		else if (val.CookieHandler == null)
		{
			ULS.SendTraceTag(1431009u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "FAM: SessionAuthenticationModule is missing it's cookie handler for request.");
			flag = false;
		}
		else if (string.IsNullOrEmpty(val.CookieHandler.Name))
		{
			ULS.SendTraceTag(1431010u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "FAM: Cookie handler doesn't have a name for request.");
			flag = false;
		}
		else if (request.Cookies[val.CookieHandler.Name] != null)
		{
			ULS.SendTraceTag(1431011u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "FAM: Not a sign in response since it has a cookie with name for request. CookieName: '{0}'.", new object[1] { val.CookieHandler.Name });
			flag = false;
		}
		else
		{
			SPMonitoredScope val2 = new SPMonitoredScope("SPFederationAuthenticationModule.IsSignInResponse::WifCodeCall.");
			try
			{
				flag = ((WSFederationAuthenticationModule)this).IsSignInResponse(request);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			ULS.SendTraceTag(1431040u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "FAM: WSFederationAuthenticationModule indicated that request is{1} a sign in response.", new object[1] { flag ? "" : " not" });
		}
		return flag;
	}

	protected override void InitializeModule(HttpApplication context)
	{
		((WSFederationAuthenticationModule)this).InitializeModule(context);
		ServiceConfiguration serviceConfiguration = FederatedAuthentication.ServiceConfiguration;
		serviceConfiguration.CertificateValidator = (X509CertificateValidator)(object)SPCertificateValidator.Default;
		serviceConfiguration.CertificateValidationMode = X509CertificateValidationMode.Custom;
	}

	protected override void OnAuthenticateRequest(object sender, EventArgs eventArgs)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ULS.SendTraceTag(1716368u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnAuthenticateRequest: Start");
		SPMonitoredScope val = new SPMonitoredScope("SPFederationAuthenticationModule.OnAuthenticateRequest::WifCodeCall");
		try
		{
			((WSFederationAuthenticationModule)this).OnAuthenticateRequest(sender, eventArgs);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(2160672u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnAuthenticateRequest: End");
	}

	protected override void OnAuthorizationFailed(AuthorizationFailedEventArgs eventArgs)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ULS.SendTraceTag(2160673u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnAuthorizationFailed: Start");
		SPMonitoredScope val = new SPMonitoredScope("SPFederationAuthenticationModule.OnAuthorizationFailed::WifCodeCall");
		try
		{
			((WSFederationAuthenticationModule)this).OnAuthorizationFailed(eventArgs);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(2160674u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnAuthorizationFailed: End");
	}

	protected override void OnEndRequest(object sender, EventArgs eventArgs)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Expected O, but got Unknown
		ULS.SendTraceTag(2160675u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnEndRequest: Start");
		if (sender == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160704u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.OnEndRequest: The sender is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("sender");
		}
		if (eventArgs == null)
		{
			string text2 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160705u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.OnEndRequest: The eventArgs is null. Stack: '{0}'.", new object[1] { text2 });
			throw new ArgumentNullException("eventArgs");
		}
		bool flag = false;
		SPMonitoredScope val = new SPMonitoredScope("SPFederationAuthenticationModule.OnEndRequest");
		try
		{
			HttpApplication httpApplication = null;
			HttpContext httpContext = null;
			HttpRequest httpRequest = null;
			HttpResponse httpResponse = null;
			if (!(sender is HttpApplication httpApplication2))
			{
				ULS.SendTraceTag(1718367543u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.OnEndRequest: Event sender is not HttpApplication.");
			}
			else if ((httpRequest = httpApplication2.Request) == null)
			{
				ULS.SendTraceTag(1718367544u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.OnEndRequest: HttpApplication does not have a request.");
			}
			else if ((httpResponse = httpApplication2.Response) == null)
			{
				ULS.SendTraceTag(1431041u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.OnEndRequest: HttpApplication does not have a response.");
			}
			else if ((httpContext = httpApplication2.Context) == null)
			{
				ULS.SendTraceTag(1431042u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.OnEndRequest: HttpApplication does not have a context.");
			}
			else
			{
				bool flag2 = false;
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenFixAjaxPostbackRedirect))
				{
					flag2 = IsRedirectToSigninPage(httpResponse, httpRequest, httpContext);
				}
				else if (httpResponse.StatusCode == 302 && string.IsNullOrEmpty(httpRequest.ServerVariables["FederationLoginPageRequest"]))
				{
					flag2 = httpResponse.RedirectLocation.IndexOf("/_login/", StringComparison.OrdinalIgnoreCase) >= 0 || httpResponse.RedirectLocation.IndexOf("/_trust/", StringComparison.OrdinalIgnoreCase) >= 0 || httpResponse.RedirectLocation.IndexOf("/_forms/", StringComparison.OrdinalIgnoreCase) >= 0;
					if (!flag2)
					{
						Uri contextUri = SPAlternateUrl.ContextUri;
						SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(contextUri);
						if (settingsForContext == null)
						{
							ULS.SendTraceTag(2205122u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "FAM: Could not get SPIisSettings for url '{0}'.", new object[1] { contextUri });
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "IISSettingsNotFound", new object[0]));
						}
						if (null != settingsForContext.ClaimsAuthenticationRedirectionUrl)
						{
							flag2 = httpResponse.RedirectLocation.IndexOf(settingsForContext.ClaimsAuthenticationRedirectionUrl.ToString(), StringComparison.OrdinalIgnoreCase) >= 0;
						}
					}
				}
				if (flag2 || httpContext.Items["ForcedSignout"] != null)
				{
					ULS.SendTraceTag(2160706u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule.OnEndRequest: User was being redirected to authenticate.");
					try
					{
						flag = SPUtility.HandleAccessDenied(httpContext, false);
					}
					catch (HttpException ex)
					{
						string text3 = SPUtility.ExceptionTraceString((Exception)ex, ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
						ULS.SendTraceTag(2230176u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.OnEndRequest: User was being redirected to authenticate but failed. Exception: '{0}'. Stack: '{1}'.", new object[2] { ex, text3 });
						throw;
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (!flag)
		{
			SPMonitoredScope val2 = new SPMonitoredScope("SPFederationAuthenticationModule.OnEndRequest::WifCodeCall");
			try
			{
				((WSFederationAuthenticationModule)this).OnEndRequest(sender, eventArgs);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		ULS.SendTraceTag(2160707u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnEndRequest: End");
	}

	protected bool IsRedirectToSigninPage(HttpResponse response, HttpRequest request, HttpContext context)
	{
		if (response == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(8206476u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.IsRedirectToLogOnPage response is null. Stack: {0}", new object[1] { text });
			throw new ArgumentNullException("response");
		}
		if (request == null)
		{
			string text2 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(8206477u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.IsRedirectToLogOnPage request is null. Stack: {0}", new object[1] { text2 });
			throw new ArgumentNullException("request");
		}
		if (context == null)
		{
			string text3 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(8206478u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.IsRedirectToLogOnPage context is null. Stack: {0}", new object[1] { text3 });
			throw new ArgumentNullException("context");
		}
		bool flag = false;
		string text4 = null;
		if (response.StatusCode == 302 && string.IsNullOrEmpty(request.ServerVariables["FederationLoginPageRequest"]))
		{
			text4 = response.RedirectLocation;
			ULS.SendTraceTag(8206479u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule.IsRedirectToLogOnPage: This is a 302 redirect to {0}", new object[1] { text4 });
		}
		else if (response.StatusCode == 200 && request.Form["__ASYNCPOST"] != null && request.Form["__ASYNCPOST"].Equals("true", StringComparison.OrdinalIgnoreCase) && context.Items["System.Web.UI.PageRequestManager:AsyncPostBackRedirectLocation"] != null)
		{
			text4 = context.Items["System.Web.UI.PageRequestManager:AsyncPostBackRedirectLocation"] as string;
			ULS.SendTraceTag(8206480u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule.IsRedirectToLogOnPage: This is an AJAX redirect to {0}", new object[1] { text4 });
		}
		if (text4 != null)
		{
			flag = text4.IndexOf("/_login/", StringComparison.OrdinalIgnoreCase) >= 0 || text4.IndexOf("/_trust/", StringComparison.OrdinalIgnoreCase) >= 0 || text4.IndexOf("/_forms/", StringComparison.OrdinalIgnoreCase) >= 0;
			if (!flag)
			{
				Uri contextUri = SPAlternateUrl.ContextUri;
				SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(contextUri);
				if (settingsForContext == null)
				{
					ULS.SendTraceTag(8206481u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.IsRedirectToLogOnPage: Could not get SPIisSettings for url '{0}'.", new object[1] { contextUri });
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "IISSettingsNotFound", new object[0]));
				}
				if (null != settingsForContext.ClaimsAuthenticationRedirectionUrl)
				{
					flag = text4.IndexOf(settingsForContext.ClaimsAuthenticationRedirectionUrl.ToString(), StringComparison.OrdinalIgnoreCase) >= 0;
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(8206482u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule.IsRedirectToLogOnPage: Redirect to known signin page: {0}", new object[1] { text4 });
			}
			else
			{
				ULS.SendTraceTag(8206483u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPFederationAuthenticationModule.IsRedirectToLogOnPage: Detected a redirection but the redirect is not to a known signin page: {0}", new object[1] { text4 });
			}
		}
		return flag;
	}

	protected override void OnPostAuthenticateRequest(object sender, EventArgs eventArgs)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ULS.SendTraceTag(2160708u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnPostAuthenticateRequest: Start");
		SPMonitoredScope val = new SPMonitoredScope("SPFederationAuthenticationModule.OnPostAuthenticateRequest::WifCodeCall");
		try
		{
			((WSFederationAuthenticationModule)this).OnPostAuthenticateRequest(sender, eventArgs);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(2160709u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnPostAuthenticateRequest: End");
	}

	protected override void OnRedirectingToIdentityProvider(RedirectingToIdentityProviderEventArgs eventArgs)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ULS.SendTraceTag(2160710u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnRedirectingToIdentityProvider: Start");
		SPMonitoredScope val = new SPMonitoredScope("SPFederationAuthenticationModule.OnRedirectingToIdentityProvider::WifCodeCall");
		try
		{
			((WSFederationAuthenticationModule)this).OnRedirectingToIdentityProvider(eventArgs);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(2160711u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnRedirectingToIdentityProvider: End");
	}

	protected override void OnSignedIn(EventArgs eventArgs)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		ULS.SendTraceTag(2160712u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnSignedIn: Start");
		if (eventArgs == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160713u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.OnSignedIn: The eventArgs is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("eventArgs");
		}
		SPMonitoredScope val = new SPMonitoredScope("SPFederationAuthenticationModule.OnSignedIn::WifCodeCall");
		try
		{
			((WSFederationAuthenticationModule)this).OnSignedIn(eventArgs);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPMonitoredScope val2 = new SPMonitoredScope("SPFederationAuthenticationModule.OnSignedIn");
		try
		{
			HttpContext current = HttpContext.Current;
			HttpRequest request = current.Request;
			string text2 = null;
			bool flag = false;
			try
			{
				text2 = ((WSFederationAuthenticationModule)this).GetReturnUrlFromResponse(request);
				if (text2 == null)
				{
					flag = true;
					ULS.SendTraceTag(1431043u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.OnSignedIn: Redirection location was null.");
				}
			}
			catch (InvalidOperationException ex)
			{
				flag = true;
				string text3 = SPUtility.ExceptionTraceString((Exception)ex, ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
				ULS.SendTraceTag(1431044u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.OnSignedIn: Could not get redirection location. Exception: '{0}'. Stack: '{1}'.", new object[2] { ex, text3 });
			}
			if (flag)
			{
				ULS.SendTraceTag(1431045u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule.OnSignedIn: Redirecting to error page. Page: '{0}'.", new object[1] { "error.aspx" });
				SPUtility.Redirect("error.aspx", (SPRedirectFlags)5, current);
			}
			else
			{
				string text4 = text2;
				try
				{
					Uri uri = new Uri(text2);
					string leftPart = uri.GetLeftPart(UriPartial.Path);
					if (string.CompareOrdinal(SPHttpUtility.UrlPathDecode(leftPart, true), leftPart) != 0)
					{
						text4 = SPHttpUtility.UrlPathDecode(leftPart, true) + uri.Query + uri.Fragment;
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(528090048u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.OnSignedIn: {0} UrlPathDecode Fail. Error: {1}", new object[2]
					{
						text2,
						ex2.ToString()
					});
				}
				ULS.SendTraceTag(1431046u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule.OnSignedIn: Redirecting to '{0}' after sign in.", new object[1] { text4 });
				SPUtility.Redirect(text4, (SPRedirectFlags)0, current);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		ULS.SendTraceTag(2160714u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnSignedIn: End");
	}

	protected override void OnSignedOut(EventArgs eventArgs)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ULS.SendTraceTag(2160715u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnSignedOut: Start");
		SPMonitoredScope val = new SPMonitoredScope("SPFederationAuthenticationModule.OnSignedOut::WifCodeCall");
		try
		{
			((WSFederationAuthenticationModule)this).OnSignedOut(eventArgs);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(2160716u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnSignedOut: End");
	}

	protected override void OnSigningOut(SigningOutEventArgs eventArgs)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ULS.SendTraceTag(2160717u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnSigningOut: Start");
		SPMonitoredScope val = new SPMonitoredScope("SPFederationAuthenticationModule.OnSigningOut::WifCodeCall");
		try
		{
			((WSFederationAuthenticationModule)this).OnSigningOut(eventArgs);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(2160718u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnSigningOut: End");
	}

	protected override void OnSessionSecurityTokenCreated(SessionSecurityTokenCreatedEventArgs eventArgs)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		ULS.SendTraceTag(2160719u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnSessionSecurityTokenCreated: Start");
		if (eventArgs == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160720u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.OnSessionSecurityTokenCreated: The eventArgs is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("eventArgs");
		}
		SPMonitoredScope val = new SPMonitoredScope("SPFederationAuthenticationModule.OnSessionSecurityTokenCreated");
		try
		{
			IClaimsIdentity val2;
			if (eventArgs.SessionToken == null || eventArgs.SessionToken.ClaimsPrincipal == null || eventArgs.SessionToken.ClaimsPrincipal.Identities == null || 1 != eventArgs.SessionToken.ClaimsPrincipal.Identities.Count || (val2 = (IClaimsIdentity)/*isinst with value type is only supported in some contexts*/) == null)
			{
				string text2 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
				ULS.SendTraceTag(2160721u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.OnSessionSecurityTokenCreated: The eventArgs is invalid. Stack: '{0}'.", new object[1] { text2 });
				throw new ArgumentException(null, "eventArgs");
			}
			if (IsIdentityLocallyIssued(val2))
			{
				ULS.SendTraceTag(2160722u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnSessionSecurityTokenCreated: Session security token is locally issued.");
			}
			else
			{
				ULS.SendTraceTag(2160723u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnSessionSecurityTokenCreated: Session security token is not locally issued so getting local version.");
				ExchangeArgumentTrustedThirdPartySessionSecurityTokenForLocalToken(val2.BootstrapToken, eventArgs);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(2160724u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPFederationAuthenticationModule.OnSessionSecurityTokenCreated: End");
	}

	protected override string GetReturnUrlFromResponse(HttpRequest request)
	{
		if (request == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160725u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.GetReturnUrlFromResponse: The request is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("request");
		}
		string text2 = null;
		string value = SPRequestParameterUtility.GetValue<string>(request, "wctx", (SPRequestParameterSource)1);
		if (string.IsNullOrEmpty(value))
		{
			string text3 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(1431047u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.GetReturnUrlFromResponse: Could not find return url from response. Stack: '{0}'.", new object[1] { text3 });
			throw new InvalidOperationException();
		}
		Uri uri = new Uri(value, UriKind.RelativeOrAbsolute);
		Uri contextUri = SPAlternateUrl.ContextUri;
		if (!uri.IsAbsoluteUri)
		{
			ULS.SendTraceTag(1431048u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule.GetReturnUrlFromResponse: Return url '{0}' is relative to current context url '{1}'.", new object[2] { uri, contextUri });
			return value;
		}
		if (string.Equals(uri.GetLeftPart(UriPartial.Authority), contextUri.GetLeftPart(UriPartial.Authority), StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1431049u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPFederationAuthenticationModule.GetReturnUrlFromResponse: Return url '{0}' has same prefix as current context url '{1}'.", new object[2] { uri, contextUri });
			return value;
		}
		ULS.SendTraceTag(1431050u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFederationAuthenticationModule.GetReturnUrlFromResponse: Return url '{0}' does NOT has same prefix as current context url '{1}'.", new object[2] { uri, contextUri });
		throw new InvalidOperationException();
	}
}
