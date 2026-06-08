using System;
using System.Web;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B18 RID: 2840
	internal class StaticMachineRoutingSchemeHandler : IRoutingSchemeHandler
	{
		// Token: 0x060079F5 RID: 31221 RVA: 0x0038513C File Offset: 0x0038333C
		public double GetRoutingWeight(HttpRequest request, SPRequestManagementSettings settings, SPRoutingMachineInfo machine)
		{
			return machine.StaticWeighting;
		}
	}
}
