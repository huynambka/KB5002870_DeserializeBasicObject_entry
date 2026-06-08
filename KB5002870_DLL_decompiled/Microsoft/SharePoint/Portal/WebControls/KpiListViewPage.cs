using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class KpiListViewPage : WebPartPage
{
	protected KPIListWebPart kpiListWebPartControl;

	protected Label editmsgLabel;

	private bool showerr;

	private string redirectUrl;

	protected override void OnLoad(EventArgs e)
	{
		kpiListWebPartControl.ListURL = SPAlternateUrl.ContextUri.AbsolutePath;
		((WebPart)(object)kpiListWebPartControl).TitleUrl = "";
		((Ribbon)(object)SPRibbon.GetCurrent(((Control)(object)this).Page))?.TrimById("Ribbon.ListContextualGroup");
		if (ShouldNavigateAway())
		{
			NavigateAway();
		}
		if (showerr)
		{
			editmsgLabel.CssClass = "ms-editmsgLabelShow";
		}
		else
		{
			editmsgLabel.CssClass = "ms-editmsgLabelHidden";
		}
	}

	private bool ShouldNavigateAway()
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		bool flag = false;
		bool flag2 = false;
		string[] allKeys = ((Control)(object)this).Page.Request.QueryString.AllKeys;
		foreach (string text in allKeys)
		{
			if (text == "Source")
			{
				flag = true;
			}
			if (text == "PageView")
			{
				flag2 = true;
			}
		}
		empty = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "Source");
		empty2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "PageView");
		if (flag && string.IsNullOrEmpty(empty))
		{
			return true;
		}
		if (flag2 && empty2 == "Shared")
		{
			showerr = true;
			return true;
		}
		return false;
	}

	private void NavigateAway()
	{
		redirectUrl = SPContext.Current.List.DefaultViewUrl;
		SPUtility.Redirect(redirectUrl, (SPRedirectFlags)0, ((Control)(object)this).Context);
	}
}
