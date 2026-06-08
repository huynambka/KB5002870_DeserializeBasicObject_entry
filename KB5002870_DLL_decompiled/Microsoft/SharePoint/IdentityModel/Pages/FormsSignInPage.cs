using System;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.IdentityModel.Pages;

public class FormsSignInPage : IdentityModelSignInPageBase
{
	protected Login signInControl;

	protected EncodedLiteral ClaimsFormsPageTitle;

	protected EncodedLiteral ClaimsFormsPageTitleInTitleArea;

	protected EncodedLiteral ClaimsFormsPageMessage;

	protected override string LogPrefix => "Claims Forms Sign-In: ";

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
				return empty + "mbllogin.aspx" + '?' + components;
			}
			return empty + "authn_form.aspx" + '?' + components;
		}
	}

	protected virtual bool IsLoginControlInValidState(Login formsSignInControl)
	{
		if (formsSignInControl == null)
		{
			throw new ArgumentNullException("formsSignInControl");
		}
		bool flag = false;
		bool flag2 = false;
		if ((flag2 = string.IsNullOrEmpty(formsSignInControl.UserName)) || (flag2 = string.IsNullOrWhiteSpace(formsSignInControl.UserName.Trim())) || formsSignInControl.Password == null)
		{
			ULS.SendTraceTag(1430946u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, LogPrefix + (flag2 ? "Username is null, empty or entirely whitespaces." : "Password is null."));
			return false;
		}
		return true;
	}

	protected virtual SecurityToken GetSecurityToken(Login formsSignInControl)
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		if (formsSignInControl == null)
		{
			throw new ArgumentNullException("formsSignInControl");
		}
		SecurityToken securityToken = null;
		SPIisSettings iisSettings = ((UnsecuredLayoutsPageBase)this).IisSettings;
		if (!iisSettings.UseClaimsAuthentication || !iisSettings.UseFormsClaimsAuthenticationProvider)
		{
			ULS.SendTraceTag(1430947u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, LogPrefix + "Loaded the FormsSignInPage from request '{0}' but we are not in a context where claims forms sign is is enabled.", new object[1] { SPAlternateUrl.ContextUri });
			throw new InvalidOperationException();
		}
		if (!IsLoginControlInValidState(formsSignInControl))
		{
			ULS.SendTraceTag(1430976u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, LogPrefix + "Cancelling sign-in for request '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
			securityToken = null;
		}
		else
		{
			string text = null;
			Uri appliesTo = AppliesTo;
			SPFormsAuthenticationProvider formsClaimsAuthenticationProvider = iisSettings.FormsClaimsAuthenticationProvider;
			text = string.Format(CultureInfo.InvariantCulture, "{0}persistant security token for user '{1}' with membership provider '{2}' and role provider '{3}' with applies to '{4}' for request '{5}'.", formsSignInControl.RememberMeSet ? string.Empty : "non-", formsSignInControl.UserName, formsClaimsAuthenticationProvider.MembershipProvider, formsClaimsAuthenticationProvider.RoleProvider, appliesTo, SPAlternateUrl.ContextUri);
			ULS.SendTraceTag(1430977u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, LogPrefix + "Requesting a " + text);
			SPFormsAuthenticationOption val = (SPFormsAuthenticationOption)0;
			if (formsSignInControl.RememberMeSet)
			{
				val = (SPFormsAuthenticationOption)1;
			}
			try
			{
				securityToken = SPSecurityContext.SecurityTokenForFormsAuthentication(appliesTo, formsClaimsAuthenticationProvider.MembershipProvider, formsClaimsAuthenticationProvider.RoleProvider, formsSignInControl.UserName, formsSignInControl.Password, val);
				ULS.SendTraceTag(1430978u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, LogPrefix + "Successfully got a " + text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1430979u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, LogPrefix + "Failed to get a " + text + " Exception: '{0}'", new object[1] { ex });
				securityToken = null;
			}
		}
		return securityToken;
	}

	protected virtual SPSessionTokenWriteType GetSessionTokenWriteType(Login formsSignInControl)
	{
		if (formsSignInControl == null)
		{
			throw new ArgumentNullException("formsSignInControl");
		}
		SPSessionTokenWriteType result = SPSessionTokenWriteType.WriteDefaultCookie;
		if (!SPSecurityTokenServiceManager.Local.UseSessionCookies && !formsSignInControl.RememberMeSet)
		{
			result = SPSessionTokenWriteType.WriteSessionCookie;
		}
		return result;
	}

	protected void AuthenticateEventHandler(object sender, AuthenticateEventArgs formAuthenticateEventArgs)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		if (sender == null)
		{
			throw new ArgumentNullException("sender");
		}
		if (formAuthenticateEventArgs == null)
		{
			throw new ArgumentNullException("formAuthenticateEventArgs");
		}
		bool flag = false;
		Login login = sender as Login;
		SecurityToken securityToken = null;
		if (login == null)
		{
			throw new ArgumentException(null, "sender");
		}
		ULS.SendTraceTag(1430980u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, LogPrefix + "Attempting to sign-in user '{0}'.", new object[1] { login.UserName });
		SPMonitoredScope val = new SPMonitoredScope("FormsSignInPage.AuthenticateEventHandler: Retrieve security token and establish session.");
		try
		{
			try
			{
				if ((securityToken = GetSecurityToken(login)) == null)
				{
					ULS.SendTraceTag(1430981u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, LogPrefix + "Failed to get token for user '{0}' from Security Token Service Sign-In attempt terminated.", new object[1] { login.UserName });
					flag = false;
				}
				else
				{
					try
					{
						SPSessionTokenWriteType sessionTokenWriteType = GetSessionTokenWriteType(login);
						EstablishSessionWithToken(securityToken, sessionTokenWriteType);
						ULS.SendTraceTag(1430982u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, LogPrefix + "Succesfully signed-in user '{0}'.", new object[1] { login.UserName });
						flag = true;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1430983u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, LogPrefix + "Failed to sign-in user '{0}'. Exception: '{1}'", new object[2] { login.UserName, ex });
						flag = false;
					}
				}
			}
			finally
			{
				if (flag)
				{
					LogSignInSuccess();
				}
				else
				{
					LogSignInFailure();
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		formAuthenticateEventArgs.Authenticated = flag;
		if (flag)
		{
			RedirectToSuccessUrl();
		}
	}

	private void LoggingInEventHandler(object sender, LoginCancelEventArgs e)
	{
		if (!(sender is Login login))
		{
			throw new ArgumentException(null, "sender");
		}
		ULS.SendTraceTag(1714582895u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, LogPrefix + "Attempting to validate user input.");
		login.UserName = login.UserName.Trim();
		if (login.UserName.Length > 249)
		{
			ULS.SendTraceTag(1714582896u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, LogPrefix + "Failed to validate user input. Username is too long.");
			e.Cancel = true;
		}
		else if (string.IsNullOrEmpty(login.UserName))
		{
			ULS.SendTraceTag(1714582897u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, LogPrefix + "Failed to validate user input. Username is empty.");
			e.Cancel = true;
		}
		else
		{
			ULS.SendTraceTag(1430984u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, LogPrefix + "Succesfully validated user input.");
		}
	}

	protected virtual void LogSignInSuccess()
	{
	}

	protected virtual void LogSignInFailure()
	{
	}

	protected override void OnInit(EventArgs eventArgs)
	{
		try
		{
			SetThreadCultureFromRequestedWeb();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1430985u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "Could not determine thread culture from request '{0}'. Exception: '{1}'.", new object[2]
			{
				SPAlternateUrl.ContextUri,
				ex
			});
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			base.OnLoad(e);
			((Literal)(object)ClaimsFormsPageTitle).Text = SPHttpUtility.NoEncode((string)HttpContext.GetGlobalResourceObject("wss", "login_pagetitle", Thread.CurrentThread.CurrentUICulture));
			if (ClaimsFormsPageTitleInTitleArea != null)
			{
				((Literal)(object)ClaimsFormsPageTitleInTitleArea).Text = SPHttpUtility.NoEncode((string)HttpContext.GetGlobalResourceObject("wss", "login_pagetitle", Thread.CurrentThread.CurrentUICulture));
			}
			((Literal)(object)ClaimsFormsPageMessage).Text = SPHttpUtility.NoEncode((string)HttpContext.GetGlobalResourceObject("wss", "SSL_warning", Thread.CurrentThread.CurrentUICulture));
			signInControl.Focus();
			signInControl.LoggingIn += LoggingInEventHandler;
			signInControl.Authenticate += AuthenticateEventHandler;
			CheckBox checkBox = null;
			if (SPSecurityTokenServiceManager.Local.UseSessionCookies && signInControl.FindControl("RememberMe") is CheckBox checkBox2)
			{
				checkBox2.Enabled = false;
				checkBox2.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17376477u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "OnLoad failed for FormsSignInPage. Exception: '{0}'.", new object[1] { ex });
			throw;
		}
	}
}
