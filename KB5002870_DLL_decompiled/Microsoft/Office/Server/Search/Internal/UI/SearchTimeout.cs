using System;
using System.Globalization;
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
public class SearchTimeout : SearchCentralAdminPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected InputFormTextBox connectionTimeout;

	protected InputFormTextBox requestTimeout;

	private void Page_PreRender(object sender, EventArgs e)
	{
		pageTitle.Text = StringResourceManager.GetString(LocStringId.EditSearchTimeout_PageTitle_Label);
		pageHeader.Text = StringResourceManager.GetString(LocStringId.EditSearchTimeout_PageTitle_Label);
		if (!((Page)(object)this).IsPostBack)
		{
			((TextBox)(object)connectionTimeout).Text = SearchService.Service.ConnectionTimeout.ToString(NumberFormatInfo.CurrentInfo);
			((TextBox)(object)requestTimeout).Text = SearchService.Service.AcknowledgementTimeout.ToString(NumberFormatInfo.CurrentInfo);
			((Page)(object)this).SetFocus((Control)(object)connectionTimeout);
		}
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid)
		{
			SearchService.Service.ConnectionTimeout = int.Parse(((TextBox)(object)connectionTimeout).Text, NumberFormatInfo.CurrentInfo);
			SearchService.Service.AcknowledgementTimeout = int.Parse(((TextBox)(object)requestTimeout).Text, NumberFormatInfo.CurrentInfo);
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

	public void ValidateConnectionTimeout(object source, ServerValidateEventArgs args)
	{
		args.IsValid = true;
		if (!int.TryParse(((TextBox)(object)connectionTimeout).Text, out var result) || result < 0)
		{
			args.IsValid = false;
		}
	}

	public void ValidateRequestTimeout(object source, ServerValidateEventArgs args)
	{
		args.IsValid = true;
		if (!int.TryParse(((TextBox)(object)requestTimeout).Text, out var result) || result < 0)
		{
			args.IsValid = false;
		}
	}
}
