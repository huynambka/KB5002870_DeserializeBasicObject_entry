using System;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.IdentityModel.Pages;

public class MobileFormsSignInPage : FormsSignInPage
{
	private FCCheckControl m_fccControl;

	protected override void TryToRedirectMobileAccess()
	{
	}

	public MobileFormsSignInPage()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		m_fccControl = new FCCheckControl("../msp_fcc.js", "mSP_contemp");
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		string query = SPAlternateUrl.ContextUri.Query;
		string text = "./mbllogin.aspx" + query;
		string text2 = "./authn_form.aspx?" + query;
		m_fccControl.DoFCCheck(((Control)(object)this).Context.Request, ((Control)(object)this).Context.Response, (PageTypes)2, text, text2, false);
		SPMobileUtility.FCCheckResultProcess(m_fccControl, ((Control)(object)this).Page, ((Control)(object)this).Context);
		((Control)(object)this).Page.Header.Controls.Add(new LiteralControl("<meta name=\"viewport\" content=\"width=device-width\">"));
		((Control)(object)this).Page.Header.Controls.Add((Control)new CssLink());
		CssRegistration.Register("/" + SPUtility.ContextLayoutsFolder + "/styles/msp_common.css");
		SetThreadCultureFromRequestedWeb();
	}
}
