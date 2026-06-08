using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RoamingAppsLaunchPage : LayoutsPageBase
{
	private const string s_RoamingAppDecpricationURL = "http://community.office365.com/en-us/f/172/t/259931.aspx";

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		SPUtility.Redirect("http://community.office365.com/en-us/f/172/t/259931.aspx", (SPRedirectFlags)2, ((Control)(object)this).Context);
	}
}
