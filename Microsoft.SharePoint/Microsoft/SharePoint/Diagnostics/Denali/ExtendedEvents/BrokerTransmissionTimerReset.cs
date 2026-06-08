using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028AB RID: 10411
	internal sealed class BrokerTransmissionTimerReset : SqlDenaliExtendedEvent
	{
		// Token: 0x170078ED RID: 30957
		// (get) Token: 0x06018C58 RID: 101464 RVA: 0x0092B6AC File Offset: 0x009298AC
		// (set) Token: 0x06018C59 RID: 101465 RVA: 0x0092B6B4 File Offset: 0x009298B4
		public ulong AsbId { get; set; }

		// Token: 0x170078EE RID: 30958
		// (get) Token: 0x06018C5A RID: 101466 RVA: 0x0092B6BD File Offset: 0x009298BD
		// (set) Token: 0x06018C5B RID: 101467 RVA: 0x0092B6C5 File Offset: 0x009298C5
		public uint DatabaseId { get; set; }

		// Token: 0x170078EF RID: 30959
		// (get) Token: 0x06018C5C RID: 101468 RVA: 0x0092B6CE File Offset: 0x009298CE
		// (set) Token: 0x06018C5D RID: 101469 RVA: 0x0092B6D6 File Offset: 0x009298D6
		public bool InitiatorFlag { get; set; }

		// Token: 0x170078F0 RID: 30960
		// (get) Token: 0x06018C5E RID: 101470 RVA: 0x0092B6DF File Offset: 0x009298DF
		// (set) Token: 0x06018C5F RID: 101471 RVA: 0x0092B6E7 File Offset: 0x009298E7
		public ulong UniqueId { get; set; }

		// Token: 0x170078F1 RID: 30961
		// (get) Token: 0x06018C60 RID: 101472 RVA: 0x0092B6F0 File Offset: 0x009298F0
		// (set) Token: 0x06018C61 RID: 101473 RVA: 0x0092B6F8 File Offset: 0x009298F8
		public SqlserverBrokerTransmissionTimer Timer { get; set; }

		// Token: 0x170078F2 RID: 30962
		// (get) Token: 0x06018C62 RID: 101474 RVA: 0x0092B701 File Offset: 0x00929901
		// (set) Token: 0x06018C63 RID: 101475 RVA: 0x0092B709 File Offset: 0x00929909
		public Guid DialogId { get; set; }

		// Token: 0x170078F3 RID: 30963
		// (get) Token: 0x06018C64 RID: 101476 RVA: 0x0092B712 File Offset: 0x00929912
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_timer_reset";
			}
		}

		// Token: 0x06018C65 RID: 101477 RVA: 0x0092B71C File Offset: 0x0092991C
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
				this.Timer = (SqlserverBrokerTransmissionTimer)Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
