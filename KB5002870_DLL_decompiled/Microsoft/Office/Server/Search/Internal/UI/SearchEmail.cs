using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchEmail : SearchCentralAdminPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected InputFormTextBox contactEmailAddress;

	private void Page_PreRender(object sender, EventArgs e)
	{
		SearchServiceApplication currentSearchApplication = SearchApplicationAdminPageBase.GetCurrentSearchApplication(HttpContext.Current.Request, cached: false);
		if ((SPPersistedObject)(object)currentSearchApplication == (SPPersistedObject)null)
		{
			throw new SearchApplicationNotSelectedException();
		}
		UserVerification.ThrowIfNotSearchAdmin(currentSearchApplication);
		pageTitle.Text = StringResourceManager.GetString(LocStringId.EditSearchEmail_PageTitle_Label);
		pageHeader.Text = StringResourceManager.GetString(LocStringId.EditSearchEmail_PageTitle_Label);
		if (!((Page)(object)this).IsPostBack)
		{
			((TextBox)(object)contactEmailAddress).Text = SearchService.Service.ContactEmail;
			((Page)(object)this).SetFocus((Control)(object)contactEmailAddress);
		}
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid)
		{
			SearchService.Service.ContactEmail = ((TextBox)(object)contactEmailAddress).Text;
			((SPPersistedObject)SearchService.Service).Update();
			if (SPContext.Current.IsPopUI)
			{
				ScriptManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__OKBUTTON__", "<script type=\"text/javascript\">\r\n                     var ret ='refreshpanel()';\r\n                     window.frameElement.commonModalDialogClose(1, ret);\r\n                     </script>", addScriptTags: false);
			}
			else
			{
				SPUtility.Redirect("/searchadministration.aspx?appid=" + SearchApplicationAdminPageBase.GetCurrentSearchApplicationId(((Page)(object)this).Request).ToString(), (SPRedirectFlags)65, HttpContext.Current);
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
			SPUtility.Redirect("/searchadministration.aspx?appid=" + SearchApplicationAdminPageBase.GetCurrentSearchApplicationId(((Page)(object)this).Request).ToString(), (SPRedirectFlags)65, HttpContext.Current);
		}
	}
}
