using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000214 RID: 532
	[ClientCallableType(ServerTypeId = "94E19CA3-4597-40D6-A4C1-85088CC69D06", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[DataContract]
	internal sealed class InDocFacet
	{
		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001CA2 RID: 7330 RVA: 0x001C59D4 File Offset: 0x001C3BD4
		// (set) Token: 0x06001CA3 RID: 7331 RVA: 0x001C59DC File Offset: 0x001C3BDC
		[ClientCallable(Name = "contentId")]
		[DataMember]
		public string ContentId { get; internal set; }

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001CA4 RID: 7332 RVA: 0x001C59E5 File Offset: 0x001C3BE5
		// (set) Token: 0x06001CA5 RID: 7333 RVA: 0x001C59ED File Offset: 0x001C3BED
		[ClientCallable(Name = "navigationId")]
		[DataMember]
		public string NavigationId { get; internal set; }
	}
}
