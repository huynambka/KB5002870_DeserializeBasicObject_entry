using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009E6 RID: 2534
	internal class SPSiteInfoEnumerator : IEnumerator<SPSiteInfo>, IDisposable, IEnumerator
	{
		// Token: 0x060069FF RID: 27135 RVA: 0x003202FC File Offset: 0x0031E4FC
		private void PrepForPathFiltering(string pathFilter, bool isPathFilterExact, ref Uri uriPathFilter, ref SPHostHeaderSiteUriScheme? uriSchemePathFilter, ref bool? bHostHeaderPathFilter, ref string strPathFilterPathLike, ref string strPathFilterFullUrlLike)
		{
			if (!string.IsNullOrEmpty(pathFilter))
			{
				uriPathFilter = new Uri(pathFilter);
				if (!uriPathFilter.IsAbsoluteUri)
				{
					throw new ArgumentException(WebPartPageResource.GetString("AbsoluteUriRequired"), "PathFilter");
				}
				uriSchemePathFilter = new SPHostHeaderSiteUriScheme?(SPHostHeaderSiteUri.SchemeFromUri(uriPathFilter));
				Uri uri = new Uri(uriPathFilter, new Uri("/", UriKind.Relative));
				if (SPFarm.Local == null)
				{
					throw new InvalidOperationException(SPResource.GetString("OperationInvalidInRemoteFarm", new object[0]));
				}
				SPAlternateUrl spalternateUrl;
				ISPSiteLookupInfo ispsiteLookupInfo;
				bool flag;
				SPWebApplication spwebApplication = SPWebApplication.Lookup(SPFarm.Local, uri, false, out spalternateUrl, out ispsiteLookupInfo, out flag);
				bHostHeaderPathFilter = new bool?(spwebApplication == null || ispsiteLookupInfo != null);
				if (bHostHeaderPathFilter.Value)
				{
					strPathFilterPathLike = SPSite.GetHostHeaderLookupKey(uriPathFilter, this.m_wa.Farm);
				}
				else if (SPKillSwitch.IsActivated(SPSiteInfoEnumerator.s_UseUnescapedUrlKillSwitch, "7/7/2016", "UseUnescapedUrlKillSwitchLabel"))
				{
					strPathFilterPathLike = uriPathFilter.AbsolutePath;
				}
				else
				{
					strPathFilterPathLike = uriPathFilter.LocalPath;
				}
				if (SPKillSwitch.IsActivated(SPSiteInfoEnumerator.s_UseUnescapedUrlKillSwitch, "7/7/2016", "UseUnescapedUrlKillSwitchLabel"))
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

		// Token: 0x06006A00 RID: 27136 RVA: 0x003204B8 File Offset: 0x0031E6B8
		internal SPSiteInfoEnumerator(SPSiteQuery query)
		{
			this.CountLimit = Convert.ToInt32(query.PageSize);
			this.m_query = query;
			this.m_wa = ((query.WebApplication != null) ? query.WebApplication : query.ContentDatabase.WebApplication);
			this.PrepForPathFiltering(this.m_query.PathFilter, this.m_query.IsPathFilterExact, ref this.m_uriPathFilter, ref this.m_uriSchemePathFilter, ref this.m_bHostHeaderPathFilter, ref this.m_strPathFilterPathLike, ref this.m_strPathFilterFullUrlLike);
			this.PrepForPathFiltering(this.m_query.ExcludePathFilter, false, ref this.m_uriExcludePathFilter, ref this.m_uriSchemeExcludePathFilter, ref this.m_bHostHeaderExcludePathFilter, ref this.m_strExcludePathFilterPathLike, ref this.m_strExcludePathFilterFullUrlLike);
			this.m_rgsi = new List<SPSiteInfo>();
			this.ResetPosition();
		}

		// Token: 0x06006A01 RID: 27137 RVA: 0x00320585 File Offset: 0x0031E785
		private bool NeedMore()
		{
			return this.m_isi >= this.m_rgsi.Count;
		}

		// Token: 0x06006A02 RID: 27138 RVA: 0x003205A0 File Offset: 0x0031E7A0
		private void FillBuffer()
		{
			ULS.SendTraceTag(36491424U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPSiteInfo.FillBuffer starting");
			Guid guid;
			Guid guid2;
			if (this.m_rgsi.Count == 0)
			{
				guid = this.m_query.DatabaseIdStart;
				guid2 = this.m_query.SiteIdStart;
			}
			else
			{
				SPSiteInfo spsiteInfo = this.m_rgsi[this.m_rgsi.Count - 1];
				guid = spsiteInfo.DatabaseId;
				guid2 = spsiteInfo.SiteId;
			}
			this.ClearBuffer();
			List<Guid> list;
			if (this.m_query.ContentDatabase != null)
			{
				list = new List<Guid>();
				list.Add(this.m_query.ContentDatabase.Id);
			}
			else
			{
				bool flag = this.m_query.IsDeleted == null || this.m_query.IsDeleted == true;
				list = this.m_wa.Farm.ConfigurationDatabase.GetSiteInfoDatabases(this.m_wa, this.m_strPathFilterPathLike, this.m_query.SiteSubscriptionId, this.m_bHostHeaderPathFilter, this.m_uriSchemePathFilter, guid, guid2, flag, this.m_strExcludePathFilterPathLike, this.m_bHostHeaderExcludePathFilter, this.m_uriSchemeExcludePathFilter);
				ULS.SendTraceTag(19257364U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteInfo.FillBuffer: GetSiteInfoDatabases returned {0} DBs. Called with strPathFilterPathLike: {1}, SiteSubscriptionId: {2}, HostHeaderPathFilter: {3}, uriSchemePathFilter: {4}, dbIdStart: {5}, siteIdStart: {6}, bIncludeDeletedSites: {7}, strExcludePathFilterPathLike: {8}, HostHeaderExcludePathFilter: {9}, uriSchemeExcludePathFilter: {10}", new object[]
				{
					list.Count,
					this.m_strPathFilterPathLike,
					this.m_query.SiteSubscriptionId,
					this.m_bHostHeaderPathFilter,
					this.m_uriSchemePathFilter,
					guid,
					guid2,
					flag,
					this.m_strExcludePathFilterPathLike,
					this.m_bHostHeaderExcludePathFilter,
					this.m_uriSchemeExcludePathFilter
				});
			}
			foreach (Guid guid3 in list)
			{
				if (!this.QueryContentDatabase(guid3, (guid3 == guid) ? guid2 : Guid.Empty))
				{
					ULS.SendTraceTag(36491425U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPSiteInfo.FillBuffer finished");
					break;
				}
				if (!this.m_query.ShouldContinue())
				{
					if (this.m_rgsi.Count > 0)
					{
						this.m_query.DatabaseIdRestart = this.m_rgsi[this.m_rgsi.Count - 1].DatabaseId;
						this.m_query.SiteIdRestart = this.m_rgsi[this.m_rgsi.Count - 1].SiteId;
					}
					else
					{
						this.m_query.DatabaseIdRestart = guid3;
						this.m_query.SiteIdRestart = new Guid("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF");
					}
					ULS.SendTraceTag(19732508U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteInfoEnumerator.FillBuffer: SPSiteQuery.ShouldContinue returned false; FillBuffer retrieved {0} sites; setting DatabaseIdRestart: {1}, SiteIdRestart: {2}", new object[]
					{
						this.m_rgsi.Count,
						this.m_query.DatabaseIdRestart,
						this.m_query.SiteIdRestart
					});
					this.bDrainBuffer = true;
					ULS.SendTraceTag(36491426U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPSiteInfo.FillBuffer finished");
					break;
				}
				ULS.SendTraceTag(36491427U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPSiteInfo.FillBuffer finished");
			}
		}

		// Token: 0x06006A03 RID: 27139 RVA: 0x00320934 File Offset: 0x0031EB34
		private bool QueryContentDatabase(Guid dbId, Guid siteIdStart)
		{
			ULS.SendTraceTag(36491456U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteInfo.QueryContentDatabase started");
			SPContentDatabase spcontentDatabase = (SPContentDatabase)SPFarm.Local.GetObject(dbId);
			if (spcontentDatabase == null)
			{
				ULS.SendTraceTag(3552148U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Database Id = {0} cannot be located.", new object[] { dbId.ToString() });
				return true;
			}
			ULS.SendTraceTag(19257365U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteInfo.QueryContentDatabase: proc_GetSiteInfo called for db (name: {0}, id: {1}) with SiteSubscriptionId: {2}, UseHostHeader: {3}, HostHeader: {4}, FullUrlLike: {5}, TemplateId: {6}", new object[]
			{
				spcontentDatabase.Name,
				spcontentDatabase.Id,
				this.m_query.SiteSubscriptionId,
				this.m_bHostHeaderPathFilter != null,
				(this.m_bHostHeaderPathFilter != null && this.m_bHostHeaderPathFilter.Value) ? this.m_uriPathFilter.Host : string.Empty,
				this.m_strPathFilterFullUrlLike,
				this.m_query.TemplateId
			});
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSiteInfo(this.m_query.SiteSubscriptionId, (this.m_bHostHeaderPathFilter != null && this.m_bHostHeaderPathFilter.Value) ? this.m_uriPathFilter.Host : null, new bool?(this.m_bHostHeaderPathFilter != null), (this.m_uriSchemePathFilter != null) ? new bool?(this.m_uriSchemePathFilter.Value == SPHostHeaderSiteUriScheme.Https) : null, this.m_strPathFilterFullUrlLike, new Guid?(siteIdStart), this.m_query.TemplateId, new int?(this.CountLimit), null, (this.m_query.SiteFlags != (SPSite.BitField)4294967295U) ? new int?((int)this.m_query.SiteFlags) : null, (this.m_query.SiteFlags2 != SPSite.SiteFlags2Field.Invalid) ? new long?((long)this.m_query.SiteFlags2) : null, (this.m_query.NotSiteFlags != (SPSite.BitField)4294967295U) ? new int?((int)this.m_query.NotSiteFlags) : null, (this.m_query.NotSiteFlags2 != SPSite.SiteFlags2Field.Invalid) ? new long?((long)this.m_query.NotSiteFlags2) : null, this.m_query.ProvisionConfigId, (this.m_bHostHeaderExcludePathFilter != null && this.m_bHostHeaderExcludePathFilter.Value) ? this.m_uriExcludePathFilter.Host : null, new bool?(this.m_bHostHeaderExcludePathFilter != null), (this.m_uriSchemeExcludePathFilter != null) ? new bool?(this.m_uriSchemeExcludePathFilter.Value == SPHostHeaderSiteUriScheme.Https) : null, this.m_strExcludePathFilterFullUrlLike))
			{
				if (spcontentDatabase.SupportsGetResourceUsageAndDeletedSites)
				{
					SqlParameter sqlParameter = spsqlCommand.Parameters.Add("@IsDeleted", SqlDbType.Bit);
					DbParameter dbParameter = sqlParameter;
					bool? isDeleted = this.m_query.IsDeleted;
					dbParameter.Value = ((isDeleted != null) ? isDeleted.GetValueOrDefault() : DBNull.Value);
				}
				if (!spcontentDatabase.SupportsRecalculateThickets)
				{
					if (spsqlCommand.Parameters.Contains("@SiteFlags"))
					{
						spsqlCommand.Parameters.RemoveAt("@SiteFlags");
					}
					if (spsqlCommand.Parameters.Contains("@SiteFlags2"))
					{
						spsqlCommand.Parameters.RemoveAt("@SiteFlags2");
					}
					if (spsqlCommand.Parameters.Contains("@NotSiteFlags"))
					{
						spsqlCommand.Parameters.RemoveAt("@NotSiteFlags");
					}
					if (spsqlCommand.Parameters.Contains("@NotSiteFlags2"))
					{
						spsqlCommand.Parameters.RemoveAt("@NotSiteFlags2");
					}
				}
				if (!spcontentDatabase.SupportsQueryingByProvisionConfigId && spsqlCommand.Parameters.Contains("@ProvisionConfigId"))
				{
					spsqlCommand.Parameters.RemoveAt("@ProvisionConfigId");
				}
				if (!spcontentDatabase.SupportsExcludePathFilterInGetSiteInfo)
				{
					if (spsqlCommand.Parameters.Contains("@HostHeaderForExcludeFullUrlLike"))
					{
						spsqlCommand.Parameters.RemoveAt("@HostHeaderForExcludeFullUrlLike");
					}
					if (spsqlCommand.Parameters.Contains("@UseHostHeaderForExcludeFullUrlLike"))
					{
						spsqlCommand.Parameters.RemoveAt("@UseHostHeaderForExcludeFullUrlLike");
					}
					if (spsqlCommand.Parameters.Contains("@IsHttpsExcludePathFilter"))
					{
						spsqlCommand.Parameters.RemoveAt("@IsHttpsExcludePathFilter");
					}
					if (spsqlCommand.Parameters.Contains("@ExcludeFullUrlLike"))
					{
						spsqlCommand.Parameters.RemoveAt("@ExcludeFullUrlLike");
					}
				}
				bool supportsGetOwnerAsBinary = spcontentDatabase.SupportsGetOwnerAsBinary;
				bool supportsAuditSettings = spcontentDatabase.SupportsAuditSettings;
				bool supportsGetSecondaryOwnerForSites = spcontentDatabase.SupportsGetSecondaryOwnerForSites;
				bool supportsGetResourceUsageAndDeletedSites = spcontentDatabase.SupportsGetResourceUsageAndDeletedSites;
				bool supportsNewStorageMetricsColumns = spcontentDatabase.SupportsNewStorageMetricsColumns;
				bool supportsRecalculateThickets = spcontentDatabase.SupportsRecalculateThickets;
				bool supportsIsProjectEnabled = spcontentDatabase.SupportsIsProjectEnabled;
				bool supportsGetSiteInfoRootWebLanguageAndProvisionConfig = spcontentDatabase.SupportsGetSiteInfoRootWebLanguageAndProvisionConfig;
				bool supportsGetSiteInfoLifeCycleFlagsAndDenyPermMask = spcontentDatabase.SupportsGetSiteInfoLifeCycleFlagsAndDenyPermMask;
				bool supportsGetSiteInfoSiteUrls = spcontentDatabase.SupportsGetSiteInfoSiteUrls;
				bool supportsGetGroupId = spcontentDatabase.SupportsGetGroupId;
				bool supportsSiteOwnerEmail = spcontentDatabase.SupportsSiteOwnerEmail;
				bool supportsSiteClassification = spcontentDatabase.SupportsSiteClassification;
				SqlSession sqlSession;
				if (this.m_query.ReadOnlyIntent)
				{
					sqlSession = spcontentDatabase.ReadOnlyIntentSqlSession;
				}
				else
				{
					sqlSession = spcontentDatabase.SqlSession;
				}
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						bool flag = false;
						string text = "/" + sqlDataReader.GetString(2);
						string text2;
						if (!sqlDataReader.IsDBNull(1))
						{
							flag = true;
							uint @int = (uint)sqlDataReader.GetInt32(3);
							SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromSiteFlags(@int);
							string schemeString = SPHostHeaderSiteUri.GetSchemeString(sphostHeaderSiteUriScheme);
							text2 = schemeString + Uri.SchemeDelimiter + sqlDataReader.GetString(1) + text;
						}
						else
						{
							SPUrlZone spurlZone;
							if (SPContext.Current != null && SPContext.Current.Site != null)
							{
								spurlZone = SPContext.Current.Site.Zone;
							}
							else
							{
								spurlZone = SPUrlZone.Default;
							}
							Uri responseUri = this.m_wa.GetResponseUri(spurlZone, text);
							text2 = responseUri.OriginalString;
						}
						SPSiteInfo spsiteInfo = new SPSiteInfo();
						spsiteInfo.WebApplicationId = this.m_wa.Id;
						spsiteInfo.DatabaseId = spcontentDatabase.Id;
						spsiteInfo.Path = text2;
						spsiteInfo.SiteId = sqlDataReader.GetGuid(0);
						spsiteInfo.DiskQuota = (sqlDataReader.IsDBNull(4) ? 0L : sqlDataReader.GetInt64(4));
						spsiteInfo.TemplateId = sqlDataReader.GetInt32(5);
						spsiteInfo.SiteFlags = (uint)(sqlDataReader.IsDBNull(3) ? 0 : sqlDataReader.GetInt32(3));
						spsiteInfo.DiskUsed = (sqlDataReader.IsDBNull(6) ? 0L : sqlDataReader.GetInt64(6));
						spsiteInfo.TimeCreated = sqlDataReader.GetDateTime(7);
						spsiteInfo.LastContentChange = sqlDataReader.GetDateTime(8);
						spsiteInfo.SiteSubscriptionId = (sqlDataReader.IsDBNull(9) ? Guid.Empty : sqlDataReader.GetGuid(9));
						spsiteInfo.PlatformVersion = (sqlDataReader.IsDBNull(10) ? string.Empty : sqlDataReader.GetString(10));
						spsiteInfo.DatabaseName = spcontentDatabase.Name;
						spsiteInfo.HostHeaderIsSiteName = flag;
						try
						{
							spsiteInfo.SiteOwnerLogin = (sqlDataReader.IsDBNull(11) ? string.Empty : sqlDataReader.GetString(11));
							bool flag2 = !sqlDataReader.IsDBNull(12) && !sqlDataReader.GetDataTypeName(12).Equals("varchar", StringComparison.OrdinalIgnoreCase);
							if (supportsGetOwnerAsBinary || flag2)
							{
								byte[] array = (sqlDataReader.IsDBNull(12) ? null : sqlDataReader.GetSqlBinary(12).Value);
								spsiteInfo.SiteOwnerSystemUserKey = SPUser.GetUserKeyFromSystemId(spsiteInfo.SiteOwnerLogin, array, true);
							}
							else
							{
								spsiteInfo.SiteOwnerSystemUserKey = (sqlDataReader.IsDBNull(12) ? string.Empty : sqlDataReader.GetString(12));
							}
							if (supportsAuditSettings)
							{
								spsiteInfo.AuditFlags = (sqlDataReader.IsDBNull(13) ? 0 : sqlDataReader.GetInt32(13));
							}
							spsiteInfo.TrimAuditLog = (spsiteInfo.SiteFlags & 65536U) == 65536U;
							if (supportsGetSecondaryOwnerForSites)
							{
								spsiteInfo.SiteSecondaryOwnerLogin = (sqlDataReader.IsDBNull(14) ? string.Empty : sqlDataReader.GetString(14));
								spsiteInfo.SiteOwnerName = (sqlDataReader.IsDBNull(15) ? string.Empty : sqlDataReader.GetString(15));
								spsiteInfo.SiteSecondaryOwnerName = (sqlDataReader.IsDBNull(16) ? string.Empty : sqlDataReader.GetString(16));
							}
							if (supportsGetResourceUsageAndDeletedSites)
							{
								spsiteInfo.Locale = (sqlDataReader.IsDBNull(21) ? null : new CultureInfo(sqlDataReader.GetInt32(21)));
								int num = (int)(sqlDataReader.IsDBNull(22) ? 0 : sqlDataReader.GetInt16(22));
								if (num > 0)
								{
									spsiteInfo.TimeZone = new SPTimeZone((ushort)num);
								}
								spsiteInfo.DiskWarning = sqlDataReader.GetInt64(23);
								spsiteInfo.CurrentResourceUsage = (sqlDataReader.IsDBNull(24) ? 0.0 : sqlDataReader.GetDouble(24));
								spsiteInfo.UserCodeMaximumLevel = (sqlDataReader.IsDBNull(25) ? 0.0 : sqlDataReader.GetDouble(25));
								spsiteInfo.UserCodeWarningLevel = (sqlDataReader.IsDBNull(26) ? 0.0 : sqlDataReader.GetDouble(26));
								spsiteInfo.Title = (sqlDataReader.IsDBNull(27) ? string.Empty : sqlDataReader.GetString(27));
								spsiteInfo.TimeDeleted = (sqlDataReader.IsDBNull(28) ? DateTime.MinValue : sqlDataReader.GetDateTime(28));
							}
							if (supportsNewStorageMetricsColumns)
							{
								spsiteInfo.StorageMetrics.TotalSize = (sqlDataReader.IsDBNull(17) ? 0L : sqlDataReader.GetInt64(17));
								spsiteInfo.StorageMetrics.LastModified = (sqlDataReader.IsDBNull(18) ? DateTime.MinValue : sqlDataReader.GetDateTime(18));
								spsiteInfo.StorageMetrics.TotalFileStreamSize = (sqlDataReader.IsDBNull(19) ? 0L : sqlDataReader.GetInt64(19));
								spsiteInfo.StorageMetrics.TotalFileCount = (sqlDataReader.IsDBNull(20) ? 0L : sqlDataReader.GetInt64(20));
							}
							if (supportsRecalculateThickets)
							{
								spsiteInfo.SiteFlags2 = (SPSite.SiteFlags2Field)(sqlDataReader.IsDBNull(29) ? 0L : sqlDataReader.GetInt64(29));
							}
							else
							{
								spsiteInfo.SiteFlags2 = SPSite.SiteFlags2Field.Invalid;
							}
							if (supportsGetSiteInfoRootWebLanguageAndProvisionConfig)
							{
								spsiteInfo.Language = (uint)(sqlDataReader.IsDBNull(30) ? 0 : sqlDataReader.GetInt32(30));
								spsiteInfo.Configuration = (sqlDataReader.IsDBNull(31) ? 0 : sqlDataReader.GetInt16(31));
							}
							if (supportsGetSiteInfoLifeCycleFlagsAndDenyPermMask)
							{
								spsiteInfo.LifeCycleFlags = (sqlDataReader.IsDBNull(32) ? (-1) : sqlDataReader.GetInt32(32));
								spsiteInfo.DenyPermMask = (sqlDataReader.IsDBNull(33) ? 0L : sqlDataReader.GetInt64(33));
							}
							if (supportsGetSiteInfoSiteUrls)
							{
								spsiteInfo.SiteUrls = (sqlDataReader.IsDBNull(34) ? string.Empty : sqlDataReader.GetString(34));
							}
							if (supportsGetGroupId)
							{
								spsiteInfo.GroupId = (sqlDataReader.IsDBNull(35) ? Guid.Empty : sqlDataReader.GetGuid(35));
							}
							if (supportsIsProjectEnabled)
							{
								spsiteInfo.IsProjectEnabled = !sqlDataReader.IsDBNull(36) && sqlDataReader.GetBoolean(36);
							}
							if (supportsSiteClassification)
							{
								spsiteInfo.SiteClassification = (sqlDataReader.IsDBNull(37) ? string.Empty : sqlDataReader.GetString(37));
							}
							if (!SPKillSwitch.IsActivated(SPSiteInfoEnumerator.getSiteHubIdKillSwitch, "11/22/2017", "Get Site Hub Id Kill Switch"))
							{
								spsiteInfo.HubSiteId = (sqlDataReader.IsDBNull(38) ? Guid.Empty : sqlDataReader.GetGuid(38));
							}
							if (supportsSiteOwnerEmail)
							{
								spsiteInfo.SiteOwnerEmail = (sqlDataReader.IsDBNull(39) ? string.Empty : sqlDataReader.GetString(39));
								spsiteInfo.SiteSecondaryOwnerEmail = (sqlDataReader.IsDBNull(40) ? string.Empty : sqlDataReader.GetString(40));
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(16871825U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Exception occurred when retrieving new SPSiteInfo properties: {0}", new object[] { ex.ToString() });
						}
						this.m_rgsi.Add(spsiteInfo);
					}
				}
			}
			ULS.SendTraceTag(36491457U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteInfo.QueryContentDatabase finished for database {0}", new object[] { spcontentDatabase.Name });
			return this.m_rgsi.Count < this.CountLimit;
		}

		// Token: 0x06006A04 RID: 27140 RVA: 0x003215BC File Offset: 0x0031F7BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void Reset()
		{
			this.ResetPosition();
		}

		// Token: 0x06006A05 RID: 27141 RVA: 0x003215C4 File Offset: 0x0031F7C4
		private void ClearBuffer()
		{
			this.m_rgsi.Clear();
			this.m_isi = 0;
			this.bDrainBuffer = false;
		}

		// Token: 0x06006A06 RID: 27142 RVA: 0x003215DF File Offset: 0x0031F7DF
		private void ResetPosition()
		{
			this.ClearBuffer();
		}

		// Token: 0x06006A07 RID: 27143 RVA: 0x003215E8 File Offset: 0x0031F7E8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual bool MoveNext()
		{
			this.m_isi++;
			if (this.bDrainBuffer)
			{
				ULS.SendTraceTag(19732509U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteInfoEnumerator.MoveNext: Draining buffer as ShouldContinue() returned false. m_isi: {0}, m_rgsi.count: {1}", new object[]
				{
					this.m_isi,
					this.m_rgsi.Count
				});
				return this.m_isi < this.m_rgsi.Count;
			}
			if (this.NeedMore())
			{
				this.FillBuffer();
			}
			return !this.NeedMore();
		}

		// Token: 0x17001E10 RID: 7696
		// (get) Token: 0x06006A08 RID: 27144 RVA: 0x00321675 File Offset: 0x0031F875
		public virtual SPSiteInfo Current
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_rgsi[this.m_isi];
			}
		}

		// Token: 0x17001E11 RID: 7697
		// (get) Token: 0x06006A09 RID: 27145 RVA: 0x00321688 File Offset: 0x0031F888
		object IEnumerator.Current
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06006A0A RID: 27146 RVA: 0x00321690 File Offset: 0x0031F890
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		void IDisposable.Dispose()
		{
		}

		// Token: 0x04003E6C RID: 15980
		private SPSiteQuery m_query;

		// Token: 0x04003E6D RID: 15981
		private SPWebApplication m_wa;

		// Token: 0x04003E6E RID: 15982
		private List<SPSiteInfo> m_rgsi;

		// Token: 0x04003E6F RID: 15983
		private int m_isi;

		// Token: 0x04003E70 RID: 15984
		private int CountLimit;

		// Token: 0x04003E71 RID: 15985
		private Uri m_uriPathFilter;

		// Token: 0x04003E72 RID: 15986
		private bool? m_bHostHeaderPathFilter;

		// Token: 0x04003E73 RID: 15987
		private Uri m_uriExcludePathFilter;

		// Token: 0x04003E74 RID: 15988
		private bool? m_bHostHeaderExcludePathFilter;

		// Token: 0x04003E75 RID: 15989
		private bool bDrainBuffer;

		// Token: 0x04003E76 RID: 15990
		private string m_strPathFilterPathLike;

		// Token: 0x04003E77 RID: 15991
		private string m_strPathFilterFullUrlLike;

		// Token: 0x04003E78 RID: 15992
		private string m_strExcludePathFilterPathLike;

		// Token: 0x04003E79 RID: 15993
		private string m_strExcludePathFilterFullUrlLike;

		// Token: 0x04003E7A RID: 15994
		private SPHostHeaderSiteUriScheme? m_uriSchemePathFilter;

		// Token: 0x04003E7B RID: 15995
		private SPHostHeaderSiteUriScheme? m_uriSchemeExcludePathFilter;

		// Token: 0x04003E7C RID: 15996
		private static readonly Guid s_UseUnescapedUrlKillSwitch = new Guid("5f519e5c-12a2-4e1c-968c-3bcca60d48f1");

		// Token: 0x04003E7D RID: 15997
		private static readonly Guid getSiteHubIdKillSwitch = new Guid("A1CBEE44-79C3-41B5-BD8D-40F579D82F21");

		// Token: 0x020009E7 RID: 2535
		private enum SiteInfoFields
		{
			// Token: 0x04003E7F RID: 15999
			Min,
			// Token: 0x04003E80 RID: 16000
			SiteId = 0,
			// Token: 0x04003E81 RID: 16001
			HostHeader,
			// Token: 0x04003E82 RID: 16002
			ServerRelativeUrl,
			// Token: 0x04003E83 RID: 16003
			SiteFlags,
			// Token: 0x04003E84 RID: 16004
			DiskQuota,
			// Token: 0x04003E85 RID: 16005
			TemplateId,
			// Token: 0x04003E86 RID: 16006
			DiskUsed,
			// Token: 0x04003E87 RID: 16007
			TimeCreated,
			// Token: 0x04003E88 RID: 16008
			LastContentChange,
			// Token: 0x04003E89 RID: 16009
			SiteSubscriptionId,
			// Token: 0x04003E8A RID: 16010
			PlatformVersion,
			// Token: 0x04003E8B RID: 16011
			SiteOwnerLogin,
			// Token: 0x04003E8C RID: 16012
			SiteOwnerSystemUserKey,
			// Token: 0x04003E8D RID: 16013
			AuditFlags,
			// Token: 0x04003E8E RID: 16014
			SiteSecondaryOwnerLogin,
			// Token: 0x04003E8F RID: 16015
			SiteOwnerName,
			// Token: 0x04003E90 RID: 16016
			SiteSecondaryOwnerName,
			// Token: 0x04003E91 RID: 16017
			StorageMetricsTotalSize,
			// Token: 0x04003E92 RID: 16018
			StorageMetricsLastModified,
			// Token: 0x04003E93 RID: 16019
			StorageMetricsDocSize,
			// Token: 0x04003E94 RID: 16020
			StorageMetricsDocCount,
			// Token: 0x04003E95 RID: 16021
			Locale,
			// Token: 0x04003E96 RID: 16022
			TimeZone,
			// Token: 0x04003E97 RID: 16023
			DiskWarning,
			// Token: 0x04003E98 RID: 16024
			CurrentResourceUsage,
			// Token: 0x04003E99 RID: 16025
			ResourceUsageMaximum,
			// Token: 0x04003E9A RID: 16026
			ResourceUsageWarning,
			// Token: 0x04003E9B RID: 16027
			Title,
			// Token: 0x04003E9C RID: 16028
			DeletionTime,
			// Token: 0x04003E9D RID: 16029
			SiteFlags2,
			// Token: 0x04003E9E RID: 16030
			Language,
			// Token: 0x04003E9F RID: 16031
			ProvisionConfig,
			// Token: 0x04003EA0 RID: 16032
			LifeCycleFlags,
			// Token: 0x04003EA1 RID: 16033
			DenyPermMask,
			// Token: 0x04003EA2 RID: 16034
			SiteUrls,
			// Token: 0x04003EA3 RID: 16035
			GroupId,
			// Token: 0x04003EA4 RID: 16036
			IsProjectEnabled,
			// Token: 0x04003EA5 RID: 16037
			SiteClassification,
			// Token: 0x04003EA6 RID: 16038
			HubSiteId,
			// Token: 0x04003EA7 RID: 16039
			SiteOwnerEmail,
			// Token: 0x04003EA8 RID: 16040
			SiteSecondaryOwnerEmail,
			// Token: 0x04003EA9 RID: 16041
			Max
		}
	}
}
