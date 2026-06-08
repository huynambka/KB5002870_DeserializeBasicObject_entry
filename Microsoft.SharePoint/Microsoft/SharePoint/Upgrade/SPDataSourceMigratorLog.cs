using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003371 RID: 13169
	internal class SPDataSourceMigratorLog
	{
		// Token: 0x0601EE4C RID: 126540 RVA: 0x00AA5301 File Offset: 0x00AA3501
		internal SPDataSourceMigratorLog(string name)
		{
			this.logName = name;
		}

		// Token: 0x17009FC4 RID: 40900
		// (get) Token: 0x0601EE4D RID: 126541 RVA: 0x00AA5310 File Offset: 0x00AA3510
		// (set) Token: 0x0601EE4E RID: 126542 RVA: 0x00AA5317 File Offset: 0x00AA3517
		internal static int IndentLevel
		{
			get
			{
				return SPDataSourceMigratorLog.indentLevel;
			}
			set
			{
				SPDataSourceMigratorLog.indentLevel = value;
			}
		}

		// Token: 0x17009FC5 RID: 40901
		// (get) Token: 0x0601EE4F RID: 126543 RVA: 0x00AA531F File Offset: 0x00AA351F
		internal static SPDataSourceMigratorLogDestinations Destinations
		{
			get
			{
				return SPDataSourceMigratorLog.destinations;
			}
		}

		// Token: 0x0601EE50 RID: 126544 RVA: 0x00AA5328 File Offset: 0x00AA3528
		internal static void OverWriteFile()
		{
			if (SPDataSourceMigratorLog.destinations.ToFile != null)
			{
				using (new StreamWriter(SPDataSourceMigratorLog.destinations.ToFile, false))
				{
				}
			}
		}

		// Token: 0x17009FC6 RID: 40902
		// (get) Token: 0x0601EE51 RID: 126545 RVA: 0x00AA5370 File Offset: 0x00AA3570
		// (set) Token: 0x0601EE52 RID: 126546 RVA: 0x00AA5377 File Offset: 0x00AA3577
		internal static bool VerboseLogEnabled
		{
			get
			{
				return SPDataSourceMigratorLog.verboseLogEnabled;
			}
			set
			{
				SPDataSourceMigratorLog.verboseLogEnabled = value;
			}
		}

		// Token: 0x0601EE53 RID: 126547 RVA: 0x00AA537F File Offset: 0x00AA357F
		internal void increaseIndentLevel()
		{
			SPDataSourceMigratorLog.indentLevel++;
		}

		// Token: 0x0601EE54 RID: 126548 RVA: 0x00AA538D File Offset: 0x00AA358D
		internal void decreaseIndentLevel()
		{
			SPDataSourceMigratorLog.indentLevel--;
		}

		// Token: 0x0601EE55 RID: 126549 RVA: 0x00AA539C File Offset: 0x00AA359C
		private string InternallyIndent(string message)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < SPDataSourceMigratorLog.indentLevel; i++)
			{
				stringBuilder.Append("    ");
			}
			string text = stringBuilder.ToString();
			stringBuilder.Append(message);
			stringBuilder.Replace("\n", text);
			return stringBuilder.ToString();
		}

		// Token: 0x0601EE56 RID: 126550 RVA: 0x00AA53F0 File Offset: 0x00AA35F0
		private void InternalLog(ULSTraceLevel traceLevel, string argMessage, params object[] args)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "[{0}] {1}", new object[] { this.logName, argMessage });
			string text2;
			if (SPDataSourceMigratorLog.destinations.ToULS)
			{
				text2 = this.InternallyIndent(text);
				ULS.SendTraceTag(1664641075U, ULSCat.msoulscat_WSS_Upgrade, traceLevel, text2, args);
			}
			LogLevel logLevel;
			if (traceLevel <= ULSTraceLevel.Monitorable)
			{
				text2 = string.Format(CultureInfo.InvariantCulture, "ERROR  *** {0}", new object[] { text });
				logLevel = LogLevel.Error;
			}
			else if (traceLevel <= ULSTraceLevel.Medium)
			{
				text2 = string.Format(CultureInfo.InvariantCulture, "INFO   --- {0}", new object[] { text });
				logLevel = LogLevel.Info;
			}
			else
			{
				text2 = string.Format(CultureInfo.InvariantCulture, "DEBUG  --- {0}", new object[] { text });
				logLevel = LogLevel.Debug;
			}
			if (SPDataSourceMigratorLog.destinations.ToSPLog != null)
			{
				SPLog.GetInstance("SPDataSourceMigrator").WriteLog(text, logLevel, args);
			}
			text2 = DateTime.Now.ToString("g", DateTimeFormatInfo.InvariantInfo) + text2;
			text2 = string.Format(CultureInfo.InvariantCulture, this.InternallyIndent(text2), args);
			if (SPDataSourceMigratorLog.destinations.ToConsole)
			{
				Console.WriteLine(text2);
			}
			if (SPDataSourceMigratorLog.destinations.ToFile != null)
			{
				using (StreamWriter streamWriter = new StreamWriter(SPDataSourceMigratorLog.destinations.ToFile, true))
				{
					streamWriter.WriteLine(text2);
				}
			}
		}

		// Token: 0x0601EE57 RID: 126551 RVA: 0x00AA5564 File Offset: 0x00AA3764
		internal void VerboseLog(string format, params object[] args)
		{
			if (SPDataSourceMigratorLog.verboseLogEnabled)
			{
				this.InternalLog(ULSTraceLevel.Verbose, format, args);
			}
		}

		// Token: 0x0601EE58 RID: 126552 RVA: 0x00AA5577 File Offset: 0x00AA3777
		internal void DebugLog(string format, params object[] args)
		{
			this.InternalLog(ULSTraceLevel.Verbose, format, args);
		}

		// Token: 0x0601EE59 RID: 126553 RVA: 0x00AA5583 File Offset: 0x00AA3783
		internal void InfoLog(string format, params object[] args)
		{
			this.InternalLog(ULSTraceLevel.Medium, format, args);
		}

		// Token: 0x0601EE5A RID: 126554 RVA: 0x00AA558F File Offset: 0x00AA378F
		internal void ErrorLog(string format, params object[] args)
		{
			this.InternalLog(ULSTraceLevel.Monitorable, format, args);
		}

		// Token: 0x0601EE5B RID: 126555 RVA: 0x00AA559C File Offset: 0x00AA379C
		private string ExceptionString(Exception ex)
		{
			return string.Format(CultureInfo.InvariantCulture, "Exception : {0}\n------------------\n{1}", new object[]
			{
				ex.ToString(),
				ex.StackTrace
			});
		}

		// Token: 0x0601EE5C RID: 126556 RVA: 0x00AA55D2 File Offset: 0x00AA37D2
		internal void DebugLog(Exception ex)
		{
			this.DebugLog(this.ExceptionString(ex), new object[0]);
		}

		// Token: 0x0601EE5D RID: 126557 RVA: 0x00AA55E7 File Offset: 0x00AA37E7
		internal void InfoLog(Exception ex)
		{
			this.InfoLog(this.ExceptionString(ex), new object[0]);
		}

		// Token: 0x0601EE5E RID: 126558 RVA: 0x00AA55FC File Offset: 0x00AA37FC
		internal void ErrorLog(Exception ex)
		{
			this.ErrorLog(this.ExceptionString(ex), new object[0]);
		}

		// Token: 0x0601EE5F RID: 126559 RVA: 0x00AA5614 File Offset: 0x00AA3814
		internal void EnterMethod(string methodName)
		{
			this.DebugLog("> Entering method {0}", new object[] { methodName });
		}

		// Token: 0x0601EE60 RID: 126560 RVA: 0x00AA5638 File Offset: 0x00AA3838
		internal void LeaveMethod(string methodName)
		{
			this.DebugLog("< Leaving  method {0}", new object[] { methodName });
		}

		// Token: 0x0601EE61 RID: 126561 RVA: 0x00AA565C File Offset: 0x00AA385C
		private string sqlCommand2LogString(SqlCommand cmd)
		{
			if (cmd == null)
			{
				return "null";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(cmd.CommandText);
			for (int i = 0; i < cmd.Parameters.Count; i++)
			{
				stringBuilder.Append(Environment.NewLine + "\t");
				stringBuilder.AppendFormat("{0}={1}", cmd.Parameters[i], cmd.Parameters[i].Value);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601EE62 RID: 126562 RVA: 0x00AA56E0 File Offset: 0x00AA38E0
		internal void DebugLog(SqlCommand cmd)
		{
			this.DebugLog(this.sqlCommand2LogString(cmd), new object[0]);
		}

		// Token: 0x04019626 RID: 103974
		private static int indentLevel = 0;

		// Token: 0x04019627 RID: 103975
		private static SPDataSourceMigratorLogDestinations destinations = new SPDataSourceMigratorLogDestinations();

		// Token: 0x04019628 RID: 103976
		private static bool verboseLogEnabled = false;

		// Token: 0x04019629 RID: 103977
		private string logName;
	}
}
