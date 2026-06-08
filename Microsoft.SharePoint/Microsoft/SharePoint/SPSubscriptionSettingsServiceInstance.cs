using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F1D RID: 7965
	[Guid("BE5FC429-DEE2-488a-BF6F-BA808FDC2C3B")]
	internal sealed class SPSubscriptionSettingsServiceInstance : SPIisWebServiceInstance
	{
		// Token: 0x06013BFE RID: 80894 RVA: 0x007A9951 File Offset: 0x007A7B51
		public SPSubscriptionSettingsServiceInstance()
		{
		}

		// Token: 0x06013BFF RID: 80895 RVA: 0x007A9959 File Offset: 0x007A7B59
		internal SPSubscriptionSettingsServiceInstance(string name, SPServer server, SPSubscriptionSettingsService service)
			: base(server, service)
		{
		}

		// Token: 0x17005F59 RID: 24409
		// (get) Token: 0x06013C00 RID: 80896 RVA: 0x007A9963 File Offset: 0x007A7B63
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SubscriptionSettingsServiceTypeName", new object[0]);
			}
		}

		// Token: 0x06013C01 RID: 80897 RVA: 0x007A9975 File Offset: 0x007A7B75
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return SPServerRole.SingleServerFarm == serverRole || SPServerRole.Application == serverRole || SPServerRole.WebFrontEnd == serverRole;
		}
	}
}
