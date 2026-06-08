using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI.Design;
using System.Web.UI.Design.WebControls;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class SPSiteMapDataSourceDesigner : SiteMapDataSourceDesigner
{
	private SiteMapDataSource _siteMapDataSource;

	internal SiteMapDataSource SiteMapDataSource => _siteMapDataSource;

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override DesignerHierarchicalDataSourceView GetView(string viewPath)
	{
		return new SPSiteMapDesignerHierarchicalDataSourceView(this, viewPath);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override void Initialize(IComponent component)
	{
		base.Initialize(component);
		_siteMapDataSource = component as SiteMapDataSource;
		if (_siteMapDataSource == null)
		{
			throw new ArgumentException();
		}
	}
}
