using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace Microsoft.AnalysisServices.Common;

public class UnhandledExceptionSink
{
	internal static class MINIDUMP_TYPE
	{
		public const int MiniDumpNormal = 0;

		public const int MiniDumpWithDataSegs = 1;

		public const int MiniDumpWithFullMemory = 2;

		public const int MiniDumpWithHandleData = 4;

		public const int MiniDumpFilterMemory = 8;

		public const int MiniDumpScanMemory = 16;

		public const int MiniDumpWithUnloadedModules = 32;

		public const int MiniDumpWithIndirectlyReferencedMemory = 64;

		public const int MiniDumpFilterModulePaths = 128;

		public const int MiniDumpWithProcessThreadData = 256;

		public const int MiniDumpWithPrivateReadWriteMemory = 512;

		public const int MiniDumpWithoutOptionalData = 1024;

		public const int MiniDumpWithFullMemoryInfo = 2048;

		public const int MiniDumpWithThreadInfo = 4096;

		public const int MiniDumpWithCodeSegs = 8192;
	}

	private struct MinidumpExceptionInfo
	{
		public int ThreadId;

		public IntPtr ExceptionPointers;

		public bool ClientPointers;
	}

	private const string DefaultDumpCopyPath = "\\\\sqlcl\\Team\\O15Quality";

	private const string PPRegKey = "SOFTWARE\\Microsoft\\Office\\15.0\\PowerPivot";

	private const int UploadsPerHourLimit = 500;

	private const string DefaultTelemetryConfigFolder = "\\\\sqlcl\\Team\\O15QualityInstall\\Config";

	internal static string sessionGuidStr;

	internal static string dumpFolderPath;

	private static string dumpCopyPath;

	private static bool? dumpsEnabled;

	private static int UploadsForLastHour;

	private static DateTime LastHourStartedAt;

	private static int successfulUploads;

	private static int failedUploads;

	private static string processVersion;

	private static string moduleVersion;

	private static string telemetryConfigFolderPath;

	internal static List<Tuple<string[], string[], string[], bool>> rules;

	internal static string DumpCopyPath
	{
		get
		{
			if (dumpCopyPath == null)
			{
				dumpCopyPath = "\\\\sqlcl\\Team\\O15Quality";
				try
				{
					using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Office\\15.0\\PowerPivot");
					if (registryKey != null)
					{
						string value = registryKey.GetValue("TelemetryOutput") as string;
						if (!string.IsNullOrEmpty(value))
						{
							dumpCopyPath = value;
						}
					}
				}
				catch
				{
				}
			}
			return dumpCopyPath;
		}
		set
		{
			dumpCopyPath = value;
		}
	}

	public static bool DumpsEnabled
	{
		get
		{
			if (!dumpsEnabled.HasValue)
			{
				dumpsEnabled = false;
				try
				{
					RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Office\\15.0\\PowerPivot");
					if (registryKey != null && registryKey.GetValue("TelemetryEnabled") != null)
					{
						dumpsEnabled = true;
					}
				}
				catch
				{
				}
			}
			return dumpsEnabled.Value;
		}
	}

	internal static int ProcessId { get; set; }

	private static string TelemetryConfigFolderPath
	{
		get
		{
			if (telemetryConfigFolderPath == null)
			{
				telemetryConfigFolderPath = "\\\\sqlcl\\Team\\O15QualityInstall\\Config";
				try
				{
					using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Office\\15.0\\PowerPivot");
					if (registryKey != null)
					{
						string value = registryKey.GetValue("TelemetryConfig") as string;
						if (!string.IsNullOrEmpty(value))
						{
							telemetryConfigFolderPath = value;
						}
					}
				}
				catch
				{
				}
			}
			return telemetryConfigFolderPath;
		}
	}

	private static string RulesSettingsFilePath => Path.Combine(TelemetryConfigFolderPath, "exceptionfilter.txt");

	private static string RulesErrorsFilePath => Path.Combine(DumpCopyPath, "ruleparseerror.txt");

