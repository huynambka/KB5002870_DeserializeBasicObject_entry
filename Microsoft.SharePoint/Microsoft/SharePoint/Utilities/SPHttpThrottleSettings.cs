using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002051 RID: 8273
	[Guid("2F8DFF96-B063-4f3a-B77B-5A2738CE362B")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPHttpThrottleSettings : SPPersistedObject, IMonitorInfoManager
	{
		// Token: 0x170061A8 RID: 25000
		// (get) Token: 0x0601459B RID: 83355 RVA: 0x007DFA48 File Offset: 0x007DDC48
		// (set) Token: 0x0601459C RID: 83356 RVA: 0x007DFA50 File Offset: 0x007DDC50
		public int RefreshInterval
		{
			get
			{
				return this.m_Interval;
			}
			set
			{
				if (value < 1000)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("PerformanceMonitorRefreshIntervalOutOfRange", new object[0]));
				}
				this.m_Interval = value;
				this.Update();
			}
		}

		// Token: 0x170061A9 RID: 25001
		// (get) Token: 0x0601459D RID: 83357 RVA: 0x007DFA7D File Offset: 0x007DDC7D
		// (set) Token: 0x0601459E RID: 83358 RVA: 0x007DFA85 File Offset: 0x007DDC85
		public int NumberOfSamples
		{
			get
			{
				return this.m_NumberOfSamples;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("PerformanceMonitorNumberOfSamplesOutOfRange", new object[0]));
				}
				this.m_NumberOfSamples = value;
			}
		}

		// Token: 0x170061AA RID: 25002
		// (get) Token: 0x0601459F RID: 83359 RVA: 0x007DFAA8 File Offset: 0x007DDCA8
		public ReadOnlyCollection<SPRequestThrottleClassifier> ThrottleClassifiers
		{
			get
			{
				return new ReadOnlyCollection<SPRequestThrottleClassifier>(this.m_ThrottleClassifiers);
			}
		}

		// Token: 0x170061AB RID: 25003
		// (get) Token: 0x060145A0 RID: 83360 RVA: 0x007DFAB5 File Offset: 0x007DDCB5
		public SPHttpThrottlingMonitors PerformanceMonitors
		{
			get
			{
				return new SPHttpThrottlingMonitors(this.m_PerformanceCounterCreationData);
			}
		}

		// Token: 0x170061AC RID: 25004
		// (get) Token: 0x060145A1 RID: 83361 RVA: 0x007DFAC2 File Offset: 0x007DDCC2
		// (set) Token: 0x060145A2 RID: 83362 RVA: 0x007DFACA File Offset: 0x007DDCCA
		public bool PerformThrottle
		{
			get
			{
				return this.m_PerformThrottle;
			}
			set
			{
				this.m_PerformThrottle = value;
			}
		}

		// Token: 0x170061AD RID: 25005
		// (get) Token: 0x060145A3 RID: 83363 RVA: 0x007DFAD3 File Offset: 0x007DDCD3
		// (set) Token: 0x060145A4 RID: 83364 RVA: 0x007DFADB File Offset: 0x007DDCDB
		public SPRequestThrottleLevel UnclassifiedRequestThrottleLevel
		{
			get
			{
				return this.m_UnclassifiedRequestThrottleLevel;
			}
			set
			{
				this.m_UnclassifiedRequestThrottleLevel = value;
			}
		}

		// Token: 0x060145A5 RID: 83365 RVA: 0x007DFAE4 File Offset: 0x007DDCE4
		public SPHttpThrottleSettings()
		{
			this.EnsureDefaultMonitors();
			this.EnsureDefaultThrottleClassifiers();
		}

		// Token: 0x060145A6 RID: 83366 RVA: 0x007DFB1C File Offset: 0x007DDD1C
		internal SPHttpThrottleSettings(SPPersistedObject parent)
			: base(string.Empty, parent)
		{
			this.EnsureDefaultMonitors();
			this.EnsureDefaultThrottleClassifiers();
			if (parent is SPWebApplication && SPServer.Local != null && (SPServer.Local.Role == SPServerRole.SingleServerFarm || SPServer.Local.Role == SPServerRole.SingleServer))
			{
				if (SPServer.Local.Role == SPServerRole.SingleServer)
				{
					ULS.SendTraceTag(7905540U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				}
				this.m_PerformThrottle = false;
			}
		}

		// Token: 0x060145A7 RID: 83367 RVA: 0x007DFBBC File Offset: 0x007DDDBC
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
			return SPHttpThrottleSettings.EnsureHttpThrottleSettings(parent);
		}

		// Token: 0x060145A8 RID: 83368 RVA: 0x007DFBE2 File Offset: 0x007DDDE2
		internal void EnsureDefaultMonitors()
		{
			this.m_PerformanceCounterCreationData = SPHttpThrottleSettings.CreateDefaultPerformanceCounters();
		}

		// Token: 0x060145A9 RID: 83369 RVA: 0x007DFBF0 File Offset: 0x007DDDF0
		internal static List<SPPerformanceMonitorCreationData> CreateDefaultPerformanceCounters()
		{
			return new List<SPPerformanceMonitorCreationData>
			{
				new SPPerformanceMonitorCreationData("Memory", "Available Mbytes", "", new SPBucketHealthScoreCalculator(SPBucketHealthScoreCalculator.DefaultMemoryScoreBuckets, false)),
				new SPPerformanceMonitorCreationData("ASP.NET", "Requests Current", "", new SPBucketHealthScoreCalculator(SPBucketHealthScoreCalculator.DefaultASPNETRequestsCurrent, true))
			};
		}

		// Token: 0x060145AA RID: 83370 RVA: 0x007DFC4E File Offset: 0x007DDE4E
		internal void EnsureDefaultThrottleClassifiers()
		{
			this.m_ThrottleClassifiers = SPHttpUserAgentAndMethodClassifier.CreateDefaultClassifiers();
		}

		// Token: 0x060145AB RID: 83371 RVA: 0x007DFC5B File Offset: 0x007DDE5B
		public SPSystemPerformanceMonitorCollection GenerateMonitors()
		{
			return this.GenerateMonitors(null);
		}

		// Token: 0x060145AC RID: 83372 RVA: 0x007DFC64 File Offset: 0x007DDE64
		internal SPSystemPerformanceMonitorCollection GenerateMonitors(SPWebApplication application)
		{
			if (this.m_Monitors != null && this.m_Monitors.Version == base.Version)
			{
				return this.m_Monitors;
			}
			ULS.SendTraceTag(1650668914U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "Recreate monitors. This is the first time or there has been an update to Request Throttle Settings. New version is {0}", new object[] { base.Version.ToString(CultureInfo.InvariantCulture) });
			if (this.m_Monitors != null)
			{
				this.m_Monitors.Clear();
			}
			SPSystemPerformanceMonitorCollection spsystemPerformanceMonitorCollection = new SPSystemPerformanceMonitorCollection();
			string machineName = Environment.MachineName;
			if (this.m_PerformanceCounterCreationData == null)
			{
				this.EnsureDefaultMonitors();
			}
			foreach (SPPerformanceMonitorCreationData spperformanceMonitorCreationData in this.m_PerformanceCounterCreationData)
			{
				try
				{
					if (application != null && spperformanceMonitorCreationData.Instance.Equals("IISSITE_NAME", StringComparison.OrdinalIgnoreCase))
					{
						spsystemPerformanceMonitorCollection.Add(new SPSystemPerformanceCounterMonitor(spperformanceMonitorCreationData.Category, spperformanceMonitorCreationData.Counter, application.ApplicationPool.Name)
						{
							HealthScoreCalculator = spperformanceMonitorCreationData.AssociatedHealthScoreCalculator
						});
					}
					else
					{
						spsystemPerformanceMonitorCollection.Add(new SPSystemPerformanceCounterMonitor(spperformanceMonitorCreationData)
						{
							HealthScoreCalculator = spperformanceMonitorCreationData.AssociatedHealthScoreCalculator
						});
					}
				}
				catch
				{
				}
			}
			this.m_Monitors = spsystemPerformanceMonitorCollection;
			this.m_Monitors.Version = base.Version;
			return this.m_Monitors;
		}

		// Token: 0x060145AD RID: 83373 RVA: 0x007DFDD0 File Offset: 0x007DDFD0
		public void AddPerformanceMonitor(string category, string counter, SPSystemPerformanceCounterRelativeInstance instanceEnum, double[] buckets, bool isASC)
		{
			string text = string.Empty;
			switch (instanceEnum)
			{
			case SPSystemPerformanceCounterRelativeInstance.RelativeProcess:
				text = "PROCESS_NAME";
				break;
			case SPSystemPerformanceCounterRelativeInstance.RelativeWebSite:
				text = "IISSITE_NAME";
				break;
			}
			this.AddPerformanceMonitor(category, counter, text, buckets, isASC);
		}

		// Token: 0x060145AE RID: 83374 RVA: 0x007DFE10 File Offset: 0x007DE010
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
			bool flag;
			bool flag2;
			if (!PdhLocalizationNameHelper.CheckIfNameExists(category, out flag) || !PdhLocalizationNameHelper.CheckIfNameExists(counter, out flag2))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The counter {0} doesn't exist", new object[] { category + "\\" + counter }));
			}
			SPBucketHealthScoreCalculator spbucketHealthScoreCalculator = new SPBucketHealthScoreCalculator(buckets, isASC);
			string text = (flag ? category : PdhLocalizationNameHelper.LocalizationNameToEnglishName(category));
			string text2 = (flag2 ? counter : PdhLocalizationNameHelper.LocalizationNameToEnglishName(counter));
			SPPerformanceMonitorCreationData spperformanceMonitorCreationData = new SPPerformanceMonitorCreationData(text, text2, instance, spbucketHealthScoreCalculator);
			if (this.m_PerformanceCounterCreationData == null)
			{
				this.m_PerformanceCounterCreationData = new List<SPPerformanceMonitorCreationData>();
			}
			this.m_PerformanceCounterCreationData.Add(spperformanceMonitorCreationData);
			SPWebFrontEndDiagnosticsPerformanceCounterProvider spwebFrontEndDiagnosticsPerformanceCounterProvider = null;
			if (SPFarm.Local != null)
			{
				SPTimerService timerService = SPFarm.Local.TimerService;
				if (timerService != null)
				{
					spwebFrontEndDiagnosticsPerformanceCounterProvider = timerService.GetChild<SPWebFrontEndDiagnosticsPerformanceCounterProvider>(SPWebFrontEndDiagnosticsPerformanceCounterProvider.ObjectName);
				}
			}
			if (spwebFrontEndDiagnosticsPerformanceCounterProvider != null)
			{
				SPDiagnosticsPerformanceCounterProvider.AddCounterToDiagnosticProvider(spwebFrontEndDiagnosticsPerformanceCounterProvider, spperformanceMonitorCreationData);
				spwebFrontEndDiagnosticsPerformanceCounterProvider.Update();
			}
			this.Update();
		}

		// Token: 0x060145AF RID: 83375 RVA: 0x007DFF36 File Offset: 0x007DE136
		public void RemovePerformanceMonitor(string category, string counter)
		{
			this.RemovePerformanceMonitor(category, counter, null);
		}

		// Token: 0x060145B0 RID: 83376 RVA: 0x007DFF44 File Offset: 0x007DE144
		public void RemovePerformanceMonitor(string category, string counter, string instance)
		{
			if (string.IsNullOrEmpty(category) || string.IsNullOrEmpty(counter))
			{
				return;
			}
			List<SPPerformanceMonitorCreationData> list = new List<SPPerformanceMonitorCreationData>();
			foreach (SPPerformanceMonitorCreationData spperformanceMonitorCreationData in this.m_PerformanceCounterCreationData)
			{
				if (!spperformanceMonitorCreationData.Category.Equals(category, StringComparison.OrdinalIgnoreCase) || !spperformanceMonitorCreationData.Counter.Equals(counter, StringComparison.OrdinalIgnoreCase))
				{
					list.Add(spperformanceMonitorCreationData);
				}
				else if (!string.IsNullOrEmpty(instance) && !instance.Equals(spperformanceMonitorCreationData.Instance, StringComparison.OrdinalIgnoreCase))
				{
					list.Add(spperformanceMonitorCreationData);
				}
			}
			this.m_PerformanceCounterCreationData = list;
			this.Update();
		}

		// Token: 0x060145B1 RID: 83377 RVA: 0x007DFFFC File Offset: 0x007DE1FC
		public void AddThrottleClassifier(SPRequestThrottleClassifier classifier)
		{
			if (classifier == null)
			{
				throw new ArgumentNullException("classifier");
			}
			if (this.m_ThrottleClassifiers.Contains(classifier))
			{
				throw new ArgumentException("classifier");
			}
			this.m_ThrottleClassifiers.Add(classifier);
			this.Update();
		}

		// Token: 0x060145B2 RID: 83378 RVA: 0x007E0037 File Offset: 0x007DE237
		public void RemoveThrottleClassifierAt(int index)
		{
			if (this.m_ThrottleClassifiers != null)
			{
				this.m_ThrottleClassifiers.RemoveAt(index);
				this.Update();
			}
		}

		// Token: 0x060145B3 RID: 83379 RVA: 0x007E0053 File Offset: 0x007DE253
		public void Clear()
		{
			if (this.m_PerformanceCounterCreationData != null)
			{
				this.m_PerformanceCounterCreationData.Clear();
			}
			if (this.m_ThrottleClassifiers != null)
			{
				this.m_ThrottleClassifiers.Clear();
			}
			this.Update();
		}

		// Token: 0x060145B4 RID: 83380 RVA: 0x007E0084 File Offset: 0x007DE284
		internal static SPHttpThrottleSettings EnsureHttpThrottleSettings(SPPersistedObject parent)
		{
			if (parent != null)
			{
				SPHttpThrottleSettings sphttpThrottleSettings = parent.GetChild<SPHttpThrottleSettings>();
				if (sphttpThrottleSettings == null)
				{
					sphttpThrottleSettings = new SPHttpThrottleSettings(parent);
					sphttpThrottleSettings.Update();
					ULS.SendTraceTag(1650668916U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Create a new SPMonitorInfoManger under object {0}", new object[] { parent.Id.ToString() });
				}
				return sphttpThrottleSettings;
			}
			return null;
		}

		// Token: 0x060145B5 RID: 83381 RVA: 0x007E00F0 File Offset: 0x007DE2F0
		public static void ResetToDefaultSettings(SPWebApplication application)
		{
			if (application == null)
			{
				throw new ArgumentNullException("application");
			}
			if (application is SPAdministrationWebApplication)
			{
				return;
			}
			SPHttpThrottleSettings httpThrottleSettings = application.HttpThrottleSettings;
			httpThrottleSettings.Delete();
			SPHttpThrottleSettings.EnsureHttpThrottleSettings(application);
		}

		// Token: 0x170061AE RID: 25006
		// (get) Token: 0x060145B6 RID: 83382 RVA: 0x007E012E File Offset: 0x007DE32E
		internal static bool IsKnownBackgroundProcess
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400D50A RID: 54538
		internal const string HealthScoreHeader = "X-SharePointHealthScore";

		// Token: 0x0400D50B RID: 54539
		[Persisted]
		private List<SPPerformanceMonitorCreationData> m_PerformanceCounterCreationData;

		// Token: 0x0400D50C RID: 54540
		[Persisted]
		private int m_Interval = 5000;

		// Token: 0x0400D50D RID: 54541
		[Persisted]
		private List<SPRequestThrottleClassifier> m_ThrottleClassifiers;

		// Token: 0x0400D50E RID: 54542
		[Persisted]
		private SPRequestThrottleLevel m_UnclassifiedRequestThrottleLevel = SPRequestThrottleLevel.FirstStage;

		// Token: 0x0400D50F RID: 54543
		[Persisted]
		private bool m_PerformThrottle = true;

		// Token: 0x0400D510 RID: 54544
		[Persisted]
		private int m_NumberOfSamples = 12;

		// Token: 0x0400D511 RID: 54545
		private SPSystemPerformanceMonitorCollection m_Monitors;

		// Token: 0x0400D512 RID: 54546
		internal static bool? s_IsKnownBackgroundProcess;

		// Token: 0x0400D513 RID: 54547
		private static string[] s_DefaultBlockedProcesses = new string[] { "SPConnectorHost" };
	}
}
