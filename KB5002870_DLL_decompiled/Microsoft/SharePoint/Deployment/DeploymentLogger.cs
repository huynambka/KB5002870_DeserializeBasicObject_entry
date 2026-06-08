using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class DeploymentLogger
{
	private const string ExportObjectsTableLogFileName = "ExportObjectsTable.log";

	private bool m_WriteToConsole;

	private bool m_WriteToDisk;

	private LoggerStatistics m_Statistics;

	private string m_LogFilePath;

	private string m_ErrorLogFilePath;

	private string m_WarningLogFilePath;

	private string m_AppLogFilePath;

	private bool m_IsMigration;

	private bool m_HaltOnWarning;

	private bool m_HaltOnNonfatalError;

	private SPDeployment m_Deployment;

	private DeploymentRealtimeLogger m_realtimeLogger;

	private HashSet<string> LogFileNameToQueue = new HashSet<string>();

	public LoggerStatistics Statistics => m_Statistics;

	public bool WriteToConsole
	{
		get
		{
			return m_WriteToConsole;
		}
		set
		{
			m_WriteToConsole = value;
		}
	}

	public bool WriteToDisk
	{
		get
		{
			if (m_WriteToDisk)
			{
				return LogFullPathAndFileName.Length != 0;
			}
			return false;
		}
		set
		{
			m_WriteToDisk = value;
		}
	}

	public string LogFullPathAndFileName
	{
		get
		{
			if (m_LogFilePath == null)
			{
				m_LogFilePath = string.Empty;
			}
			return m_LogFilePath;
		}
		set
		{
			if (value == null)
			{
				m_LogFilePath = string.Empty;
			}
			m_LogFilePath = value;
		}
	}

	public string ErrorLogFullPathAndFileName
	{
		get
		{
			if (!string.IsNullOrEmpty(m_ErrorLogFilePath))
			{
				return m_ErrorLogFilePath;
			}
			return string.Empty;
		}
		set
		{
			m_ErrorLogFilePath = value;
		}
	}

	public string WarningLogFullPathAndFileName
	{
		get
		{
			if (!string.IsNullOrEmpty(m_WarningLogFilePath))
			{
				return m_WarningLogFilePath;
			}
			return string.Empty;
		}
		set
		{
			m_WarningLogFilePath = value;
		}
	}

	public string AppLogFullPathAndFileName
	{
		get
		{
			return m_AppLogFilePath;
		}
		set
		{
			m_AppLogFilePath = value;
		}
	}

	public bool HaltOnWarning
	{
		get
		{
			return m_HaltOnWarning;
		}
		set
		{
			m_HaltOnWarning = value;
		}
	}

	public bool HaltOnNonfatalError
	{
		get
		{
			return m_HaltOnNonfatalError;
		}
		set
		{
			m_HaltOnNonfatalError = value;
		}
	}

	public Guid JobId { get; set; }

	public int TotalJobRetryCount { get; set; }

	public string AzureQueueReportUri { get; set; }

	public byte[] Key { get; set; }

	public byte[] IV { get; set; }

	public SPMigrationJobEncryptionMethod EncryptionMethod { get; set; }

	public IngestionTaskKey IngestionTaskKey { get; set; }

	internal SPDeployment Deployment
	{
		get
		{
			return m_Deployment;
		}
		set
		{
			m_Deployment = value;
		}
	}

	internal DeploymentRealtimeLogger RealTimeLogger
	{
		get
		{
			if (m_realtimeLogger != null)
			{
				return m_realtimeLogger;
			}
			_ = JobId;
			m_realtimeLogger = new DeploymentRealtimeLogger(JobId, TotalJobRetryCount, IngestionTaskKey, Key, EncryptionMethod);
			return m_realtimeLogger;
		}
		set
		{
			m_realtimeLogger = value;
		}
	}

	public DeploymentLogger()
		: this(isMigration: true)
	{
	}

	public DeploymentLogger(bool isMigration)
	{
		m_IsMigration = isMigration;
		m_Statistics = new LoggerStatistics();
	}

	public void Log(DeploymentLogSeverity severity, Exception exception, bool throwNewException)
	{
		Log(severity, (SPLoggerObject)null, exception, throwNewException);
	}

	public void Log(DeploymentLogSeverity severity, SPDeploymentObject deplObject, Exception exception, bool throwNewException)
	{
		BuildErrorOutputFromException(exception, deplObject, out var errorLine, out var keyErrorFields);
		if (RealTimeLogger != null)
		{
			RealTimeLogger.LogJobError(severity.ToString(), keyErrorFields);
		}
		Log(severity, null, deplObject, errorLine, throwNewException);
		if (!string.IsNullOrEmpty(exception.StackTrace))
		{
			ULS.SendTraceTag(16868994u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, exception.StackTrace);
			Log(DeploymentLogSeverity.Debug, exception.StackTrace);
		}
	}

	public void Log(DeploymentLogSeverity severity, SPDeploymentObject deplObject, string message)
	{
		Log(severity, deplObject, message, throwException: true);
	}

	public void Log(DeploymentLogSeverity severity, string message)
	{
		Log(severity, null, message, throwException: true);
	}

	public void Log(DeploymentLogSeverity severity, SPLoggerObject loggerObject, Exception exception, bool throwNewException)
	{
		SPDeploymentObject sPDeploymentObject = null;
		if (loggerObject != null)
		{
			sPDeploymentObject = loggerObject.DeploymentObject;
		}
		BuildErrorOutputFromException(exception, sPDeploymentObject, out var errorLine, out var keyErrorFields);
		if (RealTimeLogger != null)
		{
			RealTimeLogger.LogJobError(severity.ToString(), keyErrorFields);
		}
		Log(severity, loggerObject, sPDeploymentObject, errorLine, throwNewException);
		if (!string.IsNullOrEmpty(exception.StackTrace))
		{
			ULS.SendTraceTag(16868995u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, exception.StackTrace);
			Log(DeploymentLogSeverity.Debug, loggerObject, exception.StackTrace);
		}
	}

	public void Log(DeploymentLogSeverity severity, SPLoggerObject loggerObject, string message)
	{
		SPDeploymentObject sPDeploymentObject = null;
		if (loggerObject != null)
		{
			sPDeploymentObject = loggerObject.DeploymentObject;
		}
		if (RealTimeLogger != null && (severity == DeploymentLogSeverity.Warning || severity == DeploymentLogSeverity.Error))
		{
			RealTimeLogger.LogJobError(severity.ToString(), GetObjectDetailsForRealTimerLogger(sPDeploymentObject, message));
		}
		Log(severity, loggerObject, sPDeploymentObject, message, throwException: false);
		if (loggerObject != null && (loggerObject.Indention == 0 || severity == DeploymentLogSeverity.Progress))
		{
			loggerObject.Indention++;
		}
	}

	public void LogExportObjectsTable(DataSet exportObjects)
	{
		if (WriteToDisk && exportObjects != null)
		{
			string fileName = Path.Combine(Path.GetDirectoryName(LogFullPathAndFileName), "ExportObjectsTable.log");
			exportObjects.WriteXml(fileName, XmlWriteMode.WriteSchema);
		}
	}

	internal void Log(DeploymentLogSeverity severity, SPDeploymentObject deplObject, string message, bool throwException)
	{
		if (severity == DeploymentLogSeverity.Warning && RealTimeLogger != null)
		{
			RealTimeLogger.LogJobError(severity.ToString(), GetObjectDetailsForRealTimerLogger(deplObject, message));
		}
		Log(severity, null, deplObject, message, throwException);
	}

	internal void Log(DeploymentLogSeverity severity, SPLoggerObject loggerObject, SPDeploymentObject deplObject, string message, bool throwException)
	{
		if (string.IsNullOrEmpty(message) && (severity == DeploymentLogSeverity.FatalError || severity == DeploymentLogSeverity.Error || severity == DeploymentLogSeverity.Warning))
		{
			message = SPResource.GetString("GenericWebPartError");
		}
		if (string.IsNullOrEmpty(message))
		{
			throw new ArgumentNullException("message");
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text = message.Replace("%", "%%");
		if (loggerObject != null)
		{
			stringBuilder.AppendFormat("[{0}] [{1}] ", loggerObject.Type, loggerObject.Name);
			if (deplObject is SPImportObject sPImportObject)
			{
				stringBuilder.AppendFormat("[{0}] [{1}]", sPImportObject.SourceUrl, sPImportObject.Id);
			}
			text = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				stringBuilder.ToString(),
				text
			});
			for (int i = 0; i < loggerObject.Indention; i++)
			{
				stringBuilder.Append(' ', 2);
			}
		}
		if (m_IsMigration)
		{
			ULS.SendTraceTag(1851880301u, ULSCat.msoulscat_WSS_Migration, ConvertToUlsTraceLevel(severity), text);
		}
		else
		{
			ULS.SendTraceTag(1851880302u, ULSCat.msoulscat_WSS_Backup_Restore, ConvertToUlsTraceLevel(severity), text);
		}
		switch (severity)
		{
		case DeploymentLogSeverity.FatalError:
		case DeploymentLogSeverity.Error:
			Statistics.IncrementErrors();
			break;
		case DeploymentLogSeverity.Warning:
			Statistics.IncrementWarnings();
			break;
		default:
			Statistics.IncrementOthers();
			break;
		}
		switch (severity)
		{
		case DeploymentLogSeverity.None:
			stringBuilder.AppendFormat("{0}", message);
			break;
		case DeploymentLogSeverity.Important:
			stringBuilder.AppendFormat("[{0}] {1}", DeploymentLogSeverity.Progress, message);
			break;
		default:
			stringBuilder.AppendFormat("[{0}] {1}", severity, message);
			break;
		}
		string text2 = stringBuilder.ToString();
		if (WriteToConsole && severity != DeploymentLogSeverity.Debug && severity != DeploymentLogSeverity.ExtendedVerbose)
		{
			Console.WriteLine(text2);
			Console.Out.Flush();
		}
		if (WriteToDisk)
		{
			DateTime now = DateTime.Now;
			string message2 = string.Format(CultureInfo.InvariantCulture, "[{0} {1}] {2}", new object[3]
			{
				now.ToShortDateString(),
				now.ToLongTimeString(),
				text2
			});
			WriteLogFile(LogFullPathAndFileName, message2, severity);
			if (severity == DeploymentLogSeverity.Error || severity == DeploymentLogSeverity.FatalError)
			{
				WriteLogFile(ErrorLogFullPathAndFileName, message2, severity);
			}
			if (severity == DeploymentLogSeverity.Warning)
			{
				WriteLogFile(WarningLogFullPathAndFileName, message2, severity);
			}
		}
		if (Deployment != null && (severity == DeploymentLogSeverity.Warning || severity == DeploymentLogSeverity.FatalError || severity == DeploymentLogSeverity.Error))
		{
			Deployment.OnError(new SPDeploymentErrorEventArgs(ConvertToDeploymentErrorType(severity), deplObject, message, null));
		}
		if (throwException && ((HaltOnWarning && severity == DeploymentLogSeverity.Warning) || ((HaltOnWarning || HaltOnNonfatalError) && severity == DeploymentLogSeverity.Error)))
		{
			throw new SPException(message);
		}
	}

	internal void LogAppInfoCSV(string csv)
	{
		if (AppLogFullPathAndFileName == null)
		{
			return;
		}
		StreamWriter streamWriter = null;
		try
		{
			FileInfo fileInfo = new FileInfo(AppLogFullPathAndFileName);
			streamWriter = (fileInfo.Exists ? fileInfo.AppendText() : new StreamWriter(fileInfo.Create()));
			streamWriter.WriteLine(csv);
		}
		finally
		{
			if (streamWriter != null)
			{
				streamWriter.Flush();
				streamWriter.Close();
			}
		}
	}

	internal static int GetErrorCode(Exception exception, int defaultErrorCode)
	{
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		try
		{
			PropertyInfo property = exception.GetType().GetProperty("HResult", BindingFlags.Instance | BindingFlags.NonPublic);
			if (property == null)
			{
				property = exception.GetType().GetProperty("HResult", BindingFlags.Instance | BindingFlags.Public);
			}
			if (property != null)
			{
				return (int)property.GetValue(exception, null);
			}
		}
		catch
		{
		}
		ULS.SendTraceTag(6914315u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "No HResult error code is found for exception message {0}", exception.Message);
		return defaultErrorCode;
	}

	internal static bool IsExpectedFailure(Exception ex)
	{
		if (IsQuotaError(ex) || IsCatastrophicSystemError(ex))
		{
			return true;
		}
		if (ex is SPException)
		{
			SPException ex2 = ex as SPException;
			switch (ex2.ErrorCode)
			{
			case -2147352567:
			case -2147286782:
			case -2147221018:
			case -2147024816:
			case -2147024742:
			case -2146232832:
			case -2130575338:
			case -2130575336:
			case -2130575333:
			case -2130575332:
			case -2130575328:
			case -2130575322:
			case -2130575312:
			case -2130575257:
			case -2130575253:
			case -2130575245:
			case -2130246396:
			case -2130246326:
			case -2130245363:
			case -2130245264:
			case -2130245263:
			case -2130245244:
				return true;
			}
		}
		else
		{
			switch (ex.GetType().FullName)
			{
			case "System.InvalidOperationException":
				if (ex.InnerException != null)
				{
					return IsExpectedFailure(ex.InnerException);
				}
				return false;
			case "System.ArgumentException":
			case "System.ArgumentNullException":
			case "System.Collections.Generic.KeyNotFoundException":
			case "System.InvalidCastException":
			case "System.IO.PathTooLongException":
			case "System.Xml.Schema.XmlSchemaValidationException":
			case "System.Xml.XmlException":
			case "System.IO.DirectoryNotFoundException":
				return true;
			}
		}
		return false;
	}

	internal static bool IsCatastrophicSystemError(Exception ex)
	{
		switch (GetErrorCode(ex, 0))
		{
		case -2146232060:
			if (!ex.Message.Contains("SHUTDOWN is in progress.") && !ex.Message.Contains("An existing connection was forcibly closed by the remote host") && !ex.Message.Contains("Connection Timeout Expired.") && !ex.Message.Contains("A severe error occurred on the current command.") && !ex.Message.Contains("A transport-level error has occurred when receiving results from the server.") && !ex.Message.Contains("Please retry the connection later.") && !ex.Message.Contains(" was deadlocked on lock resources with another process and has been chosen as the deadlock victim.") && !ex.Message.Contains("The connection is broken and recovery is not possible.") && !ex.Message.Contains("A connection was successfully established with the server, but then an error occurred during ") && !ex.Message.Contains("The connection was recovered and rowcount in the first query is not available."))
			{
				return ex.Message.Contains("A network-related or instance-specific error occurred while establishing a connection to SQL Server");
			}
			return true;
		case -2146233079:
			return ex.Message.Contains(" requires an open and available Connection. The connection's current state is closed.");
		case -2146233087:
		case -2146233083:
			return true;
		case -2147024891:
			return ex.Message.Contains("Access to the path 'C:\\ProgramData\\Microsoft\\SharePoint\\SiteMap\\SiteIdLookupCache");
		case -2130246262:
			return true;
		case -1597308927:
			return true;
		case -2146233031:
			return ex.Message.Contains("The specified cryptographic algorithm is not supported on this platform");
		case -2147213279:
			return true;
		default:
			if (ex.InnerException != null)
			{
				return IsCatastrophicSystemError(ex.InnerException);
			}
			return false;
		}
	}

	internal static bool IsQuotaError(Exception ex)
	{
		if (ex is SPException)
		{
			SPException ex2 = ex as SPException;
			switch (ex2.ErrorCode)
			{
			case -2147023080:
			case -2130575282:
			case -2130575258:
			case -2130245277:
			case -2130239147:
				return true;
			}
		}
		return false;
	}

	private void WriteLogFile(string fileName, string message, DeploymentLogSeverity severity)
	{
		if (string.IsNullOrEmpty(fileName))
		{
			return;
		}
		try
		{
			FileInfo fileInfo = new FileInfo(fileName);
			bool flag = !LogFileNameToQueue.Contains(fileName) && !fileInfo.Exists;
			using (FileStream fileStream = fileInfo.Open(FileMode.OpenOrCreate, FileAccess.Write))
			{
				fileStream.Seek(0L, SeekOrigin.End);
				using StreamWriter streamWriter = new StreamWriter(fileStream);
				streamWriter.WriteLine(message);
			}
			if (flag)
			{
				RealTimeLogger.LogMigrationLogFileCreation(fileInfo.Name);
				LogFileNameToQueue.Add(fileName);
			}
		}
		catch (Exception ex)
		{
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				throw;
			}
			if (m_IsMigration)
			{
				ULS.SendTraceTag(1851880303u, ULSCat.msoulscat_WSS_Migration, ConvertToUlsTraceLevel(severity), ex.Message.Replace("%", "%%"));
			}
			else
			{
				ULS.SendTraceTag(1851880304u, ULSCat.msoulscat_WSS_Backup_Restore, ConvertToUlsTraceLevel(severity), ex.Message.Replace("%", "%%"));
			}
		}
	}

	private IDictionary<RealTimerLoggerErrorField, string> GetObjectDetailsForRealTimerLogger(SPDeploymentObject deployObject)
	{
		return GetObjectDetailsForRealTimerLogger(deployObject, null);
	}

	private IDictionary<RealTimerLoggerErrorField, string> GetObjectDetailsForRealTimerLogger(SPDeploymentObject deployObject, string message)
	{
		IDictionary<RealTimerLoggerErrorField, string> dictionary = new Dictionary<RealTimerLoggerErrorField, string>();
		if (deployObject != null && deployObject is SPImportObject sPImportObject)
		{
			dictionary.Add(RealTimerLoggerErrorField.ObjectType, deployObject.Type.ToString());
			dictionary.Add(RealTimerLoggerErrorField.Url, sPImportObject.SourceUrl);
			if (!Guid.Empty.Equals(sPImportObject.Id))
			{
				dictionary.Add(RealTimerLoggerErrorField.Id, sPImportObject.Id.ToString());
			}
			if (deployObject.Type == SPDeploymentObjectType.ListItem)
			{
				dictionary.Add(RealTimerLoggerErrorField.SourceListItemIntId, sPImportObject.ListItemSourceIntId);
				dictionary.Add(RealTimerLoggerErrorField.TargetListItemIntId, sPImportObject.ListItemTargetIntId);
			}
		}
		if (!string.IsNullOrEmpty(message))
		{
			dictionary.Add(RealTimerLoggerErrorField.Message, message);
		}
		return dictionary;
	}

	private void BuildErrorOutputFromException(Exception exception, SPDeploymentObject deployObject, out string errorLine, out IDictionary<RealTimerLoggerErrorField, string> keyErrorFields)
	{
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		keyErrorFields = GetObjectDetailsForRealTimerLogger(deployObject);
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		while (exception != null)
		{
			int errorCode = GetErrorCode(exception, 0);
			stringBuilder.AppendFormat("[{0}] [{1}] ", errorCode, exception.GetType().FullName);
			if (flag)
			{
				keyErrorFields[RealTimerLoggerErrorField.ErrorCode] = errorCode.ToString(CultureInfo.InvariantCulture);
				keyErrorFields[RealTimerLoggerErrorField.ErrorType] = exception.GetType().FullName;
			}
			if (!string.IsNullOrEmpty(exception.Message))
			{
				stringBuilder.AppendFormat("[{0}] ", exception.Message);
				if (flag)
				{
					keyErrorFields[RealTimerLoggerErrorField.Message] = $"{exception.Message} CallStack -- {exception.StackTrace}";
				}
			}
			if (deployObject != null && deployObject is SPImportObject { Type: SPDeploymentObjectType.ListItem } sPImportObject)
			{
				stringBuilder.AppendFormat("[{0}] [{1}]", sPImportObject.ListItemSourceIntId, sPImportObject.ListItemTargetIntId);
			}
			_ = exception.StackTrace;
			exception = exception.InnerException;
			if (exception != null)
			{
				flag = false;
				if (exception is COMException)
				{
					break;
				}
				stringBuilder.Append(Environment.NewLine);
				stringBuilder.Append(SPResource.GetString("InnerException"));
				stringBuilder.Append(Environment.NewLine);
			}
		}
		errorLine = stringBuilder.ToString();
	}

	private static ULSTraceLevel ConvertToUlsTraceLevel(DeploymentLogSeverity severity)
	{
		ULSTraceLevel uLSTraceLevel = ULSTraceLevel.Verbose;
		switch (severity)
		{
		case DeploymentLogSeverity.Important:
		case DeploymentLogSeverity.FatalError:
		case DeploymentLogSeverity.Error:
			return ULSTraceLevel.High;
		case DeploymentLogSeverity.Warning:
		case DeploymentLogSeverity.WorkItem:
			return ULSTraceLevel.Medium;
		case DeploymentLogSeverity.ExtendedVerbose:
			return ULSTraceLevel.VerboseEx;
		default:
			return ULSTraceLevel.Verbose;
		}
	}

	private static SPDeploymentErrorType ConvertToDeploymentErrorType(DeploymentLogSeverity severity)
	{
		SPDeploymentErrorType sPDeploymentErrorType = SPDeploymentErrorType.Information;
		return severity switch
		{
			DeploymentLogSeverity.FatalError => SPDeploymentErrorType.Error, 
			DeploymentLogSeverity.Error => SPDeploymentErrorType.Error, 
			DeploymentLogSeverity.Warning => SPDeploymentErrorType.Warning, 
			_ => SPDeploymentErrorType.Information, 
		};
	}
}
