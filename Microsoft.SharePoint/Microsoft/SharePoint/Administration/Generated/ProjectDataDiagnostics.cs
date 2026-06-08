using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000D5 RID: 213
	internal class ProjectDataDiagnostics : BaseSlapiEvent
	{
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x0008718C File Offset: 0x0008538C
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x00087194 File Offset: 0x00085394
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DbName { get; private set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x0008719D File Offset: 0x0008539D
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x000871A5 File Offset: 0x000853A5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DbServerName { get; private set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x000871AE File Offset: 0x000853AE
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x000871B6 File Offset: 0x000853B6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x000871BF File Offset: 0x000853BF
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x000871C7 File Offset: 0x000853C7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string SiteUrl { get; private set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x000871D0 File Offset: 0x000853D0
		// (set) Token: 0x0600073F RID: 1855 RVA: 0x000871D8 File Offset: 0x000853D8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteSubscriptionId2 { get; private set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x000871E1 File Offset: 0x000853E1
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x000871E9 File Offset: 0x000853E9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EntityType { get; private set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x000871F2 File Offset: 0x000853F2
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x000871FA File Offset: 0x000853FA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TestName { get; private set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x00087203 File Offset: 0x00085403
		// (set) Token: 0x06000745 RID: 1861 RVA: 0x0008720B File Offset: 0x0008540B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TestResult { get; private set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x00087214 File Offset: 0x00085414
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x0008721C File Offset: 0x0008541C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int TestValue { get; private set; }

		// Token: 0x06000748 RID: 1864 RVA: 0x00087228 File Offset: 0x00085428
		public ProjectDataDiagnostics(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("DbName", out obj))
			{
				this.DbName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DbServerName", out obj))
			{
				this.DbServerName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteUrl", out obj))
			{
				this.SiteUrl = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SiteSubscriptionId2", out obj) && obj is Guid)
			{
				this.SiteSubscriptionId2 = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("EntityType", out obj))
			{
				this.EntityType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TestName", out obj))
			{
				this.TestName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TestResult", out obj))
			{
				this.TestResult = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TestValue", out obj) && obj is int)
			{
				this.TestValue = (int)obj;
			}
		}
	}
}
