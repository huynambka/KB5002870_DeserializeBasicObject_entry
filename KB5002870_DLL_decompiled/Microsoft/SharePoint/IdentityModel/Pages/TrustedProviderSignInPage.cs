using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using Microsoft.IdentityModel.Protocols.WSFederation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.IdentityModel.Pages;

public class TrustedProviderSignInPage : IdentityModelSignInPageBase
{
	private const string Wctx = "wctx";

	private SPTrustedLoginProvider m_Provider;

	private SPTrustedLoginProvider LoginProvider
	{
		get
		{
			if ((SPPersistedObject)null == (SPPersistedObject)(object)m_Provider)
			{
				string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "trust");
				if (!string.IsNullOrEmpty(value))
				{
					SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
					m_Provider = ((SPPersistedObjectCollection<SPTrustedLoginProvider>)(object)local.TrustedLoginProviders)[value];
				}
				else
				{
					using IEnumerator<SPTrustedLoginProvider> enumerator = ((SPPersistedObjectCollection<SPTrustedLoginProvider>)(object)SPSecurityTokenServiceManager.Local.TrustedLoginProviders).GetEnumerator();
					if (enumerator.MoveNext())
					{
						SPTrustedLoginProvider current = enumerator.Current;
						m_Provider = current;
					}
				}
			}
			return m_Provider;
		}
	}

	protected override string LogPrefix => "Claims Saml Sign-In: ";

	private SignInRequestMessage CreateTrustedSignInRequestMessage(SPTrustedLoginProvider provider)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		if ((SPPersistedObject)null == (SPPersistedObject)(object)provider)
		{
			throw new ArgumentNullException("provider");
		}
		SignInRequestMessage val = null;
		string text = provider.DefaultProviderRealm;
		Uri webApplicationUriForHttpContext = SPClaimProviderManager.GetWebApplicationUriForHttpContext();
		if (null == webApplicationUriForHttpContext)
		{
			ULS.SendTraceTag(1735144046u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "Could not determine a valid web application/zone for '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
			throw new InvalidOperationException();
		}
		if (provider.ProviderRealms.ContainsKey(webApplicationUriForHttpContext))
		{
			text = provider.ProviderRealms[webApplicationUriForHttpContext];
		}
		val = new SignInRequestMessage(provider.ProviderUri, text);
		string leftPart = SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority);
		if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, SPGlobal.strReturnUrl)))
		{
			((WSFederationMessage)val).Context = leftPart;
		}
		else
		{
			Uri result = null;
			if (Uri.TryCreate(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, SPGlobal.strReturnUrl), UriKind.Absolute, out result) && string.Equals(result.GetLeftPart(UriPartial.Authority), leftPart, StringComparison.OrdinalIgnoreCase))
			{
				((WSFederationMessage)val).Context = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, SPGlobal.strReturnUrl);
			}
			else
			{
				((WSFederationMessage)val).Context = SPUrlUtility.CombineUrl(leftPart, SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, SPGlobal.strReturnUrl));
			}
		}
		if (provider.UseWReplyParameter)
		{
			val.Reply = SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Path);
		}
		if (provider.UseWHomeRealmParameter && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "whr")))
		{
			val.HomeRealm = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "whr");
		}
		return val;
	}

	private static bool TryGetRedirectUrlFromCurrentContext(out string redirectUrl)
	{
		bool result = false;
		redirectUrl = null;
		try
		{
			if (HttpContext.Current == null)
			{
				ULS.SendTraceTag(590357320u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Cannot get the redirect Url as the HttpContext.Current is null.");
			}
			else if (HttpContext.Current.Request == null)
			{
				ULS.SendTraceTag(590357319u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Cannot get the redirect Url as the HttpContext.Current.Request is null.");
			}
			else if ((redirectUrl = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "wctx", (SPRequestParameterSource)1)) == null)
			{
				ULS.SendTraceTag(590357318u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Cannot get the redirect Url as the 'wctx' value is null.");
			}
			else if (!Uri.IsWellFormedUriString(redirectUrl, UriKind.Absolute))
			{
				ULS.SendTraceTag(590357317u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "'wctx' value is not a well formed Uri string. wctx : {0}.", new object[1] { redirectUrl });
			}
			else
			{
				result = true;
				ULS.SendTraceTag(590357316u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "The redirect Url is successfully extracted. redirectUrl : {0}.", new object[1] { redirectUrl });
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(590357315u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "An exception occured while getting the 'wctx' value from the current HttpContext. Message : {0}, Stack trace : {1}.", new object[2] { ex.Message, ex.StackTrace });
		}
		return result;
	}

	private static bool TryGetRedirectUrlFromSource(out string redirectUrl)
	{
		bool result = false;
		redirectUrl = null;
		try
		{
			string value;
			if (HttpContext.Current == null)
			{
				ULS.SendTraceTag(590357314u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Cannot get the redirect Url as the HttpContext.Current is null.");
			}
			else if (HttpContext.Current.Request == null)
			{
				ULS.SendTraceTag(590357313u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Cannot get the redirect Url as the HttpContext.Current.Request is null.");
			}
			else if ((value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "Source")) == null)
			{
				ULS.SendTraceTag(590357312u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "The 'Source' param value is null.");
			}
			else if (!string.IsNullOrWhiteSpace(value))
			{
				redirectUrl = SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority) + value;
				ULS.SendTraceTag(590357283u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, " The redirectUrl is constructed successfully. redirectUrl : {0}.", new object[1] { redirectUrl });
			}
			if (!string.IsNullOrWhiteSpace(redirectUrl))
			{
				if (!Uri.IsWellFormedUriString(redirectUrl, UriKind.Absolute))
				{
					ULS.SendTraceTag(590357282u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "The redirect Url is not a well formed URL. redirectUrl : {0}.", new object[1] { redirectUrl });
				}
				else
				{
					result = true;
					ULS.SendTraceTag(590357281u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "The redirect Url is successfully constructed. redirectUrl : {0}.", new object[1] { redirectUrl });
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(590357280u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "An exception occured while getting the redirect url from the 'Source' param. Message : {0}, Stack trace : {1}.", new object[2] { ex.Message, ex.StackTrace });
		}
		return result;
	}

	internal static bool IsTrustedPageRequest()
	{
		bool result = false;
		if (HttpContext.Current == null || HttpContext.Current.Request == null || null == HttpContext.Current.Request.Url)
		{
			throw new InvalidOperationException();
		}
		if (HttpContext.Current.Request.Url.AbsolutePath.StartsWith("/_trust/", StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		return result;
	}

	protected override void OnLoad(EventArgs e)
	{
		if (SPUtilityInternal.IsUserAuthenticated)
		{
			if (!TryGetRedirectUrlFromCurrentContext(out var redirectUrl) && !TryGetRedirectUrlFromSource(out redirectUrl))
			{
				redirectUrl = ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl;
				ULS.SendTraceTag(590357279u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, LogPrefix + "Already signed in. The redirect url is neither found in the Wctx nor in the Source param. Redirecting to : '{0}'.", new object[1] { redirectUrl });
			}
			SPUtility.Redirect(redirectUrl, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
		base.OnLoad(e);
		SPTrustedLoginProvider loginProvider = LoginProvider;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)loginProvider)
		{
			ULS.SendTraceTag(1430988u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, LogPrefix + "No trusted provider for request '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
			SPUtility.Redirect(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, (SPRedirectFlags)0, ((Control)(object)this).Context);
			return;
		}
		SignInRequestMessage val = CreateTrustedSignInRequestMessage(loginProvider);
		string text = ((WSFederationMessage)val).WriteQueryString();
		ULS.SendTraceTag(1714582899u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, LogPrefix + "Redirecting to '{0}' to authenticate for request '{1}'.", new object[2]
		{
			text,
			SPAlternateUrl.ContextUri
		});
		((Page)(object)this).Response.Redirect(text);
		((Page)(object)this).Response.Flush();
		((Page)(object)this).Response.End();
	}

	protected override void TryToRedirectMobileAccess()
	{
	}
}
