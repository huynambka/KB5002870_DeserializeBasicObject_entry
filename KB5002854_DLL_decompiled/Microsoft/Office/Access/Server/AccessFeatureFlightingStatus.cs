using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Access.Server;

internal class AccessFeatureFlightingStatus : IAccessFeatureFlightingStatus
{
	public bool IsFeatureFlighted(AccessFeatureId featureId)
	{
		AccessFlightingContext context = AccessFlightingContext.CreateAccessFlightingContext();
		bool flag;
		try
		{
			VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(GetDefaultContext(context));
			IExpFeatureToggle expFeature = newSnapshot.GetExpFeature<IExpFeatureToggle>(featureId.ToExpFeatureId(), new KeyValuePair<string, string>[0]);
			flag = expFeature.Enabled;
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(5275746u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessFeatureFlightingStatus: Failed to get snapshot of configuration for Access feature Id '{0}'. Exception Thrown: {1}", featureId.ToString(), ex.Message);
		}
		ULS.SendTraceTag(5275747u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Monitorable, "AccessFeatureFlightingStatus: Access feature Id '{0}'. Flight is '{1}'.", featureId, flag ? "Active" : "Inactive");
		return flag;
	}

	private static KeyValuePair<string, string>[] GetDefaultContext(AccessFlightingContext context)
	{
		return new KeyValuePair<string, string>[3]
		{
			new KeyValuePair<string, string>("user", context.User),
			new KeyValuePair<string, string>("tenant", context.Tenant),
			new KeyValuePair<string, string>("farm", context.Farm)
		};
	}
}
