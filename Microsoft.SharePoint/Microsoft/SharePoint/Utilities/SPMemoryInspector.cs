using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002075 RID: 8309
	internal static class SPMemoryInspector
	{
		// Token: 0x060146FE RID: 83710 RVA: 0x007E9E58 File Offset: 0x007E8058
		internal static void Initialize()
		{
			SPMemoryGarbageCollection.Initialize();
			if (!SPMemoryInspector.s_OneTimeInit)
			{
				bool flag = false;
				lock (SPMemoryInspector.s_InspectorInitializedSyncObject)
				{
					if (!SPMemoryInspector.s_OneTimeInit && !SPMemoryInspector.s_IsIniting)
					{
						flag = true;
						SPMemoryInspector.s_IsIniting = true;
					}
				}
				if (flag)
				{
					try
					{
						if (SPMemoryInspector.IntervalMemoryProfilingEnabled)
						{
							SPMemoryInspector.s_Thread = new Thread(new ThreadStart(SPMemoryInspector.InspectMemory));
							SPMemoryInspector.s_Thread.Name = "SPMemoryInspector";
							SPMemoryInspector.s_Thread.IsBackground = true;
							SPMemoryInspector.s_Thread.Start();
						}
						SPMemoryInspector.s_OneTimeInit = true;
					}
					finally
					{
						SPMemoryInspector.s_IsIniting = false;
					}
				}
			}
		}

		// Token: 0x060146FF RID: 83711 RVA: 0x007E9F18 File Offset: 0x007E8118
		internal static void InspectMemory()
		{
			SPMemoryInspector.ExportAppPoolId();
			int serverProperty = SPMemoryInspector.GetServerProperty<int>("MemoryProfilingStartupInterval", 5);
			Thread.Sleep(serverProperty * 60 * 1000);
			for (;;)
			{
				int serverProperty2 = SPMemoryInspector.GetServerProperty<int>("MemoryProfileReportMigrationDelay", 2);
				int num = SPMemoryInspector.GetServerProperty<int>("MemoryProfilingInterval", 60);
				if (num > serverProperty2)
				{
					num -= serverProperty2;
				}
				try
				{
					if (SPMemoryInspector.IntervalMemoryProfilingEnabled && SPMemoryInspector.ServerProfEnabled)
					{
						using (new SPTaskUsageMonitoredScope(null, "Memory Inspection Scope"))
						{
							SPMemoryInspector.PerformMemoryInspection();
						}
						Thread.Sleep(serverProperty2 * 60 * 1000);
						using (new SPTaskUsageMonitoredScope(null, "Memory Report Migration Scope"))
						{
							SPMemoryInspector.MigrateProfileReports();
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(824844U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Memory Inspector encountered error: {0}", new object[] { ex });
				}
				Thread.Sleep(num * 60 * 1000);
			}
		}

		// Token: 0x17006201 RID: 25089
		// (get) Token: 0x06014700 RID: 83712 RVA: 0x007EA028 File Offset: 0x007E8228
		internal static bool ServerProfEnabled
		{
			get
			{
				return string.Equals(Environment.GetEnvironmentVariable("COR_ENABLE_PROFILING"), "1", StringComparison.OrdinalIgnoreCase) && string.Equals(Environment.GetEnvironmentVariable("COR_PROFILER"), "{53C3B9A3-996B-4894-ACAD-2BDDC94BEAD8}", StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x06014701 RID: 83713 RVA: 0x007EA058 File Offset: 0x007E8258
		private static void ExportAppPoolId()
		{
			try
			{
				if (SPSecurity.CurrentProcessIsWebServer())
				{
					string environmentVariable = Environment.GetEnvironmentVariable("TEMP");
					string text = Path.Combine(environmentVariable, "w3wp#" + SPSecurity.ProcessId.ToString(CultureInfo.InvariantCulture) + ".tmp");
					using (StreamWriter streamWriter = new StreamWriter(text))
					{
						string applicationPoolName = SPUtility.GetApplicationPoolName();
						streamWriter.Write(applicationPoolName);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(824845U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Memory Inspector AppPoolId export encountered error: {0}", new object[] { ex });
			}
		}

		// Token: 0x06014702 RID: 83714 RVA: 0x007EA108 File Offset: 0x007E8308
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
				ULS.SendTraceTag(824846U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid type for server property '{0}' (expected type '{1}'): {2}", new object[]
				{
					propertyName,
					typeof(T),
					ex
				});
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(8999936U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetServerProperty<{0}>({1}) encountered error: {2}", new object[]
				{
					typeof(T),
					propertyName,
					ex2
				});
			}
			return defaultValue;
		}

		// Token: 0x06014703 RID: 83715 RVA: 0x007EA1F0 File Offset: 0x007E83F0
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
				ULS.SendTraceTag(1393547U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid type for server property '{0}' (expected type '{1}'): {2}", new object[]
				{
					propertyName,
					typeof(string),
					ex
				});
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(8999937U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetServerProperty({0}) encountered error: {1}", new object[] { propertyName, ex2 });
			}
			return defaultValue;
		}

		// Token: 0x17006202 RID: 25090
		// (get) Token: 0x06014704 RID: 83716 RVA: 0x007EA2BC File Offset: 0x007E84BC
		private static bool IntervalMemoryProfilingEnabled
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<bool>("EnableIntervalMemoryProfiling", false);
			}
		}

		// Token: 0x06014705 RID: 83717 RVA: 0x007EA2CC File Offset: 0x007E84CC
		private static void PerformMemoryInspection()
		{
			string text = (string)Registry.GetValue("HKEY_CLASSES_ROOT\\CLSID\\{53C3B9A3-996B-4894-ACAD-2BDDC94BEAD8}\\InprocServer32", "", null);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(824847U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to locate ServerProf DLL");
				return;
			}
			int num = text.LastIndexOf('\\');
			if (num == -1 || !text.Substring(num).Equals("\\ServerProf.dll", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(824848U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unexpected ServerProf.dll path: {0}", new object[] { text });
				return;
			}
			string text2 = text.Substring(0, num) + "\\ServerProfSetup.exe";
			if (!File.Exists(text2))
			{
				ULS.SendTraceTag(824849U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Can not find ServerProfSetup.exe: {0}", new object[] { text2 });
				return;
			}
			ULS.SendTraceTag(824850U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Beginning memory profile report export...");
			int serverProperty = SPMemoryInspector.GetServerProperty<int>("MemoryProfilingProcessWaitMilliseconds", 900000);
			bool flag = false;
			ProcessStartInfo processStartInfo = new ProcessStartInfo(text2);
			processStartInfo.UseShellExecute = false;
			if (SPMemoryInspector.GetServerProperty<bool>("MemoryProfilingAttemptWaitForGC", true))
			{
				ULS.SendTraceTag(824851U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Attempting to export memory profile with reference graph.");
				processStartInfo.Arguments = "-wait -pid " + SPSecurity.ProcessId.ToString(CultureInfo.InvariantCulture);
				Process process = Process.Start(processStartInfo);
				process.WaitForExit(1000);
				if (!process.HasExited)
				{
					SPGCHelper.GCCollect(TaggingUtilities.ReserveTag(24381531U), ULSCat.msoulscat_WSS_General, GC.MaxGeneration, GCCollectionMode.Forced);
				}
				process.WaitForExit(serverProperty);
				if (!process.HasExited)
				{
					ULS.SendTraceTag(824852U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Memory profile export process did not finish. Aborting.");
					process.Kill();
					return;
				}
				flag = process.ExitCode == 0;
				if (!flag)
				{
					ULS.SendTraceTag(824853U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to export memory profile with reference graph, switching to basic memory profile mode. Export process exit code: {0}", new object[] { process.ExitCode });
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(824854U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Attempting to export basic memory profile without reference graph.");
				processStartInfo.Arguments = "-dump -pid " + SPSecurity.ProcessId.ToString(CultureInfo.InvariantCulture);
				Process process2 = Process.Start(processStartInfo);
				process2.WaitForExit(serverProperty);
				if (!process2.HasExited)
				{
					ULS.SendTraceTag(824855U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Memory profile export process did not finish. Aborting.");
					process2.Kill();
					return;
				}
				if (process2.ExitCode != 0)
				{
					ULS.SendTraceTag(824856U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Memory export process exit code: {0}", new object[] { process2.ExitCode });
					return;
				}
			}
			ULS.SendTraceTag(824857U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Completed memory profile report export.");
		}

		// Token: 0x06014706 RID: 83718 RVA: 0x007EA58C File Offset: 0x007E878C
		private static void MigrateProfileReports()
		{
			ULS.SendTraceTag(824858U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Beginning memory profile report migration...");
			string environmentVariable = Environment.GetEnvironmentVariable("TEMP");
			string text = (string)Registry.GetValue("HKEY_LOCAL_MACHINE\\Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", "LogDir", null);
			string text2 = (string.IsNullOrEmpty(text) ? text : Environment.ExpandEnvironmentVariables(text));
			if (string.IsNullOrEmpty(text2) || !Directory.Exists(text2))
			{
				ULS.SendTraceTag(824859U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Memory profile reports exported to '{0}'", new object[] { environmentVariable });
				return;
			}
			foreach (string text3 in SPMemoryInspector.EnumerateProfileReports(environmentVariable))
			{
				SPMemoryInspector.MigrateProfileReport(text3, text2);
			}
			ULS.SendTraceTag(824860U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Completed memory profile report migration.");
		}

		// Token: 0x06014707 RID: 83719 RVA: 0x007EA8C0 File Offset: 0x007E8AC0
		private static IEnumerable<string> EnumerateProfileReports(string tempPath)
		{
			string[] patterns = new string[] { "OWSTIMER#*.rtp", "OWSTIMER#*.txt", "W3WP#*.rtp", "W3WP#*.txt" };
			foreach (string pattern in patterns)
			{
				foreach (string file in Directory.EnumerateFiles(tempPath, pattern, SearchOption.TopDirectoryOnly))
				{
					yield return file;
				}
			}
			yield break;
		}

		// Token: 0x06014708 RID: 83720 RVA: 0x007EA8E0 File Offset: 0x007E8AE0
		private static void MigrateProfileReport(string logFile, string logDir)
		{
			FileInfo fileInfo = new FileInfo(logFile);
			int num = fileInfo.Name.IndexOfAny(".(".ToCharArray());
			string text = fileInfo.Name.Substring(0, num);
			num = text.IndexOf('#');
			int num2;
			if (!int.TryParse(text.Substring(num + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out num2))
			{
				num2 = 0;
			}
			string text2 = "OWSTIMER";
			if (text.StartsWith("W3WP", StringComparison.OrdinalIgnoreCase))
			{
				string text3 = "unknown";
				string environmentVariable = Environment.GetEnvironmentVariable("TEMP");
				string text4 = Path.Combine(environmentVariable, "W3WP#" + num2.ToString(CultureInfo.InvariantCulture) + ".tmp");
				if (File.Exists(text4))
				{
					using (StreamReader streamReader = new StreamReader(text4))
					{
						text3 = streamReader.ReadToEnd();
					}
				}
				text2 = "W3WP-" + text3;
			}
			string text5 = string.Concat(new object[]
			{
				"Memory_",
				text2,
				'_',
				fileInfo.CreationTime.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture),
				"_PID-0x",
				num2.ToString("X4", CultureInfo.InvariantCulture),
				fileInfo.Extension
			});
			string text6 = Path.Combine(logDir, text5);
			ULS.SendTraceTag(824861U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Beginning memory profile log move operation from '{0}' to '{1}'...", new object[] { logFile, text6 });
			try
			{
				if (File.Exists(text6))
				{
					ULS.SendTraceTag(824862U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Migrating memory profile file conflict moving '{0}' to '{1}'", new object[] { logFile, text6 });
					return;
				}
				fileInfo.MoveTo(text6);
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(824866U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception migrating memory profile '{0}': {1}", new object[] { logFile, ex });
			}
			ULS.SendTraceTag(824867U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Memory profile exported to '{0}'", new object[] { text6 });
		}

		// Token: 0x0400D5B8 RID: 54712
		private const string c_ServerProfCLSID = "{53C3B9A3-996B-4894-ACAD-2BDDC94BEAD8}";

		// Token: 0x0400D5B9 RID: 54713
		private static Thread s_Thread;

		// Token: 0x0400D5BA RID: 54714
		private static object s_InspectorInitializedSyncObject = new object();

		// Token: 0x0400D5BB RID: 54715
		private static bool s_OneTimeInit = false;

		// Token: 0x0400D5BC RID: 54716
		private static bool s_IsIniting = false;
	}
}
