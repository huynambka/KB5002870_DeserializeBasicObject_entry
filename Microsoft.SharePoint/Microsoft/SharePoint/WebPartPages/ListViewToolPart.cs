using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E72 RID: 11890
	internal class ListViewToolPart : BaseListViewToolPart
	{
		// Token: 0x1700954B RID: 38219
		// (get) Token: 0x0601CC75 RID: 117877 RVA: 0x009D34DA File Offset: 0x009D16DA
		private ListViewWebPart ListWebPart
		{
			get
			{
				if (this.listWebPart == null)
				{
					this.listWebPart = (ListViewWebPart)base.ParentToolPane.SelectedAspWebPart;
				}
				return this.listWebPart;
			}
		}

		// Token: 0x1700954C RID: 38220
		// (get) Token: 0x0601CC76 RID: 117878 RVA: 0x009D3500 File Offset: 0x009D1700
		public override Guid WebId
		{
			get
			{
				return this.ListWebPart.WebId;
			}
		}

		// Token: 0x1700954D RID: 38221
		// (get) Token: 0x0601CC77 RID: 117879 RVA: 0x009D350D File Offset: 0x009D170D
		public override string ListName
		{
			get
			{
				return this.ListWebPart.ListName;
			}
		}

		// Token: 0x1700954E RID: 38222
		// (get) Token: 0x0601CC78 RID: 117880 RVA: 0x009D351A File Offset: 0x009D171A
		// (set) Token: 0x0601CC79 RID: 117881 RVA: 0x009D3527 File Offset: 0x009D1727
		public override string ViewGuid
		{
			get
			{
				return this.ListWebPart.ViewGuid;
			}
			set
			{
				this.ListWebPart.ViewGuid = value;
			}
		}

		// Token: 0x1700954F RID: 38223
		// (get) Token: 0x0601CC7A RID: 117882 RVA: 0x009D3535 File Offset: 0x009D1735
		public override string ToolbarType
		{
			get
			{
				return this.ListWebPart.ToolbarType;
			}
		}

		// Token: 0x17009550 RID: 38224
		// (get) Token: 0x0601CC7B RID: 117883 RVA: 0x009D3542 File Offset: 0x009D1742
		public override SPList List
		{
			get
			{
				return this.ListWebPart.List;
			}
		}

		// Token: 0x17009551 RID: 38225
		// (set) Token: 0x0601CC7C RID: 117884 RVA: 0x009D354F File Offset: 0x009D174F
		public override uint Flags
		{
			set
			{
				((IListWebPart)this.ListWebPart).ViewFlags = (SPViewFlags)((ulong)value);
			}
		}

		// Token: 0x0601CC7D RID: 117885 RVA: 0x009D3560 File Offset: 0x009D1760
		public override void ReloadWebPartView()
		{
			this.ListWebPart.SchemaXml = null;
			int length = this.ListWebPart.SchemaXml.Length;
			((IListWebPart)this.ListWebPart).ViewId = int.Parse(this.ListWebPart.View.BaseViewID, CultureInfo.InvariantCulture);
		}

		// Token: 0x04017FDD RID: 98269
		private ListViewWebPart listWebPart;
	}
}
