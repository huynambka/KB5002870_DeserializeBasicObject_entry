using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPUsageLogImporter
{
	internal sealed class UsageLogFileComparer : IComparer<FileInfo>
	{
		public int Compare(FileInfo x, FileInfo y)
		{
			return string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
		}
	}

	internal delegate void RunUsageReceiverDelegate(SPUsageReceiver receiver, SPUsageReceiverProperties usageProperties);

	internal const string UsageLogFilePattern = "{0}-????????-????-????????-????*.usage";

	private const string ImportProgressFile = "ImportProgress.ini";

	private const string LastUsageLogFileKeyName = "LastUsageLogFile";

	private const string LastUsageLogFileProgressKeyName = "LastUsageLogFileProgress";

	private const int MAX_INVALID_LINES = 10;

	private SPUsageEntryCache m_UsageEntryCache;

	private List<FileInfo> m_ProcessedFiles;

	private FileInfo m_CurrentFile;

	private int m_CurrentFileProgress;

	private int m_SkipEntries;

	private Dictionary<Guid, SPUsageDefinition> m_EnabledUsageDefinitions;

	private bool m_UsageLoggingFailed;

	private int CRLFLen = Encoding.UTF8.GetByteCount("\r\n");

	internal static object s_UsageWriteLock = new object();

	private static Guid SPUsageLogImporterImprovedImportFileWriterKillSwitch = new Guid("3A2BECC0-E147-4388-9840-F614BB01F374");

	private Dictionary<Guid, SPUsageDefinition> EnabledUsageDefinitions
	{
		get
		{
			try
			{
				if (m_EnabledUsageDefinitions == null)
				{
					SPUsageManager local = SPUsageManager.Local;
					if (null == local)
					{
						ULS.SendTraceTag(943010168u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to get usage definitions because SPUsageManager.Local == null.");
						throw new InvalidOperationException(SPResource.GetString("SPUsageManagerNotFoundExceptionMessage"));
					}
					m_EnabledUsageDefinitions = new Dictionary<Guid, SPUsageDefinition>();
					foreach (SPUsageDefinition registeredUsageDefinition in local.RegisteredUsageDefinitions)
					{
						if (registeredUsageDefinition.Enabled)
						{
							m_EnabledUsageDefinitions.Add(registeredUsageDefinition.Id, registeredUsageDefinition);
						}
					}
				}
			}
			catch (Exception ex)
			{
				m_EnabledUsageDefinitions = null;
				ULS.SendTraceTag(3724553u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Error in getting list of active usage providers " + ex.Message);
				throw;
			}
			return m_EnabledUsageDefinitions;
		}
	}

	public SPUsageLogImporter()
	{
		m_ProcessedFiles = new List<FileInfo>();
		m_UsageEntryCache = new SPUsageEntryCache();
	}

	internal void ImportUsageData(List<string> excludedProviders = null)
	{
		ThreadPriority priority = Thread.CurrentThread.Priority;
		if (priority != ThreadPriority.BelowNormal)
		{
			Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
		}
		try
		{
			SPUsageManager child = SPFarm.Local.GetChild<SPUsageManager>();
			DirectoryInfo[] importDirectoryInfoArray = GetImportDirectoryInfoArray(child.UsageLogDir);
			TaskExecutor.Shuffle(importDirectoryInfoArray);
			DirectoryInfo[] array = importDirectoryInfoArray;
			foreach (DirectoryInfo directoryInfo in array)
			{
				try
				{
					if (excludedProviders != null && excludedProviders.Contains(directoryInfo.Name))
					{
						ULS.SendTraceTag(17319557u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Provider {0} was on the exclude providers list, skipping", directoryInfo.Name);
					}
					else
					{
						ImportUsageData(child, directoryInfo);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(21320803u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Failed enumerating folder : {0} : {1}", directoryInfo.Name, ex.ToString());
				}
			}
		}
		finally
		{
			if (priority != ThreadPriority.BelowNormal)
			{
				Thread.CurrentThread.Priority = priority;
			}
		}
	}

	internal void ImportUsageData(SPUsageManager usageManager, DirectoryInfo usageLogDirInfo)
	{
		ThreadPriority priority = Thread.CurrentThread.Priority;
		if (priority != ThreadPriority.BelowNormal)
		{
			Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
		}
		try
		{
			string fileFilter = string.Format(CultureInfo.InvariantCulture, "{0}-????????-????-????????-????*.usage", new object[1] { Environment.MachineName });
			ImportUsageData(usageManager, usageLogDirInfo, fileFilter);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21320832u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Failed Importing Usage Data : {0}", ex.ToString());
		}
		finally
		{
			if (priority != ThreadPriority.BelowNormal)
			{
				Thread.CurrentThread.Priority = priority;
			}
		}
	}

	internal void ImportUsageData(SPUsageManager usageManager, DirectoryInfo usageLogDirInfo, string fileFilter)
	{
		SPUsageProvider usageProvider = GetUsageProvider(usageManager, usageLogDirInfo.Name);
		if (null == usageProvider)
		{
			return;
		}
		try
		{
			FileInfo[] files = usageLogDirInfo.GetFiles(fileFilter);
			if (files == null || files.Length == 0)
			{
				ULS.SendTraceTag(943010169u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "No usage log files to import where found with filter '{0}'.", fileFilter);
				return;
			}
			if (m_ProcessedFiles != null)
			{
				m_ProcessedFiles.Clear();
			}
			List<FileInfo> list = new List<FileInfo>(files.Length);
			list.AddRange(files);
			list.Sort(new UsageLogFileComparer());
			RetrieveCurrentFileProgress(usageLogDirInfo.FullName);
			if (m_CurrentFile != null)
			{
				int num = 0;
				for (int i = 0; i < list.Count; i++)
				{
					int num2 = string.CompareOrdinal(list[i].Name, m_CurrentFile.Name);
					if (num2 < 0 || (num2 == 0 && m_CurrentFileProgress < 0))
					{
						m_ProcessedFiles.Add(files[i]);
						num++;
						continue;
					}
					if (num2 == 0)
					{
						m_SkipEntries = m_CurrentFileProgress;
						break;
					}
					m_CurrentFile = null;
					m_SkipEntries = 0;
					break;
				}
				if (num > 0)
				{
					list.RemoveRange(0, num);
				}
			}
			ImportUsageLogFiles(usageProvider, usageLogDirInfo.FullName, list);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(877537u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Exception: {0}", ex);
		}
		DateTime utcNow = DateTime.UtcNow;
		foreach (FileInfo processedFile in m_ProcessedFiles)
		{
			try
			{
				if (processedFile.CreationTimeUtc.AddDays(usageProvider.DaysToKeepUsageFiles).CompareTo(utcNow) < 0)
				{
					ULS.SendTraceTag(2458259u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleting usage log file '{0}' after data import.", processedFile.FullName);
					SPServer.DeleteFileOrDirectory(processedFile);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1630892662u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to delete usage log file '{0}' after data import. Exception: {1}", processedFile.FullName, ex2.ToString());
			}
		}
		RemoveTemporaryImportProgressFiles(usageLogDirInfo);
	}

	private DirectoryInfo[] GetImportDirectoryInfoArray(string usageLogFilePath)
	{
		usageLogFilePath = Environment.ExpandEnvironmentVariables(usageLogFilePath);
		DirectoryInfo directoryInfo = new DirectoryInfo(usageLogFilePath);
		if (!directoryInfo.Exists)
		{
			ULS.SendTraceTag(943010407u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to import usage log files because SPUsageManager.UsageLogDir is invalid.");
			ULSEvent.eventWSSUsageError_ss.Send(string.Format(CultureInfo.InvariantCulture, "Unable to access directory {0} on server {1}. Ensure that this directory exists and that the account {2}\\{3} can access it.", usageLogFilePath, Environment.MachineName, Environment.UserDomainName, Environment.UserName));
			throw new DirectoryNotFoundException(SPResource.GetString("DirectoryNotFoundExceptionMessage", usageLogFilePath));
		}
		return directoryInfo.GetDirectories();
	}

	private SPUsageProvider GetUsageProvider(SPUsageManager usageManager, string providerTableName)
	{
		SPUsageProvider sPUsageProvider = null;
		bool flag = false;
		foreach (SPUsageDefinition registeredUsageDefinition in usageManager.RegisteredUsageDefinitions)
		{
			sPUsageProvider = registeredUsageDefinition as SPUsageProvider;
			try
			{
				if (sPUsageProvider.TableName != null && sPUsageProvider.TableName.Equals(providerTableName, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
				if (sPUsageProvider.Id.ToString().Equals(providerTableName, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			catch (NotImplementedException)
			{
				ULS.SendTraceTag(857989u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "NotImplemented Table Name for Usage Provider ", providerTableName);
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(857990u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Provider Table Name: {0} was not found.", providerTableName);
			sPUsageProvider = null;
		}
		return sPUsageProvider;
	}

	private void ImportUsageLogFiles(SPUsageProvider usageProvider, string logDirName, List<FileInfo> usageLogFileList)
	{
		if (usageLogFileList == null)
		{
			ULS.SendTraceTag(2482966u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "usageLogFileList is null.");
			return;
		}
		if (usageLogFileList.Count == 0)
		{
			ULS.SendTraceTag(2482967u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Empty usageLogFileList.");
			return;
		}
		ULS.SendTraceTag(943010408u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Starting usage log files ({0}) import: {1}.", usageLogFileList.Count, logDirName);
		if (m_SkipEntries > 0)
		{
			ImportUsageLogFile(usageProvider, m_CurrentFile);
			m_ProcessedFiles.Add(m_CurrentFile);
			m_CurrentFileProgress = -1;
			usageLogFileList.RemoveAt(0);
			m_SkipEntries = 0;
		}
		foreach (FileInfo usageLogFile in usageLogFileList)
		{
			try
			{
				m_CurrentFile = usageLogFile;
				m_CurrentFileProgress = 0;
				try
				{
					ImportUsageLogFile(usageProvider, usageLogFile);
				}
				catch (BadImageFormatException)
				{
					ULS.SendTraceTag(1630876007u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Usage log file '{0}' is corrupted and will not be imported.", usageLogFile.FullName);
				}
				FlushUsageCache(logDirName);
				if (!m_UsageLoggingFailed)
				{
					m_ProcessedFiles.Add(usageLogFile);
				}
				m_CurrentFileProgress = -1;
				m_UsageLoggingFailed = false;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(943023672u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Monitorable, "Import of usage log file '{0}' failed. Importing will stop now and continue on next timer job execution. Exception: {1}", usageLogFile.FullName, ex2);
				ULSEvent.eventWSSUsageWarning_ss.Send("The Usage Data Import timer job failed. You can rerun this job using the Timer Job Status page in the SharePoint Central Administration site.");
				break;
			}
		}
		FlushUsageCache(logDirName, force: true);
		ULS.SendTraceTag(1630876008u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Ended usage log file import.");
	}

	private static bool UsageLogHasConsumers(SPUsageProvider usageProvider)
	{
		if (!usageProvider.UsageDatabaseEnabled || usageProvider.DaysToKeepDetailedData == 0)
		{
			if (usageProvider.EnableReceivers)
			{
				return usageProvider.Receivers.Count > 0;
			}
			return false;
		}
		return true;
	}

	private void ImportUsageLogFile(SPUsageProvider usageProvider, FileInfo logFileInfo)
	{
		if (logFileInfo.Length == 0)
		{
			ULS.SendTraceTag(927645u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Empty usage file.");
		}
		else if (logFileInfo.Length > 67109888)
		{
			ULS.SendTraceTag(927646u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Too big usage file.");
		}
		else
		{
			if (!UsageLogHasConsumers(usageProvider))
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			using StreamReader streamReader = logFileInfo.OpenText();
			string text = streamReader.ReadLine();
			if (text != null)
			{
				num += Encoding.UTF8.GetPreamble().Length + Encoding.UTF8.GetByteCount(text) + CRLFLen;
				while ((text = streamReader.ReadLine()) != null)
				{
					if (m_SkipEntries > 0)
					{
						m_SkipEntries--;
						num += Encoding.UTF8.GetByteCount(text) + CRLFLen;
						continue;
					}
					m_CurrentFileProgress++;
					object[] array = usageProvider.ParseLogFileEntry(text);
					if (array == null || array.Length == 0)
					{
						ULS.SendTraceTag(857992u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Columns didnt match the definition.", logFileInfo.FullName);
						num += Encoding.UTF8.GetByteCount(text) + CRLFLen;
						if (num2++ <= 10)
						{
							continue;
						}
						break;
					}
					try
					{
						SPUsageEntry entry = usageProvider.ParseLogFileEntry(array);
						m_UsageEntryCache.Add(entry, usageProvider.Id);
						num += Encoding.UTF8.GetByteCount(text) + CRLFLen;
					}
					catch (NotImplementedException)
					{
						ULS.SendTraceTag(857993u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "ParseLogFileEntry(object[]) not supported, log {0} cannot be imported into UsageDB", logFileInfo.FullName);
					}
					catch (Exception ex2)
					{
						if (num2++ > 10)
						{
							break;
						}
						ULS.SendTraceTag(857994u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "ParseLogFileEntry(object[]) encountered unknown exception, log {0} cannot be imported into UsageDB, Exception: {1}", logFileInfo.FullName, ex2.Message);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(857991u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Empty usage file.");
			}
		}
	}

	private void FlushUsageCache(string logDirName)
	{
		FlushUsageCache(logDirName, force: false);
	}

	private void FlushUsageCache(string logDirName, bool force)
	{
		if (force || m_UsageEntryCache.IsFull)
		{
			PushEntriesToStorage();
			StoreCurrentFileProgress(logDirName, m_CurrentFile, m_CurrentFileProgress);
			m_UsageEntryCache.Clear();
		}
	}

	private static void StoreCurrentFileProgress(string logDirName, FileInfo currentFile, int currentFileProgress)
	{
		string text = Path.Combine(logDirName, "ImportProgress.ini");
		if (SPKillSwitch.IsActivated(SPUsageLogImporterImprovedImportFileWriterKillSwitch, "08/03/2016", "SPUsageLogImporterImprovedImportFileWriterKillSwitch"))
		{
			FileInfo fileInfo = new FileInfo(text);
			if (fileInfo.Exists)
			{
				fileInfo.Delete();
			}
			using StreamWriter streamWriter = fileInfo.CreateText();
			streamWriter.WriteLine(currentFile.Name);
			streamWriter.WriteLine(currentFileProgress);
			return;
		}
		int num = 3;
		for (int i = 0; i < num; i++)
		{
			try
			{
				string path = $"temp_importprogress_{Guid.NewGuid().ToString()}.ini";
				path = Path.Combine(logDirName, path);
				FileInfo fileInfo2 = new FileInfo(path);
				if (!File.Exists(text))
				{
					using (File.Create(text))
					{
					}
				}
				using (StreamWriter streamWriter2 = fileInfo2.CreateText())
				{
					streamWriter2.WriteLine(currentFile.Name);
					streamWriter2.WriteLine(currentFileProgress);
				}
				File.Replace(path, text, null);
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20283418u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error Updating ImportProgress.ini for {0} : {1}", text, ex.Message);
			}
		}
		ULS.SendTraceTag(20283419u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed Updating ImportProgress.ini for {0} after {1} attempts", text, num);
	}

	private void RemoveTemporaryImportProgressFiles(DirectoryInfo usageDirectoryInfo)
	{
		try
		{
			FileInfo[] files = usageDirectoryInfo.GetFiles("temp_*.ini");
			foreach (FileInfo fi in files)
			{
				try
				{
					SPServer.DeleteFileOrDirectory(fi);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20283420u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed deleting temporary ImportProgress file : {0}", ex.Message);
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(20283421u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed Enumerating Usage Directory to delete temporary ImportProgress files : {0}", ex2.Message);
		}
	}

	private void RetrieveCurrentFileProgress(string logDirName)
	{
		m_CurrentFile = null;
		m_CurrentFileProgress = -1;
		FileInfo fileInfo = new FileInfo(Path.Combine(logDirName, "ImportProgress.ini"));
		if (!fileInfo.Exists)
		{
			return;
		}
		using StreamReader streamReader = fileInfo.OpenText();
		string path;
		if ((path = streamReader.ReadLine()) != null)
		{
			try
			{
				m_CurrentFile = new FileInfo(Path.Combine(logDirName, path));
			}
			catch (ArgumentException)
			{
				m_CurrentFile = null;
			}
		}
		if ((path = streamReader.ReadLine()) != null && !int.TryParse(path, out m_CurrentFileProgress))
		{
			m_CurrentFileProgress = -1;
		}
	}

	private void PushEntriesToStorage()
	{
		ULS.SendTraceTag(943010414u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Flushing usage entry cache to storage (count={0}).", m_UsageEntryCache.Count);
		if (m_UsageEntryCache.IsEmpty)
		{
			ULS.SendTraceTag(943010415u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Skipping usage cache flush to storage because cache is empty.");
			return;
		}
		if (EnabledUsageDefinitions.Count <= 0)
		{
			ULS.SendTraceTag(943010416u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Skipping usage cache flush to storage because there are no enabled usage definitions.");
			return;
		}
		foreach (Guid key in m_UsageEntryCache.Keys)
		{
			SPUsageDefinition value = null;
			if (!EnabledUsageDefinitions.TryGetValue(key, out value))
			{
				ULS.SendTraceTag(943010417u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Skipping usage cache flush for usage definition (ID={0}) because it's no longer registered in the farm.", key.ToString());
				continue;
			}
			List<SPUsageEntry> entries = null;
			if (!m_UsageEntryCache.TryGetValue(key, out entries))
			{
				ULS.SendTraceTag(943010418u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "No usage entries found for usage definition '{0}'.", value.TypeName);
				continue;
			}
			ULS.SendTraceTag(943023673u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Calling ImportEntries method for usage definition '{0}' with '{1}' entries.", value.TypeName, entries.Count);
			if (IsUsageImportEnabled() && value.UsageDatabaseEnabled && value.DaysToKeepDetailedData != 0)
			{
				try
				{
					using (new SPLoggingLockTag(17319558u, s_UsageWriteLock))
					{
						value.ImportEntries(entries.GetEnumerator());
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943023713u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Call to WSS ImportEntries method with '{0}' entries failed for usage definition '{1}'. Entries will now be redirected to ULS logs (level=Verbose). Error message: {2}", entries.Count, value.TypeName, ex.Message);
					DumpEntriesToULS(entries.GetEnumerator());
					m_UsageLoggingFailed = true;
				}
			}
			foreach (SPUsageReceiverDefinition receiver in value.Receivers)
			{
				try
				{
					CalloutReceiverCode(receiver, entries.GetEnumerator());
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1651139127u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Call to WSS ImportEntries method with '{0}' entries failed for usage definition '{1}'. Entries will now be redirected to ULS logs (level=Verbose). Error message: {2}", entries.Count, value.TypeName, ex2.Message);
				}
			}
			ULS.SendTraceTag(943010421u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Called ImportEntries method for usage definition '{0}'.", value.TypeName);
		}
		ULS.SendTraceTag(943010422u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Flushed usage entries cache to storage.");
	}

	private void DumpEntriesToULS(IEnumerator<SPUsageEntry> entries)
	{
		if (entries != null)
		{
			while (entries.MoveNext())
			{
				ULS.SendTraceTag(943010423u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Dumping usage entry '{0}'. Partition={1}, User={2}, Time={3}, XmlData={4}", entries.Current.GetType().FullName, entries.Current.SiteSubscriptionId, entries.Current.User, entries.Current.Timestamp, SPUsageEntryFormatter.Serialize(entries.Current));
			}
		}
	}

	private static bool IsUsageImportEnabled()
	{
		bool result = false;
		SPUsageService local = SPUsageService.Local;
		if (local == null)
		{
			return false;
		}
		foreach (SPUsageApplication application in local.Applications)
		{
			if (application.LoggingEnabled)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private static void CalloutReceiverCode(SPUsageReceiverDefinition receiverDefinition, IEnumerator<SPUsageEntry> usageEntries)
	{
		ULS.SendTraceTag(943207523u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Calling 'UsageImported' method of Usage Receiver '{0}' for Usage Definition '{1}'.", receiverDefinition.TypeName, receiverDefinition.Parent.TypeName);
		try
		{
			SPUsageReceiverProperties usageProperties = new SPUsageReceiverProperties((SPUsageDefinition)receiverDefinition.Parent, usageEntries);
			ULS.SendTraceTag(943207524u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Instantiating usage receiver...");
			SPUsageReceiver receiverObject = receiverDefinition.ReceiverObject;
			if (receiverObject != null)
			{
				ULS.SendTraceTag(943207531u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Instantiated usage receiver '{0}'.", receiverObject.GetType());
				RunUsageReceiverDelegate runUsageReceiverDelegate = RunUsageReceiverHandler;
				runUsageReceiverDelegate(receiverObject, usageProperties);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(943207532u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Call to 'UsageImported' method of Usage Receiver '{1}' for Usage Definition '{2}' failed with error: {2}", receiverDefinition.TypeName, receiverDefinition.Parent.TypeName, ex.ToString());
			throw;
		}
		ULS.SendTraceTag(943207533u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Called 'UsageImported' method of Usage Receiver '{0}' for Usage Definition '{1}'.", receiverDefinition.TypeName, receiverDefinition.Parent.TypeName);
	}

	private static void RunUsageReceiverHandler(SPUsageReceiver receiver, SPUsageReceiverProperties usageProperties)
	{
		ULS.SendTraceTag(943207534u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Executing receiver method...");
		receiver.UsageImported(usageProperties);
		ULS.SendTraceTag(943207535u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Executed receiver method.");
	}
}
