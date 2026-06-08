using System;
using System.Web.UI;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200238B RID: 9099
	internal class SoapDataSourceView : HierarchicalDataSourceView
	{
		// Token: 0x0601648C RID: 91276 RVA: 0x008887B8 File Offset: 0x008869B8
		internal SoapDataSourceView(SoapDataSource owner, string viewPath)
		{
			this._owner = owner;
			this._viewPath = viewPath;
		}

		// Token: 0x0601648D RID: 91277 RVA: 0x008887CE File Offset: 0x008869CE
		public override IHierarchicalEnumerable Select()
		{
			return HierarchicalViewHelper.SelectInternal(this._owner.GetXmlDocument(), this._viewPath, this._owner.XPath);
		}

		// Token: 0x0601648E RID: 91278 RVA: 0x008887F1 File Offset: 0x008869F1
		public int Insert()
		{
			return this._owner.Insert();
		}

		// Token: 0x0601648F RID: 91279 RVA: 0x008887FE File Offset: 0x008869FE
		public int Update()
		{
			return this._owner.Update();
		}

		// Token: 0x06016490 RID: 91280 RVA: 0x0088880B File Offset: 0x00886A0B
		public int Delete()
		{
			return this._owner.Delete();
		}

		// Token: 0x0400E3E2 RID: 58338
		private SoapDataSource _owner;

		// Token: 0x0400E3E3 RID: 58339
		private string _viewPath;
	}
}
