using System;
using System.Security.Principal;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Protocols.WSFederation;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SignOutPage : UnsecuredLayoutsPageBase
{
	public string ThirdPartyAuthenticationProviderLoadIndicator = "tpso";

	protected SPTrustedLoginProvider m_TrustedLoginProvider;

	protected bool m_Redirected;

	protected override bool AllowAnonymousAccess => true;

	protected virtual void InitializeForDisplayOnSuccessfulSignOut()
	{
	}

	protected virtual bool IsReturnFromThirdPartyAuthenticationProvider()
	{
		bool result = false;
		if (((Control)(object)this).Context != null && ((Control)(object)this).Context.Request != null && ((Control)(object)this).Context.Request.QueryString != null && ((Control)(object)this).Context.Request.QueryString[ThirdPartyAuthenticationProviderLoadIndicator] != null && !bool.TryParse(((Control)(object)this).Context.Request.QueryString[ThirdPartyAuthenticationProviderLoadIndicator], out result))
		{
			ULS.SendTraceTag(4510947u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Value for query string is not boolean. Name: '{0}', Value: '{1}'.", new object[2]
			{
				ThirdPartyAuthenticationProviderLoadIndicator,
				((Control)(object)this).Context.Request.QueryString[ThirdPartyAuthenticationProviderLoadIndicator]
			});
			result = false;
		}
		return result;
	}

	protected virtual bool NeedToRedirectToThirdPartyAuthenticationProvider()
	{
		bool result = false;
		IClaimsPrincipal val = null;
		if (((Control)(object)this).Context == null)
		{
			ULS.SendTraceTag(4510976u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "Context is missing.");
		}
		else if (((Control)(object)this).Context.User == null)
		{
			ULS.SendTraceTag(4510977u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "User is missing so no need to sign-out.");
		}
		else
		{
			IPrincipal user = ((Control)(object)this).Context.User;
			if ((val = (IClaimsPrincipal)((user is IClaimsPrincipal) ? user : null)) == null)
			{
				ULS.SendTraceTag(4510978u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "User is not claims user.");
			}
			else if (((Control)(object)this).Context.User.Identity == null)
			{
				ULS.SendTraceTag(4510979u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "User is missing it's identity.");
			}
			else if (!((Control)(object)this).Context.User.Identity.IsAuthenticated)
			{
				ULS.SendTraceTag(4510980u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "User is not signed in.");
			}
			else if ((SPPersistedObject)null == (SPPersistedObject)(object)(m_TrustedLoginProvider = SPIClaimsPrincipalExtensions.GetTrustedLoginProvider(val)))
			{
				ULS.SendTraceTag(4510981u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "User is not claims saml user.");
			}
			else if (null == m_TrustedLoginProvider.ProviderSignOutUri)
			{
				ULS.SendTraceTag(4510982u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Trusted login provider is not configured for sign-out. Provider Name: '{0}'", new object[1] { ((SPPersistedObject)m_TrustedLoginProvider).Name });
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	protected virtual void PerformRedirectToThirdPartyAuthenticationProvider()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		if ((SPPersistedObject)null == (SPPersistedObject)(object)m_TrustedLoginProvider)
		{
			throw new InvalidOperationException();
		}
		SignOutRequestMessage val = null;
		UriBuilder uriBuilder = new UriBuilder(SPAlternateUrl.ContextUri);
		if (string.IsNullOrEmpty(uriBuilder.Query))
		{
			uriBuilder.Query = ThirdPartyAuthenticationProviderLoadIndicator + "=true";
		}
		else
		{
			uriBuilder.Query = uriBuilder.Query + "&" + ThirdPartyAuthenticationProviderLoadIndicator + "=true";
		}
		val = new SignOutRequestMessage(m_TrustedLoginProvider.ProviderSignOutUri, uriBuilder.Uri.ToString());
		string text = ((WSFederationMessage)val).WriteQueryString();
		ULS.SendTraceTag(4510983u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Redirecting to saml authentication provideer for sign-out. Url: '{0}'", new object[1] { text });
		m_Redirected = true;
		SPUtility.Redirect(text, (SPRedirectFlags)2, ((Control)(object)this).Context);
	}

	protected virtual void RemoveLocalAuthCookies()
	{
		if (((Control)(object)this).Context.Session != null)
		{
			((Control)(object)this).Context.Session.Clear();
		}
		string value = string.Empty;
		if (((Control)(object)this).Context.Request.Browser["supportsEmptyStringInCookieValue"] == "false")
		{
			value = "NoCookie";
		}
		HttpCookie httpCookie = ((Control)(object)this).Context.Request.Cookies[SPSecurity.CookieWssKeepSessionAuthenticated];
		if (httpCookie != null)
		{
			httpCookie.Value = value;
			((Control)(object)this).Context.Response.Cookies.Remove(SPSecurity.CookieWssKeepSessionAuthenticated);
			((Control)(object)this).Context.Response.Cookies.Add(httpCookie);
		}
		HttpCookie httpCookie2 = ((Control)(object)this).Context.Request.Cookies[SPSecurity.CookieWssKeepAuthenticated];
		if (httpCookie2 != null)
		{
			httpCookie2.Value = value;
			httpCookie2.Expires = new DateTime(1970, 1, 1);
			((Control)(object)this).Context.Response.Cookies.Remove(SPSecurity.CookieWssKeepAuthenticated);
			((Control)(object)this).Context.Response.Cookies.Add(httpCookie2);
		}
		if (((UnsecuredLayoutsPageBase)this).IisSettings.UseClaimsAuthentication)
		{
			FederatedAuthentication.SessionAuthenticationModule.SignOut();
			return;
		}
		if (AuthenticationMode.Forms == SPSecurity.AuthenticationMode)
		{
			FormsAuthentication.SignOut();
			return;
		}
		_ = 1;
		_ = SPSecurity.AuthenticationMode;
	}

	protected virtual void RedirectOnLocalCompletionIfNecessary()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (((UnsecuredLayoutsPageBase)this).IisSettings.UseClaimsAuthentication)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AlwaysUseSignoutConfirmationPage))
			{
				ULS.SendTraceTag(9221376u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "AlwaysUseSignoutConfirmationPage is enabled so not redirecting.");
				return;
			}
			int num = 0;
			foreach (SPAuthenticationProvider claimsAuthenticationProvider in ((UnsecuredLayoutsPageBase)this).IisSettings.ClaimsAuthenticationProviders)
			{
				_ = claimsAuthenticationProvider;
				num++;
			}
			if (num != 1 || !((UnsecuredLayoutsPageBase)this).IisSettings.UseWindowsIntegratedAuthentication)
			{
				SPUtility.Redirect(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, (SPRedirectFlags)0, ((Control)(object)this).Context);
			}
		}
		else if (AuthenticationMode.Forms != SPSecurity.AuthenticationMode && AuthenticationMode.Windows != SPSecurity.AuthenticationMode)
		{
			throw new SPException();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		RemoveLocalAuthCookies();
		if (IsReturnFromThirdPartyAuthenticationProvider())
		{
			InitializeForDisplayOnSuccessfulSignOut();
			RedirectOnLocalCompletionIfNecessary();
		}
		else if (NeedToRedirectToThirdPartyAuthenticationProvider())
		{
			PerformRedirectToThirdPartyAuthenticationProvider();
		}
		else
		{
			InitializeForDisplayOnSuccessfulSignOut();
			RedirectOnLocalCompletionIfNecessary();
		}
	}

	protected override void TryToRedirectMobileAccess()
	{
	}
}
