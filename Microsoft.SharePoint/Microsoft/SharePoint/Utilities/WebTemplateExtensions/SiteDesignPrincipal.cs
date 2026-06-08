using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021F2 RID: 8690
	[ClientCallableType(Name = "SiteDesignPrincipal", ServerTypeId = "b2b6f227-ec09-48c6-8e98-2a668af1c9c7", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class SiteDesignPrincipal
	{
		// Token: 0x17006548 RID: 25928
		// (get) Token: 0x06015520 RID: 87328 RVA: 0x00835B4E File Offset: 0x00833D4E
		// (set) Token: 0x06015521 RID: 87329 RVA: 0x00835B56 File Offset: 0x00833D56
		[ClientCallable]
		public string DisplayName { get; set; }

		// Token: 0x17006549 RID: 25929
		// (get) Token: 0x06015522 RID: 87330 RVA: 0x00835B5F File Offset: 0x00833D5F
		// (set) Token: 0x06015523 RID: 87331 RVA: 0x00835B67 File Offset: 0x00833D67
		[ClientCallable]
		public string PrincipalName { get; set; }

		// Token: 0x1700654A RID: 25930
		// (get) Token: 0x06015524 RID: 87332 RVA: 0x00835B70 File Offset: 0x00833D70
		// (set) Token: 0x06015525 RID: 87333 RVA: 0x00835B78 File Offset: 0x00833D78
		[ClientCallable]
		public SiteDesignPrincipalRights Rights { get; set; }

		// Token: 0x06015526 RID: 87334 RVA: 0x00835B81 File Offset: 0x00833D81
		internal SiteDesignPrincipal(string principalName, string displayName, SiteDesignPrincipalRights rights)
		{
			this.PrincipalName = principalName;
			this.DisplayName = displayName;
			this.Rights = rights;
		}
	}
}
