using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023D9 RID: 9177
	internal class SPSiteMapDesignerHierarchicalDataSourceView : DesignerHierarchicalDataSourceView
	{
		// Token: 0x060168B7 RID: 92343 RVA: 0x0089F9CE File Offset: 0x0089DBCE
		public SPSiteMapDesignerHierarchicalDataSourceView(SPSiteMapDataSourceDesigner owner, string viewPath)
			: base(owner, viewPath)
		{
			this._owner = owner;
		}

		// Token: 0x060168B8 RID: 92344 RVA: 0x0089F9E0 File Offset: 0x0089DBE0
		public override IHierarchicalEnumerable GetDesignTimeData(out bool isSampleData)
		{
			IHierarchicalEnumerable hierarchicalEnumerable = null;
			isSampleData = true;
			SiteMapNode siteMapNode = this._owner.SiteMapDataSource.Provider.FindSiteMapNode(this._owner.SiteMapDataSource.StartingNodeUrl);
			if (siteMapNode != null)
			{
				hierarchicalEnumerable = siteMapNode.ChildNodes;
				isSampleData = false;
			}
			return hierarchicalEnumerable;
		}

		// Token: 0x0400E6A0 RID: 59040
		private SPSiteMapDataSourceDesigner _owner;
	}
}
