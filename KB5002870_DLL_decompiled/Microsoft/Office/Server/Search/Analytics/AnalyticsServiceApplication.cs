using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.ContentEngine.Util.Tags;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Ceres.CoreServices.Utils.Azure.ConfigSystem;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.Monitoring;
using Microsoft.Ceres.Monitoring.Signals;
using Microsoft.Ceres.Monitoring.Signals.Reliability;
using Microsoft.Fast.DescriptiveMonitoring;
using Microsoft.Fast.DescriptiveMonitoring.Bootstrap.Logging;
using Microsoft.Fast.DescriptiveMonitoring.Bootstrap.Reliability;
using Microsoft.Fast.DescriptiveMonitoring.Metrics;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics.SignalStore;
using Microsoft.Office.Server.Search.ContentProcessing.Util;
using Microsoft.Office.Server.Search.ContentPush;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AnalyticsServiceApplication
{
	private class SignalsInitialized
	{
	}

	private const string HeartbeatProbeTenantPrefix = "a830edad9050849xamhb";

	internal const int DefaultSignalLifeTime = 1;

	internal const int MaxSignalLifeTime = 3;

	internal const int AnalyticsUsageEventBatchSize = 100;

	internal const int MillisecondsToWaitBeforeRetry = 60000;

	internal const int MaxTokenCacheCapacity = 1000;

	internal const string ItemTypeKey = "ItemType";

	internal const string AttachmentValue = "Attachment";

	private const int ActorSlots = 64000;

	private static readonly Guid NewActorIdSchemeKillSwitch;

	private static readonly Guid AnalyticsUseScsConfigSystem;

	private static readonly Guid SkipS2OKillSwitch;

	private static readonly Guid UseScsConfigKillSwitch;

	private static readonly Guid RefreshTokenOnUnauthorizedKillSwitch;

	private static readonly Guid SupportQueryHistoryExport;

	private static readonly ConcurrentDictionary<Guid, byte> HeartbeatTenants;

	private SearchServiceApplication app;

	private RawEventStore rawEventStore;

	private AnalyticsReportingApi reportingApi;

	private ISet<Guid> blockedSiteCollections;

	private bool signalsToOlsInitialized;

	private static TenantTokenLruCache tenantTokenCache;

	private static SignalsMonitoringContext signalsMonitoringContext;

	private static BootstrapLogger signalsLogger;

	private static readonly Metric3D skippedS2OSignalsMetric;

	private static readonly Guid EchoSignalsToOlsV2KillSwitch;

	private static readonly Regex ValidActorIdRegex;

	private static readonly string[] RequiredPropertiesToEcho;

	private static readonly Guid BlockUserAgentsKillSwitch;

	private readonly Dictionary<string, List<string>> blockedUserAgents = new Dictionary<string, List<string>>();

	internal static IDictionary<string, ISignalValidator> SignalValidators;

	private readonly object signalsInitializedMutex = new SignalsInitialized();

	private static readonly SemaphoreSlim[] actorSemaphores;

	private static bool RefreshTokenOnUnauthorized => !SPKillSwitch.IsActivated(RefreshTokenOnUnauthorizedKillSwitch, "03/06/2018", "FAST_S2O_RefreshTokenOnUnauthorized");

	private static void InitializeCeresMonitoringFactory()
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			SPFarm local = SPFarm.Local;
			string text = ((SPPersistedObject)local).Properties["FarmLabel"] as string;
			int value = local.InitializationSettings.GetValue<int>("GridFarmId");
			string text2 = null;
			if (!string.IsNullOrEmpty(text) && text.EndsWith("_FederatedSearch"))
			{
				text2 = text.Substring(0, text.Length - "_FederatedSearch".Length);
			}
			if (SearchAdminUtils.IsSpo() && text2 != null && value > 0)
			{
				string text3 = TryGetAzureMAFarmRecoveryState();
				string machineName = Environment.MachineName;
				dictionary.Add("CeresMonitoring.MonitoringAccount", "FastSpo");
				dictionary.Add("CeresMonitoring.DefaultDimensions", $"FarmLabel:{text};FarmId:{value};Region:{SPFarm.GeoLocation};FarmState:{text3};Server:{machineName}");
				dictionary.Add("CeresMonitoring.Service", text2);
				dictionary.Add("CeresMonitoring.Role", Environment.MachineName.Substring(0, 3));
				dictionary.Add("CeresMonitoring.RoleInstance", Environment.MachineName);
				CeresMonitoringConfig val = new CeresMonitoringConfig((IDictionary<string, object>)dictionary);
				CeresMonitoringContextFactory.Init(val);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(19175367u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "[S2O] Caught exeption while initializing signal monitoring context. Message: {0} Trace: {1}", ex3.Message, ex3.StackTrace);
		}
	}

	private void InitializeSignalsToOls()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		if (!SearchAdminUtils.IsSpo())
		{
			return;
		}
		IConfigSystemClient configClient = null;
		string scsEndpoint = app.ScsEndpoint;
		if (!SPKillSwitch.IsActivated(AnalyticsUseScsConfigSystem, "2017-07-11", "Analytics_UseScsConfigSettings") && IsConfigSystemActive() && !string.IsNullOrEmpty(scsEndpoint))
		{
			AzureApiConfiguration val = new AzureApiConfiguration();
			val.EndPointAddress = scsEndpoint;
			val.ContentFarmId = app.ScsContentFarmId;
			val.FarmId = app.ScsFarmId;
			val.ServiceTenant = app.ScsServiceTenant;
			val.FrontendServiceTenant = app.SPOServiceTenantID;
			val.TestId = app.ScsTestId;
			val.Owner = SearchContentServiceClientHelper.GetFarmOwnerIdentity();
			AzureApiConfiguration val2 = val;
			ICredentials credentials = SearchContentServiceClientHelper.GetCredentials((string)null, val2.ServiceTenant);
			configClient = ConfigSystemClientFactory.CreateConfigSystemClient(credentials, (IAzureApiConfiguration)(object)val2, "S2O", "ScsConfig");
			if (!SPKillSwitch.IsActivated(BlockUserAgentsKillSwitch, "2017-08-10", "S2O_BlockUserAgents"))
			{
				blockedUserAgents.Clear();
				InitializeBlockedUserAgents(configClient, "Modified", "signals.modified.blockeduseragents");
				InitializeBlockedUserAgents(configClient, "Viewed", "signals.viewed.blockeduseragents");
			}
		}
		InitializeBlockedSiteCollections(configClient);
	}

	private static bool IsConfigSystemActive()
	{
		if (SPKillSwitch.IsActivated(UseScsConfigKillSwitch, "2017-06-28", "SPOOLS_UseScsConfigSettings"))
		{
			return false;
		}
		VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
		IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.OfficeGraphUseScsConfigSystem, new KeyValuePair<string, string>[0]);
		ULS.SendTraceTag(25809349u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, expFeature.Enabled ? "OfficeGraph use scs config system feature is enabled." : "OfficeGraph use scs config system feature is disabled.");
		return expFeature.Enabled;
	}

	private void InitializeBlockedSiteCollections(IConfigSystemClient configClient)
	{
		blockedSiteCollections = new HashSet<Guid>();
		string text = ((configClient == null) ? SsaUtil.GetStringProperty(app, "S20_BlockedSiteCollections", string.Empty) : configClient.GetConfigSetting("s2o.blockedsitecollections"));
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split(new char[1] { ':' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (Guid.TryParse(text2, out var result))
			{
				blockedSiteCollections.Add(result);
				continue;
			}
			ULS.SendTraceTag(24469658u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] Ignoring blocked site collection {0} because it cannot be parsed as a valid Guid.", text2);
		}
	}

	private void InitializeBlockedUserAgents(IConfigSystemClient configClient, string action, string setting)
	{
		string configSetting = configClient.GetConfigSetting(setting);
		if (!string.IsNullOrEmpty(configSetting))
		{
			string[] array = configSetting.Split(new string[1] { "," }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length > 0)
			{
				blockedUserAgents.Add(action, new List<string>(array));
			}
		}
	}

	private static string TryGetAzureMAFarmRecoveryState()
	{
		string result = "<null>";
		try
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\AzureMA");
			if (registryKey != null)
			{
				object value = registryKey.GetValue("MONITORING_ISRECOVERY");
				if (value != null && !string.IsNullOrWhiteSpace(value.ToString()))
				{
					result = value.ToString();
				}
			}
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(24381574u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "Exception trying to retrieve {0} property. {1}", "MONITORING_ISRECOVERY", ex2.Message);
		}
		return result;
	}

	static AnalyticsServiceApplication()
	{
		NewActorIdSchemeKillSwitch = new Guid("e402bf32-1db4-4b31-80af-06da6ebd2a5b");
		AnalyticsUseScsConfigSystem = new Guid("01011B52-9491-4C55-9EC5-3188FB67F495");
		SkipS2OKillSwitch = new Guid("1c86886a-1250-496d-b6a4-93a550765a76");
		UseScsConfigKillSwitch = new Guid("8A03119C-BA24-41A5-A3CD-570D16EB9F5D");
		RefreshTokenOnUnauthorizedKillSwitch = new Guid("6fe695bb-674d-4f97-a1f8-8471d3388bcc");
		SupportQueryHistoryExport = new Guid("eaf3069a-4678-4dbd-b773-dd1713755f53");
		HeartbeatTenants = new ConcurrentDictionary<Guid, byte>();
		tenantTokenCache = new TenantTokenLruCache(1000);
		EchoSignalsToOlsV2KillSwitch = new Guid("2a2b7033-b9ec-4799-9a69-79b9c62de8e8");
		ValidActorIdRegex = new Regex(".*@.*\\.\\w+$", RegexOptions.Compiled);
		RequiredPropertiesToEcho = new string[4] { "SiteId", "ListId", "WebId", "UniqueId" };
		BlockUserAgentsKillSwitch = new Guid("f4d423da-4ba9-4a2d-a33a-01c1bf2cd418");
		SignalValidators = new Dictionary<string, ISignalValidator>
		{
			{
				TagUtils.TagSignalAction,
				new TagSignalValidator()
			},
			{
				TagUtils.FollowSignalAction,
				new FollowSignalValidator()
			}
		};
		actorSemaphores = (from i in Enumerable.Range(0, 64000)
			select new SemaphoreSlim(1)).ToArray();
		InitializeCeresMonitoringFactory();
		signalsMonitoringContext = CeresMonitoringContextFactory.GetContext<SignalsMonitoringContext>();
		signalsLogger = ((MonitoringContext<BootstrapLog, BootstrapLogEvent>)(object)signalsMonitoringContext).Log.GetLogger("SignalsToOls");
		skippedS2OSignalsMetric = ((MonitoringContext)signalsMonitoringContext).Metrics.GetMetric03D("S2O", "SkippedSignals", "Source", "SignalType", "Reason");
		ULS.SendTraceTag(19175368u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "[S2O] Signals monitoring context created");
	}

	public AnalyticsServiceApplication(SearchServiceApplication app)
	{
		if ((SPPersistedObject)(object)app == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("app");
		}
		this.app = app;
		rawEventStore = new RawEventStore(this.app);
		reportingApi = new AnalyticsReportingApi(this.app);
		Flighting.InitializeSharePointFlighting();
		try
		{
			EnsureSignalsInitialized();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24975584u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] Failed initializing singals pipeline: {0}.", ex);
		}
	}

	private void EnsureSignalsInitialized()
	{
		lock (signalsInitializedMutex)
		{
			if (!signalsToOlsInitialized)
			{
				InitializeSignalsToOls();
				signalsToOlsInitialized = true;
			}
		}
	}

	public void SendAnalyticsUsageEventsToEventStore(IList<AnalyticsUsageEvent> entriesList)
	{
		rawEventStore.AddAnalyticsDataBatch(entriesList);
	}

	public void SendAnalyticsUsageEvents(IList<AnalyticsUsageEvent> entriesList)
	{
		SendAnalyticsUsageEventsToEventStore(entriesList);
		if (SearchAdminUtils.IsSpo() && !VariantConfiguration.IsFeatureEnabled((ExpFeatureId)1818864123))
		{
			AnalyticsUsageDataToSignalStore.SendSignalsToSignalStore(entriesList, app, 100);
		}
	}

	private void EnforceMaxSignalLifeTime(AnalyticsSignal signal)
	{
		if (signal.Action.ExpireTime > DateTime.UtcNow.AddMonths(3))
		{
			signal.Action.ExpireTime = DateTime.UtcNow.AddMonths(3);
		}
	}

	private void EnforceSignalValues(AnalyticsSignal signal)
	{
		if (signal.Action.UserTime <= DateTime.MinValue.AddMonths(1))
		{
			signal.Action.UserTime = DateTime.UtcNow;
		}
		if (signal.Action.ExpireTime <= DateTime.MinValue.AddMonths(1))
		{
			signal.Action.ExpireTime = signal.Action.UserTime.AddMonths(1);
		}
		EnforceMaxSignalLifeTime(signal);
	}

	private static bool IsValidEmail(string address, out MailAddress mailAddress)
	{
		mailAddress = null;
		if (string.IsNullOrEmpty(address))
		{
			return false;
		}
		try
		{
			mailAddress = new MailAddress(address);
		}
		catch (FormatException)
		{
		}
		return mailAddress != null;
	}

	private bool ShouldEchoSignal(AnalyticsSignal signal)
	{
		if (signal == null)
		{
			return false;
		}
		if (signal.Action == null)
		{
			skippedS2OSignalsMetric.Log(1L, signal.Source, "N/A", "MissingAction");
			return false;
		}
		if (signal.Actor == null || string.IsNullOrEmpty(signal.Actor.Id))
		{
			skippedS2OSignalsMetric.Log(1L, signal.Source, signal.Action.ActionType, "MissingActor");
			return false;
		}
		if (!SpoSignalToOlsEquivalentMapper.IsMappableSignalActionType(signal.Action.ActionType))
		{
			skippedS2OSignalsMetric.Log(1L, signal.Source, signal.Action.ActionType, "UnmappableActionType");
			return false;
		}
		if (signal.Item == null)
		{
			skippedS2OSignalsMetric.Log(1L, signal.Source, signal.Action.ActionType, "MissingItem");
			return false;
		}
		if (signal.Item.Properties == null)
		{
			skippedS2OSignalsMetric.Log(1L, signal.Source, signal.Action.ActionType, "MissingItemProperties");
			return false;
		}
		if (!SPKillSwitch.IsActivated(SkipS2OKillSwitch, "2017-10-11", "S2O_SkipS2O") && signal.Item.Properties.TryGetValue("SendToS2O", out var value) && bool.TryParse(value, out var result) && !result)
		{
			skippedS2OSignalsMetric.Log(1L, signal.Source, signal.Action.ActionType, "SkipS2O");
			return false;
		}
		if (signal.Item.Properties.TryGetValue("ItemType", out var value2) && value2 == "Attachment")
		{
			skippedS2OSignalsMetric.Log(1L, signal.Source, signal.Action.ActionType, "Attachment");
			return false;
		}
		if (!RequiredPropertiesToEcho.All((string p) => signal.Item.Properties.TryGetValue(p, out var value4) && !string.IsNullOrEmpty(value4)))
		{
			skippedS2OSignalsMetric.Log(1L, signal.Source, signal.Action.ActionType, "MissingRequiredProperty");
			return false;
		}
		if (TryParseSiteIdFromSignal(signal, out var siteId) && blockedSiteCollections.Contains(siteId))
		{
			skippedS2OSignalsMetric.Log(1L, signal.Source, signal.Action.ActionType, "BlockedSiteCollection");
			return false;
		}
		if (!SPKillSwitch.IsActivated(BlockUserAgentsKillSwitch, "2017-08-10", "S2O_BlockUserAgents") && blockedUserAgents.TryGetValue(signal.Action.ActionType, out var value3))
		{
			if (signal.Action.Properties != null && signal.Action.Properties.TryGetValue("UserAgent", out var userAgent) && value3.Any((string prefix) => userAgent.StartsWith(prefix, StringComparison.InvariantCultureIgnoreCase)))
			{
				skippedS2OSignalsMetric.Log(1L, signal.Source, signal.Action.ActionType, "BlockedUserAgent");
				return false;
			}
		}
		return true;
	}

	private bool TryParseSiteIdFromSignal(AnalyticsSignal signal, out Guid siteId)
	{
		if (signal.Item.Properties.TryGetValue("SiteId", out var value) && Guid.TryParse(value, out var result))
		{
			siteId = result;
			return true;
		}
		siteId = Guid.Empty;
		return false;
	}

	private bool IsIgnoredHeartbeatTenant(Guid tenantId, string itemUrl)
	{
		if (HeartbeatTenants.ContainsKey(tenantId))
		{
			return true;
		}
		Uri uri = new Uri(itemUrl);
		if (uri.Host.StartsWith("a830edad9050849xamhb"))
		{
			ULS.SendTraceTag(21496210u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] TenantId '{0}' is a heartbeat tenant, skipping signals for it from now and onwards.", tenantId);
			HeartbeatTenants.TryAdd(tenantId, 0);
			return true;
		}
		return false;
	}

	private bool IsIgnoredHeartbeatTenant(Guid tenantId, string actorId, out string tenantUrl)
	{
		tenantUrl = string.Empty;
		if (HeartbeatTenants.ContainsKey(tenantId))
		{
			return true;
		}
		MailAddress smtpAddress = null;
		if (TryGetSmtpAddress(actorId, out smtpAddress, out var errorCode))
		{
			tenantUrl = smtpAddress.Host;
		}
		else
		{
			ULS.SendTraceTag(17073216u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] Failed to obtain O365 company url. Parsing ActorId '<name>{0}</name>' for TenantId '{1}' failed with error '{1}'. Default 'common' authority Url will be used for AAD authentication.", actorId, tenantId, errorCode.ToString());
		}
		if (!string.IsNullOrEmpty(tenantUrl) && tenantUrl.StartsWith("a830edad9050849xamhb"))
		{
			ULS.SendTraceTag(24469659u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] TenantId '{0}' is a heartbeat tenant, skipping signals for it from now and onwards.", tenantId);
			HeartbeatTenants.TryAdd(tenantId, 0);
			return true;
		}
		return false;
	}

	private void EchoSignalsToOls(IList<AnalyticsSignal> signals, Guid correlationId)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		DateTime utcNow = DateTime.UtcNow;
		Guid guid = correlationId;
		ULS.CorrelationCloseExistingAndStartNew(guid);
		string certificateThumbprint = null;
		bool certificateFallback = false;
		bool exoDomainuriFallback = false;
		bool aadInstanceUriFallback = false;
		List<Task<SpoToOlsResult>> list = new List<Task<SpoToOlsResult>>();
		SpoSignalToOlsLogSession logSession = new SpoSignalToOlsLogSession(new SpoSignalToOlsSlapiLogger());
		try
		{
			List<AnalyticsSignal> source = signals.Where(ShouldEchoSignal).ToList();
			if (!source.Any())
			{
				return;
			}
			var enumerable = from s in source
				group s by new { s.Actor.TenantId };
			using (((MonitoringContext)signalsMonitoringContext).Correlation.CorrelationScope)
			{
				Lazy<X509Certificate2> lazyLoadedCertificate = new Lazy<X509Certificate2>(() => InitializeCertificate(out certificateThumbprint, out certificateFallback));
				Lazy<Uri> lazyLoadedExchangeDomainUri = new Lazy<Uri>(() => SpoToOlsAuthentication.GetExchangeOnlineDomainUri(out exoDomainuriFallback));
				Lazy<Uri> lazyLoadedaadUri = new Lazy<Uri>(() => SpoToOlsAuthentication.GetAadUri(out aadInstanceUriFallback));
				foreach (var item in enumerable)
				{
					var enumerable2 = from s in item
						group s by new { s.Actor.Id };
					if (!enumerable2.Any())
					{
						continue;
					}
					string id = enumerable2.First().Key.Id;
					if (IsIgnoredHeartbeatTenant(item.Key.TenantId, id, out var tenantUrl))
					{
						continue;
					}
					TenantTokenLruCache.TenantTokenEntry tenantTokenEntry = tenantTokenCache.GetValue(item.Key.TenantId);
					bool tokenReadFromCache = false;
					Lazy<Task<Tuple<AppTokenInfo, int>>> lazy;
					if (tenantTokenEntry == null)
					{
						ULS.SendTraceTag(17409618u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "[S2O] Token not found in cache or expired for tenant: {0}. Retrieve from AAD instead.", item.Key.TenantId.ToString());
						lazy = new Lazy<Task<Tuple<AppTokenInfo, int>>>(async () => await SpoToOlsAuthentication.GetAppTokenWithRetriesAsync(tenantUrl, lazyLoadedCertificate.Value, lazyLoadedaadUri.Value, lazyLoadedExchangeDomainUri.Value, 60000, correlationId));
					}
					else
					{
						ULS.SendTraceTag(17409619u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "[S2O] Token retrieved from cache for tenant: {0}. Key {1}. Value {2}", item.Key.TenantId.ToString(), tenantTokenEntry.Key, tenantTokenEntry.Value);
						tokenReadFromCache = true;
						lazy = new Lazy<Task<Tuple<AppTokenInfo, int>>>(async () => await Task.FromResult(new Tuple<AppTokenInfo, int>(new AppTokenInfo
						{
							AppToken = tenantTokenEntry.Value,
							ExpiresOn = tenantTokenEntry.ExpiresOn
						}, 1)));
					}
					ULS.SendTraceTag(8938651u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "[S2O] EchoSignalsToOls feature is enabled for tenant {0}.", item.Key.TenantId);
					foreach (var item2 in enumerable2)
					{
						long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
						list.AddRange(BuildTasksList(correlationId, item2.ToArray(), lazy.Value, elapsedMilliseconds, lazyLoadedExchangeDomainUri.Value, tokenReadFromCache, lazyLoadedCertificate.Value, lazyLoadedaadUri.Value, tenantUrl, utcNow, logSession));
					}
				}
				if (!list.Any())
				{
					ULS.SendTraceTag(17957888u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "[S2O] No signals to process");
				}
				ULS.CorrelationCloseExistingAndStartNew(guid);
				guid = Guid.Empty;
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			if (guid != Guid.Empty)
			{
				ULS.CorrelationCloseExistingAndStartNew(guid);
			}
			stopwatch.Stop();
			ULS.SendTraceTag(9315272u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, $"[S2O] BATCH FAILURE - Unexpected exception thrown when echoing tasks: Message='{ex3.Message}' Trace='{ex3}' Time={stopwatch.ElapsedMilliseconds}ms ({certificateFallback} :  {GetThumbprintValueForLogging(certificateThumbprint)} :  {exoDomainuriFallback} :  {aadInstanceUriFallback})");
		}
	}

	private static string GetThumbprintValueForLogging(string certificateThumbprint)
	{
		if (!string.IsNullOrEmpty(certificateThumbprint))
		{
			return certificateThumbprint.Substring(0, 5);
		}
		return string.Empty;
	}

	private static X509Certificate2 InitializeCertificate(out string certificateThumbprint, out bool certificateFallback)
	{
		certificateFallback = false;
		certificateThumbprint = SpoToOlsAuthentication.GetCertificateThumbprint();
		if (certificateThumbprint == null)
		{
			certificateThumbprint = SpoToOlsAuthentication.EdogOfficeGraphCertThumbprint;
			certificateFallback = true;
		}
		X509Certificate2 certificate = SpoToOlsAuthentication.GetCertificate(certificateThumbprint);
		if (certificate == null)
		{
			ULS.SendTraceTag(17957890u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] Certificate not found {0}", GetThumbprintValueForLogging(certificateThumbprint));
			throw new Exception("OfficeGraph certificate not found.");
		}
		return certificate;
	}

	private static IEnumerable<Task<SpoToOlsResult>> BuildTasksList(Guid correlationId, AnalyticsSignal[] actorGroup, Task<Tuple<AppTokenInfo, int>> appTokenTask, long appTokenDispatchEndTime, Uri exchangeDomainUri, bool tokenReadFromCache, X509Certificate2 certificate, Uri azureActiveDirectoryUri, string authorityUrl, DateTime batchReceived, SpoSignalToOlsLogSession logSession)
	{
		List<Task<SpoToOlsResult>> list = new List<Task<SpoToOlsResult>>();
		if (!actorGroup.Any())
		{
			return list;
		}
		Task<SpoToOlsResult> task = SendSignalToOlsButLimitSignalsPerActorAsync(actorGroup[0], appTokenTask, appTokenDispatchEndTime, exchangeDomainUri, correlationId, tokenReadFromCache, certificate, azureActiveDirectoryUri, authorityUrl, batchReceived, logSession);
		list.Add(task);
		for (int i = 1; i < actorGroup.Length; i++)
		{
			AnalyticsSignal signal = actorGroup[i];
			Task<Task<SpoToOlsResult>> task2 = task.ContinueWith((Task<SpoToOlsResult> precedent) => SendSignalToOlsButLimitSignalsPerActorAsync(signal, appTokenTask, appTokenDispatchEndTime, exchangeDomainUri, correlationId, tokenReadFromCache, certificate, azureActiveDirectoryUri, authorityUrl, batchReceived, logSession));
			task = task2.Unwrap();
			list.Add(task);
		}
		return list;
	}

	private static async Task<SpoToOlsResult> SendSignalToOlsButLimitSignalsPerActorAsync(AnalyticsSignal signal, Task<Tuple<AppTokenInfo, int>> appTokenTask, long appTokenDispatchEndTime, Uri exchangeEndpointUri, Guid correlationId, bool tokenReadFromCache, X509Certificate2 certificate, Uri azureActiveDirectoryUri, string authorityUrl, DateTime batchReceived, SpoSignalToOlsLogSession logSession)
	{
		int hash = Math.Abs(signal.Actor.Id.GetHashCode());
		SemaphoreSlim semaphore = actorSemaphores[hash % actorSemaphores.Length];
		await semaphore.WaitAsync();
		try
		{
			return await SendSignalToOlsAsync(signal, appTokenTask, appTokenDispatchEndTime, exchangeEndpointUri, correlationId, tokenReadFromCache, certificate, azureActiveDirectoryUri, authorityUrl, batchReceived, logSession);
		}
		finally
		{
			semaphore.Release();
		}
	}

	internal static async Task<SpoToOlsResult> SendSignalToOlsAsync(AnalyticsSignal signal, Task<Tuple<AppTokenInfo, int>> appTokenTask, long appTokenDispatchEndTime, Uri exchangeEndpointUri, Guid correlationId, bool tokenReadFromCache, X509Certificate2 certificate, Uri azureActiveDirectoryUri, string authorityUrl, DateTime batchReceived, SpoSignalToOlsLogSession logSession)
	{
		SpoToOlsResult result;
		if (!SPKillSwitch.IsActivated(EchoSignalsToOlsV2KillSwitch, "11/1/2015", "COD_EchoSignalsToOlsV2"))
		{
			if (appTokenTask != null)
			{
				try
				{
					Tuple<AppTokenInfo, int> appTokenResult = await appTokenTask.ConfigureAwait(continueOnCapturedContext: false);
					if (!tokenReadFromCache)
					{
						tenantTokenCache.Set(signal.Actor.TenantId, appTokenResult.Item1.AppToken, appTokenResult.Item1.ExpiresOn);
					}
				}
				catch (UnableToRetrieveAppTokenException)
				{
					ULS.SendTraceTag(20570568u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "[S2O] Failed to update tenant token cache as app token was not retrieved");
				}
			}
			result = await EchoSignalToOlsV2Async(signal, exchangeEndpointUri, azureActiveDirectoryUri, authorityUrl, certificate, correlationId, appTokenDispatchEndTime, batchReceived).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			result = await EchoSignalToOlsAsync(signal, appTokenTask, appTokenDispatchEndTime, exchangeEndpointUri, correlationId, tokenReadFromCache, certificate, azureActiveDirectoryUri, authorityUrl, batchReceived).ConfigureAwait(continueOnCapturedContext: false);
		}
		ULS.CorrelationCloseExistingAndStartNew(correlationId);
		if (result == null)
		{
			ULS.SendTraceTag(20473992u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, string.Format("[S2O] SIGNAL FAILURE: {0}", "Null result"));
			signalsLogger.Info("[S2O] SIGNAL FAILURE: CorrelationId:{0} {1}", new object[2] { correlationId, "Null result" });
			return null;
		}
		if (result.SuccessfullyStoredOrThrottledDueToRecentSimilarAction())
		{
			ULS.SendTraceTag(18405513u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, $"[S2O] SIGNAL SUCCESS: {result}");
			signalsLogger.Info("[S2O] SIGNAL SUCCESS: CorrelationId:{0} {1}", new object[2]
			{
				correlationId,
				result.ToNonPIIString()
			});
		}
		else
		{
			ULS.SendTraceTag(18405514u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, $"[S2O] SIGNAL FAILURE: {result}");
			signalsLogger.Info("[S2O] SIGNAL FAILURE: CorrelationId:{0} {1}", new object[2]
			{
				correlationId,
				result.ToNonPIIString()
			});
		}
		SPMonitoredScope val = new SPMonitoredScope("SpoSignalsToOls");
		try
		{
			val.Id = correlationId;
			logSession.Log(new SpoToOlsResult[1] { result });
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	internal static async Task<HttpResult> TryConstructTokenAndPostAsync(Guid tenantId, string smtpAddress, Uri aadUri, string tenantAuthorityAadUri, X509Certificate2 certificate, Uri exchangeUri, string postRelativeExchangeUri, string postData, Guid correlationId)
	{
		TenantTokenLruCache.TenantTokenEntry tenantTokenEntry = tenantTokenCache.GetValue(tenantId);
		TokenHttpResult tokenResult;
		if (tenantTokenEntry != null && tenantTokenEntry.ExpiresOn > DateTime.UtcNow.AddMinutes(2.0))
		{
			tokenResult = new TokenHttpResult
			{
				Succeeded = true,
				AppTokenReadFromCache = true,
				AppTokenInfo = new AppTokenInfo
				{
					AppToken = tenantTokenEntry.Value,
					ExpiresOn = tenantTokenEntry.ExpiresOn
				}
			};
		}
		else
		{
			tokenResult = new TokenHttpResult();
			BootstrapReliabilityMonitor appTokenRetrievalMonitor = ((CeresMonitoringContextBase<SignalsReliabilityCategory>)(object)signalsMonitoringContext).Reliability.AppTokenRetrieval.StartMonitor();
			try
			{
				int num = default(int);
				_ = num;
				_ = 0;
				try
				{
					AppTokenInfo appTokenInfo = await SpoToOlsAuthentication.GetAppTokenAsync(tenantAuthorityAadUri, certificate, aadUri, exchangeUri, correlationId).ConfigureAwait(continueOnCapturedContext: false);
					if (appTokenInfo == null)
					{
						throw new AppTokenInfoNullException();
					}
					tokenResult.Succeeded = true;
					tokenResult.AppTokenInfo = appTokenInfo;
					appTokenRetrievalMonitor.Success((string)null);
					tenantTokenCache.Set(tenantId, appTokenInfo.AppToken, appTokenInfo.ExpiresOn);
				}
				catch (AppTokenInfoNullException)
				{
					tokenResult.Error = new ErrorInfo
					{
						ErrorCode = "AppTokenInfoNull"
					};
				}
				catch (CertificateNotFoundException)
				{
					tokenResult.Error = new ErrorInfo
					{
						ErrorCode = "CertificateNotFound"
					};
				}
				catch (UnableToRetrieveAppTokenException ex3)
				{
					Exception innerException = ex3.InnerException;
					AdalServiceException ex4;
					AdalException ex5;
					if (innerException == null)
					{
						tokenResult.Error = new ErrorInfo
						{
							ErrorCode = "UnableToRetrieve"
						};
					}
					else if ((ex4 = (AdalServiceException)(object)((innerException is AdalServiceException) ? innerException : null)) != null)
					{
						tokenResult.Error = new ErrorInfo
						{
							ErrorCode = string.Format("{0}::{1}::{2}", "AdalServiceException", ex4.StatusCode, ((AdalException)ex4).ErrorCode),
							HttpCode = (HttpStatusCode)ex4.StatusCode
						};
					}
					else if ((ex5 = (AdalException)(object)((innerException is AdalException) ? innerException : null)) != null)
					{
						tokenResult.Error = new ErrorInfo
						{
							ErrorCode = string.Format("{0}::{1}", "AdalException", ex5.ErrorCode)
						};
					}
					else
					{
						tokenResult.Error = new ErrorInfo
						{
							ErrorCode = innerException.GetType().ToString()
						};
					}
				}
				catch (TaskCanceledException)
				{
					tokenResult.Error = new ErrorInfo
					{
						ErrorCode = "TaskCanceled"
					};
				}
				catch (Exception ex7)
				{
					tokenResult.Error = new ErrorInfo
					{
						ErrorCode = ex7.GetType().ToString()
					};
				}
				if (!tokenResult.Succeeded)
				{
					if (tokenResult.Error == null || string.IsNullOrEmpty(tokenResult.Error.ErrorCode))
					{
						tokenResult.Error = new ErrorInfo
						{
							ErrorCode = "AppTokenIsNullOrEmptyString"
						};
					}
					signalsLogger.Error("Failed to look up app token for {0}", new object[1] { tenantAuthorityAadUri });
					appTokenRetrievalMonitor.UnexpectedFailure((tokenResult.Error == null) ? "TokenResultErrorIsNull" : tokenResult.Error.ErrorCode);
					return tokenResult;
				}
			}
			finally
			{
				((IDisposable)appTokenRetrievalMonitor)?.Dispose();
			}
		}
		tokenResult.MintedToken = SpoToOlsAuthentication.MintOuterToken(smtpAddress, SpoToOlsAuthentication.NewExoScopes, tokenResult.AppTokenInfo.AppToken, new AppAssertedUserV1ClaimsProvider());
		if (string.IsNullOrEmpty(tokenResult.MintedToken))
		{
			tokenResult.Succeeded = false;
			tokenResult.Error = new ErrorInfo
			{
				ErrorCode = "MintedTokenIsNullOrEmptyString"
			};
			return tokenResult;
		}
		try
		{
			PostHttpResult postResult = await SpoToOlsAuthentication.PostAsync(tokenResult.MintedToken, exchangeUri, postRelativeExchangeUri, postData, correlationId).ConfigureAwait(continueOnCapturedContext: false);
			if (postResult != null)
			{
				postResult.AppTokenReadFromCache = tokenResult.AppTokenReadFromCache;
			}
			if (RefreshTokenOnUnauthorized && postResult.Error.HttpCode == HttpStatusCode.Unauthorized && DateTimeOffset.UtcNow.AddMinutes(-5.0) > tenantTokenEntry.CreatedTime)
			{
				ULS.SendTraceTag(36512200u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "[S2O] TryConstructTokenAndPostAsync failed with Unauthorized error for tenant {0}, and the token is older than 5 minutes. Forcing expiry now.", tenantId);
				tenantTokenEntry.ExpiresOn = DateTimeOffset.UtcNow;
			}
			return postResult;
		}
		catch (TaskCanceledException)
		{
			return new PostHttpResult
			{
				Succeeded = false,
				AppTokenReadFromCache = tokenResult.AppTokenReadFromCache,
				Error = new ErrorInfo
				{
					ErrorCode = "TaskCanceled"
				}
			};
		}
		catch (Exception ex9)
		{
			ULS.SendTraceTag(33850771u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "[S2O] TryConstructTokenAndPostAsync failed: <name>{0}</name>\r\nInner: <name>{1}</name>", ex9, ex9.InnerException);
			string errorCode = ((ex9.InnerException != null) ? $"{ex9.GetType().ToString()}<{ex9.InnerException.GetType().ToString()}>" : ex9.GetType().ToString());
			return new PostHttpResult
			{
				Succeeded = false,
				AppTokenReadFromCache = tokenResult.AppTokenReadFromCache,
				Error = new ErrorInfo
				{
					ErrorCode = errorCode
				}
			};
		}
	}

	internal static async Task<HttpResult> RetryTryConstructTokenAndPostAsync(Guid tenantId, string smtpAddress, Uri aadUri, string tenantAuthorityAadUri, X509Certificate2 certificate, Uri exchangeUri, string postRelativeExchangeUri, string postData, Guid correlationId, TimeSpan? nullableRetryTime, Guid retryId)
	{
		int currentAttempt = 1;
		HttpResult result = null;
		for (; currentAttempt <= 5; currentAttempt++)
		{
			TimeSpan retryTime = nullableRetryTime ?? TimeSpan.FromMinutes(5.0);
			if (retryTime.TotalMinutes > 5.0)
			{
				retryTime = TimeSpan.FromMinutes(5.0);
			}
			await Task.Delay(retryTime).ConfigureAwait(continueOnCapturedContext: false);
			result = await TryConstructTokenAndPostAsync(tenantId, smtpAddress, aadUri, tenantAuthorityAadUri, certificate, exchangeUri, postRelativeExchangeUri, postData, correlationId).ConfigureAwait(continueOnCapturedContext: false);
			if (result == null)
			{
				return null;
			}
			result.RetryAttempt = currentAttempt;
			ULS.CorrelationCloseExistingAndStartNew(correlationId);
			if (result.Succeeded)
			{
				ULS.SendTraceTag(20473993u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "[S2O] Retry attempt {0} ({1} RetryId:{2})", currentAttempt, result.ToString(), retryId);
				return result;
			}
			ULS.SendTraceTag(20473994u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "[S2O] Retry attempt {0} ({1} RetryId:{2})", currentAttempt, result.ToString(), retryId);
			if (!result.IsRetriable())
			{
				return result;
			}
		}
		return result;
	}

	internal static async Task<SpoToOlsResult> EchoSignalToOlsV2Async(AnalyticsSignal signal, Uri exchangeUri, Uri aadUri, string tenantAuthorityAadUri, X509Certificate2 certificate, Guid correlationId, long appTokenDispatchEndTime, DateTime batchReceived)
	{
		ULS.CorrelationCloseExistingAndStartNew(correlationId);
		BootstrapReliabilityMonitor signalsToOlsReliabilityMonitor = ((CeresMonitoringContextBase<SignalsReliabilityCategory>)(object)signalsMonitoringContext).Reliability.EchoSignalsToOls.StartMonitor();
		try
		{
			SpoToOlsResult result = new SpoToOlsResult(signal)
			{
				AppTokenDispatchTime = appTokenDispatchEndTime,
				FromUserActionToSignalBatchProcessingTime = (long)(batchReceived - signal.Action.UserTime).TotalMilliseconds
			};
			Stopwatch timer = Stopwatch.StartNew();
			DateTime signalProcessingStarted = DateTime.UtcNow;
			result.FromSignalBatchProcessingToSignalProcessingTime = (long)(signalProcessingStarted - batchReceived).TotalMilliseconds;
			try
			{
				if (!TryGetSmtpAddress(signal.Actor.Id, out var smtpAddress, out var parseErrorCode))
				{
					result.ResultCode = parseErrorCode;
					result.ErrorCode = result.ResultCode.ToString();
					signalsToOlsReliabilityMonitor.UnexpectedFailure(string.Format("{0}::{1}", "GetSmtpAddressFailed", result.ResultCode));
					return result;
				}
				string smtpAddressString = smtpAddress.ToString();
				if (string.IsNullOrEmpty(smtpAddressString))
				{
					result.ErrorCode = "SmtpAddressIsNullOrEmpty";
					signalsToOlsReliabilityMonitor.UnexpectedFailure(string.Format("{0}::{1}", "GetSmtpAddressFailed", result.ErrorCode));
					return result;
				}
				if (!TryMapSignal(signal, smtpAddressString, out var postRelativeUrl, out var postData, out var entitySet, out var logicalIdConstructed, out var mapErrorCode))
				{
					result.ResultCode = mapErrorCode;
					result.ErrorCode = result.ResultCode.ToString();
					result.EntitySet = entitySet;
					result.LogicalIdConstructedInSpo = logicalIdConstructed;
					signalsToOlsReliabilityMonitor.UnexpectedFailure(string.Format("{0}::{1}", "MapSignalToActionFailed", result.ResultCode));
					return result;
				}
				result.EntitySet = entitySet;
				result.PostData = postData;
				result.LogicalIdConstructedInSpo = logicalIdConstructed;
				long signalConversionEndTime = timer.ElapsedMilliseconds;
				result.SignalConversionTime = signalConversionEndTime;
				HttpResult httpResult = await TryConstructTokenAndPostAsync(signal.Actor.TenantId, smtpAddressString, aadUri, tenantAuthorityAadUri, certificate, exchangeUri, postRelativeUrl, postData, correlationId).ConfigureAwait(continueOnCapturedContext: false);
				if (httpResult != null && !httpResult.Succeeded && httpResult.IsRetriable())
				{
					Guid retryId = Guid.NewGuid();
					ULS.CorrelationCloseExistingAndStartNew(correlationId);
					ULS.SendTraceTag(20473995u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "[S2O] Failed first attempt. Start retrying... ({0} RetryId:{1})", httpResult.ToString(), retryId);
					BootstrapReliabilityMonitor retryEchoSignalsToOlsMonitor = ((CeresMonitoringContextBase<SignalsReliabilityCategory>)(object)signalsMonitoringContext).Reliability.RetryEchoSignalsToOls.StartMonitor();
					try
					{
						httpResult = await RetryTryConstructTokenAndPostAsync(signal.Actor.TenantId, smtpAddressString, aadUri, tenantAuthorityAadUri, certificate, exchangeUri, postRelativeUrl, postData, correlationId, httpResult.RetryAfter, retryId).ConfigureAwait(continueOnCapturedContext: false);
						if (httpResult == null)
						{
							retryEchoSignalsToOlsMonitor.UnexpectedFailure("ResultIsNull");
						}
						else if (httpResult.Succeeded)
						{
							retryEchoSignalsToOlsMonitor.Success((string)null);
						}
						else
						{
							retryEchoSignalsToOlsMonitor.UnexpectedFailure((httpResult.Error == null) ? "PostResultErrorIsNull" : httpResult.Error.ErrorCode);
						}
					}
					finally
					{
						((IDisposable)retryEchoSignalsToOlsMonitor)?.Dispose();
					}
				}
				if (httpResult != null)
				{
					if (httpResult.Error == null)
					{
						httpResult.Error = new ErrorInfo
						{
							ErrorCode = "PostResultErrorIsNull"
						};
					}
					result.ErrorCode = httpResult.Error.ErrorCode;
					result.NumberOfPostAttempts = httpResult.RetryAttempt;
					result.TokenReadFromCache = httpResult.AppTokenReadFromCache;
					if (httpResult is PostHttpResult postHttpResult)
					{
						result.HttpCode = postHttpResult.Error.HttpCode;
						result.OlsDebugInfo = new OlsDebuggingInfo
						{
							OlsCorrelationId = postHttpResult.OlsCorrelationId,
							OlsMachineName = postHttpResult.OlsMachineName,
							OlsFlightedForOfficeGraphApi = postHttpResult.FlightedForOfficeGraphApi,
							OlsFlightedForOfficeGraphStore = postHttpResult.FlightedForOfficeGraphStore
						};
						if (postHttpResult.Succeeded)
						{
							signalsToOlsReliabilityMonitor.Success((string)null);
							result.ResultCode = SpoToOlsResult.ResultStatusCode.SuccessfullySentRequest;
							if (postHttpResult.Is15MinThrottling())
							{
								result.ResultCode = SpoToOlsResult.ResultStatusCode.SuccessfullyOlsThrottledDueToRecentSimilarAction;
							}
							result.ErrorCode = result.ResultCode.ToString();
							timer.Stop();
							result.TotalTime = timer.ElapsedMilliseconds;
							result.TotalTimeUserView = (long)(DateTime.UtcNow - signal.Action.UserTime).TotalMilliseconds;
							return result;
						}
						if (postHttpResult.IsExpectedError())
						{
							result.ErrorCode = string.Format("{0}::{1}::{2}", "PostToOlsFailed", postHttpResult.Error.HttpCode, postHttpResult.Error.ErrorCode);
							signalsToOlsReliabilityMonitor.ExpectedFailure(result.ErrorCode);
							timer.Stop();
							result.TotalTime = timer.ElapsedMilliseconds;
							result.TotalTimeUserView = (long)(DateTime.UtcNow - signal.Action.UserTime).TotalMilliseconds;
							return result;
						}
						result.ErrorCode = string.Format("{0}::{1}::{2}", "PostToOlsFailed", postHttpResult.Error.HttpCode, postHttpResult.Error.ErrorCode);
					}
					else if (httpResult is TokenHttpResult tokenHttpResult)
					{
						if (tokenHttpResult.Error == null)
						{
							tokenHttpResult.Error = new ErrorInfo
							{
								ErrorCode = "TokenResultErrorIsNull"
							};
						}
						if (tokenHttpResult.IsInvalidResource())
						{
							result.ErrorCode = string.Format("{0}::{1}::{2}", "TokenRetrievalFailed", tokenHttpResult.Error.HttpCode, tokenHttpResult.Error.ErrorCode);
							if ((smtpAddressString.StartsWith("admin") || smtpAddressString.StartsWith("user")) && smtpAddressString.Contains("a830"))
							{
								result.ErrorCode += "::HeartbeatTenant";
								signalsToOlsReliabilityMonitor.ExpectedFailure(result.ErrorCode);
								timer.Stop();
								result.TotalTime = timer.ElapsedMilliseconds;
								result.TotalTimeUserView = (long)(DateTime.UtcNow - signal.Action.UserTime).TotalMilliseconds;
								return result;
							}
						}
						result.ErrorCode = string.Format("{0}::{1}::{2}", "TokenRetrievalFailed", tokenHttpResult.Error.HttpCode, tokenHttpResult.Error.ErrorCode);
					}
					else
					{
						result.ErrorCode = string.Format("{0}::TokenResultIsNull", "TokenRetrievalFailed");
					}
				}
				else
				{
					result.ErrorCode = string.Format("{0}::ResultIsNull", "UnexpectedFailure");
				}
				signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ErrorCode);
				timer.Stop();
				result.TotalTime = timer.ElapsedMilliseconds;
				result.TotalTimeUserView = (long)(DateTime.UtcNow - signal.Action.UserTime).TotalMilliseconds;
				return result;
			}
			catch (Exception ex)
			{
				string arg = ((result.ResultCode == SpoToOlsResult.ResultStatusCode.Unspecified) ? ((ex.InnerException != null) ? $"{ex.GetType().ToString()}<{ex.InnerException.GetType().ToString()}>" : ex.GetType().ToString()) : result.ResultCode.ToString());
				ULS.SendTraceTag(25809350u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "[S2O] EchoSignalToOlsV2Async failed: <name>{0}</name>\r\nInner: <name>{1}</name>", ex, ex.InnerException);
				result.ErrorCode = string.Format("{0}::{1}", "UnexpectedFailure", arg);
				signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ErrorCode);
				timer.Stop();
				result.TotalTime = timer.ElapsedMilliseconds;
				result.TotalTimeUserView = (long)(DateTime.UtcNow - signal.Action.UserTime).TotalMilliseconds;
				return result;
			}
		}
		finally
		{
			((IDisposable)signalsToOlsReliabilityMonitor)?.Dispose();
		}
	}

	internal static async Task<SpoToOlsResult> EchoSignalToOlsAsync(AnalyticsSignal signal, Task<Tuple<AppTokenInfo, int>> appTokenTask, long appTokenDispatchEndTime, Uri exchangeEndpointUri, Guid correlationId, bool tokenReadFromCache, X509Certificate2 certificate, Uri azureActiveDirectoryUri, string authorityUrl, DateTime batchReceived)
	{
		EnforceCorrelation(correlationId);
		BootstrapReliabilityMonitor signalsToOlsReliabilityMonitor = ((CeresMonitoringContextBase<SignalsReliabilityCategory>)(object)signalsMonitoringContext).Reliability.EchoSignalsToOls.StartMonitor();
		try
		{
			SpoToOlsResult result = new SpoToOlsResult
			{
				TokenReadFromCache = tokenReadFromCache,
				AppTokenDispatchTime = appTokenDispatchEndTime,
				ResultCode = SpoToOlsResult.ResultStatusCode.Unspecified
			};
			Stopwatch timer = Stopwatch.StartNew();
			DateTime signalProcessingStarted = DateTime.UtcNow;
			try
			{
				if (!TryValidateSignal(signal))
				{
					result.ResultCode = SpoToOlsResult.ResultStatusCode.CanceledDueToMissingSignalData;
					signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ResultCode.ToString());
					return result;
				}
				result.TenantId = signal.Actor.TenantId;
				result.SignalActionType = signal.Action.ActionType;
				result.ActorId = signal.Actor.Id;
				result.ItemId = signal.Item.Id;
				result.ActionUserTime = signal.Action.UserTime;
				result.FromUserActionToSignalBatchProcessingTime = (long)(batchReceived - signal.Action.UserTime).TotalMilliseconds;
				result.FromSignalBatchProcessingToSignalProcessingTime = (long)(signalProcessingStarted - batchReceived).TotalMilliseconds;
				if (!SpoSignalToOlsEquivalentMapper.IsMappableSignalActionType(signal.Action.ActionType))
				{
					result.ResultCode = SpoToOlsResult.ResultStatusCode.CanceledDueToUnsupportedSignal;
					signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ResultCode.ToString());
					return result;
				}
				if (!TryGetSmtpAddress(signal.Actor.Id, out var smtpAddress, out var parseErrorCode))
				{
					ULS.SendTraceTag(17957891u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Failed to extract SMTP address from signal. Actor ID: <name>{1}</name>.", "[S2O] Echoing of signal to OLS failed.", signal.Actor.Id);
					result.ResultCode = parseErrorCode;
					signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ResultCode.ToString());
					return result;
				}
				if (!TryMapSignal(signal, smtpAddress.ToString(), out var postRelativeUrl, out var postData, out var entitySet, out var logicalIdConstructed, out var mapErrorCode))
				{
					result.ResultCode = mapErrorCode;
					result.EntitySet = entitySet;
					result.LogicalIdConstructedInSpo = logicalIdConstructed;
					ULS.SendTraceTag(17957892u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Failed to map from signal to corresponding OLS Office Graph API URL and JSON data. Result code: {1} Entity Set: {2} Id Constructed: {3}", "[S2O] Echoing of signal to OLS failed.", mapErrorCode, entitySet, logicalIdConstructed);
					signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ResultCode.ToString());
					return result;
				}
				result.EntitySet = entitySet;
				result.PostData = postData;
				result.LogicalIdConstructedInSpo = logicalIdConstructed;
				long signalConversionEndTime = timer.ElapsedMilliseconds;
				result.SignalConversionTime = signalConversionEndTime;
				HttpResponseMessage responseHttpStatusMessage = null;
				try
				{
					if (appTokenTask == null)
					{
						ULS.SendTraceTag(17957894u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Null app token task.", "[S2O] Echoing of signal to OLS failed.");
						result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToNullAppTokenTask;
						signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ResultCode.ToString());
						return result;
					}
					Tuple<AppTokenInfo, int> appTokenInfo = await appTokenTask.ConfigureAwait(continueOnCapturedContext: false);
					EnforceCorrelation(correlationId);
					long tokenWaitEndTime = timer.ElapsedMilliseconds;
					result.AppTokenWaitTime = tokenWaitEndTime - signalConversionEndTime;
					if (appTokenInfo == null)
					{
						ULS.SendTraceTag(17957895u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Null app token info.", "[S2O] Echoing of signal to OLS failed.");
						result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToNullAppTokenInfo;
						signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ResultCode.ToString());
						return result;
					}
					result.NumberOfAppTokenRetrievalAttempts = appTokenInfo.Item2;
					if (appTokenInfo.Item1 == null)
					{
						ULS.SendTraceTag(17957896u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Null app token.", "[S2O] Echoing of signal to OLS failed.");
						result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToNullAppToken;
						signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ResultCode.ToString());
						return result;
					}
					TokenContext tokenContext = new TokenContext
					{
						AuthorityUrl = authorityUrl,
						AppToken = appTokenInfo.Item1,
						Certificate = certificate,
						AzureActiveDirectoryUri = azureActiveDirectoryUri,
						ExchangeEndpointUri = exchangeEndpointUri,
						SmtpAddress = smtpAddress,
						TokenReadFromCache = tokenReadFromCache,
						TenantId = signal.Actor.TenantId,
						CorrelationId = correlationId
					};
					string scopesOverride = IsEchoSignalsToOlsScopesFeatureEnabled(signal.Actor);
					result.ResultCode = SpoToOlsResult.ResultStatusCode.SuccessfullySentRequest;
					Tuple<PostResponse, int> postTaskResult = await SpoToOlsAuthentication.ConstructOuterTokenAndPostRequestAsync(tokenContext, tenantTokenCache, exchangeEndpointUri, postRelativeUrl, postData, 60000, correlationId, scopesOverride).ConfigureAwait(continueOnCapturedContext: false);
					EnforceCorrelation(correlationId);
					timer.Stop();
					result.TotalTime = timer.ElapsedMilliseconds;
					result.TotalTimeUserView = (long)(DateTime.UtcNow - signal.Action.UserTime).TotalMilliseconds;
					if (postTaskResult == null || postTaskResult.Item1 == null)
					{
						ULS.SendTraceTag(17957897u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Unable to retrieve outer token and post result.", "[S2O] Echoing of signal to OLS failed.");
						result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToUnableToRetrieveOuterTokenAndPostResult;
						signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ResultCode.ToString());
						return result;
					}
					if (!postTaskResult.Item1.OuterTokenSuccessfullyCreated)
					{
						ULS.SendTraceTag(17957898u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Unable to create outer token.", "[S2O] Echoing of signal to OLS failed.");
						result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToUnableToCreateOuterToken;
						signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ResultCode.ToString());
						return result;
					}
					responseHttpStatusMessage = postTaskResult.Item1.Message;
					if (responseHttpStatusMessage == null)
					{
						ULS.SendTraceTag(17957899u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} Null HTTP response message.", "[S2O] Echoing of signal to OLS failed.");
						result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToNullHttpResponseMessage;
						signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ResultCode.ToString());
						return result;
					}
					result.SchedulingTime = postTaskResult.Item1.TaskSchedulingTime;
					result.PostTime = postTaskResult.Item1.PostToOlsTime;
					result.ResultCode = SpoToOlsResult.ResultStatusCode.SuccessfullySentRequest;
					result.HttpCode = responseHttpStatusMessage.StatusCode;
					result.OlsDebugInfo = OlsDebuggingInfo.GetDebuggingInfoFromHttpResponse(responseHttpStatusMessage);
					result.NumberOfPostAttempts = postTaskResult.Item2;
					signalsToOlsReliabilityMonitor.Success((string)null);
					return result;
				}
				finally
				{
					responseHttpStatusMessage?.Dispose();
					EnforceCorrelation(correlationId);
				}
			}
			catch (UnableToRetrieveAppTokenException exception)
			{
				HandleEchoSignalsException(result, timer, exception);
				signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ResultCode.ToString());
				return result;
			}
			catch (MaxConcurrentRequestsException exception2)
			{
				HandleEchoSignalsException(result, timer, exception2);
				signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ResultCode.ToString());
				return result;
			}
			catch (PostToOlsException ex)
			{
				HandleEchoSignalsException(result, timer, ex, ex.OlsDebugInfo);
				if (result.ThrottledDueToRecentSimilarAction())
				{
					signalsToOlsReliabilityMonitor.ExpectedFailure(result.ResultCode.ToString());
				}
				else
				{
					signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ResultCode.ToString());
				}
				return result;
			}
			catch (Exception exception3)
			{
				HandleEchoSignalsException(result, timer, exception3);
				signalsToOlsReliabilityMonitor.UnexpectedFailure(result.ResultCode.ToString());
				return result;
			}
		}
		finally
		{
			((IDisposable)signalsToOlsReliabilityMonitor)?.Dispose();
		}
	}

	private static string IsEchoSignalsToOlsScopesFeatureEnabled(AnalyticsActor signalActor)
	{
		string result = null;
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-871996165), signalActor.TenantId.ToString()))
		{
			ULS.SendTraceTag(18469257u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "[S2O] EchoSignalsToOlsScopes feature is enabled for tenant {0}.", signalActor.TenantId);
			result = SpoToOlsAuthentication.NewExoScopes;
		}
		else if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-871996165), GetEncodedBytesAsString(signalActor.Id, Encoding.Unicode)))
		{
			ULS.SendTraceTag(18469258u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "[S2O] EchoSignalsToOlsScopes feature is enabled for user <name>{0}</name>. TenantId: {1}.", signalActor.Id, signalActor.TenantId);
			result = SpoToOlsAuthentication.NewExoScopes;
		}
		return result;
	}

	private static void EnforceCorrelation(Guid correlationId)
	{
		if (correlationId != Guid.Empty && ULS.CorrelationGetVisibleID() != correlationId)
		{
			ULS.CorrelationCloseExistingAndStartNew(correlationId);
		}
	}

	private static bool TryMapSignal(AnalyticsSignal signal, string smtpAddress, out string postRelativeUrl, out string postData, out string entitySet, out bool logicalIdConstructed, out SpoToOlsResult.ResultStatusCode statusCode)
	{
		statusCode = SpoToOlsResult.ResultStatusCode.Unspecified;
		logicalIdConstructed = false;
		postRelativeUrl = null;
		postData = null;
		entitySet = null;
		IDictionary<string, object> dictionary;
		try
		{
			dictionary = SpoSignalToOlsEquivalentMapper.ConvertSignalToActionNodeData(signal, smtpAddress, out entitySet, out logicalIdConstructed);
		}
		catch (UriFormatException)
		{
			statusCode = SpoToOlsResult.ResultStatusCode.FailedDueToInvalidResourceUrl;
			return false;
		}
		if (entitySet == null)
		{
			statusCode = SpoToOlsResult.ResultStatusCode.FailedToMapSignalToEntitySet;
			return false;
		}
		if (dictionary == null)
		{
			statusCode = SpoToOlsResult.ResultStatusCode.FailedToMapSignalDataToEntitySetData;
			return false;
		}
		if (dictionary["Resource@odata.bind"] == null)
		{
			statusCode = SpoToOlsResult.ResultStatusCode.FailedDueToNullResourceUrl;
			return false;
		}
		if (!SpoSignalToOlsEquivalentMapper.TryConstructPostData(dictionary, out postData))
		{
			statusCode = SpoToOlsResult.ResultStatusCode.FailedDueToJsonSerializationException;
			return false;
		}
		postRelativeUrl = SpoSignalToOlsEquivalentMapper.ConstructOlsOfficeGraphEntitySetUrl(entitySet);
		return true;
	}

	private static void HandleEchoSignalsException(SpoToOlsResult result, Stopwatch timer, Exception exception, OlsDebuggingInfo olsDebugInfo = null)
	{
		timer.Stop();
		long elapsedMilliseconds = timer.ElapsedMilliseconds;
		if (exception is CertificateNotFoundException)
		{
			result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToCertificateNotFound;
			result.ErrorMessage = $"Echoing of signal to OLS failed. {Logs.ExceptionInfo(exception)}";
			return;
		}
		if (exception is UnableToRetrieveAppTokenException ex)
		{
			result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToAppTokenRetrieval;
			Exception innerException = ex.InnerException;
			AdalServiceException ex2;
			if ((ex2 = (AdalServiceException)(object)((innerException is AdalServiceException) ? innerException : null)) != null)
			{
				result.ErrorMessage = $"{ex2.StatusCode}-{((AdalException)ex2).ErrorCode}";
				return;
			}
			Exception innerException2 = ex.InnerException;
			AdalException ex3;
			if ((ex3 = (AdalException)(object)((innerException2 is AdalException) ? innerException2 : null)) != null)
			{
				result.ErrorMessage = $"{ex3.ErrorCode}";
			}
			else
			{
				result.ErrorMessage = $"{exception.Message}";
			}
			return;
		}
		if (exception is MaxConcurrentRequestsException)
		{
			result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToMaxConcurrentTasksThrottling;
			result.ErrorMessage = exception.Message;
			return;
		}
		result.ErrorMessage = $"Echoing of signal to OLS failed. {Logs.ExceptionInfo(exception)}";
		if (exception is PostToOlsException ex4)
		{
			result.HttpCode = ex4.StatusCode;
			switch (ex4.StatusCode)
			{
			case HttpStatusCode.Forbidden:
				result.ResultCode = SpoToOlsResult.ResultStatusCode.OlsForbidden;
				break;
			case HttpStatusCode.Unauthorized:
				result.ResultCode = SpoToOlsResult.ResultStatusCode.OlsUnauthorized;
				break;
			case HttpStatusCode.BadRequest:
				if (olsDebugInfo != null && olsDebugInfo.OlsErrorCode == OlsCustomErrorCode.SpoFileNotFound)
				{
					result.ResultCode = SpoToOlsResult.ResultStatusCode.SuccessfullySkippedActionOnNonExistingFile;
				}
				else if (olsDebugInfo != null && !olsDebugInfo.OlsFlightedForOfficeGraphApi)
				{
					result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToUserNotFlightedForOfficeGraphApi;
				}
				else
				{
					result.ResultCode = SpoToOlsResult.ResultStatusCode.OlsBadRequest;
				}
				break;
			case HttpStatusCode.NotFound:
				result.ResultCode = SpoToOlsResult.ResultStatusCode.OlsNotFound;
				break;
			case HttpStatusCode.RequestTimeout:
				result.ResultCode = SpoToOlsResult.ResultStatusCode.OlsRequestTimeout;
				break;
			case (HttpStatusCode)429:
				if (olsDebugInfo != null && olsDebugInfo.OlsErrorCode == OlsCustomErrorCode.EntityPostThrottled)
				{
					result.ResultCode = SpoToOlsResult.ResultStatusCode.SuccessfullyOlsThrottledDueToRecentSimilarAction;
				}
				else
				{
					result.ResultCode = SpoToOlsResult.ResultStatusCode.OlsTooManyRequests;
				}
				break;
			case HttpStatusCode.InternalServerError:
				if (olsDebugInfo != null && olsDebugInfo.OlsErrorCode == OlsCustomErrorCode.ProxyAddressNotFound)
				{
					result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToProxyAddressNotFound;
				}
				else if (olsDebugInfo != null && olsDebugInfo.OlsErrorCode == OlsCustomErrorCode.SpoLogicalFileIdNotResolved)
				{
					result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToSpoLogicalFileIdNotResolved;
				}
				else
				{
					result.ResultCode = SpoToOlsResult.ResultStatusCode.OlsInternalServerError;
				}
				break;
			case HttpStatusCode.ServiceUnavailable:
				if (olsDebugInfo != null && !olsDebugInfo.OlsFlightedForOfficeGraphStore)
				{
					result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToUserNotFlightedForOfficeGraphStore;
				}
				else
				{
					result.ResultCode = SpoToOlsResult.ResultStatusCode.OlsServiceUnavailable;
				}
				break;
			default:
				result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToUnexpectedException;
				break;
			}
		}
		else if (exception is TaskCanceledException)
		{
			result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToHttpClientConnectionTimeout;
		}
		else
		{
			result.ResultCode = SpoToOlsResult.ResultStatusCode.FailedDueToUnexpectedException;
		}
		result.PostTime = (double)elapsedMilliseconds - (result.AppTokenDispatchTime + result.SignalConversionTime + result.AppTokenWaitTime);
		result.TotalTime = elapsedMilliseconds;
		result.OlsDebugInfo = olsDebugInfo;
	}

	private static bool TryGetSmtpAddress(string actorId, out MailAddress smtpAddress, out SpoToOlsResult.ResultStatusCode errorCode)
	{
		smtpAddress = null;
		errorCode = SpoToOlsResult.ResultStatusCode.Unspecified;
		if (!SPKillSwitch.IsActivated(NewActorIdSchemeKillSwitch, "3/15/2018", "FAST_S2O_NewActorIdScheme") && IsValidEmail(actorId, out smtpAddress))
		{
			return true;
		}
		SPClaimProviderManager local = SPClaimProviderManager.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(17957900u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] Failed due to null claim provider manager.");
			errorCode = SpoToOlsResult.ResultStatusCode.FailedDueToNullClaimProviderManager;
			return false;
		}
		if (!SPClaimProviderManager.IsEncodedClaim(actorId))
		{
			ULS.SendTraceTag(17957901u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] Failed due to not encoded claim. Actor: <name>{0}</name>.", actorId);
			errorCode = SpoToOlsResult.ResultStatusCode.FailedDueToNotEncodedClaim;
			return false;
		}
		string value = local.DecodeClaim(actorId).Value;
		if (!IsValidEmail(value, out smtpAddress))
		{
			ULS.SendTraceTag(17957902u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] Failed due to not valid user name. Must be a valid email address: <name>{0}</name>.", value);
			errorCode = SpoToOlsResult.ResultStatusCode.FailedDueToNotValidUserName;
			return false;
		}
		return true;
	}

	private static bool TryValidateSignal(AnalyticsSignal signal)
	{
		try
		{
			ValidateSignal(signal);
			return true;
		}
		catch (AnalyticsSignalArgumentException)
		{
			return false;
		}
	}

	private static void ValidateSignal(AnalyticsSignal signal)
	{
		if (signal.Actor == null)
		{
			throw new AnalyticsSignalArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1739), new object[1] { "signal.Actor" }));
		}
		if (string.IsNullOrWhiteSpace(signal.Actor.Id))
		{
			throw new AnalyticsSignalArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1739), new object[1] { "signal.Actor.Id" }));
		}
		if (signal.Action == null)
		{
			throw new AnalyticsSignalArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1739), new object[1] { "signal.Action" }));
		}
		if (string.IsNullOrWhiteSpace(signal.Action.ActionType))
		{
			throw new AnalyticsSignalArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1739), new object[1] { "signal.Action.ActionType" }));
		}
		if (signal.Action.ActionType.Length > 64)
		{
			throw new AnalyticsSignalArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1740), new object[2] { "signal.Action.ActionType", 64 }));
		}
		if (signal.Item == null)
		{
			throw new AnalyticsSignalArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1739), new object[1] { "signal.Item" }));
		}
		if (string.IsNullOrWhiteSpace(signal.Item.Id))
		{
			throw new AnalyticsSignalArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1739), new object[1] { "signal.Item.Id" }));
		}
		if (string.IsNullOrWhiteSpace(signal.Source))
		{
			throw new AnalyticsSignalArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1739), new object[1] { "signal.Source" }));
		}
		if (signal.Source.Length > 64)
		{
			throw new AnalyticsSignalArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1740), new object[2] { "signal.Source", 64 }));
		}
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-1630069082)) && SignalValidators.TryGetValue(signal.Action.ActionType, out var value))
		{
			value.ValidateSignal(signal);
		}
	}

	private static IList<AnalyticsSignal> ExcludeSignalsWithInvalidActor(IList<AnalyticsSignal> signals)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		List<AnalyticsSignal> list = new List<AnalyticsSignal>(signals.Count);
		foreach (AnalyticsSignal signal in signals)
		{
			BootstrapReliabilityMonitor val = ((CeresMonitoringContextBase<SignalsReliabilityCategory>)(object)signalsMonitoringContext).Reliability.SignalValidation.StartMonitor();
			try
			{
				if (signal.Actor.Id.StartsWith("SHAREPOINT\\reader", StringComparison.OrdinalIgnoreCase) || signal.Actor.Id.StartsWith("SHAREPOINT\\writer", StringComparison.OrdinalIgnoreCase) || signal.Actor.Id.StartsWith("SHAREPOINT\\system", StringComparison.OrdinalIgnoreCase))
				{
					num3++;
					val.ExpectedFailure("SystemUser");
					continue;
				}
				if (signal.Actor.Id.EndsWith("|app@sharepoint", StringComparison.OrdinalIgnoreCase) || signal.Actor.Id.Equals("app@sharepoint", StringComparison.OrdinalIgnoreCase))
				{
					num2++;
					val.ExpectedFailure("AppSharepointUser");
					continue;
				}
				if (signal.Actor.Id.StartsWith("i:0#.f|membership|urn%3aspo%3aanon#", StringComparison.OrdinalIgnoreCase) || signal.Actor.Id.StartsWith("i:0h.f|membership|urn%3aspo%3aanon#", StringComparison.OrdinalIgnoreCase) || signal.Actor.Id.StartsWith("i:0#.f|membership|urn:spo:anon#", StringComparison.OrdinalIgnoreCase) || signal.Actor.Id.StartsWith("i:0h.f|membership|urn:spo:anon#", StringComparison.OrdinalIgnoreCase) || signal.Actor.Id.StartsWith("urn%3aspo%3aanon#", StringComparison.OrdinalIgnoreCase) || signal.Actor.Id.StartsWith("urn:spo:anon#", StringComparison.OrdinalIgnoreCase))
				{
					num++;
					val.ExpectedFailure("AnonymousLinkUser");
					continue;
				}
				if (signal.Actor.Id.IndexOf("#ext#", StringComparison.OrdinalIgnoreCase) > 0 || signal.Actor.Id.IndexOf("|membership|live.com#", StringComparison.OrdinalIgnoreCase) > 0 || signal.Actor.Id.IndexOf("urn:spo:guest#", StringComparison.OrdinalIgnoreCase) >= 0 || signal.Actor.Id.IndexOf("urn%3aspo%3aguest#", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					num4++;
					val.ExpectedFailure("GuestUser");
					continue;
				}
				list.Add(signal);
				if (!ValidActorIdRegex.IsMatch(signal.Actor.Id))
				{
					num5++;
					val.Success("PotentiallyInvalidUser");
				}
				else
				{
					val.Success((string)null);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		ULS.SendTraceTag(20984768u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "Found {0} signals with potentionally invalid actors. Ignoring signals with invalid actors: [SystemUser:{1};AppSharepointUser:{2};AnonymousLinkUser:{3};GuestUser:{4}]", num5, num3, num2, num, num4);
		return list;
	}

	private bool SignalExpired(AnalyticsSignal signal)
	{
		if (signal.Action.ExpireTime < DateTime.UtcNow)
		{
			return true;
		}
		return false;
	}

	public void SendAnalyticsSignals(IList<AnalyticsSignal> signals)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SendAnalyticsSignals(signals, new SignalStoreArguments());
	}

	public SignalStoreResult SendAnalyticsSignals(IList<AnalyticsSignal> signals, SignalStoreArguments arguments)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected O, but got Unknown
		EnsureSignalsInitialized();
		bool flag = false;
		SignalStoreResult result = new SignalStoreResult();
		BootstrapReliabilityMonitor val = ((CeresMonitoringContextBase<SignalsReliabilityCategory>)(object)signalsMonitoringContext).Reliability.SpoSignalApi.StartMonitor();
		try
		{
			if (!SearchAdminUtils.IsSpo())
			{
				ULS.SendTraceTag(8205252u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "OnPrem deployment. Restrict access to SignalStore.");
				val.ExpectedFailure("OnPremNotSupported");
				throw new NotImplementedException();
			}
			if (arguments != null)
			{
				Guid clientCorrelationId = arguments.ClientCorrelationId;
				Guid guid = ULS.CorrelationGetVisibleID();
				if (clientCorrelationId != Guid.Empty && !guid.Equals(clientCorrelationId))
				{
					ULS.CorrelationCloseExistingAndStartNew(clientCorrelationId);
				}
			}
			if (signals == null)
			{
				ULS.SendTraceTag(3675162u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "No signals specified");
				val.Success((string)null);
				return result;
			}
			ULS.SendTraceTag(3675163u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.VerboseEx, "Adding signals to database");
			Stopwatch stopwatch = null;
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.VerboseEx))
			{
				stopwatch = Stopwatch.StartNew();
			}
			bool flag2 = false;
			foreach (AnalyticsSignal signal in signals)
			{
				try
				{
					ValidateSignal(signal);
					EnforceSignalValues(signal);
					if (SignalExpired(signal))
					{
						signal.Source = null;
						flag2 = true;
						ULS.SendTraceTag(3760777u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "Ignoring already expired signal (expire time:{0})", signal.Action.ExpireTime);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(3675165u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.VerboseEx, "Signal <name>{0}</name> failed validation: {1}", signal, ex.Message);
					ULS.SendTraceTag(3675166u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "Signal failed validation: {0}", ex);
					val.ExpectedFailure("SignalValidation_Exception");
					throw;
				}
			}
			if (flag2)
			{
				signals = signals.Where((AnalyticsSignal signal) => signal.Source != null).ToList();
			}
			signals = ExcludeSignalsWithInvalidActor(signals);
			flag = VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-859167197));
			if (flag)
			{
				Guid correlationId = ULS.CorrelationGetVisibleID();
				Task.Run(delegate
				{
					EchoSignalsToOls(signals, correlationId);
				});
			}
			if (!Flighting.IsFeatureEnabled("SignalStoreDontWriteToDb"))
			{
				SearchAnalyticsApi val2;
				try
				{
					val2 = new SearchAnalyticsApi(app);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(3675164u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "Failed to create SearchAnalyticsApi: {0}", ex2);
					val.UnexpectedFailure("SearchAnalyticsApiCreation_Exception");
					throw;
				}
				try
				{
					result = val2.SignalStore.BatchAppendSignals(signals);
				}
				catch (SqlException ex3)
				{
					ULS.SendTraceTag(19792391u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "Failed to store signals in the database due to SQL issues: {0}", ex3);
					val.UnexpectedFailure("SignalStoreBatchAppendSignals_SqlException");
					throw;
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(3675167u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "Failed to store signals in the database: {0}", ex4);
					val.UnexpectedFailure("SignalStoreBatchAppendSignals_Exception");
					throw;
				}
			}
			val.Success((string)null);
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.VerboseEx) && stopwatch != null)
			{
				ULS.SendTraceTag(3675168u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.VerboseEx, "Added {0} signals to database in {1} ms", signals.Count, stopwatch.ElapsedMilliseconds);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (!flag)
		{
			Guid correlationId2 = ULS.CorrelationGetVisibleID();
			Task.Run(delegate
			{
				EchoSignalsToOls(signals, correlationId2);
			});
		}
		SignalUserEngagement.LogSignalsUserEngagement(signals);
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)65))
		{
			try
			{
				IList<AnalyticsSignal> list = signals.Where((AnalyticsSignal signal) => (signal.Action.ActionType == "Tag" || (signal.Action.ActionType == "Follow" && VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-752046021)))) && (signal.Action.Properties == null || !signal.Action.Properties.ContainsKey("BypassConversationalLatency"))).ToList();
				if (list.Count > 0)
				{
					ConversationalLatencyManager.GetInstance().WriteConversationalLatencySignals(app, list);
				}
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(5825039u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "ConversationalLatencyManager: Unexpected failure - {0}", ex5.ToString());
			}
		}
		return result;
	}

	internal static string GetEncodedBytesAsString(string inputString, Encoding encoding)
	{
		if (string.IsNullOrEmpty(inputString))
		{
			throw new ArgumentNullException("inputString");
		}
		byte[] bytes = encoding.GetBytes(inputString);
		StringBuilder stringBuilder = new StringBuilder(bytes.Length);
		for (int i = 0; i < bytes.Length; i++)
		{
			stringBuilder.Append(bytes[i]);
		}
		return stringBuilder.ToString();
	}

	public string GetQueryTermsForUser(string userName, Guid tenantId, DateTime startTime)
	{
		ULS.SendTraceTag(36573254u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "GetQueryTermsForUser: Executing query export for tenant {0}. {1} Linkstores found.", tenantId.ToString(), ((UpdatableCollection<Guid, LinksStore>)(object)app.LinksStores).Count);
		Stopwatch stopwatch = Stopwatch.StartNew();
		bool flag = !SPKillSwitch.IsActivated(SupportQueryHistoryExport, "03/08/2018", "FAST_TWS_CPTA_supportQueryHistoryExport");
		StringBuilder stringBuilder = new StringBuilder();
		if (flag)
		{
			AnalyticsExport.ExportQueryTerms(userName, tenantId, startTime, stringBuilder, app.LinksStores);
			AnalyticsExport.ExportPersonalQueries(userName, tenantId, startTime, stringBuilder, app.SearchSettingsStoreSqlSession);
		}
		else
		{
			stringBuilder.AppendLine("Export query feature not enabled.");
		}
		ULS.SendTraceTag(36573255u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "GetQueryTermsForUser: Completed query export for tenant {0}, TotalTime {1}", tenantId.ToString(), stopwatch.Elapsed);
		return stringBuilder.ToString();
	}

	public AnalyticsItemData GetAnalyticsItemData(int eventType, Guid tenantId, Guid siteId, string itemId)
	{
		return reportingApi.GetAnalyticsItemData(eventType, tenantId, siteId, itemId);
	}

	public IList<AnalyticsItemData> GetAnalyticsItemsData(int eventType, Guid tenantId, Guid siteId, IList<string> itemIds)
	{
		return reportingApi.GetAnalyticsItemsData(eventType, tenantId, siteId, itemIds);
	}

	public AnalyticsItemDataBatch GetGlobalAnalyticsItemDataBatch(int eventType, DateTime since, int batchSize, ContinuationTokenItemData token)
	{
		return reportingApi.GetGlobalAnalyticsItemDataBatch(eventType, since, batchSize, token);
	}

	public AnalyticsItemData GetRollupAnalyticsItemData(int eventType, Guid tenantId, Guid siteId, Guid scopeId)
	{
		return GetAnalyticsItemData(eventType, tenantId, siteId, ((scopeId == Guid.Empty) ? siteId : scopeId).ToString("D"));
	}

	public AnalyticsItemData GetTenantAnalyticsItemData(int eventType, Guid tenantId)
	{
		return GetRollupAnalyticsItemData(eventType, tenantId, tenantId, tenantId);
	}

	public IList<QueryReportData> GetSearchReport(int reportType, Guid tenantId, Guid siteId, DateTime reportDate, bool bDaily, uint maxRows)
	{
		return reportingApi.GetSearchReport(reportType, tenantId, siteId, reportDate, bDaily, maxRows);
	}

	public AnalyticsTenantSettingsData GetRawAnayticsTenantSettings(Guid tenantId)
	{
		return reportingApi.GetTenantSettings(tenantId);
	}

	public void UpsertRawAnalyticsTenantSettings(AnalyticsTenantSettingsData ts)
	{
		if (ts == null)
		{
			throw new ArgumentNullException("ts");
		}
		if (ts.Version != 0)
		{
			reportingApi.UpdateTenantSettings(ts.TenantId, ts);
		}
		else
		{
			reportingApi.InsertTenantSettings(ts.TenantId, ts);
		}
	}

	public void DeleteAnalyticsTenantSettings(Guid tenantId)
	{
		reportingApi.DeleteTenantSettings(tenantId);
	}

	public AnalyticsTenantSettingsDataBatch GetRawAnalyticsTenantSettingsBatch(int batchSize, Guid lastTenantId)
	{
		return reportingApi.GetTenantSettingsBatch(batchSize, lastTenantId);
	}

	private AnalyticsTenantConfig GetTenantConfig(Guid tenantId, bool throwOnMissing)
	{
		AnalyticsTenantSettingsData rawAnayticsTenantSettings = GetRawAnayticsTenantSettings(tenantId);
		AnalyticsTenantConfig analyticsTenantConfig = null;
		if (rawAnayticsTenantSettings != null)
		{
			return new AnalyticsTenantConfig(rawAnayticsTenantSettings);
		}
		if (throwOnMissing)
		{
			ULS.SendTraceTag(843924u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "AnalyticsTenantConfig for tenant {0} is null", tenantId.ToString());
			throw new InvalidOperationException();
		}
		return new AnalyticsTenantConfig(tenantId);
	}

	public AnalyticsTenantConfig GetAnalyticsTenantConfiguration(Guid tenantId)
	{
		return GetTenantConfig(tenantId, throwOnMissing: false);
	}

	private AnalyticsEventTypeDefinitionCollection GetTenantEventTypeDefinitions(Guid tenantId, bool throwOnMissing)
	{
		AnalyticsTenantConfig tenantConfig = GetTenantConfig(tenantId, throwOnMissing);
		if (tenantConfig == null || tenantConfig.EventTypeDefinitions == null || tenantConfig.EventTypeDefinitions.Count == 0)
		{
			if (throwOnMissing)
			{
				ULS.SendTraceTag(843925u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "AppEventTypeDefinitionCollection for tenant {0} is null", tenantId.ToString());
				throw new InvalidOperationException();
			}
			return null;
		}
		return tenantConfig.EventTypeDefinitions;
	}

	public AnalyticsEventTypeDefinition GetRegisteredAnalyticsEventTypeDefinition(Guid tenantId, Guid appEventTypeId)
	{
		return GetTenantEventTypeDefinitions(tenantId, throwOnMissing: false)?[appEventTypeId];
	}

	public AnalyticsEventTypeDefinition GetAnalyticsEventTypeDefinition(Guid tenantId, int eventType)
	{
		AnalyticsEventTypeDefinitionCollection analyticsEventTypeDefinitionCollection = null;
		return ((!AnalyticsEventTypeDefinition.IsCustomEventTypeId(eventType)) ? GetTenantEventTypeDefinitions(Guid.Empty, throwOnMissing: true) : GetTenantEventTypeDefinitions(tenantId, throwOnMissing: false))?[eventType];
	}

	public IList<AnalyticsEventTypeDefinition> GetAnalyticsEventTypeDefinitions(Guid tenantId, AnalyticsEventTypes filter)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		List<AnalyticsEventTypeDefinition> list = new List<AnalyticsEventTypeDefinition>();
		AnalyticsEventTypeDefinitionCollection analyticsEventTypeDefinitionCollection = null;
		if ((filter & 2) != 0)
		{
			analyticsEventTypeDefinitionCollection = GetTenantEventTypeDefinitions(tenantId, throwOnMissing: false);
			if (analyticsEventTypeDefinitionCollection != null)
			{
				foreach (AnalyticsEventTypeDefinition item in analyticsEventTypeDefinitionCollection)
				{
					if (AnalyticsEventTypeDefinition.IsCustomEventTypeId(item.EventTypeId))
					{
						list.Add(item);
					}
				}
			}
		}
		bool flag = (filter & 1) != 0;
		bool flag2 = (filter & 4) != 0;
		if (flag || flag2)
		{
			AnalyticsEventTypeDefinitionCollection analyticsEventTypeDefinitionCollection2 = ((tenantId == Guid.Empty && analyticsEventTypeDefinitionCollection != null) ? analyticsEventTypeDefinitionCollection : GetTenantEventTypeDefinitions(Guid.Empty, throwOnMissing: true));
			foreach (AnalyticsEventTypeDefinition item2 in analyticsEventTypeDefinitionCollection2)
			{
				if (flag && AnalyticsEventTypeDefinition.IsStandardEventTypeId(item2.EventTypeId))
				{
					list.Add(item2);
				}
				if (flag2 && AnalyticsEventTypeDefinition.IsInternalEventTypeId(item2.EventTypeId))
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public void DeleteAllUsageDataForTenant(Guid tenantId)
	{
		reportingApi.SetPendingDelete(tenantId, Guid.Empty, AnalyticsDeleteScopes.DeleteScope_Tenant, 0);
	}

	public void DeleteRecommendationsDataForTenant(Guid tenantId)
	{
		reportingApi.SetPendingDelete(tenantId, Guid.Empty, AnalyticsDeleteScopes.DeleteScope_TenantRecs, 0);
	}

	public void DeleteStandardEventUsageDataForTenant(Guid tenantId, int eventType)
	{
		reportingApi.SetPendingDelete(tenantId, Guid.Empty, AnalyticsDeleteScopes.DeleteScope_Tenant, eventType);
	}

	public void DeleteCustomEventUsageDataForTenant(Guid tenantId, Guid appEventTypeId)
	{
		AnalyticsEventTypeDefinition registeredAnalyticsEventTypeDefinition = GetRegisteredAnalyticsEventTypeDefinition(tenantId, appEventTypeId);
		if (registeredAnalyticsEventTypeDefinition != null)
		{
			reportingApi.SetPendingDelete(tenantId, Guid.Empty, AnalyticsDeleteScopes.DeleteScope_Tenant, registeredAnalyticsEventTypeDefinition.EventTypeId);
			return;
		}
		throw new ArgumentOutOfRangeException("appEventTypeId");
	}

	public void DeleteStandardEventUsageDataForSite(Guid tenantId, Guid siteId, int eventType)
	{
		reportingApi.SetPendingDelete(tenantId, siteId, AnalyticsDeleteScopes.DeleteScope_Site, eventType);
	}

	public void DeleteCustomEventUsageDataForSite(Guid tenantId, Guid siteId, Guid appEventTypeId)
	{
		AnalyticsEventTypeDefinition registeredAnalyticsEventTypeDefinition = GetRegisteredAnalyticsEventTypeDefinition(tenantId, appEventTypeId);
		if (registeredAnalyticsEventTypeDefinition != null)
		{
			reportingApi.SetPendingDelete(tenantId, siteId, AnalyticsDeleteScopes.DeleteScope_Site, registeredAnalyticsEventTypeDefinition.EventTypeId);
			return;
		}
		throw new ArgumentOutOfRangeException("appEventTypeId");
	}
}
