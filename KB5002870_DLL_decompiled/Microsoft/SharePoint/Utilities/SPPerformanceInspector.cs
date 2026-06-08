using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPerformanceInspector
{
	private class SPHealthScoreCache
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		internal class SPHealthScoreCacheCore : SPDistributedCache
		{
			private const int DefaultExpirationMinutes = 2;

			private readonly string m_regionName;

			internal override Type ClassType => GetType();

			private string KeyName => Environment.GetEnvironmentVariable("COMPUTERNAME");

			private string RegionName => m_regionName;

			public SPHealthScoreCacheCore()
				: base("SPHealthScoreCache", TimeSpan.FromMinutes(2.0), SPDistributedCacheContainerType.DistributedHealthScoreCache, encryptData: false)
			{
				string processName = SPSecurity.ProcessName;
				StringBuilder stringBuilder = new StringBuilder(processName);
				if (SPSecurity.CurrentProcessIsWebServer())
				{
					stringBuilder = stringBuilder.Append('-');
					stringBuilder = stringBuilder.Append(SPUtility.GetApplicationPoolName());
				}
				if (SPGlobal.IsSPO)
				{
					string environmentVariable = Environment.GetEnvironmentVariable("COMPUTERNAME");
					int i;
					for (i = 0; i < environmentVariable.Length && char.IsLetter(environmentVariable[i]); i++)
					{
					}
					if (i > 1 && i < environmentVariable.Length)
					{
						string text = environmentVariable.Substring(0, i).ToUpperInvariant();
						ULS.SendTraceTag(6907933u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPO Role identified as '{0}'", new object[1] { text }));
						stringBuilder = stringBuilder.Insert(0, text);
						stringBuilder = stringBuilder.Insert(text.Length, '-');
					}
				}
				for (int j = 0; j < stringBuilder.Length; j++)
				{
					if (!char.IsLetterOrDigit(stringBuilder[j]) && stringBuilder[j] != '-')
					{
						stringBuilder[j] = '-';
					}
				}
				m_regionName = stringBuilder.ToString().ToUpperInvariant();
			}

			private void EnsureRegion()
			{
				try
				{
					CreateRegion(RegionName);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6907934u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "SPHealthScoreCacheCore.EnsureRegion Error: {0}", ex);
				}
			}

			internal void PostLocalScore(int healthScore, TimeSpan timeToLive)
			{
				try
				{
					EnsureRegion();
					string keyName = KeyName;
					Put(keyName, healthScore, timeToLive, RegionName);
					ULS.SendTraceTag(6907935u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPHealthScoreCacheCore.PostLocalScore Posted: {0}", healthScore);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6907936u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "SPHealthScoreCacheCore.PostLocalScore Error: {0}", ex);
				}
			}

			internal int FetchNonLocalScore()
			{
				int num = 0;
				try
				{
					double num2 = 0.0;
					int num3 = 0;
					IEnumerable<KeyValuePair<string, int>> objectsInRegion = GetObjectsInRegion<int>(RegionName);
					string keyName = KeyName;
					foreach (KeyValuePair<string, int> item in objectsInRegion)
					{
						if (!item.Key.Equals(keyName, StringComparison.Ordinal))
						{
							num2 += (double)item.Value;
							num3++;
						}
					}
					if (num3 > 0)
					{
						num = (int)Math.Ceiling(num2 / (double)num3);
					}
					int num4 = 1;
					SPFarm local = SPFarm.Local;
					if (local != null && local.Properties.ContainsKey("FarmHealthScoreOffset") && local.Properties["FarmHealthScoreOffset"].GetType() == typeof(int) && (int)local.Properties["FarmHealthScoreOffset"] >= -10 && (int)local.Properties["FarmHealthScoreOffset"] <= 10)
					{
						num4 = (int)local.Properties["FarmHealthScoreOffset"];
					}
					num = Math.Min(10, Math.Max(0, num - num4));
					ULS.SendTraceTag(6907937u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPHealthScoreCacheCore.FetchNonLocalScore Fetched: {0}", num);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6907938u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "SPHealthScoreCacheCore.FetchNonLocalScore Error: {0}", ex);
				}
				return num;
			}
		}

		private static SPHealthScoreCacheCore s_healthScoreCacheCore;

		private static Timer s_initCoreTimer = new Timer(InitCore, null, 0, -1);

		private TimeSpan m_timeToLive;

		private static bool UseFarmHealthScore
		{
			get
			{
				bool result = false;
				SPFarm local = SPFarm.Local;
				if (local != null && local.Properties.ContainsKey("FarmHealthScoreEnabled") && local.Properties["FarmHealthScoreEnabled"].GetType() == typeof(bool))
				{
					result = (bool)local.Properties["FarmHealthScoreEnabled"];
				}
				return result;
			}
		}

		private SPHealthScoreCacheCore HealthScoreCacheCore
		{
			get
			{
				if (!UseFarmHealthScore)
				{
					return null;
				}
				return s_healthScoreCacheCore;
			}
		}

		internal SPHealthScoreCache(TimeSpan timeToLive)
		{
			m_timeToLive = timeToLive;
		}

		private static void InitCore(object state)
		{
			try
			{
				if (!UseFarmHealthScore)
				{
					ULS.SendTraceTag(7458964u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPHealthScoreCache is not enabled.");
				}
				else if (s_healthScoreCacheCore == null)
				{
					ULS.SendTraceTag(6907939u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPHealthScoreCache.InitCore Start");
					SPHealthScoreCacheCore sPHealthScoreCacheCore = new SPHealthScoreCacheCore();
					s_healthScoreCacheCore = sPHealthScoreCacheCore;
					ULS.SendTraceTag(6907968u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPHealthScoreCache.InitCore End");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6907969u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "SPHealthScoreCache.InitCore Error: {0}", ex);
				s_initCoreTimer.Change(60000, -1);
			}
		}

		internal void PostLocalScore(int value)
		{
			HealthScoreCacheCore?.PostLocalScore(value, m_timeToLive);
		}

		internal int FetchNonLocalScore()
		{
			int result = 0;
			SPHealthScoreCacheCore healthScoreCacheCore = HealthScoreCacheCore;
			if (healthScoreCacheCore != null)
			{
				result = healthScoreCacheCore.FetchNonLocalScore();
			}
			return result;
		}
	}

	private const string ThrottlePageHeader = "<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\"><head><meta name=\"GENERATOR\" content=\"Microsoft SharePoint\"/><meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\" /><meta http-equiv=\"Expires\" content=\"0\" /><meta name=\"ROBOTS\" content=\"NOHTMLINDEX\"/><style type=\"text/css\">\r\n                body {\r\n                color:#676767;\r\n                font-family:Verdana,Arial,sans-serif;\r\n                font-size:8pt;\r\n                }\r\n\r\n                body #s4-simple-card-content{\r\n                margin:0px 30px 30px 30px;\r\n                word-wrap:break-word;\r\n                max-width:100%;\r\n                }\r\n\r\n                body #s4-simple-card{\r\n                width:575px;\r\n                margin:100px auto 0px auto;\r\n                background-color:#fafcff;\r\n                border-top:1px solid #e3e8ee;\r\n                border-left:1px solid #d9dde3;\r\n                border-bottom:2px solid #bec2c7;\r\n                border-right:2px solid #d9dde3;\r\n                filter:progid:DXImageTransform.Microsoft.Shadow(color:#edf3f9,strength:5,direction:135);-ms-filter:\"progid:DXImageTransform.Microsoft.Shadow(color:#edf3f9,strength:5,direction:135)\";-moz-box-shadow:#edf3f9 0px 0px 5px 0px;-webkit-box-shadow:0px 0px 5px #edf3f9;box-shadow:0px 0px 5px #edf3f9;\r\n                }\r\n \r\n                body #s4-simple-card-top{\r\n                    height:10px;\r\n                    text-align:right;\r\n                    padding:10px 10px 0px 10px;\r\n                }\r\n                \r\n                div.s4-simple-iconcont{\r\n                    float:left;\r\n                    width:40px;\r\n                    text-align:center;\r\n                    vertical-align:top;\r\n                }\r\n                body #s4-simple-error-content{\r\n                        min-height:100px;\r\n                        margin-bottom:30px;\r\n                }\r\n                body #s4-simple-content{\r\n                    margin-left:70px;\r\n                }\r\n\r\n                body #s4-simple-card h1{\r\n                    font-size:1.7em;\r\n                    font-weight:normal;\r\n                    margin-bottom:25px;\r\n                    padding-top:3px;\r\n                    color:#666;\r\n                }\r\n             </style></head>";

	private const string ThrottlePageOutput = "<body><div id=\"s4-simple-card\"><div id=\"s4-simple-card-top\"></div><div id=\"s4-simple-card-content\"><div class=\"s4-simple-iconcont\"><img src=\"/_layouts/images/errorIcon.png\" /></div><div id=\"s4-simple-content\"><h1><span id=\"errorPageTitleSpan\" tabindex=\"0\">{0}</span></h1><div id=\"s4-simple-error-content\"><span id=\"ctl00_PlaceHolderMain_LabelMessage\">{1}</span><p><span id=\"ctl00_PlaceHolderMain_RequestGuidText\">{2}:{3}</span></p><p><span id=\"ctl00_PlaceHolderMain_DateTimeText\">{4} {5}</span></p></div></div></div></body></html>";

	private static Dictionary<Guid, SPPerformanceInspector> m_CachedInpsectors = new Dictionary<Guid, SPPerformanceInspector>();

	private SPSystemPerformanceMonitorCollection m_ExcessiveMonitors = new SPSystemPerformanceMonitorCollection();

	private Thread m_Thread;

	private int m_SleepInterval = 5000;

	private DateTime m_LastInspectTime = DateTime.MinValue;

	private SPWebApplication m_WebApplication;

	private bool m_InDevelperDebug;

	private bool m_InspectFromOtherProcess;

	private SPRequestThrottleLevel m_ThrottleLevel;

	private DateTime m_ThrottlingStartTime = DateTime.MinValue;

	private Dictionary<string, Queue<double>> m_HistoryCounterValues = new Dictionary<string, Queue<double>>();

	private Dictionary<SPSystemPerformanceCounterMonitor, double> m_CounterHealthScore = new Dictionary<SPSystemPerformanceCounterMonitor, double>();

	private int m_HealthScore;

	private bool m_PerformThrottle;

	private StringBuilder m_ExcessiveCountersString = new StringBuilder();

	private bool m_LoadHealthScoreFromRegKey;

	private int m_RegKeyHealthScore;

	private SPHealthScoreCache m_HealthScoreCache;

	private static readonly Guid SPRetryAfterKillSwitch = new Guid("80b4c7a8-5529-429d-8673-642103a315ec");

	private int DebugThrottleLevel
	{
		get
		{
			int result = -1;
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0\\WSS");
				if (registryKey != null)
				{
					result = 0;
					object value = registryKey.GetValue("AlwaysThrottle");
					if (value != null)
					{
						int num = (int)value;
						if (num > 0)
						{
							result = num;
						}
					}
				}
			}
			catch
			{
			}
			return result;
		}
	}

	internal bool ShowDebugPage => m_InDevelperDebug;

	internal bool InspectFromOtherProcess
	{
		get
		{
			return m_InspectFromOtherProcess;
		}
		set
		{
			m_InspectFromOtherProcess = value;
		}
	}

	public SPHttpThrottleSettings HttpThrottleSettings
	{
		get
		{
			SPHttpThrottleSettings result = null;
			if (m_WebApplication != null)
			{
				result = m_WebApplication.GetChild<SPHttpThrottleSettings>();
			}
			return result;
		}
	}

	public int Interval
	{
		get
		{
			SPHttpThrottleSettings httpThrottleSettings = HttpThrottleSettings;
			return httpThrottleSettings.RefreshInterval;
		}
	}

	public DateTime LastInspectTime => m_LastInspectTime;

	public int HealthScore
	{
		get
		{
			if (m_LoadHealthScoreFromRegKey)
			{
				return m_RegKeyHealthScore;
			}
			return Math.Max(m_HealthScore, HealthScoreMinimumOverride);
		}
	}

	private int HealthScoreMinimumOverride
	{
		get
		{
			int num = 0;
			SPServer local = SPServer.Local;
			if (local != null && local.Properties.ContainsKey("HealthScoreMinimumOverride") && local.Properties["HealthScoreMinimumOverride"].GetType() == typeof(int) && (int)local.Properties["HealthScoreMinimumOverride"] >= 0 && (int)local.Properties["HealthScoreMinimumOverride"] <= 10)
			{
				num = Math.Max(num, (int)local.Properties["HealthScoreMinimumOverride"]);
			}
			SPFarm local2 = SPFarm.Local;
			if (local2 != null && local2.Properties.ContainsKey("HealthScoreMinimumOverride") && local2.Properties["HealthScoreMinimumOverride"].GetType() == typeof(int) && (int)local2.Properties["HealthScoreMinimumOverride"] >= 0 && (int)local2.Properties["HealthScoreMinimumOverride"] <= 10)
			{
				num = Math.Max(num, (int)local2.Properties["HealthScoreMinimumOverride"]);
			}
			return num;
		}
	}

	public SPSystemPerformanceMonitorCollection ExcessiveMonitors => m_ExcessiveMonitors;

	private static bool ThrottledServerProfilingEnabled => SPMemoryInspector.GetServerProperty("EnableThrottledServerProfiling", defaultValue: false);

	private static bool ThrottledServerRecyclingEnabled => SPMemoryInspector.GetServerProperty("EnableThrottledServerRecycling", defaultValue: false);

	public SPRequestThrottleLevel CurrentServerThrottleLevel => m_ThrottleLevel;

	private SPPerformanceInspector(SPWebApplication application)
	{
		if (!(application != null) || (!SPSecurity.CurrentProcessIsWebServer() && !SPSecurity.CurrentProcessIsTimerService()))
		{
			return;
		}
		m_WebApplication = application;
		SPHttpThrottleSettings child = application.GetChild<SPHttpThrottleSettings>();
		if (child == null)
		{
			ULS.SendTraceTag(892744553u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "Fail to load the SPHttpThrottleSettings instance for web application {0}", application.Name);
			return;
		}
		if (SPSecurity.CurrentProcessIsWebServer() && (!SPGlobal.IsSPO || string.Equals(SPUtility.GetApplicationPoolName(), "SharePoint Content Services", StringComparison.OrdinalIgnoreCase)))
		{
			m_HealthScoreCache = new SPHealthScoreCache(TimeSpan.FromMilliseconds(Math.Max(30000, child.NumberOfSamples * child.RefreshInterval / 2)));
		}
		m_Thread = new Thread(InspectServerStatus);
		m_Thread.Name = "SPPerformanceInspector";
		m_Thread.IsBackground = true;
		m_Thread.Start();
		if (SPSecurity.CurrentProcessIsWebServer())
		{
			SetDebugThrottlePage();
			SetupRegKeyHealthScore();
		}
	}

	private void SetDebugThrottlePage()
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0\\WSS");
		if (registryKey == null)
		{
			return;
		}
		try
		{
			object value = registryKey.GetValue("DebugThrottle");
			if (value != null)
			{
				int num = (int)value;
				if (num > 0)
				{
					m_InDevelperDebug = true;
				}
			}
		}
		catch
		{
		}
	}

	private void SetupRegKeyHealthScore()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0\\WSS");
			if (registryKey == null)
			{
				return;
			}
			object value = registryKey.GetValue("ServerHealthScore");
			if (value != null)
			{
				int num = (int)value;
				if (num >= 0)
				{
					m_RegKeyHealthScore = num;
					m_LoadHealthScoreFromRegKey = true;
					ULS.SendTraceTag(1701720162u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "Health score {0} is loading for registry. This should only be used for test purpose", m_RegKeyHealthScore);
				}
			}
		}
		catch
		{
		}
	}

	public static SPPerformanceInspector GetInspector(SPWebApplication application)
	{
		if (application == null)
		{
			throw new ArgumentNullException();
		}
		if (!m_CachedInpsectors.ContainsKey(application.Id))
		{
			m_CachedInpsectors[application.Id] = new SPPerformanceInspector(application);
		}
		return m_CachedInpsectors[application.Id];
	}

	private void InspectServerStatus()
	{
		while (true)
		{
			using (new SPTaskUsageMonitoredScope(null, "SPServer Status Inspector Scope"))
			{
				try
				{
					m_LastInspectTime = DateTime.Now;
					bool inIISWorkerProcess = SPSecurity.ProcessName.StartsWith("w3wp", StringComparison.OrdinalIgnoreCase);
					SPHttpThrottleSettings httpThrottleSettings = HttpThrottleSettings;
					if (httpThrottleSettings == null)
					{
						ULS.SendTraceTag(892744556u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "No monitors are set");
						break;
					}
					CheckIfThrottleSettingHasChanged(httpThrottleSettings);
					m_SleepInterval = httpThrottleSettings.RefreshInterval;
					m_ExcessiveCountersString.Remove(0, m_ExcessiveCountersString.Length);
					m_ExcessiveMonitors.Clear();
					ULS.SendTraceTag(892744555u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "The performance monitors are inspected");
					using (new SPMonitoredScope("Performance Inspect Scope"))
					{
						SPSystemPerformanceMonitorCollection sPSystemPerformanceMonitorCollection = null;
						sPSystemPerformanceMonitorCollection = ((!InspectFromOtherProcess) ? httpThrottleSettings.GenerateMonitors() : httpThrottleSettings.GenerateMonitors(m_WebApplication));
						UpdateCounterValues(sPSystemPerformanceMonitorCollection);
						UpdateCurrentStatus(inIISWorkerProcess, sPSystemPerformanceMonitorCollection, httpThrottleSettings);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1718301044u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "The performance monitors inspection has error {0}", ex.Message);
				}
			}
			Thread.Sleep(m_SleepInterval);
		}
	}

	private void UpdateCounterValues(SPSystemPerformanceMonitorCollection serviceMonitors)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Inspect performance counters for web application {0}", new object[1] { m_WebApplication.Name }));
		foreach (SPSystemPerformanceMonitor serviceMonitor in serviceMonitors)
		{
			if (serviceMonitor is SPSystemPerformanceCounterMonitor sPSystemPerformanceCounterMonitor)
			{
				if (!m_HistoryCounterValues.ContainsKey(sPSystemPerformanceCounterMonitor.Name))
				{
					Queue<double> value = new Queue<double>();
					m_HistoryCounterValues[sPSystemPerformanceCounterMonitor.Name] = value;
				}
				double item = Convert.ToDouble(sPSystemPerformanceCounterMonitor.Value, CultureInfo.InvariantCulture);
				if (!string.IsNullOrEmpty(sPSystemPerformanceCounterMonitor.CounterError))
				{
					item = double.NaN;
				}
				m_HistoryCounterValues[sPSystemPerformanceCounterMonitor.Name].Enqueue(item);
				stringBuilder.Append(Environment.NewLine);
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "The performance counter {0}", new object[1] { serviceMonitor.ToString() }));
			}
		}
		ULS.SendTraceTag(892744558u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.VerboseEx, stringBuilder.ToString());
	}

	private void UpdateCurrentStatus(bool inIISWorkerProcess, SPSystemPerformanceMonitorCollection serviceMonitors, SPHttpThrottleSettings settings)
	{
		UpdateHealthScore(serviceMonitors, settings);
		SPRequestThrottleLevel throttleLevel = m_ThrottleLevel;
		if (m_HealthScore < 10)
		{
			m_ThrottleLevel = SPRequestThrottleLevel.Normal;
			if (throttleLevel > SPRequestThrottleLevel.Normal && inIISWorkerProcess)
			{
				SendThrottleStopEvent(m_WebApplication.Name, SPRequestsProfiler.Local.NumOfThrottledRequestsInCurrentPeriod, isTurnOffByAdmin: false);
			}
		}
		else
		{
			switch (throttleLevel)
			{
			case SPRequestThrottleLevel.Normal:
				m_ThrottleLevel = SPRequestThrottleLevel.FirstStage;
				m_ThrottlingStartTime = DateTime.Now;
				if (inIISWorkerProcess)
				{
					SendThrottleStartEvent(m_WebApplication.Name, m_ExcessiveCountersString.ToString());
				}
				break;
			case SPRequestThrottleLevel.FirstStage:
				if ((DateTime.Now - m_ThrottlingStartTime).Minutes >= 1)
				{
					m_ThrottleLevel = SPRequestThrottleLevel.SecondStage;
					ULS.SendTraceTag(1701339696u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "Server has been in throttling over one minute. Entering the second stage to throttling more requests");
					if (inIISWorkerProcess)
					{
						SendThrottleSecondStageEvent(m_WebApplication.Name, m_ExcessiveCountersString.ToString());
					}
					PerformThrottledServerProfiling();
				}
				break;
			}
		}
		if (inIISWorkerProcess)
		{
			ULS.SendTraceTag(1667840108u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "The current health score for web application {0} is {1}", m_WebApplication.Name, m_HealthScore);
		}
		else
		{
			ULS.SendTraceTag(5006791u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "The current health score for process {0}:{1} is {2}", SPSecurity.ProcessName, SPSecurity.ProcessId, m_HealthScore);
		}
		SPGCHelper.Local.CheckAndRunGCIfRequired(this);
	}

	private void PerformThrottledServerProfiling()
	{
		ULS.SendExceptionTag(1673095u, ULSCat.msoulscat_WSS_Throttle, new ServerTooBusyException(), "Throttled server has entered second stage throttling");
		try
		{
			if (ThrottledServerProfilingEnabled)
			{
				using (new SPMonitoredScope("Throttled Server Profiling Inspection Scope"))
				{
					PerformThrottledServerInspection();
				}
			}
			if (ThrottledServerRecyclingEnabled)
			{
				PerformThrottledServerRecycle();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1393548u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Throttled Server Profiling Inspector encountered error: {0}", ex);
		}
	}

	private static void PerformThrottledServerInspection()
	{
		string text = Environment.ExpandEnvironmentVariables(SPMemoryInspector.GetServerProperty("ThrottledServerInspectionProcessExe", "%SystemDrive%\\ProcDump\\procdump.exe"));
		if (!File.Exists(text))
		{
			ULS.SendTraceTag(1393549u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Can not find Throttled Server Inspection exe: {0}", text);
			return;
		}
		string text2 = (string)Registry.GetValue("HKEY_LOCAL_MACHINE\\Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", "LogDir", null);
		string text3 = (string.IsNullOrEmpty(text2) ? text2 : Environment.ExpandEnvironmentVariables(text2));
		if (string.IsNullOrEmpty(text3) || !Directory.Exists(text3))
		{
			ULS.SendTraceTag(1393550u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SharePoint Logging Directory unavailable, skipping process inspection export");
			return;
		}
		string text4 = SPSecurity.ProcessName.ToUpperInvariant();
		int processId = SPSecurity.ProcessId;
		if (SPSecurity.CurrentProcessIsWebServer())
		{
			text4 = text4 + "-" + SPUtility.GetApplicationPoolName();
		}
		string path = "Throttled_" + text4 + "_" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + "_PID-0x" + processId.ToString("X4", CultureInfo.InvariantCulture);
		string text5 = Path.Combine(text3, path);
		ULS.SendTraceTag(1393551u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Beginning process inspection export...");
		int serverProperty = SPMemoryInspector.GetServerProperty("ThrottledServerInspectionProcessWaitMilliseconds", 900000);
		ProcessStartInfo processStartInfo = new ProcessStartInfo(text);
		processStartInfo.UseShellExecute = false;
		string serverProperty2 = SPMemoryInspector.GetServerProperty("ThrottledServerInspectionProcessArgs", "-accepteula {0} \"{1}\"");
		processStartInfo.Arguments = string.Format(CultureInfo.InvariantCulture, serverProperty2, new object[2] { processId, text5 });
		Process process = Process.Start(processStartInfo);
		process.WaitForExit(serverProperty);
		if (!process.HasExited)
		{
			ULS.SendTraceTag(1393552u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Process inspection export process did not finish. Aborting.");
			process.Kill();
		}
		else
		{
			ULS.SendTraceTag(1393553u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Process inspection exported to '{0}'", text5);
		}
	}

	private static void PerformThrottledServerRecycle()
	{
		if (SPSecurity.CurrentProcessIsWebServer())
		{
			string applicationPoolName = SPUtility.GetApplicationPoolName();
			ULS.SendTraceTag(1393555u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Recycling current throttled server process app pool '{0}'...", applicationPoolName);
			Environment.Exit(-1);
		}
	}

	private void CheckIfThrottleSettingHasChanged(SPHttpThrottleSettings settings)
	{
		bool flag = settings.PerformThrottle;
		if (SPWebServiceInstance.LocalContent != null && SPWebServiceInstance.LocalContent.DisableLocalHttpThrottling)
		{
			flag = false;
		}
		if (m_PerformThrottle != flag && SPSecurity.CurrentProcessIsWebServer())
		{
			ULS.SendTraceTag(892744557u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "Administrator has set Http Throttling to {0}", flag);
			if (m_ThrottleLevel > SPRequestThrottleLevel.Normal)
			{
				if (settings.PerformThrottle)
				{
					m_PerformThrottle = flag;
					SendThrottleStartEvent(m_WebApplication.Name, m_ExcessiveCountersString.ToString());
				}
				else
				{
					SendThrottleStopEvent(m_WebApplication.Name, SPRequestsProfiler.Local.NumOfThrottledRequestsInCurrentPeriod, isTurnOffByAdmin: true);
				}
			}
		}
		m_PerformThrottle = flag;
	}

	private void SendThrottleStartEvent(string webApplication, string excessiveCounters)
	{
		if (m_PerformThrottle)
		{
			ULSEvent.eventWSS_ThrottlingStart.Send(webApplication, excessiveCounters);
		}
		else if (m_InDevelperDebug)
		{
			ULS.SendTraceTag(1667840107u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "Throttling would be started on {0} if throttling was turned on.", m_WebApplication.Name);
		}
	}

	private void SendThrottleSecondStageEvent(string webApplication, string excessiveCounters)
	{
		if (m_PerformThrottle)
		{
			ULSEvent.eventWSS_ThrottlingSecondStage.Send(webApplication, excessiveCounters);
		}
		else if (m_InDevelperDebug)
		{
			ULS.SendTraceTag(1673096u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "Throttling second stage would be started on {0} if throttling was turned on.", m_WebApplication.Name);
		}
	}

	private void SendThrottleStopEvent(string webApplication, int numOfThrottledRequests, bool isTurnOffByAdmin)
	{
		if (m_PerformThrottle)
		{
			if (isTurnOffByAdmin)
			{
				ULSEvent.eventWSS_ThrottlingStop.Send(webApplication, SPResource.GetString("ThrottlingIsOffByAdmin"), numOfThrottledRequests.ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				ULSEvent.eventWSS_ThrottlingStop.Send(webApplication, SPResource.GetString("ThrottlingIsOffNoLoad"), numOfThrottledRequests.ToString(CultureInfo.InvariantCulture));
			}
			SPRequestsProfiler.Local.ResetCumulativeRejectRequestsInCurrentPeriod();
		}
		else if (m_InDevelperDebug)
		{
			ULS.SendTraceTag(1667840106u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "Throttling would be stopped if it was turned on.");
		}
	}

	private void UpdateHealthScore(SPSystemPerformanceMonitorCollection serviceMonitors, SPHttpThrottleSettings settings)
	{
		bool flag = !SPKillSwitch.IsActivated(SPRetryAfterKillSwitch, "03/23/2018", "Exponential RetryAfter Backoff");
		int num = 0;
		if (flag)
		{
			num = m_HealthScore;
		}
		int numberOfSamples = settings.NumberOfSamples;
		int num2 = 0;
		foreach (SPSystemPerformanceMonitor serviceMonitor in serviceMonitors)
		{
			if (serviceMonitor is SPSystemPerformanceCounterMonitor sPSystemPerformanceCounterMonitor && m_HistoryCounterValues.ContainsKey(sPSystemPerformanceCounterMonitor.Name))
			{
				double emaValue;
				int num3 = UpdateHealthScoreForValues(sPSystemPerformanceCounterMonitor, m_HistoryCounterValues[sPSystemPerformanceCounterMonitor.Name], numberOfSamples, out emaValue);
				if (num3 == 10)
				{
					m_ExcessiveMonitors.Add(sPSystemPerformanceCounterMonitor);
					m_ExcessiveCountersString.Append(string.Format(CultureInfo.InvariantCulture, "{0} {1:F2}", new object[2] { sPSystemPerformanceCounterMonitor.Name, emaValue }));
					m_ExcessiveCountersString.Append(" ");
				}
				if (num2 < num3)
				{
					num2 = num3;
				}
				m_CounterHealthScore[sPSystemPerformanceCounterMonitor] = num3;
				m_HealthScore = num2;
			}
		}
		if (m_HealthScoreCache != null)
		{
			m_HealthScoreCache.PostLocalScore(m_HealthScore);
			m_HealthScore = Math.Max(m_HealthScore, m_HealthScoreCache.FetchNonLocalScore());
		}
		if (!flag)
		{
			return;
		}
		try
		{
			if (m_HealthScore != num)
			{
				SPRetryAfterArray.ResetRetryAfterArray(m_HealthScore);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36811679u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPServerPerformanceInspector:UpdateHealthScore Cannot Reset RetryAfterArray : HealthScore : {0} {1}", m_HealthScore, ex.Message);
		}
	}

	internal int UpdateHealthScoreForValues(SPSystemPerformanceCounterMonitor monitor, Queue<double> counterValues, int desiredQueueLength, out double emaValue)
	{
		int result = 0;
		emaValue = 0.0;
		if (counterValues.Count >= desiredQueueLength)
		{
			while (counterValues.Count > desiredQueueLength)
			{
				counterValues.Dequeue();
			}
			SPHealthScoreCalculator healthScoreCalculator = monitor.HealthScoreCalculator;
			emaValue = GetEMAValue(counterValues);
			if (healthScoreCalculator != null)
			{
				result = healthScoreCalculator.CalculateScore(emaValue);
			}
		}
		return result;
	}

	internal static double GetEMAValue(Queue<double> queue)
	{
		double num = 2.0 / (double)(queue.Count + 1);
		double num2 = 1.0 - num;
		double num3 = queue.Peek();
		foreach (double item in queue)
		{
			double num4 = item;
			if (double.IsNaN(num4))
			{
				if (!double.IsNaN(num3))
				{
					num3 = num * num3 + num2 * num3;
				}
			}
			else
			{
				num3 = ((!double.IsNaN(num3)) ? (num * num4 + num2 * num3) : num4);
			}
		}
		return num3;
	}

	public bool IsInThrottling()
	{
		if (m_PerformThrottle)
		{
			return CurrentServerThrottleLevel > SPRequestThrottleLevel.Normal;
		}
		return false;
	}

	internal bool ShouldThrottleRequest(HttpRequest request)
	{
		SPRequestThrottleLevel throttleLevel = GetThrottleLevel(request);
		return CurrentServerThrottleLevel >= throttleLevel;
	}

	internal SPRequestThrottleLevel GetThrottleLevel(HttpRequest request)
	{
		SPHttpThrottleSettings httpThrottleSettings = HttpThrottleSettings;
		if (httpThrottleSettings == null)
		{
			return SPRequestThrottleLevel.FirstStage;
		}
		SPRequestThrottleLevel sPRequestThrottleLevel = SPRequestThrottleLevel.NotSet;
		foreach (SPRequestThrottleClassifier throttleClassifier in httpThrottleSettings.ThrottleClassifiers)
		{
			if (throttleClassifier.ThrottleLevel < sPRequestThrottleLevel && throttleClassifier.Match(request))
			{
				sPRequestThrottleLevel = throttleClassifier.ThrottleLevel;
			}
		}
		if (sPRequestThrottleLevel == SPRequestThrottleLevel.NotSet)
		{
			sPRequestThrottleLevel = httpThrottleSettings.UnclassifiedRequestThrottleLevel;
		}
		return sPRequestThrottleLevel;
	}

	internal string GetBusyInfo()
	{
		if (m_ExcessiveMonitors.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Server is busy because:\n");
		stringBuilder.Append(m_ExcessiveMonitors.ToString());
		return stringBuilder.ToString();
	}

	internal static string CreateServerBusyPage(Guid guid)
	{
		return "<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\"><head><meta name=\"GENERATOR\" content=\"Microsoft SharePoint\"/><meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\" /><meta http-equiv=\"Expires\" content=\"0\" /><meta name=\"ROBOTS\" content=\"NOHTMLINDEX\"/><style type=\"text/css\">\r\n                body {\r\n                color:#676767;\r\n                font-family:Verdana,Arial,sans-serif;\r\n                font-size:8pt;\r\n                }\r\n\r\n                body #s4-simple-card-content{\r\n                margin:0px 30px 30px 30px;\r\n                word-wrap:break-word;\r\n                max-width:100%;\r\n                }\r\n\r\n                body #s4-simple-card{\r\n                width:575px;\r\n                margin:100px auto 0px auto;\r\n                background-color:#fafcff;\r\n                border-top:1px solid #e3e8ee;\r\n                border-left:1px solid #d9dde3;\r\n                border-bottom:2px solid #bec2c7;\r\n                border-right:2px solid #d9dde3;\r\n                filter:progid:DXImageTransform.Microsoft.Shadow(color:#edf3f9,strength:5,direction:135);-ms-filter:\"progid:DXImageTransform.Microsoft.Shadow(color:#edf3f9,strength:5,direction:135)\";-moz-box-shadow:#edf3f9 0px 0px 5px 0px;-webkit-box-shadow:0px 0px 5px #edf3f9;box-shadow:0px 0px 5px #edf3f9;\r\n                }\r\n \r\n                body #s4-simple-card-top{\r\n                    height:10px;\r\n                    text-align:right;\r\n                    padding:10px 10px 0px 10px;\r\n                }\r\n                \r\n                div.s4-simple-iconcont{\r\n                    float:left;\r\n                    width:40px;\r\n                    text-align:center;\r\n                    vertical-align:top;\r\n                }\r\n                body #s4-simple-error-content{\r\n                        min-height:100px;\r\n                        margin-bottom:30px;\r\n                }\r\n                body #s4-simple-content{\r\n                    margin-left:70px;\r\n                }\r\n\r\n                body #s4-simple-card h1{\r\n                    font-size:1.7em;\r\n                    font-weight:normal;\r\n                    margin-bottom:25px;\r\n                    padding-top:3px;\r\n                    color:#666;\r\n                }\r\n             </style></head>" + string.Format(SPGlobal.ServerCulture, "<body><div id=\"s4-simple-card\"><div id=\"s4-simple-card-top\"></div><div id=\"s4-simple-card-content\"><div class=\"s4-simple-iconcont\"><img src=\"/_layouts/images/errorIcon.png\" /></div><div id=\"s4-simple-content\"><h1><span id=\"errorPageTitleSpan\" tabindex=\"0\">{0}</span></h1><div id=\"s4-simple-error-content\"><span id=\"ctl00_PlaceHolderMain_LabelMessage\">{1}</span><p><span id=\"ctl00_PlaceHolderMain_RequestGuidText\">{2}:{3}</span></p><p><span id=\"ctl00_PlaceHolderMain_DateTimeText\">{4} {5}</span></p></div></div></div></body></html>", SPHttpUtility.EcmaScriptStringLiteralEncode((string)HttpContext.GetGlobalResourceObject("wss", "error_pagetitle", SPGlobal.ServerCulture)), SPResource.GetString("HttpServerIsBusyMessage"), SPResource.GetString("ErrorPageRequestGuid"), guid.ToString(), SPResource.GetString("ErrorPageDateTime"), DateTime.Now.ToString(SPGlobal.ServerCulture));
	}

	internal string CreateDebugPage()
	{
		_ = SPServerPerformanceInspector.Local;
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append("<html><body>");
		stringBuilder.Append("<table border=\"1\">");
		stringBuilder.AppendFormat("<tr><th colspan=\"4\"><font color=\"blue\">{0}</font></th></tr>", SPEncode.HtmlEncode("Inspector status"));
		stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\">{1}</th></tr>", SPEncode.HtmlEncode("Perform Throttle"), SPEncode.HtmlEncode(HttpThrottleSettings.PerformThrottle.ToString(CultureInfo.InvariantCulture)));
		if (SPWebServiceInstance.LocalContent != null)
		{
			stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\">{1}</th></tr>", SPEncode.HtmlEncode("Disable Throttle Local"), SPEncode.HtmlEncode(SPWebServiceInstance.LocalContent.DisableLocalHttpThrottling.ToString(CultureInfo.InvariantCulture)));
		}
		stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\">{1}</th></tr>", SPEncode.HtmlEncode("Number of Performance Monitors"), SPEncode.HtmlEncode(HttpThrottleSettings.GenerateMonitors().Count.ToString(CultureInfo.InvariantCulture)));
		stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\">{1}</th></tr>", SPEncode.HtmlEncode("Last Inspect Time"), SPEncode.HtmlEncode(LastInspectTime.ToLongDateString() + " " + LastInspectTime.ToLongTimeString()));
		stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\">{1}</th></tr>", SPEncode.HtmlEncode("Refresh interval"), SPEncode.HtmlEncode(Interval.ToString(CultureInfo.InvariantCulture)));
		string arg = "black";
		if (m_ThrottleLevel == SPRequestThrottleLevel.FirstStage)
		{
			arg = "yellow";
		}
		else if (m_ThrottleLevel == SPRequestThrottleLevel.SecondStage)
		{
			arg = "red";
		}
		stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\"><font color=\"{1}\"'>{2}<font></th></tr>", SPEncode.HtmlEncode("CurrentStatus"), arg, SPEncode.HtmlEncode(Enum.Format(typeof(SPRequestThrottleLevel), CurrentServerThrottleLevel, "G")));
		stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\"><font color=\"{1}\"'>{2}<font></th></tr>", SPEncode.HtmlEncode("HealthScore"), "black", SPEncode.HtmlEncode(m_HealthScore.ToString(CultureInfo.InvariantCulture)));
		stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\"><font color=\"{1}\"'>{2}<font></th></tr>", SPEncode.HtmlEncode("Version"), "black", SPEncode.HtmlEncode(HttpThrottleSettings.Version.ToString(CultureInfo.InvariantCulture)));
		stringBuilder.Append("</table>");
		stringBuilder.Append("<br>");
		stringBuilder.Append(CreatePerfMonitorTable());
		stringBuilder.Append("<br>");
		stringBuilder.Append(CreatedHistoryHealthScoreTable());
		stringBuilder.Append("<br>");
		stringBuilder.Append(CreateThrottleClassifiersTable());
		stringBuilder.Append("</body></html>");
		return stringBuilder.ToString();
	}

	private string CreatePerfMonitorTable()
	{
		SPSystemPerformanceMonitorCollection sPSystemPerformanceMonitorCollection = HttpThrottleSettings.GenerateMonitors();
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append("<table border=\"1\">");
		stringBuilder.AppendFormat("<tr><th colspan=\"8\"><font color=\"blue\">{0}</font></th></tr>", SPEncode.HtmlEncode("Performance Monitors"));
		stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode("Name"));
		stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode("Value"));
		stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode("Value mapped Health Score"));
		stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode("Health Score Calculator Data"));
		stringBuilder.Append("</tr>");
		foreach (SPSystemPerformanceMonitor item in sPSystemPerformanceMonitorCollection)
		{
			stringBuilder.Append("<tr>");
			stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", item.Name);
			if (item is SPSystemPerformanceCounterMonitor)
			{
				SPSystemPerformanceCounterMonitor sPSystemPerformanceCounterMonitor = item as SPSystemPerformanceCounterMonitor;
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<th colspan=\"2\"><font color=\"{0}\"'>{1}<font></th>", new object[2]
				{
					(sPSystemPerformanceCounterMonitor.HealthScoreCalculator == null) ? "black" : ((sPSystemPerformanceCounterMonitor.HealthScoreCalculator.CalculateScore(Convert.ToDouble(sPSystemPerformanceCounterMonitor.LastValue, CultureInfo.InvariantCulture)) == 10) ? "red" : "black"),
					Convert.ToDouble(sPSystemPerformanceCounterMonitor.LastValue, CultureInfo.InvariantCulture).ToString("F3", CultureInfo.InvariantCulture)
				});
				stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", sPSystemPerformanceCounterMonitor.HealthScore.ToString(CultureInfo.InvariantCulture));
				stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", (sPSystemPerformanceCounterMonitor.HealthScoreCalculator == null) ? string.Empty : sPSystemPerformanceCounterMonitor.HealthScoreCalculator.ToString());
			}
			stringBuilder.Append("</tr>");
		}
		stringBuilder.Append("</table>");
		return stringBuilder.ToString();
	}

	private string CreateThrottleClassifiersTable()
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append("<table border=\"1\">");
		stringBuilder.AppendFormat("<tr><th colspan=\"10\"><font color=\"blue\">{0}</font></th></tr>", SPEncode.HtmlEncode("Throttle Classifiers"));
		stringBuilder.AppendFormat("<tr> <th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode("Type"));
		stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode("Throttle Level"));
		stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode("User Agent"));
		stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode("Http Method"));
		stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode("Match Flag"));
		stringBuilder.Append("</tr>");
		foreach (SPRequestThrottleClassifier throttleClassifier in HttpThrottleSettings.ThrottleClassifiers)
		{
			stringBuilder.Append("<tr>");
			stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(throttleClassifier.GetType().Name));
			stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(throttleClassifier.ThrottleLevel.ToString()));
			if (throttleClassifier is SPHttpUserAgentAndMethodClassifier)
			{
				SPHttpUserAgentAndMethodClassifier sPHttpUserAgentAndMethodClassifier = throttleClassifier as SPHttpUserAgentAndMethodClassifier;
				stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(string.IsNullOrEmpty(sPHttpUserAgentAndMethodClassifier.UserAgent) ? "N/A" : sPHttpUserAgentAndMethodClassifier.UserAgent));
				stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(string.IsNullOrEmpty(sPHttpUserAgentAndMethodClassifier.HttpMethod) ? "N/A" : sPHttpUserAgentAndMethodClassifier.HttpMethod));
				stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(sPHttpUserAgentAndMethodClassifier.MatchSetting.ToString()));
			}
			else if (throttleClassifier is SPHttpHeaderThrottleClassifier)
			{
				SPHttpHeaderThrottleClassifier sPHttpHeaderThrottleClassifier = throttleClassifier as SPHttpHeaderThrottleClassifier;
				stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(string.IsNullOrEmpty(sPHttpHeaderThrottleClassifier.Header) ? "N/A" : sPHttpHeaderThrottleClassifier.Header));
				stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(string.IsNullOrEmpty(sPHttpHeaderThrottleClassifier.Value) ? "N/A" : sPHttpHeaderThrottleClassifier.Value));
			}
			else if (throttleClassifier is SPHttpFileExtensionThrottleClassifier)
			{
				SPHttpFileExtensionThrottleClassifier sPHttpFileExtensionThrottleClassifier = throttleClassifier as SPHttpFileExtensionThrottleClassifier;
				stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(string.IsNullOrEmpty(sPHttpFileExtensionThrottleClassifier.Extension) ? "N/A" : sPHttpFileExtensionThrottleClassifier.Extension));
			}
			stringBuilder.Append("</tr>");
		}
		stringBuilder.Append("</table>");
		return stringBuilder.ToString();
	}

	private string CreatedHistoryHealthScoreTable()
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append("<table border=\"1\">");
		stringBuilder.AppendFormat("<tr><th colspan=\"20\"><font color=\"blue\">{0}</font></th></tr>", SPEncode.HtmlEncode("Current Counter Health Scores"));
		foreach (KeyValuePair<SPSystemPerformanceCounterMonitor, double> item in m_CounterHealthScore)
		{
			stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th>", item.Key.Name);
			stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th></tr>", item.Value);
		}
		stringBuilder.Append("</table><br>");
		stringBuilder.Append("<table border=\"1\"><tr>");
		stringBuilder.AppendFormat("<th colspan=\"1\"><font color=\"blue\">{0}</font></th>", SPEncode.HtmlEncode("Counter"));
		stringBuilder.AppendFormat("<th colspan=\"1\"><font color=\"blue\">{0}</font></th>", SPEncode.HtmlEncode("EMA Value"));
		stringBuilder.AppendFormat("<th colspan=\"12\"><font color=\"blue\">{0}</font></th></tr>", SPEncode.HtmlEncode("History Counter Values"));
		foreach (KeyValuePair<string, Queue<double>> historyCounterValue in m_HistoryCounterValues)
		{
			stringBuilder.AppendFormat("<tr><th>{0}</th>", historyCounterValue.Key);
			stringBuilder.AppendFormat("<th>{0}</th>", GetEMAValue(historyCounterValue.Value));
			double[] array = historyCounterValue.Value.ToArray();
			double[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				stringBuilder.AppendFormat("<th>{0}</th>", array2[i].ToString("F3", CultureInfo.InvariantCulture));
			}
			stringBuilder.Append("</tr>");
		}
		stringBuilder.Append("</table>");
		return stringBuilder.ToString();
	}
}
