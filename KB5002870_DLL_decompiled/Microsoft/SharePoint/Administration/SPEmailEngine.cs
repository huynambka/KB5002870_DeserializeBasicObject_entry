using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPEmailEngine
{
	private enum EmailLogType
	{
		Warning,
		WarningFile,
		Critical,
		CriticalDir,
		CriticalDirNotConfigured
	}

	private class EmailCounters
	{
		public Dictionary<string, int> m_counters = new Dictionary<string, int>();

		public void Increment(string whose)
		{
			if (m_counters.ContainsKey(whose))
			{
				m_counters[whose]++;
			}
			else
			{
				m_counters[whose] = 1;
			}
		}
	}

	private class EmailStatistics
	{
		public int goodMessages;

		public int partialMessages;

		public int badMessages;

		public EmailCounters handlerCounters = new EmailCounters();

		public EmailCounters topSenders = new EmailCounters();

		public EmailCounters topRecipients = new EmailCounters();

		public StringCollection successIds = new StringCollection();

		public StringCollection failureIds = new StringCollection();
	}

	private class FileData
	{
		public FileInfo fileInfo;

		public bool deliveredAtLeastOnce;

		public bool failedAtLeastOnce;

		private string m_sender;

		private string m_messageId;

		private StringCollection m_recipients;

		private EmailStatistics m_stats;

		private bool m_fileHasBeenDeleted;

		private bool m_statsHaveBeenUpdated;

		private FileStream m_fs;

		public string Sender => m_sender;

		public StringCollection Recipients => m_recipients;

		public string MessageId
		{
			set
			{
				m_messageId = value;
			}
		}

		public bool PreserveFileForRetry { get; set; }

		private bool ShouldDeleteFile
		{
			get
			{
				if (!PreserveFileForRetry)
				{
					return true;
				}
				int retryDeliveryInterval = SPFarm.Local.Services.GetValue<SPIncomingEmailService>(SPConstants.DefaultLocalObjectName).RetryDeliveryInterval;
				TimeSpan timeSpan = DateTime.UtcNow - fileInfo.CreationTimeUtc;
				TimeSpan timeSpan2 = new TimeSpan(retryDeliveryInterval, 0, 0);
				return timeSpan >= timeSpan2;
			}
		}

		public static FileData Create(FileInfo f, EmailStatistics stats)
		{
			FileData fileData = new FileData(f, stats);
			try
			{
				if (!fileData.Initialize())
				{
					return null;
				}
			}
			catch (Exception ex)
			{
				LogEmailError(ex.Message, EmailLogType.Critical, f.FullName);
				SQM.DpIncrementOne(SQMDP.DATAID_EMAILERRORS);
				return null;
			}
			finally
			{
				fileData.CloseStream();
			}
			return fileData;
		}

		private FileData()
		{
		}

		private FileData(FileInfo f, EmailStatistics stats)
		{
			fileInfo = f;
			m_stats = stats;
			m_recipients = new StringCollection();
			PreserveFileForRetry = true;
		}

		private bool Initialize()
		{
			using (FileStream stream = fileInfo.OpenRead())
			{
				using StreamReader streamReader = new StreamReader(stream);
				string text = null;
				while ((text = streamReader.ReadLine()) != null)
				{
					string text2 = text.ToLowerInvariant();
					if (text2.StartsWith("x-sender: "))
					{
						m_sender = text.Substring("x-sender: ".Length);
						if (m_sender != "<>")
						{
							m_sender = TrimAngleBrackets(m_sender);
						}
						continue;
					}
					if (!text2.StartsWith("x-receiver: "))
					{
						break;
					}
					string address = text.Substring("x-receiver: ".Length);
					address = TrimAngleBrackets(address);
					address = address.Substring(0, address.IndexOf("@"));
					if (address.Length > 0)
					{
						m_recipients.Add(address);
					}
				}
				if (m_recipients.Count == 0 || m_sender == null || m_sender.Length == 0)
				{
					LogEmailError("Bad senders or recipients.", EmailLogType.Critical, fileInfo.FullName);
					SQM.DpIncrementOne(SQMDP.DATAID_EMAILERRORS);
					return false;
				}
				m_stats.topSenders.Increment(m_sender.ToLower(CultureInfo.InvariantCulture));
			}
			return true;
		}

		public void FinishedWithRecipient(string recipient)
		{
			CloseStream();
			m_recipients.Remove(recipient);
			if (m_recipients.Count == 0)
			{
				DeleteFileAndUpdateStats();
			}
		}

		public void DeleteFileAndUpdateStats()
		{
			if (!m_statsHaveBeenUpdated)
			{
				m_statsHaveBeenUpdated = true;
				if (!deliveredAtLeastOnce)
				{
					m_stats.badMessages++;
					m_stats.failureIds.Add(m_messageId);
				}
				else if (failedAtLeastOnce)
				{
					m_stats.partialMessages++;
					m_stats.failureIds.Add(m_messageId);
				}
				else
				{
					m_stats.goodMessages++;
					m_stats.successIds.Add(m_messageId);
				}
			}
			CloseStream();
			if (!m_fileHasBeenDeleted && ShouldDeleteFile)
			{
				DeleteFile(fileInfo);
				m_fileHasBeenDeleted = true;
			}
		}

		public void HangOnToFileStream(FileStream fs)
		{
			CloseStream();
			m_fs = fs;
		}

		public void CloseStream()
		{
			if (m_fs != null)
			{
				try
				{
					m_fs.Close();
				}
				catch (Exception e)
				{
					LogEmailException(e, EmailLogType.Critical, null);
				}
				m_fs = null;
			}
		}
	}

	private class EmailListRecord
	{
		private class FileList
		{
			public string alias;

			public List<FileData> Files;

			public FileList(string recipient)
			{
				alias = recipient;
				Files = new List<FileData>();
			}

			internal void Release()
			{
				Files = null;
			}

			internal void Fail(bool allowRetry)
			{
				foreach (FileData file in Files)
				{
					if (!allowRetry)
					{
						file.PreserveFileForRetry = false;
					}
					file.failedAtLeastOnce = true;
					file.FinishedWithRecipient(alias);
				}
				Release();
			}

			public static bool IsNullOrEmpty(FileList fileList)
			{
				if (fileList != null && fileList.Files != null)
				{
					return fileList.Files.Count == 0;
				}
				return true;
			}
		}

		private Dictionary<Guid, FileList> filesByList = new Dictionary<Guid, FileList>();

		public void Add(EmailAliasRecord aliasRecord, FileData file)
		{
			Guid listId = aliasRecord.listId;
			if (filesByList.TryGetValue(listId, out var value))
			{
				if (value == null)
				{
					value = new FileList(aliasRecord.alias);
					filesByList[listId] = value;
				}
			}
			else
			{
				value = new FileList(aliasRecord.alias);
				filesByList.Add(listId, value);
			}
			value.Files.Add(file);
		}

		public static bool IsNullOrEmpty(EmailListRecord record)
		{
			if (record != null && record.filesByList != null)
			{
				return record.filesByList.Count == 0;
			}
			return true;
		}

		internal void Release()
		{
			filesByList = null;
		}

		internal void Fail(bool allowRetry)
		{
			foreach (KeyValuePair<Guid, FileList> filesBy in filesByList)
			{
				filesBy.Value?.Fail(allowRetry);
			}
			Release();
		}

		internal void HandleEmailFilesForWeb(SPWeb web, SPEmailMap map, EmailStatistics stats)
		{
			foreach (KeyValuePair<Guid, FileList> filesBy in filesByList)
			{
				Guid key = filesBy.Key;
				FileList value = filesBy.Value;
				if (FileList.IsNullOrEmpty(value))
				{
					continue;
				}
				SPList sPList = null;
				bool allowRetry = false;
				try
				{
					sPList = web.Lists[key];
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode == -2130575322)
					{
						ULS.SendTraceTag(7120534u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.High, "Could not locate list with ID {0}. Purging the alias {1}.", key, value.alias);
						map.DeleteAliasForList(web.Site.ID, web.ID, key);
					}
					else
					{
						ULS.SendTraceTag(7120535u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.High, "Failed to locate list with ID {0} while processing emails for alias {1}. Exception: {2}", key, value.alias, ex.ToString());
						allowRetry = true;
					}
				}
				if (sPList == null)
				{
					value.Fail(allowRetry);
					continue;
				}
				string alias = value.alias;
				List<FileData> files = value.Files;
				if (string.Compare(sPList.EmailAlias, alias, StringComparison.InvariantCultureIgnoreCase) != 0)
				{
					value.Fail(allowRetry: false);
					sPList.EmailAlias = null;
					sPList.Update();
					continue;
				}
				List<FileData> list = new List<FileData>();
				SPEmailHandler handler = SPEmailHandler.GetHandler(sPList);
				foreach (FileData item in files)
				{
					FileStream fileStream = null;
					try
					{
						fileStream = HandleEmailFile(item, alias, handler, map, stats);
					}
					catch (Exception e)
					{
						LogEmailException(e, EmailLogType.Critical, item.fileInfo.FullName);
					}
					finally
					{
						if (fileStream == null)
						{
							item.FinishedWithRecipient(alias);
						}
						else
						{
							item.HangOnToFileStream(fileStream);
							list.Add(item);
						}
					}
				}
				try
				{
					handler.FinishBatch();
				}
				catch (Exception e2)
				{
					LogEmailException(e2, EmailLogType.Warning, null);
				}
				foreach (FileData item2 in list)
				{
					item2.FinishedWithRecipient(alias);
				}
				value.Release();
			}
		}
	}

	private class EmailWebRecord
	{
		private Dictionary<Guid, EmailListRecord> listsByWeb = new Dictionary<Guid, EmailListRecord>();

		public void Add(EmailAliasRecord aliasRecord, FileData file)
		{
			Guid webId = aliasRecord.webId;
			if (listsByWeb.TryGetValue(webId, out var value))
			{
				if (value == null)
				{
					value = new EmailListRecord();
					listsByWeb[webId] = value;
				}
			}
			else
			{
				value = new EmailListRecord();
				listsByWeb.Add(webId, value);
			}
			value.Add(aliasRecord, file);
		}

		public static bool IsNullOrEmpty(EmailWebRecord record)
		{
			if (record != null && record.listsByWeb != null)
			{
				return record.listsByWeb.Count == 0;
			}
			return true;
		}

		public void DeleteAliasesForWebsInSite(Guid siteId, SPEmailMap map)
		{
			foreach (Guid key in listsByWeb.Keys)
			{
				try
				{
					map.DeleteAllAliasesForWeb(siteId, key);
				}
				catch
				{
				}
			}
		}

		internal void Release()
		{
			listsByWeb = null;
		}

		internal void Fail(bool allowRetry)
		{
			foreach (KeyValuePair<Guid, EmailListRecord> item in listsByWeb)
			{
				item.Value?.Fail(allowRetry);
			}
			Release();
		}

		internal void HandleEmailFilesForSite(SPSite site, SPEmailMap map, EmailStatistics stats)
		{
			foreach (KeyValuePair<Guid, EmailListRecord> item in listsByWeb)
			{
				Guid key = item.Key;
				EmailListRecord value = item.Value;
				if (EmailListRecord.IsNullOrEmpty(value))
				{
					continue;
				}
				SPWeb sPWeb = null;
				try
				{
					try
					{
						sPWeb = site.OpenWeb(key);
					}
					catch (FileNotFoundException)
					{
						value.Fail(allowRetry: false);
						map.DeleteAllAliasesForWeb(site.ID, key);
						goto end_IL_0031;
					}
					if (sPWeb == null)
					{
						value.Fail(allowRetry: true);
					}
					else
					{
						value.HandleEmailFilesForWeb(sPWeb, map, stats);
					}
					end_IL_0031:;
				}
				catch (Exception e)
				{
					LogEmailException(e, EmailLogType.Warning, null);
				}
				finally
				{
					sPWeb?.Dispose();
					value.Release();
				}
			}
		}
	}

	private class EmailSiteRecord
	{
		private Dictionary<Guid, EmailWebRecord> websBySite = new Dictionary<Guid, EmailWebRecord>();

		public void Add(EmailAliasRecord aliasRecord, FileData file)
		{
			Guid siteId = aliasRecord.siteId;
			if (websBySite.TryGetValue(siteId, out var value))
			{
				if (value == null)
				{
					value = new EmailWebRecord();
					websBySite[siteId] = value;
				}
			}
			else
			{
				value = new EmailWebRecord();
				websBySite.Add(siteId, value);
			}
			value.Add(aliasRecord, file);
		}

		internal void HandleEmailFiles(SPEmailMap map, EmailStatistics stats)
		{
			foreach (KeyValuePair<Guid, EmailWebRecord> item in websBySite)
			{
				Guid key = item.Key;
				EmailWebRecord value = item.Value;
				if (EmailWebRecord.IsNullOrEmpty(value))
				{
					continue;
				}
				SPSite sPSite = null;
				bool flag = false;
				bool allowRetry = false;
				bool flag2 = false;
				try
				{
					try
					{
						sPSite = new SPSite(key);
						flag = true;
						allowRetry = true;
						if (!sPSite.ReadOnly && !sPSite.WriteLocked && (sPSite.Quota.StorageMaximumLevel == 0 || sPSite.Usage.Storage < sPSite.Quota.StorageMaximumLevel))
						{
							flag2 = true;
						}
					}
					catch (FileNotFoundException)
					{
					}
					catch (SPException ex2)
					{
						if (ex2.ErrorCode == -2130575247)
						{
							allowRetry = true;
						}
					}
					if (!flag2)
					{
						if (!flag)
						{
							ULS.SendTraceTag(7120536u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.High, "Could not locate site with ID {0}. All incoming email references to this site will be discarded.", key);
							value.DeleteAliasesForWebsInSite(key, map);
						}
						value.Fail(allowRetry);
					}
					else
					{
						value.HandleEmailFilesForSite(sPSite, map, stats);
					}
				}
				finally
				{
					sPSite?.Dispose();
					value.Release();
				}
			}
		}
	}

	private const string SenderHeader = "x-sender: ";

	private const string ReceiverHeader = "x-receiver: ";

	private const string MailFilePattern = "*.eml";

	private static bool s_RunningHandleEmailDirectory;

	private static bool s_EncounteredCriticalDirectoryError;

	private static string TrimAngleBrackets(string address)
	{
		int num = address.IndexOf("<");
		int num2 = address.IndexOf(">");
		if (num >= 0 && num2 >= 0 && num < num2)
		{
			int num3 = num + 1;
			int length = num2 - num3;
			return address.Substring(num3, length);
		}
		return address;
	}

	private static FileStream HandleEmailFile(FileData fileData, string alias, SPEmailHandler handler, SPEmailMap map, EmailStatistics stats)
	{
		ULS.PerfmonEvent(PCID.IncomingEmail_Rate);
		FileInfo fileInfo = fileData.fileInfo;
		FileStream fileStream = fileInfo.OpenRead();
		bool flag = true;
		string text = null;
		try
		{
			string sender = fileData.Sender;
			fileStream.Seek(0L, SeekOrigin.Begin);
			SPEmailMessage sPEmailMessage = new SPEmailMessage(fileStream, sender);
			text = sPEmailMessage.Headers["message-id"];
			fileData.MessageId = text;
			string text2 = sPEmailMessage.Headers["X-AlertServerType"];
			if (!string.IsNullOrEmpty(text2) && string.Equals(text2, "STS", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			string text3 = sPEmailMessage.Headers["X-Mailer"];
			if (!string.IsNullOrEmpty(text3) && string.Equals(text3, "Microsoft SharePoint Foundation 2010", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			stats.topRecipients.Increment(alias.ToLower(CultureInfo.InvariantCulture));
			try
			{
				stats.handlerCounters.Increment(handler.GetType().Name);
				fileData.PreserveFileForRetry = false;
				SPEmailHandlerResult sPEmailHandlerResult = handler.ProcessMessage(sPEmailMessage);
				fileData.deliveredAtLeastOnce = true;
				handler.LogSuccess();
				switch (sPEmailHandlerResult)
				{
				case SPEmailHandlerResult.PreserveMessageForFinishBatch:
					flag = false;
					break;
				case SPEmailHandlerResult.DeleteMessageNow:
					break;
				}
			}
			catch (Exception e)
			{
				fileData.failedAtLeastOnce = true;
				LogEmailException(e, EmailLogType.WarningFile, fileInfo.FullName);
				handler?.LogFailure();
			}
		}
		finally
		{
			if (flag)
			{
				fileStream.Close();
				fileStream = null;
			}
		}
		return fileStream;
	}

	public static void HandleEmailDirectory(string dirFilename)
	{
		if (!s_RunningHandleEmailDirectory)
		{
			try
			{
				s_RunningHandleEmailDirectory = true;
				HandleEmailDirectoryCriticalSection(dirFilename);
			}
			finally
			{
				s_RunningHandleEmailDirectory = false;
			}
		}
	}

	private static void HandleEmailDirectoryCriticalSection(string dirFilename)
	{
		if (string.IsNullOrEmpty(dirFilename))
		{
			if (!s_EncounteredCriticalDirectoryError)
			{
				s_EncounteredCriticalDirectoryError = true;
				LogEmailError(string.Empty, EmailLogType.CriticalDirNotConfigured, dirFilename);
			}
			return;
		}
		DateTime now = DateTime.Now;
		SQM.DpTimer timer = default(SQM.DpTimer);
		SQM.StartTimer(ref timer);
		EmailStatistics emailStatistics = new EmailStatistics();
		StringDictionary stringDictionary = new StringDictionary();
		FileInfo[] files;
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(dirFilename);
			files = directoryInfo.GetFiles("*.eml");
			Array.Sort(files, CompareFilesByCreationTime);
		}
		catch (Exception e)
		{
			if (!s_EncounteredCriticalDirectoryError)
			{
				s_EncounteredCriticalDirectoryError = true;
				LogEmailException(e, EmailLogType.CriticalDir, dirFilename);
				throw;
			}
			return;
		}
		s_EncounteredCriticalDirectoryError = false;
		SPEmailMap sPEmailMap = new SPEmailMap();
		EmailSiteRecord emailSiteRecord = new EmailSiteRecord();
		List<FileData> list = new List<FileData>(files.Length);
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			try
			{
				FileData fileData = FileData.Create(fileInfo, emailStatistics);
				if (fileData == null)
				{
					DeleteFile(fileInfo);
					continue;
				}
				list.Add(fileData);
				bool flag = false;
				StringCollection recipients = fileData.Recipients;
				StringEnumerator enumerator = recipients.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						EmailAliasRecord emailAliasRecord = sPEmailMap.GetEmailAliasRecord(current);
						if (emailAliasRecord.IsValid)
						{
							emailSiteRecord.Add(emailAliasRecord, fileData);
							flag = true;
							continue;
						}
						SQM.DpIncrementOne(SQMDP.DATAID_EMAILUNKNOWNADDRESS);
						stringDictionary[current] = null;
						fileData.failedAtLeastOnce = true;
						LogEmailError(SPResource.GetString("EmailUnknownAlias", current), EmailLogType.WarningFile, fileInfo.FullName);
					}
				}
				finally
				{
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
				if (!flag)
				{
					fileData.DeleteFileAndUpdateStats();
				}
			}
			catch (Exception e2)
			{
				LogEmailException(e2, EmailLogType.WarningFile, fileInfo.FullName);
			}
		}
		try
		{
			emailSiteRecord.HandleEmailFiles(sPEmailMap, emailStatistics);
		}
		catch (Exception e3)
		{
			LogEmailException(e3, EmailLogType.Critical, null);
		}
		foreach (FileData item in list)
		{
			try
			{
				item.DeleteFileAndUpdateStats();
			}
			catch (Exception e4)
			{
				LogEmailException(e4, EmailLogType.Critical, item.fileInfo.FullName);
			}
		}
		TimeSpan timeSpan = DateTime.Now.Subtract(now);
		SQM.DpSetTimeIfMax(SQMDP.DATAID_EMAILBIGGESTTIME, ref timer);
		string topAliases = GetTopAliases(emailStatistics.topSenders);
		string topAliases2 = GetTopAliases(emailStatistics.topRecipients);
		uint num = (uint)(emailStatistics.goodMessages + emailStatistics.partialMessages + emailStatistics.badMessages);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPResource.GetString("EmailSummaryBasicInfo", timeSpan, num));
		SQM.SetDpIfMax(SQMDP.DATAID_EMAILBIGGESTPASS, num);
		uint goodMessages = (uint)emailStatistics.goodMessages;
		AppendMessageCountAndIdList("EmailSummarySuccessCount", goodMessages, emailStatistics.successIds, stringBuilder);
		SQM.DpIncrement(SQMDP.DATAID_EMAILMESSAGESHANDLED, goodMessages);
		uint num2 = (uint)(emailStatistics.badMessages + emailStatistics.partialMessages);
		AppendMessageCountAndIdList("EmailSummaryErrorCount", num2, emailStatistics.failureIds, stringBuilder);
		SQM.DpIncrement(SQMDP.DATAID_EMAILMESSAGESWARNED, num2);
		if (!string.IsNullOrEmpty(topAliases))
		{
			stringBuilder.Append("\n\n");
			stringBuilder.Append(SPResource.GetString("EmailSummaryTopSenders"));
			stringBuilder.Append(topAliases);
		}
		if (!string.IsNullOrEmpty(topAliases2))
		{
			stringBuilder.Append("\n\n");
			stringBuilder.Append(SPResource.GetString("EmailSummaryTopRecipients"));
			stringBuilder.Append(topAliases2);
		}
		if (stringDictionary.Count > 0)
		{
			stringBuilder.Append("\n\n");
			stringBuilder.Append(SPResource.GetString("EmailSummaryUnknownAliases"));
			AppendAliasList(stringDictionary.Keys, stringBuilder);
		}
		ULSEvent.eventULS6871.Send(stringBuilder.ToString());
	}

	private static void DeleteFile(FileInfo f)
	{
		try
		{
			f.Delete();
		}
		catch (Exception e)
		{
			LogEmailException(e, EmailLogType.Critical, f.FullName);
		}
	}

	private static int CompareFilesByCreationTime(FileInfo file1, FileInfo file2)
	{
		if (file1 == null)
		{
			if (file2 == null)
			{
				return 0;
			}
			return -1;
		}
		if (file2 == null)
		{
			return 1;
		}
		return DateTime.Compare(file1.CreationTime, file2.CreationTime);
	}

	private static void AppendMessageCountAndIdList(string caption, uint count, StringCollection ids, StringBuilder buf)
	{
		if (count != 0)
		{
			buf.Append("\n\n");
			buf.Append(SPResource.GetString(caption, count.ToString(CultureInfo.InvariantCulture)));
			AppendMessageIdList(ids, buf);
		}
	}

	private static void AppendMessageIdList(StringCollection ids, StringBuilder buf)
	{
		buf.Append("\n");
		StringEnumerator enumerator = ids.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				string value = current;
				if (string.IsNullOrEmpty(value))
				{
					value = SPResource.GetString("EmailSummaryNoMessageId");
				}
				buf.Append(SPResource.GetString("EmailSummaryMessageId", current));
				buf.Append("\n");
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private static void AppendAliasList(ICollection aliases, StringBuilder buf)
	{
		buf.Append("\n");
		foreach (object alias in aliases)
		{
			string value = alias as string;
			if (!string.IsNullOrEmpty(value))
			{
				buf.Append(value);
				buf.Append("\n");
			}
		}
	}

	private static void LogEmailException(Exception e, EmailLogType kind, string fileName)
	{
		LogEmailError(e.Message, kind, fileName);
	}

	private static void LogEmailError(string error, EmailLogType kind, string fileName)
	{
		string @string = null;
		bool flag = false;
		switch (kind)
		{
		case EmailLogType.Critical:
			flag = true;
			@string = SPResource.GetString("EmailCriticalFileError", fileName, error);
			break;
		case EmailLogType.CriticalDir:
			flag = true;
			@string = SPResource.GetString("EmailCriticalDirError", fileName, error);
			break;
		case EmailLogType.CriticalDirNotConfigured:
			flag = true;
			@string = SPResource.GetString("EmailFolderNotConfigured");
			break;
		case EmailLogType.Warning:
			flag = false;
			@string = SPResource.GetString("EmailWarningError", error);
			break;
		case EmailLogType.WarningFile:
			flag = false;
			@string = SPResource.GetString("EmailWarningFileError", fileName, error);
			break;
		}
		if (flag)
		{
			ULSEvent.eventULS6872.Send(@string);
		}
		else
		{
			ULSEvent.eventULS6873.Send(@string);
		}
	}

	private static string GetTopAliases(EmailCounters scores)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, int> counter in scores.m_counters)
		{
			if (counter.Value > 5)
			{
				stringBuilder.Append("\n");
				stringBuilder.Append(SPResource.GetString("EmailSummaryPopularityListing", counter.Key, counter.Value));
			}
		}
		return stringBuilder.ToString();
	}
}
