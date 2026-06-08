using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007A5 RID: 1957
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMissingSecurityScope
	{
		// Token: 0x170014ED RID: 5357
		// (get) Token: 0x06004C03 RID: 19459 RVA: 0x0024DC3D File Offset: 0x0024BE3D
		// (set) Token: 0x06004C04 RID: 19460 RVA: 0x0024DC45 File Offset: 0x0024BE45
		public Guid SiteId { get; internal set; }

		// Token: 0x170014EE RID: 5358
		// (get) Token: 0x06004C05 RID: 19461 RVA: 0x0024DC4E File Offset: 0x0024BE4E
		// (set) Token: 0x06004C06 RID: 19462 RVA: 0x0024DC56 File Offset: 0x0024BE56
		public Guid ScopeId { get; internal set; }

		// Token: 0x170014EF RID: 5359
		// (get) Token: 0x06004C07 RID: 19463 RVA: 0x0024DC5F File Offset: 0x0024BE5F
		// (set) Token: 0x06004C08 RID: 19464 RVA: 0x0024DC67 File Offset: 0x0024BE67
		public string ScopeUrl { get; internal set; }

		// Token: 0x170014F0 RID: 5360
		// (get) Token: 0x06004C09 RID: 19465 RVA: 0x0024DC70 File Offset: 0x0024BE70
		// (set) Token: 0x06004C0A RID: 19466 RVA: 0x0024DC78 File Offset: 0x0024BE78
		public bool InRecycleBin { get; internal set; }

		// Token: 0x06004C0B RID: 19467 RVA: 0x0024DC81 File Offset: 0x0024BE81
		internal SPMissingSecurityScope(Guid siteId, Guid scopeId, string scopeUrl, bool inRecycleBin)
		{
			this.SiteId = siteId;
			this.ScopeId = scopeId;
			this.ScopeUrl = scopeUrl;
			this.InRecycleBin = inRecycleBin;
		}
	}
}
