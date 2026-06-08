using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BAD RID: 11181
	internal sealed class LogreaderProcessTextInfo : SqlExtendedEvent
	{
		// Token: 0x17008973 RID: 35187
		// (get) Token: 0x0601B027 RID: 110631 RVA: 0x00951A37 File Offset: 0x0094FC37
		// (set) Token: 0x0601B028 RID: 110632 RVA: 0x00951A3F File Offset: 0x0094FC3F
		public SqlserverLogOp OpCode { get; set; }

		// Token: 0x17008974 RID: 35188
		// (get) Token: 0x0601B029 RID: 110633 RVA: 0x00951A48 File Offset: 0x0094FC48
		// (set) Token: 0x0601B02A RID: 110634 RVA: 0x00951A50 File Offset: 0x0094FC50
		public ulong RowsetId { get; set; }

		// Token: 0x17008975 RID: 35189
		// (get) Token: 0x0601B02B RID: 110635 RVA: 0x00951A59 File Offset: 0x0094FC59
		// (set) Token: 0x0601B02C RID: 110636 RVA: 0x00951A61 File Offset: 0x0094FC61
		public ulong TextPointerTimestamp { get; set; }

		// Token: 0x17008976 RID: 35190
		// (get) Token: 0x0601B02D RID: 110637 RVA: 0x00951A6A File Offset: 0x0094FC6A
		// (set) Token: 0x0601B02E RID: 110638 RVA: 0x00951A72 File Offset: 0x0094FC72
		public ushort TextPointerFileId { get; set; }

		// Token: 0x17008977 RID: 35191
		// (get) Token: 0x0601B02F RID: 110639 RVA: 0x00951A7B File Offset: 0x0094FC7B
		// (set) Token: 0x0601B030 RID: 110640 RVA: 0x00951A83 File Offset: 0x0094FC83
		public uint TextPointerPageId { get; set; }

		// Token: 0x17008978 RID: 35192
		// (get) Token: 0x0601B031 RID: 110641 RVA: 0x00951A8C File Offset: 0x0094FC8C
		// (set) Token: 0x0601B032 RID: 110642 RVA: 0x00951A94 File Offset: 0x0094FC94
		public ushort TextPointerSlotId { get; set; }

		// Token: 0x17008979 RID: 35193
		// (get) Token: 0x0601B033 RID: 110643 RVA: 0x00951A9D File Offset: 0x0094FC9D
		// (set) Token: 0x0601B034 RID: 110644 RVA: 0x00951AA5 File Offset: 0x0094FCA5
		public int Coloffset { get; set; }

		// Token: 0x1700897A RID: 35194
		// (get) Token: 0x0601B035 RID: 110645 RVA: 0x00951AAE File Offset: 0x0094FCAE
		// (set) Token: 0x0601B036 RID: 110646 RVA: 0x00951AB6 File Offset: 0x0094FCB6
		public uint TextInfoFlags { get; set; }

		// Token: 0x1700897B RID: 35195
		// (get) Token: 0x0601B037 RID: 110647 RVA: 0x00951ABF File Offset: 0x0094FCBF
		// (set) Token: 0x0601B038 RID: 110648 RVA: 0x00951AC7 File Offset: 0x0094FCC7
		public ulong TextSize { get; set; }

		// Token: 0x1700897C RID: 35196
		// (get) Token: 0x0601B039 RID: 110649 RVA: 0x00951AD0 File Offset: 0x0094FCD0
		// (set) Token: 0x0601B03A RID: 110650 RVA: 0x00951AD8 File Offset: 0x0094FCD8
		public ulong Offset { get; set; }

		// Token: 0x1700897D RID: 35197
		// (get) Token: 0x0601B03B RID: 110651 RVA: 0x00951AE1 File Offset: 0x0094FCE1
		// (set) Token: 0x0601B03C RID: 110652 RVA: 0x00951AE9 File Offset: 0x0094FCE9
		public ulong OldSize { get; set; }

		// Token: 0x1700897E RID: 35198
		// (get) Token: 0x0601B03D RID: 110653 RVA: 0x00951AF2 File Offset: 0x0094FCF2
		// (set) Token: 0x0601B03E RID: 110654 RVA: 0x00951AFA File Offset: 0x0094FCFA
		public ulong NewSize { get; set; }

		// Token: 0x1700897F RID: 35199
		// (get) Token: 0x0601B03F RID: 110655 RVA: 0x00951B03 File Offset: 0x0094FD03
		// (set) Token: 0x0601B040 RID: 110656 RVA: 0x00951B0B File Offset: 0x0094FD0B
		public string CurrentLsn { get; set; }

		// Token: 0x17008980 RID: 35200
		// (get) Token: 0x0601B041 RID: 110657 RVA: 0x00951B14 File Offset: 0x0094FD14
		public override string EventName
		{
			get
			{
				return "sqlserver.logreader_process_text_info";
			}
		}

		// Token: 0x0601B042 RID: 110658 RVA: 0x00951B1C File Offset: 0x0094FD1C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.OpCode = (SqlserverLogOp)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TextPointerTimestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TextPointerFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TextPointerPageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TextPointerSlotId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Coloffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.TextInfoFlags = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.TextSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.Offset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.OldSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.NewSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.CurrentLsn = value;
				return;
			default:
				return;
			}
		}
	}
}
