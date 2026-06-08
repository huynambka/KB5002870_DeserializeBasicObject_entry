using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B9E RID: 11166
	internal sealed class LeafPageDisfavored : SqlExtendedEvent
	{
		// Token: 0x170088FC RID: 35068
		// (get) Token: 0x0601AF2A RID: 110378 RVA: 0x009508B1 File Offset: 0x0094EAB1
		// (set) Token: 0x0601AF2B RID: 110379 RVA: 0x009508B9 File Offset: 0x0094EAB9
		public ushort DatabaseId { get; set; }

		// Token: 0x170088FD RID: 35069
		// (get) Token: 0x0601AF2C RID: 110380 RVA: 0x009508C2 File Offset: 0x0094EAC2
		// (set) Token: 0x0601AF2D RID: 110381 RVA: 0x009508CA File Offset: 0x0094EACA
		public ushort FileId { get; set; }

		// Token: 0x170088FE RID: 35070
		// (get) Token: 0x0601AF2E RID: 110382 RVA: 0x009508D3 File Offset: 0x0094EAD3
		// (set) Token: 0x0601AF2F RID: 110383 RVA: 0x009508DB File Offset: 0x0094EADB
		public uint PageId { get; set; }

		// Token: 0x170088FF RID: 35071
		// (get) Token: 0x0601AF30 RID: 110384 RVA: 0x009508E4 File Offset: 0x0094EAE4
		public override string EventName
		{
			get
			{
				return "sqlserver.leaf_page_disfavored";
			}
		}

		// Token: 0x0601AF31 RID: 110385 RVA: 0x009508EC File Offset: 0x0094EAEC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
