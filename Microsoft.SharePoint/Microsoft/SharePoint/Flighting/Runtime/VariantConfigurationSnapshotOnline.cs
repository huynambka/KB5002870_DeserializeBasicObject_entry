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

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AC0 RID: 6848
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class VariantConfigurationSnapshotOnline : VariantConfigurationSnapshot
	{
		// Token: 0x170053E6 RID: 21478
		// (get) Token: 0x060111A8 RID: 70056 RVA: 0x0069FAD1 File Offset: 0x0069DCD1
		internal override string SnippetForJavaScript
		{
			get
			{
				this.EnsureClientSnippet();
				return this._snippetForJavaScript ?? string.Empty;
			}
		}

		// Token: 0x170053E7 RID: 21479
		// (get) Token: 0x060111A9 RID: 70057 RVA: 0x0069FAE8 File Offset: 0x0069DCE8
		internal override string ClientSnippet
		{
			get
			{
				this.EnsureClientSnippet();
				return this._clientSnippet ?? string.Empty;
			}
		}

		// Token: 0x170053E8 RID: 21480
		// (get) Token: 0x060111AA RID: 70058 RVA: 0x0069FAFF File Offset: 0x0069DCFF
		internal override int[] ClientVector
		{
			get
			{
				this.EnsureClientSnippet();
				return this._vector;
			}
		}

		// Token: 0x060111AB RID: 70059 RVA: 0x0069FB10 File Offset: 0x0069DD10
		private void EnsureClientSnippet()
		{
			try
			{
				if (this._clientSnippet == null)
				{
					lock (this._snippetLock)
					{
						if (this._clientSnippet == null)
						{
							base.GenerateClientSnippet();
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6836498U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to get client script due to exception. Message: {0}\tStackTrace: {1}", new object[] { ex.Message, ex.StackTrace });
			}
		}

		// Token: 0x060111AC RID: 70060 RVA: 0x0069FBA4 File Offset: 0x0069DDA4
		internal VariantConfigurationSnapshotOnline()
		{
		}

		// Token: 0x060111AD RID: 70061 RVA: 0x0069FBC0 File Offset: 0x0069DDC0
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
			this.ObjectStore = store;
			this.AssignedFlights = new ConcurrentDictionary<string, SPAssignedFlight>(StringComparer.OrdinalIgnoreCase);
			this.RequestedExpFeatures = new ConcurrentDictionary<ExpFeatureId, IExpFeature>();
			if (!SPKillSwitch.IsActivated(FlightHelper.Cache_Loaded_FlightDataSource_NameSet_KillSwitch, "4/4/2018", "SPEED_Cache_Loaded_FlightDataSource_NameSet_KillSwitch"))
			{
				HashSet<string> loadedFlightDataSourceNameSet = PrecalculatedStatusDict.Instance.GetLoadedFlightDataSourceNameSet();
				if (loadedFlightDataSourceNameSet != null && loadedFlightDataSourceNameSet.Count<string>() > 0)
				{
					this.LoadedFlightDataSourceNameSet = loadedFlightDataSourceNameSet;
					goto IL_0190;
				}
				this.LoadedFlightDataSourceNameSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				using (IEnumerator<string> enumerator = this.ObjectStore.DataSourceNames.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text = enumerator.Current;
						if (FlightHelper.IsFlightDataSourceName(text))
						{
							this.LoadedFlightDataSourceNameSet.Add(text);
						}
					}
					goto IL_0190;
				}
			}
			if (!SPKillSwitch.IsActivated(FlightHelper.SPEED_Flighting_FlightDataSourcesRuntime3KillSwitch, "1/22/2018", "FlightDataSourcesRuntime"))
			{
				this.LoadedFlightDataSourceNameSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				using (IEnumerator<string> enumerator2 = this.ObjectStore.DataSourceNames.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						string text2 = enumerator2.Current;
						if (FlightHelper.IsFlightDataSourceName(text2))
						{
							this.LoadedFlightDataSourceNameSet.Add(text2);
						}
					}
					goto IL_0190;
				}
			}
			IEnumerable<string> enumerable = this.ObjectStore.DataSourceNames.Where<string>((string name) => FlightHelper.IsFlightDataSourceName(name));
			this.LoadedFlightDataSourceNameSet = new HashSet<string>(enumerable, StringComparer.OrdinalIgnoreCase);
			IL_0190:
			string text3 = string.Format("Online: {0} Flighting: Creating variant configuration snapshot", FlightHelper.GetCurrentAppDomain());
			using (new SPMonitoredScope(text3))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
				{
					string contextString = FlightContext.GetContextString(context);
					ULS.SendTraceTag(6836499U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Online: {0} Creating variant configuration snapshot with context: {1}", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						contextString
					});
				}
				this.User = FlightContext.GetValue(context, "user");
				this.SiteSubscriptionId = FlightContext.GetValue(context, "tenant");
				this.CompanyId = FlightContext.GetValue(context, "CompanyId");
				if (string.IsNullOrWhiteSpace(this.CompanyId))
				{
					this.CompanyId = this.SiteSubscriptionId;
				}
				this.AddVariantContextValues(context);
			}
		}

		// Token: 0x060111AE RID: 70062 RVA: 0x0069FE48 File Offset: 0x0069E048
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
				string empty = string.Empty;
				if (extraContext == null || extraContext.Length == 0)
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(6836500U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Requested feature {0} with no extra context. Cache will be used.", new object[] { nameById });
					}
					return this.GetFeatureWithCache<T>(id, nameById);
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
				{
					string contextString = FlightContext.GetContextString(extraContext);
					ULS.SendTraceTag(6836501U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Requested feature {0} with extra context: {1}. Cache will not be used", new object[] { nameById, contextString });
				}
				return this.GetFeatureWithoutCache<T>(id, nameById, extraContext);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6836502U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to get feature {0} due to exception. Message: {1}\tStackTrace: {2}", new object[] { id, ex.Message, ex.StackTrace });
			}
			return default(T);
		}

		// Token: 0x060111AF RID: 70063 RVA: 0x0069FF74 File Offset: 0x0069E174
		public override void AssignAllFlights()
		{
			try
			{
				foreach (string text in this.LoadedFlightDataSourceNameSet)
				{
					this.AssignFlight(text, null);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6836503U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to assign all flights due to exception. Message: {0}\tStackTrace: {1}", new object[] { ex.Message, ex.StackTrace });
			}
		}

		// Token: 0x060111B0 RID: 70064 RVA: 0x006A000C File Offset: 0x0069E20C
		private T GetFeatureWithCache<T>(ExpFeatureId id, string featureName) where T : class, IExpFeature
		{
			T t = default(T);
			IExpFeature expFeature = null;
			if (this.RequestedExpFeatures.TryGetValue(id, out expFeature))
			{
				if (expFeature == null)
				{
					string text = string.Format("Feature {0} returned null from cache", id);
					throw new SystemException(text);
				}
				t = expFeature as T;
				if (t == null)
				{
					ULS.SendTraceTag(6836504U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "Feature {0} requests type {1} but got {2} from cache. Make sure the meta type in feature configuration is set to the requested type", new object[]
					{
						id,
						typeof(T).FullName,
						expFeature.GetType().FullName
					});
					return default(T);
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(8185542U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Requested ExpFeature retrieved from cache: {0}", new object[] { FlightHelper.Serialize(t) });
				}
				return t;
			}
			else
			{
				this.EnsureFlightsAssigned(id, null);
				VariantObjectProvider resolvedObjectProvider = this.ObjectStore.GetResolvedObjectProvider(featureName);
				t = resolvedObjectProvider.GetObject<T>(featureName);
				if (t == null)
				{
					ULS.SendTraceTag(6836505U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "Feature {0} returned null from variant object provider. Make sure the meta type in feature configuraion is set to the requested type: {1}", new object[]
					{
						id,
						typeof(T).GetType().FullName
					});
					return default(T);
				}
				this.RequestedExpFeatures[id] = t;
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(8185543U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Requested ExpFeature added to cache: {0}", new object[] { FlightHelper.Serialize(t) });
				}
				FlightHelper.LogActiveFlight(id, t);
				return t;
			}
		}

		// Token: 0x060111B1 RID: 70065 RVA: 0x006A01CC File Offset: 0x0069E3CC
		private T GetFeatureWithoutCache<T>(ExpFeatureId id, string featureName, KeyValuePair<string, string>[] extraContext) where T : class, IExpFeature
		{
			VariantContext variantContext = this.ObjectStore.DefaultContext.Clone();
			VariantConfigurationSnapshotOnline.OverrideExistingVariants(variantContext, extraContext);
			this.EnsureFlightsAssigned(id, variantContext);
			VariantObjectProvider resolvedObjectProvider = this.ObjectStore.GetResolvedObjectProvider(featureName, variantContext);
			T @object = resolvedObjectProvider.GetObject<T>(featureName);
			if (@object == null)
			{
				ULS.SendTraceTag(6836506U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "Feature {0} returned null from variant object provider with extra context. Make sure the meta type in feature configuraion is set to the requested type: {1}", new object[]
				{
					id,
					typeof(T).GetType().FullName
				});
				return default(T);
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(8185544U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Requested ExpFeature with extra context: {0}", new object[] { FlightHelper.Serialize(@object) });
			}
			FlightHelper.LogActiveFlight(id, @object);
			return @object;
		}

		// Token: 0x060111B2 RID: 70066 RVA: 0x006A02B4 File Offset: 0x0069E4B4
		private static void OverrideExistingVariants(VariantContext variantContext, KeyValuePair<string, string>[] extraContext)
		{
			string[] variantNames = variantContext.GetVariantNames();
			IEnumerable<string> enumerable = extraContext.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> pair) => pair.Key);
			IEnumerable<string> enumerable2 = variantNames.Intersect<string>(enumerable, StringComparer.OrdinalIgnoreCase);
			foreach (string text in enumerable2)
			{
				variantContext.RemoveVariant(text);
			}
			foreach (KeyValuePair<string, string> keyValuePair in extraContext)
			{
				variantContext.AddVariantValue(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x060111B3 RID: 70067 RVA: 0x006A0378 File Offset: 0x0069E578
		private void AddVariantContextValues(KeyValuePair<string, string>[] keyValuePairs)
		{
			foreach (KeyValuePair<string, string> keyValuePair in keyValuePairs)
			{
				string variantName = AdditionalContextKey.GetVariantName(keyValuePair.Key);
				string value = keyValuePair.Value;
				this.ObjectStore.DefaultContext.AddVariantValue(variantName, value);
			}
		}

		// Token: 0x060111B4 RID: 70068 RVA: 0x006A03F0 File Offset: 0x0069E5F0
		private void EnsureFlightsAssigned(ExpFeatureId id, VariantContext tempVariantContext = null)
		{
			List<string> list = new List<string>();
			if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Runtime_KillSwitch, "2/22/2018", "SPEED_AutoReserve_Feature_Runtime_KillSwitch"))
			{
				list = PrecalculatedStatusDict.Instance.GetFlightNames(id);
			}
			else
			{
				list = FeatureFlightMap.Instance.GetFlightNames(id);
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose) && (list == null || list.Count < 1))
			{
				ULS.SendTraceTag(36762688U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "EnsureFlightsAssigned flightnames is null or empty for featureid {0}", new object[] { id });
			}
			List<string> assignedFlightNames = this.AssignedFlights.Keys.ToList<string>();
			List<string> list2;
			if (tempVariantContext != null)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(6836507U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "EnsureFlightsAssigned for feature {0} has temporary variant context, all previously assigned flights will be re-assigned if necessary but result won't be cached: {1}", new object[]
					{
						id,
						string.Join(",", assignedFlightNames)
					});
				}
				list2 = list;
			}
			else
			{
				list2 = list.Where<string>((string name) => !assignedFlightNames.Contains(name, StringComparer.OrdinalIgnoreCase)).ToList<string>();
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6836508U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "EnsureFlightsAssigned for feature {0}: user = {1}\tsiteSubscriptionId = {2}\tcompanyId = {3}\tflightNames = {4}\tflightNamesToAssign = {5}", new object[]
				{
					id,
					this.User,
					this.SiteSubscriptionId,
					this.CompanyId,
					string.Join(",", list),
					string.Join(",", list2)
				});
			}
			foreach (string text in list2)
			{
				string flightDataSourceName = FlightHelper.GetFlightDataSourceName(text);
				if (!this.LoadedFlightDataSourceNameSet.Contains(flightDataSourceName))
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(6836509U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "{0} Data source {1} was not loaded, ignore. Totally {2} data sources in variant configuration store", new object[]
						{
							FlightHelper.GetCurrentAppDomain(),
							flightDataSourceName,
							this.LoadedFlightDataSourceNameSet.Count
						});
					}
				}
				else
				{
					this.AssignFlight(flightDataSourceName, tempVariantContext);
				}
			}
		}

		// Token: 0x060111B5 RID: 70069 RVA: 0x006A0630 File Offset: 0x0069E830
		private void AssignFlight(string dataSourceName, VariantContext tempVariantContext = null)
		{
			string flightName = FlightHelper.GetFlightName(dataSourceName);
			string text = string.Empty;
			FlightStatus flightStatus = FlightStatus.Undefined;
			FlightInfo flightInfo = PrecalculatedStatusDict.Instance.GetFlightInfo(flightName);
			if (flightInfo != null)
			{
				text = flightInfo.NumberLine;
				flightStatus = flightInfo.Status;
			}
			if (flightStatus == FlightStatus.Undefined)
			{
				flightStatus = this.CalculateFlightStatus(dataSourceName, tempVariantContext, out text);
			}
			if (flightStatus == FlightStatus.Active)
			{
				if (tempVariantContext != null)
				{
					tempVariantContext.AddVariantValue(text, flightName);
				}
				else
				{
					this.ObjectStore.DefaultContext.AddVariantValue(text, flightName);
				}
			}
			if (tempVariantContext == null)
			{
				this.AssignedFlights[flightName] = new SPAssignedFlight(text, flightName, flightStatus);
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6836512U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Flight {0}:{1} is assigned status {2}", new object[] { text, flightName, flightStatus });
			}
		}

		// Token: 0x060111B6 RID: 70070 RVA: 0x006A0724 File Offset: 0x0069E924
		private FlightStatus CalculateFlightStatus(string dataSourceName, VariantContext tempVariantContext, out string numberLine)
		{
			numberLine = string.Empty;
			VariantObjectProvider variantObjectProvider = null;
			if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_FlightStatus_Provider_Runtime_KillSwitch, "4/2/2018", "SPEED_AutoReserve_Feature_FlightStatus_Provider_Runtime_KillSwitch"))
			{
				try
				{
					if (tempVariantContext != null)
					{
						variantObjectProvider = this.ObjectStore.GetResolvedObjectProvider(dataSourceName, tempVariantContext);
					}
					else
					{
						variantObjectProvider = this.ObjectStore.GetResolvedObjectProvider(dataSourceName);
					}
					goto IL_00B0;
				}
				catch (Exception ex)
				{
					if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_Log_Runtime_KillSwitch, "4/2/2018", "SPEED_AutoReserve_Feature_Log_Runtime_KillSwitch"))
					{
						ULS.SendTraceTag(36762689U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "provider failed to initialize. Message: {0}. StackTrace: {1}", new object[] { ex.Message, ex.StackTrace });
						variantObjectProvider = null;
					}
					goto IL_00B0;
				}
			}
			if (tempVariantContext != null)
			{
				variantObjectProvider = this.ObjectStore.GetResolvedObjectProvider(dataSourceName, tempVariantContext);
			}
			else
			{
				variantObjectProvider = this.ObjectStore.GetResolvedObjectProvider(dataSourceName);
			}
			IL_00B0:
			if (variantObjectProvider == null)
			{
				ULS.SendTraceTag(6836510U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Data source {0} get null provider, ignore", new object[] { dataSourceName });
				return FlightStatus.Undefined;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				string text = string.Join(",", from p in this.ObjectStore.DefaultContext.GetVariants()
					select string.Format("{0} = {1}", p.Key, string.Join(",", p.Value)));
				ULS.SendTraceTag(20018205U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "CalculateFlightStatus - data source {0}, Context values: {1}", new object[] { dataSourceName, text });
			}
			List<IFlight> list = new List<IFlight>();
			if (!SPKillSwitch.IsActivated(FlightHelper.AutoReserve_Feature_FlightStatus_Runtime_KillSwitch, "4/2/2018", "SPEED_AutoReserve_Feature_FlightStatus_Runtime_KillSwitch"))
			{
				IDictionary<string, IFlight> objectsOfType = variantObjectProvider.GetObjectsOfType<IFlight>();
				if (objectsOfType == null || objectsOfType.Count <= 0)
				{
					goto IL_01CA;
				}
				using (IEnumerator<IFlight> enumerator = objectsOfType.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						IFlight flight = enumerator.Current;
						list.Add(flight);
					}
					goto IL_01CA;
				}
			}
			list = variantObjectProvider.GetObjectsOfType<IFlight>().Values.ToList<IFlight>();
			IL_01CA:
			if (list.Count != 1)
			{
				uint num = 6836511U;
				ULSCatBase msoulscat_WSS_Flighting = ULSCat.msoulscat_WSS_Flighting;
				ULSTraceLevel ulstraceLevel = ULSTraceLevel.Unexpected;
				string text2 = "Data source {0} returned {1} flight objects, ignore: {2}";
				object[] array = new object[3];
				array[0] = dataSourceName;
				array[1] = list.Count;
				array[2] = string.Join(",", list.Select<IFlight, string>((IFlight f) => f.Name));
				ULS.SendTraceTag(num, msoulscat_WSS_Flighting, ulstraceLevel, text2, array);
				return FlightStatus.Undefined;
			}
			IFlight flight2 = list.First<IFlight>();
			FlightStatus flightStatus;
			if (flight2.Enabled)
			{
				RotationHash rotationHash = RotationHash.CreateInstance(flight2);
				if (rotationHash.ShouldRotate(this.User, this.SiteSubscriptionId, this.CompanyId))
				{
					flightStatus = FlightStatus.Active;
				}
				else
				{
					flightStatus = FlightStatus.Inactive;
				}
			}
			else
			{
				flightStatus = FlightStatus.Disabled;
			}
			numberLine = flight2.NumberLine;
			return flightStatus;
		}

		// Token: 0x0400AF34 RID: 44852
		private object _snippetLock = new object();

		// Token: 0x0400AF35 RID: 44853
		private VariantObjectStore ObjectStore;

		// Token: 0x0400AF36 RID: 44854
		private string User;

		// Token: 0x0400AF37 RID: 44855
		private string SiteSubscriptionId;

		// Token: 0x0400AF38 RID: 44856
		private string CompanyId;

		// Token: 0x0400AF39 RID: 44857
		private HashSet<string> LoadedFlightDataSourceNameSet;

		// Token: 0x0400AF3A RID: 44858
		private ConcurrentDictionary<ExpFeatureId, IExpFeature> RequestedExpFeatures;
	}
}
