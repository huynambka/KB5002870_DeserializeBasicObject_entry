using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000EA RID: 234
	internal class ProjectLicenseCheckLog : BaseSlapiEvent
	{
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x000895F8 File Offset: 0x000877F8
		// (set) Token: 0x06000894 RID: 2196 RVA: 0x00089600 File Offset: 0x00087800
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Method { get; private set; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x00089609 File Offset: 0x00087809
		// (set) Token: 0x06000896 RID: 2198 RVA: 0x00089611 File Offset: 0x00087811
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string LicenseName { get; private set; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x0008961A File Offset: 0x0008781A
		// (set) Token: 0x06000898 RID: 2200 RVA: 0x00089622 File Offset: 0x00087822
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x06000899 RID: 2201 RVA: 0x0008962C File Offset: 0x0008782C
		public ProjectLicenseCheckLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("Method", out obj))
			{
				this.Method = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("LicenseName", out obj))
			{
				this.LicenseName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
		}
	}
}
