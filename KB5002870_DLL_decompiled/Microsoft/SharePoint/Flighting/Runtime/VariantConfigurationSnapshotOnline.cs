using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Search.Platform.Parallax;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Flighting.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class VariantConfigurationSnapshotOnline : VariantConfigurationSnapshot
{
	private object _snippetLock = new object();

	private VariantObjectStore ObjectStore;

	private string User;

	private string SiteSubscriptionId;

	private string CompanyId;

	private HashSet<string> LoadedFlightDataSourceNameSet;

	private ConcurrentDictionary<ExpFeatureId, IExpFeature> RequestedExpFeatures;

	internal override string SnippetForJavaScript
	{
		get
		{
			EnsureClientSnippet();
			return _snippetForJavaScript ?? string.Empty;
		}
	}

	internal override string ClientSnippet
	{
		get
		{
			EnsureClientSnippet();
			return _clientSnippet ?? string.Empty;
		}
	}

	internal override int[] ClientVector
	{
		get
		{
			EnsureClientSnippet();
			return _vector;
		}
	}

	private void EnsureClientSnippet()
	{
		try
		{
			if (_clientSnippet != null)
			{
				return;
			}
			lock (_snippetLock)
			{
				if (_clientSnippet == null)
				{
					GenerateClientSnippet();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6836498u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to get client script due to exception. Message: {0}\tStackTrace: {1}", ex.Message, ex.StackTrace);
		}
	}

	internal VariantConfigurationSnapshotOnline()
	{
	}

	internal VariantConfigurationSnapshotOnline(VariantObjectStore store, KeyValuePair<string, string>[] context)
	{
		if (store == null)
		{
			throw new ArgumentNullException("store");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ObjectStore = store;
		AssignedFlights = new ConcurrentDictionary<string, SPAssignedFlight>(StringComparer.OrdinalIgnoreCase);
		RequestedExpFeatures = new ConcurrentDictionary<ExpFeatureId, IExpFeature>();
		if (!SPKillSwitch.IsActivated(FlightHelper.Cache_Loaded_FlightDataSource_NameSet_KillSwitch, "4/4/2018", "SPEED_Cache_Loaded_FlightDataSource_NameSet_KillSwitch"))
		{
			HashSet<string> loadedFlightDataSourceNameSet = PrecalculatedStatusDict.Instance.GetLoadedFlightDataSourceNameSet();
			if (loadedFlightDataSourceNameSet != null && loadedFlightDataSourceNameSet.Count() > 0)
			{
				LoadedFlightDataSourceNameSet = loadedFlightDataSourceNameSet;
			}
			else
			{
				LoadedFlightDataSourceNameSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (string dataSourceName in ObjectStore.DataSourceNames)
				{
					if (FlightHelper.IsFlightDataSourceName(dataSourceName))
					{
						LoadedFlightDataSourceNameSet.Add(dataSourceName);
					}
				}
			}
		}
		else if (!SPKillSwitch.IsActivated(FlightHelper.SPEED_Flighting_FlightDataSourcesRuntime3KillSwitch, "1/22/2018", "FlightDataSourcesRuntime"))
		{
			LoadedFlightDataSourceNameSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string dataSourceName2 in ObjectStore.DataSourceNames)
			{
				if (FlightHelper.IsFlightDataSourceName(dataSourceName2))
				{
					LoadedFlightDataSourceNameSet.Add(dataSourceName2);
				}
			}
		}
		else
		{
			IEnumerable<string> collection = ObjectStore.DataSourceNames.Where((string dataSourceName) => FlightHelper.IsFlightDataSourceName(dataSourceName));
			LoadedFlightDataSourceNameSet = new HashSet<string>(collection, StringComparer.OrdinalIgnoreCase);
		}
		string name = $"Online: {FlightHelper.GetCurrentAppDomain()} Flighting: Creating variant configuration snapshot";
		using (new SPMonitoredScope(name))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				string contextString = FlightContext.GetContextString(context);
				ULS.SendTraceTag(6836499u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Online: {0} Creating variant configuration snapshot with context: {1}", FlightHelper.GetCurrentAppDomain(), contextString);
			}
			User = FlightContext.GetValue(context, "user");
			SiteSubscriptionId = FlightContext.GetValue(context, "tenant");
			CompanyId = FlightContext.GetValue(context, "CompanyId");
			if (string.IsNullOrWhiteSpace(CompanyId))
			{
				CompanyId = SiteSubscriptionId;
			}
			AddVariantContextValues(context);
		}
	}

	public override T GetExpFeature<T>(ExpFeatureId id, params KeyValuePair<string, string>[] extraContext)
	{
		try
		{
			T feature = PrecalculatedStatusDict.Instance.GetFeature<T>(id);
			if (feature != null)
			{
				return feature;
			}
			string nameById = ExpFeaturesLoader.GetNameById(id);
			_ = string.Empty;
			if (extraContext == null || extraContext.Length == 0)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(6836500u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Requested feature {0} with no extra context. Cache will be used.", nameById);
				}
				return GetFeatureWithCache<T>(id, nameById);
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				string contextString = FlightContext.GetContextString(extraContext);
				ULS.SendTraceTag(6836501u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Requested feature {0} with extra context: {1}. Cache will not be used", nameById, contextString);
			}
			return GetFeatureWithoutCache<T>(id, nameById, extraContext);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6836502u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to get feature {0} due to exception. Message: {1}\tStackTrace: {2}", id, ex.Message, ex.StackTrace);
		}
		return null;
	}

	public override void AssignAllFlights()
	{
		try
		{
			foreach (string item in LoadedFlightDataSourceNameSet)
			{
				AssignFlight(item);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6836503u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to assign all flights due to exception. Message: {0}\tStackTrace: {1}", ex.Message, ex.StackTrace);
		}
	}

	private T GetFeatureWithCache<T>(ExpFeatureId id, string featureName) where T : class, IExpFeature
	{
		T val = null;
		IExpFeature value = null;
		if (RequestedExpFeatures.TryGetValue(id, out value))
		{
			if (value == null)
			{
				string message = $"Feature {id} returned null from cache";
				throw new SystemException(message);
			}
			if (!(value is T val2))
			{
				ULS.SendTraceTag(6836504u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "Feature {0} requests type {1} but got {2} from cache. Make sure the meta type in feature configuration is set to the requested type", id, typeof(T).FullName, value.GetType().FullName);
				return null;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(8185542u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Requested ExpFeature retrieved from cache: {0}", FlightHelper.Serialize(val2));
			}
			return val2;
		}
		EnsureFlightsAssigned(id);
		VariantObjectProvider resolvedObjectProvider = ObjectStore.GetResolvedObjectProvider(featureName);
		val = resolvedObjectProvider.GetObject<T>(featureName);
		if (val == null)
		{
			ULS.SendTraceTag(6836505u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "Feature {0} returned null from variant object provider. Make sure the meta type in feature configuraion is set to the requested type: {1}", id, typeof(T).GetType().FullName);
			return null;
		}
		RequestedExpFeatures[id] = val;
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(8185543u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Requested ExpFeature added to cache: {0}", FlightHelper.Serialize(val));
		}
		FlightHelper.LogActiveFlight(id, val);
		return val;
	}

	private T GetFeatureWithoutCache<T>(ExpFeatureId id, string featureName, KeyValuePair<string, string>[] extraContext) where T : class, IExpFeature
	{
		VariantContext val = ObjectStore.DefaultContext.Clone();
		OverrideExistingVariants(val, extraContext);
		EnsureFlightsAssigned(id, val);
		VariantObjectProvider resolvedObjectProvider = ObjectStore.GetResolvedObjectProvider(featureName, val);
		T val2 = resolvedObjectProvider.GetObject<T>(featureName);
		if (val2 == null)
		{
			ULS.SendTraceTag(6836506u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "Feature {0} returned null from variant object provider with extra context. Make sure the meta type in feature configuraion is set to the requested type: {1}", id, typeof(T).GetType().FullName);
			return null;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(8185544u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Requested ExpFeature with extra context: {0}", FlightHelper.Serialize(val2));
		}
		FlightHelper.LogActiveFlight(id, val2);
		return val2;
	}

	private static void OverrideExistingVariants(VariantContext variantContext, KeyValuePair<string, string>[] extraContext)
	{
		string[] variantNames = variantContext.GetVariantNames();
		IEnumerable<string> second = extraContext.Select((KeyValuePair<string, string> pair) => pair.Key);
		IEnumerable<string> enumerable = variantNames.Intersect(second, StringComparer.OrdinalIgnoreCase);
		foreach (string item in enumerable)
		{
			variantContext.RemoveVariant(item);
		}
		for (int num = 0; num < extraContext.Length; num++)
		{
			KeyValuePair<string, string> keyValuePair = extraContext[num];
			variantContext.AddVariantValue(keyValuePair.Key, keyValuePair.Value);
		}
	}

	private void AddVariantContextValues(KeyValuePair<string, string>[] keyValuePairs)
	{
		for (int i = 0; i < keyValuePairs.Length; i++)
		{
			KeyValuePair<string, string> keyValuePair = keyValuePairs[i];
			string variantName = AdditionalContextKey.GetVariantName(keyValuePair.Key);
			string value = keyValuePair.Value;
			ObjectStore.DefaultContext.AddVariantValue(variantName, value);
		}
	}

	private void EnsureFlightsAssigned(ExpFeatureId id, VariantContext tempVariantContext = null)
	{
		List<string> list = new List<string>();
		list = (SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch") ? FeatureFlightMap.Instance.GetFlightNames(id) : PrecalculatedStatusDict.Instance.GetFlightNames(id));
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose) && (list == null || list.Count < 1))
		{
			ULS.SendTraceTag(36762688u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "EnsureFlightsAssigned flightnames is null or empty for featureid {0}", id);
		}
		List<string> list2 = null;
		List<string> assignedFlightNames = AssignedFlights.Keys.ToList();
		if (tempVariantContext != null)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6836507u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "EnsureFlightsAssigned for feature {0} has temporary variant context, all previously assigned flights will be re-assigned if necessary but result won't be cached: {1}", id, string.Join(",", assignedFlightNames));
			}
			list2 = list;
		}
		else
		{
			list2 = list.Where((string name) => !assignedFlightNames.Contains(name, StringComparer.OrdinalIgnoreCase)).ToList();
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(6836508u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "EnsureFlightsAssigned for feature {0}: user = {1}\tsiteSubscriptionId = {2}\tcompanyId = {3}\tflightNames = {4}\tflightNamesToAssign = {5}", id, User, SiteSubscriptionId, CompanyId, string.Join(",", list), string.Join(",", list2));
		}
		foreach (string item in list2)
		{
			string flightDataSourceName = FlightHelper.GetFlightDataSourceName(item);
			if (!LoadedFlightDataSourceNameSet.Contains(flightDataSourceName))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(6836509u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} Data source {1} was not loaded, ignore. Totally {2} data sources in variant configuration store", FlightHelper.GetCurrentAppDomain(), flightDataSourceName, LoadedFlightDataSourceNameSet.Count);
				}
			}
			else
			{
				AssignFlight(flightDataSourceName, tempVariantContext);
			}
		}
	}

	private void AssignFlight(string dataSourceName, VariantContext tempVariantContext = null)
	{
		string flightName = FlightHelper.GetFlightName(dataSourceName);
		string numberLine = string.Empty;
		FlightStatus flightStatus = FlightStatus.Undefined;
		FlightInfo flightInfo = PrecalculatedStatusDict.Instance.GetFlightInfo(flightName);
		if (flightInfo != null)
		{
			numberLine = flightInfo.NumberLine;
			flightStatus = flightInfo.Status;
		}
		if (flightStatus == FlightStatus.Undefined)
		{
			flightStatus = CalculateFlightStatus(dataSourceName, tempVariantContext, out numberLine);
		}
		if (flightStatus == FlightStatus.Active)
		{
			if (tempVariantContext != null)
			{
				tempVariantContext.AddVariantValue(numberLine, flightName);
			}
			else
			{
				ObjectStore.DefaultContext.AddVariantValue(numberLine, flightName);
			}
		}
		if (tempVariantContext == null)
		{
			AssignedFlights[flightName] = new SPAssignedFlight(numberLine, flightName, flightStatus);
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(6836512u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Flight {0}:{1} is assigned status {2}", numberLine, flightName, flightStatus);
		}
	}

	private FlightStatus CalculateFlightStatus(string dataSourceName, VariantContext tempVariantContext, out string numberLine)
	{
		numberLine = string.Empty;
		VariantObjectProvider val = null;
		if (SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_FlightStatus_Provider_Runtime_KillSwitch, "4/2/2018", "SPEED_AutoReserve_Feature_FlightStatus_Provider_Runtime_KillSwitch"))
		{
			val = ((tempVariantContext == null) ? ObjectStore.GetResolvedObjectProvider(dataSourceName) : ObjectStore.GetResolvedObjectProvider(dataSourceName, tempVariantContext));
		}
		else
		{
			try
			{
				val = ((tempVariantContext == null) ? ObjectStore.GetResolvedObjectProvider(dataSourceName) : ObjectStore.GetResolvedObjectProvider(dataSourceName, tempVariantContext));
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Log_Runtime_KillSwitch, "4/2/2018", "SPEED_AutoReserve_Feature_Log_Runtime_KillSwitch"))
				{
					ULS.SendTraceTag(36762689u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "provider failed to initialize. Message: {0}. StackTrace: {1}", ex.Message, ex.StackTrace);
					val = null;
				}
			}
		}
		if (val == null)
		{
			ULS.SendTraceTag(6836510u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Data source {0} get null provider, ignore", dataSourceName);
			return FlightStatus.Undefined;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
		{
			string text = string.Join(",", from p in ObjectStore.DefaultContext.GetVariants()
				select string.Format("{0} = {1}", p.Key, string.Join(",", p.Value)));
			ULS.SendTraceTag(20018205u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "CalculateFlightStatus - data source {0}, Context values: {1}", dataSourceName, text);
		}
		List<IFlight> list = new List<IFlight>();
		if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_FlightStatus_Runtime_KillSwitch, "4/2/2018", "SPEED_AutoReserve_Feature_FlightStatus_Runtime_KillSwitch"))
		{
			IDictionary<string, IFlight> objectsOfType = val.GetObjectsOfType<IFlight>();
			if (objectsOfType != null && objectsOfType.Count > 0)
			{
				foreach (IFlight value in objectsOfType.Values)
				{
					list.Add(value);
				}
			}
		}
		else
		{
			list = val.GetObjectsOfType<IFlight>().Values.ToList();
		}
		if (list.Count != 1)
		{
			ULS.SendTraceTag(6836511u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Data source {0} returned {1} flight objects, ignore: {2}", dataSourceName, list.Count, string.Join(",", list.Select((IFlight f) => f.Name)));
			return FlightStatus.Undefined;
		}
		FlightStatus flightStatus = FlightStatus.Undefined;
		IFlight flight = list.First();
		if (flight.Enabled)
		{
			RotationHash rotationHash = RotationHash.CreateInstance(flight);
			flightStatus = (rotationHash.ShouldRotate(User, SiteSubscriptionId, CompanyId) ? FlightStatus.Active : FlightStatus.Inactive);
		}
		else
		{
			flightStatus = FlightStatus.Disabled;
		}
		numberLine = flight.NumberLine;
		return flightStatus;
	}
}
