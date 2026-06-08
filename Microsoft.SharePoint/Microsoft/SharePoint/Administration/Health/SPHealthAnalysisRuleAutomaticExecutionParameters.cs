using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health
{
	// Token: 0x02000ADA RID: 2778
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPHealthAnalysisRuleAutomaticExecutionParameters
	{
		// Token: 0x170021FD RID: 8701
		// (get) Token: 0x06007529 RID: 29993 RVA: 0x0035F108 File Offset: 0x0035D308
		// (set) Token: 0x0600752A RID: 29994 RVA: 0x0035F110 File Offset: 0x0035D310
		public SPHealthCheckSchedule Schedule { get; set; }

		// Token: 0x170021FE RID: 8702
		// (get) Token: 0x0600752B RID: 29995 RVA: 0x0035F119 File Offset: 0x0035D319
		// (set) Token: 0x0600752C RID: 29996 RVA: 0x0035F121 File Offset: 0x0035D321
		public Type ServiceType { get; set; }

		// Token: 0x170021FF RID: 8703
		// (get) Token: 0x0600752D RID: 29997 RVA: 0x0035F12A File Offset: 0x0035D32A
		// (set) Token: 0x0600752E RID: 29998 RVA: 0x0035F132 File Offset: 0x0035D332
		public SPHealthCheckScope Scope { get; set; }

		// Token: 0x17002200 RID: 8704
		// (get) Token: 0x0600752F RID: 29999 RVA: 0x0035F13B File Offset: 0x0035D33B
		// (set) Token: 0x06007530 RID: 30000 RVA: 0x0035F143 File Offset: 0x0035D343
		public bool RepairAutomatically { get; set; }

		// Token: 0x06007531 RID: 30001 RVA: 0x0035F14C File Offset: 0x0035D34C
		public SPHealthAnalysisRuleAutomaticExecutionParameters()
		{
			this.RepairAutomatically = false;
		}
	}
}
