using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Net.Mail;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPPreviewSitesManager
{
	private const string sqlstrCheckUrlLength = "\r\n            SELECT TOP 10\r\n                DirName, LeafName, DATALENGTH(DirName)/2, DATALENGTH(dbo.fn_GetFullUrl(DirName, LeafName))/2\r\n            FROM\r\n                TVF_Docs_NoLock_DirNameEqLike_Value(@SiteId, @DirName, dbo.fn_EscapeForLike(@DirName, 1))\r\n            WHERE\r\n                DATALENGTH(dbo.fn_GetFullUrl(DirName, LeafName))/2 > @MaxLength OR\r\n                DATALENGTH(DirName)/2 > @MaxDirLength\r\n            ORDER BY\r\n                DATALENGTH(dbo.fn_GetFullUrl(DirName, LeafName))/2 DESC\r\n            ";

	internal static void RequestNewPreviewSite(SPSite site, bool upgrade, bool sendemail)
	{
		if (site.HasEvalSite())
		{
			throw new InvalidOperationException(SPResource.GetString("EvalForSiteWithEvalException", site.Url));
		}
		if (site.IsEvalSite)
		{
			throw new InvalidOperationException(SPResource.GetString("EvalForEvalException", site.Url));
		}
		if (site.CompatibilityLevel >= site.ContentDatabase.SchemaVersion.Major || site.CompatibilityLevel >= 15)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidCompatiblityLevelForEvalSitesException", site.Url, site.CompatibilityLevel, site.CompatibilityLevel - 1, site.ContentDatabase.SchemaVersion.Major));
		}
		if (site.Usage.Storage / 1048576 > site.WebApplication.MaxSizeForSelfServiceEvalSiteCreationMB && !site.WebApplication.Farm.CurrentUserIsAdministrator())
		{
			throw new SPException(SPResource.GetString("SPSiteTooBigException", site.Url, (int)(site.WebApplication.MaxSizeForSelfServiceEvalSiteCreationMB / 1024)));
		}
		CheckForExcessiveUrlLength(site, throwException: true);
		CreatePreviewSiteRequest(site, upgrade, sendemail);
		if (sendemail)
		{
			using (SPSmtpClient sPSmtpClient = new SPSmtpClient(site.WebApplication))
			{
				System.Net.Mail.MailMessage evalSiteRequestedMailMessage = MailMessages.GetEvalSiteRequestedMailMessage(site);
				sPSmtpClient.TrySend(evalSiteRequestedMailMessage);
			}
		}
	}

	internal static IEnumerable<SPPreviewSiteRequest> GetPendingRequestsBatch(SPContentDatabase db)
	{
		SPChunkedArrayList<SPPreviewSiteRequest> sPChunkedArrayList = new SPChunkedArrayList<SPPreviewSiteRequest>(1000);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetPendingEvalSiteRequestsBatch(100);
		using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sPSqlCommand);
		while (sqlDataReader.Read())
		{
			sPChunkedArrayList.Append(new SPPreviewSiteRequest(sqlDataReader));
		}
		return sPChunkedArrayList;
	}

	internal static SPPreviewSiteRequest GetPendingRequestStatus(SPSite site)
	{
		return GetPendingRequestStatus(site.ContentDatabase, site.ID);
	}

	internal static SPPreviewSiteRequest GetPendingRequestStatus(SPContentDatabase db, Guid SiteId)
	{
		SPPreviewSiteRequest result = null;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetEvalSiteRequestStatus(SiteId);
		using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sPSqlCommand);
		while (sqlDataReader.Read())
		{
			result = new SPPreviewSiteRequest(sqlDataReader);
		}
		return result;
	}

	internal static void SetPreviewRequestState(SPContentDatabase db, SPPreviewSiteRequest request)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetEvalSiteRequestStatus(request.SiteId, request.LastProcessDate, (byte)request.Status, request.RetryCount, object.Equals(request.EvalSiteId, Guid.Empty) ? ((Guid?)null) : new Guid?(request.EvalSiteId), object.Equals(request.DestinationDatabaseId, Guid.Empty) ? ((Guid?)null) : new Guid?(request.DestinationDatabaseId));
		db.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal static string GetUrlForEvalSite(SPSite site)
	{
		string text = null;
		string text2 = null;
		if (site.ServerRelativeUrl == "/")
		{
			text = GetManagedPathForEvalSite(site);
			if (text == null)
			{
				return null;
			}
			text2 = site.ServerUrl + "/" + text + "/root-eval";
		}
		else if (IsSitePrefixExplicitInclusion(site))
		{
			text = GetManagedPathForEvalSite(site);
			text2 = site.ServerUrl + "/" + text + "/" + site.ServerRelativeUrl.TrimStart('/').Replace('/', '-') + "-eval";
		}
		else
		{
			text2 = site.Url + "-eval";
		}
		string format = text2 + "{0}";
		while (SPSite.Exists(new Uri(text2), checkContentDb: true))
		{
			Random random = new Random();
			text2 = string.Format(CultureInfo.InvariantCulture, format, new object[1] { random.Next() });
		}
		return text2;
	}

	internal static void MarkAsEvalSite(SPSite evalSite, SPSite sourceSite)
	{
		DateTime value = DateTime.UtcNow + new TimeSpan(evalSite.WebApplication.UpgradeEvalSitesRetentionDays, 0, 0, 0);
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_MarkAsEvalSite(evalSite.ID, sourceSite.ID, value))
		{
			evalSite.ContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		evalSite.WebApplication.ConfigurationDatabase.SetSourceSiteId(evalSite.ID, sourceSite.ID);
	}

	internal static void MarkAsSourceSite(SPSite sourceSite, SPSite evalSite)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_MarkAsSourceSite(evalSite?.ID, sourceSite.ID);
		sourceSite.ContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal static bool CheckForExcessiveUrlLength(SPSite site, bool throwException)
	{
		bool flag = false;
		string urlForEvalSite = GetUrlForEvalSite(site);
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
				using SqlDataReader sqlDataReader = site.ContentDatabase.SqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					flag = true;
					string baseUrlPath = sqlDataReader.GetString(0);
					string additionalNodes = sqlDataReader.GetString(1);
					string item = SPUrlUtility.CombineUrl(site.ServerUrl, SPUrlUtility.CombineUrl(baseUrlPath, additionalNodes));
					list.Add(item);
				}
			}
			foreach (string item2 in list)
			{
				ULS.SendTraceTag(4333787u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Eval sites: Found overly long url {0} in eval site for site [{1}] [{2}], which prevents eval site creation.", item2, site.Url, site.ID.ToString());
			}
			if (flag && throwException)
			{
				site.Request.ThrowUrlTooLongError(list[0]);
			}
		}
		return flag;
	}

	internal static void DeletePreviewRequest(SPContentDatabase db, Guid siteId)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteEvalSiteRequest(siteId);
		try
		{
			db.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(911500u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Eval sites: Unable to delete the preview request. Exception: [{0}]", ex);
			throw;
		}
	}

	internal static IEnumerable<SPPreviewSiteInfo> GetPreviewSitesNearingExpiry(SPContentDatabase db)
	{
		SPChunkedArrayList<SPPreviewSiteInfo> sPChunkedArrayList = new SPChunkedArrayList<SPPreviewSiteInfo>(1000);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetEvalSitesNearingExpiry(DateTime.UtcNow + new TimeSpan(2, 0, 0, 0));
		using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sPSqlCommand);
		while (sqlDataReader.Read())
		{
			SPPreviewSiteInfo sPPreviewSiteInfo = new SPPreviewSiteInfo();
			sPPreviewSiteInfo.SiteId = sqlDataReader.GetGuid(0);
			sPPreviewSiteInfo.SourceSiteId = sqlDataReader.GetGuid(1);
			sPPreviewSiteInfo.ExpirationDate = sqlDataReader.GetDateTime(2);
			sPPreviewSiteInfo.SiteSubscriptionId = Guid.Empty;
			SPPreviewSiteInfo sPPreviewSiteInfo2 = sPPreviewSiteInfo;
			if (!sqlDataReader.IsDBNull(3))
			{
				byte[] array = new byte[16];
				sqlDataReader.GetBytes(3, 0L, array, 0, array.Length);
				sPPreviewSiteInfo2.SiteSubscriptionId = new Guid(array);
			}
			sPChunkedArrayList.Append(sPPreviewSiteInfo2);
		}
		return sPChunkedArrayList;
	}

	private static void CreatePreviewSiteRequest(SPSite site, bool upgrade, bool sendEmail)
	{
		SqlSession sqlSession = site.ContentDatabase.SqlSession;
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.UpgradeSite, site.RootWeb))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_NewEvalSiteRequest(site.ID, DateTime.UtcNow, 0, upgrade, (site.SiteSubscription != null) ? new Guid?(site.SiteSubscription.Id.Id) : ((Guid?)null), sendEmail);
			try
			{
				sqlSession.ExecuteNonQuery(sPSqlCommand);
			}
			catch (SqlException ex)
			{
				if (ex.Number == 2627)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "EvalRequestExistsException", site.ID));
				}
				SPUtility.ThrowSPExceptionWithTraceTag(1622676u, ULSCat.msoulscat_WSS_General, "EvalRequestSqlException", site.ID, ex);
			}
		}
	}

	private static bool IsSitePrefixExplicitInclusion(SPSite site)
	{
		if (SPUtility.StsCompareStrings(site.ServerRelativeUrl, "/"))
		{
			return true;
		}
		string str = site.ServerRelativeUrl.TrimStart('/').TrimEnd('/');
		foreach (SPPrefix prefix in site.WebApplication.Prefixes)
		{
			if (SPUtility.StsCompareStrings(prefix.Name, str))
			{
				if (prefix.PrefixType == SPPrefixType.ExplicitInclusion)
				{
					return true;
				}
				return false;
			}
		}
		SPPrefix matchedPrefix = null;
		site.WebApplication.WebService.HostHeaderPrefixes.FindSiteRoot(site.ServerRelativeUrl, out matchedPrefix);
		if (matchedPrefix != null && matchedPrefix.PrefixType == SPPrefixType.ExplicitInclusion)
		{
			ULS.SendTraceTag(4039123u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Eval sites: Found host header prefix {0} for site [{1}], ID [{2}]", matchedPrefix.Name, site.Url, site.ID.ToString());
			return true;
		}
		return false;
	}

	private static string GetManagedPathForEvalSite(SPSite site)
	{
		SPPrefix sPPrefix = null;
		SPPrefix sPPrefix2 = null;
		foreach (SPPrefix prefix in site.WebApplication.Prefixes)
		{
			if (prefix.PrefixType == SPPrefixType.WildcardInclusion)
			{
				if (sPPrefix == null)
				{
					sPPrefix = prefix;
				}
				if (SPUtility.StsCompareStrings(prefix.Name, "/sites"))
				{
					sPPrefix2 = prefix;
					break;
				}
			}
		}
		if (sPPrefix2 != null)
		{
			return sPPrefix2.Name;
		}
		return sPPrefix?.Name;
	}
}
