using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200302F RID: 12335
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal class XmlUrlHierarchicalDataSourceView : UpdateableHierarchicalView
	{
		// Token: 0x0601DE01 RID: 122369 RVA: 0x00A50E5B File Offset: 0x00A4F05B
		internal XmlUrlHierarchicalDataSourceView(XmlUrlDataSource owner, string viewPath)
		{
			this._owner = owner;
			this._viewPath = viewPath;
		}

		// Token: 0x0601DE02 RID: 122370 RVA: 0x00A50E71 File Offset: 0x00A4F071
		public override IHierarchicalEnumerable Select()
		{
			this._owner.SetForSelect();
			return HierarchicalViewHelper.SelectInternal(this._owner.GetXmlDocument(), this._viewPath, this._owner.XPath);
		}

		// Token: 0x0601DE03 RID: 122371 RVA: 0x00A50E9F File Offset: 0x00A4F09F
		public override void Insert(IOrderedDictionary ide, XmlNamespaceManager manager)
		{
			this._owner.Insert(ide, manager);
			this.OnUpdateableHierarchicalViewChanged(EventArgs.Empty);
		}

		// Token: 0x0601DE04 RID: 122372 RVA: 0x00A50EB9 File Offset: 0x00A4F0B9
		public override void Update(IOrderedDictionary ide, XmlNamespaceManager manager)
		{
			this._owner.Update(ide, manager);
			this.OnUpdateableHierarchicalViewChanged(EventArgs.Empty);
		}

		// Token: 0x0601DE05 RID: 122373 RVA: 0x00A50ED3 File Offset: 0x00A4F0D3
		public override void Delete(IOrderedDictionary ide, XmlNamespaceManager manager)
		{
			this._owner.Delete(ide, manager);
			this.OnUpdateableHierarchicalViewChanged(EventArgs.Empty);
		}

		// Token: 0x04019013 RID: 102419
		private XmlUrlDataSource _owner;

		// Token: 0x04019014 RID: 102420
		private string _viewPath;
	}
}
