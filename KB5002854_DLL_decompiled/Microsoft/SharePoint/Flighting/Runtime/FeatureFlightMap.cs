using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Search.Platform.Parallax;
using Microsoft.Search.Platform.Parallax.Dom;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Flighting.Runtime;

internal class FeatureFlightMap
{
	private static object LockObject = new object();

	private static FeatureFlightMap MapInstance;

	private Dictionary<ExpFeatureId, List<string>> FeatureToFlightDict;

	private Dictionary<string, List<ExpFeatureId>> FlightToFeatureDict;

	public static FeatureFlightMap Instance
	{
		get
		{
			if (MapInstance == null)
			{
				throw new ArgumentException("MapInstance not initialized");
			}
			return MapInstance;
		}
	}

	public static void Initialize(VariantObjectStoreContainer container)
	{
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		lock (LockObject)
		{
			if (MapInstance != null)
			{
				return;
			}
			try
			{
				MapInstance = new FeatureFlightMap(container);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7890209u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} FeatureFlightMap failed to initialize. Message: {1}. StackTrace: {2}", FlightHelper.GetCurrentAppDomain(), ex.Message, ex.StackTrace);
			}
		}
	}

	private FeatureFlightMap(VariantObjectStoreContainer container)
	{
		FeatureToFlightDict = new Dictionary<ExpFeatureId, List<string>>();
		FlightToFeatureDict = new Dictionary<string, List<ExpFeatureId>>(StringComparer.OrdinalIgnoreCase);
		List<string> definedVariantNames = FlightHelper.GetDefinedVariantNames();
		VariantObjectStore currentSnapshot = container.GetCurrentSnapshot();
		IStore dom = DomProvider.Default.GetDom(currentSnapshot);
		Array enumValues = typeof(ExpFeatureId).GetEnumValues();
		foreach (ExpFeatureId item in enumValues)
		{
			try
			{
				string nameById = ExpFeaturesLoader.GetNameById(item);
				IEnumerable<KeyValuePair<string, string>> variantFilters = FlightHelper.GetVariantFilters(dom, nameById);
				IEnumerable<KeyValuePair<string, string>> source = variantFilters.Where((KeyValuePair<string, string> filter) => !definedVariantNames.Contains(filter.Key, StringComparer.OrdinalIgnoreCase));
				List<string> list = source.Select((KeyValuePair<string, string> filter) => filter.Value).ToList();
				FeatureToFlightDict[item] = list;
				foreach (string item2 in list)
				{
					if (!FlightToFeatureDict.ContainsKey(item2))
					{
						FlightToFeatureDict[item2] = new List<ExpFeatureId>();
					}
					FlightToFeatureDict[item2].Add(item);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7890210u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} FeatureFlightMap: failed to initialize for feature {1}. Message: {2}. StackTrace: {3}", FlightHelper.GetCurrentAppDomain(), item, ex.Message, ex.StackTrace);
			}
		}
		LogFeatureToFlightMap(FeatureToFlightDict);
	}

	public List<string> GetFlightNames(ExpFeatureId id)
	{
		return FeatureToFlightDict[id];
	}

	public List<ExpFeatureId> GetFeatureIds(string flightName)
	{
		if (string.IsNullOrWhiteSpace(flightName))
		{
			throw new ArgumentException("flightName is null or white space");
		}
		List<ExpFeatureId> list = null;
		if (FlightToFeatureDict.ContainsKey(flightName))
		{
			return FlightToFeatureDict[flightName];
		}
		return new List<ExpFeatureId>();
	}

	private static void LogFeatureToFlightMap(Dictionary<ExpFeatureId, List<string>> featureToFlightDict)
	{
		IEnumerable<string> values = featureToFlightDict.Select((KeyValuePair<ExpFeatureId, List<string>> entry) => string.Format("{0}:{1}", entry.Key, string.Join(",", entry.Value)));
		FlightHelper.LogLongListToMultipleLines("Feature->Flight", values, ULSTraceLevel.Verbose);
	}
}
