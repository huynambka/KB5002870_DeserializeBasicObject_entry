using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPSiteStreamBackup
{
	private static readonly Guid EnableChecksumKillSwitchGuid = new Guid("E93DC0BB-B793-4A9F-963E-7C442FE745D7");

	private static readonly Guid EnableUseBulkCopyKillSwitchGuid = new Guid("A4177E36-5014-45E9-88B1-9E2AD09B47DA");

	private static int BulkCopyBatchSize = 1000;

	private static int FileReadChunkSize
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

	internal static void Backup(SPContentDatabase cdb, Guid siteId, bool keepABSId, BinaryWriter bw)
	{
		using SPMonitoredScope sPMonitoredScope = (SPMonitoredScope)SPMonitoredScopeFactory.Create(374291u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "SPSiteStream Backup", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new SPExecutionTimeCounter(300000u));
		Guid value = Guid.Empty;
		byte value2 = 0;
		long value3 = 0L;
		long num = 0L;
		long num2 = 0L;
		DateTime utcNow = DateTime.UtcNow;
		while (true)
		{
			int num3 = 0;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetStreamsForSitePaged(FileReadChunkSize, 10, siteId, value, value2, value3, true, true, true);
			using (SqlDataReader sqlDataReader = cdb.SqlSession.ExecuteReader(sPSqlCommand))
			{
				while (sqlDataReader.Read())
				{
					num3++;
					value3 = (long)sqlDataReader[4];
					value = (Guid)sqlDataReader[1];
					value2 = (byte)sqlDataReader[3];
					Guid? guid = null;
					byte[] array = null;
					string text = "F";
					if (sqlDataReader.FieldCount > 10)
					{
						object obj = sqlDataReader[10];
						guid = ((obj is DBNull) ? ((Guid?)null) : ((Guid?)obj));
						object obj2 = sqlDataReader[11];
						if (obj2 is DBNull)
						{
							array = null;
						}
						else
						{
							array = obj2 as byte[];
							if (array == null)
							{
								array = ((SPChunkedArray<byte>)obj2).ToArray();
							}
						}
					}
					if (sqlDataReader.FieldCount > 13)
					{
						object obj3 = sqlDataReader[13];
						text = ((obj3 is DBNull) ? text : ((string)obj3));
					}
					if (!guid.HasValue || !keepABSId)
					{
						num2++;
						bw.Write((byte)1);
						BackupSqlDataToBinaryWriter(sqlDataReader, cdb, bw);
					}
					else if (!SPKillSwitch.IsActivated(new Guid("76e2f9a3-f083-46da-8b24-1e5d6a67ca4f"), "10/11/2017", "AbsLocatorIdInSiteBackups"))
					{
						bw.Write((byte)3);
						BackupSqlDataWithABSIdAndLocatorToBinaryWriter(sqlDataReader, guid.Value, array, text, cdb, bw);
					}
					else
					{
						bw.Write((byte)2);
						BackupSqlDataWithABSIdToBinaryWriter(sqlDataReader, guid.Value, array, cdb, bw);
					}
				}
			}
			num += num3;
			if (num3 == 0)
			{
				break;
			}
		}
		bw.Write((byte)0);
		try
		{
			SPSiteBackupMonitor monitorRecursive = sPMonitoredScope.GetMonitorRecursive<SPSiteBackupMonitor>();
			if (monitorRecursive != null)
			{
				monitorRecursive.StreamBackupTimeMs = (long)(DateTime.UtcNow - utcNow).TotalMilliseconds;
				monitorRecursive.TotalStreamCount = num;
				monitorRecursive.NullAbsIdStreamCount = num2;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25290826u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception thrown while logging site stream backup monitor: {0}", ex.ToString());
		}
	}

	private static void BackupSqlDataToBinaryWriter(SqlDataReader dr, SPContentDatabase cdb, BinaryWriter bw)
	{
		SPDocumentStreamResult stmResult;
		SPCoordinatedStreamBuffer sPCoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateFromStreamRowset(cdb.SqlSession, dr, startFilling: true, out stmResult);
		bw.Write(stmResult.cbContent);
		bw.Write(stmResult.docId.ToByteArray());
		bw.Write(stmResult.bsn);
		bw.Write(stmResult.streamId);
		bw.Write(stmResult.partition);
		bw.Write(stmResult.type);
		bw.Write(stmResult.expiryUTC);
		using (Stream stm = sPCoordinatedStreamBuffer.GetStream())
		{
			CopyStreamToWriter(bw, stm);
		}
		sPCoordinatedStreamBuffer.Shutdown();
	}

	private static void BackupSqlDataWithABSIdToBinaryWriter(SqlDataReader streamRow, Guid guidAbsId, byte[] rgbAbsInfo, SPContentDatabase cdb, BinaryWriter bw)
	{
		bw.Write((int)streamRow[7]);
		bw.Write(((Guid)streamRow[1]).ToByteArray());
		bw.Write((long)streamRow[4]);
		object obj = streamRow[5];
		if (obj is DBNull)
		{
			bw.Write(-1L);
		}
		else
		{
			bw.Write((long)obj);
		}
		bw.Write((byte)streamRow[3]);
		bw.Write((byte)streamRow[6]);
		object obj2 = streamRow[0];
		if (obj2 is DBNull)
		{
			bw.Write(-1L);
		}
		else
		{
			bw.Write(((DateTime)obj2).Ticks);
		}
		bw.Write(guidAbsId.ToByteArray());
		if (rgbAbsInfo == null)
		{
			bw.Write(0);
			ULS.SendTraceTag(25179343u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "We found a null ABSInfo in the backup stream in database {0}", cdb.Name);
			AbsHostServices.Instance.RaiseEscalation("AbsSiteBackupHasNullAbsInfo", "Backup has null ABSInfo", "We found a null AbsInfo during site backup");
		}
		else
		{
			bw.Write(rgbAbsInfo.Length);
			bw.Write(rgbAbsInfo);
		}
	}

	private static void BackupSqlDataWithABSIdAndLocatorToBinaryWriter(SqlDataReader streamRow, Guid guidAbsId, byte[] rgbAbsInfo, string sAbsLocatorId, SPContentDatabase cdb, BinaryWriter bw)
	{
		bw.Write((int)streamRow[7]);
		bw.Write(((Guid)streamRow[1]).ToByteArray());
		bw.Write((long)streamRow[4]);
		object obj = streamRow[5];
		if (obj is DBNull)
		{
			bw.Write(-1L);
		}
		else
		{
			bw.Write((long)obj);
		}
		bw.Write((byte)streamRow[3]);
		bw.Write((byte)streamRow[6]);
		object obj2 = streamRow[0];
		if (obj2 is DBNull)
		{
			bw.Write(-1L);
		}
		else
		{
			bw.Write(((DateTime)obj2).Ticks);
		}
		bw.Write(guidAbsId.ToByteArray());
		if (rgbAbsInfo == null)
		{
			bw.Write(0);
			ULS.SendTraceTag(25179344u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "We found a null ABSInfo in the backup stream in database {0}", cdb.Name);
			AbsHostServices.Instance.RaiseEscalation("AbsSiteBackupHasNullAbsInfo", "Backup has null ABSInfo", "We found a null AbsInfo during site backup");
		}
		else
		{
			bw.Write(rgbAbsInfo.Length);
			bw.Write(rgbAbsInfo);
		}
		bw.Write(sAbsLocatorId);
	}

	internal static void Restore(SPContentDatabase cdb, Guid siteId, Guid SiteIdFromBackupFile, SeekableBinaryReader br)
	{
		Restore(cdb, siteId, SiteIdFromBackupFile, br, null, useBulkCopy: false);
	}

	internal static void Restore(SPContentDatabase cdb, Guid siteId, Guid SiteIdFromBackupFile, SeekableBinaryReader br, SqlSession sqlSess, bool useBulkCopy)
	{
		using SPMonitoredScope sPMonitoredScope = (SPMonitoredScope)SPMonitoredScopeFactory.Create(1701589618u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "SPSiteStream Restore", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new SPExecutionTimeCounter(300000u));
		long num = 0L;
		DateTime utcNow = DateTime.UtcNow;
		SPRbsCollectionId rbsCollectionId = EnsureSiteRbsCollection(cdb, siteId, fForce: false);
		long num2 = 0L;
		int num3 = 0;
		DataTable dataTable = null;
		List<SqlBulkCopyColumnMapping> list = null;
		if (SPKillSwitch.IsActivated(EnableUseBulkCopyKillSwitchGuid, "12/08/2017", "EnableUseBulkCopyKillSwitch"))
		{
			useBulkCopy = false;
		}
		if (useBulkCopy)
		{
			list = new List<SqlBulkCopyColumnMapping>();
			dataTable = new DataTable();
			DataColumn[] array = new DataColumn[10]
			{
				new DataColumn("DocId", typeof(Guid)),
				new DataColumn("SiteId", typeof(Guid)),
				new DataColumn("Partition", typeof(byte)),
				new DataColumn("BSN", typeof(long)),
				new DataColumn("Size", typeof(int)),
				new DataColumn("Type", typeof(byte)),
				new DataColumn("ExpirationUTC", typeof(DateTime)),
				new DataColumn("ABSId", typeof(Guid)),
				new DataColumn("ABSInfo", typeof(byte[])),
				new DataColumn("ABSLocatorId", typeof(string))
			};
			dataTable.Columns.AddRange(array);
			DataColumn[] array2 = array;
			foreach (DataColumn dataColumn in array2)
			{
				list.Add(new SqlBulkCopyColumnMapping(dataColumn.ColumnName, dataColumn.ColumnName));
			}
		}
		while (true)
		{
			SPStreamRecordType sPStreamRecordType = (SPStreamRecordType)br.ReadByte();
			if (sPStreamRecordType == SPStreamRecordType.End)
			{
				break;
			}
			num++;
			if (!useBulkCopy)
			{
				switch (sPStreamRecordType)
				{
				case SPStreamRecordType.DocStream:
					RestoreSqlDataFromSeekableBinaryReaderForDocStreams(br, cdb, siteId, rbsCollectionId);
					break;
				case SPStreamRecordType.DocStreamWithABSId:
					RestoreSqlAbsDataFromSeekableBinaryReaderForDocStreams(br, cdb, siteId, SiteIdFromBackupFile);
					break;
				case SPStreamRecordType.DocStreamWithABSIdAndLocatorId:
					RestoreSqlAbsDataAndLocatorFromSeekableBinaryReaderForDocStreams(br, cdb, siteId, SiteIdFromBackupFile);
					break;
				default:
					ULS.SendTraceTag(5834309u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Invalid stream record {0}.", sPStreamRecordType);
					break;
				}
				continue;
			}
			if (num3 == BulkCopyBatchSize || (sPStreamRecordType == SPStreamRecordType.DocStream && num3 > 0))
			{
				ULS.SendTraceTag(33907649u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPSiteStreamBackup-Restore] ExecuteBulkCopy: batch {0} , total {1}", num3, num2);
				num3 = 0;
				sqlSess.ExecuteBulkCopy(dataTable, "[dbo].[DocStreams]", list.ToArray(), SqlBulkCopyOptions.KeepNulls);
				dataTable.Rows.Clear();
				dataTable.AcceptChanges();
			}
			switch (sPStreamRecordType)
			{
			case SPStreamRecordType.DocStream:
				RestoreSqlDataFromSeekableBinaryReaderForDocStreams(br, cdb, siteId, rbsCollectionId);
				break;
			case SPStreamRecordType.DocStreamWithABSId:
			case SPStreamRecordType.DocStreamWithABSIdAndLocatorId:
			{
				DataRow dataRow = dataTable.NewRow();
				ReadSqlAbsDataFromSeekableBinaryReaderForDocStreams(br, cdb, siteId, SiteIdFromBackupFile, sPStreamRecordType, dataRow);
				dataTable.Rows.Add(dataRow);
				num3++;
				num2++;
				break;
			}
			default:
				ULS.SendTraceTag(33907650u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Invalid stream record {0}.", sPStreamRecordType);
				break;
			}
		}
		if (useBulkCopy && num3 > 0)
		{
			sqlSess.ExecuteBulkCopy(dataTable, "[dbo].[DocStreams]", list.ToArray(), SqlBulkCopyOptions.KeepNulls);
			dataTable.Rows.Clear();
			dataTable.AcceptChanges();
			ULS.SendTraceTag(33907651u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPSiteStreamBackup-Restore] Last ExecuteBulkCopy: batch {0} , total {1}", num3, num2);
		}
		if (useBulkCopy && num2 > 0 && !SPKillSwitch.IsActivated(EnableChecksumKillSwitchGuid, "12/16/2017", "EnableChecksumKillSwitch"))
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.Parameters.Add(new SqlParameter("@SiteId", siteId));
			string text = (sqlCommand.CommandText = "\r\nSELECT\r\n    checksum_agg(binary_checksum(*)) as checksum\r\nFROM\r\n    [dbo].[docstreams]\r\nWHERE\r\n    SiteId = @SiteId\r\n");
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandTimeout = 0;
			int num4 = Convert.ToInt32(sqlSess.ExecuteScalar(sqlCommand), CultureInfo.InvariantCulture);
			ULS.SendTraceTag(33907652u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPSiteStreamBackup-Restore] Checksum of [DocStreams] table on partKey {0}: {1}, query: {2}.", siteId, num4, text);
		}
		try
		{
			SPSiteRestoreMonitor monitorRecursive = sPMonitoredScope.GetMonitorRecursive<SPSiteRestoreMonitor>();
			if (monitorRecursive != null)
			{
				monitorRecursive.StreamRestoreTimeMs = (long)(DateTime.UtcNow - utcNow).TotalMilliseconds;
				monitorRecursive.TotalStreamCount = num;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25290827u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception thrown while logging site stream restore monitor: {0}", ex.ToString());
		}
	}

	private static void RestoreSqlDataFromSeekableBinaryReaderForDocStreams(SeekableBinaryReader br, SPContentDatabase cdb, Guid siteId, SPRbsCollectionId rbsCollectionId)
	{
		int num = br.ReadInt32();
		Guid guid = new Guid(br.ReadBytes(16));
		long num2 = br.ReadInt64();
		long streamId = br.ReadInt64();
		byte b = br.ReadByte();
		SPFileStreamType type = (SPFileStreamType)br.ReadByte();
		long num3 = br.ReadInt64();
		DateTime? expiryUTC = ((num3 != -1) ? new DateTime?(new DateTime(num3)) : ((DateTime?)null));
		try
		{
			SPCoordinatedStreamBuffer sPCoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateEmptyRaw(num);
			sPCoordinatedStreamBuffer.SetFullFileFilled();
			using (Stream stm = sPCoordinatedStreamBuffer.GetStream())
			{
				CopyReaderToStream(stm, br, num);
				SPCoordinatedStreamBufferFactory.WriteStream(sPCoordinatedStreamBuffer, cdb, num, siteId, guid, num2, streamId, b, type, expiryUTC, ContentStorage.AutoDetect, rbsCollectionId, overwrite: false);
			}
			sPCoordinatedStreamBuffer.Shutdown();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5834310u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not deserialize or write stream (SiteId={0}, DocId={1}, Partition={2}, BSN={3}) {4}.", siteId, guid, b, num2, ex);
			throw;
		}
	}

	private static void RestoreSqlAbsDataFromSeekableBinaryReaderForDocStreams(SeekableBinaryReader br, SPContentDatabase cdb, Guid siteId, Guid SiteIdFromBackupFile)
	{
		int value = br.ReadInt32();
		Guid guid = new Guid(br.ReadBytes(16));
		long num = br.ReadInt64();
		br.ReadInt64();
		byte b = br.ReadByte();
		byte value2 = br.ReadByte();
		long num2 = br.ReadInt64();
		DateTime? expiration = ((num2 != -1) ? new DateTime?(new DateTime(num2)) : ((DateTime?)null));
		Guid guid2 = new Guid(br.ReadBytes(16));
		int num3 = br.ReadInt32();
		if (num3 > 0)
		{
			byte[] absInfo = br.ReadBytes(num3);
			if (SiteIdFromBackupFile != siteId)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Restore changed the siteid, yet there are absid info in the backup file.(SiteId={0}, OldSiteId {1}, DocId={2}, Partition={3}, BSN={4}, absId = {5}).", siteId, SiteIdFromBackupFile, guid, b, num, guid2);
				ULS.SendTraceTag(7909858u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
				throw new SPException(text);
			}
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_WriteStreamToABS(siteId, guid, b, num, value, value2, expiration, guid2, absInfo);
			cdb.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "Restore proc_WriteStreamToABS return failure with return value {0} .(SiteId={1}, DocId={2}, Partition={3}, BSN={4}, absId = {5}).", sPSqlCommand.ReturnValue, siteId, guid, b, num, guid2);
				ULS.SendTraceTag(7909859u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text2);
				throw new SPException(text2);
			}
			return;
		}
		string text3 = string.Format(CultureInfo.InvariantCulture, "find empty absinfo for  (SiteId={0}, DocId={1}, Partition={2}, BSN={3}, absId = {4}).", siteId, guid, b, num, guid2);
		ULS.SendTraceTag(7909888u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text3);
		throw new SPException(text3);
	}

	private static void RestoreSqlAbsDataAndLocatorFromSeekableBinaryReaderForDocStreams(SeekableBinaryReader br, SPContentDatabase cdb, Guid siteId, Guid SiteIdFromBackupFile)
	{
		int value = br.ReadInt32();
		Guid guid = new Guid(br.ReadBytes(16));
		long num = br.ReadInt64();
		br.ReadInt64();
		byte b = br.ReadByte();
		byte value2 = br.ReadByte();
		long num2 = br.ReadInt64();
		DateTime? expiration = ((num2 != -1) ? new DateTime?(new DateTime(num2)) : ((DateTime?)null));
		Guid guid2 = new Guid(br.ReadBytes(16));
		int num3 = br.ReadInt32();
		if (num3 > 0)
		{
			byte[] absInfo = br.ReadBytes(num3);
			if (SiteIdFromBackupFile != siteId)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Restore changed the siteid, yet there are absid info in the backup file.(SiteId={0}, OldSiteId {1}, DocId={2}, Partition={3}, BSN={4}, absId = {5}).", siteId, SiteIdFromBackupFile, guid, b, num, guid2);
				ULS.SendTraceTag(25179345u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
				throw new SPException(text);
			}
			string text2 = br.ReadString();
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_WriteStreamToABSWithAbsLocatorId(siteId, guid, b, num, value, value2, expiration, guid2, absInfo, text2);
			cdb.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "Restore proc_WriteStreamToABSWithAbsLocatorId return failure with return value {0} .(SiteId={1}, DocId={2}, Partition={3}, BSN={4}, absId = {5}, absLocatorId = {6}).", sPSqlCommand.ReturnValue, siteId, guid, b, num, guid2, text2);
				ULS.SendTraceTag(25179346u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text3);
				throw new SPException(text3);
			}
			return;
		}
		string text4 = string.Format(CultureInfo.InvariantCulture, "find empty absinfo for  (SiteId={0}, DocId={1}, Partition={2}, BSN={3}, absId = {4}).", siteId, guid, b, num, guid2);
		ULS.SendTraceTag(25179347u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text4);
		throw new SPException(text4);
	}

	private static void ReadSqlAbsDataFromSeekableBinaryReaderForDocStreams(SeekableBinaryReader br, SPContentDatabase cdb, Guid siteId, Guid SiteIdFromBackupFile, SPStreamRecordType str, DataRow dataRow)
	{
		int num = br.ReadInt32();
		Guid guid = new Guid(br.ReadBytes(16));
		long num2 = br.ReadInt64();
		br.ReadInt64();
		byte b = br.ReadByte();
		byte b2 = br.ReadByte();
		dataRow["SiteId"] = siteId;
		dataRow["Size"] = num;
		dataRow["DocId"] = guid;
		dataRow["BSN"] = num2;
		dataRow["Partition"] = b;
		dataRow["Type"] = b2;
		long num3 = br.ReadInt64();
		if (num3 == -1)
		{
			DateTime? dateTime = null;
		}
		else
		{
			DateTime? dateTime = new DateTime(num3);
			dataRow["ExpirationUTC"] = dateTime;
		}
		Guid guid2 = new Guid(br.ReadBytes(16));
		dataRow["ABSId"] = guid2;
		int num4 = br.ReadInt32();
		if (num4 > 0)
		{
			byte[] value = br.ReadBytes(num4);
			dataRow["ABSInfo"] = value;
			if (SiteIdFromBackupFile != siteId)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Restore changed the siteid, yet there are absid info in the backup file.(SiteId={0}, OldSiteId {1}, DocId={2}, Partition={3}, BSN={4}, absId = {5}).", siteId, SiteIdFromBackupFile, guid, b, num2, guid2);
				ULS.SendTraceTag(33907653u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
				throw new SPException(text);
			}
			if (str == SPStreamRecordType.DocStreamWithABSIdAndLocatorId)
			{
				dataRow["ABSLocatorId"] = br.ReadString();
			}
			return;
		}
		string text2 = string.Format(CultureInfo.InvariantCulture, "find empty absinfo for  (SiteId={0}, DocId={1}, Partition={2}, BSN={3}, absId = {4}).", siteId, guid, b, num2, guid2);
		ULS.SendTraceTag(33907654u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text2);
		throw new SPException(text2);
	}

	private static void CopyStreamToWriter(BinaryWriter bw, Stream stm)
	{
		byte[] array = new byte[64320];
		while (true)
		{
			int num = stm.Read(array, 0, array.Length);
			if (num == 0)
			{
				break;
			}
			bw.Write(array, 0, num);
		}
	}

	private static void CopyReaderToStream(Stream stm, SeekableBinaryReader br, long cb)
	{
		while (cb > 0)
		{
			int num = (int)((64320 > cb) ? cb : 64320);
			byte[] array = br.ReadBytes(num);
			if (array.Length < num)
			{
				throw new EndOfStreamException(string.Format(CultureInfo.InvariantCulture, "Expected {0} bytes but read {1}", new object[2] { num, array.Length }));
			}
			cb -= array.Length;
			stm.Write(array, 0, array.Length);
		}
	}

	internal static SPRbsCollectionId EnsureSiteRbsCollection(SPContentDatabase cdb, Guid siteId, bool fForce)
	{
		SPRbsCollectionId result = SPRbsCollectionId.Invalid;
		SPRemoteBlobStorageSettings remoteBlobStorageSettings = cdb.RemoteBlobStorageSettings;
		if (remoteBlobStorageSettings.Enabled || fForce)
		{
			SqlParameter RbsCollectionId;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_EnsureSiteRbsCollection(siteId, fForce, out RbsCollectionId);
			cdb.SqlSession.ExecuteNonQuery(sPSqlCommand);
			int id = (int)RbsCollectionId.Value;
			result = new SPRbsCollectionId(id);
		}
		return result;
	}
}
