using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200020D RID: 525
	[ClientCallableType(ServerTypeId = "FCF15208-795A-4271-B26B-F4D3AD158340", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[DataContract]
	internal sealed class DeleteFacet
	{
		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001C7B RID: 7291 RVA: 0x001C588C File Offset: 0x001C3A8C
		// (set) Token: 0x06001C7C RID: 7292 RVA: 0x001C5894 File Offset: 0x001C3A94
		[ClientCallable(Name = "name")]
		public string Name { get; internal set; }
	}
}
