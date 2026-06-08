using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009D7 RID: 2519
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPSiteMapDatabaseSiteLookupProvider : SPSiteLookupProvider, ISPSiteLookupProviderRecycleBin, ISPSiteLookupProviderEvalSites, ISPSiteLookupProviderHostHeaderMultiUrl, ISPSiteLookupProvider15, ISPSiteLookupProvider16, ISPSiteLookupProvider17, ISPSiteLookupProviderSiteSubscription, ISPSiteLookupProviderAppSiteDomain, ISPSiteLookupProviderSiteMapDatabase, ISPSiteLookupProviderExtensionMap
	{
		// Token: 0x060068B7 RID: 26807 RVA: 0x003152C1 File Offset: 0x003134C1
		internal SPSiteMapDatabaseSiteLookupProvider(SPSiteMapDatabase siteMapDatabase)
		{
			this.m_SiteMapDatabase = siteMapDatabase;
			this.m_configDBSiteLookupProvider = new SPConfigurationDatabaseSiteLookupProvider(this.m_SiteMapDatabase.Farm.ConfigurationDatabase);
		}

		// Token: 0x17001DC1 RID: 7617
		// (get) Token: 0x060068B8 RID: 26808 RVA: 0x003152EC File Offset: 0x003134EC
		internal SPSiteMapDatabase SiteMapDatabase
		{
			get
			{
				SPSiteMapDatabase spsiteMapDatabase = this.m_SiteMapDatabase;
				if (!SPKillSwitch.IsActivated(SPSiteMapDatabaseSiteLookupProvider.s_SPEED_ConfigDB_refreshSiteMapDatabaseFromCacheKillSwitch, "06/15/2016", "refreshSiteMapDatabaseFromCache"))
				{
					if (spsiteMapDatabase != null && SPConfigurationDatabase.Local != null)
					{
						spsiteMapDatabase = (SPSiteMapDatabase)SPConfigurationDatabase.Local.GetObject(spsiteMapDatabase.Id);
					}
					if (spsiteMapDatabase == null)
					{
						spsiteMapDatabase = this.m_SiteMapDatabase;
						ULS.SendTraceTag(19249046U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Monitorable, "SiteMap database was not present in the config cache: using potentially stale SPSiteMapDatabase.");
					}
				}
				return spsiteMapDatabase;
			}
		}

		// Token: 0x060068B9 RID: 26809 RVA: 0x0031536C File Offset: 0x0031356C
		public override SPSiteLookupInfo LookupSite(SPWebApplication application, string sitePath)
		{
			SPSiteLookupInfo spsiteLookupInfo = null;
			if (sitePath.Length > SPConstants.MaximumSiteLength)
			{
				return null;
			}
			if (application is SPAdministrationWebApplication)
			{
				return this.m_configDBSiteLookupProvider.LookupSite(application, sitePath);
			}
			ULS.SendTraceTag(6678088U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for path '{1}' for web app {2}", new object[] { this.SiteMapDatabase, sitePath, application });
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870853U), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPSiteMapDatabaseSiteLookupProvider.LookupSite(application, sitePath)", new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(50U),
				new SPSqlQueryCounter(),
				new SPCPUCycleCounter()
			}))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSiteMap(new Guid?(application.Id), sitePath, new Guid?(SPFarm.Local.Id)))
				{
					if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
					{
						spsqlCommand.Parameters.RemoveAt("@FarmId");
					}
					using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							spsiteLookupInfo = new SPSiteLookupInfo();
							spsiteLookupInfo.ApplicationId = application.Id;
							spsiteLookupInfo.Path = sitePath;
							spsiteLookupInfo.HostHeaderIsSiteName = false;
							spsiteLookupInfo.SiteId = sqlDataReader.GetGuid(0);
							spsiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(1) ? Guid.Empty : sqlDataReader.GetGuid(1));
							spsiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(2);
							spsiteLookupInfo.RedirectUrl = (sqlDataReader.IsDBNull(3) ? null : sqlDataReader.GetString(3));
							if (!sqlDataReader.IsDBNull(5) && !sqlDataReader.IsDBNull(6))
							{
								((ISPSiteLookupInfo)spsiteLookupInfo).SubscriptionName = sqlDataReader.GetString(5);
								((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainId = sqlDataReader.GetString(6);
								((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainPrefix = SPUtility.BuildAppSiteDomainPrefix(((ISPSiteLookupInfo)spsiteLookupInfo).SubscriptionName, ((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainId);
							}
						}
					}
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						throw new InvalidOperationException();
					}
				}
			}
			return spsiteLookupInfo;
		}

		// Token: 0x060068BA RID: 26810 RVA: 0x003155B0 File Offset: 0x003137B0
		public override SPSiteLookupInfo LookupSite(Guid siteId)
		{
			SPSiteLookupInfo spsiteLookupInfo = null;
			ULS.SendTraceTag(6678089U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for site ID '{1}'.", new object[] { this.SiteMapDatabase, siteId });
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870854U), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPSiteMapDatabaseSiteLookupProvider.LookupSite(siteId)", new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(50U),
				new SPSqlQueryCounter(),
				new SPCPUCycleCounter()
			}))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSiteMapById(new Guid?(siteId), new Guid?(SPFarm.Local.Id)))
				{
					if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
					{
						spsqlCommand.Parameters.RemoveAt("@FarmId");
					}
					using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							spsiteLookupInfo = new SPSiteLookupInfo();
							spsiteLookupInfo.ApplicationId = sqlDataReader.GetGuid(0);
							spsiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(1);
							spsiteLookupInfo.SiteId = sqlDataReader.GetGuid(2);
							spsiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(3) ? Guid.Empty : sqlDataReader.GetGuid(3));
							spsiteLookupInfo.Path = sqlDataReader.GetString(4);
							spsiteLookupInfo.RedirectUrl = (sqlDataReader.IsDBNull(5) ? null : sqlDataReader.GetString(5));
							spsiteLookupInfo.HostHeaderIsSiteName = sqlDataReader.GetBoolean(7);
							if (spsiteLookupInfo.HostHeaderIsSiteName)
							{
								((ISPSiteLookupInfo)spsiteLookupInfo).HostHeaderSiteUriScheme = SPHostHeaderSiteUri.DeserializeUriScheme((int)sqlDataReader.GetByte(6));
							}
							if (!sqlDataReader.IsDBNull(8) && !sqlDataReader.IsDBNull(9))
							{
								((ISPSiteLookupInfo)spsiteLookupInfo).SubscriptionName = sqlDataReader.GetString(8);
								((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainId = sqlDataReader.GetString(9);
								((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainPrefix = SPUtility.BuildAppSiteDomainPrefix(((ISPSiteLookupInfo)spsiteLookupInfo).SubscriptionName, ((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainId);
							}
						}
					}
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						throw new InvalidOperationException();
					}
				}
			}
			if (spsiteLookupInfo == null)
			{
				spsiteLookupInfo = this.m_configDBSiteLookupProvider.LookupSite(siteId);
			}
			return spsiteLookupInfo;
		}

		// Token: 0x060068BB RID: 26811 RVA: 0x00315804 File Offset: 0x00313A04
		public override SPSiteMultiUrlLookupInfo LookupHostHeaderSiteInfo(string hostHeaderSiteName)
		{
			SPSiteMultiUrlLookupInfo spsiteMultiUrlLookupInfo = null;
			ULS.SendTraceTag(6678090U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for host header site name '{1}'", new object[] { this.SiteMapDatabase, hostHeaderSiteName });
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870855U), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPSiteMapDatabaseSiteLookupProvider.LookupHostHeaderSiteInfo", new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(50U),
				new SPSqlQueryCounter(),
				new SPCPUCycleCounter()
			}))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSiteInfoOfHostHeaderSite(hostHeaderSiteName, new Guid?(SPFarm.Local.Id)))
				{
					if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
					{
						spsqlCommand.Parameters.RemoveAt("@FarmId");
					}
					using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							spsiteMultiUrlLookupInfo = new SPSiteMultiUrlLookupInfo();
							spsiteMultiUrlLookupInfo.SiteId = sqlDataReader.GetGuid(0);
							if (!sqlDataReader.IsDBNull(1))
							{
								spsiteMultiUrlLookupInfo.AppSiteDomainId = sqlDataReader.GetString(1);
							}
							spsiteMultiUrlLookupInfo.SiteUrl = null;
						}
					}
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						throw new InvalidOperationException();
					}
				}
			}
			if (spsiteMultiUrlLookupInfo == null)
			{
				spsiteMultiUrlLookupInfo = this.m_configDBSiteLookupProvider.LookupHostHeaderSiteInfo(hostHeaderSiteName);
			}
			return spsiteMultiUrlLookupInfo;
		}

		// Token: 0x060068BC RID: 26812 RVA: 0x00315978 File Offset: 0x00313B78
		internal override SPSiteMultiUrlLookupInfo LookupAppSiteDomainPrefixSiteIdAndZone(string appSiteDomainPrefix, SPHostHeaderSiteUriScheme scheme)
		{
			SPSiteMultiUrlLookupInfo spsiteMultiUrlLookupInfo = new SPSiteMultiUrlLookupInfo();
			string text = null;
			string text2 = null;
			if (!SPUtility.SplitAppSiteDomainPrefix(appSiteDomainPrefix, ref text, ref text2))
			{
				ULS.SendTraceTag(4071689U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Splitting the AppSiteDomainPrefix using {0} failed.", new object[] { appSiteDomainPrefix });
				SPUtility.ThrowSPExceptionWithTraceTag(4071690U, ULSCat.msoulscat_WSS_Topology, "InvalidArgumentText", new object[] { "AppSiteDomainPrefix" });
			}
			ULS.SendTraceTag(6678091U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for app domain prefix '{1}' and scheme {2}", new object[] { this.SiteMapDatabase, appSiteDomainPrefix, scheme });
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870856U), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPSiteMapDatabaseSiteLookupProvider.LookupAppSiteDomainPrefixSiteIdAndZone", new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(50U),
				new SPSqlQueryCounter(),
				new SPCPUCycleCounter()
			}))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_GetSiteInfoFromAppSiteDomainPrefix(text, text2, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(scheme)), new Guid?(SPFarm.Local.Id)))
				{
					if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
					{
						spsqlCommand.Parameters.RemoveAt("@FarmId");
					}
					using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							spsiteMultiUrlLookupInfo.SiteId = sqlDataReader.GetGuid(0);
							spsiteMultiUrlLookupInfo.Zone = SPSiteUrl.GetZoneFromByte(sqlDataReader.GetByte(1));
							spsiteMultiUrlLookupInfo.AppSiteDomainId = text2;
							spsiteMultiUrlLookupInfo.SiteUrl = sqlDataReader.GetString(2);
						}
					}
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_GetSiteInfoFromAppSiteDomainPrefix", spsqlCommand.ReturnValue }));
					}
				}
			}
			return spsiteMultiUrlLookupInfo;
		}

		// Token: 0x060068BD RID: 26813 RVA: 0x00315B98 File Offset: 0x00313D98
		public override int AddSite(SPSiteLookupInfo info)
		{
			return this.AddSite(info, false);
		}

		// Token: 0x060068BE RID: 26814 RVA: 0x00315BA4 File Offset: 0x00313DA4
		public int AddSite(SPSiteLookupInfo info, bool resyncMode)
		{
			SPStoredProceduresSiteMap.tvpSiteUrls2 tvpSiteUrls;
			SqlParameter sqlParameter;
			int num;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_putSiteMap(new Guid?(SPFarm.Local.Id), new Guid?(info.ApplicationId), new Guid?(info.DatabaseId), new Guid?(info.SiteId), (info.SiteSubscriptionId != Guid.Empty) ? new Guid?(info.SiteSubscriptionId) : null, info.Path, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(((ISPSiteLookupInfo)info).HostHeaderSiteUriScheme)), info.RedirectUrl, new bool?(info.HostHeaderIsSiteName), new bool?(resyncMode), ((ISPSiteLookupInfo)info).SubscriptionName, ((ISPSiteLookupInfo)info).AppSiteDomainId, out tvpSiteUrls, out sqlParameter))
			{
				if (((ISPSiteLookupInfo)info).SiteUrls != null)
				{
					foreach (SPSiteUrl spsiteUrl in ((ISPSiteLookupInfo)info).SiteUrls)
					{
						Uri url = spsiteUrl.Url;
						string text = url.PathAndQuery;
						if (text.Equals("/"))
						{
							tvpSiteUrls.Add(url.Authority, url.Scheme, (byte)spsiteUrl.Zone, spsiteUrl.AppSiteDomainId);
						}
						else
						{
							text = HttpUtility.UrlDecode(text);
							tvpSiteUrls.Add(url.Authority + text, url.Scheme, (byte)spsiteUrl.Zone, spsiteUrl.AppSiteDomainId);
						}
					}
				}
				try
				{
					using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							sqlDataReader.GetGuid(0);
						}
					}
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2601)
					{
						throw new ArgumentException(SPResource.GetString("SiteNameInUse", new object[] { info.Path }), ex);
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					if (returnValue != 1356)
					{
						throw new InvalidOperationException();
					}
					ULS.SendTraceTag(4071691U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "The app site domain prefix for this site or one of the app site domain ids for the site urls is in use. Site Id is {0} Subscription name is {1} AppSiteDomainId is {2}.", new object[]
					{
						info.SiteId.ToString(),
						((ISPSiteLookupInfo)info).SubscriptionName,
						((ISPSiteLookupInfo)info).AppSiteDomainId
					});
					throw new SPDatabaseException(SPResource.GetString("AppSiteDomainPrefixAlreadyExists", new object[]
					{
						((ISPSiteLookupInfo)info).AppSiteDomainId,
						info.Path
					}), 1356);
				}
				else
				{
					try
					{
						if (SPGlobal.IsSPO && info.HostHeaderIsSiteName)
						{
							Uri uri = new Uri(info.m_hostHeaderSiteUriSchema + "://" + info.Path);
							string text2 = "NegativeSiteMap." + SPSiteCache.GetNegativeSiteMapKeySuffix(uri, SPFarm.Local);
							SPSiteCache.RemoveNegativeSiteMapKey(text2);
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(20067295U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Unexpected, "Removing negative sitemap key failed with error {0}.", new object[] { ex2.ToString() });
					}
					if (SPGlobal.IsSPO && info.SiteSubscriptionId != Guid.Empty && info.SiteSubscriptionId != SPSiteMaster.SiteMasterSubscriptionId)
					{
						AbsHostServices.InitializeSiteForBringYourOwnKey(info.SiteSubscriptionId, info.SiteId);
					}
					num = (int)sqlParameter.Value;
				}
			}
			return num;
		}

		// Token: 0x060068BF RID: 26815 RVA: 0x00315F70 File Offset: 0x00314170
		public override bool RemoveSite(Guid siteId)
		{
			bool flag = false;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_dropSiteMap(new Guid?(siteId)))
			{
				this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException();
				}
			}
			return flag;
		}

		// Token: 0x060068C0 RID: 26816 RVA: 0x00315FD0 File Offset: 0x003141D0
		public override void RenameHostHeaderSite(Guid siteId, Uri newHostHeaderSiteUri)
		{
			if (null == newHostHeaderSiteUri)
			{
				throw new ArgumentNullException("newHostHeaderSiteUri");
			}
			this.RenameSite(siteId, newHostHeaderSiteUri, true);
		}

		// Token: 0x060068C1 RID: 26817 RVA: 0x00315FEF File Offset: 0x003141EF
		public override void RenamePathBasedSite(Guid siteId, Uri newUri)
		{
			if (null == newUri)
			{
				throw new ArgumentNullException("newUri");
			}
			this.RenameSite(siteId, newUri, false);
		}

		// Token: 0x060068C2 RID: 26818 RVA: 0x00316010 File Offset: 0x00314210
		private void RenameSite(Guid siteId, Uri newUri, bool isHostHeaderSite)
		{
			string text;
			if (isHostHeaderSite)
			{
				text = SPSite.GetHostHeaderLookupKey(newUri, this.SiteMapDatabase.Farm);
			}
			else
			{
				text = newUri.AbsolutePath;
			}
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(newUri);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_renameSiteMap(new Guid?(siteId), text, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme)), new Guid?(SPFarm.Local.Id)))
			{
				if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
				{
					spsqlCommand.Parameters.RemoveAt("@FarmId");
				}
				try
				{
					this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2601 || ex.Number == 2627)
					{
						throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "SiteNameInUse", new object[] { newUri.ToString() }), ex);
					}
					throw;
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0 && returnValue == 183)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "SiteNameInUse", new object[] { newUri.ToString() }));
				}
			}
		}

		// Token: 0x060068C3 RID: 26819 RVA: 0x00316150 File Offset: 0x00314350
		public override bool SiteExists(Guid id)
		{
			ULS.SendTraceTag(6678092U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for existence of site ID '{1}'", new object[] { this.SiteMapDatabase, id });
			bool flag;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_SiteExists(new Guid?(id), new Guid?(SPFarm.Local.Id)))
			{
				if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
				{
					spsqlCommand.Parameters.RemoveAt("@FarmId");
				}
				this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue == 1)
				{
					flag = true;
				}
				else
				{
					flag = this.m_configDBSiteLookupProvider.SiteExists(id);
				}
			}
			return flag;
		}

		// Token: 0x060068C4 RID: 26820 RVA: 0x00316218 File Offset: 0x00314418
		public override void SetSiteSubscription(Guid siteId, Guid siteSubscriptionId)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_setSubscription(new Guid?(siteId), new Guid?(siteSubscriptionId), new Guid?(SPFarm.Local.Id)))
			{
				if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
				{
					spsqlCommand.Parameters.RemoveAt("@FarmId");
				}
				this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_setSubscription", spsqlCommand.ReturnValue }));
				}
				if (SPGlobal.IsSPO && siteSubscriptionId != Guid.Empty && siteSubscriptionId != SPSiteMaster.SiteMasterSubscriptionId)
				{
					AbsHostServices.InitializeSiteForBringYourOwnKey(siteSubscriptionId, siteId);
				}
			}
		}

		// Token: 0x060068C5 RID: 26821 RVA: 0x003162FC File Offset: 0x003144FC
		public override IList<string> GetSiteNames(SPWebApplication application)
		{
			return this.GetSiteNames(application, SPSiteCollection.Scope.WebApplication, SPSiteCollection.CollectionType.NonRedirected);
		}

		// Token: 0x060068C6 RID: 26822 RVA: 0x00316307 File Offset: 0x00314507
		public override IList<string> GetSiteNames(SPContentDatabase database)
		{
			return this.GetSiteNames(database, SPSiteCollection.Scope.ContentDatabase, SPSiteCollection.CollectionType.NonRedirected);
		}

		// Token: 0x060068C7 RID: 26823 RVA: 0x00316314 File Offset: 0x00314514
		internal IList<string> GetSiteNames(SPPersistedObject obj, SPSiteCollection.Scope scope, SPSiteCollection.CollectionType type)
		{
			SPWebApplication spwebApplication = obj as SPWebApplication;
			if (spwebApplication == null)
			{
				spwebApplication = (obj as SPContentDatabase).WebApplication;
			}
			if (spwebApplication is SPAdministrationWebApplication)
			{
				return this.m_configDBSiteLookupProvider.GetSiteNames(obj, scope, type);
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseContentDBToFetchSiteNames) && SPGlobal.IsSPO && scope == SPSiteCollection.Scope.ContentDatabase)
			{
				ULS.SendTraceTag(21321301U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "proc_getSiteNames is getting extecuted against SiteMap DB!, instead of Content DB.");
			}
			ULS.SendTraceTag(6678093U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for all site collections of type {1} within {2} {3}.", new object[] { this.SiteMapDatabase, type, scope, obj });
			List<string> list = new List<string>();
			IList<string> list2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSiteNames(new Guid?(obj.Id), new int?((int)scope), new int?((int)type), new Guid?(SPFarm.Local.Id)))
			{
				if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
				{
					spsqlCommand.Parameters.RemoveAt("@FarmId");
				}
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						bool boolean = sqlDataReader.GetBoolean(1);
						string schemeString = SPHostHeaderSiteUri.GetSchemeString((SPHostHeaderSiteUriScheme)sqlDataReader.GetByte(2));
						string text;
						if (boolean)
						{
							text = schemeString + "://" + @string;
						}
						else
						{
							text = @string.Substring(@string.IndexOf('/') + 1);
						}
						list.Add(text);
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException();
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x060068C8 RID: 26824 RVA: 0x003164D4 File Offset: 0x003146D4
		public List<Guid> GetSiteInfoDatabases(SPWebApplication wa, string strPathLike, Guid? siteSubscriptionId, bool? bHostHeader, SPHostHeaderSiteUriScheme? uriScheme, Guid dbIdStart, Guid siteIdStart)
		{
			return this.GetSiteInfoDatabasesCore(wa, strPathLike, siteSubscriptionId, bHostHeader, uriScheme, dbIdStart, siteIdStart, false, null, null, null);
		}

		// Token: 0x060068C9 RID: 26825 RVA: 0x00316508 File Offset: 0x00314708
		public List<Guid> GetSiteInfoDatabases(SPWebApplication wa, string strPathLike, Guid? siteSubscriptionId, bool? bHostHeader, SPHostHeaderSiteUriScheme? uriScheme, Guid dbIdStart, Guid siteIdStart, bool bIncludeDeletedSites)
		{
			return this.GetSiteInfoDatabasesCore(wa, strPathLike, siteSubscriptionId, bHostHeader, uriScheme, dbIdStart, siteIdStart, bIncludeDeletedSites, null, null, null);
		}

		// Token: 0x060068CA RID: 26826 RVA: 0x0031653C File Offset: 0x0031473C
		public List<Guid> GetSiteInfoDatabases(SPWebApplication wa, string strPathLike, Guid? siteSubscriptionId, bool? bHostHeader, SPHostHeaderSiteUriScheme? uriScheme, Guid dbIdStart, Guid siteIdStart, bool bIncludeDeletedSites, string strExcludePathLike, bool? bHostHeaderExcludePath, SPHostHeaderSiteUriScheme? uriSchemeExcludePath)
		{
			return this.GetSiteInfoDatabasesCore(wa, strPathLike, siteSubscriptionId, bHostHeader, uriScheme, dbIdStart, siteIdStart, bIncludeDeletedSites, strExcludePathLike, bHostHeaderExcludePath, uriSchemeExcludePath);
		}

		// Token: 0x060068CB RID: 26827 RVA: 0x00316564 File Offset: 0x00314764
		internal List<Guid> GetSiteInfoDatabasesCore(SPWebApplication wa, string strPathLike, Guid? siteSubscriptionId, bool? bHostHeader, SPHostHeaderSiteUriScheme? uriScheme, Guid dbIdStart, Guid siteIdStart, bool bIncludeDeletedSites, string strExcludePathLike, bool? bHostHeaderExcludePath, SPHostHeaderSiteUriScheme? uriSchemeExcludePath)
		{
			if (wa is SPAdministrationWebApplication)
			{
				return this.m_configDBSiteLookupProvider.GetSiteInfoDatabases(wa, strPathLike, siteSubscriptionId, bHostHeader, uriScheme, dbIdStart, siteIdStart, bIncludeDeletedSites, strExcludePathLike, bHostHeaderExcludePath, uriSchemeExcludePath);
			}
			List<Guid> list = new List<Guid>();
			if (strPathLike != null)
			{
				strPathLike = Regex.Replace(strPathLike, "[[]", "[[]");
				strPathLike = Regex.Replace(strPathLike, "[%]", "[%]");
				strPathLike = Regex.Replace(strPathLike, "[_]", "[_]");
				strPathLike += "%";
			}
			if (strExcludePathLike != null)
			{
				strExcludePathLike = Regex.Replace(strExcludePathLike, "[[]", "[[]");
				strExcludePathLike = Regex.Replace(strExcludePathLike, "[%]", "[%]");
				strExcludePathLike = Regex.Replace(strExcludePathLike, "[_]", "[_]");
				strExcludePathLike += "%";
			}
			byte? b = null;
			byte? b2 = null;
			if (uriScheme != null)
			{
				b = new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(uriScheme.Value));
			}
			if (uriSchemeExcludePath != null)
			{
				b2 = new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(uriSchemeExcludePath.Value));
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSiteInfoDatabases(new Guid?(wa.Id), siteSubscriptionId, bHostHeader, strPathLike, new Guid?(dbIdStart), new Guid?(siteIdStart), b, new Guid?(SPFarm.Local.Id), null, null, null, null))
			{
				if (bIncludeDeletedSites && this.SiteMapDatabase.SupportsRetrievingDeletedSiteInfoDatabases)
				{
					SqlParameter sqlParameter = spsqlCommand.Parameters.Add("@IncludeDeletedSites", SqlDbType.Bit);
					sqlParameter.Value = true;
				}
				if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
				{
					spsqlCommand.Parameters.RemoveAt("@FarmId");
				}
				if (this.SiteMapDatabase.SupportsExcludePathFilterInGetSiteInfoDatabases)
				{
					if (bHostHeaderExcludePath != null)
					{
						SqlParameter sqlParameter2 = spsqlCommand.Parameters.Add("@HostHeaderIsSiteNameExcludePath", SqlDbType.Bit);
						sqlParameter2.Value = bHostHeaderExcludePath.Value;
					}
					if (strExcludePathLike != null)
					{
						SqlParameter sqlParameter3 = spsqlCommand.Parameters.Add("@ExcludePathLike", SqlDbType.NVarChar);
						sqlParameter3.Value = strExcludePathLike;
					}
					if (b2 != null)
					{
						SqlParameter sqlParameter4 = spsqlCommand.Parameters.Add("@HostHeaderSiteUrlSchemeExcludePath", SqlDbType.TinyInt);
						sqlParameter4.Value = b2.Value;
					}
				}
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						list.Add(sqlDataReader.GetGuid(0));
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException();
				}
			}
			return list;
		}

		// Token: 0x060068CC RID: 26828 RVA: 0x00316840 File Offset: 0x00314A40
		public List<Guid> GetDiskUsedDatabases(Guid? webAppId, Guid? dbId, Guid? siteSubscriptionId)
		{
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getDiskUsedDatabases(webAppId, dbId, siteSubscriptionId, new Guid?(SPFarm.Local.Id)))
			{
				if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
				{
					spsqlCommand.Parameters.RemoveAt("@FarmId");
				}
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						list.Add(sqlDataReader.GetGuid(0));
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException();
				}
			}
			return list;
		}

		// Token: 0x060068CD RID: 26829 RVA: 0x00316900 File Offset: 0x00314B00
		public bool AddDeletedSite(SPDeletedSiteLookupInfo dsli)
		{
			bool flag = !string.IsNullOrEmpty(dsli.SubscriptionName) && !string.IsNullOrEmpty(dsli.AppSiteDomainId);
			SPStoredProceduresSiteMap.tvpSiteUrls2 tvpSiteUrls;
			bool flag2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_putDeletedSiteMap(new Guid?(this.SiteMapDatabase.Farm.Id), new Guid?(dsli.ApplicationId), new Guid?(dsli.DatabaseId), new Guid?(dsli.SiteId), (dsli.SiteSubscriptionId != Guid.Empty) ? new Guid?(dsli.SiteSubscriptionId) : null, dsli.Path, new byte?((byte)(SPHostHeaderSiteUri.IsValidUriScheme(dsli.HostHeaderSiteUriScheme) ? SPHostHeaderSiteUri.SerializeUriScheme(dsli.HostHeaderSiteUriScheme) : 0)), dsli.RedirectUrl, new bool?(dsli.HostHeaderIsSiteName), new DateTime?(dsli.DeletionTime), flag ? dsli.SubscriptionName : null, flag ? dsli.AppSiteDomainId : null, out tvpSiteUrls))
			{
				if (dsli.SiteUrls != null)
				{
					foreach (SPSiteUrl spsiteUrl in dsli.SiteUrls)
					{
						Uri url = spsiteUrl.Url;
						tvpSiteUrls.Add(url.Authority, url.Scheme, (byte)spsiteUrl.Zone, spsiteUrl.AppSiteDomainId);
					}
				}
				try
				{
					this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2601)
					{
						throw new ArgumentException(SPResource.GetString("SiteNameInUse", new object[] { dsli.Path }), ex);
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					if (returnValue != 1356)
					{
						throw new InvalidOperationException();
					}
					ULS.SendTraceTag(4071693U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "The app site domain prefix for this site or one of the app site domain ids for the site urls is in use. Site Id is {0} Subscription name is {1} AppSiteDomainId is {2}.", new object[]
					{
						dsli.SiteId.ToString(),
						dsli.SubscriptionName,
						dsli.AppSiteDomainId
					});
					throw new SPDatabaseException(SPResource.GetString("AppSiteDomainPrefixAlreadyExists", new object[] { dsli.AppSiteDomainId, dsli.Path }), 1356);
				}
				else
				{
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x060068CE RID: 26830 RVA: 0x00316BA4 File Offset: 0x00314DA4
		public bool ChangeDatabaseHostForSites(Guid[] siteIds, SPContentDatabase srcContentDb, SPContentDatabase destContentDb)
		{
			if (srcContentDb.WebApplication.Id != destContentDb.WebApplication.Id)
			{
				throw new InvalidOperationException();
			}
			bool flag = false;
			SPStoredProceduresSiteMap.tvpArrayOfGuids tvpArrayOfGuids;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_moveSitesToDatabase(out tvpArrayOfGuids, new Guid?(srcContentDb.Id), new Guid?(destContentDb.Id)))
			{
				foreach (Guid guid in siteIds)
				{
					tvpArrayOfGuids.Add(guid);
				}
				this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
			return flag;
		}

		// Token: 0x060068CF RID: 26831 RVA: 0x00316C54 File Offset: 0x00314E54
		public bool RemoveSite(Guid siteId, Guid databaseId)
		{
			bool flag = false;
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_dropSiteMap2"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = siteId;
				sqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
				this.SiteMapDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
				int num = (int)sqlParameter.Value;
				if (num != 0)
				{
					throw new InvalidOperationException();
				}
			}
			return flag;
		}

		// Token: 0x060068D0 RID: 26832 RVA: 0x00316D08 File Offset: 0x00314F08
		public bool RecycleSite(Guid siteId, Guid databaseId)
		{
			bool flag = false;
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_hideSiteMap"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = siteId;
				sqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
				this.SiteMapDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
				int num = (int)sqlParameter.Value;
				if (num != 0)
				{
					throw new InvalidOperationException();
				}
			}
			return flag;
		}

		// Token: 0x060068D1 RID: 26833 RVA: 0x00316DBC File Offset: 0x00314FBC
		public bool RestoreSite(Guid siteId, Guid databaseId)
		{
			bool flag = false;
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_unhideSiteMap"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = siteId;
				sqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
				this.SiteMapDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
				int num = (int)sqlParameter.Value;
				if (num != 0)
				{
					throw new InvalidOperationException();
				}
			}
			return flag;
		}

		// Token: 0x060068D2 RID: 26834 RVA: 0x00316E70 File Offset: 0x00315070
		public bool IsRecycleBinEnabled()
		{
			return true;
		}

		// Token: 0x060068D3 RID: 26835 RVA: 0x00316E74 File Offset: 0x00315074
		public ArrayList LookupDeletedSites(SPWebApplication application, string sitePath, int rowLimit)
		{
			if (application is SPAdministrationWebApplication)
			{
				return this.m_configDBSiteLookupProvider.LookupDeletedSites(application, sitePath, rowLimit);
			}
			if (sitePath.Length > SPConstants.MaximumSiteLength)
			{
				return null;
			}
			ArrayList arrayList = new ArrayList();
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_getDeletedSitesByUrl"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier);
				sqlParameter2.Value = application.Id;
				SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar, SPConstants.MaximumSiteLength);
				sqlParameter3.Value = sitePath;
				sqlCommand.Parameters.AddWithValue("@RowLimit", rowLimit);
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						SPDeletedSiteLookupInfo spdeletedSiteLookupInfo = new SPDeletedSiteLookupInfo();
						spdeletedSiteLookupInfo.ApplicationId = application.Id;
						spdeletedSiteLookupInfo.Path = sitePath;
						spdeletedSiteLookupInfo.SiteId = sqlDataReader.GetGuid(0);
						spdeletedSiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(1) ? Guid.Empty : sqlDataReader.GetGuid(1));
						spdeletedSiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(2);
						spdeletedSiteLookupInfo.DeletionTime = sqlDataReader.GetDateTime(3);
						spdeletedSiteLookupInfo.HostHeaderIsSiteName = sqlDataReader.GetBoolean(4);
						if (SPHostHeaderSiteUri.IsValidUriScheme((SPHostHeaderSiteUriScheme)sqlDataReader.GetByte(5)))
						{
							spdeletedSiteLookupInfo.HostHeaderSiteUriScheme = SPHostHeaderSiteUri.DeserializeUriScheme((int)sqlDataReader.GetByte(5));
						}
						if (sqlDataReader.FieldCount > 6)
						{
							spdeletedSiteLookupInfo.RedirectUrl = (sqlDataReader.IsDBNull(6) ? null : sqlDataReader.GetString(6));
						}
						arrayList.Add(spdeletedSiteLookupInfo);
					}
				}
				int num = (int)sqlParameter.Value;
				if (num != 0)
				{
					throw new InvalidOperationException();
				}
			}
			if (arrayList.Count <= 0)
			{
				return null;
			}
			return arrayList;
		}

		// Token: 0x060068D4 RID: 26836 RVA: 0x00317098 File Offset: 0x00315298
		public ArrayList LookupDeletedSitesByQuery(SPWebApplication application, Guid siteSubscriptionId, string strPathLike, DateTime deletionTimeFrom, DateTime deletionTimeTo, Guid siteId, int rowLimit)
		{
			if (application is SPAdministrationWebApplication)
			{
				return this.m_configDBSiteLookupProvider.LookupDeletedSitesByQuery(application, siteSubscriptionId, strPathLike, deletionTimeFrom, deletionTimeTo, siteId, rowLimit);
			}
			ArrayList arrayList = new ArrayList();
			if (strPathLike != null)
			{
				strPathLike = Regex.Replace(strPathLike, "[[]", "[[]");
				strPathLike = Regex.Replace(strPathLike, "[%]", "[%]");
				strPathLike = Regex.Replace(strPathLike, "[_]", "[_]");
				strPathLike = Regex.Replace(strPathLike, "[*]", "%");
				strPathLike = Regex.Replace(strPathLike, "[?]", "_");
			}
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_getDeletedSitesByQuery"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.AddWithValue("@ApplicationId", application.Id);
				if (siteSubscriptionId != Guid.Empty)
				{
					sqlCommand.Parameters.AddWithValue("@SubscriptionId", siteSubscriptionId);
				}
				else
				{
					sqlCommand.Parameters.AddWithValue("@SubscriptionId", DBNull.Value);
				}
				if (strPathLike != null)
				{
					sqlCommand.Parameters.AddWithValue("@PathLike", strPathLike);
				}
				else
				{
					sqlCommand.Parameters.AddWithValue("@PathLike", DBNull.Value);
				}
				if (deletionTimeFrom == DateTime.MinValue)
				{
					sqlCommand.Parameters.AddWithValue("@DeletionTimeFrom", SqlDateTime.MinValue);
				}
				else
				{
					sqlCommand.Parameters.AddWithValue("@DeletionTimeFrom", deletionTimeFrom);
				}
				if (deletionTimeTo == DateTime.MaxValue)
				{
					sqlCommand.Parameters.AddWithValue("@DeletionTimeTo", SqlDateTime.MaxValue);
				}
				else
				{
					sqlCommand.Parameters.AddWithValue("@DeletionTimeTo", deletionTimeTo);
				}
				sqlCommand.Parameters.AddWithValue("@SiteId", siteId);
				sqlCommand.Parameters.AddWithValue("@RowLimit", rowLimit);
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						SPDeletedSiteLookupInfo spdeletedSiteLookupInfo = new SPDeletedSiteLookupInfo();
						spdeletedSiteLookupInfo.ApplicationId = application.Id;
						spdeletedSiteLookupInfo.SiteId = sqlDataReader.GetGuid(0);
						spdeletedSiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(1) ? Guid.Empty : sqlDataReader.GetGuid(1));
						spdeletedSiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(2);
						spdeletedSiteLookupInfo.DeletionTime = sqlDataReader.GetDateTime(3);
						spdeletedSiteLookupInfo.Path = sqlDataReader.GetString(4);
						spdeletedSiteLookupInfo.HostHeaderIsSiteName = sqlDataReader.GetBoolean(5);
						if (SPHostHeaderSiteUri.IsValidUriScheme((SPHostHeaderSiteUriScheme)sqlDataReader.GetByte(6)))
						{
							spdeletedSiteLookupInfo.HostHeaderSiteUriScheme = SPHostHeaderSiteUri.DeserializeUriScheme((int)sqlDataReader.GetByte(6));
						}
						if (sqlDataReader.FieldCount > 7)
						{
							spdeletedSiteLookupInfo.RedirectUrl = (sqlDataReader.IsDBNull(7) ? null : sqlDataReader.GetString(7));
						}
						arrayList.Add(spdeletedSiteLookupInfo);
					}
				}
				int num = (int)sqlParameter.Value;
				if (num != 0)
				{
					throw new InvalidOperationException();
				}
			}
			if (arrayList.Count <= 0)
			{
				return null;
			}
			return arrayList;
		}

		// Token: 0x060068D5 RID: 26837 RVA: 0x003173E8 File Offset: 0x003155E8
		public ArrayList LookupDeletedSitesBySiteId(SPWebApplication application, Guid siteId, int rowLimit)
		{
			if (application is SPAdministrationWebApplication)
			{
				return this.m_configDBSiteLookupProvider.LookupDeletedSitesBySiteId(application, siteId, rowLimit);
			}
			ArrayList arrayList = new ArrayList();
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_getDeletedSitesBySiteId"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.AddWithValue("@ApplicationId", application.Id);
				sqlCommand.Parameters.AddWithValue("@SiteId", siteId);
				sqlCommand.Parameters.AddWithValue("@RowLimit", rowLimit);
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						SPDeletedSiteLookupInfo spdeletedSiteLookupInfo = new SPDeletedSiteLookupInfo();
						spdeletedSiteLookupInfo.ApplicationId = application.Id;
						spdeletedSiteLookupInfo.SiteId = sqlDataReader.GetGuid(0);
						spdeletedSiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(1) ? Guid.Empty : sqlDataReader.GetGuid(1));
						spdeletedSiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(2);
						spdeletedSiteLookupInfo.DeletionTime = sqlDataReader.GetDateTime(3);
						spdeletedSiteLookupInfo.Path = sqlDataReader.GetString(4);
						spdeletedSiteLookupInfo.HostHeaderIsSiteName = sqlDataReader.GetBoolean(5);
						if (SPHostHeaderSiteUri.IsValidUriScheme((SPHostHeaderSiteUriScheme)sqlDataReader.GetByte(6)))
						{
							spdeletedSiteLookupInfo.HostHeaderSiteUriScheme = SPHostHeaderSiteUri.DeserializeUriScheme((int)sqlDataReader.GetByte(6));
						}
						if (sqlDataReader.FieldCount > 7)
						{
							spdeletedSiteLookupInfo.RedirectUrl = (sqlDataReader.IsDBNull(7) ? null : sqlDataReader.GetString(7));
						}
						arrayList.Add(spdeletedSiteLookupInfo);
					}
				}
				int num = (int)sqlParameter.Value;
				if (num != 0)
				{
					throw new InvalidOperationException();
				}
			}
			if (arrayList.Count <= 0)
			{
				return null;
			}
			return arrayList;
		}

		// Token: 0x060068D6 RID: 26838 RVA: 0x003175E0 File Offset: 0x003157E0
		public SPDeletedSiteLookupInfo LookupDeletedSite(SPWebApplication application, Guid databaseId, Guid siteId)
		{
			if (application is SPAdministrationWebApplication)
			{
				return this.m_configDBSiteLookupProvider.LookupDeletedSite(application, databaseId, siteId);
			}
			SPDeletedSiteLookupInfo spdeletedSiteLookupInfo = null;
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_getDeletedSite"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.AddWithValue("@ApplicationId", application.Id);
				sqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
				sqlCommand.Parameters.AddWithValue("@SiteId", siteId);
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					if (sqlDataReader.Read())
					{
						spdeletedSiteLookupInfo = new SPDeletedSiteLookupInfo();
						spdeletedSiteLookupInfo.ApplicationId = application.Id;
						spdeletedSiteLookupInfo.SiteId = sqlDataReader.GetGuid(0);
						spdeletedSiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(1) ? Guid.Empty : sqlDataReader.GetGuid(1));
						spdeletedSiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(2);
						spdeletedSiteLookupInfo.DeletionTime = sqlDataReader.GetDateTime(3);
						spdeletedSiteLookupInfo.Path = sqlDataReader.GetString(4);
						spdeletedSiteLookupInfo.HostHeaderIsSiteName = sqlDataReader.GetBoolean(5);
						if (SPHostHeaderSiteUri.IsValidUriScheme((SPHostHeaderSiteUriScheme)sqlDataReader.GetByte(6)))
						{
							spdeletedSiteLookupInfo.HostHeaderSiteUriScheme = SPHostHeaderSiteUri.DeserializeUriScheme((int)sqlDataReader.GetByte(6));
						}
						if (sqlDataReader.FieldCount > 7)
						{
							spdeletedSiteLookupInfo.RedirectUrl = (sqlDataReader.IsDBNull(7) ? null : sqlDataReader.GetString(7));
						}
					}
				}
				int num = (int)sqlParameter.Value;
				if (num != 0)
				{
					throw new InvalidOperationException();
				}
			}
			return spdeletedSiteLookupInfo;
		}

		// Token: 0x060068D7 RID: 26839 RVA: 0x003177B4 File Offset: 0x003159B4
		public void SetSourceSiteId(Guid siteId, Guid sourceSiteId)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_setSourceSiteId(new Guid?(siteId), new Guid?(sourceSiteId)))
			{
				this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "InvalidStoredProcedureReturnValue", new object[] { "proc_setSourceSiteId", spsqlCommand.ReturnValue }));
				}
			}
		}

		// Token: 0x060068D8 RID: 26840 RVA: 0x00317844 File Offset: 0x00315A44
		public ArrayList LookupEvalSites(SPWebApplication application, Guid siteSubscriptionId)
		{
			ArrayList arrayList = new ArrayList();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getEvalSites(new Guid?(application.Id), new Guid?(siteSubscriptionId), new Guid?(SPFarm.Local.Id)))
			{
				if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
				{
					spsqlCommand.Parameters.RemoveAt("@FarmId");
				}
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						SPSiteLookupInfo spsiteLookupInfo = new SPSiteLookupInfo();
						spsiteLookupInfo.ApplicationId = sqlDataReader.GetGuid(0);
						spsiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(1);
						spsiteLookupInfo.SiteId = sqlDataReader.GetGuid(2);
						spsiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(3) ? Guid.Empty : sqlDataReader.GetGuid(3));
						spsiteLookupInfo.Path = sqlDataReader.GetString(4);
						spsiteLookupInfo.HostHeaderIsSiteName = sqlDataReader.GetBoolean(7);
						if (spsiteLookupInfo.HostHeaderIsSiteName)
						{
							((ISPSiteLookupInfo)spsiteLookupInfo).HostHeaderSiteUriScheme = SPHostHeaderSiteUri.DeserializeUriScheme((int)sqlDataReader.GetByte(6));
						}
						arrayList.Add(spsiteLookupInfo);
					}
				}
			}
			return arrayList;
		}

		// Token: 0x060068D9 RID: 26841 RVA: 0x00317980 File Offset: 0x00315B80
		SPSiteMultiUrlLookupInfo ISPSiteLookupProviderHostHeaderMultiUrl.LookupHostHeaderSiteIdAndZone(string hostHeaderAndPath, SPHostHeaderSiteUriScheme scheme)
		{
			SPSiteMultiUrlLookupInfo spsiteMultiUrlLookupInfo = new SPSiteMultiUrlLookupInfo();
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870857U), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPSiteMapDatabaseSiteLookupProvider.ISPSiteLookupProviderHostHeaderMultiUrl.LookupHostHeaderSiteIdAndZone", new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(50U),
				new SPSqlQueryCounter(),
				new SPCPUCycleCounter()
			}))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSiteIdAndZoneOfHostHeaderSite(hostHeaderAndPath, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(scheme))))
				{
					using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							spsiteMultiUrlLookupInfo.SiteId = sqlDataReader.GetGuid(0);
							spsiteMultiUrlLookupInfo.Zone = SPSiteUrl.GetZoneFromByte(sqlDataReader.GetByte(1));
							if (!sqlDataReader.IsDBNull(2))
							{
								spsiteMultiUrlLookupInfo.AppSiteDomainId = sqlDataReader.GetString(2);
							}
							spsiteMultiUrlLookupInfo.SiteUrl = null;
						}
					}
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						throw new InvalidOperationException();
					}
				}
			}
			return spsiteMultiUrlLookupInfo;
		}

		// Token: 0x060068DA RID: 26842 RVA: 0x00317AA4 File Offset: 0x00315CA4
		void ISPSiteLookupProviderHostHeaderMultiUrl.SetZoneForHostHeaderSiteUrl(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone)
		{
			if (null == hostHeaderSiteUri)
			{
				throw new ArgumentNullException("hostHeaderSiteUri");
			}
			string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, this.SiteMapDatabase.Farm);
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_setZoneForUrl(new Guid?(siteId), hostHeaderLookupKey, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme)), new byte?((byte)zone)))
			{
				try
				{
					this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2601)
					{
						throw new ArgumentException(SPResource.GetString("SiteNameInUse", new object[] { hostHeaderSiteUri.ToString() }), ex);
					}
					throw;
				}
				int returnValue = spsqlCommand.ReturnValue;
			}
		}

		// Token: 0x060068DB RID: 26843 RVA: 0x00317B84 File Offset: 0x00315D84
		void ISPSiteLookupProviderHostHeaderMultiUrl.AddUrlToHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone, string appSiteDomainId, out string newAppSiteDomainId)
		{
			newAppSiteDomainId = null;
			if (null == hostHeaderSiteUri)
			{
				throw new ArgumentNullException("hostHeaderSiteUri");
			}
			string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, this.SiteMapDatabase.Farm);
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
			SqlParameter sqlParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_addUrlToSite(new Guid?(siteId), hostHeaderLookupKey, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme)), new byte?((byte)zone), appSiteDomainId, out sqlParameter, new Guid?(SPFarm.Local.Id)))
			{
				if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
				{
					spsqlCommand.Parameters.RemoveAt("@FarmId");
				}
				try
				{
					this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2601)
					{
						throw new ArgumentException(SPResource.GetString("SiteNameInUse", new object[] { hostHeaderSiteUri.ToString() }), ex);
					}
					throw;
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					if (returnValue != 183)
					{
						if (returnValue != 1357)
						{
							throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_addUrlToSite", spsqlCommand.ReturnValue }));
						}
						ULS.SendTraceTag(4071695U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "The app site domain prefix for this site or one of the app site domain ids for the site urls could not be created because a new app site domain id could not be found. Site Id is {0}.", new object[] { siteId.ToString() });
						SPUtility.ThrowSPExceptionWithTraceTag(4071696U, ULSCat.msoulscat_WSS_Database, "AppSiteDomainIdCreationFailed", new object[0]);
					}
					else
					{
						SPUtility.ThrowSPExceptionWithTraceTag(4071697U, ULSCat.msoulscat_WSS_Database, "SiteNameInUse", new object[] { hostHeaderSiteUri.ToString() });
					}
				}
				if (sqlParameter != null && DBNull.Value != sqlParameter.Value)
				{
					newAppSiteDomainId = (string)sqlParameter.Value;
				}
			}
		}

		// Token: 0x060068DC RID: 26844 RVA: 0x00317D90 File Offset: 0x00315F90
		void ISPSiteLookupProviderHostHeaderMultiUrl.RemoveUrlFromHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri)
		{
			if (null == hostHeaderSiteUri)
			{
				throw new ArgumentNullException("hostHeaderSiteUri");
			}
			string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, this.SiteMapDatabase.Farm);
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_removeUrlFromSite(new Guid?(siteId), hostHeaderLookupKey, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme))))
			{
				this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
			}
		}

		// Token: 0x060068DD RID: 26845 RVA: 0x00317E24 File Offset: 0x00316024
		List<SPSiteUrl> ISPSiteLookupProviderHostHeaderMultiUrl.GetUrlsForHostHeaderSite(Guid siteId)
		{
			List<SPSiteUrl> list2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getUrlsForSite(new Guid?(siteId)))
			{
				List<SPSiteUrl> list = new List<SPSiteUrl>();
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						SPSiteUrl spsiteUrl = new SPSiteUrl();
						string @string = sqlDataReader.GetString(0);
						spsiteUrl.Url = new Uri(SPHostHeaderSiteUri.GetSchemeString(SPHostHeaderSiteUri.DeserializeUriScheme((int)sqlDataReader.GetByte(1))) + Uri.SchemeDelimiter + @string);
						spsiteUrl.Zone = (SPUrlZone)sqlDataReader.GetByte(2);
						if (!sqlDataReader.IsDBNull(3))
						{
							spsiteUrl.AppSiteDomainId = sqlDataReader.GetString(3);
						}
						list.Add(spsiteUrl);
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException();
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x060068DE RID: 26846 RVA: 0x00317F18 File Offset: 0x00316118
		void ISPSiteLookupProviderHostHeaderMultiUrl.AddUrlToDeletedHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone, string appSiteDomainId, Guid databaseId)
		{
			if (null == hostHeaderSiteUri)
			{
				throw new ArgumentNullException("hostHeaderSiteUri");
			}
			if (Guid.Empty == databaseId)
			{
				throw new ArgumentNullException("databaseId");
			}
			string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, this.SiteMapDatabase.Farm);
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_addUrlToDeletedSite(new Guid?(siteId), hostHeaderLookupKey, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme)), new byte?((byte)zone), appSiteDomainId, new Guid?(databaseId)))
			{
				try
				{
					this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2601)
					{
						throw new ArgumentException(SPResource.GetString("SiteNameInUse", new object[] { hostHeaderSiteUri.ToString() }), ex);
					}
					throw;
				}
				int returnValue = spsqlCommand.ReturnValue;
			}
		}

		// Token: 0x060068DF RID: 26847 RVA: 0x00318018 File Offset: 0x00316218
		void ISPSiteLookupProviderHostHeaderMultiUrl.SetUrlZoneForDeletedSite(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone, Guid databaseId)
		{
			if (null == hostHeaderSiteUri)
			{
				throw new ArgumentNullException("hostHeaderSiteUri");
			}
			if (Guid.Empty == databaseId)
			{
				throw new ArgumentNullException("databaseId");
			}
			string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, this.SiteMapDatabase.Farm);
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_SetUrlZoneForDeletedSite(new Guid?(siteId), hostHeaderLookupKey, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme)), new byte?((byte)zone), new Guid?(databaseId)))
			{
				try
				{
					this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2601)
					{
						throw new ArgumentException(SPResource.GetString("SiteNameInUse", new object[] { hostHeaderSiteUri.ToString() }), ex);
					}
					throw;
				}
				int returnValue = spsqlCommand.ReturnValue;
			}
		}

		// Token: 0x060068E0 RID: 26848 RVA: 0x00318118 File Offset: 0x00316318
		List<SPSiteLookupInfo> ISPSiteLookupProviderHostHeaderMultiUrl.LookupManagedPathSitesByRootHostHeader(string rootHostHeader, SPHostHeaderSiteUriScheme uriScheme)
		{
			List<SPSiteLookupInfo> list = new List<SPSiteLookupInfo>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getManagedPathSite(rootHostHeader, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(uriScheme)), new Guid?(SPFarm.Local.Id)))
			{
				if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
				{
					spsqlCommand.Parameters.RemoveAt("@FarmId");
				}
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						SPSiteLookupInfo spsiteLookupInfo = new SPSiteLookupInfo();
						spsiteLookupInfo.ApplicationId = sqlDataReader.GetGuid(0);
						spsiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(1);
						spsiteLookupInfo.SiteId = sqlDataReader.GetGuid(2);
						spsiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(3) ? Guid.Empty : sqlDataReader.GetGuid(3));
						spsiteLookupInfo.Path = sqlDataReader.GetString(4);
						spsiteLookupInfo.HostHeaderIsSiteName = sqlDataReader.GetBoolean(7);
						if (spsiteLookupInfo.HostHeaderIsSiteName)
						{
							((ISPSiteLookupInfo)spsiteLookupInfo).HostHeaderSiteUriScheme = SPHostHeaderSiteUri.DeserializeUriScheme((int)sqlDataReader.GetByte(6));
						}
						if (!sqlDataReader.IsDBNull(8) && !sqlDataReader.IsDBNull(9))
						{
							((ISPSiteLookupInfo)spsiteLookupInfo).SubscriptionName = sqlDataReader.GetString(8);
							((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainId = sqlDataReader.GetString(9);
							((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainPrefix = SPUtility.BuildAppSiteDomainPrefix(((ISPSiteLookupInfo)spsiteLookupInfo).SubscriptionName, ((ISPSiteLookupInfo)spsiteLookupInfo).AppSiteDomainId);
						}
						list.Add(spsiteLookupInfo);
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException();
				}
			}
			return list;
		}

		// Token: 0x060068E1 RID: 26849 RVA: 0x003182C0 File Offset: 0x003164C0
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionsInContentDB(Guid databaseId, bool onlySubsWithFunSites)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseContentDBToFetchSiteSubscription) && SPGlobal.IsSPO)
			{
				ULS.SendTraceTag(21293019U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "proc_getSiteSubscriptionsInContentDB is getting extecuted against SiteMap DB!, instead of Content DB.");
			}
			ULS.SendTraceTag(6678094U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all site subscriptions in content database {1}.", new object[] { this.SiteMapDatabase, databaseId });
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSiteSubscriptionsInContentDB(new Guid?(databaseId), new bool?(onlySubsWithFunSites)))
			{
				if (!this.SiteMapDatabase.SupportsFunSiteFilterParam)
				{
					spsqlCommand.Parameters.RemoveAt("@OnlySubsWithFunSites");
				}
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						list.Add(sqlDataReader.GetGuid(0));
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_getSiteSubscriptionsInContentDB", spsqlCommand.ReturnValue }));
				}
			}
			return list;
		}

		// Token: 0x060068E2 RID: 26850 RVA: 0x00318400 File Offset: 0x00316600
		private Dictionary<Guid, List<Guid>> GetSiteSubscriptionsWithFundamentalDatabases()
		{
			ULS.SendTraceTag(6678095U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all site subscriptions with fundamental databases.", new object[] { this.SiteMapDatabase });
			Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSiteSubscriptionsWithFundamentalDbs())
			{
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(0);
						if (!dictionary.ContainsKey(guid))
						{
							dictionary[guid] = new List<Guid>();
						}
						dictionary[guid].Add(sqlDataReader.GetGuid(1));
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_getSiteSubscriptionsWithFundamentalDb", spsqlCommand.ReturnValue }));
				}
			}
			return dictionary;
		}

		// Token: 0x060068E3 RID: 26851 RVA: 0x0031850C File Offset: 0x0031670C
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionsInWebApplication(Guid applicationId)
		{
			ULS.SendTraceTag(6678096U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all site subscriptions in web application {1}.", new object[] { this.SiteMapDatabase, applicationId });
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable))
			{
				ULS.SendTraceTag(6678097U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Site subscription in web app enumeration stack: {0}", new object[] { SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable) });
			}
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSiteSubscriptionsInWebApplication(new Guid?(applicationId), new Guid?(SPFarm.Local.Id)))
			{
				if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
				{
					spsqlCommand.Parameters.RemoveAt("@FarmId");
				}
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						list.Add(sqlDataReader.GetGuid(0));
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_getSiteSubscriptionsInWebApplication", spsqlCommand.ReturnValue }));
				}
			}
			return list;
		}

		// Token: 0x060068E4 RID: 26852 RVA: 0x0031866C File Offset: 0x0031686C
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionsInFarm()
		{
			ULS.SendTraceTag(6678098U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all site subscriptions in entire farm.", new object[] { this.SiteMapDatabase });
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable))
			{
				ULS.SendTraceTag(6678099U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Site subscription in farm enumeration stack: {0}", new object[] { SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable) });
			}
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSubscriptionIds())
			{
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						list.Add(sqlDataReader.GetGuid(0));
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_getSubscriptionIds", spsqlCommand.ReturnValue }));
				}
			}
			return list;
		}

		// Token: 0x060068E5 RID: 26853 RVA: 0x00318790 File Offset: 0x00316990
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteIdsBySiteSubscription(Guid subscriptionId)
		{
			ULS.SendTraceTag(6678100U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all sites in site subscription {1}.", new object[] { this.SiteMapDatabase, subscriptionId });
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSiteIds(new Guid?(subscriptionId), new Guid?(SPFarm.Local.Id)))
			{
				if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
				{
					spsqlCommand.Parameters.RemoveAt("@FarmId");
				}
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						list.Add(sqlDataReader.GetGuid(0));
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_getSiteIds", spsqlCommand.ReturnValue }));
				}
			}
			return list;
		}

		// Token: 0x060068E6 RID: 26854 RVA: 0x003188B0 File Offset: 0x00316AB0
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetContentDatabaseIdsBySiteSubscription(Guid subscriptionId)
		{
			ULS.SendTraceTag(6678101U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all content databases in site subscription {1} with SubscriptionName is not null.", new object[] { this.SiteMapDatabase, subscriptionId });
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getContentDatabaseIdsWithSubscriptionName(new Guid?(subscriptionId)))
			{
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						list.Add(sqlDataReader.GetGuid(0));
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_getContentDatabaseIdsWithSubscriptionName", spsqlCommand.ReturnValue }));
				}
			}
			return list;
		}

		// Token: 0x060068E7 RID: 26855 RVA: 0x003189A4 File Offset: 0x00316BA4
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetContentDatabaseIds(Guid subscriptionId)
		{
			ULS.SendTraceTag(17847553U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all content databases in site subscription {1}.", new object[] { this.SiteMapDatabase, subscriptionId });
			List<Guid> list = new List<Guid>();
			if (SPConfigurationDatabase.Local.SupportsGetContentDatabaseIds)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getContentDatabaseIds(new Guid?(subscriptionId)))
				{
					using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader.Read())
						{
							list.Add(sqlDataReader.GetGuid(0));
						}
					}
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_getContentDatabaseIds", spsqlCommand.ReturnValue }));
					}
					return list;
				}
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "{0} database is not upgraded with store procedure proc_getContentDatabaseIds.", new object[] { this.SiteMapDatabase }));
		}

		// Token: 0x060068E8 RID: 26856 RVA: 0x00318AD0 File Offset: 0x00316CD0
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionSiteIdsInContentDatabase(Guid databaseId, Guid subscriptionId)
		{
			ULS.SendTraceTag(6678102U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all sites in site subscription {1} in content database {2}.", new object[] { this.SiteMapDatabase, subscriptionId, databaseId });
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseContentDBToFetchSiteIdsForSiteSubscription) && SPGlobal.IsSPO)
			{
				ULS.SendTraceTag(21353419U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "proc_getSiteSubscriptionSiteIdsInContentDatabase is getting extecuted against SiteMap DB!, instead of Content DB.");
			}
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSiteSubscriptionSiteIdsInContentDatabase(new Guid?(databaseId), new Guid?(subscriptionId), new Guid?(SPFarm.Local.Id)))
			{
				if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
				{
					spsqlCommand.Parameters.RemoveAt("@FarmId");
				}
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						list.Add(sqlDataReader.GetGuid(0));
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_getSiteSubscriptionSiteIdsInContentDatabase", spsqlCommand.ReturnValue }));
				}
			}
			return list;
		}

		// Token: 0x060068E9 RID: 26857 RVA: 0x00318C28 File Offset: 0x00316E28
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionSiteIdsInWebApplication(Guid applicationId, Guid subscriptionId)
		{
			ULS.SendTraceTag(6678103U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all sites in site subscription {1} in web application {2}.", new object[] { this.SiteMapDatabase, subscriptionId, applicationId });
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSiteSubscriptionSiteIdsInWebApplication(new Guid?(applicationId), new Guid?(subscriptionId), new Guid?(SPFarm.Local.Id)))
			{
				if (!this.SiteMapDatabase.SupportFarmIdFilterForDualMount)
				{
					spsqlCommand.Parameters.RemoveAt("@FarmId");
				}
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						list.Add(sqlDataReader.GetGuid(0));
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_getSiteSubscriptionSiteIdsInWebApplication", spsqlCommand.ReturnValue }));
				}
			}
			return list;
		}

		// Token: 0x060068EA RID: 26858 RVA: 0x00318D58 File Offset: 0x00316F58
		void ISPSiteLookupProviderSiteSubscription.SetSubscriptionName(Guid subscriptionId, string subscriptionName)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_setSubscriptionName(new Guid?(subscriptionId), subscriptionName))
			{
				this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_setSubscriptionName", spsqlCommand.ReturnValue }));
				}
			}
		}

		// Token: 0x060068EB RID: 26859 RVA: 0x00318DE0 File Offset: 0x00316FE0
		bool ISPSiteLookupProviderSiteSubscription.SupportsSingletonSubscriptionLookups()
		{
			return this.SiteMapDatabase.SupportsSingletonSubscriptionLookups;
		}

		// Token: 0x060068EC RID: 26860 RVA: 0x00318DF0 File Offset: 0x00316FF0
		bool ISPSiteLookupProviderSiteSubscription.DoesSubscriptionExist(Guid subscriptionId, Guid farmId, Guid? webApplicationId, Guid? databaseId)
		{
			if (databaseId != null)
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseContentDBToFetchSiteSubscription) && SPGlobal.IsSPO)
				{
					ULS.SendTraceTag(21293020U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "proc_checkSubscriptionIdExistsInContentDB is getting extecuted against SiteMap DB!, instead of Content DB. StackTrace {0}", new object[] { new StackTrace(true).ToString() });
				}
				using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_checkSubscriptionIdExistsInContentDB(new Guid?(subscriptionId), new Guid?(farmId), new Guid?(databaseId.Value)))
				{
					this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
					return spsqlCommand.ReturnValue == 1;
				}
			}
			if (webApplicationId != null)
			{
				using (SPSqlCommand spsqlCommand2 = SPStoredProceduresSiteMap.proc_checkSubscriptionIdExistsInWebApplication(new Guid?(subscriptionId), new Guid?(farmId), new Guid?(webApplicationId.Value)))
				{
					this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand2);
					return spsqlCommand2.ReturnValue == 1;
				}
			}
			bool flag;
			using (SPSqlCommand spsqlCommand3 = SPStoredProceduresSiteMap.proc_checkSubscriptionIdExistsInFarm(new Guid?(subscriptionId), new Guid?(farmId)))
			{
				this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand3);
				flag = spsqlCommand3.ReturnValue == 1;
			}
			return flag;
		}

		// Token: 0x060068ED RID: 26861 RVA: 0x00318F58 File Offset: 0x00317158
		long ISPSiteLookupProviderSiteSubscription.GetSiteCountBySiteSubscriptionAndPathPrefix(Guid subscriptionId, string pathPrefix)
		{
			ULS.SendTraceTag(22095522U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting site count by site subscription [{0}] and pathPrefix [{1}] from database [{2}].", new object[] { subscriptionId, pathPrefix, this.SiteMapDatabase });
			long num = 0L;
			if (this.SiteMapDatabase.SupportsGetSiteCountBySubscriptionIdAndPathPrefix)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSiteCountBySubscriptionIdAndPathPrefix(new Guid?(subscriptionId), pathPrefix))
				{
					using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							num = sqlDataReader.GetInt64(0);
						}
					}
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_getSiteCountBySubscriptionIdAndPathPrefix", spsqlCommand.ReturnValue }));
					}
					return num;
				}
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "{0} database is not upgraded with store procedure proc_getSiteCountBySubscriptionIdAndPathPrefix.", new object[] { this.SiteMapDatabase }));
		}

		// Token: 0x060068EE RID: 26862 RVA: 0x00319080 File Offset: 0x00317280
		List<SPSiteUrl> ISPSiteLookupProviderAppSiteDomain.SetAppSiteDomainPrefix(Guid siteId, string subscriptionName, bool overwrite, string appSiteDomainIdToUse, out string newAppSiteDomainId)
		{
			List<SPSiteUrl> list = null;
			newAppSiteDomainId = null;
			SqlParameter sqlParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_SetAppSiteDomainPrefix(new Guid?(siteId), subscriptionName, new bool?(overwrite), appSiteDomainIdToUse, out sqlParameter))
			{
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					if (sqlDataReader.FieldCount != 0)
					{
						while (sqlDataReader.Read())
						{
							if (list == null)
							{
								list = new List<SPSiteUrl>();
							}
							SPSiteUrl spsiteUrl = new SPSiteUrl();
							string @string = sqlDataReader.GetString(0);
							spsiteUrl.Url = new Uri(SPHostHeaderSiteUri.GetSchemeString(SPHostHeaderSiteUri.DeserializeUriScheme((int)sqlDataReader.GetByte(1))) + Uri.SchemeDelimiter + @string);
							spsiteUrl.Zone = (SPUrlZone)sqlDataReader.GetByte(2);
							spsiteUrl.AppSiteDomainId = sqlDataReader.GetString(3);
							list.Add(spsiteUrl);
						}
						sqlDataReader.NextResult();
					}
					int returnValue = spsqlCommand.ReturnValue;
					switch (returnValue)
					{
					case 0:
						goto IL_017F;
					case 1:
						break;
					case 2:
						SPUtility.ThrowSPExceptionWithTraceTag(4071704U, ULSCat.msoulscat_WSS_AppDeployment, "SPSiteWithIdCouldNotBeFound", new object[] { siteId.ToString() });
						goto IL_017F;
					default:
						if (returnValue == 85)
						{
							SPUtility.ThrowSPExceptionWithTraceTag(4071703U, ULSCat.msoulscat_WSS_AppDeployment, "AppSiteDomainPrefixAlreadyAssigned", new object[0]);
							goto IL_017F;
						}
						if (returnValue == 1357)
						{
							SPUtility.ThrowSPExceptionWithTraceTag(4071702U, ULSCat.msoulscat_WSS_AppDeployment, "AppSiteDomainIdCreationFailed", new object[0]);
							goto IL_017F;
						}
						break;
					}
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_SetAppSiteDomainPrefix", spsqlCommand.ReturnValue }));
					IL_017F:
					if (sqlParameter != null && DBNull.Value != sqlParameter.Value)
					{
						newAppSiteDomainId = (string)sqlParameter.Value;
					}
					if (string.IsNullOrEmpty(appSiteDomainIdToUse) && string.IsNullOrEmpty(newAppSiteDomainId))
					{
						SPUtility.ThrowArgumentExceptionWithTraceTag(4071705U, ULSCat.msoulscat_WSS_AppDeployment, "newAppSiteDomainId", typeof(ArgumentNullException));
					}
				}
			}
			return list;
		}

		// Token: 0x060068EF RID: 26863 RVA: 0x003192A8 File Offset: 0x003174A8
		string ISPSiteLookupProviderAppSiteDomain.CreateNewAppSiteDomainIds(int count, string subscriptionName)
		{
			string text = null;
			SqlParameter sqlParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_createNewAppSiteDomainIds(new int?(count), subscriptionName, out sqlParameter))
			{
				using (this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						if (returnValue != 1357)
						{
							throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_createNewAppSiteDomainIds", spsqlCommand.ReturnValue }));
						}
						SPUtility.ThrowSPExceptionWithTraceTag(4071706U, ULSCat.msoulscat_WSS_AppDeployment, "AppSiteDomainIdCreationFailed", new object[0]);
					}
					if (sqlParameter != null && DBNull.Value != sqlParameter.Value)
					{
						text = (string)sqlParameter.Value;
					}
					if (string.IsNullOrEmpty(text))
					{
						SPUtility.ThrowArgumentExceptionWithTraceTag(4071707U, ULSCat.msoulscat_WSS_AppDeployment, "appSiteDomainIdsFlat", typeof(ArgumentNullException));
					}
				}
			}
			return text;
		}

		// Token: 0x060068F0 RID: 26864 RVA: 0x003193BC File Offset: 0x003175BC
		void ISPSiteLookupProviderSiteMapDatabase.RegisterContentDatabase(Guid databaseId, Guid farmId, Guid applicationId)
		{
			ULS.SendTraceTag(6678104U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Registering database {0} for farm {1} and web application {2}", new object[] { databaseId, farmId, applicationId });
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_setDatabaseRegistration(new Guid?(databaseId), new Guid?(farmId), new Guid?(applicationId)))
			{
				this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
			}
		}

		// Token: 0x060068F1 RID: 26865 RVA: 0x00319458 File Offset: 0x00317658
		void ISPSiteLookupProviderSiteMapDatabase.UnregisterContentDatabase(Guid databaseId, Guid farmId, Guid applicationId)
		{
			ULS.SendTraceTag(6678105U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Unregistering database {0} for farm {1} and web application {2}", new object[] { databaseId, farmId, applicationId });
			if (applicationId == Guid.Empty)
			{
				using (SqlCommand sqlCommand = new SqlCommand("DELETE FROM dbo.DatabaseRegistration WHERE DatabaseId=@DatabaseId AND FarmId=@FarmId"))
				{
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = databaseId;
					sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = farmId;
					this.SiteMapDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
					return;
				}
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_dropDatabaseRegistration(new Guid?(databaseId), new Guid?(farmId), new Guid?(applicationId)))
			{
				this.SiteMapDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
			}
		}

		// Token: 0x060068F2 RID: 26866 RVA: 0x00319578 File Offset: 0x00317778
		bool ISPSiteLookupProviderSiteMapDatabase.IsContentDatabaseRegistered(Guid databaseId, Guid farmId, Guid applicationId, out Guid foreignFarmId, out Guid foreignApplicationId)
		{
			bool flag = false;
			foreignFarmId = Guid.Empty;
			foreignApplicationId = Guid.Empty;
			ULS.SendTraceTag(6678106U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking registration of database {0} for farm {1} and web application {2}", new object[] { databaseId, farmId, applicationId });
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getDatabaseRegistration(new Guid?(databaseId), null, null))
			{
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(1);
						Guid guid2 = sqlDataReader.GetGuid(2);
						if (guid == farmId)
						{
							if (guid2 != applicationId)
							{
								ULS.SendTraceTag(4301150U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Database {0} is registered to farm {1}, but under a different web application {2}", new object[] { databaseId, farmId, guid2 });
							}
							else
							{
								ULS.SendTraceTag(4301151U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Database {0} is registered to farm {1} and  web application {2}", new object[] { databaseId, farmId, applicationId });
							}
							flag = true;
						}
						else
						{
							ULS.SendTraceTag(4301152U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Database {0} is registered to a foreign farm {1} and web application {2}", new object[] { databaseId, guid, guid2 });
							foreignFarmId = guid;
							foreignApplicationId = guid2;
						}
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
			}
			return flag;
		}

		// Token: 0x060068F3 RID: 26867 RVA: 0x0031977C File Offset: 0x0031797C
		List<Guid> ISPSiteLookupProviderSiteMapDatabase.GetRegisteredContentDatabases(Guid farmId, Guid applicationId)
		{
			ULS.SendTraceTag(6678107U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting all registered content databases for farm {0} and web application {1}", new object[] { farmId, applicationId });
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getDatabaseRegistration(null, new Guid?(farmId), new Guid?(applicationId)))
			{
				using (SqlDataReader sqlDataReader = this.SiteMapDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(0);
						list.Add(guid);
					}
				}
				int returnValue = spsqlCommand.ReturnValue;
			}
			return list;
		}

		// Token: 0x060068F4 RID: 26868 RVA: 0x00319854 File Offset: 0x00317A54
		internal static Dictionary<Guid, int> GetAllExtensionMap(SqlSession sqlSession, int mapValueMask)
		{
			SPFarm local = SPFarm.Local;
			Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
			try
			{
				ULS.SendTraceTag(6678108U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting all extensions map with mask {0}", new object[] { mapValueMask });
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetStoredProcedure("proc_GetAllExtensionMap");
					spsqlCommand.Parameters.AddWithValue("@FarmId", local.Id);
					spsqlCommand.Parameters.AddWithValue("@MapValueMask", mapValueMask);
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader.Read())
						{
							Guid guid = sqlDataReader.GetGuid(0);
							int @int = sqlDataReader.GetInt32(1);
							dictionary[guid] = @int;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5611746U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error calling GetAllExtensionMap on database [{0}], mapvalueMask [{1}] : {2}", new object[]
				{
					SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString),
					mapValueMask,
					ex.ToString()
				});
				throw;
			}
			return dictionary;
		}

		// Token: 0x060068F5 RID: 26869 RVA: 0x0031999C File Offset: 0x00317B9C
		internal static Dictionary<Guid, int> GetExtensionMap(SqlSession sqlSession, Guid siteSubscriptionId)
		{
			SPFarm local = SPFarm.Local;
			Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
			try
			{
				ULS.SendTraceTag(6678109U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting extension map for site subscription {0}", new object[] { siteSubscriptionId });
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetStoredProcedure("proc_GetExtensionMap");
					spsqlCommand.Parameters.AddWithValue("@SiteSubscriptionId", siteSubscriptionId);
					spsqlCommand.Parameters.AddWithValue("@FarmId", local.Id);
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader.Read())
						{
							Guid guid = sqlDataReader.GetGuid(0);
							int @int = sqlDataReader.GetInt32(1);
							if (dictionary.ContainsKey(guid))
							{
								Dictionary<Guid, int> dictionary2;
								Guid guid2;
								(dictionary2 = dictionary)[guid2 = guid] = dictionary2[guid2] | @int;
							}
							else
							{
								dictionary[guid] = @int;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5611747U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error calling GetExtensionMap on database [{0}], subid [{1}] : {2}", new object[]
				{
					SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString),
					siteSubscriptionId,
					ex.ToString()
				});
				throw;
			}
			return dictionary;
		}

		// Token: 0x060068F6 RID: 26870 RVA: 0x00319B0C File Offset: 0x00317D0C
		internal static void SetExtensionMap(SqlSession sqlSession, Guid siteSubscriptionId, Guid databaseId, int mapValue, Version schemaVersion)
		{
			try
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					if (schemaVersion >= SPSiteMapDatabaseSiteLookupProvider.s_ExtensionMapV2SchemaVersion && !SPKillSwitch.IsActivated(SPSiteMapDatabaseSiteLookupProvider.s_ExtensionMapV2SprocKillSwitch, SPSiteMapDatabaseSiteLookupProvider.s_ExtensionMapV2SprocDescription, SPSiteMapDatabaseSiteLookupProvider.s_ExtensionMapV2SprocModifiedDate))
					{
						spsqlCommand.SetStoredProcedure("proc_SetExtensionMapV2");
						spsqlCommand.Parameters.AddWithValue("@SiteSubscriptionId", siteSubscriptionId);
						spsqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
						spsqlCommand.Parameters.AddWithValue("@MapValue", mapValue);
						sqlSession.ExecuteNonQuery(spsqlCommand);
						ULS.SendTraceTag(6571354U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "SUCCESS: SetExtensionMapV2 on database [{0}], subid [{1}], dbid [{2}], mapvalue [{3}]", new object[]
						{
							SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString),
							siteSubscriptionId,
							databaseId,
							mapValue
						});
					}
					else
					{
						spsqlCommand.SetStoredProcedure("proc_SetExtensionMap");
						spsqlCommand.Parameters.AddWithValue("@SiteSubscriptionId", siteSubscriptionId);
						spsqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
						spsqlCommand.Parameters.AddWithValue("@MapValue", mapValue);
						sqlSession.ExecuteNonQuery(spsqlCommand);
						ULS.SendTraceTag(24646941U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "SUCCESS: SetExtensionMap on database [{0}], subid [{1}], dbid [{2}], mapvalue [{3}]", new object[]
						{
							SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString),
							siteSubscriptionId,
							databaseId,
							mapValue
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5611776U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error calling SetExtensionMap on database [{0}], subid [{1}], dbid [{2}], mapvalue [{3}] : {4}", new object[]
				{
					SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString),
					siteSubscriptionId,
					databaseId,
					mapValue,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x060068F7 RID: 26871 RVA: 0x00319D34 File Offset: 0x00317F34
		internal static void ResetExtensionMap(SqlSession sqlSession, Guid siteSubscriptionId, Guid databaseId, int mapValue, Version schemaVersion)
		{
			try
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					if (schemaVersion >= SPSiteMapDatabaseSiteLookupProvider.s_ExtensionMapV2SchemaVersion && !SPKillSwitch.IsActivated(SPSiteMapDatabaseSiteLookupProvider.s_ExtensionMapV2SprocKillSwitch, SPSiteMapDatabaseSiteLookupProvider.s_ExtensionMapV2SprocDescription, SPSiteMapDatabaseSiteLookupProvider.s_ExtensionMapV2SprocModifiedDate))
					{
						spsqlCommand.SetStoredProcedure("proc_ResetExtensionMapV2");
						spsqlCommand.Parameters.AddWithValue("@SiteSubscriptionId", siteSubscriptionId);
						spsqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
						spsqlCommand.Parameters.AddWithValue("@MapValue", mapValue);
						sqlSession.ExecuteNonQuery(spsqlCommand);
						ULS.SendTraceTag(6571355U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SUCCESS: ResetExtensionMapV2 on database [{0}], subid [{1}], dbid [{2}], mapvalue [{3}]", new object[]
						{
							SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString),
							siteSubscriptionId,
							databaseId,
							mapValue
						});
					}
					else
					{
						spsqlCommand.SetStoredProcedure("proc_ResetExtensionMap");
						spsqlCommand.Parameters.AddWithValue("@SiteSubscriptionId", siteSubscriptionId);
						spsqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
						spsqlCommand.Parameters.AddWithValue("@MapValue", mapValue);
						sqlSession.ExecuteNonQuery(spsqlCommand);
						ULS.SendTraceTag(24646942U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SUCCESS: ResetExtensionMap on database [{0}], subid [{1}], dbid [{2}], mapvalue [{3}]", new object[]
						{
							SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString),
							siteSubscriptionId,
							databaseId,
							mapValue
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5611777U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error calling ResetExtensionMap on database [{0}], subid [{1}], dbid [{2}], mapvalue [{3}]: {4}", new object[]
				{
					SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString),
					siteSubscriptionId,
					databaseId,
					mapValue,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x060068F8 RID: 26872 RVA: 0x00319F5C File Offset: 0x0031815C
		internal static void RestoreExtensionMap(SqlSession sqlSession, Dictionary<Guid, int> dict, Guid databaseId, int extensionMapValue, int countRootSiteCollection)
		{
			if (countRootSiteCollection > 0)
			{
				extensionMapValue |= SPServiceDataMap.ExtensionIndexAddDefaultDatabase(extensionMapValue);
			}
			try
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetStoredProcedure("proc_RestoreExtensionMap");
					spsqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
					string text = string.Empty;
					foreach (KeyValuePair<Guid, int> keyValuePair in dict)
					{
						text += string.Format(CultureInfo.InvariantCulture, "EXEC proc_SetExtensionMap '{0}', '{1}', {2};", new object[] { keyValuePair.Key, databaseId, keyValuePair.Value });
					}
					spsqlCommand.Parameters.AddWithValue("@InsertQuery", text);
					sqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5611778U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error calling RestoreExtensionMap on database [{0}], countRootSiteCollection [{1}], dict size [{2}] : {3}", new object[]
				{
					SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString),
					countRootSiteCollection,
					dict.Count,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x060068F9 RID: 26873 RVA: 0x0031A0C8 File Offset: 0x003182C8
		internal static Guid GetDefaultExtensionDataHost(SqlSession sqlSession, Guid siteSubscriptionId)
		{
			Guid guid2;
			try
			{
				Guid guid = Guid.Empty;
				ULS.SendTraceTag(6678110U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting extension data host for site subscription {0}", new object[] { siteSubscriptionId });
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetStoredProcedure("proc_GetDefaultExtensionDataHost");
					spsqlCommand.Parameters.AddWithValue("@SubscriptionId", siteSubscriptionId);
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							guid = sqlDataReader.GetGuid(0);
						}
					}
				}
				guid2 = guid;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5838917U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error calling GetDefaultExtensionHost for subscription {0} : {1}", new object[]
				{
					siteSubscriptionId,
					ex.ToString()
				});
				throw;
			}
			return guid2;
		}

		// Token: 0x060068FA RID: 26874 RVA: 0x0031A1CC File Offset: 0x003183CC
		Dictionary<Guid, int> ISPSiteLookupProviderExtensionMap.GetAllExtensionMap(int mapValueMask)
		{
			return SPSiteMapDatabaseSiteLookupProvider.GetAllExtensionMap(this.SiteMapDatabase.SqlSession, mapValueMask);
		}

		// Token: 0x060068FB RID: 26875 RVA: 0x0031A1DF File Offset: 0x003183DF
		Dictionary<Guid, int> ISPSiteLookupProviderExtensionMap.GetExtensionMap(Guid siteSubscriptionId)
		{
			return SPSiteMapDatabaseSiteLookupProvider.GetExtensionMap(this.SiteMapDatabase.SqlSession, siteSubscriptionId);
		}

		// Token: 0x060068FC RID: 26876 RVA: 0x0031A1F2 File Offset: 0x003183F2
		void ISPSiteLookupProviderExtensionMap.SetExtensionMap(Guid siteSubscriptionId, Guid databaseId, int mapValue)
		{
			SPSiteMapDatabaseSiteLookupProvider.SetExtensionMap(this.SiteMapDatabase.SqlSession, siteSubscriptionId, databaseId, mapValue, this.SiteMapDatabase.StoredProceduresSchemaVersion);
		}

		// Token: 0x060068FD RID: 26877 RVA: 0x0031A212 File Offset: 0x00318412
		void ISPSiteLookupProviderExtensionMap.ResetExtensionMap(Guid siteSubscriptionId, Guid databaseId, int mapValue)
		{
			SPSiteMapDatabaseSiteLookupProvider.ResetExtensionMap(this.SiteMapDatabase.SqlSession, siteSubscriptionId, databaseId, mapValue, this.SiteMapDatabase.StoredProceduresSchemaVersion);
		}

		// Token: 0x060068FE RID: 26878 RVA: 0x0031A232 File Offset: 0x00318432
		void ISPSiteLookupProviderExtensionMap.RestoreExtensionMap(Dictionary<Guid, int> extensionMapEntries, Guid databaseId, int extensionMapValue, int countRootSiteCollection)
		{
			SPSiteMapDatabaseSiteLookupProvider.RestoreExtensionMap(this.SiteMapDatabase.SqlSession, extensionMapEntries, databaseId, extensionMapValue, countRootSiteCollection);
		}

		// Token: 0x060068FF RID: 26879 RVA: 0x0031A249 File Offset: 0x00318449
		Guid ISPSiteLookupProviderExtensionMap.GetDefaultExtensionDataHost(Guid siteSubscriptionId)
		{
			return SPSiteMapDatabaseSiteLookupProvider.GetDefaultExtensionDataHost(this.SiteMapDatabase.SqlSession, siteSubscriptionId);
		}

		// Token: 0x04003DE9 RID: 15849
		private SPSiteMapDatabase m_SiteMapDatabase;

		// Token: 0x04003DEA RID: 15850
		private SPConfigurationDatabaseSiteLookupProvider m_configDBSiteLookupProvider;

		// Token: 0x04003DEB RID: 15851
		private static readonly Guid s_SPEED_ConfigDB_refreshSiteMapDatabaseFromCacheKillSwitch = new Guid("95297c88-09d3-4808-a938-e604246ae6b2");

		// Token: 0x04003DEC RID: 15852
		private static Guid s_ExtensionMapV2SprocKillSwitch = new Guid("ed4daae1-8825-449e-b529-c8a954c0e621");

		// Token: 0x04003DED RID: 15853
		private static string s_ExtensionMapV2SprocDescription = "ExtensionMapV2SprocKillSwitch";

		// Token: 0x04003DEE RID: 15854
		private static string s_ExtensionMapV2SprocModifiedDate = "9/4/2017";

		// Token: 0x04003DEF RID: 15855
		private static Version s_ExtensionMapV2SchemaVersion = new Version("16.0.14.0");
	}
}
