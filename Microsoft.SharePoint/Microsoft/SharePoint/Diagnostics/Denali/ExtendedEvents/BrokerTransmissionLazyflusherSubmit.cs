using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028A1 RID: 10401
	internal sealed class BrokerTransmissionLazyflusherSubmit : SqlDenaliExtendedEvent
	{
		// Token: 0x170078A7 RID: 30887
		// (get) Token: 0x06018BC2 RID: 101314 RVA: 0x0092AC46 File Offset: 0x00928E46
		// (set) Token: 0x06018BC3 RID: 101315 RVA: 0x0092AC4E File Offset: 0x00928E4E
		public ulong AsbId { get; set; }

		// Token: 0x170078A8 RID: 30888
		// (get) Token: 0x06018BC4 RID: 101316 RVA: 0x0092AC57 File Offset: 0x00928E57
		// (set) Token: 0x06018BC5 RID: 101317 RVA: 0x0092AC5F File Offset: 0x00928E5F
		public uint DatabaseId { get; set; }

		// Token: 0x170078A9 RID: 30889
		// (get) Token: 0x06018BC6 RID: 101318 RVA: 0x0092AC68 File Offset: 0x00928E68
		// (set) Token: 0x06018BC7 RID: 101319 RVA: 0x0092AC70 File Offset: 0x00928E70
		public bool InitiatorFlag { get; set; }

		// Token: 0x170078AA RID: 30890
		// (get) Token: 0x06018BC8 RID: 101320 RVA: 0x0092AC79 File Offset: 0x00928E79
		// (set) Token: 0x06018BC9 RID: 101321 RVA: 0x0092AC81 File Offset: 0x00928E81
		public ulong UniqueId { get; set; }

		// Token: 0x170078AB RID: 30891
		// (get) Token: 0x06018BCA RID: 101322 RVA: 0x0092AC8A File Offset: 0x00928E8A
		// (set) Token: 0x06018BCB RID: 101323 RVA: 0x0092AC92 File Offset: 0x00928E92
		public Guid DialogId { get; set; }

		// Token: 0x170078AC RID: 30892
		// (get) Token: 0x06018BCC RID: 101324 RVA: 0x0092AC9B File Offset: 0x00928E9B
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_lazyflusher_submit";
			}
		}

		// Token: 0x06018BCD RID: 101325 RVA: 0x0092ACA4 File Offset: 0x00928EA4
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
