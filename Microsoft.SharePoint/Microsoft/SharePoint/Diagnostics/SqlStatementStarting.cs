using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BC4 RID: 11204
	internal sealed class SqlStatementStarting : SqlExtendedEvent
	{
		// Token: 0x17008A08 RID: 35336
		// (get) Token: 0x0601B168 RID: 110952 RVA: 0x0095305B File Offset: 0x0095125B
		// (set) Token: 0x0601B169 RID: 110953 RVA: 0x00953063 File Offset: 0x00951263
		public ushort SourceDatabaseId { get; set; }

		// Token: 0x17008A09 RID: 35337
		// (get) Token: 0x0601B16A RID: 110954 RVA: 0x0095306C File Offset: 0x0095126C
		// (set) Token: 0x0601B16B RID: 110955 RVA: 0x00953074 File Offset: 0x00951274
		public uint ObjectId { get; set; }

		// Token: 0x17008A0A RID: 35338
		// (get) Token: 0x0601B16C RID: 110956 RVA: 0x0095307D File Offset: 0x0095127D
		// (set) Token: 0x0601B16D RID: 110957 RVA: 0x00953085 File Offset: 0x00951285
		public ushort ObjectType { get; set; }

		// Token: 0x17008A0B RID: 35339
		// (get) Token: 0x0601B16E RID: 110958 RVA: 0x0095308E File Offset: 0x0095128E
		// (set) Token: 0x0601B16F RID: 110959 RVA: 0x00953096 File Offset: 0x00951296
		public SqlserverStatementState State { get; set; }

		// Token: 0x17008A0C RID: 35340
		// (get) Token: 0x0601B170 RID: 110960 RVA: 0x0095309F File Offset: 0x0095129F
		// (set) Token: 0x0601B171 RID: 110961 RVA: 0x009530A7 File Offset: 0x009512A7
		public int Offset { get; set; }

		// Token: 0x17008A0D RID: 35341
		// (get) Token: 0x0601B172 RID: 110962 RVA: 0x009530B0 File Offset: 0x009512B0
		// (set) Token: 0x0601B173 RID: 110963 RVA: 0x009530B8 File Offset: 0x009512B8
		public int OffsetEnd { get; set; }

		// Token: 0x17008A0E RID: 35342
		// (get) Token: 0x0601B174 RID: 110964 RVA: 0x009530C1 File Offset: 0x009512C1
		// (set) Token: 0x0601B175 RID: 110965 RVA: 0x009530C9 File Offset: 0x009512C9
		public int NestLevel { get; set; }

		// Token: 0x17008A0F RID: 35343
		// (get) Token: 0x0601B176 RID: 110966 RVA: 0x009530D2 File Offset: 0x009512D2
		public override string EventName
		{
			get
			{
				return "sqlserver.sql_statement_starting";
			}
		}

		// Token: 0x0601B177 RID: 110967 RVA: 0x009530DC File Offset: 0x009512DC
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
				this.State = (SqlserverStatementState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.NestLevel = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
