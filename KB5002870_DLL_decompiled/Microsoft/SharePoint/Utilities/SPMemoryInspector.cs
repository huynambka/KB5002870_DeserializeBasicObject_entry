using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Utilities;

internal static class SPMemoryInspector
{
	private const string c_ServerProfCLSID = "{53C3B9A3-996B-4894-ACAD-2BDDC94BEAD8}";

	private static Thread s_Thread;

	private static object s_InspectorInitializedSyncObject = new object();

	private static bool s_OneTimeInit = false;

	private static bool s_IsIniting = false;

	internal static bool ServerProfEnabled
	{
		get
		{
			if (string.Equals(Environment.GetEnvironmentVariable("COR_ENABLE_PROFILING"), "1", StringComparison.OrdinalIgnoreCase))
			{
				return string.Equals(Environment.GetEnvironmentVariable("COR_PROFILER"), "{53C3B9A3-996B-4894-ACAD-2BDDC94BEAD8}", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
	}

	private static bool IntervalMemoryProfilingEnabled => GetServerProperty("EnableIntervalMemoryProfiling", defaultValue: false);

	internal static void Initialize()
	{
		SPMemoryGarbageCollection.Initialize();
		if (s_OneTimeInit)
		{
			return;
		}
		bool flag = false;
		lock (s_InspectorInitializedSyncObject)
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
			if (IntervalMemoryProfilingEnabled)
			{
				s_Thread = new Thread(InspectMemory);
				s_Thread.Name = "SPMemoryInspector";
				s_Thread.IsBackground = true;
				s_Thread.Start();
			}
			s_OneTimeInit = true;
		}
		finally
		{
			s_IsIniting = false;
		}
	}

	internal static void InspectMemory()
	{
		ExportAppPoolId();
		int serverProperty = GetServerProperty("MemoryProfilingStartupInterval", 5);
		Thread.Sleep(serverProperty * 60 * 1000);
		while (true)
		{
			int serverProperty2 = GetServerProperty("MemoryProfileReportMigrationDelay", 2);
			int num = GetServerProperty("MemoryProfilingInterval", 60);
			if (num > serverProperty2)
			{
				num -= serverProperty2;
			}
			try
			{
				if (IntervalMemoryProfilingEnabled && ServerProfEnabled)
				{
					using (new SPTaskUsageMonitoredScope(null, "Memory Inspection Scope"))
					{
						PerformMemoryInspection();
					}
					Thread.Sleep(serverProperty2 * 60 * 1000);
					using (new SPTaskUsageMonitoredScope(null, "Memory Report Migration Scope"))
					{
						MigrateProfileReports();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(824844u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Memory Inspector encountered error: {0}", ex);
			}
			Thread.Sleep(num * 60 * 1000);
		}
	}

	private static void ExportAppPoolId()
	{
		try
		{
			if (SPSecurity.CurrentProcessIsWebServer())
			{
				string environmentVariable = Environment.GetEnvironmentVariable("TEMP");
				string path = Path.Combine(environmentVariable, "w3wp#" + SPSecurity.ProcessId.ToString(CultureInfo.InvariantCulture) + ".tmp");
				using StreamWriter streamWriter = new StreamWriter(path);
				string applicationPoolName = SPUtility.GetApplicationPoolName();
				streamWriter.Write(applicationPoolName);
				return;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(824845u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Memory Inspector AppPoolId export encountered error: {0}", ex);
		}
	}

	internal static T GetServerProperty<T>(string propertyName, T defaultValue) where T : struct
	{
		try
		{
			SPServer local = SPServer.Local;
			if (null == local)
			{
				return defaultValue;
			}
			return ((T?)local.Properties[propertyName]) ?? defaultValue;
		}
		catch (InvalidCastException ex)
		{
			ULS.SendTraceTag(824846u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid type for server property '{0}' (expected type '{1}'): {2}", propertyName, typeof(T), ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(8999936u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetServerProperty<{0}>({1}) encountered error: {2}", typeof(T), propertyName, ex2);
		}
		return defaultValue;
	}

	internal static string GetServerProperty(string propertyName, string defaultValue)
	{
		try
		{
			SPServer local = SPServer.Local;
			if (null == local)
			{
				return defaultValue;
			}
			string text = (string)local.Properties[propertyName];
			return (text != null) ? text : defaultValue;
		}
		catch (InvalidCastException ex)
		{
			ULS.SendTraceTag(1393547u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid type for server property '{0}' (expected type '{1}'): {2}", propertyName, typeof(string), ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(8999937u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetServerProperty({0}) encountered error: {1}", propertyName, ex2);
		}
		return defaultValue;
	}

	private static void PerformMemoryInspection()
	{
		string text = (string)Registry.GetValue("HKEY_CLASSES_ROOT\\CLSID\\{53C3B9A3-996B-4894-ACAD-2BDDC94BEAD8}\\InprocServer32", "", null);
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(824847u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to locate ServerProf DLL");
			return;
		}
		int num = text.LastIndexOf('\\');
		if (num == -1 || !text.Substring(num).Equals("\\ServerProf.dll", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(824848u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unexpected ServerProf.dll path: {0}", text);
			return;
		}
		string text2 = text.Substring(0, num) + "\\ServerProfSetup.exe";
		if (!File.Exists(text2))
		{
			ULS.SendTraceTag(824849u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Can not find ServerProfSetup.exe: {0}", text2);
			return;
		}
		ULS.SendTraceTag(824850u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Beginning memory profile report export...");
		int serverProperty = GetServerProperty("MemoryProfilingProcessWaitMilliseconds", 900000);
		bool flag = false;
		ProcessStartInfo processStartInfo = new ProcessStartInfo(text2);
		processStartInfo.UseShellExecute = false;
		if (GetServerProperty("MemoryProfilingAttemptWaitForGC", defaultValue: true))
		{
			ULS.SendTraceTag(824851u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Attempting to export memory profile with reference graph.");
			processStartInfo.Arguments = "-wait -pid " + SPSecurity.ProcessId.ToString(CultureInfo.InvariantCulture);
			Process process = Process.Start(processStartInfo);
			process.WaitForExit(1000);
			if (!process.HasExited)
			{
				SPGCHelper.GCCollect(TaggingUtilities.ReserveTag(24381531u), ULSCat.msoulscat_WSS_General, GC.MaxGeneration, GCCollectionMode.Forced);
			}
			process.WaitForExit(serverProperty);
			if (!process.HasExited)
			{
				ULS.SendTraceTag(824852u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Memory profile export process did not finish. Aborting.");
				process.Kill();
				return;
			}
			flag = process.ExitCode == 0;
			if (!flag)
			{
				ULS.SendTraceTag(824853u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to export memory profile with reference graph, switching to basic memory profile mode. Export process exit code: {0}", process.ExitCode);
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(824854u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Attempting to export basic memory profile without reference graph.");
			processStartInfo.Arguments = "-dump -pid " + SPSecurity.ProcessId.ToString(CultureInfo.InvariantCulture);
			Process process2 = Process.Start(processStartInfo);
			process2.WaitForExit(serverProperty);
			if (!process2.HasExited)
			{
				ULS.SendTraceTag(824855u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Memory profile export process did not finish. Aborting.");
				process2.Kill();
				return;
			}
			if (process2.ExitCode != 0)
			{
				ULS.SendTraceTag(824856u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Memory export process exit code: {0}", process2.ExitCode);
				return;
			}
		}
		ULS.SendTraceTag(824857u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Completed memory profile report export.");
	}

	private static void MigrateProfileReports()
	{
		ULS.SendTraceTag(824858u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Beginning memory profile report migration...");
		string environmentVariable = Environment.GetEnvironmentVariable("TEMP");
		string text = (string)Registry.GetValue("HKEY_LOCAL_MACHINE\\Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", "LogDir", null);
		string text2 = (string.IsNullOrEmpty(text) ? text : Environment.ExpandEnvironmentVariables(text));
		if (string.IsNullOrEmpty(text2) || !Directory.Exists(text2))
		{
			ULS.SendTraceTag(824859u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Memory profile reports exported to '{0}'", environmentVariable);
			return;
		}
		foreach (string item in EnumerateProfileReports(environmentVariable))
		{
			MigrateProfileReport(item, text2);
		}
		ULS.SendTraceTag(824860u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Completed memory profile report migration.");
	}

	private static IEnumerable<string> EnumerateProfileReports(string tempPath)
	{
		string[] patterns = new string[4] { "OWSTIMER#*.rtp", "OWSTIMER#*.txt", "W3WP#*.rtp", "W3WP#*.txt" };
		try
		{
			string[] array = patterns;
			foreach (string pattern in array)
			{
				foreach (string item in Directory.EnumerateFiles(tempPath, pattern, SearchOption.TopDirectoryOnly))
				{
					yield return item;
				}
			}
		}
		finally
		{
		}
	}

	private static void MigrateProfileReport(string logFile, string logDir)
	{
		FileInfo fileInfo = new FileInfo(logFile);
		int length = fileInfo.Name.IndexOfAny(".(".ToCharArray());
		string text = fileInfo.Name.Substring(0, length);
		length = text.IndexOf('#');
		if (!int.TryParse(text.Substring(length + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			result = 0;
		}
		string text2 = "OWSTIMER";
		if (text.StartsWith("W3WP", StringComparison.OrdinalIgnoreCase))
		{
			string text3 = "unknown";
			string environmentVariable = Environment.GetEnvironmentVariable("TEMP");
			string path = Path.Combine(environmentVariable, "W3WP#" + result.ToString(CultureInfo.InvariantCulture) + ".tmp");
			if (File.Exists(path))
			{
				using StreamReader streamReader = new StreamReader(path);
				text3 = streamReader.ReadToEnd();
			}
			text2 = "W3WP-" + text3;
		}
		string path2 = "Memory_" + text2 + '_' + fileInfo.CreationTime.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + "_PID-0x" + result.ToString("X4", CultureInfo.InvariantCulture) + fileInfo.Extension;
		string text4 = Path.Combine(logDir, path2);
		ULS.SendTraceTag(824861u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Beginning memory profile log move operation from '{0}' to '{1}'...", logFile, text4);
		try
		{
			if (File.Exists(text4))
			{
				ULS.SendTraceTag(824862u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Migrating memory profile file conflict moving '{0}' to '{1}'", logFile, text4);
				return;
			}
			fileInfo.MoveTo(text4);
		}
		catch (IOException ex)
		{
			ULS.SendTraceTag(824866u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception migrating memory profile '{0}': {1}", logFile, ex);
		}
		ULS.SendTraceTag(824867u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Memory profile exported to '{0}'", text4);
	}
}
