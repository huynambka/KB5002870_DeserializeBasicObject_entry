using System;
using System.ComponentModel;
using System.IdentityModel.Tokens;
using System.Web;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

public sealed class SPSessionAuthenticationModule : SessionAuthenticationModule
{
	public const string SessionAuthenticationHeaderName = "SPSessionAuthentication";

	public const string SessionAuthenticationExpiredHeaderValue = "cookie-expired";

	public SPSessionAuthenticationModule()
	{
		((SessionAuthenticationModule)this).CookieHandler.Path = "/";
	}

	protected override void InitializeModule(HttpApplication context)
	{
		((SessionAuthenticationModule)this).InitializeModule(context);
		((SessionAuthenticationModule)this).CookieHandler.Path = "/";
	}

	protected override void OnAuthenticateRequest(object sender, EventArgs eventArgs)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SharedAccessSpeedup) && SPRequestModule.SkipAuthForThisRequest())
		{
			ULS.SendTraceTag(6304768u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Request for a file {0} that doesn't require auth - skipping.", new object[1] { HttpContext.Current.Request.Path });
			return;
		}
		ULS.SendTraceTag(1716369u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.OnAuthenticateRequest: Start");
		SPClaimsCounterScope val = new SPClaimsCounterScope();
		try
		{
			SPMonitoredScope val2 = new SPMonitoredScope("SPSam.OnAuthenticateRequest::WifCodeCall");
			try
			{
				((SessionAuthenticationModule)this).OnAuthenticateRequest(sender, eventArgs);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(2160726u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.OnAuthenticateRequest: End");
	}

	protected override void OnPostAuthenticateRequest(object sender, EventArgs eventArgs)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ULS.SendTraceTag(2160727u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.OnPostAuthenticateRequest: Start");
		SPMonitoredScope val = new SPMonitoredScope("SPSam.OnPostAuthenticateRequest::WifCodeCall");
		try
		{
			((SessionAuthenticationModule)this).OnPostAuthenticateRequest(sender, eventArgs);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(2160728u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.OnPostAuthenticateRequest: End");
	}

	protected override void OnSessionSecurityTokenCreated(SessionSecurityTokenCreatedEventArgs eventArgs)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ULS.SendTraceTag(2160729u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.OnSessionSecurityTokenCreated: Start");
		SPMonitoredScope val = new SPMonitoredScope("SPSam.OnSessionSecurityTokenCreated::WifCodeCall");
		try
		{
			((SessionAuthenticationModule)this).OnSessionSecurityTokenCreated(eventArgs);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(2160730u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.OnSessionSecurityTokenCreated: End");
	}

	protected override void OnSessionSecurityTokenReceived(SessionSecurityTokenReceivedEventArgs eventArgs)
	{
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		if (eventArgs == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160731u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPFam.OnSessionSecurityTokenReceived: The eventArgs is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("eventArgs");
		}
		ULS.SendTraceTag(2160732u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.OnSessionSecurityTokenReceived: Start");
		SecurityToken securityToken = null;
		if (eventArgs.SessionToken != null && eventArgs.SessionToken is SPDummySessionSecurityToken)
		{
			ULS.SendTraceTag(2160733u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.OnSessionSecurityTokenReceived: Token is anonymous session security token. Cancelling event.");
			((CancelEventArgs)(object)eventArgs).Cancel = true;
		}
		else
		{
			if (eventArgs.SessionToken == null || eventArgs.SessionToken.ClaimsPrincipal == null || eventArgs.SessionToken.ClaimsPrincipal.Identities == null || 1 != eventArgs.SessionToken.ClaimsPrincipal.Identities.Count || (securityToken = eventArgs.SessionToken.ClaimsPrincipal.Identities[0].BootstrapToken) == null)
			{
				ULS.SendTraceTag(2160734u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPSam.OnSessionSecurityTokenReceived: Session token is invalid.");
				throw new ArgumentException(null, "eventArgs");
			}
			if (!SPSaml11SecurityTokenHandler.ValidateTokenAudienceConditions(securityToken))
			{
				ULS.SendTraceTag(2160735u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPSam.OnSessionSecurityTokenReceived: Audience token conditions have failed. Cancelling event.");
				((CancelEventArgs)(object)eventArgs).Cancel = true;
				SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
				if (SPClaimsUtility.IsClaimsWindowsAuthenticationOnly(SPAlternateUrl.ContextUri) && local.WindowsModeIgnoreCache)
				{
					ULS.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Audience validation failed and WindowsModeIgnoreCache is set to true.  Marking cache entry as invalid.");
					HttpContext.Current.Request.ServerVariables["AUTH_FORCE_WINDOWS_MODE"] = "TRUE";
					HttpContext.Current.Request.ServerVariables["AUTH_FORCE_WINDOWS_MODE_NOCACHE"] = "TRUE";
				}
			}
			else
			{
				SPMonitoredScope val = new SPMonitoredScope("SPSam.OnSessionSecurityTokenReceived::WifCodeCall");
				try
				{
					((SessionAuthenticationModule)this).OnSessionSecurityTokenReceived(eventArgs);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		ULS.SendTraceTag(2160736u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.OnSessionSecurityTokenReceived: End");
	}

	protected override void OnSignedOut(EventArgs eventArgs)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ULS.SendTraceTag(2160737u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.OnSignedOut: Start");
		SPMonitoredScope val = new SPMonitoredScope("SPSam.OnSignedOut::WifCodeCall");
		try
		{
			((SessionAuthenticationModule)this).OnSignedOut(eventArgs);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(2160738u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.OnSignedOut: End");
	}

	protected override void OnSigningOut(SigningOutEventArgs eventArgs)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ULS.SendTraceTag(2160739u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.OnSigningOut: Start");
		SPMonitoredScope val = new SPMonitoredScope("SPSam.OnSigningOut::WifCodeCall");
		try
		{
			((SessionAuthenticationModule)this).OnSigningOut(eventArgs);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(2160768u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.OnSigningOut: End");
	}

	protected override void SetPrincipalFromSessionToken(SessionSecurityToken sessionSecurityToken)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ULS.SendTraceTag(2160769u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.SetPrincipalFromSessionToken: Start");
		SPMonitoredScope val = new SPMonitoredScope("SPSam.SetPrincipalFromSessionToken::WifCodeCall");
		try
		{
			((SessionAuthenticationModule)this).SetPrincipalFromSessionToken(sessionSecurityToken);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(2160770u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.SetPrincipalFromSessionToken: End");
	}

	public override void AuthenticateSessionSecurityToken(SessionSecurityToken sessionToken, bool writeCookie)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ULS.SendTraceTag(2160771u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.AuthenticateSessionSecurityToken: Start");
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("SPSam.AuthenticateSessionSecurityToken::WifCodeCall");
			try
			{
				((SessionAuthenticationModule)this).AuthenticateSessionSecurityToken(sessionToken, writeCookie);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FederatedSessionExpiredException)
		{
			if (HttpContext.Current != null)
			{
				try
				{
					ULS.SendTraceTag(1714582903u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPSam.AuthenticateSessionSecurityToken: Session Authentication cookie expired.");
					HttpContext.Current.Response.Headers.Add("SPSessionAuthentication", "cookie-expired");
				}
				catch (Exception ex2)
				{
					string text = SPUtility.ExceptionTraceString(ex2, ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20);
					ULS.SendTraceTag(1701130548u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "SPSam.AuthenticateSessionSecurityToken: Error while handling FederatedSessionExpiredException. Exception: '{0}'. Stack: '{1}'.", new object[2] { ex2, text });
				}
			}
		}
		ULS.SendTraceTag(2160772u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPSam.AuthenticateSessionSecurityToken: End");
	}
}
