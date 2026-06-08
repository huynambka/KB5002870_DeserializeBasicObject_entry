using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000D7 RID: 215
	internal class ProjectFilterDalPerformanceLog : BaseSlapiEvent
	{
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x000875A4 File Offset: 0x000857A4
		// (set) Token: 0x0600075F RID: 1887 RVA: 0x000875AC File Offset: 0x000857AC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x000875B5 File Offset: 0x000857B5
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x000875BD File Offset: 0x000857BD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SiteUrl { get; private set; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x000875C6 File Offset: 0x000857C6
		// (set) Token: 0x06000763 RID: 1891 RVA: 0x000875CE File Offset: 0x000857CE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ViewUid { get; private set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x000875D7 File Offset: 0x000857D7
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x000875DF File Offset: 0x000857DF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DataSetName { get; private set; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x000875E8 File Offset: 0x000857E8
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x000875F0 File Offset: 0x000857F0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TableName { get; private set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x000875F9 File Offset: 0x000857F9
		// (set) Token: 0x06000769 RID: 1897 RVA: 0x00087601 File Offset: 0x00085801
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int FieldsQueriedCount { get; private set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x0008760A File Offset: 0x0008580A
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x00087612 File Offset: 0x00085812
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ServerSideFiltersCount { get; private set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x0008761B File Offset: 0x0008581B
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x00087623 File Offset: 0x00085823
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int LocalCFServerSideFiltersCount { get; private set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x0008762C File Offset: 0x0008582C
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x00087634 File Offset: 0x00085834
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int EnterpriseCFServerSideFiltersCount { get; private set; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x0008763D File Offset: 0x0008583D
		// (set) Token: 0x06000771 RID: 1905 RVA: 0x00087645 File Offset: 0x00085845
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int LocalCFsUsedCount { get; private set; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x0008764E File Offset: 0x0008584E
		// (set) Token: 0x06000773 RID: 1907 RVA: 0x00087656 File Offset: 0x00085856
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int EnterpriseCFsUsedCount { get; private set; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x0008765F File Offset: 0x0008585F
		// (set) Token: 0x06000775 RID: 1909 RVA: 0x00087667 File Offset: 0x00085867
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime SQLQueryStart { get; private set; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x00087670 File Offset: 0x00085870
		// (set) Token: 0x06000777 RID: 1911 RVA: 0x00087678 File Offset: 0x00085878
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime SQLQueryEnd { get; private set; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x00087681 File Offset: 0x00085881
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x00087689 File Offset: 0x00085889
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool SQLQueryFailed { get; private set; }

		// Token: 0x0600077A RID: 1914 RVA: 0x00087694 File Offset: 0x00085894
		public ProjectFilterDalPerformanceLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteUrl", out obj))
			{
				this.SiteUrl = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ViewUid", out obj) && obj is Guid)
			{
				this.ViewUid = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("DataSetName", out obj))
			{
				this.DataSetName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TableName", out obj))
			{
				this.TableName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("FieldsQueriedCount", out obj) && obj is int)
			{
				this.FieldsQueriedCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ServerSideFiltersCount", out obj) && obj is int)
			{
				this.ServerSideFiltersCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("LocalCFServerSideFiltersCount", out obj) && obj is int)
			{
				this.LocalCFServerSideFiltersCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("EnterpriseCFServerSideFiltersCount", out obj) && obj is int)
			{
				this.EnterpriseCFServerSideFiltersCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("LocalCFsUsedCount", out obj) && obj is int)
			{
				this.LocalCFsUsedCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("EnterpriseCFsUsedCount", out obj) && obj is int)
			{
				this.EnterpriseCFsUsedCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SQLQueryStart", out obj) && obj is DateTime)
			{
				this.SQLQueryStart = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("SQLQueryEnd", out obj) && obj is DateTime)
			{
				this.SQLQueryEnd = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("SQLQueryFailed", out obj) && obj is bool)
			{
				this.SQLQueryFailed = (bool)obj;
			}
		}
	}
}
