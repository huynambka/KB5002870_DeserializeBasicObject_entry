using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ApplicationPages.ClientPickerQuery
{
	// Token: 0x02000D81 RID: 3457
	[ClientCallableType(Name = "PeoplePickerQuerySettings", ServerTypeId = "{836910B9-5DD8-4CDB-9863-4E7154DE92D2}", ValueObject = true, IsBeta = true)]
	public sealed class PeoplePickerQuerySettings
	{
		// Token: 0x17002CC4 RID: 11460
		// (get) Token: 0x06009501 RID: 38145 RVA: 0x003FE3EE File Offset: 0x003FC5EE
		// (set) Token: 0x06009502 RID: 38146 RVA: 0x003FE3F6 File Offset: 0x003FC5F6
		[ClientCallable]
		public bool ExcludeAllUsersOnTenantClaim { get; set; }

		// Token: 0x17002CC5 RID: 11461
		// (get) Token: 0x06009503 RID: 38147 RVA: 0x003FE3FF File Offset: 0x003FC5FF
		// (set) Token: 0x06009504 RID: 38148 RVA: 0x003FE407 File Offset: 0x003FC607
		[ClientCallable]
		public bool IsSharing { get; set; }
	}
}
