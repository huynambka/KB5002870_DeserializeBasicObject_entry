using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009D5 RID: 2517
	[Guid("84843690-3F4C-48EC-9EA3-A3AB9E44549D")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPSiteLookupRefreshJobDefinition : SPJobDefinition
	{
		// Token: 0x17001DB1 RID: 7601
		// (get) Token: 0x06006890 RID: 26768 RVA: 0x00314167 File Offset: 0x00312367
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleSiteLookupRefresh", new object[0]);
			}
		}

		// Token: 0x17001DB2 RID: 7602
		// (get) Token: 0x06006891 RID: 26769 RVA: 0x00314179 File Offset: 0x00312379
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSiteLookupRefreshJobDefinitionJobDescription", new object[0]);
			}
		}

		// Token: 0x06006892 RID: 26770 RVA: 0x0031418B File Offset: 0x0031238B
		public SPSiteLookupRefreshJobDefinition()
		{
		}

		// Token: 0x06006893 RID: 26771 RVA: 0x00314193 File Offset: 0x00312393
		public SPSiteLookupRefreshJobDefinition(string name, SPTimerService service)
			: base(name, service, null, SPJobLockType.None)
		{
		}

		// Token: 0x06006894 RID: 26772 RVA: 0x003141A0 File Offset: 0x003123A0
		protected override void Validate()
		{
			if (base.IsDisabled)
			{
				throw new SPException(SPResource.GetString("JobCannotBeDisabled", new object[] { this.DisplayName }));
			}
			base.Validate();
		}

		// Token: 0x06006895 RID: 26773 RVA: 0x003141DC File Offset: 0x003123DC
		public override void Delete()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06006896 RID: 26774 RVA: 0x003141E4 File Offset: 0x003123E4
		public override void Execute(Guid targetInstanceId)
		{
			if (!SPSiteCache.IsFileSystemCacheEnabled)
			{
				ULS.SendTraceTag(6304783U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The Execution of SPSiteLookupRefreshJob does nothing because SPSiteCache.IsFileSystemCacheEnabled is false.");
				return;
			}
			SPDatabase internalSiteMapProviderDatabase = SPWebService.ContentService.InternalSiteMapProviderDatabase;
			SPSiteFileSystemCache fscache = SPSiteCache.FSCache;
			long num = fscache.LastRefreshRowVersion;
			ULS.SendTraceTag(6304784U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPSiteLookupRefreshJob is executed against database {0} based on last refresh row version {1} from file system cache.", new object[] { internalSiteMapProviderDatabase.Name, num });
			if (num == 0L)
			{
				ULS.SendTraceTag(6304785U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteLookupRefreshJob is executed first time - start the bootstraping.");
				SPSiteCache.BootstrapFileSystemSiteCache();
				num = this.GetNewestRowVersion(internalSiteMapProviderDatabase, num);
				fscache.LastRefreshRowVersion = num;
				ULS.SendTraceTag(6304786U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteLookupRefreshJob is bootstrapped.");
				return;
			}
			if (num == 9223372036854775807L)
			{
				ULS.SendTraceTag(6304787U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPSiteCache in file system has a corrupted refresh row version.  Force cleanup and rebuild the cache.");
				fscache.InvalidateCache();
				return;
			}
			this.RefreshFSCache(internalSiteMapProviderDatabase, num);
		}

		// Token: 0x06006897 RID: 26775 RVA: 0x003142D0 File Offset: 0x003124D0
		private long GetNewestRowVersion(SPDatabase db, long lastRefreshRowVersion)
		{
			long num = 0L;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand("SELECT MAX(Version) FROM SiteMap (NOLOCK)"))
				{
					byte[] array = new byte[8];
					using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand))
					{
						if (sqlDataReader.Read())
						{
							sqlDataReader.GetBytes(0, 0L, array, 0, 8);
							foreach (byte b in array)
							{
								num = (num << 8) | (long)((ulong)b);
							}
						}
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(6304788U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "GetNewestRowVersion: Exception in fetching newest row version. Exception message :{0}", new object[] { ex.Message });
				num = lastRefreshRowVersion;
			}
			return num;
		}

		// Token: 0x06006898 RID: 26776 RVA: 0x003143B0 File Offset: 0x003125B0
		private void RefreshFSCache(SPDatabase db, long lastRefreshRowVersion)
		{
			long newestRowVersion = this.GetNewestRowVersion(db, lastRefreshRowVersion);
			if (newestRowVersion > lastRefreshRowVersion)
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					if (db is SPSiteMapDatabase)
					{
						spsqlCommand.SetQuery("SELECT DISTINCT SM.Id, DR.ApplicationId, SM.Path, SM.HostHeaderIsSiteName, UM.Scheme FROM SiteMap AS SM WITH (NOLOCK,INDEX=IX_SiteMap_DatabaseId_Path) LEFT JOIN SiteUrlMap AS UM WITH (NOLOCK,FORCESEEK,INDEX=IX_SiteUrlMap_SiteId) ON SM.Id = UM.SiteId AND SM.DeleteTransactionId = UM.DeleteTransactionId INNER JOIN DatabaseRegistration AS DR WITH (NOLOCK,FORCESEEK,INDEX=IX_DatabaseRegistration_DatabaseId_FarmId_ApplicationId) ON SM.DatabaseId = DR.DatabaseId WHERE FarmId = @FarmId AND Version > @RowVersion");
						spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((base.Farm == null) ? SPFarm.Local.Id : base.Farm.Id);
						spsqlCommand.Parameters.Add("@RowVersion", SqlDbType.BigInt).Value = lastRefreshRowVersion;
					}
					else
					{
						spsqlCommand.SetQuery("SELECT DISTINCT SM.ID, SM.ApplicationId, SM.Path, SM.HostHeaderIsSiteName, UM.Scheme FROM SiteMap AS SM WITH (NOLOCK,INDEX=IX_SiteMap_ApplicationId_Path) LEFT JOIN SiteUrlMap AS UM WITH (NOLOCK,FORCESEEK,INDEX=IX_SiteUrlMap_SiteId) ON SM.Id = UM.SiteId AND SM.DeleteTransactionId = UM.DeleteTransactionId WHERE Version > @RowVersion");
						spsqlCommand.Parameters.Add("@RowVersion", SqlDbType.BigInt).Value = lastRefreshRowVersion;
					}
					using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						int num = 0;
						while (sqlDataReader.Read())
						{
							Guid guid = sqlDataReader.GetGuid(0);
							Guid guid2 = sqlDataReader.GetGuid(1);
							string @string = sqlDataReader.GetString(2);
							bool boolean = sqlDataReader.GetBoolean(3);
							string text = (sqlDataReader.IsDBNull(4) ? string.Empty : SPHostHeaderSiteUri.GetSchemeString((SPHostHeaderSiteUriScheme)sqlDataReader.GetByte(4)));
							if (guid != Guid.Empty)
							{
								SPSiteCache.SiteIdLookupFSCache.Remove(guid);
								string combinedSitePathKey = SPSiteFileSystemCacheHelper.GetCombinedSitePathKey(guid2, @string);
								SPSiteCache.SiteLookupFSCache.Remove(combinedSitePathKey);
								if (boolean && text != string.Empty)
								{
									SPFarm spfarm = ((base.Farm == null) ? SPFarm.Local : base.Farm);
									List<SPSiteUrl> urlsForHostHeaderSite = spfarm.ConfigurationDatabase.GetUrlsForHostHeaderSite(guid);
									Uri uri = new Uri(text + "://" + @string);
									SPSiteUrl spsiteUrl = new SPSiteUrl();
									spsiteUrl.Url = uri;
									bool flag = false;
									foreach (SPSiteUrl spsiteUrl2 in urlsForHostHeaderSite)
									{
										if (spsiteUrl2.EqualsTo(spsiteUrl))
										{
											flag = true;
											break;
										}
									}
									if (!flag)
									{
										urlsForHostHeaderSite.Add(spsiteUrl);
									}
									foreach (SPSiteUrl spsiteUrl3 in urlsForHostHeaderSite)
									{
										string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(spsiteUrl3.Url, spfarm);
										string text2 = null;
										string text3 = null;
										string text4 = null;
										string text5 = null;
										bool flag2 = SPUtility.IsAppWebUrl(spsiteUrl3.Url, SPUtility.AppWebUrlParsing.AppSiteDomainPrefix | SPUtility.AppWebUrlParsing.SubscriptionName, ref text2, ref text3, ref text4, ref text5, true);
										string text6;
										if (flag2)
										{
											text6 = SPSiteCache.GetLookupString(text2, SPHostHeaderSiteUri.SchemeFromUri(spsiteUrl3.Url));
										}
										else
										{
											text6 = SPSiteCache.GetLookupString(hostHeaderLookupKey, SPHostHeaderSiteUri.SchemeFromUri(spsiteUrl3.Url));
										}
										SPSiteCache.SiteMultiUrlLookupFSCache.Remove(text6);
									}
									num++;
								}
							}
						}
						ULS.SendTraceTag(6304789U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteLookupRefreshJob refreshes {0} sitemap entries last refresh row version {1}, to current row version {2}.", new object[] { num, lastRefreshRowVersion, newestRowVersion });
					}
				}
				SPSiteFileSystemCache fscache = SPSiteCache.FSCache;
				fscache.LastRefreshRowVersion = newestRowVersion;
			}
		}

		// Token: 0x04003DE4 RID: 15844
		internal const string DefaultName = "job-sitelookup-refresh";
	}
}