	private static bool IsFileUploadAllowed()
	{
		DateTime now = DateTime.Now;
		if (LastHourStartedAt == DateTime.MinValue || LastHourStartedAt > now)
		{
			LastHourStartedAt = now;
			UploadsForLastHour = 0;
		}
		if ((now - LastHourStartedAt).TotalHours >= 1.0)
		{
			LastHourStartedAt = now;
			UploadsForLastHour = 0;
			successfulUploads = 0;
			failedUploads = 0;
			ReadRules();
		}
		if (successfulUploads == 0 && failedUploads >= 5)
		{
			return false;
		}
		return UploadsForLastHour < 500;
	}

	private static void IncrementUploadCounter()
	{
		UploadsForLastHour++;
	}

	public static void CreateErrorScript(string context, string script)
	{
		if (!DumpsEnabled)
		{
			return;
		}
		try
		{
			string path = $"{context}_{Guid.NewGuid().ToString()}";
			string text = Path.Combine(dumpFolderPath, path);
			using (StreamWriter streamWriter = new StreamWriter(text))
			{
				streamWriter.Write(script);
			}
			UploadFile(text);
		}
		catch
		{
		}
	}

	public static bool CreateErrorDialogOutput(string message, string details)
	{
		if (!DumpsEnabled)
		{
			return false;
		}
		if (!IsFileUploadAllowed())
		{
			return false;
		}
		bool dumpRequired = false;
		string stackTrace = GetStackTrace();
		try
		{
			if (ParseRulesForErrorMessage(message, stackTrace, ref dumpRequired))
			{
				if (!Directory.Exists(dumpFolderPath))
				{
					Directory.CreateDirectory(dumpFolderPath);
				}
				string path = GenerateUniqueFileName("ErrorDialog", ".txt");
				string text = Path.Combine(dumpFolderPath, path);
				using (StreamWriter wrt = new StreamWriter(text))
				{
					WriteSessionInfo(wrt);
					WriteErrorMessage(wrt, message, details);
					WriteStackTrace(wrt, stackTrace);
				}
				UploadFile(text);
				IncrementUploadCounter();
				if (dumpRequired)
				{
					CreateMiniDumpForErrorDialog(message);
					return true;
				}
			}
		}
		catch
		{
		}
		finally
		{
			IncrementUploadCounter();
			if (dumpRequired)
			{
				IncrementUploadCounter();
			}
		}
		return false;
	}

	public static void CreateStackTraceOutput(string context, Exception ex)
	{
		if (!DumpsEnabled || !IsFileUploadAllowed())
		{
			return;
		}
		bool dumpRequired = false;
		string stackTrace = GetStackTrace();
		if (!ParseRulesForException(ex, stackTrace, ref dumpRequired))
		{
			return;
		}
		try
		{
			if (!Directory.Exists(dumpFolderPath))
			{
				Directory.CreateDirectory(dumpFolderPath);
			}
			string path = GenerateUniqueFileName(context, ".txt");
			string text = Path.Combine(dumpFolderPath, path);
			using (StreamWriter wrt = new StreamWriter(text))
			{
				WriteSessionInfo(wrt);
				WriteException(wrt, ex);
				WriteStackTrace(wrt, stackTrace);
			}
			UploadFile(text);
			if (dumpRequired)
			{
				string filePath = CreateMiniDump(Process.GetCurrentProcess().Id, "FirstChance", full: false);
				UploadFile(filePath);
				IncrementUploadCounter();
			}
		}
		catch
		{
		}
		finally
		{
			IncrementUploadCounter();
			if (dumpRequired)
			{
				IncrementUploadCounter();
			}
		}
	}

	public static void CreateGenericEventOutput(string context, string data)
	{
		if (!DumpsEnabled || !IsFileUploadAllowed())
		{
			return;
		}
		bool dumpRequired = false;
		string stackTrace = GetStackTrace();
		if (!ParseRulesForGenericEvent(context, data, stackTrace, ref dumpRequired))
		{
			return;
		}
		try
		{
			if (!Directory.Exists(dumpFolderPath))
			{
				Directory.CreateDirectory(dumpFolderPath);
			}
			string path = GenerateUniqueFileName(context, ".txt");
			string text = Path.Combine(dumpFolderPath, path);
			using (StreamWriter wrt = new StreamWriter(text))
			{
				WriteSessionInfo(wrt);
				WriteCustomData(wrt, data);
				WriteStackTrace(wrt, stackTrace);
			}
			UploadFile(text);
			if (dumpRequired)
			{
				string filePath = CreateMiniDump(Process.GetCurrentProcess().Id, context, full: false);
				UploadFile(filePath);
				IncrementUploadCounter();
			}
		}
		catch
		{
		}
		finally
		{
			IncrementUploadCounter();
			if (dumpRequired)
			{
				IncrementUploadCounter();
			}
		}
	}

