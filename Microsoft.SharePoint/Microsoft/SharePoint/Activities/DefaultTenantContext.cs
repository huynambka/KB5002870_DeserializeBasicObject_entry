using System;
using Microsoft.SharePoint.MicroService;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000230 RID: 560
	internal class DefaultTenantContext : INotificationTenantContext
	{
		// Token: 0x06001D81 RID: 7553 RVA: 0x001C75FB File Offset: 0x001C57FB
		public string GetTenantId()
		{
			return MicroServiceUtilities.GetMicroserviceSharePointTenantId("notify", null);
		}
	}
}
