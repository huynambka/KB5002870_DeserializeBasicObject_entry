using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchSSL : SearchCentralAdminPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected Button cmdCancel;

	protected InputFormCheckBox ignoreSSLWarning;

	private void Page_PreRender(object sender, EventArgs e)
	{
		pageTitle.Text = StringResourceManager.GetString(LocStringId.EditSearchSSL_PageTitle_Label);
		pageHeader.Text = StringResourceManager.GetString(LocStringId.EditSearchSSL_PageTitle_Label);
		if (!((Page)(object)this).IsPostBack)
		{
			((CheckBox)(object)ignoreSSLWarning).Checked = SearchService.Service.IgnoreSSLWarnings;
			((Page)(object)this).SetFocus((Control)(object)ignoreSSLWarning);
		}
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid)
		{
			SearchService.Service.IgnoreSSLWarnings = ((CheckBox)(object)ignoreSSLWarning).Checked;
			((SPPersistedObject)SearchService.Service).Update();
			if (SPContext.Current.IsPopUI)
			{
				ScriptManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__OKBUTTON__", "<script type=\"text/javascript\">\r\n                     var ret ='refreshpanel()';\r\n                     window.frameElement.commonModalDialogClose(1, ret);\r\n                     </script>", addScriptTags: false);
			}
			else
			{
				SPUtility.Redirect("/searchfarmdashboard.aspx", (SPRedirectFlags)65, HttpContext.Current);
			}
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
			SPUtility.Redirect("/searchfarmdashboard.aspx", (SPRedirectFlags)65, HttpContext.Current);
		}
	}
}
