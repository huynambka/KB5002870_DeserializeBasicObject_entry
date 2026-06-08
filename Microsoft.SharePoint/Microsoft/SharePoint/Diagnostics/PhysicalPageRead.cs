using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BB5 RID: 11189
	internal sealed class PhysicalPageRead : SqlExtendedEvent
	{
		// Token: 0x170089AC RID: 35244
		// (get) Token: 0x0601B0A1 RID: 110753 RVA: 0x00952291 File Offset: 0x00950491
		// (set) Token: 0x0601B0A2 RID: 110754 RVA: 0x00952299 File Offset: 0x00950499
		public ushort FileId { get; set; }

		// Token: 0x170089AD RID: 35245
		// (get) Token: 0x0601B0A3 RID: 110755 RVA: 0x009522A2 File Offset: 0x009504A2
		// (set) Token: 0x0601B0A4 RID: 110756 RVA: 0x009522AA File Offset: 0x009504AA
		public uint PageId { get; set; }

		// Token: 0x170089AE RID: 35246
		// (get) Token: 0x0601B0A5 RID: 110757 RVA: 0x009522B3 File Offset: 0x009504B3
		public override string EventName
		{
			get
			{
				return "sqlserver.physical_page_read";
			}
		}

		// Token: 0x0601B0A6 RID: 110758 RVA: 0x009522BC File Offset: 0x009504BC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
