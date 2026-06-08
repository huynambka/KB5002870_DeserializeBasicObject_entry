using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200225A RID: 8794
	[ToolboxData("<{0}:SPTitleBreadcrumb runat=\"server\" />")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPTitleBreadcrumb : SiteMapPath
	{
		// Token: 0x17006639 RID: 26169
		// (get) Token: 0x0601586F RID: 88175 RVA: 0x008440E5 File Offset: 0x008422E5
		// (set) Token: 0x06015870 RID: 88176 RVA: 0x008440ED File Offset: 0x008422ED
		public int DefaultParentLevelsDisplayed
		{
			get
			{
				return this.m_defaultParentLevelsDisplayed;
			}
			set
			{
				this.m_defaultParentLevelsDisplayed = value;
			}
		}

		// Token: 0x1700663A RID: 26170
		// (get) Token: 0x06015871 RID: 88177 RVA: 0x008440F6 File Offset: 0x008422F6
		// (set) Token: 0x06015872 RID: 88178 RVA: 0x008440FE File Offset: 0x008422FE
		public int ParentLevelsDisplayedInFolder
		{
			get
			{
				return this.m_parentLevelsDisplayedInFolder;
			}
			set
			{
				this.m_parentLevelsDisplayedInFolder = value;
			}
		}

		// Token: 0x1700663B RID: 26171
		// (get) Token: 0x06015873 RID: 88179 RVA: 0x00844107 File Offset: 0x00842307
		// (set) Token: 0x06015874 RID: 88180 RVA: 0x0084410F File Offset: 0x0084230F
		public bool WelcomePageUsesWebTitle
		{
			get
			{
				return this.m_welcomePageUsesWebTitle;
			}
			set
			{
				this.m_welcomePageUsesWebTitle = value;
			}
		}

		// Token: 0x1700663C RID: 26172
		// (get) Token: 0x06015875 RID: 88181 RVA: 0x00844118 File Offset: 0x00842318
		// (set) Token: 0x06015876 RID: 88182 RVA: 0x00844120 File Offset: 0x00842320
		public string CentralAdminSiteMapProvider
		{
			get
			{
				return this.m_centralAdminSiteMapProvider;
			}
			set
			{
				this.m_centralAdminSiteMapProvider = value;
			}
		}

		// Token: 0x1700663D RID: 26173
		// (get) Token: 0x06015877 RID: 88183 RVA: 0x00844129 File Offset: 0x00842329
		// (set) Token: 0x06015878 RID: 88184 RVA: 0x0084414A File Offset: 0x0084234A
		public override bool RenderCurrentNodeAsLink
		{
			get
			{
				if (this.m_renderCurrentNodeAsLink != null)
				{
					return this.m_renderCurrentNodeAsLink.Value;
				}
				return base.RenderCurrentNodeAsLink;
			}
			set
			{
				this.m_renderCurrentNodeAsLink = new bool?(value);
			}
		}

		// Token: 0x06015879 RID: 88185 RVA: 0x00844158 File Offset: 0x00842358
		protected override void OnLoad(EventArgs e)
		{
			this.ParentLevelsDisplayed = this.m_defaultParentLevelsDisplayed;
			if (SPContext.IsListViewOrListFormPageApproximately)
			{
				SPContext spcontext = (SPContext.Current.HasRemoteContext ? SPContext.Current.GetRemoteContext() : SPContext.Current);
				if (spcontext.RootFolderUrl != spcontext.List.RootFolderUrl)
				{
					this.ParentLevelsDisplayed = this.m_parentLevelsDisplayedInFolder;
				}
				else
				{
					this.ParentLevelsDisplayed = this.m_defaultParentLevelsDisplayed;
				}
			}
			else
			{
				if (this.m_renderCurrentNodeAsLink == null)
				{
					this.RenderCurrentNodeAsLink = false;
				}
				if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.WebTemplateId == 3 && !string.IsNullOrEmpty(this.m_centralAdminSiteMapProvider))
				{
					this.SiteMapProvider = this.CentralAdminSiteMapProvider;
				}
			}
			base.OnLoad(e);
		}

		// Token: 0x0601587A RID: 88186 RVA: 0x00844223 File Offset: 0x00842423
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
		}

		// Token: 0x0601587B RID: 88187 RVA: 0x0084422C File Offset: 0x0084242C
		protected override void Render(HtmlTextWriter writer)
		{
			using (new SPMonitoredScope("SPTitleBreadcrumb Control Render", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				if (this.m_welcomePageUsesWebTitle && SPContext.Current != null && SPContext.Current.IsWebWelcomePage)
				{
					writer.Write(SPHttpUtility.HtmlEncode(SPContext.Current.Web.Title));
				}
				else
				{
					base.Render(writer);
				}
			}
		}

		// Token: 0x0400DEAB RID: 57003
		private int m_defaultParentLevelsDisplayed;

		// Token: 0x0400DEAC RID: 57004
		private int m_parentLevelsDisplayedInFolder = 1;

		// Token: 0x0400DEAD RID: 57005
		private bool m_welcomePageUsesWebTitle = true;

		// Token: 0x0400DEAE RID: 57006
		private string m_centralAdminSiteMapProvider = "";

		// Token: 0x0400DEAF RID: 57007
		private bool? m_renderCurrentNodeAsLink = null;
	}
}
