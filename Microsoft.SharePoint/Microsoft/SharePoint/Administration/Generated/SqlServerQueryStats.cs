using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000139 RID: 313
	internal class SqlServerQueryStats : BaseSlapiEvent
	{
		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x000957AC File Offset: 0x000939AC
		// (set) Token: 0x06000FC5 RID: 4037 RVA: 0x000957B4 File Offset: 0x000939B4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SqlServerName { get; private set; }

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x000957BD File Offset: 0x000939BD
		// (set) Token: 0x06000FC7 RID: 4039 RVA: 0x000957C5 File Offset: 0x000939C5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DatabaseName { get; private set; }

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x000957CE File Offset: 0x000939CE
		// (set) Token: 0x06000FC9 RID: 4041 RVA: 0x000957D6 File Offset: 0x000939D6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int IsSqlAzure { get; private set; }

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x000957DF File Offset: 0x000939DF
		// (set) Token: 0x06000FCB RID: 4043 RVA: 0x000957E7 File Offset: 0x000939E7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int IsReadOnlyIntent { get; private set; }

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x000957F0 File Offset: 0x000939F0
		// (set) Token: 0x06000FCD RID: 4045 RVA: 0x000957F8 File Offset: 0x000939F8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SprocName { get; private set; }

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x00095801 File Offset: 0x00093A01
		// (set) Token: 0x06000FCF RID: 4047 RVA: 0x00095809 File Offset: 0x00093A09
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string QueryName { get; private set; }

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x00095812 File Offset: 0x00093A12
		// (set) Token: 0x06000FD1 RID: 4049 RVA: 0x0009581A File Offset: 0x00093A1A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SqlHandle { get; private set; }

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x00095823 File Offset: 0x00093A23
		// (set) Token: 0x06000FD3 RID: 4051 RVA: 0x0009582B File Offset: 0x00093A2B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int StartOffset { get; private set; }

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x00095834 File Offset: 0x00093A34
		// (set) Token: 0x06000FD5 RID: 4053 RVA: 0x0009583C File Offset: 0x00093A3C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int EndOffset { get; private set; }

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x00095845 File Offset: 0x00093A45
		// (set) Token: 0x06000FD7 RID: 4055 RVA: 0x0009584D File Offset: 0x00093A4D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string QueryHash { get; private set; }

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x00095856 File Offset: 0x00093A56
		// (set) Token: 0x06000FD9 RID: 4057 RVA: 0x0009585E File Offset: 0x00093A5E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string QueryPlanHash { get; private set; }

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06000FDA RID: 4058 RVA: 0x00095867 File Offset: 0x00093A67
		// (set) Token: 0x06000FDB RID: 4059 RVA: 0x0009586F File Offset: 0x00093A6F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long PlanGenerationNum { get; private set; }

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06000FDC RID: 4060 RVA: 0x00095878 File Offset: 0x00093A78
		// (set) Token: 0x06000FDD RID: 4061 RVA: 0x00095880 File Offset: 0x00093A80
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime CreationTime { get; private set; }

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x00095889 File Offset: 0x00093A89
		// (set) Token: 0x06000FDF RID: 4063 RVA: 0x00095891 File Offset: 0x00093A91
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime LastExecutionTime { get; private set; }

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x0009589A File Offset: 0x00093A9A
		// (set) Token: 0x06000FE1 RID: 4065 RVA: 0x000958A2 File Offset: 0x00093AA2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int TimezoneOffsetSeconds { get; private set; }

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x000958AB File Offset: 0x00093AAB
		// (set) Token: 0x06000FE3 RID: 4067 RVA: 0x000958B3 File Offset: 0x00093AB3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ExecutionCount { get; private set; }

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x000958BC File Offset: 0x00093ABC
		// (set) Token: 0x06000FE5 RID: 4069 RVA: 0x000958C4 File Offset: 0x00093AC4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalWorkerTime { get; private set; }

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x000958CD File Offset: 0x00093ACD
		// (set) Token: 0x06000FE7 RID: 4071 RVA: 0x000958D5 File Offset: 0x00093AD5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LastWorkerTime { get; private set; }

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x000958DE File Offset: 0x00093ADE
		// (set) Token: 0x06000FE9 RID: 4073 RVA: 0x000958E6 File Offset: 0x00093AE6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MaxWorkerTime { get; private set; }

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x000958EF File Offset: 0x00093AEF
		// (set) Token: 0x06000FEB RID: 4075 RVA: 0x000958F7 File Offset: 0x00093AF7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalPhysicalReads { get; private set; }

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x00095900 File Offset: 0x00093B00
		// (set) Token: 0x06000FED RID: 4077 RVA: 0x00095908 File Offset: 0x00093B08
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LastPhysicalReads { get; private set; }

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x00095911 File Offset: 0x00093B11
		// (set) Token: 0x06000FEF RID: 4079 RVA: 0x00095919 File Offset: 0x00093B19
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MaxPhysicalReads { get; private set; }

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x00095922 File Offset: 0x00093B22
		// (set) Token: 0x06000FF1 RID: 4081 RVA: 0x0009592A File Offset: 0x00093B2A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalLogicalWrites { get; private set; }

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06000FF2 RID: 4082 RVA: 0x00095933 File Offset: 0x00093B33
		// (set) Token: 0x06000FF3 RID: 4083 RVA: 0x0009593B File Offset: 0x00093B3B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LastLogicalWrites { get; private set; }

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06000FF4 RID: 4084 RVA: 0x00095944 File Offset: 0x00093B44
		// (set) Token: 0x06000FF5 RID: 4085 RVA: 0x0009594C File Offset: 0x00093B4C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MaxLogicalWrites { get; private set; }

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x00095955 File Offset: 0x00093B55
		// (set) Token: 0x06000FF7 RID: 4087 RVA: 0x0009595D File Offset: 0x00093B5D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalLogicalReads { get; private set; }

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x00095966 File Offset: 0x00093B66
		// (set) Token: 0x06000FF9 RID: 4089 RVA: 0x0009596E File Offset: 0x00093B6E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LastLogicalReads { get; private set; }

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x00095977 File Offset: 0x00093B77
		// (set) Token: 0x06000FFB RID: 4091 RVA: 0x0009597F File Offset: 0x00093B7F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MaxLogicalReads { get; private set; }

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06000FFC RID: 4092 RVA: 0x00095988 File Offset: 0x00093B88
		// (set) Token: 0x06000FFD RID: 4093 RVA: 0x00095990 File Offset: 0x00093B90
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalElapsedTime { get; private set; }

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x00095999 File Offset: 0x00093B99
		// (set) Token: 0x06000FFF RID: 4095 RVA: 0x000959A1 File Offset: 0x00093BA1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LastElapsedTIme { get; private set; }

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x000959AA File Offset: 0x00093BAA
		// (set) Token: 0x06001001 RID: 4097 RVA: 0x000959B2 File Offset: 0x00093BB2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MaxElapsedTIme { get; private set; }

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x000959BB File Offset: 0x00093BBB
		// (set) Token: 0x06001003 RID: 4099 RVA: 0x000959C3 File Offset: 0x00093BC3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TotalRows { get; private set; }

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x000959CC File Offset: 0x00093BCC
		// (set) Token: 0x06001005 RID: 4101 RVA: 0x000959D4 File Offset: 0x00093BD4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LastRows { get; private set; }

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x000959DD File Offset: 0x00093BDD
		// (set) Token: 0x06001007 RID: 4103 RVA: 0x000959E5 File Offset: 0x00093BE5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MaxRows { get; private set; }

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x000959EE File Offset: 0x00093BEE
		// (set) Token: 0x06001009 RID: 4105 RVA: 0x000959F6 File Offset: 0x00093BF6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UnhashedQueryText { get; private set; }

		// Token: 0x0600100A RID: 4106 RVA: 0x00095A00 File Offset: 0x00093C00
		public SqlServerQueryStats(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("SqlServerName", out obj))
			{
				this.SqlServerName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DatabaseName", out obj))
			{
				this.DatabaseName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IsSqlAzure", out obj) && obj is int)
			{
				this.IsSqlAzure = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("IsReadOnlyIntent", out obj) && obj is int)
			{
				this.IsReadOnlyIntent = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SprocName", out obj))
			{
				this.SprocName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("QueryName", out obj))
			{
				this.QueryName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SqlHandle", out obj))
			{
				this.SqlHandle = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("StartOffset", out obj) && obj is int)
			{
				this.StartOffset = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("EndOffset", out obj) && obj is int)
			{
				this.EndOffset = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("QueryHash", out obj))
			{
				this.QueryHash = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("QueryPlanHash", out obj))
			{
				this.QueryPlanHash = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PlanGenerationNum", out obj) && obj is long)
			{
				this.PlanGenerationNum = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CreationTime", out obj) && obj is DateTime)
			{
				this.CreationTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("LastExecutionTime", out obj) && obj is DateTime)
			{
				this.LastExecutionTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("TimezoneOffsetSeconds", out obj) && obj is int)
			{
				this.TimezoneOffsetSeconds = (int)obj;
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
			if (entry.CustomProperties.TryGetValue("MaxElapsedTIme", out obj) && obj is long)
			{
				this.MaxElapsedTIme = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalRows", out obj) && obj is long)
			{
				this.TotalRows = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("LastRows", out obj) && obj is long)
			{
				this.LastRows = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MaxRows", out obj) && obj is long)
			{
				this.MaxRows = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("UnhashedQueryText", out obj))
			{
				this.UnhashedQueryText = obj as string;
			}
		}
	}
}
