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

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPConfigurationDatabaseSiteLookupProvider : SPSiteLookupProvider, ISPSiteLookupProviderRecycleBin, ISPSiteLookupProviderEvalSites, ISPSiteLookupProviderHostHeaderMultiUrl, ISPSiteLookupProvider15, ISPSiteLookupProvider16, ISPSiteLookupProvider17, ISPSiteLookupProviderSiteSubscription, ISPSiteLookupProviderAppSiteDomain, ISPSiteLookupProviderExtensionMap
{
	private SPConfigurationDatabase m_ConfigurationDatabase;

	internal SPConfigurationDatabaseSiteLookupProvider(SPConfigurationDatabase configurationDatabase)
	{
		m_ConfigurationDatabase = configurationDatabase;
	}

	public override SPSiteLookupInfo LookupSite(SPWebApplication application, string sitePath)
	{
		SPSiteLookupInfo sPSiteLookupInfo = null;
		if (sitePath.Length > SPConstants.MaximumSiteLength)
		{
			return null;
		}
		ULS.SendTraceTag(6678043u, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for path '{1}' for web app {2}", m_ConfigurationDatabase, sitePath, application);
		using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870848u), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPConfigurationDatabaseSiteLookupProvider.LookupSite(application, sitePath)", new SPExecutionTimeCounter(50u), new SPSqlQueryCounter(), new SPCPUCycleCounter()))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getSiteMap(application.Id, sitePath);
			using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
			{
				if (sqlDataReader.Read())
				{
					sPSiteLookupInfo = new SPSiteLookupInfo();
					sPSiteLookupInfo.ApplicationId = application.Id;
					sPSiteLookupInfo.Path = sitePath;
					sPSiteLookupInfo.HostHeaderIsSiteName = false;
					sPSiteLookupInfo.SiteId = sqlDataReader.GetGuid(0);
					sPSiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(1) ? Guid.Empty : sqlDataReader.GetGuid(1));
					sPSiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(2);
					sPSiteLookupInfo.RedirectUrl = (sqlDataReader.IsDBNull(3) ? null : sqlDataReader.GetString(3));
					if (!sqlDataReader.IsDBNull(5) && !sqlDataReader.IsDBNull(6))
					{
						((ISPSiteLookupInfo)sPSiteLookupInfo).SubscriptionName = sqlDataReader.GetString(5);
						((ISPSiteLookupInfo)sPSiteLookupInfo).AppSiteDomainId = sqlDataReader.GetString(6);
						((ISPSiteLookupInfo)sPSiteLookupInfo).AppSiteDomainPrefix = SPUtility.BuildAppSiteDomainPrefix(((ISPSiteLookupInfo)sPSiteLookupInfo).SubscriptionName, ((ISPSiteLookupInfo)sPSiteLookupInfo).AppSiteDomainId);
					}
				}
			}
			if (sPSqlCommand.ReturnValue != 0)
			{
				throw new InvalidOperationException();
			}
			return sPSiteLookupInfo;
		}
	}

	public override SPSiteLookupInfo LookupSite(Guid siteId)
	{
		SPSiteLookupInfo sPSiteLookupInfo = null;
		ULS.SendTraceTag(6678044u, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for site ID '{1}'.", m_ConfigurationDatabase, siteId);
		using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870849u), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPConfigurationDatabaseSiteLookupProvider.LookupSite(siteId)", new SPExecutionTimeCounter(50u), new SPSqlQueryCounter(), new SPCPUCycleCounter()))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getSiteMapById(siteId);
			using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
			{
				if (sqlDataReader.Read())
				{
					sPSiteLookupInfo = new SPSiteLookupInfo();
					sPSiteLookupInfo.ApplicationId = sqlDataReader.GetGuid(0);
					sPSiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(1);
					sPSiteLookupInfo.SiteId = sqlDataReader.GetGuid(2);
					sPSiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(3) ? Guid.Empty : sqlDataReader.GetGuid(3));
					sPSiteLookupInfo.Path = sqlDataReader.GetString(4);
					sPSiteLookupInfo.RedirectUrl = (sqlDataReader.IsDBNull(5) ? null : sqlDataReader.GetString(5));
					sPSiteLookupInfo.HostHeaderIsSiteName = sqlDataReader.GetBoolean(7);
					if (sPSiteLookupInfo.HostHeaderIsSiteName)
					{
						((ISPSiteLookupInfo)sPSiteLookupInfo).HostHeaderSiteUriScheme = SPHostHeaderSiteUri.DeserializeUriScheme(sqlDataReader.GetByte(6));
					}
					if (!sqlDataReader.IsDBNull(8) && !sqlDataReader.IsDBNull(9))
					{
						((ISPSiteLookupInfo)sPSiteLookupInfo).SubscriptionName = sqlDataReader.GetString(8);
						((ISPSiteLookupInfo)sPSiteLookupInfo).AppSiteDomainId = sqlDataReader.GetString(9);
						((ISPSiteLookupInfo)sPSiteLookupInfo).AppSiteDomainPrefix = SPUtility.BuildAppSiteDomainPrefix(((ISPSiteLookupInfo)sPSiteLookupInfo).SubscriptionName, ((ISPSiteLookupInfo)sPSiteLookupInfo).AppSiteDomainId);
					}
				}
			}
			if (sPSqlCommand.ReturnValue != 0)
			{
				throw new InvalidOperationException();
			}
			return sPSiteLookupInfo;
		}
	}

	public override SPSiteMultiUrlLookupInfo LookupHostHeaderSiteInfo(string hostHeaderSiteName)
	{
		SPSiteMultiUrlLookupInfo sPSiteMultiUrlLookupInfo = new SPSiteMultiUrlLookupInfo();
		ULS.SendTraceTag(6678045u, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for host header site name '{1}'", m_ConfigurationDatabase, hostHeaderSiteName);
		using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870850u), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPConfigurationDatabaseSiteLookupProvider.LookupHostHeaderSiteInfo", new SPExecutionTimeCounter(50u), new SPSqlQueryCounter(), new SPCPUCycleCounter()))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getSiteInfoOfHostHeaderSite(hostHeaderSiteName);
			using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
			{
				if (sqlDataReader.Read())
				{
					sPSiteMultiUrlLookupInfo.SiteId = sqlDataReader.GetGuid(0);
					if (!sqlDataReader.IsDBNull(1))
					{
						sPSiteMultiUrlLookupInfo.AppSiteDomainId = sqlDataReader.GetString(1);
					}
					sPSiteMultiUrlLookupInfo.SiteUrl = null;
				}
			}
			if (sPSqlCommand.ReturnValue != 0)
			{
				throw new InvalidOperationException();
			}
			return sPSiteMultiUrlLookupInfo;
		}
	}

	internal override SPSiteMultiUrlLookupInfo LookupAppSiteDomainPrefixSiteIdAndZone(string appSiteDomainPrefix, SPHostHeaderSiteUriScheme scheme)
	{
		SPSiteMultiUrlLookupInfo sPSiteMultiUrlLookupInfo = new SPSiteMultiUrlLookupInfo();
		string subscriptionName = null;
		string appSiteDomainId = null;
		bool flag = false;
		if (!SPUtility.SplitAppSiteDomainPrefix(appSiteDomainPrefix, ref subscriptionName, ref appSiteDomainId))
		{
			ULS.SendTraceTag(1628124u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Splitting the AppSiteDomainPrefix using {0} failed.", appSiteDomainPrefix);
			SPUtility.ThrowSPExceptionWithTraceTag(1628125u, ULSCat.msoulscat_WSS_Topology, "InvalidArgumentText", "AppSiteDomainPrefix");
		}
		ULS.SendTraceTag(6678046u, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for app domain prefix '{1}' and scheme {2}", m_ConfigurationDatabase, appSiteDomainPrefix, scheme);
		using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870851u), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPConfigurationDatabaseSiteLookupProvider.LookupAppSiteDomainPrefixSiteIdAndZone", new SPExecutionTimeCounter(50u), new SPSqlQueryCounter(), new SPCPUCycleCounter()))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_GetSiteInfoFromAppSiteDomainPrefix(subscriptionName, appSiteDomainId, (byte)SPHostHeaderSiteUri.SerializeUriScheme(scheme));
			using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
			{
				if (sqlDataReader.Read())
				{
					sPSiteMultiUrlLookupInfo.SiteId = sqlDataReader.GetGuid(0);
					sPSiteMultiUrlLookupInfo.Zone = SPSiteUrl.GetZoneFromByte(sqlDataReader.GetByte(1));
					sPSiteMultiUrlLookupInfo.AppSiteDomainId = appSiteDomainId;
					sPSiteMultiUrlLookupInfo.SiteUrl = sqlDataReader.GetString(2);
				}
			}
			if (sPSqlCommand.ReturnValue != 0)
			{
				throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_GetSiteInfoFromAppSiteDomainPrefix", sPSqlCommand.ReturnValue));
			}
			return sPSiteMultiUrlLookupInfo;
		}
	}

	public override int AddSite(SPSiteLookupInfo info)
	{
		return AddSite(info, resyncMode: false);
	}

	public int AddSite(SPSiteLookupInfo info, bool resyncMode)
	{
		SPStoredProceduresConfig.tvpSiteUrls2 SiteUrls;
		SqlParameter CurrentDatabaseSiteCount;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_putSiteMap(info.ApplicationId, info.DatabaseId, info.SiteId, (info.SiteSubscriptionId != Guid.Empty) ? new Guid?(info.SiteSubscriptionId) : ((Guid?)null), info.Path, (byte)SPHostHeaderSiteUri.SerializeUriScheme(((ISPSiteLookupInfo)info).HostHeaderSiteUriScheme), info.RedirectUrl, info.HostHeaderIsSiteName, resyncMode, ((ISPSiteLookupInfo)info).SubscriptionName, ((ISPSiteLookupInfo)info).AppSiteDomainId, out SiteUrls, out CurrentDatabaseSiteCount);
		if (((ISPSiteLookupInfo)info).SiteUrls != null)
		{
			foreach (SPSiteUrl siteUrl in ((ISPSiteLookupInfo)info).SiteUrls)
			{
				Uri url = siteUrl.Url;
				string pathAndQuery = url.PathAndQuery;
				if (pathAndQuery.Equals("/"))
				{
					SiteUrls.Add(url.Authority, url.Scheme, (byte)siteUrl.Zone, siteUrl.AppSiteDomainId);
					continue;
				}
				pathAndQuery = HttpUtility.UrlDecode(pathAndQuery);
				SiteUrls.Add(url.Authority + pathAndQuery, url.Scheme, (byte)siteUrl.Zone, siteUrl.AppSiteDomainId);
			}
		}
		try
		{
			using SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			if (sqlDataReader.Read())
			{
				sqlDataReader.GetGuid(0);
			}
		}
		catch (SqlException ex)
		{
			if (ex.Number == 2601)
			{
				throw new ArgumentException(SPResource.GetString("SiteNameInUse", info.Path), ex);
			}
		}
		switch (sPSqlCommand.ReturnValue)
		{
		case 0:
			return (int)CurrentDatabaseSiteCount.Value;
		case 1356:
			ULS.SendTraceTag(2461974u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "The app site domain prefix for this site or one of the app site domain ids for the site urls is in use. Site Id is {0} Subscription name is {1} AppSiteDomainId is {2}.", info.SiteId.ToString(), ((ISPSiteLookupInfo)info).SubscriptionName, ((ISPSiteLookupInfo)info).AppSiteDomainId);
			throw new SPDatabaseException(SPResource.GetString("AppSiteDomainPrefixAlreadyExists", ((ISPSiteLookupInfo)info).AppSiteDomainId, info.Path), 1356);
		default:
			throw new InvalidOperationException();
		}
	}

	public override bool RemoveSite(Guid siteId)
	{
		bool result = false;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_dropSiteMap(siteId);
		m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException();
		}
		return result;
	}

	public override void RenameHostHeaderSite(Guid siteId, Uri newHostHeaderSiteUri)
	{
		if (null == newHostHeaderSiteUri)
		{
			throw new ArgumentNullException("newHostHeaderSiteUri");
		}
		RenameSite(siteId, newHostHeaderSiteUri, isHostHeaderSite: true);
	}

	public override void RenamePathBasedSite(Guid siteId, Uri newUri)
	{
		if (null == newUri)
		{
			throw new ArgumentNullException("newUri");
		}
		RenameSite(siteId, newUri, isHostHeaderSite: false);
	}

	private void RenameSite(Guid siteId, Uri newUri, bool isHostHeaderSite)
	{
		string path = ((!isHostHeaderSite) ? newUri.AbsolutePath : SPSite.GetHostHeaderLookupKey(newUri, m_ConfigurationDatabase.Farm));
		SPHostHeaderSiteUriScheme uriScheme = SPHostHeaderSiteUri.SchemeFromUri(newUri);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_renameSiteMap(siteId, path, (byte)SPHostHeaderSiteUri.SerializeUriScheme(uriScheme));
		try
		{
			m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 2601 || ex.Number == 2627)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "SiteNameInUse", newUri.ToString()), ex);
			}
			throw;
		}
		int returnValue = sPSqlCommand.ReturnValue;
		_ = 0;
	}

	public override bool SiteExists(Guid id)
	{
		ULS.SendTraceTag(6678047u, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for existence of site ID '{1}'", m_ConfigurationDatabase, id);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_SiteExists(id);
		m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		int returnValue = sPSqlCommand.ReturnValue;
		if (returnValue == 1)
		{
			return true;
		}
		return false;
	}

	public override void SetSiteSubscription(Guid siteId, Guid siteSubscriptionId)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_setSubscription(siteId, siteSubscriptionId);
		m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_setSubscription", sPSqlCommand.ReturnValue));
		}
	}

	public override IList<string> GetSiteNames(SPWebApplication application)
	{
		return GetSiteNames(application, SPSiteCollection.Scope.WebApplication, SPSiteCollection.CollectionType.NonRedirected);
	}

	public override IList<string> GetSiteNames(SPContentDatabase database)
	{
		return GetSiteNames(database, SPSiteCollection.Scope.ContentDatabase, SPSiteCollection.CollectionType.NonRedirected);
	}

	internal IList<string> GetSiteNames(SPPersistedObject obj, SPSiteCollection.Scope scope, SPSiteCollection.CollectionType type)
	{
		SPWebApplication sPWebApplication = obj as SPWebApplication;
		if (sPWebApplication == null)
		{
			sPWebApplication = (obj as SPContentDatabase).WebApplication;
		}
		ULS.SendTraceTag(6678048u, ULSCat.msoulscat_WSS_SiteMap, ULSTraceLevel.Medium, "Checking database {0} for all site collections of type {1} within {2} {3}.", m_ConfigurationDatabase, type, scope, obj);
		List<string> list = new List<string>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getSiteNames(obj.Id, (int)scope, (int)type);
		using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			while (sqlDataReader.Read())
			{
				string text = sqlDataReader.GetString(0);
				bool boolean = sqlDataReader.GetBoolean(1);
				string schemeString = SPHostHeaderSiteUri.GetSchemeString((SPHostHeaderSiteUriScheme)sqlDataReader.GetByte(2));
				string item = ((!boolean) ? text.Substring(text.IndexOf('/') + 1) : (schemeString + "://" + text));
				list.Add(item);
			}
		}
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException();
		}
		return list;
	}

	public List<Guid> GetSiteInfoDatabases(SPWebApplication wa, string strPathLike, Guid? siteSubscriptionId, bool? bHostHeader, SPHostHeaderSiteUriScheme? uriScheme, Guid dbIdStart, Guid siteIdStart)
	{
		return GetSiteInfoDatabasesCore(wa, strPathLike, siteSubscriptionId, bHostHeader, uriScheme, dbIdStart, siteIdStart, bIncludeDeletedSites: false, null, null, null);
	}

	public List<Guid> GetSiteInfoDatabases(SPWebApplication wa, string strPathLike, Guid? siteSubscriptionId, bool? bHostHeader, SPHostHeaderSiteUriScheme? uriScheme, Guid dbIdStart, Guid siteIdStart, bool bIncludeDeletedSites)
	{
		return GetSiteInfoDatabasesCore(wa, strPathLike, siteSubscriptionId, bHostHeader, uriScheme, dbIdStart, siteIdStart, bIncludeDeletedSites, null, null, null);
	}

	public List<Guid> GetSiteInfoDatabases(SPWebApplication wa, string strPathLike, Guid? siteSubscriptionId, bool? bHostHeader, SPHostHeaderSiteUriScheme? uriScheme, Guid dbIdStart, Guid siteIdStart, bool bIncludeDeletedSites, string strExcludePathLike, bool? bHostHeaderExcludePath, SPHostHeaderSiteUriScheme? uriSchemeExcludePath)
	{
		return GetSiteInfoDatabasesCore(wa, strPathLike, siteSubscriptionId, bHostHeader, uriScheme, dbIdStart, siteIdStart, bIncludeDeletedSites, strExcludePathLike, bHostHeaderExcludePath, uriSchemeExcludePath);
	}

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
		byte? hostHeaderSiteUrlScheme = null;
		byte? b = null;
		if (uriScheme.HasValue)
		{
			hostHeaderSiteUrlScheme = (byte)SPHostHeaderSiteUri.SerializeUriScheme(uriScheme.Value);
		}
		if (uriSchemeExcludePath.HasValue)
		{
			b = (byte)SPHostHeaderSiteUri.SerializeUriScheme(uriSchemeExcludePath.Value);
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getSiteInfoDatabases(wa.Id, siteSubscriptionId, bHostHeader, strPathLike, dbIdStart, siteIdStart, hostHeaderSiteUrlScheme, null, null, null, null);
		if (bIncludeDeletedSites && m_ConfigurationDatabase.SupportsRetrievingDeletedSiteInfoDatabases)
		{
			SqlParameter sqlParameter = sPSqlCommand.Parameters.Add("@IncludeDeletedSites", SqlDbType.Bit);
			sqlParameter.Value = true;
		}
		if (m_ConfigurationDatabase.SupportsExcludePathFilterInGetSiteInfoDatabases)
		{
			if (bHostHeaderExcludePath.HasValue)
			{
				SqlParameter sqlParameter2 = sPSqlCommand.Parameters.Add("@HostHeaderIsSiteNameExcludePath", SqlDbType.Bit);
				sqlParameter2.Value = bHostHeaderExcludePath.Value;
			}
			if (strExcludePathLike != null)
			{
				SqlParameter sqlParameter3 = sPSqlCommand.Parameters.Add("@ExcludePathLike", SqlDbType.NVarChar);
				sqlParameter3.Value = strExcludePathLike;
			}
			if (b.HasValue)
			{
				SqlParameter sqlParameter4 = sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlSchemeExcludePath", SqlDbType.TinyInt);
				sqlParameter4.Value = b.Value;
			}
		}
		using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			while (sqlDataReader.Read())
			{
				list.Add(sqlDataReader.GetGuid(0));
			}
		}
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException();
		}
		return list;
	}

	public List<Guid> GetDiskUsedDatabases(Guid? webAppId, Guid? dbId, Guid? siteSubscriptionId)
	{
		List<Guid> list = new List<Guid>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getDiskUsedDatabases(webAppId, dbId, siteSubscriptionId);
		using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			while (sqlDataReader.Read())
			{
				list.Add(sqlDataReader.GetGuid(0));
			}
		}
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException();
		}
		return list;
	}

	public bool AddDeletedSite(SPDeletedSiteLookupInfo dsli)
	{
		bool flag = !string.IsNullOrEmpty(dsli.SubscriptionName) && !string.IsNullOrEmpty(dsli.AppSiteDomainId);
		SPStoredProceduresConfig.tvpSiteUrls2 SiteUrls;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_putDeletedSiteMap(dsli.ApplicationId, dsli.DatabaseId, dsli.SiteId, (dsli.SiteSubscriptionId != Guid.Empty) ? new Guid?(dsli.SiteSubscriptionId) : ((Guid?)null), dsli.Path, (byte)(SPHostHeaderSiteUri.IsValidUriScheme(dsli.HostHeaderSiteUriScheme) ? ((uint)SPHostHeaderSiteUri.SerializeUriScheme(dsli.HostHeaderSiteUriScheme)) : 0u), dsli.RedirectUrl, dsli.HostHeaderIsSiteName, dsli.DeletionTime, flag ? dsli.SubscriptionName : null, flag ? dsli.AppSiteDomainId : null, out SiteUrls);
		if (dsli.SiteUrls != null)
		{
			foreach (SPSiteUrl siteUrl in dsli.SiteUrls)
			{
				Uri url = siteUrl.Url;
				SiteUrls.Add(url.Authority, url.Scheme, (byte)siteUrl.Zone, siteUrl.AppSiteDomainId);
			}
		}
		try
		{
			m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 2601)
			{
				throw new ArgumentException(SPResource.GetString("SiteNameInUse", dsli.Path), ex);
			}
		}
		switch (sPSqlCommand.ReturnValue)
		{
		case 0:
			return true;
		case 1356:
			ULS.SendTraceTag(2461975u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "The app site domain prefix for this site or one of the app site domain ids for the site urls is in use. Site Id is {0} Subscription name is {1} AppSiteDomainId is {2}.", dsli.SiteId.ToString(), dsli.SubscriptionName, dsli.AppSiteDomainId);
			throw new SPDatabaseException(SPResource.GetString("AppSiteDomainPrefixAlreadyExists", dsli.AppSiteDomainId, dsli.Path), 1356);
		default:
			throw new InvalidOperationException();
		}
	}

	public bool ChangeDatabaseHostForSites(Guid[] siteIds, SPContentDatabase srcContentDb, SPContentDatabase destContentDb)
	{
		if (srcContentDb.WebApplication.Id != destContentDb.WebApplication.Id)
		{
			throw new InvalidOperationException();
		}
		bool result = false;
		SPStoredProceduresConfig.tvpArrayOfGuids SiteIds;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_moveSitesToDatabase(out SiteIds, srcContentDb.Id, destContentDb.Id);
		foreach (Guid guidValue in siteIds)
		{
			SiteIds.Add(guidValue);
		}
		m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		return result;
	}

	public bool RemoveSite(Guid siteId, Guid databaseId)
	{
		bool result = false;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_dropSiteMap2");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = siteId;
		sqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
		m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
		if ((int)sqlParameter.Value != 0)
		{
			throw new InvalidOperationException();
		}
		return result;
	}

	public bool RecycleSite(Guid siteId, Guid databaseId)
	{
		bool result = false;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_hideSiteMap");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = siteId;
		sqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
		m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
		if ((int)sqlParameter.Value != 0)
		{
			throw new InvalidOperationException();
		}
		return result;
	}

	public bool RestoreSite(Guid siteId, Guid databaseId)
	{
		bool result = false;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_unhideSiteMap");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = siteId;
		sqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
		m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
		if ((int)sqlParameter.Value != 0)
		{
			throw new InvalidOperationException();
		}
		return result;
	}

	public bool IsRecycleBinEnabled()
	{
		Version buildVersion = m_ConfigurationDatabase.BuildVersion;
		buildVersion = m_ConfigurationDatabase.VersionsCache[new Guid("60B1F2BE-5130-45AB-AF1D-EDD34E626B5D")];
		Version version = new Version("4.1.1.0");
		if (buildVersion >= version)
		{
			return true;
		}
		return false;
	}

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
			using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
			{
				while (sqlDataReader.Read())
				{
					SPDeletedSiteLookupInfo sPDeletedSiteLookupInfo = new SPDeletedSiteLookupInfo();
					sPDeletedSiteLookupInfo.ApplicationId = application.Id;
					sPDeletedSiteLookupInfo.Path = sitePath;
					sPDeletedSiteLookupInfo.SiteId = sqlDataReader.GetGuid(0);
					sPDeletedSiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(1) ? Guid.Empty : sqlDataReader.GetGuid(1));
					sPDeletedSiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(2);
					sPDeletedSiteLookupInfo.DeletionTime = sqlDataReader.GetDateTime(3);
					sPDeletedSiteLookupInfo.HostHeaderIsSiteName = sqlDataReader.GetBoolean(4);
					if (SPHostHeaderSiteUri.IsValidUriScheme((SPHostHeaderSiteUriScheme)sqlDataReader.GetByte(5)))
					{
						sPDeletedSiteLookupInfo.HostHeaderSiteUriScheme = SPHostHeaderSiteUri.DeserializeUriScheme(sqlDataReader.GetByte(5));
					}
					if (sqlDataReader.FieldCount > 6)
					{
						sPDeletedSiteLookupInfo.RedirectUrl = (sqlDataReader.IsDBNull(6) ? null : sqlDataReader.GetString(6));
					}
					arrayList.Add(sPDeletedSiteLookupInfo);
				}
			}
			if ((int)sqlParameter.Value != 0)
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
			using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
			{
				while (sqlDataReader.Read())
				{
					SPDeletedSiteLookupInfo sPDeletedSiteLookupInfo = new SPDeletedSiteLookupInfo();
					sPDeletedSiteLookupInfo.ApplicationId = application.Id;
					sPDeletedSiteLookupInfo.SiteId = sqlDataReader.GetGuid(0);
					sPDeletedSiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(1) ? Guid.Empty : sqlDataReader.GetGuid(1));
					sPDeletedSiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(2);
					sPDeletedSiteLookupInfo.DeletionTime = sqlDataReader.GetDateTime(3);
					sPDeletedSiteLookupInfo.Path = sqlDataReader.GetString(4);
					sPDeletedSiteLookupInfo.HostHeaderIsSiteName = sqlDataReader.GetBoolean(5);
					if (SPHostHeaderSiteUri.IsValidUriScheme((SPHostHeaderSiteUriScheme)sqlDataReader.GetByte(6)))
					{
						sPDeletedSiteLookupInfo.HostHeaderSiteUriScheme = SPHostHeaderSiteUri.DeserializeUriScheme(sqlDataReader.GetByte(6));
					}
					if (sqlDataReader.FieldCount > 7)
					{
						sPDeletedSiteLookupInfo.RedirectUrl = (sqlDataReader.IsDBNull(7) ? null : sqlDataReader.GetString(7));
					}
					arrayList.Add(sPDeletedSiteLookupInfo);
				}
			}
			if ((int)sqlParameter.Value != 0)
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
			using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
			{
				while (sqlDataReader.Read())
				{
					SPDeletedSiteLookupInfo sPDeletedSiteLookupInfo = new SPDeletedSiteLookupInfo();
					sPDeletedSiteLookupInfo.ApplicationId = application.Id;
					sPDeletedSiteLookupInfo.SiteId = sqlDataReader.GetGuid(0);
					sPDeletedSiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(1) ? Guid.Empty : sqlDataReader.GetGuid(1));
					sPDeletedSiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(2);
					sPDeletedSiteLookupInfo.DeletionTime = sqlDataReader.GetDateTime(3);
					sPDeletedSiteLookupInfo.Path = sqlDataReader.GetString(4);
					sPDeletedSiteLookupInfo.HostHeaderIsSiteName = sqlDataReader.GetBoolean(5);
					if (SPHostHeaderSiteUri.IsValidUriScheme((SPHostHeaderSiteUriScheme)sqlDataReader.GetByte(6)))
					{
						sPDeletedSiteLookupInfo.HostHeaderSiteUriScheme = SPHostHeaderSiteUri.DeserializeUriScheme(sqlDataReader.GetByte(6));
					}
					if (sqlDataReader.FieldCount > 7)
					{
						sPDeletedSiteLookupInfo.RedirectUrl = (sqlDataReader.IsDBNull(7) ? null : sqlDataReader.GetString(7));
					}
					arrayList.Add(sPDeletedSiteLookupInfo);
				}
			}
			if ((int)sqlParameter.Value != 0)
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

	public SPDeletedSiteLookupInfo LookupDeletedSite(SPWebApplication application, Guid databaseId, Guid siteId)
	{
		SPDeletedSiteLookupInfo sPDeletedSiteLookupInfo = null;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_getDeletedSite");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.AddWithValue("@ApplicationId", application.Id);
		sqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
		sqlCommand.Parameters.AddWithValue("@SiteId", siteId);
		using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
		{
			if (sqlDataReader.Read())
			{
				sPDeletedSiteLookupInfo = new SPDeletedSiteLookupInfo();
				sPDeletedSiteLookupInfo.ApplicationId = application.Id;
				sPDeletedSiteLookupInfo.SiteId = sqlDataReader.GetGuid(0);
				sPDeletedSiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(1) ? Guid.Empty : sqlDataReader.GetGuid(1));
				sPDeletedSiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(2);
				sPDeletedSiteLookupInfo.DeletionTime = sqlDataReader.GetDateTime(3);
				sPDeletedSiteLookupInfo.Path = sqlDataReader.GetString(4);
				sPDeletedSiteLookupInfo.HostHeaderIsSiteName = sqlDataReader.GetBoolean(5);
				if (SPHostHeaderSiteUri.IsValidUriScheme((SPHostHeaderSiteUriScheme)sqlDataReader.GetByte(6)))
				{
					sPDeletedSiteLookupInfo.HostHeaderSiteUriScheme = SPHostHeaderSiteUri.DeserializeUriScheme(sqlDataReader.GetByte(6));
				}
				if (sqlDataReader.FieldCount > 7)
				{
					sPDeletedSiteLookupInfo.RedirectUrl = (sqlDataReader.IsDBNull(7) ? null : sqlDataReader.GetString(7));
				}
			}
		}
		if ((int)sqlParameter.Value != 0)
		{
			throw new InvalidOperationException();
		}
		return sPDeletedSiteLookupInfo;
	}

	public void SetSourceSiteId(Guid siteId, Guid sourceSiteId)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_setSourceSiteId(siteId, sourceSiteId);
		m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "InvalidStoredProcedureReturnValue", "proc_setSourceSiteId", sPSqlCommand.ReturnValue));
		}
	}

	public ArrayList LookupEvalSites(SPWebApplication application, Guid siteSubscriptionId)
	{
		ArrayList arrayList = new ArrayList();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getEvalSites(application.Id, siteSubscriptionId);
		using SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
		while (sqlDataReader.Read())
		{
			SPSiteLookupInfo sPSiteLookupInfo = new SPSiteLookupInfo();
			sPSiteLookupInfo.ApplicationId = sqlDataReader.GetGuid(0);
			sPSiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(1);
			sPSiteLookupInfo.SiteId = sqlDataReader.GetGuid(2);
			sPSiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(3) ? Guid.Empty : sqlDataReader.GetGuid(3));
			sPSiteLookupInfo.Path = sqlDataReader.GetString(4);
			sPSiteLookupInfo.HostHeaderIsSiteName = sqlDataReader.GetBoolean(7);
			if (sPSiteLookupInfo.HostHeaderIsSiteName)
			{
				((ISPSiteLookupInfo)sPSiteLookupInfo).HostHeaderSiteUriScheme = SPHostHeaderSiteUri.DeserializeUriScheme(sqlDataReader.GetByte(6));
			}
			arrayList.Add(sPSiteLookupInfo);
		}
		return arrayList;
	}

	SPSiteMultiUrlLookupInfo ISPSiteLookupProviderHostHeaderMultiUrl.LookupHostHeaderSiteIdAndZone(string hostHeaderAndPath, SPHostHeaderSiteUriScheme scheme)
	{
		SPSiteMultiUrlLookupInfo sPSiteMultiUrlLookupInfo = new SPSiteMultiUrlLookupInfo();
		using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6870852u), ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "SPConfigurationDatabaseSiteLookupProvider.ISPSiteLookupProviderHostHeaderMultiUrl.LookupHostHeaderSiteIdAndZone", new SPExecutionTimeCounter(50u), new SPSqlQueryCounter(), new SPCPUCycleCounter()))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getSiteIdAndZoneOfHostHeaderSite(hostHeaderAndPath, (byte)SPHostHeaderSiteUri.SerializeUriScheme(scheme));
			using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
			{
				if (sqlDataReader.Read())
				{
					sPSiteMultiUrlLookupInfo.SiteId = sqlDataReader.GetGuid(0);
					sPSiteMultiUrlLookupInfo.Zone = SPSiteUrl.GetZoneFromByte(sqlDataReader.GetByte(1));
					if (!sqlDataReader.IsDBNull(2))
					{
						sPSiteMultiUrlLookupInfo.AppSiteDomainId = sqlDataReader.GetString(2);
					}
					sPSiteMultiUrlLookupInfo.SiteUrl = null;
				}
			}
			if (sPSqlCommand.ReturnValue != 0)
			{
				throw new InvalidOperationException();
			}
			return sPSiteMultiUrlLookupInfo;
		}
	}

	void ISPSiteLookupProviderHostHeaderMultiUrl.SetZoneForHostHeaderSiteUrl(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone)
	{
		if (null == hostHeaderSiteUri)
		{
			throw new ArgumentNullException("hostHeaderSiteUri");
		}
		string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, m_ConfigurationDatabase.Farm);
		SPHostHeaderSiteUriScheme uriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_setZoneForUrl(siteId, hostHeaderLookupKey, (byte)SPHostHeaderSiteUri.SerializeUriScheme(uriScheme), (byte)zone);
		try
		{
			m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 2601)
			{
				throw new ArgumentException(SPResource.GetString("SiteNameInUse", hostHeaderSiteUri.ToString()), ex);
			}
			throw;
		}
		int returnValue = sPSqlCommand.ReturnValue;
		_ = 0;
	}

	void ISPSiteLookupProviderHostHeaderMultiUrl.AddUrlToHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone, string appSiteDomainId, out string newAppSiteDomainId)
	{
		newAppSiteDomainId = null;
		if (null == hostHeaderSiteUri)
		{
			throw new ArgumentNullException("hostHeaderSiteUri");
		}
		string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, m_ConfigurationDatabase.Farm);
		SPHostHeaderSiteUriScheme uriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
		SqlParameter NewAppSiteDomainId = null;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_addUrlToSite(siteId, hostHeaderLookupKey, (byte)SPHostHeaderSiteUri.SerializeUriScheme(uriScheme), (byte)zone, appSiteDomainId, out NewAppSiteDomainId);
		try
		{
			m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 2601)
			{
				throw new ArgumentException(SPResource.GetString("SiteNameInUse", hostHeaderSiteUri.ToString()), ex);
			}
			throw;
		}
		switch (sPSqlCommand.ReturnValue)
		{
		case 1357:
			ULS.SendTraceTag(2461976u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "The app site domain prefix for this site or one of the app site domain ids for the site urls could not be created because a new app site domain id could not be found. Site Id is {0}.", siteId.ToString());
			SPUtility.ThrowSPExceptionWithTraceTag(2461977u, ULSCat.msoulscat_WSS_Database, "AppSiteDomainIdCreationFailed");
			break;
		case 183:
			SPUtility.ThrowSPExceptionWithTraceTag(2461978u, ULSCat.msoulscat_WSS_Database, "SiteNameInUse", hostHeaderSiteUri.ToString());
			break;
		default:
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_addUrlToSite", sPSqlCommand.ReturnValue));
		case 0:
			break;
		}
		if (NewAppSiteDomainId != null && DBNull.Value != NewAppSiteDomainId.Value)
		{
			newAppSiteDomainId = (string)NewAppSiteDomainId.Value;
		}
	}

	void ISPSiteLookupProviderHostHeaderMultiUrl.RemoveUrlFromHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri)
	{
		if (null == hostHeaderSiteUri)
		{
			throw new ArgumentNullException("hostHeaderSiteUri");
		}
		string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, m_ConfigurationDatabase.Farm);
		SPHostHeaderSiteUriScheme uriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_removeUrlFromSite(siteId, hostHeaderLookupKey, (byte)SPHostHeaderSiteUri.SerializeUriScheme(uriScheme));
		m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		int returnValue = sPSqlCommand.ReturnValue;
		_ = 0;
	}

	List<SPSiteUrl> ISPSiteLookupProviderHostHeaderMultiUrl.GetUrlsForHostHeaderSite(Guid siteId)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getUrlsForSite(siteId);
		List<SPSiteUrl> list = new List<SPSiteUrl>();
		using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			while (sqlDataReader.Read())
			{
				SPSiteUrl sPSiteUrl = new SPSiteUrl();
				string text = sqlDataReader.GetString(0);
				sPSiteUrl.Url = new Uri(SPHostHeaderSiteUri.GetSchemeString(SPHostHeaderSiteUri.DeserializeUriScheme(sqlDataReader.GetByte(1))) + Uri.SchemeDelimiter + text);
				sPSiteUrl.Zone = (SPUrlZone)sqlDataReader.GetByte(2);
				if (!sqlDataReader.IsDBNull(3))
				{
					sPSiteUrl.AppSiteDomainId = sqlDataReader.GetString(3);
				}
				list.Add(sPSiteUrl);
			}
		}
		if (sPSqlCommand.ReturnValue == 0)
		{
			return list;
		}
		throw new InvalidOperationException();
	}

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
		string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, m_ConfigurationDatabase.Farm);
		SPHostHeaderSiteUriScheme uriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_addUrlToDeletedSite(siteId, hostHeaderLookupKey, (byte)SPHostHeaderSiteUri.SerializeUriScheme(uriScheme), (byte)zone, appSiteDomainId, databaseId);
		try
		{
			m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 2601)
			{
				throw new ArgumentException(SPResource.GetString("SiteNameInUse", hostHeaderSiteUri.ToString()), ex);
			}
			throw;
		}
		int returnValue = sPSqlCommand.ReturnValue;
		_ = 0;
	}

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
		string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(hostHeaderSiteUri, m_ConfigurationDatabase.Farm);
		SPHostHeaderSiteUriScheme uriScheme = SPHostHeaderSiteUri.SchemeFromUri(hostHeaderSiteUri);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_SetUrlZoneForDeletedSite(siteId, hostHeaderLookupKey, (byte)SPHostHeaderSiteUri.SerializeUriScheme(uriScheme), (byte)zone, databaseId);
		try
		{
			m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 2601)
			{
				throw new ArgumentException(SPResource.GetString("SiteNameInUse", hostHeaderSiteUri.ToString()), ex);
			}
			throw;
		}
		int returnValue = sPSqlCommand.ReturnValue;
		_ = 0;
	}

	List<SPSiteLookupInfo> ISPSiteLookupProviderHostHeaderMultiUrl.LookupManagedPathSitesByRootHostHeader(string rootHostHeader, SPHostHeaderSiteUriScheme uriScheme)
	{
		List<SPSiteLookupInfo> list = new List<SPSiteLookupInfo>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getManagedPathSite(rootHostHeader, (byte)SPHostHeaderSiteUri.SerializeUriScheme(uriScheme));
		using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			while (sqlDataReader.Read())
			{
				SPSiteLookupInfo sPSiteLookupInfo = new SPSiteLookupInfo();
				sPSiteLookupInfo.ApplicationId = sqlDataReader.GetGuid(0);
				sPSiteLookupInfo.DatabaseId = sqlDataReader.GetGuid(1);
				sPSiteLookupInfo.SiteId = sqlDataReader.GetGuid(2);
				sPSiteLookupInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(3) ? Guid.Empty : sqlDataReader.GetGuid(3));
				sPSiteLookupInfo.Path = sqlDataReader.GetString(4);
				sPSiteLookupInfo.HostHeaderIsSiteName = sqlDataReader.GetBoolean(7);
				if (sPSiteLookupInfo.HostHeaderIsSiteName)
				{
					((ISPSiteLookupInfo)sPSiteLookupInfo).HostHeaderSiteUriScheme = SPHostHeaderSiteUri.DeserializeUriScheme(sqlDataReader.GetByte(6));
				}
				if (!sqlDataReader.IsDBNull(8) && !sqlDataReader.IsDBNull(9))
				{
					((ISPSiteLookupInfo)sPSiteLookupInfo).SubscriptionName = sqlDataReader.GetString(8);
					((ISPSiteLookupInfo)sPSiteLookupInfo).AppSiteDomainId = sqlDataReader.GetString(9);
					((ISPSiteLookupInfo)sPSiteLookupInfo).AppSiteDomainPrefix = SPUtility.BuildAppSiteDomainPrefix(((ISPSiteLookupInfo)sPSiteLookupInfo).SubscriptionName, ((ISPSiteLookupInfo)sPSiteLookupInfo).AppSiteDomainId);
				}
				list.Add(sPSiteLookupInfo);
			}
		}
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException();
		}
		return list;
	}

	List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionsInContentDB(Guid databaseId, bool onlySubsWithFunSites)
	{
		ULS.SendTraceTag(6678049u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all site subscriptions in content database {1}.", m_ConfigurationDatabase, databaseId);
		List<Guid> list = new List<Guid>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getSiteSubscriptionsInContentDB(databaseId, onlySubsWithFunSites);
		using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			while (sqlDataReader.Read())
			{
				list.Add(sqlDataReader.GetGuid(0));
			}
		}
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_getSiteSubscriptionsInContentDB", sPSqlCommand.ReturnValue));
		}
		return list;
	}

	private Dictionary<Guid, List<Guid>> GetSiteSubscriptionsWithFundamentalDatabases()
	{
		ULS.SendTraceTag(6678050u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all site subscriptions with fundamental databases.", m_ConfigurationDatabase);
		Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresSiteMap.proc_getSiteSubscriptionsWithFundamentalDbs();
		using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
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
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_getSiteSubscriptionsWithFundamentalDb", sPSqlCommand.ReturnValue));
		}
		return dictionary;
	}

	List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionsInWebApplication(Guid applicationId)
	{
		ULS.SendTraceTag(6678051u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all site subscriptions in web application {1}.", m_ConfigurationDatabase, applicationId);
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable))
		{
			ULS.SendTraceTag(6678080u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Site subscription in web app enumeration stack: {0}", SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable));
		}
		List<Guid> list = new List<Guid>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getSiteSubscriptionsInWebApplication(applicationId);
		using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			while (sqlDataReader.Read())
			{
				list.Add(sqlDataReader.GetGuid(0));
			}
		}
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_getSiteSubscriptionsInWebApplication", sPSqlCommand.ReturnValue));
		}
		return list;
	}

	List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionsInFarm()
	{
		ULS.SendTraceTag(6678081u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all site subscriptions in entire farm.", m_ConfigurationDatabase);
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable))
		{
			ULS.SendTraceTag(6678082u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Site subscription in farm enumeration stack: {0}", SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable));
		}
		List<Guid> list = new List<Guid>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getSubscriptionIds();
		using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			while (sqlDataReader.Read())
			{
				list.Add(sqlDataReader.GetGuid(0));
			}
		}
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_getSubscriptionIds", sPSqlCommand.ReturnValue));
		}
		return list;
	}

	List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteIdsBySiteSubscription(Guid subscriptionId)
	{
		ULS.SendTraceTag(6678083u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all sites in site subscription {1}.", m_ConfigurationDatabase, subscriptionId);
		List<Guid> list = new List<Guid>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getSiteIds(subscriptionId);
		using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			while (sqlDataReader.Read())
			{
				list.Add(sqlDataReader.GetGuid(0));
			}
		}
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_getSiteIds", sPSqlCommand.ReturnValue));
		}
		return list;
	}

	List<Guid> ISPSiteLookupProviderSiteSubscription.GetContentDatabaseIdsBySiteSubscription(Guid subscriptionId)
	{
		ULS.SendTraceTag(6678084u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all content databases in site subscription {1} with SubscriptionName is not null.", m_ConfigurationDatabase, subscriptionId);
		List<Guid> list = new List<Guid>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getContentDatabaseIdsWithSubscriptionName(subscriptionId);
		using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			while (sqlDataReader.Read())
			{
				list.Add(sqlDataReader.GetGuid(0));
			}
		}
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_getContentDatabaseIdsWithSubscriptionName", sPSqlCommand.ReturnValue));
		}
		return list;
	}

	List<Guid> ISPSiteLookupProviderSiteSubscription.GetContentDatabaseIds(Guid subscriptionId)
	{
		ULS.SendTraceTag(17847552u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all content databases in site subscription {1}.", m_ConfigurationDatabase, subscriptionId);
		List<Guid> list = new List<Guid>();
		if (SPConfigurationDatabase.Local.SupportsGetContentDatabaseIds)
		{
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getContentDatabaseIds(subscriptionId))
			{
				using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						list.Add(sqlDataReader.GetGuid(0));
					}
				}
				if (sPSqlCommand.ReturnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_getContentDatabaseIds", sPSqlCommand.ReturnValue));
				}
				return list;
			}
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "{0} database is not upgraded with store procedure proc_getContentDatabaseIds.", new object[1] { m_ConfigurationDatabase }));
	}

	List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionSiteIdsInContentDatabase(Guid databaseId, Guid subscriptionId)
	{
		ULS.SendTraceTag(6678085u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all sites in site subscription {1} in content database {2}.", m_ConfigurationDatabase, subscriptionId, databaseId);
		List<Guid> list = new List<Guid>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getSiteSubscriptionSiteIdsInContentDatabase(databaseId, subscriptionId);
		using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			while (sqlDataReader.Read())
			{
				list.Add(sqlDataReader.GetGuid(0));
			}
		}
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_getSiteSubscriptionSiteIdsInContentDatabase", sPSqlCommand.ReturnValue));
		}
		return list;
	}

	List<Guid> ISPSiteLookupProviderSiteSubscription.GetSiteSubscriptionSiteIdsInWebApplication(Guid applicationId, Guid subscriptionId)
	{
		ULS.SendTraceTag(6678086u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Checking database {0} for all sites in site subscription {1} in web application {2}.", m_ConfigurationDatabase, subscriptionId, applicationId);
		List<Guid> list = new List<Guid>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getSiteSubscriptionSiteIdsInWebApplication(applicationId, subscriptionId);
		using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			while (sqlDataReader.Read())
			{
				list.Add(sqlDataReader.GetGuid(0));
			}
		}
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_getSiteSubscriptionSiteIdsInWebApplication", sPSqlCommand.ReturnValue));
		}
		return list;
	}

	void ISPSiteLookupProviderSiteSubscription.SetSubscriptionName(Guid subscriptionId, string subscriptionName)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_setSubscriptionName(subscriptionId, subscriptionName);
		m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_setSubscriptionName", sPSqlCommand.ReturnValue));
		}
	}

	bool ISPSiteLookupProviderSiteSubscription.SupportsSingletonSubscriptionLookups()
	{
		return m_ConfigurationDatabase.SupportsSingletonSubscriptionLookups;
	}

	bool ISPSiteLookupProviderSiteSubscription.DoesSubscriptionExist(Guid subscriptionId, Guid farmId, Guid? webApplicationId, Guid? databaseId)
	{
		if (databaseId.HasValue)
		{
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_checkSubscriptionIdExistsInContentDB(subscriptionId, databaseId.Value))
			{
				m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
				return sPSqlCommand.ReturnValue == 1;
			}
		}
		if (webApplicationId.HasValue)
		{
			using (SPSqlCommand sPSqlCommand2 = SPStoredProceduresConfig.proc_checkSubscriptionIdExistsInWebApplication(subscriptionId, webApplicationId.Value))
			{
				m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand2);
				return sPSqlCommand2.ReturnValue == 1;
			}
		}
		using SPSqlCommand sPSqlCommand3 = SPStoredProceduresConfig.proc_checkSubscriptionIdExistsInFarm(subscriptionId);
		m_ConfigurationDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand3);
		return sPSqlCommand3.ReturnValue == 1;
	}

	long ISPSiteLookupProviderSiteSubscription.GetSiteCountBySiteSubscriptionAndPathPrefix(Guid subscriptionId, string pathPrefix)
	{
		ULS.SendTraceTag(22095521u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting site count by site subscription [{0}] and pathPrefix [{1}] from database [{2}].", subscriptionId, pathPrefix, m_ConfigurationDatabase);
		long result = 0L;
		if (SPConfigurationDatabase.Local.SupportsGetSiteCountBySubscriptionIdAndPathPrefix)
		{
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getSiteCountBySubscriptionIdAndPathPrefix(subscriptionId, pathPrefix))
			{
				using (SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
				{
					if (sqlDataReader.Read())
					{
						result = sqlDataReader.GetInt64(0);
					}
				}
				if (sPSqlCommand.ReturnValue != 0)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_getSiteCountBySubscriptionIdAndPathPrefix", sPSqlCommand.ReturnValue));
				}
				return result;
			}
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "{0} database is not upgraded with store procedure proc_getSiteCountBySubscriptionIdAndPathPrefix.", new object[1] { m_ConfigurationDatabase }));
	}

	List<SPSiteUrl> ISPSiteLookupProviderAppSiteDomain.SetAppSiteDomainPrefix(Guid siteId, string subscriptionName, bool overwrite, string appSiteDomainIdToUse, out string newAppSiteDomainId)
	{
		List<SPSiteUrl> list = null;
		newAppSiteDomainId = null;
		SqlParameter NewAppSiteDomainId = null;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_SetAppSiteDomainPrefix(siteId, subscriptionName, overwrite, appSiteDomainIdToUse, out NewAppSiteDomainId))
		{
			using SqlDataReader sqlDataReader = m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			if (sqlDataReader.FieldCount != 0)
			{
				while (sqlDataReader.Read())
				{
					string text = null;
					if (list == null)
					{
						list = new List<SPSiteUrl>();
					}
					SPSiteUrl sPSiteUrl = new SPSiteUrl();
					text = sqlDataReader.GetString(0);
					sPSiteUrl.Url = new Uri(SPHostHeaderSiteUri.GetSchemeString(SPHostHeaderSiteUri.DeserializeUriScheme(sqlDataReader.GetByte(1))) + Uri.SchemeDelimiter + text);
					sPSiteUrl.Zone = (SPUrlZone)sqlDataReader.GetByte(2);
					sPSiteUrl.AppSiteDomainId = sqlDataReader.GetString(3);
					list.Add(sPSiteUrl);
				}
				sqlDataReader.NextResult();
			}
			switch (sPSqlCommand.ReturnValue)
			{
			case 1357:
				SPUtility.ThrowSPExceptionWithTraceTag(4071630u, ULSCat.msoulscat_WSS_AppDeployment, "AppSiteDomainIdCreationFailed");
				break;
			case 85:
				SPUtility.ThrowSPExceptionWithTraceTag(4071631u, ULSCat.msoulscat_WSS_AppDeployment, "AppSiteDomainPrefixAlreadyAssigned");
				break;
			case 2:
				SPUtility.ThrowSPExceptionWithTraceTag(4071632u, ULSCat.msoulscat_WSS_AppDeployment, "SPSiteWithIdCouldNotBeFound", siteId.ToString());
				break;
			default:
				throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_SetAppSiteDomainPrefix", sPSqlCommand.ReturnValue));
			case 0:
				break;
			}
			if (NewAppSiteDomainId != null && DBNull.Value != NewAppSiteDomainId.Value)
			{
				newAppSiteDomainId = (string)NewAppSiteDomainId.Value;
			}
			if (string.IsNullOrEmpty(appSiteDomainIdToUse) && string.IsNullOrEmpty(newAppSiteDomainId))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(4071633u, ULSCat.msoulscat_WSS_AppDeployment, "newAppSiteDomainId", typeof(ArgumentNullException));
			}
		}
		return list;
	}

	string ISPSiteLookupProviderAppSiteDomain.CreateNewAppSiteDomainIds(int count, string subscriptionName)
	{
		string text = null;
		SqlParameter AppSiteDomainIds = null;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_createNewAppSiteDomainIds(count, subscriptionName, out AppSiteDomainIds))
		{
			using (m_ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
			{
				switch (sPSqlCommand.ReturnValue)
				{
				case 1357:
					SPUtility.ThrowSPExceptionWithTraceTag(4071634u, ULSCat.msoulscat_WSS_AppDeployment, "AppSiteDomainIdCreationFailed");
					break;
				default:
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_createNewAppSiteDomainIds", sPSqlCommand.ReturnValue));
				case 0:
					break;
				}
				if (AppSiteDomainIds != null && DBNull.Value != AppSiteDomainIds.Value)
				{
					text = (string)AppSiteDomainIds.Value;
				}
				if (string.IsNullOrEmpty(text))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(4071635u, ULSCat.msoulscat_WSS_AppDeployment, "appSiteDomainIdsFlat", typeof(ArgumentNullException));
				}
			}
		}
		return text;
	}

	Dictionary<Guid, int> ISPSiteLookupProviderExtensionMap.GetAllExtensionMap(int mapValueMask)
	{
		return SPSiteMapDatabaseSiteLookupProvider.GetAllExtensionMap(m_ConfigurationDatabase.SqlSession, mapValueMask);
	}

	Dictionary<Guid, int> ISPSiteLookupProviderExtensionMap.GetExtensionMap(Guid siteSubscriptionId)
	{
		return SPSiteMapDatabaseSiteLookupProvider.GetExtensionMap(m_ConfigurationDatabase.SqlSession, siteSubscriptionId);
	}

	void ISPSiteLookupProviderExtensionMap.SetExtensionMap(Guid siteSubscriptionId, Guid databaseId, int mapValue)
	{
		SPSiteMapDatabaseSiteLookupProvider.SetExtensionMap(m_ConfigurationDatabase.SqlSession, siteSubscriptionId, databaseId, mapValue, m_ConfigurationDatabase.StoredProceduresSchemaVersion);
	}

	void ISPSiteLookupProviderExtensionMap.ResetExtensionMap(Guid siteSubscriptionId, Guid databaseId, int mapValue)
	{
		SPSiteMapDatabaseSiteLookupProvider.ResetExtensionMap(m_ConfigurationDatabase.SqlSession, siteSubscriptionId, databaseId, mapValue, m_ConfigurationDatabase.StoredProceduresSchemaVersion);
	}

	void ISPSiteLookupProviderExtensionMap.RestoreExtensionMap(Dictionary<Guid, int> dict, Guid databaseId, int extensionMapValue, int countRootSiteCollection)
	{
		SPSiteMapDatabaseSiteLookupProvider.RestoreExtensionMap(m_ConfigurationDatabase.SqlSession, dict, databaseId, extensionMapValue, countRootSiteCollection);
	}

	Guid ISPSiteLookupProviderExtensionMap.GetDefaultExtensionDataHost(Guid siteSubscriptionId)
	{
		return SPSiteMapDatabaseSiteLookupProvider.GetDefaultExtensionDataHost(m_ConfigurationDatabase.SqlSession, siteSubscriptionId);
	}
}
