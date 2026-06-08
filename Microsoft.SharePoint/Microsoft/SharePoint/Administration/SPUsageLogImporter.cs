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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C18 RID: 3096
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPUsageLogImporter
	{
		// Token: 0x06008579 RID: 34169 RVA: 0x003B74A9 File Offset: 0x003B56A9
		public SPUsageLogImporter()
		{
			this.m_ProcessedFiles = new List<FileInfo>();
			this.m_UsageEntryCache = new SPUsageEntryCache();
		}

		// Token: 0x170027BE RID: 10174
		// (get) Token: 0x0600857A RID: 34170 RVA: 0x003B74DC File Offset: 0x003B56DC
		private Dictionary<Guid, SPUsageDefinition> EnabledUsageDefinitions
		{
			get
			{
				try
				{
					if (this.m_EnabledUsageDefinitions == null)
					{
						SPUsageManager local = SPUsageManager.Local;
						if (null == local)
						{
							ULS.SendTraceTag(943010168U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to get usage definitions because SPUsageManager.Local == null.");
							throw new InvalidOperationException(SPResource.GetString("SPUsageManagerNotFoundExceptionMessage", new object[0]));
						}
						this.m_EnabledUsageDefinitions = new Dictionary<Guid, SPUsageDefinition>();
						foreach (SPUsageDefinition spusageDefinition in local.RegisteredUsageDefinitions)
						{
							if (spusageDefinition.Enabled)
							{
								this.m_EnabledUsageDefinitions.Add(spusageDefinition.Id, spusageDefinition);
							}
						}
					}
				}
				catch (Exception ex)
				{
					this.m_EnabledUsageDefinitions = null;
					ULS.SendTraceTag(3724553U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Error in getting list of active usage providers " + ex.Message);
					throw;
				}
				return this.m_EnabledUsageDefinitions;
			}
		}

		// Token: 0x0600857B RID: 34171 RVA: 0x003B75CC File Offset: 0x003B57CC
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
				DirectoryInfo[] importDirectoryInfoArray = this.GetImportDirectoryInfoArray(child.UsageLogDir);
				TaskExecutor.Shuffle<DirectoryInfo>(importDirectoryInfoArray);
				foreach (DirectoryInfo directoryInfo in importDirectoryInfoArray)
				{
					try
					{
						if (excludedProviders != null && excludedProviders.Contains(directoryInfo.Name))
						{
							ULS.SendTraceTag(17319557U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Provider {0} was on the exclude providers list, skipping", new object[] { directoryInfo.Name });
						}
						else
						{
							this.ImportUsageData(child, directoryInfo);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(21320803U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Failed enumerating folder : {0} : {1}", new object[]
						{
							directoryInfo.Name,
							ex.ToString()
						});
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

		// Token: 0x0600857C RID: 34172 RVA: 0x003B76E4 File Offset: 0x003B58E4
		internal void ImportUsageData(SPUsageManager usageManager, DirectoryInfo usageLogDirInfo)
		{
			ThreadPriority priority = Thread.CurrentThread.Priority;
			if (priority != ThreadPriority.BelowNormal)
			{
				Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
			}
			try
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0}-????????-????-????????-????*.usage", new object[] { Environment.MachineName });
				this.ImportUsageData(usageManager, usageLogDirInfo, text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21320832U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Failed Importing Usage Data : {0}", new object[] { ex.ToString() });
			}
			finally
			{
				if (priority != ThreadPriority.BelowNormal)
				{
					Thread.CurrentThread.Priority = priority;
				}
			}
		}

		// Token: 0x0600857D RID: 34173 RVA: 0x003B7794 File Offset: 0x003B5994
		internal void ImportUsageData(SPUsageManager usageManager, DirectoryInfo usageLogDirInfo, string fileFilter)
		{
			SPUsageProvider usageProvider = this.GetUsageProvider(usageManager, usageLogDirInfo.Name);
			if (null == usageProvider)
			{
				return;
			}
			try
			{
				FileInfo[] files = usageLogDirInfo.GetFiles(fileFilter);
				if (files == null || files.Length == 0)
				{
					ULS.SendTraceTag(943010169U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "No usage log files to import where found with filter '{0}'.", new object[] { fileFilter });
					return;
				}
				if (this.m_ProcessedFiles != null)
				{
					this.m_ProcessedFiles.Clear();
				}
				List<FileInfo> list = new List<FileInfo>(files.Length);
				list.AddRange(files);
				list.Sort(new SPUsageLogImporter.UsageLogFileComparer());
				this.RetrieveCurrentFileProgress(usageLogDirInfo.FullName);
				if (this.m_CurrentFile != null)
				{
					int num = 0;
					int i = 0;
					while (i < list.Count)
					{
						int num2 = string.CompareOrdinal(list[i].Name, this.m_CurrentFile.Name);
						if (num2 < 0 || (num2 == 0 && this.m_CurrentFileProgress < 0))
						{
							this.m_ProcessedFiles.Add(files[i]);
							num++;
							i++;
						}
						else
						{
							if (num2 == 0)
							{
								this.m_SkipEntries = this.m_CurrentFileProgress;
								break;
							}
							this.m_CurrentFile = null;
							this.m_SkipEntries = 0;
							break;
						}
					}
					if (num > 0)
					{
						list.RemoveRange(0, num);
					}
				}
				this.ImportUsageLogFiles(usageProvider, usageLogDirInfo.FullName, list);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(877537U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Exception: {0}", new object[] { ex });
			}
			DateTime utcNow = DateTime.UtcNow;
			foreach (FileInfo fileInfo in this.m_ProcessedFiles)
			{
				try
				{
					if (fileInfo.CreationTimeUtc.AddDays(usageProvider.DaysToKeepUsageFiles).CompareTo(utcNow) < 0)
					{
						ULS.SendTraceTag(2458259U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleting usage log file '{0}' after data import.", new object[] { fileInfo.FullName });
						SPServer.DeleteFileOrDirectory(fileInfo);
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1630892662U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to delete usage log file '{0}' after data import. Exception: {1}", new object[]
					{
						fileInfo.FullName,
						ex2.ToString()
					});
				}
			}
			this.RemoveTemporaryImportProgressFiles(usageLogDirInfo);
		}

		// Token: 0x0600857E RID: 34174 RVA: 0x003B7A24 File Offset: 0x003B5C24
		private DirectoryInfo[] GetImportDirectoryInfoArray(string usageLogFilePath)
		{
			usageLogFilePath = Environment.ExpandEnvironmentVariables(usageLogFilePath);
			DirectoryInfo directoryInfo = new DirectoryInfo(usageLogFilePath);
			if (!directoryInfo.Exists)
			{
				ULS.SendTraceTag(943010407U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to import usage log files because SPUsageManager.UsageLogDir is invalid.");
				ULSEvent.eventWSSUsageError_ss.Send(string.Format(CultureInfo.InvariantCulture, "Unable to access directory {0} on server {1}. Ensure that this directory exists and that the account {2}\\{3} can access it.", new object[]
				{
					usageLogFilePath,
					Environment.MachineName,
					Environment.UserDomainName,
					Environment.UserName
				}));
				throw new DirectoryNotFoundException(SPResource.GetString("DirectoryNotFoundExceptionMessage", new object[] { usageLogFilePath }));
			}
			return directoryInfo.GetDirectories();
		}

		// Token: 0x0600857F RID: 34175 RVA: 0x003B7AC0 File Offset: 0x003B5CC0
		private SPUsageProvider GetUsageProvider(SPUsageManager usageManager, string providerTableName)
		{
			SPUsageProvider spusageProvider = null;
			bool flag = false;
			foreach (SPUsageDefinition spusageDefinition in usageManager.RegisteredUsageDefinitions)
			{
				spusageProvider = spusageDefinition as SPUsageProvider;
				try
				{
					if (spusageProvider.TableName != null && spusageProvider.TableName.Equals(providerTableName, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
					if (spusageProvider.Id.ToString().Equals(providerTableName, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
				catch (NotImplementedException)
				{
					ULS.SendTraceTag(857989U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "NotImplemented Table Name for Usage Provider ", new object[] { providerTableName });
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(857990U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Provider Table Name: {0} was not found.", new object[] { providerTableName });
				spusageProvider = null;
			}
			return spusageProvider;
		}

		// Token: 0x06008580 RID: 34176 RVA: 0x003B7BB0 File Offset: 0x003B5DB0
		private void ImportUsageLogFiles(SPUsageProvider usageProvider, string logDirName, List<FileInfo> usageLogFileList)
		{
			if (usageLogFileList == null)
			{
				ULS.SendTraceTag(2482966U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "usageLogFileList is null.");
				return;
			}
			if (usageLogFileList.Count == 0)
			{
				ULS.SendTraceTag(2482967U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Empty usageLogFileList.");
				return;
			}
			ULS.SendTraceTag(943010408U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Starting usage log files ({0}) import: {1}.", new object[] { usageLogFileList.Count, logDirName });
			if (this.m_SkipEntries > 0)
			{
				this.ImportUsageLogFile(usageProvider, this.m_CurrentFile);
				this.m_ProcessedFiles.Add(this.m_CurrentFile);
				this.m_CurrentFileProgress = -1;
				usageLogFileList.RemoveAt(0);
				this.m_SkipEntries = 0;
			}
			foreach (FileInfo fileInfo in usageLogFileList)
			{
				try
				{
					this.m_CurrentFile = fileInfo;
					this.m_CurrentFileProgress = 0;
					try
					{
						this.ImportUsageLogFile(usageProvider, fileInfo);
					}
					catch (BadImageFormatException)
					{
						ULS.SendTraceTag(1630876007U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Usage log file '{0}' is corrupted and will not be imported.", new object[] { fileInfo.FullName });
					}
					this.FlushUsageCache(logDirName);
					if (!this.m_UsageLoggingFailed)
					{
						this.m_ProcessedFiles.Add(fileInfo);
					}
					this.m_CurrentFileProgress = -1;
					this.m_UsageLoggingFailed = false;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943023672U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Monitorable, "Import of usage log file '{0}' failed. Importing will stop now and continue on next timer job execution. Exception: {1}", new object[] { fileInfo.FullName, ex });
					ULSEvent.eventWSSUsageWarning_ss.Send("The Usage Data Import timer job failed. You can rerun this job using the Timer Job Status page in the SharePoint Central Administration site.");
					break;
				}
			}
			this.FlushUsageCache(logDirName, true);
			ULS.SendTraceTag(1630876008U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Ended usage log file import.");
		}

		// Token: 0x06008581 RID: 34177 RVA: 0x003B7D8C File Offset: 0x003B5F8C
		private static bool UsageLogHasConsumers(SPUsageProvider usageProvider)
		{
			return (usageProvider.UsageDatabaseEnabled && usageProvider.DaysToKeepDetailedData > 0U) || (usageProvider.EnableReceivers && usageProvider.Receivers.Count > 0);
		}

		// Token: 0x06008582 RID: 34178 RVA: 0x003B7DBC File Offset: 0x003B5FBC
		private void ImportUsageLogFile(SPUsageProvider usageProvider, FileInfo logFileInfo)
		{
			if (logFileInfo.Length == 0L)
			{
				ULS.SendTraceTag(927645U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Empty usage file.");
				return;
			}
			if (logFileInfo.Length > 67109888L)
			{
				ULS.SendTraceTag(927646U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Too big usage file.");
				return;
			}
			if (SPUsageLogImporter.UsageLogHasConsumers(usageProvider))
			{
				int num = 0;
				int num2 = 0;
				using (StreamReader streamReader = logFileInfo.OpenText())
				{
					string text = streamReader.ReadLine();
					if (text != null)
					{
						num += Encoding.UTF8.GetPreamble().Length + Encoding.UTF8.GetByteCount(text) + this.CRLFLen;
						while ((text = streamReader.ReadLine()) != null)
						{
							if (this.m_SkipEntries > 0)
							{
								this.m_SkipEntries--;
								num += Encoding.UTF8.GetByteCount(text) + this.CRLFLen;
							}
							else
							{
								this.m_CurrentFileProgress++;
								object[] array = usageProvider.ParseLogFileEntry(text);
								if (array == null || array.Length == 0)
								{
									ULS.SendTraceTag(857992U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Columns didnt match the definition.", new object[] { logFileInfo.FullName });
									num += Encoding.UTF8.GetByteCount(text) + this.CRLFLen;
									if (num2++ > 10)
									{
										break;
									}
								}
								else
								{
									try
									{
										SPUsageEntry spusageEntry = usageProvider.ParseLogFileEntry(array);
										this.m_UsageEntryCache.Add(spusageEntry, usageProvider.Id);
										num += Encoding.UTF8.GetByteCount(text) + this.CRLFLen;
									}
									catch (NotImplementedException)
									{
										ULS.SendTraceTag(857993U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "ParseLogFileEntry(object[]) not supported, log {0} cannot be imported into UsageDB", new object[] { logFileInfo.FullName });
									}
									catch (Exception ex)
									{
										if (num2++ > 10)
										{
											break;
										}
										ULS.SendTraceTag(857994U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "ParseLogFileEntry(object[]) encountered unknown exception, log {0} cannot be imported into UsageDB, Exception: {1}", new object[] { logFileInfo.FullName, ex.Message });
									}
								}
							}
						}
					}
					else
					{
						ULS.SendTraceTag(857991U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Empty usage file.");
					}
				}
			}
		}

		// Token: 0x06008583 RID: 34179 RVA: 0x003B8020 File Offset: 0x003B6220
		private void FlushUsageCache(string logDirName)
		{
			this.FlushUsageCache(logDirName, false);
		}

		// Token: 0x06008584 RID: 34180 RVA: 0x003B802A File Offset: 0x003B622A
		private void FlushUsageCache(string logDirName, bool force)
		{
			if (!force && !this.m_UsageEntryCache.IsFull)
			{
				return;
			}
			this.PushEntriesToStorage();
			SPUsageLogImporter.StoreCurrentFileProgress(logDirName, this.m_CurrentFile, this.m_CurrentFileProgress);
			this.m_UsageEntryCache.Clear();
		}

		// Token: 0x06008585 RID: 34181 RVA: 0x003B8060 File Offset: 0x003B6260
		private static void StoreCurrentFileProgress(string logDirName, FileInfo currentFile, int currentFileProgress)
		{
			string text = Path.Combine(logDirName, "ImportProgress.ini");
			if (SPKillSwitch.IsActivated(SPUsageLogImporter.SPUsageLogImporterImprovedImportFileWriterKillSwitch, "08/03/2016", "SPUsageLogImporterImprovedImportFileWriterKillSwitch"))
			{
				FileInfo fileInfo = new FileInfo(text);
				if (fileInfo.Exists)
				{
					fileInfo.Delete();
				}
				using (StreamWriter streamWriter = fileInfo.CreateText())
				{
					streamWriter.WriteLine(currentFile.Name);
					streamWriter.WriteLine(currentFileProgress);
					return;
				}
			}
			int num = 3;
			for (int i = 0; i < num; i++)
			{
				try
				{
					string text2 = string.Format("temp_importprogress_{0}.ini", Guid.NewGuid().ToString());
					text2 = Path.Combine(logDirName, text2);
					FileInfo fileInfo2 = new FileInfo(text2);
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
					File.Replace(text2, text, null);
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20283418U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error Updating ImportProgress.ini for {0} : {1}", new object[] { text, ex.Message });
				}
			}
			ULS.SendTraceTag(20283419U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed Updating ImportProgress.ini for {0} after {1} attempts", new object[] { text, num });
		}

		// Token: 0x06008586 RID: 34182 RVA: 0x003B8204 File Offset: 0x003B6404
		private void RemoveTemporaryImportProgressFiles(DirectoryInfo usageDirectoryInfo)
		{
			try
			{
				foreach (FileInfo fileInfo in usageDirectoryInfo.GetFiles("temp_*.ini"))
				{
					try
					{
						SPServer.DeleteFileOrDirectory(fileInfo);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20283420U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed deleting temporary ImportProgress file : {0}", new object[] { ex.Message });
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(20283421U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed Enumerating Usage Directory to delete temporary ImportProgress files : {0}", new object[] { ex2.Message });
			}
		}

		// Token: 0x06008587 RID: 34183 RVA: 0x003B82B4 File Offset: 0x003B64B4
		private void RetrieveCurrentFileProgress(string logDirName)
		{
			this.m_CurrentFile = null;
			this.m_CurrentFileProgress = -1;
			FileInfo fileInfo = new FileInfo(Path.Combine(logDirName, "ImportProgress.ini"));
			if (!fileInfo.Exists)
			{
				return;
			}
			using (StreamReader streamReader = fileInfo.OpenText())
			{
				string text;
				if ((text = streamReader.ReadLine()) != null)
				{
					try
					{
						this.m_CurrentFile = new FileInfo(Path.Combine(logDirName, text));
					}
					catch (ArgumentException)
					{
						this.m_CurrentFile = null;
					}
				}
				if ((text = streamReader.ReadLine()) != null && !int.TryParse(text, out this.m_CurrentFileProgress))
				{
					this.m_CurrentFileProgress = -1;
				}
			}
		}

		// Token: 0x06008588 RID: 34184 RVA: 0x003B8360 File Offset: 0x003B6560
		private void PushEntriesToStorage()
		{
			ULS.SendTraceTag(943010414U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Flushing usage entry cache to storage (count={0}).", new object[] { this.m_UsageEntryCache.Count });
			if (this.m_UsageEntryCache.IsEmpty)
			{
				ULS.SendTraceTag(943010415U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Skipping usage cache flush to storage because cache is empty.");
				return;
			}
			if (this.EnabledUsageDefinitions.Count <= 0)
			{
				ULS.SendTraceTag(943010416U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Skipping usage cache flush to storage because there are no enabled usage definitions.");
				return;
			}
			foreach (Guid guid in this.m_UsageEntryCache.Keys)
			{
				SPUsageDefinition spusageDefinition = null;
				if (!this.EnabledUsageDefinitions.TryGetValue(guid, out spusageDefinition))
				{
					ULS.SendTraceTag(943010417U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Skipping usage cache flush for usage definition (ID={0}) because it's no longer registered in the farm.", new object[] { guid.ToString() });
				}
				else
				{
					List<SPUsageEntry> list = null;
					if (!this.m_UsageEntryCache.TryGetValue(guid, out list))
					{
						ULS.SendTraceTag(943010418U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "No usage entries found for usage definition '{0}'.", new object[] { spusageDefinition.TypeName });
					}
					else
					{
						ULS.SendTraceTag(943023673U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Calling ImportEntries method for usage definition '{0}' with '{1}' entries.", new object[] { spusageDefinition.TypeName, list.Count });
						if (SPUsageLogImporter.IsUsageImportEnabled() && spusageDefinition.UsageDatabaseEnabled && spusageDefinition.DaysToKeepDetailedData > 0U)
						{
							try
							{
								using (new SPLoggingLockTag(17319558U, SPUsageLogImporter.s_UsageWriteLock))
								{
									spusageDefinition.ImportEntries(list.GetEnumerator());
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(943023713U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Call to WSS ImportEntries method with '{0}' entries failed for usage definition '{1}'. Entries will now be redirected to ULS logs (level=Verbose). Error message: {2}", new object[] { list.Count, spusageDefinition.TypeName, ex.Message });
								this.DumpEntriesToULS(list.GetEnumerator());
								this.m_UsageLoggingFailed = true;
							}
						}
						foreach (SPUsageReceiverDefinition spusageReceiverDefinition in spusageDefinition.Receivers)
						{
							try
							{
								SPUsageLogImporter.CalloutReceiverCode(spusageReceiverDefinition, list.GetEnumerator());
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(1651139127U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Call to WSS ImportEntries method with '{0}' entries failed for usage definition '{1}'. Entries will now be redirected to ULS logs (level=Verbose). Error message: {2}", new object[] { list.Count, spusageDefinition.TypeName, ex2.Message });
							}
						}
						ULS.SendTraceTag(943010421U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Called ImportEntries method for usage definition '{0}'.", new object[] { spusageDefinition.TypeName });
					}
				}
			}
			ULS.SendTraceTag(943010422U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Flushed usage entries cache to storage.");
		}

		// Token: 0x06008589 RID: 34185 RVA: 0x003B86E0 File Offset: 0x003B68E0
		private void DumpEntriesToULS(IEnumerator<SPUsageEntry> entries)
		{
			if (entries == null)
			{
				return;
			}
			while (entries.MoveNext())
			{
				ULS.SendTraceTag(943010423U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Dumping usage entry '{0}'. Partition={1}, User={2}, Time={3}, XmlData={4}", new object[]
				{
					entries.Current.GetType().FullName,
					entries.Current.SiteSubscriptionId,
					entries.Current.User,
					entries.Current.Timestamp,
					SPUsageEntryFormatter.Serialize(entries.Current)
				});
			}
		}

		// Token: 0x0600858A RID: 34186 RVA: 0x003B876C File Offset: 0x003B696C
		private static bool IsUsageImportEnabled()
		{
			bool flag = false;
			SPUsageService local = SPUsageService.Local;
			if (local == null)
			{
				return false;
			}
			foreach (SPServiceApplication spserviceApplication in local.Applications)
			{
				SPUsageApplication spusageApplication = (SPUsageApplication)spserviceApplication;
				if (spusageApplication.LoggingEnabled)
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600858B RID: 34187 RVA: 0x003B87D8 File Offset: 0x003B69D8
		private static void CalloutReceiverCode(SPUsageReceiverDefinition receiverDefinition, IEnumerator<SPUsageEntry> usageEntries)
		{
			ULS.SendTraceTag(943207523U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Calling 'UsageImported' method of Usage Receiver '{0}' for Usage Definition '{1}'.", new object[]
			{
				receiverDefinition.TypeName,
				receiverDefinition.Parent.TypeName
			});
			try
			{
				SPUsageReceiverProperties spusageReceiverProperties = new SPUsageReceiverProperties((SPUsageDefinition)receiverDefinition.Parent, usageEntries);
				ULS.SendTraceTag(943207524U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Instantiating usage receiver...");
				SPUsageReceiver receiverObject = receiverDefinition.ReceiverObject;
				if (receiverObject != null)
				{
					ULS.SendTraceTag(943207531U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Instantiated usage receiver '{0}'.", new object[] { receiverObject.GetType() });
					SPUsageLogImporter.RunUsageReceiverDelegate runUsageReceiverDelegate = new SPUsageLogImporter.RunUsageReceiverDelegate(SPUsageLogImporter.RunUsageReceiverHandler);
					runUsageReceiverDelegate(receiverObject, spusageReceiverProperties);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943207532U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Call to 'UsageImported' method of Usage Receiver '{1}' for Usage Definition '{2}' failed with error: {2}", new object[]
				{
					receiverDefinition.TypeName,
					receiverDefinition.Parent.TypeName,
					ex.ToString()
				});
				throw;
			}
			ULS.SendTraceTag(943207533U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Called 'UsageImported' method of Usage Receiver '{0}' for Usage Definition '{1}'.", new object[]
			{
				receiverDefinition.TypeName,
				receiverDefinition.Parent.TypeName
			});
		}

		// Token: 0x0600858C RID: 34188 RVA: 0x003B8920 File Offset: 0x003B6B20
		private static void RunUsageReceiverHandler(SPUsageReceiver receiver, SPUsageReceiverProperties usageProperties)
		{
			ULS.SendTraceTag(943207534U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Executing receiver method...");
			receiver.UsageImported(usageProperties);
			ULS.SendTraceTag(943207535U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Executed receiver method.");
		}

		// Token: 0x04004ACF RID: 19151
		internal const string UsageLogFilePattern = "{0}-????????-????-????????-????*.usage";

		// Token: 0x04004AD0 RID: 19152
		private const string ImportProgressFile = "ImportProgress.ini";

		// Token: 0x04004AD1 RID: 19153
		private const string LastUsageLogFileKeyName = "LastUsageLogFile";

		// Token: 0x04004AD2 RID: 19154
		private const string LastUsageLogFileProgressKeyName = "LastUsageLogFileProgress";

		// Token: 0x04004AD3 RID: 19155
		private const int MAX_INVALID_LINES = 10;

		// Token: 0x04004AD4 RID: 19156
		private SPUsageEntryCache m_UsageEntryCache;

		// Token: 0x04004AD5 RID: 19157
		private List<FileInfo> m_ProcessedFiles;

		// Token: 0x04004AD6 RID: 19158
		private FileInfo m_CurrentFile;

		// Token: 0x04004AD7 RID: 19159
		private int m_CurrentFileProgress;

		// Token: 0x04004AD8 RID: 19160
		private int m_SkipEntries;

		// Token: 0x04004AD9 RID: 19161
		private Dictionary<Guid, SPUsageDefinition> m_EnabledUsageDefinitions;

		// Token: 0x04004ADA RID: 19162
		private bool m_UsageLoggingFailed;

		// Token: 0x04004ADB RID: 19163
		private int CRLFLen = Encoding.UTF8.GetByteCount("\r\n");

		// Token: 0x04004ADC RID: 19164
		internal static object s_UsageWriteLock = new object();

		// Token: 0x04004ADD RID: 19165
		private static Guid SPUsageLogImporterImprovedImportFileWriterKillSwitch = new Guid("3A2BECC0-E147-4388-9840-F614BB01F374");

		// Token: 0x02000C19 RID: 3097
		internal sealed class UsageLogFileComparer : IComparer<FileInfo>
		{
			// Token: 0x0600858E RID: 34190 RVA: 0x003B8970 File Offset: 0x003B6B70
			public int Compare(FileInfo x, FileInfo y)
			{
				return string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x02000C1A RID: 3098
		// (Invoke) Token: 0x06008591 RID: 34193
		internal delegate void RunUsageReceiverDelegate(SPUsageReceiver receiver, SPUsageReceiverProperties usageProperties);
	}
}
