using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BC1 RID: 11201
	internal sealed class SpStatementCompleted : SqlExtendedEvent
	{
		// Token: 0x170089F0 RID: 35312
		// (get) Token: 0x0601B135 RID: 110901 RVA: 0x00952CB3 File Offset: 0x00950EB3
		// (set) Token: 0x0601B136 RID: 110902 RVA: 0x00952CBB File Offset: 0x00950EBB
		public ushort SourceDatabaseId { get; set; }

		// Token: 0x170089F1 RID: 35313
		// (get) Token: 0x0601B137 RID: 110903 RVA: 0x00952CC4 File Offset: 0x00950EC4
		// (set) Token: 0x0601B138 RID: 110904 RVA: 0x00952CCC File Offset: 0x00950ECC
		public uint ObjectId { get; set; }

		// Token: 0x170089F2 RID: 35314
		// (get) Token: 0x0601B139 RID: 110905 RVA: 0x00952CD5 File Offset: 0x00950ED5
		// (set) Token: 0x0601B13A RID: 110906 RVA: 0x00952CDD File Offset: 0x00950EDD
		public ushort ObjectType { get; set; }

		// Token: 0x170089F3 RID: 35315
		// (get) Token: 0x0601B13B RID: 110907 RVA: 0x00952CE6 File Offset: 0x00950EE6
		// (set) Token: 0x0601B13C RID: 110908 RVA: 0x00952CEE File Offset: 0x00950EEE
		public uint Cpu { get; set; }

		// Token: 0x170089F4 RID: 35316
		// (get) Token: 0x0601B13D RID: 110909 RVA: 0x00952CF7 File Offset: 0x00950EF7
		// (set) Token: 0x0601B13E RID: 110910 RVA: 0x00952CFF File Offset: 0x00950EFF
		public long Duration { get; set; }

		// Token: 0x170089F5 RID: 35317
		// (get) Token: 0x0601B13F RID: 110911 RVA: 0x00952D08 File Offset: 0x00950F08
		// (set) Token: 0x0601B140 RID: 110912 RVA: 0x00952D10 File Offset: 0x00950F10
		public ulong Reads { get; set; }

		// Token: 0x170089F6 RID: 35318
		// (get) Token: 0x0601B141 RID: 110913 RVA: 0x00952D19 File Offset: 0x00950F19
		// (set) Token: 0x0601B142 RID: 110914 RVA: 0x00952D21 File Offset: 0x00950F21
		public ulong Writes { get; set; }

		// Token: 0x170089F7 RID: 35319
		// (get) Token: 0x0601B143 RID: 110915 RVA: 0x00952D2A File Offset: 0x00950F2A
		public override string EventName
		{
			get
			{
				return "sqlserver.sp_statement_completed";
			}
		}

		// Token: 0x0601B144 RID: 110916 RVA: 0x00952D34 File Offset: 0x00950F34
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SourceDatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectType = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Cpu = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Duration = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Reads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
