using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A62 RID: 10850
	internal sealed class SqlStatementRecompile : SqlDenaliExtendedEvent
	{
		// Token: 0x1700833C RID: 33596
		// (get) Token: 0x0601A2AD RID: 107181 RVA: 0x00943396 File Offset: 0x00941596
		// (set) Token: 0x0601A2AE RID: 107182 RVA: 0x0094339E File Offset: 0x0094159E
		public SqlserverStatementRecompileCause RecompileCause { get; set; }

		// Token: 0x1700833D RID: 33597
		// (get) Token: 0x0601A2AF RID: 107183 RVA: 0x009433A7 File Offset: 0x009415A7
		// (set) Token: 0x0601A2B0 RID: 107184 RVA: 0x009433AF File Offset: 0x009415AF
		public uint SourceDatabaseId { get; set; }

		// Token: 0x1700833E RID: 33598
		// (get) Token: 0x0601A2B1 RID: 107185 RVA: 0x009433B8 File Offset: 0x009415B8
		// (set) Token: 0x0601A2B2 RID: 107186 RVA: 0x009433C0 File Offset: 0x009415C0
		public int ObjectId { get; set; }

		// Token: 0x1700833F RID: 33599
		// (get) Token: 0x0601A2B3 RID: 107187 RVA: 0x009433C9 File Offset: 0x009415C9
		// (set) Token: 0x0601A2B4 RID: 107188 RVA: 0x009433D1 File Offset: 0x009415D1
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x17008340 RID: 33600
		// (get) Token: 0x0601A2B5 RID: 107189 RVA: 0x009433DA File Offset: 0x009415DA
		// (set) Token: 0x0601A2B6 RID: 107190 RVA: 0x009433E2 File Offset: 0x009415E2
		public ushort NestLevel { get; set; }

		// Token: 0x17008341 RID: 33601
		// (get) Token: 0x0601A2B7 RID: 107191 RVA: 0x009433EB File Offset: 0x009415EB
		// (set) Token: 0x0601A2B8 RID: 107192 RVA: 0x009433F3 File Offset: 0x009415F3
		public int LineNumber { get; set; }

		// Token: 0x17008342 RID: 33602
		// (get) Token: 0x0601A2B9 RID: 107193 RVA: 0x009433FC File Offset: 0x009415FC
		// (set) Token: 0x0601A2BA RID: 107194 RVA: 0x00943404 File Offset: 0x00941604
		public int Offset { get; set; }

		// Token: 0x17008343 RID: 33603
		// (get) Token: 0x0601A2BB RID: 107195 RVA: 0x0094340D File Offset: 0x0094160D
		// (set) Token: 0x0601A2BC RID: 107196 RVA: 0x00943415 File Offset: 0x00941615
		public int OffsetEnd { get; set; }

		// Token: 0x17008344 RID: 33604
		// (get) Token: 0x0601A2BD RID: 107197 RVA: 0x0094341E File Offset: 0x0094161E
		// (set) Token: 0x0601A2BE RID: 107198 RVA: 0x00943426 File Offset: 0x00941626
		public string ObjectName { get; set; }

		// Token: 0x17008345 RID: 33605
		// (get) Token: 0x0601A2BF RID: 107199 RVA: 0x0094342F File Offset: 0x0094162F
		// (set) Token: 0x0601A2C0 RID: 107200 RVA: 0x00943437 File Offset: 0x00941637
		public string Statement { get; set; }

		// Token: 0x17008346 RID: 33606
		// (get) Token: 0x0601A2C1 RID: 107201 RVA: 0x00943440 File Offset: 0x00941640
		public override string EventName
		{
			get
			{
				return "sqlserver.sql_statement_recompile";
			}
		}

		// Token: 0x0601A2C2 RID: 107202 RVA: 0x00943448 File Offset: 0x00941648
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.RecompileCause = (SqlserverStatementRecompileCause)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.SourceDatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
