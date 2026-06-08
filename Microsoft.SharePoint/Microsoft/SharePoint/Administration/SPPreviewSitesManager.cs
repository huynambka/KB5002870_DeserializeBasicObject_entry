using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Net.Mail;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000982 RID: 2434
	internal static class SPPreviewSitesManager
	{
		// Token: 0x060064B4 RID: 25780 RVA: 0x002F7490 File Offset: 0x002F5690
		internal static void RequestNewPreviewSite(SPSite site, bool upgrade, bool sendemail)
		{
			if (site.HasEvalSite())
			{
				throw new InvalidOperationException(SPResource.GetString("EvalForSiteWithEvalException", new object[] { site.Url }));
			}
			if (site.IsEvalSite)
			{
				throw new InvalidOperationException(SPResource.GetString("EvalForEvalException", new object[] { site.Url }));
			}
			if (site.CompatibilityLevel >= site.ContentDatabase.SchemaVersion.Major || site.CompatibilityLevel >= 15)
			{
				throw new InvalidOperationException(SPResource.GetString("InvalidCompatiblityLevelForEvalSitesException", new object[]
				{
					site.Url,
					site.CompatibilityLevel,
					site.CompatibilityLevel - 1,
					site.ContentDatabase.SchemaVersion.Major
				}));
			}
			if (site.Usage.Storage / 1048576L > site.WebApplication.MaxSizeForSelfServiceEvalSiteCreationMB && !site.WebApplication.Farm.CurrentUserIsAdministrator())
			{
				throw new SPException(SPResource.GetString("SPSiteTooBigException", new object[]
				{
					site.Url,
					(int)(site.WebApplication.MaxSizeForSelfServiceEvalSiteCreationMB / 1024L)
				}));
			}
			SPPreviewSitesManager.CheckForExcessiveUrlLength(site, true);
			SPPreviewSitesManager.CreatePreviewSiteRequest(site, upgrade, sendemail);
			if (sendemail)
			{
				using (SPSmtpClient spsmtpClient = new SPSmtpClient(site.WebApplication))
				{
					MailMessage evalSiteRequestedMailMessage = MailMessages.GetEvalSiteRequestedMailMessage(site);
					spsmtpClient.TrySend(evalSiteRequestedMailMessage);
				}
			}
		}

		// Token: 0x060064B5 RID: 25781 RVA: 0x002F762C File Offset: 0x002F582C
		internal static IEnumerable<SPPreviewSiteRequest> GetPendingRequestsBatch(SPContentDatabase db)
		{
			SPChunkedArrayList<SPPreviewSiteRequest> spchunkedArrayList = new SPChunkedArrayList<SPPreviewSiteRequest>(1000);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetPendingEvalSiteRequestsBatch(new int?(100)))
			{
				using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						spchunkedArrayList.Append(new SPPreviewSiteRequest(sqlDataReader));
					}
				}
			}
			return spchunkedArrayList;
		}

		// Token: 0x060064B6 RID: 25782 RVA: 0x002F76B0 File Offset: 0x002F58B0
		internal static SPPreviewSiteRequest GetPendingRequestStatus(SPSite site)
		{
			return SPPreviewSitesManager.GetPendingRequestStatus(site.ContentDatabase, site.ID);
		}

		// Token: 0x060064B7 RID: 25783 RVA: 0x002F76C4 File Offset: 0x002F58C4
		internal static SPPreviewSiteRequest GetPendingRequestStatus(SPContentDatabase db, Guid SiteId)
		{
			SPPreviewSiteRequest sppreviewSiteRequest = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetEvalSiteRequestStatus(new Guid?(SiteId)))
			{
				using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						sppreviewSiteRequest = new SPPreviewSiteRequest(sqlDataReader);
					}
				}
			}
			return sppreviewSiteRequest;
		}

		// Token: 0x060064B8 RID: 25784 RVA: 0x002F7738 File Offset: 0x002F5938
		internal static void SetPreviewRequestState(SPContentDatabase db, SPPreviewSiteRequest request)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetEvalSiteRequestStatus(new Guid?(request.SiteId), new DateTime?(request.LastProcessDate), new byte?((byte)request.Status), new int?(request.RetryCount), object.Equals(request.EvalSiteId, Guid.Empty) ? null : new Guid?(request.EvalSiteId), object.Equals(request.DestinationDatabaseId, Guid.Empty) ? null : new Guid?(request.DestinationDatabaseId)))
			{
				db.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x060064B9 RID: 25785 RVA: 0x002F780C File Offset: 0x002F5A0C
		internal static string GetUrlForEvalSite(SPSite site)
		{
			string text2;
			if (site.ServerRelativeUrl == "/")
			{
				string text = SPPreviewSitesManager.GetManagedPathForEvalSite(site);
				if (text == null)
				{
					return null;
				}
				text2 = site.ServerUrl + "/" + text + "/root-eval";
			}
			else if (SPPreviewSitesManager.IsSitePrefixExplicitInclusion(site))
			{
				string text = SPPreviewSitesManager.GetManagedPathForEvalSite(site);
				text2 = string.Concat(new string[]
				{
					site.ServerUrl,
					"/",
					text,
					"/",
					site.ServerRelativeUrl.TrimStart(new char[] { '/' }).Replace('/', '-'),
					"-eval"
				});
			}
			else
			{
				text2 = site.Url + "-eval";
			}
			string text3 = text2 + "{0}";
			while (SPSite.Exists(new Uri(text2), true))
			{
				Random random = new Random();
				text2 = string.Format(CultureInfo.InvariantCulture, text3, new object[] { random.Next() });
			}
			return text2;
		}

		// Token: 0x060064BA RID: 25786 RVA: 0x002F7924 File Offset: 0x002F5B24
		internal static void MarkAsEvalSite(SPSite evalSite, SPSite sourceSite)
		{
			DateTime dateTime = DateTime.UtcNow + new TimeSpan(evalSite.WebApplication.UpgradeEvalSitesRetentionDays, 0, 0, 0);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_MarkAsEvalSite(new Guid?(evalSite.ID), new Guid?(sourceSite.ID), new DateTime?(dateTime)))
			{
				evalSite.ContentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
			evalSite.WebApplication.ConfigurationDatabase.SetSourceSiteId(evalSite.ID, sourceSite.ID);
		}

		// Token: 0x060064BB RID: 25787 RVA: 0x002F79C0 File Offset: 0x002F5BC0
		internal static void MarkAsSourceSite(SPSite sourceSite, SPSite evalSite)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_MarkAsSourceSite((evalSite == null) ? null : new Guid?(evalSite.ID), new Guid?(sourceSite.ID)))
			{
				sourceSite.ContentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x060064BC RID: 25788 RVA: 0x002F7A2C File Offset: 0x002F5C2C
		internal static bool CheckForExcessiveUrlLength(SPSite site, bool throwException)
		{
			bool flag = false;
			string urlForEvalSite = SPPreviewSitesManager.GetUrlForEvalSite(site);
			Uri uri = new Uri(urlForEvalSite);
			string pathAndQuery = uri.PathAndQuery;
			string text = SPUtility.ServerUrlToStoreUrl(pathAndQuery);
			string text2 = SPUtility.ServerUrlToStoreUrl(site.ServerRelativeUrl);
			if (text.Length > text2.Length)
			{
				List<string> list = new List<string>();
				using (SqlCommand sqlCommand = new SqlCommand("\r\n            SELECT TOP 10\r\n                DirName, LeafName, DATALENGTH(DirName)/2, DATALENGTH(dbo.fn_GetFullUrl(DirName, LeafName))/2\r\n            FROM\r\n                TVF_Docs_NoLock_DirNameEqLike_Value(@SiteId, @DirName, dbo.fn_EscapeForLike(@DirName, 1))\r\n            WHERE\r\n                DATALENGTH(dbo.fn_GetFullUrl(DirName, LeafName))/2 > @MaxLength OR\r\n                DATALENGTH(DirName)/2 > @MaxDirLength\r\n            ORDER BY\r\n                DATALENGTH(dbo.fn_GetFullUrl(DirName, LeafName))/2 DESC\r\n            "))
				{
					sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = site.ID;
					sqlCommand.Parameters.Add("@DirName", SqlDbType.NVarChar).Value = text2;
					sqlCommand.Parameters.Add("@MaxDirLength", SqlDbType.Int).Value = SPGlobal.MAX_DIRNAME_LENGTH + text2.Length - text.Length;
					sqlCommand.Parameters.Add("@MaxLength", SqlDbType.Int).Value = SPGlobal.MAX_FULL_URL_LENGTH + text2.Length - text.Length;
					using (SqlDataReader sqlDataReader = site.ContentDatabase.SqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							flag = true;
							string @string = sqlDataReader.GetString(0);
							string string2 = sqlDataReader.GetString(1);
							string text3 = SPUrlUtility.CombineUrl(site.ServerUrl, SPUrlUtility.CombineUrl(@string, string2));
							list.Add(text3);
						}
					}
				}
				foreach (string text4 in list)
				{
					ULS.SendTraceTag(4333787U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Eval sites: Found overly long url {0} in eval site for site [{1}] [{2}], which prevents eval site creation.", new object[]
					{
						text4,
						site.Url,
						site.ID.ToString()
					});
				}
				if (flag && throwException)
				{
					site.Request.ThrowUrlTooLongError(list[0]);
				}
			}
			return flag;
		}

		// Token: 0x060064BD RID: 25789 RVA: 0x002F7C78 File Offset: 0x002F5E78
		internal static void DeletePreviewRequest(SPContentDatabase db, Guid siteId)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteEvalSiteRequest(new Guid?(siteId)))
			{
				try
				{
					db.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(911500U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Eval sites: Unable to delete the preview request. Exception: [{0}]", new object[] { ex });
					throw;
				}
			}
		}

		// Token: 0x060064BE RID: 25790 RVA: 0x002F7CF4 File Offset: 0x002F5EF4
		internal static IEnumerable<SPPreviewSiteInfo> GetPreviewSitesNearingExpiry(SPContentDatabase db)
		{
			SPChunkedArrayList<SPPreviewSiteInfo> spchunkedArrayList = new SPChunkedArrayList<SPPreviewSiteInfo>(1000);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetEvalSitesNearingExpiry(new DateTime?(DateTime.UtcNow + new TimeSpan(2, 0, 0, 0))))
			{
				using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						SPPreviewSiteInfo sppreviewSiteInfo = new SPPreviewSiteInfo
						{
							SiteId = sqlDataReader.GetGuid(0),
							SourceSiteId = sqlDataReader.GetGuid(1),
							ExpirationDate = sqlDataReader.GetDateTime(2),
							SiteSubscriptionId = Guid.Empty
						};
						if (!sqlDataReader.IsDBNull(3))
						{
							byte[] array = new byte[16];
							sqlDataReader.GetBytes(3, 0L, array, 0, array.Length);
							sppreviewSiteInfo.SiteSubscriptionId = new Guid(array);
						}
						spchunkedArrayList.Append(sppreviewSiteInfo);
					}
				}
			}
			return spchunkedArrayList;
		}

		// Token: 0x060064BF RID: 25791 RVA: 0x002F7DF4 File Offset: 0x002F5FF4
		private static void CreatePreviewSiteRequest(SPSite site, bool upgrade, bool sendEmail)
		{
			SqlSession sqlSession = site.ContentDatabase.SqlSession;
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.UpgradeSite, site.RootWeb))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_NewEvalSiteRequest(new Guid?(site.ID), new DateTime?(DateTime.UtcNow), new byte?(0), new bool?(upgrade), (site.SiteSubscription != null) ? new Guid?(site.SiteSubscription.Id.Id) : null, new bool?(sendEmail)))
				{
					try
					{
						sqlSession.ExecuteNonQuery(spsqlCommand);
					}
					catch (SqlException ex)
					{
						if (ex.Number == 2627)
						{
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "EvalRequestExistsException", new object[] { site.ID }));
						}
						SPUtility.ThrowSPExceptionWithTraceTag(1622676U, ULSCat.msoulscat_WSS_General, "EvalRequestSqlException", new object[] { site.ID, ex });
					}
				}
			}
		}

		// Token: 0x060064C0 RID: 25792 RVA: 0x002F7F30 File Offset: 0x002F6130
		private static bool IsSitePrefixExplicitInclusion(SPSite site)
		{
			if (SPUtility.StsCompareStrings(site.ServerRelativeUrl, "/"))
			{
				return true;
			}
			string text = site.ServerRelativeUrl.TrimStart(new char[] { '/' }).TrimEnd(new char[] { '/' });
			foreach (object obj in site.WebApplication.Prefixes)
			{
				SPPrefix spprefix = (SPPrefix)obj;
				if (SPUtility.StsCompareStrings(spprefix.Name, text))
				{
					if (spprefix.PrefixType == SPPrefixType.ExplicitInclusion)
					{
						return true;
					}
					return false;
				}
			}
			SPPrefix spprefix2 = null;
			site.WebApplication.WebService.HostHeaderPrefixes.FindSiteRoot(site.ServerRelativeUrl, out spprefix2);
			if (spprefix2 != null && spprefix2.PrefixType == SPPrefixType.ExplicitInclusion)
			{
				ULS.SendTraceTag(4039123U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Eval sites: Found host header prefix {0} for site [{1}], ID [{2}]", new object[]
				{
					spprefix2.Name,
					site.Url,
					site.ID.ToString()
				});
				return true;
			}
			return false;
		}

		// Token: 0x060064C1 RID: 25793 RVA: 0x002F8074 File Offset: 0x002F6274
		private static string GetManagedPathForEvalSite(SPSite site)
		{
			SPPrefix spprefix = null;
			SPPrefix spprefix2 = null;
			foreach (object obj in site.WebApplication.Prefixes)
			{
				SPPrefix spprefix3 = (SPPrefix)obj;
				if (spprefix3.PrefixType == SPPrefixType.WildcardInclusion)
				{
					if (spprefix == null)
					{
						spprefix = spprefix3;
					}
					if (SPUtility.StsCompareStrings(spprefix3.Name, "/sites"))
					{
						spprefix2 = spprefix3;
						break;
					}
				}
			}
			string text;
			if (spprefix2 != null)
			{
				text = spprefix2.Name;
			}
			else if (spprefix != null)
			{
				text = spprefix.Name;
			}
			else
			{
				text = null;
			}
			return text;
		}

		// Token: 0x04003BFB RID: 15355
		private const string sqlstrCheckUrlLength = "\r\n            SELECT TOP 10\r\n                DirName, LeafName, DATALENGTH(DirName)/2, DATALENGTH(dbo.fn_GetFullUrl(DirName, LeafName))/2\r\n            FROM\r\n                TVF_Docs_NoLock_DirNameEqLike_Value(@SiteId, @DirName, dbo.fn_EscapeForLike(@DirName, 1))\r\n            WHERE\r\n                DATALENGTH(dbo.fn_GetFullUrl(DirName, LeafName))/2 > @MaxLength OR\r\n                DATALENGTH(DirName)/2 > @MaxDirLength\r\n            ORDER BY\r\n                DATALENGTH(dbo.fn_GetFullUrl(DirName, LeafName))/2 DESC\r\n            ";
	}
}
