using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DeveloperDashboardLauncher : ThemedClusteredHoverImage
{
	private string m_WebRelativeUrl;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		string serverRelativeUrl = contextWeb.ServerRelativeUrl;
		if (!serverRelativeUrl.Equals("/", StringComparison.OrdinalIgnoreCase))
		{
			m_WebRelativeUrl = SPEncode.ScriptEncode(serverRelativeUrl);
		}
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		SPDeveloperDashboardSettings developerDashboardSettings = SPWebService.ContentService.DeveloperDashboardSettings;
		SPDeveloperDashboardLevel displayLevel = developerDashboardSettings.DisplayLevel;
		bool flag = ((SPUtility.ContextCompatibilityLevel >= 15) ? (displayLevel == SPDeveloperDashboardLevel.On || displayLevel == SPDeveloperDashboardLevel.OnDemand) : (displayLevel == SPDeveloperDashboardLevel.OnDemand));
		if (DeveloperDashboard.IsCurrentUserAlwaysOnUser(developerDashboardSettings) || (flag && DeveloperDashboard.IsVisibleToCurrentUser))
		{
			if (m_WebRelativeUrl != null)
			{
				string script = "window.g_ddHostBase = '" + m_WebRelativeUrl + "';";
				SPPageContentManager.RegisterStartupScript(this, typeof(DeveloperDashboardLauncher), "ddHostBase", script);
			}
			base.Render(output);
		}
	}
}
