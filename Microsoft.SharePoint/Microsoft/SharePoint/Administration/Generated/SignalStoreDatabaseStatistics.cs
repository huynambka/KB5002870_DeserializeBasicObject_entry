using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000E2 RID: 226
	internal class SignalStoreDatabaseStatistics : BaseSlapiEvent
	{
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x0008880C File Offset: 0x00086A0C
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x00088814 File Offset: 0x00086A14
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DatabaseName { get; private set; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x0008881D File Offset: 0x00086A1D
		// (set) Token: 0x0600080E RID: 2062 RVA: 0x00088825 File Offset: 0x00086A25
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double ServerTotalDiskMegabytes { get; private set; }

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x0008882E File Offset: 0x00086A2E
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x00088836 File Offset: 0x00086A36
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double ServerFreeDiskMegabytes { get; private set; }

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x0008883F File Offset: 0x00086A3F
		// (set) Token: 0x06000812 RID: 2066 RVA: 0x00088847 File Offset: 0x00086A47
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double DatabaseLogTotalMegabytes { get; private set; }

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x00088850 File Offset: 0x00086A50
		// (set) Token: 0x06000814 RID: 2068 RVA: 0x00088858 File Offset: 0x00086A58
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double DatabaseLogUsedMegabytes { get; private set; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x00088861 File Offset: 0x00086A61
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x00088869 File Offset: 0x00086A69
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double DatabaseLogFreeMegabytes { get; private set; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x00088872 File Offset: 0x00086A72
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x0008887A File Offset: 0x00086A7A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double DatabaseTotalMegabytes { get; private set; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x00088883 File Offset: 0x00086A83
		// (set) Token: 0x0600081A RID: 2074 RVA: 0x0008888B File Offset: 0x00086A8B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double DatabaseFreeMegabytes { get; private set; }

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x00088894 File Offset: 0x00086A94
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x0008889C File Offset: 0x00086A9C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double SignalCount { get; private set; }

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x000888A5 File Offset: 0x00086AA5
		// (set) Token: 0x0600081E RID: 2078 RVA: 0x000888AD File Offset: 0x00086AAD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double TotalMegabytes { get; private set; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x000888B6 File Offset: 0x00086AB6
		// (set) Token: 0x06000820 RID: 2080 RVA: 0x000888BE File Offset: 0x00086ABE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double DataMegabytes { get; private set; }

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x000888C7 File Offset: 0x00086AC7
		// (set) Token: 0x06000822 RID: 2082 RVA: 0x000888CF File Offset: 0x00086ACF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double IndexSizeMegabytes { get; private set; }

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x000888D8 File Offset: 0x00086AD8
		// (set) Token: 0x06000824 RID: 2084 RVA: 0x000888E0 File Offset: 0x00086AE0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double FreeMegabytes { get; private set; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x000888E9 File Offset: 0x00086AE9
		// (set) Token: 0x06000826 RID: 2086 RVA: 0x000888F1 File Offset: 0x00086AF1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int AvgSignalSizeInBytes { get; private set; }

		// Token: 0x06000827 RID: 2087 RVA: 0x000888FC File Offset: 0x00086AFC
		public SignalStoreDatabaseStatistics(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("DatabaseName", out obj))
			{
				this.DatabaseName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ServerTotalDiskMegabytes", out obj) && obj is double)
			{
				this.ServerTotalDiskMegabytes = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("ServerFreeDiskMegabytes", out obj) && obj is double)
			{
				this.ServerFreeDiskMegabytes = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("DatabaseLogTotalMegabytes", out obj) && obj is double)
			{
				this.DatabaseLogTotalMegabytes = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("DatabaseLogUsedMegabytes", out obj) && obj is double)
			{
				this.DatabaseLogUsedMegabytes = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("DatabaseLogFreeMegabytes", out obj) && obj is double)
			{
				this.DatabaseLogFreeMegabytes = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("DatabaseTotalMegabytes", out obj) && obj is double)
			{
				this.DatabaseTotalMegabytes = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("DatabaseFreeMegabytes", out obj) && obj is double)
			{
				this.DatabaseFreeMegabytes = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("SignalCount", out obj) && obj is double)
			{
				this.SignalCount = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("TotalMegabytes", out obj) && obj is double)
			{
				this.TotalMegabytes = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("DataMegabytes", out obj) && obj is double)
			{
				this.DataMegabytes = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("IndexSizeMegabytes", out obj) && obj is double)
			{
				this.IndexSizeMegabytes = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("FreeMegabytes", out obj) && obj is double)
			{
				this.FreeMegabytes = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("AvgSignalSizeInBytes", out obj) && obj is int)
			{
				this.AvgSignalSizeInBytes = (int)obj;
			}
		}
	}
}
