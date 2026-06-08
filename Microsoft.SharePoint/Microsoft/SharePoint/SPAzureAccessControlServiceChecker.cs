using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02001D01 RID: 7425
	internal class SPAzureAccessControlServiceChecker : SPCapabilityChecker
	{
		// Token: 0x17005939 RID: 22841
		// (get) Token: 0x060125D8 RID: 75224 RVA: 0x0070C581 File Offset: 0x0070A781
		public override Guid CapabilityID
		{
			get
			{
				return WellknownCapabilityID.AzureAccessControlServiceCapabilityID;
			}
		}

		// Token: 0x060125D9 RID: 75225 RVA: 0x0070C588 File Offset: 0x0070A788
		public override IEnumerable<string> GetMissingServiceDependencyNames(SPWeb hostWeb)
		{
			SPServiceContext context = SPServiceContext.GetContext(hostWeb.Site);
			if (context == null || SPAzureAccessControlServiceApplicationProxy.GetServiceApplicationProxy(context) == null)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AzureAccessControlServiceApplicationProxyTypeName", new object[0]);
				return new List<string> { @string };
			}
			return new List<string>();
		}
	}
}