	public static void CreateMiniDump(Exception ex, string context, bool fatal)
	{
		if (DumpsEnabled && IsFileUploadAllowed())
		{
			CreateStackTraceOutput(context, ex);
			string errorText = ((ex == null) ? "There are no details available." : $"Error: {ex.GetType().FullName} {ex.Message}\r\n\r\nLocation: {GetStackTrace()}");
			ShowErrorReporter(errorText, context, fatal);
		}
	}

	private static void CreateMiniDumpForErrorDialog(string errorMessage)
	{
		string errorText = $"Error: {errorMessage}\r\n\r\nLocation: {GetStackTrace()}";
		ShowErrorReporter(errorText, "ErrorDialog", fatal: false);
	}

	private static void ShowErrorReporter(string errorText, string context, bool fatal)
	{
		string text = ((!fatal) ? "PowerPivot has encountered an error.\r\nError details are listed below.\r\nWould you like to participate in improving PowerPivot experience by sending a full memory dump of Excel process?\r\n(This may take a minute or so. During this time PowerPivot will appear unresponsive.)\r\n                    \r\n" : "PowerPivot has encountered severe error. Application will likely terminate.\r\nError details are listed below.\r\nWould you like to participate in improving PowerPivot experience by sending a full memory dump of Excel process?\r\n(This may take a minute or so. During this time PowerPivot will appear unresponsive.)\r\n                    \r\n");
		using ErrorReporter errorReporter = new ErrorReporter(text + errorText, context);
		errorReporter.ShowDialog();
	}

	[DllImport("dbghelp.dll")]
	internal static extern bool MiniDumpWriteDump(IntPtr hProcess, int ProcessId, IntPtr hFile, int DumpType, IntPtr excepInfo, IntPtr UserStreamParam, IntPtr CallackParam);

	[DllImport("kernel32.dll")]
	private static extern int GetCurrentThreadId();

	public static string CreateMiniDump(int processId, string context, bool full)
	{
		string path = GenerateUniqueFileName(context, ".dmp");
		string text = Path.Combine(dumpFolderPath, path);
		ProcessId = processId;
		int currentThreadId = GetCurrentThreadId();
		MinidumpExceptionInfo exceptionInfo = default(MinidumpExceptionInfo);
		exceptionInfo.ThreadId = currentThreadId;
		exceptionInfo.ExceptionPointers = Marshal.GetExceptionPointers();
		exceptionInfo.ClientPointers = false;
		CreateMiniDumpInternal(text, exceptionInfo, full ? 2 : 0);
		return text;
	}

	private static void CreateMiniDumpInternal(string dumpFullPath, MinidumpExceptionInfo exceptionInfo, int dumpType)
	{
		using FileStream fileStream = new FileStream(dumpFullPath, FileMode.Create);
		Process processById = Process.GetProcessById(ProcessId);
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(exceptionInfo));
		try
		{
			Marshal.StructureToPtr(exceptionInfo, intPtr, fDeleteOld: false);
			if (!MiniDumpWriteDump(processById.Handle, processById.Id, fileStream.SafeFileHandle.DangerousGetHandle(), dumpType, exceptionInfo.ClientPointers ? intPtr : IntPtr.Zero, IntPtr.Zero, IntPtr.Zero))
			{
				Marshal.GetLastWin32Error();
			}
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
	}

	private static string GetStackTrace()
	{
		try
		{
			return Environment.StackTrace;
		}
		catch (ArgumentOutOfRangeException)
		{
			return string.Empty;
		}
	}

	private static string GenerateUniqueFileName(string context, string extension)
	{
		return string.Format("{0}_{1}_{2}_{3}{4}", Environment.UserName, context, sessionGuidStr, Guid.NewGuid().ToString("N"), extension);
	}

