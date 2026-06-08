using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPMobileFileItemNavigation : SPMobileLink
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
				ULS.SendTraceTag(1684961840u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileFileItemNavigation.OnLoad: {0} is null.", contextWeb);
			}
			string text = SPMobileUtility.GetAbsoluteFileUrl(m_file, contextWeb);
			if (!string.IsNullOrEmpty(text))
			{
				text = SPMobileUtility.AppendMobileQueryString(text, redirectToMobilePage: true);
			}
			base.Text = m_file.Name;
			base.NavigateUrl = text;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		string currentUrl = SPMobileUtility.GetCurrentUrl();
		int currentPage = base.Form.CurrentPage;
		base.NavigateUrl = SPMobileUtility.AppendSourceQueryString(base.NavigateUrl, currentUrl, currentPage);
	}
}
