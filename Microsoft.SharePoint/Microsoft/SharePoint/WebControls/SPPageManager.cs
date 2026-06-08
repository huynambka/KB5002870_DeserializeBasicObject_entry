using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022F0 RID: 8944
	[ParseChildren(ChildrenAsProperties = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPPageManager : WebControl
	{
		// Token: 0x06015F4D RID: 89933 RVA: 0x0086688B File Offset: 0x00864A8B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Items[typeof(SPPageManager)] = this;
		}

		// Token: 0x06015F4E RID: 89934 RVA: 0x008668AF File Offset: 0x00864AAF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Visible)
			{
				ScriptLink.RegisterOnDemand(this.Page, "SP.Ribbon.js", false);
			}
		}

		// Token: 0x06015F4F RID: 89935 RVA: 0x008668D1 File Offset: 0x00864AD1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderBeginTag(HtmlTextWriter writer)
		{
		}

		// Token: 0x06015F50 RID: 89936 RVA: 0x008668D3 File Offset: 0x00864AD3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderEndTag(HtmlTextWriter writer)
		{
		}

		// Token: 0x06015F51 RID: 89937 RVA: 0x008668D5 File Offset: 0x00864AD5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static SPPageManager GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return page.Items[typeof(SPPageManager)] as SPPageManager;
		}

		// Token: 0x06015F52 RID: 89938 RVA: 0x008668F8 File Offset: 0x00864AF8
		public static bool BrowserAlertsEnabled()
		{
			SPSite site = SPContext.Current.Site;
			SPWebApplication webApplication = site.WebApplication;
			return webApplication != null && webApplication.AlertsEnabled && webApplication.IsEmailServerSet;
		}
	}
}
