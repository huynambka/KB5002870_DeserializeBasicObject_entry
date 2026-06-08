using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200293B RID: 10555
	internal sealed class HadrDbManagerDbRestart : SqlDenaliExtendedEvent
	{
		// Token: 0x17007BCE RID: 31694
		// (get) Token: 0x060192AA RID: 103082 RVA: 0x009320AA File Offset: 0x009302AA
		// (set) Token: 0x060192AB RID: 103083 RVA: 0x009320B2 File Offset: 0x009302B2
		public uint DatabaseId { get; set; }

		// Token: 0x17007BCF RID: 31695
		// (get) Token: 0x060192AC RID: 103084 RVA: 0x009320BB File Offset: 0x009302BB
		// (set) Token: 0x060192AD RID: 103085 RVA: 0x009320C3 File Offset: 0x009302C3
		public ulong FlushedLog { get; set; }

		// Token: 0x17007BD0 RID: 31696
		// (get) Token: 0x060192AE RID: 103086 RVA: 0x009320CC File Offset: 0x009302CC
		// (set) Token: 0x060192AF RID: 103087 RVA: 0x009320D4 File Offset: 0x009302D4
		public ulong EndOfLog { get; set; }

		// Token: 0x17007BD1 RID: 31697
		// (get) Token: 0x060192B0 RID: 103088 RVA: 0x009320DD File Offset: 0x009302DD
		// (set) Token: 0x060192B1 RID: 103089 RVA: 0x009320E5 File Offset: 0x009302E5
		public SqlserverHadrDbMgrShutdown CleanShutdown { get; set; }

		// Token: 0x17007BD2 RID: 31698
		// (get) Token: 0x060192B2 RID: 103090 RVA: 0x009320EE File Offset: 0x009302EE
		// (set) Token: 0x060192B3 RID: 103091 RVA: 0x009320F6 File Offset: 0x009302F6
		public Guid GroupId { get; set; }

		// Token: 0x17007BD3 RID: 31699
		// (get) Token: 0x060192B4 RID: 103092 RVA: 0x009320FF File Offset: 0x009302FF
		// (set) Token: 0x060192B5 RID: 103093 RVA: 0x00932107 File Offset: 0x00930307
		public Guid ReplicaId { get; set; }

		// Token: 0x17007BD4 RID: 31700
		// (get) Token: 0x060192B6 RID: 103094 RVA: 0x00932110 File Offset: 0x00930310
		// (set) Token: 0x060192B7 RID: 103095 RVA: 0x00932118 File Offset: 0x00930318
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007BD5 RID: 31701
		// (get) Token: 0x060192B8 RID: 103096 RVA: 0x00932121 File Offset: 0x00930321
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_db_restart";
			}
		}

		// Token: 0x060192B9 RID: 103097 RVA: 0x00932128 File Offset: 0x00930328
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
				this.CleanShutdown = (SqlserverHadrDbMgrShutdown)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.GroupId = Guid.Parse(value);
				return;
			case 5:
				this.ReplicaId = Guid.Parse(value);
				return;
			case 6:
				this.AgDatabaseId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
