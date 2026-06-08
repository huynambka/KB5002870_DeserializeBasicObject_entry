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

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017B0 RID: 6064
	internal class DeploymentLogger
	{
		// Token: 0x0600FBD9 RID: 64473 RVA: 0x00632D70 File Offset: 0x00630F70
		public DeploymentLogger()
			: this(true)
		{
		}

		// Token: 0x0600FBDA RID: 64474 RVA: 0x00632D79 File Offset: 0x00630F79
		public DeploymentLogger(bool isMigration)
		{
			this.m_IsMigration = isMigration;
			this.m_Statistics = new LoggerStatistics();
		}

		// Token: 0x0600FBDB RID: 64475 RVA: 0x00632D9E File Offset: 0x00630F9E
		public void Log(DeploymentLogSeverity severity, Exception exception, bool throwNewException)
		{
			this.Log(severity, null, exception, throwNewException);
		}

		// Token: 0x0600FBDC RID: 64476 RVA: 0x00632DAC File Offset: 0x00630FAC
		public void Log(DeploymentLogSeverity severity, SPDeploymentObject deplObject, Exception exception, bool throwNewException)
		{
			string text;
			IDictionary<RealTimerLoggerErrorField, string> dictionary;
			this.BuildErrorOutputFromException(exception, deplObject, out text, out dictionary);
			if (this.RealTimeLogger != null)
			{
				this.RealTimeLogger.LogJobError(severity.ToString(), dictionary);
			}
			this.Log(severity, null, deplObject, text, throwNewException);
			if (!string.IsNullOrEmpty(exception.StackTrace))
			{
				ULS.SendTraceTag(16868994U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, exception.StackTrace);
				this.Log(DeploymentLogSeverity.Debug, exception.StackTrace);
			}
		}

		// Token: 0x0600FBDD RID: 64477 RVA: 0x00632E22 File Offset: 0x00631022
		public void Log(DeploymentLogSeverity severity, SPDeploymentObject deplObject, string message)
		{
			this.Log(severity, deplObject, message, true);
		}

		// Token: 0x0600FBDE RID: 64478 RVA: 0x00632E2E File Offset: 0x0063102E
		public void Log(DeploymentLogSeverity severity, string message)
		{
			this.Log(severity, null, message, true);
		}

		// Token: 0x0600FBDF RID: 64479 RVA: 0x00632E3C File Offset: 0x0063103C
		public void Log(DeploymentLogSeverity severity, SPLoggerObject loggerObject, Exception exception, bool throwNewException)
		{
			SPDeploymentObject spdeploymentObject = null;
			if (loggerObject != null)
			{
				spdeploymentObject = loggerObject.DeploymentObject;
			}
			string text;
			IDictionary<RealTimerLoggerErrorField, string> dictionary;
			this.BuildErrorOutputFromException(exception, spdeploymentObject, out text, out dictionary);
			if (this.RealTimeLogger != null)
			{
				this.RealTimeLogger.LogJobError(severity.ToString(), dictionary);
			}
			this.Log(severity, loggerObject, spdeploymentObject, text, throwNewException);
			if (!string.IsNullOrEmpty(exception.StackTrace))
			{
				ULS.SendTraceTag(16868995U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, exception.StackTrace);
				this.Log(DeploymentLogSeverity.Debug, loggerObject, exception.StackTrace);
			}
		}

		// Token: 0x0600FBE0 RID: 64480 RVA: 0x00632EC0 File Offset: 0x006310C0
		public void Log(DeploymentLogSeverity severity, SPLoggerObject loggerObject, string message)
		{
			SPDeploymentObject spdeploymentObject = null;
			if (loggerObject != null)
			{
				spdeploymentObject = loggerObject.DeploymentObject;
			}
			if (this.RealTimeLogger != null && (severity == DeploymentLogSeverity.Warning || severity == DeploymentLogSeverity.Error))
			{
				this.RealTimeLogger.LogJobError(severity.ToString(), this.GetObjectDetailsForRealTimerLogger(spdeploymentObject, message));
			}
			this.Log(severity, loggerObject, spdeploymentObject, message, false);
			if (loggerObject != null && (loggerObject.Indention == 0 || severity == DeploymentLogSeverity.Progress))
			{
				loggerObject.Indention += 1;
			}
		}

		// Token: 0x0600FBE1 RID: 64481 RVA: 0x00632F34 File Offset: 0x00631134
		public void LogExportObjectsTable(DataSet exportObjects)
		{
			if (!this.WriteToDisk || exportObjects == null)
			{
				return;
			}
			string text = Path.Combine(Path.GetDirectoryName(this.LogFullPathAndFileName), "ExportObjectsTable.log");
			exportObjects.WriteXml(text, XmlWriteMode.WriteSchema);
		}

		// Token: 0x0600FBE2 RID: 64482 RVA: 0x00632F6B File Offset: 0x0063116B
		internal void Log(DeploymentLogSeverity severity, SPDeploymentObject deplObject, string message, bool throwException)
		{
			if (severity == DeploymentLogSeverity.Warning && this.RealTimeLogger != null)
			{
				this.RealTimeLogger.LogJobError(severity.ToString(), this.GetObjectDetailsForRealTimerLogger(deplObject, message));
			}
			this.Log(severity, null, deplObject, message, throwException);
		}

		// Token: 0x0600FBE3 RID: 64483 RVA: 0x00632FA4 File Offset: 0x006311A4
		internal void Log(DeploymentLogSeverity severity, SPLoggerObject loggerObject, SPDeploymentObject deplObject, string message, bool throwException)
		{
			if (string.IsNullOrEmpty(message) && (severity == DeploymentLogSeverity.FatalError || severity == DeploymentLogSeverity.Error || severity == DeploymentLogSeverity.Warning))
			{
				message = SPResource.GetString("GenericWebPartError", new object[0]);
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
				SPImportObject spimportObject = deplObject as SPImportObject;
				if (spimportObject != null)
				{
					stringBuilder.AppendFormat("[{0}] [{1}]", spimportObject.SourceUrl, spimportObject.Id);
				}
				text = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
				{
					stringBuilder.ToString(),
					text
				});
				for (int i = 0; i < (int)loggerObject.Indention; i++)
				{
					stringBuilder.Append(' ', 2);
				}
			}
			if (this.m_IsMigration)
			{
				ULS.SendTraceTag(1851880301U, ULSCat.msoulscat_WSS_Migration, DeploymentLogger.ConvertToUlsTraceLevel(severity), text);
			}
			else
			{
				ULS.SendTraceTag(1851880302U, ULSCat.msoulscat_WSS_Backup_Restore, DeploymentLogger.ConvertToUlsTraceLevel(severity), text);
			}
			switch (severity)
			{
			case DeploymentLogSeverity.FatalError:
			case DeploymentLogSeverity.Error:
				this.Statistics.IncrementErrors();
				goto IL_0152;
			case DeploymentLogSeverity.Warning:
				this.Statistics.IncrementWarnings();
				goto IL_0152;
			}
			this.Statistics.IncrementOthers();
			IL_0152:
			if (severity == DeploymentLogSeverity.None)
			{
				stringBuilder.AppendFormat("{0}", message);
			}
			else if (severity == DeploymentLogSeverity.Important)
			{
				stringBuilder.AppendFormat("[{0}] {1}", DeploymentLogSeverity.Progress, message);
			}
			else
			{
				stringBuilder.AppendFormat("[{0}] {1}", severity, message);
			}
			string text2 = stringBuilder.ToString();
			if (this.WriteToConsole && severity != DeploymentLogSeverity.Debug && severity != DeploymentLogSeverity.ExtendedVerbose)
			{
				Console.WriteLine(text2);
				Console.Out.Flush();
			}
			if (this.WriteToDisk)
			{
				DateTime now = DateTime.Now;
				string text3 = string.Format(CultureInfo.InvariantCulture, "[{0} {1}] {2}", new object[]
				{
					now.ToShortDateString(),
					now.ToLongTimeString(),
					text2
				});
				this.WriteLogFile(this.LogFullPathAndFileName, text3, severity);
				if (severity == DeploymentLogSeverity.Error || severity == DeploymentLogSeverity.FatalError)
				{
					this.WriteLogFile(this.ErrorLogFullPathAndFileName, text3, severity);
				}
				if (severity == DeploymentLogSeverity.Warning)
				{
					this.WriteLogFile(this.WarningLogFullPathAndFileName, text3, severity);
				}
			}
			if (this.Deployment != null && (severity == DeploymentLogSeverity.Warning || severity == DeploymentLogSeverity.FatalError || severity == DeploymentLogSeverity.Error))
			{
				this.Deployment.OnError(new SPDeploymentErrorEventArgs(DeploymentLogger.ConvertToDeploymentErrorType(severity), deplObject, message, null));
			}
			if (throwException && ((this.HaltOnWarning && severity == DeploymentLogSeverity.Warning) || ((this.HaltOnWarning || this.HaltOnNonfatalError) && severity == DeploymentLogSeverity.Error)))
			{
				throw new SPException(message);
			}
		}

		// Token: 0x0600FBE4 RID: 64484 RVA: 0x0063324C File Offset: 0x0063144C
		internal void LogAppInfoCSV(string csv)
		{
			if (this.AppLogFullPathAndFileName == null)
			{
				return;
			}
			StreamWriter streamWriter = null;
			try
			{
				FileInfo fileInfo = new FileInfo(this.AppLogFullPathAndFileName);
				if (!fileInfo.Exists)
				{
					streamWriter = new StreamWriter(fileInfo.Create());
				}
				else
				{
					streamWriter = fileInfo.AppendText();
				}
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

		// Token: 0x0600FBE5 RID: 64485 RVA: 0x006332B8 File Offset: 0x006314B8
		internal static int GetErrorCode(Exception exception, int defaultErrorCode)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			try
			{
				PropertyInfo propertyInfo = exception.GetType().GetProperty("HResult", BindingFlags.Instance | BindingFlags.NonPublic);
				if (propertyInfo == null)
				{
					propertyInfo = exception.GetType().GetProperty("HResult", BindingFlags.Instance | BindingFlags.Public);
				}
				if (propertyInfo != null)
				{
					return (int)propertyInfo.GetValue(exception, null);
				}
			}
			catch
			{
			}
			ULS.SendTraceTag(6914315U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "No HResult error code is found for exception message {0}", new object[] { exception.Message });
			return defaultErrorCode;
		}

		// Token: 0x0600FBE6 RID: 64486 RVA: 0x0063335C File Offset: 0x0063155C
		internal static bool IsExpectedFailure(Exception ex)
		{
			if (DeploymentLogger.IsQuotaError(ex) || DeploymentLogger.IsCatastrophicSystemError(ex))
			{
				return true;
			}
			if (ex is SPException)
			{
				SPException ex2 = ex as SPException;
				int errorCode = ex2.ErrorCode;
				if (errorCode <= -2130575322)
				{
					if (errorCode <= -2147024816)
					{
						if (errorCode <= -2147286782)
						{
							if (errorCode != -2147352567 && errorCode != -2147286782)
							{
								return false;
							}
						}
						else if (errorCode != -2147221018 && errorCode != -2147024816)
						{
							return false;
						}
					}
					else if (errorCode <= -2146232832)
					{
						if (errorCode != -2147024742 && errorCode != -2146232832)
						{
							return false;
						}
					}
					else
					{
						switch (errorCode)
						{
						case -2130575338:
						case -2130575336:
						case -2130575333:
						case -2130575332:
							break;
						case -2130575337:
						case -2130575335:
						case -2130575334:
							return false;
						default:
							if (errorCode != -2130575328 && errorCode != -2130575322)
							{
								return false;
							}
							break;
						}
					}
				}
				else if (errorCode <= -2130575245)
				{
					if (errorCode <= -2130575257)
					{
						if (errorCode != -2130575312 && errorCode != -2130575257)
						{
							return false;
						}
					}
					else if (errorCode != -2130575253 && errorCode != -2130575245)
					{
						return false;
					}
				}
				else if (errorCode <= -2130246326)
				{
					if (errorCode != -2130246396 && errorCode != -2130246326)
					{
						return false;
					}
				}
				else if (errorCode != -2130245363)
				{
					switch (errorCode)
					{
					case -2130245264:
					case -2130245263:
						break;
					default:
						if (errorCode != -2130245244)
						{
							return false;
						}
						break;
					}
				}
				return true;
			}
			string fullName;
			switch (fullName = ex.GetType().FullName)
			{
			case "System.InvalidOperationException":
				return ex.InnerException != null && DeploymentLogger.IsExpectedFailure(ex.InnerException);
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
			return false;
		}

		// Token: 0x0600FBE7 RID: 64487 RVA: 0x006335B8 File Offset: 0x006317B8
		internal static bool IsCatastrophicSystemError(Exception ex)
		{
			int errorCode = DeploymentLogger.GetErrorCode(ex, 0);
			if (errorCode <= -2146233083)
			{
				if (errorCode <= -2147024891)
				{
					if (errorCode == -2147213279)
					{
						return true;
					}
					if (errorCode == -2147024891)
					{
						return ex.Message.Contains("Access to the path 'C:\\ProgramData\\Microsoft\\SharePoint\\SiteMap\\SiteIdLookupCache");
					}
				}
				else if (errorCode == -2146233087 || errorCode == -2146233083)
				{
					return true;
				}
			}
			else if (errorCode <= -2146233031)
			{
				if (errorCode == -2146233079)
				{
					return ex.Message.Contains(" requires an open and available Connection. The connection's current state is closed.");
				}
				if (errorCode == -2146233031)
				{
					return ex.Message.Contains("The specified cryptographic algorithm is not supported on this platform");
				}
			}
			else
			{
				if (errorCode == -2146232060)
				{
					return ex.Message.Contains("SHUTDOWN is in progress.") || ex.Message.Contains("An existing connection was forcibly closed by the remote host") || ex.Message.Contains("Connection Timeout Expired.") || ex.Message.Contains("A severe error occurred on the current command.") || ex.Message.Contains("A transport-level error has occurred when receiving results from the server.") || ex.Message.Contains("Please retry the connection later.") || ex.Message.Contains(" was deadlocked on lock resources with another process and has been chosen as the deadlock victim.") || ex.Message.Contains("The connection is broken and recovery is not possible.") || ex.Message.Contains("A connection was successfully established with the server, but then an error occurred during ") || ex.Message.Contains("The connection was recovered and rowcount in the first query is not available.") || ex.Message.Contains("A network-related or instance-specific error occurred while establishing a connection to SQL Server");
				}
				if (errorCode == -2130246262)
				{
					return true;
				}
				if (errorCode == -1597308927)
				{
					return true;
				}
			}
			return ex.InnerException != null && DeploymentLogger.IsCatastrophicSystemError(ex.InnerException);
		}

		// Token: 0x0600FBE8 RID: 64488 RVA: 0x0063377C File Offset: 0x0063197C
		internal static bool IsQuotaError(Exception ex)
		{
			if (ex is SPException)
			{
				SPException ex2 = ex as SPException;
				int errorCode = ex2.ErrorCode;
				if (errorCode <= -2130575282)
				{
					if (errorCode != -2147023080 && errorCode != -2130575282)
					{
						return false;
					}
				}
				else if (errorCode != -2130575258 && errorCode != -2130245277 && errorCode != -2130239147)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600FBE9 RID: 64489 RVA: 0x006337D4 File Offset: 0x006319D4
		private void WriteLogFile(string fileName, string message, DeploymentLogSeverity severity)
		{
			if (string.IsNullOrEmpty(fileName))
			{
				return;
			}
			try
			{
				FileInfo fileInfo = new FileInfo(fileName);
				bool flag = !this.LogFileNameToQueue.Contains(fileName) && !fileInfo.Exists;
				using (FileStream fileStream = fileInfo.Open(FileMode.OpenOrCreate, FileAccess.Write))
				{
					fileStream.Seek(0L, SeekOrigin.End);
					using (StreamWriter streamWriter = new StreamWriter(fileStream))
					{
						streamWriter.WriteLine(message);
					}
				}
				if (flag)
				{
					this.RealTimeLogger.LogMigrationLogFileCreation(fileInfo.Name);
					this.LogFileNameToQueue.Add(fileName);
				}
			}
			catch (Exception ex)
			{
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
				if (this.m_IsMigration)
				{
					ULS.SendTraceTag(1851880303U, ULSCat.msoulscat_WSS_Migration, DeploymentLogger.ConvertToUlsTraceLevel(severity), ex.Message.Replace("%", "%%"));
				}
				else
				{
					ULS.SendTraceTag(1851880304U, ULSCat.msoulscat_WSS_Backup_Restore, DeploymentLogger.ConvertToUlsTraceLevel(severity), ex.Message.Replace("%", "%%"));
				}
			}
		}

		// Token: 0x0600FBEA RID: 64490 RVA: 0x00633900 File Offset: 0x00631B00
		private IDictionary<RealTimerLoggerErrorField, string> GetObjectDetailsForRealTimerLogger(SPDeploymentObject deployObject)
		{
			return this.GetObjectDetailsForRealTimerLogger(deployObject, null);
		}

		// Token: 0x0600FBEB RID: 64491 RVA: 0x0063390C File Offset: 0x00631B0C
		private IDictionary<RealTimerLoggerErrorField, string> GetObjectDetailsForRealTimerLogger(SPDeploymentObject deployObject, string message)
		{
			IDictionary<RealTimerLoggerErrorField, string> dictionary = new Dictionary<RealTimerLoggerErrorField, string>();
			if (deployObject != null)
			{
				SPImportObject spimportObject = deployObject as SPImportObject;
				if (spimportObject != null)
				{
					dictionary.Add(RealTimerLoggerErrorField.ObjectType, deployObject.Type.ToString());
					dictionary.Add(RealTimerLoggerErrorField.Url, spimportObject.SourceUrl);
					if (!Guid.Empty.Equals(spimportObject.Id))
					{
						dictionary.Add(RealTimerLoggerErrorField.Id, spimportObject.Id.ToString());
					}
					if (deployObject.Type == SPDeploymentObjectType.ListItem)
					{
						dictionary.Add(RealTimerLoggerErrorField.SourceListItemIntId, spimportObject.ListItemSourceIntId);
						dictionary.Add(RealTimerLoggerErrorField.TargetListItemIntId, spimportObject.ListItemTargetIntId);
					}
				}
			}
			if (!string.IsNullOrEmpty(message))
			{
				dictionary.Add(RealTimerLoggerErrorField.Message, message);
			}
			return dictionary;
		}

		// Token: 0x0600FBEC RID: 64492 RVA: 0x006339B8 File Offset: 0x00631BB8
		private void BuildErrorOutputFromException(Exception exception, SPDeploymentObject deployObject, out string errorLine, out IDictionary<RealTimerLoggerErrorField, string> keyErrorFields)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			keyErrorFields = this.GetObjectDetailsForRealTimerLogger(deployObject);
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			while (exception != null)
			{
				int errorCode = DeploymentLogger.GetErrorCode(exception, 0);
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
						keyErrorFields[RealTimerLoggerErrorField.Message] = string.Format("{0} CallStack -- {1}", exception.Message, exception.StackTrace);
					}
				}
				if (deployObject != null)
				{
					SPImportObject spimportObject = deployObject as SPImportObject;
					if (spimportObject != null && spimportObject.Type == SPDeploymentObjectType.ListItem)
					{
						stringBuilder.AppendFormat("[{0}] [{1}]", spimportObject.ListItemSourceIntId, spimportObject.ListItemTargetIntId);
					}
				}
				string stackTrace = exception.StackTrace;
				exception = exception.InnerException;
				if (exception != null)
				{
					flag = false;
					if (exception is COMException)
					{
						break;
					}
					stringBuilder.Append(Environment.NewLine);
					stringBuilder.Append(SPResource.GetString("InnerException", new object[0]));
					stringBuilder.Append(Environment.NewLine);
				}
			}
			errorLine = stringBuilder.ToString();
		}

		// Token: 0x17004D6D RID: 19821
		// (get) Token: 0x0600FBED RID: 64493 RVA: 0x00633B03 File Offset: 0x00631D03
		public LoggerStatistics Statistics
		{
			get
			{
				return this.m_Statistics;
			}
		}

		// Token: 0x17004D6E RID: 19822
		// (get) Token: 0x0600FBEE RID: 64494 RVA: 0x00633B0B File Offset: 0x00631D0B
		// (set) Token: 0x0600FBEF RID: 64495 RVA: 0x00633B13 File Offset: 0x00631D13
		public bool WriteToConsole
		{
			get
			{
				return this.m_WriteToConsole;
			}
			set
			{
				this.m_WriteToConsole = value;
			}
		}

		// Token: 0x17004D6F RID: 19823
		// (get) Token: 0x0600FBF0 RID: 64496 RVA: 0x00633B1C File Offset: 0x00631D1C
		// (set) Token: 0x0600FBF1 RID: 64497 RVA: 0x00633B39 File Offset: 0x00631D39
		public bool WriteToDisk
		{
			get
			{
				return this.m_WriteToDisk && this.LogFullPathAndFileName.Length != 0;
			}
			set
			{
				this.m_WriteToDisk = value;
			}
		}

		// Token: 0x17004D70 RID: 19824
		// (get) Token: 0x0600FBF2 RID: 64498 RVA: 0x00633B42 File Offset: 0x00631D42
		// (set) Token: 0x0600FBF3 RID: 64499 RVA: 0x00633B5D File Offset: 0x00631D5D
		public string LogFullPathAndFileName
		{
			get
			{
				if (this.m_LogFilePath == null)
				{
					this.m_LogFilePath = string.Empty;
				}
				return this.m_LogFilePath;
			}
			set
			{
				if (value == null)
				{
					this.m_LogFilePath = string.Empty;
				}
				this.m_LogFilePath = value;
			}
		}

		// Token: 0x17004D71 RID: 19825
		// (get) Token: 0x0600FBF4 RID: 64500 RVA: 0x00633B74 File Offset: 0x00631D74
		// (set) Token: 0x0600FBF5 RID: 64501 RVA: 0x00633B8F File Offset: 0x00631D8F
		public string ErrorLogFullPathAndFileName
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_ErrorLogFilePath))
				{
					return this.m_ErrorLogFilePath;
				}
				return string.Empty;
			}
			set
			{
				this.m_ErrorLogFilePath = value;
			}
		}

		// Token: 0x17004D72 RID: 19826
		// (get) Token: 0x0600FBF6 RID: 64502 RVA: 0x00633B98 File Offset: 0x00631D98
		// (set) Token: 0x0600FBF7 RID: 64503 RVA: 0x00633BB3 File Offset: 0x00631DB3
		public string WarningLogFullPathAndFileName
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_WarningLogFilePath))
				{
					return this.m_WarningLogFilePath;
				}
				return string.Empty;
			}
			set
			{
				this.m_WarningLogFilePath = value;
			}
		}

		// Token: 0x17004D73 RID: 19827
		// (get) Token: 0x0600FBF8 RID: 64504 RVA: 0x00633BBC File Offset: 0x00631DBC
		// (set) Token: 0x0600FBF9 RID: 64505 RVA: 0x00633BC4 File Offset: 0x00631DC4
		public string AppLogFullPathAndFileName
		{
			get
			{
				return this.m_AppLogFilePath;
			}
			set
			{
				this.m_AppLogFilePath = value;
			}
		}

		// Token: 0x17004D74 RID: 19828
		// (get) Token: 0x0600FBFA RID: 64506 RVA: 0x00633BCD File Offset: 0x00631DCD
		// (set) Token: 0x0600FBFB RID: 64507 RVA: 0x00633BD5 File Offset: 0x00631DD5
		public bool HaltOnWarning
		{
			get
			{
				return this.m_HaltOnWarning;
			}
			set
			{
				this.m_HaltOnWarning = value;
			}
		}

		// Token: 0x17004D75 RID: 19829
		// (get) Token: 0x0600FBFC RID: 64508 RVA: 0x00633BDE File Offset: 0x00631DDE
		// (set) Token: 0x0600FBFD RID: 64509 RVA: 0x00633BE6 File Offset: 0x00631DE6
		public bool HaltOnNonfatalError
		{
			get
			{
				return this.m_HaltOnNonfatalError;
			}
			set
			{
				this.m_HaltOnNonfatalError = value;
			}
		}

		// Token: 0x17004D76 RID: 19830
		// (get) Token: 0x0600FBFE RID: 64510 RVA: 0x00633BEF File Offset: 0x00631DEF
		// (set) Token: 0x0600FBFF RID: 64511 RVA: 0x00633BF7 File Offset: 0x00631DF7
		public Guid JobId { get; set; }

		// Token: 0x17004D77 RID: 19831
		// (get) Token: 0x0600FC00 RID: 64512 RVA: 0x00633C00 File Offset: 0x00631E00
		// (set) Token: 0x0600FC01 RID: 64513 RVA: 0x00633C08 File Offset: 0x00631E08
		public int TotalJobRetryCount { get; set; }

		// Token: 0x17004D78 RID: 19832
		// (get) Token: 0x0600FC02 RID: 64514 RVA: 0x00633C11 File Offset: 0x00631E11
		// (set) Token: 0x0600FC03 RID: 64515 RVA: 0x00633C19 File Offset: 0x00631E19
		public string AzureQueueReportUri { get; set; }

		// Token: 0x17004D79 RID: 19833
		// (get) Token: 0x0600FC04 RID: 64516 RVA: 0x00633C22 File Offset: 0x00631E22
		// (set) Token: 0x0600FC05 RID: 64517 RVA: 0x00633C2A File Offset: 0x00631E2A
		public byte[] Key { get; set; }

		// Token: 0x17004D7A RID: 19834
		// (get) Token: 0x0600FC06 RID: 64518 RVA: 0x00633C33 File Offset: 0x00631E33
		// (set) Token: 0x0600FC07 RID: 64519 RVA: 0x00633C3B File Offset: 0x00631E3B
		public byte[] IV { get; set; }

		// Token: 0x17004D7B RID: 19835
		// (get) Token: 0x0600FC08 RID: 64520 RVA: 0x00633C44 File Offset: 0x00631E44
		// (set) Token: 0x0600FC09 RID: 64521 RVA: 0x00633C4C File Offset: 0x00631E4C
		public SPMigrationJobEncryptionMethod EncryptionMethod { get; set; }

		// Token: 0x17004D7C RID: 19836
		// (get) Token: 0x0600FC0A RID: 64522 RVA: 0x00633C55 File Offset: 0x00631E55
		// (set) Token: 0x0600FC0B RID: 64523 RVA: 0x00633C5D File Offset: 0x00631E5D
		public IngestionTaskKey IngestionTaskKey { get; set; }

		// Token: 0x17004D7D RID: 19837
		// (get) Token: 0x0600FC0C RID: 64524 RVA: 0x00633C66 File Offset: 0x00631E66
		// (set) Token: 0x0600FC0D RID: 64525 RVA: 0x00633C6E File Offset: 0x00631E6E
		internal SPDeployment Deployment
		{
			get
			{
				return this.m_Deployment;
			}
			set
			{
				this.m_Deployment = value;
			}
		}

		// Token: 0x17004D7E RID: 19838
		// (get) Token: 0x0600FC0E RID: 64526 RVA: 0x00633C78 File Offset: 0x00631E78
		// (set) Token: 0x0600FC0F RID: 64527 RVA: 0x00633CCA File Offset: 0x00631ECA
		internal DeploymentRealtimeLogger RealTimeLogger
		{
			get
			{
				if (this.m_realtimeLogger != null)
				{
					return this.m_realtimeLogger;
				}
				Guid jobId = this.JobId;
				this.m_realtimeLogger = new DeploymentRealtimeLogger(this.JobId, this.TotalJobRetryCount, this.IngestionTaskKey, this.Key, this.EncryptionMethod);
				return this.m_realtimeLogger;
			}
			set
			{
				this.m_realtimeLogger = value;
			}
		}

		// Token: 0x0600FC10 RID: 64528 RVA: 0x00633CD4 File Offset: 0x00631ED4
		private static ULSTraceLevel ConvertToUlsTraceLevel(DeploymentLogSeverity severity)
		{
			switch (severity)
			{
			case DeploymentLogSeverity.Important:
			case DeploymentLogSeverity.FatalError:
			case DeploymentLogSeverity.Error:
				return ULSTraceLevel.High;
			case (DeploymentLogSeverity)2:
			case (DeploymentLogSeverity)4:
			case (DeploymentLogSeverity)5:
			case (DeploymentLogSeverity)6:
			case DeploymentLogSeverity.Verbose:
			case (DeploymentLogSeverity)8:
			case DeploymentLogSeverity.None:
			case DeploymentLogSeverity.Progress:
			case (DeploymentLogSeverity)12:
			case (DeploymentLogSeverity)13:
			case (DeploymentLogSeverity)14:
				break;
			case DeploymentLogSeverity.Warning:
			case DeploymentLogSeverity.WorkItem:
				return ULSTraceLevel.Medium;
			case DeploymentLogSeverity.ExtendedVerbose:
				return ULSTraceLevel.VerboseEx;
			default:
				if (severity != DeploymentLogSeverity.Debug && severity != DeploymentLogSeverity.Success)
				{
				}
				break;
			}
			return ULSTraceLevel.Verbose;
		}

		// Token: 0x0600FC11 RID: 64529 RVA: 0x00633D54 File Offset: 0x00631F54
		private static SPDeploymentErrorType ConvertToDeploymentErrorType(DeploymentLogSeverity severity)
		{
			if (severity <= DeploymentLogSeverity.WorkItem)
			{
				switch (severity)
				{
				case DeploymentLogSeverity.Important:
				case (DeploymentLogSeverity)2:
				case (DeploymentLogSeverity)4:
				case (DeploymentLogSeverity)5:
				case (DeploymentLogSeverity)6:
				case DeploymentLogSeverity.Verbose:
				case (DeploymentLogSeverity)8:
				case DeploymentLogSeverity.ExtendedVerbose:
				case DeploymentLogSeverity.None:
				case DeploymentLogSeverity.Progress:
					break;
				case DeploymentLogSeverity.FatalError:
					return SPDeploymentErrorType.Error;
				case DeploymentLogSeverity.Error:
					return SPDeploymentErrorType.Error;
				case DeploymentLogSeverity.Warning:
					return SPDeploymentErrorType.Warning;
				default:
					if (severity != DeploymentLogSeverity.WorkItem)
					{
					}
					break;
				}
			}
			else if (severity != DeploymentLogSeverity.Debug && severity != DeploymentLogSeverity.Success)
			{
			}
			return SPDeploymentErrorType.Information;
		}

		// Token: 0x04009B61 RID: 39777
		private const string ExportObjectsTableLogFileName = "ExportObjectsTable.log";

		// Token: 0x04009B62 RID: 39778
		private bool m_WriteToConsole;

		// Token: 0x04009B63 RID: 39779
		private bool m_WriteToDisk;

		// Token: 0x04009B64 RID: 39780
		private LoggerStatistics m_Statistics;

		// Token: 0x04009B65 RID: 39781
		private string m_LogFilePath;

		// Token: 0x04009B66 RID: 39782
		private string m_ErrorLogFilePath;

		// Token: 0x04009B67 RID: 39783
		private string m_WarningLogFilePath;

		// Token: 0x04009B68 RID: 39784
		private string m_AppLogFilePath;

		// Token: 0x04009B69 RID: 39785
		private bool m_IsMigration;

		// Token: 0x04009B6A RID: 39786
		private bool m_HaltOnWarning;

		// Token: 0x04009B6B RID: 39787
		private bool m_HaltOnNonfatalError;

		// Token: 0x04009B6C RID: 39788
		private SPDeployment m_Deployment;

		// Token: 0x04009B6D RID: 39789
		private DeploymentRealtimeLogger m_realtimeLogger;

		// Token: 0x04009B6E RID: 39790
		private HashSet<string> LogFileNameToQueue = new HashSet<string>();
	}
}
