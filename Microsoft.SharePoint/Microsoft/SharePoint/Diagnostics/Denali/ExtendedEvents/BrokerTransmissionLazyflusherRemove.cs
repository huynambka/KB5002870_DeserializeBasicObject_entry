using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028A0 RID: 10400
	internal sealed class BrokerTransmissionLazyflusherRemove : SqlDenaliExtendedEvent
	{
		// Token: 0x170078A1 RID: 30881
		// (get) Token: 0x06018BB5 RID: 101301 RVA: 0x0092AB61 File Offset: 0x00928D61
		// (set) Token: 0x06018BB6 RID: 101302 RVA: 0x0092AB69 File Offset: 0x00928D69
		public ulong AsbId { get; set; }

		// Token: 0x170078A2 RID: 30882
		// (get) Token: 0x06018BB7 RID: 101303 RVA: 0x0092AB72 File Offset: 0x00928D72
		// (set) Token: 0x06018BB8 RID: 101304 RVA: 0x0092AB7A File Offset: 0x00928D7A
		public uint DatabaseId { get; set; }

		// Token: 0x170078A3 RID: 30883
		// (get) Token: 0x06018BB9 RID: 101305 RVA: 0x0092AB83 File Offset: 0x00928D83
		// (set) Token: 0x06018BBA RID: 101306 RVA: 0x0092AB8B File Offset: 0x00928D8B
		public bool InitiatorFlag { get; set; }

		// Token: 0x170078A4 RID: 30884
		// (get) Token: 0x06018BBB RID: 101307 RVA: 0x0092AB94 File Offset: 0x00928D94
		// (set) Token: 0x06018BBC RID: 101308 RVA: 0x0092AB9C File Offset: 0x00928D9C
		public ulong UniqueId { get; set; }

		// Token: 0x170078A5 RID: 30885
		// (get) Token: 0x06018BBD RID: 101309 RVA: 0x0092ABA5 File Offset: 0x00928DA5
		// (set) Token: 0x06018BBE RID: 101310 RVA: 0x0092ABAD File Offset: 0x00928DAD
		public Guid DialogId { get; set; }

		// Token: 0x170078A6 RID: 30886
		// (get) Token: 0x06018BBF RID: 101311 RVA: 0x0092ABB6 File Offset: 0x00928DB6
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_lazyflusher_remove";
			}
		}

		// Token: 0x06018BC0 RID: 101312 RVA: 0x0092ABC0 File Offset: 0x00928DC0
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
