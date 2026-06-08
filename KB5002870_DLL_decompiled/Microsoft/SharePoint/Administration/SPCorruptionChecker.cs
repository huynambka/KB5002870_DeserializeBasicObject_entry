using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPCorruptionChecker
{
	private const string sqlstrCheckOrphanWeb = "\r\n            SELECT DISTINCT\r\n                D.WebId\r\n            FROM\r\n                Docs AS D WITH (NOLOCK)\r\n            LEFT OUTER JOIN\r\n                Webs AS W WITH (NOLOCK) \r\n            ON\r\n                D.SiteId = W.SiteId AND\r\n                D.WebId = W.Id\r\n            WHERE \r\n                D.SiteId = @SiteId AND\r\n                (@WebUrl IS NULL OR D.DirName LIKE dbo.fn_EscapeForLike(@WebUrl, 1) OR DirName = @WebUrl) AND\r\n                W.Id IS NULL\r\n            ";

	private const string sqlstrCountOrphanRoleAssignments = "\r\n            SELECT \r\n                Count(1)\r\n            FROM\r\n                RoleAssignment AS RA WITH(NOLOCK)\r\n            LEFT OUTER JOIN\r\n                Perms AS P WITH (NOLOCK)\r\n            ON\r\n                RA.SiteId = P.SiteId AND\r\n                RA.ScopeId = P.ScopeId\r\n            WHERE\r\n                P.SiteId IS NULL\r\n            ";

	private const string sqlstrFixOrphanRoleAssignments = "\r\n            DECLARE @rc int\r\n            \r\n            SET @rc = 1\r\n            WHILE (@rc <> 0)\r\n            BEGIN\r\n                DELETE TOP (100000)\r\n                    RA\r\n                FROM\r\n                    RoleAssignment AS RA\r\n                LEFT OUTER JOIN\r\n                    Perms AS P\r\n                ON\r\n                    RA.SiteId = P.SiteId AND\r\n                    RA.ScopeId = P.ScopeId\r\n                WHERE\r\n                    P.SiteId IS NULL\r\n                OPTION (FORCE ORDER, MAXDOP 1)\r\n                                \r\n                SET @rc = @@rowcount\r\n            END\r\n\r\n            SELECT\r\n                Count(1)\r\n            FROM\r\n                RoleAssignment AS RA WITH(NOLOCK)\r\n            LEFT OUTER JOIN\r\n                Perms AS P WITH (NOLOCK)\r\n            ON\r\n                RA.SiteId = P.SiteId AND\r\n                RA.ScopeId = P.ScopeId\r\n            WHERE\r\n                P.SiteId IS NULL\r\n            ";

	private const string sqlstrDetectDuplicateContentTypes = "\r\n            SELECT\r\n                Class, ContentTypeId, Scope\r\n            FROM\r\n                ContentTypes WITH (NOLOCK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                DeleteTransactionId = 0x\r\n            GROUP BY\r\n                SiteId, Class, ContentTypeId, Scope\r\n            HAVING\r\n                COUNT(1) > 1\r\n            ";

	private const string sqlstrRepairDuplicateContentTypes = "\r\n            DECLARE @DuplicateContentTypes TABLE (SiteId uniqueidentifier, Class tinyint, ContentTypeId tContentTypeId, Scope nvarchar(256))\r\n            \r\n            INSERT INTO\r\n                @DuplicateContentTypes\r\n            SELECT\r\n                SiteId, Class, ContentTypeId, Scope\r\n            FROM\r\n                ContentTypes\r\n            WHERE\r\n                SiteId = @SiteIdToFix AND\r\n                DeleteTransactionId = 0x\r\n            GROUP BY\r\n                SiteId, Class, ContentTypeId, Scope\r\n            HAVING\r\n                COUNT(1) > 1\r\n\r\n            SELECT\r\n                Class, ContentTypeId, Scope\r\n            FROM\r\n                @DuplicateContentTypes\r\n            \r\n            DECLARE @SiteId uniqueidentifier,\r\n                    @Class tinyint, \r\n                    @ContentTypeId tContentTypeId,\r\n                    @Scope nvarchar(256)\r\n            \r\n            DECLARE curDuplicateCtScopeId CURSOR LOCAL FAST_FORWARD FOR \r\n            SELECT \r\n                SiteId, Class, ContentTypeId, Scope\r\n            FROM \r\n                @DuplicateContentTypes\r\n            \r\n            OPEN curDuplicateCtScopeId\r\n            FETCH NEXT FROM curDuplicateCtScopeId INTO @SiteId, @Class, @ContentTypeId, @Scope\r\n            WHILE (@@FETCH_STATUS = 0)\r\n            BEGIN\r\n                  BEGIN TRAN\r\n                        ; WITH CTE (RN) AS \r\n                        (\r\n                        SELECT ROW_NUMBER() OVER (ORDER BY Version DESC) AS RN\r\n                        FROM ContentTypes WITH (XLOCK, SERIALIZABLE)\r\n                        WHERE SiteId = @SiteId AND\r\n                              Class = @Class AND\r\n                              ContentTypeId = @ContentTypeId AND\r\n                              Scope = @Scope AND\r\n                              DeleteTransactionId = 0x\r\n                        )\r\n                        DELETE FROM CTE WHERE RN > 1\r\n                COMMIT TRAN\r\n                \r\n                FETCH NEXT FROM curDuplicateCtScopeId INTO @SiteId, @Class, @ContentTypeId, @Scope\r\n            END\r\n            CLOSE curDuplicateCtScopeId\r\n            DEALLOCATE curDuplicateCtScopeId\r\n            ";

	private SPContentDatabase m_db;

	internal SPCorruptionChecker(SPContentDatabase db)
	{
		if (db == null)
		{
			throw new ArgumentNullException("db");
		}
		m_db = db;
	}

	internal ReadOnlyCollection<SPCorruptedDocument> CheckStreams()
	{
		List<SPCorruptedDocument> list = new List<SPCorruptedDocument>();
		if (m_db.StoredProceduresSchemaVersion < new Version("16.0.10.0"))
		{
			return list.AsReadOnly();
		}
		HashSet<Tuple<Guid, Guid>> hashSet = new HashSet<Tuple<Guid, Guid>>();
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CheckStreamsALL())
		{
			using SqlDataReader sqlDataReader = m_db.SqlSession.ExecuteReader(sPSqlCommand);
			while (true)
			{
				if (sqlDataReader.Read())
				{
					hashSet.Add(new Tuple<Guid, Guid>(sqlDataReader.GetGuid(0), sqlDataReader.GetGuid(1)));
				}
				else if (!sqlDataReader.NextResult())
				{
					break;
				}
			}
		}
		foreach (Tuple<Guid, Guid> item in hashSet)
		{
			using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_CheckStreamsForDoc(item.Item1, item.Item2);
			m_db.SqlSession.ExecuteNonQuery(sPSqlCommand2);
			if (sPSqlCommand2.ReturnValue != 0)
			{
				list.Add(new SPCorruptedDocument
				{
					SiteId = item.Item1,
					DocId = item.Item2,
					ErrorCode = sPSqlCommand2.ReturnValue
				});
			}
		}
		return list.AsReadOnly();
	}

	public IEnumerable<SPOrphanWeb> CheckForSpecificOrphanWeb(Guid siteId, string webUrl, bool deleteCorruption)
	{
		return OrphanWeb(siteId, webUrl, deleteCorruption);
	}

	public IEnumerable<SPOrphanWeb> CheckForOrphanWebs(Guid siteId)
	{
		return OrphanWeb(siteId, null, deleteCorruption: false);
	}

	internal List<SPOrphanWeb> OrphanWeb(Guid siteId, string strWebUrl, bool deleteCorruption)
	{
		if (strWebUrl == null && deleteCorruption)
		{
			throw new NotSupportedException();
		}
		Hashtable hashtable = DetectOrphanedWebs(siteId, strWebUrl);
		Hashtable hashtable2 = null;
		SqlParameter FailedUrl = null;
		if (deleteCorruption)
		{
			foreach (Guid key in hashtable.Keys)
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteWeb(siteId, strWebUrl, 0, Guid.Empty.ToByteArray(), out FailedUrl, 8, key);
				m_db.SqlSession.ExecuteNonQuery(sPSqlCommand);
				if (sPSqlCommand.ReturnValue != 0)
				{
					ULS.SendTraceTag(4261456u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Error {0} executing proc_DeleteWeb on SiteId: {1} WebId: {2}", sPSqlCommand.ReturnValue, siteId, key);
				}
			}
			hashtable2 = DetectOrphanedWebs(siteId, strWebUrl);
		}
		List<SPOrphanWeb> list = new List<SPOrphanWeb>();
		foreach (Guid key2 in hashtable.Keys)
		{
			SPOrphanWeb sPOrphanWeb = new SPOrphanWeb();
			sPOrphanWeb.SiteId = siteId;
			sPOrphanWeb.WebId = key2;
			if (deleteCorruption)
			{
				sPOrphanWeb.Fixed = !hashtable2.Contains(key2);
			}
			list.Add(sPOrphanWeb);
		}
		return list;
	}

	private Hashtable DetectOrphanedWebs(Guid siteId, string strWebUrl)
	{
		Hashtable hashtable = new Hashtable();
		using SqlCommand sqlCommand = new SqlCommand("\r\n            SELECT DISTINCT\r\n                D.WebId\r\n            FROM\r\n                Docs AS D WITH (NOLOCK)\r\n            LEFT OUTER JOIN\r\n                Webs AS W WITH (NOLOCK) \r\n            ON\r\n                D.SiteId = W.SiteId AND\r\n                D.WebId = W.Id\r\n            WHERE \r\n                D.SiteId = @SiteId AND\r\n                (@WebUrl IS NULL OR D.DirName LIKE dbo.fn_EscapeForLike(@WebUrl, 1) OR DirName = @WebUrl) AND\r\n                W.Id IS NULL\r\n            ");
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
		if (strWebUrl != null)
		{
			sqlCommand.Parameters.Add("@WebUrl", SqlDbType.NVarChar, SPGlobal.MAX_DIRNAME_LENGTH).Value = strWebUrl;
		}
		else
		{
			sqlCommand.Parameters.Add("@WebUrl", SqlDbType.NVarChar, SPGlobal.MAX_DIRNAME_LENGTH).Value = DBNull.Value;
		}
		using (SqlDataReader sqlDataReader = m_db.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
		{
			while (sqlDataReader.Read())
			{
				hashtable.Add(sqlDataReader.GetGuid(0), null);
			}
		}
		return hashtable;
	}

	public IEnumerable<SPMissingSecurityScope> CheckForMissingSecurityScopes(bool repairCorruption)
	{
		return CheckForMissingSecurityScopesCore(repairCorruption);
	}

	internal List<SPMissingSecurityScope> CheckForMissingSecurityScopesCore(bool repairCorruption)
	{
		List<SPMissingSecurityScope> list = new List<SPMissingSecurityScope>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_SecDetectMissingScopes");
		sqlCommand.CommandTimeout = 0;
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.AddWithValue("@FixMissingScopes", repairCorruption);
		using SqlDataReader sqlDataReader = m_db.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
		while (sqlDataReader.Read())
		{
			Guid guid = sqlDataReader.GetGuid(0);
			Guid guid2 = sqlDataReader.GetGuid(1);
			string scopeUrl = sqlDataReader.GetString(2);
			bool boolean = sqlDataReader.GetBoolean(3);
			list.Add(new SPMissingSecurityScope(guid, guid2, scopeUrl, boolean));
		}
		return list;
	}

	public int CheckForOrphanRoleAssignments(bool deleteCorruption)
	{
		if (deleteCorruption)
		{
			return FixOrphanRoleAssignments();
		}
		return CountOrphanRoleAssignments();
	}

	private int CountOrphanRoleAssignments()
	{
		int result = 0;
		using (SqlCommand command = new SqlCommand("\r\n            SELECT \r\n                Count(1)\r\n            FROM\r\n                RoleAssignment AS RA WITH(NOLOCK)\r\n            LEFT OUTER JOIN\r\n                Perms AS P WITH (NOLOCK)\r\n            ON\r\n                RA.SiteId = P.SiteId AND\r\n                RA.ScopeId = P.ScopeId\r\n            WHERE\r\n                P.SiteId IS NULL\r\n            "))
		{
			using SqlDataReader sqlDataReader = m_db.SqlSession.ExecuteReader(command, CommandBehavior.CloseConnection);
			if (sqlDataReader.Read())
			{
				result = sqlDataReader.GetInt32(0);
			}
		}
		return result;
	}

	private int FixOrphanRoleAssignments()
	{
		int result = 0;
		using (SqlCommand command = new SqlCommand("\r\n            DECLARE @rc int\r\n            \r\n            SET @rc = 1\r\n            WHILE (@rc <> 0)\r\n            BEGIN\r\n                DELETE TOP (100000)\r\n                    RA\r\n                FROM\r\n                    RoleAssignment AS RA\r\n                LEFT OUTER JOIN\r\n                    Perms AS P\r\n                ON\r\n                    RA.SiteId = P.SiteId AND\r\n                    RA.ScopeId = P.ScopeId\r\n                WHERE\r\n                    P.SiteId IS NULL\r\n                OPTION (FORCE ORDER, MAXDOP 1)\r\n                                \r\n                SET @rc = @@rowcount\r\n            END\r\n\r\n            SELECT\r\n                Count(1)\r\n            FROM\r\n                RoleAssignment AS RA WITH(NOLOCK)\r\n            LEFT OUTER JOIN\r\n                Perms AS P WITH (NOLOCK)\r\n            ON\r\n                RA.SiteId = P.SiteId AND\r\n                RA.ScopeId = P.ScopeId\r\n            WHERE\r\n                P.SiteId IS NULL\r\n            "))
		{
			using SqlDataReader sqlDataReader = m_db.SqlSession.ExecuteReader(command, CommandBehavior.CloseConnection);
			if (sqlDataReader.Read())
			{
				result = sqlDataReader.GetInt32(0);
			}
		}
		return result;
	}

	public IEnumerable<SPDuplicateContentType> CheckForDuplicateContentTypes(Guid siteId, bool deleteCorruption)
	{
		Hashtable hashtable = null;
		Hashtable hashtable2 = null;
		if (deleteCorruption)
		{
			hashtable = FixDuplicateContentTypes(siteId);
			hashtable2 = DetectDuplicateContentTypes(siteId);
		}
		else
		{
			hashtable = DetectDuplicateContentTypes(siteId);
		}
		List<SPDuplicateContentType> list = new List<SPDuplicateContentType>();
		foreach (SPDuplicateContentType value in hashtable.Values)
		{
			if (deleteCorruption)
			{
				value.Fixed = !hashtable2.Contains(value.ContentTypeId.ToString());
			}
			list.Add(value);
		}
		return list;
	}

	private Hashtable DetectDuplicateContentTypes(Guid siteId)
	{
		Hashtable hashtable = new Hashtable();
		using SqlCommand sqlCommand = new SqlCommand("\r\n            SELECT\r\n                Class, ContentTypeId, Scope\r\n            FROM\r\n                ContentTypes WITH (NOLOCK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                DeleteTransactionId = 0x\r\n            GROUP BY\r\n                SiteId, Class, ContentTypeId, Scope\r\n            HAVING\r\n                COUNT(1) > 1\r\n            ");
		sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
		using SqlDataReader sqlDataReader = m_db.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
		while (sqlDataReader.Read())
		{
			SPDuplicateContentType sPDuplicateContentType = new SPDuplicateContentType();
			sPDuplicateContentType.SiteId = siteId;
			sPDuplicateContentType.Class = sqlDataReader.GetByte(0);
			sPDuplicateContentType.ContentTypeId = new SPContentTypeId(sqlDataReader[1] as byte[]);
			sPDuplicateContentType.Scope = sqlDataReader.GetString(2);
			hashtable.Add(sPDuplicateContentType.Key, sPDuplicateContentType);
		}
		return hashtable;
	}

	private Hashtable FixDuplicateContentTypes(Guid siteId)
	{
		Hashtable hashtable = new Hashtable();
		using SqlCommand sqlCommand = new SqlCommand("\r\n            DECLARE @DuplicateContentTypes TABLE (SiteId uniqueidentifier, Class tinyint, ContentTypeId tContentTypeId, Scope nvarchar(256))\r\n            \r\n            INSERT INTO\r\n                @DuplicateContentTypes\r\n            SELECT\r\n                SiteId, Class, ContentTypeId, Scope\r\n            FROM\r\n                ContentTypes\r\n            WHERE\r\n                SiteId = @SiteIdToFix AND\r\n                DeleteTransactionId = 0x\r\n            GROUP BY\r\n                SiteId, Class, ContentTypeId, Scope\r\n            HAVING\r\n                COUNT(1) > 1\r\n\r\n            SELECT\r\n                Class, ContentTypeId, Scope\r\n            FROM\r\n                @DuplicateContentTypes\r\n            \r\n            DECLARE @SiteId uniqueidentifier,\r\n                    @Class tinyint, \r\n                    @ContentTypeId tContentTypeId,\r\n                    @Scope nvarchar(256)\r\n            \r\n            DECLARE curDuplicateCtScopeId CURSOR LOCAL FAST_FORWARD FOR \r\n            SELECT \r\n                SiteId, Class, ContentTypeId, Scope\r\n            FROM \r\n                @DuplicateContentTypes\r\n            \r\n            OPEN curDuplicateCtScopeId\r\n            FETCH NEXT FROM curDuplicateCtScopeId INTO @SiteId, @Class, @ContentTypeId, @Scope\r\n            WHILE (@@FETCH_STATUS = 0)\r\n            BEGIN\r\n                  BEGIN TRAN\r\n                        ; WITH CTE (RN) AS \r\n                        (\r\n                        SELECT ROW_NUMBER() OVER (ORDER BY Version DESC) AS RN\r\n                        FROM ContentTypes WITH (XLOCK, SERIALIZABLE)\r\n                        WHERE SiteId = @SiteId AND\r\n                              Class = @Class AND\r\n                              ContentTypeId = @ContentTypeId AND\r\n                              Scope = @Scope AND\r\n                              DeleteTransactionId = 0x\r\n                        )\r\n                        DELETE FROM CTE WHERE RN > 1\r\n                COMMIT TRAN\r\n                \r\n                FETCH NEXT FROM curDuplicateCtScopeId INTO @SiteId, @Class, @ContentTypeId, @Scope\r\n            END\r\n            CLOSE curDuplicateCtScopeId\r\n            DEALLOCATE curDuplicateCtScopeId\r\n            ");
		sqlCommand.Parameters.Add("@SiteIdToFix", SqlDbType.UniqueIdentifier).Value = siteId;
		using SqlDataReader sqlDataReader = m_db.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
		while (sqlDataReader.Read())
		{
			SPDuplicateContentType sPDuplicateContentType = new SPDuplicateContentType();
			sPDuplicateContentType.SiteId = siteId;
			sPDuplicateContentType.Class = sqlDataReader.GetByte(0);
			sPDuplicateContentType.ContentTypeId = new SPContentTypeId(sqlDataReader[1] as byte[]);
			sPDuplicateContentType.Scope = sqlDataReader.GetString(2);
			hashtable.Add(sPDuplicateContentType.Key, sPDuplicateContentType);
		}
		return hashtable;
	}
}
