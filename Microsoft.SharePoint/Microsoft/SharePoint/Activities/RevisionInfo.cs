using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000203 RID: 515
	[ClientCallableType(ServerTypeId = "93DC3A83-4670-4222-89BB-219F0280D1B9", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal sealed class RevisionInfo
	{
		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06001C4F RID: 7247 RVA: 0x001C571B File Offset: 0x001C391B
		// (set) Token: 0x06001C50 RID: 7248 RVA: 0x001C5723 File Offset: 0x001C3923
		[ClientCallableProperty(Name = "id")]
		public string Id { get; internal set; }
	}
}
