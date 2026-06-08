using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BC3 RID: 11203
	internal sealed class SqlStatementCompleted : SqlExtendedEvent
	{
		// Token: 0x17008A00 RID: 35328
		// (get) Token: 0x0601B157 RID: 110935 RVA: 0x00952F23 File Offset: 0x00951123
		// (set) Token: 0x0601B158 RID: 110936 RVA: 0x00952F2B File Offset: 0x0095112B
		public ushort SourceDatabaseId { get; set; }

		// Token: 0x17008A01 RID: 35329
		// (get) Token: 0x0601B159 RID: 110937 RVA: 0x00952F34 File Offset: 0x00951134
		// (set) Token: 0x0601B15A RID: 110938 RVA: 0x00952F3C File Offset: 0x0095113C
		public uint ObjectId { get; set; }

		// Token: 0x17008A02 RID: 35330
		// (get) Token: 0x0601B15B RID: 110939 RVA: 0x00952F45 File Offset: 0x00951145
		// (set) Token: 0x0601B15C RID: 110940 RVA: 0x00952F4D File Offset: 0x0095114D
		public ushort ObjectType { get; set; }

		// Token: 0x17008A03 RID: 35331
		// (get) Token: 0x0601B15D RID: 110941 RVA: 0x00952F56 File Offset: 0x00951156
		// (set) Token: 0x0601B15E RID: 110942 RVA: 0x00952F5E File Offset: 0x0095115E
		public uint Cpu { get; set; }

		// Token: 0x17008A04 RID: 35332
		// (get) Token: 0x0601B15F RID: 110943 RVA: 0x00952F67 File Offset: 0x00951167
		// (set) Token: 0x0601B160 RID: 110944 RVA: 0x00952F6F File Offset: 0x0095116F
		public long Duration { get; set; }

		// Token: 0x17008A05 RID: 35333
		// (get) Token: 0x0601B161 RID: 110945 RVA: 0x00952F78 File Offset: 0x00951178
		// (set) Token: 0x0601B162 RID: 110946 RVA: 0x00952F80 File Offset: 0x00951180
		public ulong Reads { get; set; }

		// Token: 0x17008A06 RID: 35334
		// (get) Token: 0x0601B163 RID: 110947 RVA: 0x00952F89 File Offset: 0x00951189
		// (set) Token: 0x0601B164 RID: 110948 RVA: 0x00952F91 File Offset: 0x00951191
		public ulong Writes { get; set; }

		// Token: 0x17008A07 RID: 35335
		// (get) Token: 0x0601B165 RID: 110949 RVA: 0x00952F9A File Offset: 0x0095119A
		public override string EventName
		{
			get
			{
				return "sqlserver.sql_statement_completed";
			}
		}

		// Token: 0x0601B166 RID: 110950 RVA: 0x00952FA4 File Offset: 0x009511A4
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
