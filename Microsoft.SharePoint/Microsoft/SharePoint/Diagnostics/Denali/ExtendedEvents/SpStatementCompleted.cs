using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A5C RID: 10844
	internal sealed class SpStatementCompleted : SqlDenaliExtendedEvent
	{
		// Token: 0x17008305 RID: 33541
		// (get) Token: 0x0601A239 RID: 107065 RVA: 0x00942B95 File Offset: 0x00940D95
		// (set) Token: 0x0601A23A RID: 107066 RVA: 0x00942B9D File Offset: 0x00940D9D
		public uint SourceDatabaseId { get; set; }

		// Token: 0x17008306 RID: 33542
		// (get) Token: 0x0601A23B RID: 107067 RVA: 0x00942BA6 File Offset: 0x00940DA6
		// (set) Token: 0x0601A23C RID: 107068 RVA: 0x00942BAE File Offset: 0x00940DAE
		public int ObjectId { get; set; }

		// Token: 0x17008307 RID: 33543
		// (get) Token: 0x0601A23D RID: 107069 RVA: 0x00942BB7 File Offset: 0x00940DB7
		// (set) Token: 0x0601A23E RID: 107070 RVA: 0x00942BBF File Offset: 0x00940DBF
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x17008308 RID: 33544
		// (get) Token: 0x0601A23F RID: 107071 RVA: 0x00942BC8 File Offset: 0x00940DC8
		// (set) Token: 0x0601A240 RID: 107072 RVA: 0x00942BD0 File Offset: 0x00940DD0
		public long Duration { get; set; }

		// Token: 0x17008309 RID: 33545
		// (get) Token: 0x0601A241 RID: 107073 RVA: 0x00942BD9 File Offset: 0x00940DD9
		// (set) Token: 0x0601A242 RID: 107074 RVA: 0x00942BE1 File Offset: 0x00940DE1
		public ulong CpuTime { get; set; }

		// Token: 0x1700830A RID: 33546
		// (get) Token: 0x0601A243 RID: 107075 RVA: 0x00942BEA File Offset: 0x00940DEA
		// (set) Token: 0x0601A244 RID: 107076 RVA: 0x00942BF2 File Offset: 0x00940DF2
		public ulong PhysicalReads { get; set; }

		// Token: 0x1700830B RID: 33547
		// (get) Token: 0x0601A245 RID: 107077 RVA: 0x00942BFB File Offset: 0x00940DFB
		// (set) Token: 0x0601A246 RID: 107078 RVA: 0x00942C03 File Offset: 0x00940E03
		public ulong LogicalReads { get; set; }

		// Token: 0x1700830C RID: 33548
		// (get) Token: 0x0601A247 RID: 107079 RVA: 0x00942C0C File Offset: 0x00940E0C
		// (set) Token: 0x0601A248 RID: 107080 RVA: 0x00942C14 File Offset: 0x00940E14
		public ulong Writes { get; set; }

		// Token: 0x1700830D RID: 33549
		// (get) Token: 0x0601A249 RID: 107081 RVA: 0x00942C1D File Offset: 0x00940E1D
		// (set) Token: 0x0601A24A RID: 107082 RVA: 0x00942C25 File Offset: 0x00940E25
		public ulong RowCount { get; set; }

		// Token: 0x1700830E RID: 33550
		// (get) Token: 0x0601A24B RID: 107083 RVA: 0x00942C2E File Offset: 0x00940E2E
		// (set) Token: 0x0601A24C RID: 107084 RVA: 0x00942C36 File Offset: 0x00940E36
		public ulong LastRowCount { get; set; }

		// Token: 0x1700830F RID: 33551
		// (get) Token: 0x0601A24D RID: 107085 RVA: 0x00942C3F File Offset: 0x00940E3F
		// (set) Token: 0x0601A24E RID: 107086 RVA: 0x00942C47 File Offset: 0x00940E47
		public ushort NestLevel { get; set; }

		// Token: 0x17008310 RID: 33552
		// (get) Token: 0x0601A24F RID: 107087 RVA: 0x00942C50 File Offset: 0x00940E50
		// (set) Token: 0x0601A250 RID: 107088 RVA: 0x00942C58 File Offset: 0x00940E58
		public int LineNumber { get; set; }

		// Token: 0x17008311 RID: 33553
		// (get) Token: 0x0601A251 RID: 107089 RVA: 0x00942C61 File Offset: 0x00940E61
		// (set) Token: 0x0601A252 RID: 107090 RVA: 0x00942C69 File Offset: 0x00940E69
		public int Offset { get; set; }

		// Token: 0x17008312 RID: 33554
		// (get) Token: 0x0601A253 RID: 107091 RVA: 0x00942C72 File Offset: 0x00940E72
		// (set) Token: 0x0601A254 RID: 107092 RVA: 0x00942C7A File Offset: 0x00940E7A
		public int OffsetEnd { get; set; }

		// Token: 0x17008313 RID: 33555
		// (get) Token: 0x0601A255 RID: 107093 RVA: 0x00942C83 File Offset: 0x00940E83
		// (set) Token: 0x0601A256 RID: 107094 RVA: 0x00942C8B File Offset: 0x00940E8B
		public string ObjectName { get; set; }

		// Token: 0x17008314 RID: 33556
		// (get) Token: 0x0601A257 RID: 107095 RVA: 0x00942C94 File Offset: 0x00940E94
		// (set) Token: 0x0601A258 RID: 107096 RVA: 0x00942C9C File Offset: 0x00940E9C
		public string Statement { get; set; }

		// Token: 0x17008315 RID: 33557
		// (get) Token: 0x0601A259 RID: 107097 RVA: 0x00942CA5 File Offset: 0x00940EA5
		public override string EventName
		{
			get
			{
				return "sqlserver.sp_statement_completed";
			}
		}

		// Token: 0x0601A25A RID: 107098 RVA: 0x00942CAC File Offset: 0x00940EAC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SourceDatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Duration = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.PhysicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.LogicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.RowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.LastRowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.NestLevel = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.LineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.ObjectName = value;
				return;
			case 15:
				this.Statement = value;
				return;
			default:
				return;
			}
		}
	}
}
