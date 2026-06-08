using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200012A RID: 298
	internal class AverageResourceUtilizationLog : BaseSlapiEvent
	{
		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x00093998 File Offset: 0x00091B98
		// (set) Token: 0x06000EA8 RID: 3752 RVA: 0x000939A0 File Offset: 0x00091BA0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ServerName { get; private set; }

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x000939A9 File Offset: 0x00091BA9
		// (set) Token: 0x06000EAA RID: 3754 RVA: 0x000939B1 File Offset: 0x00091BB1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DatabaseName { get; private set; }

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x000939BA File Offset: 0x00091BBA
		// (set) Token: 0x06000EAC RID: 3756 RVA: 0x000939C2 File Offset: 0x00091BC2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SPROCName { get; private set; }

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x000939CB File Offset: 0x00091BCB
		// (set) Token: 0x06000EAE RID: 3758 RVA: 0x000939D3 File Offset: 0x00091BD3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string QueryHash { get; private set; }

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x000939DC File Offset: 0x00091BDC
		// (set) Token: 0x06000EB0 RID: 3760 RVA: 0x000939E4 File Offset: 0x00091BE4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SQLQueryText { get; private set; }

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x000939ED File Offset: 0x00091BED
		// (set) Token: 0x06000EB2 RID: 3762 RVA: 0x000939F5 File Offset: 0x00091BF5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long IntervalId { get; private set; }

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x000939FE File Offset: 0x00091BFE
		// (set) Token: 0x06000EB4 RID: 3764 RVA: 0x00093A06 File Offset: 0x00091C06
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long PlanId { get; private set; }

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x00093A0F File Offset: 0x00091C0F
		// (set) Token: 0x06000EB6 RID: 3766 RVA: 0x00093A17 File Offset: 0x00091C17
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long QueryId { get; private set; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x00093A20 File Offset: 0x00091C20
		// (set) Token: 0x06000EB8 RID: 3768 RVA: 0x00093A28 File Offset: 0x00091C28
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime QueryStartTime { get; private set; }

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x00093A31 File Offset: 0x00091C31
		// (set) Token: 0x06000EBA RID: 3770 RVA: 0x00093A39 File Offset: 0x00091C39
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime QueryEndTime { get; private set; }

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000EBB RID: 3771 RVA: 0x00093A42 File Offset: 0x00091C42
		// (set) Token: 0x06000EBC RID: 3772 RVA: 0x00093A4A File Offset: 0x00091C4A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AverageLogBytesUsed { get; private set; }

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x00093A53 File Offset: 0x00091C53
		// (set) Token: 0x06000EBE RID: 3774 RVA: 0x00093A5B File Offset: 0x00091C5B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AverageNumPhysicalIOReads { get; private set; }

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x00093A64 File Offset: 0x00091C64
		// (set) Token: 0x06000EC0 RID: 3776 RVA: 0x00093A6C File Offset: 0x00091C6C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AverageQueryMaxUsedMemory { get; private set; }

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x00093A75 File Offset: 0x00091C75
		// (set) Token: 0x06000EC2 RID: 3778 RVA: 0x00093A7D File Offset: 0x00091C7D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AverageLogicalIOReads { get; private set; }

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x00093A86 File Offset: 0x00091C86
		// (set) Token: 0x06000EC4 RID: 3780 RVA: 0x00093A8E File Offset: 0x00091C8E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AverageDuration { get; private set; }

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x00093A97 File Offset: 0x00091C97
		// (set) Token: 0x06000EC6 RID: 3782 RVA: 0x00093A9F File Offset: 0x00091C9F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long CountofCompiles { get; private set; }

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x00093AA8 File Offset: 0x00091CA8
		// (set) Token: 0x06000EC8 RID: 3784 RVA: 0x00093AB0 File Offset: 0x00091CB0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long CountofExecutions { get; private set; }

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x00093AB9 File Offset: 0x00091CB9
		// (set) Token: 0x06000ECA RID: 3786 RVA: 0x00093AC1 File Offset: 0x00091CC1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AverageCompileDuration { get; private set; }

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x00093ACA File Offset: 0x00091CCA
		// (set) Token: 0x06000ECC RID: 3788 RVA: 0x00093AD2 File Offset: 0x00091CD2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AverageCPUUsage { get; private set; }

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06000ECD RID: 3789 RVA: 0x00093ADB File Offset: 0x00091CDB
		// (set) Token: 0x06000ECE RID: 3790 RVA: 0x00093AE3 File Offset: 0x00091CE3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AverageLogicalWrites { get; private set; }

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06000ECF RID: 3791 RVA: 0x00093AEC File Offset: 0x00091CEC
		// (set) Token: 0x06000ED0 RID: 3792 RVA: 0x00093AF4 File Offset: 0x00091CF4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AverageTempDBSpaceUsed { get; private set; }

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x00093AFD File Offset: 0x00091CFD
		// (set) Token: 0x06000ED2 RID: 3794 RVA: 0x00093B05 File Offset: 0x00091D05
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double AverageRowCount { get; private set; }

		// Token: 0x06000ED3 RID: 3795 RVA: 0x00093B10 File Offset: 0x00091D10
		public AverageResourceUtilizationLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ServerName", out obj))
			{
				this.ServerName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DatabaseName", out obj))
			{
				this.DatabaseName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SPROCName", out obj))
			{
				this.SPROCName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("QueryHash", out obj))
			{
				this.QueryHash = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SQLQueryText", out obj))
			{
				this.SQLQueryText = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IntervalId", out obj) && obj is long)
			{
				this.IntervalId = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("PlanId", out obj) && obj is long)
			{
				this.PlanId = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("QueryId", out obj) && obj is long)
			{
				this.QueryId = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("QueryStartTime", out obj) && obj is DateTime)
			{
				this.QueryStartTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("QueryEndTime", out obj) && obj is DateTime)
			{
				this.QueryEndTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("AverageLogBytesUsed", out obj) && obj is double)
			{
				this.AverageLogBytesUsed = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("AverageNumPhysicalIOReads", out obj) && obj is double)
			{
				this.AverageNumPhysicalIOReads = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("AverageQueryMaxUsedMemory", out obj) && obj is double)
			{
				this.AverageQueryMaxUsedMemory = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("AverageLogicalIOReads", out obj) && obj is double)
			{
				this.AverageLogicalIOReads = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("AverageDuration", out obj) && obj is double)
			{
				this.AverageDuration = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("CountofCompiles", out obj) && obj is long)
			{
				this.CountofCompiles = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CountofExecutions", out obj) && obj is long)
			{
				this.CountofExecutions = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("AverageCompileDuration", out obj) && obj is double)
			{
				this.AverageCompileDuration = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("AverageCPUUsage", out obj) && obj is double)
			{
				this.AverageCPUUsage = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("AverageLogicalWrites", out obj) && obj is double)
			{
				this.AverageLogicalWrites = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("AverageTempDBSpaceUsed", out obj) && obj is double)
			{
				this.AverageTempDBSpaceUsed = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("AverageRowCount", out obj) && obj is double)
			{
				this.AverageRowCount = (double)obj;
			}
		}
	}
}
