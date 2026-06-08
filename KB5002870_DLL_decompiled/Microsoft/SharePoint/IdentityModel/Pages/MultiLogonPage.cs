using System;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.IdentityModel.Pages;

public class MultiLogonPage : IdentityModelSignInPageBase
{
	public const string ErrorCode = "errorCode";

	protected EncodedLiteral ClaimsLogonPageTitle;

	protected EncodedLiteral ClaimsLogonPageTitleInTitleArea;

	protected EncodedLiteral ClaimsLogonPageMessage;

	protected LogonSelector ClaimsLogonSelector;

	protected override string MobilePageUrl
	{
		get
		{
			int siteUrlCompatibilityLevel = SiteUrlCompatibilityLevel;
			string empty = string.Empty;
			SPContext context = SPContext.GetContext(HttpContext.Current);
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, SPGlobal.strReturnUrl);
			if (string.IsNullOrEmpty(value))
			{
				value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "Source");
			}
			if (string.IsNullOrEmpty(value))
			{
				empty = ((context.Web == null) ? ("/" + SPUtility.GetLayoutsFolder(siteUrlCompatibilityLevel) + "/mobile/") : (context.Web.Url + "/" + SPUtility.GetLayoutsFolder(siteUrlCompatibilityLevel) + "/mobile/"));
			}
			else
			{
				string text = "/";
				int num = value.IndexOf("_layouts", StringComparison.OrdinalIgnoreCase);
				if (num > 0)
				{
					text = value.Substring(0, num);
				}
				empty = text + SPUtility.GetLayoutsFolder(siteUrlCompatibilityLevel) + "/mobile/";
			}
			string components = HttpContext.Current.Request.Url.GetComponents(UriComponents.Query, UriFormat.SafeUnescaped);
			if (siteUrlCompatibilityLevel < 15)
			{
				return empty + "mblmultilogin.aspx" + '?' + components;
			}
			return empty + "authn_dispatch.aspx" + '?' + components;
		}
	}

	protected string GetErrorMessage(HttpRequest request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		string result = null;
		string text = null;
		if (string.Equals(request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase))
		{
			text = SPRequestParameterUtility.GetValue<string>(request, "errorCode");
		}
		if (text == null)
		{
			result = null;
		}
		else if (string.Equals(text, "TrustedMissingIdentityClaim", StringComparison.OrdinalIgnoreCase))
		{
			result = SPResource.GetString("DefaultTrustedClaimAuthenticationError", new object[0]);
		}
		else if (!string.IsNullOrEmpty(text))
		{
			result = SPResource.GetString("DefaultClaimAuthenticationError", new object[0]);
		}
		return result;
	}

	protected override void OnInit(EventArgs eventArgs)
	{
		try
		{
			SetThreadCultureFromRequestedWeb();
		}
		catch (Exception ex)
		{
			string text = SPUtility.ExceptionTraceString(ex, ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(1430986u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "Could not determine thread culture from request '{0}'. Exception: '{1}' at '{2}'.", new object[3]
			{
				SPAlternateUrl.ContextUri,
				ex,
				text
			});
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			base.OnLoad(e);
		}
		catch (NullReferenceException ex)
		{
			string text = SPUtility.ExceptionTraceString((Exception)ex, ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2187680u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Configuration, (ULSTraceLevel)10, "MultiLogonPage.OnLoad: Base call threw NullReferenceException. Exception: '{0}' at '{1}'.", new object[2] { ex, text });
			throw;
		}
		if (ClaimsLogonPageTitle == null)
		{
			ULS.SendTraceTag(2187681u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Configuration, (ULSTraceLevel)10, "MultiLogonPage.OnLoad: ClaimsLogonPageTitle control is missing.");
			throw new InvalidOperationException();
		}
		if (ClaimsLogonPageTitleInTitleArea == null)
		{
			ULS.SendTraceTag(2187682u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Configuration, (ULSTraceLevel)10, "MultiLogonPage.OnLoad: ClaimsLogonPageTitleInTitleArea control is missing.");
			throw new InvalidOperationException();
		}
		if (ClaimsLogonSelector == null)
		{
			ULS.SendTraceTag(2187683u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Configuration, (ULSTraceLevel)10, "MultiLogonPage.OnLoad: ClaimsLogonSelector control is missing.");
			throw new InvalidOperationException();
		}
		try
		{
			HttpRequest request = ((Control)(object)this).Context.Request;
			string errorMessage = GetErrorMessage(request);
			if (errorMessage != null)
			{
				((Literal)(object)ClaimsLogonPageTitle).Text = SPHttpUtility.NoEncode((string)HttpContext.GetGlobalResourceObject("wss", "error_pagetitle", Thread.CurrentThread.CurrentUICulture));
				((Literal)(object)ClaimsLogonPageTitleInTitleArea).Text = SPHttpUtility.NoEncode((string)HttpContext.GetGlobalResourceObject("wss", "error_pagetitle", Thread.CurrentThread.CurrentUICulture));
				((Literal)(object)ClaimsLogonPageMessage).Text = SPHttpUtility.NoEncode(errorMessage);
				ClaimsLogonSelector.Visible = false;
				ClaimsLogonSelector.Enabled = false;
				return;
			}
			((Literal)(object)ClaimsLogonPageTitle).Text = SPHttpUtility.NoEncode((string)HttpContext.GetGlobalResourceObject("wss", "login_pagetitle", Thread.CurrentThread.CurrentUICulture));
			((Literal)(object)ClaimsLogonPageTitleInTitleArea).Text = SPHttpUtility.NoEncode((string)HttpContext.GetGlobalResourceObject("wss", "login_pagetitle", Thread.CurrentThread.CurrentUICulture));
			((Literal)(object)ClaimsLogonPageMessage).Text = SPHttpUtility.NoEncode(SPResource.GetString("SelectAuthenticationMethod", new object[0]));
			ClaimsLogonSelector.Focus();
			Uri claimsAuthenticationLoginRedirectionUrl = ((UnsecuredLayoutsPageBase)this).IisSettings.GetClaimsAuthenticationLoginRedirectionUrl(true);
			if (null != claimsAuthenticationLoginRedirectionUrl)
			{
				string components = HttpContext.Current.Request.Url.GetComponents(UriComponents.Query, UriFormat.SafeUnescaped);
				SPUtility.Redirect(claimsAuthenticationLoginRedirectionUrl.ToString(), (SPRedirectFlags)0, ((Control)(object)this).Context, components);
			}
		}
		catch (NullReferenceException ex2)
		{
			string text2 = SPUtility.ExceptionTraceString((Exception)ex2, ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2187712u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Configuration, (ULSTraceLevel)10, "MultiLogonPage.OnLoad: Threw NullReferenceException. Exception: '{0}' at '{1}'.", new object[2] { ex2, text2 });
			throw;
		}
	}
}
