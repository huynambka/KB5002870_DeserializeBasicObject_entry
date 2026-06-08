using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B0D RID: 11021
	internal sealed class BrokerTransmissionLazyflusherRemove : SqlExtendedEvent
	{
		// Token: 0x1700860E RID: 34318
		// (get) Token: 0x0601A8BD RID: 108733 RVA: 0x00949C11 File Offset: 0x00947E11
		// (set) Token: 0x0601A8BE RID: 108734 RVA: 0x00949C19 File Offset: 0x00947E19
		public ulong AsbId { get; set; }

		// Token: 0x1700860F RID: 34319
		// (get) Token: 0x0601A8BF RID: 108735 RVA: 0x00949C22 File Offset: 0x00947E22
		// (set) Token: 0x0601A8C0 RID: 108736 RVA: 0x00949C2A File Offset: 0x00947E2A
		public uint DatabaseId { get; set; }

		// Token: 0x17008610 RID: 34320
		// (get) Token: 0x0601A8C1 RID: 108737 RVA: 0x00949C33 File Offset: 0x00947E33
		// (set) Token: 0x0601A8C2 RID: 108738 RVA: 0x00949C3B File Offset: 0x00947E3B
		public bool InitiatorFlag { get; set; }

		// Token: 0x17008611 RID: 34321
		// (get) Token: 0x0601A8C3 RID: 108739 RVA: 0x00949C44 File Offset: 0x00947E44
		// (set) Token: 0x0601A8C4 RID: 108740 RVA: 0x00949C4C File Offset: 0x00947E4C
		public ulong UniqueId { get; set; }

		// Token: 0x17008612 RID: 34322
		// (get) Token: 0x0601A8C5 RID: 108741 RVA: 0x00949C55 File Offset: 0x00947E55
		// (set) Token: 0x0601A8C6 RID: 108742 RVA: 0x00949C5D File Offset: 0x00947E5D
		public Guid DialogId { get; set; }

		// Token: 0x17008613 RID: 34323
		// (get) Token: 0x0601A8C7 RID: 108743 RVA: 0x00949C66 File Offset: 0x00947E66
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_lazyflusher_remove";
			}
		}

		// Token: 0x0601A8C8 RID: 108744 RVA: 0x00949C70 File Offset: 0x00947E70
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.UniqueId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
