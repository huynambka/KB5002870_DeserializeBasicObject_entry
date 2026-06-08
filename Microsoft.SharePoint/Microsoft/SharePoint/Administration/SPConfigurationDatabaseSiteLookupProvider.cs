using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007D7 RID: 2007
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPConfigurationDatabaseSiteLookupProvider : SPSiteLookupProvider, ISPSiteLookupProviderRecycleBin, ISPSiteLookupProviderEvalSites, ISPSiteLookupProviderHostHeaderMultiUrl, ISPSiteLookupProvider15, ISPSiteLookupProvider16, ISPSiteLookupProvider17, ISPSiteLookupProviderSiteSubscription, ISPSiteLookupProviderAppSiteDomain, ISPSiteLookupProviderExtensionMap
	{
		// Token: 0x06004F2D RID: 20269 RVA: 0x00266074 File Offset: 0x00264274
		internal SPConfigurationDatabaseSiteLookupProvider(SPConfigurationDatabase configurationDatabase)
		{
			this.m_ConfigurationDatabase = configurationDatabase;
		}

		// Token: 0x06004F2E RID: 20270 RVA: 0x00266084 File Offset: 0x00264284
		public override SPSiteLookupInfo LookupSite(SPWebApplication application, string sitePath)
		{
			SPSiteLookupInfo spsiteLookupInfo = null;
			if (sitePath.Length > SPConstants.MaximumSiteLength)
			{
				return null;
			}
			ULS.SendTraceTag(6678043U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for path '{1}' for web app {2}", new object[] { this.m_ConfigurationDatabase, sitePath, application });
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870848U), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPConfigurationDatabaseSiteLookupProvider.LookupSite(application, sitePath)", new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(50U),
				new SPSqlQueryCounter(),
				new SPCPUCycleCounter()
			}))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getSiteMap(new Guid?(application.Id), sitePath))
				{
					using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F2F RID: 20271 RVA: 0x00266284 File Offset: 0x00264484
		public override SPSiteLookupInfo LookupSite(Guid siteId)
		{
			SPSiteLookupInfo spsiteLookupInfo = null;
			ULS.SendTraceTag(6678044U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for site ID '{1}'.", new object[] { this.m_ConfigurationDatabase, siteId });
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870849U), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPConfigurationDatabaseSiteLookupProvider.LookupSite(siteId)", new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(50U),
				new SPSqlQueryCounter(),
				new SPCPUCycleCounter()
			}))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getSiteMapById(new Guid?(siteId)))
				{
					using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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
			return spsiteLookupInfo;
		}

		// Token: 0x06004F30 RID: 20272 RVA: 0x0026649C File Offset: 0x0026469C
		public override SPSiteMultiUrlLookupInfo LookupHostHeaderSiteInfo(string hostHeaderSiteName)
		{
			SPSiteMultiUrlLookupInfo spsiteMultiUrlLookupInfo = new SPSiteMultiUrlLookupInfo();
			ULS.SendTraceTag(6678045U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for host header site name '{1}'", new object[] { this.m_ConfigurationDatabase, hostHeaderSiteName });
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870850U), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPConfigurationDatabaseSiteLookupProvider.LookupHostHeaderSiteInfo", new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(50U),
				new SPSqlQueryCounter(),
				new SPCPUCycleCounter()
			}))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getSiteInfoOfHostHeaderSite(hostHeaderSiteName))
				{
					using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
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
			return spsiteMultiUrlLookupInfo;
		}

		// Token: 0x06004F31 RID: 20273 RVA: 0x002665D4 File Offset: 0x002647D4
		internal override SPSiteMultiUrlLookupInfo LookupAppSiteDomainPrefixSiteIdAndZone(string appSiteDomainPrefix, SPHostHeaderSiteUriScheme scheme)
		{
			SPSiteMultiUrlLookupInfo spsiteMultiUrlLookupInfo = new SPSiteMultiUrlLookupInfo();
			string text = null;
			string text2 = null;
			if (!SPUtility.SplitAppSiteDomainPrefix(appSiteDomainPrefix, ref text, ref text2))
			{
				ULS.SendTraceTag(1628124U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Splitting the AppSiteDomainPrefix using {0} failed.", new object[] { appSiteDomainPrefix });
				SPUtility.ThrowSPExceptionWithTraceTag(1628125U, ULSCat.msoulscat_WSS_Topology, "InvalidArgumentText", new object[] { "AppSiteDomainPrefix" });
			}
			ULS.SendTraceTag(6678046U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for app domain prefix '{1}' and scheme {2}", new object[] { this.m_ConfigurationDatabase, appSiteDomainPrefix, scheme });
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870851U), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPConfigurationDatabaseSiteLookupProvider.LookupAppSiteDomainPrefixSiteIdAndZone", new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(50U),
				new SPSqlQueryCounter(),
				new SPCPUCycleCounter()
			}))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_GetSiteInfoFromAppSiteDomainPrefix(text, text2, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(scheme))))
				{
					using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F32 RID: 20274 RVA: 0x002667C8 File Offset: 0x002649C8
		public override int AddSite(SPSiteLookupInfo info)
		{
			return this.AddSite(info, false);
		}

		// Token: 0x06004F33 RID: 20275 RVA: 0x002667D4 File Offset: 0x002649D4
		public int AddSite(SPSiteLookupInfo info, bool resyncMode)
		{
			SPStoredProceduresConfig.tvpSiteUrls2 tvpSiteUrls;
			SqlParameter sqlParameter;
			int num;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_putSiteMap(new Guid?(info.ApplicationId), new Guid?(info.DatabaseId), new Guid?(info.SiteId), (info.SiteSubscriptionId != Guid.Empty) ? new Guid?(info.SiteSubscriptionId) : null, info.Path, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(((ISPSiteLookupInfo)info).HostHeaderSiteUriScheme)), info.RedirectUrl, new bool?(info.HostHeaderIsSiteName), new bool?(resyncMode), ((ISPSiteLookupInfo)info).SubscriptionName, ((ISPSiteLookupInfo)info).AppSiteDomainId, out tvpSiteUrls, out sqlParameter))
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
					using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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
					ULS.SendTraceTag(2461974U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "The app site domain prefix for this site or one of the app site domain ids for the site urls is in use. Site Id is {0} Subscription name is {1} AppSiteDomainId is {2}.", new object[]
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
					num = (int)sqlParameter.Value;
				}
			}
			return num;
		}

		// Token: 0x06004F34 RID: 20276 RVA: 0x00266AB8 File Offset: 0x00264CB8
		public override bool RemoveSite(Guid siteId)
		{
			bool flag = false;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_dropSiteMap(new Guid?(siteId)))
			{
				this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException();
				}
			}
			return flag;
		}

		// Token: 0x06004F35 RID: 20277 RVA: 0x00266B18 File Offset: 0x00264D18
		public override void RenameHostHeaderSite(Guid siteId, Uri newHostHeaderSiteUri)
		{
			if (null == newHostHeaderSiteUri)
			{
				throw new ArgumentNullException("newHostHeaderSiteUri");
			}
			this.RenameSite(siteId, newHostHeaderSiteUri, true);
		}

		// Token: 0x06004F36 RID: 20278 RVA: 0x00266B37 File Offset: 0x00264D37
		public override void RenamePathBasedSite(Guid siteId, Uri newUri)
		{
			if (null == newUri)
			{
				throw new ArgumentNullException("newUri");
			}
			this.RenameSite(siteId, newUri, false);
		}

		// Token: 0x06004F37 RID: 20279 RVA: 0x00266B58 File Offset: 0x00264D58
		private void RenameSite(Guid siteId, Uri newUri, bool isHostHeaderSite)
		{
			string text;
			if (isHostHeaderSite)
			{
				text = SPSite.GetHostHeaderLookupKey(newUri, this.m_ConfigurationDatabase.Farm);
			}
			else
			{
				text = newUri.AbsolutePath;
			}
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(newUri);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_renameSiteMap(new Guid?(siteId), text, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme))))
			{
				try
				{
					this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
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
			}
		}

		// Token: 0x06004F38 RID: 20280 RVA: 0x00266C38 File Offset: 0x00264E38
		public override bool SiteExists(Guid id)
		{
			ULS.SendTraceTag(6678047U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for existence of site ID '{1}'", new object[] { this.m_ConfigurationDatabase, id });
			bool flag;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_SiteExists(new Guid?(id)))
			{
				this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue == 1)
				{
					flag = true;
				}
				else
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06004F39 RID: 20281 RVA: 0x00266CC8 File Offset: 0x00264EC8
		public override void SetSiteSubscription(Guid siteId, Guid siteSubscriptionId)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_setSubscription(new Guid?(siteId), new Guid?(siteSubscriptionId)))
			{
				this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_setSubscription", spsqlCommand.ReturnValue }));
				}
			}
		}

		// Token: 0x06004F3A RID: 20282 RVA: 0x00266D54 File Offset: 0x00264F54
		public override IList<string> GetSiteNames(SPWebApplication application)
		{
			return this.GetSiteNames(application, SPSiteCollection.Scope.WebApplication, SPSiteCollection.CollectionType.NonRedirected);
		}

		// Token: 0x06004F3B RID: 20283 RVA: 0x00266D5F File Offset: 0x00264F5F
		public override IList<string> GetSiteNames(SPContentDatabase database)
		{
			return this.GetSiteNames(database, SPSiteCollection.Scope.ContentDatabase, SPSiteCollection.CollectionType.NonRedirected);
		}

		// Token: 0x06004F3C RID: 20284 RVA: 0x00266D6C File Offset: 0x00264F6C
		internal IList<string> GetSiteNames(SPPersistedObject obj, SPSiteCollection.Scope scope, SPSiteCollection.CollectionType type)
		{
			SPWebApplication spwebApplication = obj as SPWebApplication;
			if (spwebApplication == null)
			{
				spwebApplication = (obj as SPContentDatabase).WebApplication;
			}
			ULS.SendTraceTag(6678048U, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for all site collections of type {1} within {2} {3}.", new object[] { this.m_ConfigurationDatabase, type, scope, obj });
			List<string> list = new List<string>();
			IList<string> list2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getSiteNames(new Guid?(obj.Id), new int?((int)scope), new int?((int)type)))
			{
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F3D RID: 20285 RVA: 0x00266EBC File Offset: 0x002650BC
		public List<Guid> GetSiteInfoDatabases(SPWebApplication wa, string strPathLike, Guid? siteSubscriptionId, bool? bHostHeader, SPHostHeaderSiteUriScheme? uriScheme, Guid dbIdStart, Guid siteIdStart)
		{
			return this.GetSiteInfoDatabasesCore(wa, strPathLike, siteSubscriptionId, bHostHeader, uriScheme, dbIdStart, siteIdStart, false, null, null, null);
		}

		// Token: 0x06004F3E RID: 20286 RVA: 0x00266EF0 File Offset: 0x002650F0
		public List<Guid> GetSiteInfoDatabases(SPWebApplication wa, string strPathLike, Guid? siteSubscriptionId, bool? bHostHeader, SPHostHeaderSiteUriScheme? uriScheme, Guid dbIdStart, Guid siteIdStart, bool bIncludeDeletedSites)
		{
			return this.GetSiteInfoDatabasesCore(wa, strPathLike, siteSubscriptionId, bHostHeader, uriScheme, dbIdStart, siteIdStart, bIncludeDeletedSites, null, null, null);
		}

		// Token: 0x06004F3F RID: 20287 RVA: 0x00266F24 File Offset: 0x00265124
		public List<Guid> GetSiteInfoDatabases(SPWebApplication wa, string strPathLike, Guid? siteSubscriptionId, bool? bHostHeader, SPHostHeaderSiteUriScheme? uriScheme, Guid dbIdStart, Guid siteIdStart, bool bIncludeDeletedSites, string strExcludePathLike, bool? bHostHeaderExcludePath, SPHostHeaderSiteUriScheme? uriSchemeExcludePath)
		{
			return this.GetSiteInfoDatabasesCore(wa, strPathLike, siteSubscriptionId, bHostHeader, uriScheme, dbIdStart, siteIdStart, bIncludeDeletedSites, strExcludePathLike, bHostHeaderExcludePath, uriSchemeExcludePath);
		}

		// Token: 0x06004F40 RID: 20288 RVA: 0x00266F4C File Offset: 0x0026514C
		internal List<Guid> GetSiteInfoDatabasesCore(SPWebApplication wa, string strPathLike, Guid? siteSubscriptionId, bool? bHostHeader, SPHostHeaderSiteUriScheme? uriScheme, Guid dbIdStart, Guid siteIdStart, bool bIncludeDeletedSites, string strExcludePathLike, bool? bHostHeaderExcludePath, SPHostHeaderSiteUriScheme? uriSchemeExcludePath)
		{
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
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getSiteInfoDatabases(new Guid?(wa.Id), siteSubscriptionId, bHostHeader, strPathLike, new Guid?(dbIdStart), new Guid?(siteIdStart), b, null, null, null, null))
			{
				if (bIncludeDeletedSites && this.m_ConfigurationDatabase.SupportsRetrievingDeletedSiteInfoDatabases)
				{
					SqlParameter sqlParameter = spsqlCommand.Parameters.Add("@IncludeDeletedSites", SqlDbType.Bit);
					sqlParameter.Value = true;
				}
				if (this.m_ConfigurationDatabase.SupportsExcludePathFilterInGetSiteInfoDatabases)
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
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F41 RID: 20289 RVA: 0x002671D4 File Offset: 0x002653D4
		public List<Guid> GetDiskUsedDatabases(Guid? webAppId, Guid? dbId, Guid? siteSubscriptionId)
		{
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getDiskUsedDatabases(webAppId, dbId, siteSubscriptionId))
			{
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F42 RID: 20290 RVA: 0x00267268 File Offset: 0x00265468
		public bool AddDeletedSite(SPDeletedSiteLookupInfo dsli)
		{
			bool flag = !string.IsNullOrEmpty(dsli.SubscriptionName) && !string.IsNullOrEmpty(dsli.AppSiteDomainId);
			SPStoredProceduresConfig.tvpSiteUrls2 tvpSiteUrls;
			bool flag2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_putDeletedSiteMap(new Guid?(dsli.ApplicationId), new Guid?(dsli.DatabaseId), new Guid?(dsli.SiteId), (dsli.SiteSubscriptionId != Guid.Empty) ? new Guid?(dsli.SiteSubscriptionId) : null, dsli.Path, new byte?((byte)(SPHostHeaderSiteUri.IsValidUriScheme(dsli.HostHeaderSiteUriScheme) ? SPHostHeaderSiteUri.SerializeUriScheme(dsli.HostHeaderSiteUriScheme) : 0)), dsli.RedirectUrl, new bool?(dsli.HostHeaderIsSiteName), new DateTime?(dsli.DeletionTime), flag ? dsli.SubscriptionName : null, flag ? dsli.AppSiteDomainId : null, out tvpSiteUrls))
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
					this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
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
					ULS.SendTraceTag(2461975U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "The app site domain prefix for this site or one of the app site domain ids for the site urls is in use. Site Id is {0} Subscription name is {1} AppSiteDomainId is {2}.", new object[]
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

		// Token: 0x06004F43 RID: 20291 RVA: 0x002674F4 File Offset: 0x002656F4
		public bool ChangeDatabaseHostForSites(Guid[] siteIds, SPContentDatabase srcContentDb, SPContentDatabase destContentDb)
		{
			if (srcContentDb.WebApplication.Id != destContentDb.WebApplication.Id)
			{
				throw new InvalidOperationException();
			}
			bool flag = false;
			SPStoredProceduresConfig.tvpArrayOfGuids tvpArrayOfGuids;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_moveSitesToDatabase(out tvpArrayOfGuids, new Guid?(srcContentDb.Id), new Guid?(destContentDb.Id)))
			{
				foreach (Guid guid in siteIds)
				{
					tvpArrayOfGuids.Add(guid);
				}
				this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
			return flag;
		}

		// Token: 0x06004F44 RID: 20292 RVA: 0x002675A4 File Offset: 0x002657A4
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
				this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
				int num = (int)sqlParameter.Value;
				if (num != 0)
				{
					throw new InvalidOperationException();
				}
			}
			return flag;
		}

		// Token: 0x06004F45 RID: 20293 RVA: 0x00267658 File Offset: 0x00265858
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
				this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
				int num = (int)sqlParameter.Value;
				if (num != 0)
				{
					throw new InvalidOperationException();
				}
			}
			return flag;
		}

		// Token: 0x06004F46 RID: 20294 RVA: 0x0026770C File Offset: 0x0026590C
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
				this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
				int num = (int)sqlParameter.Value;
				if (num != 0)
				{
					throw new InvalidOperationException();
				}
			}
			return flag;
		}

		// Token: 0x06004F47 RID: 20295 RVA: 0x002677C0 File Offset: 0x002659C0
		public bool IsRecycleBinEnabled()
		{
			Version version = this.m_ConfigurationDatabase.BuildVersion;
			version = this.m_ConfigurationDatabase.VersionsCache[new Guid("60B1F2BE-5130-45AB-AF1D-EDD34E626B5D")];
			Version version2 = new Version("4.1.1.0");
			return version >= version2;
		}

		// Token: 0x06004F48 RID: 20296 RVA: 0x0026780C File Offset: 0x00265A0C
		public ArrayList LookupDeletedSites(SPWebApplication application, string sitePath, int rowLimit)
		{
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
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F49 RID: 20297 RVA: 0x00267A18 File Offset: 0x00265C18
		public ArrayList LookupDeletedSitesByQuery(SPWebApplication application, Guid siteSubscriptionId, string strPathLike, DateTime deletionTimeFrom, DateTime deletionTimeTo, Guid siteId, int rowLimit)
		{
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
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F4A RID: 20298 RVA: 0x00267D48 File Offset: 0x00265F48
		public ArrayList LookupDeletedSitesBySiteId(SPWebApplication application, Guid siteId, int rowLimit)
		{
			ArrayList arrayList = new ArrayList();
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_getDeletedSitesBySiteId"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.AddWithValue("@ApplicationId", application.Id);
				sqlCommand.Parameters.AddWithValue("@SiteId", siteId);
				sqlCommand.Parameters.AddWithValue("@RowLimit", rowLimit);
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F4B RID: 20299 RVA: 0x00267F2C File Offset: 0x0026612C
		public SPDeletedSiteLookupInfo LookupDeletedSite(SPWebApplication application, Guid databaseId, Guid siteId)
		{
			SPDeletedSiteLookupInfo spdeletedSiteLookupInfo = null;
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_getDeletedSite"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.AddWithValue("@ApplicationId", application.Id);
				sqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
				sqlCommand.Parameters.AddWithValue("@SiteId", siteId);
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F4C RID: 20300 RVA: 0x002680E8 File Offset: 0x002662E8
		public void SetSourceSiteId(Guid siteId, Guid sourceSiteId)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_setSourceSiteId(new Guid?(siteId), new Guid?(sourceSiteId)))
			{
				this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "InvalidStoredProcedureReturnValue", new object[] { "proc_setSourceSiteId", spsqlCommand.ReturnValue }));
				}
			}
		}

		// Token: 0x06004F4D RID: 20301 RVA: 0x00268178 File Offset: 0x00266378
		public ArrayList LookupEvalSites(SPWebApplication application, Guid siteSubscriptionId)
		{
			ArrayList arrayList = new ArrayList();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getEvalSites(new Guid?(application.Id), new Guid?(siteSubscriptionId)))
			{
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F4E RID: 20302 RVA: 0x00268288 File Offset: 0x00266488
		SPSiteMultiUrlLookupInfo ISPSiteLookupProviderHostHeaderMultiUrl.LookupHostHeaderSiteIdAndZone(string hostHeaderAndPath, SPHostHeaderSiteUriScheme scheme)
		{
			SPSiteMultiUrlLookupInfo spsiteMultiUrlLookupInfo = new SPSiteMultiUrlLookupInfo();
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870852U), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPConfigurationDatabaseSiteLookupProvider.ISPSiteLookupProviderHostHeaderMultiUrl.LookupHostHeaderSiteIdAndZone", new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(50U),
				new SPSqlQueryCounter(),
				new SPCPUCycleCounter()
			}))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getSiteIdAndZoneOfHostHeaderSite(hostHeaderAndPath, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(scheme))))
				{
					using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F4F RID: 20303 RVA: 0x002683AC File Offset: 0x002665AC
		void ISPSiteLookupProviderHostHeaderMultiUrl.SetZoneForHostHeaderSiteUrl(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone)
		{
			if (null == hostHeaderSiteUri)
			{
				throw new ArgumentNullException("hostHeaderSiteUri");
			}
			string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, this.m_ConfigurationDatabase.Farm);
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_setZoneForUrl(new Guid?(siteId), hostHeaderLookupKey, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme)), new byte?((byte)zone)))
			{
				try
				{
					this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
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

		// Token: 0x06004F50 RID: 20304 RVA: 0x0026848C File Offset: 0x0026668C
		void ISPSiteLookupProviderHostHeaderMultiUrl.AddUrlToHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone, string appSiteDomainId, out string newAppSiteDomainId)
		{
			newAppSiteDomainId = null;
			if (null == hostHeaderSiteUri)
			{
				throw new ArgumentNullException("hostHeaderSiteUri");
			}
			string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, this.m_ConfigurationDatabase.Farm);
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
			SqlParameter sqlParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_addUrlToSite(new Guid?(siteId), hostHeaderLookupKey, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme)), new byte?((byte)zone), appSiteDomainId, out sqlParameter))
			{
				try
				{
					this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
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
						ULS.SendTraceTag(2461976U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "The app site domain prefix for this site or one of the app site domain ids for the site urls could not be created because a new app site domain id could not be found. Site Id is {0}.", new object[] { siteId.ToString() });
						SPUtility.ThrowSPExceptionWithTraceTag(2461977U, ULSCat.msoulscat_WSS_Database, "AppSiteDomainIdCreationFailed", new object[0]);
					}
					else
					{
						SPUtility.ThrowSPExceptionWithTraceTag(2461978U, ULSCat.msoulscat_WSS_Database, "SiteNameInUse", new object[] { hostHeaderSiteUri.ToString() });
					}
				}
				if (sqlParameter != null && DBNull.Value != sqlParameter.Value)
				{
					newAppSiteDomainId = (string)sqlParameter.Value;
				}
			}
		}

		// Token: 0x06004F51 RID: 20305 RVA: 0x0026866C File Offset: 0x0026686C
		void ISPSiteLookupProviderHostHeaderMultiUrl.RemoveUrlFromHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri)
		{
			if (null == hostHeaderSiteUri)
			{
				throw new ArgumentNullException("hostHeaderSiteUri");
			}
			string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, this.m_ConfigurationDatabase.Farm);
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_removeUrlFromSite(new Guid?(siteId), hostHeaderLookupKey, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme))))
			{
				this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
			}
		}

		// Token: 0x06004F52 RID: 20306 RVA: 0x00268700 File Offset: 0x00266900
		List<SPSiteUrl> ISPSiteLookupProviderHostHeaderMultiUrl.GetUrlsForHostHeaderSite(Guid siteId)
		{
			List<SPSiteUrl> list2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getUrlsForSite(new Guid?(siteId)))
			{
				List<SPSiteUrl> list = new List<SPSiteUrl>();
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F53 RID: 20307 RVA: 0x002687F4 File Offset: 0x002669F4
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
			string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, this.m_ConfigurationDatabase.Farm);
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_addUrlToDeletedSite(new Guid?(siteId), hostHeaderLookupKey, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme)), new byte?((byte)zone), appSiteDomainId, new Guid?(databaseId)))
			{
				try
				{
					this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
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

		// Token: 0x06004F54 RID: 20308 RVA: 0x002688F4 File Offset: 0x00266AF4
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
			string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, this.m_ConfigurationDatabase.Farm);
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_SetUrlZoneForDeletedSite(new Guid?(siteId), hostHeaderLookupKey, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(sphostHeaderSiteUriScheme)), new byte?((byte)zone), new Guid?(databaseId)))
			{
				try
				{
					this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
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

		// Token: 0x06004F55 RID: 20309 RVA: 0x002689F4 File Offset: 0x00266BF4
		List<SPSiteLookupInfo> ISPSiteLookupProviderHostHeaderMultiUrl.LookupManagedPathSitesByRootHostHeader(string rootHostHeader, SPHostHeaderSiteUriScheme uriScheme)
		{
			List<SPSiteLookupInfo> list = new List<SPSiteLookupInfo>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getManagedPathSite(rootHostHeader, new byte?((byte)SPHostHeaderSiteUri.SerializeUriScheme(uriScheme))))
			{
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F56 RID: 20310 RVA: 0x00268B70 File Offset: 0x00266D70
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionsInContentDB(Guid databaseId, bool onlySubsWithFunSites)
		{
			ULS.SendTraceTag(6678049U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all site subscriptions in content database {1}.", new object[] { this.m_ConfigurationDatabase, databaseId });
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getSiteSubscriptionsInContentDB(new Guid?(databaseId), new bool?(onlySubsWithFunSites)))
			{
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F57 RID: 20311 RVA: 0x00268C6C File Offset: 0x00266E6C
		private Dictionary<Guid, List<Guid>> GetSiteSubscriptionsWithFundamentalDatabases()
		{
			ULS.SendTraceTag(6678050U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all site subscriptions with fundamental databases.", new object[] { this.m_ConfigurationDatabase });
			Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresSiteMap.proc_getSiteSubscriptionsWithFundamentalDbs())
			{
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F58 RID: 20312 RVA: 0x00268D78 File Offset: 0x00266F78
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionsInWebApplication(Guid applicationId)
		{
			ULS.SendTraceTag(6678051U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all site subscriptions in web application {1}.", new object[] { this.m_ConfigurationDatabase, applicationId });
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable))
			{
				ULS.SendTraceTag(6678080U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Site subscription in web app enumeration stack: {0}", new object[] { SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable) });
			}
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getSiteSubscriptionsInWebApplication(new Guid?(applicationId)))
			{
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F59 RID: 20313 RVA: 0x00268EAC File Offset: 0x002670AC
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionsInFarm()
		{
			ULS.SendTraceTag(6678081U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all site subscriptions in entire farm.", new object[] { this.m_ConfigurationDatabase });
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable))
			{
				ULS.SendTraceTag(6678082U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Site subscription in farm enumeration stack: {0}", new object[] { SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable) });
			}
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getSubscriptionIds())
			{
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F5A RID: 20314 RVA: 0x00268FD0 File Offset: 0x002671D0
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteIdsBySiteSubscription(Guid subscriptionId)
		{
			ULS.SendTraceTag(6678083U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all sites in site subscription {1}.", new object[] { this.m_ConfigurationDatabase, subscriptionId });
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getSiteIds(new Guid?(subscriptionId)))
			{
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F5B RID: 20315 RVA: 0x002690C4 File Offset: 0x002672C4
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetContentDatabaseIdsBySiteSubscription(Guid subscriptionId)
		{
			ULS.SendTraceTag(6678084U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all content databases in site subscription {1} with SubscriptionName is not null.", new object[] { this.m_ConfigurationDatabase, subscriptionId });
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getContentDatabaseIdsWithSubscriptionName(new Guid?(subscriptionId)))
			{
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F5C RID: 20316 RVA: 0x002691B8 File Offset: 0x002673B8
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetContentDatabaseIds(Guid subscriptionId)
		{
			ULS.SendTraceTag(17847552U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all content databases in site subscription {1}.", new object[] { this.m_ConfigurationDatabase, subscriptionId });
			List<Guid> list = new List<Guid>();
			if (SPConfigurationDatabase.Local.SupportsGetContentDatabaseIds)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getContentDatabaseIds(new Guid?(subscriptionId)))
				{
					using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "{0} database is not upgraded with store procedure proc_getContentDatabaseIds.", new object[] { this.m_ConfigurationDatabase }));
		}

		// Token: 0x06004F5D RID: 20317 RVA: 0x002692E4 File Offset: 0x002674E4
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionSiteIdsInContentDatabase(Guid databaseId, Guid subscriptionId)
		{
			ULS.SendTraceTag(6678085U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all sites in site subscription {1} in content database {2}.", new object[] { this.m_ConfigurationDatabase, subscriptionId, databaseId });
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getSiteSubscriptionSiteIdsInContentDatabase(new Guid?(databaseId), new Guid?(subscriptionId)))
			{
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F5E RID: 20318 RVA: 0x002693E8 File Offset: 0x002675E8
		List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionSiteIdsInWebApplication(Guid applicationId, Guid subscriptionId)
		{
			ULS.SendTraceTag(6678086U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all sites in site subscription {1} in web application {2}.", new object[] { this.m_ConfigurationDatabase, subscriptionId, applicationId });
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getSiteSubscriptionSiteIdsInWebApplication(new Guid?(applicationId), new Guid?(subscriptionId)))
			{
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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

		// Token: 0x06004F5F RID: 20319 RVA: 0x002694EC File Offset: 0x002676EC
		void ISPSiteLookupProviderSiteSubscription.SetSubscriptionName(Guid subscriptionId, string subscriptionName)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_setSubscriptionName(new Guid?(subscriptionId), subscriptionName))
			{
				this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_setSubscriptionName", spsqlCommand.ReturnValue }));
				}
			}
		}

		// Token: 0x06004F60 RID: 20320 RVA: 0x00269574 File Offset: 0x00267774
		bool ISPSiteLookupProviderSiteSubscription.SupportsSingletonSubscriptionLookups()
		{
			return this.m_ConfigurationDatabase.SupportsSingletonSubscriptionLookups;
		}

		// Token: 0x06004F61 RID: 20321 RVA: 0x00269584 File Offset: 0x00267784
		bool ISPSiteLookupProviderSiteSubscription.DoesSubscriptionExist(Guid subscriptionId, Guid farmId, Guid? webApplicationId, Guid? databaseId)
		{
			if (databaseId != null)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_checkSubscriptionIdExistsInContentDB(new Guid?(subscriptionId), new Guid?(databaseId.Value)))
				{
					this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
					return spsqlCommand.ReturnValue == 1;
				}
			}
			if (webApplicationId != null)
			{
				using (SPSqlCommand spsqlCommand2 = SPStoredProceduresConfig.proc_checkSubscriptionIdExistsInWebApplication(new Guid?(subscriptionId), new Guid?(webApplicationId.Value)))
				{
					this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand2);
					return spsqlCommand2.ReturnValue == 1;
				}
			}
			bool flag;
			using (SPSqlCommand spsqlCommand3 = SPStoredProceduresConfig.proc_checkSubscriptionIdExistsInFarm(new Guid?(subscriptionId)))
			{
				this.m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand3);
				flag = spsqlCommand3.ReturnValue == 1;
			}
			return flag;
		}

		// Token: 0x06004F62 RID: 20322 RVA: 0x00269694 File Offset: 0x00267894
		long ISPSiteLookupProviderSiteSubscription.GetSiteCountBySiteSubscriptionAndPathPrefix(Guid subscriptionId, string pathPrefix)
		{
			ULS.SendTraceTag(22095521U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting site count by site subscription [{0}] and pathPrefix [{1}] from database [{2}].", new object[] { subscriptionId, pathPrefix, this.m_ConfigurationDatabase });
			long num = 0L;
			if (SPConfigurationDatabase.Local.SupportsGetSiteCountBySubscriptionIdAndPathPrefix)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getSiteCountBySubscriptionIdAndPathPrefix(new Guid?(subscriptionId), pathPrefix))
				{
					using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "{0} database is not upgraded with store procedure proc_getSiteCountBySubscriptionIdAndPathPrefix.", new object[] { this.m_ConfigurationDatabase }));
		}

		// Token: 0x06004F63 RID: 20323 RVA: 0x002697BC File Offset: 0x002679BC
		List<SPSiteUrl> ISPSiteLookupProviderAppSiteDomain.SetAppSiteDomainPrefix(Guid siteId, string subscriptionName, bool overwrite, string appSiteDomainIdToUse, out string newAppSiteDomainId)
		{
			List<SPSiteUrl> list = null;
			newAppSiteDomainId = null;
			SqlParameter sqlParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_SetAppSiteDomainPrefix(new Guid?(siteId), subscriptionName, new bool?(overwrite), appSiteDomainIdToUse, out sqlParameter))
			{
				using (SqlDataReader sqlDataReader = this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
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
						SPUtility.ThrowSPExceptionWithTraceTag(4071632U, ULSCat.msoulscat_WSS_AppDeployment, "SPSiteWithIdCouldNotBeFound", new object[] { siteId.ToString() });
						goto IL_017F;
					default:
						if (returnValue == 85)
						{
							SPUtility.ThrowSPExceptionWithTraceTag(4071631U, ULSCat.msoulscat_WSS_AppDeployment, "AppSiteDomainPrefixAlreadyAssigned", new object[0]);
							goto IL_017F;
						}
						if (returnValue == 1357)
						{
							SPUtility.ThrowSPExceptionWithTraceTag(4071630U, ULSCat.msoulscat_WSS_AppDeployment, "AppSiteDomainIdCreationFailed", new object[0]);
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
						SPUtility.ThrowArgumentExceptionWithTraceTag(4071633U, ULSCat.msoulscat_WSS_AppDeployment, "newAppSiteDomainId", typeof(ArgumentNullException));
					}
				}
			}
			return list;
		}

		// Token: 0x06004F64 RID: 20324 RVA: 0x002699E4 File Offset: 0x00267BE4
		string ISPSiteLookupProviderAppSiteDomain.CreateNewAppSiteDomainIds(int count, string subscriptionName)
		{
			string text = null;
			SqlParameter sqlParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_createNewAppSiteDomainIds(new int?(count), subscriptionName, out sqlParameter))
			{
				using (this.m_ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						if (returnValue != 1357)
						{
							throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_createNewAppSiteDomainIds", spsqlCommand.ReturnValue }));
						}
						SPUtility.ThrowSPExceptionWithTraceTag(4071634U, ULSCat.msoulscat_WSS_AppDeployment, "AppSiteDomainIdCreationFailed", new object[0]);
					}
					if (sqlParameter != null && DBNull.Value != sqlParameter.Value)
					{
						text = (string)sqlParameter.Value;
					}
					if (string.IsNullOrEmpty(text))
					{
						SPUtility.ThrowArgumentExceptionWithTraceTag(4071635U, ULSCat.msoulscat_WSS_AppDeployment, "appSiteDomainIdsFlat", typeof(ArgumentNullException));
					}
				}
			}
			return text;
		}

		// Token: 0x06004F65 RID: 20325 RVA: 0x00269AF8 File Offset: 0x00267CF8
		Dictionary<Guid, int> ISPSiteLookupProviderExtensionMap.GetAllExtensionMap(int mapValueMask)
		{
			return SPSiteMapDatabaseSiteLookupProvider.GetAllExtensionMap(this.m_ConfigurationDatabase.SqlSession, mapValueMask);
		}

		// Token: 0x06004F66 RID: 20326 RVA: 0x00269B0B File Offset: 0x00267D0B
		Dictionary<Guid, int> ISPSiteLookupProviderExtensionMap.GetExtensionMap(Guid siteSubscriptionId)
		{
			return SPSiteMapDatabaseSiteLookupProvider.GetExtensionMap(this.m_ConfigurationDatabase.SqlSession, siteSubscriptionId);
		}

		// Token: 0x06004F67 RID: 20327 RVA: 0x00269B1E File Offset: 0x00267D1E
		void ISPSiteLookupProviderExtensionMap.SetExtensionMap(Guid siteSubscriptionId, Guid databaseId, int mapValue)
		{
			SPSiteMapDatabaseSiteLookupProvider.SetExtensionMap(this.m_ConfigurationDatabase.SqlSession, siteSubscriptionId, databaseId, mapValue, this.m_ConfigurationDatabase.StoredProceduresSchemaVersion);
		}

		// Token: 0x06004F68 RID: 20328 RVA: 0x00269B3E File Offset: 0x00267D3E
		void ISPSiteLookupProviderExtensionMap.ResetExtensionMap(Guid siteSubscriptionId, Guid databaseId, int mapValue)
		{
			SPSiteMapDatabaseSiteLookupProvider.ResetExtensionMap(this.m_ConfigurationDatabase.SqlSession, siteSubscriptionId, databaseId, mapValue, this.m_ConfigurationDatabase.StoredProceduresSchemaVersion);
		}

		// Token: 0x06004F69 RID: 20329 RVA: 0x00269B5E File Offset: 0x00267D5E
		void ISPSiteLookupProviderExtensionMap.RestoreExtensionMap(Dictionary<Guid, int> dict, Guid databaseId, int extensionMapValue, int countRootSiteCollection)
		{
			SPSiteMapDatabaseSiteLookupProvider.RestoreExtensionMap(this.m_ConfigurationDatabase.SqlSession, dict, databaseId, extensionMapValue, countRootSiteCollection);
		}

		// Token: 0x06004F6A RID: 20330 RVA: 0x00269B75 File Offset: 0x00267D75
		Guid ISPSiteLookupProviderExtensionMap.GetDefaultExtensionDataHost(Guid siteSubscriptionId)
		{
			return SPSiteMapDatabaseSiteLookupProvider.GetDefaultExtensionDataHost(this.m_ConfigurationDatabase.SqlSession, siteSubscriptionId);
		}

		// Token: 0x0400302B RID: 12331
		private SPConfigurationDatabase m_ConfigurationDatabase;
	}
}
