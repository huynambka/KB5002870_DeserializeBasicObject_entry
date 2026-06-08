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

namespace Microsoft.SharePoint
{
	// Token: 0x0200167B RID: 5755
	internal class SPSiteStreamBackup
	{
		// Token: 0x17004762 RID: 18274
		// (get) Token: 0x0600E99D RID: 59805 RVA: 0x005B554C File Offset: 0x005B374C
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

		// Token: 0x0600E99E RID: 59806 RVA: 0x005B5574 File Offset: 0x005B3774
		internal static void Backup(SPContentDatabase cdb, Guid siteId, bool keepABSId, BinaryWriter bw)
		{
			using (SPMonitoredScope spmonitoredScope = (SPMonitoredScope)SPMonitoredScopeFactory.Create(374291U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "SPSiteStream Backup", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(300000U)
			}))
			{
				Guid guid = Guid.Empty;
				byte b = 0;
				long num = 0L;
				long num2 = 0L;
				long num3 = 0L;
				DateTime utcNow = DateTime.UtcNow;
				for (;;)
				{
					int num4 = 0;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetStreamsForSitePaged(new int?(SPSiteStreamBackup.FileReadChunkSize), new int?(10), new Guid?(siteId), new Guid?(guid), new byte?(b), new long?(num), new bool?(true), new bool?(true), new bool?(true)))
					{
						using (SqlDataReader sqlDataReader = cdb.SqlSession.ExecuteReader(spsqlCommand))
						{
							while (sqlDataReader.Read())
							{
								num4++;
								num = (long)sqlDataReader[4];
								guid = (Guid)sqlDataReader[1];
								b = (byte)sqlDataReader[3];
								Guid? guid2 = null;
								byte[] array = null;
								string text = "F";
								if (sqlDataReader.FieldCount > 10)
								{
									object obj = sqlDataReader[10];
									guid2 = ((obj is DBNull) ? null : ((Guid?)obj));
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
								if (guid2 == null || !keepABSId)
								{
									num3 += 1L;
									bw.Write(1);
									SPSiteStreamBackup.BackupSqlDataToBinaryWriter(sqlDataReader, cdb, bw);
								}
								else if (!SPKillSwitch.IsActivated(new Guid("76e2f9a3-f083-46da-8b24-1e5d6a67ca4f"), "10/11/2017", "AbsLocatorIdInSiteBackups"))
								{
									bw.Write(3);
									SPSiteStreamBackup.BackupSqlDataWithABSIdAndLocatorToBinaryWriter(sqlDataReader, guid2.Value, array, text, cdb, bw);
								}
								else
								{
									bw.Write(2);
									SPSiteStreamBackup.BackupSqlDataWithABSIdToBinaryWriter(sqlDataReader, guid2.Value, array, cdb, bw);
								}
							}
						}
						num2 += (long)num4;
						if (num4 != 0)
						{
							continue;
						}
					}
					break;
				}
				bw.Write(0);
				try
				{
					SPSiteBackupMonitor monitorRecursive = spmonitoredScope.GetMonitorRecursive<SPSiteBackupMonitor>();
					if (monitorRecursive != null)
					{
						monitorRecursive.StreamBackupTimeMs = (long)(DateTime.UtcNow - utcNow).TotalMilliseconds;
						monitorRecursive.TotalStreamCount = num2;
						monitorRecursive.NullAbsIdStreamCount = num3;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25290826U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception thrown while logging site stream backup monitor: {0}", new object[] { ex.ToString() });
				}
			}
		}

