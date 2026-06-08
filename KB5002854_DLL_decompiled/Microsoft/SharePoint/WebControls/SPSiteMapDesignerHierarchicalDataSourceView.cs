using System.Web;
using System.Web.UI;
using System.Web.UI.Design;

namespace Microsoft.SharePoint.WebControls;

internal class SPSiteMapDesignerHierarchicalDataSourceView : DesignerHierarchicalDataSourceView
{
	private SPSiteMapDataSourceDesigner _owner;

	public SPSiteMapDesignerHierarchicalDataSourceView(SPSiteMapDataSourceDesigner owner, string viewPath)
		: base(owner, viewPath)
	{
		_owner = owner;
	}

	public override IHierarchicalEnumerable GetDesignTimeData(out bool isSampleData)
	{
		IHierarchicalEnumerable result = null;
		isSampleData = true;
		SiteMapNode siteMapNode = _owner.SiteMapDataSource.Provider.FindSiteMapNode(_owner.SiteMapDataSource.StartingNodeUrl);
		if (siteMapNode != null)
		{
			result = siteMapNode.ChildNodes;
			isSampleData = false;
		}
		return result;
	}
}
