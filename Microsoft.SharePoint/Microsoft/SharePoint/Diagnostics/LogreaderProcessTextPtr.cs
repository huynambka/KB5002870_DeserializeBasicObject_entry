using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BAE RID: 11182
	internal sealed class LogreaderProcessTextPtr : SqlExtendedEvent
	{
		// Token: 0x17008981 RID: 35201
		// (get) Token: 0x0601B044 RID: 110660 RVA: 0x00951C4D File Offset: 0x0094FE4D
		// (set) Token: 0x0601B045 RID: 110661 RVA: 0x00951C55 File Offset: 0x0094FE55
		public SqlserverLogOp OpCode { get; set; }

		// Token: 0x17008982 RID: 35202
		// (get) Token: 0x0601B046 RID: 110662 RVA: 0x00951C5E File Offset: 0x0094FE5E
		// (set) Token: 0x0601B047 RID: 110663 RVA: 0x00951C66 File Offset: 0x0094FE66
		public ulong RowsetId { get; set; }

		// Token: 0x17008983 RID: 35203
		// (get) Token: 0x0601B048 RID: 110664 RVA: 0x00951C6F File Offset: 0x0094FE6F
		// (set) Token: 0x0601B049 RID: 110665 RVA: 0x00951C77 File Offset: 0x0094FE77
		public ulong TextPointerTimestamp { get; set; }

		// Token: 0x17008984 RID: 35204
		// (get) Token: 0x0601B04A RID: 110666 RVA: 0x00951C80 File Offset: 0x0094FE80
		// (set) Token: 0x0601B04B RID: 110667 RVA: 0x00951C88 File Offset: 0x0094FE88
		public ushort TextPointerFileId { get; set; }

		// Token: 0x17008985 RID: 35205
		// (get) Token: 0x0601B04C RID: 110668 RVA: 0x00951C91 File Offset: 0x0094FE91
		// (set) Token: 0x0601B04D RID: 110669 RVA: 0x00951C99 File Offset: 0x0094FE99
		public uint TextPointerPageId { get; set; }

		// Token: 0x17008986 RID: 35206
		// (get) Token: 0x0601B04E RID: 110670 RVA: 0x00951CA2 File Offset: 0x0094FEA2
		// (set) Token: 0x0601B04F RID: 110671 RVA: 0x00951CAA File Offset: 0x0094FEAA
		public ushort TextPointerSlotId { get; set; }

		// Token: 0x17008987 RID: 35207
		// (get) Token: 0x0601B050 RID: 110672 RVA: 0x00951CB3 File Offset: 0x0094FEB3
		// (set) Token: 0x0601B051 RID: 110673 RVA: 0x00951CBB File Offset: 0x0094FEBB
		public string CurrentLsn { get; set; }

		// Token: 0x17008988 RID: 35208
		// (get) Token: 0x0601B052 RID: 110674 RVA: 0x00951CC4 File Offset: 0x0094FEC4
		public override string EventName
		{
			get
			{
				return "sqlserver.logreader_process_text_ptr";
			}
		}

		// Token: 0x0601B053 RID: 110675 RVA: 0x00951CCC File Offset: 0x0094FECC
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
				this.CurrentLsn = value;
				return;
			default:
				return;
			}
		}
	}
}
