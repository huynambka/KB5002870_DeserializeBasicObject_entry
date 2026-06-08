using System;
using System.Web;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B17 RID: 2839
	internal interface IRoutingSchemeHandler
	{
		// Token: 0x060079F4 RID: 31220
		double GetRoutingWeight(HttpRequest request, SPRequestManagementSettings settings, SPRoutingMachineInfo machine);
	}
}
