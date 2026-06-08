using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003030 RID: 12336
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal class SPXmlHierarchicalDataSourceView : UpdateableHierarchicalView
	{
		// Token: 0x0601DE06 RID: 122374 RVA: 0x00A50EED File Offset: 0x00A4F0ED
		internal SPXmlHierarchicalDataSourceView(SPXmlDataSource owner, string viewPath)
		{
			this._owner = owner;
			this._viewPath = viewPath;
		}

		// Token: 0x0601DE07 RID: 122375 RVA: 0x00A50F03 File Offset: 0x00A4F103
		public override IHierarchicalEnumerable Select()
		{
			return HierarchicalViewHelper.SelectInternal(this._owner.GetXmlDocument(), this._viewPath, this._owner.XPath);
		}

		// Token: 0x0601DE08 RID: 122376 RVA: 0x00A50F26 File Offset: 0x00A4F126
		public override void Insert(IOrderedDictionary ide, XmlNamespaceManager manager)
		{
			this._owner.Insert(ide, manager);
			this.OnUpdateableHierarchicalViewChanged(EventArgs.Empty);
		}

		// Token: 0x0601DE09 RID: 122377 RVA: 0x00A50F40 File Offset: 0x00A4F140
		public override void Update(IOrderedDictionary ide, XmlNamespaceManager manager)
		{
			this._owner.Update(ide, manager);
			this.OnUpdateableHierarchicalViewChanged(EventArgs.Empty);
		}

		// Token: 0x0601DE0A RID: 122378 RVA: 0x00A50F5A File Offset: 0x00A4F15A
		public override void Delete(IOrderedDictionary ide, XmlNamespaceManager manager)
		{
			this._owner.Delete(ide, manager);
			this.OnUpdateableHierarchicalViewChanged(EventArgs.Empty);
		}

		// Token: 0x04019015 RID: 102421
		private SPXmlDataSource _owner;

		// Token: 0x04019016 RID: 102422
		private string _viewPath;
	}
}
