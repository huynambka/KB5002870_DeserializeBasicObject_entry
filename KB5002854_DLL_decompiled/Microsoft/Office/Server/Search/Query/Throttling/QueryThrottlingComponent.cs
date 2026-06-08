using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Events;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Configuration;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Throttling;

public class QueryThrottlingComponent : AbstractContainerConfigurable, IQueryThrottlingService
{
	internal delegate void EndEventTraceSessionDelegate();

	private delegate void InitializeDelegate(Guid searchApplicationId);

	private const string EtwSessionName = "OfficeSearchQueryThrottlingSession";

	private long m_initialized;

	private long m_initializing;

	private static object m_lockInitialize = new object();

	private Timer m_updateConfigurationTimer;

	private int m_updateConfigurationTimeIntervalSeconds;

	private object m_updateConfigurationLock = new object();

	private Timer m_updateDecisionsTimer;

	private int m_updateDecisionsTimeIntervalSeconds;

	private object m_updateDecisionsLock = new object();

	private QueryThrottlingGateFactory m_gateFactory;

	private QueryThrottlingSettingsFactory m_settingsFactory;

	private ConcurrentDictionary<ThrottlingGateType, IQueryThrottlingGate> m_throttlingGates = new ConcurrentDictionary<ThrottlingGateType, IQueryThrottlingGate>();

	private ConcurrentDictionary<ThrottlingGateType, IQueryThrottlingSetting> m_throttlingSettings = new ConcurrentDictionary<ThrottlingGateType, IQueryThrottlingSetting>();

	private readonly Guid SearchEtwProviderGuid = new Guid("C8263AFE-83A5-448C-878C-1E5F5D1C4252");

	private EndEventTraceSessionDelegate m_endEventTraceSessionDelegate;

	private Thread m_etwSessionThread;

	private long m_etwSessionRunning;

	private QueryThrottlingCache m_cache;

	internal SearchServiceApplication SearchApplication => SearchServiceApplication.GetApplication(SearchApplicationId);

	public Guid SearchApplicationId { get; private set; }

	public string NodeName { get; private set; }

	internal QPPerformanceCounterCollection PerformanceCounters { get; private set; }

	internal QueryThrottlingCache ThrottlingCache => m_cache;

	public override Type ConfigurationType => typeof(IQueryThrottlingComponentConfig);

	[Exposed]
	public IQueryThrottlingService QueryThrottlingService => this;

	protected override void Configured(object previousConfiguration, object newConfiguration)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (newConfiguration != null)
		{
			if (!(newConfiguration is IQueryThrottlingComponentConfig queryThrottlingComponentConfig))
			{
				throw new ConfigException(string.Concat("Wrong configuration type received. Expected: ", typeof(IQueryThrottlingComponentConfig), " but was: ", newConfiguration.GetType()));
			}
			NodeName = queryThrottlingComponentConfig.NodeName;
			if (NodeName == null)
			{
				ULS.SendTraceTag(1439302u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Null node node in configuration of query throttling component");
				NodeName = string.Empty;
			}
		}
	}

