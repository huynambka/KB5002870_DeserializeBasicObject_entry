using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using Cil.Events.SharepointOnline.Activity;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Instrumentation.DataContract;
using Microsoft.SharePoint.Instrumentation.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C36 RID: 3126
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class SPUsageSiphonEventChecker
	{
		// Token: 0x06008633 RID: 34355 RVA: 0x003BB2B8 File Offset: 0x003B94B8
		internal static void ProcessMissingEvents()
		{
			DateTime dateTime = DateTime.Now.ToUniversalTime();
			SPUsageSiphonEventChecker.ProcessMissingEvents(dateTime, false);
			if (!SPKillSwitch.IsActivated(SPUsageSiphonEventChecker.SiphonEventNonAuditKillSwitch, "11/13/2017", "Siphon event for non-audit"))
			{
				SPUsageSiphonEventChecker.ProcessMissingEvents(dateTime, true);
			}
		}

		// Token: 0x06008634 RID: 34356 RVA: 0x003BB2F8 File Offset: 0x003B94F8
		internal static void ProcessMissingEvents(DateTime nowUtcTs, bool isNonAudit)
		{
			FileInfo fileInfo = null;
			DirectoryInfo directoryInfo = null;
			DirectoryInfo directoryInfo2 = null;
			SPUsageProvider spusageProvider = null;
			SPUsageProvider spusageProvider2 = null;
			if (SPUsageSiphonEventChecker.PreCheck(nowUtcTs, isNonAudit, ref fileInfo, ref directoryInfo, ref directoryInfo2, ref spusageProvider, ref spusageProvider2))
			{
				ULS.SendTraceTag(25031125U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Started ProcessMissingEvents for {0} with isNonAudit {1}", new object[] { nowUtcTs, isNonAudit });
				try
				{
					try
					{
						SPUsageSiphonEventChecker.FindAndSendMissingEvents(nowUtcTs, directoryInfo, directoryInfo2, spusageProvider, spusageProvider2);
						SPLogger.LogEvent(isNonAudit ? SPUsageSiphonEventChecker.SucceededNonAuditMetricEvent : SPUsageSiphonEventChecker.SucceededMetricEvent, SPLogLevel.Information, "ProcessMissingEvents", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\Usage\\SPUsageSiphonEventChecker.cs", 189);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(25031126U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Failed in processing delta checking for {0} with isNonAudit {1} for exception {2}", new object[] { nowUtcTs, isNonAudit, ex });
						SPLogger.LogEvent(isNonAudit ? SPUsageSiphonEventChecker.FailedNonAuditMetricEvent : SPUsageSiphonEventChecker.FailedMetricEvent, SPLogLevel.Information, "ProcessMissingEvents", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\Usage\\SPUsageSiphonEventChecker.cs", 194);
					}
					return;
				}
				finally
				{
					SPUsageSiphonEventChecker.CleanUp(fileInfo, directoryInfo2);
					ULS.SendTraceTag(25031127U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Finished ProcessMissingEvents for {0} with isNonAudit {1}", new object[] { nowUtcTs, isNonAudit });
				}
			}
			SPLogger.LogEvent(isNonAudit ? SPUsageSiphonEventChecker.FailedNonAuditMetricEvent : SPUsageSiphonEventChecker.FailedMetricEvent, SPLogLevel.Information, "ProcessMissingEvents", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\Usage\\SPUsageSiphonEventChecker.cs", 204);
		}

		// Token: 0x06008635 RID: 34357 RVA: 0x003BB46C File Offset: 0x003B966C
		internal static bool PreCheck(DateTime nowUtcTs, bool isNonAudit, ref FileInfo inProgressFileInfo, ref DirectoryInfo fullDirInfo, ref DirectoryInfo ackDirInfo, ref SPUsageProvider fullUsageProvider, ref SPUsageProvider ackUsageProvider)
		{
			string text = (isNonAudit ? SPUsageSiphonEventChecker.FullEventNameNonAudit : SPUsageSiphonEventChecker.FullEventName);
			string text2 = (isNonAudit ? SPUsageSiphonEventChecker.AckEventNameNonAudit : SPUsageSiphonEventChecker.AckEventName);
			SPUsageManager child = SPFarm.Local.GetChild<SPUsageManager>();
			if (child == null || child.UsageLogDir == null)
			{
				ULS.SendTraceTag(25031128U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Could not find usage log path");
				return false;
			}
			string usageLogDir = child.UsageLogDir;
			string text3 = Path.Combine(usageLogDir, text);
			fullDirInfo = new DirectoryInfo(text3);
			string text4 = Path.Combine(usageLogDir, text2);
			ackDirInfo = new DirectoryInfo(text4);
			if (!fullDirInfo.Exists || !ackDirInfo.Exists)
			{
				ULS.SendTraceTag(25031129U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Could not find path {0} or {1}", new object[] { text3, text4 });
				return false;
			}
			SPUsageDefinitionCollection registeredUsageDefinitions = SPUsageManager.Local.RegisteredUsageDefinitions;
			if (registeredUsageDefinitions == null || registeredUsageDefinitions.Count == 0)
			{
				ULS.SendTraceTag(25031130U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Could not find usage definitions");
				return false;
			}
			foreach (SPUsageDefinition spusageDefinition in registeredUsageDefinitions)
			{
				if (text.Equals(spusageDefinition.Name))
				{
					fullUsageProvider = spusageDefinition as SPUsageProvider;
					if (ackUsageProvider != null)
					{
						break;
					}
				}
				else if (text2.Equals(spusageDefinition.Name))
				{
					ackUsageProvider = spusageDefinition as SPUsageProvider;
					if (fullUsageProvider != null)
					{
						break;
					}
				}
			}
			if (fullUsageProvider == null || ackUsageProvider == null)
			{
				ULS.SendTraceTag(25031131U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Could not find usage provider");
				return false;
			}
			string text5 = Path.Combine(text4, "CheckInProgress.ini");
			inProgressFileInfo = new FileInfo(text5);
			if (inProgressFileInfo.Exists)
			{
				if (inProgressFileInfo.CreationTimeUtc.AddMinutes(10.0) > nowUtcTs)
				{
					ULS.SendTraceTag(25031132U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Skipping current run for last process still on-going");
					return false;
				}
				ULS.SendTraceTag(25031133U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] In progress file existed for more than {0} minutes, reset and run", new object[] { 10 });
				inProgressFileInfo.Delete();
			}
			using (inProgressFileInfo.Create())
			{
				inProgressFileInfo = new FileInfo(text5);
			}
			return true;
		}

		// Token: 0x06008636 RID: 34358 RVA: 0x003BB6D8 File Offset: 0x003B98D8
		internal static void FindAndSendMissingEvents(DateTime nowUtcTs, DirectoryInfo fullDirInfo, DirectoryInfo ackDirInfo, SPUsageProvider fullUsageProvider, SPUsageProvider ackUsageProvider)
		{
			string text = Path.Combine(ackDirInfo.FullName, "LastSuccessTimestamp.ini");
			FileInfo fileInfo = new FileInfo(text);
			DateTime lastSuccessUtcTs = SPUsageSiphonEventChecker.GetLastSuccessUtcTs(fileInfo, nowUtcTs);
			DateTime dateTime = nowUtcTs.AddMinutes(-3.0);
			List<FileInfo> orderedFilesSinceTimestamp = SPUsageSiphonEventChecker.GetOrderedFilesSinceTimestamp(fullDirInfo, lastSuccessUtcTs, dateTime, false);
			List<FileInfo> orderedFilesSinceTimestamp2 = SPUsageSiphonEventChecker.GetOrderedFilesSinceTimestamp(ackDirInfo, lastSuccessUtcTs, dateTime, true);
			if (orderedFilesSinceTimestamp == null || orderedFilesSinceTimestamp.Count == 0)
			{
				ULS.SendTraceTag(25031134U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] No full events found for {0}", new object[] { nowUtcTs });
				return;
			}
			int num = -1;
			int num2 = 0;
			int num3 = 1;
			Dictionary<string, ActivityEvent> dictionary = new Dictionary<string, ActivityEvent>();
			for (int i = 0; i < orderedFilesSinceTimestamp.Count; i++)
			{
				if (num3 == 1)
				{
					dictionary.Clear();
				}
				FileInfo fileInfo2 = orderedFilesSinceTimestamp[i];
				SPUsageSiphonEventChecker.ProcessEventsOnDictionary(fileInfo2, fullUsageProvider, dictionary, false);
				DateTime utcTimeFromFileName = SPUsageSiphonEventChecker.GetUtcTimeFromFileName(fileInfo2.Name);
				if (!(utcTimeFromFileName == default(DateTime)))
				{
					FileInfo fileInfo3 = ((i < orderedFilesSinceTimestamp.Count - 1) ? orderedFilesSinceTimestamp[i + 1] : null);
					if (fileInfo3 != null)
					{
						DateTime utcTimeFromFileName2 = SPUsageSiphonEventChecker.GetUtcTimeFromFileName(fileInfo3.Name);
						if (utcTimeFromFileName2 != default(DateTime) && utcTimeFromFileName2 == utcTimeFromFileName)
						{
							num3++;
							goto IL_027C;
						}
					}
					List<FileInfo> ackEventFiles = SPUsageSiphonEventChecker.GetAckEventFiles(utcTimeFromFileName, orderedFilesSinceTimestamp2, ref num);
					foreach (FileInfo fileInfo4 in ackEventFiles)
					{
						SPUsageSiphonEventChecker.ProcessEventsOnDictionary(fileInfo4, ackUsageProvider, dictionary, true);
					}
					bool flag = true;
					if (dictionary.Values.Count > 0)
					{
						ULS.SendTraceTag(25031135U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "[SiphonEventChecker] Found {0} missing events", new object[] { dictionary.Values.Count });
						flag = SPUsageSiphonEventChecker.LogMissingEvents(dictionary.Values);
					}
					if (!flag)
					{
						ULS.SendTraceTag(25031136U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Failed in processing missing events with {0} files processed", new object[] { num2 });
						return;
					}
					SPUsageSiphonEventChecker.StoreProgress(ackDirInfo.FullName, utcTimeFromFileName.AddSeconds(1.0));
					num2 += num3;
					num3 = 1;
					if (num2 >= 60 || nowUtcTs.AddMinutes(10.0) < DateTime.Now.ToUniversalTime())
					{
						ULS.SendTraceTag(25031137U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "[SiphonEventChecker] Done for current run with {0} files processed", new object[] { num2 });
						return;
					}
				}
				IL_027C:;
			}
		}

		// Token: 0x06008637 RID: 34359 RVA: 0x003BB988 File Offset: 0x003B9B88
		internal static List<FileInfo> GetOrderedFilesSinceTimestamp(DirectoryInfo dirInfo, DateTime startUtcTs, DateTime endUtcTs, bool isAck)
		{
			List<FileInfo> list = new List<FileInfo>();
			FileInfo[] files = dirInfo.GetFiles(SPUsageSiphonEventChecker.UsageFileFilter);
			if (files == null || files.Length == 0)
			{
				return list;
			}
			foreach (FileInfo fileInfo in files)
			{
				DateTime utcTimeFromFileName = SPUsageSiphonEventChecker.GetUtcTimeFromFileName(fileInfo.Name);
				if (!(utcTimeFromFileName == default(DateTime)) && utcTimeFromFileName >= (isAck ? startUtcTs.AddMinutes(-1.0) : startUtcTs) && utcTimeFromFileName <= (isAck ? endUtcTs.AddMinutes(1.0) : endUtcTs))
				{
					list.Add(fileInfo);
				}
			}
			list.Sort(new SPUsageLogImporter.UsageLogFileComparer());
			return list;
		}

		// Token: 0x06008638 RID: 34360 RVA: 0x003BBA3C File Offset: 0x003B9C3C
		internal static DateTime GetUtcTimeFromFileName(string fileName)
		{
			char[] array = new char[] { '-' };
			string[] array2 = fileName.Split(array);
			if (array2 != null && array2.Length >= 5)
			{
				try
				{
					return DateTime.ParseExact(array2[array2.Length - 4] + array2[array2.Length - 3] + 'Z', "yyyyMMddHHmmK", CultureInfo.InvariantCulture).ToUniversalTime();
				}
				catch
				{
				}
			}
			ULS.SendTraceTag(25031138U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "[SiphonEventChecker] Failed to get time from file name {0}, skipping.", new object[] { fileName });
			return default(DateTime);
		}

		// Token: 0x06008639 RID: 34361 RVA: 0x003BBAE4 File Offset: 0x003B9CE4
		internal static List<FileInfo> GetAckEventFiles(DateTime fileUtcTs, List<FileInfo> ackEventFiles, ref int ackEventFilesIndex)
		{
			List<FileInfo> list = new List<FileInfo>();
			DateTime dateTime = fileUtcTs.AddMinutes(-1.0);
			DateTime dateTime2 = fileUtcTs.AddMinutes(1.0);
			for (int i = ackEventFilesIndex + 1; i < ackEventFiles.Count; i++)
			{
				DateTime utcTimeFromFileName = SPUsageSiphonEventChecker.GetUtcTimeFromFileName(ackEventFiles[i].Name);
				if (!(utcTimeFromFileName == default(DateTime)))
				{
					if (utcTimeFromFileName < dateTime)
					{
						ackEventFilesIndex = i;
					}
					else
					{
						if (!(utcTimeFromFileName <= dateTime2))
						{
							break;
						}
						list.Add(ackEventFiles[i]);
					}
				}
			}
			return list;
		}

		// Token: 0x0600863A RID: 34362 RVA: 0x003BBB7C File Offset: 0x003B9D7C
		internal static DateTime GetLastSuccessUtcTs(FileInfo lastSuccessFileInfo, DateTime nowUtcTs)
		{
			DateTime dateTime = nowUtcTs.AddDays(-7.0);
			if (lastSuccessFileInfo.Exists)
			{
				for (int i = 0; i < 5; i++)
				{
					try
					{
						using (StreamReader streamReader = lastSuccessFileInfo.OpenText())
						{
							string text = streamReader.ReadLine();
							if (!string.IsNullOrWhiteSpace(text))
							{
								dateTime = DateTime.ParseExact(text.Trim(), "yyyyMMddHHmmssK", CultureInfo.InvariantCulture).ToUniversalTime();
							}
						}
						break;
					}
					catch (Exception ex)
					{
						Thread.Sleep(SPUsageSiphonEventChecker.Timer);
						ULS.SendTraceTag(25031139U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Failed reading timestamp of last file successfully handled (default timestamp will be used) with retry {0} for exception: {1}", new object[] { i, ex });
					}
				}
			}
			ULS.SendTraceTag(25031168U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Last success timestamp is {0}", new object[] { dateTime.ToString() });
			return dateTime;
		}

		// Token: 0x0600863B RID: 34363 RVA: 0x003BBC88 File Offset: 0x003B9E88
		private static void ProcessEventsOnDictionary(FileInfo fileInfo, SPUsageProvider usageProvider, Dictionary<string, ActivityEvent> eventDictionary, bool isAck)
		{
			if (fileInfo.Length == 0L || fileInfo.Length > 67109888L)
			{
				ULS.SendTraceTag(25031169U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Empty or too big usage file {0}", new object[] { fileInfo.Name });
				return;
			}
			using (StreamReader streamReader = fileInfo.OpenText())
			{
				string text = streamReader.ReadLine();
				while ((text = streamReader.ReadLine()) != null)
				{
					object[] array = usageProvider.ParseLogFileEntry(text);
					if (array == null || array.Length == 0)
					{
						ULS.SendTraceTag(25031170U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Columns didn't match the definition in file {0}", new object[] { fileInfo.Name });
					}
					else
					{
						SPLogEventUsageEntry splogEventUsageEntry = usageProvider.ParseLogFileEntry(array) as SPLogEventUsageEntry;
						if (splogEventUsageEntry == null || !splogEventUsageEntry.CustomProperties.ContainsKey("EventId") || !splogEventUsageEntry.CustomProperties.ContainsKey("EventTimestampUtc"))
						{
							ULS.SendTraceTag(25031171U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Missing eventId or EventTimestampUtc {0}", new object[] { fileInfo.Name });
						}
						else
						{
							Guid guid = (Guid)splogEventUsageEntry.CustomProperties["EventId"];
							DateTime dateTime = (DateTime)splogEventUsageEntry.CustomProperties["EventTimestampUtc"];
							string text2 = guid.ToString() + dateTime.ToString("yyyyMMddHHmmssK", CultureInfo.InvariantCulture);
							if (!isAck)
							{
								if (!eventDictionary.ContainsKey(text2))
								{
									ActivityEvent activityEvent = SPUsageSiphonEventChecker.ComposeMissingEvent(splogEventUsageEntry);
									if (activityEvent != null)
									{
										eventDictionary.Add(text2, activityEvent);
									}
								}
							}
							else if (splogEventUsageEntry.CustomProperties.ContainsKey("Succeeded") && (bool)splogEventUsageEntry.CustomProperties["Succeeded"])
							{
								eventDictionary.Remove(text2);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600863C RID: 34364 RVA: 0x003BBE6C File Offset: 0x003BA06C
		private static void StoreProgress(string directoryPath, DateTime fileUtcTs)
		{
			string text = Path.Combine(directoryPath, "LastSuccessTimestamp.ini");
			for (int i = 0; i < 5; i++)
			{
				try
				{
					FileInfo fileInfo = new FileInfo(text);
					if (!fileInfo.Exists)
					{
						using (fileInfo.Create())
						{
						}
					}
					string text2 = Path.Combine(directoryPath, string.Concat(new object[]
					{
						"LastSuccessTimestamp",
						'_',
						Guid.NewGuid().ToString(),
						".ini"
					}));
					FileInfo fileInfo2 = new FileInfo(text2);
					using (StreamWriter streamWriter = fileInfo2.CreateText())
					{
						streamWriter.WriteLine(fileUtcTs.ToString("yyyyMMddHHmmssK", CultureInfo.InvariantCulture));
					}
					fileInfo2.Replace(text, null);
					break;
				}
				catch (Exception ex)
				{
					Thread.Sleep(SPUsageSiphonEventChecker.Timer);
					ULS.SendTraceTag(25031172U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Failed storing progress file with retry {0} for exception {1}", new object[] { i, ex });
				}
			}
		}

		// Token: 0x0600863D RID: 34365 RVA: 0x003BBFB0 File Offset: 0x003BA1B0
		private static void CleanUp(FileInfo inProgressFileInfo, DirectoryInfo ackDirInfo)
		{
			for (int i = 0; i < 5; i++)
			{
				try
				{
					if (inProgressFileInfo.Exists)
					{
						FileInfo fileInfo = new FileInfo(inProgressFileInfo.FullName);
						if (fileInfo.Exists && inProgressFileInfo.CreationTimeUtc == fileInfo.CreationTimeUtc)
						{
							fileInfo.Delete();
						}
					}
					foreach (FileInfo fileInfo2 in ackDirInfo.GetFiles("LastSuccessTimestamp_*.ini"))
					{
						SPServer.DeleteFileOrDirectory(fileInfo2);
					}
					break;
				}
				catch (Exception ex)
				{
					Thread.Sleep(SPUsageSiphonEventChecker.Timer);
					ULS.SendTraceTag(25031173U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Failed cleaning up with retry {0} for exception {1}", new object[] { i, ex });
				}
			}
		}

		// Token: 0x0600863E RID: 34366 RVA: 0x003BC0B4 File Offset: 0x003BA2B4
		private static bool LogMissingEvents(Dictionary<string, ActivityEvent>.ValueCollection missingActivityEvents)
		{
			SPUsageSiphonEventChecker.<>c__DisplayClass1 CS$<>8__locals1 = new SPUsageSiphonEventChecker.<>c__DisplayClass1();
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuditLogToSiphon);
			if (flag && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuditLogToObjectStore) && SPUsageSiphonEventChecker.LogMissingEventsToObjectStore(missingActivityEvents))
			{
				return true;
			}
			CS$<>8__locals1.numberOfSucceededEvents = 0;
			using (CountdownEvent countdownEvent = new CountdownEvent(missingActivityEvents.Count + 1))
			{
				foreach (ActivityEvent activityEvent in missingActivityEvents)
				{
					if (flag)
					{
						activityEvent.OnSiphonCallReturned = delegate(bool result)
						{
							if (result)
							{
								Interlocked.Increment(ref CS$<>8__locals1.numberOfSucceededEvents);
							}
							countdownEvent.Signal();
						};
						SPLogger.LogEvent(activityEvent, SPLogLevel.Information, "LogMissingEvents", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\Usage\\SPUsageSiphonEventChecker.cs", 797);
					}
					else
					{
						countdownEvent.Signal();
					}
				}
				countdownEvent.Signal();
				if (!countdownEvent.Wait(TimeSpan.FromMinutes(1.0)))
				{
					ULS.SendTraceTag(25031174U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Timed out on logging missing events");
				}
			}
			if (flag && CS$<>8__locals1.numberOfSucceededEvents != missingActivityEvents.Count)
			{
				ULS.SendTraceTag(25031175U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Logging missing events with {0} out of {1} events succeeded", new object[] { CS$<>8__locals1.numberOfSucceededEvents, missingActivityEvents.Count });
				return false;
			}
			return true;
		}

		// Token: 0x0600863F RID: 34367 RVA: 0x003BC250 File Offset: 0x003BA450
		private static bool LogMissingEventsToObjectStore(Dictionary<string, ActivityEvent>.ValueCollection missingActivityEvents)
		{
			return false;
		}

		// Token: 0x06008640 RID: 34368 RVA: 0x003BC254 File Offset: 0x003BA454
		private static ActivityEvent ComposeMissingEvent(SPLogEventUsageEntry logEventUsageEntry)
		{
			ActivityEvent activityEvent2;
			try
			{
				Dictionary<string, object> customProperties = logEventUsageEntry.CustomProperties;
				string text = (string)customProperties["SerializedData"];
				Microsoft.Office.Audit.Schema.SLAPI.AuditRecord auditRecord = JsonConvert.DeserializeObject<Microsoft.Office.Audit.Schema.SLAPI.AuditRecord>(text);
				if (auditRecord != null)
				{
					if (auditRecord.RecordType == AuditLogRecordType.SharePointFileOperation)
					{
						auditRecord = JsonConvert.DeserializeObject<SharePointFileOperationAuditRecord>(text);
					}
					else if (auditRecord.RecordType == AuditLogRecordType.SharePointSharingOperation)
					{
						auditRecord = JsonConvert.DeserializeObject<SharePointSharingOperationAuditRecord>(text);
					}
				}
				ActivityEvent activityEvent;
				if (!SPKillSwitch.IsActivated(SPUsageSiphonEventChecker.SiphonEventGenerationKillSwitch, "12/01/2017", "Siphon event generation"))
				{
					string text2 = (string)customProperties["EventProperties"];
					Dictionary<string, string> dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(text2);
					PiiDictionary piiDictionary = new PiiDictionary();
					foreach (KeyValuePair<string, string> keyValuePair in dictionary)
					{
						string text3 = keyValuePair.Key;
						if (text3.StartsWith("<") && text3.EndsWith(">"))
						{
							text3 = text3.Substring(1, text3.Length - 2);
						}
						piiDictionary.Add(text3, keyValuePair.Value);
					}
					if (customProperties.ContainsKey("EventTimestampUtc"))
					{
						customProperties["EventTimestampUtc"] = DateTime.SpecifyKind((DateTime)customProperties["EventTimestampUtc"], DateTimeKind.Utc);
					}
					activityEvent = ActivityEventHelper.GenerateActivityEvent(auditRecord, customProperties, piiDictionary);
				}
				else
				{
					activityEvent = ActivityEventHelper.GenerateActivityEvent(auditRecord, null, null);
					activityEvent.EventId = (Guid)customProperties["EventId"];
					activityEvent.EventTimestampUtc = (DateTime)customProperties["EventTimestampUtc"];
					activityEvent.EventActivityType = (string)customProperties["EventType"];
					activityEvent.EventVersion = (string)customProperties["EventVersion"];
					activityEvent.EventProperties = (string)customProperties["EventProperties"];
					activityEvent.SequenceNumber = (long)customProperties["SequenceNumber"];
					activityEvent.ProcessAuditingIdentity = (string)customProperties["ProcessAuditingIdentity"];
					activityEvent.MachineName = logEventUsageEntry.MachineName;
				}
				activityEvent.IsMissingEvent = true;
				activityEvent2 = activityEvent;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25031176U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Exception in composing missing event: {0}", new object[] { ex });
				activityEvent2 = null;
			}
			return activityEvent2;
		}

		// Token: 0x04004B87 RID: 19335
		private const string InProgressFileName = "CheckInProgress";

		// Token: 0x04004B88 RID: 19336
		private const string LastSuccessFileName = "LastSuccessTimestamp";

		// Token: 0x04004B89 RID: 19337
		private const string ConfigExtension = ".ini";

		// Token: 0x04004B8A RID: 19338
		private const string TimeStampFormat = "yyyyMMddHHmmssK";

		// Token: 0x04004B8B RID: 19339
		private const int MaxNumberOfProcessedFile = 60;

		// Token: 0x04004B8C RID: 19340
		private const int MaxRuntimeInMinutes = 10;

		// Token: 0x04004B8D RID: 19341
		private const int NumberOfRetries = 5;

		// Token: 0x04004B8E RID: 19342
		private const string EventSucceededFieldName = "Succeeded";

		// Token: 0x04004B8F RID: 19343
		private static string UsageFileFilter = string.Format(CultureInfo.InvariantCulture, "{0}-????????-????-????????-????*.usage", new object[] { Environment.MachineName });

		// Token: 0x04004B90 RID: 19344
		private static string FullEventName = typeof(SPUnifiedAuditEntry).Name;

		// Token: 0x04004B91 RID: 19345
		private static string AckEventName = typeof(ActivitySiphonResponseLog).Name;

		// Token: 0x04004B92 RID: 19346
		private static string FullEventNameNonAudit = typeof(SPUnifiedAuditEntryNonAudit).Name;

		// Token: 0x04004B93 RID: 19347
		private static string AckEventNameNonAudit = typeof(ActivitySiphonResponseLogNonAudit).Name;

		// Token: 0x04004B94 RID: 19348
		private static TimeSpan Timer = TimeSpan.FromMilliseconds(3000.0);

		// Token: 0x04004B95 RID: 19349
		private static readonly SiphonEventCheck SucceededMetricEvent = new SiphonEventCheck(true, false, 1);

		// Token: 0x04004B96 RID: 19350
		private static readonly SiphonEventCheck FailedMetricEvent = new SiphonEventCheck(false, false, 1);

		// Token: 0x04004B97 RID: 19351
		private static readonly SiphonEventCheck SucceededNonAuditMetricEvent = new SiphonEventCheck(true, true, 1);

		// Token: 0x04004B98 RID: 19352
		private static readonly SiphonEventCheck FailedNonAuditMetricEvent = new SiphonEventCheck(false, true, 1);

		// Token: 0x04004B99 RID: 19353
		private static readonly Guid SiphonEventNonAuditKillSwitch = new Guid("c9991dbe-7a35-48d9-93cb-af84431c1900");

		// Token: 0x04004B9A RID: 19354
		private static readonly Guid SiphonEventGenerationKillSwitch = new Guid("38087b0b-4ecd-4871-a63a-cb6942ebe2dd");
	}
}
