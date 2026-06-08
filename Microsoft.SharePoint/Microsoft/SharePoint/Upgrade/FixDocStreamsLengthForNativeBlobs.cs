using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031B3 RID: 12723
	[TargetSchemaVersion("16.0.1.0")]
	internal class FixDocStreamsLengthForNativeBlobs : SPContentDatabaseAction2
	{
		// Token: 0x17009D1E RID: 40222
		// (get) Token: 0x0601E6BD RID: 124605 RVA: 0x00A7A2C0 File Offset: 0x00A784C0
		public override string Description
		{
			get
			{
				return "Fix stored size to match actual size for corrupted native streams.";
			}
		}

		// Token: 0x0601E6BE RID: 124606 RVA: 0x00A7A2C7 File Offset: 0x00A784C7
		public override void Upgrade()
		{
			this.FixBadDocs();
			this.FixBadDocVers();
		}

		// Token: 0x0601E6BF RID: 124607 RVA: 0x00A7A2D8 File Offset: 0x00A784D8
		private void FixBadDocs()
		{
			List<Tuple<Guid, Guid, byte>> list = new List<Tuple<Guid, Guid, byte>>();
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make("\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @HistVersion int = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nSELECT\r\n    AD.SiteId, AD.Id, AD.Level\r\nFROM\r\n    TVF_AllDocs_NoLock_ALL() AS AD\r\nCROSS APPLY\r\n    TVF_DocsToStreams_NoLock_SiteDocHistVerLvlPart(AD.SiteId, AD.Id, @HistVersion, AD.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY\r\n    TVF_DocStreams_NoLock_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    AD.HasStream = 1 AND \r\n    AD.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    (DATALENGTH(DS.Content) <> AD.Size OR DATALENGTH(DS.Content) <> DS.Size)\r\nOPTION (FORCE ORDER)\r\n"))
			{
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						list.Add(new Tuple<Guid, Guid, byte>(sqlDataReader.GetGuid(0), sqlDataReader.GetGuid(1), sqlDataReader.GetByte(2)));
					}
				}
			}
			base.Log.DebugTag(3953670U, string.Format(CultureInfo.InvariantCulture, "Found {0} bad AllDocs rows.", new object[] { list.Count }));
			foreach (Tuple<Guid, Guid, byte> tuple in list)
			{
				using (SqlCommand sqlCommand2 = SPSqlCommandFactory.Make("\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @HistVersion int = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nUPDATE \r\n    AD\r\nSET\r\n    AD.Size = DATALENGTH(DS.Content)\r\nFROM\r\n    TVF_AllDocs_Id_Level(@SiteId, @DocId, @Level) AS AD\r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(AD.SiteId, AD.Id, @HistVersion, AD.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    AD.HasStream = 1 AND \r\n    AD.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> AD.Size\r\nOPTION (FORCE ORDER)\r\n\r\nUPDATE \r\n    DS\r\nSET\r\n    DS.Size = DATALENGTH(DS.Content)\r\nFROM\r\n    TVF_AllDocs_Id_Level(@SiteId, @DocId, @Level) AS AD\r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(AD.SiteId, AD.Id, @HistVersion, AD.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    AD.HasStream = 1 AND \r\n    AD.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> DS.Size\r\nOPTION (FORCE ORDER)\r\n"))
				{
					sqlCommand2.Parameters.AddWithValue("@SiteId", tuple.Item1);
					sqlCommand2.Parameters.AddWithValue("@DocId", tuple.Item2);
					sqlCommand2.Parameters.AddWithValue("@Level", tuple.Item3);
					this.SqlSession.ExecuteNonQuery(sqlCommand2);
				}
			}
		}

		// Token: 0x0601E6C0 RID: 124608 RVA: 0x00A7A464 File Offset: 0x00A78664
		private void FixBadDocVers()
		{
			List<Tuple<Guid, Guid, int, byte>> list = new List<Tuple<Guid, Guid, int, byte>>();
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make("\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nSELECT\r\n    ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level\r\nFROM\r\n    TVF_AllDocVersions_NoLock_ALL() AS ADV\r\nCROSS APPLY\r\n    TVF_DocsToStreams_NoLock_SiteDocHistVerLvlPart(ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY\r\n    TVF_DocStreams_NoLock_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    ADV.HasStream = 1 AND \r\n    ADV.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    (DATALENGTH(DS.Content) <> ADV.Size OR DATALENGTH(DS.Content) <> DS.Size)\r\nOPTION (FORCE ORDER)\r\n"))
			{
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						list.Add(new Tuple<Guid, Guid, int, byte>(sqlDataReader.GetGuid(0), sqlDataReader.GetGuid(1), sqlDataReader.GetInt32(2), sqlDataReader.GetByte(3)));
					}
				}
			}
			base.Log.DebugTag(3953671U, string.Format(CultureInfo.InvariantCulture, "Found {0} bad AllDocVersions rows.", new object[] { list.Count }));
			foreach (Tuple<Guid, Guid, int, byte> tuple in list)
			{
				using (SqlCommand sqlCommand2 = SPSqlCommandFactory.Make("\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nUPDATE\r\n    ADV \r\nSET\r\n    ADV.Size = DATALENGTH(DS.Content)\r\nFROM \r\n    TVF_AllDocVersions_SiteDocIdUIVersion(@SiteId, @DocId, @HistVersion) AS ADV    \r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    ADV.Level = @Level AND\r\n    ADV.HasStream = 1 AND \r\n    ADV.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> ADV.Size\r\nOPTION (FORCE ORDER)\r\n\r\nUPDATE\r\n    DS\r\nSET\r\n    DS.Size = DATALENGTH(DS.Content)\r\nFROM \r\n    TVF_AllDocVersions_SiteDocIdUIVersion(@SiteId, @DocId, @HistVersion) AS ADV    \r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    ADV.Level = @Level AND\r\n    ADV.HasStream = 1 AND \r\n    ADV.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> DS.Size\r\nOPTION (FORCE ORDER)\r\n"))
				{
					sqlCommand2.Parameters.AddWithValue("@SiteId", tuple.Item1);
					sqlCommand2.Parameters.AddWithValue("@DocId", tuple.Item2);
					sqlCommand2.Parameters.AddWithValue("@HistVersion", tuple.Item3);
					sqlCommand2.Parameters.AddWithValue("@Level", tuple.Item4);
					this.SqlSession.ExecuteNonQuery(sqlCommand2);
				}
			}
		}

		// Token: 0x04019307 RID: 103175
		private const string qFixBadDocs = "\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @HistVersion int = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nUPDATE \r\n    AD\r\nSET\r\n    AD.Size = DATALENGTH(DS.Content)\r\nFROM\r\n    TVF_AllDocs_Id_Level(@SiteId, @DocId, @Level) AS AD\r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(AD.SiteId, AD.Id, @HistVersion, AD.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    AD.HasStream = 1 AND \r\n    AD.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> AD.Size\r\nOPTION (FORCE ORDER)\r\n\r\nUPDATE \r\n    DS\r\nSET\r\n    DS.Size = DATALENGTH(DS.Content)\r\nFROM\r\n    TVF_AllDocs_Id_Level(@SiteId, @DocId, @Level) AS AD\r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(AD.SiteId, AD.Id, @HistVersion, AD.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    AD.HasStream = 1 AND \r\n    AD.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> DS.Size\r\nOPTION (FORCE ORDER)\r\n";

		// Token: 0x04019308 RID: 103176
		private const string qFixBadDocVers = "\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nUPDATE\r\n    ADV \r\nSET\r\n    ADV.Size = DATALENGTH(DS.Content)\r\nFROM \r\n    TVF_AllDocVersions_SiteDocIdUIVersion(@SiteId, @DocId, @HistVersion) AS ADV    \r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    ADV.Level = @Level AND\r\n    ADV.HasStream = 1 AND \r\n    ADV.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> ADV.Size\r\nOPTION (FORCE ORDER)\r\n\r\nUPDATE\r\n    DS\r\nSET\r\n    DS.Size = DATALENGTH(DS.Content)\r\nFROM \r\n    TVF_AllDocVersions_SiteDocIdUIVersion(@SiteId, @DocId, @HistVersion) AS ADV    \r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    ADV.Level = @Level AND\r\n    ADV.HasStream = 1 AND \r\n    ADV.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> DS.Size\r\nOPTION (FORCE ORDER)\r\n";

		// Token: 0x04019309 RID: 103177
		private const string qGetBadDocs = "\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @HistVersion int = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nSELECT\r\n    AD.SiteId, AD.Id, AD.Level\r\nFROM\r\n    TVF_AllDocs_NoLock_ALL() AS AD\r\nCROSS APPLY\r\n    TVF_DocsToStreams_NoLock_SiteDocHistVerLvlPart(AD.SiteId, AD.Id, @HistVersion, AD.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY\r\n    TVF_DocStreams_NoLock_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    AD.HasStream = 1 AND \r\n    AD.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    (DATALENGTH(DS.Content) <> AD.Size OR DATALENGTH(DS.Content) <> DS.Size)\r\nOPTION (FORCE ORDER)\r\n";

		// Token: 0x0401930A RID: 103178
		private const string qGetBadDocVers = "\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nSELECT\r\n    ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level\r\nFROM\r\n    TVF_AllDocVersions_NoLock_ALL() AS ADV\r\nCROSS APPLY\r\n    TVF_DocsToStreams_NoLock_SiteDocHistVerLvlPart(ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY\r\n    TVF_DocStreams_NoLock_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    ADV.HasStream = 1 AND \r\n    ADV.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    (DATALENGTH(DS.Content) <> ADV.Size OR DATALENGTH(DS.Content) <> DS.Size)\r\nOPTION (FORCE ORDER)\r\n";
	}
}
