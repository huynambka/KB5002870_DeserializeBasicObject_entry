using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Upgrade;

internal class SPDataSourceMigratorLog
{
	private static int indentLevel = 0;

	private static SPDataSourceMigratorLogDestinations destinations = new SPDataSourceMigratorLogDestinations();

	private static bool verboseLogEnabled = false;

	private string logName;

	internal static int IndentLevel
	{
		get
		{
			return indentLevel;
		}
		set
		{
			indentLevel = value;
		}
	}

	internal static SPDataSourceMigratorLogDestinations Destinations => destinations;

	internal static bool VerboseLogEnabled
	{
		get
		{
			return verboseLogEnabled;
		}
		set
		{
			verboseLogEnabled = value;
		}
	}

	internal SPDataSourceMigratorLog(string name)
	{
		logName = name;
	}

	internal static void OverWriteFile()
	{
		if (destinations.ToFile != null)
		{
			using (new StreamWriter(destinations.ToFile, append: false))
			{
			}
		}
	}

	internal void increaseIndentLevel()
	{
		indentLevel++;
	}

	internal void decreaseIndentLevel()
	{
		indentLevel--;
	}

	private string InternallyIndent(string message)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < indentLevel; i++)
		{
			stringBuilder.Append("    ");
		}
		string newValue = stringBuilder.ToString();
		stringBuilder.Append(message);
		stringBuilder.Replace("\n", newValue);
		return stringBuilder.ToString();
	}

	private void InternalLog(ULSTraceLevel traceLevel, string argMessage, params object[] args)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "[{0}] {1}", new object[2] { logName, argMessage });
		LogLevel logLevel = LogLevel.Verbose;
		string output;
		if (destinations.ToULS)
		{
			output = InternallyIndent(text);
			ULS.SendTraceTag(1664641075u, ULSCat.msoulscat_WSS_Upgrade, traceLevel, output, args);
		}
		if (traceLevel <= ULSTraceLevel.Monitorable)
		{
			output = string.Format(CultureInfo.InvariantCulture, "ERROR  *** {0}", new object[1] { text });
			logLevel = LogLevel.Error;
		}
		else if (traceLevel <= ULSTraceLevel.Medium)
		{
			output = string.Format(CultureInfo.InvariantCulture, "INFO   --- {0}", new object[1] { text });
			logLevel = LogLevel.Info;
		}
		else
		{
			output = string.Format(CultureInfo.InvariantCulture, "DEBUG  --- {0}", new object[1] { text });
			logLevel = LogLevel.Debug;
		}
		if (destinations.ToSPLog != null)
		{
			SPLog.GetInstance("SPDataSourceMigrator").WriteLog(text, logLevel, args);
		}
		output = DateTime.Now.ToString("g", DateTimeFormatInfo.InvariantInfo) + output;
		output = string.Format(CultureInfo.InvariantCulture, InternallyIndent(output), args);
		if (destinations.ToConsole)
		{
			Console.WriteLine(output);
		}
		if (destinations.ToFile != null)
		{
			using (StreamWriter streamWriter = new StreamWriter(destinations.ToFile, append: true))
			{
				streamWriter.WriteLine(output);
			}
		}
	}

	internal void VerboseLog(string format, params object[] args)
	{
		if (verboseLogEnabled)
		{
			InternalLog(ULSTraceLevel.Verbose, format, args);
		}
	}

	internal void DebugLog(string format, params object[] args)
	{
		InternalLog(ULSTraceLevel.Verbose, format, args);
	}

	internal void InfoLog(string format, params object[] args)
	{
		InternalLog(ULSTraceLevel.Medium, format, args);
	}

	internal void ErrorLog(string format, params object[] args)
	{
		InternalLog(ULSTraceLevel.Monitorable, format, args);
	}

	private string ExceptionString(Exception ex)
	{
		return string.Format(CultureInfo.InvariantCulture, "Exception : {0}\n------------------\n{1}", new object[2]
		{
			ex.ToString(),
			ex.StackTrace
		});
	}

	internal void DebugLog(Exception ex)
	{
		DebugLog(ExceptionString(ex));
	}

	internal void InfoLog(Exception ex)
	{
		InfoLog(ExceptionString(ex));
	}

	internal void ErrorLog(Exception ex)
	{
		ErrorLog(ExceptionString(ex));
	}

	internal void EnterMethod(string methodName)
	{
		DebugLog("> Entering method {0}", methodName);
	}

	internal void LeaveMethod(string methodName)
	{
		DebugLog("< Leaving  method {0}", methodName);
	}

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

	internal void DebugLog(SqlCommand cmd)
	{
		DebugLog(sqlCommand2LogString(cmd));
	}
}
