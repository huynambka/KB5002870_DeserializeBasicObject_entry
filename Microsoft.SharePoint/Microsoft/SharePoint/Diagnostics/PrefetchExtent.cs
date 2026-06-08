using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BB9 RID: 11193
	internal sealed class PrefetchExtent : SqlExtendedEvent
	{
		// Token: 0x170089B8 RID: 35256
		// (get) Token: 0x0601B0BD RID: 110781 RVA: 0x00952461 File Offset: 0x00950661
		// (set) Token: 0x0601B0BE RID: 110782 RVA: 0x00952469 File Offset: 0x00950669
		public ushort DatabaseId { get; set; }

		// Token: 0x170089B9 RID: 35257
		// (get) Token: 0x0601B0BF RID: 110783 RVA: 0x00952472 File Offset: 0x00950672
		// (set) Token: 0x0601B0C0 RID: 110784 RVA: 0x0095247A File Offset: 0x0095067A
		public ushort FileId { get; set; }

		// Token: 0x170089BA RID: 35258
		// (get) Token: 0x0601B0C1 RID: 110785 RVA: 0x00952483 File Offset: 0x00950683
		// (set) Token: 0x0601B0C2 RID: 110786 RVA: 0x0095248B File Offset: 0x0095068B
		public uint ExtentId { get; set; }

		// Token: 0x170089BB RID: 35259
		// (get) Token: 0x0601B0C3 RID: 110787 RVA: 0x00952494 File Offset: 0x00950694
		public override string EventName
		{
			get
			{
				return "sqlserver.prefetch_extent";
			}
		}

		// Token: 0x0601B0C4 RID: 110788 RVA: 0x0095249C File Offset: 0x0095069C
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
				this.ExtentId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
