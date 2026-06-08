using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014F9 RID: 5369
	[ClientCallableType(Name = "Hashtag", ServerTypeId = "{CDD68411-BC1E-46F6-ACC6-9FB857454976}", ValueObject = true, IsBeta = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPHashtag
	{
		// Token: 0x17004325 RID: 17189
		// (get) Token: 0x0600DA34 RID: 55860 RVA: 0x0055A989 File Offset: 0x00558B89
		// (set) Token: 0x0600DA35 RID: 55861 RVA: 0x0055A991 File Offset: 0x00558B91
		[ClientCallable]
		public string Actor { get; set; }

		// Token: 0x17004326 RID: 17190
		// (get) Token: 0x0600DA36 RID: 55862 RVA: 0x0055A99A File Offset: 0x00558B9A
		// (set) Token: 0x0600DA37 RID: 55863 RVA: 0x0055A9A2 File Offset: 0x00558BA2
		[ClientCallable]
		public string Application { get; set; }

		// Token: 0x17004327 RID: 17191
		// (get) Token: 0x0600DA38 RID: 55864 RVA: 0x0055A9AB File Offset: 0x00558BAB
		// (set) Token: 0x0600DA39 RID: 55865 RVA: 0x0055A9B3 File Offset: 0x00558BB3
		[ClientCallable]
		public DateTime Timestamp { get; set; }

		// Token: 0x17004328 RID: 17192
		// (get) Token: 0x0600DA3A RID: 55866 RVA: 0x0055A9BC File Offset: 0x00558BBC
		// (set) Token: 0x0600DA3B RID: 55867 RVA: 0x0055A9C4 File Offset: 0x00558BC4
		[ClientCallable]
		public string Label { get; set; }
	}
}