	private static void UploadFile(string filePath)
	{
		if (!File.Exists(filePath))
		{
			return;
		}
		try
		{
			string fileName = Path.GetFileName(filePath);
			File.Copy(filePath, Path.Combine(DumpCopyPath, fileName));
			successfulUploads++;
		}
		catch
		{
			failedUploads++;
		}
		try
		{
			File.Delete(filePath);
		}
		catch
		{
		}
	}

	private static void WriteProgramVersion(StreamWriter wrt)
	{
		if (processVersion == null)
		{
			try
			{
				processVersion = Process.GetCurrentProcess().MainModule.FileVersionInfo.ProductVersion;
			}
			catch
			{
				processVersion = new Version(0, 0, 0, 0).ToString();
			}
		}
		if (moduleVersion == null)
		{
			try
			{
				object[] customAttributes = Assembly.GetCallingAssembly().GetCustomAttributes(typeof(AssemblyFileVersionAttribute), inherit: false);
				if (customAttributes.Length > 0)
				{
					moduleVersion = ((AssemblyFileVersionAttribute)customAttributes[0]).Version;
				}
				if (string.IsNullOrEmpty(moduleVersion))
				{
					moduleVersion = new Version(0, 0, 0, 0).ToString();
				}
			}
			catch
			{
				moduleVersion = new Version(0, 0, 0, 0).ToString();
			}
		}
		wrt.WriteLine("____Program Version__________");
		wrt.WriteLine(processVersion);
		wrt.WriteLine("____Module Version__________");
		wrt.WriteLine(moduleVersion);
	}

	private static void WriteStackTrace(StreamWriter wrt, string stackTrace)
	{
		wrt.WriteLine("____Thread Stack_______________");
		wrt.WriteLine(stackTrace);
	}

	private static void WriteErrorMessage(StreamWriter wrt, string message, string details)
	{
		wrt.WriteLine("_________Error Message__________");
		wrt.WriteLine(message);
		wrt.WriteLine("_________Error Details__________");
		wrt.WriteLine(details);
	}

	private static void WriteException(StreamWriter wrt, Exception ex)
	{
		wrt.WriteLine("____Exception Message__________");
		wrt.WriteLine(ex.Message);
		wrt.WriteLine("____Exception Stack____________");
		wrt.WriteLine(ex.StackTrace);
		wrt.WriteLine("____Exception Type_____________");
		wrt.WriteLine(ex.GetType());
		wrt.WriteLine("____Exception Source___________");
		wrt.WriteLine(ex.Source);
	}

	private static void WriteCustomData(StreamWriter wrt, string data)
	{
		wrt.WriteLine("____Data______________________");
		wrt.WriteLine(data);
	}

	private static void WriteSessionInfo(StreamWriter wrt)
	{
		wrt.WriteLine("___Session Guid_______________");
		wrt.WriteLine(sessionGuidStr);
		WriteProgramVersion(wrt);
	}

