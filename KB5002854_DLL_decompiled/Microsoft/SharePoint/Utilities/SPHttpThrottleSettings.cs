using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[Guid("2F8DFF96-B063-4f3a-B77B-5A2738CE362B")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHttpThrottleSettings : SPPersistedObject, IMonitorInfoManager
{
	internal const string HealthScoreHeader = "X-SharePointHealthScore";

	[Persisted]
	private List<SPPerformanceMonitorCreationData> m_PerformanceCounterCreationData;

	[Persisted]
	private int m_Interval = 5000;

	[Persisted]
	private List<SPRequestThrottleClassifier> m_ThrottleClassifiers;

	[Persisted]
	private SPRequestThrottleLevel m_UnclassifiedRequestThrottleLevel = SPRequestThrottleLevel.FirstStage;

	[Persisted]
	private bool m_PerformThrottle = true;

	[Persisted]
	private int m_NumberOfSamples = 12;

	private SPSystemPerformanceMonitorCollection m_Monitors;

	internal static bool? s_IsKnownBackgroundProcess;

	private static string[] s_DefaultBlockedProcesses = new string[1] { "SPConnectorHost" };

	public int RefreshInterval
	{
		get
		{
			return m_Interval;
		}
		set
		{
			if (value < 1000)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("PerformanceMonitorRefreshIntervalOutOfRange"));
			}
			m_Interval = value;
			Update();
		}
	}

	public int NumberOfSamples
	{
		get
		{
			return m_NumberOfSamples;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("PerformanceMonitorNumberOfSamplesOutOfRange"));
			}
			m_NumberOfSamples = value;
		}
	}

	public ReadOnlyCollection<SPRequestThrottleClassifier> ThrottleClassifiers => new ReadOnlyCollection<SPRequestThrottleClassifier>(m_ThrottleClassifiers);

	public SPHttpThrottlingMonitors PerformanceMonitors => new SPHttpThrottlingMonitors(m_PerformanceCounterCreationData);

	public bool PerformThrottle
	{
		get
		{
			return m_PerformThrottle;
		}
		set
		{
			m_PerformThrottle = value;
		}
	}

	public SPRequestThrottleLevel UnclassifiedRequestThrottleLevel
	{
		get
		{
			return m_UnclassifiedRequestThrottleLevel;
		}
		set
		{
			m_UnclassifiedRequestThrottleLevel = value;
		}
	}

	internal static bool IsKnownBackgroundProcess => false;

	public SPHttpThrottleSettings()
	{
		EnsureDefaultMonitors();
		EnsureDefaultThrottleClassifiers();
	}

	internal SPHttpThrottleSettings(SPPersistedObject parent)
		: base(string.Empty, parent)
	{
		EnsureDefaultMonitors();
		EnsureDefaultThrottleClassifiers();
		if (parent is SPWebApplication && SPServer.Local != null && (SPServer.Local.Role == SPServerRole.SingleServerFarm || SPServer.Local.Role == SPServerRole.SingleServer))
		{
			if (SPServer.Local.Role == SPServerRole.SingleServer)
			{
				ULS.SendTraceTag(7905540u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			}
			m_PerformThrottle = false;
		}
	}

	public static SPHttpThrottleSettings GetHttpThrottleSettings(SPPersistedObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		if (parent is SPAdministrationWebApplication)
		{
			return null;
		}
		return EnsureHttpThrottleSettings(parent);
	}

	internal void EnsureDefaultMonitors()
	{
		m_PerformanceCounterCreationData = CreateDefaultPerformanceCounters();
	}

	internal static List<SPPerformanceMonitorCreationData> CreateDefaultPerformanceCounters()
	{
		List<SPPerformanceMonitorCreationData> list = new List<SPPerformanceMonitorCreationData>();
		list.Add(new SPPerformanceMonitorCreationData("Memory", "Available Mbytes", "", new SPBucketHealthScoreCalculator(SPBucketHealthScoreCalculator.DefaultMemoryScoreBuckets, isASC: false)));
		list.Add(new SPPerformanceMonitorCreationData("ASP.NET", "Requests Current", "", new SPBucketHealthScoreCalculator(SPBucketHealthScoreCalculator.DefaultASPNETRequestsCurrent, isASC: true)));
		return list;
	}

	internal void EnsureDefaultThrottleClassifiers()
	{
		m_ThrottleClassifiers = SPHttpUserAgentAndMethodClassifier.CreateDefaultClassifiers();
	}

	public SPSystemPerformanceMonitorCollection GenerateMonitors()
	{
		return GenerateMonitors(null);
	}

	internal SPSystemPerformanceMonitorCollection GenerateMonitors(SPWebApplication application)
	{
		if (m_Monitors != null && m_Monitors.Version == base.Version)
		{
			return m_Monitors;
		}
		ULS.SendTraceTag(1650668914u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "Recreate monitors. This is the first time or there has been an update to Request Throttle Settings. New version is {0}", base.Version.ToString(CultureInfo.InvariantCulture));
		if (m_Monitors != null)
		{
			m_Monitors.Clear();
		}
		SPSystemPerformanceMonitorCollection sPSystemPerformanceMonitorCollection = new SPSystemPerformanceMonitorCollection();
		_ = Environment.MachineName;
		if (m_PerformanceCounterCreationData == null)
		{
			EnsureDefaultMonitors();
		}
		foreach (SPPerformanceMonitorCreationData performanceCounterCreationDatum in m_PerformanceCounterCreationData)
		{
			try
			{
				if (application != null && performanceCounterCreationDatum.Instance.Equals("IISSITE_NAME", StringComparison.OrdinalIgnoreCase))
				{
					SPSystemPerformanceCounterMonitor sPSystemPerformanceCounterMonitor = new SPSystemPerformanceCounterMonitor(performanceCounterCreationDatum.Category, performanceCounterCreationDatum.Counter, application.ApplicationPool.Name);
					sPSystemPerformanceCounterMonitor.HealthScoreCalculator = performanceCounterCreationDatum.AssociatedHealthScoreCalculator;
					sPSystemPerformanceMonitorCollection.Add(sPSystemPerformanceCounterMonitor);
				}
				else
				{
					SPSystemPerformanceCounterMonitor sPSystemPerformanceCounterMonitor2 = new SPSystemPerformanceCounterMonitor(performanceCounterCreationDatum);
					sPSystemPerformanceCounterMonitor2.HealthScoreCalculator = performanceCounterCreationDatum.AssociatedHealthScoreCalculator;
					sPSystemPerformanceMonitorCollection.Add(sPSystemPerformanceCounterMonitor2);
				}
			}
			catch
			{
			}
		}
		m_Monitors = sPSystemPerformanceMonitorCollection;
		m_Monitors.Version = base.Version;
		return m_Monitors;
	}

	public void AddPerformanceMonitor(string category, string counter, SPSystemPerformanceCounterRelativeInstance instanceEnum, double[] buckets, bool isASC)
	{
		string instance = string.Empty;
		switch (instanceEnum)
		{
		case SPSystemPerformanceCounterRelativeInstance.RelativeProcess:
			instance = "PROCESS_NAME";
			break;
		case SPSystemPerformanceCounterRelativeInstance.RelativeWebSite:
			instance = "IISSITE_NAME";
			break;
		}
		AddPerformanceMonitor(category, counter, instance, buckets, isASC);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public void AddPerformanceMonitor(string category, string counter, string instance, double[] buckets, bool isASC)
	{
		if (string.IsNullOrEmpty(category) || string.IsNullOrEmpty(counter) || instance == null)
		{
			throw new ArgumentNullException("Argument is null or empty");
		}
		if (buckets == null)
		{
			throw new ArgumentNullException("buckets");
		}
		if (!PdhLocalizationNameHelper.CheckIfNameExists(category, out var nameIsEnglish) || !PdhLocalizationNameHelper.CheckIfNameExists(counter, out var nameIsEnglish2))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The counter {0} doesn't exist", new object[1] { category + "\\" + counter }));
		}
		string text = null;
		string text2 = null;
		SPBucketHealthScoreCalculator calculator = new SPBucketHealthScoreCalculator(buckets, isASC);
		text = (nameIsEnglish ? category : PdhLocalizationNameHelper.LocalizationNameToEnglishName(category));
		text2 = (nameIsEnglish2 ? counter : PdhLocalizationNameHelper.LocalizationNameToEnglishName(counter));
		SPPerformanceMonitorCreationData sPPerformanceMonitorCreationData = new SPPerformanceMonitorCreationData(text, text2, instance, calculator);
		if (m_PerformanceCounterCreationData == null)
		{
			m_PerformanceCounterCreationData = new List<SPPerformanceMonitorCreationData>();
		}
		m_PerformanceCounterCreationData.Add(sPPerformanceMonitorCreationData);
		SPWebFrontEndDiagnosticsPerformanceCounterProvider sPWebFrontEndDiagnosticsPerformanceCounterProvider = null;
		if (SPFarm.Local != null)
		{
			SPTimerService timerService = SPFarm.Local.TimerService;
			if (timerService != null)
			{
				sPWebFrontEndDiagnosticsPerformanceCounterProvider = timerService.GetChild<SPWebFrontEndDiagnosticsPerformanceCounterProvider>(SPWebFrontEndDiagnosticsPerformanceCounterProvider.ObjectName);
			}
		}
		if (sPWebFrontEndDiagnosticsPerformanceCounterProvider != null)
		{
			SPDiagnosticsPerformanceCounterProvider.AddCounterToDiagnosticProvider(sPWebFrontEndDiagnosticsPerformanceCounterProvider, sPPerformanceMonitorCreationData);
			sPWebFrontEndDiagnosticsPerformanceCounterProvider.Update();
		}
		Update();
	}

	public void RemovePerformanceMonitor(string category, string counter)
	{
		RemovePerformanceMonitor(category, counter, null);
	}

	public void RemovePerformanceMonitor(string category, string counter, string instance)
	{
		if (string.IsNullOrEmpty(category) || string.IsNullOrEmpty(counter))
		{
			return;
		}
		List<SPPerformanceMonitorCreationData> list = new List<SPPerformanceMonitorCreationData>();
		foreach (SPPerformanceMonitorCreationData performanceCounterCreationDatum in m_PerformanceCounterCreationData)
		{
			if (!performanceCounterCreationDatum.Category.Equals(category, StringComparison.OrdinalIgnoreCase) || !performanceCounterCreationDatum.Counter.Equals(counter, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(performanceCounterCreationDatum);
			}
			else if (!string.IsNullOrEmpty(instance) && !instance.Equals(performanceCounterCreationDatum.Instance, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(performanceCounterCreationDatum);
			}
		}
		m_PerformanceCounterCreationData = list;
		Update();
	}

	public void AddThrottleClassifier(SPRequestThrottleClassifier classifier)
	{
		if (classifier == null)
		{
			throw new ArgumentNullException("classifier");
		}
		if (m_ThrottleClassifiers.Contains(classifier))
		{
			throw new ArgumentException("classifier");
		}
		m_ThrottleClassifiers.Add(classifier);
		Update();
	}

	public void RemoveThrottleClassifierAt(int index)
	{
		if (m_ThrottleClassifiers != null)
		{
			m_ThrottleClassifiers.RemoveAt(index);
			Update();
		}
	}

	public void Clear()
	{
		if (m_PerformanceCounterCreationData != null)
		{
			m_PerformanceCounterCreationData.Clear();
		}
		if (m_ThrottleClassifiers != null)
		{
			m_ThrottleClassifiers.Clear();
		}
		Update();
	}

	internal static SPHttpThrottleSettings EnsureHttpThrottleSettings(SPPersistedObject parent)
	{
		if (parent != null)
		{
			SPHttpThrottleSettings sPHttpThrottleSettings = parent.GetChild<SPHttpThrottleSettings>();
			if (sPHttpThrottleSettings == null)
			{
				sPHttpThrottleSettings = new SPHttpThrottleSettings(parent);
				sPHttpThrottleSettings.Update();
				ULS.SendTraceTag(1650668916u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Create a new SPMonitorInfoManger under object {0}", parent.Id.ToString());
			}
			return sPHttpThrottleSettings;
		}
		return null;
	}

	public static void ResetToDefaultSettings(SPWebApplication application)
	{
		if (application == null)
		{
			throw new ArgumentNullException("application");
		}
		if (!(application is SPAdministrationWebApplication))
		{
			SPHttpThrottleSettings httpThrottleSettings = application.HttpThrottleSettings;
			httpThrottleSettings.Delete();
			EnsureHttpThrottleSettings(application);
		}
	}
}
