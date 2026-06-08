using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Administration;

internal class SPSiteInfoEnumerator : IEnumerator<SPSiteInfo>, IDisposable, IEnumerator
{
	private enum SiteInfoFields
	{
		Min = 0,
		SiteId = 0,
		HostHeader = 1,
		ServerRelativeUrl = 2,
		SiteFlags = 3,
		DiskQuota = 4,
		TemplateId = 5,
		DiskUsed = 6,
		TimeCreated = 7,
		LastContentChange = 8,
		SiteSubscriptionId = 9,
		PlatformVersion = 10,
		SiteOwnerLogin = 11,
		SiteOwnerSystemUserKey = 12,
		AuditFlags = 13,
		SiteSecondaryOwnerLogin = 14,
		SiteOwnerName = 15,
		SiteSecondaryOwnerName = 16,
		StorageMetricsTotalSize = 17,
		StorageMetricsLastModified = 18,
		StorageMetricsDocSize = 19,
		StorageMetricsDocCount = 20,
		Locale = 21,
		TimeZone = 22,
		DiskWarning = 23,
		CurrentResourceUsage = 24,
		ResourceUsageMaximum = 25,
		ResourceUsageWarning = 26,
		Title = 27,
		DeletionTime = 28,
		SiteFlags2 = 29,
		Language = 30,
		ProvisionConfig = 31,
		LifeCycleFlags = 32,
		DenyPermMask = 33,
		SiteUrls = 34,
		GroupId = 35,
		IsProjectEnabled = 36,
		SiteClassification = 37,
		HubSiteId = 38,
		SiteOwnerEmail = 39,
		SiteSecondaryOwnerEmail = 40,
		Max = 41
	}

	private SPSiteQuery m_query;

	private SPWebApplication m_wa;

	private List<SPSiteInfo> m_rgsi;

	private int m_isi;

	private int CountLimit;

	private Uri m_uriPathFilter;

	private bool? m_bHostHeaderPathFilter;

	private Uri m_uriExcludePathFilter;

	private bool? m_bHostHeaderExcludePathFilter;

	private bool bDrainBuffer;

	private string m_strPathFilterPathLike;

	private string m_strPathFilterFullUrlLike;

	private string m_strExcludePathFilterPathLike;

	private string m_strExcludePathFilterFullUrlLike;

	private SPHostHeaderSiteUriScheme? m_uriSchemePathFilter;

	private SPHostHeaderSiteUriScheme? m_uriSchemeExcludePathFilter;

	private static readonly Guid s_UseUnescapedUrlKillSwitch = new Guid("5f519e5c-12a2-4e1c-968c-3bcca60d48f1");

	private static readonly Guid getSiteHubIdKillSwitch = new Guid("A1CBEE44-79C3-41B5-BD8D-40F579D82F21");

