using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028A5 RID: 10405
	internal sealed class BrokerTransmissionObjectWorktableLoadBegin : SqlDenaliExtendedEvent
	{
		// Token: 0x170078C4 RID: 30916
		// (get) Token: 0x06018C00 RID: 101376 RVA: 0x0092B096 File Offset: 0x00929296
		// (set) Token: 0x06018C01 RID: 101377 RVA: 0x0092B09E File Offset: 0x0092929E
		public ulong AsbId { get; set; }

		// Token: 0x170078C5 RID: 30917
		// (get) Token: 0x06018C02 RID: 101378 RVA: 0x0092B0A7 File Offset: 0x009292A7
		// (set) Token: 0x06018C03 RID: 101379 RVA: 0x0092B0AF File Offset: 0x009292AF
		public uint DatabaseId { get; set; }

		// Token: 0x170078C6 RID: 30918
		// (get) Token: 0x06018C04 RID: 101380 RVA: 0x0092B0B8 File Offset: 0x009292B8
		// (set) Token: 0x06018C05 RID: 101381 RVA: 0x0092B0C0 File Offset: 0x009292C0
		public bool InitiatorFlag { get; set; }

		// Token: 0x170078C7 RID: 30919
		// (get) Token: 0x06018C06 RID: 101382 RVA: 0x0092B0C9 File Offset: 0x009292C9
		// (set) Token: 0x06018C07 RID: 101383 RVA: 0x0092B0D1 File Offset: 0x009292D1
		public ulong UniqueId { get; set; }

		// Token: 0x170078C8 RID: 30920
		// (get) Token: 0x06018C08 RID: 101384 RVA: 0x0092B0DA File Offset: 0x009292DA
		// (set) Token: 0x06018C09 RID: 101385 RVA: 0x0092B0E2 File Offset: 0x009292E2
		public Guid DialogId { get; set; }

		// Token: 0x170078C9 RID: 30921
		// (get) Token: 0x06018C0A RID: 101386 RVA: 0x0092B0EB File Offset: 0x009292EB
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_object_worktable_load_begin";
			}
		}

		// Token: 0x06018C0B RID: 101387 RVA: 0x0092B0F4 File Offset: 0x009292F4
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
