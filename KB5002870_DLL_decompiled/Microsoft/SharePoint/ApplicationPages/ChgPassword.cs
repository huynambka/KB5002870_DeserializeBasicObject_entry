using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ChgPassword : WebAdminPageBase
{
	protected Label lblUserName;

	protected TextBox pwdOld;

	protected TextBox pwdNew1;

	protected TextBox pwdNew2;

	protected HtmlInputHidden pwdPrompt;

	protected HtmlGenericControl spnUser;

	private SPUser m_spuser;

	private void Page_Load(object sender, EventArgs e)
	{
		SPUtility.EnsureAuthentication();
		if (!((UnsecuredLayoutsPageBase)this).Web.IsADAccountCreationMode)
		{
			throw new InvalidOperationException();
		}
		m_spuser = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser;
		spnUser.Visible = !((UnsecuredLayoutsPageBase)this).Web.UserIsSiteAdmin;
		if (!((Page)(object)this).IsPostBack)
		{
			string text = SPRequestParameterUtility.TryGetValueCheckType<int>(((Page)(object)this).Request, "ID");
			SPUser val = (CUtil.FValidString(text) ? ((UnsecuredLayoutsPageBase)this).Web.SiteUsers.GetByID(Convert.ToInt32(text)) : m_spuser);
			if (((SPPrincipal)val).LoginName == ((SPPrincipal)m_spuser).LoginName)
			{
				pwdPrompt.Value = "y";
			}
			if (!((UnsecuredLayoutsPageBase)this).Web.UserIsSiteAdmin && ((SPPrincipal)val).LoginName != ((SPPrincipal)m_spuser).LoginName)
			{
				throw new InvalidOperationException();
			}
			lblUserName.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(((SPPrincipal)val).LoginName);
		}
		else
		{
			ChangePassword();
		}
	}

	protected void ChangePassword()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (!CUtil.FValidString(pwdNew1.Text) || !CUtil.FValidString(pwdNew2.Text))
		{
			throw new SPException();
		}
		if (pwdNew1.Text != pwdNew2.Text)
		{
			throw new SPException(SPResource.GetString("PasswordMismatch", new object[0]));
		}
		if (((UnsecuredLayoutsPageBase)this).Web.UserIsSiteAdmin)
		{
			SPUtility.ChangeAccountPassword(((UnsecuredLayoutsPageBase)this).Web, lblUserName.Text, "", pwdNew1.Text);
		}
		else
		{
			SPUtility.ChangeAccountPassword(((UnsecuredLayoutsPageBase)this).Web, ((SPPrincipal)m_spuser).LoginName, pwdOld.Text, pwdNew1.Text);
		}
		SPUtility.Redirect("people.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context);
	}
}
