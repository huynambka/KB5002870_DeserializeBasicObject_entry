using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200087C RID: 2172
	internal static class SPEmailEngine
	{
		// Token: 0x06005951 RID: 22865 RVA: 0x002AF7C0 File Offset: 0x002AD9C0
		private static string TrimAngleBrackets(string address)
		{
			int num = address.IndexOf("<");
			int num2 = address.IndexOf(">");
			if (num >= 0 && num2 >= 0 && num < num2)
			{
				int num3 = num + 1;
				int num4 = num2 - num3;
				return address.Substring(num3, num4);
			}
			return address;
		}

		// Token: 0x06005952 RID: 22866 RVA: 0x002AF804 File Offset: 0x002ADA04
		private static FileStream HandleEmailFile(SPEmailEngine.FileData fileData, string alias, SPEmailHandler handler, SPEmailMap map, SPEmailEngine.EmailStatistics stats)
		{
			ULS.PerfmonEvent(PCID.IncomingEmail_Rate);
			FileInfo fileInfo = fileData.fileInfo;
			FileStream fileStream = fileInfo.OpenRead();
			bool flag = true;
			try
			{
				string sender = fileData.Sender;
				fileStream.Seek(0L, SeekOrigin.Begin);
				SPEmailMessage spemailMessage = new SPEmailMessage(fileStream, sender);
				string text = spemailMessage.Headers["message-id"];
				fileData.MessageId = text;
				string text2 = spemailMessage.Headers["X-AlertServerType"];
				if (!string.IsNullOrEmpty(text2) && string.Equals(text2, "STS", StringComparison.OrdinalIgnoreCase))
				{
					return null;
				}
				string text3 = spemailMessage.Headers["X-Mailer"];
				if (!string.IsNullOrEmpty(text3) && string.Equals(text3, "Microsoft SharePoint Foundation 2010", StringComparison.OrdinalIgnoreCase))
				{
					return null;
				}
				stats.topRecipients.Increment(alias.ToLower(CultureInfo.InvariantCulture));
				try
				{
					stats.handlerCounters.Increment(handler.GetType().Name);
					fileData.PreserveFileForRetry = false;
					SPEmailHandlerResult spemailHandlerResult = handler.ProcessMessage(spemailMessage);
					fileData.deliveredAtLeastOnce = true;
					handler.LogSuccess();
					switch (spemailHandlerResult)
					{
					case SPEmailHandlerResult.PreserveMessageForFinishBatch:
						flag = false;
						break;
					}
				}
				catch (Exception ex)
				{
					fileData.failedAtLeastOnce = true;
					SPEmailEngine.LogEmailException(ex, SPEmailEngine.EmailLogType.WarningFile, fileInfo.FullName);
					if (handler != null)
					{
						handler.LogFailure();
					}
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

		// Token: 0x06005953 RID: 22867 RVA: 0x002AF998 File Offset: 0x002ADB98
		public static void HandleEmailDirectory(string dirFilename)
		{
			if (!SPEmailEngine.s_RunningHandleEmailDirectory)
			{
				try
				{
					SPEmailEngine.s_RunningHandleEmailDirectory = true;
					SPEmailEngine.HandleEmailDirectoryCriticalSection(dirFilename);
				}
				finally
				{
					SPEmailEngine.s_RunningHandleEmailDirectory = false;
				}
			}
		}

		// Token: 0x06005954 RID: 22868 RVA: 0x002AF9D4 File Offset: 0x002ADBD4
		private static void HandleEmailDirectoryCriticalSection(string dirFilename)
		{
			if (string.IsNullOrEmpty(dirFilename))
			{
				if (!SPEmailEngine.s_EncounteredCriticalDirectoryError)
				{
					SPEmailEngine.s_EncounteredCriticalDirectoryError = true;
					SPEmailEngine.LogEmailError(string.Empty, SPEmailEngine.EmailLogType.CriticalDirNotConfigured, dirFilename);
				}
				return;
			}
			DateTime now = DateTime.Now;
			SQM.DpTimer dpTimer = default(SQM.DpTimer);
			SQM.StartTimer(ref dpTimer);
			SPEmailEngine.EmailStatistics emailStatistics = new SPEmailEngine.EmailStatistics();
			StringDictionary stringDictionary = new StringDictionary();
			FileInfo[] files;
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(dirFilename);
				files = directoryInfo.GetFiles("*.eml");
				Array.Sort<FileInfo>(files, new Comparison<FileInfo>(SPEmailEngine.CompareFilesByCreationTime));
			}
			catch (Exception ex)
			{
				if (!SPEmailEngine.s_EncounteredCriticalDirectoryError)
				{
					SPEmailEngine.s_EncounteredCriticalDirectoryError = true;
					SPEmailEngine.LogEmailException(ex, SPEmailEngine.EmailLogType.CriticalDir, dirFilename);
					throw;
				}
				return;
			}
			SPEmailEngine.s_EncounteredCriticalDirectoryError = false;
			SPEmailMap spemailMap = new SPEmailMap();
			SPEmailEngine.EmailSiteRecord emailSiteRecord = new SPEmailEngine.EmailSiteRecord();
			List<SPEmailEngine.FileData> list = new List<SPEmailEngine.FileData>(files.Length);
			foreach (FileInfo fileInfo in files)
			{
				try
				{
					SPEmailEngine.FileData fileData = SPEmailEngine.FileData.Create(fileInfo, emailStatistics);
					if (fileData == null)
					{
						SPEmailEngine.DeleteFile(fileInfo);
					}
					else
					{
						list.Add(fileData);
						bool flag = false;
						StringCollection recipients = fileData.Recipients;
						foreach (string text in recipients)
						{
							EmailAliasRecord emailAliasRecord = spemailMap.GetEmailAliasRecord(text);
							if (emailAliasRecord.IsValid)
							{
								emailSiteRecord.Add(emailAliasRecord, fileData);
								flag = true;
							}
							else
							{
								SQM.DpIncrementOne(SQMDP.DATAID_EMAILUNKNOWNADDRESS);
								stringDictionary[text] = null;
								fileData.failedAtLeastOnce = true;
								SPEmailEngine.LogEmailError(SPResource.GetString("EmailUnknownAlias", new object[] { text }), SPEmailEngine.EmailLogType.WarningFile, fileInfo.FullName);
							}
						}
						if (!flag)
						{
							fileData.DeleteFileAndUpdateStats();
						}
					}
				}
				catch (Exception ex2)
				{
					SPEmailEngine.LogEmailException(ex2, SPEmailEngine.EmailLogType.WarningFile, fileInfo.FullName);
				}
			}
			try
			{
				emailSiteRecord.HandleEmailFiles(spemailMap, emailStatistics);
			}
			catch (Exception ex3)
			{
				SPEmailEngine.LogEmailException(ex3, SPEmailEngine.EmailLogType.Critical, null);
			}
			foreach (SPEmailEngine.FileData fileData2 in list)
			{
				try
				{
					fileData2.DeleteFileAndUpdateStats();
				}
				catch (Exception ex4)
				{
					SPEmailEngine.LogEmailException(ex4, SPEmailEngine.EmailLogType.Critical, fileData2.fileInfo.FullName);
				}
			}
			TimeSpan timeSpan = DateTime.Now.Subtract(now);
			SQM.DpSetTimeIfMax(SQMDP.DATAID_EMAILBIGGESTTIME, ref dpTimer);
			string topAliases = SPEmailEngine.GetTopAliases(emailStatistics.topSenders);
			string topAliases2 = SPEmailEngine.GetTopAliases(emailStatistics.topRecipients);
			uint num = (uint)(emailStatistics.goodMessages + emailStatistics.partialMessages + emailStatistics.badMessages);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPResource.GetString("EmailSummaryBasicInfo", new object[] { timeSpan, num }));
			SQM.SetDpIfMax(SQMDP.DATAID_EMAILBIGGESTPASS, num);
			uint goodMessages = (uint)emailStatistics.goodMessages;
			SPEmailEngine.AppendMessageCountAndIdList("EmailSummarySuccessCount", goodMessages, emailStatistics.successIds, stringBuilder);
			SQM.DpIncrement(SQMDP.DATAID_EMAILMESSAGESHANDLED, goodMessages);
			uint num2 = (uint)(emailStatistics.badMessages + emailStatistics.partialMessages);
			SPEmailEngine.AppendMessageCountAndIdList("EmailSummaryErrorCount", num2, emailStatistics.failureIds, stringBuilder);
			SQM.DpIncrement(SQMDP.DATAID_EMAILMESSAGESWARNED, num2);
			if (!string.IsNullOrEmpty(topAliases))
			{
				stringBuilder.Append("\n\n");
				stringBuilder.Append(SPResource.GetString("EmailSummaryTopSenders", new object[0]));
				stringBuilder.Append(topAliases);
			}
			if (!string.IsNullOrEmpty(topAliases2))
			{
				stringBuilder.Append("\n\n");
				stringBuilder.Append(SPResource.GetString("EmailSummaryTopRecipients", new object[0]));
				stringBuilder.Append(topAliases2);
			}
			if (stringDictionary.Count > 0)
			{
				stringBuilder.Append("\n\n");
				stringBuilder.Append(SPResource.GetString("EmailSummaryUnknownAliases", new object[0]));
				SPEmailEngine.AppendAliasList(stringDictionary.Keys, stringBuilder);
			}
			ULSEvent.eventULS6871.Send(stringBuilder.ToString());
		}

		// Token: 0x06005955 RID: 22869 RVA: 0x002AFDF4 File Offset: 0x002ADFF4
		private static void DeleteFile(FileInfo f)
		{
			try
			{
				f.Delete();
			}
			catch (Exception ex)
			{
				SPEmailEngine.LogEmailException(ex, SPEmailEngine.EmailLogType.Critical, f.FullName);
			}
		}

		// Token: 0x06005956 RID: 22870 RVA: 0x002AFE2C File Offset: 0x002AE02C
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
			else
			{
				if (file2 == null)
				{
					return 1;
				}
				return DateTime.Compare(file1.CreationTime, file2.CreationTime);
			}
		}

		// Token: 0x06005957 RID: 22871 RVA: 0x002AFE50 File Offset: 0x002AE050
		private static void AppendMessageCountAndIdList(string caption, uint count, StringCollection ids, StringBuilder buf)
		{
			if (count > 0U)
			{
				buf.Append("\n\n");
				buf.Append(SPResource.GetString(caption, new object[] { count.ToString(CultureInfo.InvariantCulture) }));
				SPEmailEngine.AppendMessageIdList(ids, buf);
			}
		}

		// Token: 0x06005958 RID: 22872 RVA: 0x002AFE98 File Offset: 0x002AE098
		private static void AppendMessageIdList(StringCollection ids, StringBuilder buf)
		{
			buf.Append("\n");
			foreach (string text in ids)
			{
				string text2 = text;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = SPResource.GetString("EmailSummaryNoMessageId", new object[0]);
				}
				buf.Append(SPResource.GetString("EmailSummaryMessageId", new object[] { text }));
				buf.Append("\n");
			}
		}

		// Token: 0x06005959 RID: 22873 RVA: 0x002AFF34 File Offset: 0x002AE134
		private static void AppendAliasList(ICollection aliases, StringBuilder buf)
		{
			buf.Append("\n");
			foreach (object obj in aliases)
			{
				string text = obj as string;
				if (!string.IsNullOrEmpty(text))
				{
					buf.Append(text);
					buf.Append("\n");
				}
			}
		}

		// Token: 0x0600595A RID: 22874 RVA: 0x002AFFAC File Offset: 0x002AE1AC
		private static void LogEmailException(Exception e, SPEmailEngine.EmailLogType kind, string fileName)
		{
			SPEmailEngine.LogEmailError(e.Message, kind, fileName);
		}

		// Token: 0x0600595B RID: 22875 RVA: 0x002AFFBC File Offset: 0x002AE1BC
		private static void LogEmailError(string error, SPEmailEngine.EmailLogType kind, string fileName)
		{
			string text = null;
			bool flag = false;
			switch (kind)
			{
			case SPEmailEngine.EmailLogType.Warning:
				flag = false;
				text = SPResource.GetString("EmailWarningError", new object[] { error });
				break;
			case SPEmailEngine.EmailLogType.WarningFile:
				flag = false;
				text = SPResource.GetString("EmailWarningFileError", new object[] { fileName, error });
				break;
			case SPEmailEngine.EmailLogType.Critical:
				flag = true;
				text = SPResource.GetString("EmailCriticalFileError", new object[] { fileName, error });
				break;
			case SPEmailEngine.EmailLogType.CriticalDir:
				flag = true;
				text = SPResource.GetString("EmailCriticalDirError", new object[] { fileName, error });
				break;
			case SPEmailEngine.EmailLogType.CriticalDirNotConfigured:
				flag = true;
				text = SPResource.GetString("EmailFolderNotConfigured", new object[0]);
				break;
			}
			if (flag)
			{
				ULSEvent.eventULS6872.Send(text);
				return;
			}
			ULSEvent.eventULS6873.Send(text);
		}

		// Token: 0x0600595C RID: 22876 RVA: 0x002B00A0 File Offset: 0x002AE2A0
		private static string GetTopAliases(SPEmailEngine.EmailCounters scores)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, int> keyValuePair in scores.m_counters)
			{
				if (keyValuePair.Value > 5)
				{
					stringBuilder.Append("\n");
					stringBuilder.Append(SPResource.GetString("EmailSummaryPopularityListing", new object[] { keyValuePair.Key, keyValuePair.Value }));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04003638 RID: 13880
		private const string SenderHeader = "x-sender: ";

		// Token: 0x04003639 RID: 13881
		private const string ReceiverHeader = "x-receiver: ";

		// Token: 0x0400363A RID: 13882
		private const string MailFilePattern = "*.eml";

		// Token: 0x0400363B RID: 13883
		private static bool s_RunningHandleEmailDirectory;

		// Token: 0x0400363C RID: 13884
		private static bool s_EncounteredCriticalDirectoryError;

		// Token: 0x0200087D RID: 2173
		private enum EmailLogType
		{
			// Token: 0x0400363E RID: 13886
			Warning,
			// Token: 0x0400363F RID: 13887
			WarningFile,
			// Token: 0x04003640 RID: 13888
			Critical,
			// Token: 0x04003641 RID: 13889
			CriticalDir,
			// Token: 0x04003642 RID: 13890
			CriticalDirNotConfigured
		}

		// Token: 0x0200087E RID: 2174
		private class EmailCounters
		{
			// Token: 0x0600595D RID: 22877 RVA: 0x002B0140 File Offset: 0x002AE340
			public void Increment(string whose)
			{
				if (this.m_counters.ContainsKey(whose))
				{
					Dictionary<string, int> counters;
					(counters = this.m_counters)[whose] = counters[whose] + 1;
					return;
				}
				this.m_counters[whose] = 1;
			}

			// Token: 0x04003643 RID: 13891
			public Dictionary<string, int> m_counters = new Dictionary<string, int>();
		}

		// Token: 0x0200087F RID: 2175
		private class EmailStatistics
		{
			// Token: 0x04003644 RID: 13892
			public int goodMessages;

			// Token: 0x04003645 RID: 13893
			public int partialMessages;

			// Token: 0x04003646 RID: 13894
			public int badMessages;

			// Token: 0x04003647 RID: 13895
			public SPEmailEngine.EmailCounters handlerCounters = new SPEmailEngine.EmailCounters();

			// Token: 0x04003648 RID: 13896
			public SPEmailEngine.EmailCounters topSenders = new SPEmailEngine.EmailCounters();

			// Token: 0x04003649 RID: 13897
			public SPEmailEngine.EmailCounters topRecipients = new SPEmailEngine.EmailCounters();

			// Token: 0x0400364A RID: 13898
			public StringCollection successIds = new StringCollection();

			// Token: 0x0400364B RID: 13899
			public StringCollection failureIds = new StringCollection();
		}

		// Token: 0x02000880 RID: 2176
		private class FileData
		{
			// Token: 0x06005960 RID: 22880 RVA: 0x002B01D4 File Offset: 0x002AE3D4
			public static SPEmailEngine.FileData Create(FileInfo f, SPEmailEngine.EmailStatistics stats)
			{
				SPEmailEngine.FileData fileData = new SPEmailEngine.FileData(f, stats);
				try
				{
					if (!fileData.Initialize())
					{
						return null;
					}
				}
				catch (Exception ex)
				{
					SPEmailEngine.LogEmailError(ex.Message, SPEmailEngine.EmailLogType.Critical, f.FullName);
					SQM.DpIncrementOne(SQMDP.DATAID_EMAILERRORS);
					return null;
				}
				finally
				{
					fileData.CloseStream();
				}
				return fileData;
			}

			// Token: 0x06005961 RID: 22881 RVA: 0x002B0240 File Offset: 0x002AE440
			private FileData()
			{
			}

			// Token: 0x06005962 RID: 22882 RVA: 0x002B0248 File Offset: 0x002AE448
			private FileData(FileInfo f, SPEmailEngine.EmailStatistics stats)
			{
				this.fileInfo = f;
				this.m_stats = stats;
				this.m_recipients = new StringCollection();
				this.PreserveFileForRetry = true;
			}

			// Token: 0x06005963 RID: 22883 RVA: 0x002B0270 File Offset: 0x002AE470
			private bool Initialize()
			{
				using (FileStream fileStream = this.fileInfo.OpenRead())
				{
					using (StreamReader streamReader = new StreamReader(fileStream))
					{
						string text;
						while ((text = streamReader.ReadLine()) != null)
						{
							string text2 = text.ToLowerInvariant();
							if (text2.StartsWith("x-sender: "))
							{
								this.m_sender = text.Substring("x-sender: ".Length);
								if (this.m_sender != "<>")
								{
									this.m_sender = SPEmailEngine.TrimAngleBrackets(this.m_sender);
								}
							}
							else
							{
								if (!text2.StartsWith("x-receiver: "))
								{
									break;
								}
								string text3 = text.Substring("x-receiver: ".Length);
								text3 = SPEmailEngine.TrimAngleBrackets(text3);
								text3 = text3.Substring(0, text3.IndexOf("@"));
								if (text3.Length > 0)
								{
									this.m_recipients.Add(text3);
								}
							}
						}
						if (this.m_recipients.Count == 0 || this.m_sender == null || this.m_sender.Length == 0)
						{
							SPEmailEngine.LogEmailError("Bad senders or recipients.", SPEmailEngine.EmailLogType.Critical, this.fileInfo.FullName);
							SQM.DpIncrementOne(SQMDP.DATAID_EMAILERRORS);
							return false;
						}
						this.m_stats.topSenders.Increment(this.m_sender.ToLower(CultureInfo.InvariantCulture));
					}
				}
				return true;
			}

			// Token: 0x170018FF RID: 6399
			// (get) Token: 0x06005964 RID: 22884 RVA: 0x002B0400 File Offset: 0x002AE600
			public string Sender
			{
				get
				{
					return this.m_sender;
				}
			}

			// Token: 0x17001900 RID: 6400
			// (get) Token: 0x06005965 RID: 22885 RVA: 0x002B0408 File Offset: 0x002AE608
			public StringCollection Recipients
			{
				get
				{
					return this.m_recipients;
				}
			}

			// Token: 0x17001901 RID: 6401
			// (set) Token: 0x06005966 RID: 22886 RVA: 0x002B0410 File Offset: 0x002AE610
			public string MessageId
			{
				set
				{
					this.m_messageId = value;
				}
			}

			// Token: 0x17001902 RID: 6402
			// (get) Token: 0x06005967 RID: 22887 RVA: 0x002B0419 File Offset: 0x002AE619
			// (set) Token: 0x06005968 RID: 22888 RVA: 0x002B0421 File Offset: 0x002AE621
			public bool PreserveFileForRetry { get; set; }

			// Token: 0x17001903 RID: 6403
			// (get) Token: 0x06005969 RID: 22889 RVA: 0x002B042C File Offset: 0x002AE62C
			private bool ShouldDeleteFile
			{
				get
				{
					if (!this.PreserveFileForRetry)
					{
						return true;
					}
					int retryDeliveryInterval = SPFarm.Local.Services.GetValue<SPIncomingEmailService>(SPConstants.DefaultLocalObjectName).RetryDeliveryInterval;
					TimeSpan timeSpan = DateTime.UtcNow - this.fileInfo.CreationTimeUtc;
					TimeSpan timeSpan2 = new TimeSpan(retryDeliveryInterval, 0, 0);
					return timeSpan >= timeSpan2;
				}
			}

			// Token: 0x0600596A RID: 22890 RVA: 0x002B0484 File Offset: 0x002AE684
			public void FinishedWithRecipient(string recipient)
			{
				this.CloseStream();
				this.m_recipients.Remove(recipient);
				if (this.m_recipients.Count == 0)
				{
					this.DeleteFileAndUpdateStats();
				}
			}

			// Token: 0x0600596B RID: 22891 RVA: 0x002B04AC File Offset: 0x002AE6AC
			public void DeleteFileAndUpdateStats()
			{
				if (!this.m_statsHaveBeenUpdated)
				{
					this.m_statsHaveBeenUpdated = true;
					if (!this.deliveredAtLeastOnce)
					{
						this.m_stats.badMessages++;
						this.m_stats.failureIds.Add(this.m_messageId);
					}
					else if (this.failedAtLeastOnce)
					{
						this.m_stats.partialMessages++;
						this.m_stats.failureIds.Add(this.m_messageId);
					}
					else
					{
						this.m_stats.goodMessages++;
						this.m_stats.successIds.Add(this.m_messageId);
					}
				}
				this.CloseStream();
				if (!this.m_fileHasBeenDeleted && this.ShouldDeleteFile)
				{
					SPEmailEngine.DeleteFile(this.fileInfo);
					this.m_fileHasBeenDeleted = true;
				}
			}

			// Token: 0x0600596C RID: 22892 RVA: 0x002B0585 File Offset: 0x002AE785
			public void HangOnToFileStream(FileStream fs)
			{
				this.CloseStream();
				this.m_fs = fs;
			}

			// Token: 0x0600596D RID: 22893 RVA: 0x002B0594 File Offset: 0x002AE794
			public void CloseStream()
			{
				if (this.m_fs != null)
				{
					try
					{
						this.m_fs.Close();
					}
					catch (Exception ex)
					{
						SPEmailEngine.LogEmailException(ex, SPEmailEngine.EmailLogType.Critical, null);
					}
					this.m_fs = null;
				}
			}

			// Token: 0x0400364C RID: 13900
			public FileInfo fileInfo;

			// Token: 0x0400364D RID: 13901
			public bool deliveredAtLeastOnce;

			// Token: 0x0400364E RID: 13902
			public bool failedAtLeastOnce;

			// Token: 0x0400364F RID: 13903
			private string m_sender;

			// Token: 0x04003650 RID: 13904
			private string m_messageId;

			// Token: 0x04003651 RID: 13905
			private StringCollection m_recipients;

			// Token: 0x04003652 RID: 13906
			private SPEmailEngine.EmailStatistics m_stats;

			// Token: 0x04003653 RID: 13907
			private bool m_fileHasBeenDeleted;

			// Token: 0x04003654 RID: 13908
			private bool m_statsHaveBeenUpdated;

			// Token: 0x04003655 RID: 13909
			private FileStream m_fs;
		}

		// Token: 0x02000881 RID: 2177
		private class EmailListRecord
		{
			// Token: 0x0600596E RID: 22894 RVA: 0x002B05D8 File Offset: 0x002AE7D8
			public void Add(EmailAliasRecord aliasRecord, SPEmailEngine.FileData file)
			{
				Guid listId = aliasRecord.listId;
				SPEmailEngine.EmailListRecord.FileList fileList;
				if (this.filesByList.TryGetValue(listId, out fileList))
				{
					if (fileList == null)
					{
						fileList = new SPEmailEngine.EmailListRecord.FileList(aliasRecord.alias);
						this.filesByList[listId] = fileList;
					}
				}
				else
				{
					fileList = new SPEmailEngine.EmailListRecord.FileList(aliasRecord.alias);
					this.filesByList.Add(listId, fileList);
				}
				fileList.Files.Add(file);
			}

			// Token: 0x0600596F RID: 22895 RVA: 0x002B0642 File Offset: 0x002AE842
			public static bool IsNullOrEmpty(SPEmailEngine.EmailListRecord record)
			{
				return record == null || record.filesByList == null || record.filesByList.Count == 0;
			}

			// Token: 0x06005970 RID: 22896 RVA: 0x002B065F File Offset: 0x002AE85F
			internal void Release()
			{
				this.filesByList = null;
			}

			// Token: 0x06005971 RID: 22897 RVA: 0x002B0668 File Offset: 0x002AE868
			internal void Fail(bool allowRetry)
			{
				foreach (KeyValuePair<Guid, SPEmailEngine.EmailListRecord.FileList> keyValuePair in this.filesByList)
				{
					SPEmailEngine.EmailListRecord.FileList value = keyValuePair.Value;
					if (value != null)
					{
						value.Fail(allowRetry);
					}
				}
				this.Release();
			}

			// Token: 0x06005972 RID: 22898 RVA: 0x002B06CC File Offset: 0x002AE8CC
			internal void HandleEmailFilesForWeb(SPWeb web, SPEmailMap map, SPEmailEngine.EmailStatistics stats)
			{
				foreach (KeyValuePair<Guid, SPEmailEngine.EmailListRecord.FileList> keyValuePair in this.filesByList)
				{
					Guid key = keyValuePair.Key;
					SPEmailEngine.EmailListRecord.FileList value = keyValuePair.Value;
					if (!SPEmailEngine.EmailListRecord.FileList.IsNullOrEmpty(value))
					{
						SPList splist = null;
						bool flag = false;
						try
						{
							splist = web.Lists[key];
						}
						catch (SPException ex)
						{
							if (ex.ErrorCode == -2130575322)
							{
								ULS.SendTraceTag(7120534U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.High, "Could not locate list with ID {0}. Purging the alias {1}.", new object[] { key, value.alias });
								map.DeleteAliasForList(web.Site.ID, web.ID, key);
							}
							else
							{
								ULS.SendTraceTag(7120535U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.High, "Failed to locate list with ID {0} while processing emails for alias {1}. Exception: {2}", new object[]
								{
									key,
									value.alias,
									ex.ToString()
								});
								flag = true;
							}
						}
						if (splist == null)
						{
							value.Fail(flag);
						}
						else
						{
							string alias = value.alias;
							List<SPEmailEngine.FileData> files = value.Files;
							if (string.Compare(splist.EmailAlias, alias, StringComparison.InvariantCultureIgnoreCase) != 0)
							{
								value.Fail(false);
								splist.EmailAlias = null;
								splist.Update();
							}
							else
							{
								List<SPEmailEngine.FileData> list = new List<SPEmailEngine.FileData>();
								SPEmailHandler handler = SPEmailHandler.GetHandler(splist);
								foreach (SPEmailEngine.FileData fileData in files)
								{
									FileStream fileStream = null;
									try
									{
										fileStream = SPEmailEngine.HandleEmailFile(fileData, alias, handler, map, stats);
									}
									catch (Exception ex2)
									{
										SPEmailEngine.LogEmailException(ex2, SPEmailEngine.EmailLogType.Critical, fileData.fileInfo.FullName);
									}
									finally
									{
										if (fileStream == null)
										{
											fileData.FinishedWithRecipient(alias);
										}
										else
										{
											fileData.HangOnToFileStream(fileStream);
											list.Add(fileData);
										}
									}
								}
								try
								{
									handler.FinishBatch();
								}
								catch (Exception ex3)
								{
									SPEmailEngine.LogEmailException(ex3, SPEmailEngine.EmailLogType.Warning, null);
								}
								foreach (SPEmailEngine.FileData fileData2 in list)
								{
									fileData2.FinishedWithRecipient(alias);
								}
								value.Release();
							}
						}
					}
				}
			}

			// Token: 0x04003657 RID: 13911
			private Dictionary<Guid, SPEmailEngine.EmailListRecord.FileList> filesByList = new Dictionary<Guid, SPEmailEngine.EmailListRecord.FileList>();

			// Token: 0x02000882 RID: 2178
			private class FileList
			{
				// Token: 0x06005974 RID: 22900 RVA: 0x002B09CB File Offset: 0x002AEBCB
				public FileList(string recipient)
				{
					this.alias = recipient;
					this.Files = new List<SPEmailEngine.FileData>();
				}

				// Token: 0x06005975 RID: 22901 RVA: 0x002B09E5 File Offset: 0x002AEBE5
				internal void Release()
				{
					this.Files = null;
				}

				// Token: 0x06005976 RID: 22902 RVA: 0x002B09F0 File Offset: 0x002AEBF0
				internal void Fail(bool allowRetry)
				{
					foreach (SPEmailEngine.FileData fileData in this.Files)
					{
						if (!allowRetry)
						{
							fileData.PreserveFileForRetry = false;
						}
						fileData.failedAtLeastOnce = true;
						fileData.FinishedWithRecipient(this.alias);
					}
					this.Release();
				}

				// Token: 0x06005977 RID: 22903 RVA: 0x002B0A60 File Offset: 0x002AEC60
				public static bool IsNullOrEmpty(SPEmailEngine.EmailListRecord.FileList fileList)
				{
					return fileList == null || fileList.Files == null || fileList.Files.Count == 0;
				}

				// Token: 0x04003658 RID: 13912
				public string alias;

				// Token: 0x04003659 RID: 13913
				public List<SPEmailEngine.FileData> Files;
			}
		}

		// Token: 0x02000883 RID: 2179
		private class EmailWebRecord
		{
			// Token: 0x06005978 RID: 22904 RVA: 0x002B0A80 File Offset: 0x002AEC80
			public void Add(EmailAliasRecord aliasRecord, SPEmailEngine.FileData file)
			{
				Guid webId = aliasRecord.webId;
				SPEmailEngine.EmailListRecord emailListRecord;
				if (this.listsByWeb.TryGetValue(webId, out emailListRecord))
				{
					if (emailListRecord == null)
					{
						emailListRecord = new SPEmailEngine.EmailListRecord();
						this.listsByWeb[webId] = emailListRecord;
					}
				}
				else
				{
					emailListRecord = new SPEmailEngine.EmailListRecord();
					this.listsByWeb.Add(webId, emailListRecord);
				}
				emailListRecord.Add(aliasRecord, file);
			}

			// Token: 0x06005979 RID: 22905 RVA: 0x002B0AD8 File Offset: 0x002AECD8
			public static bool IsNullOrEmpty(SPEmailEngine.EmailWebRecord record)
			{
				return record == null || record.listsByWeb == null || record.listsByWeb.Count == 0;
			}

			// Token: 0x0600597A RID: 22906 RVA: 0x002B0AF8 File Offset: 0x002AECF8
			public void DeleteAliasesForWebsInSite(Guid siteId, SPEmailMap map)
			{
				foreach (Guid guid in this.listsByWeb.Keys)
				{
					try
					{
						map.DeleteAllAliasesForWeb(siteId, guid);
					}
					catch
					{
					}
				}
			}

			// Token: 0x0600597B RID: 22907 RVA: 0x002B0B64 File Offset: 0x002AED64
			internal void Release()
			{
				this.listsByWeb = null;
			}

			// Token: 0x0600597C RID: 22908 RVA: 0x002B0B70 File Offset: 0x002AED70
			internal void Fail(bool allowRetry)
			{
				foreach (KeyValuePair<Guid, SPEmailEngine.EmailListRecord> keyValuePair in this.listsByWeb)
				{
					SPEmailEngine.EmailListRecord value = keyValuePair.Value;
					if (value != null)
					{
						value.Fail(allowRetry);
					}
				}
				this.Release();
			}

			// Token: 0x0600597D RID: 22909 RVA: 0x002B0BD4 File Offset: 0x002AEDD4
			internal void HandleEmailFilesForSite(SPSite site, SPEmailMap map, SPEmailEngine.EmailStatistics stats)
			{
				foreach (KeyValuePair<Guid, SPEmailEngine.EmailListRecord> keyValuePair in this.listsByWeb)
				{
					Guid key = keyValuePair.Key;
					SPEmailEngine.EmailListRecord value = keyValuePair.Value;
					if (!SPEmailEngine.EmailListRecord.IsNullOrEmpty(value))
					{
						SPWeb spweb = null;
						try
						{
							try
							{
								spweb = site.OpenWeb(key);
							}
							catch (FileNotFoundException)
							{
								value.Fail(false);
								map.DeleteAllAliasesForWeb(site.ID, key);
								continue;
							}
							if (spweb == null)
							{
								value.Fail(true);
							}
							else
							{
								value.HandleEmailFilesForWeb(spweb, map, stats);
							}
						}
						catch (Exception ex)
						{
							SPEmailEngine.LogEmailException(ex, SPEmailEngine.EmailLogType.Warning, null);
						}
						finally
						{
							if (spweb != null)
							{
								spweb.Dispose();
							}
							value.Release();
						}
					}
				}
			}

			// Token: 0x0400365A RID: 13914
			private Dictionary<Guid, SPEmailEngine.EmailListRecord> listsByWeb = new Dictionary<Guid, SPEmailEngine.EmailListRecord>();
		}

		// Token: 0x02000884 RID: 2180
		private class EmailSiteRecord
		{
			// Token: 0x0600597F RID: 22911 RVA: 0x002B0CD0 File Offset: 0x002AEED0
			public void Add(EmailAliasRecord aliasRecord, SPEmailEngine.FileData file)
			{
				Guid siteId = aliasRecord.siteId;
				SPEmailEngine.EmailWebRecord emailWebRecord;
				if (this.websBySite.TryGetValue(siteId, out emailWebRecord))
				{
					if (emailWebRecord == null)
					{
						emailWebRecord = new SPEmailEngine.EmailWebRecord();
						this.websBySite[siteId] = emailWebRecord;
					}
				}
				else
				{
					emailWebRecord = new SPEmailEngine.EmailWebRecord();
					this.websBySite.Add(siteId, emailWebRecord);
				}
				emailWebRecord.Add(aliasRecord, file);
			}

			// Token: 0x06005980 RID: 22912 RVA: 0x002B0D28 File Offset: 0x002AEF28
			internal void HandleEmailFiles(SPEmailMap map, SPEmailEngine.EmailStatistics stats)
			{
				foreach (KeyValuePair<Guid, SPEmailEngine.EmailWebRecord> keyValuePair in this.websBySite)
				{
					Guid key = keyValuePair.Key;
					SPEmailEngine.EmailWebRecord value = keyValuePair.Value;
					if (!SPEmailEngine.EmailWebRecord.IsNullOrEmpty(value))
					{
						SPSite spsite = null;
						bool flag = false;
						bool flag2 = false;
						bool flag3 = false;
						try
						{
							try
							{
								spsite = new SPSite(key);
								flag = true;
								flag2 = true;
								if (!spsite.ReadOnly && !spsite.WriteLocked && (spsite.Quota.StorageMaximumLevel == 0L || spsite.Usage.Storage < spsite.Quota.StorageMaximumLevel))
								{
									flag3 = true;
								}
							}
							catch (FileNotFoundException)
							{
							}
							catch (SPException ex)
							{
								if (ex.ErrorCode == -2130575247)
								{
									flag2 = true;
								}
							}
							if (!flag3)
							{
								if (!flag)
								{
									ULS.SendTraceTag(7120536U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.High, "Could not locate site with ID {0}. All incoming email references to this site will be discarded.", new object[] { key });
									value.DeleteAliasesForWebsInSite(key, map);
								}
								value.Fail(flag2);
							}
							else
							{
								value.HandleEmailFilesForSite(spsite, map, stats);
							}
						}
						finally
						{
							if (spsite != null)
							{
								spsite.Dispose();
							}
							value.Release();
						}
					}
				}
			}

			// Token: 0x0400365B RID: 13915
			private Dictionary<Guid, SPEmailEngine.EmailWebRecord> websBySite = new Dictionary<Guid, SPEmailEngine.EmailWebRecord>();
		}
	}
}
