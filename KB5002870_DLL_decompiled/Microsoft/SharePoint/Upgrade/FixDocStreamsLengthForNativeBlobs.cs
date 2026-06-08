using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal class FixDocStreamsLengthForNativeBlobs : SPContentDatabaseAction2
{
	private const string qFixBadDocs = "\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @HistVersion int = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nUPDATE \r\n    AD\r\nSET\r\n    AD.Size = DATALENGTH(DS.Content)\r\nFROM\r\n    TVF_AllDocs_Id_Level(@SiteId, @DocId, @Level) AS AD\r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(AD.SiteId, AD.Id, @HistVersion, AD.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    AD.HasStream = 1 AND \r\n    AD.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> AD.Size\r\nOPTION (FORCE ORDER)\r\n\r\nUPDATE \r\n    DS\r\nSET\r\n    DS.Size = DATALENGTH(DS.Content)\r\nFROM\r\n    TVF_AllDocs_Id_Level(@SiteId, @DocId, @Level) AS AD\r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(AD.SiteId, AD.Id, @HistVersion, AD.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    AD.HasStream = 1 AND \r\n    AD.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> DS.Size\r\nOPTION (FORCE ORDER)\r\n";

	private const string qFixBadDocVers = "\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nUPDATE\r\n    ADV \r\nSET\r\n    ADV.Size = DATALENGTH(DS.Content)\r\nFROM \r\n    TVF_AllDocVersions_SiteDocIdUIVersion(@SiteId, @DocId, @HistVersion) AS ADV    \r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    ADV.Level = @Level AND\r\n    ADV.HasStream = 1 AND \r\n    ADV.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> ADV.Size\r\nOPTION (FORCE ORDER)\r\n\r\nUPDATE\r\n    DS\r\nSET\r\n    DS.Size = DATALENGTH(DS.Content)\r\nFROM \r\n    TVF_AllDocVersions_SiteDocIdUIVersion(@SiteId, @DocId, @HistVersion) AS ADV    \r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    ADV.Level = @Level AND\r\n    ADV.HasStream = 1 AND \r\n    ADV.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> DS.Size\r\nOPTION (FORCE ORDER)\r\n";

	private const string qGetBadDocs = "\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @HistVersion int = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nSELECT\r\n    AD.SiteId, AD.Id, AD.Level\r\nFROM\r\n    TVF_AllDocs_NoLock_ALL() AS AD\r\nCROSS APPLY\r\n    TVF_DocsToStreams_NoLock_SiteDocHistVerLvlPart(AD.SiteId, AD.Id, @HistVersion, AD.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY\r\n    TVF_DocStreams_NoLock_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    AD.HasStream = 1 AND \r\n    AD.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    (DATALENGTH(DS.Content) <> AD.Size OR DATALENGTH(DS.Content) <> DS.Size)\r\nOPTION (FORCE ORDER)\r\n";

	private const string qGetBadDocVers = "\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nSELECT\r\n    ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level\r\nFROM\r\n    TVF_AllDocVersions_NoLock_ALL() AS ADV\r\nCROSS APPLY\r\n    TVF_DocsToStreams_NoLock_SiteDocHistVerLvlPart(ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY\r\n    TVF_DocStreams_NoLock_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    ADV.HasStream = 1 AND \r\n    ADV.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    (DATALENGTH(DS.Content) <> ADV.Size OR DATALENGTH(DS.Content) <> DS.Size)\r\nOPTION (FORCE ORDER)\r\n";

	public override string Description => "Fix stored size to match actual size for corrupted native streams.";

	public override void Upgrade()
	{
		FixBadDocs();
		FixBadDocVers();
	}

	private void FixBadDocs()
	{
		List<Tuple<Guid, Guid, byte>> list = new List<Tuple<Guid, Guid, byte>>();
		using (SqlCommand command = SPSqlCommandFactory.Make("\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @HistVersion int = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nSELECT\r\n    AD.SiteId, AD.Id, AD.Level\r\nFROM\r\n    TVF_AllDocs_NoLock_ALL() AS AD\r\nCROSS APPLY\r\n    TVF_DocsToStreams_NoLock_SiteDocHistVerLvlPart(AD.SiteId, AD.Id, @HistVersion, AD.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY\r\n    TVF_DocStreams_NoLock_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    AD.HasStream = 1 AND \r\n    AD.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    (DATALENGTH(DS.Content) <> AD.Size OR DATALENGTH(DS.Content) <> DS.Size)\r\nOPTION (FORCE ORDER)\r\n"))
		{
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				list.Add(new Tuple<Guid, Guid, byte>(sqlDataReader.GetGuid(0), sqlDataReader.GetGuid(1), sqlDataReader.GetByte(2)));
			}
		}
		base.Log.DebugTag(3953670u, string.Format(CultureInfo.InvariantCulture, "Found {0} bad AllDocs rows.", new object[1] { list.Count }));
		foreach (Tuple<Guid, Guid, byte> item in list)
		{
			using SqlCommand sqlCommand = SPSqlCommandFactory.Make("\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @HistVersion int = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nUPDATE \r\n    AD\r\nSET\r\n    AD.Size = DATALENGTH(DS.Content)\r\nFROM\r\n    TVF_AllDocs_Id_Level(@SiteId, @DocId, @Level) AS AD\r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(AD.SiteId, AD.Id, @HistVersion, AD.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    AD.HasStream = 1 AND \r\n    AD.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> AD.Size\r\nOPTION (FORCE ORDER)\r\n\r\nUPDATE \r\n    DS\r\nSET\r\n    DS.Size = DATALENGTH(DS.Content)\r\nFROM\r\n    TVF_AllDocs_Id_Level(@SiteId, @DocId, @Level) AS AD\r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(AD.SiteId, AD.Id, @HistVersion, AD.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    AD.HasStream = 1 AND \r\n    AD.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> DS.Size\r\nOPTION (FORCE ORDER)\r\n");
			sqlCommand.Parameters.AddWithValue("@SiteId", item.Item1);
			sqlCommand.Parameters.AddWithValue("@DocId", item.Item2);
			sqlCommand.Parameters.AddWithValue("@Level", item.Item3);
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
	}

	private void FixBadDocVers()
	{
		List<Tuple<Guid, Guid, int, byte>> list = new List<Tuple<Guid, Guid, int, byte>>();
		using (SqlCommand command = SPSqlCommandFactory.Make("\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nSELECT\r\n    ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level\r\nFROM\r\n    TVF_AllDocVersions_NoLock_ALL() AS ADV\r\nCROSS APPLY\r\n    TVF_DocsToStreams_NoLock_SiteDocHistVerLvlPart(ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY\r\n    TVF_DocStreams_NoLock_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    ADV.HasStream = 1 AND \r\n    ADV.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    (DATALENGTH(DS.Content) <> ADV.Size OR DATALENGTH(DS.Content) <> DS.Size)\r\nOPTION (FORCE ORDER)\r\n"))
		{
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				list.Add(new Tuple<Guid, Guid, int, byte>(sqlDataReader.GetGuid(0), sqlDataReader.GetGuid(1), sqlDataReader.GetInt32(2), sqlDataReader.GetByte(3)));
			}
		}
		base.Log.DebugTag(3953671u, string.Format(CultureInfo.InvariantCulture, "Found {0} bad AllDocVersions rows.", new object[1] { list.Count }));
		foreach (Tuple<Guid, Guid, int, byte> item in list)
		{
			using SqlCommand sqlCommand = SPSqlCommandFactory.Make("\r\nDECLARE @CONTENT_PARTITION tinyint = 0\r\nDECLARE @SPFileStreamSchema_FileSchemaNative tinyint = 1\r\n\r\nUPDATE\r\n    ADV \r\nSET\r\n    ADV.Size = DATALENGTH(DS.Content)\r\nFROM \r\n    TVF_AllDocVersions_SiteDocIdUIVersion(@SiteId, @DocId, @HistVersion) AS ADV    \r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    ADV.Level = @Level AND\r\n    ADV.HasStream = 1 AND \r\n    ADV.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> ADV.Size\r\nOPTION (FORCE ORDER)\r\n\r\nUPDATE\r\n    DS\r\nSET\r\n    DS.Size = DATALENGTH(DS.Content)\r\nFROM \r\n    TVF_AllDocVersions_SiteDocIdUIVersion(@SiteId, @DocId, @HistVersion) AS ADV    \r\nCROSS APPLY \r\n    TVF_DocsToStreams_SiteDocHistVerLvlPart(ADV.SiteId, ADV.Id, ADV.UIVersion, ADV.Level, @CONTENT_PARTITION) AS DTS\r\nCROSS APPLY \r\n    TVF_DocStreams_CI(DTS.SiteId, DTS.DocId, DTS.Partition, DTS.BSN) AS DS\r\nWHERE\r\n    ADV.Level = @Level AND\r\n    ADV.HasStream = 1 AND \r\n    ADV.StreamSchema = @SPFileStreamSchema_FileSchemaNative AND\r\n    DS.Content IS NOT NULL AND \r\n    DATALENGTH(DS.Content) <> DS.Size\r\nOPTION (FORCE ORDER)\r\n");
			sqlCommand.Parameters.AddWithValue("@SiteId", item.Item1);
			sqlCommand.Parameters.AddWithValue("@DocId", item.Item2);
			sqlCommand.Parameters.AddWithValue("@HistVersion", item.Item3);
			sqlCommand.Parameters.AddWithValue("@Level", item.Item4);
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
	}
}
