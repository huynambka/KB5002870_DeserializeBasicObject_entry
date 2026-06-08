using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002999 RID: 10649
	internal sealed class LogBlockConsume : SqlDenaliExtendedEvent
	{
		// Token: 0x17007ED9 RID: 32473
		// (get) Token: 0x0601991E RID: 104734 RVA: 0x00939137 File Offset: 0x00937337
		// (set) Token: 0x0601991F RID: 104735 RVA: 0x0093913F File Offset: 0x0093733F
		public uint DatabaseId { get; set; }

		// Token: 0x17007EDA RID: 32474
		// (get) Token: 0x06019920 RID: 104736 RVA: 0x00939148 File Offset: 0x00937348
		// (set) Token: 0x06019921 RID: 104737 RVA: 0x00939150 File Offset: 0x00937350
		public ulong LogBlockId { get; set; }

		// Token: 0x17007EDB RID: 32475
		// (get) Token: 0x06019922 RID: 104738 RVA: 0x00939159 File Offset: 0x00937359
		// (set) Token: 0x06019923 RID: 104739 RVA: 0x00939161 File Offset: 0x00937361
		public ulong ConsumerId { get; set; }

		// Token: 0x17007EDC RID: 32476
		// (get) Token: 0x06019924 RID: 104740 RVA: 0x0093916A File Offset: 0x0093736A
		// (set) Token: 0x06019925 RID: 104741 RVA: 0x00939172 File Offset: 0x00937372
		public ushort LogBlockSize { get; set; }

		// Token: 0x17007EDD RID: 32477
		// (get) Token: 0x06019926 RID: 104742 RVA: 0x0093917B File Offset: 0x0093737B
		public override string EventName
		{
			get
			{
				return "sqlserver.log_block_consume";
			}
		}

		// Token: 0x06019927 RID: 104743 RVA: 0x00939184 File Offset: 0x00937384
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.LogBlockSize = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
