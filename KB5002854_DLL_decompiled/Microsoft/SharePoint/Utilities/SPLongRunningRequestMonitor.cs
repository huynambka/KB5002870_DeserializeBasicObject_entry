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

namespace Microsoft.SharePoint.Utilities;

internal static class SPLongRunningRequestMonitor
{
	private const string s_ULSLogLocation = "LogDir";

	private const string s_LogFolder = "LongRunningRequestLogs";

	private const string s_logFileNameTemplate = "LongRunningRequests_{0}_{1}_{2}.xml";

	private const int SPLongRunningRequestMonitorDefaultIntervalInSeconds = 20;

	private const int SPLongRunningRequestMonitorDefaultThresholdInMilliseconds = 30000;

	private static Thread s_Thread;

	private static object s_InspectorInitializedSyncObject = new object();

	private static bool s_OneTimeInit = false;

	private static bool s_IsIniting = false;

	private static string s_LogDirectory = null;

	private static string ProcessName => SPSecurity.ProcessName;

	private static string AppPoolName
	{
		get
		{
			string empty = string.Empty;
			if (!SPSecurity.CurrentProcessIsWebServer())
			{
				empty = string.Empty;
			}
			else
			{
				empty = SPUtility.GetApplicationPoolName();
				if (empty == null)
				{
					empty = string.Empty;
				}
			}
			return empty;
		}
	}

	private static string AppDomainBaseDirectory
	{
		get
		{
			string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
			if (string.IsNullOrEmpty(baseDirectory))
			{
				return string.Empty;
			}
			return baseDirectory.Split('\\').LastOrDefault((string x) => !string.IsNullOrEmpty(x));
		}
	}

	private static string LogDirectory
	{
		get
		{
			if (string.IsNullOrEmpty(s_LogDirectory))
			{
				string text = null;
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", writable: false))
				{
					if (registryKey != null && registryKey.GetValue("LogDir") is string text2)
					{
						text = text2;
					}
				}
				text = text ?? Environment.GetEnvironmentVariable("CommonProgramFiles");
				s_LogDirectory = Path.Combine(text, "LongRunningRequestLogs");
			}
			if (!Directory.Exists(s_LogDirectory))
			{
				Directory.CreateDirectory(s_LogDirectory);
			}
			return s_LogDirectory;
		}
	}

	private static string LogFilePath
	{
		get
		{
			string path = string.Format(CultureInfo.InvariantCulture, "LongRunningRequests_{0}_{1}_{2}.xml", new object[3]
			{
				ProcessName,
				AppPoolName.Replace(" ", string.Empty),
				AppDomainBaseDirectory
			});
			return Path.Combine(LogDirectory, path);
		}
	}

	private static string TempLogFilePath
	{
		get
		{
			string text = Path.Combine(Environment.GetEnvironmentVariable("TEMP"), string.Format(CultureInfo.InvariantCulture, "Inflight_{0}.xml", new object[1] { Guid.NewGuid() }));
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			return text;
		}
	}

	private static bool LongRunningRequestMonitorEnabled => SPMemoryInspector.GetServerProperty("EnableLongRunningRequestMonitor", defaultValue: true);

	private static int LongRunningRequestMonitorIntervalInSeconds => SPMemoryInspector.GetServerProperty("LongRunningRequestMonitorIntervalInSeconds", 20);

	private static int LongRunningRequestMonitorThresholdInMilliseconds => SPMemoryInspector.GetServerProperty("LongRunningRequestMonitorThresholdInMilliseconds", 30000);

	internal static void Initialize()
	{
		if (s_OneTimeInit)
		{
			return;
		}
		bool flag = false;
		using (new SPLoggingLockTag(7701017u, s_InspectorInitializedSyncObject))
		{
			if (!s_OneTimeInit && !s_IsIniting)
			{
				flag = true;
				s_IsIniting = true;
			}
		}
		if (!flag)
		{
			return;
		}
		try
		{
			if (SPGlobal.IsSPO)
			{
				StartBackGroundThread();
			}
			s_OneTimeInit = true;
		}
		finally
		{
			s_IsIniting = false;
		}
	}

