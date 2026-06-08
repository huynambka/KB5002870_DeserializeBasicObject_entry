using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200221C RID: 8732
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ReturnToParentLink : ReturnLink
	{
		// Token: 0x170065E8 RID: 26088
		// (get) Token: 0x060156F0 RID: 87792 RVA: 0x0083E0C0 File Offset: 0x0083C2C0
		protected override string AtagCssClass
		{
			get
			{
				return "ms-core-suiteLink-a";
			}
		}

		// Token: 0x060156F1 RID: 87793 RVA: 0x0083E0C8 File Offset: 0x0083C2C8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void SetUrl()
		{
			this.m_url = null;
			SPSiteMapProvider spsiteMapProvider = (SPSiteMapProvider)SiteMap.Providers["SPSiteMapProvider"];
			SiteMapNode siteMapNode = spsiteMapProvider.FindSiteMapNode(HttpContext.Current);
			SiteMapNode parentNode = spsiteMapProvider.GetParentNode(siteMapNode);
			if (parentNode != null)
			{
				this.m_url = parentNode.Url;
				if (base.Text == null)
				{
					base.Text = parentNode.Title;
					return;
				}
			}
			else
			{
				this.m_url = "/";
				SiteMapNode siteMapNode2 = spsiteMapProvider.FindSiteMapNode("/");
				if (base.Text == null && siteMapNode2 != null)
				{
					base.Text = siteMapNode2.Title;
				}
			}
		}
	}
}
