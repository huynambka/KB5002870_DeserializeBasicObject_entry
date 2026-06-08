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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010FC RID: 4348
	internal class DirectAccessFile
	{
		// Token: 0x0600AF0B RID: 44811 RVA: 0x004679CC File Offset: 0x00465BCC
		public static DirectAccessFile Create(Guid siteId, Guid docId, SPUserToken userToken)
		{
			DirectAccessFile directAccessFile;
			using (SPSite spsite = new SPSite(siteId, userToken))
			{
				directAccessFile = new DirectAccessFile(spsite.SqlSession, spsite.ContentDatabase.Id, spsite.ID, docId, spsite.IsSiteKeyEnabled);
			}
			return directAccessFile;
		}

		// Token: 0x0600AF0C RID: 44812 RVA: 0x00467A24 File Offset: 0x00465C24
		public DirectAccessFile(SPFile spFile)
			: this(spFile.Web.Site.SqlSession, spFile.Web.Site.ContentDatabase.Id, spFile.Web.Site.ID, spFile.UniqueId, spFile.Web.Site.IsSiteKeyEnabled)
		{
		}

		// Token: 0x0600AF0D RID: 44813 RVA: 0x00467A84 File Offset: 0x00465C84
		public DirectAccessFile(SqlSession sqlSession, Guid contentDatabaseId, Guid siteId, Guid docId, bool siteHasSiteKeyEnabled)
		{
			this.SqlSession = sqlSession;
			this.ContentDatabaseId = contentDatabaseId;
			this.SiteId = siteId;
			this.DocId = docId;
			this.SiteHasSiteKeyEnabled = siteHasSiteKeyEnabled;
			SPFileStreamSchema? spfileStreamSchema = null;
			ulong? num = null;
			ulong? num2 = null;
			using (SqlCommand sqlCommand = new SqlCommand("\r\n                SELECT \r\n                    TVF_AllDocs_Id.LeafName,\r\n                    TVF_AllDocs_Id.Level, \r\n                    TVF_AllDocs_Id.SizeRead, \r\n                    TVF_AllDocs_Id.ParentId, \r\n                    TVF_AllDocs_Id.ContentVersion,\r\n                    TVF_AllDocs_Id.NextBSN,\r\n                    TVF_AllDocs_Id.NextBSNAllocated, \r\n                    TVF_AllDocs_Id.StreamSchema,\r\n                    DocsToStreams.HistVersion,\r\n                    DocsToStreams.Partition,\r\n                    DocsToStreams.BSN\r\n                FROM TVF_AllDocs_Id(@SiteId, @DocId)\r\n                    INNER JOIN DocsToStreams\r\n                        ON\r\n                            TVF_AllDocs_Id.Id = DocsToStreams.DocId AND \r\n                            TVF_AllDocs_Id.SiteId = DocsToStreams.SiteId AND\r\n                            TVF_AllDocs_Id.Level = DocsToStreams.Level AND\r\n                            TVF_AllDocs_Id.HasStream = 1 AND\r\n                            DocsToStreams.HistVersion = 0 AND\r\n                            DocsToStreams.StreamId = 1\r\n            "))
			{
				sqlCommand.Parameters.AddWithValue("@SiteId", this.SiteId);
				sqlCommand.Parameters.AddWithValue("@DocId", this.DocId);
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						string text = (string)sqlDataReader["LeafName"];
						if (!string.IsNullOrEmpty(this.LeafName) && !this.LeafName.Equals(text, StringComparison.OrdinalIgnoreCase))
						{
							throw new InvalidOperationException("AllDocs rows for file are inconsistent (LeafName)");
						}
						this.LeafName = text;
						Guid guid = (Guid)sqlDataReader["ParentId"];
						if (this.ParentId != Guid.Empty && this.ParentId != guid)
						{
							throw new InvalidOperationException("AllDocs rows for file are inconsistent (ParentId)");
						}
						num = new ulong?((ulong)((long)sqlDataReader["NextBSN"]));
						if (sqlDataReader["NextBSNAllocated"] is long)
						{
							num2 = new ulong?((ulong)((long)sqlDataReader["NextBSNAllocated"]));
						}
						SPFileStreamSchema spfileStreamSchema2 = (SPFileStreamSchema)((byte)sqlDataReader["StreamSchema"]);
						if (spfileStreamSchema != null && spfileStreamSchema.Value != spfileStreamSchema2)
						{
							throw new InvalidOperationException("AllDocs rows for file are inconsistent (StreamSchema)");
						}
						spfileStreamSchema = new SPFileStreamSchema?(spfileStreamSchema2);
						this._fileStates.Add(new DirectAccessFile.FileState(this, sqlDataReader));
					}
				}
			}
			if (num != null)
			{
				this.NextBsn = num.Value;
			}
			this.NextBsnAllocated = num2 ?? this.NextBsn;
			if (spfileStreamSchema != null)
			{
				this.StreamSchema = spfileStreamSchema.Value;
			}
		}

		// Token: 0x0600AF0E RID: 44814 RVA: 0x00467CE8 File Offset: 0x00465EE8
		public IList<StoreDoctor.RawHostBlob> GetAllAvailableBlobs(bool allowDeferredDeletionData, out int countOfBlobsFromDb, out int countOfBlobsFromAzure)
		{
			List<StoreDoctor.RawHostBlob> list = new List<StoreDoctor.RawHostBlob>();
			IList<StoreDoctor.RawHostBlob> allFileBlobsFromDocsToStreams = this.GetAllFileBlobsFromDocsToStreams();
			IList<StoreDoctor.RawHostBlob> list2 = (allowDeferredDeletionData ? this.GetAllFileBlobsFromDeferredDeletion() : new StoreDoctor.RawHostBlob[0]);
			list.AddRange(allFileBlobsFromDocsToStreams);
			list.AddRange(list2);
			countOfBlobsFromDb = allFileBlobsFromDocsToStreams.Count;
			countOfBlobsFromAzure = list2.Count;
			return list;
		}

		// Token: 0x0600AF0F RID: 44815 RVA: 0x00467D34 File Offset: 0x00465F34
		public IList<StoreDoctor.RawHostBlob> GetAllFileBlobsFromDocsToStreams()
		{
			SPWebService contentService = SPWebService.ContentService;
			int num = ((contentService == null) ? 64320 : contentService.FileReadChunkSize);
			IList<StoreDoctor.RawHostBlob> list3;
			try
			{
				List<StoreDoctor.RawHostBlob> list = new List<StoreDoctor.RawHostBlob>();
				using (SqlCommand sqlCommand = new SqlCommand("\r\n                    SELECT \r\n                        ExpirationUTC,\r\n                        DocId,\r\n                        SiteId,\r\n                        Partition,\r\n                        BSN,\r\n                        NULL,\r\n                        Type,\r\n                        Size,\r\n                        CASE\r\n                            WHEN Size > @ChunkSize AND Content IS NOT NULL THEN SUBSTRING(Content, 1, @ChunkSize)\r\n                            ELSE Content\r\n                        END,\r\n                        dbo.fn_RbsReference(RbsId),\r\n                        ABSId,\r\n                        ABSInfo\r\n                    FROM TVF_DocStreams_SiteIdDocId(@SiteId, @DocId)\r\n                "))
				{
					sqlCommand.Parameters.AddWithValue("@SiteId", this.SiteId);
					sqlCommand.Parameters.AddWithValue("@DocId", this.DocId);
					sqlCommand.Parameters.AddWithValue("@ChunkSize", num);
					List<SPCoordinatedStreamBuffer> list2 = new List<SPCoordinatedStreamBuffer>();
					using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.SequentialAccess))
					{
						while (sqlDataReader.Read())
						{
							SPDocumentStreamResult spdocumentStreamResult;
							SPCoordinatedStreamBuffer spcoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateFromStreamRowset(this.SqlSession, sqlDataReader, true, out spdocumentStreamResult);
							list2.Add(spcoordinatedStreamBuffer);
							StoreDoctor.RawHostBlob rawHostBlob = new StoreDoctor.RawHostBlob(new DisposableAtomFromStream(spcoordinatedStreamBuffer.GetStream()), new ulong?((ulong)spdocumentStreamResult.bsn));
							list.Add(rawHostBlob);
						}
					}
					try
					{
						using (new SPMonitoredScope("GetAllAvailableBlobs (wait for stream to fill)", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
						{
							new SPRequestUsageCounter(0),
							new SPSqlQueryCounter(0),
							new SPMemoryCounter((long)SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile),
							new SPCPUCycleCounter(),
							new SPExecutionTimeCounter(500U)
						}))
						{
							foreach (SPCoordinatedStreamBuffer spcoordinatedStreamBuffer2 in list2)
							{
								spcoordinatedStreamBuffer2.WaitForFullFile();
							}
						}
					}
					catch (Exception ex)
					{
						throw new global::Cobalt.ErrorException(new global::Cobalt.Error(ErrorValue.StoreBusyRetryLater, "GetAllAvailableBlobs", 0U), ex, 0U);
					}
					list3 = list;
				}
			}
			catch (SqlException ex2)
			{
				throw SPFileStreamStore.GetSPExceptionFromSqlException(this.SqlSession, ex2);
			}
			return list3;
		}

		// Token: 0x0600AF10 RID: 44816 RVA: 0x00467FCC File Offset: 0x004661CC
		public IList<StoreDoctor.RawHostBlob> GetAllFileBlobsFromDeferredDeletion()
		{
			if (!this.IsAbsContentStoreAvailable)
			{
				return new StoreDoctor.RawHostBlob[0];
			}
			List<AbsBlobInfo> list = new List<AbsBlobInfo>();
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand("SELECT TOP (10000) DS.SiteId, DS.ABSId, DS.ABSInfo FROM TVF_DeletedABSBlob_Site(@SiteId) AS DS WHERE ds.DocId = @DocId"))
				{
					sqlCommand.Parameters.AddWithValue("@SiteId", this.SiteId);
					sqlCommand.Parameters.AddWithValue("@DocId", this.DocId);
					using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							Guid guid = (Guid)sqlDataReader["ABSId"];
							byte[] array = (byte[])sqlDataReader["ABSInfo"];
							list.Add(AbsBlobInfo.ForGet(guid.ToString(), new MemoryStream(array), new MemoryStream()));
						}
					}
				}
			}
			catch (SqlException ex)
			{
				throw SPFileStreamStore.GetSPExceptionFromSqlException(this.SqlSession, ex);
			}
			BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
			if (currentContentAbsStore == null)
			{
				return new StoreDoctor.RawHostBlob[0];
			}
			RequestInfo requestInfo = new RequestInfo(AbsHostServices.Instance.GetRequestConditions(), Guid.NewGuid());
			currentContentAbsStore.GetBlobs(this.SiteId.ToString(), list, requestInfo);
			return (from x in list
				where x.Result.ErrorCode == ErrorCodes.Nil
				select x into blobInfo
				select new StoreDoctor.RawHostBlob(Atom.CreateFromStream(blobInfo.Data), null)).ToList<StoreDoctor.RawHostBlob>();
		}

		// Token: 0x170034D4 RID: 13524
		// (get) Token: 0x0600AF11 RID: 44817 RVA: 0x00468174 File Offset: 0x00466374
		// (set) Token: 0x0600AF12 RID: 44818 RVA: 0x0046817C File Offset: 0x0046637C
		public SqlSession SqlSession { get; private set; }

		// Token: 0x170034D5 RID: 13525
		// (get) Token: 0x0600AF13 RID: 44819 RVA: 0x00468185 File Offset: 0x00466385
		// (set) Token: 0x0600AF14 RID: 44820 RVA: 0x0046818D File Offset: 0x0046638D
		public Guid ContentDatabaseId { get; private set; }

		// Token: 0x170034D6 RID: 13526
		// (get) Token: 0x0600AF15 RID: 44821 RVA: 0x00468196 File Offset: 0x00466396
		// (set) Token: 0x0600AF16 RID: 44822 RVA: 0x0046819E File Offset: 0x0046639E
		public Guid SiteId { get; private set; }

		// Token: 0x170034D7 RID: 13527
		// (get) Token: 0x0600AF17 RID: 44823 RVA: 0x004681A7 File Offset: 0x004663A7
		// (set) Token: 0x0600AF18 RID: 44824 RVA: 0x004681AF File Offset: 0x004663AF
		public Guid DocId { get; private set; }

		// Token: 0x170034D8 RID: 13528
		// (get) Token: 0x0600AF19 RID: 44825 RVA: 0x004681B8 File Offset: 0x004663B8
		// (set) Token: 0x0600AF1A RID: 44826 RVA: 0x004681C0 File Offset: 0x004663C0
		public Guid ParentId { get; private set; }

		// Token: 0x170034D9 RID: 13529
		// (get) Token: 0x0600AF1B RID: 44827 RVA: 0x004681C9 File Offset: 0x004663C9
		// (set) Token: 0x0600AF1C RID: 44828 RVA: 0x004681D1 File Offset: 0x004663D1
		public string LeafName { get; private set; }

		// Token: 0x170034DA RID: 13530
		// (get) Token: 0x0600AF1D RID: 44829 RVA: 0x004681DA File Offset: 0x004663DA
		public string FileExtension
		{
			get
			{
				return Path.GetExtension(this.LeafName);
			}
		}

		// Token: 0x170034DB RID: 13531
		// (get) Token: 0x0600AF1E RID: 44830 RVA: 0x004681E7 File Offset: 0x004663E7
		// (set) Token: 0x0600AF1F RID: 44831 RVA: 0x004681EF File Offset: 0x004663EF
		public ulong NextBsn { get; private set; }

		// Token: 0x170034DC RID: 13532
		// (get) Token: 0x0600AF20 RID: 44832 RVA: 0x004681F8 File Offset: 0x004663F8
		// (set) Token: 0x0600AF21 RID: 44833 RVA: 0x00468200 File Offset: 0x00466400
		public ulong NextBsnAllocated { get; private set; }

		// Token: 0x170034DD RID: 13533
		// (get) Token: 0x0600AF22 RID: 44834 RVA: 0x00468209 File Offset: 0x00466409
		// (set) Token: 0x0600AF23 RID: 44835 RVA: 0x00468211 File Offset: 0x00466411
		public SPFileStreamSchema StreamSchema { get; private set; }

		// Token: 0x170034DE RID: 13534
		// (get) Token: 0x0600AF24 RID: 44836 RVA: 0x0046821A File Offset: 0x0046641A
		public SPRbsCollectionId RbsCollectionId
		{
			get
			{
				return new SPRbsCollectionId(0);
			}
		}

		// Token: 0x170034DF RID: 13535
		// (get) Token: 0x0600AF25 RID: 44837 RVA: 0x00468222 File Offset: 0x00466422
		public IList<DirectAccessFile.FileState> FileStates
		{
			get
			{
				return this._fileStates.AsReadOnly();
			}
		}

		// Token: 0x0600AF26 RID: 44838 RVA: 0x0046825C File Offset: 0x0046645C
		public DirectAccessFile.FileState GetTip(SPFileLevel level)
		{
			return this._fileStates.FirstOrDefault<DirectAccessFile.FileState>((DirectAccessFile.FileState x) => x.Partition == 0 && x.HistVersion == 0 && x.Level == level);
		}

		// Token: 0x170034E0 RID: 13536
		// (get) Token: 0x0600AF27 RID: 44839 RVA: 0x004682AD File Offset: 0x004664AD
		public IEnumerable<DirectAccessFile.FileState> ActiveTips
		{
			get
			{
				return this._fileStates.Where<DirectAccessFile.FileState>((DirectAccessFile.FileState x) => x.Partition == 0 && x.HistVersion == 0 && x.Level >= SPFileLevel.Published);
			}
		}

		// Token: 0x170034E1 RID: 13537
		// (get) Token: 0x0600AF28 RID: 44840 RVA: 0x004682D8 File Offset: 0x004664D8
		public bool IsAbsContentStoreAvailable
		{
			get
			{
				if (this._isAbsContentStoreAvailable == null)
				{
					try
					{
						AbsHostServices.GetCurrentContentAbsStore();
						this._isAbsContentStoreAvailable = new bool?(true);
					}
					catch (Exception)
					{
						this._isAbsContentStoreAvailable = new bool?(false);
					}
				}
				return this._isAbsContentStoreAvailable.Value;
			}
		}

		// Token: 0x170034E2 RID: 13538
		// (get) Token: 0x0600AF29 RID: 44841 RVA: 0x00468330 File Offset: 0x00466530
		// (set) Token: 0x0600AF2A RID: 44842 RVA: 0x00468338 File Offset: 0x00466538
		public bool SiteHasSiteKeyEnabled { get; private set; }

		// Token: 0x0600AF2B RID: 44843 RVA: 0x00468354 File Offset: 0x00466554
		public void UpdateFileBlobs(int? userId, SPFileStreamSchema fileStreamSchema, SPFileLevel level, int histVersion, byte partition, int contentVersion, ulong bsnStart, ulong bsnFinish, DirectAccessFile.FileUpdateProperties updatedProperties, IList<HostBlobStore.Blob> putBlobs, bool deleteAllExistingState, IEnumerable<ulong> deletes)
		{
			HashSet<ulong> hashSet = new HashSet<ulong>(deletes);
			List<SPHostBlob> list = new List<SPHostBlob>();
			foreach (HostBlobStore.Blob blob in putBlobs)
			{
				SPHostBlob sphostBlob = new SPHostBlob((long)blob.Bsn, (long)blob.HostBlobId, blob.Data, IntegrationUtils.ConvertBlobTagToSPFileStreamType(blob.Tag, fileStreamSchema.GetHostBlobStoreSchema()), PartitionDefinition.Get(partition).Expiration);
				if (sphostBlob.Id <= (long)bsnStart && !hashSet.Contains((ulong)sphostBlob.Id))
				{
					hashSet.Add((ulong)sphostBlob.Id);
				}
				list.Add(sphostBlob);
			}
			List<long> list2 = list.Select<SPHostBlob, long>((SPHostBlob x) => x.BSN).ToList<long>();
			List<long> list3 = list.Select<SPHostBlob, long>((SPHostBlob x) => x.Id).ToList<long>();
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
				if (this.IsAbsContentStoreAvailable)
				{
					string text;
					flag = SPFileStreamStore.IsDirectWriteToAzureEnabled(SPFarm.Local, this.ContentDatabaseId, new long?(updatedProperties.FileSize), partition, Path.GetExtension(this.LeafName), out text);
					if (!flag)
					{
						ULS.SendTraceTag(18675554U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Abs direct write disabled: {0}", new object[] { text });
					}
				}
				long num = long.MaxValue;
				bool flag2 = true;
				bool flag3 = false;
				if (SPFarm.Local != null)
				{
					SPContentDatabase spcontentDatabase = SPFarm.Local.GetObject(this.ContentDatabaseId) as SPContentDatabase;
					if (spcontentDatabase != null)
					{
						flag2 = !spcontentDatabase.SupportsABSForDocStreams;
						num = (long)spcontentDatabase.WebApplication.GetMaxFileSizeForExtensionInBytes(Path.GetExtension(this.LeafName));
						flag3 = spcontentDatabase.EnableNonContentDirectWriteToAbs;
					}
				}
				try
				{
					Dictionary<long, AbsBlobInfo> dictionary = null;
					if (flag && list.Count > 0 && flag3)
					{
						dictionary = new Dictionary<long, AbsBlobInfo>();
						foreach (SPHostBlob sphostBlob2 in list)
						{
							dictionary.Add(sphostBlob2.Id, AbsBlobInfo.ForWrite(new StreamFromBytes(sphostBlob2.Data, default(PositiveInt), false)));
						}
						SPFileStreamStore.WriteToAzure(this.SiteId, dictionary.Values.ToList<AbsBlobInfo>(), this.SiteHasSiteKeyEnabled);
					}
					SPStoredProceduresContent.tvpBSNMetadata2 tvpBSNMetadata;
					SPStoredProceduresContent.tvpStreamData2 tvpStreamData;
					SPStoredProceduresContent.tvpBSNMetadata tvpBSNMetadata2;
					SPStoredProceduresContent.tvpBSNMetadata tvpBSNMetadata3;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_PutStreamsEx(new Guid?(this.SiteId), new Guid?(this.ParentId), new Guid?(this.DocId), new int?(histVersion), new byte?((byte)level), null, new byte?(partition), new long?((long)bsnStart), new long?((long)(bsnFinish - bsnStart)), userId, out tvpBSNMetadata, out tvpStreamData, out tvpBSNMetadata2, out tvpBSNMetadata3, new bool?(deleteAllExistingState), new long?(num)))
					{
						using (List<SPHostBlob>.Enumerator enumerator3 = list.GetEnumerator())
						{
							IL_052F:
							while (enumerator3.MoveNext())
							{
								SPHostBlob sphostBlob3 = enumerator3.Current;
								tvpBSNMetadata.Add(new Guid?(this.DocId), new byte?(partition), new long?(sphostBlob3.BSN), new long?(sphostBlob3.Id), new byte?((byte)sphostBlob3.Type), new int?((int)sphostBlob3.Data.Length), sphostBlob3.ExpirationUTC);
								if (dictionary != null && dictionary.ContainsKey(sphostBlob3.Id) && dictionary[sphostBlob3.Id].Result.ErrorCode == ErrorCodes.Nil)
								{
									AbsBlobInfo absBlobInfo = dictionary[sphostBlob3.Id];
									DirectAccessFile.UpdateStreamTvp<object>(new long?(sphostBlob3.BSN), null, new int?(0), new long?(sphostBlob3.Data.Length), null, new Guid?(new Guid(absBlobInfo.AbsId)), absBlobInfo.AbsInfoBytes, tvpStreamData);
								}
								else
								{
									bool flag4;
									byte[] array;
									SPCoordinatedStreamBufferFactory.WriteRemote(this.RbsCollectionId, this.ContentDatabaseId, new StreamFromBytes(sphostBlob3.Data, default(PositiveInt), false), ContentStorage.AutoDetect, out flag4, out array);
									if (!flag4)
									{
										Bytes data = sphostBlob3.Data;
										int num2 = 0;
										int num3 = (int)data.Length;
										int num4;
										for (;;)
										{
											num4 = Math.Min(num3, 64320);
											byte[] array2 = new byte[num4];
											int num5 = data.ReadIfPossible((long)num2, array2, 0, array2.Length);
											if (array2.Length != num5)
											{
												break;
											}
											DirectAccessFile.UpdateStreamTvp<object>(new long?(sphostBlob3.BSN), array2, new int?(num2), new long?((long)num5), null, null, null, tvpStreamData);
											num2 += num5;
											num3 -= num5;
											if (num5 <= 0 || num3 <= 0)
											{
												goto IL_052F;
											}
										}
										ULS.SendTraceTag(18675584U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Stream read to the end unexpectedly. Stream length:[{0}]; totalOffset:[{1}]; expectedResultBufferSize:[{2}]", new object[]
										{
											sphostBlob3.Data.Length,
											num2,
											num4
										});
										throw new EndOfStreamException();
									}
									DirectAccessFile.UpdateStreamTvp<object>(new long?(sphostBlob3.BSN), null, new int?(0), new long?(sphostBlob3.Data.Length), array, null, null, tvpStreamData);
								}
							}
						}
						foreach (ulong num6 in hashSet.Distinct<ulong>())
						{
							tvpBSNMetadata3.Add(new Guid?(Guid.Empty), new byte?(0), new long?(0L), new long?((long)num6), new byte?(0), new int?(0));
						}
						for (int i = 0; i < list2.Count; i++)
						{
							tvpBSNMetadata2.Add(new Guid?(Guid.Empty), new byte?(0), new long?(list2[i]), new long?(list3[i]), new byte?(0), new int?(0));
						}
						bool bindRequestGuid = this.SqlSession.BindRequestGuid;
						try
						{
							this.SqlSession.BindRequestGuid = !flag2;
							this.SqlSession.ExecuteNonQuery(spsqlCommand);
						}
						finally
						{
							this.SqlSession.BindRequestGuid = bindRequestGuid;
						}
						if (spsqlCommand.ReturnValue != 0)
						{
							throw SPException.FromWin32(spsqlCommand.ReturnValue);
						}
					}
					using (SqlCommand sqlCommand = new SqlCommand("\r\n                        UPDATE\r\n                            TVF_AllDocs_Id_Level(@SiteId, @DocId, @Level)\r\n                        SET \r\n                            SizeWrite = @length,\r\n                            StreamHash = @hash\r\n                    "))
					{
						sqlCommand.Parameters.AddWithValue("@length", updatedProperties.FileSize);
						sqlCommand.Parameters.AddWithValue("@hash", updatedProperties.XorHash);
						sqlCommand.Parameters.AddWithValue("@DocId", this.DocId);
						sqlCommand.Parameters.AddWithValue("@SiteId", this.SiteId);
						sqlCommand.Parameters.AddWithValue("@Level", (byte)level);
						this.SqlSession.ExecuteNonQuery(sqlCommand);
					}
				}
				catch (SqlException ex)
				{
					if (SqlSession.ShouldRetryForException(this.SqlSession != null && this.SqlSession.IsSqlAzure, ex))
					{
						throw new global::Cobalt.ErrorException(ErrorValue.StoreBusyRetryLater, 0U);
					}
					throw SPFileStreamStore.GetSPExceptionFromSqlException(this.SqlSession, ex);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(18675585U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Exception : {0}", new object[] { ex2.ToString() });
				ULS.PerfmonIncrement(PCID.PutBlobsFail, 1L);
				throw;
			}
			ULS.PerfmonIncrement(PCID.PutBlobsSuccess, 1L);
			this.NextBsn = bsnFinish;
			this.NextBsnAllocated = bsnFinish;
		}

		// Token: 0x0600AF2C RID: 44844 RVA: 0x00468BE8 File Offset: 0x00466DE8
		private static void UpdateStreamTvp<T>(long? bsn, byte[] data, int? offset, long? length, byte[] rbsId, Guid? absId, byte[] absInfo, T streamData)
		{
			if (!(streamData is SPStoredProceduresContent.tvpStreamData) && !(streamData is SPStoredProceduresContent.tvpStreamData2))
			{
				throw new InvalidOperationException(string.Format("streamData is of wrong type: {0}", streamData.GetType()));
			}
			if ((absId != null && absInfo == null) || (absId == null && absInfo != null))
			{
				throw new ArgumentException(string.Format("Exactly one of absId / absInfo is null. absId: {0} absInfo: {1}", absId == null, absInfo == null));
			}
			if (data == null && absId == null && rbsId == null)
			{
				throw new ArgumentException("All content / absId / rbsId are null.");
			}
			if (streamData is SPStoredProceduresContent.tvpStreamData2)
			{
				SPStoredProceduresContent.tvpStreamData2 tvpStreamData = streamData as SPStoredProceduresContent.tvpStreamData2;
				int? num = offset;
				tvpStreamData.Add(bsn, data, (num != null) ? new long?((long)num.GetValueOrDefault()) : null, length, rbsId, absId, absInfo);
				return;
			}
			SPStoredProceduresContent.tvpStreamData tvpStreamData2 = streamData as SPStoredProceduresContent.tvpStreamData;
			int? num2 = offset;
			tvpStreamData2.Add(bsn, data, (num2 != null) ? new long?((long)num2.GetValueOrDefault()) : null, length, rbsId);
		}

		// Token: 0x04006448 RID: 25672
		private bool? _isAbsContentStoreAvailable;

		// Token: 0x04006449 RID: 25673
		private readonly List<DirectAccessFile.FileState> _fileStates = new List<DirectAccessFile.FileState>();

		// Token: 0x020010FD RID: 4349
		public class FileUpdateProperties
		{
			// Token: 0x0600AF32 RID: 44850 RVA: 0x00468D11 File Offset: 0x00466F11
			public FileUpdateProperties(long fileSize, byte[] xorHash)
			{
				this.FileSize = fileSize;
				this.XorHash = xorHash;
			}

			// Token: 0x170034E3 RID: 13539
			// (get) Token: 0x0600AF33 RID: 44851 RVA: 0x00468D27 File Offset: 0x00466F27
			// (set) Token: 0x0600AF34 RID: 44852 RVA: 0x00468D2F File Offset: 0x00466F2F
			public long FileSize { get; private set; }

			// Token: 0x170034E4 RID: 13540
			// (get) Token: 0x0600AF35 RID: 44853 RVA: 0x00468D38 File Offset: 0x00466F38
			// (set) Token: 0x0600AF36 RID: 44854 RVA: 0x00468D40 File Offset: 0x00466F40
			public byte[] XorHash { get; private set; }
		}

		// Token: 0x020010FE RID: 4350
		public class FileState
		{
			// Token: 0x0600AF37 RID: 44855 RVA: 0x00468D4C File Offset: 0x00466F4C
			internal FileState(DirectAccessFile directAccessFile, SqlDataReader reader)
			{
				this.DirectAccessFile = directAccessFile;
				this.Level = (SPFileLevel)((byte)reader["Level"]);
				this.Partition = (byte)reader["Partition"];
				this.HistVersion = (int)reader["HistVersion"];
				this.VersionToken = new BsnVersionToken((ulong)((long)reader["BSN"]));
				if (this.HistVersion == 0)
				{
					this.SizeFromDb = new long?((long)reader["SizeRead"]);
					this.ContentVersion = new int?((int)reader["ContentVersion"]);
				}
			}

			// Token: 0x170034E5 RID: 13541
			// (get) Token: 0x0600AF38 RID: 44856 RVA: 0x00468E01 File Offset: 0x00467001
			// (set) Token: 0x0600AF39 RID: 44857 RVA: 0x00468E09 File Offset: 0x00467009
			public DirectAccessFile DirectAccessFile { get; private set; }

			// Token: 0x170034E6 RID: 13542
			// (get) Token: 0x0600AF3A RID: 44858 RVA: 0x00468E12 File Offset: 0x00467012
			// (set) Token: 0x0600AF3B RID: 44859 RVA: 0x00468E1A File Offset: 0x0046701A
			public BsnVersionToken VersionToken { get; private set; }

			// Token: 0x170034E7 RID: 13543
			// (get) Token: 0x0600AF3C RID: 44860 RVA: 0x00468E23 File Offset: 0x00467023
			// (set) Token: 0x0600AF3D RID: 44861 RVA: 0x00468E2B File Offset: 0x0046702B
			public SPFileLevel Level { get; private set; }

			// Token: 0x170034E8 RID: 13544
			// (get) Token: 0x0600AF3E RID: 44862 RVA: 0x00468E34 File Offset: 0x00467034
			// (set) Token: 0x0600AF3F RID: 44863 RVA: 0x00468E3C File Offset: 0x0046703C
			public byte Partition { get; private set; }

			// Token: 0x170034E9 RID: 13545
			// (get) Token: 0x0600AF40 RID: 44864 RVA: 0x00468E45 File Offset: 0x00467045
			// (set) Token: 0x0600AF41 RID: 44865 RVA: 0x00468E4D File Offset: 0x0046704D
			public int HistVersion { get; private set; }

			// Token: 0x170034EA RID: 13546
			// (get) Token: 0x0600AF42 RID: 44866 RVA: 0x00468E56 File Offset: 0x00467056
			// (set) Token: 0x0600AF43 RID: 44867 RVA: 0x00468E5E File Offset: 0x0046705E
			public long? SizeFromDb { get; private set; }

			// Token: 0x170034EB RID: 13547
			// (get) Token: 0x0600AF44 RID: 44868 RVA: 0x00468E67 File Offset: 0x00467067
			// (set) Token: 0x0600AF45 RID: 44869 RVA: 0x00468E6F File Offset: 0x0046706F
			public int? ContentVersion { get; private set; }

			// Token: 0x170034EC RID: 13548
			// (get) Token: 0x0600AF46 RID: 44870 RVA: 0x00468E78 File Offset: 0x00467078
			public SPFileInfo FileInfo
			{
				get
				{
					return new SPFileInfo
					{
						databaseId = this.DirectAccessFile.ContentDatabaseId,
						siteId = this.DirectAccessFile.SiteId,
						docId = this.DirectAccessFile.DocId,
						parentId = this.DirectAccessFile.ParentId,
						histVersion = 0,
						level = (byte)this.Level,
						fileExists = 1,
						fileDirty = 0,
						contentVer = (this.ContentVersion ?? 0),
						nextBSN = (long)this.DirectAccessFile.NextBsn,
						nextBSNAllocated = (long)this.DirectAccessFile.NextBsnAllocated,
						streamSchema = (byte)this.DirectAccessFile.StreamSchema,
						serverRelUrl = this.DirectAccessFile.LeafName
					};
				}
			}

			// Token: 0x0600AF47 RID: 44871 RVA: 0x00468F64 File Offset: 0x00467164
			public HostBlobStore GetHostBlobStore(global::Cobalt.DisposalEscrow disposal)
			{
				SPFileInfo fileInfo = this.FileInfo;
				return new SPFileStreamHostBlobStore(new SPFileStreamStore(ref fileInfo, PartitionDefinition.Content.SqlId, this.DirectAccessFile.SqlSession, false), disposal, null, null);
			}

			// Token: 0x0600AF48 RID: 44872 RVA: 0x00468FA8 File Offset: 0x004671A8
			public override string ToString()
			{
				return string.Format("DocId:{0}, Level: {1}, Partition:{2}, HistVersion:{3}, VersionToken: {4}", new object[]
				{
					this.DirectAccessFile.DocId,
					this.Level,
					this.Partition,
					this.HistVersion,
					this.VersionToken
				});
			}
		}
	}
}
