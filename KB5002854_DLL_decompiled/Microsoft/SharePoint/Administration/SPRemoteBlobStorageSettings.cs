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

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRemoteBlobStorageSettings : SPAutoSerializingObject
{
	private class DocStreamInfo
	{
		public Guid DocId;

		public long BSN;

		public byte Partition;

		public byte[] AbsInfo;

		public string AbsLocatorId;
	}

	private class AbsDocStreamMarker
	{
		public byte Partition { get; private set; }

		public Guid DocId { get; private set; }

		public long BSN { get; private set; }

		public static AbsDocStreamMarker DefaultStart => new AbsDocStreamMarker(0, Guid.Empty, 0L);

		public AbsDocStreamMarker(byte partition, Guid docId, long bsn)
		{
			Partition = partition;
			DocId = docId;
			BSN = bsn;
		}

		public string ForLog()
		{
			return string.Format(CultureInfo.InvariantCulture, "[DocId={0}] [Partition={1}] [BSN={2}]", new object[3] { DocId, Partition, BSN });
		}
	}

	private class AbsDocStreamInfo : DocStreamInfo
	{
		public Guid AbsId { get; private set; }

		public AbsDocStreamInfo(byte partition, Guid docId, long bsn, Guid absId, byte[] absInfo, string absLocatorId)
		{
			Partition = partition;
			DocId = docId;
			BSN = bsn;
			AbsId = absId;
			AbsInfo = absInfo;
			AbsLocatorId = absLocatorId;
		}
	}

	private class AbsSiteKeyLocatorInfo
	{
		public Guid SiteId { get; private set; }

		public byte[] LocatorBytes { get; private set; }

		public string AbsLocatorId { get; private set; }

		public AbsSiteKeyLocatorInfo(Guid siteId, byte[] locatorBytes, string absLocatorId)
		{
			SiteId = siteId;
			LocatorBytes = locatorBytes;
			AbsLocatorId = absLocatorId;
		}
	}

	private static readonly Guid _absValidationImprovements = new Guid("9fdc8f9d-2866-47e0-963e-4c90ea9b75ef");

	private DateTime NetworkOffPeakStartTimeUtc;

	private DateTime NetworkOffPeakEndTimeUtc;

	private static readonly Guid DeleteSourceTenantMoveBlobsKillSwitchId = new Guid("7d9a51dd-0510-4fdf-bdfa-d6ab43aa92bf");

	private static readonly Guid s_moveBlobDeleteBufferKillSwitch = new Guid("a88961f3-eb51-4fc5-a3d9-f11699476898");

	private HashSet<Guid> _siteIdsInDatabase = new HashSet<Guid>();

	private HashSet<Guid> _siteIdsNotInDatabase = new HashSet<Guid>();

	private Guid _contentDatabaseIdForSiteIdCache = Guid.Empty;

	private readonly Guid SkipNonFarmLocalSitesKillSwitchId = Guid.Parse("ccb32ba3-c018-41fb-aaba-d6e70a9e064a");

	private static readonly Guid s_updateLocatorsToFailedOnFirstAttemptKillSwitch = new Guid("f49dc662-adf8-43b3-83cb-c90fa75bef51");

	private SPContentDatabase m_cdb;

	private SPRemoteBlobStorageSettings m_thisRefreshed;

	[Persisted]
	private bool m_fInstalled;

	[Persisted]
	private string m_providerName;

	[Persisted]
	private int m_rbscolid;

	[Persisted]
	private long m_cbMinimumBlobStorageSize;

	[Persisted]
	private bool m_fEnabled;

	private bool IsMissingNetworkOffPeakData
	{
		get
		{
			if (!(NetworkOffPeakStartTimeUtc == default(DateTime)))
			{
				return NetworkOffPeakStartTimeUtc == default(DateTime);
			}
			return true;
		}
	}

	private bool InstalledAtLastCheck
	{
		get
		{
			if (m_thisRefreshed.m_fInstalled)
			{
				return SqlRemoteBlobsAssembly.Installed;
			}
			return false;
		}
	}

	public bool Enabled
	{
		get
		{
			if (InstalledAtLastCheck)
			{
				if (!RbsCollectionId.Valid)
				{
					return m_thisRefreshed.m_fEnabled;
				}
				return true;
			}
			return false;
		}
	}

	internal static bool AbsEnabled => AbsHostServices.GetCurrentContentAbsStore() != null;

	public string ActiveProviderName
	{
		get
		{
			if (!InstalledAtLastCheck)
			{
				return null;
			}
			return m_thisRefreshed.m_providerName;
		}
	}

	public long MinimumBlobStorageSize
	{
		get
		{
			return m_thisRefreshed.m_cbMinimumBlobStorageSize;
		}
		set
		{
			if (value < 0)
			{
				throw SPUtility.GetStandardArgumentException("MinimumBlobStorageSize");
			}
			m_thisRefreshed.m_cbMinimumBlobStorageSize = value;
		}
	}

	internal SPRbsCollectionId RbsCollectionId => new SPRbsCollectionId(m_thisRefreshed.m_rbscolid);

	public SPRemoteBlobStorageSettings()
	{
		m_thisRefreshed = this;
		if (SPFarm.Local != null && SPFarm.Local.InitializationSettings != null)
		{
			NetworkOffPeakStartTimeUtc = DateTime.SpecifyKind(SPFarm.Local.InitializationSettings.GetValue<DateTime>("NetworkOffPeakStartTimeUtc"), DateTimeKind.Utc);
			NetworkOffPeakEndTimeUtc = DateTime.SpecifyKind(SPFarm.Local.InitializationSettings.GetValue<DateTime>("NetworkOffPeakEndTimeUtc"), DateTimeKind.Utc);
		}
	}

	public bool Installed()
	{
		bool flag = false;
		SqlRemoteBlobSession sqlRemoteBlobSession = new SqlRemoteBlobSession(m_cdb.SqlSession);
		flag = sqlRemoteBlobSession.CheckRbsInstalled();
		if (flag != m_thisRefreshed.m_fInstalled)
		{
			m_thisRefreshed.m_fInstalled = flag;
			UpdateAndRefresh();
		}
		return flag;
	}

	public void Enable()
	{
		try
		{
			SqlRemoteBlobSession sqlRemoteBlobSession = new SqlRemoteBlobSession(m_cdb.SqlSession);
			VerifyInstalled();
			if (sqlRemoteBlobSession.Enable())
			{
				m_thisRefreshed.m_fEnabled = true;
				m_cdb.RbsEnabled = true;
				UpdateAndRefresh();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701868597u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Remote Blob Storage was not enabled: {0}", ex.Message);
			throw;
		}
		ULS.SendTraceTag(1701868598u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Remote Blob Storage enabled");
	}

	public void Disable()
	{
		try
		{
			bool flag = false;
			SqlRemoteBlobSession sqlRemoteBlobSession = new SqlRemoteBlobSession(m_cdb.SqlSession);
			if (RbsCollectionId.Valid)
			{
				try
				{
					sqlRemoteBlobSession.DeleteRbsCollection(RbsCollectionId.Id, fDeferred: true);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(963262309u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to delete SqlRemoteBlobCollectionManager with id={0} due to exception {1}. Assuming the collection has already been deleted.", RbsCollectionId.Id, ex.Message);
				}
				catch (InvalidOperationException)
				{
					throw;
				}
				m_thisRefreshed.m_rbscolid = 0;
				m_cdb.RemoteBlobStoreCollectionId = 0;
				flag = true;
			}
			if (m_thisRefreshed.m_fEnabled)
			{
				m_thisRefreshed.m_fEnabled = false;
				m_cdb.RbsEnabled = false;
				flag = true;
			}
			if (flag)
			{
				UpdateAndRefresh();
			}
			sqlRemoteBlobSession.Disable();
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1701868599u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Remote Blob Storage was not disabled: {0}", ex3.Message);
			throw;
		}
		ULS.SendTraceTag(1701868600u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Remote Blob Storage Disabled");
	}

	public void Migrate()
	{
		if (Enabled && !string.IsNullOrEmpty(ActiveProviderName))
		{
			MigrateToRemoteStorage();
		}
		else
		{
			MigrateToInlineStorage();
		}
	}

	public void SetActiveProviderName(string providerName)
	{
		if (!string.IsNullOrEmpty(providerName))
		{
			VerifyInstalled();
		}
		else
		{
			providerName = null;
		}
		m_thisRefreshed.m_providerName = providerName;
		m_cdb.RemoteBlobStoreProviderName = m_thisRefreshed.m_providerName;
		UpdateAndRefresh();
	}

	public IList<string> GetProviderNames()
	{
		VerifyInstalled();
		SqlRemoteBlobSession sqlRemoteBlobSession = new SqlRemoteBlobSession(m_cdb.SqlSession);
		return sqlRemoteBlobSession.ListProviders();
	}

	internal void SetContentDatabase(SPContentDatabase cdb)
	{
		m_cdb = cdb;
	}

	private void MigrateToRemoteStorage()
	{
		MigrateSiteToStorage(ContentStorage.Rbs);
	}

	private void MigrateToInlineStorage()
	{
		MigrateSiteToStorage(ContentStorage.Inline);
	}

	private void MigrateSiteToStorage(ContentStorage toStorage)
	{
		MigrateRecordsToStorage(SPStreamRecordType.DocStream, toStorage);
	}

	internal void ValidateABSLocators(BlobStore absStore, SPContentDatabase contentDB, int numberOfBatches, int batchSize, SPJobState jobState, out long totalBlobsProcessed, out long totalBlobsFailedVerification, out bool finishedScan)
	{
		bool flag = true;
		bool nullAbsLocatorBlobs = false;
		bool flag2 = false;
		bool exceptionOccurred = false;
		totalBlobsProcessed = 0L;
		totalBlobsFailedVerification = 0L;
		finishedScan = false;
		long siteKeysProcessed = 0L;
		long siteKeysFailed = 0L;
		_ = DateTime.UtcNow;
		string text = string.Format(CultureInfo.InvariantCulture, "___{0}{1}%", new object[2] { ";", absStore.LocatorPrefix });
		ULS.SendTraceTag(19714711u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "We are using a filter of {0} to look for mismatched AbsLocators", text);
		if (!SPKillSwitch.IsActivated(new Guid("1875d959-533a-42a7-9de8-adc7cb8b01ab"), "9/29/2017", "Validate SiteKeys."))
		{
			ValidateABSSiteKeyLocators(absStore, contentDB, text, out siteKeysProcessed, out siteKeysFailed);
			totalBlobsProcessed += siteKeysProcessed;
			totalBlobsFailedVerification += siteKeysFailed;
		}
		SqlSession sqlSession = contentDB.SqlSession;
		if (sqlSession.MinimumCommandTimeout == 0 || sqlSession.MinimumCommandTimeout > 120)
		{
			sqlSession = new SqlSession(sqlSession);
			sqlSession.MinimumCommandTimeout = 120;
		}
		HashSet<Guid> hashSet = new HashSet<Guid>();
		Guid value = Guid.Empty;
		Guid value2 = Guid.Empty;
		byte value3 = 0;
		long value4 = 0L;
		for (int i = 0; i < numberOfBatches; i++)
		{
			if (!flag)
			{
				break;
			}
			if (jobState != null && jobState.ShouldStop)
			{
				break;
			}
			if (jobState != null && !SPContentDatabaseLockManager.CanProcessContentDatabase(contentDB))
			{
				ULS.SendTraceTag(19714715u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Database is marked that it can't be proccessed by timer job.");
				break;
			}
			ValidateBlobsFixMode absValidateBlobsFixMode = GetAbsValidateBlobsFixMode(contentDB);
			if (absValidateBlobsFixMode == ValidateBlobsFixMode.None)
			{
				ULS.SendTraceTag(36501395u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Database has ValidateBlobsFixMode.None set. It can't be proccessed by timer job.");
				break;
			}
			using (new SPMonitoredScope("Scaning for ABS Blobs to re-map ABSLocator"))
			{
				SPStoredProceduresContent.tvpABSStreamDataWithLocator DocStreamsToUpdate;
				using SPSqlCommand updateCommand = SPStoredProceduresContent.proc_UpdateABSLocatorIdForDocStreams(out DocStreamsToUpdate);
				using SPSqlCommand getBlobsCommand = SPStoredProceduresContent.proc_GetDocStreamsForABSLocatorChangeFullScan(batchSize, value, value2, value3, value4, text, true);
				object[] array = ProcessAbsLocatorChanges(absStore, contentDB, sqlSession, getBlobsCommand, updateCommand, DocStreamsToUpdate, absValidateBlobsFixMode, out siteKeysProcessed, out siteKeysFailed, out nullAbsLocatorBlobs, out exceptionOccurred, hashSet);
				if (nullAbsLocatorBlobs)
				{
					flag2 = true;
				}
				if (array == null)
				{
					flag = false;
				}
				else
				{
					value = (Guid)array[2];
					value2 = (Guid)array[1];
					value4 = (long)array[4];
					value3 = (byte)array[3];
				}
				totalBlobsFailedVerification += siteKeysFailed;
				totalBlobsProcessed += siteKeysProcessed;
			}
			ULS.SendTraceTag(19714716u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "We processed {0} blobs, and {1} had errors.", siteKeysProcessed, siteKeysFailed);
			if (totalBlobsFailedVerification > 100)
			{
				ULS.SendTraceTag(22053698u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "We had {0} failures in this run, but we are ignoring them.", totalBlobsFailedVerification);
			}
		}
		if (!flag && !exceptionOccurred)
		{
			if (flag2)
			{
				ULS.SendTraceTag(19714718u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "We found a null abslocatorId on database {0} so we set the next time to use clusterindex to ", contentDB.Name, DateTime.UtcNow.AddDays(1.0));
			}
			else
			{
				finishedScan = true;
				ULS.SendTraceTag(23388386u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "We finished looking for blobs in incorrect location on database {0} ", contentDB.Name);
			}
		}
		if (!exceptionOccurred)
		{
			if (totalBlobsProcessed == 0 && !flag)
			{
				contentDB.AbsLastCleanRunForValidateBlobs = DateTime.UtcNow;
			}
			else
			{
				ULS.SendTraceTag(23388387u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "We had processed {0} blobs, [MoreBlob:{1}] on database {2}", totalBlobsProcessed, flag, contentDB.Name);
				contentDB.AbsLastCleanRunForValidateBlobs = DateTime.MaxValue;
			}
		}
		if (hashSet.Count != 0)
		{
			CreateSiteEncryptionWorkItems(contentDB, hashSet);
		}
	}

	private static void ValidateABSSiteKeyLocators(BlobStore absStore, SPContentDatabase contentDB, string absLocationIdFilter, out long siteKeysProcessed, out long siteKeysFailed)
	{
		siteKeysProcessed = 0L;
		siteKeysFailed = 0L;
		if (!contentDB.SupportsNewSiteKeyLocatorSprocs)
		{
			return;
		}
		Dictionary<string, List<Tuple<AbsSiteKeyLocatorInfo, AbsBlobInfo>>> dictionary = new Dictionary<string, List<Tuple<AbsSiteKeyLocatorInfo, AbsBlobInfo>>>();
		using (new SPMonitoredScope("Scaning for SiteKey Blobs Blobs to re-map ABSLocator"))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetAbsSiteKeysForAbsLocatorChange(absLocationIdFilter);
			using SqlDataReader sqlDataReader = contentDB.SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				Guid guid = (Guid)sqlDataReader["Id"];
				if (sqlDataReader["AbsSiteKeyConfigLocator"] == DBNull.Value)
				{
					ULS.SendTraceTag(25260442u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Site {0} had a null sitekey config locator. not processing.", guid);
					continue;
				}
				byte[] array = (byte[])sqlDataReader["AbsSiteKeyConfigLocator"];
				string text = ((sqlDataReader["AbsSiteKeyLocatorLocationId"] == DBNull.Value) ? null : ((string)sqlDataReader["AbsSiteKeyLocatorLocationId"]));
				AbsSiteKeyLocatorInfo item = new AbsSiteKeyLocatorInfo(guid, array, text);
				Tuple<List<Uri>, List<Uri>> temporaryReadCredentialsFromDatabase = AbsHostServices.GetTemporaryReadCredentialsFromDatabase(contentDB, guid.ToString(), text);
				AbsBlobInfo absBlobInfo = AbsBlobInfo.ForValidate<SiteKeyConfig>(array, text, temporaryReadCredentialsFromDatabase.Item1, temporaryReadCredentialsFromDatabase.Item2);
				if (!dictionary.ContainsKey(absBlobInfo.Partition))
				{
					dictionary.Add(absBlobInfo.Partition, new List<Tuple<AbsSiteKeyLocatorInfo, AbsBlobInfo>>());
				}
				dictionary[absBlobInfo.Partition].Add(new Tuple<AbsSiteKeyLocatorInfo, AbsBlobInfo>(item, absBlobInfo));
				siteKeysProcessed++;
			}
		}
		if (siteKeysProcessed == 0)
		{
			return;
		}
		using (new SPMonitoredScope("Validating the site key blob is in the correct location"))
		{
			Guid guid2 = ULS.CorrelationGetVisibleID();
			foreach (string key in dictionary.Keys)
			{
				List<AbsBlobInfo> list = new List<AbsBlobInfo>();
				foreach (Tuple<AbsSiteKeyLocatorInfo, AbsBlobInfo> item2 in dictionary[key])
				{
					list.Add(item2.Item2);
				}
				using (AbsHostServices.CreateAbsMetricsProvider(guid2, key))
				{
					RequestInfo requestInfo = new RequestInfo(AbsHostServices.Instance.GetRequestConditions(), guid2);
					requestInfo.RequestConditions.NonLocalBlobAccessMode = ValidateBlobsFixMode.DownloadAndUploadBlobsToSameContainerIndex;
					requestInfo.RequestConditions.UseSpeculativeBlobNotFoundForValidation = false;
					absStore.ValidateBlobs(key, list, requestInfo);
				}
			}
		}
		using (new SPMonitoredScope("Updating the site key blob if validation was successful"))
		{
			foreach (string key2 in dictionary.Keys)
			{
				foreach (Tuple<AbsSiteKeyLocatorInfo, AbsBlobInfo> item3 in dictionary[key2])
				{
					if (item3.Item2.Result.ErrorCode != ErrorCodes.Nil)
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "[Site={0}] failed to validate site key locator", new object[1] { item3.Item1.SiteId });
						ULS.SendTraceTag(25260443u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, text2);
						AbsHostServices.Instance.RaiseEscalation("AbsSiteKeyLocatorValidationFailed", "AbsSiteKeyLocatorValidationFailed", text2, new Dictionary<string, string>
						{
							{ "Database", contentDB.Name },
							{
								"Site",
								item3.Item1.SiteId.ToString()
							},
							{
								"BlobInfo",
								item3.Item2.ExtendedInfoForLog
							},
							{
								"DocInfo_AbsLocatorId",
								item3.Item1.AbsLocatorId
							},
							{
								"ResultBlobInfo_AbsLocatorId",
								item3.Item2.AbsLocatorId
							}
						});
					}
					else
					{
						ULS.SendTraceTag(25260444u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Site {0} validated site key locator and new locatorid is {1}", item3.Item1.SiteId, item3.Item2.AbsLocatorId);
						using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_UpdateAbsSiteKeysForAbsLocatorLocationId(item3.Item1.SiteId, item3.Item2.AbsLocatorId, item3.Item1.LocatorBytes);
						contentDB.SqlSession.ExecuteNonQuery(sPSqlCommand2);
					}
				}
			}
		}
	}

	private static void CreateSiteEncryptionWorkItems(SPContentDatabase contentDB, IEnumerable<Guid> siteIdLocatorsUpdated)
	{
		Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>();
		foreach (Guid item in siteIdLocatorsUpdated)
		{
			if (AbsHostServices.Instance.IsSiteBYOKEnabled(item))
			{
				ULS.SendTraceTag(22836188u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "We updated some Abs locators on [Database={0}] [SiteId={1}] so we will trigger encryption job", contentDB.Name, item);
				Guid fundamentalSiteId = AbsHostServices.GetFundamentalSiteId(item);
				if (!dictionary.ContainsKey(fundamentalSiteId))
				{
					dictionary.Add(fundamentalSiteId, new List<Guid>());
				}
				dictionary[fundamentalSiteId].Add(item);
			}
		}
		foreach (KeyValuePair<Guid, List<Guid>> item2 in dictionary)
		{
			Guid key = item2.Key;
			List<Guid> value = item2.Value;
			using SPSite funSite = new SPSite(key, SPUserToken.SystemAccount);
			ULS.SendTraceTag(22836189u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Processing [FunSiteId={0}] for creating SiteEncryptionWorkItem(s)", key);
			foreach (Guid item3 in value)
			{
				SPOnboardSiteForBringYourOwnKeyJobDefinition.CreateAbsInfoUpdateWorkItem(funSite, item3);
			}
		}
	}

	internal bool UpdateAbsInfosWithSiteKey(BlobStore absStore, Guid siteId, int numberOfBatches, int batchSize, SPJobState jobState, out long totalBlobsProcessed)
	{
		SPContentDatabase cdb = m_cdb;
		bool flag = true;
		totalBlobsProcessed = 0L;
		string currentSiteKeyId = absStore.SiteKeyStore.GetCurrentSiteKeyId(siteId.ToString(), ULS.CorrelationGetVisibleID());
		if (string.IsNullOrWhiteSpace(currentSiteKeyId))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Trying to update AbsInfos without SiteKey applied to [Database={0}] [SiteId={1}]", new object[2] { cdb.Name, siteId }));
		}
		string currentLocatorFilter = AbsHostServices.Instance.CurrentLocatorFilter;
		string text = string.Format(CultureInfo.InvariantCulture, "__{0}{1}%", new object[2] { currentSiteKeyId, ";" });
		ULS.SendTraceTag(22836190u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "In [ContentDb={0}], we are using filters [CurrentAbsLocator={1}] [SiteKeyLocator={2}] to look for mismatched AbsLocators", cdb.Name, currentLocatorFilter, text);
		SqlSession sqlSession = cdb.SqlSession;
		if (sqlSession.MinimumCommandTimeout == 0 || sqlSession.MinimumCommandTimeout > 120)
		{
			sqlSession = new SqlSession(sqlSession);
			sqlSession.MinimumCommandTimeout = 120;
		}
		AbsDocStreamMarker absDocStreamMarker = AbsDocStreamMarker.DefaultStart;
		for (int i = 0; i < numberOfBatches; i++)
		{
			if (!flag)
			{
				break;
			}
			long blobsProcessed = 0L;
			if (jobState != null && jobState.ShouldStop)
			{
				return true;
			}
			if (!SPContentDatabaseLockManager.CanProcessContentDatabase(cdb))
			{
				ULS.SendTraceTag(22836191u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "[Database={0}] is marked that it can't be proccessed by timer job.", cdb.Name);
				break;
			}
			using (new SPMonitoredScope("Processing ABS infos to re-map SiteKey"))
			{
				SPStoredProceduresContent.tvpStreamDataForSiteKeyUpdate DocStreamsToUpdate;
				using (SPSqlCommand updateAbsInfosCmd = SPStoredProceduresContent.proc_UpdateAbsInfoForSiteKeyChangeWithPreviousCheck(out DocStreamsToUpdate))
				{
					using SPSqlCommand getAbsInfosCommand = SPStoredProceduresContent.proc_GetDocStreamsForSiteKeyChangeFromCurrentLocation(batchSize, siteId, absDocStreamMarker.DocId, absDocStreamMarker.Partition, absDocStreamMarker.BSN, text, currentLocatorFilter);
					try
					{
						absDocStreamMarker = ProcessAbsInfoChanges(absStore, cdb, siteId, sqlSession, getAbsInfosCommand, updateAbsInfosCmd, DocStreamsToUpdate, out blobsProcessed);
						flag = absDocStreamMarker != null;
						ULS.SendTraceTag(24700176u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "In [Database={0}], Encrypted [BlobCount={1}] in [Site={2}] with SiteKey, [LastMarker={3}] [MoreBlobs={4}]", cdb.Name, blobsProcessed, siteId, (absDocStreamMarker == null) ? string.Empty : absDocStreamMarker.ForLog(), flag);
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(22836192u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "SQL Exception occurred while updating the AbsInfo for blobs. {0}", ex);
						flag = true;
					}
				}
				totalBlobsProcessed += blobsProcessed;
			}
		}
		if (!flag)
		{
			return totalBlobsProcessed != 0;
		}
		return true;
	}

	private AbsDocStreamMarker ProcessAbsInfoChanges(BlobStore absStore, SPContentDatabase contentDB, Guid siteId, SqlSession sqlSession, SPSqlCommand getAbsInfosCommand, SPSqlCommand updateAbsInfosCmd, SPStoredProceduresContent.tvpStreamDataForSiteKeyUpdate tvpStreamDataForSiteKeyUpdate, out long blobsProcessed)
	{
		blobsProcessed = 0L;
		AbsDocStreamMarker result = null;
		object[] array = null;
		_ = Guid.Empty;
		byte partition = 0;
		Guid docId = Guid.Empty;
		long bsn = 0L;
		List<AbsDocStreamInfo> list = new List<AbsDocStreamInfo>();
		using (new SPMonitoredScope("Processing AbsInfos from the content database for SiteKey update"))
		{
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
			{
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(getAbsInfosCommand, CommandBehavior.SequentialAccess);
				while (sqlDataReader.Read())
				{
					array = new object[14];
					sqlDataReader.GetValues(array);
					partition = (byte)array[3];
					docId = (Guid)array[1];
					bsn = (long)array[4];
					Guid absId = (Guid)array[10];
					byte[] absInfo = (byte[])array[11];
					string absLocatorId = (string)array[13];
					list.Add(new AbsDocStreamInfo(partition, docId, bsn, absId, absInfo, absLocatorId));
				}
			}
		}
		if (list.Count != 0)
		{
			ULS.SendTraceTag(22836193u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Encrypting [{0}] AbsInfos for [SiteId={1}]", list.Count, siteId);
			RequestInfo requestInfo = new RequestInfo(null, ULS.CorrelationGetVisibleID());
			requestInfo.RequestConditions.UseSiteKeyData = true;
			List<AbsInfoWithLocator> list2 = absStore.SiteKeyStore.EncryptAbsInfosUsingSiteKey(siteId.ToString(), list.Select((AbsDocStreamInfo d) => d.AbsInfo), requestInfo);
			if (list2.Count != list.Count)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Mismatched output from EncryptAbsInfosUsingSiteKey [InputAbsInfoCount={0}] [OutputAbsInfoCount={1}]", new object[2] { list.Count, list2.Count }));
			}
			for (int num = 0; num < list.Count; num++)
			{
				byte[] absInfoBytes = list2[num].AbsInfoBytes;
				string absLocatorId2 = list2[num].AbsLocatorId;
				AbsDocStreamInfo absDocStreamInfo = list[num];
				tvpStreamDataForSiteKeyUpdate.Add(siteId, absDocStreamInfo.DocId, absDocStreamInfo.Partition, absDocStreamInfo.BSN, absDocStreamInfo.AbsId, absInfoBytes, absLocatorId2, absDocStreamInfo.AbsInfo, absDocStreamInfo.AbsLocatorId);
			}
			using (new SPMonitoredScope("Updating the AbsInfos in the content database"))
			{
				sqlSession.ExecuteNonQuery(updateAbsInfosCmd);
			}
			blobsProcessed = list.Count;
			result = new AbsDocStreamMarker(partition, docId, bsn);
		}
		return result;
	}

	internal ValidateBlobsFixMode GetAbsValidateBlobsFixMode(SPContentDatabase contentDB)
	{
		string absValidateBlobsFixMode = contentDB.AbsValidateBlobsFixMode;
		if (string.IsNullOrWhiteSpace(absValidateBlobsFixMode) || !Enum.TryParse<ValidateBlobsFixMode>(absValidateBlobsFixMode, out var result))
		{
			return ValidateBlobsFixMode.TouchBlobsUsingAltCreds;
		}
		switch (result)
		{
		case ValidateBlobsFixMode.DownloadAndUploadBlobsToSameContainerIndex:
			if (IsMissingNetworkOffPeakData)
			{
				ULS.SendTraceTag(22344274u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Missing OffPeakData for Network, can't use [ValidateBlobsFixMode=DownloadAndUploadBlobsToSameContainerIndex] in [Database={0}]", contentDB.Name);
				return ValidateBlobsFixMode.TouchBlobsUsingAltCreds;
			}
			if (!Utils.IsOffPeakTime(DateTimeOffset.UtcNow, NetworkOffPeakStartTimeUtc.TimeOfDay, NetworkOffPeakEndTimeUtc.TimeOfDay, includeWeekends: true))
			{
				ULS.SendTraceTag(22344275u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "We are running business hours for Network, can't use [ValidateBlobsFixMode=DownloadAndUploadBlobsToSameContainerIndex] in [Database={0}]", contentDB.Name);
				return ValidateBlobsFixMode.None;
			}
			break;
		case ValidateBlobsFixMode.ForcedDownloadAndUploadBlobsToSameContainerIndex:
			return ValidateBlobsFixMode.DownloadAndUploadBlobsToSameContainerIndex;
		}
		return result;
	}

	internal ValidateBlobsDeleteMode GetAbsValidateBlobsDeleteMode(SPContentDatabase contentDB)
	{
		string absValidateBlobsDeleteMode = contentDB.AbsValidateBlobsDeleteMode;
		if (string.IsNullOrWhiteSpace(absValidateBlobsDeleteMode) || !Enum.TryParse<ValidateBlobsDeleteMode>(absValidateBlobsDeleteMode, out var result))
		{
			return ValidateBlobsDeleteMode.None;
		}
		return result;
	}

	internal object[] ProcessAbsLocatorChanges(BlobStore absStore, SPContentDatabase contentDB, SqlSession sqlSession, SPSqlCommand getBlobsCommand, SPSqlCommand updateCommand, SPStoredProceduresContent.tvpABSStreamDataWithLocator tvpAbsLocator, ValidateBlobsFixMode blobFixMode, out long blobsProcessed, out long blobsOrphaned, out bool nullAbsLocatorBlobs, out bool exceptionOccurred, HashSet<Guid> siteIdsLocatorsUpdated)
	{
		ValidateBlobsDeleteMode absValidateBlobsDeleteMode = GetAbsValidateBlobsDeleteMode(contentDB);
		blobsOrphaned = 0L;
		GetBlobInfoFromDatabase(contentDB, sqlSession, getBlobsCommand, out blobsProcessed, out nullAbsLocatorBlobs, out exceptionOccurred, out var lastRow, out var blobAbsInfos, out var absIdDocInformation);
		if (blobsProcessed != 0)
		{
			ULS.SendTraceTag(22075461u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Using [ValidateBlobsFixMode={0}] and [ValidateBlobsDeleteMode={1}] in [Database={2}]", blobFixMode, absValidateBlobsDeleteMode, contentDB.Name);
			blobsOrphaned = ValidateBlobLocations(absStore, contentDB, tvpAbsLocator, blobAbsInfos, absIdDocInformation, blobFixMode, absValidateBlobsDeleteMode, out var validatedBlobsToDelete);
			using (new SPMonitoredScope("Updating the AbsLocator Information in the content database"))
			{
				try
				{
					sqlSession.ExecuteNonQuery(updateCommand);
					siteIdsLocatorsUpdated.UnionWith(blobAbsInfos.Keys);
					if (absValidateBlobsDeleteMode == ValidateBlobsDeleteMode.DeleteSourceBlobOnTenantMove && validatedBlobsToDelete.Count != 0 && !SPKillSwitch.IsActivated(DeleteSourceTenantMoveBlobsKillSwitchId, "2/9/2018", "DeleteSourceTenantMoveBlobs"))
					{
						SendMessageToDeleteBlobs(contentDB, validatedBlobsToDelete);
					}
					else if (validatedBlobsToDelete.Count != 0)
					{
						ULS.SendTraceTag(36471703u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Would have sent delete request for [BlobCount={0}] blobs from [ContentDB={1}], but database is set to [DeleteMode={2}]", validatedBlobsToDelete.Count, contentDB.Name, absValidateBlobsDeleteMode);
					}
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(19714755u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "SQL Exception occurred while updating the list of blobs {0}", ex);
					blobsOrphaned = blobsProcessed;
				}
			}
		}
		return lastRow;
	}

	private static void SendMessageToDeleteBlobs(SPContentDatabase contentDB, List<AbsLocatorPair> validatedBlobsToDelete)
	{
		ULS.SendTraceTag(36226659u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Sending delete request for [BlobCount={0}] blobs from [ContentDB={1}]", validatedBlobsToDelete.Count, contentDB.Name);
		Guid guid = ULS.CorrelationGetVisibleID();
		AbsHostRuntimeReadOnlyConfig absRuntimeConfig = AbsHostServices.Instance.GetAbsRuntimeConfig(guid);
		if (absRuntimeConfig == null || absRuntimeConfig.AzureJobsConfig == null)
		{
			ULS.SendTraceTag(36471704u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "Failed to send request because absConfig or absConfig.AzureJobsConfig was null");
			return;
		}
		int incrementalBlobDeleteBatchSize = contentDB.IncrementalBlobDeleteBatchSize;
		List<RemoteFunction> list = new List<RemoteFunction>(incrementalBlobDeleteBatchSize);
		foreach (AbsLocatorPair item in validatedBlobsToDelete)
		{
			list.Add(new MoveBlobDeleteFunction(item.SiteId, item.AbsId, item.SourceLocatorId, item.TargetLocatorId, item.Partition));
		}
		if (!SPKillSwitch.IsActivated(s_moveBlobDeleteBufferKillSwitch, "4/27/2018", "SNAP_Abs_AddDelayBufferInMoveBlobDelete"))
		{
			TimeSpan value = TimeSpan.FromDays(2.0);
			AbsHostServices.AddAzureJobFunctions(contentDB.Name, guid, absRuntimeConfig.AzureJobsConfig, incrementalBlobDeleteBatchSize, list, value);
		}
		else
		{
			AbsHostServices.AddAzureJobFunctions(contentDB.Name, guid, absRuntimeConfig.AzureJobsConfig, incrementalBlobDeleteBatchSize, list);
		}
	}

	private void GetBlobInfoFromDatabase(SPContentDatabase contentDB, SqlSession sqlSession, SPSqlCommand getBlobsCommand, out long blobsProcessed, out bool nullAbsLocatorBlobs, out bool exceptionOccurred, out object[] lastRow, out Dictionary<Guid, List<AbsBlobInfo>> blobAbsInfos, out Dictionary<Guid, Dictionary<Guid, List<DocStreamInfo>>> absIdDocInformation)
	{
		if (!_contentDatabaseIdForSiteIdCache.Equals(contentDB.Id))
		{
			_contentDatabaseIdForSiteIdCache = contentDB.Id;
			_siteIdsInDatabase.Clear();
			_siteIdsNotInDatabase.Clear();
		}
		blobsProcessed = 0L;
		lastRow = null;
		blobAbsInfos = new Dictionary<Guid, List<AbsBlobInfo>>();
		nullAbsLocatorBlobs = false;
		exceptionOccurred = false;
		absIdDocInformation = new Dictionary<Guid, Dictionary<Guid, List<DocStreamInfo>>>();
		using (new SPMonitoredScope("Processing the Absinfo from the content database"))
		{
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
			{
				try
				{
					using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(getBlobsCommand, CommandBehavior.SequentialAccess);
					while (sqlDataReader.Read())
					{
						blobsProcessed++;
						lastRow = new object[14];
						sqlDataReader.GetValues(lastRow);
						Guid guid = (Guid)lastRow[2];
						Guid guid2 = (Guid)lastRow[1];
						long bSN = (long)lastRow[4];
						byte partition = (byte)lastRow[3];
						Guid guid3 = (Guid)lastRow[10];
						if (!SPKillSwitch.IsActivated(SkipNonFarmLocalSitesKillSwitchId, "3/22/2018", "SkipSitesNotInLocalFarm"))
						{
							if (_siteIdsNotInDatabase.Contains(guid))
							{
								continue;
							}
							if (!_siteIdsInDatabase.Contains(guid))
							{
								SPContentDatabase sPDatabaseFromSiteId = AbsHostServices.GetSPDatabaseFromSiteId(guid, contentDB);
								if (!(sPDatabaseFromSiteId != null) || !sPDatabaseFromSiteId.Name.Equals(contentDB.Name, StringComparison.OrdinalIgnoreCase))
								{
									_siteIdsNotInDatabase.Add(guid);
									ULS.SendTraceTag(36726298u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Skipping validation of [SiteId={0}] because it is not in this [Database={1}]", guid, contentDB.Name);
									continue;
								}
								_siteIdsInDatabase.Add(guid);
							}
						}
						if (lastRow[11] == DBNull.Value)
						{
							ULS.SendTraceTag(36512905u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "There is an AbsId with a null Absinfo for SiteId [{0}], DocId [{1}], absid [{2}] for validation", guid, guid2, guid3);
							continue;
						}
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
							absIdDocInformation[guid] = new Dictionary<Guid, List<DocStreamInfo>>();
						}
						if (!absIdDocInformation[guid].ContainsKey(guid3))
						{
							absIdDocInformation[guid].Add(guid3, new List<DocStreamInfo>());
							flag = false;
						}
						absIdDocInformation[guid][guid3].Add(new DocStreamInfo
						{
							DocId = guid2,
							BSN = bSN,
							Partition = partition,
							AbsInfo = array,
							AbsLocatorId = text
						});
						if (flag)
						{
							ULS.SendTraceTag(19714720u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Verbose, "We found an AbsId that is a duplicate, but this is expected. We will only validate once.");
							continue;
						}
						Tuple<List<Uri>, List<Uri>> temporaryReadCredentialsFromDatabase = AbsHostServices.GetTemporaryReadCredentialsFromDatabase(contentDB, guid.ToString(), text);
						AbsBlobInfo item = AbsBlobInfo.ForValidate(guid3.ToString(), new MemoryStream(array), text, temporaryReadCredentialsFromDatabase.Item1, temporaryReadCredentialsFromDatabase.Item2);
						ULS.SendTraceTag(19714721u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Verbose, "We have queued site: {0} and absid: {1} for validation", guid, guid3);
						if (!blobAbsInfos.ContainsKey(guid))
						{
							blobAbsInfos.Add(guid, new List<AbsBlobInfo>());
						}
						blobAbsInfos[guid].Add(item);
					}
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(19714722u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "SQL Exception occurred while getting the list of blobs. We will continue with {0}. {1}", blobsProcessed, ex);
					exceptionOccurred = true;
				}
			}
		}
	}

	private long ValidateBlobLocations(BlobStore absStore, SPContentDatabase contentDB, SPStoredProceduresContent.tvpABSStreamDataWithLocator tvpAbsLocator, Dictionary<Guid, List<AbsBlobInfo>> blobAbsInfos, Dictionary<Guid, Dictionary<Guid, List<DocStreamInfo>>> absIdDocInformation, ValidateBlobsFixMode blobFixMode, ValidateBlobsDeleteMode blobDeleteMode, out List<AbsLocatorPair> validatedBlobsToDelete)
	{
		validatedBlobsToDelete = new List<AbsLocatorPair>();
		long num = 0L;
		if (blobAbsInfos.Count == 0)
		{
			return 0L;
		}
		using (new SPMonitoredScope("Validating the blob is in the correct location"))
		{
			foreach (Guid key in blobAbsInfos.Keys)
			{
				ULS.SendTraceTag(19714723u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Validating [BlobCount={0}] from [SiteId={1}]", blobAbsInfos[key].Count, key);
				Guid guid = ULS.CorrelationGetVisibleID();
				string text = key.ToString();
				using (AbsHostServices.CreateAbsMetricsProvider(guid, text))
				{
					RequestInfo requestInfo = new RequestInfo(AbsHostServices.Instance.GetRequestConditions(), guid);
					requestInfo.RequestConditions.NonLocalBlobAccessMode = blobFixMode;
					if (!SPKillSwitch.IsActivated(SPContentDatabase.AbsAltCredTouchSourceKillSwitch, "03/27/2017", "SNAP_Abs_UseAltCredTouchSource"))
					{
						requestInfo.RequestConditions.AltCredTouchSourceLocator = contentDB.AbsAltCredSourceLocator;
					}
					absStore.ValidateBlobs(text, blobAbsInfos[key], requestInfo);
				}
				foreach (AbsBlobInfo item in blobAbsInfos[key])
				{
					Guid guid2 = Guid.Parse(item.AbsId);
					if (!absIdDocInformation[key].ContainsKey(guid2))
					{
						ULS.SendTraceTag(19714752u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "We have an absid that does not have document info absid {0} , siteid {1}", guid2, key);
						continue;
					}
					if (!SPKillSwitch.IsActivated(DeleteSourceTenantMoveBlobsKillSwitchId, "2/9/2018", "DeleteSourceTenantMoveBlobs") && item.Result.ErrorCode == ErrorCodes.Nil && !string.IsNullOrEmpty(item.AbsLocatorId) && blobDeleteMode == ValidateBlobsDeleteMode.DeleteSourceBlobOnTenantMove)
					{
						DocStreamInfo docStreamInfo = absIdDocInformation[key][guid2].First();
						AbsLocator absLocator = new AbsLocator(docStreamInfo.AbsLocatorId);
						AbsLocator absLocator2 = new AbsLocator(item.AbsLocatorId);
						if (!absLocator2.FailedToPopulate && !absLocator2.FailedToPopulateOld && !absLocator.IsInSamePool(absLocator2))
						{
							validatedBlobsToDelete.Add(new AbsLocatorPair(docStreamInfo.AbsLocatorId, item.AbsLocatorId, key, guid2, docStreamInfo.Partition));
						}
					}
					foreach (DocStreamInfo item2 in absIdDocInformation[key][guid2])
					{
						if (item.Result.ErrorCode != ErrorCodes.Nil)
						{
							num++;
							if (item.Result.ChainedErrorCode == ErrorCodes.SpeculativeBlobNotFound)
							{
								ULS.SendTraceTag(23356173u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "We speculatively failed validation on [Blob={0}]", item.ExtendedInfoForLog);
								if (item2.AbsLocatorId != item.AbsLocatorId)
								{
									tvpAbsLocator.Add(key, item2.DocId, item2.BSN, item2.Partition, guid2, item2.AbsInfo, item.AbsLocatorId);
								}
								continue;
							}
							string text2 = string.Format(CultureInfo.InvariantCulture, "We failed to validate [Blob={0}], [ErrorCode={1}] Exception: {2}", new object[3]
							{
								item.ExtendedInfoForLog,
								item.Result.ErrorCode,
								item.Result.Exception
							});
							ULS.SendTraceTag(19714753u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, text2);
							uint tag = TaggingUtilities.ReserveTag(19714756u);
							RecordMissedABSBlobLocatorId(tag, key, item2, item, contentDB.Name, blobFixMode);
							if (!SPKillSwitch.IsActivated(s_updateLocatorsToFailedOnFirstAttemptKillSwitch, "4/18/2018", "SNAP_Abs_AlwaysUpdateLocatorsToFailedOnFirstAttempt"))
							{
								if (item.AbsLocatorId != item2.AbsLocatorId && !absStore.IsLocatorInStore(item.AbsLocatorId))
								{
									tvpAbsLocator.Add(key, item2.DocId, item2.BSN, item2.Partition, guid2, item2.AbsInfo, item.AbsLocatorId);
								}
							}
							else if (string.IsNullOrEmpty(item2.AbsLocatorId))
							{
								tvpAbsLocator.Add(key, item2.DocId, item2.BSN, item2.Partition, guid2, item2.AbsInfo, item.AbsLocatorId);
							}
							if (item.Result.ErrorCode == ErrorCodes.FailedUploadConsistencyCheck)
							{
								AbsHostServices.Instance.RaiseEscalation("AbsBlobNearFarMD5Mismatch", "AbsBlobNearFarMD5Mismatch", text2, new Dictionary<string, string>
								{
									{ "Database", contentDB.Name },
									{ "SiteId", text }
								});
							}
						}
						else if (item.AbsLocatorId == null)
						{
							ULS.SendTraceTag(19714754u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "AbsLocatoreId is null in blobinfo for [blob={0}]", item.ExtendedInfoForLog);
							num++;
						}
						else
						{
							if (blobFixMode == ValidateBlobsFixMode.DownloadAndUploadBlobsToSameContainerIndex)
							{
								uint tag2 = TaggingUtilities.ReserveTag(34182114u);
								RecordMissedABSBlobLocatorId(tag2, key, item2, item, contentDB.Name, blobFixMode);
							}
							tvpAbsLocator.Add(key, item2.DocId, item2.BSN, item2.Partition, guid2, item2.AbsInfo, item.AbsLocatorId);
						}
					}
				}
			}
			return num;
		}
	}

	private void RecordMissedABSBlobLocatorId(uint tag, Guid SiteId, DocStreamInfo docInformation, AbsBlobInfo blobInfo, string databaseName, ValidateBlobsFixMode blobFixMode)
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
			string value = ((blobInfo.Result.Exception != null) ? blobInfo.Result.Exception.Message : string.Empty);
			dictionary.Add("ExceptionMessage", value);
			SPReliabilityMonitorBase.WriteFailureTag(tag, "FailedLocatorChange", null, Guid.Empty, SPLogType.Diagnostic, dictionary);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19714757u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Unable to send SLAPI {0}", ex);
		}
	}

	internal void MigrateSiteToAbsStorage(BlobStore ABSStore, SPContentDatabase ContentDB, Guid SiteId, SPABSHashChecker AbsHashChecker, long maxCounter, SPJobState jobState, out long bytesDrained, out long bytesOrphaned)
	{
		bool moreBlobs = true;
		bytesDrained = 0L;
		bytesOrphaned = 0L;
		DateTime now = DateTime.Now;
		MigrateRecordsToAbsStorage(ABSStore, ContentDB, SiteId, Guid.Empty, AbsHashChecker, maxCounter, jobState, out moreBlobs, out bytesDrained, out bytesOrphaned);
		if (moreBlobs)
		{
			ULS.SendTraceTag(4846413u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ABS Draining for Site {0} has not finished.", SiteId.ToString());
		}
		int num = (int)DateTime.Now.Subtract(now).TotalSeconds;
		if (num == 0)
		{
			num = 1;
		}
		long num2 = bytesDrained / num;
		ULS.SendTraceTag(5607686u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ABS Draining for Site {0} Drained {1} bytes in {2} seconds. Drain in {3} Bytes per second ", SiteId.ToString(), bytesDrained.ToString(CultureInfo.InvariantCulture), num.ToString(CultureInfo.InvariantCulture), num2.ToString(CultureInfo.InvariantCulture));
	}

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
		DateTime skipDrainInlineStreamExpires = ContentDB.SkipDrainInlineStreamExpires;
		Guid value = Guid.Empty;
		byte value2 = 0;
		long value3 = 0L;
		SqlSession sqlSession = ContentDB.SqlSession;
		string name = ContentDB.Name;
		moreBlobs = true;
		List<SPABSHostBlob> list = new List<SPABSHostBlob>();
		SPWebService contentService = SPWebService.ContentService;
		int value4 = ((contentService == null) ? 64320 : contentService.FileReadChunkSize);
		int num = 60;
		long num2 = 0L;
		int num3 = 5;
		int num4 = 120;
		if (sqlSession.MinimumCommandTimeout < num4)
		{
			sqlSession = new SqlSession(sqlSession);
			sqlSession.MinimumCommandTimeout = num4;
		}
		while (moreBlobs && num2 < maxCounter)
		{
			using (AbsHostServices.CreateAbsMetricsProvider(ULS.CorrelationGetVisibleID(), SiteId.ToString()))
			{
				if (jobState != null && jobState.ShouldStop)
				{
					break;
				}
				list.Clear();
				num2++;
				int num5 = 0;
				long num6 = 0L;
				long bytesOrphanedThisBatch = 0L;
				try
				{
					if (skipDrainInlineStreamExpires < DateTime.UtcNow.AddMinutes(-5.0))
					{
						ContentDB.LockForDrain(fLock: true, bytesDrained);
						skipDrainInlineStreamExpires = ContentDB.SkipDrainInlineStreamExpires;
					}
					if (!SPFarm.CheckFlag((ServerDebugFlags)25009))
					{
						SPCoordinatedStreamBufferFactory.RecordMemoryAllocation(-SPCoordinatedStreamBufferFactory.CurrentMemoryAllocation() - 314572800);
					}
					DateTime dateTime;
					using (DisposalEscrow disposalEscrow = new DisposalEscrow("MigrateRecordsToAbsStorage - GetStreams + Write"))
					{
						Dictionary<Guid, List<AbsBlobInfo>> dictionary = new Dictionary<Guid, List<AbsBlobInfo>>();
						using (SPMonitoredScopeFactory.Create(959657571u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, string.Concat("ABS Draining Get streams for Site: ", SiteId, " DB: ", name), SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS))
						{
							try
							{
								using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDocStreamsForABS(SiteId, Guid.Empty.Equals(DocId) ? ((Guid?)null) : new Guid?(DocId), 0, 62914560, value4, num, value, value2, value3);
								sPSqlCommand.CommandTimeout = num4;
								using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
								{
									using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess);
									while (sqlDataReader.Read())
									{
										SPDocumentStreamResult stmResult;
										SPCoordinatedStreamBuffer sPCoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateFromStreamRowset(sqlSession, sqlDataReader, startFilling: false, bGetHash: true, out stmResult);
										SiteId = stmResult.siteId;
										if (string.IsNullOrEmpty(stmResult.hexStreamHash))
										{
											ULS.SendTraceTag(5256779u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "ABS Draining Failed to get the the Hash out from the Site {0}, we need upgrade before we drain", SiteId.ToString());
											throw new InvalidOperationException("ABS Draining Blob write to ABS failed to get the Hash out.");
										}
										Stream stream = sPCoordinatedStreamBuffer.GetStream();
										disposalEscrow.Add(stream);
										SPABSHostBlob item = new SPABSHostBlob(stmResult.siteId, stmResult.docId, stmResult.bsn, stmResult.partition, stmResult.cbContent, stmResult.hexStreamHash, sPCoordinatedStreamBuffer, AbsBlobInfo.ForWrite(stream));
										num6 += stmResult.cbContent;
										list.Add(item);
										value = stmResult.docId;
										value2 = stmResult.partition;
										value3 = stmResult.bsn;
									}
								}
								if (sPSqlCommand.ReturnValue != 0)
								{
									throw SPException.FromWin32(sPSqlCommand.ReturnValue);
								}
							}
							catch (SqlException ex)
							{
								ULS.SendTraceTag(4846414u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "ABS Draining Failed to get the stream out from Site {0} with exception: {1}", SiteId.ToString(), ex);
								num5++;
								if (sqlSession.ShouldRetryForException(ex, retryForDeadlock: true) && num5 <= num3)
								{
									continue;
								}
								throw;
							}
						}
						int seconds = (int)(num6 / 4473924);
						dateTime = DateTime.Now + new TimeSpan(0, 0, seconds);
						ULS.SendTraceTag(4846415u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ABS Draining Get Streams from Site {0} with round {1}, Draining {2} bytes", SiteId.ToString(), num2.ToString(CultureInfo.InvariantCulture), num6.ToString(CultureInfo.InvariantCulture));
						using (SPMonitoredScopeFactory.Create(929445429u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, string.Concat("ABS Draining waiting for background fillers for Site: ", SiteId, " DB: ", name), SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS))
						{
							foreach (SPABSHostBlob item2 in list)
							{
								try
								{
									item2.StreamBuffer.WaitForFullFile();
									item2.StreamFilled = true;
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(4846416u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "ABS Draining Failed to fill the stream out from Site {0} Doc {1} BSN {2} Partition {3} with exception: {4}", item2.SiteId.ToString(), item2.DocId.ToString(), item2.BSN.ToString(CultureInfo.InvariantCulture), item2.Partition.ToString(CultureInfo.InvariantCulture), ex2);
									continue;
								}
								if (item2.StreamFilled)
								{
									if (!dictionary.ContainsKey(item2.SiteId))
									{
										List<AbsBlobInfo> value5 = new List<AbsBlobInfo>();
										dictionary[item2.SiteId] = value5;
									}
									dictionary[item2.SiteId].Add(item2.ABSInfo);
								}
							}
						}
						using (SPMonitoredScopeFactory.Create(1920625526u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, string.Concat("ABS Draining writing to ABS for Site: ", SiteId, " DB: ", name), SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS))
						{
							foreach (Guid key in dictionary.Keys)
							{
								try
								{
									if (dictionary[key] != null && dictionary[key].Count > 0)
									{
										List<AbsBlobInfo> list2 = dictionary[key];
										RequestConditions requestConditions = AbsHostServices.Instance.GetRequestConditions();
										if (requestConditions == null)
										{
											requestConditions = new RequestConditions();
										}
										requestConditions.EnableWriteVerification = false;
										requestConditions.UseSiteKeyData = AbsHostServices.Instance.IsSiteBYOKEnabled(key);
										requestConditions.DeleteUploadedBlobOnFailure = true;
										RequestInfo requestInfo = new RequestInfo(requestConditions, ULS.CorrelationGetVisibleID());
										ABSStore.WriteBlobs(key.ToString(), list2, requestInfo);
										int num7 = list2.Count((AbsBlobInfo wb) => wb.Result.ErrorCode == ErrorCodes.Nil);
										ULS.PerfmonIncrement(PCID.ABSBlobWriteSuccess, num7);
										int num8 = list2.Count - num7;
										ULS.PerfmonIncrement(PCID.ABSBlobWriteFailures, num8);
									}
								}
								catch (Exception ex3)
								{
									bytesOrphanedThisBatch = num6;
									ULS.SendTraceTag(4846417u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ABS Draining Failed to write  the stream  out to abs from Site {0} with exception: {1} ; might cause {2} bytes orphaned blobs", key.ToString(), ex3, num6.ToString(CultureInfo.InvariantCulture));
									throw;
								}
							}
						}
						goto IL_0785;
					}
					IL_0785:
					moreBlobs = num == list.Count;
					using (SPMonitoredScopeFactory.Create(929445428u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, string.Concat("ABS Draining verifying and committing the streams for Site: ", SiteId, " DB: ", name), SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS))
					{
						try
						{
							VerifyABSBlobsInParallel(list, sqlSession, ContentDB.SupportsAbSValidationInDrainPut, out bytesOrphanedThisBatch);
						}
						catch (Exception ex4)
						{
							bytesOrphanedThisBatch = num6;
							ULS.SendTraceTag(6041934u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ABS Draining Failed to write  the stream  out to abs from Site {0} with exception: {1} ; might cause {2} bytes orphaned blobs", SiteId.ToString(), ex4, num6.ToString(CultureInfo.InvariantCulture));
							throw;
						}
						double totalMilliseconds = (dateTime - DateTime.Now).TotalMilliseconds;
						if (!SPFarm.Local.ServerDebugFlags.Contains(6013))
						{
							if (totalMilliseconds > 0.0)
							{
								ULS.SendTraceTag(4846419u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ABS Draining sleep {0} milisecond to put  the drain stream", totalMilliseconds.ToString(CultureInfo.InvariantCulture));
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
							ULS.SendTraceTag(19797400u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ABS Draining is NOT going to sleep for {0} milisecond because DisableDrainThrottles is set.", totalMilliseconds.ToString(CultureInfo.InvariantCulture));
						}
					}
				}
				catch (Exception ex5)
				{
					ULS.SendTraceTag(6041935u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ABS Draining Failed for batch from  Site {0} Doc {1} BSN {2} Partition {3} with exception: {4}", SiteId.ToString(), value.ToString(), value3.ToString(CultureInfo.InvariantCulture), value2.ToString(CultureInfo.InvariantCulture), ex5);
					throw;
				}
				finally
				{
					bytesDrained += num6;
					bytesOrphaned += bytesOrphanedThisBatch;
				}
				continue;
			}
		}
		list.Clear();
	}

	private static bool VerifySingleBlob(SPABSHostBlob b, SPABSHashChecker hasher, SqlSession session, SPMonitoredScope parentScope, SPBackgroundFillerManager fillerMgr, SPDiagnosticsState diagState)
	{
		bool result = false;
		if (b.StreamFilled)
		{
			if (b.ABSInfo.Result.ErrorCode != ErrorCodes.Nil)
			{
				ULS.SendTraceTag(4989888u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ABS drain failed to write blob {0} of doc {1} from site {2}: {3}", b.BSN, b.DocId, b.SiteId.ToString(), b.ABSInfo.Result.ErrorCode);
				return result;
			}
			if (b.AbsInfoAsBytes == null || b.AbsInfoAsBytes.Length == 0)
			{
				ULS.SendTraceTag(5894921u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AABS Draining Blob write to ABS failed in with empty AbsInfo for blob {0} of doc {1} from site {2}", b.BSN, b.DocId, b.SiteId.ToString());
				return result;
			}
			Guid value = new Guid(b.ABSInfo.AbsId);
			if (!string.IsNullOrEmpty(b.StreamHash) && hasher != null)
			{
				SPCoordinatedStreamBuffer sPCoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateFromDocParams(parentScope, fillerMgr, diagState, session, b.SiteId, b.Length, null, b.DocId, null, null, null, b.BSN, b.Partition, SPCoordinatedStreamBufferFactory.FileReadChunkSize, bStartFilling: true, value, b.AbsInfoAsBytes, b.ABSInfo.AbsLocatorId);
				using Stream stream = sPCoordinatedStreamBuffer.GetStream();
				try
				{
					string text = hasher.SQLBinaryHash(stream);
					if (string.Compare(b.StreamHash, text, StringComparison.OrdinalIgnoreCase) == 0)
					{
						result = true;
					}
					else
					{
						ULS.SendTraceTag(5256780u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ABS Draining Failed to verify   the hash of stream out to abs from Site {0}, DocId {1}, BSN {2}, Partition {3}, Expect Hash {4}. Actual Hash {5} .", b.SiteId.ToString(), b.DocId.ToString(), b.BSN.ToString(CultureInfo.InvariantCulture), b.Partition.ToString(CultureInfo.InvariantCulture), b.StreamHash, text);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5256781u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ABS Draining Throw Exceptions to verify   the hash of stream out to abs from Site {0}, DocId {1}, BSN {2}, Partition {3}, Expect Hash {4}. Exception {5}. ", b.SiteId.ToString(), b.DocId.ToString(), b.BSN.ToString(CultureInfo.InvariantCulture), b.Partition.ToString(CultureInfo.InvariantCulture), b.StreamHash, ex);
				}
			}
		}
		return result;
	}

	private static bool VerifySingleBlobInParallel(SPABSHostBlob b, SqlSession session, SPMonitoredScope parentScope, SPBackgroundFillerManager fillerMgr, SPDiagnosticsState diagState, int draintimeout, Semaphore sema)
	{
		bool result = false;
		using (new SPAsyncThreadDiagnosticsContext(diagState))
		{
			if (!sema.WaitOne(draintimeout * 10))
			{
				ULS.SendTraceTag(5849817u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Could not wait {0} ms to run verify blob", draintimeout);
				return result;
			}
			try
			{
				using SPABSHashChecker hasher = new SPABSHashChecker();
				result = VerifySingleBlob(b, hasher, session, parentScope, fillerMgr, diagState);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5849819u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Error doing single blob verify. {0}", ex);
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
		return result;
	}

	private void VerifyABSBlobsInParallel(List<SPABSHostBlob> absbloblist, SqlSession session, bool SupportsAbSValidationInDrainPut, out long bytesOrphanedThisBatch)
	{
		try
		{
			int num = 0;
			bytesOrphanedThisBatch = 0L;
			SPWebService contentService = SPWebService.ContentService;
			int draintimeout = ((contentService == null) ? 60000 : contentService.DraintoAbsTimeoutms);
			bool value = true;
			if (SPFarm.Local.ServerDebugFlags.Contains(6015))
			{
				value = false;
			}
			SPStoredProceduresContent.tvpABSStreamDataWithValidation newStreamData;
			if (SupportsAbSValidationInDrainPut)
			{
				using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_PutABSStreamsWithValidation(out newStreamData, value))
				{
					Semaphore sema = new Semaphore(10, 10);
					try
					{
						Task<bool>[] array = new Task<bool>[absbloblist.Count];
						for (int i = 0; i < absbloblist.Count; i++)
						{
							SPABSHostBlob localBlob = absbloblist[i];
							SPMonitoredScope scope = SPMonitoredScope.Current;
							SPDiagnosticsState diagState = SPDiagnosticsState.Current;
							array[i] = Task.Factory.StartNew(() => VerifySingleBlobInParallel(localBlob, session, scope, null, diagState, draintimeout, sema), TaskCreationOptions.LongRunning);
						}
						if (!Task.WaitAll(array, draintimeout * 10))
						{
							ULS.SendTraceTag(23131039u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "ABS Draining Blob parallel verify timed out");
						}
						for (int num2 = 0; num2 < absbloblist.Count; num2++)
						{
							if (array[num2].Status == TaskStatus.RanToCompletion && array[num2].Result)
							{
								SPABSHostBlob sPABSHostBlob = absbloblist[num2];
								newStreamData.Add(sPABSHostBlob.SiteId, sPABSHostBlob.DocId, sPABSHostBlob.BSN, sPABSHostBlob.Partition, new Guid(sPABSHostBlob.ABSInfo.AbsId), sPABSHostBlob.AbsInfoAsBytes, sPABSHostBlob.ABSInfo.AbsLocatorId, sPABSHostBlob.Length);
							}
							else
							{
								bytesOrphanedThisBatch += absbloblist[num2].Length;
								num++;
								if (num > absbloblist.Count / 2)
								{
									throw new SPException("ABS Draining Blob write to ABS failed a lot for checksum verification.");
								}
							}
						}
					}
					finally
					{
						if (sema != null)
						{
							((IDisposable)sema).Dispose();
						}
					}
					session.ExecuteNonQuery(sPSqlCommand);
					int num3 = absbloblist.Count - num;
					if (sPSqlCommand.ReturnValue != num3)
					{
						ULS.SendTraceTag(23131040u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We expected {0} blobs to be writen, but we only wrote {1}", num3, sPSqlCommand.ReturnValue);
					}
					return;
				}
			}
			SPStoredProceduresContent.tvpABSStreamDataWithLocator newStreamData2;
			using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_PutABSStreamsWithAbsLocator(out newStreamData2, value);
			Semaphore sema2 = new Semaphore(10, 10);
			try
			{
				Task<bool>[] array2 = new Task<bool>[absbloblist.Count];
				for (int num4 = 0; num4 < absbloblist.Count; num4++)
				{
					SPABSHostBlob localBlob2 = absbloblist[num4];
					SPMonitoredScope scope2 = SPMonitoredScope.Current;
					SPDiagnosticsState diagState2 = SPDiagnosticsState.Current;
					array2[num4] = Task.Factory.StartNew(() => VerifySingleBlobInParallel(localBlob2, session, scope2, null, diagState2, draintimeout, sema2), TaskCreationOptions.LongRunning);
				}
				if (!Task.WaitAll(array2, draintimeout * 10))
				{
					ULS.SendTraceTag(6842183u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "ABS Draining Blob parallel verify timed out");
				}
				for (int num5 = 0; num5 < absbloblist.Count; num5++)
				{
					if (array2[num5].Status == TaskStatus.RanToCompletion && array2[num5].Result)
					{
						SPABSHostBlob sPABSHostBlob2 = absbloblist[num5];
						newStreamData2.Add(sPABSHostBlob2.SiteId, sPABSHostBlob2.DocId, sPABSHostBlob2.BSN, sPABSHostBlob2.Partition, new Guid(sPABSHostBlob2.ABSInfo.AbsId), sPABSHostBlob2.AbsInfoAsBytes, sPABSHostBlob2.ABSInfo.AbsLocatorId);
						continue;
					}
					bytesOrphanedThisBatch += absbloblist[num5].Length;
					num++;
					if (num > absbloblist.Count / 2)
					{
						throw new SPException("ABS Draining Blob write to ABS failed a lot for checksum verification.");
					}
				}
			}
			finally
			{
				if (sema2 != null)
				{
					((IDisposable)sema2).Dispose();
				}
			}
			session.ExecuteNonQuery(sPSqlCommand2);
			if (sPSqlCommand2.ReturnValue != 0)
			{
				throw SPException.FromWin32(sPSqlCommand2.ReturnValue);
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(5849820u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "ABS Draining Failed to put the stream absid from Database {0} with exception: {1}", session.ConnectionString, ex);
			throw;
		}
	}

	private void MigrateRecordsToStorage(SPStreamRecordType recordType, ContentStorage toStorage)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		Guid value = Guid.Empty;
		Guid value2 = Guid.Empty;
		byte value3 = 0;
		long value4 = 0L;
		while (true)
		{
			List<SPCoordinatedStreamBuffer> list = new List<SPCoordinatedStreamBuffer>();
			List<SPDocumentStreamResult> list2 = new List<SPDocumentStreamResult>();
			List<SPRbsCollectionId> list3 = new List<SPRbsCollectionId>();
			SPSqlCommand sPSqlCommand = null;
			try
			{
				switch (toStorage)
				{
				case ContentStorage.Inline:
					sPSqlCommand = SPStoredProceduresContent.proc_GetStreamsForDBPaged(0, 10, value, value2, value3, value4, true, false);
					break;
				case ContentStorage.Rbs:
					sPSqlCommand = SPStoredProceduresContent.proc_GetStreamsForDBForRbsMigrationPaged(ActiveProviderName, 0, 10, value, value2, value3, value4);
					break;
				}
				using SqlDataReader sqlDataReader = m_cdb.SqlSession.ExecuteReader(sPSqlCommand);
				while (sqlDataReader.Read())
				{
					SPDocumentStreamResult stmResult;
					SPCoordinatedStreamBuffer item = SPCoordinatedStreamBufferFactory.CreateFromStreamRowset(m_cdb.SqlSession, sqlDataReader, startFilling: false, out stmResult);
					list.Add(item);
					list2.Add(stmResult);
					if (toStorage == ContentStorage.Rbs)
					{
						list3.Add(new SPRbsCollectionId(sqlDataReader.GetInt32(14)));
					}
					else
					{
						list3.Add(SPRbsCollectionId.Invalid);
					}
					value = stmResult.siteId;
					value2 = stmResult.docId;
					value3 = stmResult.partition;
					value4 = stmResult.bsn;
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				sPSqlCommand?.Dispose();
			}
			if (list.Count == 0)
			{
				break;
			}
			for (int i = 0; i < list.Count; i++)
			{
				SPCoordinatedStreamBuffer sPCoordinatedStreamBuffer = list[i];
				SPRbsCollectionId rbsCollId = list3[i];
				SPDocumentStreamResult stmResult2 = list2[i];
				sPCoordinatedStreamBuffer.WaitForFullFile();
				SPCoordinatedStreamBufferFactory.WriteStream(sPCoordinatedStreamBuffer, m_cdb, stmResult2, toStorage, rbsCollId, overwrite: true);
				sPCoordinatedStreamBuffer.Shutdown();
			}
		}
	}

	private void VerifyInstalled()
	{
		bool flag = true;
		if (!Installed())
		{
			ULS.SendTraceTag(1718446640u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Remote Blob Storage was not installed in the content database.");
			flag = false;
		}
		if (!SqlRemoteBlobsAssembly.Installed)
		{
			ULS.SendTraceTag(1718446641u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Remote Blob Storage assembly was not installed.");
			flag = false;
		}
		if (!flag)
		{
			throw new InvalidOperationException(SPResource.GetString("SqlRBSNotInstalled"));
		}
	}

	private void UpdateAndRefresh()
	{
		SPConfigurationDatabase configurationDatabase = m_cdb.ConfigurationDatabase;
		Guid id = m_cdb.Id;
		m_cdb.Update();
		m_cdb = (SPContentDatabase)configurationDatabase.GetObject(id);
		m_thisRefreshed = m_cdb.RemoteBlobStorageSettings;
	}

	internal void OnAttach()
	{
		bool flag = false;
		string remoteBlobStoreProviderName = m_cdb.RemoteBlobStoreProviderName;
		int remoteBlobStoreCollectionId = m_cdb.RemoteBlobStoreCollectionId;
		bool rbsEnabled = m_cdb.RbsEnabled;
		bool flag2 = false;
		SqlRemoteBlobSession sqlRemoteBlobSession = new SqlRemoteBlobSession(m_cdb.SqlSession);
		flag2 = sqlRemoteBlobSession.CheckRbsInstalled();
		if (flag2 != m_thisRefreshed.m_fInstalled)
		{
			m_thisRefreshed.m_fInstalled = flag2;
			flag = true;
		}
		if (remoteBlobStoreProviderName != ActiveProviderName)
		{
			m_thisRefreshed.m_providerName = remoteBlobStoreProviderName;
			flag = true;
		}
		if (remoteBlobStoreCollectionId != RbsCollectionId.Id)
		{
			m_thisRefreshed.m_rbscolid = remoteBlobStoreCollectionId;
			flag = true;
		}
		if (rbsEnabled != m_thisRefreshed.m_fEnabled)
		{
			m_thisRefreshed.m_fEnabled = rbsEnabled;
			flag = true;
		}
		if (flag)
		{
			UpdateAndRefresh();
		}
	}

	internal static void GetProviderIdsFromMap(Dictionary<int, int> rbsProviderMap, out byte[] sourceRbsProviderIds, out byte[] targetRbsProviderIds)
	{
		sourceRbsProviderIds = new byte[rbsProviderMap.Count * 4];
		targetRbsProviderIds = new byte[rbsProviderMap.Count * 4];
		int num = 0;
		foreach (KeyValuePair<int, int> item in rbsProviderMap)
		{
			byte[] bytes = BitConverter.GetBytes(item.Key);
			byte[] bytes2 = BitConverter.GetBytes(item.Value);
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
}
