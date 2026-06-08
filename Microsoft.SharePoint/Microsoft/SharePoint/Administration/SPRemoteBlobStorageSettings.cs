using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore;
using AzureJobs.RemoteFunctions;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.RBSWrapper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000996 RID: 2454
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRemoteBlobStorageSettings : SPAutoSerializingObject
	{
		// Token: 0x17001CD0 RID: 7376
		// (get) Token: 0x0600658F RID: 25999 RVA: 0x002FD0E0 File Offset: 0x002FB2E0
		private bool IsMissingNetworkOffPeakData
		{
			get
			{
				return this.NetworkOffPeakStartTimeUtc == default(DateTime) || this.NetworkOffPeakStartTimeUtc == default(DateTime);
			}
		}

		// Token: 0x06006590 RID: 26000 RVA: 0x002FD11C File Offset: 0x002FB31C
		public SPRemoteBlobStorageSettings()
		{
			this.m_thisRefreshed = this;
			if (SPFarm.Local != null && SPFarm.Local.InitializationSettings != null)
			{
				this.NetworkOffPeakStartTimeUtc = DateTime.SpecifyKind(SPFarm.Local.InitializationSettings.GetValue<DateTime>("NetworkOffPeakStartTimeUtc"), DateTimeKind.Utc);
				this.NetworkOffPeakEndTimeUtc = DateTime.SpecifyKind(SPFarm.Local.InitializationSettings.GetValue<DateTime>("NetworkOffPeakEndTimeUtc"), DateTimeKind.Utc);
			}
		}

		// Token: 0x17001CD1 RID: 7377
		// (get) Token: 0x06006591 RID: 26001 RVA: 0x002FD1C0 File Offset: 0x002FB3C0
		private bool InstalledAtLastCheck
		{
			get
			{
				return this.m_thisRefreshed.m_fInstalled && SqlRemoteBlobsAssembly.Installed;
			}
		}

		// Token: 0x17001CD2 RID: 7378
		// (get) Token: 0x06006592 RID: 26002 RVA: 0x002FD1D8 File Offset: 0x002FB3D8
		public bool Enabled
		{
			get
			{
				return this.InstalledAtLastCheck && (this.RbsCollectionId.Valid || this.m_thisRefreshed.m_fEnabled);
			}
		}

		// Token: 0x17001CD3 RID: 7379
		// (get) Token: 0x06006593 RID: 26003 RVA: 0x002FD20C File Offset: 0x002FB40C
		internal static bool AbsEnabled
		{
			get
			{
				return AbsHostServices.GetCurrentContentAbsStore() != null;
			}
		}

		// Token: 0x06006594 RID: 26004 RVA: 0x002FD21C File Offset: 0x002FB41C
		public bool Installed()
		{
			SqlRemoteBlobSession sqlRemoteBlobSession = new SqlRemoteBlobSession(this.m_cdb.SqlSession);
			bool flag = sqlRemoteBlobSession.CheckRbsInstalled();
			if (flag != this.m_thisRefreshed.m_fInstalled)
			{
				this.m_thisRefreshed.m_fInstalled = flag;
				this.UpdateAndRefresh();
			}
			return flag;
		}

		// Token: 0x06006595 RID: 26005 RVA: 0x002FD264 File Offset: 0x002FB464
		public void Enable()
		{
			try
			{
				SqlRemoteBlobSession sqlRemoteBlobSession = new SqlRemoteBlobSession(this.m_cdb.SqlSession);
				this.VerifyInstalled();
				if (sqlRemoteBlobSession.Enable())
				{
					this.m_thisRefreshed.m_fEnabled = true;
					this.m_cdb.RbsEnabled = true;
					this.UpdateAndRefresh();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1701868597U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Remote Blob Storage was not enabled: {0}", new object[] { ex.Message });
				throw;
			}
			ULS.SendTraceTag(1701868598U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Remote Blob Storage enabled");
		}

		// Token: 0x06006596 RID: 26006 RVA: 0x002FD300 File Offset: 0x002FB500
		public void Disable()
		{
			try
			{
				bool flag = false;
				SqlRemoteBlobSession sqlRemoteBlobSession = new SqlRemoteBlobSession(this.m_cdb.SqlSession);
				if (this.RbsCollectionId.Valid)
				{
					try
					{
						sqlRemoteBlobSession.DeleteRbsCollection(this.RbsCollectionId.Id, true);
					}
					catch (ArgumentException ex)
					{
						ULS.SendTraceTag(963262309U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to delete SqlRemoteBlobCollectionManager with id={0} due to exception {1}. Assuming the collection has already been deleted.", new object[]
						{
							this.RbsCollectionId.Id,
							ex.Message
						});
					}
					catch (InvalidOperationException)
					{
						throw;
					}
					this.m_thisRefreshed.m_rbscolid = 0;
					this.m_cdb.RemoteBlobStoreCollectionId = 0;
					flag = true;
				}
				if (this.m_thisRefreshed.m_fEnabled)
				{
					this.m_thisRefreshed.m_fEnabled = false;
					this.m_cdb.RbsEnabled = false;
					flag = true;
				}
				if (flag)
				{
					this.UpdateAndRefresh();
				}
				sqlRemoteBlobSession.Disable();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1701868599U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Remote Blob Storage was not disabled: {0}", new object[] { ex2.Message });
				throw;
			}
			ULS.SendTraceTag(1701868600U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Remote Blob Storage Disabled");
		}

		// Token: 0x06006597 RID: 26007 RVA: 0x002FD450 File Offset: 0x002FB650
		public void Migrate()
		{
			if (this.Enabled && !string.IsNullOrEmpty(this.ActiveProviderName))
			{
				this.MigrateToRemoteStorage();
				return;
			}
			this.MigrateToInlineStorage();
		}

		// Token: 0x06006598 RID: 26008 RVA: 0x002FD474 File Offset: 0x002FB674
		public void SetActiveProviderName(string providerName)
		{
			if (!string.IsNullOrEmpty(providerName))
			{
				this.VerifyInstalled();
			}
			else
			{
				providerName = null;
			}
			this.m_thisRefreshed.m_providerName = providerName;
			this.m_cdb.RemoteBlobStoreProviderName = this.m_thisRefreshed.m_providerName;
			this.UpdateAndRefresh();
		}

		// Token: 0x17001CD4 RID: 7380
		// (get) Token: 0x06006599 RID: 26009 RVA: 0x002FD4B1 File Offset: 0x002FB6B1
		public string ActiveProviderName
		{
			get
			{
				if (!this.InstalledAtLastCheck)
				{
					return null;
				}
				return this.m_thisRefreshed.m_providerName;
			}
		}

		// Token: 0x0600659A RID: 26010 RVA: 0x002FD4C8 File Offset: 0x002FB6C8
		public IList<string> GetProviderNames()
		{
			this.VerifyInstalled();
			SqlRemoteBlobSession sqlRemoteBlobSession = new SqlRemoteBlobSession(this.m_cdb.SqlSession);
			return sqlRemoteBlobSession.ListProviders();
		}

		// Token: 0x17001CD5 RID: 7381
		// (get) Token: 0x0600659B RID: 26011 RVA: 0x002FD4F2 File Offset: 0x002FB6F2
		// (set) Token: 0x0600659C RID: 26012 RVA: 0x002FD4FF File Offset: 0x002FB6FF
		public long MinimumBlobStorageSize
		{
			get
			{
				return this.m_thisRefreshed.m_cbMinimumBlobStorageSize;
			}
			set
			{
				if (value < 0L)
				{
					throw SPUtility.GetStandardArgumentException("MinimumBlobStorageSize");
				}
				this.m_thisRefreshed.m_cbMinimumBlobStorageSize = value;
			}
		}

		// Token: 0x0600659D RID: 26013 RVA: 0x002FD51D File Offset: 0x002FB71D
		internal void SetContentDatabase(SPContentDatabase cdb)
		{
			this.m_cdb = cdb;
		}

		// Token: 0x17001CD6 RID: 7382
		// (get) Token: 0x0600659E RID: 26014 RVA: 0x002FD526 File Offset: 0x002FB726
		internal SPRbsCollectionId RbsCollectionId
		{
			get
			{
				return new SPRbsCollectionId(this.m_thisRefreshed.m_rbscolid);
			}
		}

		// Token: 0x0600659F RID: 26015 RVA: 0x002FD538 File Offset: 0x002FB738
		private void MigrateToRemoteStorage()
		{
			this.MigrateSiteToStorage(ContentStorage.Rbs);
		}

		// Token: 0x060065A0 RID: 26016 RVA: 0x002FD541 File Offset: 0x002FB741
		private void MigrateToInlineStorage()
		{
			this.MigrateSiteToStorage(ContentStorage.Inline);
		}

		// Token: 0x060065A1 RID: 26017 RVA: 0x002FD54A File Offset: 0x002FB74A
		private void MigrateSiteToStorage(ContentStorage toStorage)
		{
			this.MigrateRecordsToStorage(SPStreamRecordType.DocStream, toStorage);
		}

		// Token: 0x060065A2 RID: 26018 RVA: 0x002FD554 File Offset: 0x002FB754
		internal void ValidateABSLocators(BlobStore absStore, SPContentDatabase contentDB, int numberOfBatches, int batchSize, SPJobState jobState, out long totalBlobsProcessed, out long totalBlobsFailedVerification, out bool finishedScan)
		{
			bool flag = true;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			totalBlobsProcessed = 0L;
			totalBlobsFailedVerification = 0L;
			finishedScan = false;
			long num = 0L;
			long num2 = 0L;
			DateTime utcNow = DateTime.UtcNow;
			string text = string.Format(CultureInfo.InvariantCulture, "___{0}{1}%", new object[] { ";", absStore.LocatorPrefix });
			ULS.SendTraceTag(19714711U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "We are using a filter of {0} to look for mismatched AbsLocators", new object[] { text });
			if (!SPKillSwitch.IsActivated(new Guid("1875d959-533a-42a7-9de8-adc7cb8b01ab"), "9/29/2017", "Validate SiteKeys."))
			{
				SPRemoteBlobStorageSettings.ValidateABSSiteKeyLocators(absStore, contentDB, text, out num, out num2);
				totalBlobsProcessed += num;
				totalBlobsFailedVerification += num2;
			}
			SqlSession sqlSession = contentDB.SqlSession;
			if (sqlSession.MinimumCommandTimeout == 0 || sqlSession.MinimumCommandTimeout > 120)
			{
				sqlSession = new SqlSession(sqlSession);
				sqlSession.MinimumCommandTimeout = 120;
			}
			HashSet<Guid> hashSet = new HashSet<Guid>();
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			byte b = 0;
			long num3 = 0L;
			int num4 = 0;
			while (num4 < numberOfBatches && flag && (jobState == null || !jobState.ShouldStop))
			{
				if (jobState != null && !SPContentDatabaseLockManager.CanProcessContentDatabase(contentDB))
				{
					ULS.SendTraceTag(19714715U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Database is marked that it can't be proccessed by timer job.");
					break;
				}
				ValidateBlobsFixMode absValidateBlobsFixMode = this.GetAbsValidateBlobsFixMode(contentDB);
				if (absValidateBlobsFixMode == ValidateBlobsFixMode.None)
				{
					ULS.SendTraceTag(36501395U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Database has ValidateBlobsFixMode.None set. It can't be proccessed by timer job.");
					break;
				}
				using (new SPMonitoredScope("Scaning for ABS Blobs to re-map ABSLocator"))
				{
					SPStoredProceduresContent.tvpABSStreamDataWithLocator tvpABSStreamDataWithLocator;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateABSLocatorIdForDocStreams(out tvpABSStreamDataWithLocator))
					{
						using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_GetDocStreamsForABSLocatorChangeFullScan(new int?(batchSize), new Guid?(guid), new Guid?(guid2), new byte?(b), new long?(num3), text, new bool?(true)))
						{
							object[] array = this.ProcessAbsLocatorChanges(absStore, contentDB, sqlSession, spsqlCommand2, spsqlCommand, tvpABSStreamDataWithLocator, absValidateBlobsFixMode, out num, out num2, out flag2, out flag4, hashSet);
							if (flag2)
							{
								flag3 = true;
							}
							if (array == null)
							{
								flag = false;
							}
							else
							{
								guid = (Guid)array[2];
								guid2 = (Guid)array[1];
								num3 = (long)array[4];
								b = (byte)array[3];
							}
							totalBlobsFailedVerification += num2;
							totalBlobsProcessed += num;
						}
					}
				}
				ULS.SendTraceTag(19714716U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "We processed {0} blobs, and {1} had errors.", new object[] { num, num2 });
				if (totalBlobsFailedVerification > 100L)
				{
					ULS.SendTraceTag(22053698U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "We had {0} failures in this run, but we are ignoring them.", new object[] { totalBlobsFailedVerification });
				}
				num4++;
			}
			if (!flag && !flag4)
			{
				if (flag3)
				{
					ULS.SendTraceTag(19714718U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "We found a null abslocatorId on database {0} so we set the next time to use clusterindex to ", new object[]
					{
						contentDB.Name,
						DateTime.UtcNow.AddDays(1.0)
					});
				}
				else
				{
					finishedScan = true;
					ULS.SendTraceTag(23388386U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "We finished looking for blobs in incorrect location on database {0} ", new object[] { contentDB.Name });
				}
			}
			if (!flag4)
			{
				if (totalBlobsProcessed == 0L && !flag)
				{
					contentDB.AbsLastCleanRunForValidateBlobs = DateTime.UtcNow;
				}
				else
				{
					ULS.SendTraceTag(23388387U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "We had processed {0} blobs, [MoreBlob:{1}] on database {2}", new object[] { totalBlobsProcessed, flag, contentDB.Name });
					contentDB.AbsLastCleanRunForValidateBlobs = DateTime.MaxValue;
				}
			}
			if (hashSet.Count != 0)
			{
				SPRemoteBlobStorageSettings.CreateSiteEncryptionWorkItems(contentDB, hashSet);
			}
		}

		// Token: 0x060065A3 RID: 26019 RVA: 0x002FD93C File Offset: 0x002FBB3C
		private static void ValidateABSSiteKeyLocators(BlobStore absStore, SPContentDatabase contentDB, string absLocationIdFilter, out long siteKeysProcessed, out long siteKeysFailed)
		{
			siteKeysProcessed = 0L;
			siteKeysFailed = 0L;
			if (!contentDB.SupportsNewSiteKeyLocatorSprocs)
			{
				return;
			}
			Dictionary<string, List<Tuple<SPRemoteBlobStorageSettings.AbsSiteKeyLocatorInfo, AbsBlobInfo>>> dictionary = new Dictionary<string, List<Tuple<SPRemoteBlobStorageSettings.AbsSiteKeyLocatorInfo, AbsBlobInfo>>>();
			using (new SPMonitoredScope("Scaning for SiteKey Blobs Blobs to re-map ABSLocator"))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetAbsSiteKeysForAbsLocatorChange(absLocationIdFilter))
				{
					using (SqlDataReader sqlDataReader = contentDB.SqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							Guid guid = (Guid)sqlDataReader["Id"];
							if (sqlDataReader["AbsSiteKeyConfigLocator"] == DBNull.Value)
							{
								ULS.SendTraceTag(25260442U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Site {0} had a null sitekey config locator. not processing.", new object[] { guid });
							}
							else
							{
								byte[] array = (byte[])sqlDataReader["AbsSiteKeyConfigLocator"];
								string text = ((sqlDataReader["AbsSiteKeyLocatorLocationId"] == DBNull.Value) ? null : ((string)sqlDataReader["AbsSiteKeyLocatorLocationId"]));
								SPRemoteBlobStorageSettings.AbsSiteKeyLocatorInfo absSiteKeyLocatorInfo = new SPRemoteBlobStorageSettings.AbsSiteKeyLocatorInfo(guid, array, text);
								Tuple<List<Uri>, List<Uri>> temporaryReadCredentialsFromDatabase = AbsHostServices.GetTemporaryReadCredentialsFromDatabase(contentDB, guid.ToString(), text);
								AbsBlobInfo absBlobInfo = AbsBlobInfo.ForValidate<SiteKeyConfig>(array, text, temporaryReadCredentialsFromDatabase.Item1, temporaryReadCredentialsFromDatabase.Item2);
								if (!dictionary.ContainsKey(absBlobInfo.Partition))
								{
									dictionary.Add(absBlobInfo.Partition, new List<Tuple<SPRemoteBlobStorageSettings.AbsSiteKeyLocatorInfo, AbsBlobInfo>>());
								}
								dictionary[absBlobInfo.Partition].Add(new Tuple<SPRemoteBlobStorageSettings.AbsSiteKeyLocatorInfo, AbsBlobInfo>(absSiteKeyLocatorInfo, absBlobInfo));
								siteKeysProcessed += 1L;
							}
						}
					}
				}
			}
			if (siteKeysProcessed == 0L)
			{
				return;
			}
			using (new SPMonitoredScope("Validating the site key blob is in the correct location"))
			{
				Guid guid2 = ULS.CorrelationGetVisibleID();
				foreach (string text2 in dictionary.Keys)
				{
					List<AbsBlobInfo> list = new List<AbsBlobInfo>();
					foreach (Tuple<SPRemoteBlobStorageSettings.AbsSiteKeyLocatorInfo, AbsBlobInfo> tuple in dictionary[text2])
					{
						list.Add(tuple.Item2);
					}
					using (AbsHostServices.CreateAbsMetricsProvider(guid2, text2))
					{
						absStore.ValidateBlobs(text2, list, new RequestInfo(AbsHostServices.Instance.GetRequestConditions(), guid2)
						{
							RequestConditions = 
							{
								NonLocalBlobAccessMode = ValidateBlobsFixMode.DownloadAndUploadBlobsToSameContainerIndex,
								UseSpeculativeBlobNotFoundForValidation = false
							}
						});
					}
				}
			}
			using (new SPMonitoredScope("Updating the site key blob if validation was successful"))
			{
				foreach (string text3 in dictionary.Keys)
				{
					foreach (Tuple<SPRemoteBlobStorageSettings.AbsSiteKeyLocatorInfo, AbsBlobInfo> tuple2 in dictionary[text3])
					{
						if (tuple2.Item2.Result.ErrorCode != ErrorCodes.Nil)
						{
							string text4 = string.Format(CultureInfo.InvariantCulture, "[Site={0}] failed to validate site key locator", new object[] { tuple2.Item1.SiteId });
							ULS.SendTraceTag(25260443U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, text4);
							AbsHostServices.Instance.RaiseEscalation("AbsSiteKeyLocatorValidationFailed", "AbsSiteKeyLocatorValidationFailed", text4, new Dictionary<string, string>
							{
								{ "Database", contentDB.Name },
								{
									"Site",
									tuple2.Item1.SiteId.ToString()
								},
								{
									"BlobInfo",
									tuple2.Item2.ExtendedInfoForLog
								},
								{
									"DocInfo_AbsLocatorId",
									tuple2.Item1.AbsLocatorId
								},
								{
									"ResultBlobInfo_AbsLocatorId",
									tuple2.Item2.AbsLocatorId
								}
							});
						}
						else
						{
							ULS.SendTraceTag(25260444U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Site {0} validated site key locator and new locatorid is {1}", new object[]
							{
								tuple2.Item1.SiteId,
								tuple2.Item2.AbsLocatorId
							});
							using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_UpdateAbsSiteKeysForAbsLocatorLocationId(new Guid?(tuple2.Item1.SiteId), tuple2.Item2.AbsLocatorId, tuple2.Item1.LocatorBytes))
							{
								contentDB.SqlSession.ExecuteNonQuery(spsqlCommand2);
							}
						}
					}
				}
			}
		}

		// Token: 0x060065A4 RID: 26020 RVA: 0x002FDEEC File Offset: 0x002FC0EC
		private static void CreateSiteEncryptionWorkItems(SPContentDatabase contentDB, IEnumerable<Guid> siteIdLocatorsUpdated)
		{
			Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>();
			foreach (Guid guid in siteIdLocatorsUpdated)
			{
				bool flag = AbsHostServices.Instance.IsSiteBYOKEnabled(guid);
				if (flag)
				{
					ULS.SendTraceTag(22836188U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "We updated some Abs locators on [Database={0}] [SiteId={1}] so we will trigger encryption job", new object[] { contentDB.Name, guid });
					Guid fundamentalSiteId = AbsHostServices.GetFundamentalSiteId(guid);
					if (!dictionary.ContainsKey(fundamentalSiteId))
					{
						dictionary.Add(fundamentalSiteId, new List<Guid>());
					}
					dictionary[fundamentalSiteId].Add(guid);
				}
			}
			foreach (KeyValuePair<Guid, List<Guid>> keyValuePair in dictionary)
			{
				Guid key = keyValuePair.Key;
				List<Guid> value = keyValuePair.Value;
				using (SPSite spsite = new SPSite(key, SPUserToken.SystemAccount))
				{
					ULS.SendTraceTag(22836189U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Processing [FunSiteId={0}] for creating SiteEncryptionWorkItem(s)", new object[] { key });
					foreach (Guid guid2 in value)
					{
						SPOnboardSiteForBringYourOwnKeyJobDefinition.CreateAbsInfoUpdateWorkItem(spsite, guid2);
					}
				}
			}
		}

		// Token: 0x060065A5 RID: 26021 RVA: 0x002FE08C File Offset: 0x002FC28C
		internal bool UpdateAbsInfosWithSiteKey(BlobStore absStore, Guid siteId, int numberOfBatches, int batchSize, SPJobState jobState, out long totalBlobsProcessed)
		{
			SPContentDatabase cdb = this.m_cdb;
			bool flag = true;
			totalBlobsProcessed = 0L;
			string currentSiteKeyId = absStore.SiteKeyStore.GetCurrentSiteKeyId(siteId.ToString(), ULS.CorrelationGetVisibleID());
			if (string.IsNullOrWhiteSpace(currentSiteKeyId))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Trying to update AbsInfos without SiteKey applied to [Database={0}] [SiteId={1}]", new object[] { cdb.Name, siteId }));
			}
			string currentLocatorFilter = AbsHostServices.Instance.CurrentLocatorFilter;
			string text = string.Format(CultureInfo.InvariantCulture, "__{0}{1}%", new object[] { currentSiteKeyId, ";" });
			ULS.SendTraceTag(22836190U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "In [ContentDb={0}], we are using filters [CurrentAbsLocator={1}] [SiteKeyLocator={2}] to look for mismatched AbsLocators", new object[] { cdb.Name, currentLocatorFilter, text });
			SqlSession sqlSession = cdb.SqlSession;
			if (sqlSession.MinimumCommandTimeout == 0 || sqlSession.MinimumCommandTimeout > 120)
			{
				sqlSession = new SqlSession(sqlSession);
				sqlSession.MinimumCommandTimeout = 120;
			}
			SPRemoteBlobStorageSettings.AbsDocStreamMarker absDocStreamMarker = SPRemoteBlobStorageSettings.AbsDocStreamMarker.DefaultStart;
			int num = 0;
			while (num < numberOfBatches && flag)
			{
				long num2 = 0L;
				if (jobState != null && jobState.ShouldStop)
				{
					return true;
				}
				if (!SPContentDatabaseLockManager.CanProcessContentDatabase(cdb))
				{
					ULS.SendTraceTag(22836191U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "[Database={0}] is marked that it can't be proccessed by timer job.", new object[] { cdb.Name });
					break;
				}
				using (new SPMonitoredScope("Processing ABS infos to re-map SiteKey"))
				{
					SPStoredProceduresContent.tvpStreamDataForSiteKeyUpdate tvpStreamDataForSiteKeyUpdate;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateAbsInfoForSiteKeyChangeWithPreviousCheck(out tvpStreamDataForSiteKeyUpdate))
					{
						using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_GetDocStreamsForSiteKeyChangeFromCurrentLocation(new int?(batchSize), new Guid?(siteId), new Guid?(absDocStreamMarker.DocId), new byte?(absDocStreamMarker.Partition), new long?(absDocStreamMarker.BSN), text, currentLocatorFilter))
						{
							try
							{
								absDocStreamMarker = this.ProcessAbsInfoChanges(absStore, cdb, siteId, sqlSession, spsqlCommand2, spsqlCommand, tvpStreamDataForSiteKeyUpdate, out num2);
								flag = absDocStreamMarker != null;
								ULS.SendTraceTag(24700176U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "In [Database={0}], Encrypted [BlobCount={1}] in [Site={2}] with SiteKey, [LastMarker={3}] [MoreBlobs={4}]", new object[]
								{
									cdb.Name,
									num2,
									siteId,
									(absDocStreamMarker == null) ? string.Empty : absDocStreamMarker.ForLog(),
									flag
								});
							}
							catch (SqlException ex)
							{
								ULS.SendTraceTag(22836192U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "SQL Exception occurred while updating the AbsInfo for blobs. {0}", new object[] { ex });
								flag = true;
							}
						}
					}
					totalBlobsProcessed += num2;
				}
				num++;
			}
			return flag || totalBlobsProcessed != 0L;
		}

		// Token: 0x060065A6 RID: 26022 RVA: 0x002FE3AC File Offset: 0x002FC5AC
		private SPRemoteBlobStorageSettings.AbsDocStreamMarker ProcessAbsInfoChanges(BlobStore absStore, SPContentDatabase contentDB, Guid siteId, SqlSession sqlSession, SPSqlCommand getAbsInfosCommand, SPSqlCommand updateAbsInfosCmd, SPStoredProceduresContent.tvpStreamDataForSiteKeyUpdate tvpStreamDataForSiteKeyUpdate, out long blobsProcessed)
		{
			blobsProcessed = 0L;
			SPRemoteBlobStorageSettings.AbsDocStreamMarker absDocStreamMarker = null;
			Guid empty = Guid.Empty;
			byte b = 0;
			Guid guid = Guid.Empty;
			long num = 0L;
			List<SPRemoteBlobStorageSettings.AbsDocStreamInfo> list = new List<SPRemoteBlobStorageSettings.AbsDocStreamInfo>();
			using (new SPMonitoredScope("Processing AbsInfos from the content database for SiteKey update"))
			{
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
				{
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(getAbsInfosCommand, CommandBehavior.SequentialAccess))
					{
						while (sqlDataReader.Read())
						{
							object[] array = new object[14];
							sqlDataReader.GetValues(array);
							b = (byte)array[3];
							guid = (Guid)array[1];
							num = (long)array[4];
							Guid guid2 = (Guid)array[10];
							byte[] array2 = (byte[])array[11];
							string text = (string)array[13];
							list.Add(new SPRemoteBlobStorageSettings.AbsDocStreamInfo(b, guid, num, guid2, array2, text));
						}
					}
				}
			}
			if (list.Count != 0)
			{
				ULS.SendTraceTag(22836193U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Encrypting [{0}] AbsInfos for [SiteId={1}]", new object[] { list.Count, siteId });
				RequestInfo requestInfo = new RequestInfo(null, ULS.CorrelationGetVisibleID());
				requestInfo.RequestConditions.UseSiteKeyData = true;
				List<AbsInfoWithLocator> list2 = absStore.SiteKeyStore.EncryptAbsInfosUsingSiteKey(siteId.ToString(), list.Select<SPRemoteBlobStorageSettings.AbsDocStreamInfo, byte[]>((SPRemoteBlobStorageSettings.AbsDocStreamInfo d) => d.AbsInfo), requestInfo);
				if (list2.Count != list.Count)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Mismatched output from EncryptAbsInfosUsingSiteKey [InputAbsInfoCount={0}] [OutputAbsInfoCount={1}]", new object[] { list.Count, list2.Count }));
				}
				for (int i = 0; i < list.Count; i++)
				{
					byte[] absInfoBytes = list2[i].AbsInfoBytes;
					string absLocatorId = list2[i].AbsLocatorId;
					SPRemoteBlobStorageSettings.AbsDocStreamInfo absDocStreamInfo = list[i];
					tvpStreamDataForSiteKeyUpdate.Add(new Guid?(siteId), new Guid?(absDocStreamInfo.DocId), new byte?(absDocStreamInfo.Partition), new long?(absDocStreamInfo.BSN), new Guid?(absDocStreamInfo.AbsId), absInfoBytes, absLocatorId, absDocStreamInfo.AbsInfo, absDocStreamInfo.AbsLocatorId);
				}
				using (new SPMonitoredScope("Updating the AbsInfos in the content database"))
				{
					sqlSession.ExecuteNonQuery(updateAbsInfosCmd);
				}
				blobsProcessed = (long)list.Count;
				absDocStreamMarker = new SPRemoteBlobStorageSettings.AbsDocStreamMarker(b, guid, num);
			}
			return absDocStreamMarker;
		}

		// Token: 0x060065A7 RID: 26023 RVA: 0x002FE698 File Offset: 0x002FC898
		internal ValidateBlobsFixMode GetAbsValidateBlobsFixMode(SPContentDatabase contentDB)
		{
			string absValidateBlobsFixMode = contentDB.AbsValidateBlobsFixMode;
			ValidateBlobsFixMode validateBlobsFixMode;
			if (string.IsNullOrWhiteSpace(absValidateBlobsFixMode) || !Enum.TryParse<ValidateBlobsFixMode>(absValidateBlobsFixMode, out validateBlobsFixMode))
			{
				return ValidateBlobsFixMode.TouchBlobsUsingAltCreds;
			}
			if (validateBlobsFixMode == ValidateBlobsFixMode.DownloadAndUploadBlobsToSameContainerIndex)
			{
				if (this.IsMissingNetworkOffPeakData)
				{
					ULS.SendTraceTag(22344274U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Missing OffPeakData for Network, can't use [ValidateBlobsFixMode=DownloadAndUploadBlobsToSameContainerIndex] in [Database={0}]", new object[] { contentDB.Name });
					validateBlobsFixMode = ValidateBlobsFixMode.TouchBlobsUsingAltCreds;
				}
				else if (!Utils.IsOffPeakTime(DateTimeOffset.UtcNow, this.NetworkOffPeakStartTimeUtc.TimeOfDay, this.NetworkOffPeakEndTimeUtc.TimeOfDay, true))
				{
					ULS.SendTraceTag(22344275U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "We are running business hours for Network, can't use [ValidateBlobsFixMode=DownloadAndUploadBlobsToSameContainerIndex] in [Database={0}]", new object[] { contentDB.Name });
					validateBlobsFixMode = ValidateBlobsFixMode.None;
				}
			}
			else if (validateBlobsFixMode == ValidateBlobsFixMode.ForcedDownloadAndUploadBlobsToSameContainerIndex)
			{
				validateBlobsFixMode = ValidateBlobsFixMode.DownloadAndUploadBlobsToSameContainerIndex;
			}
			return validateBlobsFixMode;
		}

		// Token: 0x060065A8 RID: 26024 RVA: 0x002FE750 File Offset: 0x002FC950
		internal ValidateBlobsDeleteMode GetAbsValidateBlobsDeleteMode(SPContentDatabase contentDB)
		{
			string absValidateBlobsDeleteMode = contentDB.AbsValidateBlobsDeleteMode;
			ValidateBlobsDeleteMode validateBlobsDeleteMode;
			if (string.IsNullOrWhiteSpace(absValidateBlobsDeleteMode) || !Enum.TryParse<ValidateBlobsDeleteMode>(absValidateBlobsDeleteMode, out validateBlobsDeleteMode))
			{
				return ValidateBlobsDeleteMode.None;
			}
			return validateBlobsDeleteMode;
		}

		// Token: 0x060065A9 RID: 26025 RVA: 0x002FE77C File Offset: 0x002FC97C
		internal object[] ProcessAbsLocatorChanges(BlobStore absStore, SPContentDatabase contentDB, SqlSession sqlSession, SPSqlCommand getBlobsCommand, SPSqlCommand updateCommand, SPStoredProceduresContent.tvpABSStreamDataWithLocator tvpAbsLocator, ValidateBlobsFixMode blobFixMode, out long blobsProcessed, out long blobsOrphaned, out bool nullAbsLocatorBlobs, out bool exceptionOccurred, HashSet<Guid> siteIdsLocatorsUpdated)
		{
			ValidateBlobsDeleteMode absValidateBlobsDeleteMode = this.GetAbsValidateBlobsDeleteMode(contentDB);
			blobsOrphaned = 0L;
			object[] array;
			Dictionary<Guid, List<AbsBlobInfo>> dictionary;
			Dictionary<Guid, Dictionary<Guid, List<SPRemoteBlobStorageSettings.DocStreamInfo>>> dictionary2;
			this.GetBlobInfoFromDatabase(contentDB, sqlSession, getBlobsCommand, out blobsProcessed, out nullAbsLocatorBlobs, out exceptionOccurred, out array, out dictionary, out dictionary2);
			if (blobsProcessed != 0L)
			{
				ULS.SendTraceTag(22075461U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Using [ValidateBlobsFixMode={0}] and [ValidateBlobsDeleteMode={1}] in [Database={2}]", new object[] { blobFixMode, absValidateBlobsDeleteMode, contentDB.Name });
				List<AbsLocatorPair> list;
				blobsOrphaned = this.ValidateBlobLocations(absStore, contentDB, tvpAbsLocator, dictionary, dictionary2, blobFixMode, absValidateBlobsDeleteMode, out list);
				using (new SPMonitoredScope("Updating the AbsLocator Information in the content database"))
				{
					try
					{
						sqlSession.ExecuteNonQuery(updateCommand);
						siteIdsLocatorsUpdated.UnionWith(dictionary.Keys);
						if (absValidateBlobsDeleteMode == ValidateBlobsDeleteMode.DeleteSourceBlobOnTenantMove && list.Count != 0 && !SPKillSwitch.IsActivated(SPRemoteBlobStorageSettings.DeleteSourceTenantMoveBlobsKillSwitchId, "2/9/2018", "DeleteSourceTenantMoveBlobs"))
						{
							SPRemoteBlobStorageSettings.SendMessageToDeleteBlobs(contentDB, list);
						}
						else if (list.Count != 0)
						{
							ULS.SendTraceTag(36471703U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Would have sent delete request for [BlobCount={0}] blobs from [ContentDB={1}], but database is set to [DeleteMode={2}]", new object[] { list.Count, contentDB.Name, absValidateBlobsDeleteMode });
						}
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(19714755U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "SQL Exception occurred while updating the list of blobs {0}", new object[] { ex });
						blobsOrphaned = blobsProcessed;
					}
				}
			}
			return array;
		}

		// Token: 0x060065AA RID: 26026 RVA: 0x002FE908 File Offset: 0x002FCB08
		private static void SendMessageToDeleteBlobs(SPContentDatabase contentDB, List<AbsLocatorPair> validatedBlobsToDelete)
		{
			ULS.SendTraceTag(36226659U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Sending delete request for [BlobCount={0}] blobs from [ContentDB={1}]", new object[] { validatedBlobsToDelete.Count, contentDB.Name });
			Guid guid = ULS.CorrelationGetVisibleID();
			AbsHostRuntimeReadOnlyConfig absRuntimeConfig = AbsHostServices.Instance.GetAbsRuntimeConfig(guid);
			if (absRuntimeConfig == null || absRuntimeConfig.AzureJobsConfig == null)
			{
				ULS.SendTraceTag(36471704U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "Failed to send request because absConfig or absConfig.AzureJobsConfig was null");
				return;
			}
			int incrementalBlobDeleteBatchSize = contentDB.IncrementalBlobDeleteBatchSize;
			List<RemoteFunction> list = new List<RemoteFunction>(incrementalBlobDeleteBatchSize);
			foreach (AbsLocatorPair absLocatorPair in validatedBlobsToDelete)
			{
				list.Add(new MoveBlobDeleteFunction(absLocatorPair.SiteId, absLocatorPair.AbsId, absLocatorPair.SourceLocatorId, absLocatorPair.TargetLocatorId, absLocatorPair.Partition));
			}
			if (!SPKillSwitch.IsActivated(SPRemoteBlobStorageSettings.s_moveBlobDeleteBufferKillSwitch, "4/27/2018", "SNAP_Abs_AddDelayBufferInMoveBlobDelete"))
			{
				TimeSpan timeSpan = TimeSpan.FromDays(2.0);
				AbsHostServices.AddAzureJobFunctions(contentDB.Name, guid, absRuntimeConfig.AzureJobsConfig, incrementalBlobDeleteBatchSize, list, new TimeSpan?(timeSpan));
				return;
			}
			AbsHostServices.AddAzureJobFunctions(contentDB.Name, guid, absRuntimeConfig.AzureJobsConfig, incrementalBlobDeleteBatchSize, list);
		}

		// Token: 0x060065AB RID: 26027 RVA: 0x002FEA54 File Offset: 0x002FCC54
		private void GetBlobInfoFromDatabase(SPContentDatabase contentDB, SqlSession sqlSession, SPSqlCommand getBlobsCommand, out long blobsProcessed, out bool nullAbsLocatorBlobs, out bool exceptionOccurred, out object[] lastRow, out Dictionary<Guid, List<AbsBlobInfo>> blobAbsInfos, out Dictionary<Guid, Dictionary<Guid, List<SPRemoteBlobStorageSettings.DocStreamInfo>>> absIdDocInformation)
		{
			if (!this._contentDatabaseIdForSiteIdCache.Equals(contentDB.Id))
			{
				this._contentDatabaseIdForSiteIdCache = contentDB.Id;
				this._siteIdsInDatabase.Clear();
				this._siteIdsNotInDatabase.Clear();
			}
			blobsProcessed = 0L;
			lastRow = null;
			blobAbsInfos = new Dictionary<Guid, List<AbsBlobInfo>>();
			nullAbsLocatorBlobs = false;
			exceptionOccurred = false;
			absIdDocInformation = new Dictionary<Guid, Dictionary<Guid, List<SPRemoteBlobStorageSettings.DocStreamInfo>>>();
			using (new SPMonitoredScope("Processing the Absinfo from the content database"))
			{
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
				{
					try
					{
						using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(getBlobsCommand, CommandBehavior.SequentialAccess))
						{
							while (sqlDataReader.Read())
							{
								blobsProcessed += 1L;
								lastRow = new object[14];
								sqlDataReader.GetValues(lastRow);
								Guid guid = (Guid)lastRow[2];
								Guid guid2 = (Guid)lastRow[1];
								long num = (long)lastRow[4];
								byte b = (byte)lastRow[3];
								Guid guid3 = (Guid)lastRow[10];
								if (!SPKillSwitch.IsActivated(this.SkipNonFarmLocalSitesKillSwitchId, "3/22/2018", "SkipSitesNotInLocalFarm"))
								{
									if (this._siteIdsNotInDatabase.Contains(guid))
									{
										continue;
									}
									if (!this._siteIdsInDatabase.Contains(guid))
									{
										SPContentDatabase spdatabaseFromSiteId = AbsHostServices.GetSPDatabaseFromSiteId(guid, contentDB);
										if (!(spdatabaseFromSiteId != null) || !spdatabaseFromSiteId.Name.Equals(contentDB.Name, StringComparison.OrdinalIgnoreCase))
										{
											this._siteIdsNotInDatabase.Add(guid);
											ULS.SendTraceTag(36726298U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Skipping validation of [SiteId={0}] because it is not in this [Database={1}]", new object[] { guid, contentDB.Name });
											continue;
										}
										this._siteIdsInDatabase.Add(guid);
									}
								}
								if (lastRow[11] == DBNull.Value)
								{
									ULS.SendTraceTag(36512905U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "There is an AbsId with a null Absinfo for SiteId [{0}], DocId [{1}], absid [{2}] for validation", new object[] { guid, guid2, guid3 });
								}
								else
								{
									byte[] array = (byte[])lastRow[11];
									bool flag = true;
									string text;
									if (lastRow[13] == DBNull.Value)
									{
										nullAbsLocatorBlobs = true;
										text = null;
									}
									else
									{
										text = (string)lastRow[13];
									}
									if (!absIdDocInformation.ContainsKey(guid))
									{
										absIdDocInformation[guid] = new Dictionary<Guid, List<SPRemoteBlobStorageSettings.DocStreamInfo>>();
									}
									if (!absIdDocInformation[guid].ContainsKey(guid3))
									{
										absIdDocInformation[guid].Add(guid3, new List<SPRemoteBlobStorageSettings.DocStreamInfo>());
										flag = false;
									}
									absIdDocInformation[guid][guid3].Add(new SPRemoteBlobStorageSettings.DocStreamInfo
									{
										DocId = guid2,
										BSN = num,
										Partition = b,
										AbsInfo = array,
										AbsLocatorId = text
									});
									if (flag)
									{
										ULS.SendTraceTag(19714720U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Verbose, "We found an AbsId that is a duplicate, but this is expected. We will only validate once.");
									}
									else
									{
										Tuple<List<Uri>, List<Uri>> temporaryReadCredentialsFromDatabase = AbsHostServices.GetTemporaryReadCredentialsFromDatabase(contentDB, guid.ToString(), text);
										AbsBlobInfo absBlobInfo = AbsBlobInfo.ForValidate(guid3.ToString(), new MemoryStream(array), text, temporaryReadCredentialsFromDatabase.Item1, temporaryReadCredentialsFromDatabase.Item2);
										ULS.SendTraceTag(19714721U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Verbose, "We have queued site: {0} and absid: {1} for validation", new object[] { guid, guid3 });
										if (!blobAbsInfos.ContainsKey(guid))
										{
											blobAbsInfos.Add(guid, new List<AbsBlobInfo>());
										}
										blobAbsInfos[guid].Add(absBlobInfo);
									}
								}
							}
						}
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(19714722U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "SQL Exception occurred while getting the list of blobs. We will continue with {0}. {1}", new object[] { blobsProcessed, ex });
						exceptionOccurred = true;
					}
				}
			}
		}

		// Token: 0x060065AC RID: 26028 RVA: 0x002FEE94 File Offset: 0x002FD094
		private long ValidateBlobLocations(BlobStore absStore, SPContentDatabase contentDB, SPStoredProceduresContent.tvpABSStreamDataWithLocator tvpAbsLocator, Dictionary<Guid, List<AbsBlobInfo>> blobAbsInfos, Dictionary<Guid, Dictionary<Guid, List<SPRemoteBlobStorageSettings.DocStreamInfo>>> absIdDocInformation, ValidateBlobsFixMode blobFixMode, ValidateBlobsDeleteMode blobDeleteMode, out List<AbsLocatorPair> validatedBlobsToDelete)
		{
			validatedBlobsToDelete = new List<AbsLocatorPair>();
			long num = 0L;
			if (blobAbsInfos.Count == 0)
			{
				return 0L;
			}
			using (new SPMonitoredScope("Validating the blob is in the correct location"))
			{
				foreach (Guid guid in blobAbsInfos.Keys)
				{
					ULS.SendTraceTag(19714723U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Validating [BlobCount={0}] from [SiteId={1}]", new object[]
					{
						blobAbsInfos[guid].Count,
						guid
					});
					Guid guid2 = ULS.CorrelationGetVisibleID();
					string text = guid.ToString();
					using (AbsHostServices.CreateAbsMetricsProvider(guid2, text))
					{
						RequestInfo requestInfo = new RequestInfo(AbsHostServices.Instance.GetRequestConditions(), guid2);
						requestInfo.RequestConditions.NonLocalBlobAccessMode = blobFixMode;
						if (!SPKillSwitch.IsActivated(SPContentDatabase.AbsAltCredTouchSourceKillSwitch, "03/27/2017", "SNAP_Abs_UseAltCredTouchSource"))
						{
							requestInfo.RequestConditions.AltCredTouchSourceLocator = contentDB.AbsAltCredSourceLocator;
						}
						absStore.ValidateBlobs(text, blobAbsInfos[guid], requestInfo);
					}
					foreach (AbsBlobInfo absBlobInfo in blobAbsInfos[guid])
					{
						Guid guid3 = Guid.Parse(absBlobInfo.AbsId);
						if (!absIdDocInformation[guid].ContainsKey(guid3))
						{
							ULS.SendTraceTag(19714752U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "We have an absid that does not have document info absid {0} , siteid {1}", new object[] { guid3, guid });
						}
						else
						{
							if (!SPKillSwitch.IsActivated(SPRemoteBlobStorageSettings.DeleteSourceTenantMoveBlobsKillSwitchId, "2/9/2018", "DeleteSourceTenantMoveBlobs") && absBlobInfo.Result.ErrorCode == ErrorCodes.Nil && !string.IsNullOrEmpty(absBlobInfo.AbsLocatorId) && blobDeleteMode == ValidateBlobsDeleteMode.DeleteSourceBlobOnTenantMove)
							{
								SPRemoteBlobStorageSettings.DocStreamInfo docStreamInfo = absIdDocInformation[guid][guid3].First<SPRemoteBlobStorageSettings.DocStreamInfo>();
								AbsLocator absLocator = new AbsLocator(docStreamInfo.AbsLocatorId);
								AbsLocator absLocator2 = new AbsLocator(absBlobInfo.AbsLocatorId);
								if (!absLocator2.FailedToPopulate && !absLocator2.FailedToPopulateOld && !absLocator.IsInSamePool(absLocator2))
								{
									validatedBlobsToDelete.Add(new AbsLocatorPair(docStreamInfo.AbsLocatorId, absBlobInfo.AbsLocatorId, guid, guid3, docStreamInfo.Partition));
								}
							}
							foreach (SPRemoteBlobStorageSettings.DocStreamInfo docStreamInfo2 in absIdDocInformation[guid][guid3])
							{
								if (absBlobInfo.Result.ErrorCode != ErrorCodes.Nil)
								{
									num += 1L;
									if (absBlobInfo.Result.ChainedErrorCode == ErrorCodes.SpeculativeBlobNotFound)
									{
										ULS.SendTraceTag(23356173U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "We speculatively failed validation on [Blob={0}]", new object[] { absBlobInfo.ExtendedInfoForLog });
										if (docStreamInfo2.AbsLocatorId != absBlobInfo.AbsLocatorId)
										{
											tvpAbsLocator.Add(guid, docStreamInfo2.DocId, docStreamInfo2.BSN, docStreamInfo2.Partition, guid3, docStreamInfo2.AbsInfo, absBlobInfo.AbsLocatorId);
										}
									}
									else
									{
										string text2 = string.Format(CultureInfo.InvariantCulture, "We failed to validate [Blob={0}], [ErrorCode={1}] Exception: {2}", new object[]
										{
											absBlobInfo.ExtendedInfoForLog,
											absBlobInfo.Result.ErrorCode,
											absBlobInfo.Result.Exception
										});
										ULS.SendTraceTag(19714753U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, text2);
										uint num2 = TaggingUtilities.ReserveTag(19714756U);
										this.RecordMissedABSBlobLocatorId(num2, guid, docStreamInfo2, absBlobInfo, contentDB.Name, blobFixMode);
										if (!SPKillSwitch.IsActivated(SPRemoteBlobStorageSettings.s_updateLocatorsToFailedOnFirstAttemptKillSwitch, "4/18/2018", "SNAP_Abs_AlwaysUpdateLocatorsToFailedOnFirstAttempt"))
										{
											if (absBlobInfo.AbsLocatorId != docStreamInfo2.AbsLocatorId && !absStore.IsLocatorInStore(absBlobInfo.AbsLocatorId))
											{
												tvpAbsLocator.Add(guid, docStreamInfo2.DocId, docStreamInfo2.BSN, docStreamInfo2.Partition, guid3, docStreamInfo2.AbsInfo, absBlobInfo.AbsLocatorId);
											}
										}
										else if (string.IsNullOrEmpty(docStreamInfo2.AbsLocatorId))
										{
											tvpAbsLocator.Add(guid, docStreamInfo2.DocId, docStreamInfo2.BSN, docStreamInfo2.Partition, guid3, docStreamInfo2.AbsInfo, absBlobInfo.AbsLocatorId);
										}
										if (absBlobInfo.Result.ErrorCode == ErrorCodes.FailedUploadConsistencyCheck)
										{
											AbsHostServices.Instance.RaiseEscalation("AbsBlobNearFarMD5Mismatch", "AbsBlobNearFarMD5Mismatch", text2, new Dictionary<string, string>
											{
												{ "Database", contentDB.Name },
												{ "SiteId", text }
											});
										}
									}
								}
								else if (absBlobInfo.AbsLocatorId == null)
								{
									ULS.SendTraceTag(19714754U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "AbsLocatoreId is null in blobinfo for [blob={0}]", new object[] { absBlobInfo.ExtendedInfoForLog });
									num += 1L;
								}
								else
								{
									if (blobFixMode == ValidateBlobsFixMode.DownloadAndUploadBlobsToSameContainerIndex)
									{
										uint num3 = TaggingUtilities.ReserveTag(34182114U);
										this.RecordMissedABSBlobLocatorId(num3, guid, docStreamInfo2, absBlobInfo, contentDB.Name, blobFixMode);
									}
									tvpAbsLocator.Add(guid, docStreamInfo2.DocId, docStreamInfo2.BSN, docStreamInfo2.Partition, guid3, docStreamInfo2.AbsInfo, absBlobInfo.AbsLocatorId);
								}
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x060065AD RID: 26029 RVA: 0x002FF46C File Offset: 0x002FD66C
		private void RecordMissedABSBlobLocatorId(uint tag, Guid SiteId, SPRemoteBlobStorageSettings.DocStreamInfo docInformation, AbsBlobInfo blobInfo, string databaseName, ValidateBlobsFixMode blobFixMode)
		{
			try
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("databaseName", databaseName);
				dictionary.Add("siteId", SiteId);
				dictionary.Add("docId", docInformation.DocId);
				dictionary.Add("partition", docInformation.Partition);
				dictionary.Add("partialAbsId", blobInfo.ExtendedInfoForLog);
				dictionary.Add("bsn", docInformation.BSN);
				dictionary.Add("docInfoAbsLocatorId", docInformation.AbsLocatorId);
				dictionary.Add("blobInfoAbsLocatorId", blobInfo.AbsLocatorId);
				dictionary.Add("altCredPrimary", blobInfo.AlternateCredUriForLog(ContainerGroupMemberType.NearContainer));
				dictionary.Add("altCredDR", blobInfo.AlternateCredUriForLog(ContainerGroupMemberType.FarContainer));
				dictionary.Add("blobFixMode", blobFixMode.ToString());
				dictionary.Add("ExceptionType", blobInfo.Result.ErrorCode.ToString());
				string text = ((blobInfo.Result.Exception != null) ? blobInfo.Result.Exception.Message : string.Empty);
				dictionary.Add("ExceptionMessage", text);
				SPReliabilityMonitorBase.WriteFailureTag(tag, "FailedLocatorChange", null, Guid.Empty, SPLogType.Diagnostic, dictionary, null, null, null, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19714757U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Unable to send SLAPI {0}", new object[] { ex });
			}
		}

		// Token: 0x060065AE RID: 26030 RVA: 0x002FF600 File Offset: 0x002FD800
		internal void MigrateSiteToAbsStorage(BlobStore ABSStore, SPContentDatabase ContentDB, Guid SiteId, SPABSHashChecker AbsHashChecker, long maxCounter, SPJobState jobState, out long bytesDrained, out long bytesOrphaned)
		{
			bool flag = true;
			bytesDrained = 0L;
			bytesOrphaned = 0L;
			DateTime now = DateTime.Now;
			this.MigrateRecordsToAbsStorage(ABSStore, ContentDB, SiteId, Guid.Empty, AbsHashChecker, maxCounter, jobState, out flag, out bytesDrained, out bytesOrphaned);
			if (flag)
			{
				ULS.SendTraceTag(4846413U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ABS Draining for Site {0} has not finished.", new object[] { SiteId.ToString() });
			}
			int num = (int)DateTime.Now.Subtract(now).TotalSeconds;
			if (num == 0)
			{
				num = 1;
			}
			long num2 = bytesDrained / (long)num;
			ULS.SendTraceTag(5607686U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ABS Draining for Site {0} Drained {1} bytes in {2} seconds. Drain in {3} Bytes per second ", new object[]
			{
				SiteId.ToString(),
				bytesDrained.ToString(CultureInfo.InvariantCulture),
				num.ToString(CultureInfo.InvariantCulture),
				num2.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x060065AF RID: 26031 RVA: 0x002FF704 File Offset: 0x002FD904
		private void MigrateRecordsToAbsStorage(BlobStore ABSStore, SPContentDatabase ContentDB, Guid SiteId, Guid DocId, SPABSHashChecker AbsHashChecker, long maxCounter, SPJobState jobState, out bool moreBlobs, out long bytesDrained, out long bytesOrphaned)
		{
			bytesDrained = 0L;
			bytesOrphaned = 0L;
			if (ContentDB == null || ABSStore == null || AbsHashChecker == null)
			{
				throw new InvalidOperationException();
			}
			if (!ContentDB.SupportsABSForDocStreams)
			{
				moreBlobs = false;
				return;
			}
			DateTime dateTime = ContentDB.SkipDrainInlineStreamExpires;
			Guid guid = Guid.Empty;
			byte b = 0;
			long num = 0L;
			SqlSession sqlSession = ContentDB.SqlSession;
			string name = ContentDB.Name;
			moreBlobs = true;
			List<SPABSHostBlob> list = new List<SPABSHostBlob>();
			SPWebService contentService = SPWebService.ContentService;
			int num2 = ((contentService == null) ? 64320 : contentService.FileReadChunkSize);
			int num3 = 60;
			long num4 = 0L;
			int num5 = 5;
			int num6 = 120;
			if (sqlSession.MinimumCommandTimeout < num6)
			{
				sqlSession = new SqlSession(sqlSession);
				sqlSession.MinimumCommandTimeout = num6;
			}
			while (moreBlobs && num4 < maxCounter)
			{
				using (AbsHostServices.CreateAbsMetricsProvider(ULS.CorrelationGetVisibleID(), SiteId.ToString()))
				{
					if (jobState != null && jobState.ShouldStop)
					{
						break;
					}
					list.Clear();
					num4 += 1L;
					int num7 = 0;
					long num8 = 0L;
					long num9 = 0L;
					try
					{
						if (dateTime < DateTime.UtcNow.AddMinutes(-5.0))
						{
							ContentDB.LockForDrain(true, bytesDrained);
							dateTime = ContentDB.SkipDrainInlineStreamExpires;
						}
						if (!SPFarm.CheckFlag(ServerDebugFlags.DisableABSMemoryOverride))
						{
							SPCoordinatedStreamBufferFactory.RecordMemoryAllocation(-SPCoordinatedStreamBufferFactory.CurrentMemoryAllocation() - 314572800L);
						}
						DateTime dateTime2;
						using (DisposalEscrow disposalEscrow = new DisposalEscrow("MigrateRecordsToAbsStorage - GetStreams + Write"))
						{
							Dictionary<Guid, List<AbsBlobInfo>> dictionary = new Dictionary<Guid, List<AbsBlobInfo>>();
							using (SPMonitoredScopeFactory.Create(959657571U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, string.Concat(new object[] { "ABS Draining Get streams for Site: ", SiteId, " DB: ", name }), SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new ISPScopedPerformanceMonitor[0]))
							{
								try
								{
									using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDocStreamsForABS(new Guid?(SiteId), Guid.Empty.Equals(DocId) ? null : new Guid?(DocId), new int?(0), new int?(62914560), new int?(num2), new int?(num3), new Guid?(guid), new byte?(b), new long?(num)))
									{
										spsqlCommand.CommandTimeout = num6;
										using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
										{
											using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess))
											{
												while (sqlDataReader.Read())
												{
													SPDocumentStreamResult spdocumentStreamResult;
													SPCoordinatedStreamBuffer spcoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateFromStreamRowset(sqlSession, sqlDataReader, false, true, out spdocumentStreamResult);
													SiteId = spdocumentStreamResult.siteId;
													if (string.IsNullOrEmpty(spdocumentStreamResult.hexStreamHash))
													{
														ULS.SendTraceTag(5256779U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "ABS Draining Failed to get the the Hash out from the Site {0}, we need upgrade before we drain", new object[] { SiteId.ToString() });
														throw new InvalidOperationException("ABS Draining Blob write to ABS failed to get the Hash out.");
													}
													Stream stream = spcoordinatedStreamBuffer.GetStream();
													disposalEscrow.Add(stream);
													SPABSHostBlob spabshostBlob = new SPABSHostBlob(spdocumentStreamResult.siteId, spdocumentStreamResult.docId, spdocumentStreamResult.bsn, spdocumentStreamResult.partition, spdocumentStreamResult.cbContent, spdocumentStreamResult.hexStreamHash, spcoordinatedStreamBuffer, AbsBlobInfo.ForWrite(stream));
													num8 += (long)spdocumentStreamResult.cbContent;
													list.Add(spabshostBlob);
													guid = spdocumentStreamResult.docId;
													b = spdocumentStreamResult.partition;
													num = spdocumentStreamResult.bsn;
												}
											}
										}
										if (spsqlCommand.ReturnValue != 0)
										{
											throw SPException.FromWin32(spsqlCommand.ReturnValue);
										}
									}
								}
								catch (SqlException ex)
								{
									ULS.SendTraceTag(4846414U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "ABS Draining Failed to get the stream out from Site {0} with exception: {1}", new object[]
									{
										SiteId.ToString(),
										ex
									});
									num7++;
									if (sqlSession.ShouldRetryForException(ex, true) && num7 <= num5)
									{
										continue;
									}
									throw;
								}
							}
							int num10 = (int)(num8 / 4473924L);
							dateTime2 = DateTime.Now + new TimeSpan(0, 0, num10);
							ULS.SendTraceTag(4846415U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ABS Draining Get Streams from Site {0} with round {1}, Draining {2} bytes", new object[]
							{
								SiteId.ToString(),
								num4.ToString(CultureInfo.InvariantCulture),
								num8.ToString(CultureInfo.InvariantCulture)
							});
							using (SPMonitoredScopeFactory.Create(929445429U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, string.Concat(new object[] { "ABS Draining waiting for background fillers for Site: ", SiteId, " DB: ", name }), SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new ISPScopedPerformanceMonitor[0]))
							{
								foreach (SPABSHostBlob spabshostBlob2 in list)
								{
									try
									{
										spabshostBlob2.StreamBuffer.WaitForFullFile();
										spabshostBlob2.StreamFilled = true;
									}
									catch (Exception ex2)
									{
										ULS.SendTraceTag(4846416U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "ABS Draining Failed to fill the stream out from Site {0} Doc {1} BSN {2} Partition {3} with exception: {4}", new object[]
										{
											spabshostBlob2.SiteId.ToString(),
											spabshostBlob2.DocId.ToString(),
											spabshostBlob2.BSN.ToString(CultureInfo.InvariantCulture),
											spabshostBlob2.Partition.ToString(CultureInfo.InvariantCulture),
											ex2
										});
										continue;
									}
									if (spabshostBlob2.StreamFilled)
									{
										if (!dictionary.ContainsKey(spabshostBlob2.SiteId))
										{
											List<AbsBlobInfo> list2 = new List<AbsBlobInfo>();
											dictionary[spabshostBlob2.SiteId] = list2;
										}
										dictionary[spabshostBlob2.SiteId].Add(spabshostBlob2.ABSInfo);
									}
								}
							}
							using (SPMonitoredScopeFactory.Create(1920625526U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, string.Concat(new object[] { "ABS Draining writing to ABS for Site: ", SiteId, " DB: ", name }), SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new ISPScopedPerformanceMonitor[0]))
							{
								foreach (Guid guid2 in dictionary.Keys)
								{
									try
									{
										if (dictionary[guid2] != null && dictionary[guid2].Count > 0)
										{
											List<AbsBlobInfo> list3 = dictionary[guid2];
											RequestConditions requestConditions = AbsHostServices.Instance.GetRequestConditions();
											if (requestConditions == null)
											{
												requestConditions = new RequestConditions(int.MaxValue, false, true, false, DeleteVerificationLevel.Full, false, CompressionInfo.CompressionType.None, 0U);
											}
											requestConditions.EnableWriteVerification = false;
											requestConditions.UseSiteKeyData = AbsHostServices.Instance.IsSiteBYOKEnabled(guid2);
											requestConditions.DeleteUploadedBlobOnFailure = true;
											RequestInfo requestInfo = new RequestInfo(requestConditions, ULS.CorrelationGetVisibleID());
											ABSStore.WriteBlobs(guid2.ToString(), list3, requestInfo);
											int num11 = list3.Count<AbsBlobInfo>((AbsBlobInfo wb) => wb.Result.ErrorCode == ErrorCodes.Nil);
											ULS.PerfmonIncrement(PCID.ABSBlobWriteSuccess, (long)num11);
											int num12 = list3.Count - num11;
											ULS.PerfmonIncrement(PCID.ABSBlobWriteFailures, (long)num12);
										}
									}
									catch (Exception ex3)
									{
										num9 = num8;
										ULS.SendTraceTag(4846417U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ABS Draining Failed to write  the stream  out to abs from Site {0} with exception: {1} ; might cause {2} bytes orphaned blobs", new object[]
										{
											guid2.ToString(),
											ex3,
											num8.ToString(CultureInfo.InvariantCulture)
										});
										throw;
									}
								}
							}
						}
						moreBlobs = num3 == list.Count;
						using (SPMonitoredScopeFactory.Create(929445428U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, string.Concat(new object[] { "ABS Draining verifying and committing the streams for Site: ", SiteId, " DB: ", name }), SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new ISPScopedPerformanceMonitor[0]))
						{
							try
							{
								this.VerifyABSBlobsInParallel(list, sqlSession, ContentDB.SupportsAbSValidationInDrainPut, out num9);
							}
							catch (Exception ex4)
							{
								num9 = num8;
								ULS.SendTraceTag(6041934U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ABS Draining Failed to write  the stream  out to abs from Site {0} with exception: {1} ; might cause {2} bytes orphaned blobs", new object[]
								{
									SiteId.ToString(),
									ex4,
									num8.ToString(CultureInfo.InvariantCulture)
								});
								throw;
							}
							double totalMilliseconds = (dateTime2 - DateTime.Now).TotalMilliseconds;
							if (!SPFarm.Local.ServerDebugFlags.Contains(6013))
							{
								if (totalMilliseconds > 0.0)
								{
									ULS.SendTraceTag(4846419U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ABS Draining sleep {0} milisecond to put  the drain stream", new object[] { totalMilliseconds.ToString(CultureInfo.InvariantCulture) });
									if (totalMilliseconds > 5000.0)
									{
										Thread.Sleep(5000);
									}
									else
									{
										Thread.Sleep(Convert.ToInt32(totalMilliseconds));
									}
								}
							}
							else if (totalMilliseconds > 0.0)
							{
								ULS.SendTraceTag(19797400U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ABS Draining is NOT going to sleep for {0} milisecond because DisableDrainThrottles is set.", new object[] { totalMilliseconds.ToString(CultureInfo.InvariantCulture) });
							}
						}
					}
					catch (Exception ex5)
					{
						ULS.SendTraceTag(6041935U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ABS Draining Failed for batch from  Site {0} Doc {1} BSN {2} Partition {3} with exception: {4}", new object[]
						{
							SiteId.ToString(),
							guid.ToString(),
							num.ToString(CultureInfo.InvariantCulture),
							b.ToString(CultureInfo.InvariantCulture),
							ex5
						});
						throw;
					}
					finally
					{
						bytesDrained += num8;
						bytesOrphaned += num9;
					}
				}
			}
			list.Clear();
		}

		// Token: 0x060065B0 RID: 26032 RVA: 0x00300274 File Offset: 0x002FE474
		private static bool VerifySingleBlob(SPABSHostBlob b, SPABSHashChecker hasher, SqlSession session, SPMonitoredScope parentScope, SPBackgroundFillerManager fillerMgr, SPDiagnosticsState diagState)
		{
			bool flag = false;
			if (b.StreamFilled)
			{
				if (b.ABSInfo.Result.ErrorCode != ErrorCodes.Nil)
				{
					ULS.SendTraceTag(4989888U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ABS drain failed to write blob {0} of doc {1} from site {2}: {3}", new object[]
					{
						b.BSN,
						b.DocId,
						b.SiteId.ToString(),
						b.ABSInfo.Result.ErrorCode
					});
					return flag;
				}
				if (b.AbsInfoAsBytes == null || b.AbsInfoAsBytes.Length == 0)
				{
					ULS.SendTraceTag(5894921U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AABS Draining Blob write to ABS failed in with empty AbsInfo for blob {0} of doc {1} from site {2}", new object[]
					{
						b.BSN,
						b.DocId,
						b.SiteId.ToString()
					});
					return flag;
				}
				Guid guid = new Guid(b.ABSInfo.AbsId);
				if (!string.IsNullOrEmpty(b.StreamHash) && hasher != null)
				{
					SPCoordinatedStreamBuffer spcoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateFromDocParams(parentScope, fillerMgr, diagState, session, b.SiteId, b.Length, null, b.DocId, null, null, null, b.BSN, b.Partition, SPCoordinatedStreamBufferFactory.FileReadChunkSize, true, new Guid?(guid), b.AbsInfoAsBytes, b.ABSInfo.AbsLocatorId);
					using (Stream stream = spcoordinatedStreamBuffer.GetStream())
					{
						try
						{
							string text = hasher.SQLBinaryHash(stream);
							if (string.Compare(b.StreamHash, text, StringComparison.OrdinalIgnoreCase) == 0)
							{
								flag = true;
							}
							else
							{
								ULS.SendTraceTag(5256780U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ABS Draining Failed to verify   the hash of stream out to abs from Site {0}, DocId {1}, BSN {2}, Partition {3}, Expect Hash {4}. Actual Hash {5} .", new object[]
								{
									b.SiteId.ToString(),
									b.DocId.ToString(),
									b.BSN.ToString(CultureInfo.InvariantCulture),
									b.Partition.ToString(CultureInfo.InvariantCulture),
									b.StreamHash,
									text
								});
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(5256781U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ABS Draining Throw Exceptions to verify   the hash of stream out to abs from Site {0}, DocId {1}, BSN {2}, Partition {3}, Expect Hash {4}. Exception {5}. ", new object[]
							{
								b.SiteId.ToString(),
								b.DocId.ToString(),
								b.BSN.ToString(CultureInfo.InvariantCulture),
								b.Partition.ToString(CultureInfo.InvariantCulture),
								b.StreamHash,
								ex
							});
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x060065B1 RID: 26033 RVA: 0x00300598 File Offset: 0x002FE798
		private static bool VerifySingleBlobInParallel(SPABSHostBlob b, SqlSession session, SPMonitoredScope parentScope, SPBackgroundFillerManager fillerMgr, SPDiagnosticsState diagState, int draintimeout, Semaphore sema)
		{
			bool flag = false;
			using (new SPAsyncThreadDiagnosticsContext(diagState))
			{
				if (!sema.WaitOne(draintimeout * 10))
				{
					ULS.SendTraceTag(5849817U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Could not wait {0} ms to run verify blob", new object[] { draintimeout });
					return flag;
				}
				try
				{
					using (SPABSHashChecker spabshashChecker = new SPABSHashChecker())
					{
						flag = SPRemoteBlobStorageSettings.VerifySingleBlob(b, spabshashChecker, session, parentScope, fillerMgr, diagState);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5849819U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Error doing single blob verify. {0}", new object[] { ex });
				}
				finally
				{
					try
					{
						sema.Release();
					}
					catch
					{
					}
				}
			}
			return flag;
		}

		// Token: 0x060065B2 RID: 26034 RVA: 0x00300740 File Offset: 0x002FE940
		private void VerifyABSBlobsInParallel(List<SPABSHostBlob> absbloblist, SqlSession session, bool SupportsAbSValidationInDrainPut, out long bytesOrphanedThisBatch)
		{
			try
			{
				int num = 0;
				bytesOrphanedThisBatch = 0L;
				SPWebService contentService = SPWebService.ContentService;
				int draintimeout = ((contentService == null) ? 60000 : contentService.DraintoAbsTimeoutms);
				bool flag = true;
				if (SPFarm.Local.ServerDebugFlags.Contains(6015))
				{
					flag = false;
				}
				if (SupportsAbSValidationInDrainPut)
				{
					SPStoredProceduresContent.tvpABSStreamDataWithValidation tvpABSStreamDataWithValidation;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_PutABSStreamsWithValidation(out tvpABSStreamDataWithValidation, new bool?(flag)))
					{
						using (Semaphore sema2 = new Semaphore(10, 10))
						{
							Task<bool>[] array = new Task<bool>[absbloblist.Count];
							for (int i = 0; i < absbloblist.Count; i++)
							{
								SPABSHostBlob localBlob2 = absbloblist[i];
								SPMonitoredScope scope2 = SPMonitoredScope.Current;
								SPDiagnosticsState diagState2 = SPDiagnosticsState.Current;
								array[i] = Task.Factory.StartNew<bool>(() => SPRemoteBlobStorageSettings.VerifySingleBlobInParallel(localBlob2, session, scope2, null, diagState2, draintimeout, sema2), TaskCreationOptions.LongRunning);
							}
							if (!Task.WaitAll(array, draintimeout * 10))
							{
								ULS.SendTraceTag(23131039U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "ABS Draining Blob parallel verify timed out");
							}
							for (int j = 0; j < absbloblist.Count; j++)
							{
								if (array[j].Status == TaskStatus.RanToCompletion && array[j].Result)
								{
									SPABSHostBlob spabshostBlob = absbloblist[j];
									tvpABSStreamDataWithValidation.Add(spabshostBlob.SiteId, spabshostBlob.DocId, spabshostBlob.BSN, spabshostBlob.Partition, new Guid(spabshostBlob.ABSInfo.AbsId), spabshostBlob.AbsInfoAsBytes, spabshostBlob.ABSInfo.AbsLocatorId, spabshostBlob.Length);
								}
								else
								{
									bytesOrphanedThisBatch += (long)absbloblist[j].Length;
									num++;
									if (num > absbloblist.Count / 2)
									{
										throw new SPException("ABS Draining Blob write to ABS failed a lot for checksum verification.");
									}
								}
							}
						}
						session.ExecuteNonQuery(spsqlCommand);
						int num2 = absbloblist.Count - num;
						if (spsqlCommand.ReturnValue != num2)
						{
							ULS.SendTraceTag(23131040U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We expected {0} blobs to be writen, but we only wrote {1}", new object[] { num2, spsqlCommand.ReturnValue });
						}
						goto IL_045B;
					}
				}
				SPStoredProceduresContent.tvpABSStreamDataWithLocator tvpABSStreamDataWithLocator;
				using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_PutABSStreamsWithAbsLocator(out tvpABSStreamDataWithLocator, new bool?(flag)))
				{
					using (Semaphore sema = new Semaphore(10, 10))
					{
						Task<bool>[] array2 = new Task<bool>[absbloblist.Count];
						for (int k = 0; k < absbloblist.Count; k++)
						{
							SPABSHostBlob localBlob = absbloblist[k];
							SPMonitoredScope scope = SPMonitoredScope.Current;
							SPDiagnosticsState diagState = SPDiagnosticsState.Current;
							array2[k] = Task.Factory.StartNew<bool>(() => SPRemoteBlobStorageSettings.VerifySingleBlobInParallel(localBlob, session, scope, null, diagState, draintimeout, sema), TaskCreationOptions.LongRunning);
						}
						if (!Task.WaitAll(array2, draintimeout * 10))
						{
							ULS.SendTraceTag(6842183U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "ABS Draining Blob parallel verify timed out");
						}
						for (int l = 0; l < absbloblist.Count; l++)
						{
							if (array2[l].Status == TaskStatus.RanToCompletion && array2[l].Result)
							{
								SPABSHostBlob spabshostBlob2 = absbloblist[l];
								tvpABSStreamDataWithLocator.Add(spabshostBlob2.SiteId, spabshostBlob2.DocId, spabshostBlob2.BSN, spabshostBlob2.Partition, new Guid(spabshostBlob2.ABSInfo.AbsId), spabshostBlob2.AbsInfoAsBytes, spabshostBlob2.ABSInfo.AbsLocatorId);
							}
							else
							{
								bytesOrphanedThisBatch += (long)absbloblist[l].Length;
								num++;
								if (num > absbloblist.Count / 2)
								{
									throw new SPException("ABS Draining Blob write to ABS failed a lot for checksum verification.");
								}
							}
						}
					}
					session.ExecuteNonQuery(spsqlCommand2);
					if (spsqlCommand2.ReturnValue != 0)
					{
						throw SPException.FromWin32(spsqlCommand2.ReturnValue);
					}
				}
				IL_045B:;
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(5849820U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "ABS Draining Failed to put the stream absid from Database {0} with exception: {1}", new object[] { session.ConnectionString, ex });
				throw;
			}
		}

		// Token: 0x060065B3 RID: 26035 RVA: 0x00300C60 File Offset: 0x002FEE60
		private void MigrateRecordsToStorage(SPStreamRecordType recordType, ContentStorage toStorage)
		{
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			byte b = 0;
			long num = 0L;
			for (;;)
			{
				List<SPCoordinatedStreamBuffer> list = new List<SPCoordinatedStreamBuffer>();
				List<SPDocumentStreamResult> list2 = new List<SPDocumentStreamResult>();
				List<SPRbsCollectionId> list3 = new List<SPRbsCollectionId>();
				SPSqlCommand spsqlCommand = null;
				try
				{
					switch (toStorage)
					{
					case ContentStorage.Inline:
						spsqlCommand = SPStoredProceduresContent.proc_GetStreamsForDBPaged(new int?(0), new int?(10), new Guid?(guid), new Guid?(guid2), new byte?(b), new long?(num), new bool?(true), new bool?(false));
						break;
					case ContentStorage.Rbs:
						spsqlCommand = SPStoredProceduresContent.proc_GetStreamsForDBForRbsMigrationPaged(this.ActiveProviderName, new int?(0), new int?(10), new Guid?(guid), new Guid?(guid2), new byte?(b), new long?(num));
						break;
					}
					using (SqlDataReader sqlDataReader = this.m_cdb.SqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							SPDocumentStreamResult spdocumentStreamResult;
							SPCoordinatedStreamBuffer spcoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateFromStreamRowset(this.m_cdb.SqlSession, sqlDataReader, false, out spdocumentStreamResult);
							list.Add(spcoordinatedStreamBuffer);
							list2.Add(spdocumentStreamResult);
							if (toStorage == ContentStorage.Rbs)
							{
								list3.Add(new SPRbsCollectionId(sqlDataReader.GetInt32(14)));
							}
							else
							{
								list3.Add(SPRbsCollectionId.Invalid);
							}
							guid = spdocumentStreamResult.siteId;
							guid2 = spdocumentStreamResult.docId;
							b = spdocumentStreamResult.partition;
							num = spdocumentStreamResult.bsn;
						}
					}
				}
				catch
				{
					throw;
				}
				finally
				{
					if (spsqlCommand != null)
					{
						spsqlCommand.Dispose();
					}
				}
				if (list.Count == 0)
				{
					break;
				}
				for (int i = 0; i < list.Count; i++)
				{
					SPCoordinatedStreamBuffer spcoordinatedStreamBuffer2 = list[i];
					SPRbsCollectionId sprbsCollectionId = list3[i];
					SPDocumentStreamResult spdocumentStreamResult2 = list2[i];
					spcoordinatedStreamBuffer2.WaitForFullFile();
					SPCoordinatedStreamBufferFactory.WriteStream(spcoordinatedStreamBuffer2, this.m_cdb, spdocumentStreamResult2, toStorage, sprbsCollectionId, true);
					spcoordinatedStreamBuffer2.Shutdown();
				}
			}
		}

		// Token: 0x060065B4 RID: 26036 RVA: 0x00300E80 File Offset: 0x002FF080
		private void VerifyInstalled()
		{
			bool flag = true;
			if (!this.Installed())
			{
				ULS.SendTraceTag(1718446640U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Remote Blob Storage was not installed in the content database.");
				flag = false;
			}
			if (!SqlRemoteBlobsAssembly.Installed)
			{
				ULS.SendTraceTag(1718446641U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Remote Blob Storage assembly was not installed.");
				flag = false;
			}
			if (!flag)
			{
				throw new InvalidOperationException(SPResource.GetString("SqlRBSNotInstalled", new object[0]));
			}
		}

		// Token: 0x060065B5 RID: 26037 RVA: 0x00300EE8 File Offset: 0x002FF0E8
		private void UpdateAndRefresh()
		{
			SPConfigurationDatabase configurationDatabase = this.m_cdb.ConfigurationDatabase;
			Guid id = this.m_cdb.Id;
			this.m_cdb.Update();
			this.m_cdb = (SPContentDatabase)configurationDatabase.GetObject(id);
			this.m_thisRefreshed = this.m_cdb.RemoteBlobStorageSettings;
		}

		// Token: 0x060065B6 RID: 26038 RVA: 0x00300F3C File Offset: 0x002FF13C
		internal void OnAttach()
		{
			bool flag = false;
			string remoteBlobStoreProviderName = this.m_cdb.RemoteBlobStoreProviderName;
			int remoteBlobStoreCollectionId = this.m_cdb.RemoteBlobStoreCollectionId;
			bool rbsEnabled = this.m_cdb.RbsEnabled;
			SqlRemoteBlobSession sqlRemoteBlobSession = new SqlRemoteBlobSession(this.m_cdb.SqlSession);
			bool flag2 = sqlRemoteBlobSession.CheckRbsInstalled();
			if (flag2 != this.m_thisRefreshed.m_fInstalled)
			{
				this.m_thisRefreshed.m_fInstalled = flag2;
				flag = true;
			}
			if (remoteBlobStoreProviderName != this.ActiveProviderName)
			{
				this.m_thisRefreshed.m_providerName = remoteBlobStoreProviderName;
				flag = true;
			}
			if (remoteBlobStoreCollectionId != this.RbsCollectionId.Id)
			{
				this.m_thisRefreshed.m_rbscolid = remoteBlobStoreCollectionId;
				flag = true;
			}
			if (rbsEnabled != this.m_thisRefreshed.m_fEnabled)
			{
				this.m_thisRefreshed.m_fEnabled = rbsEnabled;
				flag = true;
			}
			if (flag)
			{
				this.UpdateAndRefresh();
			}
		}

		// Token: 0x060065B7 RID: 26039 RVA: 0x0030100C File Offset: 0x002FF20C
		internal static void GetProviderIdsFromMap(Dictionary<int, int> rbsProviderMap, out byte[] sourceRbsProviderIds, out byte[] targetRbsProviderIds)
		{
			sourceRbsProviderIds = new byte[rbsProviderMap.Count * 4];
			targetRbsProviderIds = new byte[rbsProviderMap.Count * 4];
			int num = 0;
			foreach (KeyValuePair<int, int> keyValuePair in rbsProviderMap)
			{
				byte[] bytes = BitConverter.GetBytes(keyValuePair.Key);
				byte[] bytes2 = BitConverter.GetBytes(keyValuePair.Value);
				sourceRbsProviderIds[num] = bytes[3];
				sourceRbsProviderIds[num + 1] = bytes[2];
				sourceRbsProviderIds[num + 2] = bytes[1];
				sourceRbsProviderIds[num + 3] = bytes[0];
				targetRbsProviderIds[num] = bytes2[3];
				targetRbsProviderIds[num + 1] = bytes2[2];
				targetRbsProviderIds[num + 2] = bytes2[1];
				targetRbsProviderIds[num + 3] = bytes2[0];
				num += 4;
			}
		}

		// Token: 0x04003C87 RID: 15495
		private static readonly Guid _absValidationImprovements = new Guid("9fdc8f9d-2866-47e0-963e-4c90ea9b75ef");

		// Token: 0x04003C88 RID: 15496
		private DateTime NetworkOffPeakStartTimeUtc;

		// Token: 0x04003C89 RID: 15497
		private DateTime NetworkOffPeakEndTimeUtc;

		// Token: 0x04003C8A RID: 15498
		private static readonly Guid DeleteSourceTenantMoveBlobsKillSwitchId = new Guid("7d9a51dd-0510-4fdf-bdfa-d6ab43aa92bf");

		// Token: 0x04003C8B RID: 15499
		private static readonly Guid s_moveBlobDeleteBufferKillSwitch = new Guid("a88961f3-eb51-4fc5-a3d9-f11699476898");

		// Token: 0x04003C8C RID: 15500
		private HashSet<Guid> _siteIdsInDatabase = new HashSet<Guid>();

		// Token: 0x04003C8D RID: 15501
		private HashSet<Guid> _siteIdsNotInDatabase = new HashSet<Guid>();

		// Token: 0x04003C8E RID: 15502
		private Guid _contentDatabaseIdForSiteIdCache = Guid.Empty;

		// Token: 0x04003C8F RID: 15503
		private readonly Guid SkipNonFarmLocalSitesKillSwitchId = Guid.Parse("ccb32ba3-c018-41fb-aaba-d6e70a9e064a");

		// Token: 0x04003C90 RID: 15504
		private static readonly Guid s_updateLocatorsToFailedOnFirstAttemptKillSwitch = new Guid("f49dc662-adf8-43b3-83cb-c90fa75bef51");

		// Token: 0x04003C91 RID: 15505
		private SPContentDatabase m_cdb;

		// Token: 0x04003C92 RID: 15506
		private SPRemoteBlobStorageSettings m_thisRefreshed;

		// Token: 0x04003C93 RID: 15507
		[Persisted]
		private bool m_fInstalled;

		// Token: 0x04003C94 RID: 15508
		[Persisted]
		private string m_providerName;

		// Token: 0x04003C95 RID: 15509
		[Persisted]
		private int m_rbscolid;

		// Token: 0x04003C96 RID: 15510
		[Persisted]
		private long m_cbMinimumBlobStorageSize;

		// Token: 0x04003C97 RID: 15511
		[Persisted]
		private bool m_fEnabled;

		// Token: 0x02000997 RID: 2455
		private class DocStreamInfo
		{
			// Token: 0x04003C9A RID: 15514
			public Guid DocId;

			// Token: 0x04003C9B RID: 15515
			public long BSN;

			// Token: 0x04003C9C RID: 15516
			public byte Partition;

			// Token: 0x04003C9D RID: 15517
			public byte[] AbsInfo;

			// Token: 0x04003C9E RID: 15518
			public string AbsLocatorId;
		}

		// Token: 0x02000998 RID: 2456
		private class AbsDocStreamMarker
		{
			// Token: 0x17001CD7 RID: 7383
			// (get) Token: 0x060065BC RID: 26044 RVA: 0x0030111E File Offset: 0x002FF31E
			// (set) Token: 0x060065BD RID: 26045 RVA: 0x00301126 File Offset: 0x002FF326
			public byte Partition { get; private set; }

			// Token: 0x17001CD8 RID: 7384
			// (get) Token: 0x060065BE RID: 26046 RVA: 0x0030112F File Offset: 0x002FF32F
			// (set) Token: 0x060065BF RID: 26047 RVA: 0x00301137 File Offset: 0x002FF337
			public Guid DocId { get; private set; }

			// Token: 0x17001CD9 RID: 7385
			// (get) Token: 0x060065C0 RID: 26048 RVA: 0x00301140 File Offset: 0x002FF340
			// (set) Token: 0x060065C1 RID: 26049 RVA: 0x00301148 File Offset: 0x002FF348
			public long BSN { get; private set; }

			// Token: 0x17001CDA RID: 7386
			// (get) Token: 0x060065C2 RID: 26050 RVA: 0x00301151 File Offset: 0x002FF351
			public static SPRemoteBlobStorageSettings.AbsDocStreamMarker DefaultStart
			{
				get
				{
					return new SPRemoteBlobStorageSettings.AbsDocStreamMarker(0, Guid.Empty, 0L);
				}
			}

			// Token: 0x060065C3 RID: 26051 RVA: 0x00301160 File Offset: 0x002FF360
			public AbsDocStreamMarker(byte partition, Guid docId, long bsn)
			{
				this.Partition = partition;
				this.DocId = docId;
				this.BSN = bsn;
			}

			// Token: 0x060065C4 RID: 26052 RVA: 0x00301180 File Offset: 0x002FF380
			public string ForLog()
			{
				return string.Format(CultureInfo.InvariantCulture, "[DocId={0}] [Partition={1}] [BSN={2}]", new object[] { this.DocId, this.Partition, this.BSN });
			}
		}

		// Token: 0x02000999 RID: 2457
		private class AbsDocStreamInfo : SPRemoteBlobStorageSettings.DocStreamInfo
		{
			// Token: 0x17001CDB RID: 7387
			// (get) Token: 0x060065C5 RID: 26053 RVA: 0x003011CE File Offset: 0x002FF3CE
			// (set) Token: 0x060065C6 RID: 26054 RVA: 0x003011D6 File Offset: 0x002FF3D6
			public Guid AbsId { get; private set; }

			// Token: 0x060065C7 RID: 26055 RVA: 0x003011DF File Offset: 0x002FF3DF
			public AbsDocStreamInfo(byte partition, Guid docId, long bsn, Guid absId, byte[] absInfo, string absLocatorId)
			{
				this.Partition = partition;
				this.DocId = docId;
				this.BSN = bsn;
				this.AbsId = absId;
				this.AbsInfo = absInfo;
				this.AbsLocatorId = absLocatorId;
			}
		}

		// Token: 0x0200099A RID: 2458
		private class AbsSiteKeyLocatorInfo
		{
			// Token: 0x17001CDC RID: 7388
			// (get) Token: 0x060065C8 RID: 26056 RVA: 0x00301214 File Offset: 0x002FF414
			// (set) Token: 0x060065C9 RID: 26057 RVA: 0x0030121C File Offset: 0x002FF41C
			public Guid SiteId { get; private set; }

			// Token: 0x17001CDD RID: 7389
			// (get) Token: 0x060065CA RID: 26058 RVA: 0x00301225 File Offset: 0x002FF425
			// (set) Token: 0x060065CB RID: 26059 RVA: 0x0030122D File Offset: 0x002FF42D
			public byte[] LocatorBytes { get; private set; }

			// Token: 0x17001CDE RID: 7390
			// (get) Token: 0x060065CC RID: 26060 RVA: 0x00301236 File Offset: 0x002FF436
			// (set) Token: 0x060065CD RID: 26061 RVA: 0x0030123E File Offset: 0x002FF43E
			public string AbsLocatorId { get; private set; }

			// Token: 0x060065CE RID: 26062 RVA: 0x00301247 File Offset: 0x002FF447
			public AbsSiteKeyLocatorInfo(Guid siteId, byte[] locatorBytes, string absLocatorId)
			{
				this.SiteId = siteId;
				this.LocatorBytes = locatorBytes;
				this.AbsLocatorId = absLocatorId;
			}
		}
	}
}
