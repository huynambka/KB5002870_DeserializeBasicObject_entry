using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200286F RID: 10351
	internal sealed class AllocationRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x1700774D RID: 30541
		// (get) Token: 0x060188DC RID: 100572 RVA: 0x00927B65 File Offset: 0x00925D65
		// (set) Token: 0x060188DD RID: 100573 RVA: 0x00927B6D File Offset: 0x00925D6D
		public uint Id { get; set; }

		// Token: 0x1700774E RID: 30542
		// (get) Token: 0x060188DE RID: 100574 RVA: 0x00927B76 File Offset: 0x00925D76
		// (set) Token: 0x060188DF RID: 100575 RVA: 0x00927B7E File Offset: 0x00925D7E
		public ulong Timestamp { get; set; }

		// Token: 0x1700774F RID: 30543
		// (get) Token: 0x060188E0 RID: 100576 RVA: 0x00927B87 File Offset: 0x00925D87
		// (set) Token: 0x060188E1 RID: 100577 RVA: 0x00927B8F File Offset: 0x00925D8F
		public byte Event { get; set; }

		// Token: 0x17007750 RID: 30544
		// (get) Token: 0x060188E2 RID: 100578 RVA: 0x00927B98 File Offset: 0x00925D98
		// (set) Token: 0x060188E3 RID: 100579 RVA: 0x00927BA0 File Offset: 0x00925DA0
		public short SessionId { get; set; }

		// Token: 0x17007751 RID: 30545
		// (get) Token: 0x060188E4 RID: 100580 RVA: 0x00927BA9 File Offset: 0x00925DA9
		// (set) Token: 0x060188E5 RID: 100581 RVA: 0x00927BB1 File Offset: 0x00925DB1
		public byte EcId { get; set; }

		// Token: 0x17007752 RID: 30546
		// (get) Token: 0x060188E6 RID: 100582 RVA: 0x00927BBA File Offset: 0x00925DBA
		// (set) Token: 0x060188E7 RID: 100583 RVA: 0x00927BC2 File Offset: 0x00925DC2
		public short FileId { get; set; }

		// Token: 0x17007753 RID: 30547
		// (get) Token: 0x060188E8 RID: 100584 RVA: 0x00927BCB File Offset: 0x00925DCB
		// (set) Token: 0x060188E9 RID: 100585 RVA: 0x00927BD3 File Offset: 0x00925DD3
		public int PageId { get; set; }

		// Token: 0x17007754 RID: 30548
		// (get) Token: 0x060188EA RID: 100586 RVA: 0x00927BDC File Offset: 0x00925DDC
		// (set) Token: 0x060188EB RID: 100587 RVA: 0x00927BE4 File Offset: 0x00925DE4
		public int AuIdLong { get; set; }

		// Token: 0x17007755 RID: 30549
		// (get) Token: 0x060188EC RID: 100588 RVA: 0x00927BED File Offset: 0x00925DED
		// (set) Token: 0x060188ED RID: 100589 RVA: 0x00927BF5 File Offset: 0x00925DF5
		public short AuIdShort { get; set; }

		// Token: 0x17007756 RID: 30550
		// (get) Token: 0x060188EE RID: 100590 RVA: 0x00927BFE File Offset: 0x00925DFE
		// (set) Token: 0x060188EF RID: 100591 RVA: 0x00927C06 File Offset: 0x00925E06
		public ulong LsWsId { get; set; }

		// Token: 0x17007757 RID: 30551
		// (get) Token: 0x060188F0 RID: 100592 RVA: 0x00927C0F File Offset: 0x00925E0F
		// (set) Token: 0x060188F1 RID: 100593 RVA: 0x00927C17 File Offset: 0x00925E17
		public uint LsSubId { get; set; }

		// Token: 0x17007758 RID: 30552
		// (get) Token: 0x060188F2 RID: 100594 RVA: 0x00927C20 File Offset: 0x00925E20
		// (set) Token: 0x060188F3 RID: 100595 RVA: 0x00927C28 File Offset: 0x00925E28
		public uint LsNestId { get; set; }

		// Token: 0x17007759 RID: 30553
		// (get) Token: 0x060188F4 RID: 100596 RVA: 0x00927C31 File Offset: 0x00925E31
		// (set) Token: 0x060188F5 RID: 100597 RVA: 0x00927C39 File Offset: 0x00925E39
		public long[] CallStack { get; set; }

		// Token: 0x1700775A RID: 30554
		// (get) Token: 0x060188F6 RID: 100598 RVA: 0x00927C42 File Offset: 0x00925E42
		public override string EventName
		{
			get
			{
				return "sqlserver.allocation_ring_buffer_recorded";
			}
		}

		// Token: 0x060188F7 RID: 100599 RVA: 0x00927C4C File Offset: 0x00925E4C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Event = Convert.ToByte(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.SessionId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.EcId = Convert.ToByte(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FileId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.PageId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.AuIdLong = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.AuIdShort = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.LsWsId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.LsSubId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.LsNestId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
