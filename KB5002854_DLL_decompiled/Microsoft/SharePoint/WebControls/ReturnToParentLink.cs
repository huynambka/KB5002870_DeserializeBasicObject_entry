using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ReturnToParentLink : ReturnLink
{
	protected override string AtagCssClass => "ms-core-suiteLink-a";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void SetUrl()
	{
		m_url = null;
		SPSiteMapProvider sPSiteMapProvider = (SPSiteMapProvider)SiteMap.Providers["SPSiteMapProvider"];
		SiteMapNode node = sPSiteMapProvider.FindSiteMapNode(HttpContext.Current);
		SiteMapNode parentNode = sPSiteMapProvider.GetParentNode(node);
		if (parentNode != null)
		{
			m_url = parentNode.Url;
			if (base.Text == null)
			{
				base.Text = parentNode.Title;
			}
			return;
		}
		m_url = "/";
		SiteMapNode siteMapNode = sPSiteMapProvider.FindSiteMapNode("/");
		if (base.Text == null && siteMapNode != null)
		{
			base.Text = siteMapNode.Title;
		}
	}
}
