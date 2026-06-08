using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x020012AB RID: 4779
	internal class SPMemberScopeRule
	{
		// Token: 0x17003888 RID: 14472
		// (get) Token: 0x0600BD21 RID: 48417 RVA: 0x004C95D8 File Offset: 0x004C77D8
		// (set) Token: 0x0600BD22 RID: 48418 RVA: 0x004C95E0 File Offset: 0x004C77E0
		public HashSet<string> SecurityGroupIds { get; set; }

		// Token: 0x17003889 RID: 14473
		// (get) Token: 0x0600BD23 RID: 48419 RVA: 0x004C95E9 File Offset: 0x004C77E9
		// (set) Token: 0x0600BD24 RID: 48420 RVA: 0x004C95F1 File Offset: 0x004C77F1
		public string AdministratorUnitId { get; set; }

		// Token: 0x1700388A RID: 14474
		// (get) Token: 0x0600BD25 RID: 48421 RVA: 0x004C95FA File Offset: 0x004C77FA
		// (set) Token: 0x0600BD26 RID: 48422 RVA: 0x004C9602 File Offset: 0x004C7802
		public bool HideLocalPartnerAccounts { get; set; }
	}
}
