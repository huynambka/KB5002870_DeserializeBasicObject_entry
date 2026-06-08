using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using Cil.Events.Internal.Activity;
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

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPUsageSiphonEventChecker
{
	private const string InProgressFileName = "CheckInProgress";

	private const string LastSuccessFileName = "LastSuccessTimestamp";

	private const string ConfigExtension = ".ini";

	private const string TimeStampFormat = "yyyyMMddHHmmssK";

	private const int MaxNumberOfProcessedFile = 60;

	private const int MaxRuntimeInMinutes = 10;

	private const int NumberOfRetries = 5;

	private const string EventSucceededFieldName = "Succeeded";

	private static string UsageFileFilter = string.Format(CultureInfo.InvariantCulture, "{0}-????????-????-????????-????*.usage", new object[1] { Environment.MachineName });

	private static string FullEventName = typeof(SPUnifiedAuditEntry).Name;

	private static string AckEventName = typeof(ActivitySiphonResponseLog).Name;

	private static string FullEventNameNonAudit = typeof(SPUnifiedAuditEntryNonAudit).Name;

	private static string AckEventNameNonAudit = typeof(ActivitySiphonResponseLogNonAudit).Name;

	private static TimeSpan Timer = TimeSpan.FromMilliseconds(3000.0);

	private static readonly SiphonEventCheck SucceededMetricEvent = new SiphonEventCheck(result: true);

	private static readonly SiphonEventCheck FailedMetricEvent = new SiphonEventCheck(result: false);

	private static readonly SiphonEventCheck SucceededNonAuditMetricEvent = new SiphonEventCheck(result: true, nonAudit: true);

	private static readonly SiphonEventCheck FailedNonAuditMetricEvent = new SiphonEventCheck(result: false, nonAudit: true);

	private static readonly Guid SiphonEventNonAuditKillSwitch = new Guid("c9991dbe-7a35-48d9-93cb-af84431c1900");

	private static readonly Guid SiphonEventGenerationKillSwitch = new Guid("38087b0b-4ecd-4871-a63a-cb6942ebe2dd");

	internal static void ProcessMissingEvents()
	{
		DateTime nowUtcTs = DateTime.Now.ToUniversalTime();
		ProcessMissingEvents(nowUtcTs, isNonAudit: false);
		if (!SPKillSwitch.IsActivated(SiphonEventNonAuditKillSwitch, "11/13/2017", "Siphon event for non-audit"))
		{
			ProcessMissingEvents(nowUtcTs, isNonAudit: true);
		}
	}

	internal static void ProcessMissingEvents(DateTime nowUtcTs, bool isNonAudit)
	{
		FileInfo inProgressFileInfo = null;
		DirectoryInfo fullDirInfo = null;
		DirectoryInfo ackDirInfo = null;
		SPUsageProvider fullUsageProvider = null;
		SPUsageProvider ackUsageProvider = null;
		if (PreCheck(nowUtcTs, isNonAudit, ref inProgressFileInfo, ref fullDirInfo, ref ackDirInfo, ref fullUsageProvider, ref ackUsageProvider))
		{
			ULS.SendTraceTag(25031125u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Started ProcessMissingEvents for {0} with isNonAudit {1}", nowUtcTs, isNonAudit);
			try
			{
				FindAndSendMissingEvents(nowUtcTs, fullDirInfo, ackDirInfo, fullUsageProvider, ackUsageProvider);
				SPLogger.LogEvent(isNonAudit ? SucceededNonAuditMetricEvent : SucceededMetricEvent, SPLogLevel.Information, "ProcessMissingEvents", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\Usage\\SPUsageSiphonEventChecker.cs", 189);
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25031126u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Failed in processing delta checking for {0} with isNonAudit {1} for exception {2}", nowUtcTs, isNonAudit, ex);
				SPLogger.LogEvent(isNonAudit ? FailedNonAuditMetricEvent : FailedMetricEvent, SPLogLevel.Information, "ProcessMissingEvents", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\Usage\\SPUsageSiphonEventChecker.cs", 194);
				return;
			}
			finally
			{
				CleanUp(inProgressFileInfo, ackDirInfo);
				ULS.SendTraceTag(25031127u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Finished ProcessMissingEvents for {0} with isNonAudit {1}", nowUtcTs, isNonAudit);
			}
		}
		SPLogger.LogEvent(isNonAudit ? FailedNonAuditMetricEvent : FailedMetricEvent, SPLogLevel.Information, "ProcessMissingEvents", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\Usage\\SPUsageSiphonEventChecker.cs", 204);
	}

	internal static bool PreCheck(DateTime nowUtcTs, bool isNonAudit, ref FileInfo inProgressFileInfo, ref DirectoryInfo fullDirInfo, ref DirectoryInfo ackDirInfo, ref SPUsageProvider fullUsageProvider, ref SPUsageProvider ackUsageProvider)
	{
		string text = (isNonAudit ? FullEventNameNonAudit : FullEventName);
		string text2 = (isNonAudit ? AckEventNameNonAudit : AckEventName);
		SPUsageManager child = SPFarm.Local.GetChild<SPUsageManager>();
		if (child == null || child.UsageLogDir == null)
		{
			ULS.SendTraceTag(25031128u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Could not find usage log path");
			return false;
		}
		string usageLogDir = child.UsageLogDir;
		string text3 = Path.Combine(usageLogDir, text);
		fullDirInfo = new DirectoryInfo(text3);
		string text4 = Path.Combine(usageLogDir, text2);
		ackDirInfo = new DirectoryInfo(text4);
		if (!fullDirInfo.Exists || !ackDirInfo.Exists)
		{
			ULS.SendTraceTag(25031129u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Could not find path {0} or {1}", text3, text4);
			return false;
		}
		SPUsageDefinitionCollection registeredUsageDefinitions = SPUsageManager.Local.RegisteredUsageDefinitions;
		if (registeredUsageDefinitions == null || registeredUsageDefinitions.Count == 0)
		{
			ULS.SendTraceTag(25031130u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Could not find usage definitions");
			return false;
		}
		foreach (SPUsageDefinition item in registeredUsageDefinitions)
		{
			if (text.Equals(item.Name))
			{
				fullUsageProvider = item as SPUsageProvider;
				if (ackUsageProvider != null)
				{
					break;
				}
			}
			else if (text2.Equals(item.Name))
			{
				ackUsageProvider = item as SPUsageProvider;
				if (fullUsageProvider != null)
				{
					break;
				}
			}
		}
		if (fullUsageProvider == null || ackUsageProvider == null)
		{
			ULS.SendTraceTag(25031131u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Could not find usage provider");
			return false;
		}
		string fileName = Path.Combine(text4, "CheckInProgress.ini");
		inProgressFileInfo = new FileInfo(fileName);
		if (inProgressFileInfo.Exists)
		{
			if (inProgressFileInfo.CreationTimeUtc.AddMinutes(10.0) > nowUtcTs)
			{
				ULS.SendTraceTag(25031132u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Skipping current run for last process still on-going");
				return false;
			}
			ULS.SendTraceTag(25031133u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] In progress file existed for more than {0} minutes, reset and run", 10);
			inProgressFileInfo.Delete();
		}
		using (inProgressFileInfo.Create())
		{
			inProgressFileInfo = new FileInfo(fileName);
		}
		return true;
	}

	internal static void FindAndSendMissingEvents(DateTime nowUtcTs, DirectoryInfo fullDirInfo, DirectoryInfo ackDirInfo, SPUsageProvider fullUsageProvider, SPUsageProvider ackUsageProvider)
	{
		string fileName = Path.Combine(ackDirInfo.FullName, "LastSuccessTimestamp.ini");
		FileInfo lastSuccessFileInfo = new FileInfo(fileName);
		DateTime lastSuccessUtcTs = GetLastSuccessUtcTs(lastSuccessFileInfo, nowUtcTs);
		DateTime endUtcTs = nowUtcTs.AddMinutes(-3.0);
		List<FileInfo> orderedFilesSinceTimestamp = GetOrderedFilesSinceTimestamp(fullDirInfo, lastSuccessUtcTs, endUtcTs, isAck: false);
		List<FileInfo> orderedFilesSinceTimestamp2 = GetOrderedFilesSinceTimestamp(ackDirInfo, lastSuccessUtcTs, endUtcTs, isAck: true);
		if (orderedFilesSinceTimestamp == null || orderedFilesSinceTimestamp.Count == 0)
		{
			ULS.SendTraceTag(25031134u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] No full events found for {0}", nowUtcTs);
			return;
		}
		int ackEventFilesIndex = -1;
		int num = 0;
		int num2 = 1;
		Dictionary<string, ActivityEvent> dictionary = new Dictionary<string, ActivityEvent>();
		for (int i = 0; i < orderedFilesSinceTimestamp.Count; i++)
		{
			if (num2 == 1)
			{
				dictionary.Clear();
			}
			FileInfo fileInfo = orderedFilesSinceTimestamp[i];
			ProcessEventsOnDictionary(fileInfo, fullUsageProvider, dictionary, isAck: false);
			DateTime utcTimeFromFileName = GetUtcTimeFromFileName(fileInfo.Name);
			if (utcTimeFromFileName == default(DateTime))
			{
				continue;
			}
			FileInfo fileInfo2 = ((i < orderedFilesSinceTimestamp.Count - 1) ? orderedFilesSinceTimestamp[i + 1] : null);
			if (fileInfo2 != null)
			{
				DateTime utcTimeFromFileName2 = GetUtcTimeFromFileName(fileInfo2.Name);
				if (utcTimeFromFileName2 != default(DateTime) && utcTimeFromFileName2 == utcTimeFromFileName)
				{
					num2++;
					continue;
				}
			}
			List<FileInfo> ackEventFiles = GetAckEventFiles(utcTimeFromFileName, orderedFilesSinceTimestamp2, ref ackEventFilesIndex);
			foreach (FileInfo item in ackEventFiles)
			{
				ProcessEventsOnDictionary(item, ackUsageProvider, dictionary, isAck: true);
			}
			bool flag = true;
			if (dictionary.Values.Count > 0)
			{
				ULS.SendTraceTag(25031135u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "[SiphonEventChecker] Found {0} missing events", dictionary.Values.Count);
				flag = LogMissingEvents(dictionary.Values);
			}
			if (!flag)
			{
				ULS.SendTraceTag(25031136u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Failed in processing missing events with {0} files processed", num);
				break;
			}
			StoreProgress(ackDirInfo.FullName, utcTimeFromFileName.AddSeconds(1.0));
			num += num2;
			num2 = 1;
			if (num >= 60 || nowUtcTs.AddMinutes(10.0) < DateTime.Now.ToUniversalTime())
			{
				ULS.SendTraceTag(25031137u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "[SiphonEventChecker] Done for current run with {0} files processed", num);
				break;
			}
		}
	}

	internal static List<FileInfo> GetOrderedFilesSinceTimestamp(DirectoryInfo dirInfo, DateTime startUtcTs, DateTime endUtcTs, bool isAck)
	{
		List<FileInfo> list = new List<FileInfo>();
		FileInfo[] files = dirInfo.GetFiles(UsageFileFilter);
		if (files == null || files.Length == 0)
		{
			return list;
		}
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			DateTime utcTimeFromFileName = GetUtcTimeFromFileName(fileInfo.Name);
			if (!(utcTimeFromFileName == default(DateTime)) && utcTimeFromFileName >= (isAck ? startUtcTs.AddMinutes(-1.0) : startUtcTs) && utcTimeFromFileName <= (isAck ? endUtcTs.AddMinutes(1.0) : endUtcTs))
			{
				list.Add(fileInfo);
			}
		}
		list.Sort(new SPUsageLogImporter.UsageLogFileComparer());
		return list;
	}

	internal static DateTime GetUtcTimeFromFileName(string fileName)
	{
		char[] separator = new char[1] { '-' };
		string[] array = fileName.Split(separator);
		if (array != null && array.Length >= 5)
		{
			try
			{
				return DateTime.ParseExact(array[array.Length - 4] + array[array.Length - 3] + 'Z', "yyyyMMddHHmmK", CultureInfo.InvariantCulture).ToUniversalTime();
			}
			catch
			{
			}
		}
		ULS.SendTraceTag(25031138u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "[SiphonEventChecker] Failed to get time from file name {0}, skipping.", fileName);
		return default(DateTime);
	}

	internal static List<FileInfo> GetAckEventFiles(DateTime fileUtcTs, List<FileInfo> ackEventFiles, ref int ackEventFilesIndex)
	{
		List<FileInfo> list = new List<FileInfo>();
		DateTime dateTime = fileUtcTs.AddMinutes(-1.0);
		DateTime dateTime2 = fileUtcTs.AddMinutes(1.0);
		for (int i = ackEventFilesIndex + 1; i < ackEventFiles.Count; i++)
		{
			DateTime utcTimeFromFileName = GetUtcTimeFromFileName(ackEventFiles[i].Name);
			if (utcTimeFromFileName == default(DateTime))
			{
				continue;
			}
			if (utcTimeFromFileName < dateTime)
			{
				ackEventFilesIndex = i;
				continue;
			}
			if (!(utcTimeFromFileName <= dateTime2))
			{
				break;
			}
			list.Add(ackEventFiles[i]);
		}
		return list;
	}

	internal static DateTime GetLastSuccessUtcTs(FileInfo lastSuccessFileInfo, DateTime nowUtcTs)
	{
		DateTime result = nowUtcTs.AddDays(-7.0);
		if (lastSuccessFileInfo.Exists)
		{
			for (int i = 0; i < 5; i++)
			{
				try
				{
					using StreamReader streamReader = lastSuccessFileInfo.OpenText();
					string text = streamReader.ReadLine();
					if (!string.IsNullOrWhiteSpace(text))
					{
						result = DateTime.ParseExact(text.Trim(), "yyyyMMddHHmmssK", CultureInfo.InvariantCulture).ToUniversalTime();
					}
				}
				catch (Exception ex)
				{
					Thread.Sleep(Timer);
					ULS.SendTraceTag(25031139u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Failed reading timestamp of last file successfully handled (default timestamp will be used) with retry {0} for exception: {1}", i, ex);
					continue;
				}
				break;
			}
		}
		ULS.SendTraceTag(25031168u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Last success timestamp is {0}", result.ToString());
		return result;
	}

	private static void ProcessEventsOnDictionary(FileInfo fileInfo, SPUsageProvider usageProvider, Dictionary<string, ActivityEvent> eventDictionary, bool isAck)
	{
		if (fileInfo.Length == 0 || fileInfo.Length > 67109888)
		{
			ULS.SendTraceTag(25031169u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Empty or too big usage file {0}", fileInfo.Name);
			return;
		}
		using StreamReader streamReader = fileInfo.OpenText();
		string text = streamReader.ReadLine();
		while ((text = streamReader.ReadLine()) != null)
		{
			object[] array = usageProvider.ParseLogFileEntry(text);
			if (array == null || array.Length == 0)
			{
				ULS.SendTraceTag(25031170u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Columns didn't match the definition in file {0}", fileInfo.Name);
				continue;
			}
			if (!(usageProvider.ParseLogFileEntry(array) is SPLogEventUsageEntry sPLogEventUsageEntry) || !sPLogEventUsageEntry.CustomProperties.ContainsKey("EventId") || !sPLogEventUsageEntry.CustomProperties.ContainsKey("EventTimestampUtc"))
			{
				ULS.SendTraceTag(25031171u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Missing eventId or EventTimestampUtc {0}", fileInfo.Name);
				continue;
			}
			Guid guid = (Guid)sPLogEventUsageEntry.CustomProperties["EventId"];
			DateTime dateTime = (DateTime)sPLogEventUsageEntry.CustomProperties["EventTimestampUtc"];
			string key = guid.ToString() + dateTime.ToString("yyyyMMddHHmmssK", CultureInfo.InvariantCulture);
			if (!isAck)
			{
				if (!eventDictionary.ContainsKey(key))
				{
					ActivityEvent val = ComposeMissingEvent(sPLogEventUsageEntry);
					if (val != null)
					{
						eventDictionary.Add(key, val);
					}
				}
			}
			else if (sPLogEventUsageEntry.CustomProperties.ContainsKey("Succeeded") && (bool)sPLogEventUsageEntry.CustomProperties["Succeeded"])
			{
				eventDictionary.Remove(key);
			}
		}
	}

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
				string fileName = Path.Combine(directoryPath, "LastSuccessTimestamp" + '_' + Guid.NewGuid().ToString() + ".ini");
				FileInfo fileInfo2 = new FileInfo(fileName);
				using (StreamWriter streamWriter = fileInfo2.CreateText())
				{
					streamWriter.WriteLine(fileUtcTs.ToString("yyyyMMddHHmmssK", CultureInfo.InvariantCulture));
				}
				fileInfo2.Replace(text, null);
				break;
			}
			catch (Exception ex)
			{
				Thread.Sleep(Timer);
				ULS.SendTraceTag(25031172u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Failed storing progress file with retry {0} for exception {1}", i, ex);
			}
		}
	}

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
				FileInfo[] files = ackDirInfo.GetFiles("LastSuccessTimestamp_*.ini");
				foreach (FileInfo fi in files)
				{
					SPServer.DeleteFileOrDirectory(fi);
				}
				break;
			}
			catch (Exception ex)
			{
				Thread.Sleep(Timer);
				ULS.SendTraceTag(25031173u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Failed cleaning up with retry {0} for exception {1}", i, ex);
			}
		}
	}

	private static bool LogMissingEvents(Dictionary<string, ActivityEvent>.ValueCollection missingActivityEvents)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuditLogToSiphon);
		if (flag && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuditLogToObjectStore) && LogMissingEventsToObjectStore(missingActivityEvents))
		{
			return true;
		}
		int numberOfSucceededEvents = 0;
		SiphonCallReturned val = null;
		CountdownEvent countdownEvent = new CountdownEvent(missingActivityEvents.Count + 1);
		try
		{
			foreach (ActivityEvent missingActivityEvent in missingActivityEvents)
			{
				if (flag)
				{
					if (val == null)
					{
						val = (SiphonCallReturned)delegate(bool result)
						{
							if (result)
							{
								Interlocked.Increment(ref numberOfSucceededEvents);
							}
							countdownEvent.Signal();
						};
					}
					((ActivityEvent)missingActivityEvent).OnSiphonCallReturned = val;
					SPLogger.LogEvent(missingActivityEvent, SPLogLevel.Information, "LogMissingEvents", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\Usage\\SPUsageSiphonEventChecker.cs", 797);
				}
				else
				{
					countdownEvent.Signal();
				}
			}
			countdownEvent.Signal();
			if (!countdownEvent.Wait(TimeSpan.FromMinutes(1.0)))
			{
				ULS.SendTraceTag(25031174u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Timed out on logging missing events");
			}
		}
		finally
		{
			if (countdownEvent != null)
			{
				((IDisposable)countdownEvent).Dispose();
			}
		}
		if (flag && numberOfSucceededEvents != missingActivityEvents.Count)
		{
			ULS.SendTraceTag(25031175u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "[SiphonEventChecker] Logging missing events with {0} out of {1} events succeeded", numberOfSucceededEvents, missingActivityEvents.Count);
			return false;
		}
		return true;
	}

	private static bool LogMissingEventsToObjectStore(Dictionary<string, ActivityEvent>.ValueCollection missingActivityEvents)
	{
		return false;
	}

	private static ActivityEvent ComposeMissingEvent(SPLogEventUsageEntry logEventUsageEntry)
	{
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
			ActivityEvent val;
			if (!SPKillSwitch.IsActivated(SiphonEventGenerationKillSwitch, "12/01/2017", "Siphon event generation"))
			{
				string text2 = (string)customProperties["EventProperties"];
				Dictionary<string, string> dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(text2);
				PiiDictionary piiDictionary = new PiiDictionary();
				foreach (KeyValuePair<string, string> item in dictionary)
				{
					string text3 = item.Key;
					if (text3.StartsWith("<") && text3.EndsWith(">"))
					{
						text3 = text3.Substring(1, text3.Length - 2);
					}
					piiDictionary.Add(text3, item.Value);
				}
				if (customProperties.ContainsKey("EventTimestampUtc"))
				{
					customProperties["EventTimestampUtc"] = DateTime.SpecifyKind((DateTime)customProperties["EventTimestampUtc"], DateTimeKind.Utc);
				}
				val = ActivityEventHelper.GenerateActivityEvent(auditRecord, customProperties, piiDictionary);
			}
			else
			{
				val = ActivityEventHelper.GenerateActivityEvent(auditRecord);
				((ActivityEvent)val).EventId = (Guid)customProperties["EventId"];
				((ActivityEvent)val).EventTimestampUtc = (DateTime)customProperties["EventTimestampUtc"];
				((ActivityEvent)val).EventActivityType = (string)customProperties["EventType"];
				((ActivityEvent)val).EventVersion = (string)customProperties["EventVersion"];
				((ActivityEvent)val).EventProperties = (string)customProperties["EventProperties"];
				((ActivityEvent)val).SequenceNumber = (long)customProperties["SequenceNumber"];
				((ActivityEvent)val).ProcessAuditingIdentity = (string)customProperties["ProcessAuditingIdentity"];
				((ActivityEvent)val).MachineName = logEventUsageEntry.MachineName;
			}
			((ActivityEvent)val).IsMissingEvent = true;
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25031176u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "[SiphonEventChecker] Exception in composing missing event: {0}", ex);
			return null;
		}
	}
}
