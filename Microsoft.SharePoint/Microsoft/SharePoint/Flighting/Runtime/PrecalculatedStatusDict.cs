using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Search.Platform.Parallax;
using Microsoft.Search.Platform.Parallax.Dom;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AAA RID: 6826
	internal class PrecalculatedStatusDict
	{
		// Token: 0x060110C8 RID: 69832 RVA: 0x00699860 File Offset: 0x00697A60
		private PrecalculatedStatusDict(VariantObjectStoreContainer container)
		{
			this.Container = container;
			this.FlightInfoDict = new Dictionary<string, FlightInfo>(StringComparer.OrdinalIgnoreCase);
			this.FeatureDict = new Dictionary<ExpFeatureId, IExpFeature>();
			this.FeatureFarmOnlyFlagDict = new Dictionary<ExpFeatureId, bool>();
			this.FarmContextDict = FlightContext.GetFarmContext();
			this.ProdCustomerSetMemberDict = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
			this.FeatureToFlightDict = new Dictionary<ExpFeatureId, List<string>>();
			this.FeatureNameToFeatureIdDict = new Dictionary<string, ExpFeatureId>(StringComparer.OrdinalIgnoreCase);
			this.FlightToFeatureDict = new Dictionary<string, List<ExpFeatureId>>(StringComparer.OrdinalIgnoreCase);
			List<string> definedVariantNames = FlightHelper.GetDefinedVariantNames();
			VariantObjectStore currentSnapshot = this.Container.GetCurrentSnapshot();
			IStore dom = DomProvider.Default.GetDom(currentSnapshot);
			Array enumValues = typeof(ExpFeatureId).GetEnumValues();
			PrecalculatedStatusDict.AddFarmContext(currentSnapshot, this.FarmContextDict);
			IDictionary<string, IEnumerable<KeyValuePair<string, string>>> dictionary = null;
			if (!SPKillSwitch.IsActivated(PrecalculatedStatusDict.FlightReloadPerformanceImprovementKillSwitch, "11/21/2017", "SPEED_FlightReloadPerformanceImprovementKillSwitch"))
			{
				dictionary = FlightHelper.GetAllVariantFilters(dom);
			}
			foreach (object obj in enumValues)
			{
				ExpFeatureId expFeatureId = (ExpFeatureId)obj;
				string nameById = ExpFeaturesLoader.GetNameById(expFeatureId);
				IEnumerable<KeyValuePair<string, string>> enumerable;
				if (!SPKillSwitch.IsActivated(PrecalculatedStatusDict.FlightReloadPerformanceImprovementKillSwitch, "11/21/2017", "SPEED_FlightReloadPerformanceImprovementKillSwitch"))
				{
					enumerable = dictionary[nameById.ToLowerInvariant()];
				}
				else
				{
					enumerable = FlightHelper.GetVariantFilters(dom, nameById);
				}
				IEnumerable<KeyValuePair<string, string>> enumerable2 = enumerable.Where<KeyValuePair<string, string>>((KeyValuePair<string, string> filter) => definedVariantNames.Contains(filter.Key, StringComparer.OrdinalIgnoreCase));
				if (FlightHelper.HasOnlyFarmVariants(enumerable2))
				{
					this.FeatureDict[expFeatureId] = PrecalculatedStatusDict.ResolveFeature(currentSnapshot, expFeatureId);
					this.FeatureFarmOnlyFlagDict[expFeatureId] = true;
				}
				else
				{
					this.FeatureDict[expFeatureId] = null;
					this.FeatureFarmOnlyFlagDict[expFeatureId] = false;
				}
				if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
				{
					if (!this.FeatureToFlightDict.ContainsKey(expFeatureId))
					{
						this.FeatureToFlightDict.Add(expFeatureId, FeatureFlightMap.Instance.GetFlightNames(expFeatureId));
					}
					foreach (string text in FeatureFlightMap.Instance.GetFlightNames(expFeatureId))
					{
						if (!this.FlightToFeatureDict.ContainsKey(text))
						{
							this.FlightToFeatureDict.Add(text, new List<ExpFeatureId> { expFeatureId });
						}
						else
						{
							this.FlightToFeatureDict[text].Add(expFeatureId);
						}
					}
					if (!this.FeatureNameToFeatureIdDict.ContainsKey(nameById))
					{
						this.FeatureNameToFeatureIdDict.Add(nameById, expFeatureId);
					}
				}
				if (!SPKillSwitch.IsActivated(FlightHelper.Cache_Loaded_FlightDataSource_NameSet_KillSwitch, "4/4/2018", "SPEED_Cache_Loaded_FlightDataSource_NameSet_KillSwitch"))
				{
					this.LoadedFlightDataSourceNameSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					foreach (string text2 in currentSnapshot.DataSourceNames)
					{
						if (FlightHelper.IsFlightDataSourceName(text2))
						{
							this.LoadedFlightDataSourceNameSet.Add(text2);
						}
					}
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				PrecalculatedStatusDict.LogInitialFeatures(this.FeatureDict);
				PrecalculatedStatusDict.LogFeatureFarmOnlyFlags(this.FeatureFarmOnlyFlagDict);
			}
		}

		// Token: 0x060110C9 RID: 69833 RVA: 0x00699BE8 File Offset: 0x00697DE8
		public static void Initialize(VariantObjectStoreContainer container)
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			lock (PrecalculatedStatusDict.LockObject)
			{
				if (PrecalculatedStatusDict.DictInstance == null)
				{
					try
					{
						PrecalculatedStatusDict.DictInstance = new PrecalculatedStatusDict(container);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(7935835U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} PrecalculatedStatusDict failed to initialize. Message: {1}. StackTrace: {2}", new object[]
						{
							FlightHelper.GetCurrentAppDomain(),
							ex.Message,
							ex.StackTrace
						});
					}
				}
			}
		}

		// Token: 0x170053C3 RID: 21443
		// (get) Token: 0x060110CA RID: 69834 RVA: 0x00699C8C File Offset: 0x00697E8C
		public static PrecalculatedStatusDict Instance
		{
			get
			{
				if (PrecalculatedStatusDict.DictInstance == null)
				{
					throw new ArgumentException("DictInstance not initialized");
				}
				return PrecalculatedStatusDict.DictInstance;
			}
		}

		// Token: 0x060110CB RID: 69835 RVA: 0x00699CA5 File Offset: 0x00697EA5
		public FlightInfo GetFlightInfo(string flightName)
		{
			return PrecalculatedStatusDict.GetFlightInfo(this.FlightInfoDict, flightName);
		}

		// Token: 0x060110CC RID: 69836 RVA: 0x00699CB4 File Offset: 0x00697EB4
		public T GetFeature<T>(ExpFeatureId featureId) where T : class
		{
			T t = default(T);
			IExpFeature expFeature = this.FeatureDict[featureId];
			if (expFeature != null)
			{
				t = expFeature as T;
				if (t == null)
				{
					ULS.SendTraceTag(7935836U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "PrecalculatedStatusDict GetFeature: Feature {0} returns '{1}' but cannot be converted to type {2}", new object[]
					{
						featureId,
						FlightHelper.Serialize(expFeature),
						typeof(T).FullName
					});
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(7935837U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "PrecalculatedStatusDict GetFeature: Feature {0} returns result '{1}'", new object[]
				{
					featureId,
					FlightHelper.Serialize(t)
				});
			}
			return t;
		}

		// Token: 0x060110CD RID: 69837 RVA: 0x00699D94 File Offset: 0x00697F94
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
				bool flag2 = FlightContext.IsFarmContextChanged(this.FarmContextDict, farmContext);
				if (!flightNamesLoaded.Any<string>() && !flightNamesUnloaded.Any<string>() && !flag2 && !featuresLoaded.Any<KeyValuePair<string, string>>())
				{
					if (flag)
					{
						ULS.SendTraceTag(7935838U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict refresh done with no action", new object[] { FlightHelper.GetCurrentAppDomain() });
					}
				}
				else
				{
					if (flag)
					{
						ULS.SendTraceTag(7935839U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict before refresh: flightInfoCount={1} with farm context '{2}', isFarmContextChanged={3}", new object[]
						{
							FlightHelper.GetCurrentAppDomain(),
							this.FlightInfoDict.Count<KeyValuePair<string, FlightInfo>>(),
							FlightContext.GetContextString(this.FarmContextDict.ToArray<KeyValuePair<string, string>>()),
							flag2
						});
					}
					List<string> list = this.FlightInfoDict.Keys.ToList<string>();
					List<string> list2 = list.Where<string>((string name) => !flightNamesUnloaded.Contains(name, StringComparer.OrdinalIgnoreCase)).ToList<string>();
					List<string> list3 = flightNamesLoaded;
					if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
					{
						this.UpdateFeatureFightDict(featuresLoaded);
					}
					if (flag2 && list2.Any<string>())
					{
						list3 = list3.Union<string>(list2).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToList<string>();
						if (flag)
						{
							ULS.SendTraceTag(7935840U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict refresh: toally {1} flight(s) will be recalculated including {2} remaining flight(s)", new object[]
							{
								FlightHelper.GetCurrentAppDomain(),
								list3.Count<string>(),
								list2.Count<string>()
							});
						}
					}
					VariantObjectStore currentSnapshot = this.Container.GetCurrentSnapshot();
					PrecalculatedStatusDict.AddFarmContext(currentSnapshot, farmContext);
					Dictionary<string, FlightInfo> dictionary = PrecalculatedStatusDict.RefreshFlightInfoDict(this.FlightInfoDict, currentSnapshot, flightNamesUnloaded, list3);
					PrecalculatedStatusDict.AddFlightStatusContext(currentSnapshot, dictionary.Values);
					List<string> list4 = list3.Union<string>(flightNamesUnloaded).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToList<string>();
					Dictionary<ExpFeatureId, IExpFeature> dictionary2 = this.RefreshFeatureDict(this.FeatureDict, currentSnapshot, list4, dictionary, this.FeatureFarmOnlyFlagDict);
					if (!SPKillSwitch.IsActivated(FlightHelper.Cache_Loaded_FlightDataSource_NameSet_KillSwitch, "4/4/2018", "SPEED_Cache_Loaded_FlightDataSource_NameSet_KillSwitch"))
					{
						this.UpdateLoadedFlightDataSourceNameSet(currentSnapshot);
					}
					this.FlightInfoDict = dictionary;
					this.FeatureDict = dictionary2;
					this.FarmContextDict = farmContext;
					if (flag)
					{
						ULS.SendTraceTag(7935841U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict after refresh: flightInfoCount={1} with farm context '{2}'", new object[]
						{
							FlightHelper.GetCurrentAppDomain(),
							this.FlightInfoDict.Count<KeyValuePair<string, FlightInfo>>(),
							FlightContext.GetContextString(this.FarmContextDict.ToArray<KeyValuePair<string, string>>())
						});
					}
				}
			}
			catch (Exception ex)
			{
				if (SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Refresh_Runtime_KillSwitch, "3/29/2018", "AutoReserve_Feature_Refresh_Runtime_KillSwitch"))
				{
					this.FlightInfoDict = new Dictionary<string, FlightInfo>(StringComparer.OrdinalIgnoreCase);
					this.FeatureDict = new Dictionary<ExpFeatureId, IExpFeature>();
				}
				if (SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Refresh_Runtime1_KillSwitch, "3/29/2018", "AutoReserve_Feature_Refresh_Runtime1_KillSwitch"))
				{
					this.FarmContextDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				}
				ULS.SendTraceTag(7935842U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} PrecalculatedStatusDict refresh failed, clean all precalculated results to fall back to normal calculation on demand. Message: {1}. StackTrace: {2}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					ex.Message,
					ex.StackTrace
				});
			}
		}

		// Token: 0x060110CE RID: 69838 RVA: 0x0069A148 File Offset: 0x00698348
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
			if (!prodCustomerSetsToLoad.Any<SPProdCustomerSet>() && !prodCustomerSetNamesToUnload.Any<string>())
			{
				if (flag)
				{
					ULS.SendTraceTag(21760156U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict RefreshProdCustomerSet done with no action", new object[] { FlightHelper.GetCurrentAppDomain() });
				}
				return;
			}
			if (flag)
			{
				ULS.SendTraceTag(21760157U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict RefreshProdCustomerSet - load {1} groups, unload {2} groups", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					prodCustomerSetsToLoad.Count,
					prodCustomerSetNamesToUnload.Count
				});
			}
			try
			{
				if (flag)
				{
					ULS.SendTraceTag(21760158U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict before RefreshProdCustomerSet - current ProdCustomerSetMemberDict count {1}", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						this.ProdCustomerSetMemberDict.Count
					});
				}
				Dictionary<string, List<string>> dictionary = PrecalculatedStatusDict.RefreshProdCustomerSetMemberDict(this.ProdCustomerSetMemberDict, prodCustomerSetsToLoad, prodCustomerSetNamesToUnload);
				this.ProdCustomerSetMemberDict = dictionary;
				if (flag)
				{
					ULS.SendTraceTag(21760159U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict after RefreshProdCustomerSet - current ProdCustomerSetMemberDict count {1}", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						this.ProdCustomerSetMemberDict.Count
					});
				}
			}
			catch (Exception ex)
			{
				this.ProdCustomerSetMemberDict = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
				ULS.SendTraceTag(21760160U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} PrecalculatedStatusDict RefreshProdCustomerSet failed, clean all precalculated results to fall back to normal calculation on demand. Message: {1}. StackTrace: {2}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					ex.Message,
					ex.StackTrace
				});
			}
		}

		// Token: 0x060110CF RID: 69839 RVA: 0x0069A2FC File Offset: 0x006984FC
		internal static Dictionary<string, List<string>> RefreshProdCustomerSetMemberDict(Dictionary<string, List<string>> oldProdCustomerSetMemberDict, List<SPProdCustomerSet> prodCustomerSetsToLoad, List<string> prodCustomerSetNamesToUnload)
		{
			bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose);
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
			PrecalculatedStatusDict.CopyDictWithList<string, string>(oldProdCustomerSetMemberDict, dictionary);
			foreach (SPProdCustomerSet spprodCustomerSet in prodCustomerSetsToLoad)
			{
				string prodCustomerSetMemberList = spprodCustomerSet.ProdCustomerSetMemberList;
				List<string> list = prodCustomerSetMemberList.Split(new char[] { ',' }).ToList<string>();
				foreach (string text in list)
				{
					if (dictionary.ContainsKey(text))
					{
						if (!dictionary[text].Contains(spprodCustomerSet.Name))
						{
							if (flag)
							{
								ULS.SendTraceTag(21760161U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict RefreshProdCustomerSetMemberDict - load group {1} for existing member {2}", new object[]
								{
									FlightHelper.GetCurrentAppDomain(),
									spprodCustomerSet.Name,
									text
								});
							}
							dictionary[text].Add(spprodCustomerSet.Name);
						}
					}
					else
					{
						if (flag)
						{
							ULS.SendTraceTag(21760162U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict RefreshProdCustomerSetMemberDict - load group {1} for new member {2}", new object[]
							{
								FlightHelper.GetCurrentAppDomain(),
								spprodCustomerSet.Name,
								text
							});
						}
						dictionary.Add(text, new List<string> { spprodCustomerSet.Name });
					}
				}
				foreach (string text2 in dictionary.Keys.ToList<string>())
				{
					if (!list.Contains(text2) && dictionary[text2].Contains(spprodCustomerSet.Name))
					{
						if (flag)
						{
							ULS.SendTraceTag(21760163U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict RefreshProdCustomerSetMemberDict - unload member {1} from group {2}", new object[]
							{
								FlightHelper.GetCurrentAppDomain(),
								text2,
								spprodCustomerSet.Name
							});
						}
						dictionary.Remove(text2);
					}
				}
			}
			foreach (string text3 in dictionary.Keys.ToList<string>())
			{
				List<string> list2 = dictionary[text3];
				foreach (string text4 in prodCustomerSetNamesToUnload)
				{
					if (list2.Contains(text4))
					{
						if (flag)
						{
							ULS.SendTraceTag(21760192U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict RefreshProdCustomerSetMemberDict - unload group {1} for member {2}", new object[]
							{
								FlightHelper.GetCurrentAppDomain(),
								text4,
								text3
							});
						}
						dictionary[text3].Remove(text4);
						if (dictionary[text3].Count == 0)
						{
							dictionary.Remove(text3);
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x060110D0 RID: 69840 RVA: 0x0069A674 File Offset: 0x00698874
		public List<string> GetProdCustomerSetsforMember(string member)
		{
			if (this.ProdCustomerSetMemberDict.Count > 0 && this.ProdCustomerSetMemberDict.ContainsKey(member))
			{
				return this.ProdCustomerSetMemberDict[member];
			}
			return new List<string>();
		}

		// Token: 0x060110D1 RID: 69841 RVA: 0x0069A6A4 File Offset: 0x006988A4
		private Dictionary<ExpFeatureId, IExpFeature> RefreshFeatureDict(Dictionary<ExpFeatureId, IExpFeature> oldFeatureDict, VariantObjectStore objectStore, List<string> affectedFlightNames, Dictionary<string, FlightInfo> newFlightInfoDict, Dictionary<ExpFeatureId, bool> featureFarmOnlyFlagDict)
		{
			if (!affectedFlightNames.Any<string>())
			{
				return oldFeatureDict;
			}
			List<ExpFeatureId> affectedFeatureIds = this.GetAffectedFeatureIds(affectedFlightNames);
			if (!affectedFeatureIds.Any<ExpFeatureId>())
			{
				return oldFeatureDict;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(7935843U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} RefreshFeatureDict refresh: totally {1} feature(s) will be recalcuated", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					affectedFeatureIds.Count<ExpFeatureId>()
				});
			}
			Dictionary<ExpFeatureId, IExpFeature> dictionary = new Dictionary<ExpFeatureId, IExpFeature>();
			PrecalculatedStatusDict.CopyDict<ExpFeatureId, IExpFeature>(oldFeatureDict, dictionary);
			if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Refresh_Feature_Runtime_KillSwitch, "4/2/2018", "SPEED_AutoReserve_Refresh_Feature_Runtime_KillSwitch"))
			{
				Exception ex = null;
				foreach (ExpFeatureId expFeatureId in affectedFeatureIds)
				{
					try
					{
						this.RefreshFeature(dictionary, objectStore, newFlightInfoDict, featureFarmOnlyFlagDict, expFeatureId);
					}
					catch (Exception ex2)
					{
						if (ex == null)
						{
							ex = ex2;
						}
						if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Log_Runtime_KillSwitch, "4/2/2018", "SPEED_AutoReserve_Feature_Log_Runtime_KillSwitch"))
						{
							ULS.SendTraceTag(36762656U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Unable to refresh feature {0} failed to initialize. Message: {1}. StackTrace: {2}", new object[] { expFeatureId, ex2.Message, ex2.StackTrace });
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
				foreach (ExpFeatureId expFeatureId2 in affectedFeatureIds)
				{
					this.RefreshFeature(dictionary, objectStore, newFlightInfoDict, featureFarmOnlyFlagDict, expFeatureId2);
				}
			}
			return dictionary;
		}

		// Token: 0x060110D2 RID: 69842 RVA: 0x0069A840 File Offset: 0x00698A40
		private static Dictionary<string, FlightInfo> RefreshFlightInfoDict(Dictionary<string, FlightInfo> oldFlightInfoDict, VariantObjectStore objectStore, List<string> flightNamesUnloaded, List<string> flightNamesToRecalculate)
		{
			Dictionary<string, FlightInfo> dictionary = new Dictionary<string, FlightInfo>(StringComparer.OrdinalIgnoreCase);
			PrecalculatedStatusDict.CopyDict<string, FlightInfo>(oldFlightInfoDict, dictionary);
			if (flightNamesUnloaded.Any<string>())
			{
				PrecalculatedStatusDict.RemoveUnloadedFlights(dictionary, flightNamesUnloaded);
			}
			if (flightNamesToRecalculate.Any<string>())
			{
				IStore dom = DomProvider.Default.GetDom(objectStore);
				foreach (string text in flightNamesToRecalculate)
				{
					PrecalculatedStatusDict.RefreshFlightInfo(dictionary, objectStore, dom, text);
				}
			}
			return dictionary;
		}

		// Token: 0x060110D3 RID: 69843 RVA: 0x0069A8C8 File Offset: 0x00698AC8
		private void RefreshFeature(Dictionary<ExpFeatureId, IExpFeature> featureDict, VariantObjectStore objectStore, Dictionary<string, FlightInfo> flightInfoDict, Dictionary<ExpFeatureId, bool> featureFarmOnlyFlagDict, ExpFeatureId featureId)
		{
			IExpFeature expFeature = featureDict[featureId];
			IExpFeature expFeature2 = null;
			bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose);
			try
			{
				string empty = string.Empty;
				if (!featureFarmOnlyFlagDict[featureId])
				{
					if (flag)
					{
						ULS.SendTraceTag(7935872U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} RefreshFeature on feature {1}: it cannot be precalculated because non-farm variants were configured", new object[]
						{
							FlightHelper.GetCurrentAppDomain(),
							featureId
						});
					}
				}
				else if (!this.AreDependentFlightsPrecalculated(flightInfoDict, featureId))
				{
					if (flag)
					{
						ULS.SendTraceTag(7935873U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} RefreshFeature on feature {1}: it cannot be precalculated because not all its flights can be precalculated", new object[]
						{
							FlightHelper.GetCurrentAppDomain(),
							featureId
						});
					}
				}
				else
				{
					expFeature2 = PrecalculatedStatusDict.ResolveFeature(objectStore, featureId);
				}
				featureDict[featureId] = expFeature2;
				if (flag)
				{
					ULS.SendTraceTag(7935874U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} RefreshFeature on feature {1}: '{2}' -> '{3}'", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						featureId,
						FlightHelper.Serialize(expFeature),
						FlightHelper.Serialize(expFeature2)
					});
				}
			}
			catch (Exception ex)
			{
				expFeature2 = null;
				featureDict[featureId] = expFeature2;
				ULS.SendTraceTag(7935875U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} RefreshFeature failed on feature {1}, reset: '{2}' -> '{3}'. Message: {4}. StackTrace: {5}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					featureId,
					FlightHelper.Serialize(expFeature),
					FlightHelper.Serialize(expFeature2),
					ex.Message,
					ex.StackTrace
				});
			}
		}

		// Token: 0x060110D4 RID: 69844 RVA: 0x0069AA7C File Offset: 0x00698C7C
		private bool AreDependentFlightsPrecalculated(Dictionary<string, FlightInfo> flightInfoDict, ExpFeatureId featureId)
		{
			List<string> list = new List<string>();
			if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
			{
				if (this.FeatureToFlightDict != null && this.FeatureToFlightDict.Count > 0 && this.FeatureToFlightDict.ContainsKey(featureId))
				{
					list = this.FeatureToFlightDict[featureId];
				}
				else if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(36762657U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "FeatureToFlightDict is null or empty or doesnt contain featureid {0}", new object[] { featureId });
				}
			}
			else
			{
				list = FeatureFlightMap.Instance.GetFlightNames(featureId);
			}
			return list.All<string>((string name) => PrecalculatedStatusDict.GetFlightInfo(flightInfoDict, name).Status != FlightStatus.Undefined);
		}

		// Token: 0x060110D5 RID: 69845 RVA: 0x0069AB3C File Offset: 0x00698D3C
		private static void RefreshFlightInfo(Dictionary<string, FlightInfo> flightInfoDict, VariantObjectStore objectStore, IStore dom, string flightName)
		{
			FlightInfo flightInfo = (flightInfoDict.ContainsKey(flightName) ? flightInfoDict[flightName] : null);
			bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose);
			try
			{
				string empty = string.Empty;
				FlightStatus flightStatus = FlightStatus.Undefined;
				string flightDataSourceName = FlightHelper.GetFlightDataSourceName(flightName);
				IEnumerable<KeyValuePair<string, string>> variantFilters = FlightHelper.GetVariantFilters(dom, flightDataSourceName);
				if (FlightHelper.HasOnlyFarmVariants(variantFilters))
				{
					flightStatus = PrecalculatedStatusDict.CalculateFlightStatus(objectStore, flightDataSourceName, out empty);
				}
				else if (flag)
				{
					ULS.SendTraceTag(7935876U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} RefreshFlightInfo on flight {1}: it cannot be precalculated because non-farm variants were configured", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						flightName
					});
				}
				FlightInfo flightInfo2 = new FlightInfo(flightName, empty, flightStatus);
				flightInfoDict[flightName] = flightInfo2;
				if (flag)
				{
					ULS.SendTraceTag(7935877U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} RefreshFlightInfo on flight {1}: '{2}' -> '{3}'", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						flightName,
						FlightHelper.Serialize(flightInfo),
						FlightHelper.Serialize(flightInfo2)
					});
				}
			}
			catch (Exception ex)
			{
				FlightInfo flightInfo2 = new FlightInfo(flightName, string.Empty, FlightStatus.Undefined);
				flightInfoDict[flightName] = flightInfo2;
				ULS.SendTraceTag(7935878U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} RefreshFlightInfo failed on flight {1}, reset: '{2}' -> '{3}'. Message: {4}. StackTrace: {5}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					flightName,
					FlightHelper.Serialize(flightInfo),
					FlightHelper.Serialize(flightInfo2),
					ex.Message,
					ex.StackTrace
				});
			}
		}

		// Token: 0x060110D6 RID: 69846 RVA: 0x0069ACAC File Offset: 0x00698EAC
		private static FlightInfo GetFlightInfo(Dictionary<string, FlightInfo> flightInfoDict, string flightName)
		{
			string text = string.Empty;
			FlightInfo flightInfo;
			if (flightInfoDict.ContainsKey(flightName))
			{
				flightInfo = flightInfoDict[flightName];
				text = "is found";
			}
			else
			{
				flightInfo = new FlightInfo(flightName, string.Empty, FlightStatus.Disabled);
				text = "is not found so disabled";
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(7935879U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} PrecalculatedStatusDict GetFlightInfo: Flight {1} {2} with info '{3}'", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					flightName,
					text,
					FlightHelper.Serialize(flightInfo)
				});
			}
			return flightInfo;
		}

		// Token: 0x060110D7 RID: 69847 RVA: 0x0069AD58 File Offset: 0x00698F58
		private static void AddFarmContext(VariantObjectStore objectStore, Dictionary<string, string> farmContextDict)
		{
			VariantContext variantContext = objectStore.DefaultContext;
			farmContextDict.ToList<KeyValuePair<string, string>>().ForEach(delegate(KeyValuePair<string, string> pair)
			{
				variantContext.AddVariantValue(pair.Key, pair.Value);
			});
			variantContext.AddVariantValue("uilanguage", "any");
		}

		// Token: 0x060110D8 RID: 69848 RVA: 0x0069ADD4 File Offset: 0x00698FD4
		private static void AddFlightStatusContext(VariantObjectStore objectStore, IEnumerable<FlightInfo> flightInfos)
		{
			List<FlightInfo> list = flightInfos.Where<FlightInfo>((FlightInfo info) => info.Status == FlightStatus.Active).ToList<FlightInfo>();
			VariantContext variantContext = objectStore.DefaultContext;
			list.ForEach(delegate(FlightInfo info)
			{
				variantContext.AddVariantValue(info.NumberLine, info.Name);
			});
		}

		// Token: 0x060110D9 RID: 69849 RVA: 0x0069AE30 File Offset: 0x00699030
		private static FlightStatus CalculateFlightStatus(VariantObjectStore objectStore, string dataSourceName, out string numberLine)
		{
			FlightStatus flightStatus = FlightStatus.Undefined;
			numberLine = string.Empty;
			VariantObjectProvider resolvedObjectProvider = objectStore.GetResolvedObjectProvider(dataSourceName);
			IFlight value = resolvedObjectProvider.GetObjectsOfType<IFlight>().Single<KeyValuePair<string, IFlight>>().Value;
			if (value.Enabled)
			{
				string text = value.Rotate;
				if (string.IsNullOrWhiteSpace(text))
				{
					text = "0%";
				}
				else
				{
					text = text.Trim();
				}
				if (string.Equals(text, "100%", StringComparison.OrdinalIgnoreCase) && !PrecalculatedStatusDict.HasTimeRange(value))
				{
					flightStatus = FlightStatus.Active;
				}
				else if (string.Equals(text, "0%", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "norotate", StringComparison.OrdinalIgnoreCase))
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

		// Token: 0x060110DA RID: 69850 RVA: 0x0069AED4 File Offset: 0x006990D4
		private static IExpFeature ResolveFeature(VariantObjectStore objectStore, ExpFeatureId featureId)
		{
			string nameById = ExpFeaturesLoader.GetNameById(featureId);
			VariantObjectProvider resolvedObjectProvider = objectStore.GetResolvedObjectProvider(nameById);
			IExpFeature value = resolvedObjectProvider.GetObjectsOfType<IExpFeature>().Single<KeyValuePair<string, IExpFeature>>().Value;
			if (value == null)
			{
				throw new ArgumentException("resolved null feature object from variant config");
			}
			return value;
		}

		// Token: 0x060110DB RID: 69851 RVA: 0x0069AF14 File Offset: 0x00699114
		private static void RemoveUnloadedFlights(Dictionary<string, FlightInfo> flightInfoDict, List<string> flightNamesUnloaded)
		{
			if (!flightNamesUnloaded.Any<string>())
			{
				return;
			}
			bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose);
			foreach (string text in flightNamesUnloaded)
			{
				string text2 = string.Empty;
				if (flightInfoDict.ContainsKey(text))
				{
					FlightInfo flightInfo = flightInfoDict[text];
					flightInfoDict.Remove(text);
					if (flag)
					{
						text2 = string.Format("is removed with old info '{0}' as it has been unloaded", FlightHelper.Serialize(flightInfo));
					}
				}
				else
				{
					text2 = "has no action because it should be removed but does not exist";
				}
				if (flag)
				{
					ULS.SendTraceTag(7935880U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} RemoveUnloadedFlights: flight {1} {2}", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						text,
						text2
					});
				}
			}
		}

		// Token: 0x060110DC RID: 69852 RVA: 0x0069B00C File Offset: 0x0069920C
		private static void CopyDict<T1, T2>(Dictionary<T1, T2> source, Dictionary<T1, T2> dest)
		{
			source.ToList<KeyValuePair<T1, T2>>().ForEach(delegate(KeyValuePair<T1, T2> entry)
			{
				dest[entry.Key] = entry.Value;
			});
		}

		// Token: 0x060110DD RID: 69853 RVA: 0x0069B068 File Offset: 0x00699268
		private static void CopyDictWithList<T1, T2>(Dictionary<T1, List<T2>> source, Dictionary<T1, List<T2>> dest)
		{
			source.ToList<KeyValuePair<T1, List<T2>>>().ForEach(delegate(KeyValuePair<T1, List<T2>> entry)
			{
				dest[entry.Key] = entry.Value.ToList<T2>();
			});
		}

		// Token: 0x060110DE RID: 69854 RVA: 0x0069B099 File Offset: 0x00699299
		private static void CopySet<T1>(HashSet<T1> source, HashSet<T1> dest)
		{
			if (source != null && source.Count<T1>() > 0)
			{
				dest.UnionWith(source);
			}
		}

		// Token: 0x060110DF RID: 69855 RVA: 0x0069B0D0 File Offset: 0x006992D0
		private List<ExpFeatureId> GetAffectedFeatureIds(List<string> flightNames)
		{
			HashSet<ExpFeatureId> featureIds = new HashSet<ExpFeatureId>();
			if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
			{
				using (List<string>.Enumerator enumerator = flightNames.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text = enumerator.Current;
						if (this.FlightToFeatureDict != null && this.FlightToFeatureDict.Count > 0 && this.FlightToFeatureDict.ContainsKey(text))
						{
							using (List<ExpFeatureId>.Enumerator enumerator2 = this.FlightToFeatureDict[text].GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									ExpFeatureId expFeatureId = enumerator2.Current;
									featureIds.Add(expFeatureId);
								}
								continue;
							}
						}
						if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
						{
							ULS.SendTraceTag(36762658U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "FlightToFeatureDict is null or empty or doesnt contain {0}", new object[] { text });
						}
					}
					goto IL_010E;
				}
			}
			flightNames.ForEach(delegate(string flightName)
			{
				featureIds.UnionWith(FeatureFlightMap.Instance.GetFeatureIds(flightName));
			});
			IL_010E:
			return featureIds.ToList<ExpFeatureId>();
		}

		// Token: 0x060110E0 RID: 69856 RVA: 0x0069B214 File Offset: 0x00699414
		private static bool HasTimeRange(IFlight flight)
		{
			return flight.StartTimeUtc != default(DateTime) || flight is IFlightAB;
		}

		// Token: 0x060110E1 RID: 69857 RVA: 0x0069B268 File Offset: 0x00699468
		private static void LogInitialFeatures(Dictionary<ExpFeatureId, IExpFeature> initialFeatureDict)
		{
			IEnumerable<string> enumerable = initialFeatureDict.Select<KeyValuePair<ExpFeatureId, IExpFeature>, string>((KeyValuePair<ExpFeatureId, IExpFeature> entry) => string.Format("{0}:{1}", entry.Key, FlightHelper.Serialize(entry.Value)));
			FlightHelper.LogLongListToMultipleLines("InitialFeatures", enumerable, ULSTraceLevel.Verbose);
		}

		// Token: 0x060110E2 RID: 69858 RVA: 0x0069B2CC File Offset: 0x006994CC
		private static void LogFeatureFarmOnlyFlags(Dictionary<ExpFeatureId, bool> featureFarmOnlyFlagDict)
		{
			IEnumerable<string> enumerable = featureFarmOnlyFlagDict.Select<KeyValuePair<ExpFeatureId, bool>, string>((KeyValuePair<ExpFeatureId, bool> entry) => string.Format("{0}:{1}", entry.Key, entry.Value));
			FlightHelper.LogLongListToMultipleLines("FeatureFarmOnlyFlagDict", enumerable, ULSTraceLevel.Verbose);
		}

		// Token: 0x060110E3 RID: 69859 RVA: 0x0069B30C File Offset: 0x0069950C
		private void UpdateFeatureFightDict(Dictionary<string, string> featuresLoaded)
		{
			if (featuresLoaded.Count > 0)
			{
				try
				{
					Dictionary<ExpFeatureId, List<string>> dictionary = new Dictionary<ExpFeatureId, List<string>>();
					Dictionary<string, List<ExpFeatureId>> dictionary2 = new Dictionary<string, List<ExpFeatureId>>(StringComparer.OrdinalIgnoreCase);
					PrecalculatedStatusDict.CopyDict<ExpFeatureId, List<string>>(this.FeatureToFlightDict, dictionary);
					PrecalculatedStatusDict.CopyDict<string, List<ExpFeatureId>>(this.FlightToFeatureDict, dictionary2);
					foreach (KeyValuePair<string, string> keyValuePair in featuresLoaded)
					{
						if (this.FeatureNameToFeatureIdDict.Count > 0 && this.FeatureNameToFeatureIdDict.ContainsKey(keyValuePair.Key))
						{
							dictionary[this.FeatureNameToFeatureIdDict[keyValuePair.Key]] = new List<string> { keyValuePair.Value };
							dictionary2[keyValuePair.Value] = new List<ExpFeatureId> { this.FeatureNameToFeatureIdDict[keyValuePair.Key] };
						}
						else
						{
							ULS.SendTraceTag(36739220U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "FeatureNameToFeatureIdDict is null or doesnt contain {0}", new object[] { keyValuePair.Key });
						}
					}
					this.FeatureToFlightDict = dictionary;
					this.FlightToFeatureDict = dictionary2;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36739221U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Exception message:{0} StackTrace:{1}", new object[] { ex.Message, ex.StackTrace });
				}
			}
		}

		// Token: 0x060110E4 RID: 69860 RVA: 0x0069B4A8 File Offset: 0x006996A8
		private void UpdateLoadedFlightDataSourceNameSet(VariantObjectStore objectStore)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			PrecalculatedStatusDict.CopySet<string>(this.LoadedFlightDataSourceNameSet, hashSet);
			foreach (string text in objectStore.DataSourceNames)
			{
				if (FlightHelper.IsFlightDataSourceName(text))
				{
					hashSet.Add(text);
				}
			}
			this.LoadedFlightDataSourceNameSet = hashSet;
		}

		// Token: 0x060110E5 RID: 69861 RVA: 0x0069B51C File Offset: 0x0069971C
		internal List<string> GetFlightNames(ExpFeatureId id)
		{
			if (this.FeatureToFlightDict != null && this.FeatureToFlightDict.Count > 0 && this.FeatureToFlightDict.ContainsKey(id))
			{
				return this.FeatureToFlightDict[id];
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(36762659U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "FeatureToFlightDict is null or empty or doesnt contain featureid {0}", new object[] { id });
			}
			return new List<string>();
		}

		// Token: 0x060110E6 RID: 69862 RVA: 0x0069B594 File Offset: 0x00699794
		internal HashSet<string> GetLoadedFlightDataSourceNameSet()
		{
			return this.LoadedFlightDataSourceNameSet;
		}

		// Token: 0x0400AEDC RID: 44764
		private static object LockObject = new object();

		// Token: 0x0400AEDD RID: 44765
		private static PrecalculatedStatusDict DictInstance;

		// Token: 0x0400AEDE RID: 44766
		internal static readonly Guid FoRUPNCustomerSetKillSwitch = new Guid("06a61787-37a1-4b92-9888-c33e2a48af2d");

		// Token: 0x0400AEDF RID: 44767
		internal static readonly Guid FlightReloadPerformanceImprovementKillSwitch = new Guid("de31acd3-e108-40b1-b527-fb9aa77bc0dd");

		// Token: 0x0400AEE0 RID: 44768
		private VariantObjectStoreContainer Container;

		// Token: 0x0400AEE1 RID: 44769
		private Dictionary<string, FlightInfo> FlightInfoDict;

		// Token: 0x0400AEE2 RID: 44770
		private Dictionary<ExpFeatureId, IExpFeature> FeatureDict;

		// Token: 0x0400AEE3 RID: 44771
		private Dictionary<string, List<string>> ProdCustomerSetMemberDict;

		// Token: 0x0400AEE4 RID: 44772
		private Dictionary<ExpFeatureId, bool> FeatureFarmOnlyFlagDict;

		// Token: 0x0400AEE5 RID: 44773
		private Dictionary<string, string> FarmContextDict;

		// Token: 0x0400AEE6 RID: 44774
		private Dictionary<ExpFeatureId, List<string>> FeatureToFlightDict;

		// Token: 0x0400AEE7 RID: 44775
		private Dictionary<string, List<ExpFeatureId>> FlightToFeatureDict;

		// Token: 0x0400AEE8 RID: 44776
		private Dictionary<string, ExpFeatureId> FeatureNameToFeatureIdDict;

		// Token: 0x0400AEE9 RID: 44777
		private HashSet<string> LoadedFlightDataSourceNameSet;
	}
}
