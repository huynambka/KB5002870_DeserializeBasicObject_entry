using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Flighting.Runtime;

internal sealed class VariantConfigurationOnPrem : IVariantConfigurationHandler
{
	private static VariantConfigurationOnPrem _instance = null;

	private static object instanceLock = new object();

	private VariantConfigurationSnapshotOnPrem snapshot;

	public static VariantConfigurationOnPrem Instance
	{
		get
		{
			if (_instance == null)
			{
				lock (instanceLock)
				{
					if (_instance == null)
					{
						_instance = new VariantConfigurationOnPrem();
					}
				}
			}
			return _instance;
		}
	}

	private VariantConfigurationOnPrem()
	{
		ULS.SendTraceTag(6836497u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} Initializing VariantConfigurationOnPrem", FlightHelper.GetCurrentAppDomain());
		snapshot = new VariantConfigurationSnapshotOnPrem();
	}

	public bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, KeyValuePair<string, string>[] extraContext)
	{
		SPFlightRing local = SPFlightRing.Local;
		string text = ((local == null) ? string.Empty : local.FlightingRing);
		ULS.SendTraceTag(18691997u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} Evaluating flight for ring {1}", FlightHelper.GetCurrentAppDomain(), text);
		return ExpFeaturesOnPrem.IsExpFeatureEnabled(featureId, text);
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
