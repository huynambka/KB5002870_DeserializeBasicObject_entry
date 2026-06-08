using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002948 RID: 10568
	internal sealed class HadrDbManagerUndo : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C37 RID: 31799
		// (get) Token: 0x06019389 RID: 103305 RVA: 0x00932F36 File Offset: 0x00931136
		// (set) Token: 0x0601938A RID: 103306 RVA: 0x00932F3E File Offset: 0x0093113E
		public uint DatabaseId { get; set; }

		// Token: 0x17007C38 RID: 31800
		// (get) Token: 0x0601938B RID: 103307 RVA: 0x00932F47 File Offset: 0x00931147
		// (set) Token: 0x0601938C RID: 103308 RVA: 0x00932F4F File Offset: 0x0093114F
		public ulong FlushedLog { get; set; }

		// Token: 0x17007C39 RID: 31801
		// (get) Token: 0x0601938D RID: 103309 RVA: 0x00932F58 File Offset: 0x00931158
		// (set) Token: 0x0601938E RID: 103310 RVA: 0x00932F60 File Offset: 0x00931160
		public ulong EndOfLog { get; set; }

		// Token: 0x17007C3A RID: 31802
		// (get) Token: 0x0601938F RID: 103311 RVA: 0x00932F69 File Offset: 0x00931169
		// (set) Token: 0x06019390 RID: 103312 RVA: 0x00932F71 File Offset: 0x00931171
		public ulong LogTruncationBlock { get; set; }

		// Token: 0x17007C3B RID: 31803
		// (get) Token: 0x06019391 RID: 103313 RVA: 0x00932F7A File Offset: 0x0093117A
		// (set) Token: 0x06019392 RID: 103314 RVA: 0x00932F82 File Offset: 0x00931182
		public ulong HadrTruncationBlock { get; set; }

		// Token: 0x17007C3C RID: 31804
		// (get) Token: 0x06019393 RID: 103315 RVA: 0x00932F8B File Offset: 0x0093118B
		// (set) Token: 0x06019394 RID: 103316 RVA: 0x00932F93 File Offset: 0x00931193
		public ulong RecoveryPoint { get; set; }

		// Token: 0x17007C3D RID: 31805
		// (get) Token: 0x06019395 RID: 103317 RVA: 0x00932F9C File Offset: 0x0093119C
		// (set) Token: 0x06019396 RID: 103318 RVA: 0x00932FA4 File Offset: 0x009311A4
		public ulong UndoScan { get; set; }

		// Token: 0x17007C3E RID: 31806
		// (get) Token: 0x06019397 RID: 103319 RVA: 0x00932FAD File Offset: 0x009311AD
		// (set) Token: 0x06019398 RID: 103320 RVA: 0x00932FB5 File Offset: 0x009311B5
		public ulong UndoSafeBlock { get; set; }

		// Token: 0x17007C3F RID: 31807
		// (get) Token: 0x06019399 RID: 103321 RVA: 0x00932FBE File Offset: 0x009311BE
		// (set) Token: 0x0601939A RID: 103322 RVA: 0x00932FC6 File Offset: 0x009311C6
		public ulong UndoPageid { get; set; }

		// Token: 0x17007C40 RID: 31808
		// (get) Token: 0x0601939B RID: 103323 RVA: 0x00932FCF File Offset: 0x009311CF
		// (set) Token: 0x0601939C RID: 103324 RVA: 0x00932FD7 File Offset: 0x009311D7
		public SqlserverHadrDbMgrUndoPhase UndoPhase { get; set; }

		// Token: 0x17007C41 RID: 31809
		// (get) Token: 0x0601939D RID: 103325 RVA: 0x00932FE0 File Offset: 0x009311E0
		// (set) Token: 0x0601939E RID: 103326 RVA: 0x00932FE8 File Offset: 0x009311E8
		public Guid GroupId { get; set; }

		// Token: 0x17007C42 RID: 31810
		// (get) Token: 0x0601939F RID: 103327 RVA: 0x00932FF1 File Offset: 0x009311F1
		// (set) Token: 0x060193A0 RID: 103328 RVA: 0x00932FF9 File Offset: 0x009311F9
		public Guid ReplicaId { get; set; }

		// Token: 0x17007C43 RID: 31811
		// (get) Token: 0x060193A1 RID: 103329 RVA: 0x00933002 File Offset: 0x00931202
		// (set) Token: 0x060193A2 RID: 103330 RVA: 0x0093300A File Offset: 0x0093120A
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007C44 RID: 31812
		// (get) Token: 0x060193A3 RID: 103331 RVA: 0x00933013 File Offset: 0x00931213
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_undo";
			}
		}

		// Token: 0x060193A4 RID: 103332 RVA: 0x0093301C File Offset: 0x0093121C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FlushedLog = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.EndOfLog = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.LogTruncationBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.HadrTruncationBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.RecoveryPoint = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.UndoScan = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.UndoSafeBlock = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.UndoPageid = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.UndoPhase = (SqlserverHadrDbMgrUndoPhase)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.GroupId = Guid.Parse(value);
				return;
			case 11:
				this.ReplicaId = Guid.Parse(value);
				return;
			case 12:
				this.AgDatabaseId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
