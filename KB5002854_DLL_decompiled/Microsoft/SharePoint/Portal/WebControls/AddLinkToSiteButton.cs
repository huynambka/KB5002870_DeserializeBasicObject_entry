using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.SiteDirectory;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AddLinkToSiteButton : SPLinkButton
{
	private string GetHrefString()
	{
		string result = "";
		string text = (((Control)this).DesignMode ? string.Empty : SPAlternateUrl.ContextUri.ToString());
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb != null)
		{
			SPList siteDirectoryList = SiteDirectoryUtil.GetSiteDirectoryList(contextWeb);
			if (siteDirectoryList != null)
			{
				string url = contextWeb.Url;
				string url2 = siteDirectoryList.RootFolder.Url;
				result = url + "/" + url2 + "/NewForm.aspx?Source=" + SPHttpUtility.UrlKeyValueEncode(text);
			}
		}
		return result;
	}

	protected override void OnInit(EventArgs e)
	{
		if (((SPLinkButton)this).InDesign)
		{
			((SPLinkButton)this).NavigateUrl = GetHrefString();
			((SPLinkButton)this).Text = StringResourceManager.GetString((LocStringId)3947);
		}
		((Control)this).OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!((SPLinkButton)this).InDesign && ((Control)(object)this).Visible)
		{
			((SPLinkButton)this).NavigateUrl = GetHrefString();
			((SPLinkButton)this).Text = StringResourceManager.GetString((LocStringId)3947);
		}
		((SPLinkButton)this).OnPreRender(e);
	}
}
