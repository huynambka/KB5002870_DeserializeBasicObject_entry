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

namespace Microsoft.SharePoint;

internal class SPFeatureEnumeratorBase : IDisposable
{
	protected GetFeaturesState m_state;

	protected SPFeature m_feature;

	protected SPWebApplication m_webApp;

	private SPSite m_currentSite;

	private SPWeb m_currentWeb;

	internal static Dictionary<Guid, bool> s_missingFeatureCache = new Dictionary<Guid, bool>();

	internal static ReaderWriterLock s_missingFeatureCacheLock = new ReaderWriterLock();

	private static Dictionary<Guid, int> s_platformFeatures;

	private static string s_calculateFeatureUpgradeOrder;

	private Dictionary<string, SPSite> m_sites;

	private SPSite m_privateCurrentSite;

	private Dictionary<string, SPWeb> m_webs;

	internal SPWebApplication CurrentWebApplication => m_webApp;

	internal SPSite CurrentSite
	{
		get
		{
			return m_currentSite;
		}
		set
		{
			m_currentSite = value;
			m_webApp = ((m_currentSite == null) ? null : m_currentSite.WebApplication);
		}
	}

	internal SPWeb CurrentWeb => m_currentWeb;

	protected internal Dictionary<Guid, int> PlatformFeatures
	{
		get
		{
			if (s_platformFeatures == null)
			{
				Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>(56);
				dictionary.Add(FeatureIds.Fields, 0);
				dictionary.Add(FeatureIds.ContentTypes, 1);
				dictionary.Add(FeatureIds.MobilityRedirect, 2);
				dictionary.Add(FeatureIds.AnnouncementsList, 3);
				dictionary.Add(FeatureIds.ContactsList, 4);
				dictionary.Add(FeatureIds.CustomList, 5);
				dictionary.Add(FeatureIds.DataSourceLibrary, 6);
				dictionary.Add(FeatureIds.DiscussionsList, 7);
				dictionary.Add(FeatureIds.DocumentLibrary, 8);
				dictionary.Add(FeatureIds.EventsList, 9);
				dictionary.Add(FeatureIds.GanttTasksList, 10);
				dictionary.Add(FeatureIds.GridList, 11);
				dictionary.Add(FeatureIds.IssuesList, 12);
				dictionary.Add(FeatureIds.LinksList, 13);
				dictionary.Add(FeatureIds.NoCodeWorkflowLibrary, 14);
				dictionary.Add(FeatureIds.PictureLibrary, 15);
				dictionary.Add(FeatureIds.SurveysList, 16);
				dictionary.Add(FeatureIds.TasksList, 17);
				dictionary.Add(FeatureIds.WebPageLibrary, 18);
				dictionary.Add(FeatureIds.WikiPageHomePage, 19);
				dictionary.Add(FeatureIds.WorkflowProcessList, 20);
				dictionary.Add(FeatureIds.WorkflowHistoryList, 21);
				dictionary.Add(FeatureIds.XmlFormLibrary, 22);
				dictionary.Add(FeatureIds.BasicWebParts, 23);
				dictionary.Add(FeatureIds.DataConnectionLibrary, 24);
				dictionary.Add(FeatureIds.HelpLibrary, 25);
				dictionary.Add(FeatureIds.SiteHelp, 26);
				dictionary.Add(FeatureIds.GBWWebParts, 27);
				dictionary.Add(FeatureIds.CallTrackList, 28);
				dictionary.Add(FeatureIds.CirculationList, 29);
				dictionary.Add(FeatureIds.FacilityList, 30);
				dictionary.Add(FeatureIds.HolidaysList, 31);
				dictionary.Add(FeatureIds.TimeCardList, 32);
				dictionary.Add(FeatureIds.WhereAboutsList, 33);
				dictionary.Add(FeatureIds.IMEDicList, 34);
				dictionary.Add(FeatureIds.TeamCollaboration, 35);
				dictionary.Add(FeatureIds.GroupWork, 36);
				dictionary.Add(FeatureIds.AdminLinks, 37);
				dictionary.Add(FeatureIds.ContentLightup, 38);
				dictionary.Add(FeatureIds.ContentTypeSettings, 39);
				dictionary.Add(FeatureIds.FCGroupsList, 40);
				dictionary.Add(FeatureIds.GBWProvision, 41);
				dictionary.Add(FeatureIds.MPSWebParts, 42);
				dictionary.Add(FeatureIds.ScheduleList, 43);
				dictionary.Add(FeatureIds.SiteSettings, 44);
				dictionary.Add(FeatureIds.TenantAdminBDC, 45);
				dictionary.Add(FeatureIds.TenantAdminBDCStapling, 46);
				dictionary.Add(FeatureIds.TenantAdminLinks, 47);
				dictionary.Add(FeatureIds.WhatsNewList, 48);
				dictionary.Add(FeatureIds.WikiWelcome, 49);
				dictionary.Add(FeatureIds.PhonePNSubscriber, 50);
				dictionary.Add(FeatureIds.SiteNotebook, 51);
				dictionary.Add(FeatureIds.HierarchyTasksList, 52);
				dictionary.Add(FeatureIds.AccessRequestsList, 53);
				dictionary.Add(FeatureIds.MBrowserRedirect, 54);
				dictionary.Add(FeatureIds.MBrowserRedirectStapling, 55);
				s_platformFeatures = dictionary;
			}
			return s_platformFeatures;
		}
	}