	private static void ReadRules()
	{
		List<Tuple<string[], string[], string[], bool>> list = new List<Tuple<string[], string[], string[], bool>>();
		try
		{
			bool flag = false;
			using (StreamReader streamReader = new StreamReader(RulesSettingsFilePath))
			{
				while (!streamReader.EndOfStream)
				{
					string text = streamReader.ReadLine();
					if (string.IsNullOrEmpty(text))
					{
						continue;
					}
					text = text.Trim();
					if (text.IndexOf("==") == 0)
					{
						if (!flag)
						{
							try
							{
								string text2 = null;
								if (text != null)
								{
									text2 = text.Substring(2);
								}
								if (!string.IsNullOrEmpty(text2))
								{
									text2 = text2.Trim();
									Uri uri = new Uri(text2, UriKind.Absolute);
									if (uri != null)
									{
										DumpCopyPath = text2;
									}
								}
							}
							catch
							{
							}
						}
						flag = true;
						continue;
					}
					string[] array = text.Split(',');
					if (array == null || array.Length <= 0)
					{
						continue;
					}
					string[] item = null;
					string[] item2 = null;
					string[] item3 = null;
					bool item4 = false;
					foreach (string text3 in array)
					{
						string[] array2 = text3.Split('=');
						if (array2 != null && array2.Length == 2 && !string.IsNullOrEmpty(array2[0]) && !string.IsNullOrEmpty(array2[1]))
						{
							if (string.CompareOrdinal(array2[0].Trim(), "EXCEPTION") == 0)
							{
								item = array2[1].Split(':');
							}
							if (string.CompareOrdinal(array2[0].Trim(), "STACKTRACE") == 0)
							{
								item2 = array2[1].Split(':');
							}
							if (string.CompareOrdinal(array2[0].Trim(), "MESSAGE") == 0)
							{
								item3 = array2[1].Split(':');
							}
							if (string.CompareOrdinal(array2[0].Trim(), "INCLUDE") == 0)
							{
								item4 = bool.Parse(array2[1]);
							}
						}
					}
					list.Add(new Tuple<string[], string[], string[], bool>(item, item2, item3, item4));
				}
			}
			rules = list;
		}
		catch (Exception ex)
		{
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(RulesErrorsFilePath))
				{
					streamWriter.WriteLine(ex.Message);
				}
				if (rules == null || rules.Count == 0)
				{
					rules = list;
				}
			}
			catch
			{
			}
		}
	}

	static UnhandledExceptionSink()
	{
		sessionGuidStr = Guid.NewGuid().ToString("N");
		dumpFolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PowerPivotDumps");
		dumpCopyPath = null;
		dumpsEnabled = null;
		UploadsForLastHour = 0;
		LastHourStartedAt = DateTime.MinValue;
		successfulUploads = 0;
		failedUploads = 0;
		processVersion = null;
		moduleVersion = null;
		telemetryConfigFolderPath = null;
		rules = new List<Tuple<string[], string[], string[], bool>>();
		if (DumpsEnabled)
		{
			ReadRules();
		}
	}

	private static bool ParseRulesForException(Exception ex, string stackTrace, ref bool dumpRequired)
	{
		try
		{
			dumpRequired = false;
			if (rules == null)
			{
				return true;
			}
			foreach (Tuple<string[], string[], string[], bool> rule in rules)
			{
				bool flag = false;
				bool flag2 = true;
				bool flag3 = true;
				bool flag4 = true;
				flag2 = IsRuletMatch(ex.GetType().ToString(), rule.Item1);
				flag4 = IsRuletMatch(stackTrace, rule.Item2);
				flag3 = IsRuletMatch(ex.Message, rule.Item3);
				if (flag2 && flag3 && flag4)
				{
					flag = true;
				}
				if (flag && rule.Item4)
				{
					dumpRequired = true;
					return true;
				}
				if (flag)
				{
					return false;
				}
			}
			return true;
		}
		catch
		{
			return true;
		}
	}

	private static bool ParseRulesForErrorMessage(string errorMessage, string stackTrace, ref bool dumpRequired)
	{
		return ParseRulesForGenericEvent("Microsoft.AnalysisServices.Common.ErrorDialog", errorMessage, stackTrace, ref dumpRequired);
	}

	private static bool ParseRulesForGenericEvent(string context, string data, string stackTrace, ref bool dumpRequired)
	{
		try
		{
			dumpRequired = false;
			if (rules == null)
			{
				return true;
			}
			foreach (Tuple<string[], string[], string[], bool> rule in rules)
			{
				bool flag = false;
				bool flag2 = true;
				bool flag3 = true;
				bool flag4 = true;
				flag2 = IsRuletMatch(context, rule.Item1);
				flag4 = IsRuletMatch(stackTrace, rule.Item2);
				flag3 = IsRuletMatch(data, rule.Item3);
				if (flag2 && flag3 && flag4)
				{
					flag = true;
				}
				if (flag && rule.Item4)
				{
					dumpRequired = true;
					return true;
				}
				if (flag)
				{
					return false;
				}
			}
			return true;
		}
		catch
		{
			return true;
		}
	}

	private static bool IsRuletMatch(string matchedString, string[] toMatchStrings)
	{
		if (toMatchStrings == null)
		{
			return true;
		}
		foreach (string text in toMatchStrings)
		{
			if (!string.IsNullOrEmpty(text))
			{
				matchedString = matchedString.Trim();
				string text2 = text.Trim();
				if (matchedString.IndexOf(text2, StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf(matchedString, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
		}
		return false;
	}
}
