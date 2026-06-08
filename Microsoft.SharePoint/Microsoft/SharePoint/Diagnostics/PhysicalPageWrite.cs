using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BB6 RID: 11190
	internal sealed class PhysicalPageWrite : SqlExtendedEvent
	{
		// Token: 0x170089AF RID: 35247
		// (get) Token: 0x0601B0A8 RID: 110760 RVA: 0x00952305 File Offset: 0x00950505
		// (set) Token: 0x0601B0A9 RID: 110761 RVA: 0x0095230D File Offset: 0x0095050D
		public ushort FileId { get; set; }

		// Token: 0x170089B0 RID: 35248
		// (get) Token: 0x0601B0AA RID: 110762 RVA: 0x00952316 File Offset: 0x00950516
		// (set) Token: 0x0601B0AB RID: 110763 RVA: 0x0095231E File Offset: 0x0095051E
		public uint PageId { get; set; }

		// Token: 0x170089B1 RID: 35249
		// (get) Token: 0x0601B0AC RID: 110764 RVA: 0x00952327 File Offset: 0x00950527
		public override string EventName
		{
			get
			{
				return "sqlserver.physical_page_write";
			}
		}

		// Token: 0x0601B0AD RID: 110765 RVA: 0x00952330 File Offset: 0x00950530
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
