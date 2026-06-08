using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B0E RID: 11022
	internal sealed class BrokerTransmissionLazyflusherSubmit : SqlExtendedEvent
	{
		// Token: 0x17008614 RID: 34324
		// (get) Token: 0x0601A8CA RID: 108746 RVA: 0x00949CF6 File Offset: 0x00947EF6
		// (set) Token: 0x0601A8CB RID: 108747 RVA: 0x00949CFE File Offset: 0x00947EFE
		public ulong AsbId { get; set; }

		// Token: 0x17008615 RID: 34325
		// (get) Token: 0x0601A8CC RID: 108748 RVA: 0x00949D07 File Offset: 0x00947F07
		// (set) Token: 0x0601A8CD RID: 108749 RVA: 0x00949D0F File Offset: 0x00947F0F
		public uint DatabaseId { get; set; }

		// Token: 0x17008616 RID: 34326
		// (get) Token: 0x0601A8CE RID: 108750 RVA: 0x00949D18 File Offset: 0x00947F18
		// (set) Token: 0x0601A8CF RID: 108751 RVA: 0x00949D20 File Offset: 0x00947F20
		public bool InitiatorFlag { get; set; }

		// Token: 0x17008617 RID: 34327
		// (get) Token: 0x0601A8D0 RID: 108752 RVA: 0x00949D29 File Offset: 0x00947F29
		// (set) Token: 0x0601A8D1 RID: 108753 RVA: 0x00949D31 File Offset: 0x00947F31
		public ulong UniqueId { get; set; }

		// Token: 0x17008618 RID: 34328
		// (get) Token: 0x0601A8D2 RID: 108754 RVA: 0x00949D3A File Offset: 0x00947F3A
		// (set) Token: 0x0601A8D3 RID: 108755 RVA: 0x00949D42 File Offset: 0x00947F42
		public Guid DialogId { get; set; }

		// Token: 0x17008619 RID: 34329
		// (get) Token: 0x0601A8D4 RID: 108756 RVA: 0x00949D4B File Offset: 0x00947F4B
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_lazyflusher_submit";
			}
		}

		// Token: 0x0601A8D5 RID: 108757 RVA: 0x00949D54 File Offset: 0x00947F54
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