		// Token: 0x0600E99F RID: 59807 RVA: 0x005B5898 File Offset: 0x005B3A98
		private static void BackupSqlDataToBinaryWriter(SqlDataReader dr, SPContentDatabase cdb, BinaryWriter bw)
		{
			SPDocumentStreamResult spdocumentStreamResult;
			SPCoordinatedStreamBuffer spcoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateFromStreamRowset(cdb.SqlSession, dr, true, out spdocumentStreamResult);
			bw.Write(spdocumentStreamResult.cbContent);
			bw.Write(spdocumentStreamResult.docId.ToByteArray());
			bw.Write(spdocumentStreamResult.bsn);
			bw.Write(spdocumentStreamResult.streamId);
			bw.Write(spdocumentStreamResult.partition);
			bw.Write(spdocumentStreamResult.type);
			bw.Write(spdocumentStreamResult.expiryUTC);
			using (Stream stream = spcoordinatedStreamBuffer.GetStream())
			{
				SPSiteStreamBackup.CopyStreamToWriter(bw, stream);
			}
			spcoordinatedStreamBuffer.Shutdown();
		}

		// Token: 0x0600E9A0 RID: 59808 RVA: 0x005B5948 File Offset: 0x005B3B48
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
				ULS.SendTraceTag(25179343U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "We found a null ABSInfo in the backup stream in database {0}", new object[] { cdb.Name });
				AbsHostServices.Instance.RaiseEscalation("AbsSiteBackupHasNullAbsInfo", "Backup has null ABSInfo", "We found a null AbsInfo during site backup");
				return;
			}
			bw.Write(rgbAbsInfo.Length);
			bw.Write(rgbAbsInfo);
		}

		// Token: 0x0600E9A1 RID: 59809 RVA: 0x005B5A84 File Offset: 0x005B3C84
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
				ULS.SendTraceTag(25179344U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "We found a null ABSInfo in the backup stream in database {0}", new object[] { cdb.Name });
				AbsHostServices.Instance.RaiseEscalation("AbsSiteBackupHasNullAbsInfo", "Backup has null ABSInfo", "We found a null AbsInfo during site backup");
			}
			else
			{
				bw.Write(rgbAbsInfo.Length);
				bw.Write(rgbAbsInfo);
			}
			bw.Write(sAbsLocatorId);
		}

		// Token: 0x0600E9A2 RID: 59810 RVA: 0x005B5BC9 File Offset: 0x005B3DC9
		internal static void Restore(SPContentDatabase cdb, Guid siteId, Guid SiteIdFromBackupFile, SeekableBinaryReader br)
		{
			SPSiteStreamBackup.Restore(cdb, siteId, SiteIdFromBackupFile, br, null, false);
		}

		// Token: 0x0600E9A3 RID: 59811 RVA: 0x005B5BD8 File Offset: 0x005B3DD8
		internal static void Restore(SPContentDatabase cdb, Guid siteId, Guid SiteIdFromBackupFile, SeekableBinaryReader br, SqlSession sqlSess, bool useBulkCopy)
		{
			using (SPMonitoredScope spmonitoredScope = (SPMonitoredScope)SPMonitoredScopeFactory.Create(1701589618U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "SPSiteStream Restore", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(300000U)
			}))
			{
				long num = 0L;
				DateTime utcNow = DateTime.UtcNow;
				SPRbsCollectionId sprbsCollectionId = SPSiteStreamBackup.EnsureSiteRbsCollection(cdb, siteId, false);
				long num2 = 0L;
				int num3 = 0;
				DataTable dataTable = null;
				List<SqlBulkCopyColumnMapping> list = null;
				if (SPKillSwitch.IsActivated(SPSiteStreamBackup.EnableUseBulkCopyKillSwitchGuid, "12/08/2017", "EnableUseBulkCopyKillSwitch"))
				{
					useBulkCopy = false;
				}
				if (useBulkCopy)
				{
					list = new List<SqlBulkCopyColumnMapping>();
					dataTable = new DataTable();
					DataColumn[] array = new DataColumn[]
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
					foreach (DataColumn dataColumn in array)
					{
						list.Add(new SqlBulkCopyColumnMapping(dataColumn.ColumnName, dataColumn.ColumnName));
					}
				}
				for (;;)
				{
					SPStreamRecordType spstreamRecordType = (SPStreamRecordType)br.ReadByte();
					if (spstreamRecordType == SPStreamRecordType.End)
					{
						break;
					}
					num += 1L;
					if (!useBulkCopy)
					{
						switch (spstreamRecordType)
						{
						case SPStreamRecordType.DocStream:
							SPSiteStreamBackup.RestoreSqlDataFromSeekableBinaryReaderForDocStreams(br, cdb, siteId, sprbsCollectionId);
							break;
						case SPStreamRecordType.DocStreamWithABSId:
							SPSiteStreamBackup.RestoreSqlAbsDataFromSeekableBinaryReaderForDocStreams(br, cdb, siteId, SiteIdFromBackupFile);
							break;
						case SPStreamRecordType.DocStreamWithABSIdAndLocatorId:
							SPSiteStreamBackup.RestoreSqlAbsDataAndLocatorFromSeekableBinaryReaderForDocStreams(br, cdb, siteId, SiteIdFromBackupFile);
							break;
						default:
							ULS.SendTraceTag(5834309U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Invalid stream record {0}.", new object[] { spstreamRecordType });
							break;
						}
					}
					else
					{
						if (num3 == SPSiteStreamBackup.BulkCopyBatchSize || (spstreamRecordType == SPStreamRecordType.DocStream && num3 > 0))
						{
							ULS.SendTraceTag(33907649U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPSiteStreamBackup-Restore] ExecuteBulkCopy: batch {0} , total {1}", new object[] { num3, num2 });
							num3 = 0;
							sqlSess.ExecuteBulkCopy(dataTable, "[dbo].[DocStreams]", list.ToArray(), SqlBulkCopyOptions.KeepNulls);
							dataTable.Rows.Clear();
							dataTable.AcceptChanges();
						}
						switch (spstreamRecordType)
						{
						case SPStreamRecordType.DocStream:
							SPSiteStreamBackup.RestoreSqlDataFromSeekableBinaryReaderForDocStreams(br, cdb, siteId, sprbsCollectionId);
							break;
						case SPStreamRecordType.DocStreamWithABSId:
						case SPStreamRecordType.DocStreamWithABSIdAndLocatorId:
						{
							DataRow dataRow = dataTable.NewRow();
							SPSiteStreamBackup.ReadSqlAbsDataFromSeekableBinaryReaderForDocStreams(br, cdb, siteId, SiteIdFromBackupFile, spstreamRecordType, dataRow);
							dataTable.Rows.Add(dataRow);
							num3++;
							num2 += 1L;
							break;
						}
						default:
							ULS.SendTraceTag(33907650U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Invalid stream record {0}.", new object[] { spstreamRecordType });
							break;
						}
					}
				}
				if (useBulkCopy && num3 > 0)
				{
					sqlSess.ExecuteBulkCopy(dataTable, "[dbo].[DocStreams]", list.ToArray(), SqlBulkCopyOptions.KeepNulls);
					dataTable.Rows.Clear();
					dataTable.AcceptChanges();
					ULS.SendTraceTag(33907651U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPSiteStreamBackup-Restore] Last ExecuteBulkCopy: batch {0} , total {1}", new object[] { num3, num2 });
				}
				if (useBulkCopy && num2 > 0L && !SPKillSwitch.IsActivated(SPSiteStreamBackup.EnableChecksumKillSwitchGuid, "12/16/2017", "EnableChecksumKillSwitch"))
				{
					using (SqlCommand sqlCommand = new SqlCommand())
					{
						sqlCommand.Parameters.Add(new SqlParameter("@SiteId", siteId));
						string text = "\r\nSELECT\r\n    checksum_agg(binary_checksum(*)) as checksum\r\nFROM\r\n    [dbo].[docstreams]\r\nWHERE\r\n    SiteId = @SiteId\r\n";
						sqlCommand.CommandText = text;
						sqlCommand.CommandType = CommandType.Text;
						sqlCommand.CommandTimeout = 0;
						int num4 = Convert.ToInt32(sqlSess.ExecuteScalar(sqlCommand), CultureInfo.InvariantCulture);
						ULS.SendTraceTag(33907652U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPSiteStreamBackup-Restore] Checksum of [DocStreams] table on partKey {0}: {1}, query: {2}.", new object[] { siteId, num4, text });
					}
				}
				try
				{
					SPSiteRestoreMonitor monitorRecursive = spmonitoredScope.GetMonitorRecursive<SPSiteRestoreMonitor>();
					if (monitorRecursive != null)
					{
						monitorRecursive.StreamRestoreTimeMs = (long)(DateTime.UtcNow - utcNow).TotalMilliseconds;
						monitorRecursive.TotalStreamCount = num;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25290827U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception thrown while logging site stream restore monitor: {0}", new object[] { ex.ToString() });
				}
			}
		}

		// Token: 0x0600E9A4 RID: 59812 RVA: 0x005B6120 File Offset: 0x005B4320
		private static void RestoreSqlDataFromSeekableBinaryReaderForDocStreams(SeekableBinaryReader br, SPContentDatabase cdb, Guid siteId, SPRbsCollectionId rbsCollectionId)
		{
			int num = br.ReadInt32();
			Guid guid = new Guid(br.ReadBytes(16));
			long num2 = br.ReadInt64();
			long num3 = br.ReadInt64();
			byte b = br.ReadByte();
			SPFileStreamType spfileStreamType = (SPFileStreamType)br.ReadByte();
			long num4 = br.ReadInt64();
			DateTime? dateTime;
			if (num4 == -1L)
			{
				dateTime = null;
			}
			else
			{
				dateTime = new DateTime?(new DateTime(num4));
			}
			try
			{
				SPCoordinatedStreamBuffer spcoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateEmptyRaw((long)num);
				spcoordinatedStreamBuffer.SetFullFileFilled();
				using (Stream stream = spcoordinatedStreamBuffer.GetStream())
				{
					SPSiteStreamBackup.CopyReaderToStream(stream, br, (long)num);
					SPCoordinatedStreamBufferFactory.WriteStream(spcoordinatedStreamBuffer, cdb, num, siteId, guid, num2, num3, b, spfileStreamType, dateTime, ContentStorage.AutoDetect, rbsCollectionId, false);
				}
				spcoordinatedStreamBuffer.Shutdown();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5834310U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not deserialize or write stream (SiteId={0}, DocId={1}, Partition={2}, BSN={3}) {4}.", new object[] { siteId, guid, b, num2, ex });
				throw;
			}
		}

		// Token: 0x0600E9A5 RID: 59813 RVA: 0x005B6248 File Offset: 0x005B4448
		private static void RestoreSqlAbsDataFromSeekableBinaryReaderForDocStreams(SeekableBinaryReader br, SPContentDatabase cdb, Guid siteId, Guid SiteIdFromBackupFile)
		{
			int num = br.ReadInt32();
			Guid guid = new Guid(br.ReadBytes(16));
			long num2 = br.ReadInt64();
			br.ReadInt64();
			byte b = br.ReadByte();
			byte b2 = br.ReadByte();
			long num3 = br.ReadInt64();
			DateTime? dateTime;
			if (num3 == -1L)
			{
				dateTime = null;
			}
			else
			{
				dateTime = new DateTime?(new DateTime(num3));
			}
			Guid guid2 = new Guid(br.ReadBytes(16));
			int num4 = br.ReadInt32();
			if (num4 > 0)
			{
				byte[] array = br.ReadBytes(num4);
				if (SiteIdFromBackupFile != siteId)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Restore changed the siteid, yet there are absid info in the backup file.(SiteId={0}, OldSiteId {1}, DocId={2}, Partition={3}, BSN={4}, absId = {5}).", new object[] { siteId, SiteIdFromBackupFile, guid, b, num2, guid2 });
					ULS.SendTraceTag(7909858U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
					throw new SPException(text);
				}
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_WriteStreamToABS(new Guid?(siteId), new Guid?(guid), new byte?(b), new long?(num2), new int?(num), new byte?(b2), dateTime, new Guid?(guid2), array))
				{
					cdb.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue != 0)
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "Restore proc_WriteStreamToABS return failure with return value {0} .(SiteId={1}, DocId={2}, Partition={3}, BSN={4}, absId = {5}).", new object[] { spsqlCommand.ReturnValue, siteId, guid, b, num2, guid2 });
						ULS.SendTraceTag(7909859U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text2);
						throw new SPException(text2);
					}
					return;
				}
			}
			string text3 = string.Format(CultureInfo.InvariantCulture, "find empty absinfo for  (SiteId={0}, DocId={1}, Partition={2}, BSN={3}, absId = {4}).", new object[] { siteId, guid, b, num2, guid2 });
			ULS.SendTraceTag(7909888U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text3);
			throw new SPException(text3);
		}

		// Token: 0x0600E9A6 RID: 59814 RVA: 0x005B64A8 File Offset: 0x005B46A8
		private static void RestoreSqlAbsDataAndLocatorFromSeekableBinaryReaderForDocStreams(SeekableBinaryReader br, SPContentDatabase cdb, Guid siteId, Guid SiteIdFromBackupFile)
		{
			int num = br.ReadInt32();
			Guid guid = new Guid(br.ReadBytes(16));
			long num2 = br.ReadInt64();
			br.ReadInt64();
			byte b = br.ReadByte();
			byte b2 = br.ReadByte();
			long num3 = br.ReadInt64();
			DateTime? dateTime;
			if (num3 == -1L)
			{
				dateTime = null;
			}
			else
			{
				dateTime = new DateTime?(new DateTime(num3));
			}
			Guid guid2 = new Guid(br.ReadBytes(16));
			int num4 = br.ReadInt32();
			if (num4 > 0)
			{
				byte[] array = br.ReadBytes(num4);
				if (SiteIdFromBackupFile != siteId)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Restore changed the siteid, yet there are absid info in the backup file.(SiteId={0}, OldSiteId {1}, DocId={2}, Partition={3}, BSN={4}, absId = {5}).", new object[] { siteId, SiteIdFromBackupFile, guid, b, num2, guid2 });
					ULS.SendTraceTag(25179345U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
					throw new SPException(text);
				}
				string text2 = br.ReadString();
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_WriteStreamToABSWithAbsLocatorId(new Guid?(siteId), new Guid?(guid), new byte?(b), new long?(num2), new int?(num), new byte?(b2), dateTime, new Guid?(guid2), array, text2))
				{
					cdb.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue != 0)
					{
						string text3 = string.Format(CultureInfo.InvariantCulture, "Restore proc_WriteStreamToABSWithAbsLocatorId return failure with return value {0} .(SiteId={1}, DocId={2}, Partition={3}, BSN={4}, absId = {5}, absLocatorId = {6}).", new object[] { spsqlCommand.ReturnValue, siteId, guid, b, num2, guid2, text2 });
						ULS.SendTraceTag(25179346U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text3);
						throw new SPException(text3);
					}
					return;
				}
			}
			string text4 = string.Format(CultureInfo.InvariantCulture, "find empty absinfo for  (SiteId={0}, DocId={1}, Partition={2}, BSN={3}, absId = {4}).", new object[] { siteId, guid, b, num2, guid2 });
			ULS.SendTraceTag(25179347U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text4);
			throw new SPException(text4);
		}

		// Token: 0x0600E9A7 RID: 59815 RVA: 0x005B6718 File Offset: 0x005B4918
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
			if (num3 == -1L)
			{
				DateTime? dateTime = null;
			}
			else
			{
				DateTime? dateTime = new DateTime?(new DateTime(num3));
				dataRow["ExpirationUTC"] = dateTime;
			}
			Guid guid2 = new Guid(br.ReadBytes(16));
			dataRow["ABSId"] = guid2;
			int num4 = br.ReadInt32();
			if (num4 <= 0)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "find empty absinfo for  (SiteId={0}, DocId={1}, Partition={2}, BSN={3}, absId = {4}).", new object[] { siteId, guid, b, num2, guid2 });
				ULS.SendTraceTag(33907654U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
				throw new SPException(text);
			}
			byte[] array = br.ReadBytes(num4);
			dataRow["ABSInfo"] = array;
			if (SiteIdFromBackupFile != siteId)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "Restore changed the siteid, yet there are absid info in the backup file.(SiteId={0}, OldSiteId {1}, DocId={2}, Partition={3}, BSN={4}, absId = {5}).", new object[] { siteId, SiteIdFromBackupFile, guid, b, num2, guid2 });
				ULS.SendTraceTag(33907653U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text2);
				throw new SPException(text2);
			}
			if (str == SPStreamRecordType.DocStreamWithABSIdAndLocatorId)
			{
				dataRow["ABSLocatorId"] = br.ReadString();
				return;
			}
		}

		// Token: 0x0600E9A8 RID: 59816 RVA: 0x005B6948 File Offset: 0x005B4B48
		private static void CopyStreamToWriter(BinaryWriter bw, Stream stm)
		{
			byte[] array = new byte[64320];
			for (;;)
			{
				int num = stm.Read(array, 0, array.Length);
				if (num == 0)
				{
					break;
				}
				bw.Write(array, 0, num);
			}
		}

		// Token: 0x0600E9A9 RID: 59817 RVA: 0x005B697C File Offset: 0x005B4B7C
		private static void CopyReaderToStream(Stream stm, SeekableBinaryReader br, long cb)
		{
			while (cb > 0L)
			{
				int num = ((64320L > cb) ? ((int)cb) : 64320);
				byte[] array = br.ReadBytes(num);
				if (array.Length < num)
				{
					throw new EndOfStreamException(string.Format(CultureInfo.InvariantCulture, "Expected {0} bytes but read {1}", new object[] { num, array.Length }));
				}
				cb -= (long)array.Length;
				stm.Write(array, 0, array.Length);
			}
		}

		// Token: 0x0600E9AA RID: 59818 RVA: 0x005B69F8 File Offset: 0x005B4BF8
		internal static SPRbsCollectionId EnsureSiteRbsCollection(SPContentDatabase cdb, Guid siteId, bool fForce)
		{
			SPRbsCollectionId sprbsCollectionId = SPRbsCollectionId.Invalid;
			SPRemoteBlobStorageSettings remoteBlobStorageSettings = cdb.RemoteBlobStorageSettings;
			if (remoteBlobStorageSettings.Enabled || fForce)
			{
				SqlParameter sqlParameter;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_EnsureSiteRbsCollection(new Guid?(siteId), new bool?(fForce), out sqlParameter))
				{
					cdb.SqlSession.ExecuteNonQuery(spsqlCommand);
					int num = (int)sqlParameter.Value;
					sprbsCollectionId = new SPRbsCollectionId(num);
				}
			}
			return sprbsCollectionId;
		}

		// Token: 0x040092C8 RID: 37576
		private static readonly Guid EnableChecksumKillSwitchGuid = new Guid("E93DC0BB-B793-4A9F-963E-7C442FE745D7");

		// Token: 0x040092C9 RID: 37577
		private static readonly Guid EnableUseBulkCopyKillSwitchGuid = new Guid("A4177E36-5014-45E9-88B1-9E2AD09B47DA");

		// Token: 0x040092CA RID: 37578
		private static int BulkCopyBatchSize = 1000;
	}
}
