using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PortalHierarchicalDataSourceView : HierarchicalDataSourceView
{
	private PortalSiteMapDataSource owner;

	private SiteMapHierarchicalDataSourceView inner;

	public PortalHierarchicalDataSourceView(PortalSiteMapDataSource owner, SiteMapHierarchicalDataSourceView inner)
	{
		this.owner = owner;
		this.inner = inner;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override IHierarchicalEnumerable Select()
	{
		return new PortalHierarchicalEnumerable(owner, null, inner.Select());
	}
}
