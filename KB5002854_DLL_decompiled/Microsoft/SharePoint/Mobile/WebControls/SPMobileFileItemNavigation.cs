using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPMobileFileItemNavigation : SPMobileStripLink
{
	private SPFile m_file;

	public SPMobileFileItemNavigation(SPFile file)
	{
		m_file = file;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (m_file != null)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb == null)
			{
				ULS.SendTraceTag(603996u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileFileItemNavigation.OnLoad: {0} is null.", contextWeb);
			}
			string absoluteFileUrl = SPMobileUtility.GetAbsoluteFileUrl(m_file, contextWeb);
			if (!string.IsNullOrEmpty(absoluteFileUrl))
			{
				absoluteFileUrl = SPMobileUtility.AppendMobileQueryString(absoluteFileUrl, redirectToMobilePage: true);
				base.NavigateUrl = absoluteFileUrl;
			}
			if (!string.IsNullOrEmpty(m_file.Name))
			{
				Text = m_file.Name;
				ImageUrl = SPMobileUtility.GetMobileIconUrl(Text);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		string currentUrl = SPMobileUtility.GetCurrentUrl();
		base.NavigateUrl = SPMobileUtility.AppendSourceQueryString(base.NavigateUrl, currentUrl);
	}
}
