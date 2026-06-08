using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A61 RID: 10849
	internal sealed class SqlStatementCompleted : SqlDenaliExtendedEvent
	{
		// Token: 0x1700832F RID: 33583
		// (get) Token: 0x0601A292 RID: 107154 RVA: 0x009431AD File Offset: 0x009413AD
		// (set) Token: 0x0601A293 RID: 107155 RVA: 0x009431B5 File Offset: 0x009413B5
		public long Duration { get; set; }

		// Token: 0x17008330 RID: 33584
		// (get) Token: 0x0601A294 RID: 107156 RVA: 0x009431BE File Offset: 0x009413BE
		// (set) Token: 0x0601A295 RID: 107157 RVA: 0x009431C6 File Offset: 0x009413C6
		public ulong CpuTime { get; set; }

		// Token: 0x17008331 RID: 33585
		// (get) Token: 0x0601A296 RID: 107158 RVA: 0x009431CF File Offset: 0x009413CF
		// (set) Token: 0x0601A297 RID: 107159 RVA: 0x009431D7 File Offset: 0x009413D7
		public ulong PhysicalReads { get; set; }

		// Token: 0x17008332 RID: 33586
		// (get) Token: 0x0601A298 RID: 107160 RVA: 0x009431E0 File Offset: 0x009413E0
		// (set) Token: 0x0601A299 RID: 107161 RVA: 0x009431E8 File Offset: 0x009413E8
		public ulong LogicalReads { get; set; }

		// Token: 0x17008333 RID: 33587
		// (get) Token: 0x0601A29A RID: 107162 RVA: 0x009431F1 File Offset: 0x009413F1
		// (set) Token: 0x0601A29B RID: 107163 RVA: 0x009431F9 File Offset: 0x009413F9
		public ulong Writes { get; set; }

		// Token: 0x17008334 RID: 33588
		// (get) Token: 0x0601A29C RID: 107164 RVA: 0x00943202 File Offset: 0x00941402
		// (set) Token: 0x0601A29D RID: 107165 RVA: 0x0094320A File Offset: 0x0094140A
		public ulong RowCount { get; set; }

		// Token: 0x17008335 RID: 33589
		// (get) Token: 0x0601A29E RID: 107166 RVA: 0x00943213 File Offset: 0x00941413
		// (set) Token: 0x0601A29F RID: 107167 RVA: 0x0094321B File Offset: 0x0094141B
		public ulong LastRowCount { get; set; }

		// Token: 0x17008336 RID: 33590
		// (get) Token: 0x0601A2A0 RID: 107168 RVA: 0x00943224 File Offset: 0x00941424
		// (set) Token: 0x0601A2A1 RID: 107169 RVA: 0x0094322C File Offset: 0x0094142C
		public int LineNumber { get; set; }

		// Token: 0x17008337 RID: 33591
		// (get) Token: 0x0601A2A2 RID: 107170 RVA: 0x00943235 File Offset: 0x00941435
		// (set) Token: 0x0601A2A3 RID: 107171 RVA: 0x0094323D File Offset: 0x0094143D
		public int Offset { get; set; }

		// Token: 0x17008338 RID: 33592
		// (get) Token: 0x0601A2A4 RID: 107172 RVA: 0x00943246 File Offset: 0x00941446
		// (set) Token: 0x0601A2A5 RID: 107173 RVA: 0x0094324E File Offset: 0x0094144E
		public int OffsetEnd { get; set; }

		// Token: 0x17008339 RID: 33593
		// (get) Token: 0x0601A2A6 RID: 107174 RVA: 0x00943257 File Offset: 0x00941457
		// (set) Token: 0x0601A2A7 RID: 107175 RVA: 0x0094325F File Offset: 0x0094145F
		public string Statement { get; set; }

		// Token: 0x1700833A RID: 33594
		// (get) Token: 0x0601A2A8 RID: 107176 RVA: 0x00943268 File Offset: 0x00941468
		// (set) Token: 0x0601A2A9 RID: 107177 RVA: 0x00943270 File Offset: 0x00941470
		public byte[] ParameterizedPlanHandle { get; set; }

		// Token: 0x1700833B RID: 33595
		// (get) Token: 0x0601A2AA RID: 107178 RVA: 0x00943279 File Offset: 0x00941479
		public override string EventName
		{
			get
			{
				return "sqlserver.sql_statement_completed";
			}
		}

		// Token: 0x0601A2AB RID: 107179 RVA: 0x00943280 File Offset: 0x00941480
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Duration = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PhysicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.LogicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.RowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.LastRowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.LineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.Statement = value;
				return;
			case 11:
				this.ParameterizedPlanHandle = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
