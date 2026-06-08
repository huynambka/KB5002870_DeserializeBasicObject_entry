using System;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Spx.WebsiteCore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class ResetPublicSiteDialog : WebHostingDialogBase
{
	protected override string ResourcePrefix => "ResetPublicSiteDialog";

	protected void OnOKClick(object sender, EventArgs eargs)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			SPWeb web = SPContext.Current.Web;
			if (web.UserIsSiteAdmin)
			{
				SPLongOperation val = new SPLongOperation((Page)(object)this);
				try
				{
					val.Begin();
					try
					{
						PublicSite.ResetPublicSite(web);
						return;
					}
					finally
					{
						val.EndScript("window.frameElement.cancelPopUp();");
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			RedirectToAccessDeniedPage(web.Url);
		}
		else
		{
			WriteCloseDialogScript();
		}
	}

	private static void RedirectToAccessDeniedPage(string webUrl)
	{
		if (!string.IsNullOrEmpty(webUrl))
		{
			string text = webUrl + "/" + SPUtility.ContextLayoutsFolder + "/AccessDenied.aspx";
			SPUtility.Redirect(text, (SPRedirectFlags)1, HttpContext.Current);
		}
	}

	private void WriteCloseDialogScript()
	{
		((Page)(object)this).Response.Write("<script type='text/javascript'>window.frameElement.cancelPopUp();</script>");
		((Page)(object)this).Response.End();
	}
}
