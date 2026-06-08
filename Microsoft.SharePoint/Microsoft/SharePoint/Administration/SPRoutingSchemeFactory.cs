using System;
using System.Globalization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B1A RID: 2842
	internal static class SPRoutingSchemeFactory
	{
		// Token: 0x060079F9 RID: 31225 RVA: 0x00385164 File Offset: 0x00383364
		internal static IRoutingSchemeHandler GetHandler(SPRoutingScheme scheme)
		{
			switch (scheme)
			{
			case SPRoutingScheme.Default:
				throw new InvalidOperationException("No handler for default weighting scheme");
			case SPRoutingScheme.StaticMachineWeight:
				return SPRoutingSchemeFactory.s_StaticMachineRoutingHandler;
			case SPRoutingScheme.HealthBased:
				return SPRoutingSchemeFactory.s_HealthBasedRoutingHandler;
			default:
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid scheme: {0}", new object[] { scheme }), "scheme");
			}
		}

		// Token: 0x04004543 RID: 17731
		private static StaticMachineRoutingSchemeHandler s_StaticMachineRoutingHandler = new StaticMachineRoutingSchemeHandler();

		// Token: 0x04004544 RID: 17732
		private static HealthBasedRoutingSchemeHandler s_HealthBasedRoutingHandler = new HealthBasedRoutingSchemeHandler();
	}
}
