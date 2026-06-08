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

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class SPCoordinatedStreamBufferFactory : ISPCoordinatedStreamBufferFactory
{
	private const string c_MemoryAllocations = "TotalCoordinatedStreamBufferAllocation";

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

	internal SPCoordinatedStreamBufferFactory()
	{
	}

	internal static void CreateFromDocumentRowset(Guid databaseId, SqlSession session, ISPFileStreamReader spfstm, object[] metadataRow, SPRowset contentRowset, ref SPDocumentBindRequest dbreq, ref SPDocumentBindResults dbres)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6136916u), ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "SPCoordinatedStreamBufferFactory.CreateFromDocumentRowset"))
		{
			GetDocumentBindResultsFromSQL(ref dbres, metadataRow);
			object obj = metadataRow[10];
			bool flag = contentRowset.RowCount == 0 && !(obj is DBNull) && dbres.streamSchema == 0;
			SPFileInfo fileInfo = new SPFileInfo
			{
				databaseId = databaseId,
				siteId = dbres.guidSiteId,
				docId = dbres.guidDocId,
				parentId = dbres.guidParentId,
				histVersion = dbres.iHistVersion,
				level = dbres.iLevel,
				fileExists = 1,
				fileDirty = dbres.bIsDirty,
				contentVer = dbres.iContentVersion,
				nextBSN = dbres.nextBSN,
				nextBSNAllocated = dbres.nextBSNAllocated,
				streamSchema = dbres.streamSchema,
				rbsCollectionId = dbres.rbsCollectionId,
				serverRelUrl = dbres.serverRelUrl,
				oldStreamLen = (flag ? 0 : dbres.cbContent),
				userId = dbreq.userId,
				siteHasSiteKeyEnabled = dbres.bSiteHasSiteKeyEnabled
			};
			PrefetchResult prefetchResult = (flag ? PrefetchResult.HasFullStore : ((contentRowset.RowCount != 0) ? ((contentRowset.RowCount >= int.MaxValue) ? PrefetchResult.HasPartialPrefetchBlobs : ((dbres.cbContent >= FileReadChunkSize) ? PrefetchResult.HasAllPrefetchBlobs : PrefetchResult.HasFullStore)) : PrefetchResult.None));
			List<SeedBlob> list = new List<SeedBlob>();
			if (flag)
			{
				dbres.verSetupPath = (byte)metadataRow[9];
				dbres.bstrSetupPath = obj.ToString();
				IntPtr pvContent;
				int pcbContent;
				using (SPRequestAny sPRequestAny = SPFarm.RequestAny)
				{
					sPRequestAny.Request.GetGhostedFileContent(dbres.verSetupPath, SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrl(dbres.bstrSetupPath)), dbreq.webLanguage, out pvContent, out pcbContent);
				}
				if (dbres.cbContent != pcbContent)
				{
					ULS.SendTraceTag(846756458u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "File {0} has length {1}, but corresponds to {2} (version {3}; LCID {4}) with length {5}", dbres.guidDocId, dbres.cbContent, dbres.bstrSetupPath, dbres.verSetupPath, dbreq.webLanguage, pcbContent);
					dbres.cbContent = pcbContent;
				}
				list.Add(new SeedBlob(11L, 10L, Atom.CreateFromNativeMemory(pvContent, pcbContent), SPFileStreamType.NeedForFullFile));
			}
			else
			{
				IList<BlobReader.BlobReadResult> blobsFromReader = BlobReader.GetBlobsFromReader(session, SPDiagnosticsState.Current, contentRowset.Rows, dbres.guidDocId, (dbres.guidParentId == Guid.Empty) ? ((Guid?)null) : new Guid?(dbres.guidParentId), (SPFileLevel)dbres.iLevel);
				foreach (BlobReader.BlobReadResult item in blobsFromReader)
				{
					list.Add(new SeedBlob(item.DocumentStreamResult.bsn, item.DocumentStreamResult.streamId, item.BlobData, (SPFileStreamType)item.DocumentStreamResult.type));
				}
			}
			spfstm.SetInputLockBytesForRead(ref fileInfo, session, prefetchResult, list);
		}
	}

	public static void GetDocumentBindResultsFromSQL(ref SPDocumentBindResults dbres, object[] metadataRow)
	{
		dbres.rbsCollectionId = (int)metadataRow[1];
		object obj = metadataRow[0];
		dbres.cbContent = ((obj is long) ? ((long)obj) : ((int)obj));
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
		dbres.bIsDirty = (short)(((bool)metadataRow[11]) ? 1 : 0);
		dbres.grfDocFlags = (int)metadataRow[12];
		object obj4 = metadataRow[14];
		dbres.iDoclibRowId = ((!(obj4 is DBNull)) ? ((int)obj4) : 0);
		object obj5 = metadataRow[15];
		dbres.iVirusVendorId = ((!(obj5 is DBNull)) ? ((int)obj5) : 0);
		object obj6 = metadataRow[16];
		dbres.virusStatus = (byte)((!(obj6 is DBNull)) ? ((byte)obj6) : 0);
		object obj7 = metadataRow[17];
		dbres.bstrVirusInfo = ((obj7 is DBNull) ? null : obj7.ToString());
		dbres.iLevel = (byte)metadataRow[13];
		string text = ((SPChunkedCharArray)metadataRow[6]).ToString();
		string text2 = ((SPChunkedCharArray)metadataRow[7]).ToString();
		dbres.serverRelUrl = ((text.Length == 0) ? ("/" + text2) : ("/" + text + "/" + text2));
		dbres.bSiteHasSiteKeyEnabled = SPUtility.GetVariantBoolFromBool(boolValue: false);
		if (metadataRow.Length > 24)
		{
			object obj8 = metadataRow[24];
			dbres.bSiteHasSiteKeyEnabled = ((obj8 is DBNull) ? SPUtility.GetVariantBoolFromBool(boolValue: false) : SPUtility.GetVariantBoolFromBool((bool)obj8));
		}
	}

	public static void GetDocumentStreamResultsFromSQL(ref SPDocumentStreamResult stmResult, object[] streamRow)
	{
		GetDocumentStreamResultsFromSQL(ref stmResult, streamRow, bGetHash: false);
	}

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

	internal static SPCoordinatedStreamBuffer CreateFromStreamRowset(SqlSession session, SqlDataReader dr, bool startFilling, out SPDocumentStreamResult stmResult)
	{
		return CreateFromStreamRowset(session, dr, startFilling, bGetHash: false, out stmResult);
	}

	internal static SPCoordinatedStreamBuffer CreateFromStreamRowset(SqlSession session, SqlDataReader dr, bool startFilling, bool bGetHash, out SPDocumentStreamResult stmResult)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		stmResult = default(SPDocumentStreamResult);
		object[] array = new object[14];
		int values = dr.GetValues(array);
		bGetHash = bGetHash && values > 12;
		object obj = array[8];
		SPChunkedArray<byte> sPChunkedArray;
		if (obj is DBNull)
		{
			sPChunkedArray = null;
		}
		else if (obj is byte[] array2)
		{
			sPChunkedArray = new SPChunkedArray<byte>(array2.Length);
			SPChunkedArray<byte>.Copy(array2, 0, sPChunkedArray, 0, array2.Length);
		}
		else
		{
			sPChunkedArray = (SPChunkedArray<byte>)obj;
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
		string szAbsLocatorId = null;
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
			szAbsLocatorId = ((!(obj5 is DBNull)) ? (obj5 as string) : null);
		}
		GetDocumentStreamResultsFromSQL(ref stmResult, array, bGetHash);
		return CreateFromStreamParams(session, stmResult.siteId, stmResult.cbContent, stmResult.docId, sPChunkedArray, array3, stmResult.bsn, stmResult.partition, startFilling, (guid == Guid.Empty) ? ((Guid?)null) : new Guid?(guid), array4, szAbsLocatorId);
	}

	internal static SPCoordinatedStreamBuffer CreateFromStreamParams(SqlSession session, Guid guidSiteId, int cbContent, Guid docId, SPChunkedArray<byte> rgbContent, byte[] rgbRbsId, long bsn, byte partition, bool bStartFilling, Guid? AbsId, byte[] rgbAbsInfo, string szAbsLocatorId)
	{
		return CreateFromDocParams(null, SPBackgroundFillerManager.Current, SPDiagnosticsState.Current, session, guidSiteId, cbContent, null, docId, null, rgbContent, rgbRbsId, bsn, partition, FileReadChunkSize, bStartFilling, AbsId, rgbAbsInfo, szAbsLocatorId);
	}

	internal static SPCoordinatedStreamBuffer CreateFromDocParams(SPMonitoredScope parentScope, SPBackgroundFillerManager fillerManager, SPDiagnosticsState diagState, SqlSession session, Guid guidSiteId, int cbContent, Guid? parentId, Guid docId, SPFileLevel? level, SPChunkedArray<byte> rgbContent, byte[] rgbRbsId, long bsn, byte partition, int pageSize, bool bStartFilling, Guid? AbsId, byte[] rgbAbsInfo, string szAbsLocatorId)
	{
		SPCoordinatedStreamBuffer sPCoordinatedStreamBuffer = null;
		_ = SPFarm.Local;
		sPCoordinatedStreamBuffer = CreateEmptyRaw(cbContent);
		sPCoordinatedStreamBuffer.SetLength(cbContent);
		if (rgbRbsId != null)
		{
			if (!SqlRemoteBlobsAssembly.Installed)
			{
				ULS.SendTraceTag(963262310u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "File {0} has is stored in SQL remote blob storage, but required software is not on the web front end.", docId);
				throw new Win32Exception(1003);
			}
			SPBackgroundFileFiller bff = new SPBackgroundRemoteBlobFileFiller(parentScope, fillerManager, diagState, pageSize, session, sPCoordinatedStreamBuffer, rgbRbsId);
			bStartFilling = bStartFilling && !SqlRemoteBlobSession.CanOpenStream();
			sPCoordinatedStreamBuffer.RegisterBackgroundFiller(bff, bStartFilling);
		}
		else if (AbsId.HasValue && (rgbContent == null || rgbContent.Length == 0))
		{
			SPBackgroundFileFiller bff2 = new SPBackgroundAbsFileFiller(parentScope, fillerManager, diagState, guidSiteId, cbContent, cbContent, sPCoordinatedStreamBuffer, AbsId.Value, rgbAbsInfo, docId, bsn, szAbsLocatorId);
			sPCoordinatedStreamBuffer.RegisterBackgroundFiller(bff2, bStartFilling);
			ResourceMonitor.AddAbsBlobReads(1uL);
		}
		else
		{
			if (rgbContent.Length > 0)
			{
				sPCoordinatedStreamBuffer.FillFromChunkedByteArray(rgbContent);
			}
			if (cbContent != rgbContent.Length)
			{
				SPBackgroundFileFiller bff3 = new SPBackgroundDocsFileFiller(parentScope, fillerManager, diagState, pageSize, session, sPCoordinatedStreamBuffer, guidSiteId, parentId, docId, level, partition, bsn);
				sPCoordinatedStreamBuffer.RegisterBackgroundFiller(bff3, bStartFilling);
			}
			else if (rgbContent.Length > 0)
			{
				ILockBytes lockBytes = sPCoordinatedStreamBuffer.GetLockBytes();
				lockBytes.SetSize(cbContent);
			}
			ResourceMonitor.AddSqlBlobReads(1uL);
		}
		return sPCoordinatedStreamBuffer;
	}

	public static void WriteStream(SPCoordinatedStreamBuffer csb, SPDatabase database, SPDocumentStreamResult stmResult, ContentStorage cs, SPRbsCollectionId rbsCollId, bool overwrite)
	{
		SPCoordinatedLockBytesBase sPCoordinatedLockBytesBase = (SPCoordinatedLockBytesBase)csb.GetLockBytes();
		using Stream stream = sPCoordinatedLockBytesBase.GetStream();
		WriteStream(stream, database, stmResult.cbContent, stmResult.siteId, stmResult.docId, stmResult.bsn, stmResult.streamId, stmResult.partition, (SPFileStreamType)stmResult.type, (stmResult.expiryUTC == -1) ? ((DateTime?)null) : new DateTime?(new DateTime(stmResult.expiryUTC)), cs, rbsCollId, overwrite);
	}

	public static void WriteStream(SPCoordinatedStreamBuffer csb, SPDatabase database, int cbContent, Guid siteId, Guid docId, long bsn, long streamId, byte partition, SPFileStreamType type, DateTime? expiryUTC, ContentStorage cs, SPRbsCollectionId rbsCollId, bool overwrite)
	{
		SPCoordinatedLockBytesBase sPCoordinatedLockBytesBase = (SPCoordinatedLockBytesBase)csb.GetLockBytes();
		using Stream stream = sPCoordinatedLockBytesBase.GetStream();
		WriteStream(stream, database, cbContent, siteId, docId, bsn, streamId, partition, type, expiryUTC, cs, rbsCollId, overwrite);
	}

	public static void WriteStream(Stream stream, SPDatabase database, int cbContent, Guid siteId, Guid docId, long bsn, long streamId, byte partition, SPFileStreamType type, DateTime? expiryUTC, ContentStorage cs, SPRbsCollectionId rbsCollId, bool overwrite)
	{
		bool bRemote = false;
		WriteRemote(rbsCollId, database.Id, stream, cs, out bRemote, out var binaryId);
		SPStoredProceduresContent.tvpStreamData StreamData;
		SPStoredProceduresContent.tvpBSNMetadata2 BSNData;
		if (bRemote)
		{
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_WriteStreams(siteId, docId, partition, out StreamData, out BSNData, !overwrite, overwrite))
			{
				StreamData.Add(bsn, null, 0L, cbContent, binaryId);
				BSNData.Add(Guid.Empty, partition, bsn, streamId, (byte)type, cbContent, expiryUTC);
				database.SqlSession.ExecuteNonQuery(sPSqlCommand);
				if (sPSqlCommand.ReturnValue != 0)
				{
					throw new Win32Exception(sPSqlCommand.ReturnValue);
				}
				return;
			}
		}
		stream.Position = 0L;
		long num = cbContent;
		long num2 = 0L;
		do
		{
			int num3 = 0;
			bool flag = num == cbContent;
			SPStoredProceduresContent.tvpStreamData StreamData2;
			SPStoredProceduresContent.tvpBSNMetadata2 BSNData2;
			using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_WriteStreams(siteId, docId, partition, out StreamData2, out BSNData2, !overwrite && flag, overwrite && flag);
			if (flag)
			{
				BSNData2.Add(Guid.Empty, partition, bsn, streamId, (byte)type, cbContent, expiryUTC);
			}
			int num4;
			do
			{
				byte[] array = new byte[64320];
				num4 = stream.Read(array, 0, array.Length);
				Array.Resize(ref array, num4);
				StreamData2.Add(bsn, array, num2, num4, null);
				num -= num4;
				num2 += num4;
				num3 += num4;
			}
			while (num3 < LargestMemoryBufferedFile && num4 > 0 && num > 0);
			database.SqlSession.ExecuteNonQuery(sPSqlCommand2);
			if (sPSqlCommand2.ReturnValue != 0)
			{
				throw new Win32Exception(sPSqlCommand2.ReturnValue);
			}
		}
		while (num > 0);
	}

	private unsafe static SPCoordinatedStreamBuffer CreateFromStaticRaw(byte* data, uint cb)
	{
		return new SPCoordinatedStreamBufferOnNativeMemory(data, (int)cb);
	}

	public unsafe ISPCoordinatedStreamBuffer CreateFromStatic(byte* data, uint cb)
	{
		return CreateFromStaticRaw(data, cb);
	}

	internal static void RecordMemoryAllocation(long size)
	{
		if (size != 0)
		{
			object obj = SPThreadContext.Get("TotalCoordinatedStreamBufferAllocation");
			long num = ((obj != null) ? ((long)obj + size) : size);
			SPThreadContext.Set("TotalCoordinatedStreamBufferAllocation", num);
		}
	}

	internal static long CurrentMemoryAllocation()
	{
		object obj = SPThreadContext.Get("TotalCoordinatedStreamBufferAllocation");
		if (obj == null)
		{
			return 0L;
		}
		return (long)obj;
	}

	internal static SPCoordinatedStreamBuffer CreateEmptyRaw(long cbHint)
	{
		if (CurrentMemoryAllocation() + cbHint < LargestMemoryBufferedFile)
		{
			return new SPCoordinatedStreamBufferOnMemory((int)cbHint);
		}
		return new SPCoordinatedStreamBufferOnFile(cbHint);
	}

	public ISPCoordinatedStreamBuffer CreateEmpty(long cbHint)
	{
		return CreateEmptyRaw(cbHint);
	}

	public static void WriteRemote(SPRbsCollectionId rbsCollectionId, Guid databaseId, Stream data, ContentStorage contentStorage, out bool bRemote, out byte[] binaryId)
	{
		if ((contentStorage == ContentStorage.Rbs || contentStorage == ContentStorage.AutoDetect) && StoreRbs(rbsCollectionId, databaseId, data, out binaryId))
		{
			bRemote = true;
			return;
		}
		binaryId = null;
		bRemote = false;
	}

	public static void WriteRemote(SPRbsCollectionId rbsCollectionId, Guid databaseId, ILockBytes ilb, ContentStorage contentStorage, out bool bRemote, out byte[] binaryId)
	{
		if ((contentStorage == ContentStorage.Rbs || contentStorage == ContentStorage.AutoDetect) && StoreRbs(rbsCollectionId, databaseId, ilb, out binaryId))
		{
			bRemote = true;
			return;
		}
		binaryId = null;
		bRemote = false;
	}

	private static bool StoreRbs(SPRbsCollectionId rbsCollectionId, Guid databaseId, ILockBytes ilb, out byte[] binaryId)
	{
		Stream stream;
		if (ilb is SPCoordinatedLockBytesBase sPCoordinatedLockBytesBase)
		{
			stream = sPCoordinatedLockBytesBase.GetStream();
		}
		else
		{
			CobaltStream cobaltStream = ilb as CobaltStream;
			stream = cobaltStream.GetStream();
		}
		return StoreRbs(rbsCollectionId, databaseId, stream, out binaryId);
	}

	private static bool StoreRbs(SPRbsCollectionId rbsCollectionId, Guid databaseId, Stream stream, out byte[] binaryId)
	{
		SPFarm local = SPFarm.Local;
		SPContentDatabase sPContentDatabase = (SPContentDatabase)local.GetObject(databaseId);
		if (sPContentDatabase == null)
		{
			ULS.SendTraceTag(4523026u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid databaseId ({0}) passed to StoreRbs. Assuming RBS not enabled.", databaseId);
			binaryId = null;
			return false;
		}
		SPRemoteBlobStorageSettings rbss = sPContentDatabase.RemoteBlobStorageSettings;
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
		SqlRemoteBlobSession rbs = new SqlRemoteBlobSession(sPContentDatabase.SqlSession);
		byte[] rbsid = null;
		if (!rbsCollectionId.Valid)
		{
			ULS.SendTraceTag(1832350260u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid rbsCollectionId passed to StoreRbs on upgraded database (version {0}).", sPContentDatabase.SchemaVersion.ToString());
			rbsCollectionId = rbss.RbsCollectionId;
		}
		SecurityContext.RunAsProcess(delegate
		{
			rbsid = rbs.StoreStreamInBlob(rbsCollectionId.Id, rbss.ActiveProviderName, stream);
		});
		binaryId = rbsid;
		return true;
	}
}
