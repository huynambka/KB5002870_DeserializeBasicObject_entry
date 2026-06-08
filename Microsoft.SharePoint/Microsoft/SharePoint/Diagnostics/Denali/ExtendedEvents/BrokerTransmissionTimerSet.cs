using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028AC RID: 10412
	internal sealed class BrokerTransmissionTimerSet : SqlDenaliExtendedEvent
	{
		// Token: 0x170078F4 RID: 30964
		// (get) Token: 0x06018C67 RID: 101479 RVA: 0x0092B7B8 File Offset: 0x009299B8
		// (set) Token: 0x06018C68 RID: 101480 RVA: 0x0092B7C0 File Offset: 0x009299C0
		public ulong AsbId { get; set; }

		// Token: 0x170078F5 RID: 30965
		// (get) Token: 0x06018C69 RID: 101481 RVA: 0x0092B7C9 File Offset: 0x009299C9
		// (set) Token: 0x06018C6A RID: 101482 RVA: 0x0092B7D1 File Offset: 0x009299D1
		public uint DatabaseId { get; set; }

		// Token: 0x170078F6 RID: 30966
		// (get) Token: 0x06018C6B RID: 101483 RVA: 0x0092B7DA File Offset: 0x009299DA
		// (set) Token: 0x06018C6C RID: 101484 RVA: 0x0092B7E2 File Offset: 0x009299E2
		public bool InitiatorFlag { get; set; }

		// Token: 0x170078F7 RID: 30967
		// (get) Token: 0x06018C6D RID: 101485 RVA: 0x0092B7EB File Offset: 0x009299EB
		// (set) Token: 0x06018C6E RID: 101486 RVA: 0x0092B7F3 File Offset: 0x009299F3
		public ulong UniqueId { get; set; }

		// Token: 0x170078F8 RID: 30968
		// (get) Token: 0x06018C6F RID: 101487 RVA: 0x0092B7FC File Offset: 0x009299FC
		// (set) Token: 0x06018C70 RID: 101488 RVA: 0x0092B804 File Offset: 0x00929A04
		public SqlserverBrokerTransmissionTimer Timer { get; set; }

		// Token: 0x170078F9 RID: 30969
		// (get) Token: 0x06018C71 RID: 101489 RVA: 0x0092B80D File Offset: 0x00929A0D
		// (set) Token: 0x06018C72 RID: 101490 RVA: 0x0092B815 File Offset: 0x00929A15
		public uint Expires { get; set; }

		// Token: 0x170078FA RID: 30970
		// (get) Token: 0x06018C73 RID: 101491 RVA: 0x0092B81E File Offset: 0x00929A1E
		// (set) Token: 0x06018C74 RID: 101492 RVA: 0x0092B826 File Offset: 0x00929A26
		public Guid DialogId { get; set; }

		// Token: 0x170078FB RID: 30971
		// (get) Token: 0x06018C75 RID: 101493 RVA: 0x0092B82F File Offset: 0x00929A2F
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_timer_set";
			}
		}

		// Token: 0x06018C76 RID: 101494 RVA: 0x0092B838 File Offset: 0x00929A38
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
				this.Expires = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
