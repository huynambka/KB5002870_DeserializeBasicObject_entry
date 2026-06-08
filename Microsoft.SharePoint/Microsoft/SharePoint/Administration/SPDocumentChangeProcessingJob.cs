using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000812 RID: 2066
	[Guid("49d3a870-7f4c-438c-a0a4-fd33918e8f12")]
	internal abstract class SPDocumentChangeProcessingJob : SPContentDatabaseJobDefinition
	{
		// Token: 0x060054E2 RID: 21730 RVA: 0x0028FCB4 File Offset: 0x0028DEB4
		protected SPDocumentChangeProcessingJob()
		{
		}

		// Token: 0x060054E3 RID: 21731 RVA: 0x0028FCBC File Offset: 0x0028DEBC
		protected SPDocumentChangeProcessingJob(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
			this.m_uniqueTokenName = SPDocumentChangeProcessingJob.GetUniqueTokenName(base.GetType());
		}

		// Token: 0x170017CE RID: 6094
		// (get) Token: 0x060054E4 RID: 21732 RVA: 0x0028FCD7 File Offset: 0x0028DED7
		public sealed override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170017CF RID: 6095
		// (get) Token: 0x060054E5 RID: 21733 RVA: 0x0028FCDA File Offset: 0x0028DEDA
		public override string DisplayName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060054E6 RID: 21734
		protected abstract void Process(SPFileSlim doc);

		// Token: 0x060054E7 RID: 21735
		protected abstract SPChangeQuery CreateChangeQuery();

		// Token: 0x060054E8 RID: 21736
		internal abstract void OnError(SPContentDatabase database, Guid siteId, Guid docId, int histVersion, Exception ex);

		// Token: 0x060054E9 RID: 21737
		internal abstract void OnError(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, Exception ex);

		// Token: 0x060054EA RID: 21738 RVA: 0x0028FCDD File Offset: 0x0028DEDD
		internal virtual void OnDocProcessingStarting(SPContentDatabase database, Guid siteId, Guid docId, DateTime enqueueTime)
		{
		}

		// Token: 0x060054EB RID: 21739
		protected abstract SPSqlCommand CreateEnumerationQuery(SPContentDatabase database, Guid siteId, Guid parentId, Guid lastDocId, DateTime? maxTimeLastWritten);

		// Token: 0x060054EC RID: 21740
		protected abstract SPSqlCommand CreateCurrentFileStreamQuery(SPContentDatabase database, Guid siteId, Guid docId, DateTime maxTimeLastWritten);

		// Token: 0x060054ED RID: 21741
		protected abstract SPSqlCommand CreateHistoricalFileStreamQuery(SPContentDatabase database, Guid siteId, Guid docId, int lastHistVersion);

		// Token: 0x060054EE RID: 21742 RVA: 0x0028FCDF File Offset: 0x0028DEDF
		protected virtual bool CanExecute(SPContentDatabase db, SPJobState jobState)
		{
			return SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) && db.SupportsDocProcessTimerJobStorProcs && db.SupportsDocProcessTimerJobTVFs && !jobState.ShouldStop;
		}

		// Token: 0x060054EF RID: 21743 RVA: 0x0028FD04 File Offset: 0x0028DF04
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (!this.CanExecute(db, jobState))
			{
				return;
			}
			SPDocumentChangeProcessingJob.SPDocPageToken spdocPageToken = null;
			DateTime? dateTime = null;
			try
			{
				bool flag = !SPDocumentChangeProcessingJob.HighVolumeWriteKillSwitchActivated;
				if (flag)
				{
					spdocPageToken = SPDocumentChangeProcessingJob.GetRewoundJobToken(db, this.m_uniqueTokenName, out dateTime);
				}
				else
				{
					spdocPageToken = SPDocumentChangeProcessingJob.SPDocPageToken.Parse(db.GetDatabaseInformation(this.m_uniqueTokenName));
				}
				DateTime dateTime2 = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
				SortedSet<SPDocumentChangeProcessingJob.SPDocToProcess> sortedSet = null;
				bool flag2;
				do
				{
					flag2 = true;
					if (spdocPageToken.FolderEnumStack.Count != 0)
					{
						this.GetNextFolderBatch(db, ref spdocPageToken, out sortedSet);
					}
					else
					{
						this.GetNextChangeBatch(db, ref spdocPageToken, out sortedSet, out flag2);
						if (!flag2)
						{
							ULS.SendTraceTag(4257669U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[{0}] Up to date on changes in {1}", new object[]
							{
								base.GetType().FullName,
								db.Name
							});
						}
					}
					this.ProcessDocs(db, sortedSet);
				}
				while (DateTime.Now < dateTime2 && (flag2 || spdocPageToken.FolderEnumStack.Count != 0) && this.CanExecute(db, jobState));
				long num = 0L;
				if (flag2)
				{
					DateTime dateTime3 = DateTime.UtcNow;
					if (spdocPageToken.ChangeToken != null)
					{
						dateTime3 = spdocPageToken.ChangeToken.ChangeTime;
					}
					num = Convert.ToInt64((DateTime.UtcNow - dateTime3).TotalMinutes);
				}
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["Database"] = db.Name;
				dictionary["Job"] = this.m_uniqueTokenName;
				dictionary["LatencyMinutes"] = num;
				SPUserEngagement.WriteLog("IncrementalDBJobLatency", dictionary);
				if (flag)
				{
					SPDocumentChangeProcessingJob.SetJobToken(db, this.m_uniqueTokenName, spdocPageToken.ToString(), dateTime);
				}
				else
				{
					db.SetDatabaseInformation(this.m_uniqueTokenName, spdocPageToken.ToString());
				}
			}
			finally
			{
				ULS.SendTraceTag(4257670U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[{0}] Progress: {1} Goal: [{2}]", new object[]
				{
					base.GetType().FullName,
					spdocPageToken.ToProgressString(db),
					db.CurrentChangeToken.ToString()
				});
			}
		}

		// Token: 0x060054F0 RID: 21744 RVA: 0x0028FF30 File Offset: 0x0028E130
		internal static SPDocumentChangeProcessingJob.SPDocPageToken GetRewoundJobToken(SPContentDatabase db, string tokenName, out DateTime? rewindTime)
		{
			string jobToken = SPDocumentChangeProcessingJob.GetJobToken(db, tokenName, out rewindTime);
			SPDocumentChangeProcessingJob.SPDocPageToken spdocPageToken = SPDocumentChangeProcessingJob.SPDocPageToken.Parse(jobToken);
			if (rewindTime != null && (spdocPageToken.ChangeToken == null || rewindTime.Value < spdocPageToken.ChangeToken.ChangeTime))
			{
				spdocPageToken.ChangeToken = new SPChangeToken(SPChangeCollection.CollectionScope.ContentDB, db.Id, rewindTime.Value);
			}
			return spdocPageToken;
		}

		// Token: 0x060054F1 RID: 21745 RVA: 0x0028FF94 File Offset: 0x0028E194
		private static string GetJobToken(SPContentDatabase db, string tokenName, out DateTime? rewindTime)
		{
			string text = null;
			rewindTime = null;
			if (!SPDocumentChangeProcessingJob.HighVolumeWriteKillSwitchActivated && db.SupportsHighVolumeWriteSites)
			{
				SqlParameter sqlParameter;
				SqlParameter sqlParameter2;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDocChangeProcessingJobToken(tokenName, SPDocumentChangeProcessingJob.GetRewindPosTokenName(tokenName), out sqlParameter, out sqlParameter2))
				{
					db.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (sqlParameter.Value != DBNull.Value)
					{
						text = (string)sqlParameter.Value;
					}
					if (sqlParameter2.Value != DBNull.Value)
					{
						rewindTime = (DateTime?)sqlParameter2.Value;
					}
					return text;
				}
			}
			text = db.GetDatabaseInformation(tokenName);
			return text;
		}

		// Token: 0x060054F2 RID: 21746 RVA: 0x00290038 File Offset: 0x0028E238
		internal static void SetJobToken(SPContentDatabase db, string tokenName, string tokenValue, DateTime? rewindTimeToCheck)
		{
			if (!SPDocumentChangeProcessingJob.HighVolumeWriteKillSwitchActivated && db.SupportsHighVolumeWriteSites)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetDocChangeProcessingJobToken(tokenName, tokenValue, SPDocumentChangeProcessingJob.GetRewindPosTokenName(tokenName), rewindTimeToCheck))
				{
					db.SqlSession.ExecuteNonQuery(spsqlCommand);
					ULS.SendTraceTag(23593179U, ULSCat.msoulscat_WSS_General, (spsqlCommand.ReturnValue != 0) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "[{0}] SetDocChangeProcessingJobToken failed - Return value: [{1}]", new object[] { tokenName, spsqlCommand.ReturnValue });
					return;
				}
			}
			db.SetDatabaseInformation(tokenName, tokenValue);
		}

		// Token: 0x060054F3 RID: 21747 RVA: 0x002900D8 File Offset: 0x0028E2D8
		public DateTime GetLastProcessedFileDTM(SPContentDatabase db)
		{
			return SPDocumentChangeProcessingJob.GetLastProcessedFileDTMForToken(db, this.m_uniqueTokenName, DateTime.MinValue);
		}

		// Token: 0x060054F4 RID: 21748 RVA: 0x002900EC File Offset: 0x0028E2EC
		internal static DateTime GetLastProcessedFileDTMForToken(SPContentDatabase db, string tokenName, DateTime defaultValue)
		{
			if (db == null)
			{
				throw new ArgumentNullException("db");
			}
			DateTime? dateTime = null;
			SPDocumentChangeProcessingJob.SPDocPageToken rewoundJobToken = SPDocumentChangeProcessingJob.GetRewoundJobToken(db, tokenName, out dateTime);
			if (rewoundJobToken != null)
			{
				SPChangeToken changeToken = rewoundJobToken.ChangeToken;
				if (changeToken != null)
				{
					return changeToken.ChangeTime;
				}
			}
			return defaultValue;
		}

		// Token: 0x060054F5 RID: 21749 RVA: 0x0029013C File Offset: 0x0028E33C
		private void GetNextFolderBatch(SPContentDatabase db, ref SPDocumentChangeProcessingJob.SPDocPageToken token, out SortedSet<SPDocumentChangeProcessingJob.SPDocToProcess> docs)
		{
			docs = new SortedSet<SPDocumentChangeProcessingJob.SPDocToProcess>(new SPDocumentChangeProcessingJob.SPDocToProcessComparer());
			int num = 0;
			while ((long)num < base.FetchLimit && token.FolderEnumStack.Count > 0)
			{
				Tuple<Guid, Guid, Guid, Guid> tuple = token.FolderEnumStack.Pop();
				Guid item = tuple.Item1;
				Guid item2 = tuple.Item2;
				Guid item3 = tuple.Item3;
				Guid item4 = tuple.Item4;
				SPSqlRowset spsqlRowset = null;
				DateTime? dateTime = null;
				if (!SPFarm.CheckFlag(ServerDebugFlags.DisableMaxChangeTimeCheckForFolderScans) && token != null && token.ChangeToken != null)
				{
					dateTime = new DateTime?(token.ChangeToken.ChangeTime);
				}
				using (SPSqlCommand spsqlCommand = this.CreateEnumerationQuery(db, item, item3, item4, dateTime))
				{
					spsqlRowset = db.SqlSession.ExecuteReaderWithValues(spsqlCommand, CommandBehavior.SequentialAccess)[0];
					num += spsqlRowset.RowCount;
				}
				if (spsqlRowset.RowCount != 0)
				{
					for (int i = 0; i < spsqlRowset.RowCount; i++)
					{
						if (spsqlRowset.GetValue<bool>(i, 2))
						{
							token.FolderEnumStack.Push(new Tuple<Guid, Guid, Guid, Guid>(item, spsqlRowset.GetValue<Guid>(i, 0), spsqlRowset.GetValue<Guid>(i, 1), Guid.Empty));
						}
						else
						{
							this.AddToDocsToProcess(docs, new SPDocumentChangeProcessingJob.SPDocToProcess(item, spsqlRowset.GetValue<Guid>(i, 0), spsqlRowset.GetValue<Guid>(i, 1), dateTime ?? DateTime.MaxValue));
						}
					}
					token.FolderEnumStack.Push(new Tuple<Guid, Guid, Guid, Guid>(item, item2, item3, spsqlRowset.GetValue<Guid>(spsqlRowset.RowCount - 1, 1)));
				}
			}
		}

		// Token: 0x060054F6 RID: 21750 RVA: 0x002902F8 File Offset: 0x0028E4F8
		private static bool IsValidContainerChange(SPChangeType t)
		{
			return t == SPChangeType.Add || t == SPChangeType.Restore || t == SPChangeType.Rename || t == SPChangeType.MoveInto;
		}

		// Token: 0x060054F7 RID: 21751 RVA: 0x0029030C File Offset: 0x0028E50C
		private void GetNextChangeBatch(SPContentDatabase db, ref SPDocumentChangeProcessingJob.SPDocPageToken token, out SortedSet<SPDocumentChangeProcessingJob.SPDocToProcess> docs, out bool hasMoreChanges)
		{
			docs = new SortedSet<SPDocumentChangeProcessingJob.SPDocToProcess>(new SPDocumentChangeProcessingJob.SPDocToProcessComparer());
			SPChangeQuery spchangeQuery = this.CreateChangeQuery();
			if (token.ChangeToken != null)
			{
				spchangeQuery.ChangeTokenStart = token.ChangeToken;
			}
			else if (SPFarm.CheckFlag(ServerDebugFlags.StartAVSyncJobAtBeginningOfCL))
			{
				spchangeQuery.ChangeTokenStart = null;
			}
			else
			{
				spchangeQuery.ChangeTokenStart = (token.ChangeToken = db.CurrentChangeToken);
			}
			SPChangeCollection changes = db.GetChanges(spchangeQuery);
			hasMoreChanges = changes.Count != 0;
			foreach (object obj in changes)
			{
				SPChange spchange = (SPChange)obj;
				try
				{
					if (spchange is SPChangeSite)
					{
						if (SPDocumentChangeProcessingJob.IsValidContainerChange(spchange.ChangeType))
						{
							token.ChangeToken = spchange.ChangeToken;
							token.FolderEnumStack.Push(new Tuple<Guid, Guid, Guid, Guid>(spchange.SiteId, Guid.Empty, Guid.Empty, Guid.Empty));
							break;
						}
					}
					else if (spchange is SPChangeWeb)
					{
						if (SPDocumentChangeProcessingJob.IsValidContainerChange(spchange.ChangeType))
						{
							SPChangeWeb spchangeWeb = spchange as SPChangeWeb;
							token.ChangeToken = spchange.ChangeToken;
							token.FolderEnumStack.Push(new Tuple<Guid, Guid, Guid, Guid>(spchangeWeb.SiteId, spchangeWeb.Id, spchangeWeb.RootFolderId, Guid.Empty));
							break;
						}
					}
					else if (spchange is SPChangeList)
					{
						if (SPDocumentChangeProcessingJob.IsValidContainerChange(spchange.ChangeType))
						{
							SPChangeList spchangeList = spchange as SPChangeList;
							token.ChangeToken = spchange.ChangeToken;
							token.FolderEnumStack.Push(new Tuple<Guid, Guid, Guid, Guid>(spchangeList.SiteId, spchangeList.WebId, spchangeList.RootFolderId, Guid.Empty));
							break;
						}
					}
					else if (spchange is SPChangeItem)
					{
						SPChangeItem spchangeItem = spchange as SPChangeItem;
						if (spchangeItem.DocsType == SPFileSystemObjectType.File)
						{
							this.AddToDocsToProcess(docs, new SPDocumentChangeProcessingJob.SPDocToProcess(spchangeItem.SiteId, spchangeItem.WebId, spchangeItem.UniqueId, spchangeItem.ChangeToken.ChangeTime));
						}
						else if (spchangeItem.DocsType == SPFileSystemObjectType.Folder)
						{
							if (SPDocumentChangeProcessingJob.IsValidContainerChange(spchange.ChangeType))
							{
								token.ChangeToken = spchange.ChangeToken;
								token.FolderEnumStack.Push(new Tuple<Guid, Guid, Guid, Guid>(spchangeItem.SiteId, spchangeItem.WebId, spchangeItem.UniqueId, Guid.Empty));
								break;
							}
						}
						else
						{
							ULS.SendTraceTag(4257671U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "[{0}] Could not process change number {1} with type {2} on {3}", new object[]
							{
								base.GetType().FullName,
								spchange.ChangeNumber,
								spchange.ChangeType,
								db.Name
							});
						}
					}
					else if (spchange is SPChangeFolder)
					{
						if (SPDocumentChangeProcessingJob.IsValidContainerChange(spchange.ChangeType))
						{
							SPChangeFolder spchangeFolder = spchange as SPChangeFolder;
							token.ChangeToken = spchange.ChangeToken;
							token.FolderEnumStack.Push(new Tuple<Guid, Guid, Guid, Guid>(spchangeFolder.SiteId, spchangeFolder.WebId, spchangeFolder.UniqueId, Guid.Empty));
							break;
						}
					}
					else if (spchange is SPChangeFile)
					{
						SPChangeFile spchangeFile = spchange as SPChangeFile;
						this.AddToDocsToProcess(docs, new SPDocumentChangeProcessingJob.SPDocToProcess(spchangeFile.SiteId, spchangeFile.WebId, spchangeFile.UniqueId, spchangeFile.ChangeToken.ChangeTime));
					}
					else
					{
						ULS.SendTraceTag(4257672U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "[{0}] Could not process change number {1} with type {2} on {3}", new object[]
						{
							base.GetType().FullName,
							spchange.ChangeNumber,
							spchange.ChangeType,
							db.Name
						});
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4257673U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "[{0}] Could not process change number {1} on {2}. {3}", new object[]
					{
						base.GetType().FullName,
						spchange.ChangeNumber,
						db.Name,
						ex
					});
				}
				token.ChangeToken = spchange.ChangeToken;
			}
		}

		// Token: 0x060054F8 RID: 21752 RVA: 0x0029075C File Offset: 0x0028E95C
		private void ProcessDocs(SPContentDatabase database, SortedSet<SPDocumentChangeProcessingJob.SPDocToProcess> docs)
		{
			foreach (SPDocumentChangeProcessingJob.SPDocToProcess spdocToProcess in docs)
			{
				try
				{
					this.OnDocProcessingStarting(database, spdocToProcess.SiteId, spdocToProcess.DocId, spdocToProcess.ChangeTime);
					List<SPSqlRowset> list = null;
					using (SPSqlCommand spsqlCommand = this.CreateCurrentFileStreamQuery(database, spdocToProcess.SiteId, spdocToProcess.DocId, spdocToProcess.ChangeTime))
					{
						list = database.SqlSession.ExecuteReaderWithValues(spsqlCommand, CommandBehavior.SequentialAccess);
					}
					if (list[0].RowCount == 1)
					{
						string text = "/" + list[0].GetValue<string>(0, 0);
						for (int i = 0; i < list[1].RowCount; i++)
						{
							byte value = list[1].GetValue<byte>(i, 0);
							try
							{
								SPFileSlim spfileSlim = new SPFileSlim(database.Name, spdocToProcess.SiteId, spdocToProcess.DocId, text, (SPFileLevel)value, 0);
								this.Process(spfileSlim);
							}
							catch (Exception ex)
							{
								this.OnError(database, spdocToProcess.SiteId, spdocToProcess.DocId, (SPFileLevel)value, ex);
							}
						}
						int num = 0;
						for (;;)
						{
							using (SPSqlCommand spsqlCommand2 = this.CreateHistoricalFileStreamQuery(database, spdocToProcess.SiteId, spdocToProcess.DocId, num))
							{
								list = database.SqlSession.ExecuteReaderWithValues(spsqlCommand2, CommandBehavior.SequentialAccess);
							}
							if (list[0].RowCount == 0)
							{
								break;
							}
							for (int j = 0; j < list[0].RowCount; j++)
							{
								int value2 = list[0].GetValue<int>(j, 0);
								try
								{
									SPFileSlim spfileSlim2 = new SPFileSlim(database.Name, spdocToProcess.SiteId, spdocToProcess.DocId, text, (SPFileLevel)0, value2);
									this.Process(spfileSlim2);
								}
								catch (Exception ex2)
								{
									this.OnError(database, spdocToProcess.SiteId, spdocToProcess.DocId, value2, ex2);
								}
							}
							num = list[0].GetValue<int>(list[0].RowCount - 1, 0);
						}
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(4257677U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "[{0}] Could not process doc ({1}, {2}, {3}) on {4}. {5}", new object[]
					{
						base.GetType().FullName,
						spdocToProcess.SiteId,
						spdocToProcess.WebId,
						spdocToProcess.DocId,
						database.Name,
						ex3
					});
				}
			}
		}

		// Token: 0x060054F9 RID: 21753 RVA: 0x00290A70 File Offset: 0x0028EC70
		private void AddToDocsToProcess(SortedSet<SPDocumentChangeProcessingJob.SPDocToProcess> docs, SPDocumentChangeProcessingJob.SPDocToProcess doc)
		{
			foreach (SPDocumentChangeProcessingJob.SPDocToProcess spdocToProcess in docs)
			{
				if (spdocToProcess.SiteId == doc.SiteId && spdocToProcess.DocId == doc.DocId && spdocToProcess.ChangeTime < doc.ChangeTime)
				{
					spdocToProcess.ChangeTime = doc.ChangeTime;
					return;
				}
			}
			docs.Add(doc);
		}

		// Token: 0x060054FA RID: 21754 RVA: 0x00290B08 File Offset: 0x0028ED08
		internal static void FixChangeToken<T>(SPContentDatabase database) where T : SPDocumentChangeProcessingJob
		{
			if (database == null)
			{
				throw new ArgumentNullException("database");
			}
			string uniqueTokenName = SPDocumentChangeProcessingJob.GetUniqueTokenName<T>();
			if (!SPDocumentChangeProcessingJob.HighVolumeWriteKillSwitchActivated)
			{
				DateTime? dateTime = null;
				SPDocumentChangeProcessingJob.SPDocPageToken rewoundJobToken = SPDocumentChangeProcessingJob.GetRewoundJobToken(database, uniqueTokenName, out dateTime);
				if (rewoundJobToken == null)
				{
					return;
				}
				SPChangeToken spchangeToken = rewoundJobToken.ChangeToken;
				if (spchangeToken == null || spchangeToken.ScopeId == database.Id)
				{
					return;
				}
				spchangeToken = new SPChangeToken(1, spchangeToken.Scope, database.Id, spchangeToken.ChangeNumber, spchangeToken.ChangeTime);
				rewoundJobToken.ChangeToken = spchangeToken;
				SPDocumentChangeProcessingJob.SetJobToken(database, uniqueTokenName, rewoundJobToken.ToString(), dateTime);
				return;
			}
			else
			{
				string databaseInformation = database.GetDatabaseInformation(uniqueTokenName);
				if (string.IsNullOrEmpty(databaseInformation))
				{
					return;
				}
				SPDocumentChangeProcessingJob.SPDocPageToken spdocPageToken = SPDocumentChangeProcessingJob.SPDocPageToken.Parse(databaseInformation);
				if (spdocPageToken.ChangeToken.ScopeId == database.Id)
				{
					return;
				}
				SPChangeToken spchangeToken2 = spdocPageToken.ChangeToken;
				spchangeToken2 = new SPChangeToken(1, spchangeToken2.Scope, database.Id, spchangeToken2.ChangeNumber, spchangeToken2.ChangeTime);
				spdocPageToken.ChangeToken = spchangeToken2;
				database.SetDatabaseInformation(uniqueTokenName, spdocPageToken.ToString());
				return;
			}
		}

		// Token: 0x170017D0 RID: 6096
		// (get) Token: 0x060054FB RID: 21755 RVA: 0x00290C1E File Offset: 0x0028EE1E
		internal static bool HighVolumeWriteKillSwitchActivated
		{
			get
			{
				return SPKillSwitch.IsActivated(SPDocumentChangeProcessingJob.HighVolumeWriteKillSwitchId, "6/5/2017", "SNAP_HighVolumeWriteSites");
			}
		}

		// Token: 0x060054FC RID: 21756 RVA: 0x00290C34 File Offset: 0x0028EE34
		internal static void OnSiteFlags2Changed(SPContentDatabase db, SPSite.SiteFlags2Field bitFieldSet, SPSite.SiteFlags2Field bitMask)
		{
			if (SPDocumentChangeProcessingJob.HighVolumeWriteKillSwitchActivated)
			{
				return;
			}
			if (db == null)
			{
				throw new ArgumentNullException("db");
			}
			if ((bitMask & SPSite.SiteFlags2Field.HighWriteVolume) == (SPSite.SiteFlags2Field)0L)
			{
				return;
			}
			if (!db.SupportsHighVolumeWriteSites)
			{
				throw new NotSupportedException();
			}
			Type type = typeof(SPHighVolumeWriteAntivirusIncJob);
			Type type2 = typeof(SPAntivirusScanningChangeJob);
			if ((bitFieldSet & SPSite.SiteFlags2Field.HighWriteVolume) == (SPSite.SiteFlags2Field)0L)
			{
				type = typeof(SPAntivirusScanningChangeJob);
				type2 = typeof(SPHighVolumeWriteAntivirusIncJob);
			}
			SPDocumentChangeProcessingJob.RewindJobProgress(db, SPDocumentChangeProcessingJob.GetUniqueTokenName(type), SPDocumentChangeProcessingJob.GetUniqueTokenName(type2));
		}

		// Token: 0x060054FD RID: 21757 RVA: 0x00290CC4 File Offset: 0x0028EEC4
		internal static void RewindJobProgress(SPContentDatabase database, string modifyJobTokenName, string rewindPosJobTokenName)
		{
			DateTime? dateTime = null;
			SPDocumentChangeProcessingJob.SPDocPageToken rewoundJobToken = SPDocumentChangeProcessingJob.GetRewoundJobToken(database, rewindPosJobTokenName, out dateTime);
			if (rewoundJobToken.ChangeToken == null)
			{
				ULS.SendTraceTag(23593181U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RewindPosJobType Token [{0}] does not exist. No changes to job tokens.", new object[] { rewindPosJobTokenName });
				return;
			}
			SPDocumentChangeProcessingJob.SPDocPageToken rewoundJobToken2 = SPDocumentChangeProcessingJob.GetRewoundJobToken(database, modifyJobTokenName, out dateTime);
			if (rewoundJobToken2.ChangeToken == null || rewoundJobToken2.ChangeToken.ChangeTime > rewoundJobToken.ChangeToken.ChangeTime)
			{
				string rewindPosTokenName = SPDocumentChangeProcessingJob.GetRewindPosTokenName(modifyJobTokenName);
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetDocChangeProcessingJobRewindPos(rewindPosTokenName, new DateTime?(rewoundJobToken.ChangeToken.ChangeTime)))
				{
					database.SqlSession.ExecuteNonQuery(spsqlCommand);
					ULS.SendTraceTag(23593182U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Token [{0}] set to [{1}]. ReturnValue:[{2}]", new object[]
					{
						rewindPosTokenName,
						rewoundJobToken.ChangeToken.ChangeTime,
						spsqlCommand.ReturnValue
					});
				}
			}
		}

		// Token: 0x060054FE RID: 21758 RVA: 0x00290DE8 File Offset: 0x0028EFE8
		internal static string GetRewindPosTokenName(string uniqueTokenName)
		{
			return uniqueTokenName + "RewindPos";
		}

		// Token: 0x060054FF RID: 21759 RVA: 0x00290DF5 File Offset: 0x0028EFF5
		internal static string GetUniqueTokenName<T>() where T : SPDocumentChangeProcessingJob
		{
			return SPDocumentChangeProcessingJob.GetUniqueTokenName(typeof(T));
		}

		// Token: 0x06005500 RID: 21760 RVA: 0x00290E06 File Offset: 0x0028F006
		private static string GetUniqueTokenName(Type t)
		{
			return t.Name + "_Token";
		}

		// Token: 0x04003422 RID: 13346
		[Persisted]
		private string m_uniqueTokenName;

		// Token: 0x04003423 RID: 13347
		private static readonly Guid HighVolumeWriteKillSwitchId = new Guid("7a202b48-93c9-4a6b-ad01-3515c01a7050");

		// Token: 0x02000813 RID: 2067
		[Serializable]
		internal class SPDocPageToken
		{
			// Token: 0x170017D1 RID: 6097
			// (get) Token: 0x06005502 RID: 21762 RVA: 0x00290E29 File Offset: 0x0028F029
			public Stack<Tuple<Guid, Guid, Guid, Guid>> FolderEnumStack
			{
				get
				{
					return this.m_folderPageStack;
				}
			}

			// Token: 0x170017D2 RID: 6098
			// (get) Token: 0x06005503 RID: 21763 RVA: 0x00290E31 File Offset: 0x0028F031
			// (set) Token: 0x06005504 RID: 21764 RVA: 0x00290E39 File Offset: 0x0028F039
			public SPChangeToken ChangeToken { get; set; }

			// Token: 0x06005505 RID: 21765 RVA: 0x00290E42 File Offset: 0x0028F042
			internal SPDocPageToken()
			{
			}

			// Token: 0x06005506 RID: 21766 RVA: 0x00290E58 File Offset: 0x0028F058
			public static SPDocumentChangeProcessingJob.SPDocPageToken Parse(string str)
			{
				if (str == null)
				{
					return new SPDocumentChangeProcessingJob.SPDocPageToken();
				}
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				SPDocumentChangeProcessingJob.SPDocPageToken spdocPageToken;
				using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(str)))
				{
					memoryStream.Position = 0L;
					spdocPageToken = (SPDocumentChangeProcessingJob.SPDocPageToken)binaryFormatter.Deserialize(memoryStream);
				}
				return spdocPageToken;
			}

			// Token: 0x06005507 RID: 21767 RVA: 0x00290EB4 File Offset: 0x0028F0B4
			public string ToProgressString(SPContentDatabase db)
			{
				if (this.ChangeToken == null)
				{
					return string.Format(CultureInfo.InvariantCulture, "[CorrelationId={0}][DB={1}]STARTING", new object[]
					{
						ULS.CorrelationGetVisibleID(),
						db.Name
					});
				}
				return string.Format(CultureInfo.InvariantCulture, "[CorrelationId={0}][DB={1}][Token={2}]", new object[]
				{
					ULS.CorrelationGetVisibleID(),
					db.Name,
					this.ChangeToken
				});
			}

			// Token: 0x06005508 RID: 21768 RVA: 0x00290F34 File Offset: 0x0028F134
			public override string ToString()
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				string text;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					binaryFormatter.Serialize(memoryStream, this);
					text = Convert.ToBase64String(memoryStream.ToArray());
				}
				return text;
			}

			// Token: 0x04003424 RID: 13348
			private Stack<Tuple<Guid, Guid, Guid, Guid>> m_folderPageStack = new Stack<Tuple<Guid, Guid, Guid, Guid>>();
		}

		// Token: 0x02000814 RID: 2068
		private class SPDocToProcess
		{
			// Token: 0x170017D3 RID: 6099
			// (get) Token: 0x06005509 RID: 21769 RVA: 0x00290F80 File Offset: 0x0028F180
			// (set) Token: 0x0600550A RID: 21770 RVA: 0x00290F88 File Offset: 0x0028F188
			public DateTime ChangeTime
			{
				get
				{
					return this.m_changedUTCTime;
				}
				internal set
				{
					this.m_changedUTCTime = value;
				}
			}

			// Token: 0x170017D4 RID: 6100
			// (get) Token: 0x0600550B RID: 21771 RVA: 0x00290F91 File Offset: 0x0028F191
			public Guid SiteId
			{
				get
				{
					return this.m_siteId;
				}
			}

			// Token: 0x170017D5 RID: 6101
			// (get) Token: 0x0600550C RID: 21772 RVA: 0x00290F99 File Offset: 0x0028F199
			public Guid WebId
			{
				get
				{
					return this.m_webId;
				}
			}

			// Token: 0x170017D6 RID: 6102
			// (get) Token: 0x0600550D RID: 21773 RVA: 0x00290FA1 File Offset: 0x0028F1A1
			public Guid DocId
			{
				get
				{
					return this.m_docId;
				}
			}

			// Token: 0x0600550E RID: 21774 RVA: 0x00290FA9 File Offset: 0x0028F1A9
			public SPDocToProcess(Guid siteId, Guid webId, Guid docId, DateTime changedTimeUTC)
			{
				this.m_changedUTCTime = changedTimeUTC;
				this.m_siteId = siteId;
				this.m_webId = webId;
				this.m_docId = docId;
			}

			// Token: 0x04003426 RID: 13350
			private Guid m_siteId;

			// Token: 0x04003427 RID: 13351
			private Guid m_webId;

			// Token: 0x04003428 RID: 13352
			private Guid m_docId;

			// Token: 0x04003429 RID: 13353
			private DateTime m_changedUTCTime = DateTime.MaxValue;
		}

		// Token: 0x02000815 RID: 2069
		private class SPDocToProcessComparer : Comparer<SPDocumentChangeProcessingJob.SPDocToProcess>
		{
			// Token: 0x0600550F RID: 21775 RVA: 0x00290FDC File Offset: 0x0028F1DC
			public override int Compare(SPDocumentChangeProcessingJob.SPDocToProcess doc1, SPDocumentChangeProcessingJob.SPDocToProcess doc2)
			{
				int num = doc1.SiteId.CompareTo(doc2.SiteId);
				if (num != 0)
				{
					return num;
				}
				num = doc1.WebId.CompareTo(doc2.WebId);
				if (num != 0)
				{
					return num;
				}
				return doc1.DocId.CompareTo(doc2.DocId);
			}
		}
	}
}
