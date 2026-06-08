using System;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class LoginPage : UnsecuredLayoutsPageBase
{
	protected Login loginFormsUser;

	private string m_mobileLogOnPage = string.Empty;

	protected override bool AllowAnonymousAccess => true;

	protected override bool AllowNullWeb => true;

	protected string MobileLogOnPage
	{
		get
		{
			if (string.IsNullOrEmpty(m_mobileLogOnPage))
			{
				string text = SPUtility.ContextLayoutsFolder + "/mobile/";
				string text2 = "authn_dispatch.aspx";
				if (SPUtility.ContextCompatibilityLevel < 15)
				{
					text2 = "mbllogin.aspx";
				}
				m_mobileLogOnPage = "/" + text + text2;
			}
			return m_mobileLogOnPage;
		}
		set
		{
			m_mobileLogOnPage = value;
		}
	}

	protected override string MobilePageUrl
	{
		get
		{
			string strReturnUrl = SPGlobal.strReturnUrl;
			string text = HttpUtility.UrlEncode(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, strReturnUrl));
			return MobileLogOnPage + "?" + strReturnUrl + "=" + text;
		}
	}

	private void LoggingInHandler(object oSender, LoginCancelEventArgs e)
	{
		loginFormsUser.UserName = loginFormsUser.UserName.Trim();
		if (loginFormsUser.UserName.Length > 249)
		{
			e.Cancel = true;
		}
	}

	private void AuthenticateEventHandler(object sender, AuthenticateEventArgs e)
	{
		loginFormsUser.FailureText = SPResource.GetString("ConfigurationErrorFormsDeprecated", new object[0]);
		e.Authenticated = false;
	}

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		if (SPSecurity.AuthenticationMode != AuthenticationMode.Forms)
		{
			SPUtilityInternal.Send403(((Control)(object)this).Context, false);
		}
		string strReturnUrl = SPGlobal.strReturnUrl;
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, strReturnUrl);
		HideV4UIControls();
		if (value == null)
		{
			if (((UnsecuredLayoutsPageBase)this).Web != null)
			{
				((Page)this).Response.Redirect(((UnsecuredLayoutsPageBase)this).Web.Url);
			}
		}
		else
		{
			loginFormsUser.Focus();
		}
		loginFormsUser.LoggingIn += LoggingInHandler;
		loginFormsUser.Authenticate += AuthenticateEventHandler;
	}

	protected override void MobileRedirect()
	{
		((Page)this).Response.Redirect(SPMobileUtility.AppendMobileQueryString(((UnsecuredLayoutsPageBase)this).MobilePageUrl, false));
	}

	private void HideV4UIControls()
	{
		if (((Page)this).Master != null)
		{
			Control control = ((Page)this).Master.FindControl("PlaceHolderGoBackLink");
			if (control != null)
			{
				control.Visible = false;
			}
			Control control2 = ((Page)this).Master.FindControl("PlaceHolderSimpleCloseX");
			if (control2 != null)
			{
				control2.Visible = false;
			}
			Control control3 = ((Page)this).Master.FindControl("PlaceHolderHelpButton");
			if (control3 != null)
			{
				control3.Visible = false;
			}
		}
	}
}
