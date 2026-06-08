using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI.Design;
using System.Web.UI.Design.WebControls;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023D8 RID: 9176
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class SPSiteMapDataSourceDesigner : SiteMapDataSourceDesigner
	{
		// Token: 0x17006C14 RID: 27668
		// (get) Token: 0x060168B3 RID: 92339 RVA: 0x0089F992 File Offset: 0x0089DB92
		internal SiteMapDataSource SiteMapDataSource
		{
			get
			{
				return this._siteMapDataSource;
			}
		}

		// Token: 0x060168B4 RID: 92340 RVA: 0x0089F99A File Offset: 0x0089DB9A
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public override DesignerHierarchicalDataSourceView GetView(string viewPath)
		{
			return new SPSiteMapDesignerHierarchicalDataSourceView(this, viewPath);
		}

		// Token: 0x060168B5 RID: 92341 RVA: 0x0089F9A3 File Offset: 0x0089DBA3
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this._siteMapDataSource = component as SiteMapDataSource;
			if (this._siteMapDataSource == null)
			{
				throw new ArgumentException();
			}
		}

		// Token: 0x0400E69F RID: 59039
		private SiteMapDataSource _siteMapDataSource;
	}
}
