using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebServices;

internal class ChangedWebsCalculator : IDisposable
{
	private class WebUniqueIdentifier : Tuple<Guid, Guid>
	{
		public Guid WebId;

		public Guid SiteId;

		public WebUniqueIdentifier(Guid webId, Guid siteId)
			: base(webId, siteId)
		{
			WebId = webId;
			SiteId = siteId;
		}
	}

	private class PartitionData
	{
		public DataAccessManager DataAccessManagerForPartion;

		public List<Guid> TermSetIds;

		public PartitionData(DataAccessManager dataAccessManagerForPartion)
		{
			DataAccessManagerForPartion = dataAccessManagerForPartion;
			TermSetIds = new List<Guid>();
		}
	}

	private SPContentDatabase contentDb;

	private ChangeToken changeTokenStart;

	private Dictionary<WebUniqueIdentifier, ChangeType> changedWebsDictionary;

	private Dictionary<Guid, ChangeType> changedSitesDictionary;

	private Dictionary<Guid, Guid> siteToSiteSubscriptionMapping;

	private static SPChangeQuery GetChangedWebsQuery()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		SPChangeQuery val = new SPChangeQuery(false, false);
		val.Web = true;
		val.Site = true;
		val.Delete = true;
		return val;
	}

	private static SPChangeQuery GetSecurityChangesQuery()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		SPChangeQuery val = new SPChangeQuery(true, false);
		val.RoleAssignmentAdd = true;
		val.RoleAssignmentDelete = true;
		val.RoleDefinitionAdd = true;
		val.RoleDefinitionDelete = true;
		val.RoleDefinitionUpdate = true;
		val.GroupMembershipAdd = true;
		val.GroupMembershipDelete = true;
		return val;
	}

	public ChangedWebsCalculator(SPContentDatabase contentDatabase, ChangeToken startChangeToken)
	{
		CommonUtilities.ConfirmNotNull(contentDatabase, "contentDatabase");
		contentDb = contentDatabase;
		changeTokenStart = startChangeToken;
		changedWebsDictionary = new Dictionary<WebUniqueIdentifier, ChangeType>();
		changedSitesDictionary = new Dictionary<Guid, ChangeType>();
		siteToSiteSubscriptionMapping = new Dictionary<Guid, Guid>();
	}

	public List<IPageable> GetChangedWebs()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		List<IPageable> list = new List<IPageable>();
		SPChangeToken spChangeTokenStart = new SPChangeToken(changeTokenStart.ContentPartitionChangeToken);
		GetChangedWebsFromSharePoint(spChangeTokenStart);
		GetChangedWebsFromTaxonomy(changeTokenStart.TimeAdded);
		if (changedWebsDictionary != null && changedWebsDictionary.Count > 0)
		{
			foreach (WebUniqueIdentifier key in changedWebsDictionary.Keys)
			{
				ContentWebWrapper contentWebWrapper = new ContentWebWrapper();
				FriendlyUrlBasedWeb friendlyUrlBasedWeb = new FriendlyUrlBasedWeb();
				friendlyUrlBasedWeb.WebId = key.WebId;
				friendlyUrlBasedWeb.SiteId = key.SiteId;
				friendlyUrlBasedWeb.TypeOfChange = changedWebsDictionary[key];
				contentWebWrapper.Web = friendlyUrlBasedWeb;
				list.Add(contentWebWrapper);
			}
		}
		ULS.SendTraceTag(901213u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetChangedWebs : Returning {0} changed webs in content db id = '{1}'", list.Count, ((SPPersistedObject)contentDb).Id);
		return list;
	}

	private void GetChangedWebsFromTaxonomy(DateTime lastChangeTime)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("TopicPagesConnector.GetChangedWebsFromTaxonomy", 30000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		checked
		{
			try
			{
				Dictionary<Guid, SharedTermSet> changedTermSets = GetChangedTermSets(lastChangeTime);
				int num = 0;
				if (changedTermSets != null && changedTermSets.Count > 0)
				{
					foreach (KeyValuePair<Guid, SharedTermSet> item in changedTermSets)
					{
						SharedTermSet value = item.Value;
						List<NavigationTermSetAttachedWeb> list = new List<NavigationTermSetAttachedWeb>();
						list.AddRange(EditableNavigationTermSet.GetAttachedWebHistoryFromPropertyBag(value.CustomProperties));
						NavigationTermSetAttachedWeb attachedWebFromPropertyBag = EditableNavigationTermSet.GetAttachedWebFromPropertyBag(value.CustomProperties);
						WebUniqueIdentifier webUniqueIdentifier = null;
						if (attachedWebFromPropertyBag != null)
						{
							webUniqueIdentifier = GetAttachedWebId(attachedWebFromPropertyBag);
							if (changedWebsDictionary.TryGetValue(webUniqueIdentifier, out var value2) && value2 == ChangeType.Delete)
							{
								ULS.SendTraceTag(7897859u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetChangedWebsFromTaxonomy : webId '{0}' has been deleted. Don't process taxonomy changes.", webUniqueIdentifier.WebId);
								continue;
							}
							if (changedSitesDictionary.TryGetValue(webUniqueIdentifier.SiteId, out var value3) && value3 == ChangeType.Delete)
							{
								changedWebsDictionary[webUniqueIdentifier] = ChangeType.Delete;
								num++;
								ULS.SendTraceTag(7897860u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetChangedWebsFromTaxonomy : Web Id = '{0}', Site Id = '{1}'. db id = '{2}'. Deleted", webUniqueIdentifier.WebId, webUniqueIdentifier.SiteId, ((SPPersistedObject)contentDb).Id);
								continue;
							}
							if (!IsFromCurrentContentDatabase(webUniqueIdentifier))
							{
								ULS.SendTraceTag(7897861u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetChangedWebsFromTaxonomy : Web Id = '{0}' is not part of current content db that we are processing.", webUniqueIdentifier.WebId, ((SPPersistedObject)contentDb).Id);
								continue;
							}
							if (attachedWebFromPropertyBag.Timestamp > lastChangeTime)
							{
								changedWebsDictionary[webUniqueIdentifier] = ChangeType.Add;
								num++;
								ULS.SendTraceTag(901215u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetChangedWebsFromTaxonomy : Web Id = '{0}', Site Id = '{1}'. db id = '{2}'. Added", webUniqueIdentifier.WebId, webUniqueIdentifier.SiteId, ((SPPersistedObject)contentDb).Id);
							}
							else if (!changedWebsDictionary.ContainsKey(webUniqueIdentifier))
							{
								changedWebsDictionary[webUniqueIdentifier] = ChangeType.Update;
								num++;
								ULS.SendTraceTag(1680069u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetChangedWebsFromTaxonomy : Web Id = '{0}', Site Id = '{1}'. db id = '{2}'. Updated", webUniqueIdentifier.WebId, webUniqueIdentifier.SiteId, ((SPPersistedObject)contentDb).Id);
							}
						}
						foreach (NavigationTermSetAttachedWeb item2 in list)
						{
							webUniqueIdentifier = GetAttachedWebId(item2);
							if ((!changedWebsDictionary.TryGetValue(webUniqueIdentifier, out var value4) || value4 != ChangeType.Delete) && ((changedSitesDictionary.TryGetValue(item2.SiteId, out var value5) && value5 == ChangeType.Delete) || (item2.Timestamp > lastChangeTime && IsFromCurrentContentDatabase(webUniqueIdentifier))))
							{
								changedWebsDictionary[webUniqueIdentifier] = ChangeType.Delete;
								num++;
								ULS.SendTraceTag(1680070u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetChangedWebsFromTaxonomy : Web Id = '{0}', Site Id = '{1}'. db id = '{2}'. Deleted.", webUniqueIdentifier.WebId, webUniqueIdentifier.SiteId, ((SPPersistedObject)contentDb).Id);
							}
						}
					}
				}
				ULS.SendTraceTag(1680071u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetChangedWebsFromTaxonomy : Returning {0} changed webs (determined by taxonomy service). db id = '{1}'", num, ((SPPersistedObject)contentDb).Id);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private bool IsFromCurrentContentDatabase(WebUniqueIdentifier id)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		bool result = false;
		try
		{
			SPSite val = new SPSite(id.SiteId);
			try
			{
				if (((SPPersistedObject)val.ContentDatabase).Id == ((SPPersistedObject)contentDb).Id)
				{
					result = true;
					ULS.SendTraceTag(901216u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "IsFromCurrentContentDatabase : Added web id '{0}' to the list of webs for db = {1}", id.WebId, ((SPPersistedObject)contentDb).Id);
				}
				else
				{
					ULS.SendTraceTag(901217u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "IsFromCurrentContentDatabase : Skipped web id '{0}' since it is in db {1} and not {2}", id.WebId, ((SPPersistedObject)val.ContentDatabase).Id, ((SPPersistedObject)contentDb).Id);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(2373660u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "IsFromCurrentContentDatabase : Failed to fetch web with id {0}: {1}.", id.WebId, ex.ToString());
			result = false;
		}
		return result;
	}

	private static WebUniqueIdentifier GetAttachedWebId(NavigationTermSetAttachedWeb attachedWeb)
	{
		WebUniqueIdentifier result = null;
		if (attachedWeb != null)
		{
			result = new WebUniqueIdentifier(attachedWeb.WebId, attachedWeb.SiteId);
		}
		return result;
	}

	private Dictionary<Guid, SharedTermSet> GetChangedTermSets(DateTime lastChangeTime)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<Guid, SharedTermSet> dictionary = new Dictionary<Guid, SharedTermSet>();
		Dictionary<Guid, PartitionData> dictionary2 = new Dictionary<Guid, PartitionData>();
		foreach (MetadataWebServiceApplicationProxy proxy in MetadataWebServiceApplicationProxy.GetProxies())
		{
			if ((int)((SPPersistedObject)proxy).Status != 0)
			{
				ULS.SendTraceTag(901218u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetChangedTermSets : Skipped proxy {0} because it is not online", ((SPPersistedObject)proxy).Id.ToString());
				continue;
			}
			DataAccessManager dataAccessManager = new DataAccessManager(proxy, Guid.Empty);
			List<DataAccessManager.TermSetChange> list;
			if (proxy.GetIsServiceDataMapEnabled())
			{
				List<Guid> mappedDatabasesForAllPartitionsInDatabase = ContentDatabaseHelpers.GetMappedDatabasesForAllPartitionsInDatabase(contentDb, proxy);
				list = new List<DataAccessManager.TermSetChange>();
				foreach (Guid item in mappedDatabasesForAllPartitionsInDatabase)
				{
					List<DataAccessManager.TermSetChange> changedTermSetsForDatabase = dataAccessManager.GetChangedTermSetsForDatabase(item, lastChangeTime, "_Sys_Nav_AttachedWebHistory", string.Empty);
					list.AddRange(changedTermSetsForDatabase);
				}
			}
			else
			{
				list = dataAccessManager.GetChangedTermSets(lastChangeTime, "_Sys_Nav_AttachedWebHistory", string.Empty);
			}
			List<DataAccessManager.TermSetChange> changesForCurrentDatabase = GetChangesForCurrentDatabase(list);
			foreach (DataAccessManager.TermSetChange item2 in changesForCurrentDatabase)
			{
				PartitionData partitionData = null;
				if (!dictionary2.ContainsKey(item2.PartitionId))
				{
					dictionary2[item2.PartitionId] = new PartitionData(new DataAccessManager(proxy, item2.PartitionId));
				}
				partitionData = dictionary2[item2.PartitionId];
				partitionData.TermSetIds.Add(item2.TermSetId);
			}
			foreach (KeyValuePair<Guid, PartitionData> item3 in dictionary2)
			{
				List<SharedItem> termSets = item3.Value.DataAccessManagerForPartion.GetTermSets(item3.Value.TermSetIds);
				foreach (SharedItem item4 in termSets)
				{
					if (item4 is SharedTermSet sharedTermSet)
					{
						dictionary[sharedTermSet.UniqueId] = sharedTermSet;
						continue;
					}
					ULS.SendTraceTag(901219u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "GetChangedTermSets : TermSet with UniqueId '{0}' is not a SharedTermSet", item4.UniqueId);
				}
			}
		}
		ULS.SendTraceTag(901248u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetChangedTermSets : Returning {0} termsets", dictionary?.Count ?? 0);
		return dictionary;
	}

	private List<DataAccessManager.TermSetChange> GetChangesForCurrentDatabase(List<DataAccessManager.TermSetChange> changes)
	{
		List<DataAccessManager.TermSetChange> list = new List<DataAccessManager.TermSetChange>();
		if (changes == null || changes.Count == 0)
		{
			return changes;
		}
		SPSiteSubscriptionCollection siteSubscriptions;
		try
		{
			siteSubscriptions = contentDb.SiteSubscriptions;
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(6095364u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "GetChangesForCurrentDatabase : No filtering due to SqlException '{0}' when fetching db.SiteSubscriptions for db = '{1}'", ex, ((SPPersistedObject)contentDb).Id);
			return changes;
		}
		if (siteSubscriptions == null || ((SPBaseCollection)siteSubscriptions).Count == 0)
		{
			ULS.SendTraceTag(6063773u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "GetChangesForCurrentDatabase : No filtering done because db.SiteSubscriptions is null or empty for db = '{0}'", ((SPPersistedObject)contentDb).Id);
			return changes;
		}
		foreach (DataAccessManager.TermSetChange change in changes)
		{
			if (change.PartitionId == SPServiceApplicationUtilities.DefaultPartitionId)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetChangesForCurrentDatabase : Added term set changes on partition id '{0}' since it is the default partition id.", change.PartitionId);
				list.Add(change);
				continue;
			}
			SPSiteSubscription val = siteSubscriptions[change.PartitionId];
			if (val != null)
			{
				ULS.SendTraceTag(6063774u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetChangesForCurrentDatabase : Added term set changes on partition id '{0}' since it belongs to db = '{1}'", change.PartitionId, ((SPPersistedObject)contentDb).Id);
				list.Add(change);
			}
			else
			{
				ULS.SendTraceTag(6063775u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetChangesForCurrentDatabase : Filtered out term set changes on partition id '{0}' because partition does not belong to db = '{1}'", change.PartitionId, ((SPPersistedObject)contentDb).Id);
			}
		}
		ULS.SendTraceTag(6063776u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetChangesForCurrentDatabase : '{0}' changes out of total term set changes = '{1}' were detected as part of current db = '{2}'", list.Count, changes.Count, ((SPPersistedObject)contentDb).Id);
		return list;
	}

	private void GetChangedWebsFromSharePoint(SPChangeToken spChangeTokenStart)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Invalid comparison between Unknown and I4
		SPMonitoredScope val = new SPMonitoredScope("TopicPagesConnector.GetChangedWebsFromSharePoint", 30000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SPChangeToken currentChangeToken = contentDb.CurrentChangeToken;
			SPChangeToken val2 = spChangeTokenStart;
			SPChangeCollection val3 = null;
			ULS.SendTraceTag(7897862u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetChangedWebsFromSharePoint : currentStartToken = '{0}, lastChangeToken = '{1}', contentDb = '{2}'", val2, currentChangeToken, ((SPPersistedObject)contentDb).Id);
			int num = 0;
			while (val2 != currentChangeToken)
			{
				SPChangeQuery changedWebsQuery = GetChangedWebsQuery();
				changedWebsQuery.ChangeTokenStart = val2;
				changedWebsQuery.ChangeTokenEnd = currentChangeToken;
				val3 = contentDb.GetChanges(changedWebsQuery);
				num = checked(num + 1);
				if (val3 == null || ((SPBaseCollection)val3).Count == 0)
				{
					if (num == 1)
					{
						ULS.SendTraceTag(7897863u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetChangedWebsFromSharePoint : No SharePoint changes found.");
					}
					break;
				}
				foreach (SPChange item in (SPBaseCollection)val3)
				{
					SPChange val4 = item;
					if ((int)val4.ChangeType != 3)
					{
						continue;
					}
					SPChangeWeb val5 = (SPChangeWeb)(object)((val4 is SPChangeWeb) ? val4 : null);
					SPChangeSite val6 = (SPChangeSite)(object)((val4 is SPChangeSite) ? val4 : null);
					if (val6 != null && (!changedSitesDictionary.TryGetValue(((SPChange)val6).SiteId, out var value) || value != ChangeType.Delete))
					{
						changedSitesDictionary.Add(((SPChange)val6).SiteId, ChangeType.Delete);
						ULS.SendTraceTag(7897864u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetChangedWebsFromSharePoint : Site Id = '{0}'. db id = '{1}'. Site collection deleted.", ((SPChange)val6).SiteId, ((SPPersistedObject)contentDb).Id);
						Guid? siteSubscriptionId = val6.SiteSubscriptionId;
						if (!siteSubscriptionId.HasValue || siteSubscriptionId.Value.Equals(Guid.Empty))
						{
							ULS.SendTraceTag(8153182u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "GetChangedWebsFromSharePoint : Failed to retrieve SPChange.SiteSubscriptionId for deleted site collection. Site Id = '{0}'. db id = '{1}'. Child webs will not be marked as deleted.", ((SPChange)val6).SiteId, ((SPPersistedObject)contentDb).Id);
						}
						else
						{
							siteToSiteSubscriptionMapping[((SPChange)val6).SiteId] = siteSubscriptionId.Value;
						}
					}
					if (val5 != null)
					{
						WebUniqueIdentifier webUniqueIdentifier = new WebUniqueIdentifier(val5.Id, val4.SiteId);
						changedWebsDictionary[webUniqueIdentifier] = ChangeType.Delete;
						ULS.SendTraceTag(1680072u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetChangedWebsFromSharePoint : Web Id = '{0}, Site Id = '{1}'. db id = '{2}'. Web deleted.", webUniqueIdentifier.WebId, webUniqueIdentifier.SiteId, ((SPPersistedObject)contentDb).Id);
					}
				}
				val2 = val3.LastChangeToken;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		GetWebsInDeletedSiteCollections();
		GetSecurityChangesFromSharePoint(spChangeTokenStart);
	}

	private void GetWebsInDeletedSiteCollections()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (changedSitesDictionary == null || changedSitesDictionary.Count == 0 || !changedSitesDictionary.ContainsValue(ChangeType.Delete) || siteToSiteSubscriptionMapping == null || siteToSiteSubscriptionMapping.Count == 0)
		{
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("TopicPagesConnector.GetDeletedWebsFromSiteCollection", 30000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			foreach (MetadataWebServiceApplicationProxy proxy in MetadataWebServiceApplicationProxy.GetProxies())
			{
				if ((int)((SPPersistedObject)proxy).Status != 0)
				{
					ULS.SendTraceTag(8153183u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "GetWebsInDeletedSiteCollections : Skipped proxy {0} because it is not online.", ((SPPersistedObject)proxy).Id.ToString());
					continue;
				}
				foreach (Guid key in changedSitesDictionary.Keys)
				{
					if (changedSitesDictionary[key] != ChangeType.Delete)
					{
						continue;
					}
					List<DataAccessManager.TermSetCustomProperties> allNavigationTermSets = GetAllNavigationTermSets(key, proxy);
					foreach (DataAccessManager.TermSetCustomProperties item in allNavigationTermSets)
					{
						if (item != null && item.CustomProperties != null && item.CustomProperties.TryGetValue("_Sys_Nav_AttachedWeb_WebId", out var value))
						{
							Guid webId = Guid.Parse(value);
							WebUniqueIdentifier webUniqueIdentifier = new WebUniqueIdentifier(webId, key);
							changedWebsDictionary[webUniqueIdentifier] = ChangeType.Delete;
							ULS.SendTraceTag(8153184u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetChangedWebsFromSharePoint : Web Id = '{0}, Site Id = '{1}'. db id = '{2}'. Web deleted, detected by GetWebsFromDeletedSiteCollections().", webUniqueIdentifier.WebId, webUniqueIdentifier.SiteId, ((SPPersistedObject)contentDb).Id);
						}
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private List<DataAccessManager.TermSetCustomProperties> GetAllNavigationTermSets(Guid siteId, MetadataWebServiceApplicationProxy taxonomyProxy)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		List<DataAccessManager.TermSetCustomProperties> list = new List<DataAccessManager.TermSetCustomProperties>();
		List<DataAccessManager.TermSetCustomProperties> list2 = null;
		list2 = null;
		if (!siteToSiteSubscriptionMapping.TryGetValue(siteId, out var value))
		{
			ULS.SendTraceTag(8153185u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetAllNavigationTermSets : Abort. SiteSubscriptionId missing for siteId {0}", siteId);
			return list;
		}
		DataAccessManager dataAccessManager = new DataAccessManager(taxonomyProxy, value);
		int startId = 0;
		int endId = 0;
		int num = 0;
		int num2 = 0;
		do
		{
			IL_005a:
			try
			{
				SPMonitoredScope val = new SPMonitoredScope("SearchAllTermSetsByProperty", 5000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					list2 = dataAccessManager.SearchAllTermSetsByProperty("_Sys_Nav_AttachedWeb_SiteId", siteId.ToString(), 100, startId, out endId);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (TermStoreOperationException ex)
			{
				bool flag = false;
				ULSTraceLevel level = ULSTraceLevel.Medium;
				num2 = checked(num2 + 1);
				if (num2 > 3)
				{
					level = ULSTraceLevel.Unexpected;
					flag = true;
				}
				ULS.SendTraceTag(8153186u, ULSCat.msoulscat_CMS_Publishing, level, "GetAllNavigationTermSets : SearchAllTermSetsByProperty unsuccessful due to exception {0}. Retry Count = {1}", ex, num2);
				if (flag)
				{
					throw;
				}
				goto IL_00f2;
			}
			goto IL_00fa;
			IL_00f2:
			if (num2 < 3)
			{
				goto IL_005a;
			}
			goto IL_00fa;
			IL_00fa:
			startId = endId;
			if (list2 != null && list2.Count > 0)
			{
				num = list2.Count;
				list.AddRange(list2);
			}
		}
		while (num == 100);
		ULS.SendTraceTag(8153187u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetAllNavigationTermSets : Obtained '{0}' navigation term sets.", list.Count);
		return list;
	}

	private void GetSecurityChangesFromSharePoint(SPChangeToken currentStartToken)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_02e2: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I4
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Invalid comparison between Unknown and I4
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Invalid comparison between Unknown and I4
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Invalid comparison between Unknown and I4
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Invalid comparison between Unknown and I4
		SPMonitoredScope val = new SPMonitoredScope("TopicPagesConnector.GetSecurityChangesFromSharePoint", 30000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SPChangeToken currentChangeToken = contentDb.CurrentChangeToken;
			SPChangeCollection val2 = null;
			int num = 0;
			while (currentStartToken != currentChangeToken)
			{
				SPChangeQuery securityChangesQuery = GetSecurityChangesQuery();
				securityChangesQuery.ChangeTokenStart = currentStartToken;
				securityChangesQuery.ChangeTokenEnd = currentChangeToken;
				val2 = contentDb.GetChanges(securityChangesQuery);
				num = checked(num + 1);
				if (val2 == null || ((SPBaseCollection)val2).Count == 0)
				{
					if (num == 1)
					{
						ULS.SendTraceTag(7897865u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetSecurityChangesFromSharePoint : No security changes found.");
					}
					break;
				}
				foreach (SPChange item in (SPBaseCollection)val2)
				{
					SPChange val3 = item;
					Type type = ((object)val3).GetType();
					SPChangeType changeType = val3.ChangeType;
					Guid siteId = val3.SiteId;
					if ((changedSitesDictionary.TryGetValue(siteId, out var value) && value == ChangeType.Delete) || ((int)changeType != 11 && (int)changeType != 12 && (int)changeType != 13 && (int)changeType != 14 && (int)changeType != 8 && (int)changeType != 9 && (int)changeType != 10))
					{
						continue;
					}
					Guid webId = Guid.Empty;
					if (TryGetWebSecurityChange(val3, out webId))
					{
						WebUniqueIdentifier key = new WebUniqueIdentifier(siteId, webId);
						if (!changedWebsDictionary.ContainsKey(key))
						{
							changedWebsDictionary.Add(key, ChangeType.Update);
							ULS.SendTraceTag(2478221u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetSecurityChangesFromSharePoint : Web Id = '{0}, Site Id = '{1}'. db id = '{2}'. Security changes detected. All furls in the web will be crawled.", webId, siteId, ((SPPersistedObject)contentDb).Id);
						}
					}
					else
					{
						if (changedSitesDictionary.ContainsKey(siteId))
						{
							continue;
						}
						if (!(type == typeof(SPChangeGroup)) && !(type == typeof(SPChangeSecurityPolicy)))
						{
							ULS.SendTraceTag(2478223u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetSecurityChangesFromSharePoint : Site Id = '{0}'. db id = '{1}'. Security change of type '{2}' was detected but not processed.", siteId, ((SPPersistedObject)contentDb).Id, type.FullName);
							continue;
						}
						changedSitesDictionary.Add(siteId, ChangeType.Update);
						ULS.SendTraceTag(2478222u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetSecurityChangesFromSharePoint : Site Id = '{0}'. db id = '{1}'. Group membership/security policy changes detected. All furls in the in the site collection will be crawled.", siteId, ((SPPersistedObject)contentDb).Id);
						try
						{
							SPSite val4 = new SPSite(siteId);
							try
							{
								foreach (SPWebInfo item2 in val4.AllWebs.WebsInfo)
								{
									WebUniqueIdentifier key2 = new WebUniqueIdentifier(siteId, item2.Id);
									if (!changedWebsDictionary.ContainsKey(key2))
									{
										changedWebsDictionary.Add(key2, ChangeType.Update);
									}
								}
							}
							finally
							{
								((IDisposable)val4)?.Dispose();
							}
						}
						catch (SPException ex)
						{
							SPException ex2 = ex;
							ULS.SendTraceTag(3536905u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "GetSecurityChangesFromSharePoint : Site id = '{0}'. db id = '{1}'. Group membership/security policy changes detected but SPException occurred when trying to fetch the SPWebs in the SPSite: {2}", siteId, ((SPPersistedObject)contentDb).Id, ex2);
						}
						catch (FileNotFoundException ex3)
						{
							ULS.SendTraceTag(3536906u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetSecurityChangesFromSharePoint : Site Id = '{0}'. db id = '{1}'. Group membership/security policy changes detected but FileNotFoundException when trying to open the SPSite: {2}", siteId, ((SPPersistedObject)contentDb).Id, ex3);
						}
					}
				}
				currentStartToken = val2.LastChangeToken;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static bool TryGetWebSecurityChange(SPChange change, out Guid webId)
	{
		bool result = false;
		webId = Guid.Empty;
		Type type = ((object)change).GetType();
		if (type == typeof(SPChangeWeb))
		{
			SPChangeWeb val = (SPChangeWeb)(object)((change is SPChangeWeb) ? change : null);
			webId = val.Id;
			result = true;
		}
		else if (type == typeof(SPChangeList))
		{
			SPChangeList val2 = (SPChangeList)(object)((change is SPChangeList) ? change : null);
			webId = val2.WebId;
			result = true;
		}
		else if (type == typeof(SPChangeFolder))
		{
			SPChangeFolder val3 = (SPChangeFolder)(object)((change is SPChangeFolder) ? change : null);
			webId = val3.WebId;
			result = true;
		}
		else if (type == typeof(SPChangeItem))
		{
			SPChangeItem val4 = (SPChangeItem)(object)((change is SPChangeItem) ? change : null);
			webId = val4.WebId;
			result = true;
		}
		else if (type == typeof(SPChangeFile))
		{
			SPChangeFile val5 = (SPChangeFile)(object)((change is SPChangeFile) ? change : null);
			webId = val5.WebId;
			result = true;
		}
		return result;
	}

	public void Dispose()
	{
		if (changedSitesDictionary != null)
		{
			changedSitesDictionary.Clear();
			changedSitesDictionary = null;
		}
		if (changedWebsDictionary != null)
		{
			changedWebsDictionary.Clear();
			changedWebsDictionary = null;
		}
		if (siteToSiteSubscriptionMapping != null)
		{
			siteToSiteSubscriptionMapping.Clear();
			siteToSiteSubscriptionMapping = null;
		}
	}
}
