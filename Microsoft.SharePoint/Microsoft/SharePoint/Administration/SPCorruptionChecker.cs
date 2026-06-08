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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007A6 RID: 1958
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPCorruptionChecker
	{
		// Token: 0x06004C0C RID: 19468 RVA: 0x0024DCA6 File Offset: 0x0024BEA6
		internal SPCorruptionChecker(SPContentDatabase db)
		{
			if (db == null)
			{
				throw new ArgumentNullException("db");
			}
			this.m_db = db;
		}

		// Token: 0x06004C0D RID: 19469 RVA: 0x0024DCCC File Offset: 0x0024BECC
		internal ReadOnlyCollection<SPCorruptedDocument> CheckStreams()
		{
			List<SPCorruptedDocument> list = new List<SPCorruptedDocument>();
			if (this.m_db.StoredProceduresSchemaVersion < new Version("16.0.10.0"))
			{
				return list.AsReadOnly();
			}
			HashSet<Tuple<Guid, Guid>> hashSet = new HashSet<Tuple<Guid, Guid>>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CheckStreamsALL())
			{
				using (SqlDataReader sqlDataReader = this.m_db.SqlSession.ExecuteReader(spsqlCommand))
				{
					for (;;)
					{
						if (!sqlDataReader.Read())
						{
							if (!sqlDataReader.NextResult())
							{
								break;
							}
						}
						else
						{
							hashSet.Add(new Tuple<Guid, Guid>(sqlDataReader.GetGuid(0), sqlDataReader.GetGuid(1)));
						}
					}
				}
			}
			foreach (Tuple<Guid, Guid> tuple in hashSet)
			{
				using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_CheckStreamsForDoc(new Guid?(tuple.Item1), new Guid?(tuple.Item2)))
				{
					this.m_db.SqlSession.ExecuteNonQuery(spsqlCommand2);
					if (spsqlCommand2.ReturnValue != 0)
					{
						list.Add(new SPCorruptedDocument
						{
							SiteId = tuple.Item1,
							DocId = tuple.Item2,
							ErrorCode = spsqlCommand2.ReturnValue
						});
					}
				}
			}
			return list.AsReadOnly();
		}

		// Token: 0x06004C0E RID: 19470 RVA: 0x0024DE5C File Offset: 0x0024C05C
		public IEnumerable<SPOrphanWeb> CheckForSpecificOrphanWeb(Guid siteId, string webUrl, bool deleteCorruption)
		{
			return this.OrphanWeb(siteId, webUrl, deleteCorruption);
		}

		// Token: 0x06004C0F RID: 19471 RVA: 0x0024DE67 File Offset: 0x0024C067
		public IEnumerable<SPOrphanWeb> CheckForOrphanWebs(Guid siteId)
		{
			return this.OrphanWeb(siteId, null, false);
		}

		// Token: 0x06004C10 RID: 19472 RVA: 0x0024DE74 File Offset: 0x0024C074
		internal List<SPOrphanWeb> OrphanWeb(Guid siteId, string strWebUrl, bool deleteCorruption)
		{
			if (strWebUrl == null && deleteCorruption)
			{
				throw new NotSupportedException();
			}
			Hashtable hashtable = this.DetectOrphanedWebs(siteId, strWebUrl);
			Hashtable hashtable2 = null;
			SqlParameter sqlParameter = null;
			if (deleteCorruption)
			{
				foreach (object obj in hashtable.Keys)
				{
					Guid guid = (Guid)obj;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteWeb(new Guid?(siteId), strWebUrl, new int?(0), Guid.Empty.ToByteArray(), out sqlParameter, new int?(8), new Guid?(guid)))
					{
						this.m_db.SqlSession.ExecuteNonQuery(spsqlCommand);
						int returnValue = spsqlCommand.ReturnValue;
						if (returnValue != 0)
						{
							ULS.SendTraceTag(4261456U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Error {0} executing proc_DeleteWeb on SiteId: {1} WebId: {2}", new object[] { spsqlCommand.ReturnValue, siteId, guid });
						}
					}
				}
				hashtable2 = this.DetectOrphanedWebs(siteId, strWebUrl);
			}
			List<SPOrphanWeb> list = new List<SPOrphanWeb>();
			foreach (object obj2 in hashtable.Keys)
			{
				Guid guid2 = (Guid)obj2;
				SPOrphanWeb sporphanWeb = new SPOrphanWeb();
				sporphanWeb.SiteId = siteId;
				sporphanWeb.WebId = guid2;
				if (deleteCorruption)
				{
					sporphanWeb.Fixed = !hashtable2.Contains(guid2);
				}
				list.Add(sporphanWeb);
			}
			return list;
		}

		// Token: 0x06004C11 RID: 19473 RVA: 0x0024E03C File Offset: 0x0024C23C
		private Hashtable DetectOrphanedWebs(Guid siteId, string strWebUrl)
		{
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2;
			using (SqlCommand sqlCommand = new SqlCommand("\r\n            SELECT DISTINCT\r\n                D.WebId\r\n            FROM\r\n                Docs AS D WITH (NOLOCK)\r\n            LEFT OUTER JOIN\r\n                Webs AS W WITH (NOLOCK) \r\n            ON\r\n                D.SiteId = W.SiteId AND\r\n                D.WebId = W.Id\r\n            WHERE \r\n                D.SiteId = @SiteId AND\r\n                (@WebUrl IS NULL OR D.DirName LIKE dbo.fn_EscapeForLike(@WebUrl, 1) OR DirName = @WebUrl) AND\r\n                W.Id IS NULL\r\n            "))
			{
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
				if (strWebUrl != null)
				{
					sqlCommand.Parameters.Add("@WebUrl", SqlDbType.NVarChar, SPGlobal.MAX_DIRNAME_LENGTH).Value = strWebUrl;
				}
				else
				{
					sqlCommand.Parameters.Add("@WebUrl", SqlDbType.NVarChar, SPGlobal.MAX_DIRNAME_LENGTH).Value = DBNull.Value;
				}
				using (SqlDataReader sqlDataReader = this.m_db.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						hashtable.Add(sqlDataReader.GetGuid(0), null);
					}
				}
				hashtable2 = hashtable;
			}
			return hashtable2;
		}

		// Token: 0x06004C12 RID: 19474 RVA: 0x0024E124 File Offset: 0x0024C324
		public IEnumerable<SPMissingSecurityScope> CheckForMissingSecurityScopes(bool repairCorruption)
		{
			return this.CheckForMissingSecurityScopesCore(repairCorruption);
		}

		// Token: 0x06004C13 RID: 19475 RVA: 0x0024E130 File Offset: 0x0024C330
		internal List<SPMissingSecurityScope> CheckForMissingSecurityScopesCore(bool repairCorruption)
		{
			List<SPMissingSecurityScope> list = new List<SPMissingSecurityScope>();
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_SecDetectMissingScopes"))
			{
				sqlCommand.CommandTimeout = 0;
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@FixMissingScopes", repairCorruption);
				using (SqlDataReader sqlDataReader = this.m_db.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(0);
						Guid guid2 = sqlDataReader.GetGuid(1);
						string @string = sqlDataReader.GetString(2);
						bool boolean = sqlDataReader.GetBoolean(3);
						list.Add(new SPMissingSecurityScope(guid, guid2, @string, boolean));
					}
				}
			}
			return list;
		}

		// Token: 0x06004C14 RID: 19476 RVA: 0x0024E1FC File Offset: 0x0024C3FC
		public int CheckForOrphanRoleAssignments(bool deleteCorruption)
		{
			if (deleteCorruption)
			{
				return this.FixOrphanRoleAssignments();
			}
			return this.CountOrphanRoleAssignments();
		}

		// Token: 0x06004C15 RID: 19477 RVA: 0x0024E210 File Offset: 0x0024C410
		private int CountOrphanRoleAssignments()
		{
			int num = 0;
			using (SqlCommand sqlCommand = new SqlCommand("\r\n            SELECT \r\n                Count(1)\r\n            FROM\r\n                RoleAssignment AS RA WITH(NOLOCK)\r\n            LEFT OUTER JOIN\r\n                Perms AS P WITH (NOLOCK)\r\n            ON\r\n                RA.SiteId = P.SiteId AND\r\n                RA.ScopeId = P.ScopeId\r\n            WHERE\r\n                P.SiteId IS NULL\r\n            "))
			{
				using (SqlDataReader sqlDataReader = this.m_db.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					if (sqlDataReader.Read())
					{
						num = sqlDataReader.GetInt32(0);
					}
				}
			}
			return num;
		}

		// Token: 0x06004C16 RID: 19478 RVA: 0x0024E284 File Offset: 0x0024C484
		private int FixOrphanRoleAssignments()
		{
			int num = 0;
			using (SqlCommand sqlCommand = new SqlCommand("\r\n            DECLARE @rc int\r\n            \r\n            SET @rc = 1\r\n            WHILE (@rc <> 0)\r\n            BEGIN\r\n                DELETE TOP (100000)\r\n                    RA\r\n                FROM\r\n                    RoleAssignment AS RA\r\n                LEFT OUTER JOIN\r\n                    Perms AS P\r\n                ON\r\n                    RA.SiteId = P.SiteId AND\r\n                    RA.ScopeId = P.ScopeId\r\n                WHERE\r\n                    P.SiteId IS NULL\r\n                OPTION (FORCE ORDER, MAXDOP 1)\r\n                                \r\n                SET @rc = @@rowcount\r\n            END\r\n\r\n            SELECT\r\n                Count(1)\r\n            FROM\r\n                RoleAssignment AS RA WITH(NOLOCK)\r\n            LEFT OUTER JOIN\r\n                Perms AS P WITH (NOLOCK)\r\n            ON\r\n                RA.SiteId = P.SiteId AND\r\n                RA.ScopeId = P.ScopeId\r\n            WHERE\r\n                P.SiteId IS NULL\r\n            "))
			{
				using (SqlDataReader sqlDataReader = this.m_db.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					if (sqlDataReader.Read())
					{
						num = sqlDataReader.GetInt32(0);
					}
				}
			}
			return num;
		}

		// Token: 0x06004C17 RID: 19479 RVA: 0x0024E2F8 File Offset: 0x0024C4F8
		public IEnumerable<SPDuplicateContentType> CheckForDuplicateContentTypes(Guid siteId, bool deleteCorruption)
		{
			Hashtable hashtable = null;
			Hashtable hashtable2;
			if (deleteCorruption)
			{
				hashtable2 = this.FixDuplicateContentTypes(siteId);
				hashtable = this.DetectDuplicateContentTypes(siteId);
			}
			else
			{
				hashtable2 = this.DetectDuplicateContentTypes(siteId);
			}
			List<SPDuplicateContentType> list = new List<SPDuplicateContentType>();
			foreach (object obj in hashtable2.Values)
			{
				SPDuplicateContentType spduplicateContentType = (SPDuplicateContentType)obj;
				if (deleteCorruption)
				{
					spduplicateContentType.Fixed = !hashtable.Contains(spduplicateContentType.ContentTypeId.ToString());
				}
				list.Add(spduplicateContentType);
			}
			return list;
		}

		// Token: 0x06004C18 RID: 19480 RVA: 0x0024E3A8 File Offset: 0x0024C5A8
		private Hashtable DetectDuplicateContentTypes(Guid siteId)
		{
			Hashtable hashtable = new Hashtable();
			using (SqlCommand sqlCommand = new SqlCommand("\r\n            SELECT\r\n                Class, ContentTypeId, Scope\r\n            FROM\r\n                ContentTypes WITH (NOLOCK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                DeleteTransactionId = 0x\r\n            GROUP BY\r\n                SiteId, Class, ContentTypeId, Scope\r\n            HAVING\r\n                COUNT(1) > 1\r\n            "))
			{
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
				using (SqlDataReader sqlDataReader = this.m_db.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						SPDuplicateContentType spduplicateContentType = new SPDuplicateContentType();
						spduplicateContentType.SiteId = siteId;
						spduplicateContentType.Class = (int)sqlDataReader.GetByte(0);
						spduplicateContentType.ContentTypeId = new SPContentTypeId(sqlDataReader[1] as byte[]);
						spduplicateContentType.Scope = sqlDataReader.GetString(2);
						hashtable.Add(spduplicateContentType.Key, spduplicateContentType);
					}
				}
			}
			return hashtable;
		}

		// Token: 0x06004C19 RID: 19481 RVA: 0x0024E484 File Offset: 0x0024C684
		private Hashtable FixDuplicateContentTypes(Guid siteId)
		{
			Hashtable hashtable = new Hashtable();
			using (SqlCommand sqlCommand = new SqlCommand("\r\n            DECLARE @DuplicateContentTypes TABLE (SiteId uniqueidentifier, Class tinyint, ContentTypeId tContentTypeId, Scope nvarchar(256))\r\n            \r\n            INSERT INTO\r\n                @DuplicateContentTypes\r\n            SELECT\r\n                SiteId, Class, ContentTypeId, Scope\r\n            FROM\r\n                ContentTypes\r\n            WHERE\r\n                SiteId = @SiteIdToFix AND\r\n                DeleteTransactionId = 0x\r\n            GROUP BY\r\n                SiteId, Class, ContentTypeId, Scope\r\n            HAVING\r\n                COUNT(1) > 1\r\n\r\n            SELECT\r\n                Class, ContentTypeId, Scope\r\n            FROM\r\n                @DuplicateContentTypes\r\n            \r\n            DECLARE @SiteId uniqueidentifier,\r\n                    @Class tinyint, \r\n                    @ContentTypeId tContentTypeId,\r\n                    @Scope nvarchar(256)\r\n            \r\n            DECLARE curDuplicateCtScopeId CURSOR LOCAL FAST_FORWARD FOR \r\n            SELECT \r\n                SiteId, Class, ContentTypeId, Scope\r\n            FROM \r\n                @DuplicateContentTypes\r\n            \r\n            OPEN curDuplicateCtScopeId\r\n            FETCH NEXT FROM curDuplicateCtScopeId INTO @SiteId, @Class, @ContentTypeId, @Scope\r\n            WHILE (@@FETCH_STATUS = 0)\r\n            BEGIN\r\n                  BEGIN TRAN\r\n                        ; WITH CTE (RN) AS \r\n                        (\r\n                        SELECT ROW_NUMBER() OVER (ORDER BY Version DESC) AS RN\r\n                        FROM ContentTypes WITH (XLOCK, SERIALIZABLE)\r\n                        WHERE SiteId = @SiteId AND\r\n                              Class = @Class AND\r\n                              ContentTypeId = @ContentTypeId AND\r\n                              Scope = @Scope AND\r\n                              DeleteTransactionId = 0x\r\n                        )\r\n                        DELETE FROM CTE WHERE RN > 1\r\n                COMMIT TRAN\r\n                \r\n                FETCH NEXT FROM curDuplicateCtScopeId INTO @SiteId, @Class, @ContentTypeId, @Scope\r\n            END\r\n            CLOSE curDuplicateCtScopeId\r\n            DEALLOCATE curDuplicateCtScopeId\r\n            "))
			{
				sqlCommand.Parameters.Add("@SiteIdToFix", SqlDbType.UniqueIdentifier).Value = siteId;
				using (SqlDataReader sqlDataReader = this.m_db.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						SPDuplicateContentType spduplicateContentType = new SPDuplicateContentType();
						spduplicateContentType.SiteId = siteId;
						spduplicateContentType.Class = (int)sqlDataReader.GetByte(0);
						spduplicateContentType.ContentTypeId = new SPContentTypeId(sqlDataReader[1] as byte[]);
						spduplicateContentType.Scope = sqlDataReader.GetString(2);
						hashtable.Add(spduplicateContentType.Key, spduplicateContentType);
					}
				}
			}
			return hashtable;
		}

		// Token: 0x04002EF6 RID: 12022
		private const string sqlstrCheckOrphanWeb = "\r\n            SELECT DISTINCT\r\n                D.WebId\r\n            FROM\r\n                Docs AS D WITH (NOLOCK)\r\n            LEFT OUTER JOIN\r\n                Webs AS W WITH (NOLOCK) \r\n            ON\r\n                D.SiteId = W.SiteId AND\r\n                D.WebId = W.Id\r\n            WHERE \r\n                D.SiteId = @SiteId AND\r\n                (@WebUrl IS NULL OR D.DirName LIKE dbo.fn_EscapeForLike(@WebUrl, 1) OR DirName = @WebUrl) AND\r\n                W.Id IS NULL\r\n            ";

		// Token: 0x04002EF7 RID: 12023
		private const string sqlstrCountOrphanRoleAssignments = "\r\n            SELECT \r\n                Count(1)\r\n            FROM\r\n                RoleAssignment AS RA WITH(NOLOCK)\r\n            LEFT OUTER JOIN\r\n                Perms AS P WITH (NOLOCK)\r\n            ON\r\n                RA.SiteId = P.SiteId AND\r\n                RA.ScopeId = P.ScopeId\r\n            WHERE\r\n                P.SiteId IS NULL\r\n            ";

		// Token: 0x04002EF8 RID: 12024
		private const string sqlstrFixOrphanRoleAssignments = "\r\n            DECLARE @rc int\r\n            \r\n            SET @rc = 1\r\n            WHILE (@rc <> 0)\r\n            BEGIN\r\n                DELETE TOP (100000)\r\n                    RA\r\n                FROM\r\n                    RoleAssignment AS RA\r\n                LEFT OUTER JOIN\r\n                    Perms AS P\r\n                ON\r\n                    RA.SiteId = P.SiteId AND\r\n                    RA.ScopeId = P.ScopeId\r\n                WHERE\r\n                    P.SiteId IS NULL\r\n                OPTION (FORCE ORDER, MAXDOP 1)\r\n                                \r\n                SET @rc = @@rowcount\r\n            END\r\n\r\n            SELECT\r\n                Count(1)\r\n            FROM\r\n                RoleAssignment AS RA WITH(NOLOCK)\r\n            LEFT OUTER JOIN\r\n                Perms AS P WITH (NOLOCK)\r\n            ON\r\n                RA.SiteId = P.SiteId AND\r\n                RA.ScopeId = P.ScopeId\r\n            WHERE\r\n                P.SiteId IS NULL\r\n            ";

		// Token: 0x04002EF9 RID: 12025
		private const string sqlstrDetectDuplicateContentTypes = "\r\n            SELECT\r\n                Class, ContentTypeId, Scope\r\n            FROM\r\n                ContentTypes WITH (NOLOCK)\r\n            WHERE\r\n                SiteId = @SiteId AND\r\n                DeleteTransactionId = 0x\r\n            GROUP BY\r\n                SiteId, Class, ContentTypeId, Scope\r\n            HAVING\r\n                COUNT(1) > 1\r\n            ";

		// Token: 0x04002EFA RID: 12026
		private const string sqlstrRepairDuplicateContentTypes = "\r\n            DECLARE @DuplicateContentTypes TABLE (SiteId uniqueidentifier, Class tinyint, ContentTypeId tContentTypeId, Scope nvarchar(256))\r\n            \r\n            INSERT INTO\r\n                @DuplicateContentTypes\r\n            SELECT\r\n                SiteId, Class, ContentTypeId, Scope\r\n            FROM\r\n                ContentTypes\r\n            WHERE\r\n                SiteId = @SiteIdToFix AND\r\n                DeleteTransactionId = 0x\r\n            GROUP BY\r\n                SiteId, Class, ContentTypeId, Scope\r\n            HAVING\r\n                COUNT(1) > 1\r\n\r\n            SELECT\r\n                Class, ContentTypeId, Scope\r\n            FROM\r\n                @DuplicateContentTypes\r\n            \r\n            DECLARE @SiteId uniqueidentifier,\r\n                    @Class tinyint, \r\n                    @ContentTypeId tContentTypeId,\r\n                    @Scope nvarchar(256)\r\n            \r\n            DECLARE curDuplicateCtScopeId CURSOR LOCAL FAST_FORWARD FOR \r\n            SELECT \r\n                SiteId, Class, ContentTypeId, Scope\r\n            FROM \r\n                @DuplicateContentTypes\r\n            \r\n            OPEN curDuplicateCtScopeId\r\n            FETCH NEXT FROM curDuplicateCtScopeId INTO @SiteId, @Class, @ContentTypeId, @Scope\r\n            WHILE (@@FETCH_STATUS = 0)\r\n            BEGIN\r\n                  BEGIN TRAN\r\n                        ; WITH CTE (RN) AS \r\n                        (\r\n                        SELECT ROW_NUMBER() OVER (ORDER BY Version DESC) AS RN\r\n                        FROM ContentTypes WITH (XLOCK, SERIALIZABLE)\r\n                        WHERE SiteId = @SiteId AND\r\n                              Class = @Class AND\r\n                              ContentTypeId = @ContentTypeId AND\r\n                              Scope = @Scope AND\r\n                              DeleteTransactionId = 0x\r\n                        )\r\n                        DELETE FROM CTE WHERE RN > 1\r\n                COMMIT TRAN\r\n                \r\n                FETCH NEXT FROM curDuplicateCtScopeId INTO @SiteId, @Class, @ContentTypeId, @Scope\r\n            END\r\n            CLOSE curDuplicateCtScopeId\r\n            DEALLOCATE curDuplicateCtScopeId\r\n            ";

		// Token: 0x04002EFB RID: 12027
		private SPContentDatabase m_db;
	}
}
