using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B38 RID: 11064
	internal sealed class BrokerTransportConnectionReceiveIoComplete : SqlExtendedEvent
	{
		// Token: 0x170086FC RID: 34556
		// (get) Token: 0x0601AAC4 RID: 109252 RVA: 0x0094BE60 File Offset: 0x0094A060
		// (set) Token: 0x0601AAC5 RID: 109253 RVA: 0x0094BE68 File Offset: 0x0094A068
		public uint ReceivePostCount { get; set; }

		// Token: 0x170086FD RID: 34557
		// (get) Token: 0x0601AAC6 RID: 109254 RVA: 0x0094BE71 File Offset: 0x0094A071
		// (set) Token: 0x0601AAC7 RID: 109255 RVA: 0x0094BE79 File Offset: 0x0094A079
		public uint FillFactor { get; set; }

		// Token: 0x170086FE RID: 34558
		// (get) Token: 0x0601AAC8 RID: 109256 RVA: 0x0094BE82 File Offset: 0x0094A082
		// (set) Token: 0x0601AAC9 RID: 109257 RVA: 0x0094BE8A File Offset: 0x0094A08A
		public uint BytesReceived { get; set; }

		// Token: 0x170086FF RID: 34559
		// (get) Token: 0x0601AACA RID: 109258 RVA: 0x0094BE93 File Offset: 0x0094A093
		// (set) Token: 0x0601AACB RID: 109259 RVA: 0x0094BE9B File Offset: 0x0094A09B
		public long ControlBlockAddress { get; set; }

		// Token: 0x17008700 RID: 34560
		// (get) Token: 0x0601AACC RID: 109260 RVA: 0x0094BEA4 File Offset: 0x0094A0A4
		// (set) Token: 0x0601AACD RID: 109261 RVA: 0x0094BEAC File Offset: 0x0094A0AC
		public Guid ConnectionId { get; set; }

		// Token: 0x17008701 RID: 34561
		// (get) Token: 0x0601AACE RID: 109262 RVA: 0x0094BEB5 File Offset: 0x0094A0B5
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_receive_io_complete";
			}
		}

		// Token: 0x0601AACF RID: 109263 RVA: 0x0094BEBC File Offset: 0x0094A0BC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ReceivePostCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FillFactor = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.BytesReceived = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ControlBlockAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ConnectionId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
