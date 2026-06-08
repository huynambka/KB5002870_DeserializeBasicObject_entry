using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000138 RID: 312
	internal class SprocAttributionByDatabase : BaseSlapiEvent
	{
		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x00095184 File Offset: 0x00093384
		// (set) Token: 0x06000F8C RID: 3980 RVA: 0x0009518C File Offset: 0x0009338C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DatabaseName { get; private set; }

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06000F8D RID: 3981 RVA: 0x00095195 File Offset: 0x00093395
		// (set) Token: 0x06000F8E RID: 3982 RVA: 0x0009519D File Offset: 0x0009339D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SprocName { get; private set; }

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06000F8F RID: 3983 RVA: 0x000951A6 File Offset: 0x000933A6
		// (set) Token: 0x06000F90 RID: 3984 RVA: 0x000951AE File Offset: 0x000933AE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Type { get; private set; }

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x000951B7 File Offset: 0x000933B7
		// (set) Token: 0x06000F92 RID: 3986 RVA: 0x000951BF File Offset: 0x000933BF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TypeDescription { get; private set; }

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06000F93 RID: 3987 RVA: 0x000951C8 File Offset: 0x000933C8
		// (set) Token: 0x06000F94 RID: 3988 RVA: 0x000951D0 File Offset: 0x000933D0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SqlHandle { get; private set; }

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06000F95 RID: 3989 RVA: 0x000951D9 File Offset: 0x000933D9
		// (set) Token: 0x06000F96 RID: 3990 RVA: 0x000951E1 File Offset: 0x000933E1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime CacheTime { get; private set; }

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06000F97 RID: 3991 RVA: 0x000951EA File Offset: 0x000933EA
		// (set) Token: 0x06000F98 RID: 3992 RVA: 0x000951F2 File Offset: 0x000933F2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime LastExecutionTime { get; private set; }

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06000F99 RID: 3993 RVA: 0x000951FB File Offset: 0x000933FB
		// (set) Token: 0x06000F9A RID: 3994 RVA: 0x00095203 File Offset: 0x00093403
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ExecutionCount { get; private set; }

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x0009520C File Offset: 0x0009340C
		// (set) Token: 0x06000F9C RID: 3996 RVA: 0x00095214 File Offset: 0x00093414
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalWorkerTime { get; private set; }

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x0009521D File Offset: 0x0009341D
		// (set) Token: 0x06000F9E RID: 3998 RVA: 0x00095225 File Offset: 0x00093425
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LastWorkerTime { get; private set; }

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x0009522E File Offset: 0x0009342E
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x00095236 File Offset: 0x00093436
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MinWorkerTime { get; private set; }

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x0009523F File Offset: 0x0009343F
		// (set) Token: 0x06000FA2 RID: 4002 RVA: 0x00095247 File Offset: 0x00093447
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MaxWorkerTime { get; private set; }

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06000FA3 RID: 4003 RVA: 0x00095250 File Offset: 0x00093450
		// (set) Token: 0x06000FA4 RID: 4004 RVA: 0x00095258 File Offset: 0x00093458
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalPhysicalReads { get; private set; }

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x00095261 File Offset: 0x00093461
		// (set) Token: 0x06000FA6 RID: 4006 RVA: 0x00095269 File Offset: 0x00093469
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LastPhysicalReads { get; private set; }

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06000FA7 RID: 4007 RVA: 0x00095272 File Offset: 0x00093472
		// (set) Token: 0x06000FA8 RID: 4008 RVA: 0x0009527A File Offset: 0x0009347A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MinPhysicalReads { get; private set; }

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06000FA9 RID: 4009 RVA: 0x00095283 File Offset: 0x00093483
		// (set) Token: 0x06000FAA RID: 4010 RVA: 0x0009528B File Offset: 0x0009348B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MaxPhysicalReads { get; private set; }

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06000FAB RID: 4011 RVA: 0x00095294 File Offset: 0x00093494
		// (set) Token: 0x06000FAC RID: 4012 RVA: 0x0009529C File Offset: 0x0009349C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalLogicalWrites { get; private set; }

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06000FAD RID: 4013 RVA: 0x000952A5 File Offset: 0x000934A5
		// (set) Token: 0x06000FAE RID: 4014 RVA: 0x000952AD File Offset: 0x000934AD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LastLogicalWrites { get; private set; }

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06000FAF RID: 4015 RVA: 0x000952B6 File Offset: 0x000934B6
		// (set) Token: 0x06000FB0 RID: 4016 RVA: 0x000952BE File Offset: 0x000934BE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MinLogicalWrites { get; private set; }

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000FB1 RID: 4017 RVA: 0x000952C7 File Offset: 0x000934C7
		// (set) Token: 0x06000FB2 RID: 4018 RVA: 0x000952CF File Offset: 0x000934CF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MaxLogicalWrites { get; private set; }

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x000952D8 File Offset: 0x000934D8
		// (set) Token: 0x06000FB4 RID: 4020 RVA: 0x000952E0 File Offset: 0x000934E0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalLogicalReads { get; private set; }

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x000952E9 File Offset: 0x000934E9
		// (set) Token: 0x06000FB6 RID: 4022 RVA: 0x000952F1 File Offset: 0x000934F1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LastLogicalReads { get; private set; }

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x000952FA File Offset: 0x000934FA
		// (set) Token: 0x06000FB8 RID: 4024 RVA: 0x00095302 File Offset: 0x00093502
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MinLogicalReads { get; private set; }

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x0009530B File Offset: 0x0009350B
		// (set) Token: 0x06000FBA RID: 4026 RVA: 0x00095313 File Offset: 0x00093513
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MaxLogicalReads { get; private set; }

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06000FBB RID: 4027 RVA: 0x0009531C File Offset: 0x0009351C
		// (set) Token: 0x06000FBC RID: 4028 RVA: 0x00095324 File Offset: 0x00093524
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalElapsedTime { get; private set; }

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x0009532D File Offset: 0x0009352D
		// (set) Token: 0x06000FBE RID: 4030 RVA: 0x00095335 File Offset: 0x00093535
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LastElapsedTIme { get; private set; }

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06000FBF RID: 4031 RVA: 0x0009533E File Offset: 0x0009353E
		// (set) Token: 0x06000FC0 RID: 4032 RVA: 0x00095346 File Offset: 0x00093546
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MinElapsedTime { get; private set; }

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x0009534F File Offset: 0x0009354F
		// (set) Token: 0x06000FC2 RID: 4034 RVA: 0x00095357 File Offset: 0x00093557
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MaxElapsedTIme { get; private set; }

		// Token: 0x06000FC3 RID: 4035 RVA: 0x00095360 File Offset: 0x00093560
		public SprocAttributionByDatabase(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("DatabaseName", out obj))
			{
				this.DatabaseName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SprocName", out obj))
			{
				this.SprocName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Type", out obj))
			{
				this.Type = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TypeDescription", out obj))
			{
				this.TypeDescription = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SqlHandle", out obj))
			{
				this.SqlHandle = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("CacheTime", out obj) && obj is DateTime)
			{
				this.CacheTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("LastExecutionTime", out obj) && obj is DateTime)
			{
				this.LastExecutionTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("ExecutionCount", out obj) && obj is long)
			{
				this.ExecutionCount = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalWorkerTime", out obj) && obj is long)
			{
				this.TotalWorkerTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("LastWorkerTime", out obj) && obj is long)
			{
				this.LastWorkerTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MinWorkerTime", out obj) && obj is long)
			{
				this.MinWorkerTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MaxWorkerTime", out obj) && obj is long)
			{
				this.MaxWorkerTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalPhysicalReads", out obj) && obj is long)
			{
				this.TotalPhysicalReads = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("LastPhysicalReads", out obj) && obj is long)
			{
				this.LastPhysicalReads = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MinPhysicalReads", out obj) && obj is long)
			{
				this.MinPhysicalReads = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MaxPhysicalReads", out obj) && obj is long)
			{
				this.MaxPhysicalReads = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalLogicalWrites", out obj) && obj is long)
			{
				this.TotalLogicalWrites = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("LastLogicalWrites", out obj) && obj is long)
			{
				this.LastLogicalWrites = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MinLogicalWrites", out obj) && obj is long)
			{
				this.MinLogicalWrites = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MaxLogicalWrites", out obj) && obj is long)
			{
				this.MaxLogicalWrites = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalLogicalReads", out obj) && obj is long)
			{
				this.TotalLogicalReads = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("LastLogicalReads", out obj) && obj is long)
			{
				this.LastLogicalReads = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MinLogicalReads", out obj) && obj is long)
			{
				this.MinLogicalReads = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MaxLogicalReads", out obj) && obj is long)
			{
				this.MaxLogicalReads = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalElapsedTime", out obj) && obj is long)
			{
				this.TotalElapsedTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("LastElapsedTIme", out obj) && obj is long)
			{
				this.LastElapsedTIme = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MinElapsedTime", out obj) && obj is long)
			{
				this.MinElapsedTime = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MaxElapsedTIme", out obj) && obj is long)
			{
				this.MaxElapsedTIme = (long)obj;
			}
		}
	}
}
