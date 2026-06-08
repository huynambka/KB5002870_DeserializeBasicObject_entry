using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("9DDEE949-7F86-487F-8AD6-541ED96F4EEF")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRequestManagementSettings : SPPersistedObject
{
	internal const string RequestManagementRouted = "SPRequestManagementRouted";

	internal const double PingAvailabilityThresholdDefault = 1.0 / 3.0;

	private const int MaxThresholdValue = int.MaxValue;

	private SPRoutingFarmMachineInfoCollection m_FarmRoutingMachineSettings;

	private SPRoutingCustomMachineInfoCollection m_CustomRoutingMachineSettings;

	private SPRoutingRuleCollectionEvaluator m_RoutingRuleEvaluator;

	private SPThrottlingRuleCollectionEvaluator m_ThrottlingRuleEvaluator;

	private SPRoutingMachinePoolCollection m_MachinePools;

	[Persisted]
	private bool m_RoutingEnabled = true;

	[Persisted]
	private bool m_ThrottlingEnabled = true;

	[Persisted]
	private bool m_DisableDynamicCompression = true;

	[Persisted]
	private bool m_MapQueryParameters;

	[Persisted]
	private SPRoutingScheme m_RoutingScheme;

	[Persisted]
	private int m_RequestBufferLength = 524288;

	[Persisted]
	private int m_MaxRequestBufferCount = 1000;

	[Persisted]
	private int m_MaxCobaltNoninteractiveHealthScore = 5;

	[Persisted]
	private double m_MaxCobaltNoninteractiveDatabasePercent = 75.0;

	[Persisted]
	private double m_PingAvailabilityThreshold = 1.0 / 3.0;

	[Persisted]
	private int m_PingFailureLimit = 3;

	[Persisted]
	private int m_PingPassLimit = 1;

	[Persisted]
	private TimeSpan m_MinimumCacheRefreshTime = TimeSpan.FromSeconds(15.0);

	[Persisted]
	private TimeSpan m_RequestTimeout = TimeSpan.FromSeconds(100.0);

	[Persisted]
	private TimeSpan m_RequestExecutionTimeout = TimeSpan.FromSeconds(3600.0);

	[Persisted]
	private TimeSpan m_RoutingHealthScoreDepreciationTime = TimeSpan.FromSeconds(2.0);

	[Persisted]
	private TimeSpan m_PingInterval = TimeSpan.FromSeconds(2.0);

	private SPRoutingMachineHealth m_RoutingMachineHealth;

	private Random m_Random = new Random();

	private static readonly Guid SPRetryAfterKillSwitch = new Guid("80b4c7a8-5529-429d-8673-642103a315ec");

	public new string Name
	{
		get
		{
			return string.Empty;
		}
		internal set
		{
			base.Name = value;
		}
	}

	public TimeSpan MinimumCacheRefreshTime
	{
		get
		{
			return m_MinimumCacheRefreshTime;
		}
		set
		{
			if (value < TimeSpan.FromSeconds(5.0))
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_MinimumCacheRefreshTime = value;
		}
	}

	public bool RoutingEnabled
	{
		get
		{
			return m_RoutingEnabled;
		}
		set
		{
			m_RoutingEnabled = value;
		}
	}

	internal bool DisableDynamicCompression
	{
		get
		{
			return m_DisableDynamicCompression;
		}
		set
		{
			m_DisableDynamicCompression = value;
		}
	}

	internal bool MapQueryParameters
	{
		get
		{
			return m_MapQueryParameters;
		}
		set
		{
			m_MapQueryParameters = value;
		}
	}

	public SPRoutingScheme RoutingScheme
	{
		get
		{
			return m_RoutingScheme;
		}
		set
		{
			m_RoutingScheme = value;
		}
	}

	public int RequestBufferLength
	{
		get
		{
			return m_RequestBufferLength;
		}
		set
		{
			if (value < 1024)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_RequestBufferLength = value;
		}
	}

	public int MaxRequestBufferCount
	{
		get
		{
			return m_MaxRequestBufferCount;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_MaxRequestBufferCount = value;
		}
	}

	public int MaxCobaltNoninteractiveHealthScore
	{
		get
		{
			return m_MaxCobaltNoninteractiveHealthScore;
		}
		set
		{
			if (value < 0 || value > 10)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_MaxCobaltNoninteractiveHealthScore = value;
		}
	}

	public double MaxCobaltNoninteractiveDatabasePercent
	{
		get
		{
			return m_MaxCobaltNoninteractiveDatabasePercent;
		}
		set
		{
			if (value < 0.0 || value > 100.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_MaxCobaltNoninteractiveDatabasePercent = value;
		}
	}

	public TimeSpan RequestTimeout
	{
		get
		{
			return m_RequestTimeout;
		}
		set
		{
			if (value <= TimeSpan.Zero)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_RequestTimeout = value;
		}
	}

	public TimeSpan RequestExecutionTimeout
	{
		get
		{
			return m_RequestExecutionTimeout;
		}
		set
		{
			if (value <= TimeSpan.Zero)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_RequestExecutionTimeout = value;
		}
	}

	public TimeSpan RoutingHealthScoreDepreciationTime
	{
		get
		{
			return m_RoutingHealthScoreDepreciationTime;
		}
		set
		{
			if (value < TimeSpan.Zero)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_RoutingHealthScoreDepreciationTime = value;
		}
	}

	public TimeSpan PingInterval
	{
		get
		{
			return m_PingInterval;
		}
		set
		{
			if (value < TimeSpan.FromMilliseconds(250.0))
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_PingInterval = value;
		}
	}

	public double PingAvailabilityThreshold
	{
		get
		{
			return m_PingAvailabilityThreshold;
		}
		set
		{
			if (value < 0.0 || value > 1.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_PingAvailabilityThreshold = value;
		}
	}

	public int PingFailureLimit
	{
		get
		{
			return m_PingFailureLimit;
		}
		set
		{
			if (value < 1 || value > 1000)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_PingFailureLimit = value;
		}
	}

	public int PingPassLimit
	{
		get
		{
			return m_PingPassLimit;
		}
		set
		{
			if (value < 1 || value > 1000)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_PingPassLimit = value;
		}
	}

	public bool ThrottlingEnabled
	{
		get
		{
			return m_ThrottlingEnabled;
		}
		set
		{
			m_ThrottlingEnabled = value;
		}
	}

	internal SPRoutingMachineHealth RoutingMachineHealth => m_RoutingMachineHealth;

	public SPRoutingRuleCollection RoutingRules
	{
		get
		{
			SPRoutingRuleCollection sPRoutingRuleCollection = GetChild<SPRoutingRuleCollection>();
			if (sPRoutingRuleCollection == null)
			{
				sPRoutingRuleCollection = new SPRoutingRuleCollection(this);
			}
			return sPRoutingRuleCollection;
		}
	}

	internal SPRoutingRuleCollectionEvaluator RoutingRuleEvaluator => m_RoutingRuleEvaluator;

	public SPThrottlingRuleCollection ThrottlingRules
	{
		get
		{
			SPThrottlingRuleCollection sPThrottlingRuleCollection = GetChild<SPThrottlingRuleCollection>();
			if (sPThrottlingRuleCollection == null)
			{
				sPThrottlingRuleCollection = new SPThrottlingRuleCollection(this);
			}
			return sPThrottlingRuleCollection;
		}
	}

	internal SPThrottlingRuleCollectionEvaluator ThrottlingRuleEvaluator => m_ThrottlingRuleEvaluator;

	public SPRoutingMachinePoolCollection MachinePools
	{
		get
		{
			if (m_MachinePools == null)
			{
				ULS.SendTraceTag(1120160u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Creating new SPRoutingMachinePoolCollection");
				m_MachinePools = new SPRoutingMachinePoolCollection(this);
			}
			return m_MachinePools;
		}
		internal set
		{
			m_MachinePools = value;
		}
	}

	public IEnumerable<SPRoutingMachineInfo> RoutingTargets
	{
		get
		{
			foreach (SPRoutingMachineInfo item in RoutingTargetsInternal)
			{
				yield return item;
			}
		}
	}

	internal SPRoutingTargetCollection RoutingTargetsInternal
	{
		get
		{
			SPRoutingTargetCollection sPRoutingTargetCollection = new SPRoutingTargetCollection();
			foreach (SPServer server in SPFarm.LocalOrThrow.Servers)
			{
				if (server.Status != SPObjectStatus.Online)
				{
					continue;
				}
				bool flag = false;
				foreach (SPServiceInstance serviceInstance in server.ServiceInstances)
				{
					SPWebServiceInstance sPWebServiceInstance = serviceInstance as SPWebServiceInstance;
					if (sPWebServiceInstance != null && sPWebServiceInstance.Status == SPObjectStatus.Online)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					if (FarmRoutingMachineSettings[server.Address] != null)
					{
						sPRoutingTargetCollection.Ensure(FarmRoutingMachineSettings[server.Address]);
					}
					else if (CustomRoutingMachineSettings[server.Address] == null)
					{
						SPRoutingFarmMachineInfo sPRoutingFarmMachineInfo = new SPRoutingFarmMachineInfo(server.Address, this);
						sPRoutingFarmMachineInfo.Availability = SPRoutingMachineAvailability.Available;
						sPRoutingTargetCollection.Ensure(sPRoutingFarmMachineInfo);
					}
				}
			}
			foreach (SPRoutingCustomMachineInfo customRoutingMachineSetting in CustomRoutingMachineSettings)
			{
				if (!sPRoutingTargetCollection.Contains(customRoutingMachineSetting.Name))
				{
					sPRoutingTargetCollection.Ensure(customRoutingMachineSetting);
				}
			}
			return sPRoutingTargetCollection;
		}
	}

	internal SPRoutingFarmMachineInfoCollection FarmRoutingMachineSettings
	{
		get
		{
			if (m_FarmRoutingMachineSettings == null)
			{
				ULS.SendTraceTag(104648u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Creating new farm routing machines collection");
				m_FarmRoutingMachineSettings = new SPRoutingFarmMachineInfoCollection(this);
			}
			return m_FarmRoutingMachineSettings;
		}
		set
		{
			m_FarmRoutingMachineSettings = value;
		}
	}

	internal SPRoutingCustomMachineInfoCollection CustomRoutingMachineSettings
	{
		get
		{
			if (m_CustomRoutingMachineSettings == null)
			{
				ULS.SendTraceTag(104649u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Creating new custom routing machines collection");
				m_CustomRoutingMachineSettings = new SPRoutingCustomMachineInfoCollection(this);
			}
			return m_CustomRoutingMachineSettings;
		}
		set
		{
			m_CustomRoutingMachineSettings = value;
		}
	}

	public bool IsInitialized
	{
		get
		{
			SPRoutingTargetCollection routingTargetsInternal = RoutingTargetsInternal;
			ULS.SendTraceTag(2229783u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "IsInitialized routing target count: '{0}'", routingTargetsInternal.Count);
			bool isInitialized = RoutingRuleEvaluator.IsInitialized;
			ULS.SendTraceTag(2229784u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "IsInitialized routing initialized: '{0}'", isInitialized);
			bool isInitialized2 = ThrottlingRuleEvaluator.IsInitialized;
			ULS.SendTraceTag(2229785u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "IsInitialized throttling initialized: '{0}'", isInitialized2);
			if (isInitialized)
			{
				return isInitialized2;
			}
			return false;
		}
	}

	public SPRequestManagementSettings()
	{
		m_RoutingMachineHealth = new SPRoutingMachineHealth(this);
		m_RoutingRuleEvaluator = new SPRoutingRuleCollectionEvaluator(this);
		m_ThrottlingRuleEvaluator = new SPThrottlingRuleCollectionEvaluator(this);
	}

	internal SPRequestManagementSettings(SPPersistedObject parent)
		: base(string.Empty, parent)
	{
		m_RoutingMachineHealth = new SPRoutingMachineHealth(this);
		m_RoutingRuleEvaluator = new SPRoutingRuleCollectionEvaluator(this);
		m_ThrottlingRuleEvaluator = new SPThrottlingRuleCollectionEvaluator(this);
	}

	protected override void OnPostCreate()
	{
		if (SPGlobal.IsSPO)
		{
			base.OnPostCreate();
			RoutingEnabled = false;
			ThrottlingEnabled = false;
			ULS.SendTraceTag(5645568u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Disabled the routing in the RM");
			SPRoutingMachinePool sPRoutingMachinePool = new SPRoutingMachinePool("Search", this);
			MachinePools.Ensure(sPRoutingMachinePool);
			SPRoutingMachinePool sPRoutingMachinePool2 = new SPRoutingMachinePool("Content", this);
			MachinePools.Ensure(sPRoutingMachinePool2);
			MachinePools.Ensure(new SPRoutingMachinePool("Upgrade", this));
			ULS.SendTraceTag(5645569u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Added MachinePools");
			SPRequestManagementRuleCriteria sPRequestManagementRuleCriteria = new SPRequestManagementRuleCriteria();
			sPRequestManagementRuleCriteria.PropertyType = SPRequestManagementRulePropertyType.UserAgent;
			sPRequestManagementRuleCriteria.Value = "Mozilla/4.0 (compatible; MSIE 4.01; Windows NT; MS Search 6.0 Robot)";
			sPRequestManagementRuleCriteria.MatchType = SPRequestManagementRuleMatchType.Equals;
			List<SPRequestManagementRuleCriteria> list = new List<SPRequestManagementRuleCriteria>();
			list.Add(sPRequestManagementRuleCriteria);
			SPRoutingRuleCollection routingRules = RoutingRules;
			SPRoutingRule sPRoutingRule = new SPRoutingRule("SearchRule");
			sPRoutingRule.Criteria = list;
			sPRoutingRule.MachinePool = sPRoutingMachinePool;
			sPRoutingRule.ExecutionGroup = 2;
			routingRules.Add(sPRoutingRule);
			SPRequestManagementRuleCriteria sPRequestManagementRuleCriteria2 = new SPRequestManagementRuleCriteria();
			sPRequestManagementRuleCriteria2.PropertyType = SPRequestManagementRulePropertyType.Host;
			sPRequestManagementRuleCriteria2.Value = ".*";
			sPRequestManagementRuleCriteria2.MatchType = SPRequestManagementRuleMatchType.Regex;
			List<SPRequestManagementRuleCriteria> list2 = new List<SPRequestManagementRuleCriteria>();
			list2.Add(sPRequestManagementRuleCriteria2);
			SPRoutingRule sPRoutingRule2 = new SPRoutingRule("DefaultRule");
			sPRoutingRule2.Criteria = list2;
			sPRoutingRule2.MachinePool = sPRoutingMachinePool2;
			sPRoutingRule2.ExecutionGroup = 3;
			routingRules.Add(sPRoutingRule2);
			ULS.SendTraceTag(5645570u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Added default rule to content machine pool");
			Update();
			routingRules.Update();
		}
	}

	public void EnsureRoutingTarget(SPRoutingMachineInfo machine)
	{
		if (machine == null)
		{
			throw new ArgumentNullException("machine");
		}
		SPRoutingFarmMachineInfo sPRoutingFarmMachineInfo = machine as SPRoutingFarmMachineInfo;
		if (FarmRoutingMachineSettings[machine.Name] != null || CustomRoutingMachineSettings[machine.Name] != null)
		{
			machine.Update();
		}
		else if (sPRoutingFarmMachineInfo != null)
		{
			FarmRoutingMachineSettings.Add(sPRoutingFarmMachineInfo);
		}
	}

	internal static void CheckThrottlingRules(HttpContext context, int healthScore, Guid requestManagementSettingsId, bool allowCompleteRequest = false)
	{
		try
		{
			SPRequestManagementSettings sPRequestManagementSettings = (SPRequestManagementSettings)SPFarm.LocalOrThrow.GetObject(requestManagementSettingsId);
			if (sPRequestManagementSettings != null && ((context != null) & sPRequestManagementSettings.IsRequestManagementEnabledForRequest(context.Request)))
			{
				int requestThreshold = sPRequestManagementSettings.GetRequestThreshold(context);
				SPFarm local = SPFarm.Local;
				if ((!(null != local) || local.ServerDebugFlags == null || !local.ServerDebugFlags.Contains(57009)) ? sPRequestManagementSettings.IsThrottledByRules(context, healthScore) : (requestThreshold != int.MaxValue))
				{
					ULS.SendTraceTag(36811666u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "SPRequestManagementSettings:CheckThrottlingRules - Request was throttled. Threshold: {0}, HealthScore: {1}", requestThreshold, healthScore);
					int retryAfterInSeconds = SPRetryAfterArray.GetRetryAfterInSeconds(requestThreshold);
					SPUtilityInternal.SendResourceThrottledResponse(context, retryAfterInSeconds, allowCompleteRequest);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25262041u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Request management failed. {0}", ex.Message);
		}
	}

	internal int GetRequestThreshold(HttpContext context)
	{
		int result = int.MaxValue;
		if (ThrottlingEnabled)
		{
			ULS.SendTraceTag(36811668u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "SPRequestManagementSettings:GetRequestThreshold Obtain threshold after Running the request against throttling rules.");
			bool isSQLThrottlingRequest = false;
			try
			{
				result = ThrottlingRuleEvaluator.GetThreshold(context.Request, ref isSQLThrottlingRequest);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36811669u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "SPRequestManagementSettings:GetRequestThreshold Cannot Obtain Threshold : {0}", ex.Message);
			}
		}
		return result;
	}

	internal bool IsThrottledByRules(HttpContext context, int healthScore)
	{
		if (ThrottlingEnabled)
		{
			ULS.SendTraceTag(25262042u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Run the request against throttling rules.");
			if (ThrottlingRuleEvaluator.ShouldTrottleHelper(context.Request, healthScore))
			{
				return true;
			}
		}
		return false;
	}

	internal SPRequestManagementProcessResult ProcessRequest(HttpContext context)
	{
		SPRequestManagementProcessResult sPRequestManagementProcessResult = new SPRequestManagementProcessResult();
		if (context == null || !IsRequestManagementEnabledForRequest(context.Request))
		{
			return sPRequestManagementProcessResult;
		}
		HttpRequest request = context.Request;
		using (new SPMonitoredScope("RequestManagement Processing", 100u))
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			string requiredAuthAffinityMachine = SPRoutingAffinity.GetRequiredAuthAffinityMachine(request);
			if (!string.IsNullOrEmpty(requiredAuthAffinityMachine))
			{
				SPRoutingMachineInfo sPRoutingMachineInfo = FarmRoutingMachineSettings[requiredAuthAffinityMachine];
				if (sPRoutingMachineInfo == null)
				{
					sPRoutingMachineInfo = CustomRoutingMachineSettings[requiredAuthAffinityMachine];
				}
				if (sPRoutingMachineInfo != null)
				{
					sPRequestManagementProcessResult.RouteTarget = sPRoutingMachineInfo;
				}
				else
				{
					sPRequestManagementProcessResult.RouteTarget = new SPRoutingFarmMachineInfo(requiredAuthAffinityMachine, this);
					sPRequestManagementProcessResult.RouteTarget.Availability = SPRoutingMachineAvailability.Available;
				}
			}
			else
			{
				SPRoutingTargetCollection routingTargetsForRequest = GetRoutingTargetsForRequest(request);
				if (routingTargetsForRequest.Count == 0)
				{
					sPRequestManagementProcessResult.IsThrottled = true;
				}
				else
				{
					routingTargetsForRequest = GetNonThrottledTargetsForRequest(request, routingTargetsForRequest);
					if (routingTargetsForRequest.Count == 0)
					{
						ULS.SendTraceTag(104654u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "The request has been throttled by the throttling rules");
						sPRequestManagementProcessResult.IsThrottled = true;
						SPRequestManagementPerformanceCounters.GetInstance(string.Empty).PerfmonIncrement(PCID.ThrottledRequestsPerSec, 1L);
					}
					else if (routingTargetsForRequest.Contains(SPServer.LocalOrThrow.Address))
					{
						ULS.SendTraceTag(3547679u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Request can be served locally, routing will by bypassed.");
						sPRequestManagementProcessResult.RouteTarget = null;
						sPRequestManagementProcessResult.IsThrottled = false;
					}
					else if (RoutingEnabled)
					{
						sPRequestManagementProcessResult.RouteTarget = GetFinalRoutingTargetForRequest(request, routingTargetsForRequest);
					}
				}
			}
			stopwatch.Stop();
			SPRequestManagementPerformanceCounters.GetInstance(string.Empty).PerfmonSet(PCID.AverageProcessingTime, stopwatch.ElapsedMilliseconds);
		}
		ULS.SendTraceTag(104656u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Final target for request: {0}", (sPRequestManagementProcessResult.RouteTarget != null) ? sPRequestManagementProcessResult.RouteTarget.Name : "(null)");
		if (sPRequestManagementProcessResult.RouteTarget != null && RoutingEnabled)
		{
			context.Items["SPRequestManagementRouted"] = sPRequestManagementProcessResult.RouteTarget;
			SPRoutingReverseProxyState sPRoutingReverseProxyState = RouteRequest(context, sPRequestManagementProcessResult.RouteTarget);
			if (sPRoutingReverseProxyState != null)
			{
				if (sPRoutingReverseProxyState.ProxyUploadDuration != null)
				{
					sPRequestManagementProcessResult.UploadDuration = sPRoutingReverseProxyState.ProxyUploadDuration.ElapsedMilliseconds;
				}
				if (sPRoutingReverseProxyState.ProxyResponseDuration != null)
				{
					sPRequestManagementProcessResult.ResponseDuration = sPRoutingReverseProxyState.ProxyResponseDuration.ElapsedMilliseconds;
				}
				if (sPRoutingReverseProxyState.ProxyDownloadDuration != null)
				{
					sPRequestManagementProcessResult.DownloadDuration = sPRoutingReverseProxyState.ProxyDownloadDuration.ElapsedMilliseconds;
				}
			}
			else
			{
				sPRequestManagementProcessResult.IsFailedRequest = true;
			}
		}
		return sPRequestManagementProcessResult;
	}

	internal bool IsRequestManagementEnabledForRequest(HttpRequest request)
	{
		bool result = false;
		if ((RoutingEnabled || ThrottlingEnabled) && IsRequestManagementServiceOnline() && !SPRoutingReverseProxy.IsAlreadyRouted(request))
		{
			result = true;
		}
		return result;
	}

	internal bool IsRequestManagementServiceOnline()
	{
		bool result = false;
		SPRequestManagementServiceInstance value = SPServer.LocalOrThrow.ServiceInstances.GetValue<SPRequestManagementServiceInstance>();
		if (value != null && value.Status == SPObjectStatus.Online)
		{
			result = true;
		}
		else
		{
			ULS.SendTraceTag(2176153u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "The Request Management Service is offline or unprovisioned. Request Management is disabled. Status = {0}", (value != null) ? value.Status.ToString() : "(null)");
		}
		return result;
	}

	internal static SPRequestManagementSettings GetRequestManagementSettings(SPPersistedObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		if (parent is SPAdministrationWebApplication)
		{
			return null;
		}
		return parent.GetChild<SPRequestManagementSettings>();
	}

	internal static SPRequestManagementSettings EnsureRequestManagementSettings(SPPersistedObject parent)
	{
		if (parent != null)
		{
			SPRequestManagementSettings sPRequestManagementSettings = parent.GetChild<SPRequestManagementSettings>();
			if (sPRequestManagementSettings == null)
			{
				sPRequestManagementSettings = new SPRequestManagementSettings(parent);
				sPRequestManagementSettings.Update();
				EnsureDefaultPersistedSettings(sPRequestManagementSettings);
				ULS.SendTraceTag(104658u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Creating manager object.");
			}
			return sPRequestManagementSettings;
		}
		return null;
	}

	private static void EnsureDefaultPersistedSettings(SPRequestManagementSettings settings)
	{
		if (settings != null)
		{
			SPThrottlingRuleCollection throttlingRules = settings.ThrottlingRules;
			throttlingRules.Update();
		}
	}

	private SPRoutingReverseProxyState RouteRequest(HttpContext context, SPRoutingMachineInfo finalTarget)
	{
		HttpRequest request = context.Request;
		HttpResponse response = context.Response;
		SPRoutingReverseProxyState sPRoutingReverseProxyState = null;
		string text = SPRoutingAffinity.GetAffinityIdentifier(request);
		if (text == null && !finalTarget.DisableConnectionGrouping)
		{
			text = Guid.NewGuid().ToString();
		}
		bool flag = false;
		SPRequestManagementPerformanceCounters.GetInstance(finalTarget.Name).PerfmonIncrement(PCID.RoutedRequestsPerSec, 1L);
		SPRequestManagementPerformanceCounters.GetInstance(finalTarget.Name).PerfmonIncrement(PCID.RoutedRequestsCurrent, 1L);
		if (!string.IsNullOrEmpty(text))
		{
			SPRoutingAffinity.TrySetAffinityTimeout(text, DateTime.MaxValue);
		}
		try
		{
			context.Server.ScriptTimeout = (int)RequestExecutionTimeout.TotalSeconds;
			sPRoutingReverseProxyState = SPRoutingReverseProxy.Execute(this, context, finalTarget, text);
		}
		catch (Exception ex)
		{
			if (!response.IsClientConnected)
			{
				ULS.SendTraceTag(873753u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Client disconnected before request finished processing");
			}
			else
			{
				ULS.SendTraceTag(796753u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Exception while routing request: '{0}', StackTrace '{1}'", ex.Message, ex.StackTrace);
			}
			flag = true;
		}
		if (sPRoutingReverseProxyState != null && !string.IsNullOrEmpty(sPRoutingReverseProxyState.ConnectionId))
		{
			SPRoutingAffinity.TrySetAffinityTimeout(sPRoutingReverseProxyState.ConnectionId, DateTime.Now);
		}
		SPRequestManagementPerformanceCounters.GetInstance(finalTarget.Name).PerfmonIncrement(PCID.RoutedRequestsCurrent, -1L);
		if (flag)
		{
			SPRequestManagementPerformanceCounters.GetInstance(finalTarget.Name).PerfmonIncrement(PCID.FailedRequestsPerSec, 1L);
			sPRoutingReverseProxyState = null;
		}
		return sPRoutingReverseProxyState;
	}

	private SPRoutingTargetCollection GetDefaultMachineTargets()
	{
		SPRoutingTargetCollection sPRoutingTargetCollection = null;
		if (RoutingEnabled)
		{
			ULS.SendTraceTag(2176154u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Routing enabled, using all available machines as starting set");
			SPRoutingTargetCollection routingTargetsInternal = RoutingTargetsInternal;
			SPRoutingMachineAvailability[] availability = new SPRoutingMachineAvailability[1];
			sPRoutingTargetCollection = new SPRoutingTargetCollection(routingTargetsInternal, availability);
		}
		else
		{
			sPRoutingTargetCollection = new SPRoutingTargetCollection();
			string address = SPServer.LocalOrThrow.Address;
			ULS.SendTraceTag(104660u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Routing not enabled, using '{0}' as starting set", address);
			SPRoutingFarmMachineInfo sPRoutingFarmMachineInfo = new SPRoutingFarmMachineInfo(address, this);
			sPRoutingFarmMachineInfo.Availability = SPRoutingMachineAvailability.Available;
			sPRoutingTargetCollection.Ensure(sPRoutingFarmMachineInfo);
		}
		return sPRoutingTargetCollection;
	}

	private SPRoutingTargetCollection GetRoutingTargetsForRequest(HttpRequest request)
	{
		SPRoutingTargetPoolCollection sPRoutingTargetPoolCollection = null;
		SPRoutingTargetCollection sPRoutingTargetCollection = null;
		bool flag = false;
		using (new SPMonitoredScope("SPRequestManagement.GetRoutingTargets"))
		{
			if (RoutingEnabled)
			{
				ULS.SendTraceTag(104662u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Routing enabled, finding targets");
				sPRoutingTargetPoolCollection = RoutingRuleEvaluator.EvaluateRoutingRules(request);
				ULS.SendTraceTag(104663u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Target pool count based on routing rules: {0}", sPRoutingTargetPoolCollection.Count);
			}
			if (sPRoutingTargetPoolCollection == null || sPRoutingTargetPoolCollection.Count == 0)
			{
				if (PingAvailabilityThreshold == 0.0)
				{
					flag = true;
				}
				sPRoutingTargetCollection = GetTargetsWithPingAvailability(GetDefaultMachineTargets(), PingAvailabilityThreshold);
			}
			else
			{
				sPRoutingTargetCollection = new SPRoutingTargetCollection();
				foreach (SPRoutingMachinePool item in sPRoutingTargetPoolCollection)
				{
					if (item.PingAvailabilityThreshold == 0.0)
					{
						flag = true;
					}
					IEnumerable<SPRoutingMachineInfo> machineTargets = item.MachineTargets;
					SPRoutingMachineAvailability[] availability = new SPRoutingMachineAvailability[1];
					SPRoutingTargetCollection targetsWithPingAvailability = GetTargetsWithPingAvailability(new SPRoutingTargetCollection(machineTargets, availability), item.PingAvailabilityThreshold);
					foreach (SPRoutingMachineInfo item2 in targetsWithPingAvailability)
					{
						sPRoutingTargetCollection.Ensure(item2);
					}
				}
			}
			ULS.SendTraceTag(104651u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Initial routing target count: {0}", sPRoutingTargetCollection.Count);
			if (sPRoutingTargetCollection.Count == 0 && !flag)
			{
				ULS.SendTraceTag(1642889u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Request Management failed to find any initial targets");
			}
		}
		return sPRoutingTargetCollection;
	}

	private SPRoutingTargetCollection GetTargetsWithPingAvailability(SPRoutingTargetCollection routingTargets, double availability)
	{
		SPRoutingTargetCollection sPRoutingTargetCollection = new SPRoutingTargetCollection(routingTargets);
		List<SPRoutingMachinePingData> list = new List<SPRoutingMachinePingData>();
		List<string> list2 = new List<string>();
		foreach (SPRoutingMachineInfo item in sPRoutingTargetCollection)
		{
			SPRoutingMachinePingData pingFailure = RoutingMachineHealth.GetPingFailure(item);
			if (pingFailure != null && !list.Contains(pingFailure))
			{
				list.Add(pingFailure);
			}
		}
		list.Sort();
		foreach (SPRoutingMachinePingData item2 in list)
		{
			double num = (double)(sPRoutingTargetCollection.Count - 1) / (double)routingTargets.Count;
			if (num >= availability)
			{
				ULS.SendTraceTag(1622679u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Target '{0}' is not being routed to because it is not available according to ping and minimum availability will still be met", item2.MachineName);
				sPRoutingTargetCollection.Remove(item2.MachineName);
				list2.Add(item2.MachineName);
				continue;
			}
			ULS.SendTraceTag(2212893u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Reached maximum number of failed machines based on ping results for this routing group");
			break;
		}
		if (list2.Count > 0)
		{
			ULS.SendTraceTag(2212894u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Unavailable machines based on ping results: {0}", string.Join(", ", list2));
		}
		return sPRoutingTargetCollection;
	}

	private SPRoutingTargetCollection GetNonThrottledTargetsForRequest(HttpRequest request, SPRoutingTargetCollection targets)
	{
		SPRoutingTargetCollection sPRoutingTargetCollection = targets;
		ULS.SendTraceTag(104664u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Target count before throttling: {0}", targets.Count);
		if (ThrottlingEnabled)
		{
			ULS.SendTraceTag(104665u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Throttling enabled, finding available targets");
			using (new SPMonitoredScope("SPRequestManagement.EvaluateThrottlingRules"))
			{
				sPRoutingTargetCollection = ThrottlingRuleEvaluator.EvaluateThrottlingRules(request, targets);
			}
			ULS.SendTraceTag(104666u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Available target count based on throttling rules: {0}", sPRoutingTargetCollection.Count);
		}
		ULS.SendTraceTag(104653u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Unthrottled routing target count: {0}", sPRoutingTargetCollection.Count);
		return sPRoutingTargetCollection;
	}

	private SPRoutingMachineInfo GetFinalRoutingTargetForRequest(HttpRequest request, SPRoutingTargetCollection targets)
	{
		ULS.SendTraceTag(104667u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Target count to load balance for this request: {0}", targets.Count);
		if (targets.Count == 0)
		{
			return null;
		}
		if (targets.Count == 1)
		{
			ULS.SendTraceTag(104668u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Target count was 1, returning target");
			return targets[0];
		}
		int i = m_Random.Next(targets.Count);
		if (targets[i] == null)
		{
			ULS.SendTraceTag(104669u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Randomly load balanced machine returned null", targets[i].Name);
			return null;
		}
		ULS.SendTraceTag(104670u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Preliminary default random target '{0}'", targets[i].Name);
		if (RoutingScheme != SPRoutingScheme.Default)
		{
			double num = 0.0;
			List<double> list = new List<double>();
			foreach (SPRoutingMachineInfo target in targets)
			{
				foreach (SPRoutingScheme value in Enum.GetValues(typeof(SPRoutingScheme)))
				{
					if (value != SPRoutingScheme.Default && (RoutingScheme & value) != SPRoutingScheme.Default)
					{
						double routingWeight = SPRoutingSchemeFactory.GetHandler(value).GetRoutingWeight(request, this, target);
						ULS.SendTraceTag(104671u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Weight scheme '{0}' enabled with weight '{1}'", Enum.GetName(typeof(SPRoutingScheme), value), routingWeight);
						num += routingWeight;
					}
				}
				list.Add(num);
			}
			if (!object.Equals(num, 0.0))
			{
				double num2 = m_Random.NextDouble() * num;
				ULS.SendTraceTag(104672u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Random number '{0}' with total of '{1}'", num2, num);
				for (int j = 0; j < list.Count; j++)
				{
					if (list[j] > num2 && targets[i] != null)
					{
						i = j;
						ULS.SendTraceTag(104673u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Found weighted machine target '{0}'", targets[i].Name);
						break;
					}
				}
			}
		}
		SPRoutingMachineInfo sPRoutingMachineInfo = targets[i];
		if (sPRoutingMachineInfo == null)
		{
			ULS.SendTraceTag(104655u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Failed to find the load balanced target, using first available");
			sPRoutingMachineInfo = targets[0];
		}
		if (RoutingEnabled)
		{
			foreach (string affinityMachine in SPRoutingAffinity.GetAffinityMachines(request))
			{
				if (!string.IsNullOrEmpty(affinityMachine) && targets[affinityMachine] != null)
				{
					ULS.SendTraceTag(1914884u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Using found affinity to machine '{0}'", targets[affinityMachine].Name);
					sPRoutingMachineInfo = targets[affinityMachine];
					break;
				}
			}
		}
		return sPRoutingMachineInfo;
	}
}
