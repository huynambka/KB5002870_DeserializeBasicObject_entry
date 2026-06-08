using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000202 RID: 514
	[ClientCallableType(ServerTypeId = "A0E5DE75-4D0A-40EC-A5B3-A150696207D9", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal sealed class RevisionSetFacet
	{
		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06001C4A RID: 7242 RVA: 0x001C56F1 File Offset: 0x001C38F1
		// (set) Token: 0x06001C4B RID: 7243 RVA: 0x001C56F9 File Offset: 0x001C38F9
		[ClientCallableProperty(Name = "revisions")]
		public List<RevisionInfo> Revisions { get; internal set; }

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06001C4C RID: 7244 RVA: 0x001C5702 File Offset: 0x001C3902
		// (set) Token: 0x06001C4D RID: 7245 RVA: 0x001C570A File Offset: 0x001C390A
		[ClientCallableProperty(Name = "author")]
		public ActivityClientIdentity Author { get; internal set; }
	}
}
