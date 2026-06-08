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

namespace Microsoft.SharePoint.Flighting.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class VariantConfigurationOnline : IVariantConfigurationHandler
{
	private const int SecondsToRefresh = 30;

	private static VariantConfigurationOnline _instance = null;

	private static object instanceLock = new object();

	private static readonly Guid FlightelemetryKillSwitch = new Guid("a252cbe9-4be6-4556-bc58-462c4b3c413c");

	private VariantObjectStoreContainer Container;

	private long HighestGlobalVersionRead = -2147483648L;

	private long HighestFoRGlobalVersionRead = -2147483648L;

	private long HighestProdCustomerSetGlobalVersionRead = -2147483648L;

	private static object RefreshLock = new object();

	private ExpFeaturesLoader StaticFeatureLoader;

	private ReloadableDataLoader RuntimeFlightReloader;

	private ReloadableDataLoader RuntimeProdCustomerSetReloader;

	private volatile VariantConfigurationSnapshot GlobalSnapshot;

	private Thread RefreshThread;

	public static VariantConfigurationOnline Instance
	{
		get
		{
			if (_instance == null)
			{
				using (new SPLoggingLockTag(18667161u, instanceLock))
				{
					if (_instance == null)
					{
						string name = $"{FlightHelper.GetCurrentAppDomain()} Initializing VariantConfigurationOnline.";
						using (new SPMonitoredScope(name))
						{
							_instance = new VariantConfigurationOnline();
						}
					}
				}
			}
			return _instance;
		}
	}

