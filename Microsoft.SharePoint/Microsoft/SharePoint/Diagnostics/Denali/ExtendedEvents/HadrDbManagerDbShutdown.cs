using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200293C RID: 10556
	internal sealed class HadrDbManagerDbShutdown : SqlDenaliExtendedEvent
	{
		// Token: 0x17007BD6 RID: 31702
		// (get) Token: 0x060192BB RID: 103099 RVA: 0x009321D0 File Offset: 0x009303D0
		// (set) Token: 0x060192BC RID: 103100 RVA: 0x009321D8 File Offset: 0x009303D8
		public uint DatabaseId { get; set; }

		// Token: 0x17007BD7 RID: 31703
		// (get) Token: 0x060192BD RID: 103101 RVA: 0x009321E1 File Offset: 0x009303E1
		// (set) Token: 0x060192BE RID: 103102 RVA: 0x009321E9 File Offset: 0x009303E9
		public ulong FlushedLog { get; set; }

		// Token: 0x17007BD8 RID: 31704
		// (get) Token: 0x060192BF RID: 103103 RVA: 0x009321F2 File Offset: 0x009303F2
		// (set) Token: 0x060192C0 RID: 103104 RVA: 0x009321FA File Offset: 0x009303FA
		public ulong EndOfLog { get; set; }

		// Token: 0x17007BD9 RID: 31705
		// (get) Token: 0x060192C1 RID: 103105 RVA: 0x00932203 File Offset: 0x00930403
		// (set) Token: 0x060192C2 RID: 103106 RVA: 0x0093220B File Offset: 0x0093040B
		public SqlserverHadrDbMgrShutdown CleanShutdown { get; set; }

		// Token: 0x17007BDA RID: 31706
		// (get) Token: 0x060192C3 RID: 103107 RVA: 0x00932214 File Offset: 0x00930414
		// (set) Token: 0x060192C4 RID: 103108 RVA: 0x0093221C File Offset: 0x0093041C
		public Guid GroupId { get; set; }

		// Token: 0x17007BDB RID: 31707
		// (get) Token: 0x060192C5 RID: 103109 RVA: 0x00932225 File Offset: 0x00930425
		// (set) Token: 0x060192C6 RID: 103110 RVA: 0x0093222D File Offset: 0x0093042D
		public Guid ReplicaId { get; set; }

		// Token: 0x17007BDC RID: 31708
		// (get) Token: 0x060192C7 RID: 103111 RVA: 0x00932236 File Offset: 0x00930436
		// (set) Token: 0x060192C8 RID: 103112 RVA: 0x0093223E File Offset: 0x0093043E
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007BDD RID: 31709
		// (get) Token: 0x060192C9 RID: 103113 RVA: 0x00932247 File Offset: 0x00930447
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_db_shutdown";
			}
		}

		// Token: 0x060192CA RID: 103114 RVA: 0x00932250 File Offset: 0x00930450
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
