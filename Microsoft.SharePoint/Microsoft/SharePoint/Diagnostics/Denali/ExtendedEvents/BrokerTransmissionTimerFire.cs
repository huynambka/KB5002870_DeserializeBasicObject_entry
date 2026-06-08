using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028AA RID: 10410
	internal sealed class BrokerTransmissionTimerFire : SqlDenaliExtendedEvent
	{
		// Token: 0x170078E6 RID: 30950
		// (get) Token: 0x06018C49 RID: 101449 RVA: 0x0092B5A0 File Offset: 0x009297A0
		// (set) Token: 0x06018C4A RID: 101450 RVA: 0x0092B5A8 File Offset: 0x009297A8
		public ulong AsbId { get; set; }

		// Token: 0x170078E7 RID: 30951
		// (get) Token: 0x06018C4B RID: 101451 RVA: 0x0092B5B1 File Offset: 0x009297B1
		// (set) Token: 0x06018C4C RID: 101452 RVA: 0x0092B5B9 File Offset: 0x009297B9
		public uint DatabaseId { get; set; }

		// Token: 0x170078E8 RID: 30952
		// (get) Token: 0x06018C4D RID: 101453 RVA: 0x0092B5C2 File Offset: 0x009297C2
		// (set) Token: 0x06018C4E RID: 101454 RVA: 0x0092B5CA File Offset: 0x009297CA
		public bool InitiatorFlag { get; set; }

		// Token: 0x170078E9 RID: 30953
		// (get) Token: 0x06018C4F RID: 101455 RVA: 0x0092B5D3 File Offset: 0x009297D3
		// (set) Token: 0x06018C50 RID: 101456 RVA: 0x0092B5DB File Offset: 0x009297DB
		public ulong UniqueId { get; set; }

		// Token: 0x170078EA RID: 30954
		// (get) Token: 0x06018C51 RID: 101457 RVA: 0x0092B5E4 File Offset: 0x009297E4
		// (set) Token: 0x06018C52 RID: 101458 RVA: 0x0092B5EC File Offset: 0x009297EC
		public SqlserverBrokerTransmissionTimer Timer { get; set; }

		// Token: 0x170078EB RID: 30955
		// (get) Token: 0x06018C53 RID: 101459 RVA: 0x0092B5F5 File Offset: 0x009297F5
		// (set) Token: 0x06018C54 RID: 101460 RVA: 0x0092B5FD File Offset: 0x009297FD
		public Guid DialogId { get; set; }

		// Token: 0x170078EC RID: 30956
		// (get) Token: 0x06018C55 RID: 101461 RVA: 0x0092B606 File Offset: 0x00929806
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_timer_fire";
			}
		}

		// Token: 0x06018C56 RID: 101462 RVA: 0x0092B610 File Offset: 0x00929810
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
