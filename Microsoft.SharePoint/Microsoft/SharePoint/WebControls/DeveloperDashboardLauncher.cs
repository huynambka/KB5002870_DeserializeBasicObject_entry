using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002284 RID: 8836
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DeveloperDashboardLauncher : ThemedClusteredHoverImage
	{
		// Token: 0x06015B58 RID: 88920 RVA: 0x008519F8 File Offset: 0x0084FBF8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			string serverRelativeUrl = contextWeb.ServerRelativeUrl;
			if (!serverRelativeUrl.Equals("/", StringComparison.OrdinalIgnoreCase))
			{
				this.m_WebRelativeUrl = SPEncode.ScriptEncode(serverRelativeUrl);
			}
			base.OnPreRender(e);
		}

		// Token: 0x06015B59 RID: 88921 RVA: 0x00851A3C File Offset: 0x0084FC3C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			SPDeveloperDashboardSettings developerDashboardSettings = SPWebService.ContentService.DeveloperDashboardSettings;
			SPDeveloperDashboardLevel displayLevel = developerDashboardSettings.DisplayLevel;
			bool flag;
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				flag = displayLevel == SPDeveloperDashboardLevel.OnDemand;
			}
			else
			{
				flag = displayLevel == SPDeveloperDashboardLevel.On || displayLevel == SPDeveloperDashboardLevel.OnDemand;
			}
			if (DeveloperDashboard.IsCurrentUserAlwaysOnUser(developerDashboardSettings) || (flag && DeveloperDashboard.IsVisibleToCurrentUser))
			{
				if (this.m_WebRelativeUrl != null)
				{
					string text = "window.g_ddHostBase = '" + this.m_WebRelativeUrl + "';";
					SPPageContentManager.RegisterStartupScript(this, typeof(DeveloperDashboardLauncher), "ddHostBase", text);
				}
				base.Render(output);
			}
		}

		// Token: 0x0400DFCD RID: 57293
		private string m_WebRelativeUrl;
	}
}
