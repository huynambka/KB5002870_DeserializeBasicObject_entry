using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("84843690-3F4C-48EC-9EA3-A3AB9E44549D")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPSiteLookupRefreshJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-sitelookup-refresh";

	public override string DisplayName => SPResource.GetString("TimerJobTitleSiteLookupRefresh");

	public override string Description => SPResource.GetString("SPSiteLookupRefreshJobDefinitionJobDescription");

	public SPSiteLookupRefreshJobDefinition()
	{
	}

	public SPSiteLookupRefreshJobDefinition(string name, SPTimerService service)
		: base(name, service, null, SPJobLockType.None)
	{
	}

	protected override void Validate()
	{
		if (base.IsDisabled)
		{
			throw new SPException(SPResource.GetString("JobCannotBeDisabled", DisplayName));
		}
		base.Validate();
	}

	public override void Delete()
	{
		throw new InvalidOperationException();
	}

	public override void Execute(Guid targetInstanceId)
	{
		if (!SPSiteCache.IsFileSystemCacheEnabled)
		{
			ULS.SendTraceTag(6304783u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The Execution of SPSiteLookupRefreshJob does nothing because SPSiteCache.IsFileSystemCacheEnabled is false.");
			return;
		}
		SPDatabase internalSiteMapProviderDatabase = SPWebService.ContentService.InternalSiteMapProviderDatabase;
		SPSiteFileSystemCache fSCache = SPSiteCache.FSCache;
		long lastRefreshRowVersion = fSCache.LastRefreshRowVersion;
		ULS.SendTraceTag(6304784u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPSiteLookupRefreshJob is executed against database {0} based on last refresh row version {1} from file system cache.", internalSiteMapProviderDatabase.Name, lastRefreshRowVersion);
		switch (lastRefreshRowVersion)
		{
		case 0L:
			ULS.SendTraceTag(6304785u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteLookupRefreshJob is executed first time - start the bootstraping.");
			SPSiteCache.BootstrapFileSystemSiteCache();
			lastRefreshRowVersion = GetNewestRowVersion(internalSiteMapProviderDatabase, lastRefreshRowVersion);
			fSCache.LastRefreshRowVersion = lastRefreshRowVersion;
			ULS.SendTraceTag(6304786u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteLookupRefreshJob is bootstrapped.");
			break;
		case long.MaxValue:
			ULS.SendTraceTag(6304787u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPSiteCache in file system has a corrupted refresh row version.  Force cleanup and rebuild the cache.");
			fSCache.InvalidateCache();
			break;
		default:
			RefreshFSCache(internalSiteMapProviderDatabase, lastRefreshRowVersion);
			break;
		}
	}

	private long GetNewestRowVersion(SPDatabase db, long lastRefreshRowVersion)
	{
		long num = 0L;
		try
		{
			using SqlCommand command = new SqlCommand("SELECT MAX(Version) FROM SiteMap (NOLOCK)");
			byte[] array = new byte[8];
			using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(command);
			if (sqlDataReader.Read())
			{
				sqlDataReader.GetBytes(0, 0L, array, 0, 8);
				byte[] array2 = array;
				foreach (byte b in array2)
				{
					num = (num << 8) | b;
				}
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(6304788u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "GetNewestRowVersion: Exception in fetching newest row version. Exception message :{0}", ex.Message);
			num = lastRefreshRowVersion;
		}
		return num;
	}

	private void RefreshFSCache(SPDatabase db, long lastRefreshRowVersion)
	{
		long newestRowVersion = GetNewestRowVersion(db, lastRefreshRowVersion);
		if (newestRowVersion <= lastRefreshRowVersion)
		{
			return;
		}
		using (SPSqlCommand sPSqlCommand = new SPSqlCommand())
		{
			if (db is SPSiteMapDatabase)
			{
				sPSqlCommand.SetQuery("SELECT DISTINCT SM.Id, DR.ApplicationId, SM.Path, SM.HostHeaderIsSiteName, UM.Scheme FROM SiteMap AS SM WITH (NOLOCK,INDEX=IX_SiteMap_DatabaseId_Path) LEFT JOIN SiteUrlMap AS UM WITH (NOLOCK,FORCESEEK,INDEX=IX_SiteUrlMap_SiteId) ON SM.Id = UM.SiteId AND SM.DeleteTransactionId = UM.DeleteTransactionId INNER JOIN DatabaseRegistration AS DR WITH (NOLOCK,FORCESEEK,INDEX=IX_DatabaseRegistration_DatabaseId_FarmId_ApplicationId) ON SM.DatabaseId = DR.DatabaseId WHERE FarmId = @FarmId AND Version > @RowVersion");
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((base.Farm == null) ? SPFarm.Local.Id : base.Farm.Id);
				sPSqlCommand.Parameters.Add("@RowVersion", SqlDbType.BigInt).Value = lastRefreshRowVersion;
			}
			else
			{
				sPSqlCommand.SetQuery("SELECT DISTINCT SM.ID, SM.ApplicationId, SM.Path, SM.HostHeaderIsSiteName, UM.Scheme FROM SiteMap AS SM WITH (NOLOCK,INDEX=IX_SiteMap_ApplicationId_Path) LEFT JOIN SiteUrlMap AS UM WITH (NOLOCK,FORCESEEK,INDEX=IX_SiteUrlMap_SiteId) ON SM.Id = UM.SiteId AND SM.DeleteTransactionId = UM.DeleteTransactionId WHERE Version > @RowVersion");
				sPSqlCommand.Parameters.Add("@RowVersion", SqlDbType.BigInt).Value = lastRefreshRowVersion;
			}
			using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			int num = 0;
			while (sqlDataReader.Read())
			{
				Guid guid = sqlDataReader.GetGuid(0);
				Guid guid2 = sqlDataReader.GetGuid(1);
				string text = sqlDataReader.GetString(2);
				bool boolean = sqlDataReader.GetBoolean(3);
				string text2 = (sqlDataReader.IsDBNull(4) ? string.Empty : SPHostHeaderSiteUri.GetSchemeString((SPHostHeaderSiteUriScheme)sqlDataReader.GetByte(4)));
				if (!(guid != Guid.Empty))
				{
					continue;
				}
				SPSiteCache.SiteIdLookupFSCache.Remove(guid);
				string combinedSitePathKey = SPSiteFileSystemCacheHelper.GetCombinedSitePathKey(guid2, text);
				SPSiteCache.SiteLookupFSCache.Remove(combinedSitePathKey);
				if (!boolean || !(text2 != string.Empty))
				{
					continue;
				}
				SPFarm sPFarm = ((base.Farm == null) ? SPFarm.Local : base.Farm);
				List<SPSiteUrl> urlsForHostHeaderSite = sPFarm.ConfigurationDatabase.GetUrlsForHostHeaderSite(guid);
				Uri url = new Uri(text2 + "://" + text);
				SPSiteUrl sPSiteUrl = new SPSiteUrl();
				sPSiteUrl.Url = url;
				bool flag = false;
				foreach (SPSiteUrl item in urlsForHostHeaderSite)
				{
					if (item.EqualsTo(sPSiteUrl))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					urlsForHostHeaderSite.Add(sPSiteUrl);
				}
				foreach (SPSiteUrl item2 in urlsForHostHeaderSite)
				{
					string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(item2.Url, sPFarm);
					string text3 = null;
					string appSiteDomainPrefix = null;
					string subscriptionName = null;
					string appSiteDomainId = null;
					string appWebDomainId = null;
					bool flag2 = false;
					text3 = ((!SPUtility.IsAppWebUrl(item2.Url, SPUtility.AppWebUrlParsing.AppSiteDomainPrefix | SPUtility.AppWebUrlParsing.SubscriptionName, ref appSiteDomainPrefix, ref subscriptionName, ref appSiteDomainId, ref appWebDomainId, verifyAppDomain: true)) ? SPSiteCache.GetLookupString(hostHeaderLookupKey, SPHostHeaderSiteUri.SchemeFromUri(item2.Url)) : SPSiteCache.GetLookupString(appSiteDomainPrefix, SPHostHeaderSiteUri.SchemeFromUri(item2.Url)));
					SPSiteCache.SiteMultiUrlLookupFSCache.Remove(text3);
				}
				num++;
			}
			ULS.SendTraceTag(6304789u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteLookupRefreshJob refreshes {0} sitemap entries last refresh row version {1}, to current row version {2}.", num, lastRefreshRowVersion, newestRowVersion);
		}
		SPSiteFileSystemCache fSCache = SPSiteCache.FSCache;
		fSCache.LastRefreshRowVersion = newestRowVersion;
	}
}