	private string CalculateFeatureUpgradeOrder
	{
		get
		{
			if (s_calculateFeatureUpgradeOrder == null)
			{
				StringBuilder stringBuilder = new StringBuilder(PlatformFeatures.Keys.Count * 62 + 35);
				stringBuilder.Append("CASE");
				foreach (Guid key in PlatformFeatures.Keys)
				{
					stringBuilder.Append(" WHEN FeatureId='");
					stringBuilder.Append(key.ToString("D"));
					stringBuilder.Append("' THEN ");
					stringBuilder.Append(PlatformFeatures[key].ToString(CultureInfo.InvariantCulture));
				}
				stringBuilder.Append(" ELSE 1000 END AS UpgradeOrder ");
				s_calculateFeatureUpgradeOrder = stringBuilder.ToString();
			}
			return s_calculateFeatureUpgradeOrder;
		}
	}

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
			foreach (SPFeature item in (IEnumerable<SPFeature>)features)
			{
				list.Add(item);
			}
			return list;
		}
		int count = PlatformFeatures.Keys.Count;
		int num = count;
		int num2 = 0;
		List<SPFeature> list2 = new List<SPFeature>(features.Count);
		SPFeature[] array = new SPFeature[count];
		foreach (SPFeature item2 in (IEnumerable<SPFeature>)features)
		{
			if (PlatformFeatures.TryGetValue(item2.DefinitionId, out var value))
			{
				array[value] = item2;
				if (value < num)
				{
					num = value;
				}
				if (value > num2)
				{
					num2 = value;
				}
			}
			else
			{
				list2.Add(item2);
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

	protected internal SPFeature FindFeatureById(IList<SPFeature> features, Guid id)
	{
		if (features != null)
		{
			foreach (SPFeature feature in features)
			{
				if (feature.DefinitionId == id)
				{
					return feature;
				}
			}
		}
		return null;
	}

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
				SPFeatureDefinition sPFeatureDefinition = null;
				try
				{
					sPFeatureDefinition = feature.Definition;
					if (null != sPFeatureDefinition && feature.Version < sPFeatureDefinition.Version)
					{
						flag = true;
					}
				}
				catch (Exception)
				{
					sPFeatureDefinition = null;
				}
				bool value;
				if (null == sPFeatureDefinition)
				{
					if (!s_missingFeatureCache.TryGetValue(feature.DefinitionId, out value))
					{
						FlagFeatureAsMissing(feature.DefinitionId);
						throw new SPFeatureDefinitionMissingException(SPResource.GetString("FeatureDefinitionIdNotFound", feature.DefinitionId.ToString()));
					}
					return null;
				}
				if (s_missingFeatureCache.TryGetValue(feature.DefinitionId, out value))
				{
					FlagFeatureAsFound(feature.DefinitionId);
				}
				if (state.NeedsUpgrade != flag)
				{
					feature = null;
				}
			}
		}
		return feature;
	}

	private void FlagFeatureAsMissing(Guid definitionId)
	{
		s_missingFeatureCacheLock.AcquireWriterLock(-1);
		try
		{
			if (!s_missingFeatureCache.TryGetValue(definitionId, out var _))
			{
				s_missingFeatureCache[definitionId] = true;
			}
		}
		finally
		{
			s_missingFeatureCacheLock.ReleaseWriterLock();
		}
	}

	private void FlagFeatureAsFound(Guid definitionId)
	{
		s_missingFeatureCacheLock.AcquireWriterLock(-1);
		try
		{
			if (s_missingFeatureCache.TryGetValue(definitionId, out var _))
			{
				s_missingFeatureCache.Remove(definitionId);
			}
		}
		finally
		{
			s_missingFeatureCacheLock.ReleaseWriterLock();
		}
	}

	protected SPChunkedDataReader GetNextRowset(GetFeaturesState state, SPContentDatabase contentDB, SPSite site, SPWeb parWeb, long pageNumber)
	{
		SqlDataReader sqlDataReader = null;
		SPChunkedDataReader sPChunkedDataReader = new SPChunkedDataReader();
		SqlSession sqlSession = contentDB.SqlSession;
		using (SPSqlCommand sPSqlCommand = new SPSqlCommand())
		{
			StringBuilder stringBuilder = new StringBuilder(350);
			if (pageNumber != -1)
			{
				stringBuilder.Append("SELECT * FROM ( ");
			}
			if (SPFeatureScope.Site == state.FeatureScope)
			{
				stringBuilder.Append("SELECT SiteId, FeatureId, Version, SolutionId, SolutionWebId, SolutionLevel, Flags, ");
				if (pageNumber != -1)
				{
					stringBuilder.Append(" ROW_NUMBER() OVER (ORDER BY SiteId, FeatureId, Version) as ROWNUMBERING, ");
				}
				stringBuilder.Append(CalculateFeatureUpgradeOrder);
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
				if (pageNumber != -1)
				{
					stringBuilder.Append(" ROW_NUMBER() OVER (ORDER BY Features.SiteId, AllWebs.FullUrl, FeatureId, Version) as ROWNUMBERING, ");
				}
				stringBuilder.Append(CalculateFeatureUpgradeOrder);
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
				if (state.SolutionWebId.HasValue)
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
			if (pageNumber != -1)
			{
				long num = pageNumber * 500;
				long num2 = num + 500;
				stringBuilder.AppendFormat(" ) AS TBL WHERE ROWNUMBERING BETWEEN {0} AND {1} ", num, num2);
				ULS.SendTraceTag(7455171u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "SqlQueryForPagingDebug: " + stringBuilder.ToString());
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
			sPSqlCommand.SetQuery(stringBuilder.ToString());
			stringBuilder = null;
			sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
		}
		sPChunkedDataReader.InitFromReader(sqlDataReader);
		sqlDataReader.Close();
		sqlDataReader = null;
		return sPChunkedDataReader;
	}

	protected SPFeature GetNextFeatureFromRowset(GetFeaturesState state, SPChunkedDataReader reader, SPSite site)
	{
		SPFeature sPFeature = null;
		if (site != null)
		{
			CurrentSite = site;
		}
		do
		{
			if (!reader.Read())
			{
				if (site == null)
				{
					ClosePreviousSite();
				}
				break;
			}
			int num = 0;
			SPWeb sPWeb = null;
			string siteId;
			if (site == null)
			{
				siteId = reader[num].ToString();
				GetCachedSite(siteId);
			}
			num++;
			Guid guid;
			if (SPFeatureScope.Web == state.FeatureScope)
			{
				siteId = reader[num++].ToString();
				Guid webId = new Guid(siteId);
				siteId = reader[num++].ToString();
				guid = new Guid(siteId);
				sPWeb = GetCachedWeb(CurrentSite, webId, guid);
			}
			else
			{
				siteId = reader[num++].ToString();
				guid = new Guid(siteId);
			}
			siteId = reader[num++].ToString();
			Version version = SPUtility.CanonicalizeVersion(siteId);
			string text = reader[num++].ToString();
			string text2 = reader[num++].ToString();
			SPSolutionLevel solutionLevel = (SPSolutionLevel)reader[num++];
			int flags = (int)reader[num++];
			try
			{
				sPFeature = new SPFeature(state.FeatureScope, null, null, (sPWeb == null) ? CurrentSite : null, sPWeb, guid, string.IsNullOrEmpty(text) ? Guid.Empty : new Guid(text), string.IsNullOrEmpty(text2) ? ((Guid?)null) : new Guid?(new Guid(text2)), solutionLevel, null, version, (SPFeatureFlags)flags, null, null);
			}
			catch (Exception ex)
			{
				string text3 = SPResource.GetString("ErrorInstantiatingFeature", guid.ToString(), (sPWeb == null) ? "site" : "web", (sPWeb == null) ? CurrentSite.Url : sPWeb.Url, ex.ToString());
				ULS.SendTraceTag(963014263u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, text3);
				throw new SPException(text3, ex);
			}
			sPFeature = FilterFeature(sPFeature, state);
		}
		while (sPFeature == null);
		return sPFeature;
	}

	private SPSite GetCachedSite(string siteId)
	{
		if (m_sites == null)
		{
			m_sites = new Dictionary<string, SPSite>();
		}
		m_sites.TryGetValue(siteId, out var value);
		if (value == null)
		{
			ClosePreviousSite();
			Guid id = new Guid(siteId);
			value = new SPSite(id);
			m_sites[siteId] = value;
			m_privateCurrentSite = value;
			CurrentSite = value;
		}
		return value;
	}

	private void ClosePreviousSite()
	{
		if (m_privateCurrentSite != null)
		{
			ClosePreviousWeb();
			m_sites[m_privateCurrentSite.ID.ToString()] = null;
			m_privateCurrentSite.Close();
			m_privateCurrentSite = null;
			CurrentSite = null;
		}
	}

	private SPWeb GetCachedWeb(SPSite site, Guid webId, Guid featureId)
	{
		if (m_webs == null)
		{
			m_webs = new Dictionary<string, SPWeb>();
		}
		m_webs.TryGetValue(webId.ToString(), out var value);
		if (value == null)
		{
			ClosePreviousWeb();
			try
			{
				value = site.AllWebs[webId];
			}
			catch (Exception ex)
			{
				string text = SPResource.GetString("WebScopedFeatureInBrokenWeb", featureId.ToString(), webId.ToString(), (site == null) ? string.Empty : site.Url.ToString(), ex.ToString());
				ULS.SendTraceTag(1647850101u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, text);
				throw new SPFeatureIsOrphanedException(text, ex);
			}
			m_webs[webId.ToString()] = value;
			m_currentWeb = value;
		}
		return value;
	}

	private void ClosePreviousWeb()
	{
		if (m_currentWeb != null)
		{
			m_webs[m_currentWeb.ID.ToString()] = null;
			m_currentWeb.Close();
			m_currentWeb = null;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		ClosePreviousWeb();
		ClosePreviousSite();
	}
}
