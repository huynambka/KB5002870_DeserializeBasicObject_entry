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

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003083 RID: 12419
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPLog
	{
		// Token: 0x0601E06A RID: 122986 RVA: 0x00A6057E File Offset: 0x00A5E77E
		internal SPLog(string category)
		{
			if (category == null)
			{
				throw new ArgumentNullException("category");
			}
			this.m_category = category;
		}

		// Token: 0x17009A80 RID: 39552
		// (get) Token: 0x0601E06B RID: 122987 RVA: 0x00A605A6 File Offset: 0x00A5E7A6
		internal SPUpgradeSession Session
		{
			get
			{
				return SPUpgradeSession.ThreadLocalInstance;
			}
		}

		// Token: 0x17009A81 RID: 39553
		// (get) Token: 0x0601E06C RID: 122988 RVA: 0x00A605B0 File Offset: 0x00A5E7B0
		internal static LogLevel DefaultFileLogLevel
		{
			get
			{
				if (SPLog.s_fileloglevelDefault == LogLevel.None)
				{
					SPLog.s_fileloglevelDefault = LogLevel.Debug;
					int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<int>(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "UpgradeLogLevelOverride", (int)SPLog.s_fileloglevelDefault);
					if (localMachineRegistryValue >= 1 && localMachineRegistryValue <= 5)
					{
						SPLog.s_fileloglevelDefault = (LogLevel)localMachineRegistryValue;
					}
				}
				return SPLog.s_fileloglevelDefault;
			}
		}

		// Token: 0x17009A82 RID: 39554
		// (get) Token: 0x0601E06D RID: 122989 RVA: 0x00A605FC File Offset: 0x00A5E7FC
		internal static LogLevel DefaultSiteLogLevel
		{
			get
			{
				return SPLog.s_siteloglevelDefault;
			}
		}

		// Token: 0x17009A83 RID: 39555
		// (get) Token: 0x0601E06E RID: 122990 RVA: 0x00A60603 File Offset: 0x00A5E803
		internal string Category
		{
			get
			{
				return this.m_category;
			}
		}

		// Token: 0x0601E06F RID: 122991 RVA: 0x00A6060C File Offset: 0x00A5E80C
		public static SPLog GetInstance(string category)
		{
			if (category == null)
			{
				throw new ArgumentNullException("category");
			}
			if (!SPLog.s_logs.ContainsKey(category))
			{
				lock (SPLog.s_logs)
				{
					if (!SPLog.s_logs.ContainsKey(category))
					{
						SPLog.s_logs[category] = new SPLog(category);
					}
				}
			}
			return SPLog.s_logs[category];
		}

		// Token: 0x0601E070 RID: 122992 RVA: 0x00A6068C File Offset: 0x00A5E88C
		public static SPLog GetInstance(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return SPLog.GetInstance(type.Name);
		}

		// Token: 0x0601E071 RID: 122993 RVA: 0x00A606B0 File Offset: 0x00A5E8B0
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
			return SPLog.GetInstance(type.FullName + "::" + method.Name);
		}

		// Token: 0x0601E072 RID: 122994 RVA: 0x00A60700 File Offset: 0x00A5E900
		internal bool ShouldLog(LogLevel logLevel)
		{
			return this.ShouldLogToFile(logLevel) || this.ShouldLogToSite(logLevel) || this.ShouldLogToULS(logLevel);
		}

		// Token: 0x0601E073 RID: 122995 RVA: 0x00A6071D File Offset: 0x00A5E91D
		internal bool ShouldLogToSite(LogLevel logLevel)
		{
			return SPLog.DefaultSiteLogLevel <= logLevel;
		}

		// Token: 0x0601E074 RID: 122996 RVA: 0x00A6072A File Offset: 0x00A5E92A
		internal bool ShouldLogToFile(LogLevel logLevel)
		{
			return SPLog.DefaultFileLogLevel <= logLevel;
		}

		// Token: 0x0601E075 RID: 122997 RVA: 0x00A60737 File Offset: 0x00A5E937
		internal bool ShouldLogToULS(LogLevel logLevel)
		{
			return ULS.ShouldTrace(ULSCat.msoulscat_WSS_Upgrade, SPLog.ULSTraceLevelFromLogLevel(logLevel));
		}

		// Token: 0x0601E076 RID: 122998 RVA: 0x00A60749 File Offset: 0x00A5E949
		public void WriteLog(string format, LogLevel level, params object[] args)
		{
			this.WriteLogTag(SPLog.s_tagID, string.Format(CultureInfo.InvariantCulture, format, args), level);
		}

		// Token: 0x0601E077 RID: 122999 RVA: 0x00A60763 File Offset: 0x00A5E963
		public void WriteLogTag(uint tagID, string format, LogLevel level, params object[] args)
		{
			this.WriteLogTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args), level);
		}

		// Token: 0x0601E078 RID: 123000 RVA: 0x00A6077C File Offset: 0x00A5E97C
		private static void WriteToFile(string f, string s)
		{
			StreamWriter streamWriter = null;
			try
			{
				SPUpgradeLogFileManager instance = SPUpgradeLogFileManager.Instance;
				SPUpgradeSession threadLocalInstance = SPUpgradeSession.ThreadLocalInstance;
				SPUpgradeSiteSession spupgradeSiteSession = threadLocalInstance as SPUpgradeSiteSession;
				Guid guid = threadLocalInstance.Id;
				if (spupgradeSiteSession != null)
				{
					guid = spupgradeSiteSession.RootUpgradeSessionId;
				}
				if (!instance.HadData(guid, f))
				{
					instance.Log(guid, f, SPLog.s_headerPattern);
				}
				instance.Log(guid, f, s);
			}
			catch (Exception ex)
			{
				FileInfo fileInfo = new FileInfo(Path.Combine(Path.GetTempPath(), "SPLogOverflow.log"));
				StreamWriter streamWriter2;
				if (fileInfo.Exists)
				{
					streamWriter2 = fileInfo.AppendText();
				}
				else
				{
					streamWriter2 = fileInfo.CreateText();
					streamWriter2.WriteLine(SPLog.s_headerPattern);
				}
				streamWriter2.AutoFlush = true;
				streamWriter2.WriteLine(ex);
				streamWriter2.WriteLine(s);
				streamWriter2.Close();
			}
			finally
			{
				if (streamWriter != null)
				{
					streamWriter.Close();
				}
			}
		}

		// Token: 0x0601E079 RID: 123001 RVA: 0x00A60870 File Offset: 0x00A5EA70
		public void WriteLog(string output, LogLevel level)
		{
			this.WriteLogTag(SPLog.s_tagID, this.Session, output, level);
		}

		// Token: 0x0601E07A RID: 123002 RVA: 0x00A60885 File Offset: 0x00A5EA85
		public void WriteLogTag(uint tagID, string output, LogLevel level)
		{
			this.WriteLogTag(tagID, this.Session, output, level);
		}

		// Token: 0x0601E07B RID: 123003 RVA: 0x00A60898 File Offset: 0x00A5EA98
		private void WriteLogTag(uint tagID, SPUpgradeSession session, string output, LogLevel level)
		{
			if (session != null)
			{
				if (level == LogLevel.Error)
				{
					session.IncrementErrorCount();
					if (!string.IsNullOrEmpty(output))
					{
						string ellipsisString = SPMobileUtility.GetEllipsisString(output, 2048);
						string tagFromiTag = TaggingUtilities.GetTagFromiTag(tagID);
						string text = string.Format(CultureInfo.InvariantCulture, SPLog.s_pattern_sessionError, new object[]
						{
							ellipsisString,
							SPResource.GetString("ErrorTagLabel", new object[0]),
							tagFromiTag
						});
						session.AddToErrorsList(text);
					}
					session.UpdateIfStale();
				}
				else if (level == LogLevel.Warning)
				{
					session.IncrementWarningCount();
					session.UpdateIfStale();
				}
			}
			if (output != null && this.ShouldLog(level))
			{
				string text2 = null;
				DateTime now = DateTime.Now;
				output = output.Replace('\n', ' ');
				output = output.Replace('\r', ' ');
				output = output.Replace('\t', ' ');
				string tagFromiTag2 = TaggingUtilities.GetTagFromiTag(tagID);
				string text3 = string.Format(CultureInfo.InvariantCulture, SPLog.s_pattern, new object[]
				{
					now,
					SPSecurity.ProcessName,
					SPSecurity.ProcessId,
					SPGlobal.GetUnmanagedThreadId(),
					"SharePoint Foundation Upgrade",
					this.m_category,
					tagFromiTag2,
					SPLog.GetLogLevelString(level),
					output,
					ULS.CorrelationGet().ToString()
				});
				bool flag = false;
				if (session != null)
				{
					SPUpgradeSiteSession spupgradeSiteSession = session as SPUpgradeSiteSession;
					if (spupgradeSiteSession != null)
					{
						flag = spupgradeSiteSession.HasRootUpgradeSession;
					}
					if (session.LogFilePath != null)
					{
						if (spupgradeSiteSession != null)
						{
							if (this.ShouldLogToSite(level))
							{
								SPLog.WriteToSite(spupgradeSiteSession.SiteLogFile, text3);
							}
							if (flag)
							{
								SPLog.WriteToFile(spupgradeSiteSession.RootUpgradeSession.LogFilePath, text3);
							}
							else
							{
								SPLog.WriteToFile(session.LogFilePath, text3);
							}
						}
						else
						{
							SPLog.WriteToFile(session.LogFilePath, text3);
						}
					}
					else
					{
						text2 = text3;
					}
					if (session.ErrorFilePath != null && level >= LogLevel.Warning)
					{
						string text4 = session.ContextObjectName;
						if (text4 == null)
						{
							text4 = "No context object";
						}
						string text5 = string.Format(CultureInfo.InvariantCulture, SPLog.s_pattern, new object[]
						{
							now,
							SPSecurity.ProcessName,
							SPSecurity.ProcessId,
							SPGlobal.GetUnmanagedThreadId(),
							"SharePoint Foundation Upgrade",
							this.m_category,
							tagFromiTag2,
							SPLog.GetLogLevelString(LogLevel.Info),
							text4,
							ULS.CorrelationGet().ToString()
						});
						if (spupgradeSiteSession != null)
						{
							if (this.ShouldLogToSite(level))
							{
								SPLog.WriteToSite(spupgradeSiteSession.SiteErrorFile, text5);
								SPLog.WriteToSite(spupgradeSiteSession.SiteErrorFile, text3);
							}
							if (flag)
							{
								SPLog.WriteToFile(spupgradeSiteSession.RootUpgradeSession.ErrorFilePath, text5);
								SPLog.WriteToFile(spupgradeSiteSession.RootUpgradeSession.ErrorFilePath, text3);
							}
							else
							{
								SPLog.WriteToFile(session.ErrorFilePath, text5);
								SPLog.WriteToFile(session.ErrorFilePath, text3);
							}
						}
						else
						{
							SPLog.WriteToFile(session.ErrorFilePath, text5);
							SPLog.WriteToFile(session.ErrorFilePath, text3);
						}
					}
				}
				else
				{
					text2 = text3;
				}
				if (text2 == null && (this.ShouldLogToULS(LogLevel.Debug) || level == LogLevel.Error))
				{
					text2 = text3;
				}
				if (text2 != null)
				{
					ULS.SendTraceTag((tagID == SPLog.s_tagID) ? 1717728823U : tagID, ULSCat.msoulscat_WSS_Upgrade, SPLog.ULSTraceLevelFromLogLevel(level), text2);
				}
			}
		}

		// Token: 0x0601E07C RID: 123004 RVA: 0x00A60C17 File Offset: 0x00A5EE17
		public void WriteLog(string format, Exception exception, LogLevel level, params object[] args)
		{
			this.WriteLogTag(SPLog.s_tagID, format, exception, level, args);
		}

		// Token: 0x0601E07D RID: 123005 RVA: 0x00A60C29 File Offset: 0x00A5EE29
		public void WriteLogTag(uint tagID, string format, Exception exception, LogLevel level, params object[] args)
		{
			this.WriteLogTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args), exception, level);
		}

		// Token: 0x0601E07E RID: 123006 RVA: 0x00A60C42 File Offset: 0x00A5EE42
		public void WriteLog(string output, Exception exception, LogLevel level)
		{
			this.WriteLogTag(SPLog.s_tagID, output, exception, level);
		}

		// Token: 0x0601E07F RID: 123007 RVA: 0x00A60C54 File Offset: 0x00A5EE54
		public void WriteLogTag(uint tagID, string output, Exception exception, LogLevel level)
		{
			this.WriteLogTag(tagID, output, level);
			if (exception != null)
			{
				if (exception.InnerException != null)
				{
					this.WriteLogTag(tagID, "Inner Exception: " + exception.InnerException.Message, level);
					this.WriteLogTag(tagID, exception.InnerException.StackTrace, level);
				}
				this.WriteLogTag(tagID, "Exception: " + exception.Message, level);
				this.WriteLogTag(tagID, exception.StackTrace, level);
			}
		}

		// Token: 0x0601E080 RID: 123008 RVA: 0x00A60CD0 File Offset: 0x00A5EED0
		private static void WriteToSite(SPUpgradeLogSiteFile file, string s)
		{
			if (!file.HadData)
			{
				file.Log(SPLog.s_headerPattern);
			}
			file.Log(s);
		}

		// Token: 0x0601E081 RID: 123009 RVA: 0x00A60CEC File Offset: 0x00A5EEEC
		internal void FlushSiteLogs()
		{
			SPUpgradeSiteSession spupgradeSiteSession = this.Session as SPUpgradeSiteSession;
			if (spupgradeSiteSession != null && spupgradeSiteSession.MaintenanceLogsEnsured)
			{
				if (spupgradeSiteSession.SiteLogFile.HadData)
				{
					spupgradeSiteSession.SiteLogFile.Flush();
				}
				if (spupgradeSiteSession.SiteErrorFile.HadData)
				{
					spupgradeSiteSession.SiteErrorFile.Flush();
				}
			}
		}

		// Token: 0x0601E082 RID: 123010 RVA: 0x00A60D46 File Offset: 0x00A5EF46
		public void Debug(string format, params object[] args)
		{
			this.DebugTag(SPLog.s_tagID, format, args);
		}

		// Token: 0x0601E083 RID: 123011 RVA: 0x00A60D55 File Offset: 0x00A5EF55
		public void DebugTag(uint tagID, string format, params object[] args)
		{
			this.DebugTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args));
		}

		// Token: 0x0601E084 RID: 123012 RVA: 0x00A60D6A File Offset: 0x00A5EF6A
		public void Debug(string output)
		{
			this.DebugTag(SPLog.s_tagID, output);
		}

		// Token: 0x0601E085 RID: 123013 RVA: 0x00A60D78 File Offset: 0x00A5EF78
		public void DebugTag(uint tagID, string output)
		{
			this.WriteLogTag(tagID, output, LogLevel.Debug);
		}

		// Token: 0x0601E086 RID: 123014 RVA: 0x00A60D83 File Offset: 0x00A5EF83
		public void Verbose(string format, params object[] args)
		{
			this.VerboseTag(SPLog.s_tagID, format, args);
		}

		// Token: 0x0601E087 RID: 123015 RVA: 0x00A60D92 File Offset: 0x00A5EF92
		public void VerboseTag(uint tagID, string format, params object[] args)
		{
			this.VerboseTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args));
		}

		// Token: 0x0601E088 RID: 123016 RVA: 0x00A60DA7 File Offset: 0x00A5EFA7
		public void Verbose(string output)
		{
			this.VerboseTag(SPLog.s_tagID, output);
		}

		// Token: 0x0601E089 RID: 123017 RVA: 0x00A60DB5 File Offset: 0x00A5EFB5
		public void VerboseTag(uint tagID, string output)
		{
			this.WriteLogTag(tagID, output, LogLevel.Verbose);
		}

		// Token: 0x0601E08A RID: 123018 RVA: 0x00A60DC0 File Offset: 0x00A5EFC0
		public void Info(string format, params object[] args)
		{
			this.InfoTag(SPLog.s_tagID, format, args);
		}

		// Token: 0x0601E08B RID: 123019 RVA: 0x00A60DCF File Offset: 0x00A5EFCF
		public void InfoTag(uint tagID, string format, params object[] args)
		{
			this.InfoTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args));
		}

		// Token: 0x0601E08C RID: 123020 RVA: 0x00A60DE4 File Offset: 0x00A5EFE4
		public void Info(string output)
		{
			this.InfoTag(SPLog.s_tagID, output);
		}

		// Token: 0x0601E08D RID: 123021 RVA: 0x00A60DF2 File Offset: 0x00A5EFF2
		public void InfoTag(uint tagID, string output)
		{
			this.WriteLogTag(tagID, output, LogLevel.Info);
		}

		// Token: 0x0601E08E RID: 123022 RVA: 0x00A60DFD File Offset: 0x00A5EFFD
		public void Warning(string format, params object[] args)
		{
			this.WarningTag(SPLog.s_tagID, format, args);
		}

		// Token: 0x0601E08F RID: 123023 RVA: 0x00A60E0C File Offset: 0x00A5F00C
		public void WarningTag(uint tagID, string format, params object[] args)
		{
			this.WarningTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args));
		}

		// Token: 0x0601E090 RID: 123024 RVA: 0x00A60E21 File Offset: 0x00A5F021
		public void Warning(string output)
		{
			this.WarningTag(SPLog.s_tagID, output);
		}

		// Token: 0x0601E091 RID: 123025 RVA: 0x00A60E2F File Offset: 0x00A5F02F
		public void WarningTag(uint tagID, string output)
		{
			this.WriteLogTag(tagID, output, LogLevel.Warning);
		}

		// Token: 0x0601E092 RID: 123026 RVA: 0x00A60E3A File Offset: 0x00A5F03A
		public void Error(string format, params object[] args)
		{
			this.ErrorTag(SPLog.s_tagID, format, args);
		}

		// Token: 0x0601E093 RID: 123027 RVA: 0x00A60E49 File Offset: 0x00A5F049
		public void ErrorTag(uint tagID, string format, params object[] args)
		{
			this.ErrorTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args));
		}

		// Token: 0x0601E094 RID: 123028 RVA: 0x00A60E5E File Offset: 0x00A5F05E
		public void Error(string output)
		{
			this.ErrorTag(SPLog.s_tagID, output);
		}

		// Token: 0x0601E095 RID: 123029 RVA: 0x00A60E6C File Offset: 0x00A5F06C
		public void ErrorTag(uint tagID, string output)
		{
			this.ErrorTag(tagID, this.Session, output);
		}

		// Token: 0x0601E096 RID: 123030 RVA: 0x00A60E7C File Offset: 0x00A5F07C
		public void Error(SPUpgradeSession session, string output)
		{
			this.ErrorTag(SPLog.s_tagID, session, output);
		}

		// Token: 0x0601E097 RID: 123031 RVA: 0x00A60E8B File Offset: 0x00A5F08B
		public void ErrorTag(uint tagID, SPUpgradeSession session, string output)
		{
			this.WriteLogTag(tagID, session, output, LogLevel.Error);
		}

		// Token: 0x0601E098 RID: 123032 RVA: 0x00A60E97 File Offset: 0x00A5F097
		public void Verbose(string format, Exception exception, params object[] args)
		{
			this.VerboseTag(SPLog.s_tagID, format, exception, args);
		}

		// Token: 0x0601E099 RID: 123033 RVA: 0x00A60EA7 File Offset: 0x00A5F0A7
		public void VerboseTag(uint tagID, string format, Exception exception, params object[] args)
		{
			this.VerboseTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args), exception);
		}

		// Token: 0x0601E09A RID: 123034 RVA: 0x00A60EBE File Offset: 0x00A5F0BE
		public void Verbose(string output, Exception exception)
		{
			this.VerboseTag(SPLog.s_tagID, output, exception);
		}

		// Token: 0x0601E09B RID: 123035 RVA: 0x00A60ECD File Offset: 0x00A5F0CD
		public void VerboseTag(uint tagID, string output, Exception exception)
		{
			this.WriteLogTag(tagID, output, exception, LogLevel.Verbose);
		}

		// Token: 0x0601E09C RID: 123036 RVA: 0x00A60ED9 File Offset: 0x00A5F0D9
		public void Debug(string format, Exception exception, params object[] args)
		{
			this.DebugTag(SPLog.s_tagID, format, exception, args);
		}

		// Token: 0x0601E09D RID: 123037 RVA: 0x00A60EE9 File Offset: 0x00A5F0E9
		public void DebugTag(uint tagID, string format, Exception exception, params object[] args)
		{
			this.DebugTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args), exception);
		}

		// Token: 0x0601E09E RID: 123038 RVA: 0x00A60F00 File Offset: 0x00A5F100
		public void Debug(string output, Exception exception)
		{
			this.DebugTag(SPLog.s_tagID, output, exception);
		}

		// Token: 0x0601E09F RID: 123039 RVA: 0x00A60F0F File Offset: 0x00A5F10F
		public void DebugTag(uint tagID, string output, Exception exception)
		{
			this.WriteLogTag(tagID, output, exception, LogLevel.Debug);
		}

		// Token: 0x0601E0A0 RID: 123040 RVA: 0x00A60F1B File Offset: 0x00A5F11B
		public void Info(string format, Exception exception, params object[] args)
		{
			this.InfoTag(SPLog.s_tagID, format, exception, args);
		}

		// Token: 0x0601E0A1 RID: 123041 RVA: 0x00A60F2B File Offset: 0x00A5F12B
		public void InfoTag(uint tagID, string format, Exception exception, params object[] args)
		{
			this.InfoTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args), exception);
		}

		// Token: 0x0601E0A2 RID: 123042 RVA: 0x00A60F42 File Offset: 0x00A5F142
		public void Info(string output, Exception exception)
		{
			this.InfoTag(SPLog.s_tagID, output, exception);
		}

		// Token: 0x0601E0A3 RID: 123043 RVA: 0x00A60F51 File Offset: 0x00A5F151
		public void InfoTag(uint tagID, string output, Exception exception)
		{
			this.WriteLogTag(tagID, output, exception, LogLevel.Info);
		}

		// Token: 0x0601E0A4 RID: 123044 RVA: 0x00A60F5D File Offset: 0x00A5F15D
		public void Warning(string format, Exception exception, params object[] args)
		{
			this.WarningTag(SPLog.s_tagID, format, exception, args);
		}

		// Token: 0x0601E0A5 RID: 123045 RVA: 0x00A60F6D File Offset: 0x00A5F16D
		public void WarningTag(uint tagID, string format, Exception exception, params object[] args)
		{
			this.WarningTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args), exception);
		}

		// Token: 0x0601E0A6 RID: 123046 RVA: 0x00A60F84 File Offset: 0x00A5F184
		public void Warning(string output, Exception exception)
		{
			this.WarningTag(SPLog.s_tagID, output, exception);
		}

		// Token: 0x0601E0A7 RID: 123047 RVA: 0x00A60F93 File Offset: 0x00A5F193
		public void WarningTag(uint tagID, string output, Exception exception)
		{
			this.WriteLogTag(tagID, output, exception, LogLevel.Warning);
		}

		// Token: 0x0601E0A8 RID: 123048 RVA: 0x00A60F9F File Offset: 0x00A5F19F
		public void Error(string format, Exception exception, params object[] args)
		{
			this.ErrorTag(SPLog.s_tagID, format, exception, args);
		}

		// Token: 0x0601E0A9 RID: 123049 RVA: 0x00A60FAF File Offset: 0x00A5F1AF
		public void ErrorTag(uint tagID, string format, Exception exception, params object[] args)
		{
			this.ErrorTag(tagID, string.Format(CultureInfo.InvariantCulture, format, args), exception);
		}

		// Token: 0x0601E0AA RID: 123050 RVA: 0x00A60FC6 File Offset: 0x00A5F1C6
		public void Error(string output, Exception exception)
		{
			this.ErrorTag(SPLog.s_tagID, output, exception);
		}

		// Token: 0x0601E0AB RID: 123051 RVA: 0x00A60FD5 File Offset: 0x00A5F1D5
		public void ErrorTag(uint tagID, string output, Exception exception)
		{
			this.WriteLogTag(tagID, output, exception, LogLevel.Error);
		}

		// Token: 0x0601E0AC RID: 123052 RVA: 0x00A60FE1 File Offset: 0x00A5F1E1
		internal void Fail(string strFormat, params object[] args)
		{
			this.Error(string.Format(CultureInfo.InvariantCulture, strFormat, args));
		}

		// Token: 0x0601E0AD RID: 123053 RVA: 0x00A60FF8 File Offset: 0x00A5F1F8
		internal static void Invalidate()
		{
			StackTrace stackTrace = new StackTrace(false);
			ULS.SendTraceTag(959935027U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Upgrade log is being invalidated. Stack Trace = {0}", new object[] { stackTrace.ToString() });
			SPLog.s_logs.Clear();
		}

		// Token: 0x0601E0AE RID: 123054 RVA: 0x00A61040 File Offset: 0x00A5F240
		private static string GetLogLevelString(LogLevel logLevel)
		{
			switch (logLevel)
			{
			case LogLevel.Verbose:
				return "VERBOSE";
			case LogLevel.Debug:
				return "DEBUG";
			case LogLevel.Info:
				return "INFO";
			case LogLevel.Warning:
				return "WARNING";
			case LogLevel.Error:
				return "ERROR";
			default:
				return "UNKNOWN";
			}
		}

		// Token: 0x0601E0AF RID: 123055 RVA: 0x00A61090 File Offset: 0x00A5F290
		private static ULSTraceLevel ULSTraceLevelFromLogLevel(LogLevel logLevel)
		{
			switch (logLevel)
			{
			case LogLevel.Verbose:
				return ULSTraceLevel.Verbose;
			case LogLevel.Debug:
				return ULSTraceLevel.Medium;
			case LogLevel.Info:
				return ULSTraceLevel.High;
			case LogLevel.Warning:
				return ULSTraceLevel.Monitorable;
			}
			return ULSTraceLevel.Unexpected;
		}

		// Token: 0x0601E0B0 RID: 123056 RVA: 0x00A610CC File Offset: 0x00A5F2CC
		private bool CanWriteToConsole()
		{
			if (!Environment.UserInteractive)
			{
				return false;
			}
			bool flag;
			try
			{
				TextWriter @out = Console.Out;
				flag = @out != null;
			}
			catch (IOException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601E0B1 RID: 123057 RVA: 0x00A61108 File Offset: 0x00A5F308
		public void WriteToConsole(string output, bool overwrite = false)
		{
			if (!this.CanWriteToConsole())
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

		// Token: 0x0401918D RID: 102797
		private static Dictionary<string, SPLog> s_logs = new Dictionary<string, SPLog>();

		// Token: 0x0401918E RID: 102798
		private string m_category = string.Empty;

		// Token: 0x0401918F RID: 102799
		private static LogLevel s_fileloglevelDefault = LogLevel.None;

		// Token: 0x04019190 RID: 102800
		private static LogLevel s_siteloglevelDefault = LogLevel.Info;

		// Token: 0x04019191 RID: 102801
		private static string s_pattern = "{0:MM/dd/yyyy HH:mm:ss.ff}\t{1} (0x{2:X4})\t0x{3:X4}\t{4}\t{5}\t{6}\t{7}\t{8}\t{9}";

		// Token: 0x04019192 RID: 102802
		private static string s_headerPattern = "Timestamp              \tProcess                                 \tTID   \tArea                          \tCategory                      \tEventID\tLevel     \tMessage \tCorrelation";

		// Token: 0x04019193 RID: 102803
		private static string s_pattern_sessionError = "{0}\t({1}:{2})";

		// Token: 0x04019194 RID: 102804
		private static uint s_tagID = 808464432U;
	}
}
