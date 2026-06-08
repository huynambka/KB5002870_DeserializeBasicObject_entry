using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class VariantConfigurationSnapshotOnPremNoFarm : VariantConfigurationSnapshot
{
	internal override string SnippetForJavaScript => _snippetForJavaScript ?? string.Empty;

	internal override string ClientSnippet => _clientSnippet ?? string.Empty;

	internal override int[] ClientVector => _vector;

	internal VariantConfigurationSnapshotOnPremNoFarm()
	{
		ULS.SendTraceTag(18692001u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "Creating onprem nofarm snapshot");
		AssignedFlights = new Dictionary<string, SPAssignedFlight>(StringComparer.OrdinalIgnoreCase);
		GenerateClientSnippet();
	}

	public override void AssignAllFlights()
	{
		ULS.SendTraceTag(18692002u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "OnPremNoFarm: AssignAllFlights");
	}

	public override T GetExpFeature<T>(ExpFeatureId id, params KeyValuePair<string, string>[] extraContext)
	{
		string flightRingFromRegistry = FlightHelper.GetFlightRingFromRegistry();
		ULS.SendTraceTag(18692003u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} Evaluating flight for ring {1}", FlightHelper.GetCurrentAppDomain(), flightRingFromRegistry);
		bool enabled = ExpFeaturesOnPrem.IsExpFeatureEnabled(id, flightRingFromRegistry);
		object obj = new SPExpFeatureOnPrem(id.FastToString(), enabled);
		return obj as T;
	}
}
