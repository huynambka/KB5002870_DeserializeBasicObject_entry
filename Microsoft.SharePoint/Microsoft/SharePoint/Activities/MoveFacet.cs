using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200020F RID: 527
	[ClientCallableType(ServerTypeId = "3E303735-6998-4A90-8013-1D54403DDC11", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[DataContract]
	internal sealed class MoveFacet
	{
		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06001C7F RID: 7295 RVA: 0x001C58AD File Offset: 0x001C3AAD
		// (set) Token: 0x06001C80 RID: 7296 RVA: 0x001C58B5 File Offset: 0x001C3AB5
		[ClientCallable(Name = "to")]
		public SPResourcePath To { get; internal set; }

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06001C81 RID: 7297 RVA: 0x001C58BE File Offset: 0x001C3ABE
		// (set) Token: 0x06001C82 RID: 7298 RVA: 0x001C58C6 File Offset: 0x001C3AC6
		[ClientCallable(Name = "from")]
		public SPResourcePath From { get; internal set; }
	}
}
