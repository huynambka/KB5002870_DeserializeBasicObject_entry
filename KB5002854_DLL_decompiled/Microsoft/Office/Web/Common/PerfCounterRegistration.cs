using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Office.Web.Common.Util;
using Microsoft.Win32;

namespace Microsoft.Office.Web.Common;

internal static class PerfCounterRegistration
{
	private class TemporaryFile : IDisposable
	{
		private readonly FileInfo _fileInfo;

		public FileInfo FileInfo => _fileInfo;

		public TemporaryFile()
		{
			_fileInfo = new FileInfo(Path.GetTempFileName());
		}

		public void Dispose()
		{
			try
			{
				_fileInfo.Refresh();
				if (_fileInfo.Exists)
				{
					_fileInfo.Delete();
				}
			}
			catch (IOException)
			{
			}
		}
	}

	private static class NativeMethods
	{
		[DllImport("Loadperf.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern int LoadPerfCounterTextStrings(string commandLine, bool bQuietModeArg);

		[DllImport("Loadperf.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern int UnloadPerfCounterTextStrings(string commandLine, bool bQuietModeArg);
	}

	private static readonly string[] _languageIds = new string[1] { "009" };

	public static void RegisterCategory(string categoryName, CounterCreationDataCollection creationData)
	{
		try
		{
			RegisterFiles(categoryName, unregister: true);
			DeleteRegistryEntry(categoryName);
		}
		catch (InvalidOperationException ex)
		{
			Log.TraceTag(5645592u, (LogCategory)501, Log.Level.Warning, "NtPerfCounterAdapter: Deleting the performance counters in category {0} caused an exception: {1}", categoryName, ex);
		}
		using TemporaryFile temporaryFile = new TemporaryFile();
		using TemporaryFile temporaryFile2 = new TemporaryFile();
		bool iniRegistered = false;
		CreateRegistryEntry(categoryName, PerformanceCounterCategoryType.MultiInstance, creationData, ref iniRegistered);
		if (!iniRegistered)
		{
			CreateSymbolFile(temporaryFile2.FileInfo, creationData);
			CreateIniFile(temporaryFile.FileInfo, temporaryFile2.FileInfo, categoryName, creationData, _languageIds);
			RegisterFiles(temporaryFile.FileInfo.FullName, unregister: false);
		}
	}

	public static void VerifySystemCountersOrRebuild()
	{
		Log.TraceTag(8713474u, (LogCategory)501, Log.Level.Info, "Checking the ability to open perfcounter {0}\\{1}\\{2}", "Processor", "% Processor Time", "_Total");
		try
		{
			using PerformanceCounter performanceCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
			float num = performanceCounter.NextValue();
			Log.TraceTag(8713475u, (LogCategory)501, Log.Level.Info, "Opening counter succeeded by finding value: {0}", num);
			return;
		}
		catch (InvalidOperationException ex)
		{
			Log.TraceTag(8713476u, (LogCategory)501, Log.Level.Warning, "Opening counter failed and will now perform corrective actions: {0}", ex);
		}
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "lodctr.exe");
			Process process = Process.Start(new ProcessStartInfo(text, "/R"));
			bool flag = process?.WaitForExit(checked((int)TimeSpan.FromMinutes(3.0).TotalMilliseconds)) ?? false;
			if (flag && process.ExitCode == 0)
			{
				Log.TraceTag(8713477u, (LogCategory)501, Log.Level.Info, "EnusreSystemCounters ran {0} successfully.", text);
			}
			else
			{
				Log.TraceTag(8713478u, (LogCategory)501, Log.Level.Warning, "Ran {0} but hit unexpected exit code; perfcounters may not be correctly initialized: {1}", text, flag ? ("Exit Code " + process.ExitCode) : "Process didin't complete in time alloted.");
			}
		}
		catch (Exception ex2)
		{
			if (ex2.IsFatal())
			{
				throw;
			}
			Log.TraceTag(8713479u, (LogCategory)501, Log.Level.Warning, "An exception while performing corrective actions; perfcounters may not be correctly initialized: {0}", ex2);
		}
	}

	private static void CreateIniFile(FileInfo iniFile, FileInfo symbolFile, string categoryName, CounterCreationDataCollection creationData, string[] languageIds)
	{
		using StreamWriter streamWriter = new StreamWriter(iniFile.FullName, append: false, Encoding.Unicode);
		streamWriter.WriteLine("");
		streamWriter.WriteLine("[info]");
		streamWriter.Write("drivername");
		streamWriter.Write("=");
		streamWriter.WriteLine(categoryName);
		streamWriter.Write("symbolfile");
		streamWriter.Write("=");
		streamWriter.WriteLine(symbolFile.Name);
		streamWriter.WriteLine("");
		streamWriter.WriteLine("[languages]");
		foreach (string value in languageIds)
		{
			streamWriter.Write(value);
			streamWriter.Write("=");
			streamWriter.Write("language");
			streamWriter.WriteLine(value);
		}
		streamWriter.WriteLine("");
		streamWriter.WriteLine("[objects]");
		foreach (string value2 in languageIds)
		{
			streamWriter.Write("OBJECT_");
			streamWriter.Write("1_");
			streamWriter.Write(value2);
			streamWriter.Write("_NAME");
			streamWriter.Write("=");
			streamWriter.WriteLine(categoryName);
		}
		streamWriter.WriteLine("");
		streamWriter.WriteLine("[text]");
		foreach (string value3 in languageIds)
		{
			streamWriter.Write("OBJECT_");
			streamWriter.Write("1_");
			streamWriter.Write(value3);
			streamWriter.Write("_NAME");
			streamWriter.Write("=");
			streamWriter.WriteLine(categoryName);
			streamWriter.Write("OBJECT_");
			streamWriter.Write("1_");
			streamWriter.Write(value3);
			streamWriter.Write("_HELP");
			streamWriter.Write("=");
			streamWriter.WriteLine("Help Not Available");
			int num = 0;
			foreach (CounterCreationData creationDatum in creationData)
			{
				num = checked(num + 1);
				streamWriter.WriteLine("");
				streamWriter.Write("DEVICE_COUNTER_");
				streamWriter.Write(num.ToString(CultureInfo.InvariantCulture));
				streamWriter.Write("_");
				streamWriter.Write(value3);
				streamWriter.Write("_NAME");
				streamWriter.Write("=");
				streamWriter.WriteLine(creationDatum.CounterName);
				streamWriter.Write("DEVICE_COUNTER_");
				streamWriter.Write(num.ToString(CultureInfo.InvariantCulture));
				streamWriter.Write("_");
				streamWriter.Write(value3);
				streamWriter.Write("_HELP");
				streamWriter.Write("=");
				streamWriter.WriteLine(creationDatum.CounterHelp);
			}
		}
		streamWriter.WriteLine("");
	}

	private static void CreateSymbolFile(FileInfo symbolFile, CounterCreationDataCollection creationData)
	{
		checked
		{
			using StreamWriter streamWriter = new StreamWriter(symbolFile.FullName);
			streamWriter.Write("#define");
			streamWriter.Write(" ");
			streamWriter.Write("OBJECT_");
			streamWriter.WriteLine("1 0;");
			for (int i = 1; i <= creationData.Count; i++)
			{
				streamWriter.Write("#define");
				streamWriter.Write(" ");
				streamWriter.Write("DEVICE_COUNTER_");
				streamWriter.Write(i.ToString(CultureInfo.InvariantCulture));
				streamWriter.Write(" ");
				streamWriter.Write((i * 2).ToString(CultureInfo.InvariantCulture));
				streamWriter.WriteLine(";");
			}
			streamWriter.WriteLine("");
		}
	}

	private static void RegisterFiles(string arg0, bool unregister)
	{
		int num = 0;
		if (unregister)
		{
			num = NativeMethods.UnloadPerfCounterTextStrings(string.Format(CultureInfo.InvariantCulture, "unlodctr \"{0}\"", new object[1] { arg0 }), bQuietModeArg: true);
			if (num == 2 || num == 1010)
			{
				num = 0;
			}
		}
		else
		{
			string.Format(CultureInfo.InvariantCulture, "lodctr \"{0}\"", new object[1] { arg0 });
			num = NativeMethods.LoadPerfCounterTextStrings("lodctr \"" + arg0 + "\"", bQuietModeArg: true);
		}
		if (num != 0)
		{
			throw new Win32Exception(num);
		}
	}

	private static void CreateRegistryEntry(string categoryName, PerformanceCounterCategoryType categoryType, CounterCreationDataCollection creationData, ref bool iniRegistered)
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services", writable: true);
		using RegistryKey registryKey2 = registryKey.CreateSubKey(categoryName + "\\Performance");
		using RegistryKey registryKey3 = registryKey.CreateSubKey(categoryName + "\\Linkage");
		registryKey2.SetValue("Open", "OpenPerformanceData");
		registryKey2.SetValue("Collect", "CollectPerformanceData");
		registryKey2.SetValue("Close", "ClosePerformanceData");
		registryKey2.SetValue("Library", "netfxperf.dll");
		registryKey2.SetValue("IsMultiInstance", (int)categoryType, RegistryValueKind.DWord);
		registryKey2.SetValue("CategoryOptions", 3, RegistryValueKind.DWord);
		string[] array = new string[creationData.Count];
		string[] array2 = new string[creationData.Count];
		for (int i = 0; i < creationData.Count; i = checked(i + 1))
		{
			array[i] = creationData[i].CounterName;
			array2[i] = ((int)creationData[i].CounterType).ToString(CultureInfo.InvariantCulture);
		}
		registryKey3.SetValue("Export", new string[1] { categoryName });
		registryKey2.SetValue("Counter Types", array2);
		registryKey2.SetValue("Counter Names", array);
		if (registryKey2.GetValue("First Counter") != null)
		{
			iniRegistered = true;
		}
		else
		{
			iniRegistered = false;
		}
	}

	private static void DeleteRegistryEntry(string categoryName)
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services", writable: true);
		bool flag = false;
		using (RegistryKey registryKey2 = registryKey.OpenSubKey(categoryName, writable: true))
		{
			if (registryKey2 != null)
			{
				if (registryKey2.GetValueNames().Length == 0)
				{
					flag = true;
				}
				else
				{
					registryKey2.DeleteSubKeyTree("Linkage");
					registryKey2.DeleteSubKeyTree("Performance");
				}
			}
		}
		if (flag)
		{
			registryKey.DeleteSubKeyTree(categoryName);
		}
	}
}