	private static void StartBackGroundThread()
	{
		if (!ProcessName.StartsWith("w3wp", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(7701018u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skip starting long running request monitoring in {0} process", ProcessName);
			return;
		}
		s_Thread = new Thread(MonitorLongRunningRequests);
		s_Thread.Name = "SPLongRunningRequestMonitor";
		s_Thread.IsBackground = true;
		s_Thread.Start();
	}

	internal static void MonitorLongRunningRequests()
	{
		bool flag = false;
		while (true)
		{
			DateTime utcNow = DateTime.UtcNow;
			try
			{
				if (object.Equals(Guid.Empty, ULS.CorrelationGet()))
				{
					ULS.CorrelationStart();
					flag = true;
				}
				if (LongRunningRequestMonitorEnabled)
				{
					using (new SPTaskUsageMonitoredScope(null, "Long Running Request Monitoring"))
					{
						HashSet<SPRequestUsageMonitoredScope> requestScopes = CollectLongRunningRequests();
						LogDataToFile(requestScopes);
						LogDataToULS(requestScopes);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7701019u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Long Running Request Monitor encountered error: {0}", ex);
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
					num = LongRunningRequestMonitorIntervalInSeconds - (int)(DateTime.UtcNow - utcNow).TotalSeconds % LongRunningRequestMonitorIntervalInSeconds;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(8999907u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "MonitorLongRunningRequests::finally() encountered error: {0}", ex2);
				}
				Thread.Sleep(num * 1000);
			}
		}
	}

	private static HashSet<SPRequestUsageMonitoredScope> CollectLongRunningRequests()
	{
		int num = 0;
		int longRunningRequestMonitorThresholdInMilliseconds = LongRunningRequestMonitorThresholdInMilliseconds;
		HashSet<SPRequestUsageMonitoredScope> hashSet = new HashSet<SPRequestUsageMonitoredScope>();
		foreach (KeyValuePair<Guid, SPMonitoredScope> s_GlobalCurrentScope in SPMonitoredScope.s_GlobalCurrentScopes)
		{
			try
			{
				SPRequestUsageMonitoredScope requestUsageMonitoredScope = GetRequestUsageMonitoredScope(s_GlobalCurrentScope.Value);
				if (requestUsageMonitoredScope != null && !requestUsageMonitoredScope.Disposed && (double)requestUsageMonitoredScope.m_ExecutionTime.Value > (double)longRunningRequestMonitorThresholdInMilliseconds)
				{
					hashSet.Add(requestUsageMonitoredScope);
				}
				num++;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7701020u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Failure is encountered while looping through Monitored Scope cache, Exception: {0}", ex);
			}
		}
		ULS.SendTraceTag(7701021u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Completed collecting long running request usage monitored scopes. Total monitored scopes in global cache: {0} ; Total long running request usage monitored scopes: {1}", num, hashSet.Count());
		return hashSet;
	}

	internal static SPRequestUsageMonitoredScope GetRequestUsageMonitoredScope(SPMonitoredScope currentScope)
	{
		SPRequestUsageMonitoredScope result = null;
		for (SPMonitoredScope sPMonitoredScope = currentScope; sPMonitoredScope != null; sPMonitoredScope = sPMonitoredScope.Parent)
		{
			if (sPMonitoredScope.GetType() == typeof(SPRequestUsageMonitoredScope))
			{
				result = sPMonitoredScope as SPRequestUsageMonitoredScope;
				break;
			}
		}
		return result;
	}

	private static XElement RequestToXml(SPMonitoredScope scope)
	{
		if (scope == null)
		{
			return null;
		}
		XElement result = null;
		try
		{
			SPRequestUsageMonitoredScope sPRequestUsageMonitoredScope = scope as SPRequestUsageMonitoredScope;
			string value = ((scope.m_ExecutionTime == null) ? string.Empty : Convert.ToInt64(scope.m_ExecutionTime.Value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
			string value2 = ((scope.m_ExecutionTime == null) ? string.Empty : scope.m_ExecutionTime.StartTime.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture));
			string value3 = ((scope.m_CPUCycleCounter == null) ? string.Empty : scope.m_CPUCycleCounter.ValueInMS.ToString());
			string value4 = sPRequestUsageMonitoredScope.IisLatency.ToString(CultureInfo.InvariantCulture);
			string value5 = ((scope.m_MemoryCounter == null) ? string.Empty : scope.m_MemoryCounter.ManagedBytes.ToString(CultureInfo.InvariantCulture));
			string value6 = ((scope.m_MemoryCounter == null) ? string.Empty : scope.m_MemoryCounter.ManagedBytesLOH.ToString(CultureInfo.InvariantCulture));
			string value7 = ((scope.m_SqlQueryCounter == null) ? string.Empty : scope.m_SqlQueryCounter.Value.ToString());
			string value8 = ((scope.m_SqlQueryCounter == null) ? string.Empty : scope.m_SqlQueryCounter.TotalDuration.ToString(CultureInfo.InvariantCulture));
			SPServiceCallCounter monitor = scope.GetMonitor<SPServiceCallCounter>();
			string value9 = ((monitor == null) ? string.Empty : monitor.Value.ToString());
			string value10 = ((monitor == null) ? string.Empty : monitor.TotalDuration.ToString(CultureInfo.InvariantCulture));
			string value11 = ((sPRequestUsageMonitoredScope.UserAddress == null) ? string.Empty : sPRequestUsageMonitoredScope.UserAddress.ToString());
			result = new XElement("LongRunningRequest", new XAttribute("Name", scope.Name), new XAttribute("CorrelationId", scope.Id), new XAttribute("StartTimeUtc", value2), new XAttribute("Duration", value), new XAttribute("IisLatency", value4), new XAttribute("CPUDuration", value3), new XAttribute("ManagedMemoryBytes", value5), new XAttribute("ManagedMemoryBytesLOH", value6), new XAttribute("QueryCount", value7), new XAttribute("QueryDurationSum", value8), new XAttribute("ServiceCallCount", value9), new XAttribute("ServiceCallDurationSum", value10), new XAttribute("UserAddress", value11));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7701022u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure encountered when serializing request usage monitored scope data to xml, Exception: {0}", ex);
		}
		return result;
	}

	private static void LogDataToULS(HashSet<SPRequestUsageMonitoredScope> requestScopes)
	{
		try
		{
			if (requestScopes == null || requestScopes.Count == 0)
			{
				ULS.SendTraceTag(7701023u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "No Requests to log in ULS.");
				return;
			}
			XElement xElement = new XElement("LongRunningRequestMonitoring", new XAttribute("SlowRequestCount", requestScopes.Count), new XAttribute("ProcessName", ProcessName), new XAttribute("AppPoolName", AppPoolName), new XAttribute("ProcessId", Process.GetCurrentProcess().Id), new XAttribute("AppDomainId", AppDomain.CurrentDomain.Id), new XAttribute("AppDomainBaseDirectory", AppDomainBaseDirectory));
			string output = xElement.ToString(SaveOptions.DisableFormatting);
			ULS.SendTraceTag(7701024u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output);
			foreach (SPRequestUsageMonitoredScope requestScope in requestScopes)
			{
				XElement xElement2 = RequestToXml(requestScope);
				if (xElement2 != null)
				{
					output = xElement2.ToString(SaveOptions.DisableFormatting);
					if (!string.IsNullOrEmpty(output))
					{
						ULS.SendTraceTag(7701025u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output);
					}
				}
			}
			ULS.SendTraceTag(7701026u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully logged long running request data.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7701027u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure encountered when logging long running request data, exception: {0}", ex);
		}
	}

	private static void LogDataToFile(HashSet<SPRequestUsageMonitoredScope> requestScopes)
	{
		string text = null;
		try
		{
			text = TempLogFilePath;
			using (FileStream stream = new FileStream(text, FileMode.Create))
			{
				using StreamWriter streamWriter = new StreamWriter(stream);
				XDocument xDocument = new XDocument(new XElement("LongRunningRequests", new XAttribute("LogTimeUtc", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture)), new XAttribute("ProcessName", ProcessName), new XAttribute("AppPoolName", AppPoolName), new XAttribute("ProcId", Process.GetCurrentProcess().Id), new XAttribute("AppDomainId", AppDomain.CurrentDomain.Id), new XAttribute("AppDomainBaseDirectory", AppDomainBaseDirectory), requestScopes.Select((SPRequestUsageMonitoredScope scope) => RequestToXml(scope))));
				xDocument.Save(streamWriter);
				streamWriter.Flush();
			}
			ULS.SendTraceTag(7701056u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Successfully logged long running request data to {0}", text);
			File.Copy(text, LogFilePath, overwrite: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7701057u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failure encountered when logging long running request data to {0}, Exception: {1}", LogFilePath, ex);
		}
		if (File.Exists(text))
		{
			try
			{
				File.Delete(text);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(7701058u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Failure encountered when deleting temp log file: {0}, Exception: {1}", text, ex2);
			}
		}
	}
}
