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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020CA RID: 8394
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPPerformanceInspector
	{
		// Token: 0x060149AA RID: 84394 RVA: 0x007F8408 File Offset: 0x007F6608
		private SPPerformanceInspector(SPWebApplication application)
		{
			if (application != null && (SPSecurity.CurrentProcessIsWebServer() || SPSecurity.CurrentProcessIsTimerService()))
			{
				this.m_WebApplication = application;
				SPHttpThrottleSettings child = application.GetChild<SPHttpThrottleSettings>();
				if (child == null)
				{
					ULS.SendTraceTag(892744553U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "Fail to load the SPHttpThrottleSettings instance for web application {0}", new object[] { application.Name });
					return;
				}
				if (SPSecurity.CurrentProcessIsWebServer() && (!SPGlobal.IsSPO || string.Equals(SPUtility.GetApplicationPoolName(), "SharePoint Content Services", StringComparison.OrdinalIgnoreCase)))
				{
					this.m_HealthScoreCache = new SPPerformanceInspector.SPHealthScoreCache(TimeSpan.FromMilliseconds((double)Math.Max(30000, child.NumberOfSamples * child.RefreshInterval / 2)));
				}
				this.m_Thread = new Thread(new ThreadStart(this.InspectServerStatus));
				this.m_Thread.Name = "SPPerformanceInspector";
				this.m_Thread.IsBackground = true;
				this.m_Thread.Start();
				if (SPSecurity.CurrentProcessIsWebServer())
				{
					this.SetDebugThrottlePage();
					this.SetupRegKeyHealthScore();
				}
			}
		}

		// Token: 0x1700629B RID: 25243
		// (get) Token: 0x060149AB RID: 84395 RVA: 0x007F8560 File Offset: 0x007F6760
		private int DebugThrottleLevel
		{
			get
			{
				int num = -1;
				try
				{
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0\\WSS"))
					{
						if (registryKey != null)
						{
							num = 0;
							object value = registryKey.GetValue("AlwaysThrottle");
							if (value != null)
							{
								int num2 = (int)value;
								if (num2 > 0)
								{
									num = num2;
								}
							}
						}
					}
				}
				catch
				{
				}
				return num;
			}
		}

		// Token: 0x060149AC RID: 84396 RVA: 0x007F85D0 File Offset: 0x007F67D0
		private void SetDebugThrottlePage()
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0\\WSS"))
			{
				if (registryKey != null)
				{
					try
					{
						object value = registryKey.GetValue("DebugThrottle");
						if (value != null)
						{
							int num = (int)value;
							if (num > 0)
							{
								this.m_InDevelperDebug = true;
							}
						}
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x1700629C RID: 25244
		// (get) Token: 0x060149AD RID: 84397 RVA: 0x007F8640 File Offset: 0x007F6840
		internal bool ShowDebugPage
		{
			get
			{
				return this.m_InDevelperDebug;
			}
		}

		// Token: 0x1700629D RID: 25245
		// (get) Token: 0x060149AE RID: 84398 RVA: 0x007F8648 File Offset: 0x007F6848
		// (set) Token: 0x060149AF RID: 84399 RVA: 0x007F8650 File Offset: 0x007F6850
		internal bool InspectFromOtherProcess
		{
			get
			{
				return this.m_InspectFromOtherProcess;
			}
			set
			{
				this.m_InspectFromOtherProcess = value;
			}
		}

		// Token: 0x1700629E RID: 25246
		// (get) Token: 0x060149B0 RID: 84400 RVA: 0x007F865C File Offset: 0x007F685C
		public SPHttpThrottleSettings HttpThrottleSettings
		{
			get
			{
				SPHttpThrottleSettings sphttpThrottleSettings = null;
				if (this.m_WebApplication != null)
				{
					sphttpThrottleSettings = this.m_WebApplication.GetChild<SPHttpThrottleSettings>();
				}
				return sphttpThrottleSettings;
			}
		}

		// Token: 0x1700629F RID: 25247
		// (get) Token: 0x060149B1 RID: 84401 RVA: 0x007F8688 File Offset: 0x007F6888
		public int Interval
		{
			get
			{
				SPHttpThrottleSettings httpThrottleSettings = this.HttpThrottleSettings;
				return httpThrottleSettings.RefreshInterval;
			}
		}

		// Token: 0x170062A0 RID: 25248
		// (get) Token: 0x060149B2 RID: 84402 RVA: 0x007F86A2 File Offset: 0x007F68A2
		public DateTime LastInspectTime
		{
			get
			{
				return this.m_LastInspectTime;
			}
		}

		// Token: 0x170062A1 RID: 25249
		// (get) Token: 0x060149B3 RID: 84403 RVA: 0x007F86AA File Offset: 0x007F68AA
		public int HealthScore
		{
			get
			{
				if (this.m_LoadHealthScoreFromRegKey)
				{
					return this.m_RegKeyHealthScore;
				}
				return Math.Max(this.m_HealthScore, this.HealthScoreMinimumOverride);
			}
		}

		// Token: 0x060149B4 RID: 84404 RVA: 0x007F86CC File Offset: 0x007F68CC
		private void SetupRegKeyHealthScore()
		{
			try
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0\\WSS"))
				{
					if (registryKey != null)
					{
						object value = registryKey.GetValue("ServerHealthScore");
						if (value != null)
						{
							int num = (int)value;
							if (num >= 0)
							{
								this.m_RegKeyHealthScore = num;
								this.m_LoadHealthScoreFromRegKey = true;
								ULS.SendTraceTag(1701720162U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "Health score {0} is loading for registry. This should only be used for test purpose", new object[] { this.m_RegKeyHealthScore });
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x170062A2 RID: 25250
		// (get) Token: 0x060149B5 RID: 84405 RVA: 0x007F8770 File Offset: 0x007F6970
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

		// Token: 0x170062A3 RID: 25251
		// (get) Token: 0x060149B6 RID: 84406 RVA: 0x007F88AE File Offset: 0x007F6AAE
		public SPSystemPerformanceMonitorCollection ExcessiveMonitors
		{
			get
			{
				return this.m_ExcessiveMonitors;
			}
		}

		// Token: 0x060149B7 RID: 84407 RVA: 0x007F88B8 File Offset: 0x007F6AB8
		public static SPPerformanceInspector GetInspector(SPWebApplication application)
		{
			if (application == null)
			{
				throw new ArgumentNullException();
			}
			if (!SPPerformanceInspector.m_CachedInpsectors.ContainsKey(application.Id))
			{
				SPPerformanceInspector.m_CachedInpsectors[application.Id] = new SPPerformanceInspector(application);
			}
			return SPPerformanceInspector.m_CachedInpsectors[application.Id];
		}

		// Token: 0x060149B8 RID: 84408 RVA: 0x007F890C File Offset: 0x007F6B0C
		private void InspectServerStatus()
		{
			for (;;)
			{
				using (new SPTaskUsageMonitoredScope(null, "SPServer Status Inspector Scope"))
				{
					try
					{
						this.m_LastInspectTime = DateTime.Now;
						bool flag = SPSecurity.ProcessName.StartsWith("w3wp", StringComparison.OrdinalIgnoreCase);
						SPHttpThrottleSettings httpThrottleSettings = this.HttpThrottleSettings;
						if (httpThrottleSettings == null)
						{
							ULS.SendTraceTag(892744556U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "No monitors are set");
							break;
						}
						this.CheckIfThrottleSettingHasChanged(httpThrottleSettings);
						this.m_SleepInterval = httpThrottleSettings.RefreshInterval;
						this.m_ExcessiveCountersString.Remove(0, this.m_ExcessiveCountersString.Length);
						this.m_ExcessiveMonitors.Clear();
						ULS.SendTraceTag(892744555U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "The performance monitors are inspected");
						using (new SPMonitoredScope("Performance Inspect Scope"))
						{
							SPSystemPerformanceMonitorCollection spsystemPerformanceMonitorCollection;
							if (this.InspectFromOtherProcess)
							{
								spsystemPerformanceMonitorCollection = httpThrottleSettings.GenerateMonitors(this.m_WebApplication);
							}
							else
							{
								spsystemPerformanceMonitorCollection = httpThrottleSettings.GenerateMonitors();
							}
							this.UpdateCounterValues(spsystemPerformanceMonitorCollection);
							this.UpdateCurrentStatus(flag, spsystemPerformanceMonitorCollection, httpThrottleSettings);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1718301044U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "The performance monitors inspection has error {0}", new object[] { ex.Message });
					}
				}
				Thread.Sleep(this.m_SleepInterval);
			}
		}

		// Token: 0x060149B9 RID: 84409 RVA: 0x007F8A9C File Offset: 0x007F6C9C
		private void UpdateCounterValues(SPSystemPerformanceMonitorCollection serviceMonitors)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Inspect performance counters for web application {0}", new object[] { this.m_WebApplication.Name }));
			foreach (SPSystemPerformanceMonitor spsystemPerformanceMonitor in serviceMonitors)
			{
				SPSystemPerformanceCounterMonitor spsystemPerformanceCounterMonitor = spsystemPerformanceMonitor as SPSystemPerformanceCounterMonitor;
				if (spsystemPerformanceCounterMonitor != null)
				{
					if (!this.m_HistoryCounterValues.ContainsKey(spsystemPerformanceCounterMonitor.Name))
					{
						Queue<double> queue = new Queue<double>();
						this.m_HistoryCounterValues[spsystemPerformanceCounterMonitor.Name] = queue;
					}
					double num = Convert.ToDouble(spsystemPerformanceCounterMonitor.Value, CultureInfo.InvariantCulture);
					if (!string.IsNullOrEmpty(spsystemPerformanceCounterMonitor.CounterError))
					{
						num = double.NaN;
					}
					this.m_HistoryCounterValues[spsystemPerformanceCounterMonitor.Name].Enqueue(num);
					stringBuilder.Append(Environment.NewLine);
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "The performance counter {0}", new object[] { spsystemPerformanceMonitor.ToString() }));
				}
			}
			ULS.SendTraceTag(892744558U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.VerboseEx, stringBuilder.ToString());
		}

		// Token: 0x060149BA RID: 84410 RVA: 0x007F8BEC File Offset: 0x007F6DEC
		private void UpdateCurrentStatus(bool inIISWorkerProcess, SPSystemPerformanceMonitorCollection serviceMonitors, SPHttpThrottleSettings settings)
		{
			this.UpdateHealthScore(serviceMonitors, settings);
			SPRequestThrottleLevel throttleLevel = this.m_ThrottleLevel;
			if (this.m_HealthScore < 10)
			{
				this.m_ThrottleLevel = SPRequestThrottleLevel.Normal;
				if (throttleLevel > SPRequestThrottleLevel.Normal && inIISWorkerProcess)
				{
					this.SendThrottleStopEvent(this.m_WebApplication.Name, SPRequestsProfiler.Local.NumOfThrottledRequestsInCurrentPeriod, false);
				}
			}
			else if (throttleLevel == SPRequestThrottleLevel.Normal)
			{
				this.m_ThrottleLevel = SPRequestThrottleLevel.FirstStage;
				this.m_ThrottlingStartTime = DateTime.Now;
				if (inIISWorkerProcess)
				{
					this.SendThrottleStartEvent(this.m_WebApplication.Name, this.m_ExcessiveCountersString.ToString());
				}
			}
			else if (throttleLevel == SPRequestThrottleLevel.FirstStage && (DateTime.Now - this.m_ThrottlingStartTime).Minutes >= 1)
			{
				this.m_ThrottleLevel = SPRequestThrottleLevel.SecondStage;
				ULS.SendTraceTag(1701339696U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "Server has been in throttling over one minute. Entering the second stage to throttling more requests");
				if (inIISWorkerProcess)
				{
					this.SendThrottleSecondStageEvent(this.m_WebApplication.Name, this.m_ExcessiveCountersString.ToString());
				}
				this.PerformThrottledServerProfiling();
			}
			if (inIISWorkerProcess)
			{
				ULS.SendTraceTag(1667840108U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "The current health score for web application {0} is {1}", new object[]
				{
					this.m_WebApplication.Name,
					this.m_HealthScore
				});
			}
			else
			{
				ULS.SendTraceTag(5006791U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "The current health score for process {0}:{1} is {2}", new object[]
				{
					SPSecurity.ProcessName,
					SPSecurity.ProcessId,
					this.m_HealthScore
				});
			}
			SPGCHelper.Local.CheckAndRunGCIfRequired(this);
		}

		// Token: 0x060149BB RID: 84411 RVA: 0x007F8D70 File Offset: 0x007F6F70
		private void PerformThrottledServerProfiling()
		{
			ULS.SendExceptionTag(1673095U, ULSCat.msoulscat_WSS_Throttle, new ServerTooBusyException(), "Throttled server has entered second stage throttling", new object[0]);
			try
			{
				if (SPPerformanceInspector.ThrottledServerProfilingEnabled)
				{
					using (new SPMonitoredScope("Throttled Server Profiling Inspection Scope"))
					{
						SPPerformanceInspector.PerformThrottledServerInspection();
					}
				}
				if (SPPerformanceInspector.ThrottledServerRecyclingEnabled)
				{
					SPPerformanceInspector.PerformThrottledServerRecycle();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1393548U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Throttled Server Profiling Inspector encountered error: {0}", new object[] { ex });
			}
		}

		// Token: 0x170062A4 RID: 25252
		// (get) Token: 0x060149BC RID: 84412 RVA: 0x007F8E10 File Offset: 0x007F7010
		private static bool ThrottledServerProfilingEnabled
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<bool>("EnableThrottledServerProfiling", false);
			}
		}

		// Token: 0x170062A5 RID: 25253
		// (get) Token: 0x060149BD RID: 84413 RVA: 0x007F8E1D File Offset: 0x007F701D
		private static bool ThrottledServerRecyclingEnabled
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<bool>("EnableThrottledServerRecycling", false);
			}
		}

		// Token: 0x060149BE RID: 84414 RVA: 0x007F8E2C File Offset: 0x007F702C
		private static void PerformThrottledServerInspection()
		{
			string text = Environment.ExpandEnvironmentVariables(SPMemoryInspector.GetServerProperty("ThrottledServerInspectionProcessExe", "%SystemDrive%\\ProcDump\\procdump.exe"));
			if (!File.Exists(text))
			{
				ULS.SendTraceTag(1393549U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Can not find Throttled Server Inspection exe: {0}", new object[] { text });
				return;
			}
			string text2 = (string)Registry.GetValue("HKEY_LOCAL_MACHINE\\Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", "LogDir", null);
			string text3 = (string.IsNullOrEmpty(text2) ? text2 : Environment.ExpandEnvironmentVariables(text2));
			if (string.IsNullOrEmpty(text3) || !Directory.Exists(text3))
			{
				ULS.SendTraceTag(1393550U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SharePoint Logging Directory unavailable, skipping process inspection export");
				return;
			}
			string text4 = SPSecurity.ProcessName.ToUpperInvariant();
			int processId = SPSecurity.ProcessId;
			if (SPSecurity.CurrentProcessIsWebServer())
			{
				text4 = text4 + "-" + SPUtility.GetApplicationPoolName();
			}
			string text5 = string.Concat(new string[]
			{
				"Throttled_",
				text4,
				"_",
				DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture),
				"_PID-0x",
				processId.ToString("X4", CultureInfo.InvariantCulture)
			});
			string text6 = Path.Combine(text3, text5);
			ULS.SendTraceTag(1393551U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Beginning process inspection export...");
			int serverProperty = SPMemoryInspector.GetServerProperty<int>("ThrottledServerInspectionProcessWaitMilliseconds", 900000);
			ProcessStartInfo processStartInfo = new ProcessStartInfo(text);
			processStartInfo.UseShellExecute = false;
			string serverProperty2 = SPMemoryInspector.GetServerProperty("ThrottledServerInspectionProcessArgs", "-accepteula {0} \"{1}\"");
			processStartInfo.Arguments = string.Format(CultureInfo.InvariantCulture, serverProperty2, new object[] { processId, text6 });
			Process process = Process.Start(processStartInfo);
			process.WaitForExit(serverProperty);
			if (!process.HasExited)
			{
				ULS.SendTraceTag(1393552U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Process inspection export process did not finish. Aborting.");
				process.Kill();
				return;
			}
			ULS.SendTraceTag(1393553U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Process inspection exported to '{0}'", new object[] { text6 });
		}

		// Token: 0x060149BF RID: 84415 RVA: 0x007F9038 File Offset: 0x007F7238
		private static void PerformThrottledServerRecycle()
		{
			if (SPSecurity.CurrentProcessIsWebServer())
			{
				string applicationPoolName = SPUtility.GetApplicationPoolName();
				ULS.SendTraceTag(1393555U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Recycling current throttled server process app pool '{0}'...", new object[] { applicationPoolName });
				Environment.Exit(-1);
			}
		}

		// Token: 0x060149C0 RID: 84416 RVA: 0x007F907C File Offset: 0x007F727C
		private void CheckIfThrottleSettingHasChanged(SPHttpThrottleSettings settings)
		{
			bool flag = settings.PerformThrottle;
			if (SPWebServiceInstance.LocalContent != null && SPWebServiceInstance.LocalContent.DisableLocalHttpThrottling)
			{
				flag = false;
			}
			if (this.m_PerformThrottle != flag && SPSecurity.CurrentProcessIsWebServer())
			{
				ULS.SendTraceTag(892744557U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "Administrator has set Http Throttling to {0}", new object[] { flag });
				if (this.m_ThrottleLevel > SPRequestThrottleLevel.Normal)
				{
					if (settings.PerformThrottle)
					{
						this.m_PerformThrottle = flag;
						this.SendThrottleStartEvent(this.m_WebApplication.Name, this.m_ExcessiveCountersString.ToString());
					}
					else
					{
						this.SendThrottleStopEvent(this.m_WebApplication.Name, SPRequestsProfiler.Local.NumOfThrottledRequestsInCurrentPeriod, true);
					}
				}
			}
			this.m_PerformThrottle = flag;
		}

		// Token: 0x060149C1 RID: 84417 RVA: 0x007F9140 File Offset: 0x007F7340
		private void SendThrottleStartEvent(string webApplication, string excessiveCounters)
		{
			if (this.m_PerformThrottle)
			{
				ULSEvent.eventWSS_ThrottlingStart.Send(webApplication, excessiveCounters);
				return;
			}
			if (this.m_InDevelperDebug)
			{
				ULS.SendTraceTag(1667840107U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "Throttling would be started on {0} if throttling was turned on.", new object[] { this.m_WebApplication.Name });
			}
		}

		// Token: 0x060149C2 RID: 84418 RVA: 0x007F9198 File Offset: 0x007F7398
		private void SendThrottleSecondStageEvent(string webApplication, string excessiveCounters)
		{
			if (this.m_PerformThrottle)
			{
				ULSEvent.eventWSS_ThrottlingSecondStage.Send(webApplication, excessiveCounters);
				return;
			}
			if (this.m_InDevelperDebug)
			{
				ULS.SendTraceTag(1673096U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "Throttling second stage would be started on {0} if throttling was turned on.", new object[] { this.m_WebApplication.Name });
			}
		}

		// Token: 0x060149C3 RID: 84419 RVA: 0x007F91F0 File Offset: 0x007F73F0
		private void SendThrottleStopEvent(string webApplication, int numOfThrottledRequests, bool isTurnOffByAdmin)
		{
			if (this.m_PerformThrottle)
			{
				if (isTurnOffByAdmin)
				{
					ULSEvent.eventWSS_ThrottlingStop.Send(webApplication, SPResource.GetString("ThrottlingIsOffByAdmin", new object[0]), numOfThrottledRequests.ToString(CultureInfo.InvariantCulture));
				}
				else
				{
					ULSEvent.eventWSS_ThrottlingStop.Send(webApplication, SPResource.GetString("ThrottlingIsOffNoLoad", new object[0]), numOfThrottledRequests.ToString(CultureInfo.InvariantCulture));
				}
				SPRequestsProfiler.Local.ResetCumulativeRejectRequestsInCurrentPeriod();
				return;
			}
			if (this.m_InDevelperDebug)
			{
				ULS.SendTraceTag(1667840106U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "Throttling would be stopped if it was turned on.");
			}
		}

		// Token: 0x060149C4 RID: 84420 RVA: 0x007F9284 File Offset: 0x007F7484
		private void UpdateHealthScore(SPSystemPerformanceMonitorCollection serviceMonitors, SPHttpThrottleSettings settings)
		{
			bool flag = !SPKillSwitch.IsActivated(SPPerformanceInspector.SPRetryAfterKillSwitch, "03/23/2018", "Exponential RetryAfter Backoff");
			int num = 0;
			if (flag)
			{
				num = this.m_HealthScore;
			}
			int numberOfSamples = settings.NumberOfSamples;
			int num2 = 0;
			foreach (SPSystemPerformanceMonitor spsystemPerformanceMonitor in serviceMonitors)
			{
				SPSystemPerformanceCounterMonitor spsystemPerformanceCounterMonitor = spsystemPerformanceMonitor as SPSystemPerformanceCounterMonitor;
				if (spsystemPerformanceCounterMonitor != null && this.m_HistoryCounterValues.ContainsKey(spsystemPerformanceCounterMonitor.Name))
				{
					double num4;
					int num3 = this.UpdateHealthScoreForValues(spsystemPerformanceCounterMonitor, this.m_HistoryCounterValues[spsystemPerformanceCounterMonitor.Name], numberOfSamples, out num4);
					if (num3 == 10)
					{
						this.m_ExcessiveMonitors.Add(spsystemPerformanceCounterMonitor);
						this.m_ExcessiveCountersString.Append(string.Format(CultureInfo.InvariantCulture, "{0} {1:F2}", new object[] { spsystemPerformanceCounterMonitor.Name, num4 }));
						this.m_ExcessiveCountersString.Append(" ");
					}
					if (num2 < num3)
					{
						num2 = num3;
					}
					this.m_CounterHealthScore[spsystemPerformanceCounterMonitor] = (double)num3;
					this.m_HealthScore = num2;
				}
			}
			if (this.m_HealthScoreCache != null)
			{
				this.m_HealthScoreCache.PostLocalScore(this.m_HealthScore);
				this.m_HealthScore = Math.Max(this.m_HealthScore, this.m_HealthScoreCache.FetchNonLocalScore());
			}
			if (flag)
			{
				try
				{
					if (this.m_HealthScore != num)
					{
						SPRetryAfterArray.ResetRetryAfterArray(this.m_HealthScore);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36811679U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPServerPerformanceInspector:UpdateHealthScore Cannot Reset RetryAfterArray : HealthScore : {0} {1}", new object[] { this.m_HealthScore, ex.Message });
				}
			}
		}

		// Token: 0x060149C5 RID: 84421 RVA: 0x007F945C File Offset: 0x007F765C
		internal int UpdateHealthScoreForValues(SPSystemPerformanceCounterMonitor monitor, Queue<double> counterValues, int desiredQueueLength, out double emaValue)
		{
			int num = 0;
			emaValue = 0.0;
			if (counterValues.Count >= desiredQueueLength)
			{
				while (counterValues.Count > desiredQueueLength)
				{
					counterValues.Dequeue();
				}
				SPHealthScoreCalculator healthScoreCalculator = monitor.HealthScoreCalculator;
				emaValue = SPPerformanceInspector.GetEMAValue(counterValues);
				if (healthScoreCalculator != null)
				{
					num = healthScoreCalculator.CalculateScore(emaValue);
				}
			}
			return num;
		}

		// Token: 0x060149C6 RID: 84422 RVA: 0x007F94B0 File Offset: 0x007F76B0
		internal static double GetEMAValue(Queue<double> queue)
		{
			double num = 2.0 / (double)(queue.Count + 1);
			double num2 = 1.0 - num;
			double num3 = queue.Peek();
			foreach (double num4 in queue)
			{
				double num5 = num4;
				if (double.IsNaN(num5))
				{
					if (!double.IsNaN(num3))
					{
						num3 = num * num3 + num2 * num3;
					}
				}
				else if (double.IsNaN(num3))
				{
					num3 = num5;
				}
				else
				{
					num3 = num * num5 + num2 * num3;
				}
			}
			return num3;
		}

		// Token: 0x060149C7 RID: 84423 RVA: 0x007F9550 File Offset: 0x007F7750
		public bool IsInThrottling()
		{
			return this.m_PerformThrottle && this.CurrentServerThrottleLevel > SPRequestThrottleLevel.Normal;
		}

		// Token: 0x170062A6 RID: 25254
		// (get) Token: 0x060149C8 RID: 84424 RVA: 0x007F9565 File Offset: 0x007F7765
		public SPRequestThrottleLevel CurrentServerThrottleLevel
		{
			get
			{
				return this.m_ThrottleLevel;
			}
		}

		// Token: 0x060149C9 RID: 84425 RVA: 0x007F9570 File Offset: 0x007F7770
		internal bool ShouldThrottleRequest(HttpRequest request)
		{
			SPRequestThrottleLevel throttleLevel = this.GetThrottleLevel(request);
			return this.CurrentServerThrottleLevel >= throttleLevel;
		}

		// Token: 0x060149CA RID: 84426 RVA: 0x007F9594 File Offset: 0x007F7794
		internal SPRequestThrottleLevel GetThrottleLevel(HttpRequest request)
		{
			SPHttpThrottleSettings httpThrottleSettings = this.HttpThrottleSettings;
			if (httpThrottleSettings == null)
			{
				return SPRequestThrottleLevel.FirstStage;
			}
			SPRequestThrottleLevel sprequestThrottleLevel = SPRequestThrottleLevel.NotSet;
			foreach (SPRequestThrottleClassifier sprequestThrottleClassifier in httpThrottleSettings.ThrottleClassifiers)
			{
				if (sprequestThrottleClassifier.ThrottleLevel < sprequestThrottleLevel && sprequestThrottleClassifier.Match(request))
				{
					sprequestThrottleLevel = sprequestThrottleClassifier.ThrottleLevel;
				}
			}
			if (sprequestThrottleLevel == SPRequestThrottleLevel.NotSet)
			{
				sprequestThrottleLevel = httpThrottleSettings.UnclassifiedRequestThrottleLevel;
			}
			return sprequestThrottleLevel;
		}

		// Token: 0x060149CB RID: 84427 RVA: 0x007F9618 File Offset: 0x007F7818
		internal string GetBusyInfo()
		{
			if (this.m_ExcessiveMonitors.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Server is busy because:\n");
			stringBuilder.Append(this.m_ExcessiveMonitors.ToString());
			return stringBuilder.ToString();
		}

		// Token: 0x060149CC RID: 84428 RVA: 0x007F9664 File Offset: 0x007F7864
		internal static string CreateServerBusyPage(Guid guid)
		{
			return "<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\"><head><meta name=\"GENERATOR\" content=\"Microsoft SharePoint\"/><meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\" /><meta http-equiv=\"Expires\" content=\"0\" /><meta name=\"ROBOTS\" content=\"NOHTMLINDEX\"/><style type=\"text/css\">\r\n                body {\r\n                color:#676767;\r\n                font-family:Verdana,Arial,sans-serif;\r\n                font-size:8pt;\r\n                }\r\n\r\n                body #s4-simple-card-content{\r\n                margin:0px 30px 30px 30px;\r\n                word-wrap:break-word;\r\n                max-width:100%;\r\n                }\r\n\r\n                body #s4-simple-card{\r\n                width:575px;\r\n                margin:100px auto 0px auto;\r\n                background-color:#fafcff;\r\n                border-top:1px solid #e3e8ee;\r\n                border-left:1px solid #d9dde3;\r\n                border-bottom:2px solid #bec2c7;\r\n                border-right:2px solid #d9dde3;\r\n                filter:progid:DXImageTransform.Microsoft.Shadow(color:#edf3f9,strength:5,direction:135);-ms-filter:\"progid:DXImageTransform.Microsoft.Shadow(color:#edf3f9,strength:5,direction:135)\";-moz-box-shadow:#edf3f9 0px 0px 5px 0px;-webkit-box-shadow:0px 0px 5px #edf3f9;box-shadow:0px 0px 5px #edf3f9;\r\n                }\r\n \r\n                body #s4-simple-card-top{\r\n                    height:10px;\r\n                    text-align:right;\r\n                    padding:10px 10px 0px 10px;\r\n                }\r\n                \r\n                div.s4-simple-iconcont{\r\n                    float:left;\r\n                    width:40px;\r\n                    text-align:center;\r\n                    vertical-align:top;\r\n                }\r\n                body #s4-simple-error-content{\r\n                        min-height:100px;\r\n                        margin-bottom:30px;\r\n                }\r\n                body #s4-simple-content{\r\n                    margin-left:70px;\r\n                }\r\n\r\n                body #s4-simple-card h1{\r\n                    font-size:1.7em;\r\n                    font-weight:normal;\r\n                    margin-bottom:25px;\r\n                    padding-top:3px;\r\n                    color:#666;\r\n                }\r\n             </style></head>" + string.Format(SPGlobal.ServerCulture, "<body><div id=\"s4-simple-card\"><div id=\"s4-simple-card-top\"></div><div id=\"s4-simple-card-content\"><div class=\"s4-simple-iconcont\"><img src=\"/_layouts/images/errorIcon.png\" /></div><div id=\"s4-simple-content\"><h1><span id=\"errorPageTitleSpan\" tabindex=\"0\">{0}</span></h1><div id=\"s4-simple-error-content\"><span id=\"ctl00_PlaceHolderMain_LabelMessage\">{1}</span><p><span id=\"ctl00_PlaceHolderMain_RequestGuidText\">{2}:{3}</span></p><p><span id=\"ctl00_PlaceHolderMain_DateTimeText\">{4} {5}</span></p></div></div></div></body></html>", new object[]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode((string)HttpContext.GetGlobalResourceObject("wss", "error_pagetitle", SPGlobal.ServerCulture)),
				SPResource.GetString("HttpServerIsBusyMessage", new object[0]),
				SPResource.GetString("ErrorPageRequestGuid", new object[0]),
				guid.ToString(),
				SPResource.GetString("ErrorPageDateTime", new object[0]),
				DateTime.Now.ToString(SPGlobal.ServerCulture)
			});
		}

		// Token: 0x060149CD RID: 84429 RVA: 0x007F9714 File Offset: 0x007F7914
		internal string CreateDebugPage()
		{
			SPServerPerformanceInspector local = SPServerPerformanceInspector.Local;
			StringBuilder stringBuilder = new StringBuilder(512);
			stringBuilder.Append("<html><body>");
			stringBuilder.Append("<table border=\"1\">");
			stringBuilder.AppendFormat("<tr><th colspan=\"4\"><font color=\"blue\">{0}</font></th></tr>", SPEncode.HtmlEncode("Inspector status"));
			stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\">{1}</th></tr>", SPEncode.HtmlEncode("Perform Throttle"), SPEncode.HtmlEncode(this.HttpThrottleSettings.PerformThrottle.ToString(CultureInfo.InvariantCulture)));
			if (SPWebServiceInstance.LocalContent != null)
			{
				stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\">{1}</th></tr>", SPEncode.HtmlEncode("Disable Throttle Local"), SPEncode.HtmlEncode(SPWebServiceInstance.LocalContent.DisableLocalHttpThrottling.ToString(CultureInfo.InvariantCulture)));
			}
			stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\">{1}</th></tr>", SPEncode.HtmlEncode("Number of Performance Monitors"), SPEncode.HtmlEncode(this.HttpThrottleSettings.GenerateMonitors().Count.ToString(CultureInfo.InvariantCulture)));
			stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\">{1}</th></tr>", SPEncode.HtmlEncode("Last Inspect Time"), SPEncode.HtmlEncode(this.LastInspectTime.ToLongDateString() + " " + this.LastInspectTime.ToLongTimeString()));
			stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\">{1}</th></tr>", SPEncode.HtmlEncode("Refresh interval"), SPEncode.HtmlEncode(this.Interval.ToString(CultureInfo.InvariantCulture)));
			string text = "black";
			if (this.m_ThrottleLevel == SPRequestThrottleLevel.FirstStage)
			{
				text = "yellow";
			}
			else if (this.m_ThrottleLevel == SPRequestThrottleLevel.SecondStage)
			{
				text = "red";
			}
			stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\"><font color=\"{1}\"'>{2}<font></th></tr>", SPEncode.HtmlEncode("CurrentStatus"), text, SPEncode.HtmlEncode(Enum.Format(typeof(SPRequestThrottleLevel), this.CurrentServerThrottleLevel, "G")));
			stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\"><font color=\"{1}\"'>{2}<font></th></tr>", SPEncode.HtmlEncode("HealthScore"), "black", SPEncode.HtmlEncode(this.m_HealthScore.ToString(CultureInfo.InvariantCulture)));
			stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th><th colspan=\"2\"><font color=\"{1}\"'>{2}<font></th></tr>", SPEncode.HtmlEncode("Version"), "black", SPEncode.HtmlEncode(this.HttpThrottleSettings.Version.ToString(CultureInfo.InvariantCulture)));
			stringBuilder.Append("</table>");
			stringBuilder.Append("<br>");
			stringBuilder.Append(this.CreatePerfMonitorTable());
			stringBuilder.Append("<br>");
			stringBuilder.Append(this.CreatedHistoryHealthScoreTable());
			stringBuilder.Append("<br>");
			stringBuilder.Append(this.CreateThrottleClassifiersTable());
			stringBuilder.Append("</body></html>");
			return stringBuilder.ToString();
		}

		// Token: 0x060149CE RID: 84430 RVA: 0x007F99B4 File Offset: 0x007F7BB4
		private string CreatePerfMonitorTable()
		{
			SPSystemPerformanceMonitorCollection spsystemPerformanceMonitorCollection = this.HttpThrottleSettings.GenerateMonitors();
			StringBuilder stringBuilder = new StringBuilder(512);
			stringBuilder.Append("<table border=\"1\">");
			stringBuilder.AppendFormat("<tr><th colspan=\"8\"><font color=\"blue\">{0}</font></th></tr>", SPEncode.HtmlEncode("Performance Monitors"));
			stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode("Name"));
			stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode("Value"));
			stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode("Value mapped Health Score"));
			stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode("Health Score Calculator Data"));
			stringBuilder.Append("</tr>");
			foreach (SPSystemPerformanceMonitor spsystemPerformanceMonitor in spsystemPerformanceMonitorCollection)
			{
				stringBuilder.Append("<tr>");
				stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", spsystemPerformanceMonitor.Name);
				if (spsystemPerformanceMonitor is SPSystemPerformanceCounterMonitor)
				{
					SPSystemPerformanceCounterMonitor spsystemPerformanceCounterMonitor = spsystemPerformanceMonitor as SPSystemPerformanceCounterMonitor;
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<th colspan=\"2\"><font color=\"{0}\"'>{1}<font></th>", new object[]
					{
						(spsystemPerformanceCounterMonitor.HealthScoreCalculator == null) ? "black" : ((spsystemPerformanceCounterMonitor.HealthScoreCalculator.CalculateScore(Convert.ToDouble(spsystemPerformanceCounterMonitor.LastValue, CultureInfo.InvariantCulture)) == 10) ? "red" : "black"),
						Convert.ToDouble(spsystemPerformanceCounterMonitor.LastValue, CultureInfo.InvariantCulture).ToString("F3", CultureInfo.InvariantCulture)
					});
					stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", spsystemPerformanceCounterMonitor.HealthScore.ToString(CultureInfo.InvariantCulture));
					stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", (spsystemPerformanceCounterMonitor.HealthScoreCalculator == null) ? string.Empty : spsystemPerformanceCounterMonitor.HealthScoreCalculator.ToString());
				}
				stringBuilder.Append("</tr>");
			}
			stringBuilder.Append("</table>");
			return stringBuilder.ToString();
		}

		// Token: 0x060149CF RID: 84431 RVA: 0x007F9BC0 File Offset: 0x007F7DC0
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
			foreach (SPRequestThrottleClassifier sprequestThrottleClassifier in this.HttpThrottleSettings.ThrottleClassifiers)
			{
				stringBuilder.Append("<tr>");
				stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(sprequestThrottleClassifier.GetType().Name));
				stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(sprequestThrottleClassifier.ThrottleLevel.ToString()));
				if (sprequestThrottleClassifier is SPHttpUserAgentAndMethodClassifier)
				{
					SPHttpUserAgentAndMethodClassifier sphttpUserAgentAndMethodClassifier = sprequestThrottleClassifier as SPHttpUserAgentAndMethodClassifier;
					stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(string.IsNullOrEmpty(sphttpUserAgentAndMethodClassifier.UserAgent) ? "N/A" : sphttpUserAgentAndMethodClassifier.UserAgent));
					stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(string.IsNullOrEmpty(sphttpUserAgentAndMethodClassifier.HttpMethod) ? "N/A" : sphttpUserAgentAndMethodClassifier.HttpMethod));
					stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(sphttpUserAgentAndMethodClassifier.MatchSetting.ToString()));
				}
				else if (sprequestThrottleClassifier is SPHttpHeaderThrottleClassifier)
				{
					SPHttpHeaderThrottleClassifier sphttpHeaderThrottleClassifier = sprequestThrottleClassifier as SPHttpHeaderThrottleClassifier;
					stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(string.IsNullOrEmpty(sphttpHeaderThrottleClassifier.Header) ? "N/A" : sphttpHeaderThrottleClassifier.Header));
					stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(string.IsNullOrEmpty(sphttpHeaderThrottleClassifier.Value) ? "N/A" : sphttpHeaderThrottleClassifier.Value));
				}
				else if (sprequestThrottleClassifier is SPHttpFileExtensionThrottleClassifier)
				{
					SPHttpFileExtensionThrottleClassifier sphttpFileExtensionThrottleClassifier = sprequestThrottleClassifier as SPHttpFileExtensionThrottleClassifier;
					stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th>", SPEncode.HtmlEncode(string.IsNullOrEmpty(sphttpFileExtensionThrottleClassifier.Extension) ? "N/A" : sphttpFileExtensionThrottleClassifier.Extension));
				}
				stringBuilder.Append("</tr>");
			}
			stringBuilder.Append("</table>");
			return stringBuilder.ToString();
		}

		// Token: 0x060149D0 RID: 84432 RVA: 0x007F9E64 File Offset: 0x007F8064
		private string CreatedHistoryHealthScoreTable()
		{
			StringBuilder stringBuilder = new StringBuilder(512);
			stringBuilder.Append("<table border=\"1\">");
			stringBuilder.AppendFormat("<tr><th colspan=\"20\"><font color=\"blue\">{0}</font></th></tr>", SPEncode.HtmlEncode("Current Counter Health Scores"));
			foreach (KeyValuePair<SPSystemPerformanceCounterMonitor, double> keyValuePair in this.m_CounterHealthScore)
			{
				stringBuilder.AppendFormat("<tr><th colspan=\"2\">{0}</th>", keyValuePair.Key.Name);
				stringBuilder.AppendFormat("<th colspan=\"2\">{0}</th></tr>", keyValuePair.Value);
			}
			stringBuilder.Append("</table><br>");
			stringBuilder.Append("<table border=\"1\"><tr>");
			stringBuilder.AppendFormat("<th colspan=\"1\"><font color=\"blue\">{0}</font></th>", SPEncode.HtmlEncode("Counter"));
			stringBuilder.AppendFormat("<th colspan=\"1\"><font color=\"blue\">{0}</font></th>", SPEncode.HtmlEncode("EMA Value"));
			stringBuilder.AppendFormat("<th colspan=\"12\"><font color=\"blue\">{0}</font></th></tr>", SPEncode.HtmlEncode("History Counter Values"));
			foreach (KeyValuePair<string, Queue<double>> keyValuePair2 in this.m_HistoryCounterValues)
			{
				stringBuilder.AppendFormat("<tr><th>{0}</th>", keyValuePair2.Key);
				stringBuilder.AppendFormat("<th>{0}</th>", SPPerformanceInspector.GetEMAValue(keyValuePair2.Value));
				double[] array = keyValuePair2.Value.ToArray();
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

		// Token: 0x0400D70D RID: 55053
		private const string ThrottlePageHeader = "<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\"><head><meta name=\"GENERATOR\" content=\"Microsoft SharePoint\"/><meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\" /><meta http-equiv=\"Expires\" content=\"0\" /><meta name=\"ROBOTS\" content=\"NOHTMLINDEX\"/><style type=\"text/css\">\r\n                body {\r\n                color:#676767;\r\n                font-family:Verdana,Arial,sans-serif;\r\n                font-size:8pt;\r\n                }\r\n\r\n                body #s4-simple-card-content{\r\n                margin:0px 30px 30px 30px;\r\n                word-wrap:break-word;\r\n                max-width:100%;\r\n                }\r\n\r\n                body #s4-simple-card{\r\n                width:575px;\r\n                margin:100px auto 0px auto;\r\n                background-color:#fafcff;\r\n                border-top:1px solid #e3e8ee;\r\n                border-left:1px solid #d9dde3;\r\n                border-bottom:2px solid #bec2c7;\r\n                border-right:2px solid #d9dde3;\r\n                filter:progid:DXImageTransform.Microsoft.Shadow(color:#edf3f9,strength:5,direction:135);-ms-filter:\"progid:DXImageTransform.Microsoft.Shadow(color:#edf3f9,strength:5,direction:135)\";-moz-box-shadow:#edf3f9 0px 0px 5px 0px;-webkit-box-shadow:0px 0px 5px #edf3f9;box-shadow:0px 0px 5px #edf3f9;\r\n                }\r\n \r\n                body #s4-simple-card-top{\r\n                    height:10px;\r\n                    text-align:right;\r\n                    padding:10px 10px 0px 10px;\r\n                }\r\n                \r\n                div.s4-simple-iconcont{\r\n                    float:left;\r\n                    width:40px;\r\n                    text-align:center;\r\n                    vertical-align:top;\r\n                }\r\n                body #s4-simple-error-content{\r\n                        min-height:100px;\r\n                        margin-bottom:30px;\r\n                }\r\n                body #s4-simple-content{\r\n                    margin-left:70px;\r\n                }\r\n\r\n                body #s4-simple-card h1{\r\n                    font-size:1.7em;\r\n                    font-weight:normal;\r\n                    margin-bottom:25px;\r\n                    padding-top:3px;\r\n                    color:#666;\r\n                }\r\n             </style></head>";

		// Token: 0x0400D70E RID: 55054
		private const string ThrottlePageOutput = "<body><div id=\"s4-simple-card\"><div id=\"s4-simple-card-top\"></div><div id=\"s4-simple-card-content\"><div class=\"s4-simple-iconcont\"><img src=\"/_layouts/images/errorIcon.png\" /></div><div id=\"s4-simple-content\"><h1><span id=\"errorPageTitleSpan\" tabindex=\"0\">{0}</span></h1><div id=\"s4-simple-error-content\"><span id=\"ctl00_PlaceHolderMain_LabelMessage\">{1}</span><p><span id=\"ctl00_PlaceHolderMain_RequestGuidText\">{2}:{3}</span></p><p><span id=\"ctl00_PlaceHolderMain_DateTimeText\">{4} {5}</span></p></div></div></div></body></html>";

		// Token: 0x0400D70F RID: 55055
		private static Dictionary<Guid, SPPerformanceInspector> m_CachedInpsectors = new Dictionary<Guid, SPPerformanceInspector>();

		// Token: 0x0400D710 RID: 55056
		private SPSystemPerformanceMonitorCollection m_ExcessiveMonitors = new SPSystemPerformanceMonitorCollection();

		// Token: 0x0400D711 RID: 55057
		private Thread m_Thread;

		// Token: 0x0400D712 RID: 55058
		private int m_SleepInterval = 5000;

		// Token: 0x0400D713 RID: 55059
		private DateTime m_LastInspectTime = DateTime.MinValue;

		// Token: 0x0400D714 RID: 55060
		private SPWebApplication m_WebApplication;

		// Token: 0x0400D715 RID: 55061
		private bool m_InDevelperDebug;

		// Token: 0x0400D716 RID: 55062
		private bool m_InspectFromOtherProcess;

		// Token: 0x0400D717 RID: 55063
		private SPRequestThrottleLevel m_ThrottleLevel;

		// Token: 0x0400D718 RID: 55064
		private DateTime m_ThrottlingStartTime = DateTime.MinValue;

		// Token: 0x0400D719 RID: 55065
		private Dictionary<string, Queue<double>> m_HistoryCounterValues = new Dictionary<string, Queue<double>>();

		// Token: 0x0400D71A RID: 55066
		private Dictionary<SPSystemPerformanceCounterMonitor, double> m_CounterHealthScore = new Dictionary<SPSystemPerformanceCounterMonitor, double>();

		// Token: 0x0400D71B RID: 55067
		private int m_HealthScore;

		// Token: 0x0400D71C RID: 55068
		private bool m_PerformThrottle;

		// Token: 0x0400D71D RID: 55069
		private StringBuilder m_ExcessiveCountersString = new StringBuilder();

		// Token: 0x0400D71E RID: 55070
		private bool m_LoadHealthScoreFromRegKey;

		// Token: 0x0400D71F RID: 55071
		private int m_RegKeyHealthScore;

		// Token: 0x0400D720 RID: 55072
		private SPPerformanceInspector.SPHealthScoreCache m_HealthScoreCache;

		// Token: 0x0400D721 RID: 55073
		private static readonly Guid SPRetryAfterKillSwitch = new Guid("80b4c7a8-5529-429d-8673-642103a315ec");

		// Token: 0x020020CB RID: 8395
		private class SPHealthScoreCache
		{
			// Token: 0x060149D2 RID: 84434 RVA: 0x007FA05B File Offset: 0x007F825B
			internal SPHealthScoreCache(TimeSpan timeToLive)
			{
				this.m_timeToLive = timeToLive;
			}

			// Token: 0x060149D3 RID: 84435 RVA: 0x007FA06C File Offset: 0x007F826C
			private static void InitCore(object state)
			{
				try
				{
					if (!SPPerformanceInspector.SPHealthScoreCache.UseFarmHealthScore)
					{
						ULS.SendTraceTag(7458964U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPHealthScoreCache is not enabled.");
					}
					else if (SPPerformanceInspector.SPHealthScoreCache.s_healthScoreCacheCore == null)
					{
						ULS.SendTraceTag(6907939U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPHealthScoreCache.InitCore Start");
						SPPerformanceInspector.SPHealthScoreCache.SPHealthScoreCacheCore sphealthScoreCacheCore = new SPPerformanceInspector.SPHealthScoreCache.SPHealthScoreCacheCore();
						SPPerformanceInspector.SPHealthScoreCache.s_healthScoreCacheCore = sphealthScoreCacheCore;
						ULS.SendTraceTag(6907968U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPHealthScoreCache.InitCore End");
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6907969U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "SPHealthScoreCache.InitCore Error: {0}", new object[] { ex });
					SPPerformanceInspector.SPHealthScoreCache.s_initCoreTimer.Change(60000, -1);
				}
			}

			// Token: 0x170062A7 RID: 25255
			// (get) Token: 0x060149D4 RID: 84436 RVA: 0x007FA124 File Offset: 0x007F8324
			private static bool UseFarmHealthScore
			{
				get
				{
					bool flag = false;
					SPFarm local = SPFarm.Local;
					if (local != null && local.Properties.ContainsKey("FarmHealthScoreEnabled") && local.Properties["FarmHealthScoreEnabled"].GetType() == typeof(bool))
					{
						flag = (bool)local.Properties["FarmHealthScoreEnabled"];
					}
					return flag;
				}
			}

			// Token: 0x170062A8 RID: 25256
			// (get) Token: 0x060149D5 RID: 84437 RVA: 0x007FA191 File Offset: 0x007F8391
			private SPPerformanceInspector.SPHealthScoreCache.SPHealthScoreCacheCore HealthScoreCacheCore
			{
				get
				{
					if (!SPPerformanceInspector.SPHealthScoreCache.UseFarmHealthScore)
					{
						return null;
					}
					return SPPerformanceInspector.SPHealthScoreCache.s_healthScoreCacheCore;
				}
			}

			// Token: 0x060149D6 RID: 84438 RVA: 0x007FA1A4 File Offset: 0x007F83A4
			internal void PostLocalScore(int value)
			{
				SPPerformanceInspector.SPHealthScoreCache.SPHealthScoreCacheCore healthScoreCacheCore = this.HealthScoreCacheCore;
				if (healthScoreCacheCore != null)
				{
					healthScoreCacheCore.PostLocalScore(value, this.m_timeToLive);
				}
			}

			// Token: 0x060149D7 RID: 84439 RVA: 0x007FA1C8 File Offset: 0x007F83C8
			internal int FetchNonLocalScore()
			{
				int num = 0;
				SPPerformanceInspector.SPHealthScoreCache.SPHealthScoreCacheCore healthScoreCacheCore = this.HealthScoreCacheCore;
				if (healthScoreCacheCore != null)
				{
					num = healthScoreCacheCore.FetchNonLocalScore();
				}
				return num;
			}

			// Token: 0x0400D722 RID: 55074
			private static SPPerformanceInspector.SPHealthScoreCache.SPHealthScoreCacheCore s_healthScoreCacheCore;

			// Token: 0x0400D723 RID: 55075
			private static Timer s_initCoreTimer = new Timer(new TimerCallback(SPPerformanceInspector.SPHealthScoreCache.InitCore), null, 0, -1);

			// Token: 0x0400D724 RID: 55076
			private TimeSpan m_timeToLive;

			// Token: 0x020020CC RID: 8396
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			internal class SPHealthScoreCacheCore : SPDistributedCache
			{
				// Token: 0x060149D9 RID: 84441 RVA: 0x007FA204 File Offset: 0x007F8404
				public SPHealthScoreCacheCore()
					: base("SPHealthScoreCache", TimeSpan.FromMinutes(2.0), SPDistributedCacheContainerType.DistributedHealthScoreCache, false)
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
						int num = 0;
						while (num < environmentVariable.Length && char.IsLetter(environmentVariable[num]))
						{
							num++;
						}
						if (num > 1 && num < environmentVariable.Length)
						{
							string text = environmentVariable.Substring(0, num).ToUpperInvariant();
							ULS.SendTraceTag(6907933U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPO Role identified as '{0}'", new object[] { text }));
							stringBuilder = stringBuilder.Insert(0, text);
							stringBuilder = stringBuilder.Insert(text.Length, '-');
						}
					}
					for (int i = 0; i < stringBuilder.Length; i++)
					{
						if (!char.IsLetterOrDigit(stringBuilder[i]) && stringBuilder[i] != '-')
						{
							stringBuilder[i] = '-';
						}
					}
					this.m_regionName = stringBuilder.ToString().ToUpperInvariant();
				}

				// Token: 0x170062A9 RID: 25257
				// (get) Token: 0x060149DA RID: 84442 RVA: 0x007FA33B File Offset: 0x007F853B
				internal override Type ClassType
				{
					get
					{
						return base.GetType();
					}
				}

				// Token: 0x170062AA RID: 25258
				// (get) Token: 0x060149DB RID: 84443 RVA: 0x007FA343 File Offset: 0x007F8543
				private string KeyName
				{
					get
					{
						return Environment.GetEnvironmentVariable("COMPUTERNAME");
					}
				}

				// Token: 0x170062AB RID: 25259
				// (get) Token: 0x060149DC RID: 84444 RVA: 0x007FA34F File Offset: 0x007F854F
				private string RegionName
				{
					get
					{
						return this.m_regionName;
					}
				}

				// Token: 0x060149DD RID: 84445 RVA: 0x007FA358 File Offset: 0x007F8558
				private void EnsureRegion()
				{
					try
					{
						this.CreateRegion(this.RegionName);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6907934U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "SPHealthScoreCacheCore.EnsureRegion Error: {0}", new object[] { ex });
					}
				}

				// Token: 0x060149DE RID: 84446 RVA: 0x007FA3AC File Offset: 0x007F85AC
				internal void PostLocalScore(int healthScore, TimeSpan timeToLive)
				{
					try
					{
						this.EnsureRegion();
						string keyName = this.KeyName;
						this.Put(keyName, healthScore, timeToLive, this.RegionName);
						ULS.SendTraceTag(6907935U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPHealthScoreCacheCore.PostLocalScore Posted: {0}", new object[] { healthScore });
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6907936U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "SPHealthScoreCacheCore.PostLocalScore Error: {0}", new object[] { ex });
					}
				}

				// Token: 0x060149DF RID: 84447 RVA: 0x007FA43C File Offset: 0x007F863C
				internal int FetchNonLocalScore()
				{
					int num = 0;
					try
					{
						double num2 = 0.0;
						int num3 = 0;
						IEnumerable<KeyValuePair<string, int>> objectsInRegion = this.GetObjectsInRegion<int>(this.RegionName);
						string keyName = this.KeyName;
						foreach (KeyValuePair<string, int> keyValuePair in objectsInRegion)
						{
							if (!keyValuePair.Key.Equals(keyName, StringComparison.Ordinal))
							{
								num2 += (double)keyValuePair.Value;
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
						ULS.SendTraceTag(6907937U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPHealthScoreCacheCore.FetchNonLocalScore Fetched: {0}", new object[] { num });
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6907938U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "SPHealthScoreCacheCore.FetchNonLocalScore Error: {0}", new object[] { ex });
					}
					return num;
				}

				// Token: 0x0400D725 RID: 55077
				private const int DefaultExpirationMinutes = 2;

				// Token: 0x0400D726 RID: 55078
				private readonly string m_regionName;
			}
		}
	}
}
