using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.Search.Platform.Parallax;
using Microsoft.Search.Platform.Parallax.DataLoad;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001ABC RID: 6844
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class VariantConfigurationOnline : IVariantConfigurationHandler
	{
		// Token: 0x06011182 RID: 70018 RVA: 0x0069EAA0 File Offset: 0x0069CCA0
		private VariantConfigurationOnline()
		{
			ULS.SendTraceTag(6836482U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Initializing VariantConfigurationOnline", new object[] { FlightHelper.GetCurrentAppDomain() });
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667153U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Initializing VariantObjectStoreContainerFactory.", new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter()
			}))
			{
				this.Container = VariantObjectStoreContainerFactory.Default.Create();
			}
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667154U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Medium, "Registering static data loader.", new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter()
			}))
			{
				this.StaticFeatureLoader = new ExpFeaturesLoader();
				this.Container.RegisterDataLoader(this.StaticFeatureLoader);
			}
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667155U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Medium, "Initializing feature flight map.", new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter()
			}))
			{
				FeatureFlightMap.Initialize(this.Container);
			}
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667156U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Medium, "Building precalculated status dict.", new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter()
			}))
			{
				PrecalculatedStatusDict.Initialize(this.Container);
			}
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667157U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Registering runtime flight data reloader.", new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter()
			}))
			{
				this.RuntimeFlightReloader = new FlightReloader(this.Container);
				this.Container.RegisterDataLoader(this.RuntimeFlightReloader);
			}
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(21760207U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Registering runtime ProdCustomerSet reloader.", new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter()
			}))
			{
				this.RuntimeProdCustomerSetReloader = new ProdCustomerSetReloader();
				this.Container.RegisterDataLoader(this.RuntimeProdCustomerSetReloader);
			}
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667158U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Getting global snapshot.", new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter()
			}))
			{
				this.GlobalSnapshot = this.GetNewGlobalSnapshot();
			}
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667159U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Medium, "Performing initial refresh of flight configuration.", new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter()
			}))
			{
				this.Refresh();
			}
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667160U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Starting background flight configuration reloader thread.", new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter()
			}))
			{
				this.RefreshThread = new Thread(new ThreadStart(this.RefreshWorker));
				this.RefreshThread.Name = "RuntimeFlightReloader";
				this.RefreshThread.IsBackground = true;
				this.RefreshThread.Start();
			}
		}

		// Token: 0x170053E0 RID: 21472
		// (get) Token: 0x06011183 RID: 70019 RVA: 0x0069EE68 File Offset: 0x0069D068
		public static VariantConfigurationOnline Instance
		{
			get
			{
				if (VariantConfigurationOnline._instance == null)
				{
					using (new SPLoggingLockTag(18667161U, VariantConfigurationOnline.instanceLock))
					{
						if (VariantConfigurationOnline._instance == null)
						{
							string text = string.Format("{0} Initializing VariantConfigurationOnline.", FlightHelper.GetCurrentAppDomain());
							using (new SPMonitoredScope(text))
							{
								VariantConfigurationOnline._instance = new VariantConfigurationOnline();
							}
						}
					}
				}
				return VariantConfigurationOnline._instance;
			}
		}

		// Token: 0x06011184 RID: 70020 RVA: 0x0069EEF0 File Offset: 0x0069D0F0
		private void RefreshWorker()
		{
			try
			{
				for (;;)
				{
					IL_0000:
					Thread.Sleep(30000);
					this.RefreshUnsafe();
				}
			}
			catch (ThreadAbortException)
			{
				throw;
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6836483U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: {0} Failed to refresh variant configuration snapshot in refresh worker due to exception. Message: {1}\tStackTrace: {2}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					ex.Message,
					ex.StackTrace
				});
				goto IL_0000;
			}
		}

		// Token: 0x06011185 RID: 70021 RVA: 0x0069EF78 File Offset: 0x0069D178
		public VariantConfigurationSnapshot GetNewSnapshot(KeyValuePair<string, string>[] context, params KeyValuePair<string, string>[] extraContext)
		{
			try
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(6845274U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Online: {0} Getting new snapshot", new object[] { FlightHelper.GetCurrentAppDomain() });
				}
				context = FlightContext.GetMergedContextWithAnyLanguage(context, extraContext);
				VariantObjectStore currentSnapshot = this.Container.GetCurrentSnapshot();
				return new VariantConfigurationSnapshotOnline(currentSnapshot, context);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6836484U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to get new snapshot due to exception. Message: {0}\tStackTrace: {1}", new object[] { ex.Message, ex.StackTrace });
			}
			return null;
		}

		// Token: 0x06011186 RID: 70022 RVA: 0x0069F024 File Offset: 0x0069D224
		public VariantConfigurationSnapshot GetGlobalSnapshot()
		{
			return this.GlobalSnapshot;
		}

		// Token: 0x06011187 RID: 70023 RVA: 0x0069F030 File Offset: 0x0069D230
		public VariantConfigurationSnapshot GetDefaultSnapshot(SPContext spContext)
		{
			try
			{
				bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose);
				if (flag)
				{
					ULS.SendTraceTag(6845275U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Online: {0} Getting default snapshot", new object[] { FlightHelper.GetCurrentAppDomain() });
				}
				if (spContext == null)
				{
					throw new ArgumentNullException("spContext");
				}
				if (spContext.Web == null || !spContext.Web.PublicPropertiesInited)
				{
					ULS.SendTraceTag(6836486U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "SPContext is not fully initialized, cannot create default snapshot.");
					throw new ArgumentException("SPContext is not fully initialized, cannot create default snapshot.");
				}
				HttpContext httpRequestContext = spContext.HttpRequestContext;
				string text = "VCSNAPSHOT";
				if (!FlightContext.IsThreadCultureSet())
				{
					text = "VCNOCULTURESNAPSHOT";
					if (flag)
					{
						ULS.SendTraceTag(6845276U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Thread UI culture is not set when snapshot is created. Only UILanguage=any will work until thread culture is set.");
					}
				}
				VariantConfigurationSnapshot variantConfigurationSnapshot;
				if (httpRequestContext != null && httpRequestContext.Items.Contains(text))
				{
					variantConfigurationSnapshot = (VariantConfigurationSnapshot)httpRequestContext.Items[text];
					if (flag)
					{
						ULS.SendTraceTag(6845277U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Snapshot retrieved from HttpContext items cache");
					}
				}
				else
				{
					KeyValuePair<string, string>[] keyValuePairs = FlightContext.GetKeyValuePairs(spContext);
					variantConfigurationSnapshot = this.GetNewSnapshot(keyValuePairs, new KeyValuePair<string, string>[0]);
					if (httpRequestContext != null)
					{
						httpRequestContext.Items[text] = variantConfigurationSnapshot;
						if (flag)
						{
							ULS.SendTraceTag(6845278U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Snapshot added to HttpContext items cache");
						}
					}
				}
				return variantConfigurationSnapshot;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6836488U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to get default snapshot due to exception. Message: {0}\tStackTrace: {1}", new object[] { ex.Message, ex.StackTrace });
			}
			return null;
		}

		// Token: 0x06011188 RID: 70024 RVA: 0x0069F1D4 File Offset: 0x0069D3D4
		public bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, KeyValuePair<string, string>[] extraContext)
		{
			try
			{
				IExpFeatureToggle expFeature = this.GetExpFeature<IExpFeatureToggle>(spContext, featureId, extraContext);
				if (expFeature == null)
				{
					ULS.SendTraceTag(6836489U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "Online: Failed to get feature {0} state because feature is null", new object[] { featureId });
					return false;
				}
				return expFeature.Enabled;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6836490U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to get feature {0} state due to exception. Message: {1}\tStackTrace: {2}", new object[] { featureId, ex.Message, ex.StackTrace });
			}
			return false;
		}

		// Token: 0x06011189 RID: 70025 RVA: 0x0069F278 File Offset: 0x0069D478
		public T GetExpFeature<T>(SPContext spContext, ExpFeatureId featureId, params KeyValuePair<string, string>[] extraContext) where T : class, IExpFeature
		{
			try
			{
				VariantConfigurationSnapshot defaultSnapshot = this.GetDefaultSnapshot(spContext);
				if (defaultSnapshot == null)
				{
					ULS.SendTraceTag(6845279U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to get feature {0} because snapshot is null", new object[] { featureId });
					return default(T);
				}
				return defaultSnapshot.GetExpFeature<T>(featureId, extraContext);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6836491U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to get feature {0} due to exception. Message: {1}\tStackTrace: {2}", new object[] { featureId, ex.Message, ex.StackTrace });
			}
			return default(T);
		}

		// Token: 0x0601118A RID: 70026 RVA: 0x0069F32C File Offset: 0x0069D52C
		public bool Refresh()
		{
			try
			{
				this.RefreshUnsafe();
				return true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6836492U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: {0} Failed to refresh variant configuration snapshot due to exception. Message: {1}\tStackTrace: {2}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					ex.Message,
					ex.StackTrace
				});
			}
			return false;
		}

		// Token: 0x0601118B RID: 70027 RVA: 0x0069F394 File Offset: 0x0069D594
		private VariantConfigurationSnapshot GetNewGlobalSnapshot()
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6836493U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Online: {0} Getting new global snapshot", new object[] { FlightHelper.GetCurrentAppDomain() });
			}
			KeyValuePair<string, string>[] keyValuePairs = FlightContext.GetKeyValuePairs(null);
			return this.GetNewSnapshot(keyValuePairs, new KeyValuePair<string, string>[0]);
		}

		// Token: 0x0601118C RID: 70028 RVA: 0x0069F3EC File Offset: 0x0069D5EC
		private void RefreshUnsafe()
		{
			using (new SPLoggingLockTag(18667162U, VariantConfigurationOnline.RefreshLock))
			{
				string text = string.Format("Online: {0} Flighting RefreshUnsafe Scope", FlightHelper.GetCurrentAppDomain());
				using (new SPTaskUsageMonitoredScope(null, text))
				{
					long highestGlobalVersion = SPFlightGlobalVersion.GetHighestGlobalVersion();
					long num = this.HighestFoRGlobalVersionRead;
					num = SPFlightGlobalVersion.GetHighestFoRGlobalVersion();
					ULS.SendTraceTag(6845280U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} HighestGlobalVersionRead = {1}, highestGlobalVersionInDb = {2}, HighestFoRGlobalVersionRead = {3}, highestFoRGlobalVersionInDb = {4}", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						this.HighestGlobalVersionRead,
						highestGlobalVersion,
						this.HighestFoRGlobalVersionRead,
						num
					});
					if (highestGlobalVersion == -1L || this.HighestGlobalVersionRead < highestGlobalVersion || this.HighestFoRGlobalVersionRead < num)
					{
						this.RuntimeFlightReloader.Reload();
						this.GlobalSnapshot = this.GetNewGlobalSnapshot();
						this.HighestGlobalVersionRead = highestGlobalVersion;
						this.HighestFoRGlobalVersionRead = num;
						ULS.SendTraceTag(6836495U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Flights up to global version {1} and F.o.R. global version {2} are read into memory.", new object[]
						{
							FlightHelper.GetCurrentAppDomain(),
							this.HighestGlobalVersionRead,
							this.HighestFoRGlobalVersionRead
						});
					}
					else
					{
						ULS.SendTraceTag(6836496U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} No flight changes detected.", new object[] { FlightHelper.GetCurrentAppDomain() });
					}
				}
				if (FlightHelper.ShouldEnableProdCustomerSet())
				{
					text = string.Format("Online: {0} ProdCustomerSet Refresh Scope", FlightHelper.GetCurrentAppDomain());
					using (new SPTaskUsageMonitoredScope(null, text))
					{
						long highestGlobalVersion2 = SPProdCustomerSetGlobalVersion.GetHighestGlobalVersion();
						ULS.SendTraceTag(21760208U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} HighestProdCustomerSetGlobalVersionInDb = {1}, HighestProdCustomerSetGlobalVersionRead = {2}", new object[]
						{
							FlightHelper.GetCurrentAppDomain(),
							highestGlobalVersion2,
							this.HighestProdCustomerSetGlobalVersionRead
						});
						if (highestGlobalVersion2 == -1L || this.HighestProdCustomerSetGlobalVersionRead < highestGlobalVersion2)
						{
							this.RuntimeProdCustomerSetReloader.Reload();
							this.HighestProdCustomerSetGlobalVersionRead = highestGlobalVersion2;
							ULS.SendTraceTag(21760209U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} ProdCustomerSets up to global version {1} are read into memory.", new object[]
							{
								FlightHelper.GetCurrentAppDomain(),
								this.HighestProdCustomerSetGlobalVersionRead
							});
						}
						else
						{
							ULS.SendTraceTag(21760210U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} No ProdCustomerSet changes detected.", new object[] { FlightHelper.GetCurrentAppDomain() });
						}
						goto IL_027B;
					}
				}
				ULS.SendTraceTag(21760211U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Not turn on ProdCustomerSet feature.", new object[] { FlightHelper.GetCurrentAppDomain() });
				IL_027B:;
			}
		}

		// Token: 0x0400AF1B RID: 44827
		private const int SecondsToRefresh = 30;

		// Token: 0x0400AF1C RID: 44828
		private static VariantConfigurationOnline _instance = null;

		// Token: 0x0400AF1D RID: 44829
		private static object instanceLock = new object();

		// Token: 0x0400AF1E RID: 44830
		private static readonly Guid FlightelemetryKillSwitch = new Guid("a252cbe9-4be6-4556-bc58-462c4b3c413c");

		// Token: 0x0400AF1F RID: 44831
		private VariantObjectStoreContainer Container;

		// Token: 0x0400AF20 RID: 44832
		private long HighestGlobalVersionRead = -2147483648L;

		// Token: 0x0400AF21 RID: 44833
		private long HighestFoRGlobalVersionRead = -2147483648L;

		// Token: 0x0400AF22 RID: 44834
		private long HighestProdCustomerSetGlobalVersionRead = -2147483648L;

		// Token: 0x0400AF23 RID: 44835
		private static object RefreshLock = new object();

		// Token: 0x0400AF24 RID: 44836
		private ExpFeaturesLoader StaticFeatureLoader;

		// Token: 0x0400AF25 RID: 44837
		private ReloadableDataLoader RuntimeFlightReloader;

		// Token: 0x0400AF26 RID: 44838
		private ReloadableDataLoader RuntimeProdCustomerSetReloader;

		// Token: 0x0400AF27 RID: 44839
		private volatile VariantConfigurationSnapshot GlobalSnapshot;

		// Token: 0x0400AF28 RID: 44840
		private Thread RefreshThread;
	}
}
