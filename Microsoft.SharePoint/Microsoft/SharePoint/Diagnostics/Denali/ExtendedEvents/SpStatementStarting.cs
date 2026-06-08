using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A5D RID: 10845
	internal sealed class SpStatementStarting : SqlDenaliExtendedEvent
	{
		// Token: 0x17008316 RID: 33558
		// (get) Token: 0x0601A25C RID: 107100 RVA: 0x00942E15 File Offset: 0x00941015
		// (set) Token: 0x0601A25D RID: 107101 RVA: 0x00942E1D File Offset: 0x0094101D
		public uint SourceDatabaseId { get; set; }

		// Token: 0x17008317 RID: 33559
		// (get) Token: 0x0601A25E RID: 107102 RVA: 0x00942E26 File Offset: 0x00941026
		// (set) Token: 0x0601A25F RID: 107103 RVA: 0x00942E2E File Offset: 0x0094102E
		public int ObjectId { get; set; }

		// Token: 0x17008318 RID: 33560
		// (get) Token: 0x0601A260 RID: 107104 RVA: 0x00942E37 File Offset: 0x00941037
		// (set) Token: 0x0601A261 RID: 107105 RVA: 0x00942E3F File Offset: 0x0094103F
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x17008319 RID: 33561
		// (get) Token: 0x0601A262 RID: 107106 RVA: 0x00942E48 File Offset: 0x00941048
		// (set) Token: 0x0601A263 RID: 107107 RVA: 0x00942E50 File Offset: 0x00941050
		public SqlserverStatementStartingState State { get; set; }

		// Token: 0x1700831A RID: 33562
		// (get) Token: 0x0601A264 RID: 107108 RVA: 0x00942E59 File Offset: 0x00941059
		// (set) Token: 0x0601A265 RID: 107109 RVA: 0x00942E61 File Offset: 0x00941061
		public ushort NestLevel { get; set; }

		// Token: 0x1700831B RID: 33563
		// (get) Token: 0x0601A266 RID: 107110 RVA: 0x00942E6A File Offset: 0x0094106A
		// (set) Token: 0x0601A267 RID: 107111 RVA: 0x00942E72 File Offset: 0x00941072
		public int LineNumber { get; set; }

		// Token: 0x1700831C RID: 33564
		// (get) Token: 0x0601A268 RID: 107112 RVA: 0x00942E7B File Offset: 0x0094107B
		// (set) Token: 0x0601A269 RID: 107113 RVA: 0x00942E83 File Offset: 0x00941083
		public int Offset { get; set; }

		// Token: 0x1700831D RID: 33565
		// (get) Token: 0x0601A26A RID: 107114 RVA: 0x00942E8C File Offset: 0x0094108C
		// (set) Token: 0x0601A26B RID: 107115 RVA: 0x00942E94 File Offset: 0x00941094
		public int OffsetEnd { get; set; }

		// Token: 0x1700831E RID: 33566
		// (get) Token: 0x0601A26C RID: 107116 RVA: 0x00942E9D File Offset: 0x0094109D
		// (set) Token: 0x0601A26D RID: 107117 RVA: 0x00942EA5 File Offset: 0x009410A5
		public string ObjectName { get; set; }

		// Token: 0x1700831F RID: 33567
		// (get) Token: 0x0601A26E RID: 107118 RVA: 0x00942EAE File Offset: 0x009410AE
		// (set) Token: 0x0601A26F RID: 107119 RVA: 0x00942EB6 File Offset: 0x009410B6
		public string Statement { get; set; }

		// Token: 0x17008320 RID: 33568
		// (get) Token: 0x0601A270 RID: 107120 RVA: 0x00942EBF File Offset: 0x009410BF
		public override string EventName
		{
			get
			{
				return "sqlserver.sp_statement_starting";
			}
		}

		// Token: 0x0601A271 RID: 107121 RVA: 0x00942EC8 File Offset: 0x009410C8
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
				this.State = (SqlserverStatementStartingState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.NestLevel = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.LineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.ObjectName = value;
				return;
			case 9:
				this.Statement = value;
				return;
			default:
				return;
			}
		}
	}
}
