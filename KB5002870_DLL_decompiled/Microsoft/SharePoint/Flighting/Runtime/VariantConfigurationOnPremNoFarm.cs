using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Flighting.Runtime;

internal sealed class VariantConfigurationOnPremNoFarm : IVariantConfigurationHandler
{
	private static VariantConfigurationOnPremNoFarm _instance = null;

	private static object instanceLock = new object();

	private VariantConfigurationSnapshotOnPremNoFarm snapshot;

	public static VariantConfigurationOnPremNoFarm Instance
	{
		get
		{
			if (_instance == null)
			{
				lock (instanceLock)
				{
					if (_instance == null)
					{
						_instance = new VariantConfigurationOnPremNoFarm();
					}
				}
			}
			return _instance;
		}
	}

	private VariantConfigurationOnPremNoFarm()
	{
		ULS.SendTraceTag(18691998u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} Initializing VariantConfigurationOnPremNoFarm", FlightHelper.GetCurrentAppDomain());
		snapshot = new VariantConfigurationSnapshotOnPremNoFarm();
	}

	public bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, KeyValuePair<string, string>[] extraContext)
	{
		string flightRingFromRegistry = FlightHelper.GetFlightRingFromRegistry();
		ULS.SendTraceTag(18691999u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} Evaluating flight for ring {1}", FlightHelper.GetCurrentAppDomain(), flightRingFromRegistry);
		return ExpFeaturesOnPrem.IsExpFeatureEnabled(featureId, flightRingFromRegistry);
	}

	public T GetExpFeature<T>(SPContext spContext, ExpFeatureId featureId, params KeyValuePair<string, string>[] extraContext) where T : class, IExpFeature
	{
		return snapshot.GetExpFeature<T>(featureId, extraContext);
	}

	public VariantConfigurationSnapshot GetGlobalSnapshot()
	{
		return snapshot;
	}

	public VariantConfigurationSnapshot GetNewSnapshot(KeyValuePair<string, string>[] context, params KeyValuePair<string, string>[] extraContext)
	{
		return GetGlobalSnapshot();
	}

	public VariantConfigurationSnapshot GetDefaultSnapshot(SPContext spContext)
	{
		return GetGlobalSnapshot();
	}

	public bool Refresh()
	{
		return true;
	}
}
