using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("WSS no longer supports redirecting (http get) to error.aspx page.  Use SPUtility.TransferToErrorPage instead.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ShowMessageToNonScriptableClients : Control, IDesignTimeHtmlProvider
{
	protected bool ShouldShow
	{
		get
		{
			object obj = ViewState["ShouldShow"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["ShouldShow"] = value;
		}
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return DesignTimeHtmlProviderHelper.HtmlToHideControl;
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (ShouldShow)
		{
			LocControlsHelper.RenderRedirectMetaTagForNonScriptableClient(output);
		}
	}
}