	private VariantConfigurationOnline()
	{
		ULS.SendTraceTag(6836482u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Initializing VariantConfigurationOnline", FlightHelper.GetCurrentAppDomain());
		using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667153u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Initializing VariantObjectStoreContainerFactory.", new SPCPUCycleCounter()))
		{
			Container = VariantObjectStoreContainerFactory.Default.Create();
		}
		using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667154u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Medium, "Registering static data loader.", new SPCPUCycleCounter()))
		{
			StaticFeatureLoader = new ExpFeaturesLoader();
			Container.RegisterDataLoader((DataLoader)(object)StaticFeatureLoader);
		}
		using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667155u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Medium, "Initializing feature flight map.", new SPCPUCycleCounter()))
		{
			FeatureFlightMap.Initialize(Container);
		}
		using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667156u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Medium, "Building precalculated status dict.", new SPCPUCycleCounter()))
		{
			PrecalculatedStatusDict.Initialize(Container);
		}
		using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667157u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Registering runtime flight data reloader.", new SPCPUCycleCounter()))
		{
			RuntimeFlightReloader = (ReloadableDataLoader)(object)new FlightReloader(Container);
			Container.RegisterDataLoader((DataLoader)(object)RuntimeFlightReloader);
		}
		using (new SPMonitoredScope(TaggingUtilities.ReserveTag(21760207u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Registering runtime ProdCustomerSet reloader.", new SPCPUCycleCounter()))
		{
			RuntimeProdCustomerSetReloader = (ReloadableDataLoader)(object)new ProdCustomerSetReloader();
			Container.RegisterDataLoader((DataLoader)(object)RuntimeProdCustomerSetReloader);
		}
		using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667158u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Getting global snapshot.", new SPCPUCycleCounter()))
		{
			GlobalSnapshot = GetNewGlobalSnapshot();
		}
		using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667159u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Medium, "Performing initial refresh of flight configuration.", new SPCPUCycleCounter()))
		{
			Refresh();
		}
		using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667160u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Verbose, "Starting background flight configuration reloader thread.", new SPCPUCycleCounter()))
		{
			RefreshThread = new Thread(RefreshWorker);
			RefreshThread.Name = "RuntimeFlightReloader";
			RefreshThread.IsBackground = true;
			RefreshThread.Start();
		}
	}

	private void RefreshWorker()
	{
		while (true)
		{
			try
			{
				while (true)
				{
					Thread.Sleep(30000);
					RefreshUnsafe();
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
			catch (Exception ex3)
			{
				ULS.SendTraceTag(6836483u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: {0} Failed to refresh variant configuration snapshot in refresh worker due to exception. Message: {1}\tStackTrace: {2}", FlightHelper.GetCurrentAppDomain(), ex3.Message, ex3.StackTrace);
			}
		}
	}

	public VariantConfigurationSnapshot GetNewSnapshot(KeyValuePair<string, string>[] context, params KeyValuePair<string, string>[] extraContext)
	{
		try
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6845274u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Online: {0} Getting new snapshot", FlightHelper.GetCurrentAppDomain());
			}
			context = FlightContext.GetMergedContextWithAnyLanguage(context, extraContext);
			VariantObjectStore currentSnapshot = Container.GetCurrentSnapshot();
			return new VariantConfigurationSnapshotOnline(currentSnapshot, context);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6836484u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to get new snapshot due to exception. Message: {0}\tStackTrace: {1}", ex.Message, ex.StackTrace);
		}
		return null;
	}

	public VariantConfigurationSnapshot GetGlobalSnapshot()
	{
		return GlobalSnapshot;
	}

	public VariantConfigurationSnapshot GetDefaultSnapshot(SPContext spContext)
	{
		try
		{
			bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose);
			if (flag)
			{
				ULS.SendTraceTag(6845275u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Online: {0} Getting default snapshot", FlightHelper.GetCurrentAppDomain());
			}
			if (spContext == null)
			{
				throw new ArgumentNullException("spContext");
			}
			if (spContext.Web == null || !spContext.Web.PublicPropertiesInited)
			{
				ULS.SendTraceTag(6836486u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "SPContext is not fully initialized, cannot create default snapshot.");
				throw new ArgumentException("SPContext is not fully initialized, cannot create default snapshot.");
			}
			HttpContext httpRequestContext = spContext.HttpRequestContext;
			string key = "VCSNAPSHOT";
			if (!FlightContext.IsThreadCultureSet())
			{
				key = "VCNOCULTURESNAPSHOT";
				if (flag)
				{
					ULS.SendTraceTag(6845276u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Thread UI culture is not set when snapshot is created. Only UILanguage=any will work until thread culture is set.");
				}
			}
			VariantConfigurationSnapshot variantConfigurationSnapshot = null;
			if (httpRequestContext != null && httpRequestContext.Items.Contains(key))
			{
				variantConfigurationSnapshot = (VariantConfigurationSnapshot)httpRequestContext.Items[key];
				if (flag)
				{
					ULS.SendTraceTag(6845277u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Snapshot retrieved from HttpContext items cache");
				}
			}
			else
			{
				KeyValuePair<string, string>[] keyValuePairs = FlightContext.GetKeyValuePairs(spContext);
				variantConfigurationSnapshot = GetNewSnapshot(keyValuePairs);
				if (httpRequestContext != null)
				{
					httpRequestContext.Items[key] = variantConfigurationSnapshot;
					if (flag)
					{
						ULS.SendTraceTag(6845278u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Snapshot added to HttpContext items cache");
					}
				}
			}
			return variantConfigurationSnapshot;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6836488u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to get default snapshot due to exception. Message: {0}\tStackTrace: {1}", ex.Message, ex.StackTrace);
		}
		return null;
	}

	public bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, KeyValuePair<string, string>[] extraContext)
	{
		try
		{
			IExpFeatureToggle expFeature = GetExpFeature<IExpFeatureToggle>(spContext, featureId, extraContext);
			if (expFeature == null)
			{
				ULS.SendTraceTag(6836489u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "Online: Failed to get feature {0} state because feature is null", featureId);
				return false;
			}
			return expFeature.Enabled;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6836490u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to get feature {0} state due to exception. Message: {1}\tStackTrace: {2}", featureId, ex.Message, ex.StackTrace);
		}
		return false;
	}

	public T GetExpFeature<T>(SPContext spContext, ExpFeatureId featureId, params KeyValuePair<string, string>[] extraContext) where T : class, IExpFeature
	{
		try
		{
			VariantConfigurationSnapshot defaultSnapshot = GetDefaultSnapshot(spContext);
			if (defaultSnapshot == null)
			{
				ULS.SendTraceTag(6845279u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to get feature {0} because snapshot is null", featureId);
				return null;
			}
			return defaultSnapshot.GetExpFeature<T>(featureId, extraContext);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6836491u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: Failed to get feature {0} due to exception. Message: {1}\tStackTrace: {2}", featureId, ex.Message, ex.StackTrace);
		}
		return null;
	}

	public bool Refresh()
	{
		try
		{
			RefreshUnsafe();
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6836492u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Online: {0} Failed to refresh variant configuration snapshot due to exception. Message: {1}\tStackTrace: {2}", FlightHelper.GetCurrentAppDomain(), ex.Message, ex.StackTrace);
		}
		return false;
	}

	private VariantConfigurationSnapshot GetNewGlobalSnapshot()
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(6836493u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Online: {0} Getting new global snapshot", FlightHelper.GetCurrentAppDomain());
		}
		KeyValuePair<string, string>[] keyValuePairs = FlightContext.GetKeyValuePairs();
		return GetNewSnapshot(keyValuePairs);
	}

	private void RefreshUnsafe()
	{
		using (new SPLoggingLockTag(18667162u, RefreshLock))
		{
			string name = $"Online: {FlightHelper.GetCurrentAppDomain()} Flighting RefreshUnsafe Scope";
			using (new SPTaskUsageMonitoredScope(null, name))
			{
				long highestGlobalVersion = SPFlightGlobalVersion.GetHighestGlobalVersion();
				long highestFoRGlobalVersionRead = HighestFoRGlobalVersionRead;
				highestFoRGlobalVersionRead = SPFlightGlobalVersion.GetHighestFoRGlobalVersion();
				ULS.SendTraceTag(6845280u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} HighestGlobalVersionRead = {1}, highestGlobalVersionInDb = {2}, HighestFoRGlobalVersionRead = {3}, highestFoRGlobalVersionInDb = {4}", FlightHelper.GetCurrentAppDomain(), HighestGlobalVersionRead, highestGlobalVersion, HighestFoRGlobalVersionRead, highestFoRGlobalVersionRead);
				if (highestGlobalVersion == -1 || HighestGlobalVersionRead < highestGlobalVersion || HighestFoRGlobalVersionRead < highestFoRGlobalVersionRead)
				{
					RuntimeFlightReloader.Reload();
					GlobalSnapshot = GetNewGlobalSnapshot();
					HighestGlobalVersionRead = highestGlobalVersion;
					HighestFoRGlobalVersionRead = highestFoRGlobalVersionRead;
					ULS.SendTraceTag(6836495u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Flights up to global version {1} and F.o.R. global version {2} are read into memory.", FlightHelper.GetCurrentAppDomain(), HighestGlobalVersionRead, HighestFoRGlobalVersionRead);
				}
				else
				{
					ULS.SendTraceTag(6836496u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} No flight changes detected.", FlightHelper.GetCurrentAppDomain());
				}
			}
			if (FlightHelper.ShouldEnableProdCustomerSet())
			{
				name = $"Online: {FlightHelper.GetCurrentAppDomain()} ProdCustomerSet Refresh Scope";
				using (new SPTaskUsageMonitoredScope(null, name))
				{
					long highestGlobalVersion2 = SPProdCustomerSetGlobalVersion.GetHighestGlobalVersion();
					ULS.SendTraceTag(21760208u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} HighestProdCustomerSetGlobalVersionInDb = {1}, HighestProdCustomerSetGlobalVersionRead = {2}", FlightHelper.GetCurrentAppDomain(), highestGlobalVersion2, HighestProdCustomerSetGlobalVersionRead);
					if (highestGlobalVersion2 == -1 || HighestProdCustomerSetGlobalVersionRead < highestGlobalVersion2)
					{
						RuntimeProdCustomerSetReloader.Reload();
						HighestProdCustomerSetGlobalVersionRead = highestGlobalVersion2;
						ULS.SendTraceTag(21760209u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} ProdCustomerSets up to global version {1} are read into memory.", FlightHelper.GetCurrentAppDomain(), HighestProdCustomerSetGlobalVersionRead);
					}
					else
					{
						ULS.SendTraceTag(21760210u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} No ProdCustomerSet changes detected.", FlightHelper.GetCurrentAppDomain());
					}
					return;
				}
			}
			ULS.SendTraceTag(21760211u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Not turn on ProdCustomerSet feature.", FlightHelper.GetCurrentAppDomain());
		}
	}
}
