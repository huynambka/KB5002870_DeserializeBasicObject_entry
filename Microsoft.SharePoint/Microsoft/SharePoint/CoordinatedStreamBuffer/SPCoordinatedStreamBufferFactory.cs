using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.IO;
using Cobalt;
using Cobalt.Base.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.RBSWrapper;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A9A RID: 6810
	internal class SPCoordinatedStreamBufferFactory : ISPCoordinatedStreamBufferFactory
	{
		// Token: 0x06011054 RID: 69716 RVA: 0x0069557F File Offset: 0x0069377F
		internal SPCoordinatedStreamBufferFactory()
		{
		}

		// Token: 0x06011055 RID: 69717 RVA: 0x00695588 File Offset: 0x00693788
		internal static void CreateFromDocumentRowset(Guid databaseId, SqlSession session, ISPFileStreamReader spfstm, object[] metadataRow, SPRowset contentRowset, ref SPDocumentBindRequest dbreq, ref SPDocumentBindResults dbres)
		{
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6136916U), ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPCoordinatedStreamBufferFactory.CreateFromDocumentRowset"))
			{
				SPCoordinatedStreamBufferFactory.GetDocumentBindResultsFromSQL(ref dbres, metadataRow);
				object obj = metadataRow[10];
				bool flag = contentRowset.RowCount == 0U && !(obj is DBNull) && dbres.streamSchema == 0;
				SPFileInfo spfileInfo = default(SPFileInfo);
				spfileInfo.databaseId = databaseId;
				spfileInfo.siteId = dbres.guidSiteId;
				spfileInfo.docId = dbres.guidDocId;
				spfileInfo.parentId = dbres.guidParentId;
				spfileInfo.histVersion = dbres.iHistVersion;
				spfileInfo.level = dbres.iLevel;
				spfileInfo.fileExists = 1;
				spfileInfo.fileDirty = dbres.bIsDirty;
				spfileInfo.contentVer = dbres.iContentVersion;
				spfileInfo.nextBSN = dbres.nextBSN;
				spfileInfo.nextBSNAllocated = dbres.nextBSNAllocated;
				spfileInfo.streamSchema = dbres.streamSchema;
				spfileInfo.rbsCollectionId = dbres.rbsCollectionId;
				spfileInfo.serverRelUrl = dbres.serverRelUrl;
				spfileInfo.oldStreamLen = (flag ? 0L : dbres.cbContent);
				spfileInfo.userId = dbreq.userId;
				spfileInfo.siteHasSiteKeyEnabled = dbres.bSiteHasSiteKeyEnabled;
				PrefetchResult prefetchResult;
				if (flag)
				{
					prefetchResult = PrefetchResult.HasFullStore;
				}
				else if (contentRowset.RowCount == 0U)
				{
					prefetchResult = PrefetchResult.None;
				}
				else if (contentRowset.RowCount < 2147483647U)
				{
					if (dbres.cbContent < (long)SPCoordinatedStreamBufferFactory.FileReadChunkSize)
					{
						prefetchResult = PrefetchResult.HasFullStore;
					}
					else
					{
						prefetchResult = PrefetchResult.HasAllPrefetchBlobs;
					}
				}
				else
				{
					prefetchResult = PrefetchResult.HasPartialPrefetchBlobs;
				}
				List<SeedBlob> list = new List<SeedBlob>();
				if (flag)
				{
					dbres.verSetupPath = (byte)metadataRow[9];
					dbres.bstrSetupPath = obj.ToString();
					IntPtr intPtr;
					int num;
					using (SPRequestAny requestAny = SPFarm.RequestAny)
					{
						requestAny.Request.GetGhostedFileContent(dbres.verSetupPath, SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrl(dbres.bstrSetupPath)), dbreq.webLanguage, out intPtr, out num);
					}
					if (dbres.cbContent != (long)num)
					{
						ULS.SendTraceTag(846756458U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "File {0} has length {1}, but corresponds to {2} (version {3}; LCID {4}) with length {5}", new object[] { dbres.guidDocId, dbres.cbContent, dbres.bstrSetupPath, dbres.verSetupPath, dbreq.webLanguage, num });
						dbres.cbContent = (long)num;
					}
					list.Add(new SeedBlob(11L, 10L, Atom.CreateFromNativeMemory(intPtr, num), SPFileStreamType.NeedForFullFile));
				}
				else
				{
					IList<BlobReader.BlobReadResult> blobsFromReader = BlobReader.GetBlobsFromReader(session, SPDiagnosticsState.Current, contentRowset.Rows, new Guid?(dbres.guidDocId), (dbres.guidParentId == Guid.Empty) ? null : new Guid?(dbres.guidParentId), new SPFileLevel?((SPFileLevel)dbres.iLevel));
					foreach (BlobReader.BlobReadResult blobReadResult in blobsFromReader)
					{
						list.Add(new SeedBlob(blobReadResult.DocumentStreamResult.bsn, blobReadResult.DocumentStreamResult.streamId, blobReadResult.BlobData, (SPFileStreamType)blobReadResult.DocumentStreamResult.type));
					}
				}
				spfstm.SetInputLockBytesForRead(ref spfileInfo, session, prefetchResult, list);
			}
		}

		// Token: 0x06011056 RID: 69718 RVA: 0x00695948 File Offset: 0x00693B48
		public static void GetDocumentBindResultsFromSQL(ref SPDocumentBindResults dbres, object[] metadataRow)
		{
			dbres.rbsCollectionId = (int)metadataRow[1];
			object obj = metadataRow[0];
			dbres.cbContent = ((obj is long) ? ((long)obj) : ((long)((int)obj)));
			dbres.iETagVersion = (int)metadataRow[2];
			dbres.iHistVersion = (int)metadataRow[4];
			object obj2 = metadataRow[19];
			dbres.iContentVersion = ((obj2 is DBNull) ? (-1) : ((int)obj2));
			dbres.nextBSN = (long)metadataRow[20];
			if (metadataRow.Length > 23)
			{
				dbres.nextBSNAllocated = (long)metadataRow[23];
			}
			else
			{
				dbres.nextBSNAllocated = -1L;
			}
			dbres.streamSchema = (byte)metadataRow[21];
			dbres.guidSiteId = (Guid)metadataRow[22];
			dbres.guidDocId = (Guid)metadataRow[5];
			object obj3 = metadataRow[8];
			dbres.guidParentId = ((obj3 is DBNull) ? Guid.Empty : ((Guid)obj3));
			dbres.iInternalVersion = (int)metadataRow[3];
			dbres.bIsDirty = (((bool)metadataRow[11]) ? 1 : 0);
			dbres.grfDocFlags = (int)metadataRow[12];
			object obj4 = metadataRow[14];
			dbres.iDoclibRowId = ((obj4 is DBNull) ? 0 : ((int)obj4));
			object obj5 = metadataRow[15];
			dbres.iVirusVendorId = ((obj5 is DBNull) ? 0 : ((int)obj5));
			object obj6 = metadataRow[16];
			dbres.virusStatus = ((obj6 is DBNull) ? 0 : ((byte)obj6));
			object obj7 = metadataRow[17];
			dbres.bstrVirusInfo = ((obj7 is DBNull) ? null : obj7.ToString());
			dbres.iLevel = (byte)metadataRow[13];
			string text = ((SPChunkedCharArray)metadataRow[6]).ToString();
			string text2 = ((SPChunkedCharArray)metadataRow[7]).ToString();
			dbres.serverRelUrl = ((text.Length == 0) ? ("/" + text2) : ("/" + text + "/" + text2));
			dbres.bSiteHasSiteKeyEnabled = SPUtility.GetVariantBoolFromBool(false);
			if (metadataRow.Length > 24)
			{
				object obj8 = metadataRow[24];
				dbres.bSiteHasSiteKeyEnabled = ((obj8 is DBNull) ? SPUtility.GetVariantBoolFromBool(false) : SPUtility.GetVariantBoolFromBool((bool)obj8));
			}
		}

		// Token: 0x06011057 RID: 69719 RVA: 0x00695B7A File Offset: 0x00693D7A
		public static void GetDocumentStreamResultsFromSQL(ref SPDocumentStreamResult stmResult, object[] streamRow)
		{
			SPCoordinatedStreamBufferFactory.GetDocumentStreamResultsFromSQL(ref stmResult, streamRow, false);
		}

		// Token: 0x06011058 RID: 69720 RVA: 0x00695B84 File Offset: 0x00693D84
		internal static void GetDocumentStreamResultsFromSQL(ref SPDocumentStreamResult stmResult, object[] streamRow, bool bGetHash)
		{
			stmResult.bsn = (long)streamRow[4];
			stmResult.docId = (Guid)streamRow[1];
			stmResult.cbContent = (int)streamRow[7];
			stmResult.partition = (byte)streamRow[3];
			object obj = streamRow[5];
			if (obj is DBNull)
			{
				stmResult.streamId = -1L;
			}
			else
			{
				stmResult.streamId = (long)obj;
			}
			stmResult.siteId = (Guid)streamRow[2];
			stmResult.type = (byte)streamRow[6];
			object obj2 = streamRow[0];
			if (obj2 is DBNull)
			{
				stmResult.expiryUTC = -1L;
			}
			else
			{
				stmResult.expiryUTC = ((DateTime)obj2).Ticks;
			}
			stmResult.hexStreamHash = null;
			if (bGetHash)
			{
				object obj3 = streamRow[12];
				if (!(obj3 is DBNull))
				{
					stmResult.hexStreamHash = obj3.ToString();
				}
			}
		}

		// Token: 0x06011059 RID: 69721 RVA: 0x00695C54 File Offset: 0x00693E54
		internal static SPCoordinatedStreamBuffer CreateFromStreamRowset(SqlSession session, SqlDataReader dr, bool startFilling, out SPDocumentStreamResult stmResult)
		{
			return SPCoordinatedStreamBufferFactory.CreateFromStreamRowset(session, dr, startFilling, false, out stmResult);
		}

		// Token: 0x0601105A RID: 69722 RVA: 0x00695C60 File Offset: 0x00693E60
		internal static SPCoordinatedStreamBuffer CreateFromStreamRowset(SqlSession session, SqlDataReader dr, bool startFilling, bool bGetHash, out SPDocumentStreamResult stmResult)
		{
			stmResult = default(SPDocumentStreamResult);
			object[] array = new object[14];
			int values = dr.GetValues(array);
			bGetHash = bGetHash && values > 12;
			object obj = array[8];
			SPChunkedArray<byte> spchunkedArray;
			if (obj is DBNull)
			{
				spchunkedArray = null;
			}
			else
			{
				byte[] array2 = obj as byte[];
				if (array2 != null)
				{
					spchunkedArray = new SPChunkedArray<byte>(array2.Length);
					SPChunkedArray<byte>.Copy(array2, 0, spchunkedArray, 0, array2.Length);
				}
				else
				{
					spchunkedArray = (SPChunkedArray<byte>)obj;
				}
			}
			object obj2 = array[9];
			byte[] array3;
			if (obj2 is DBNull)
			{
				array3 = null;
			}
			else
			{
				array3 = obj2 as byte[];
				if (array3 == null)
				{
					array3 = ((SPChunkedArray<byte>)obj2).ToArray();
				}
			}
			byte[] array4 = null;
			Guid guid = Guid.Empty;
			string text = null;
			if (values > 10)
			{
				object obj3 = array[10];
				guid = ((obj3 is DBNull) ? Guid.Empty : ((Guid)obj3));
				object obj4 = array[11];
				if (obj4 is DBNull)
				{
					array4 = null;
				}
				else
				{
					array4 = obj4 as byte[];
					if (array4 == null)
					{
						array4 = ((SPChunkedArray<byte>)obj4).ToArray();
					}
				}
			}
			if (values >= 13)
			{
				object obj5 = array[13];
				if (obj5 is DBNull)
				{
					text = null;
				}
				else
				{
					text = obj5 as string;
				}
			}
			SPCoordinatedStreamBufferFactory.GetDocumentStreamResultsFromSQL(ref stmResult, array, bGetHash);
			return SPCoordinatedStreamBufferFactory.CreateFromStreamParams(session, stmResult.siteId, stmResult.cbContent, stmResult.docId, spchunkedArray, array3, stmResult.bsn, stmResult.partition, startFilling, (guid == Guid.Empty) ? null : new Guid?(guid), array4, text);
		}

		// Token: 0x0601105B RID: 69723 RVA: 0x00695DDC File Offset: 0x00693FDC
		internal static SPCoordinatedStreamBuffer CreateFromStreamParams(SqlSession session, Guid guidSiteId, int cbContent, Guid docId, SPChunkedArray<byte> rgbContent, byte[] rgbRbsId, long bsn, byte partition, bool bStartFilling, Guid? AbsId, byte[] rgbAbsInfo, string szAbsLocatorId)
		{
			return SPCoordinatedStreamBufferFactory.CreateFromDocParams(null, SPBackgroundFillerManager.Current, SPDiagnosticsState.Current, session, guidSiteId, cbContent, null, docId, null, rgbContent, rgbRbsId, bsn, partition, SPCoordinatedStreamBufferFactory.FileReadChunkSize, bStartFilling, AbsId, rgbAbsInfo, szAbsLocatorId);
		}

		// Token: 0x0601105C RID: 69724 RVA: 0x00695E24 File Offset: 0x00694024
		internal static SPCoordinatedStreamBuffer CreateFromDocParams(SPMonitoredScope parentScope, SPBackgroundFillerManager fillerManager, SPDiagnosticsState diagState, SqlSession session, Guid guidSiteId, int cbContent, Guid? parentId, Guid docId, SPFileLevel? level, SPChunkedArray<byte> rgbContent, byte[] rgbRbsId, long bsn, byte partition, int pageSize, bool bStartFilling, Guid? AbsId, byte[] rgbAbsInfo, string szAbsLocatorId)
		{
			SPFarm local = SPFarm.Local;
			SPCoordinatedStreamBuffer spcoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateEmptyRaw((long)cbContent);
			spcoordinatedStreamBuffer.SetLength((long)cbContent);
			if (rgbRbsId != null)
			{
				if (!SqlRemoteBlobsAssembly.Installed)
				{
					ULS.SendTraceTag(963262310U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "File {0} has is stored in SQL remote blob storage, but required software is not on the web front end.", new object[] { docId });
					throw new Win32Exception(1003);
				}
				SPBackgroundFileFiller spbackgroundFileFiller = new SPBackgroundRemoteBlobFileFiller(parentScope, fillerManager, diagState, pageSize, session, spcoordinatedStreamBuffer, rgbRbsId);
				bStartFilling = bStartFilling && !SqlRemoteBlobSession.CanOpenStream();
				spcoordinatedStreamBuffer.RegisterBackgroundFiller(spbackgroundFileFiller, bStartFilling);
			}
			else if (AbsId != null && (rgbContent == null || rgbContent.Length == 0))
			{
				SPBackgroundFileFiller spbackgroundFileFiller2 = new SPBackgroundAbsFileFiller(parentScope, fillerManager, diagState, guidSiteId, cbContent, cbContent, spcoordinatedStreamBuffer, AbsId.Value, rgbAbsInfo, docId, bsn, szAbsLocatorId);
				spcoordinatedStreamBuffer.RegisterBackgroundFiller(spbackgroundFileFiller2, bStartFilling);
				ResourceMonitor.AddAbsBlobReads(1UL);
			}
			else
			{
				if (rgbContent.Length > 0)
				{
					spcoordinatedStreamBuffer.FillFromChunkedByteArray(rgbContent);
				}
				if (cbContent != rgbContent.Length)
				{
					SPBackgroundFileFiller spbackgroundFileFiller3 = new SPBackgroundDocsFileFiller(parentScope, fillerManager, diagState, pageSize, session, spcoordinatedStreamBuffer, guidSiteId, parentId, docId, level, partition, bsn);
					spcoordinatedStreamBuffer.RegisterBackgroundFiller(spbackgroundFileFiller3, bStartFilling);
				}
				else if (rgbContent.Length > 0)
				{
					ILockBytes lockBytes = spcoordinatedStreamBuffer.GetLockBytes();
					lockBytes.SetSize((long)cbContent);
				}
				ResourceMonitor.AddSqlBlobReads(1UL);
			}
			return spcoordinatedStreamBuffer;
		}

		// Token: 0x0601105D RID: 69725 RVA: 0x00695F68 File Offset: 0x00694168
		public static void WriteStream(SPCoordinatedStreamBuffer csb, SPDatabase database, SPDocumentStreamResult stmResult, ContentStorage cs, SPRbsCollectionId rbsCollId, bool overwrite)
		{
			SPCoordinatedLockBytesBase spcoordinatedLockBytesBase = (SPCoordinatedLockBytesBase)csb.GetLockBytes();
			using (Stream stream = spcoordinatedLockBytesBase.GetStream())
			{
				SPCoordinatedStreamBufferFactory.WriteStream(stream, database, stmResult.cbContent, stmResult.siteId, stmResult.docId, stmResult.bsn, stmResult.streamId, stmResult.partition, (SPFileStreamType)stmResult.type, (stmResult.expiryUTC == -1L) ? null : new DateTime?(new DateTime(stmResult.expiryUTC)), cs, rbsCollId, overwrite);
			}
		}

		// Token: 0x0601105E RID: 69726 RVA: 0x00696008 File Offset: 0x00694208
		public static void WriteStream(SPCoordinatedStreamBuffer csb, SPDatabase database, int cbContent, Guid siteId, Guid docId, long bsn, long streamId, byte partition, SPFileStreamType type, DateTime? expiryUTC, ContentStorage cs, SPRbsCollectionId rbsCollId, bool overwrite)
		{
			SPCoordinatedLockBytesBase spcoordinatedLockBytesBase = (SPCoordinatedLockBytesBase)csb.GetLockBytes();
			using (Stream stream = spcoordinatedLockBytesBase.GetStream())
			{
				SPCoordinatedStreamBufferFactory.WriteStream(stream, database, cbContent, siteId, docId, bsn, streamId, partition, type, expiryUTC, cs, rbsCollId, overwrite);
			}
		}

		// Token: 0x0601105F RID: 69727 RVA: 0x00696060 File Offset: 0x00694260
		public static void WriteStream(Stream stream, SPDatabase database, int cbContent, Guid siteId, Guid docId, long bsn, long streamId, byte partition, SPFileStreamType type, DateTime? expiryUTC, ContentStorage cs, SPRbsCollectionId rbsCollId, bool overwrite)
		{
			bool flag = false;
			byte[] array;
			SPCoordinatedStreamBufferFactory.WriteRemote(rbsCollId, database.Id, stream, cs, out flag, out array);
			if (flag)
			{
				SPStoredProceduresContent.tvpStreamData tvpStreamData;
				SPStoredProceduresContent.tvpBSNMetadata2 tvpBSNMetadata;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_WriteStreams(new Guid?(siteId), new Guid?(docId), new byte?(partition), out tvpStreamData, out tvpBSNMetadata, new bool?(!overwrite), new bool?(overwrite)))
				{
					tvpStreamData.Add(new long?(bsn), null, new long?(0L), new long?((long)cbContent), array);
					tvpBSNMetadata.Add(new Guid?(Guid.Empty), new byte?(partition), new long?(bsn), new long?(streamId), new byte?((byte)type), new int?(cbContent), expiryUTC);
					database.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue != 0)
					{
						throw new Win32Exception(spsqlCommand.ReturnValue);
					}
					return;
				}
			}
			stream.Position = 0L;
			long num = (long)cbContent;
			long num2 = 0L;
			do
			{
				int num3 = 0;
				bool flag2 = num == (long)cbContent;
				SPStoredProceduresContent.tvpStreamData tvpStreamData2;
				SPStoredProceduresContent.tvpBSNMetadata2 tvpBSNMetadata2;
				using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_WriteStreams(new Guid?(siteId), new Guid?(docId), new byte?(partition), out tvpStreamData2, out tvpBSNMetadata2, new bool?(!overwrite && flag2), new bool?(overwrite && flag2)))
				{
					if (flag2)
					{
						tvpBSNMetadata2.Add(new Guid?(Guid.Empty), new byte?(partition), new long?(bsn), new long?(streamId), new byte?((byte)type), new int?(cbContent), expiryUTC);
					}
					int num4;
					do
					{
						byte[] array2 = new byte[64320];
						num4 = stream.Read(array2, 0, array2.Length);
						Array.Resize<byte>(ref array2, num4);
						tvpStreamData2.Add(new long?(bsn), array2, new long?(num2), new long?((long)num4), null);
						num -= (long)num4;
						num2 += (long)num4;
						num3 += num4;
					}
					while (num3 < SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile && num4 > 0 && num > 0L);
					database.SqlSession.ExecuteNonQuery(spsqlCommand2);
					if (spsqlCommand2.ReturnValue != 0)
					{
						throw new Win32Exception(spsqlCommand2.ReturnValue);
					}
				}
			}
			while (num > 0L);
		}

		// Token: 0x06011060 RID: 69728 RVA: 0x006962A0 File Offset: 0x006944A0
		private unsafe static SPCoordinatedStreamBuffer CreateFromStaticRaw(byte* data, uint cb)
		{
			return new SPCoordinatedStreamBufferOnNativeMemory(data, (int)cb);
		}

		// Token: 0x06011061 RID: 69729 RVA: 0x006962A9 File Offset: 0x006944A9
		public unsafe ISPCoordinatedStreamBuffer CreateFromStatic(byte* data, uint cb)
		{
			return SPCoordinatedStreamBufferFactory.CreateFromStaticRaw(data, cb);
		}

		// Token: 0x06011062 RID: 69730 RVA: 0x006962B4 File Offset: 0x006944B4
		internal static void RecordMemoryAllocation(long size)
		{
			if (size != 0L)
			{
				object obj = SPThreadContext.Get("TotalCoordinatedStreamBufferAllocation");
				long num;
				if (obj == null)
				{
					num = size;
				}
				else
				{
					num = (long)obj + size;
				}
				SPThreadContext.Set("TotalCoordinatedStreamBufferAllocation", num);
			}
		}

		// Token: 0x06011063 RID: 69731 RVA: 0x006962F4 File Offset: 0x006944F4
		internal static long CurrentMemoryAllocation()
		{
			object obj = SPThreadContext.Get("TotalCoordinatedStreamBufferAllocation");
			if (obj == null)
			{
				return 0L;
			}
			return (long)obj;
		}

		// Token: 0x06011064 RID: 69732 RVA: 0x00696318 File Offset: 0x00694518
		internal static SPCoordinatedStreamBuffer CreateEmptyRaw(long cbHint)
		{
			if (SPCoordinatedStreamBufferFactory.CurrentMemoryAllocation() + cbHint < (long)SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile)
			{
				return new SPCoordinatedStreamBufferOnMemory((int)cbHint);
			}
			return new SPCoordinatedStreamBufferOnFile(cbHint);
		}

		// Token: 0x06011065 RID: 69733 RVA: 0x00696337 File Offset: 0x00694537
		public ISPCoordinatedStreamBuffer CreateEmpty(long cbHint)
		{
			return SPCoordinatedStreamBufferFactory.CreateEmptyRaw(cbHint);
		}

		// Token: 0x06011066 RID: 69734 RVA: 0x0069633F File Offset: 0x0069453F
		public static void WriteRemote(SPRbsCollectionId rbsCollectionId, Guid databaseId, Stream data, ContentStorage contentStorage, out bool bRemote, out byte[] binaryId)
		{
			if ((contentStorage == ContentStorage.Rbs || contentStorage == ContentStorage.AutoDetect) && SPCoordinatedStreamBufferFactory.StoreRbs(rbsCollectionId, databaseId, data, out binaryId))
			{
				bRemote = true;
				return;
			}
			binaryId = null;
			bRemote = false;
		}

		// Token: 0x06011067 RID: 69735 RVA: 0x00696362 File Offset: 0x00694562
		public static void WriteRemote(SPRbsCollectionId rbsCollectionId, Guid databaseId, ILockBytes ilb, ContentStorage contentStorage, out bool bRemote, out byte[] binaryId)
		{
			if ((contentStorage == ContentStorage.Rbs || contentStorage == ContentStorage.AutoDetect) && SPCoordinatedStreamBufferFactory.StoreRbs(rbsCollectionId, databaseId, ilb, out binaryId))
			{
				bRemote = true;
				return;
			}
			binaryId = null;
			bRemote = false;
		}

		// Token: 0x06011068 RID: 69736 RVA: 0x00696388 File Offset: 0x00694588
		private static bool StoreRbs(SPRbsCollectionId rbsCollectionId, Guid databaseId, ILockBytes ilb, out byte[] binaryId)
		{
			SPCoordinatedLockBytesBase spcoordinatedLockBytesBase = ilb as SPCoordinatedLockBytesBase;
			Stream stream;
			if (spcoordinatedLockBytesBase != null)
			{
				stream = spcoordinatedLockBytesBase.GetStream();
			}
			else
			{
				CobaltStream cobaltStream = ilb as CobaltStream;
				stream = cobaltStream.GetStream();
			}
			return SPCoordinatedStreamBufferFactory.StoreRbs(rbsCollectionId, databaseId, stream, out binaryId);
		}

		// Token: 0x06011069 RID: 69737 RVA: 0x006963F8 File Offset: 0x006945F8
		private static bool StoreRbs(SPRbsCollectionId rbsCollectionId, Guid databaseId, Stream stream, out byte[] binaryId)
		{
			SPFarm local = SPFarm.Local;
			SPContentDatabase spcontentDatabase = (SPContentDatabase)local.GetObject(databaseId);
			if (spcontentDatabase == null)
			{
				ULS.SendTraceTag(4523026U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid databaseId ({0}) passed to StoreRbs. Assuming RBS not enabled.", new object[] { databaseId });
				binaryId = null;
				return false;
			}
			SPRemoteBlobStorageSettings rbss = spcontentDatabase.RemoteBlobStorageSettings;
			if (!rbss.Enabled || string.IsNullOrEmpty(rbss.ActiveProviderName))
			{
				binaryId = null;
				return false;
			}
			if (stream.Length <= rbss.MinimumBlobStorageSize)
			{
				binaryId = null;
				return false;
			}
			stream.Position = 0L;
			SqlRemoteBlobSession rbs = new SqlRemoteBlobSession(spcontentDatabase.SqlSession);
			byte[] rbsid = null;
			if (!rbsCollectionId.Valid)
			{
				ULS.SendTraceTag(1832350260U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid rbsCollectionId passed to StoreRbs on upgraded database (version {0}).", new object[] { spcontentDatabase.SchemaVersion.ToString() });
				rbsCollectionId = rbss.RbsCollectionId;
			}
			SecurityContext.RunAsProcess(delegate
			{
				rbsid = rbs.StoreStreamInBlob(rbsCollectionId.Id, rbss.ActiveProviderName, stream);
			});
			binaryId = rbsid;
			return true;
		}

		// Token: 0x170053BD RID: 21437
		// (get) Token: 0x0601106A RID: 69738 RVA: 0x0069653C File Offset: 0x0069473C
		internal static int LargestMemoryBufferedFile
		{
			get
			{
				SPWebService contentService = SPWebService.ContentService;
				if (contentService != null)
				{
					return contentService.LargeFileChunkSize;
				}
				return 5209920;
			}
		}

		// Token: 0x170053BE RID: 21438
		// (get) Token: 0x0601106B RID: 69739 RVA: 0x00696564 File Offset: 0x00694764
		internal static int FileReadChunkSize
		{
			get
			{
				SPWebService contentService = SPWebService.ContentService;
				if (contentService != null)
				{
					return contentService.FileReadChunkSize;
				}
				return 64320;
			}
		}

		// Token: 0x0400AE95 RID: 44693
		private const string c_MemoryAllocations = "TotalCoordinatedStreamBufferAllocation";
	}
}
