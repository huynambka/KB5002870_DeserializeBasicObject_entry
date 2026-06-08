using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Search.Platform.Parallax;
using Microsoft.Search.Platform.Parallax.Dom;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Flighting.Runtime;

internal class PrecalculatedStatusDict
{
	private static object LockObject = new object();

	private static PrecalculatedStatusDict DictInstance;

	internal static readonly Guid FoRUPNCustomerSetKillSwitch = new Guid("06a61787-37a1-4b92-9888-c33e2a48af2d");

	internal static readonly Guid FlightReloadPerformanceImprovementKillSwitch = new Guid("de31acd3-e108-40b1-b527-fb9aa77bc0dd");

	private VariantObjectStoreContainer Container;

	private Dictionary<string, FlightInfo> FlightInfoDict;

	private Dictionary<ExpFeatureId, IExpFeature> FeatureDict;

	private Dictionary<string, List<string>> ProdCustomerSetMemberDict;

	private Dictionary<ExpFeatureId, bool> FeatureFarmOnlyFlagDict;

	private Dictionary<string, string> FarmContextDict;

	private Dictionary<ExpFeatureId, List<string>> FeatureToFlightDict;

	private Dictionary<string, List<ExpFeatureId>> FlightToFeatureDict;

	private Dictionary<string, ExpFeatureId> FeatureNameToFeatureIdDict;

	private HashSet<string> LoadedFlightDataSourceNameSet;

	public static PrecalculatedStatusDict Instance
	{
		get
		{
			if (DictInstance == null)
			{
				throw new ArgumentException("DictInstance not initialized");
			}
			return DictInstance;
		}
	}

