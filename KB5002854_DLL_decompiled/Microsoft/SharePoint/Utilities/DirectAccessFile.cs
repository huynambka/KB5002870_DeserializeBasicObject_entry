using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using AbsBlobStore;
using Cobalt;
using Cobalt.Base.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal class DirectAccessFile
{
	public class FileUpdateProperties
	{
		public long FileSize { get; private set; }

		public byte[] XorHash { get; private set; }

		public FileUpdateProperties(long fileSize, byte[] xorHash)
		{
			FileSize = fileSize;
			XorHash = xorHash;
		}
	}

	public class FileState
	{
		public DirectAccessFile DirectAccessFile { get; private set; }

		public BsnVersionToken VersionToken { get; private set; }

		public SPFileLevel Level { get; private set; }

		public byte Partition { get; private set; }

		public int HistVersion { get; private set; }

		public long? SizeFromDb { get; private set; }

		public int? ContentVersion { get; private set; }

		public SPFileInfo FileInfo => new SPFileInfo
		{
			databaseId = DirectAccessFile.ContentDatabaseId,
			siteId = DirectAccessFile.SiteId,
			docId = DirectAccessFile.DocId,
			parentId = DirectAccessFile.ParentId,
			histVersion = 0,
			level = (byte)Level,
			fileExists = 1,
			fileDirty = 0,
			contentVer = (ContentVersion ?? 0),
			nextBSN = (long)DirectAccessFile.NextBsn,
			nextBSNAllocated = (long)DirectAccessFile.NextBsnAllocated,
			streamSchema = (byte)DirectAccessFile.StreamSchema,
			serverRelUrl = DirectAccessFile.LeafName
		};

		internal FileState(DirectAccessFile directAccessFile, SqlDataReader reader)
		{
			DirectAccessFile = directAccessFile;
			Level = (SPFileLevel)(byte)reader["Level"];
			Partition = (byte)reader["Partition"];
			HistVersion = (int)reader["HistVersion"];
			VersionToken = new BsnVersionToken((ulong)(long)reader["BSN"]);
			if (HistVersion == 0)
			{
				SizeFromDb = (long)reader["SizeRead"];
				ContentVersion = (int)reader["ContentVersion"];
			}
		}

		public HostBlobStore GetHostBlobStore(Cobalt.DisposalEscrow disposal)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			SPFileInfo fileInfo = FileInfo;
			return new SPFileStreamHostBlobStore(new SPFileStreamStore(ref fileInfo, PartitionDefinition.Content.SqlId, DirectAccessFile.SqlSession, initedFromNativeCode: false), disposal);
		}

		public override string ToString()
		{
			return $"DocId:{DirectAccessFile.DocId}, Level: {Level}, Partition:{Partition}, HistVersion:{HistVersion}, VersionToken: {VersionToken}";
		}
	}

	private bool? _isAbsContentStoreAvailable;

	private readonly List<FileState> _fileStates = new List<FileState>();

	public SqlSession SqlSession { get; private set; }

	public Guid ContentDatabaseId { get; private set; }

	public Guid SiteId { get; private set; }

	public Guid DocId { get; private set; }

	public Guid ParentId { get; private set; }

	public string LeafName { get; private set; }

	public string FileExtension => Path.GetExtension(LeafName);

	public ulong NextBsn { get; private set; }

	public ulong NextBsnAllocated { get; private set; }

	public SPFileStreamSchema StreamSchema { get; private set; }

	public SPRbsCollectionId RbsCollectionId => new SPRbsCollectionId(0);

	public IList<FileState> FileStates => _fileStates.AsReadOnly();

	public IEnumerable<FileState> ActiveTips => _fileStates.Where((FileState x) => x.Partition == 0 && x.HistVersion == 0 && (int)x.Level >= 1);

	public bool IsAbsContentStoreAvailable
	{
		get
		{
			if (!_isAbsContentStoreAvailable.HasValue)
			{
				try
				{
					AbsHostServices.GetCurrentContentAbsStore();
					_isAbsContentStoreAvailable = true;
				}
				catch (Exception)
				{
					_isAbsContentStoreAvailable = false;
				}
			}
			return _isAbsContentStoreAvailable.Value;
		}
	}

	public bool SiteHasSiteKeyEnabled { get; private set; }

	public static DirectAccessFile Create(Guid siteId, Guid docId, SPUserToken userToken)
	{
		using SPSite sPSite = new SPSite(siteId, userToken);
		return new DirectAccessFile(sPSite.SqlSession, sPSite.ContentDatabase.Id, sPSite.ID, docId, sPSite.IsSiteKeyEnabled);
	}

	public DirectAccessFile(SPFile spFile)
		: this(spFile.Web.Site.SqlSession, spFile.Web.Site.ContentDatabase.Id, spFile.Web.Site.ID, spFile.UniqueId, spFile.Web.Site.IsSiteKeyEnabled)
	{
	}

	public DirectAccessFile(SqlSession sqlSession, Guid contentDatabaseId, Guid siteId, Guid docId, bool siteHasSiteKeyEnabled)
	{
		SqlSession = sqlSession;
		ContentDatabaseId = contentDatabaseId;
		SiteId = siteId;
		DocId = docId;
		SiteHasSiteKeyEnabled = siteHasSiteKeyEnabled;
		SPFileStreamSchema? sPFileStreamSchema = null;
		ulong? num = null;
		ulong? num2 = null;
		using (SqlCommand sqlCommand = new SqlCommand("\r\n                SELECT \r\n                    TVF_AllDocs_Id.LeafName,\r\n                    TVF_AllDocs_Id.Level, \r\n                    TVF_AllDocs_Id.SizeRead, \r\n                    TVF_AllDocs_Id.ParentId, \r\n                    TVF_AllDocs_Id.ContentVersion,\r\n                    TVF_AllDocs_Id.NextBSN,\r\n                    TVF_AllDocs_Id.NextBSNAllocated, \r\n                    TVF_AllDocs_Id.StreamSchema,\r\n                    DocsToStreams.HistVersion,\r\n                    DocsToStreams.Partition,\r\n                    DocsToStreams.BSN\r\n                FROM TVF_AllDocs_Id(@SiteId, @DocId)\r\n                    INNER JOIN DocsToStreams\r\n                        ON\r\n                            TVF_AllDocs_Id.Id = DocsToStreams.DocId AND \r\n                            TVF_AllDocs_Id.SiteId = DocsToStreams.SiteId AND\r\n                            TVF_AllDocs_Id.Level = DocsToStreams.Level AND\r\n                            TVF_AllDocs_Id.HasStream = 1 AND\r\n                            DocsToStreams.HistVersion = 0 AND\r\n                            DocsToStreams.StreamId = 1\r\n            "))
		{
			sqlCommand.Parameters.AddWithValue("@SiteId", SiteId);
			sqlCommand.Parameters.AddWithValue("@DocId", DocId);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				string text = (string)sqlDataReader["LeafName"];
				if (!string.IsNullOrEmpty(LeafName) && !LeafName.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidOperationException("AllDocs rows for file are inconsistent (LeafName)");
				}
				LeafName = text;
				Guid guid = (Guid)sqlDataReader["ParentId"];
				if (ParentId != Guid.Empty && ParentId != guid)
				{
					throw new InvalidOperationException("AllDocs rows for file are inconsistent (ParentId)");
				}
				num = (ulong)(long)sqlDataReader["NextBSN"];
				if (sqlDataReader["NextBSNAllocated"] is long)
				{
					num2 = (ulong)(long)sqlDataReader["NextBSNAllocated"];
				}
				SPFileStreamSchema sPFileStreamSchema2 = (SPFileStreamSchema)(byte)sqlDataReader["StreamSchema"];
				if (sPFileStreamSchema.HasValue && sPFileStreamSchema.Value != sPFileStreamSchema2)
				{
					throw new InvalidOperationException("AllDocs rows for file are inconsistent (StreamSchema)");
				}
				sPFileStreamSchema = sPFileStreamSchema2;
				_fileStates.Add(new FileState(this, sqlDataReader));
			}
		}
		if (num.HasValue)
		{
			NextBsn = num.Value;
		}
		NextBsnAllocated = num2 ?? NextBsn;
		if (sPFileStreamSchema.HasValue)
		{
			StreamSchema = sPFileStreamSchema.Value;
		}
	}

	public IList<StoreDoctor.RawHostBlob> GetAllAvailableBlobs(bool allowDeferredDeletionData, out int countOfBlobsFromDb, out int countOfBlobsFromAzure)
	{
		List<StoreDoctor.RawHostBlob> list = new List<StoreDoctor.RawHostBlob>();
		IList<StoreDoctor.RawHostBlob> allFileBlobsFromDocsToStreams = GetAllFileBlobsFromDocsToStreams();
		IList<StoreDoctor.RawHostBlob> list2 = (allowDeferredDeletionData ? GetAllFileBlobsFromDeferredDeletion() : new StoreDoctor.RawHostBlob[0]);
		list.AddRange(allFileBlobsFromDocsToStreams);
		list.AddRange(list2);
		countOfBlobsFromDb = allFileBlobsFromDocsToStreams.Count;
		countOfBlobsFromAzure = list2.Count;
		return list;
	}

	public IList<StoreDoctor.RawHostBlob> GetAllFileBlobsFromDocsToStreams()
	{
		SPWebService contentService = SPWebService.ContentService;
		int num = ((contentService == null) ? 64320 : contentService.FileReadChunkSize);
		try
		{
			List<StoreDoctor.RawHostBlob> list = new List<StoreDoctor.RawHostBlob>();
			using SqlCommand sqlCommand = new SqlCommand("\r\n                    SELECT \r\n                        ExpirationUTC,\r\n                        DocId,\r\n                        SiteId,\r\n                        Partition,\r\n                        BSN,\r\n                        NULL,\r\n                        Type,\r\n                        Size,\r\n                        CASE\r\n                            WHEN Size > @ChunkSize AND Content IS NOT NULL THEN SUBSTRING(Content, 1, @ChunkSize)\r\n                            ELSE Content\r\n                        END,\r\n                        dbo.fn_RbsReference(RbsId),\r\n                        ABSId,\r\n                        ABSInfo\r\n                    FROM TVF_DocStreams_SiteIdDocId(@SiteId, @DocId)\r\n                ");
			sqlCommand.Parameters.AddWithValue("@SiteId", SiteId);
			sqlCommand.Parameters.AddWithValue("@DocId", DocId);
			sqlCommand.Parameters.AddWithValue("@ChunkSize", num);
			List<SPCoordinatedStreamBuffer> list2 = new List<SPCoordinatedStreamBuffer>();
			using (SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand, CommandBehavior.SequentialAccess))
			{
				while (sqlDataReader.Read())
				{
					SPDocumentStreamResult stmResult;
					SPCoordinatedStreamBuffer sPCoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateFromStreamRowset(SqlSession, sqlDataReader, startFilling: true, out stmResult);
					list2.Add(sPCoordinatedStreamBuffer);
					StoreDoctor.RawHostBlob item = new StoreDoctor.RawHostBlob(new DisposableAtomFromStream(sPCoordinatedStreamBuffer.GetStream()), (ulong)stmResult.bsn);
					list.Add(item);
				}
			}
			try
			{
				using (new SPMonitoredScope("GetAllAvailableBlobs (wait for stream to fill)", TraceSeverity.Medium, new SPRequestUsageCounter(0), new SPSqlQueryCounter(0), new SPMemoryCounter(SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile), new SPCPUCycleCounter(), new SPExecutionTimeCounter(500u)))
				{
					foreach (SPCoordinatedStreamBuffer item2 in list2)
					{
						item2.WaitForFullFile();
					}
				}
			}
			catch (Exception innerException)
			{
				throw new Cobalt.ErrorException(new Cobalt.Error(ErrorValue.StoreBusyRetryLater, "GetAllAvailableBlobs"), innerException);
			}
			return list;
		}
		catch (SqlException se)
		{
			throw SPFileStreamStore.GetSPExceptionFromSqlException(SqlSession, se);
		}
	}

	public IList<StoreDoctor.RawHostBlob> GetAllFileBlobsFromDeferredDeletion()
	{
		if (!IsAbsContentStoreAvailable)
		{
			return new StoreDoctor.RawHostBlob[0];
		}
		List<AbsBlobInfo> list = new List<AbsBlobInfo>();
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("SELECT TOP (10000) DS.SiteId, DS.ABSId, DS.ABSInfo FROM TVF_DeletedABSBlob_Site(@SiteId) AS DS WHERE ds.DocId = @DocId");
			sqlCommand.Parameters.AddWithValue("@SiteId", SiteId);
			sqlCommand.Parameters.AddWithValue("@DocId", DocId);
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				Guid guid = (Guid)sqlDataReader["ABSId"];
				byte[] buffer = (byte[])sqlDataReader["ABSInfo"];
				list.Add(AbsBlobInfo.ForGet(guid.ToString(), new MemoryStream(buffer), new MemoryStream()));
			}
		}
		catch (SqlException se)
		{
			throw SPFileStreamStore.GetSPExceptionFromSqlException(SqlSession, se);
		}
		BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
		if (currentContentAbsStore == null)
		{
			return new StoreDoctor.RawHostBlob[0];
		}
		RequestInfo requestInfo = new RequestInfo(AbsHostServices.Instance.GetRequestConditions(), Guid.NewGuid());
		currentContentAbsStore.GetBlobs(SiteId.ToString(), list, requestInfo);
		return (from blobInfo in list
			where blobInfo.Result.ErrorCode == ErrorCodes.Nil
			select new StoreDoctor.RawHostBlob(Atom.CreateFromStream(blobInfo.Data), null)).ToList();
	}

	public FileState GetTip(SPFileLevel level)
	{
		return _fileStates.FirstOrDefault((FileState x) => x.Partition == 0 && x.HistVersion == 0 && x.Level == level);
	}

	public void UpdateFileBlobs(int? userId, SPFileStreamSchema fileStreamSchema, SPFileLevel level, int histVersion, byte partition, int contentVersion, ulong bsnStart, ulong bsnFinish, FileUpdateProperties updatedProperties, IList<HostBlobStore.Blob> putBlobs, bool deleteAllExistingState, IEnumerable<ulong> deletes)
	{
		HashSet<ulong> hashSet = new HashSet<ulong>(deletes);
		List<SPHostBlob> list = new List<SPHostBlob>();
		foreach (HostBlobStore.Blob putBlob in putBlobs)
		{
			SPHostBlob sPHostBlob = new SPHostBlob((long)putBlob.Bsn, (long)putBlob.HostBlobId, putBlob.Data, IntegrationUtils.ConvertBlobTagToSPFileStreamType(putBlob.Tag, fileStreamSchema.GetHostBlobStoreSchema()), PartitionDefinition.Get(partition).Expiration);
			if ((ulong)sPHostBlob.Id <= bsnStart && !hashSet.Contains((ulong)sPHostBlob.Id))
			{
				hashSet.Add((ulong)sPHostBlob.Id);
			}
			list.Add(sPHostBlob);
		}
		List<long> list2 = list.Select((SPHostBlob x) => x.BSN).ToList();
		List<long> list3 = list.Select((SPHostBlob x) => x.Id).ToList();
		try
		{
			if (bsnFinish < bsnStart)
			{
				throw new ArgumentException("bsnFinish must be >= bsnStart");
			}
			if (list2.Count != list3.Count)
			{
				throw SPUtility.GetStandardArgumentException("bsnsToAddToFile");
			}
			bool flag = false;
			if (IsAbsContentStoreAvailable)
			{
				flag = SPFileStreamStore.IsDirectWriteToAzureEnabled(SPFarm.Local, ContentDatabaseId, updatedProperties.FileSize, partition, Path.GetExtension(LeafName), out var disabledMessage);
				if (!flag)
				{
					ULS.SendTraceTag(18675554u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Abs direct write disabled: {0}", disabledMessage);
				}
			}
			long value = long.MaxValue;
			bool flag2 = true;
			bool flag3 = false;
			if (SPFarm.Local != null)
			{
				SPContentDatabase sPContentDatabase = SPFarm.Local.GetObject(ContentDatabaseId) as SPContentDatabase;
				if (sPContentDatabase != null)
				{
					flag2 = !sPContentDatabase.SupportsABSForDocStreams;
					value = (long)sPContentDatabase.WebApplication.GetMaxFileSizeForExtensionInBytes(Path.GetExtension(LeafName));
					flag3 = sPContentDatabase.EnableNonContentDirectWriteToAbs;
				}
			}
			try
			{
				Dictionary<long, AbsBlobInfo> dictionary = null;
				if (flag && list.Count > 0 && flag3)
				{
					dictionary = new Dictionary<long, AbsBlobInfo>();
					foreach (SPHostBlob item in list)
					{
						dictionary.Add(item.Id, AbsBlobInfo.ForWrite(new StreamFromBytes(item.Data)));
					}
					SPFileStreamStore.WriteToAzure(SiteId, dictionary.Values.ToList(), SiteHasSiteKeyEnabled);
				}
				SPStoredProceduresContent.tvpBSNMetadata2 newBSNData;
				SPStoredProceduresContent.tvpStreamData2 newStreamData;
				SPStoredProceduresContent.tvpBSNMetadata addStreamList;
				SPStoredProceduresContent.tvpBSNMetadata delStreamList;
				using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_PutStreamsEx(SiteId, ParentId, DocId, histVersion, (byte)level, null, partition, (long)bsnStart, (long)(bsnFinish - bsnStart), userId, out newBSNData, out newStreamData, out addStreamList, out delStreamList, deleteAllExistingState, value))
				{
					foreach (SPHostBlob item2 in list)
					{
						newBSNData.Add(DocId, partition, item2.BSN, item2.Id, (byte)item2.Type, (int)item2.Data.Length, item2.ExpirationUTC);
						if (dictionary != null && dictionary.ContainsKey(item2.Id) && dictionary[item2.Id].Result.ErrorCode == ErrorCodes.Nil)
						{
							AbsBlobInfo absBlobInfo = dictionary[item2.Id];
							UpdateStreamTvp((long?)item2.BSN, (byte[])null, (int?)0, (long?)item2.Data.Length, (byte[])null, (Guid?)new Guid(absBlobInfo.AbsId), absBlobInfo.AbsInfoBytes, (object)newStreamData);
							continue;
						}
						SPCoordinatedStreamBufferFactory.WriteRemote(RbsCollectionId, ContentDatabaseId, new StreamFromBytes(item2.Data), ContentStorage.AutoDetect, out var bRemote, out var binaryId);
						if (bRemote)
						{
							UpdateStreamTvp((long?)item2.BSN, (byte[])null, (int?)0, (long?)item2.Data.Length, binaryId, (Guid?)null, (byte[])null, (object)newStreamData);
							continue;
						}
						Bytes data = item2.Data;
						int num = 0;
						int num2 = (int)data.Length;
						int num4;
						do
						{
							int num3 = Math.Min(num2, 64320);
							byte[] array = new byte[num3];
							num4 = data.ReadIfPossible(num, array, 0, array.Length);
							if (array.Length != num4)
							{
								ULS.SendTraceTag(18675584u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Stream read to the end unexpectedly. Stream length:[{0}]; totalOffset:[{1}]; expectedResultBufferSize:[{2}]", item2.Data.Length, num, num3);
								throw new EndOfStreamException();
							}
							UpdateStreamTvp((long?)item2.BSN, array, (int?)num, (long?)num4, (byte[])null, (Guid?)null, (byte[])null, (object)newStreamData);
							num += num4;
							num2 -= num4;
						}
						while (num4 > 0 && num2 > 0);
					}
					foreach (ulong item3 in hashSet.Distinct())
					{
						delStreamList.Add(Guid.Empty, 0, 0L, (long)item3, 0, 0);
					}
					for (int num5 = 0; num5 < list2.Count; num5++)
					{
						addStreamList.Add(Guid.Empty, 0, list2[num5], list3[num5], 0, 0);
					}
					bool bindRequestGuid = SqlSession.BindRequestGuid;
					try
					{
						SqlSession.BindRequestGuid = !flag2;
						SqlSession.ExecuteNonQuery(sPSqlCommand);
					}
					finally
					{
						SqlSession.BindRequestGuid = bindRequestGuid;
					}
					if (sPSqlCommand.ReturnValue != 0)
					{
						throw SPException.FromWin32(sPSqlCommand.ReturnValue);
					}
				}
				using SqlCommand sqlCommand = new SqlCommand("\r\n                        UPDATE\r\n                            TVF_AllDocs_Id_Level(@SiteId, @DocId, @Level)\r\n                        SET \r\n                            SizeWrite = @length,\r\n                            StreamHash = @hash\r\n                    ");
				sqlCommand.Parameters.AddWithValue("@length", updatedProperties.FileSize);
				sqlCommand.Parameters.AddWithValue("@hash", updatedProperties.XorHash);
				sqlCommand.Parameters.AddWithValue("@DocId", DocId);
				sqlCommand.Parameters.AddWithValue("@SiteId", SiteId);
				sqlCommand.Parameters.AddWithValue("@Level", (byte)level);
				SqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException se)
			{
				if (SqlSession.ShouldRetryForException(SqlSession != null && SqlSession.IsSqlAzure, se))
				{
					throw new Cobalt.ErrorException(ErrorValue.StoreBusyRetryLater);
				}
				throw SPFileStreamStore.GetSPExceptionFromSqlException(SqlSession, se);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18675585u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", ex.ToString());
			ULS.PerfmonIncrement(PCID.PutBlobsFail, 1L);
			throw;
		}
		ULS.PerfmonIncrement(PCID.PutBlobsSuccess, 1L);
		NextBsn = bsnFinish;
		NextBsnAllocated = bsnFinish;
	}

	private static void UpdateStreamTvp<T>(long? bsn, byte[] data, int? offset, long? length, byte[] rbsId, Guid? absId, byte[] absInfo, T streamData)
	{
		if (!(streamData is SPStoredProceduresContent.tvpStreamData) && !(streamData is SPStoredProceduresContent.tvpStreamData2))
		{
			throw new InvalidOperationException($"streamData is of wrong type: {streamData.GetType()}");
		}
		if ((absId.HasValue && absInfo == null) || (!absId.HasValue && absInfo != null))
		{
			throw new ArgumentException($"Exactly one of absId / absInfo is null. absId: {!absId.HasValue} absInfo: {absInfo == null}");
		}
		if (data == null && !absId.HasValue && rbsId == null)
		{
			throw new ArgumentException("All content / absId / rbsId are null.");
		}
		if (streamData is SPStoredProceduresContent.tvpStreamData2)
		{
			(streamData as SPStoredProceduresContent.tvpStreamData2).Add(bsn, data, offset, length, rbsId, absId, absInfo);
		}
		else
		{
			(streamData as SPStoredProceduresContent.tvpStreamData).Add(bsn, data, offset, length, rbsId);
		}
	}
}
