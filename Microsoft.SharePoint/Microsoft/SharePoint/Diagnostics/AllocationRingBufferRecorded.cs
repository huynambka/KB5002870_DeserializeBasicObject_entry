using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AF9 RID: 11001
	internal sealed class AllocationRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x17008581 RID: 34177
		// (get) Token: 0x0601A78F RID: 108431 RVA: 0x009487D3 File Offset: 0x009469D3
		// (set) Token: 0x0601A790 RID: 108432 RVA: 0x009487DB File Offset: 0x009469DB
		public uint Id { get; set; }

		// Token: 0x17008582 RID: 34178
		// (get) Token: 0x0601A791 RID: 108433 RVA: 0x009487E4 File Offset: 0x009469E4
		// (set) Token: 0x0601A792 RID: 108434 RVA: 0x009487EC File Offset: 0x009469EC
		public ulong Timestamp { get; set; }

		// Token: 0x17008583 RID: 34179
		// (get) Token: 0x0601A793 RID: 108435 RVA: 0x009487F5 File Offset: 0x009469F5
		// (set) Token: 0x0601A794 RID: 108436 RVA: 0x009487FD File Offset: 0x009469FD
		public byte Event { get; set; }

		// Token: 0x17008584 RID: 34180
		// (get) Token: 0x0601A795 RID: 108437 RVA: 0x00948806 File Offset: 0x00946A06
		// (set) Token: 0x0601A796 RID: 108438 RVA: 0x0094880E File Offset: 0x00946A0E
		public short SessionId { get; set; }

		// Token: 0x17008585 RID: 34181
		// (get) Token: 0x0601A797 RID: 108439 RVA: 0x00948817 File Offset: 0x00946A17
		// (set) Token: 0x0601A798 RID: 108440 RVA: 0x0094881F File Offset: 0x00946A1F
		public byte EcId { get; set; }

		// Token: 0x17008586 RID: 34182
		// (get) Token: 0x0601A799 RID: 108441 RVA: 0x00948828 File Offset: 0x00946A28
		// (set) Token: 0x0601A79A RID: 108442 RVA: 0x00948830 File Offset: 0x00946A30
		public short FileId { get; set; }

		// Token: 0x17008587 RID: 34183
		// (get) Token: 0x0601A79B RID: 108443 RVA: 0x00948839 File Offset: 0x00946A39
		// (set) Token: 0x0601A79C RID: 108444 RVA: 0x00948841 File Offset: 0x00946A41
		public int PageId { get; set; }

		// Token: 0x17008588 RID: 34184
		// (get) Token: 0x0601A79D RID: 108445 RVA: 0x0094884A File Offset: 0x00946A4A
		// (set) Token: 0x0601A79E RID: 108446 RVA: 0x00948852 File Offset: 0x00946A52
		public int AuIdLong { get; set; }

		// Token: 0x17008589 RID: 34185
		// (get) Token: 0x0601A79F RID: 108447 RVA: 0x0094885B File Offset: 0x00946A5B
		// (set) Token: 0x0601A7A0 RID: 108448 RVA: 0x00948863 File Offset: 0x00946A63
		public short AuIdShort { get; set; }

		// Token: 0x1700858A RID: 34186
		// (get) Token: 0x0601A7A1 RID: 108449 RVA: 0x0094886C File Offset: 0x00946A6C
		// (set) Token: 0x0601A7A2 RID: 108450 RVA: 0x00948874 File Offset: 0x00946A74
		public ulong LsWsId { get; set; }

		// Token: 0x1700858B RID: 34187
		// (get) Token: 0x0601A7A3 RID: 108451 RVA: 0x0094887D File Offset: 0x00946A7D
		// (set) Token: 0x0601A7A4 RID: 108452 RVA: 0x00948885 File Offset: 0x00946A85
		public uint LsSubId { get; set; }

		// Token: 0x1700858C RID: 34188
		// (get) Token: 0x0601A7A5 RID: 108453 RVA: 0x0094888E File Offset: 0x00946A8E
		// (set) Token: 0x0601A7A6 RID: 108454 RVA: 0x00948896 File Offset: 0x00946A96
		public uint LsNestId { get; set; }

		// Token: 0x1700858D RID: 34189
		// (get) Token: 0x0601A7A7 RID: 108455 RVA: 0x0094889F File Offset: 0x00946A9F
		// (set) Token: 0x0601A7A8 RID: 108456 RVA: 0x009488A7 File Offset: 0x00946AA7
		public long[] CallStack { get; set; }

		// Token: 0x1700858E RID: 34190
		// (get) Token: 0x0601A7A9 RID: 108457 RVA: 0x009488B0 File Offset: 0x00946AB0
		public override string EventName
		{
			get
			{
				return "sqlserver.allocation_ring_buffer_recorded";
			}
		}

		// Token: 0x0601A7AA RID: 108458 RVA: 0x009488B8 File Offset: 0x00946AB8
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