	private PrecalculatedStatusDict(VariantObjectStoreContainer container)
	{
		Container = container;
		FlightInfoDict = new Dictionary<string, FlightInfo>(StringComparer.OrdinalIgnoreCase);
		FeatureDict = new Dictionary<ExpFeatureId, IExpFeature>();
		FeatureFarmOnlyFlagDict = new Dictionary<ExpFeatureId, bool>();
		FarmContextDict = FlightContext.GetFarmContext();
		ProdCustomerSetMemberDict = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
		FeatureToFlightDict = new Dictionary<ExpFeatureId, List<string>>();
		FeatureNameToFeatureIdDict = new Dictionary<string, ExpFeatureId>(StringComparer.OrdinalIgnoreCase);
		FlightToFeatureDict = new Dictionary<string, List<ExpFeatureId>>(StringComparer.OrdinalIgnoreCase);
		List<string> definedVariantNames = FlightHelper.GetDefinedVariantNames();
		VariantObjectStore currentSnapshot = Container.GetCurrentSnapshot();
		IStore dom = DomProvider.Default.GetDom(currentSnapshot);
		Array enumValues = typeof(ExpFeatureId).GetEnumValues();
		AddFarmContext(currentSnapshot, FarmContextDict);
		IDictionary<string, IEnumerable<KeyValuePair<string, string>>> dictionary = null;
		if (!SPKillSwitch.IsActivated(FlightReloadPerformanceImprovementKillSwitch, "11/21/2017", "SPEED_FlightReloadPerformanceImprovementKillSwitch"))
		{
			dictionary = FlightHelper.GetAllVariantFilters(dom);
		}
		foreach (ExpFeatureId item in enumValues)
		{
			string nameById = ExpFeaturesLoader.GetNameById(item);
			IEnumerable<KeyValuePair<string, string>> enumerable = null;
			enumerable = (SPKillSwitch.IsActivated(FlightReloadPerformanceImprovementKillSwitch, "11/21/2017", "SPEED_FlightReloadPerformanceImprovementKillSwitch") ? FlightHelper.GetVariantFilters(dom, nameById) : dictionary[nameById.ToLowerInvariant()]);
			IEnumerable<KeyValuePair<string, string>> variantFilters = enumerable.Where((KeyValuePair<string, string> filter) => definedVariantNames.Contains(filter.Key, StringComparer.OrdinalIgnoreCase));
			if (FlightHelper.HasOnlyFarmVariants(variantFilters))
			{
				FeatureDict[item] = ResolveFeature(currentSnapshot, item);
				FeatureFarmOnlyFlagDict[item] = true;
			}
			else
			{
				FeatureDict[item] = null;
				FeatureFarmOnlyFlagDict[item] = false;
			}
			if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
			{
				if (!FeatureToFlightDict.ContainsKey(item))
				{
					FeatureToFlightDict.Add(item, FeatureFlightMap.Instance.GetFlightNames(item));
				}
				foreach (string flightName in FeatureFlightMap.Instance.GetFlightNames(item))
				{
					if (!FlightToFeatureDict.ContainsKey(flightName))
					{
						FlightToFeatureDict.Add(flightName, new List<ExpFeatureId> { item });
					}
					else
					{
						FlightToFeatureDict[flightName].Add(item);
					}
				}
				if (!FeatureNameToFeatureIdDict.ContainsKey(nameById))
				{
					FeatureNameToFeatureIdDict.Add(nameById, item);
				}
			}
			if (SPKillSwitch.IsActivated(FlightHelper.Cache_Loaded_FlightDataSource_NameSet_KillSwitch, "4/4/2018", "SPEED_Cache_Loaded_FlightDataSource_NameSet_KillSwitch"))
			{
				continue;
			}
			LoadedFlightDataSourceNameSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string dataSourceName in currentSnapshot.DataSourceNames)
			{
				if (FlightHelper.IsFlightDataSourceName(dataSourceName))
				{
					LoadedFlightDataSourceNameSet.Add(dataSourceName);
				}
			}
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
		{
			LogInitialFeatures(FeatureDict);
			LogFeatureFarmOnlyFlags(FeatureFarmOnlyFlagDict);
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
			if (DictInstance != null)
			{
				return;
			}
			try
			{
				DictInstance = new PrecalculatedStatusDict(container);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7935835u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} PrecalculatedStatusDict failed to initialize. Message: {1}. StackTrace: {2}", FlightHelper.GetCurrentAppDomain(), ex.Message, ex.StackTrace);
			}
		}
	}

	public FlightInfo GetFlightInfo(string flightName)
	{
		return GetFlightInfo(FlightInfoDict, flightName);
	}

	public T GetFeature<T>(ExpFeatureId featureId) where T : class
	{
		T val = null;
		IExpFeature expFeature = FeatureDict[featureId];
		if (expFeature != null)
		{
			val = expFeature as T;
			if (val == null)
			{
				ULS.SendTraceTag(7935836u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "PrecalculatedStatusDict GetFeature: Feature {0} returns '{1}' but cannot be converted to type {2}", featureId, FlightHelper.Serialize(expFeature), typeof(T).FullName);
			}
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(7935837u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "PrecalculatedStatusDict GetFeature: Feature {0} returns result '{1}'", featureId, FlightHelper.Serialize(val));
		}
		return val;
	}

	public void Refresh(List<string> flightNamesLoaded, List<string> flightNamesUnloaded, Dictionary<string, string> featuresLoaded)
	{
		if (flightNamesLoaded == null)
		{
			throw new ArgumentNullException("flightNamesLoaded");
		}
		if (flightNamesUnloaded == null)
		{
			throw new ArgumentNullException("flightNamesUnloaded");
		}
		if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch") && featuresLoaded == null)
		{
			throw new ArgumentNullException("featuresLoaded");
		}
		bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose);
		try
		{
			Dictionary<string, string> farmContext = FlightContext.GetFarmContext();
			bool flag2 = FlightContext.IsFarmContextChanged(FarmContextDict, farmContext);
			if (!flightNamesLoaded.Any() && !flightNamesUnloaded.Any() && !flag2 && !featuresLoaded.Any())
			{
				if (flag)
				{
					ULS.SendTraceTag(7935838u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict refresh done with no action", FlightHelper.GetCurrentAppDomain());
				}
				return;
			}
			if (flag)
			{
				ULS.SendTraceTag(7935839u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict before refresh: flightInfoCount={1} with farm context '{2}', isFarmContextChanged={3}", FlightHelper.GetCurrentAppDomain(), FlightInfoDict.Count(), FlightContext.GetContextString(FarmContextDict.ToArray()), flag2);
			}
			List<string> source = FlightInfoDict.Keys.ToList();
			List<string> list = source.Where((string name) => !flightNamesUnloaded.Contains(name, StringComparer.OrdinalIgnoreCase)).ToList();
			List<string> list2 = flightNamesLoaded;
			if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
			{
				UpdateFeatureFightDict(featuresLoaded);
			}
			if (flag2 && list.Any())
			{
				list2 = list2.Union(list).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
				if (flag)
				{
					ULS.SendTraceTag(7935840u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict refresh: toally {1} flight(s) will be recalculated including {2} remaining flight(s)", FlightHelper.GetCurrentAppDomain(), list2.Count(), list.Count());
				}
			}
			VariantObjectStore currentSnapshot = Container.GetCurrentSnapshot();
			AddFarmContext(currentSnapshot, farmContext);
			Dictionary<string, FlightInfo> dictionary = RefreshFlightInfoDict(FlightInfoDict, currentSnapshot, flightNamesUnloaded, list2);
			AddFlightStatusContext(currentSnapshot, dictionary.Values);
			List<string> affectedFlightNames = list2.Union(flightNamesUnloaded).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
			Dictionary<ExpFeatureId, IExpFeature> featureDict = RefreshFeatureDict(FeatureDict, currentSnapshot, affectedFlightNames, dictionary, FeatureFarmOnlyFlagDict);
			if (!SPKillSwitch.IsActivated(FlightHelper.Cache_Loaded_FlightDataSource_NameSet_KillSwitch, "4/4/2018", "SPEED_Cache_Loaded_FlightDataSource_NameSet_KillSwitch"))
			{
				UpdateLoadedFlightDataSourceNameSet(currentSnapshot);
			}
			FlightInfoDict = dictionary;
			FeatureDict = featureDict;
			FarmContextDict = farmContext;
			if (flag)
			{
				ULS.SendTraceTag(7935841u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict after refresh: flightInfoCount={1} with farm context '{2}'", FlightHelper.GetCurrentAppDomain(), FlightInfoDict.Count(), FlightContext.GetContextString(FarmContextDict.ToArray()));
			}
		}
		catch (Exception ex)
		{
			if (SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Refresh_Runtime_KillSwitch, "3/29/2018", "AutoReserve_Feature_Refresh_Runtime_KillSwitch"))
			{
				FlightInfoDict = new Dictionary<string, FlightInfo>(StringComparer.OrdinalIgnoreCase);
				FeatureDict = new Dictionary<ExpFeatureId, IExpFeature>();
			}
			if (SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Refresh_Runtime1_KillSwitch, "3/29/2018", "AutoReserve_Feature_Refresh_Runtime1_KillSwitch"))
			{
				FarmContextDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			}
			ULS.SendTraceTag(7935842u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} PrecalculatedStatusDict refresh failed, clean all precalculated results to fall back to normal calculation on demand. Message: {1}. StackTrace: {2}", FlightHelper.GetCurrentAppDomain(), ex.Message, ex.StackTrace);
		}
	}

	internal void RefreshProdCustomerSet(List<SPProdCustomerSet> prodCustomerSetsToLoad, List<string> prodCustomerSetNamesToUnload)
	{
		if (prodCustomerSetsToLoad == null)
		{
			throw new ArgumentNullException("prodCustomerSetsToLoad");
		}
		if (prodCustomerSetNamesToUnload == null)
		{
			throw new ArgumentNullException("prodCustomerSetNamesToUnload");
		}
		bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose);
		if (!prodCustomerSetsToLoad.Any() && !prodCustomerSetNamesToUnload.Any())
		{
			if (flag)
			{
				ULS.SendTraceTag(21760156u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict RefreshProdCustomerSet done with no action", FlightHelper.GetCurrentAppDomain());
			}
			return;
		}
		if (flag)
		{
			ULS.SendTraceTag(21760157u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict RefreshProdCustomerSet - load {1} groups, unload {2} groups", FlightHelper.GetCurrentAppDomain(), prodCustomerSetsToLoad.Count, prodCustomerSetNamesToUnload.Count);
		}
		try
		{
			if (flag)
			{
				ULS.SendTraceTag(21760158u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict before RefreshProdCustomerSet - current ProdCustomerSetMemberDict count {1}", FlightHelper.GetCurrentAppDomain(), ProdCustomerSetMemberDict.Count);
			}
			Dictionary<string, List<string>> prodCustomerSetMemberDict = RefreshProdCustomerSetMemberDict(ProdCustomerSetMemberDict, prodCustomerSetsToLoad, prodCustomerSetNamesToUnload);
			ProdCustomerSetMemberDict = prodCustomerSetMemberDict;
			if (flag)
			{
				ULS.SendTraceTag(21760159u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict after RefreshProdCustomerSet - current ProdCustomerSetMemberDict count {1}", FlightHelper.GetCurrentAppDomain(), ProdCustomerSetMemberDict.Count);
			}
		}
		catch (Exception ex)
		{
			ProdCustomerSetMemberDict = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
			ULS.SendTraceTag(21760160u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} PrecalculatedStatusDict RefreshProdCustomerSet failed, clean all precalculated results to fall back to normal calculation on demand. Message: {1}. StackTrace: {2}", FlightHelper.GetCurrentAppDomain(), ex.Message, ex.StackTrace);
		}
	}

	internal static Dictionary<string, List<string>> RefreshProdCustomerSetMemberDict(Dictionary<string, List<string>> oldProdCustomerSetMemberDict, List<SPProdCustomerSet> prodCustomerSetsToLoad, List<string> prodCustomerSetNamesToUnload)
	{
		bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose);
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
		CopyDictWithList(oldProdCustomerSetMemberDict, dictionary);
		foreach (SPProdCustomerSet item in prodCustomerSetsToLoad)
		{
			string prodCustomerSetMemberList = item.ProdCustomerSetMemberList;
			List<string> list = prodCustomerSetMemberList.Split(',').ToList();
			foreach (string item2 in list)
			{
				if (dictionary.ContainsKey(item2))
				{
					if (!dictionary[item2].Contains(item.Name))
					{
						if (flag)
						{
							ULS.SendTraceTag(21760161u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict RefreshProdCustomerSetMemberDict - load group {1} for existing member {2}", FlightHelper.GetCurrentAppDomain(), item.Name, item2);
						}
						dictionary[item2].Add(item.Name);
					}
				}
				else
				{
					if (flag)
					{
						ULS.SendTraceTag(21760162u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict RefreshProdCustomerSetMemberDict - load group {1} for new member {2}", FlightHelper.GetCurrentAppDomain(), item.Name, item2);
					}
					dictionary.Add(item2, new List<string> { item.Name });
				}
			}
			foreach (string item3 in dictionary.Keys.ToList())
			{
				if (!list.Contains(item3) && dictionary[item3].Contains(item.Name))
				{
					if (flag)
					{
						ULS.SendTraceTag(21760163u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict RefreshProdCustomerSetMemberDict - unload member {1} from group {2}", FlightHelper.GetCurrentAppDomain(), item3, item.Name);
					}
					dictionary.Remove(item3);
				}
			}
		}
		foreach (string item4 in dictionary.Keys.ToList())
		{
			List<string> list2 = dictionary[item4];
			foreach (string item5 in prodCustomerSetNamesToUnload)
			{
				if (list2.Contains(item5))
				{
					if (flag)
					{
						ULS.SendTraceTag(21760192u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict RefreshProdCustomerSetMemberDict - unload group {1} for member {2}", FlightHelper.GetCurrentAppDomain(), item5, item4);
					}
					dictionary[item4].Remove(item5);
					if (dictionary[item4].Count == 0)
					{
						dictionary.Remove(item4);
					}
				}
			}
		}
		return dictionary;
	}

	public List<string> GetProdCustomerSetsforMember(string member)
	{
		if (ProdCustomerSetMemberDict.Count > 0 && ProdCustomerSetMemberDict.ContainsKey(member))
		{
			return ProdCustomerSetMemberDict[member];
		}
		return new List<string>();
	}

	private Dictionary<ExpFeatureId, IExpFeature> RefreshFeatureDict(Dictionary<ExpFeatureId, IExpFeature> oldFeatureDict, VariantObjectStore objectStore, List<string> affectedFlightNames, Dictionary<string, FlightInfo> newFlightInfoDict, Dictionary<ExpFeatureId, bool> featureFarmOnlyFlagDict)
	{
		if (!affectedFlightNames.Any())
		{
			return oldFeatureDict;
		}
		List<ExpFeatureId> affectedFeatureIds = GetAffectedFeatureIds(affectedFlightNames);
		if (!affectedFeatureIds.Any())
		{
			return oldFeatureDict;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(7935843u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} RefreshFeatureDict refresh: totally {1} feature(s) will be recalcuated", FlightHelper.GetCurrentAppDomain(), affectedFeatureIds.Count());
		}
		Dictionary<ExpFeatureId, IExpFeature> dictionary = new Dictionary<ExpFeatureId, IExpFeature>();
		CopyDict(oldFeatureDict, dictionary);
		if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Refresh_Feature_Runtime_KillSwitch, "4/2/2018", "SPEED_AutoReserve_Refresh_Feature_Runtime_KillSwitch"))
		{
			Exception ex = null;
			foreach (ExpFeatureId item in affectedFeatureIds)
			{
				try
				{
					RefreshFeature(dictionary, objectStore, newFlightInfoDict, featureFarmOnlyFlagDict, item);
				}
				catch (Exception ex2)
				{
					if (ex == null)
					{
						ex = ex2;
					}
					if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Log_Runtime_KillSwitch, "4/2/2018", "SPEED_AutoReserve_Feature_Log_Runtime_KillSwitch"))
					{
						ULS.SendTraceTag(36762656u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Unable to refresh feature {0} failed to initialize. Message: {1}. StackTrace: {2}", item, ex2.Message, ex2.StackTrace);
					}
				}
			}
			if (ex != null)
			{
				throw ex;
			}
		}
		else
		{
			foreach (ExpFeatureId item2 in affectedFeatureIds)
			{
				RefreshFeature(dictionary, objectStore, newFlightInfoDict, featureFarmOnlyFlagDict, item2);
			}
		}
		return dictionary;
	}

	private static Dictionary<string, FlightInfo> RefreshFlightInfoDict(Dictionary<string, FlightInfo> oldFlightInfoDict, VariantObjectStore objectStore, List<string> flightNamesUnloaded, List<string> flightNamesToRecalculate)
	{
		Dictionary<string, FlightInfo> dictionary = new Dictionary<string, FlightInfo>(StringComparer.OrdinalIgnoreCase);
		CopyDict(oldFlightInfoDict, dictionary);
		if (flightNamesUnloaded.Any())
		{
			RemoveUnloadedFlights(dictionary, flightNamesUnloaded);
		}
		if (flightNamesToRecalculate.Any())
		{
			IStore dom = DomProvider.Default.GetDom(objectStore);
			foreach (string item in flightNamesToRecalculate)
			{
				RefreshFlightInfo(dictionary, objectStore, dom, item);
			}
		}
		return dictionary;
	}

	private void RefreshFeature(Dictionary<ExpFeatureId, IExpFeature> featureDict, VariantObjectStore objectStore, Dictionary<string, FlightInfo> flightInfoDict, Dictionary<ExpFeatureId, bool> featureFarmOnlyFlagDict, ExpFeatureId featureId)
	{
		IExpFeature obj = featureDict[featureId];
		IExpFeature expFeature = null;
		bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose);
		try
		{
			_ = string.Empty;
			if (!featureFarmOnlyFlagDict[featureId])
			{
				if (flag)
				{
					ULS.SendTraceTag(7935872u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} RefreshFeature on feature {1}: it cannot be precalculated because non-farm variants were configured", FlightHelper.GetCurrentAppDomain(), featureId);
				}
			}
			else if (!AreDependentFlightsPrecalculated(flightInfoDict, featureId))
			{
				if (flag)
				{
					ULS.SendTraceTag(7935873u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} RefreshFeature on feature {1}: it cannot be precalculated because not all its flights can be precalculated", FlightHelper.GetCurrentAppDomain(), featureId);
				}
			}
			else
			{
				expFeature = ResolveFeature(objectStore, featureId);
			}
			featureDict[featureId] = expFeature;
			if (flag)
			{
				ULS.SendTraceTag(7935874u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} RefreshFeature on feature {1}: '{2}' -> '{3}'", FlightHelper.GetCurrentAppDomain(), featureId, FlightHelper.Serialize(obj), FlightHelper.Serialize(expFeature));
			}
		}
		catch (Exception ex)
		{
			expFeature = (featureDict[featureId] = null);
			ULS.SendTraceTag(7935875u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} RefreshFeature failed on feature {1}, reset: '{2}' -> '{3}'. Message: {4}. StackTrace: {5}", FlightHelper.GetCurrentAppDomain(), featureId, FlightHelper.Serialize(obj), FlightHelper.Serialize(expFeature), ex.Message, ex.StackTrace);
		}
	}

	private bool AreDependentFlightsPrecalculated(Dictionary<string, FlightInfo> flightInfoDict, ExpFeatureId featureId)
	{
		List<string> source = new List<string>();
		if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
		{
			if (FeatureToFlightDict != null && FeatureToFlightDict.Count > 0 && FeatureToFlightDict.ContainsKey(featureId))
			{
				source = FeatureToFlightDict[featureId];
			}
			else if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(36762657u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "FeatureToFlightDict is null or empty or doesnt contain featureid {0}", featureId);
			}
		}
		else
		{
			source = FeatureFlightMap.Instance.GetFlightNames(featureId);
		}
		return source.All((string name) => GetFlightInfo(flightInfoDict, name).Status != FlightStatus.Undefined);
	}

	private static void RefreshFlightInfo(Dictionary<string, FlightInfo> flightInfoDict, VariantObjectStore objectStore, IStore dom, string flightName)
	{
		FlightInfo obj = (flightInfoDict.ContainsKey(flightName) ? flightInfoDict[flightName] : null);
		FlightInfo flightInfo = null;
		bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose);
		try
		{
			string numberLine = string.Empty;
			FlightStatus status = FlightStatus.Undefined;
			string flightDataSourceName = FlightHelper.GetFlightDataSourceName(flightName);
			IEnumerable<KeyValuePair<string, string>> variantFilters = FlightHelper.GetVariantFilters(dom, flightDataSourceName);
			if (FlightHelper.HasOnlyFarmVariants(variantFilters))
			{
				status = CalculateFlightStatus(objectStore, flightDataSourceName, out numberLine);
			}
			else if (flag)
			{
				ULS.SendTraceTag(7935876u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} RefreshFlightInfo on flight {1}: it cannot be precalculated because non-farm variants were configured", FlightHelper.GetCurrentAppDomain(), flightName);
			}
			flightInfo = (flightInfoDict[flightName] = new FlightInfo(flightName, numberLine, status));
			if (flag)
			{
				ULS.SendTraceTag(7935877u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} RefreshFlightInfo on flight {1}: '{2}' -> '{3}'", FlightHelper.GetCurrentAppDomain(), flightName, FlightHelper.Serialize(obj), FlightHelper.Serialize(flightInfo));
			}
		}
		catch (Exception ex)
		{
			flightInfo = (flightInfoDict[flightName] = new FlightInfo(flightName, string.Empty, FlightStatus.Undefined));
			ULS.SendTraceTag(7935878u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} RefreshFlightInfo failed on flight {1}, reset: '{2}' -> '{3}'. Message: {4}. StackTrace: {5}", FlightHelper.GetCurrentAppDomain(), flightName, FlightHelper.Serialize(obj), FlightHelper.Serialize(flightInfo), ex.Message, ex.StackTrace);
		}
	}

	private static FlightInfo GetFlightInfo(Dictionary<string, FlightInfo> flightInfoDict, string flightName)
	{
		FlightInfo flightInfo = null;
		string empty = string.Empty;
		if (flightInfoDict.ContainsKey(flightName))
		{
			flightInfo = flightInfoDict[flightName];
			empty = "is found";
		}
		else
		{
			flightInfo = new FlightInfo(flightName, string.Empty, FlightStatus.Disabled);
			empty = "is not found so disabled";
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(7935879u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict GetFlightInfo: Flight {1} {2} with info '{3}'", FlightHelper.GetCurrentAppDomain(), flightName, empty, FlightHelper.Serialize(flightInfo));
		}
		return flightInfo;
	}

	private static void AddFarmContext(VariantObjectStore objectStore, Dictionary<string, string> farmContextDict)
	{
		VariantContext variantContext = objectStore.DefaultContext;
		farmContextDict.ToList().ForEach(delegate(KeyValuePair<string, string> pair)
		{
			variantContext.AddVariantValue(pair.Key, pair.Value);
		});
		variantContext.AddVariantValue("uilanguage", "any");
	}

	private static void AddFlightStatusContext(VariantObjectStore objectStore, IEnumerable<FlightInfo> flightInfos)
	{
		List<FlightInfo> list = flightInfos.Where((FlightInfo info) => info.Status == FlightStatus.Active).ToList();
		VariantContext variantContext = objectStore.DefaultContext;
		list.ForEach(delegate(FlightInfo info)
		{
			variantContext.AddVariantValue(info.NumberLine, info.Name);
		});
	}

	private static FlightStatus CalculateFlightStatus(VariantObjectStore objectStore, string dataSourceName, out string numberLine)
	{
		FlightStatus flightStatus = FlightStatus.Undefined;
		numberLine = string.Empty;
		VariantObjectProvider resolvedObjectProvider = objectStore.GetResolvedObjectProvider(dataSourceName);
		IFlight value = resolvedObjectProvider.GetObjectsOfType<IFlight>().Single().Value;
		if (value.Enabled)
		{
			string rotate = value.Rotate;
			rotate = ((!string.IsNullOrWhiteSpace(rotate)) ? rotate.Trim() : "0%");
			if (string.Equals(rotate, "100%", StringComparison.OrdinalIgnoreCase) && !HasTimeRange(value))
			{
				flightStatus = FlightStatus.Active;
			}
			else if (string.Equals(rotate, "0%", StringComparison.OrdinalIgnoreCase) || string.Equals(rotate, "norotate", StringComparison.OrdinalIgnoreCase))
			{
				flightStatus = FlightStatus.Inactive;
			}
		}
		else
		{
			flightStatus = FlightStatus.Disabled;
		}
		if (flightStatus != FlightStatus.Undefined)
		{
			numberLine = value.NumberLine;
		}
		return flightStatus;
	}

	private static IExpFeature ResolveFeature(VariantObjectStore objectStore, ExpFeatureId featureId)
	{
		string nameById = ExpFeaturesLoader.GetNameById(featureId);
		VariantObjectProvider resolvedObjectProvider = objectStore.GetResolvedObjectProvider(nameById);
		IExpFeature value = resolvedObjectProvider.GetObjectsOfType<IExpFeature>().Single().Value;
		if (value == null)
		{
			throw new ArgumentException("resolved null feature object from variant config");
		}
		return value;
	}

	private static void RemoveUnloadedFlights(Dictionary<string, FlightInfo> flightInfoDict, List<string> flightNamesUnloaded)
	{
		if (!flightNamesUnloaded.Any())
		{
			return;
		}
		bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose);
		foreach (string item in flightNamesUnloaded)
		{
			string text = string.Empty;
			if (flightInfoDict.ContainsKey(item))
			{
				FlightInfo obj = flightInfoDict[item];
				flightInfoDict.Remove(item);
				if (flag)
				{
					text = $"is removed with old info '{FlightHelper.Serialize(obj)}' as it has been unloaded";
				}
			}
			else
			{
				text = "has no action because it should be removed but does not exist";
			}
			if (flag)
			{
				ULS.SendTraceTag(7935880u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} RemoveUnloadedFlights: flight {1} {2}", FlightHelper.GetCurrentAppDomain(), item, text);
			}
		}
	}

	private static void CopyDict<T1, T2>(Dictionary<T1, T2> source, Dictionary<T1, T2> dest)
	{
		source.ToList().ForEach(delegate(KeyValuePair<T1, T2> entry)
		{
			dest[entry.Key] = entry.Value;
		});
	}

	private static void CopyDictWithList<T1, T2>(Dictionary<T1, List<T2>> source, Dictionary<T1, List<T2>> dest)
	{
		source.ToList().ForEach(delegate(KeyValuePair<T1, List<T2>> entry)
		{
			dest[entry.Key] = entry.Value.ToList();
		});
	}

	private static void CopySet<T1>(HashSet<T1> source, HashSet<T1> dest)
	{
		if (source != null && source.Count() > 0)
		{
			dest.UnionWith(source);
		}
	}

	private List<ExpFeatureId> GetAffectedFeatureIds(List<string> flightNames)
	{
		HashSet<ExpFeatureId> featureIds = new HashSet<ExpFeatureId>();
		if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
		{
			foreach (string flightName in flightNames)
			{
				if (FlightToFeatureDict != null && FlightToFeatureDict.Count > 0 && FlightToFeatureDict.ContainsKey(flightName))
				{
					foreach (ExpFeatureId item in FlightToFeatureDict[flightName])
					{
						featureIds.Add(item);
					}
				}
				else if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(36762658u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "FlightToFeatureDict is null or empty or doesnt contain {0}", flightName);
				}
			}
		}
		else
		{
			flightNames.ForEach(delegate(string flightName)
			{
				featureIds.UnionWith(FeatureFlightMap.Instance.GetFeatureIds(flightName));
			});
		}
		return featureIds.ToList();
	}

	private static bool HasTimeRange(IFlight flight)
	{
		if (!(flight.StartTimeUtc != default(DateTime)))
		{
			return flight is IFlightAB;
		}
		return true;
	}

	private static void LogInitialFeatures(Dictionary<ExpFeatureId, IExpFeature> initialFeatureDict)
	{
		IEnumerable<string> values = initialFeatureDict.Select((KeyValuePair<ExpFeatureId, IExpFeature> entry) => $"{entry.Key}:{FlightHelper.Serialize(entry.Value)}");
		FlightHelper.LogLongListToMultipleLines("InitialFeatures", values, ULSTraceLevel.Verbose);
	}

	private static void LogFeatureFarmOnlyFlags(Dictionary<ExpFeatureId, bool> featureFarmOnlyFlagDict)
	{
		IEnumerable<string> values = featureFarmOnlyFlagDict.Select((KeyValuePair<ExpFeatureId, bool> entry) => $"{entry.Key}:{entry.Value}");
		FlightHelper.LogLongListToMultipleLines("FeatureFarmOnlyFlagDict", values, ULSTraceLevel.Verbose);
	}

	private void UpdateFeatureFightDict(Dictionary<string, string> featuresLoaded)
	{
		if (featuresLoaded.Count <= 0)
		{
			return;
		}
		try
		{
			Dictionary<ExpFeatureId, List<string>> dictionary = new Dictionary<ExpFeatureId, List<string>>();
			Dictionary<string, List<ExpFeatureId>> dictionary2 = new Dictionary<string, List<ExpFeatureId>>(StringComparer.OrdinalIgnoreCase);
			CopyDict(FeatureToFlightDict, dictionary);
			CopyDict(FlightToFeatureDict, dictionary2);
			foreach (KeyValuePair<string, string> item in featuresLoaded)
			{
				if (FeatureNameToFeatureIdDict.Count > 0 && FeatureNameToFeatureIdDict.ContainsKey(item.Key))
				{
					dictionary[FeatureNameToFeatureIdDict[item.Key]] = new List<string> { item.Value };
					dictionary2[item.Value] = new List<ExpFeatureId> { FeatureNameToFeatureIdDict[item.Key] };
				}
				else
				{
					ULS.SendTraceTag(36739220u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "FeatureNameToFeatureIdDict is null or doesnt contain {0}", item.Key);
				}
			}
			FeatureToFlightDict = dictionary;
			FlightToFeatureDict = dictionary2;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36739221u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Exception message:{0} StackTrace:{1}", ex.Message, ex.StackTrace);
		}
	}

	private void UpdateLoadedFlightDataSourceNameSet(VariantObjectStore objectStore)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		CopySet(LoadedFlightDataSourceNameSet, hashSet);
		foreach (string dataSourceName in objectStore.DataSourceNames)
		{
			if (FlightHelper.IsFlightDataSourceName(dataSourceName))
			{
				hashSet.Add(dataSourceName);
			}
		}
		LoadedFlightDataSourceNameSet = hashSet;
	}

	internal List<string> GetFlightNames(ExpFeatureId id)
	{
		if (FeatureToFlightDict != null && FeatureToFlightDict.Count > 0 && FeatureToFlightDict.ContainsKey(id))
		{
			return FeatureToFlightDict[id];
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(36762659u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "FeatureToFlightDict is null or empty or doesnt contain featureid {0}", id);
		}
		return new List<string>();
	}

	internal HashSet<string> GetLoadedFlightDataSourceNameSet()
	{
		return LoadedFlightDataSourceNameSet;
	}
}