	public bool ShouldThrottleQuery(QueryProperties properties, out string throttleErrorMessage)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		throttleErrorMessage = null;
		if (Interlocked.Read(ref m_initialized) == 0 && Interlocked.Read(ref m_initializing) == 0)
		{
			InitializeDelegate initializeDelegate = Initialize;
			initializeDelegate.BeginInvoke((Guid)properties["SearchApplicationId"], null, initializeDelegate);
			return false;
		}
		if (Interlocked.Read(ref m_initialized) == 0)
		{
			return false;
		}
		if (ShouldBlock(properties, ThrottlingCache.GetQueryThrottlingBlockRules()))
		{
			throttleErrorMessage = "This query was not completed because the system has been configured to block such queries.";
			return true;
		}
		bool flag = false;
		if (m_throttlingGates.Count == 0)
		{
			return flag;
		}
		Guid partitionId = properties.PartitionId;
		if (!ThrottlingCache.GetTier(partitionId, properties.ClientType ?? string.Empty, out var tier))
		{
			ULS.SendTraceTag(1978516u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "ClientType \"{0}\" not found. Using throttling tier {1}", properties.ClientType ?? string.Empty, ((object)tier).ToString());
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1439303u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose, "ShouldThrottleQuery for CorrelationId={0} Tenant={1}, ClientType={2}, Tier={3}", properties.CorrelationId.ToString(), properties.PartitionId.ToString(), properties.ClientType ?? string.Empty, ((object)tier).ToString());
		}
		string text = string.Empty;
		foreach (IQueryThrottlingGate value in m_throttlingGates.Values)
		{
			flag = value.ShouldThrottleQuery(partitionId, tier);
			if (flag)
			{
				if (!string.IsNullOrEmpty(text))
				{
					text += ";";
				}
				text += StringResourceManager.GetString(QueryThrottlingConstants.ThrottlingMessages[value.Type]);
				break;
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(1439304u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Throttling query. CorrelationId={0}, TenantId={1}, ClientType={2}, Tier={3}. {4}", properties.CorrelationId.ToString(), properties.PartitionId.ToString(), properties.ClientType, ((object)tier).ToString(), text);
			ULSEvent.eventQueryThrottled.Send(properties.CorrelationId.ToString(), properties.PartitionId.ToString(), properties.ClientType, text);
			ULSEvent.eventDiagnosticsCounter.Send(SearchApplicationId.ToString(), properties.PartitionId.ToString(), "Throttled:" + ((object)tier).ToString() + ":" + properties.ClientType, 1);
		}
		return flag;
	}

	public bool ShouldThrottleQuery(SearchScope searchScope, Guid ssaId, out string throttleErrorMessage)
	{
		throttleErrorMessage = null;
		if (Interlocked.Read(ref m_initialized) == 0 && Interlocked.Read(ref m_initializing) == 0)
		{
			InitializeDelegate initializeDelegate = Initialize;
			initializeDelegate.BeginInvoke(ssaId, null, initializeDelegate);
			return false;
		}
		if (Interlocked.Read(ref m_initialized) == 0)
		{
			return false;
		}
		IList<QueryExclusionRule[]> queryThrottlingBlockRules = ThrottlingCache.GetQueryThrottlingBlockRules();
		if (queryThrottlingBlockRules.Count == 0)
		{
			return false;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("PartitionId", searchScope.PartitionId.ToString());
		dictionary.Add("SiteId", searchScope.SiteId.ToString());
		dictionary.Add("WebId", searchScope.WebId.ToString());
		ULS.SendTraceTag(24946699u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ShouldThrottleQuery for : [{0}, {1}, {2}, {3}]", GetCurrentUserIdentity(), searchScope.PartitionId.ToString(), searchScope.SiteId.ToString(), searchScope.WebId.ToString());
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		foreach (QueryExclusionRule[] item in queryThrottlingBlockRules)
		{
			List<bool> list = new List<bool>();
			StringBuilder stringBuilder = new StringBuilder();
			string arg = string.Empty;
			QueryExclusionRule[] array = item;
			foreach (QueryExclusionRule val in array)
			{
				bool flag = false;
				string value = null;
				stringBuilder.Append($"{arg}{((object)val).ToString()}");
				arg = ", ";
				if (val.Property.Equals("User", StringComparison.OrdinalIgnoreCase))
				{
					string currentUserIdentity = GetCurrentUserIdentity();
					if (!string.IsNullOrWhiteSpace(currentUserIdentity))
					{
						value = currentUserIdentity;
						flag = true;
					}
				}
				else
				{
					flag = dictionary.TryGetValue(val.Property, out value) && value != null;
				}
				if (flag)
				{
					string text = value.ToString();
					switch (val.Operator)
					{
					case "=":
					case "={eop:equals}":
						list.Add(text.Equals(val.Value, StringComparison.OrdinalIgnoreCase));
						break;
					case "={eop:contains}":
						list.Add(text.ToLowerInvariant().Contains(val.Value.ToLowerInvariant()));
						break;
					case "={eop:startswith}":
						list.Add(text.ToLowerInvariant().StartsWith(val.Value.ToLowerInvariant()));
						break;
					case "={eop:endswith}":
						list.Add(text.ToLowerInvariant().EndsWith(val.Value.ToLowerInvariant()));
						break;
					case "={eop:regex}":
					{
						Match match = Regex.Match(text, val.Value, RegexOptions.IgnoreCase);
						list.Add(match.Success);
						break;
					}
					default:
						ULS.SendTraceTag(24946700u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Undefined Operator : {0}", val.Operator);
						break;
					}
				}
			}
			if (list.Count > 0 && !list.Contains(item: false))
			{
				throttleErrorMessage = "This query was not completed because the system has been configured to block such queries.";
				ULS.SendTraceTag(24946701u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Throttling query. Query is blocked. TenantId={0} Blocking Rule=<name>'{1}'</name>", searchScope.PartitionId, stringBuilder.ToString());
				LogTimings(stopwatch);
				return true;
			}
		}
		LogTimings(stopwatch);
		return false;
	}

	internal static bool ShouldBlock(QueryProperties properties, IList<QueryExclusionRule[]> blockingRules)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		if (blockingRules.Count == 0)
		{
			LogTimings(stopwatch);
			return false;
		}
		foreach (QueryExclusionRule[] blockingRule in blockingRules)
		{
			List<bool> list = new List<bool>();
			StringBuilder stringBuilder = new StringBuilder();
			string arg = string.Empty;
			QueryExclusionRule[] array = blockingRule;
			foreach (QueryExclusionRule val in array)
			{
				bool flag = false;
				object obj = null;
				stringBuilder.Append($"{arg}{((object)val).ToString()}");
				arg = ", ";
				if (val.Property.Equals("User", StringComparison.OrdinalIgnoreCase))
				{
					string currentUserIdentity = GetCurrentUserIdentity();
					if (!string.IsNullOrWhiteSpace(currentUserIdentity))
					{
						obj = currentUserIdentity;
						flag = true;
					}
				}
				else
				{
					flag = properties.TryGetValue(val.Property, ref obj) && obj != null;
				}
				if (flag)
				{
					string text = obj.ToString();
					switch (val.Operator)
					{
					case "=":
					case "={eop:equals}":
						list.Add(text.Equals(val.Value, StringComparison.OrdinalIgnoreCase));
						break;
					case "={eop:contains}":
						list.Add(text.ToLowerInvariant().Contains(val.Value.ToLowerInvariant()));
						break;
					case "={eop:startswith}":
						list.Add(text.ToLowerInvariant().StartsWith(val.Value.ToLowerInvariant()));
						break;
					case "={eop:endswith}":
						list.Add(text.ToLowerInvariant().EndsWith(val.Value.ToLowerInvariant()));
						break;
					case "={eop:regex}":
					{
						Match match = Regex.Match(text, val.Value, RegexOptions.IgnoreCase);
						list.Add(match.Success);
						break;
					}
					default:
						ULS.SendTraceTag(8782426u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Undefined Operator : {0}", val.Operator);
						break;
					}
				}
			}
			if (list.Count > 0 && !list.Contains(item: false))
			{
				ULS.SendTraceTag(8782427u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Throttling query. Query is blocked. CorrelationId={0}, TenantId={1} Blocking Rule=<name>'{2}'</name>", properties.CorrelationId, properties.PartitionId, stringBuilder.ToString());
				LogTimings(stopwatch);
				return true;
			}
		}
		LogTimings(stopwatch);
		return false;
	}

	internal IQueryThrottlingGate GetThrottlingGate(ThrottlingGateType type)
	{
		IQueryThrottlingGate value = null;
		m_throttlingGates.TryGetValue(type, out value);
		return value;
	}

	internal bool AddThrottlingGate(IQueryThrottlingGate gate)
	{
		if (gate != null)
		{
			ULS.SendTraceTag(1439305u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Enabling throttling gate \"{0}\"", gate.Type.ToString());
			try
			{
				if (!m_throttlingGates.ContainsKey(gate.Type))
				{
					gate.Initialize();
					if (m_throttlingGates.TryAdd(gate.Type, gate))
					{
						return true;
					}
					if (gate != null && gate is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
				else
				{
					ULS.SendTraceTag(1439306u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "Gate \"{0}\" was already present; not adding", gate.Type.ToString());
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1439307u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Unexpected, "Exception while adding gate {0}: {1}", gate.Type.ToString(), Logs.ExceptionInfo(ex));
				throw;
			}
		}
		return false;
	}

	internal bool RemoveThrottlingGate(IQueryThrottlingGate gate)
	{
		if (gate != null)
		{
			try
			{
				ULS.SendTraceTag(1439308u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Disabling throttling gate \"{0}\"", gate.Type.ToString());
				if (m_throttlingSettings.TryRemove(gate.Type, out var _) && m_throttlingGates.TryRemove(gate.Type, out var value2))
				{
					if (value2 is IDisposable disposable)
					{
						disposable.Dispose();
					}
					return true;
				}
				ULS.SendTraceTag(1439309u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "Gate \"{0}\" was not removed", gate.Type.ToString());
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1439310u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Unexpected, "Exception while removing gate {0}: {1}", gate.Type.ToString(), Logs.ExceptionInfo(ex));
				throw;
			}
		}
		return false;
	}

	internal IQueryThrottlingSetting GetThrottlingSetting(ThrottlingGateType type)
	{
		IQueryThrottlingSetting value = null;
		if (!m_throttlingSettings.TryGetValue(type, out value))
		{
			value = null;
		}
		return value;
	}

	internal bool UpdateThrottlingSetting(IQueryThrottlingSetting setting)
	{
		if (setting != null)
		{
			ULS.SendTraceTag(1439311u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Updating throttling configuration setting - \"{0}\"", setting.PrintSetting());
			m_throttlingSettings[setting.GateType] = setting;
			return true;
		}
		return false;
	}

	internal bool RemoveThrottlingSetting(IQueryThrottlingSetting setting)
	{
		if (setting != null)
		{
			ULS.SendTraceTag(1439312u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Removing throttling configuration setting for \"{0}\"", setting.GateType.ToString());
			IQueryThrottlingSetting value;
			return m_throttlingSettings.TryRemove(setting.GateType, out value);
		}
		return false;
	}

	internal void RunEtwSession(object state)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		if (Interlocked.CompareExchange(ref m_etwSessionRunning, 1L, 0L) != 0)
		{
			return;
		}
		try
		{
			string text = "OfficeSearchQueryThrottlingSession" + NodeName;
			TraceEventSession val = new TraceEventSession(text, (string)null);
			try
			{
				ULS.SendTraceTag(1439313u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "Starting ETW session for query throttling events");
				ETWTraceEventSource val2 = new ETWTraceEventSource(text, (TraceEventSourceType)2);
				val.EnableProvider(SearchEtwProviderGuid, 0, (TraceEventLevel)5);
				MicrosoftSharePointProductsSharePointServerSearchTraceEventParser eventParser = new MicrosoftSharePointProductsSharePointServerSearchTraceEventParser((TraceEventSource)(object)val2);
				foreach (IQueryThrottlingGate value in m_throttlingGates.Values)
				{
					value.SetEventParser((TraceEventParser)(object)eventParser);
				}
				m_endEventTraceSessionDelegate = ((TraceEventDispatcher)val2).StopProcessing;
				((TraceEventDispatcher)val2).Process();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (ThreadAbortException ex)
		{
			ULS.SendTraceTag(2389856u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose, "An exception occurred on the QueryThrottlingComponent ETW trace session listening thread: {0}", Logs.ExceptionInfo((Exception)ex));
		}
		catch (OutOfMemoryException ex2)
		{
			ULS.SendTraceTag(2389857u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "An exception occurred on the QueryThrottlingComponent ETW trace session listening thread: {0}", Logs.ExceptionInfo((Exception)ex2));
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1439314u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Unexpected, "An exception occurred on the QueryThrottlingComponent ETW trace session listening thread: {0}", Logs.ExceptionInfo(ex3));
		}
		finally
		{
			m_endEventTraceSessionDelegate = null;
			Interlocked.Exchange(ref m_etwSessionRunning, 0L);
		}
	}

	internal void ResetEtwSession()
	{
		if (m_endEventTraceSessionDelegate != null)
		{
			ULS.SendTraceTag(1439315u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "Resetting ETW session for query throttling events");
			m_endEventTraceSessionDelegate();
			SyncEtwSession();
		}
		else
		{
			ULS.SendTraceTag(1439316u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "Couldn't reset ETW session for query throttling events; reset delegate was null");
		}
	}

	private static string GetCurrentUserIdentity()
	{
		if (Thread.CurrentPrincipal.Identity != null && !string.IsNullOrWhiteSpace(Thread.CurrentPrincipal.Identity.Name))
		{
			return GetPlainAccountName(Thread.CurrentPrincipal.Identity.Name);
		}
		return string.Empty;
	}

	private static string GetPlainAccountName(string identity)
	{
		return GetRightMostChunk(identity, '|').ToLowerInvariant();
	}

	private static string GetRightMostChunk(string input, char separator)
	{
		string[] array = input.Split(separator);
		return array[array.Length - 1];
	}

	private static void LogTimings(Stopwatch watch)
	{
		watch.Stop();
		ULS.SendTraceTag(3410141u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Query Exclusion Rule Processing Completed in {0}ms.", watch.ElapsedMilliseconds);
	}

	private void Initialize(Guid searchApplicationId)
	{
		lock (m_lockInitialize)
		{
			if (Interlocked.Read(ref m_initialized) > 0 || Interlocked.CompareExchange(ref m_initializing, 1L, 0L) > 0)
			{
				return;
			}
			ULS.SendTraceTag(1439317u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Initializing query throttling component with search application {0}", searchApplicationId.ToString());
			try
			{
				SearchApplicationId = searchApplicationId;
				m_cache = new QueryThrottlingCache(SearchApplicationId);
				PerformanceCounters = new QPPerformanceCounterCollection(this);
				SearchServiceApplication application = SearchServiceApplication.GetApplication(SearchApplicationId);
				m_updateConfigurationTimeIntervalSeconds = (int)application.GetSetting("Config:QueryThrottlingUpdateConfigurationIntervalSeconds");
				m_updateDecisionsTimeIntervalSeconds = (int)application.GetSetting("Config:QueryThrottlingUpdateDecisionsIntervalSeconds");
				m_gateFactory = new QueryThrottlingGateFactory(this);
				m_settingsFactory = new QueryThrottlingSettingsFactory(this);
				UpdateConfiguration(new object());
				m_updateConfigurationTimer = new Timer(UpdateConfiguration, null, m_updateConfigurationTimeIntervalSeconds * 1000, m_updateConfigurationTimeIntervalSeconds * 1000);
				m_updateDecisionsTimer = new Timer(UpdateThrottleDecisions, null, 30000, m_updateDecisionsTimeIntervalSeconds * 1000);
				Interlocked.Exchange(ref m_initialized, 1L);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1439318u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Unexpected, "Exception while initializing query throttling component for search application {0}: {1}", searchApplicationId, Logs.ExceptionInfo(ex));
				if (m_etwSessionThread != null)
				{
					m_etwSessionThread.Abort();
					m_etwSessionThread = null;
				}
				if (m_updateConfigurationTimer != null)
				{
					m_updateConfigurationTimer.Dispose();
					m_updateConfigurationTimer = null;
				}
				if (m_updateDecisionsTimer != null)
				{
					m_updateDecisionsTimer.Dispose();
					m_updateDecisionsTimer = null;
				}
			}
			finally
			{
				Interlocked.Exchange(ref m_initializing, 0L);
			}
		}
	}

	private void SyncEtwSession()
	{
		try
		{
			if (Interlocked.Read(ref m_etwSessionRunning) == 0)
			{
				WaitCallback callBack = RunEtwSession;
				ThreadPool.QueueUserWorkItem(callBack);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1439319u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Unexpected, "Exception while queuing thread for starting the ETW session {0}", Logs.ExceptionInfo(ex));
		}
	}

	private void UpdateThrottleDecisions(object state)
	{
		lock (m_updateDecisionsLock)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1439320u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Updating query throttling decisions");
			}
			try
			{
				foreach (IQueryThrottlingGate value in m_throttlingGates.Values)
				{
					value.UpdateThrottleDecisions();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1439321u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Unexpected, "Exception while updating throttling decisions: {0}", Logs.ExceptionInfo(ex));
			}
		}
	}

	private void UpdateConfiguration(object state)
	{
		lock (m_updateConfigurationLock)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1439322u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Updating throttling configuration");
			}
			try
			{
				SyncEtwSession();
				ThrottlingCache.UpdateMapping();
				UpdateGatesLocked();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1439323u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Exception while updating throttling configuration: {0}", Logs.ExceptionInfo(ex));
			}
		}
	}

	private void UpdateGatesLocked()
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439324u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Updating gates");
		}
		QueryThrottlingSettingRuleVisitor visitor = new QueryThrottlingSettingRuleVisitor(this);
		bool flag = false;
		foreach (ThrottlingGateType value in Enum.GetValues(typeof(ThrottlingGateType)))
		{
			bool gateChanged;
			IQueryThrottlingGate queryThrottlingGate = m_gateFactory.CreateOrRetrieveGate(value, out gateChanged);
			flag = flag || gateChanged;
			if (GetThrottlingGate(value) != null)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
				{
					ULS.SendTraceTag(1439325u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Reading settings for gate \"{0}\"", value.ToString());
				}
				m_settingsFactory.CreateSetting(value)?.Accept(visitor);
			}
			else if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1439326u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Gate \"{0}\" not present, not reading settings {0}", value.ToString());
			}
			queryThrottlingGate?.UpdateConfiguration();
		}
		if (flag)
		{
			ResetEtwSession();
		}
	}
}
