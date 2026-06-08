using System;
using System.Web;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B19 RID: 2841
	internal class HealthBasedRoutingSchemeHandler : IRoutingSchemeHandler
	{
		// Token: 0x060079F7 RID: 31223 RVA: 0x0038514C File Offset: 0x0038334C
		public double GetRoutingWeight(HttpRequest request, SPRequestManagementSettings settings, SPRoutingMachineInfo machine)
		{
			return settings.RoutingMachineHealth.GetRoutingWeightForMachine(machine);
		}
	}
}
