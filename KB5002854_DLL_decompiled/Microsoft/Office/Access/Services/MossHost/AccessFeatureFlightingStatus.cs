using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Access.Services.MossHost;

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
			ULS.SendTraceTag(3486659u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessFeatureFlightingStatus: Failed to get snapshot of configuration for Access feature Id '{0}'. Exception Thrown: {1}", featureId.ToString(), ex.Message);
		}
		ULS.SendTraceTag(3547423u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessFeatureFlightingStatus: Access feature Id '{0}'. Flight is '{1}'.", featureId, flag ? "Active" : "Inactive");
		return flag;
	}

	private static KeyValuePair<string, string>[] GetDefaultContext(AccessFlightingContext context)
	{
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		list.Add(new KeyValuePair<string, string>("user", context.User));
		list.Add(new KeyValuePair<string, string>("tenant", context.Tenant));
		list.Add(new KeyValuePair<string, string>("farm", context.Farm));
		list.Add(new KeyValuePair<string, string>("farmlabel", context.FarmLabel));
		if (!string.IsNullOrEmpty(context.CurrentUILanguage))
		{
			list.Add(new KeyValuePair<string, string>("uilanguage", context.CurrentUILanguage));
		}
		return list.ToArray();
	}
}
