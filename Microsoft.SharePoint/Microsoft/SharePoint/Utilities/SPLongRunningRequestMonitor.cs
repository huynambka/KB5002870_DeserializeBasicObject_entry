using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200206C RID: 8300
	internal static class SPLongRunningRequestMonitor
	{
		// Token: 0x170061CF RID: 25039
		// (get) Token: 0x0601466F RID: 83567 RVA: 0x007E4BFC File Offset: 0x007E2DFC
		private static string ProcessName
		{
			get
			{
				return SPSecurity.ProcessName;
			}
		}

		// Token: 0x170061D0 RID: 25040
		// (get) Token: 0x06014670 RID: 83568 RVA: 0x007E4C04 File Offset: 0x007E2E04
		private static string AppPoolName
		{
			get
			{
				string text = string.Empty;
				if (!SPSecurity.CurrentProcessIsWebServer())
				{
					text = string.Empty;
				}
				else
				{
					text = SPUtility.GetApplicationPoolName();
					if (text == null)
					{
						text = string.Empty;
					}
				}
				return text;
			}
		}

		// Token: 0x170061D1 RID: 25041
		// (get) Token: 0x06014671 RID: 83569 RVA: 0x007E4C44 File Offset: 0x007E2E44
		private static string AppDomainBaseDirectory
		{
			get
			{
				string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
				if (string.IsNullOrEmpty(baseDirectory))
				{
					return string.Empty;
				}
				return baseDirectory.Split(new char[] { '\\' }).LastOrDefault<string>((string x) => !string.IsNullOrEmpty(x));
			}
		}

		// Token: 0x170061D2 RID: 25042
		// (get) Token: 0x06014672 RID: 83570 RVA: 0x007E4CA0 File Offset: 0x007E2EA0
		private static string LogDirectory
		{
			get
			{
				if (string.IsNullOrEmpty(SPLongRunningRequestMonitor.s_LogDirectory))
				{
					string text = null;
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", false))
					{
						if (registryKey != null)
						{
							string text2 = registryKey.GetValue("LogDir") as string;
							if (text2 != null)
							{
								text = text2;
							}
						}
					}
					text = text ?? Environment.GetEnvironmentVariable("CommonProgramFiles");
					SPLongRunningRequestMonitor.s_LogDirectory = Path.Combine(text, "LongRunningRequestLogs");
				}
				if (!Directory.Exists(SPLongRunningRequestMonitor.s_LogDirectory))
				{
					Directory.CreateDirectory(SPLongRunningRequestMonitor.s_LogDirectory);
				}
				return SPLongRunningRequestMonitor.s_LogDirectory;
			}
		}

		// Token: 0x170061D3 RID: 25043
		// (get) Token: 0x06014673 RID: 83571 RVA: 0x007E4D40 File Offset: 0x007E2F40
		private static string LogFilePath
		{
			get
			{
				string text = string.Format(CultureInfo.InvariantCulture, "LongRunningRequests_{0}_{1}_{2}.xml", new object[]
				{
					SPLongRunningRequestMonitor.ProcessName,
					SPLongRunningRequestMonitor.AppPoolName.Replace(" ", string.Empty),
					SPLongRunningRequestMonitor.AppDomainBaseDirectory
				});
				return Path.Combine(SPLongRunningRequestMonitor.LogDirectory, text);
			}
		}

		// Token: 0x170061D4 RID: 25044
		// (get) Token: 0x06014674 RID: 83572 RVA: 0x007E4D98 File Offset: 0x007E2F98
		private static string TempLogFilePath
		{
			get
			{
				string text = Path.Combine(Environment.GetEnvironmentVariable("TEMP"), string.Format(CultureInfo.InvariantCulture, "Inflight_{0}.xml", new object[] { Guid.NewGuid() }));
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				return text;
			}
		}

		// Token: 0x170061D5 RID: 25045
		// (get) Token: 0x06014675 RID: 83573 RVA: 0x007E4DE8 File Offset: 0x007E2FE8
		private static bool LongRunningRequestMonitorEnabled
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<bool>("EnableLongRunningRequestMonitor", true);
			}
		}

		// Token: 0x170061D6 RID: 25046
		// (get) Token: 0x06014676 RID: 83574 RVA: 0x007E4DF5 File Offset: 0x007E2FF5
		private static int LongRunningRequestMonitorIntervalInSeconds
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<int>("LongRunningRequestMonitorIntervalInSeconds", 20);
			}
		}

		// Token: 0x170061D7 RID: 25047
		// (get) Token: 0x06014677 RID: 83575 RVA: 0x007E4E03 File Offset: 0x007E3003
		private static int LongRunningRequestMonitorThresholdInMilliseconds
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<int>("LongRunningRequestMonitorThresholdInMilliseconds", 30000);
			}
		}

		// Token: 0x06014678 RID: 83576 RVA: 0x007E4E14 File Offset: 0x007E3014
		internal static void Initialize()
		{
			if (!SPLongRunningRequestMonitor.s_OneTimeInit)
			{
				bool flag = false;
				using (new SPLoggingLockTag(7701017U, SPLongRunningRequestMonitor.s_InspectorInitializedSyncObject))
				{
					if (!SPLongRunningRequestMonitor.s_OneTimeInit && !SPLongRunningRequestMonitor.s_IsIniting)
					{
						flag = true;
						SPLongRunningRequestMonitor.s_IsIniting = true;
					}
				}
				if (flag)
				{
					try
					{
						if (SPGlobal.IsSPO)
						{
							SPLongRunningRequestMonitor.StartBackGroundThread();
						}
						SPLongRunningRequestMonitor.s_OneTimeInit = true;
					}
					finally
					{
						SPLongRunningRequestMonitor.s_IsIniting = false;
					}
				}
			}
		}

		// Token: 0x06014679 RID: 83577 RVA: 0x007E4E98 File Offset: 0x007E3098
		private static void StartBackGroundThread()
		{
			if (!SPLongRunningRequestMonitor.ProcessName.StartsWith("w3wp", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(7701018U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skip starting long running request monitoring in {0} process", new object[] { SPLongRunningRequestMonitor.ProcessName });
				return;
			}
			SPLongRunningRequestMonitor.s_Thread = new Thread(new ThreadStart(SPLongRunningRequestMonitor.MonitorLongRunningRequests));
			SPLongRunningRequestMonitor.s_Thread.Name = "SPLongRunningRequestMonitor";
			SPLongRunningRequestMonitor.s_Thread.IsBackground = true;
			SPLongRunningRequestMonitor.s_Thread.Start();
		}

		// Token: 0x0601467A RID: 83578 RVA: 0x007E4F1C File Offset: 0x007E311C
		internal static void MonitorLongRunningRequests()
		{
			bool flag = false;
			for (;;)
			{
				DateTime utcNow = DateTime.UtcNow;
				try
				{
					if (object.Equals(Guid.Empty, ULS.CorrelationGet()))
					{
						ULS.CorrelationStart();
						flag = true;
					}
					if (SPLongRunningRequestMonitor.LongRunningRequestMonitorEnabled)
					{
						using (new SPTaskUsageMonitoredScope(null, "Long Running Request Monitoring"))
						{
							HashSet<SPRequestUsageMonitoredScope> hashSet = SPLongRunningRequestMonitor.CollectLongRunningRequests();
							SPLongRunningRequestMonitor.LogDataToFile(hashSet);
							SPLongRunningRequestMonitor.LogDataToULS(hashSet);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7701019U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Long Running Request Monitor encountered error: {0}", new object[] { ex });
				}
				finally
				{
					int num = 30;
					try
					{
						if (flag)
						{
							ULS.CorrelationEnd();
							flag = false;
						}
						num = SPLongRunningRequestMonitor.LongRunningRequestMonitorIntervalInSeconds - (int)(DateTime.UtcNow - utcNow).TotalSeconds % SPLongRunningRequestMonitor.LongRunningRequestMonitorIntervalInSeconds;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(8999907U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "MonitorLongRunningRequests::finally() encountered error: {0}", new object[] { ex2 });
					}
					Thread.Sleep(num * 1000);
				}
			}
		}

		// Token: 0x0601467B RID: 83579 RVA: 0x007E5058 File Offset: 0x007E3258
		private static HashSet<SPRequestUsageMonitoredScope> CollectLongRunningRequests()
		{
			int num = 0;
			int longRunningRequestMonitorThresholdInMilliseconds = SPLongRunningRequestMonitor.LongRunningRequestMonitorThresholdInMilliseconds;
			HashSet<SPRequestUsageMonitoredScope> hashSet = new HashSet<SPRequestUsageMonitoredScope>();
			foreach (KeyValuePair<Guid, SPMonitoredScope> keyValuePair in SPMonitoredScope.s_GlobalCurrentScopes)
			{
				try
				{
					SPRequestUsageMonitoredScope requestUsageMonitoredScope = SPLongRunningRequestMonitor.GetRequestUsageMonitoredScope(keyValuePair.Value);
					if (requestUsageMonitoredScope != null && !requestUsageMonitoredScope.Disposed && (double)requestUsageMonitoredScope.m_ExecutionTime.Value > (double)longRunningRequestMonitorThresholdInMilliseconds)
					{
						hashSet.Add(requestUsageMonitoredScope);
					}
					num++;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7701020U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Failure is encountered while looping through Monitored Scope cache, Exception: {0}", new object[] { ex });
				}
			}
			ULS.SendTraceTag(7701021U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Completed collecting long running request usage monitored scopes. Total monitored scopes in global cache: {0} ; Total long running request usage monitored scopes: {1}", new object[]
			{
				num,
				hashSet.Count<SPRequestUsageMonitoredScope>()
			});
			return hashSet;
		}

		// Token: 0x0601467C RID: 83580 RVA: 0x007E5160 File Offset: 0x007E3360
		internal static SPRequestUsageMonitoredScope GetRequestUsageMonitoredScope(SPMonitoredScope currentScope)
		{
			SPRequestUsageMonitoredScope sprequestUsageMonitoredScope = null;
			for (SPMonitoredScope spmonitoredScope = currentScope; spmonitoredScope != null; spmonitoredScope = spmonitoredScope.Parent)
			{
				if (spmonitoredScope.GetType() == typeof(SPRequestUsageMonitoredScope))
				{
					sprequestUsageMonitoredScope = spmonitoredScope as SPRequestUsageMonitoredScope;
					break;
				}
			}
			return sprequestUsageMonitoredScope;
		}

		// Token: 0x0601467D RID: 83581 RVA: 0x007E51A0 File Offset: 0x007E33A0
		private static XElement RequestToXml(SPMonitoredScope scope)
		{
			if (scope == null)
			{
				return null;
			}
			XElement xelement = null;
			try
			{
				SPRequestUsageMonitoredScope sprequestUsageMonitoredScope = scope as SPRequestUsageMonitoredScope;
				string text = ((scope.m_ExecutionTime == null) ? string.Empty : Convert.ToInt64(scope.m_ExecutionTime.Value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
				string text2 = ((scope.m_ExecutionTime == null) ? string.Empty : scope.m_ExecutionTime.StartTime.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture));
				string text3 = ((scope.m_CPUCycleCounter == null) ? string.Empty : scope.m_CPUCycleCounter.ValueInMS.ToString());
				string text4 = sprequestUsageMonitoredScope.IisLatency.ToString(CultureInfo.InvariantCulture);
				string text5 = ((scope.m_MemoryCounter == null) ? string.Empty : scope.m_MemoryCounter.ManagedBytes.ToString(CultureInfo.InvariantCulture));
				string text6 = ((scope.m_MemoryCounter == null) ? string.Empty : scope.m_MemoryCounter.ManagedBytesLOH.ToString(CultureInfo.InvariantCulture));
				string text7 = ((scope.m_SqlQueryCounter == null) ? string.Empty : scope.m_SqlQueryCounter.Value.ToString());
				string text8 = ((scope.m_SqlQueryCounter == null) ? string.Empty : scope.m_SqlQueryCounter.TotalDuration.ToString(CultureInfo.InvariantCulture));
				SPServiceCallCounter monitor = scope.GetMonitor<SPServiceCallCounter>();
				string text9 = ((monitor == null) ? string.Empty : monitor.Value.ToString());
				string text10 = ((monitor == null) ? string.Empty : monitor.TotalDuration.ToString(CultureInfo.InvariantCulture));
				string text11 = ((sprequestUsageMonitoredScope.UserAddress == null) ? string.Empty : sprequestUsageMonitoredScope.UserAddress.ToString());
				xelement = new XElement("LongRunningRequest", new object[]
				{
					new XAttribute("Name", scope.Name),
					new XAttribute("CorrelationId", scope.Id),
					new XAttribute("StartTimeUtc", text2),
					new XAttribute("Duration", text),
					new XAttribute("IisLatency", text4),
					new XAttribute("CPUDuration", text3),
					new XAttribute("ManagedMemoryBytes", text5),
					new XAttribute("ManagedMemoryBytesLOH", text6),
					new XAttribute("QueryCount", text7),
					new XAttribute("QueryDurationSum", text8),
					new XAttribute("ServiceCallCount", text9),
					new XAttribute("ServiceCallDurationSum", text10),
					new XAttribute("UserAddress", text11)
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7701022U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure encountered when serializing request usage monitored scope data to xml, Exception: {0}", new object[] { ex });
			}
			return xelement;
		}

		// Token: 0x0601467E RID: 83582 RVA: 0x007E54E0 File Offset: 0x007E36E0
		private static void LogDataToULS(HashSet<SPRequestUsageMonitoredScope> requestScopes)
		{
			try
			{
				if (requestScopes == null || requestScopes.Count == 0)
				{
					ULS.SendTraceTag(7701023U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "No Requests to log in ULS.");
				}
				else
				{
					XElement xelement = new XElement("LongRunningRequestMonitoring", new object[]
					{
						new XAttribute("SlowRequestCount", requestScopes.Count),
						new XAttribute("ProcessName", SPLongRunningRequestMonitor.ProcessName),
						new XAttribute("AppPoolName", SPLongRunningRequestMonitor.AppPoolName),
						new XAttribute("ProcessId", Process.GetCurrentProcess().Id),
						new XAttribute("AppDomainId", AppDomain.CurrentDomain.Id),
						new XAttribute("AppDomainBaseDirectory", SPLongRunningRequestMonitor.AppDomainBaseDirectory)
					});
					string text = xelement.ToString(SaveOptions.DisableFormatting);
					ULS.SendTraceTag(7701024U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
					foreach (SPRequestUsageMonitoredScope sprequestUsageMonitoredScope in requestScopes)
					{
						XElement xelement2 = SPLongRunningRequestMonitor.RequestToXml(sprequestUsageMonitoredScope);
						if (xelement2 != null)
						{
							text = xelement2.ToString(SaveOptions.DisableFormatting);
							if (!string.IsNullOrEmpty(text))
							{
								ULS.SendTraceTag(7701025U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
							}
						}
					}
					ULS.SendTraceTag(7701026U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully logged long running request data.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7701027U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure encountered when logging long running request data, exception: {0}", new object[] { ex });
			}
		}

		// Token: 0x0601467F RID: 83583 RVA: 0x007E56C8 File Offset: 0x007E38C8
		private static void LogDataToFile(HashSet<SPRequestUsageMonitoredScope> requestScopes)
		{
			string text = null;
			try
			{
				text = SPLongRunningRequestMonitor.TempLogFilePath;
				using (FileStream fileStream = new FileStream(text, FileMode.Create))
				{
					using (StreamWriter streamWriter = new StreamWriter(fileStream))
					{
						object[] array = new object[1];
						object[] array2 = array;
						int num = 0;
						XName xname = "LongRunningRequests";
						object[] array3 = new object[7];
						array3[0] = new XAttribute("LogTimeUtc", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
						array3[1] = new XAttribute("ProcessName", SPLongRunningRequestMonitor.ProcessName);
						array3[2] = new XAttribute("AppPoolName", SPLongRunningRequestMonitor.AppPoolName);
						array3[3] = new XAttribute("ProcId", Process.GetCurrentProcess().Id);
						array3[4] = new XAttribute("AppDomainId", AppDomain.CurrentDomain.Id);
						array3[5] = new XAttribute("AppDomainBaseDirectory", SPLongRunningRequestMonitor.AppDomainBaseDirectory);
						array3[6] = requestScopes.Select<SPRequestUsageMonitoredScope, XElement>((SPRequestUsageMonitoredScope scope) => SPLongRunningRequestMonitor.RequestToXml(scope));
						array2[num] = new XElement(xname, array3);
						XDocument xdocument = new XDocument(array);
						xdocument.Save(streamWriter);
						streamWriter.Flush();
					}
				}
				ULS.SendTraceTag(7701056U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Successfully logged long running request data to {0}", new object[] { text });
				File.Copy(text, SPLongRunningRequestMonitor.LogFilePath, true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7701057U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure encountered when logging long running request data to {0}, Exception: {1}", new object[]
				{
					SPLongRunningRequestMonitor.LogFilePath,
					ex
				});
			}
			if (File.Exists(text))
			{
				try
				{
					File.Delete(text);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(7701058U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Failure encountered when deleting temp log file: {0}, Exception: {1}", new object[] { text, ex2 });
				}
			}
		}

		// Token: 0x0400D57B RID: 54651
		private const string s_ULSLogLocation = "LogDir";

		// Token: 0x0400D57C RID: 54652
		private const string s_LogFolder = "LongRunningRequestLogs";

		// Token: 0x0400D57D RID: 54653
		private const string s_logFileNameTemplate = "LongRunningRequests_{0}_{1}_{2}.xml";

		// Token: 0x0400D57E RID: 54654
		private const int SPLongRunningRequestMonitorDefaultIntervalInSeconds = 20;

		// Token: 0x0400D57F RID: 54655
		private const int SPLongRunningRequestMonitorDefaultThresholdInMilliseconds = 30000;

		// Token: 0x0400D580 RID: 54656
		private static Thread s_Thread;

		// Token: 0x0400D581 RID: 54657
		private static object s_InspectorInitializedSyncObject = new object();

		// Token: 0x0400D582 RID: 54658
		private static bool s_OneTimeInit = false;

		// Token: 0x0400D583 RID: 54659
		private static bool s_IsIniting = false;

		// Token: 0x0400D584 RID: 54660
		private static string s_LogDirectory = null;
	}
}
