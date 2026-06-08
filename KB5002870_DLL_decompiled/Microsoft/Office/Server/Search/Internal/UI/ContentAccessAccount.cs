using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ContentAccessAccount : SearchApplicationAdminPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected PageLevelError pageLevelError;

	protected PageLevelError pageLevelWarning;

	protected InputFormTextBox accountTextBox;

	protected InputFormTextBox passwordTextBox;

	protected InputFormTextBox confirmPasswordTextBox;

	protected InputFormCustomValidator accountValidator;

	protected InputFormCustomValidator passwordValidator;

	protected TextBoxLoc hiddenAccountModified;

	private void Page_PreRender(object sender, EventArgs e)
	{
		if (StringSupport.StringCompareInvariantCulture(SPAlternateUrl.ContextUri.Scheme, "https", ignoreCase: true) != 0)
		{
			pageLevelWarning.ErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SvrAdminGeneral_SSL_Not_Used_Warning);
		}
		RegisterScripts();
		pageTitle.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentAccessAccount_PageTitle_Text);
		pageHeader.Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentAccessAccount_PageTitle_Text);
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
		{
			SPUtility.Redirect("error.aspx", (SPRedirectFlags)5, HttpContext.Current, "ErrorText=" + SPEncode.UrlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchSSPSettings_SSPNotCreated_Error)));
			return;
		}
		Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(searchServiceApplication);
		string defaultGatheringAccount = content.DefaultGatheringAccount;
		if (!string.IsNullOrEmpty(defaultGatheringAccount))
		{
			((TextBox)(object)accountTextBox).Text = defaultGatheringAccount;
			((TextBox)(object)passwordTextBox).Text = "randomtext1";
			((TextBox)(object)confirmPasswordTextBox).Text = "randomtext2";
		}
		((Page)(object)this).SetFocus((Control)(object)accountTextBox);
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (((TextBox)(object)hiddenAccountModified).Text == "true")
		{
			string text = ((TextBox)(object)accountTextBox).Text;
			string text2 = ((TextBox)(object)passwordTextBox).Text;
			string text3 = ((TextBox)(object)confirmPasswordTextBox).Text;
			if (text2 != text3)
			{
				((BaseValidator)(object)passwordValidator).IsValid = false;
				return;
			}
			SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
			if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
			{
				SPUtility.Redirect("error.aspx", (SPRedirectFlags)5, HttpContext.Current, "ErrorText=" + SPEncode.UrlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchSSPSettings_SSPNotCreated_Error)));
				return;
			}
			Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(searchServiceApplication);
			try
			{
				content.SetDefaultGatheringAccount(text, SearchAdminUtils.SecureStringFromString(text2));
			}
			catch (RemotingException)
			{
				((BaseValidator)(object)accountValidator).IsValid = false;
				accountValidator.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentAccessAccount_InvalidLogin_Error);
				return;
			}
			catch (COMException)
			{
				((BaseValidator)(object)accountValidator).IsValid = false;
				accountValidator.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentAccessAccount_InvalidLogin_Error);
				return;
			}
		}
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__OKBUTTON__", "<script type=\"text/javascript\">\r\n                     var ret ='refreshpanel()';\r\n                     window.frameElement.commonModalDialogClose(1, ret);\r\n                     </script>", addScriptTags: false);
		}
		else
		{
			SPUtility.Redirect(FormatPageUrlWithSSAId("/searchadministration.aspx"), (SPRedirectFlags)65, HttpContext.Current);
		}
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__CANCELBUTTON__", "<script type=\"text/javascript\">\r\n                     if(null!=window.frameElement) window.frameElement.cancelPopUp();\r\n                     </script>", addScriptTags: false);
		}
		else
		{
			SPUtility.Redirect(FormatPageUrlWithSSAId("/searchadministration.aspx"), (SPRedirectFlags)65, HttpContext.Current);
		}
	}

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script language='javascript'>");
		stringBuilder.Append("\r\n                    function OnChangeAccountInfo()\r\n                    {\r\n                        document.getElementById('");
		stringBuilder.Append(((Control)(object)hiddenAccountModified).ClientID);
		stringBuilder.Append("').setAttribute('value', 'true');\r\n                    }\r\n                </script>");
		((Page)(object)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__ContentAccessAccountScripts__", stringBuilder.ToString());
	}
}
