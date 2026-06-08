using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000D6 RID: 214
	internal class ProjectPDPInfoLog : BaseSlapiEvent
	{
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x00087374 File Offset: 0x00085574
		// (set) Token: 0x0600074A RID: 1866 RVA: 0x0008737C File Offset: 0x0008557C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x00087385 File Offset: 0x00085585
		// (set) Token: 0x0600074C RID: 1868 RVA: 0x0008738D File Offset: 0x0008558D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid WebId { get; private set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x00087396 File Offset: 0x00085596
		// (set) Token: 0x0600074E RID: 1870 RVA: 0x0008739E File Offset: 0x0008559E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ProjectId { get; private set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x000873A7 File Offset: 0x000855A7
		// (set) Token: 0x06000750 RID: 1872 RVA: 0x000873AF File Offset: 0x000855AF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid PDPId { get; private set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x000873B8 File Offset: 0x000855B8
		// (set) Token: 0x06000752 RID: 1874 RVA: 0x000873C0 File Offset: 0x000855C0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string PDPName { get; private set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x000873C9 File Offset: 0x000855C9
		// (set) Token: 0x06000754 RID: 1876 RVA: 0x000873D1 File Offset: 0x000855D1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PDPWebPartId { get; private set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x000873DA File Offset: 0x000855DA
		// (set) Token: 0x06000756 RID: 1878 RVA: 0x000873E2 File Offset: 0x000855E2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PDPWebPartTypeName { get; private set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x000873EB File Offset: 0x000855EB
		// (set) Token: 0x06000758 RID: 1880 RVA: 0x000873F3 File Offset: 0x000855F3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsProjectWebPart { get; private set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x000873FC File Offset: 0x000855FC
		// (set) Token: 0x0600075A RID: 1882 RVA: 0x00087404 File Offset: 0x00085604
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string SiteUrl { get; private set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x0008740D File Offset: 0x0008560D
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x00087415 File Offset: 0x00085615
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int PDPFieldCount { get; private set; }

		// Token: 0x0600075D RID: 1885 RVA: 0x00087420 File Offset: 0x00085620
		public ProjectPDPInfoLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("WebId", out obj) && obj is Guid)
			{
				this.WebId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("ProjectId", out obj) && obj is Guid)
			{
				this.ProjectId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("PDPId", out obj) && obj is Guid)
			{
				this.PDPId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("PDPName", out obj))
			{
				this.PDPName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PDPWebPartId", out obj))
			{
				this.PDPWebPartId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PDPWebPartTypeName", out obj))
			{
				this.PDPWebPartTypeName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IsProjectWebPart", out obj) && obj is bool)
			{
				this.IsProjectWebPart = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteUrl", out obj))
			{
				this.SiteUrl = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PDPFieldCount", out obj) && obj is int)
			{
				this.PDPFieldCount = (int)obj;
			}
		}
	}
}
