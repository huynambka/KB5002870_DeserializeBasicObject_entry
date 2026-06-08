using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001659 RID: 5721
	[SubsetCallableType]
	[ClientCallableType(ServerTypeId = "{1D940081-60CB-44CB-8415-334EF96369CA}", ValueObject = true, Name = "ProvisionedMigrationQueueInfo")]
	public class SPProvisionedMigrationQueueInfo
	{
		// Token: 0x170046F0 RID: 18160
		// (get) Token: 0x0600E86C RID: 59500 RVA: 0x005B1AEE File Offset: 0x005AFCEE
		// (set) Token: 0x0600E86D RID: 59501 RVA: 0x005B1AF6 File Offset: 0x005AFCF6
		[ClientCallable]
		public Uri JobQueueUri { get; set; }
	}
}
