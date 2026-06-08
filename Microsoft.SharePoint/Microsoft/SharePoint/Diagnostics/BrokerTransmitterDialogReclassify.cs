using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B22 RID: 11042
	internal sealed class BrokerTransmitterDialogReclassify : SqlExtendedEvent
	{
		// Token: 0x1700868E RID: 34446
		// (get) Token: 0x0601A9D2 RID: 109010 RVA: 0x0094AED1 File Offset: 0x009490D1
		// (set) Token: 0x0601A9D3 RID: 109011 RVA: 0x0094AED9 File Offset: 0x009490D9
		public long SessionAddress { get; set; }

		// Token: 0x1700868F RID: 34447
		// (get) Token: 0x0601A9D4 RID: 109012 RVA: 0x0094AEE2 File Offset: 0x009490E2
		// (set) Token: 0x0601A9D5 RID: 109013 RVA: 0x0094AEEA File Offset: 0x009490EA
		public bool InitiatorFlag { get; set; }

		// Token: 0x17008690 RID: 34448
		// (get) Token: 0x0601A9D6 RID: 109014 RVA: 0x0094AEF3 File Offset: 0x009490F3
		// (set) Token: 0x0601A9D7 RID: 109015 RVA: 0x0094AEFB File Offset: 0x009490FB
		public ulong ServiceId { get; set; }

		// Token: 0x17008691 RID: 34449
		// (get) Token: 0x0601A9D8 RID: 109016 RVA: 0x0094AF04 File Offset: 0x00949104
		// (set) Token: 0x0601A9D9 RID: 109017 RVA: 0x0094AF0C File Offset: 0x0094910C
		public string ToServiceName { get; set; }

		// Token: 0x17008692 RID: 34450
		// (get) Token: 0x0601A9DA RID: 109018 RVA: 0x0094AF15 File Offset: 0x00949115
		// (set) Token: 0x0601A9DB RID: 109019 RVA: 0x0094AF1D File Offset: 0x0094911D
		public string ToBrokerInstance { get; set; }

		// Token: 0x17008693 RID: 34451
		// (get) Token: 0x0601A9DC RID: 109020 RVA: 0x0094AF26 File Offset: 0x00949126
		// (set) Token: 0x0601A9DD RID: 109021 RVA: 0x0094AF2E File Offset: 0x0094912E
		public Guid DialogId { get; set; }

		// Token: 0x17008694 RID: 34452
		// (get) Token: 0x0601A9DE RID: 109022 RVA: 0x0094AF37 File Offset: 0x00949137
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_dialog_reclassify";
			}
		}

		// Token: 0x0601A9DF RID: 109023 RVA: 0x0094AF40 File Offset: 0x00949140
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SessionAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ServiceId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ToServiceName = value;
				return;
			case 4:
				this.ToBrokerInstance = value;
				return;
			case 5:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
