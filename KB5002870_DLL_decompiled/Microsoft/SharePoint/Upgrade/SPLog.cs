using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPLog
{
	private static Dictionary<string, SPLog> s_logs = new Dictionary<string, SPLog>();

	private string m_category = string.Empty;

	private static LogLevel s_fileloglevelDefault = LogLevel.None;

	private static LogLevel s_siteloglevelDefault = LogLevel.Info;

	private static string s_pattern = "{0:MM/dd/yyyy HH:mm:ss.ff}\t{1} (0x{2:X4})\t0x{3:X4}\t{4}\t{5}\t{6}\t{7}\t{8}\t{9}";

	private static string s_headerPattern = "Timestamp              \tProcess                                 \tTID   \tArea                          \tCategory                      \tEventID\tLevel     \tMessage \tCorrelation";

	private static string s_pattern_sessionError = "{0}\t({1}:{2})";

	private static uint s_tagID = 808464432u;

	internal SPUpgradeSession Session => SPUpgradeSession.ThreadLocalInstance;

	internal static LogLevel DefaultFileLogLevel
	{
		get
		{
			if (s_fileloglevelDefault == LogLevel.None)
			{
				s_fileloglevelDefault = LogLevel.Debug;
				int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "UpgradeLogLevelOverride", (int)s_fileloglevelDefault);
				if (localMachineRegistryValue >= 1 && localMachineRegistryValue <= 5)
				{
					s_fileloglevelDefault = (LogLevel)localMachineRegistryValue;
				}
			}
			return s_fileloglevelDefault;
		}
	}

	internal static LogLevel DefaultSiteLogLevel => s_siteloglevelDefault;

	internal string Category => m_category;

	internal SPLog(string category)
	{
		if (category == null)
		{
			throw new ArgumentNullException("category");
		}
		m_category = category;
	}

	public static SPLog GetInstance(string category)
	{
		if (category == null)
		{
			throw new ArgumentNullException("category");
		}
		if (!s_logs.ContainsKey(category))
		{
			lock (s_logs)
			{
				if (!s_logs.ContainsKey(category))
				{
					s_logs[category] = new SPLog(category);
				}
			}
		}
		return s_logs[category];
	}

	public static SPLog GetInstance(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		return GetInstance(type.Name);
	}

	public static SPLog GetInstance(Type type, MethodInfo method)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		return GetInstance(type.FullName + "::" + method.Name);
	}

	internal bool ShouldLog(LogLevel logLevel)
	{
		if (!ShouldLogToFile(logLevel) && !ShouldLogToSite(logLevel))
		{
			return ShouldLogToULS(logLevel);
		}
		return true;
	}

	internal bool ShouldLogToSite(LogLevel logLevel)
	{
		return DefaultSiteLogLevel <= logLevel;
	}

	internal bool ShouldLogToFile(LogLevel logLevel)
	{
		return DefaultFileLogLevel <= logLevel;
	}

	internal bool ShouldLogToULS(LogLevel logLevel)
	{
		return ULS.ShouldTrace(ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevelFromLogLevel(logLevel));
	}

	public void WriteLog(string format, LogLevel level, params object[] args)
	{
		WriteLogTag(s_tagID, string.Format(CultureInfo.InvariantCulture, format, args), level);
	}

	public void WriteLogTag(uint tagID, string format, LogLevel level, params object[] args)
	{
		WriteLogTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args), level);
	}

	private static void WriteToFile(string f, string s)
	{
		StreamWriter streamWriter = null;
		try
		{
			SPUpgradeLogFileManager instance = SPUpgradeLogFileManager.Instance;
			SPUpgradeSession threadLocalInstance = SPUpgradeSession.ThreadLocalInstance;
			SPUpgradeSiteSession sPUpgradeSiteSession = threadLocalInstance as SPUpgradeSiteSession;
			Guid sessionId = threadLocalInstance.Id;
			if (sPUpgradeSiteSession != null)
			{
				sessionId = sPUpgradeSiteSession.RootUpgradeSessionId;
			}
			if (!instance.HadData(sessionId, f))
			{
				instance.Log(sessionId, f, s_headerPattern);
			}
			instance.Log(sessionId, f, s);
		}
		catch (Exception value)
		{
			FileInfo fileInfo = new FileInfo(Path.Combine(Path.GetTempPath(), "SPLogOverflow.log"));
			StreamWriter streamWriter2 = null;
			if (fileInfo.Exists)
			{
				streamWriter2 = fileInfo.AppendText();
			}
			else
			{
				streamWriter2 = fileInfo.CreateText();
				streamWriter2.WriteLine(s_headerPattern);
			}
			streamWriter2.AutoFlush = true;
			streamWriter2.WriteLine(value);
			streamWriter2.WriteLine(s);
			streamWriter2.Close();
		}
		finally
		{
			streamWriter?.Close();
		}
	}

	public void WriteLog(string output, LogLevel level)
	{
		WriteLogTag(s_tagID, Session, output, level);
	}

	public void WriteLogTag(uint tagID, string output, LogLevel level)
	{
		WriteLogTag(tagID, Session, output, level);
	}

	private void WriteLogTag(uint tagID, SPUpgradeSession session, string output, LogLevel level)
	{
		if (session != null)
		{
			switch (level)
			{
			case LogLevel.Error:
				session.IncrementErrorCount();
				if (!string.IsNullOrEmpty(output))
				{
					string ellipsisString = SPMobileUtility.GetEllipsisString(output, 2048);
					string tagFromiTag = TaggingUtilities.GetTagFromiTag(tagID);
					string error = string.Format(CultureInfo.InvariantCulture, s_pattern_sessionError, new object[3]
					{
						ellipsisString,
						SPResource.GetString("ErrorTagLabel"),
						tagFromiTag
					});
					session.AddToErrorsList(error);
				}
				session.UpdateIfStale();
				break;
			case LogLevel.Warning:
				session.IncrementWarningCount();
				session.UpdateIfStale();
				break;
			}
		}
		if (output == null || !ShouldLog(level))
		{
			return;
		}
		string text = null;
		DateTime now = DateTime.Now;
		output = output.Replace('\n', ' ');
		output = output.Replace('\r', ' ');
		output = output.Replace('\t', ' ');
		string tagFromiTag2 = TaggingUtilities.GetTagFromiTag(tagID);
		string text2 = string.Format(CultureInfo.InvariantCulture, s_pattern, now, SPSecurity.ProcessName, SPSecurity.ProcessId, SPGlobal.GetUnmanagedThreadId(), "SharePoint Foundation Upgrade", m_category, tagFromiTag2, GetLogLevelString(level), output, ULS.CorrelationGet().ToString());
		bool flag = false;
		SPUpgradeSiteSession sPUpgradeSiteSession = null;
		if (session != null)
		{
			sPUpgradeSiteSession = session as SPUpgradeSiteSession;
			if (sPUpgradeSiteSession != null)
			{
				flag = sPUpgradeSiteSession.HasRootUpgradeSession;
			}
			if (session.LogFilePath != null)
			{
				if (sPUpgradeSiteSession != null)
				{
					if (ShouldLogToSite(level))
					{
						WriteToSite(sPUpgradeSiteSession.SiteLogFile, text2);
					}
					if (flag)
					{
						WriteToFile(sPUpgradeSiteSession.RootUpgradeSession.LogFilePath, text2);
					}
					else
					{
						WriteToFile(session.LogFilePath, text2);
					}
				}
				else
				{
					WriteToFile(session.LogFilePath, text2);
				}
			}
			else
			{
				text = text2;
			}
			if (session.ErrorFilePath != null && level >= LogLevel.Warning)
			{
				string text3 = session.ContextObjectName;
				if (text3 == null)
				{
					text3 = "No context object";
				}
				string s = string.Format(CultureInfo.InvariantCulture, s_pattern, now, SPSecurity.ProcessName, SPSecurity.ProcessId, SPGlobal.GetUnmanagedThreadId(), "SharePoint Foundation Upgrade", m_category, tagFromiTag2, GetLogLevelString(LogLevel.Info), text3, ULS.CorrelationGet().ToString());
				if (sPUpgradeSiteSession != null)
				{
					if (ShouldLogToSite(level))
					{
						WriteToSite(sPUpgradeSiteSession.SiteErrorFile, s);
						WriteToSite(sPUpgradeSiteSession.SiteErrorFile, text2);
					}
					if (flag)
					{
						WriteToFile(sPUpgradeSiteSession.RootUpgradeSession.ErrorFilePath, s);
						WriteToFile(sPUpgradeSiteSession.RootUpgradeSession.ErrorFilePath, text2);
					}
					else
					{
						WriteToFile(session.ErrorFilePath, s);
						WriteToFile(session.ErrorFilePath, text2);
					}
				}
				else
				{
					WriteToFile(session.ErrorFilePath, s);
					WriteToFile(session.ErrorFilePath, text2);
				}
			}
		}
		else
		{
			text = text2;
		}
		if (text == null && (ShouldLogToULS(LogLevel.Debug) || level == LogLevel.Error))
		{
			text = text2;
		}
		if (text != null)
		{
			ULS.SendTraceTag((tagID == s_tagID) ? 1717728823u : tagID, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevelFromLogLevel(level), text);
		}
	}

	public void WriteLog(string format, Exception exception, LogLevel level, params object[] args)
	{
		WriteLogTag(s_tagID, format, exception, level, args);
	}

	public void WriteLogTag(uint tagID, string format, Exception exception, LogLevel level, params object[] args)
	{
		WriteLogTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args), exception, level);
	}

	public void WriteLog(string output, Exception exception, LogLevel level)
	{
		WriteLogTag(s_tagID, output, exception, level);
	}

	public void WriteLogTag(uint tagID, string output, Exception exception, LogLevel level)
	{
		WriteLogTag(tagID, output, level);
		if (exception != null)
		{
			if (exception.InnerException != null)
			{
				WriteLogTag(tagID, "Inner Exception: " + exception.InnerException.Message, level);
				WriteLogTag(tagID, exception.InnerException.StackTrace, level);
			}
			WriteLogTag(tagID, "Exception: " + exception.Message, level);
			WriteLogTag(tagID, exception.StackTrace, level);
		}
	}

	private static void WriteToSite(SPUpgradeLogSiteFile file, string s)
	{
		if (!file.HadData)
		{
			file.Log(s_headerPattern);
		}
		file.Log(s);
	}

	internal void FlushSiteLogs()
	{
		SPUpgradeSiteSession sPUpgradeSiteSession = Session as SPUpgradeSiteSession;
		if (sPUpgradeSiteSession != null && sPUpgradeSiteSession.MaintenanceLogsEnsured)
		{
			if (sPUpgradeSiteSession.SiteLogFile.HadData)
			{
				sPUpgradeSiteSession.SiteLogFile.Flush();
			}
			if (sPUpgradeSiteSession.SiteErrorFile.HadData)
			{
				sPUpgradeSiteSession.SiteErrorFile.Flush();
			}
		}
	}

	public void Debug(string format, params object[] args)
	{
		DebugTag(s_tagID, format, args);
	}

	public void DebugTag(uint tagID, string format, params object[] args)
	{
		DebugTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args));
	}

	public void Debug(string output)
	{
		DebugTag(s_tagID, output);
	}

	public void DebugTag(uint tagID, string output)
	{
		WriteLogTag(tagID, output, LogLevel.Debug);
	}

	public void Verbose(string format, params object[] args)
	{
		VerboseTag(s_tagID, format, args);
	}

	public void VerboseTag(uint tagID, string format, params object[] args)
	{
		VerboseTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args));
	}

	public void Verbose(string output)
	{
		VerboseTag(s_tagID, output);
	}

	public void VerboseTag(uint tagID, string output)
	{
		WriteLogTag(tagID, output, LogLevel.Verbose);
	}

	public void Info(string format, params object[] args)
	{
		InfoTag(s_tagID, format, args);
	}

	public void InfoTag(uint tagID, string format, params object[] args)
	{
		InfoTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args));
	}

	public void Info(string output)
	{
		InfoTag(s_tagID, output);
	}

	public void InfoTag(uint tagID, string output)
	{
		WriteLogTag(tagID, output, LogLevel.Info);
	}

	public void Warning(string format, params object[] args)
	{
		WarningTag(s_tagID, format, args);
	}

	public void WarningTag(uint tagID, string format, params object[] args)
	{
		WarningTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args));
	}

	public void Warning(string output)
	{
		WarningTag(s_tagID, output);
	}

	public void WarningTag(uint tagID, string output)
	{
		WriteLogTag(tagID, output, LogLevel.Warning);
	}

	public void Error(string format, params object[] args)
	{
		ErrorTag(s_tagID, format, args);
	}

	public void ErrorTag(uint tagID, string format, params object[] args)
	{
		ErrorTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args));
	}

	public void Error(string output)
	{
		ErrorTag(s_tagID, output);
	}

	public void ErrorTag(uint tagID, string output)
	{
		ErrorTag(tagID, Session, output);
	}

	public void Error(SPUpgradeSession session, string output)
	{
		ErrorTag(s_tagID, session, output);
	}

	public void ErrorTag(uint tagID, SPUpgradeSession session, string output)
	{
		WriteLogTag(tagID, session, output, LogLevel.Error);
	}

	public void Verbose(string format, Exception exception, params object[] args)
	{
		VerboseTag(s_tagID, format, exception, args);
	}

	public void VerboseTag(uint tagID, string format, Exception exception, params object[] args)
	{
		VerboseTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args), exception);
	}

	public void Verbose(string output, Exception exception)
	{
		VerboseTag(s_tagID, output, exception);
	}

	public void VerboseTag(uint tagID, string output, Exception exception)
	{
		WriteLogTag(tagID, output, exception, LogLevel.Verbose);
	}

	public void Debug(string format, Exception exception, params object[] args)
	{
		DebugTag(s_tagID, format, exception, args);
	}

	public void DebugTag(uint tagID, string format, Exception exception, params object[] args)
	{
		DebugTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args), exception);
	}

	public void Debug(string output, Exception exception)
	{
		DebugTag(s_tagID, output, exception);
	}

	public void DebugTag(uint tagID, string output, Exception exception)
	{
		WriteLogTag(tagID, output, exception, LogLevel.Debug);
	}

	public void Info(string format, Exception exception, params object[] args)
	{
		InfoTag(s_tagID, format, exception, args);
	}

	public void InfoTag(uint tagID, string format, Exception exception, params object[] args)
	{
		InfoTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args), exception);
	}

	public void Info(string output, Exception exception)
	{
		InfoTag(s_tagID, output, exception);
	}

	public void InfoTag(uint tagID, string output, Exception exception)
	{
		WriteLogTag(tagID, output, exception, LogLevel.Info);
	}

	public void Warning(string format, Exception exception, params object[] args)
	{
		WarningTag(s_tagID, format, exception, args);
	}

	public void WarningTag(uint tagID, string format, Exception exception, params object[] args)
	{
		WarningTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args), exception);
	}

	public void Warning(string output, Exception exception)
	{
		WarningTag(s_tagID, output, exception);
	}

	public void WarningTag(uint tagID, string output, Exception exception)
	{
		WriteLogTag(tagID, output, exception, LogLevel.Warning);
	}

	public void Error(string format, Exception exception, params object[] args)
	{
		ErrorTag(s_tagID, format, exception, args);
	}

	public void ErrorTag(uint tagID, string format, Exception exception, params object[] args)
	{
		ErrorTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args), exception);
	}

	public void Error(string output, Exception exception)
	{
		ErrorTag(s_tagID, output, exception);
	}

	public void ErrorTag(uint tagID, string output, Exception exception)
	{
		WriteLogTag(tagID, output, exception, LogLevel.Error);
	}

	internal void Fail(string strFormat, params object[] args)
	{
		Error(string.Format(CultureInfo.InvariantCulture, strFormat, args));
	}

	internal static void Invalidate()
	{
		StackTrace stackTrace = new StackTrace(fNeedFileInfo: false);
		ULS.SendTraceTag(959935027u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Upgrade log is being invalidated. Stack Trace = {0}", stackTrace.ToString());
		s_logs.Clear();
	}

	private static string GetLogLevelString(LogLevel logLevel)
	{
		return logLevel switch
		{
			LogLevel.Verbose => "VERBOSE", 
			LogLevel.Debug => "DEBUG", 
			LogLevel.Info => "INFO", 
			LogLevel.Warning => "WARNING", 
			LogLevel.Error => "ERROR", 
			_ => "UNKNOWN", 
		};
	}

	private static ULSTraceLevel ULSTraceLevelFromLogLevel(LogLevel logLevel)
	{
		return logLevel switch
		{
			LogLevel.Verbose => ULSTraceLevel.Verbose, 
			LogLevel.Debug => ULSTraceLevel.Medium, 
			LogLevel.Info => ULSTraceLevel.High, 
			LogLevel.Warning => ULSTraceLevel.Monitorable, 
			_ => ULSTraceLevel.Unexpected, 
		};
	}

	private bool CanWriteToConsole()
	{
		if (!Environment.UserInteractive)
		{
			return false;
		}
		try
		{
			TextWriter textWriter = Console.Out;
			return textWriter != null;
		}
		catch (IOException)
		{
			return false;
		}
	}

	public void WriteToConsole(string output, bool overwrite = false)
	{
		if (!CanWriteToConsole())
		{
			return;
		}
		try
		{
			if (overwrite)
			{
				Console.SetCursorPosition(0, Console.CursorTop);
			}
			Console.Write(output);
			Console.OpenStandardOutput().Flush();
		}
		catch (IOException)
		{
		}
	}
}
