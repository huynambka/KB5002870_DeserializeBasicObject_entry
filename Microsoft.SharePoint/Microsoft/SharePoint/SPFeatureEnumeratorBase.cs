using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013D2 RID: 5074
	internal class SPFeatureEnumeratorBase : IDisposable
	{
		// Token: 0x17003D53 RID: 15699
		// (get) Token: 0x0600CAD4 RID: 51924 RVA: 0x0051393C File Offset: 0x00511B3C
		internal SPWebApplication CurrentWebApplication
		{
			get
			{
				return this.m_webApp;
			}
		}

		// Token: 0x17003D54 RID: 15700
		// (get) Token: 0x0600CAD5 RID: 51925 RVA: 0x00513944 File Offset: 0x00511B44
		// (set) Token: 0x0600CAD6 RID: 51926 RVA: 0x0051394C File Offset: 0x00511B4C
		internal SPSite CurrentSite
		{
			get
			{
				return this.m_currentSite;
			}
			set
			{
				this.m_currentSite = value;
				this.m_webApp = ((this.m_currentSite == null) ? null : this.m_currentSite.WebApplication);
			}
		}

		// Token: 0x17003D55 RID: 15701
		// (get) Token: 0x0600CAD7 RID: 51927 RVA: 0x00513971 File Offset: 0x00511B71
		internal SPWeb CurrentWeb
		{
			get
			{
				return this.m_currentWeb;
			}
		}

		// Token: 0x17003D56 RID: 15702
		// (get) Token: 0x0600CAD8 RID: 51928 RVA: 0x0051397C File Offset: 0x00511B7C
		protected internal Dictionary<Guid, int> PlatformFeatures
		{
			get
			{
				if (SPFeatureEnumeratorBase.s_platformFeatures == null)
				{
					SPFeatureEnumeratorBase.s_platformFeatures = new Dictionary<Guid, int>(56)
					{
						{
							FeatureIds.Fields,
							0
						},
						{
							FeatureIds.ContentTypes,
							1
						},
						{
							FeatureIds.MobilityRedirect,
							2
						},
						{
							FeatureIds.AnnouncementsList,
							3
						},
						{
							FeatureIds.ContactsList,
							4
						},
						{
							FeatureIds.CustomList,
							5
						},
						{
							FeatureIds.DataSourceLibrary,
							6
						},
						{
							FeatureIds.DiscussionsList,
							7
						},
						{
							FeatureIds.DocumentLibrary,
							8
						},
						{
							FeatureIds.EventsList,
							9
						},
						{
							FeatureIds.GanttTasksList,
							10
						},
						{
							FeatureIds.GridList,
							11
						},
						{
							FeatureIds.IssuesList,
							12
						},
						{
							FeatureIds.LinksList,
							13
						},
						{
							FeatureIds.NoCodeWorkflowLibrary,
							14
						},
						{
							FeatureIds.PictureLibrary,
							15
						},
						{
							FeatureIds.SurveysList,
							16
						},
						{
							FeatureIds.TasksList,
							17
						},
						{
							FeatureIds.WebPageLibrary,
							18
						},
						{
							FeatureIds.WikiPageHomePage,
							19
						},
						{
							FeatureIds.WorkflowProcessList,
							20
						},
						{
							FeatureIds.WorkflowHistoryList,
							21
						},
						{
							FeatureIds.XmlFormLibrary,
							22
						},
						{
							FeatureIds.BasicWebParts,
							23
						},
						{
							FeatureIds.DataConnectionLibrary,
							24
						},
						{
							FeatureIds.HelpLibrary,
							25
						},
						{
							FeatureIds.SiteHelp,
							26
						},
						{
							FeatureIds.GBWWebParts,
							27
						},
						{
							FeatureIds.CallTrackList,
							28
						},
						{
							FeatureIds.CirculationList,
							29
						},
						{
							FeatureIds.FacilityList,
							30
						},
						{
							FeatureIds.HolidaysList,
							31
						},
						{
							FeatureIds.TimeCardList,
							32
						},
						{
							FeatureIds.WhereAboutsList,
							33
						},
						{
							FeatureIds.IMEDicList,
							34
						},
						{
							FeatureIds.TeamCollaboration,
							35
						},
						{
							FeatureIds.GroupWork,
							36
						},
						{
							FeatureIds.AdminLinks,
							37
						},
						{
							FeatureIds.ContentLightup,
							38
						},
						{
							FeatureIds.ContentTypeSettings,
							39
						},
						{
							FeatureIds.FCGroupsList,
							40
						},
						{
							FeatureIds.GBWProvision,
							41
						},
						{
							FeatureIds.MPSWebParts,
							42
						},
						{
							FeatureIds.ScheduleList,
							43
						},
						{
							FeatureIds.SiteSettings,
							44
						},
						{
							FeatureIds.TenantAdminBDC,
							45
						},
						{
							FeatureIds.TenantAdminBDCStapling,
							46
						},
						{
							FeatureIds.TenantAdminLinks,
							47
						},
						{
							FeatureIds.WhatsNewList,
							48
						},
						{
							FeatureIds.WikiWelcome,
							49
						},
						{
							FeatureIds.PhonePNSubscriber,
							50
						},
						{
							FeatureIds.SiteNotebook,
							51
						},
						{
							FeatureIds.HierarchyTasksList,
							52
						},
						{
							FeatureIds.AccessRequestsList,
							53
						},
						{
							FeatureIds.MBrowserRedirect,
							54
						},
						{
							FeatureIds.MBrowserRedirectStapling,
							55
						}
					};
				}
				return SPFeatureEnumeratorBase.s_platformFeatures;
			}
		}

		// Token: 0x17003D57 RID: 15703
		// (get) Token: 0x0600CAD9 RID: 51929 RVA: 0x00513C78 File Offset: 0x00511E78
		private string CalculateFeatureUpgradeOrder
		{
			get
			{
				if (SPFeatureEnumeratorBase.s_calculateFeatureUpgradeOrder == null)
				{
					StringBuilder stringBuilder = new StringBuilder(this.PlatformFeatures.Keys.Count * 62 + 35);
					stringBuilder.Append("CASE");
					foreach (Guid guid in this.PlatformFeatures.Keys)
					{
						stringBuilder.Append(" WHEN FeatureId='");
						stringBuilder.Append(guid.ToString("D"));
						stringBuilder.Append("' THEN ");
						stringBuilder.Append(this.PlatformFeatures[guid].ToString(CultureInfo.InvariantCulture));
					}
					stringBuilder.Append(" ELSE 1000 END AS UpgradeOrder ");
					SPFeatureEnumeratorBase.s_calculateFeatureUpgradeOrder = stringBuilder.ToString();
				}
				return SPFeatureEnumeratorBase.s_calculateFeatureUpgradeOrder;
			}
		}

		// Token: 0x0600CADA RID: 51930 RVA: 0x00513D64 File Offset: 0x00511F64
		protected internal IList<SPFeature> ReorderForUpgrade(SPFeatureCollection features)
		{
			if (features == null)
			{
				return null;
			}
			List<SPFeature> list = new List<SPFeature>(features.Count);
			if (features.Count == 0)
			{
				return list;
			}
			if (1 == features.Count)
			{
				foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)features))
				{
					list.Add(spfeature);
				}
				return list;
			}
			int count = this.PlatformFeatures.Keys.Count;
			int num = count;
			int num2 = 0;
			List<SPFeature> list2 = new List<SPFeature>(features.Count);
			SPFeature[] array = new SPFeature[count];
			foreach (SPFeature spfeature2 in ((IEnumerable<SPFeature>)features))
			{
				int num3;
				if (this.PlatformFeatures.TryGetValue(spfeature2.DefinitionId, out num3))
				{
					array[num3] = spfeature2;
					if (num3 < num)
					{
						num = num3;
					}
					if (num3 > num2)
					{
						num2 = num3;
					}
				}
				else
				{
					list2.Add(spfeature2);
				}
			}
			for (int i = num; i < num2 + 1; i++)
			{
				if (array[i] != null)
				{
					list.Add(array[i]);
				}
			}
			list.InsertRange(list.Count, list2);
			return list;
		}

		// Token: 0x0600CADB RID: 51931 RVA: 0x00513EA8 File Offset: 0x005120A8
		protected internal SPFeature FindFeatureById(IList<SPFeature> features, Guid id)
		{
			if (features != null)
			{
				foreach (SPFeature spfeature in features)
				{
					if (spfeature.DefinitionId == id)
					{
						return spfeature;
					}
				}
			}
			return null;
		}

		// Token: 0x0600CADC RID: 51932 RVA: 0x00513F04 File Offset: 0x00512104
		protected SPFeature FilterFeature(SPFeature feature, GetFeaturesState state)
		{
			if (feature != null)
			{
				if (state.FilterOnVersion && state.FeatureVersion != feature.Version)
				{
					return null;
				}
				if (feature.SolutionLevel != state.SolutionLevel)
				{
					return null;
				}
				if (state.FilterOnNeedsUpgrade)
				{
					bool flag = false;
					SPFeatureDefinition spfeatureDefinition = null;
					try
					{
						spfeatureDefinition = feature.Definition;
						if (null != spfeatureDefinition && feature.Version < spfeatureDefinition.Version)
						{
							flag = true;
						}
					}
					catch (Exception)
					{
						spfeatureDefinition = null;
					}
					if (null == spfeatureDefinition)
					{
						bool flag2;
						if (!SPFeatureEnumeratorBase.s_missingFeatureCache.TryGetValue(feature.DefinitionId, out flag2))
						{
							this.FlagFeatureAsMissing(feature.DefinitionId);
							throw new SPFeatureDefinitionMissingException(SPResource.GetString("FeatureDefinitionIdNotFound", new object[] { feature.DefinitionId.ToString() }));
						}
						return null;
					}
					else
					{
						bool flag2;
						if (SPFeatureEnumeratorBase.s_missingFeatureCache.TryGetValue(feature.DefinitionId, out flag2))
						{
							this.FlagFeatureAsFound(feature.DefinitionId);
						}
						if (state.NeedsUpgrade != flag)
						{
							feature = null;
						}
					}
				}
			}
			return feature;
		}

		// Token: 0x0600CADD RID: 51933 RVA: 0x00514018 File Offset: 0x00512218
		private void FlagFeatureAsMissing(Guid definitionId)
		{
			SPFeatureEnumeratorBase.s_missingFeatureCacheLock.AcquireWriterLock(-1);
			try
			{
				bool flag;
				if (!SPFeatureEnumeratorBase.s_missingFeatureCache.TryGetValue(definitionId, out flag))
				{
					SPFeatureEnumeratorBase.s_missingFeatureCache[definitionId] = true;
				}
			}
			finally
			{
				SPFeatureEnumeratorBase.s_missingFeatureCacheLock.ReleaseWriterLock();
			}
		}

		// Token: 0x0600CADE RID: 51934 RVA: 0x00514068 File Offset: 0x00512268
		private void FlagFeatureAsFound(Guid definitionId)
		{
			SPFeatureEnumeratorBase.s_missingFeatureCacheLock.AcquireWriterLock(-1);
			try
			{
				bool flag;
				if (SPFeatureEnumeratorBase.s_missingFeatureCache.TryGetValue(definitionId, out flag))
				{
					SPFeatureEnumeratorBase.s_missingFeatureCache.Remove(definitionId);
				}
			}
			finally
			{
				SPFeatureEnumeratorBase.s_missingFeatureCacheLock.ReleaseWriterLock();
			}
		}

		// Token: 0x0600CADF RID: 51935 RVA: 0x005140B8 File Offset: 0x005122B8
		protected SPChunkedDataReader GetNextRowset(GetFeaturesState state, SPContentDatabase contentDB, SPSite site, SPWeb parWeb, long pageNumber)
		{
			SqlDataReader sqlDataReader = null;
			SPChunkedDataReader spchunkedDataReader = new SPChunkedDataReader();
			SqlSession sqlSession = contentDB.SqlSession;
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				StringBuilder stringBuilder = new StringBuilder(350);
				if (pageNumber != -1L)
				{
					stringBuilder.Append("SELECT * FROM ( ");
				}
				if (SPFeatureScope.Site == state.FeatureScope)
				{
					stringBuilder.Append("SELECT SiteId, FeatureId, Version, SolutionId, SolutionWebId, SolutionLevel, Flags, ");
					if (pageNumber != -1L)
					{
						stringBuilder.Append(" ROW_NUMBER() OVER (ORDER BY SiteId, FeatureId, Version) as ROWNUMBERING, ");
					}
					stringBuilder.Append(this.CalculateFeatureUpgradeOrder);
					stringBuilder.Append("FROM Features ");
					stringBuilder.Append("CROSS APPLY TVF_AllSites_Id(Features.SiteId) as S ");
					stringBuilder.Append("WHERE WebId='00000000-0000-0000-0000-000000000000'");
				}
				else
				{
					if (SPFeatureScope.Web != state.FeatureScope)
					{
						throw new ArgumentOutOfRangeException("state");
					}
					stringBuilder.Append("SELECT Features.SiteId, Features.WebId, Features.FeatureId, Features.Version, Features.SolutionId, Features.SolutionWebId, Features.SolutionLevel, Features.Flags, ");
					if (pageNumber != -1L)
					{
						stringBuilder.Append(" ROW_NUMBER() OVER (ORDER BY Features.SiteId, AllWebs.FullUrl, FeatureId, Version) as ROWNUMBERING, ");
					}
					stringBuilder.Append(this.CalculateFeatureUpgradeOrder);
					stringBuilder.Append("FROM Features ");
					stringBuilder.Append("OUTER APPLY TVF_AllWebs_Id(Features.SiteId,Features.WebId) as AllWebs ");
					stringBuilder.Append("CROSS APPLY TVF_AllSites_Id(Features.SiteId) as S ");
					stringBuilder.Append("WHERE WebId<>'00000000-0000-0000-0000-000000000000' AND AllWebs.DeleteTransactionId = 0x");
					if (parWeb != null)
					{
						stringBuilder.Append(" AND Features.WebId='");
						stringBuilder.Append(parWeb.ID.ToString());
						stringBuilder.Append("'");
					}
				}
				stringBuilder.Append(" AND S.Deleted = 0");
				if (site != null)
				{
					stringBuilder.Append(" AND Features.SiteId='");
					stringBuilder.Append(site.ID.ToString());
					stringBuilder.Append("'");
				}
				if (state.FilterOnId)
				{
					stringBuilder.Append(" AND FeatureId='");
					stringBuilder.Append(state.FeatureId.ToString());
					stringBuilder.Append("'");
				}
				if (state.FilterOnVersion)
				{
					stringBuilder.Append(" AND Version='");
					stringBuilder.Append(state.FeatureVersion.ToString(4));
					stringBuilder.Append("'");
				}
				if (state.FilterOnSolution)
				{
					stringBuilder.Append(" AND SolutionId='");
					stringBuilder.Append(state.SolutionId.ToString());
					stringBuilder.Append("'");
					if (state.SolutionWebId != null)
					{
						stringBuilder.Append(" AND SolutionWebId='");
						stringBuilder.Append(state.SolutionWebId.ToString());
						stringBuilder.Append("'");
					}
					else
					{
						stringBuilder.Append(" AND SolutionWebId IS NULL");
					}
				}
				if (pageNumber != -1L)
				{
					long num = pageNumber * 500L;
					long num2 = num + 500L;
					stringBuilder.AppendFormat(" ) AS TBL WHERE ROWNUMBERING BETWEEN {0} AND {1} ", num, num2);
					ULS.SendTraceTag(7455171U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "SqlQueryForPagingDebug: " + stringBuilder.ToString());
				}
				else
				{
					if (SPFeatureScope.Site == state.FeatureScope)
					{
						stringBuilder.Append(" ORDER BY SiteId, UpgradeOrder, FeatureId, Version");
					}
					else
					{
						stringBuilder.Append(" ORDER BY Features.SiteId, AllWebs.FullUrl, UpgradeOrder, FeatureId, Version");
					}
					stringBuilder.Append(" OPTION (FORCE ORDER, LOOP JOIN)");
				}
				spsqlCommand.SetQuery(stringBuilder.ToString());
				sqlDataReader = sqlSession.ExecuteReader(spsqlCommand);
			}
			spchunkedDataReader.InitFromReader(sqlDataReader);
			sqlDataReader.Close();
			sqlDataReader = null;
			return spchunkedDataReader;
		}

		// Token: 0x0600CAE0 RID: 51936 RVA: 0x0051444C File Offset: 0x0051264C
		protected SPFeature GetNextFeatureFromRowset(GetFeaturesState state, SPChunkedDataReader reader, SPSite site)
		{
			SPFeature spfeature = null;
			if (site != null)
			{
				this.CurrentSite = site;
			}
			while (reader.Read())
			{
				int num = 0;
				SPWeb spweb = null;
				string text;
				if (site == null)
				{
					text = reader[num].ToString();
					this.GetCachedSite(text);
				}
				num++;
				Guid guid2;
				if (SPFeatureScope.Web == state.FeatureScope)
				{
					text = reader[num++].ToString();
					Guid guid = new Guid(text);
					text = reader[num++].ToString();
					guid2 = new Guid(text);
					spweb = this.GetCachedWeb(this.CurrentSite, guid, guid2);
				}
				else
				{
					text = reader[num++].ToString();
					guid2 = new Guid(text);
				}
				text = reader[num++].ToString();
				Version version = SPUtility.CanonicalizeVersion(text);
				string text2 = reader[num++].ToString();
				string text3 = reader[num++].ToString();
				SPSolutionLevel spsolutionLevel = (SPSolutionLevel)reader[num++];
				int num2 = (int)reader[num++];
				try
				{
					spfeature = new SPFeature(state.FeatureScope, null, null, (spweb == null) ? this.CurrentSite : null, spweb, guid2, string.IsNullOrEmpty(text2) ? Guid.Empty : new Guid(text2), string.IsNullOrEmpty(text3) ? null : new Guid?(new Guid(text3)), spsolutionLevel, null, version, (SPFeatureFlags)num2, null, null);
				}
				catch (Exception ex)
				{
					string @string = SPResource.GetString("ErrorInstantiatingFeature", new object[]
					{
						guid2.ToString(),
						(spweb == null) ? "site" : "web",
						(spweb == null) ? this.CurrentSite.Url : spweb.Url,
						ex.ToString()
					});
					ULS.SendTraceTag(963014263U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, @string);
					throw new SPException(@string, ex);
				}
				spfeature = this.FilterFeature(spfeature, state);
				if (spfeature != null)
				{
					return spfeature;
				}
			}
			if (site == null)
			{
				this.ClosePreviousSite();
				return spfeature;
			}
			return spfeature;
		}

		// Token: 0x0600CAE1 RID: 51937 RVA: 0x00514664 File Offset: 0x00512864
		private SPSite GetCachedSite(string siteId)
		{
			if (this.m_sites == null)
			{
				this.m_sites = new Dictionary<string, SPSite>();
			}
			SPSite spsite;
			this.m_sites.TryGetValue(siteId, out spsite);
			if (spsite == null)
			{
				this.ClosePreviousSite();
				Guid guid = new Guid(siteId);
				spsite = new SPSite(guid);
				this.m_sites[siteId] = spsite;
				this.m_privateCurrentSite = spsite;
				this.CurrentSite = spsite;
			}
			return spsite;
		}

		// Token: 0x0600CAE2 RID: 51938 RVA: 0x005146C8 File Offset: 0x005128C8
		private void ClosePreviousSite()
		{
			if (this.m_privateCurrentSite != null)
			{
				this.ClosePreviousWeb();
				this.m_sites[this.m_privateCurrentSite.ID.ToString()] = null;
				this.m_privateCurrentSite.Close();
				this.m_privateCurrentSite = null;
				this.CurrentSite = null;
			}
		}

		// Token: 0x0600CAE3 RID: 51939 RVA: 0x00514724 File Offset: 0x00512924
		private SPWeb GetCachedWeb(SPSite site, Guid webId, Guid featureId)
		{
			if (this.m_webs == null)
			{
				this.m_webs = new Dictionary<string, SPWeb>();
			}
			SPWeb spweb;
			this.m_webs.TryGetValue(webId.ToString(), out spweb);
			if (spweb == null)
			{
				this.ClosePreviousWeb();
				try
				{
					spweb = site.AllWebs[webId];
				}
				catch (Exception ex)
				{
					string @string = SPResource.GetString("WebScopedFeatureInBrokenWeb", new object[]
					{
						featureId.ToString(),
						webId.ToString(),
						(site == null) ? string.Empty : site.Url.ToString(),
						ex.ToString()
					});
					ULS.SendTraceTag(1647850101U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, @string);
					throw new SPFeatureIsOrphanedException(@string, ex);
				}
				this.m_webs[webId.ToString()] = spweb;
				this.m_currentWeb = spweb;
			}
			return spweb;
		}

		// Token: 0x0600CAE4 RID: 51940 RVA: 0x0051481C File Offset: 0x00512A1C
		private void ClosePreviousWeb()
		{
			if (this.m_currentWeb != null)
			{
				this.m_webs[this.m_currentWeb.ID.ToString()] = null;
				this.m_currentWeb.Close();
				this.m_currentWeb = null;
			}
		}

		// Token: 0x0600CAE5 RID: 51941 RVA: 0x00514868 File Offset: 0x00512A68
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			this.ClosePreviousWeb();
			this.ClosePreviousSite();
		}

		// Token: 0x040082C8 RID: 33480
		protected GetFeaturesState m_state;

		// Token: 0x040082C9 RID: 33481
		protected SPFeature m_feature;

		// Token: 0x040082CA RID: 33482
		protected SPWebApplication m_webApp;

		// Token: 0x040082CB RID: 33483
		private SPSite m_currentSite;

		// Token: 0x040082CC RID: 33484
		private SPWeb m_currentWeb;

		// Token: 0x040082CD RID: 33485
		internal static Dictionary<Guid, bool> s_missingFeatureCache = new Dictionary<Guid, bool>();

		// Token: 0x040082CE RID: 33486
		internal static ReaderWriterLock s_missingFeatureCacheLock = new ReaderWriterLock();

		// Token: 0x040082CF RID: 33487
		private static Dictionary<Guid, int> s_platformFeatures;

		// Token: 0x040082D0 RID: 33488
		private static string s_calculateFeatureUpgradeOrder;

		// Token: 0x040082D1 RID: 33489
		private Dictionary<string, SPSite> m_sites;

		// Token: 0x040082D2 RID: 33490
		private SPSite m_privateCurrentSite;

		// Token: 0x040082D3 RID: 33491
		private Dictionary<string, SPWeb> m_webs;
	}
}
