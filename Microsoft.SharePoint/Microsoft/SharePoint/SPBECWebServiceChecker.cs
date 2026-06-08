using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02001D02 RID: 7426
	internal class SPBECWebServiceChecker : SPCapabilityChecker
	{
		// Token: 0x1700593A RID: 22842
		// (get) Token: 0x060125DB RID: 75227 RVA: 0x0070C5EA File Offset: 0x0070A7EA
		public override Guid CapabilityID
		{
			get
			{
				return WellknownCapabilityID.BECWebServiceCapabilityID;
			}
		}

		// Token: 0x060125DC RID: 75228 RVA: 0x0070C5F4 File Offset: 0x0070A7F4
		public override IEnumerable<string> GetMissingServiceDependencyNames(SPWeb hostWeb)
		{
			SPServiceContext context = SPServiceContext.GetContext(hostWeb.Site);
			if (context == null || (SPBECWebServiceApplicationProxy.GetServiceApplicationProxy(context) == null && SPOnlineApplicationPrincipalManagementServiceApplicationProxy.GetServiceApplicationProxy(context) == null))
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "BecOrOnlineAppPrincipalManagementServiceApplicationProxyTypeName", new object[0]);
				return new List<string> { @string };
			}
			return new List<string>();
		}
	}
}