	public virtual SPSiteInfo Current
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_rgsi[m_isi];
		}
	}

	object IEnumerator.Current
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return Current;
		}
	}

	private void PrepForPathFiltering(string pathFilter, bool isPathFilterExact, ref Uri uriPathFilter, ref SPHostHeaderSiteUriScheme? uriSchemePathFilter, ref bool? bHostHeaderPathFilter, ref string strPathFilterPathLike, ref string strPathFilterFullUrlLike)
	{
		if (!string.IsNullOrEmpty(pathFilter))
		{
			uriPathFilter = new Uri(pathFilter);
			if (!uriPathFilter.IsAbsoluteUri)
			{
				throw new ArgumentException(WebPartPageResource.GetString("AbsoluteUriRequired"), "PathFilter");
			}
			uriSchemePathFilter = SPHostHeaderSiteUri.SchemeFromUri(uriPathFilter);
			Uri requestUri = new Uri(uriPathFilter, new Uri("/", UriKind.Relative));
			if (SPFarm.Local == null)
			{
				throw new InvalidOperationException(SPResource.GetString("OperationInvalidInRemoteFarm"));
			}
			SPAlternateUrl alternateUrl;
			ISPSiteLookupInfo hostHeaderSiteInfo;
			bool lookupRequiredContext;
			SPWebApplication sPWebApplication = SPWebApplication.Lookup(SPFarm.Local, requestUri, fallbackToHttpContext: false, out alternateUrl, out hostHeaderSiteInfo, out lookupRequiredContext);
			bHostHeaderPathFilter = sPWebApplication == null || hostHeaderSiteInfo != null;
			if (bHostHeaderPathFilter.Value)
			{
				strPathFilterPathLike = SPSite.GetHostHeaderLookupKey(uriPathFilter, m_wa.Farm);
			}
			else if (SPKillSwitch.IsActivated(s_UseUnescapedUrlKillSwitch, "7/7/2016", "UseUnescapedUrlKillSwitchLabel"))
			{
				strPathFilterPathLike = uriPathFilter.AbsolutePath;
			}
			else
			{
				strPathFilterPathLike = uriPathFilter.LocalPath;
			}
			if (SPKillSwitch.IsActivated(s_UseUnescapedUrlKillSwitch, "7/7/2016", "UseUnescapedUrlKillSwitchLabel"))
			{
				strPathFilterFullUrlLike = uriPathFilter.AbsolutePath;
			}
			else
			{
				strPathFilterFullUrlLike = uriPathFilter.LocalPath;
			}
			strPathFilterFullUrlLike = Regex.Replace(strPathFilterFullUrlLike, "[[]", "[[]");
			strPathFilterFullUrlLike = Regex.Replace(strPathFilterFullUrlLike, "[%]", "[%]");
			strPathFilterFullUrlLike = Regex.Replace(strPathFilterFullUrlLike, "[_]", "[_]");
			if (!isPathFilterExact)
			{
				strPathFilterFullUrlLike += "%";
			}
			if (strPathFilterFullUrlLike.Length > 0 && strPathFilterFullUrlLike.Substring(0, 1) == "/")
			{
				strPathFilterFullUrlLike = strPathFilterFullUrlLike.Substring(1, strPathFilterFullUrlLike.Length - 1);
			}
		}
	}

	internal SPSiteInfoEnumerator(SPSiteQuery query)
	{
		CountLimit = Convert.ToInt32(query.PageSize);
		m_query = query;
		m_wa = ((query.WebApplication != null) ? query.WebApplication : query.ContentDatabase.WebApplication);
		PrepForPathFiltering(m_query.PathFilter, m_query.IsPathFilterExact, ref m_uriPathFilter, ref m_uriSchemePathFilter, ref m_bHostHeaderPathFilter, ref m_strPathFilterPathLike, ref m_strPathFilterFullUrlLike);
		PrepForPathFiltering(m_query.ExcludePathFilter, isPathFilterExact: false, ref m_uriExcludePathFilter, ref m_uriSchemeExcludePathFilter, ref m_bHostHeaderExcludePathFilter, ref m_strExcludePathFilterPathLike, ref m_strExcludePathFilterFullUrlLike);
		m_rgsi = new List<SPSiteInfo>();
		ResetPosition();
	}

	private bool NeedMore()
	{
		return m_isi >= m_rgsi.Count;
	}

	private void FillBuffer()
	{
		ULS.SendTraceTag(36491424u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPSiteInfo.FillBuffer starting");
		Guid guid;
		Guid guid2;
		if (m_rgsi.Count == 0)
		{
			guid = m_query.DatabaseIdStart;
			guid2 = m_query.SiteIdStart;
		}
		else
		{
			SPSiteInfo sPSiteInfo = m_rgsi[m_rgsi.Count - 1];
			guid = sPSiteInfo.DatabaseId;
			guid2 = sPSiteInfo.SiteId;
		}
		ClearBuffer();
		List<Guid> list = null;
		if (m_query.ContentDatabase != null)
		{
			list = new List<Guid>();
			list.Add(m_query.ContentDatabase.Id);
		}
		else
		{
			bool flag = !m_query.IsDeleted.HasValue || m_query.IsDeleted == true;
			list = m_wa.Farm.ConfigurationDatabase.GetSiteInfoDatabases(m_wa, m_strPathFilterPathLike, m_query.SiteSubscriptionId, m_bHostHeaderPathFilter, m_uriSchemePathFilter, guid, guid2, flag, m_strExcludePathFilterPathLike, m_bHostHeaderExcludePathFilter, m_uriSchemeExcludePathFilter);
			ULS.SendTraceTag(19257364u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteInfo.FillBuffer: GetSiteInfoDatabases returned {0} DBs. Called with strPathFilterPathLike: {1}, SiteSubscriptionId: {2}, HostHeaderPathFilter: {3}, uriSchemePathFilter: {4}, dbIdStart: {5}, siteIdStart: {6}, bIncludeDeletedSites: {7}, strExcludePathFilterPathLike: {8}, HostHeaderExcludePathFilter: {9}, uriSchemeExcludePathFilter: {10}", list.Count, m_strPathFilterPathLike, m_query.SiteSubscriptionId, m_bHostHeaderPathFilter, m_uriSchemePathFilter, guid, guid2, flag, m_strExcludePathFilterPathLike, m_bHostHeaderExcludePathFilter, m_uriSchemeExcludePathFilter);
		}
		foreach (Guid item in list)
		{
			if (!QueryContentDatabase(item, (item == guid) ? guid2 : Guid.Empty))
			{
				ULS.SendTraceTag(36491425u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPSiteInfo.FillBuffer finished");
				break;
			}
			if (!m_query.ShouldContinue())
			{
				if (m_rgsi.Count > 0)
				{
					m_query.DatabaseIdRestart = m_rgsi[m_rgsi.Count - 1].DatabaseId;
					m_query.SiteIdRestart = m_rgsi[m_rgsi.Count - 1].SiteId;
				}
				else
				{
					m_query.DatabaseIdRestart = item;
					m_query.SiteIdRestart = new Guid("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF");
				}
				ULS.SendTraceTag(19732508u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteInfoEnumerator.FillBuffer: SPSiteQuery.ShouldContinue returned false; FillBuffer retrieved {0} sites; setting DatabaseIdRestart: {1}, SiteIdRestart: {2}", m_rgsi.Count, m_query.DatabaseIdRestart, m_query.SiteIdRestart);
				bDrainBuffer = true;
				ULS.SendTraceTag(36491426u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPSiteInfo.FillBuffer finished");
				break;
			}
			ULS.SendTraceTag(36491427u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPSiteInfo.FillBuffer finished");
		}
	}

	private bool QueryContentDatabase(Guid dbId, Guid siteIdStart)
	{
		ULS.SendTraceTag(36491456u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteInfo.QueryContentDatabase started");
		SPContentDatabase sPContentDatabase = (SPContentDatabase)SPFarm.Local.GetObject(dbId);
		if (sPContentDatabase == null)
		{
			ULS.SendTraceTag(3552148u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Database Id = {0} cannot be located.", dbId.ToString());
			return true;
		}
		ULS.SendTraceTag(19257365u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteInfo.QueryContentDatabase: proc_GetSiteInfo called for db (name: {0}, id: {1}) with SiteSubscriptionId: {2}, UseHostHeader: {3}, HostHeader: {4}, FullUrlLike: {5}, TemplateId: {6}", sPContentDatabase.Name, sPContentDatabase.Id, m_query.SiteSubscriptionId, m_bHostHeaderPathFilter.HasValue, (m_bHostHeaderPathFilter.HasValue && m_bHostHeaderPathFilter.Value) ? m_uriPathFilter.Host : string.Empty, m_strPathFilterFullUrlLike, m_query.TemplateId);
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetSiteInfo(m_query.SiteSubscriptionId, (m_bHostHeaderPathFilter.HasValue && m_bHostHeaderPathFilter.Value) ? m_uriPathFilter.Host : null, m_bHostHeaderPathFilter.HasValue, m_uriSchemePathFilter.HasValue ? new bool?(m_uriSchemePathFilter.Value == SPHostHeaderSiteUriScheme.Https) : ((bool?)null), m_strPathFilterFullUrlLike, siteIdStart, m_query.TemplateId, CountLimit, null, (m_query.SiteFlags != SPSite.BitField.Invalid) ? new int?((int)m_query.SiteFlags) : ((int?)null), (m_query.SiteFlags2 != SPSite.SiteFlags2Field.Invalid) ? new long?((long)m_query.SiteFlags2) : ((long?)null), (m_query.NotSiteFlags != SPSite.BitField.Invalid) ? new int?((int)m_query.NotSiteFlags) : ((int?)null), (m_query.NotSiteFlags2 != SPSite.SiteFlags2Field.Invalid) ? new long?((long)m_query.NotSiteFlags2) : ((long?)null), m_query.ProvisionConfigId, (m_bHostHeaderExcludePathFilter.HasValue && m_bHostHeaderExcludePathFilter.Value) ? m_uriExcludePathFilter.Host : null, m_bHostHeaderExcludePathFilter.HasValue, m_uriSchemeExcludePathFilter.HasValue ? new bool?(m_uriSchemeExcludePathFilter.Value == SPHostHeaderSiteUriScheme.Https) : ((bool?)null), m_strExcludePathFilterFullUrlLike))
		{
			if (sPContentDatabase.SupportsGetResourceUsageAndDeletedSites)
			{
				SqlParameter sqlParameter = sPSqlCommand.Parameters.Add("@IsDeleted", SqlDbType.Bit);
				bool? isDeleted = m_query.IsDeleted;
				sqlParameter.Value = (isDeleted.HasValue ? ((object)(isDeleted == true)) : DBNull.Value);
			}
			if (!sPContentDatabase.SupportsRecalculateThickets)
			{
				if (sPSqlCommand.Parameters.Contains("@SiteFlags"))
				{
					sPSqlCommand.Parameters.RemoveAt("@SiteFlags");
				}
				if (sPSqlCommand.Parameters.Contains("@SiteFlags2"))
				{
					sPSqlCommand.Parameters.RemoveAt("@SiteFlags2");
				}
				if (sPSqlCommand.Parameters.Contains("@NotSiteFlags"))
				{
					sPSqlCommand.Parameters.RemoveAt("@NotSiteFlags");
				}
				if (sPSqlCommand.Parameters.Contains("@NotSiteFlags2"))
				{
					sPSqlCommand.Parameters.RemoveAt("@NotSiteFlags2");
				}
			}
			if (!sPContentDatabase.SupportsQueryingByProvisionConfigId && sPSqlCommand.Parameters.Contains("@ProvisionConfigId"))
			{
				sPSqlCommand.Parameters.RemoveAt("@ProvisionConfigId");
			}
			if (!sPContentDatabase.SupportsExcludePathFilterInGetSiteInfo)
			{
				if (sPSqlCommand.Parameters.Contains("@HostHeaderForExcludeFullUrlLike"))
				{
					sPSqlCommand.Parameters.RemoveAt("@HostHeaderForExcludeFullUrlLike");
				}
				if (sPSqlCommand.Parameters.Contains("@UseHostHeaderForExcludeFullUrlLike"))
				{
					sPSqlCommand.Parameters.RemoveAt("@UseHostHeaderForExcludeFullUrlLike");
				}
				if (sPSqlCommand.Parameters.Contains("@IsHttpsExcludePathFilter"))
				{
					sPSqlCommand.Parameters.RemoveAt("@IsHttpsExcludePathFilter");
				}
				if (sPSqlCommand.Parameters.Contains("@ExcludeFullUrlLike"))
				{
					sPSqlCommand.Parameters.RemoveAt("@ExcludeFullUrlLike");
				}
			}
			bool supportsGetOwnerAsBinary = sPContentDatabase.SupportsGetOwnerAsBinary;
			bool supportsAuditSettings = sPContentDatabase.SupportsAuditSettings;
			bool supportsGetSecondaryOwnerForSites = sPContentDatabase.SupportsGetSecondaryOwnerForSites;
			bool supportsGetResourceUsageAndDeletedSites = sPContentDatabase.SupportsGetResourceUsageAndDeletedSites;
			bool supportsNewStorageMetricsColumns = sPContentDatabase.SupportsNewStorageMetricsColumns;
			bool supportsRecalculateThickets = sPContentDatabase.SupportsRecalculateThickets;
			bool supportsIsProjectEnabled = sPContentDatabase.SupportsIsProjectEnabled;
			bool supportsGetSiteInfoRootWebLanguageAndProvisionConfig = sPContentDatabase.SupportsGetSiteInfoRootWebLanguageAndProvisionConfig;
			bool supportsGetSiteInfoLifeCycleFlagsAndDenyPermMask = sPContentDatabase.SupportsGetSiteInfoLifeCycleFlagsAndDenyPermMask;
			bool supportsGetSiteInfoSiteUrls = sPContentDatabase.SupportsGetSiteInfoSiteUrls;
			bool supportsGetGroupId = sPContentDatabase.SupportsGetGroupId;
			bool supportsSiteOwnerEmail = sPContentDatabase.SupportsSiteOwnerEmail;
			bool supportsSiteClassification = sPContentDatabase.SupportsSiteClassification;
			SqlSession sqlSession = ((!m_query.ReadOnlyIntent) ? sPContentDatabase.SqlSession : sPContentDatabase.ReadOnlyIntentSqlSession);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				bool hostHeaderIsSiteName = false;
				string text = "/" + sqlDataReader.GetString(2);
				string path;
				if (!sqlDataReader.IsDBNull(1))
				{
					hostHeaderIsSiteName = true;
					uint @int = (uint)sqlDataReader.GetInt32(3);
					SPHostHeaderSiteUriScheme inputScheme = SPHostHeaderSiteUri.SchemeFromSiteFlags(@int);
					string schemeString = SPHostHeaderSiteUri.GetSchemeString(inputScheme);
					path = schemeString + Uri.SchemeDelimiter + sqlDataReader.GetString(1) + text;
				}
				else
				{
					SPUrlZone zone = ((SPContext.Current != null && SPContext.Current.Site != null) ? SPContext.Current.Site.Zone : SPUrlZone.Default);
					Uri responseUri = m_wa.GetResponseUri(zone, text);
					path = responseUri.OriginalString;
				}
				SPSiteInfo sPSiteInfo = new SPSiteInfo();
				sPSiteInfo.WebApplicationId = m_wa.Id;
				sPSiteInfo.DatabaseId = sPContentDatabase.Id;
				sPSiteInfo.Path = path;
				sPSiteInfo.SiteId = sqlDataReader.GetGuid(0);
				sPSiteInfo.DiskQuota = (sqlDataReader.IsDBNull(4) ? 0 : sqlDataReader.GetInt64(4));
				sPSiteInfo.TemplateId = sqlDataReader.GetInt32(5);
				sPSiteInfo.SiteFlags = ((!sqlDataReader.IsDBNull(3)) ? ((uint)sqlDataReader.GetInt32(3)) : 0u);
				sPSiteInfo.DiskUsed = (sqlDataReader.IsDBNull(6) ? 0 : sqlDataReader.GetInt64(6));
				sPSiteInfo.TimeCreated = sqlDataReader.GetDateTime(7);
				sPSiteInfo.LastContentChange = sqlDataReader.GetDateTime(8);
				sPSiteInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(9) ? Guid.Empty : sqlDataReader.GetGuid(9));
				sPSiteInfo.PlatformVersion = (sqlDataReader.IsDBNull(10) ? string.Empty : sqlDataReader.GetString(10));
				sPSiteInfo.DatabaseName = sPContentDatabase.Name;
				sPSiteInfo.HostHeaderIsSiteName = hostHeaderIsSiteName;
				try
				{
					sPSiteInfo.SiteOwnerLogin = (sqlDataReader.IsDBNull(11) ? string.Empty : sqlDataReader.GetString(11));
					bool flag = !sqlDataReader.IsDBNull(12) && !sqlDataReader.GetDataTypeName(12).Equals("varchar", StringComparison.OrdinalIgnoreCase);
					if (supportsGetOwnerAsBinary || flag)
					{
						byte[] systemId = (sqlDataReader.IsDBNull(12) ? null : sqlDataReader.GetSqlBinary(12).Value);
						sPSiteInfo.SiteOwnerSystemUserKey = SPUser.GetUserKeyFromSystemId(sPSiteInfo.SiteOwnerLogin, systemId, convertNonWindowsAccount: true);
					}
					else
					{
						sPSiteInfo.SiteOwnerSystemUserKey = (sqlDataReader.IsDBNull(12) ? string.Empty : sqlDataReader.GetString(12));
					}
					if (supportsAuditSettings)
					{
						sPSiteInfo.AuditFlags = ((!sqlDataReader.IsDBNull(13)) ? sqlDataReader.GetInt32(13) : 0);
					}
					sPSiteInfo.TrimAuditLog = (sPSiteInfo.SiteFlags & 0x10000) == 65536;
					if (supportsGetSecondaryOwnerForSites)
					{
						sPSiteInfo.SiteSecondaryOwnerLogin = (sqlDataReader.IsDBNull(14) ? string.Empty : sqlDataReader.GetString(14));
						sPSiteInfo.SiteOwnerName = (sqlDataReader.IsDBNull(15) ? string.Empty : sqlDataReader.GetString(15));
						sPSiteInfo.SiteSecondaryOwnerName = (sqlDataReader.IsDBNull(16) ? string.Empty : sqlDataReader.GetString(16));
					}
					if (supportsGetResourceUsageAndDeletedSites)
					{
						sPSiteInfo.Locale = (sqlDataReader.IsDBNull(21) ? null : new CultureInfo(sqlDataReader.GetInt32(21)));
						int num = ((!sqlDataReader.IsDBNull(22)) ? sqlDataReader.GetInt16(22) : 0);
						if (num > 0)
						{
							sPSiteInfo.TimeZone = new SPTimeZone((ushort)num);
						}
						sPSiteInfo.DiskWarning = sqlDataReader.GetInt64(23);
						sPSiteInfo.CurrentResourceUsage = (sqlDataReader.IsDBNull(24) ? 0.0 : sqlDataReader.GetDouble(24));
						sPSiteInfo.UserCodeMaximumLevel = (sqlDataReader.IsDBNull(25) ? 0.0 : sqlDataReader.GetDouble(25));
						sPSiteInfo.UserCodeWarningLevel = (sqlDataReader.IsDBNull(26) ? 0.0 : sqlDataReader.GetDouble(26));
						sPSiteInfo.Title = (sqlDataReader.IsDBNull(27) ? string.Empty : sqlDataReader.GetString(27));
						sPSiteInfo.TimeDeleted = (sqlDataReader.IsDBNull(28) ? DateTime.MinValue : sqlDataReader.GetDateTime(28));
					}
					if (supportsNewStorageMetricsColumns)
					{
						sPSiteInfo.StorageMetrics.TotalSize = (sqlDataReader.IsDBNull(17) ? 0 : sqlDataReader.GetInt64(17));
						sPSiteInfo.StorageMetrics.LastModified = (sqlDataReader.IsDBNull(18) ? DateTime.MinValue : sqlDataReader.GetDateTime(18));
						sPSiteInfo.StorageMetrics.TotalFileStreamSize = (sqlDataReader.IsDBNull(19) ? 0 : sqlDataReader.GetInt64(19));
						sPSiteInfo.StorageMetrics.TotalFileCount = (sqlDataReader.IsDBNull(20) ? 0 : sqlDataReader.GetInt64(20));
					}
					if (supportsRecalculateThickets)
					{
						sPSiteInfo.SiteFlags2 = (SPSite.SiteFlags2Field)(sqlDataReader.IsDBNull(29) ? 0 : sqlDataReader.GetInt64(29));
					}
					else
					{
						sPSiteInfo.SiteFlags2 = SPSite.SiteFlags2Field.Invalid;
					}
					if (supportsGetSiteInfoRootWebLanguageAndProvisionConfig)
					{
						sPSiteInfo.Language = ((!sqlDataReader.IsDBNull(30)) ? ((uint)sqlDataReader.GetInt32(30)) : 0u);
						sPSiteInfo.Configuration = (short)((!sqlDataReader.IsDBNull(31)) ? sqlDataReader.GetInt16(31) : 0);
					}
					if (supportsGetSiteInfoLifeCycleFlagsAndDenyPermMask)
					{
						sPSiteInfo.LifeCycleFlags = (sqlDataReader.IsDBNull(32) ? (-1) : sqlDataReader.GetInt32(32));
						sPSiteInfo.DenyPermMask = (sqlDataReader.IsDBNull(33) ? 0 : sqlDataReader.GetInt64(33));
					}
					if (supportsGetSiteInfoSiteUrls)
					{
						sPSiteInfo.SiteUrls = (sqlDataReader.IsDBNull(34) ? string.Empty : sqlDataReader.GetString(34));
					}
					if (supportsGetGroupId)
					{
						sPSiteInfo.GroupId = (sqlDataReader.IsDBNull(35) ? Guid.Empty : sqlDataReader.GetGuid(35));
					}
					if (supportsIsProjectEnabled)
					{
						sPSiteInfo.IsProjectEnabled = !sqlDataReader.IsDBNull(36) && sqlDataReader.GetBoolean(36);
					}
					if (supportsSiteClassification)
					{
						sPSiteInfo.SiteClassification = (sqlDataReader.IsDBNull(37) ? string.Empty : sqlDataReader.GetString(37));
					}
					if (!SPKillSwitch.IsActivated(getSiteHubIdKillSwitch, "11/22/2017", "Get Site Hub Id Kill Switch"))
					{
						sPSiteInfo.HubSiteId = (sqlDataReader.IsDBNull(38) ? Guid.Empty : sqlDataReader.GetGuid(38));
					}
					if (supportsSiteOwnerEmail)
					{
						sPSiteInfo.SiteOwnerEmail = (sqlDataReader.IsDBNull(39) ? string.Empty : sqlDataReader.GetString(39));
						sPSiteInfo.SiteSecondaryOwnerEmail = (sqlDataReader.IsDBNull(40) ? string.Empty : sqlDataReader.GetString(40));
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(16871825u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Exception occurred when retrieving new SPSiteInfo properties: {0}", ex.ToString());
				}
				m_rgsi.Add(sPSiteInfo);
			}
		}
		ULS.SendTraceTag(36491457u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteInfo.QueryContentDatabase finished for database {0}", sPContentDatabase.Name);
		return m_rgsi.Count < CountLimit;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void Reset()
	{
		ResetPosition();
	}

	private void ClearBuffer()
	{
		m_rgsi.Clear();
		m_isi = 0;
		bDrainBuffer = false;
	}

	private void ResetPosition()
	{
		ClearBuffer();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual bool MoveNext()
	{
		m_isi++;
		if (bDrainBuffer)
		{
			ULS.SendTraceTag(19732509u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteInfoEnumerator.MoveNext: Draining buffer as ShouldContinue() returned false. m_isi: {0}, m_rgsi.count: {1}", m_isi, m_rgsi.Count);
			return m_isi < m_rgsi.Count;
		}
		if (NeedMore())
		{
			FillBuffer();
		}
		return !NeedMore();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IDisposable.Dispose()
	{
	}
}
