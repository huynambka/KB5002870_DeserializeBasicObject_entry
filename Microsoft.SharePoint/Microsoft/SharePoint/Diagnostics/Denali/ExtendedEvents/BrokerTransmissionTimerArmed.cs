using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028A9 RID: 10409
	internal sealed class BrokerTransmissionTimerArmed : SqlDenaliExtendedEvent
	{
		// Token: 0x170078DF RID: 30943
		// (get) Token: 0x06018C3A RID: 101434 RVA: 0x0092B496 File Offset: 0x00929696
		// (set) Token: 0x06018C3B RID: 101435 RVA: 0x0092B49E File Offset: 0x0092969E
		public ulong AsbId { get; set; }

		// Token: 0x170078E0 RID: 30944
		// (get) Token: 0x06018C3C RID: 101436 RVA: 0x0092B4A7 File Offset: 0x009296A7
		// (set) Token: 0x06018C3D RID: 101437 RVA: 0x0092B4AF File Offset: 0x009296AF
		public uint DatabaseId { get; set; }

		// Token: 0x170078E1 RID: 30945
		// (get) Token: 0x06018C3E RID: 101438 RVA: 0x0092B4B8 File Offset: 0x009296B8
		// (set) Token: 0x06018C3F RID: 101439 RVA: 0x0092B4C0 File Offset: 0x009296C0
		public bool InitiatorFlag { get; set; }

		// Token: 0x170078E2 RID: 30946
		// (get) Token: 0x06018C40 RID: 101440 RVA: 0x0092B4C9 File Offset: 0x009296C9
		// (set) Token: 0x06018C41 RID: 101441 RVA: 0x0092B4D1 File Offset: 0x009296D1
		public ulong UniqueId { get; set; }

		// Token: 0x170078E3 RID: 30947
		// (get) Token: 0x06018C42 RID: 101442 RVA: 0x0092B4DA File Offset: 0x009296DA
		// (set) Token: 0x06018C43 RID: 101443 RVA: 0x0092B4E2 File Offset: 0x009296E2
		public SqlserverBrokerTransmissionTimer Timer { get; set; }

		// Token: 0x170078E4 RID: 30948
		// (get) Token: 0x06018C44 RID: 101444 RVA: 0x0092B4EB File Offset: 0x009296EB
		// (set) Token: 0x06018C45 RID: 101445 RVA: 0x0092B4F3 File Offset: 0x009296F3
		public Guid DialogId { get; set; }

		// Token: 0x170078E5 RID: 30949
		// (get) Token: 0x06018C46 RID: 101446 RVA: 0x0092B4FC File Offset: 0x009296FC
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_timer_armed";
			}
		}

		// Token: 0x06018C47 RID: 101447 RVA: 0x0092B504 File Offset: 0x00929704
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
