using System;
using System.Globalization;

namespace Microsoft.SharePoint.Administration;

internal static class SPRoutingSchemeFactory
{
	private static StaticMachineRoutingSchemeHandler s_StaticMachineRoutingHandler = new StaticMachineRoutingSchemeHandler();

	private static HealthBasedRoutingSchemeHandler s_HealthBasedRoutingHandler = new HealthBasedRoutingSchemeHandler();

	internal static IRoutingSchemeHandler GetHandler(SPRoutingScheme scheme)
	{
		return scheme switch
		{
			SPRoutingScheme.Default => throw new InvalidOperationException("No handler for default weighting scheme"), 
			SPRoutingScheme.StaticMachineWeight => s_StaticMachineRoutingHandler, 
			SPRoutingScheme.HealthBased => s_HealthBasedRoutingHandler, 
			_ => throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid scheme: {0}", new object[1] { scheme }), "scheme"), 
		};
	}
}
