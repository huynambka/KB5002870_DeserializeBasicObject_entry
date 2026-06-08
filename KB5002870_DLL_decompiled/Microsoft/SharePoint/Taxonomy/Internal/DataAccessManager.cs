using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class DataAccessManager
{
	internal struct TermSetChange
	{
		public Guid PartitionId;

		public Guid TermSetId;

		public DateTime ChangedTime;
	}

	internal class TermSetCustomProperties
	{
		public Guid PartitionId;

		public int TermSetId;

		public Dictionary<string, string> CustomProperties;

		public TermSetCustomProperties()
		{
			CustomProperties = new Dictionary<string, string>();
		}
	}

	private const int MAX_OBJECTS = 65000;

	private IDataAccessReadOnly dataAccessRead;

	private IDataAccessReadWrite dataAccessWrite;

	private Guid rawPartitionId;

	private MetadataWebServiceApplicationProxy applicationProxy;

	private IDataAccessReadOnly DataAccessRead
	{
		get
		{
			if (dataAccessRead == null)
			{
				dataAccessRead = new TaxonomyProxyAccess(applicationProxy);
			}
			return dataAccessRead;
		}
	}

	private IDataAccessReadWrite DataAccessWrite
	{
		get
		{
			if (dataAccessWrite == null)
			{
				dataAccessWrite = new TaxonomyProxyAccess(applicationProxy);
			}
			return dataAccessWrite;
		}
	}

	internal DataAccessManager(MetadataWebServiceApplicationProxy applicationProxy, Guid rawPartitionId)
	{
		CommonUtilities.ConfirmNotNull(applicationProxy, "applicationProxy");
		this.applicationProxy = applicationProxy;
		this.rawPartitionId = rawPartitionId;
	}

	internal DataAccessManager(MetadataWebServiceApplicationProxy applicationProxy, Guid rawPartitionId, IDataAccessReadOnly dataAccessRead)
		: this(applicationProxy, rawPartitionId)
	{
		this.dataAccessRead = dataAccessRead;
	}

	internal Dictionary<Guid, bool> GetSitesContainingTerms(Dictionary<Guid, List<Guid>> termSetIdMappings)
	{
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		int num = 0;
		checked
		{
			foreach (List<Guid> value in termSetIdMappings.Values)
			{
				num += value.Count + 1;
				if (num > 65000)
				{
					break;
				}
			}
			if (num > 65000)
			{
				int num2 = 0;
				Dictionary<Guid, List<Guid>> dictionary2 = new Dictionary<Guid, List<Guid>>();
				foreach (KeyValuePair<Guid, List<Guid>> termSetIdMapping in termSetIdMappings)
				{
					if (num2 + 1 + termSetIdMapping.Value.Count > 65000)
					{
						if (termSetIdMapping.Value.Count > 65000)
						{
							Dictionary<Guid, List<Guid>> dictionary3 = new Dictionary<Guid, List<Guid>>();
							int num3 = 0;
							while (num3 < termSetIdMapping.Value.Count)
							{
								dictionary3[termSetIdMapping.Key] = termSetIdMapping.Value.GetRange(num3, Math.Min(termSetIdMapping.Value.Count - num3, 65000));
								num3 += 65000;
								using IDataReader dataReader = new XmlDataReader(DataAccessRead.GetSitesContainingTerms(rawPartitionId, dictionary3));
								DeserializeSites(dataReader, dictionary);
							}
						}
						else
						{
							using (IDataReader dataReader2 = new XmlDataReader(DataAccessRead.GetSitesContainingTerms(rawPartitionId, dictionary2)))
							{
								DeserializeSites(dataReader2, dictionary);
							}
							num2 = termSetIdMapping.Value.Count;
							dictionary2 = new Dictionary<Guid, List<Guid>>();
							dictionary2[termSetIdMapping.Key] = termSetIdMapping.Value;
						}
					}
					else
					{
						dictionary2[termSetIdMapping.Key] = termSetIdMapping.Value;
						num2 += 1 + termSetIdMapping.Value.Count;
					}
				}
				using IDataReader dataReader3 = new XmlDataReader(DataAccessRead.GetSitesContainingTerms(rawPartitionId, dictionary2));
				DeserializeSites(dataReader3, dictionary);
			}
			else
			{
				using IDataReader dataReader4 = new XmlDataReader(DataAccessRead.GetSitesContainingTerms(rawPartitionId, termSetIdMappings));
				DeserializeSites(dataReader4, dictionary);
			}
			return dictionary;
		}
	}

	internal void AddUsedTerm(Guid webAppId, Guid contentDatabaseId, Guid siteId, Guid termSetId, Guid termId)
	{
		DataAccessWrite.WriteUsedTerm(rawPartitionId, webAppId, contentDatabaseId, siteId, termSetId, termId);
	}

	internal void AddUsedTerms(Guid webAppId, Guid contentDatabaseId, Guid siteId, List<Guid> termSetIds, List<Guid> termIds)
	{
		DataAccessWrite.WriteUsedTerms(rawPartitionId, webAppId, contentDatabaseId, siteId, termSetIds, termIds);
	}

	internal void ClearUsedTerms(Guid webAppId, Guid contentDatabaseId, Guid siteId)
	{
		DataAccessWrite.WriteClearUsedTerms(rawPartitionId, webAppId, contentDatabaseId, siteId);
	}

	internal void RemovedUsedTermSet(Guid termSetId)
	{
		DataAccessWrite.RemoveUsedTermSet(rawPartitionId, termSetId);
	}

	internal string GetSessionData(out Guid termStoreId)
	{
		return DataAccessRead.GetSessionData(out termStoreId, rawPartitionId, SPRegionalSettings.GlobalServerLanguage.LCID, Resources.GetString("SystemGroupName"), Resources.GetString("SystemGroupDescription"), Resources.GetString("KeywordsTermSetName"), Resources.GetString("KeywordsTermSetDescription"), Resources.GetString("OrphanedTermsTermSetName"), Resources.GetString("OrphanedTermsTermSetDescription"), Resources.GetString("HashtagsTermSetName"), Resources.GetString("HashtagsTermSetDescription"));
	}

	internal SharedTermStore GetTermStoreData(MetadataWebServiceApplicationProxy sharedServiceProxy, TaxonomyCache cache, out bool partitionCreated)
	{
		SharedTermStore result = null;
		partitionCreated = false;
		try
		{
			Guid termStoreId;
			using IDataReader dataReader = new XmlDataReader(GetSessionData(out termStoreId));
			result = new SharedTermStore(dataReader, termStoreId, rawPartitionId, out partitionCreated);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1714971246u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Failed to get term store for proxy '{0}'. Exception: {1}", ((SPPersistedObject)sharedServiceProxy).DisplayName, ex.ToString());
			result = SharedTermStore.CreateUninitializedTermStore(rawPartitionId, ex is UnauthorizedAccessException, ((SPPersistedObject)sharedServiceProxy).DisplayName, doLogEvent: true);
			cache.SetGlobalServiceOnlineState(value: false, null, ex);
		}
		return result;
	}

	internal SharedGroup GetGroup(Guid groupGuid)
	{
		List<SharedGroup> list = null;
		using (IDataReader dataReader = new XmlDataReader(DataAccessRead.GetGroupByGuid(rawPartitionId, groupGuid)))
		{
			list = DeserializeGroup(dataReader);
		}
		SharedGroup result = null;
		if (list != null && list.Count > 0)
		{
			result = list[0];
		}
		return result;
	}

	internal SharedGroup GetGroup(int groupId)
	{
		List<int> list = new List<int>();
		list.Add(groupId);
		List<SharedGroup> groups = GetGroups(list);
		SharedGroup result = null;
		if (groups != null && groups.Count == 1)
		{
			result = groups[0];
		}
		return result;
	}

	internal List<SharedGroup> GetGroups(List<int> groupIds)
	{
		if (groupIds == null || groupIds.Count <= 0)
		{
			return new List<SharedGroup>();
		}
		List<SharedGroup> list = null;
		using (IDataReader dataReader = new XmlDataReader(DataAccessRead.GetGroups(rawPartitionId, groupIds)))
		{
			list = DeserializeGroup(dataReader);
		}
		if (list == null)
		{
			list = new List<SharedGroup>();
		}
		return list;
	}

	internal List<SharedItem> GetTerm(Guid termGuid)
	{
		List<Guid> list = new List<Guid>();
		list.Add(termGuid);
		return GetTerms(list);
	}

	internal SharedTerm GetTerm(Guid termGuid, int termSetId)
	{
		List<SharedTerm> list = null;
		using (IDataReader dataReader = new XmlDataReader(DataAccessRead.GetTerm(rawPartitionId, termGuid, termSetId)))
		{
			list = DeserializeTerms(dataReader);
		}
		if (list != null && list.Count > 0)
		{
			return list[0];
		}
		return null;
	}

	internal SharedTerm GetTerm(int termId)
	{
		if (termId <= 0)
		{
			throw new ArgumentOutOfRangeException("termId");
		}
		List<int> list = new List<int>();
		list.Add(termId);
		List<SharedTerm> terms = GetTerms(list);
		if (terms != null && terms.Count > 0)
		{
			ULS.ShipAssertTag(1868986223u, ULSCat.msoulscat_OSRV_Taxonomy, terms.Count == 1);
			return terms[0];
		}
		return null;
	}

	internal List<SharedTerm> GetTerms(ICollection<int> termIds)
	{
		if (termIds == null || termIds.Count <= 0)
		{
			return new List<SharedTerm>();
		}
		List<SharedTerm> list = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.GetTerms(rawPartitionId, termIds));
		return DeserializeTerms(dataReader);
	}

	internal List<SharedItem> GetTerms(ICollection<Guid> termGuids)
	{
		if (termGuids == null || termGuids.Count <= 0)
		{
			return new List<SharedItem>();
		}
		List<SharedItem> list = null;
		List<Guid> listWithoutDuplicates = CommonUtilities.GetListWithoutDuplicates(termGuids);
		using (IDataReader dataReader = new XmlDataReader(DataAccessRead.GetTerms(rawPartitionId, listWithoutDuplicates)))
		{
			list = Deserialize(dataReader);
		}
		if (list == null)
		{
			list = new List<SharedItem>();
		}
		return list;
	}

	internal List<SharedItem> GetTermSet(Guid termSetGuid)
	{
		List<Guid> list = new List<Guid>();
		list.Add(termSetGuid);
		return GetTermSets(list);
	}

	internal List<SharedItem> GetTermSets(ICollection<Guid> termSetGuids)
	{
		List<SharedItem> list = null;
		if (termSetGuids == null || termSetGuids.Count == 0)
		{
			return new List<SharedItem>();
		}
		string termSets = DataAccessRead.GetTermSets(rawPartitionId, termSetGuids);
		return GetTermSetsFromString(termSets);
	}

	internal static List<SharedItem> GetTermSetsFromString(string data)
	{
		List<SharedItem> list = null;
		using IDataReader dataReader = new XmlDataReader(data);
		return Deserialize(dataReader);
	}

	internal SharedTermSet GetTermSet(int termSetId)
	{
		if (termSetId <= 0)
		{
			throw new ArgumentOutOfRangeException("termSetId");
		}
		List<int> list = new List<int>();
		list.Add(termSetId);
		List<SharedTermSet> termSets = GetTermSets(list);
		if (termSets != null && termSets.Count > 0)
		{
			ULS.ShipAssertTag(1868986231u, ULSCat.msoulscat_OSRV_Taxonomy, termSets.Count == 1);
			return termSets[0];
		}
		return null;
	}

	internal List<SharedTermSet> GetTermSets(List<int> termSetIds)
	{
		if (termSetIds == null || termSetIds.Count <= 0)
		{
			return new List<SharedTermSet>();
		}
		List<SharedTermSet> list = null;
		using (IDataReader dataReader = new XmlDataReader(DataAccessRead.GetTermSets(rawPartitionId, termSetIds)))
		{
			list = DeserializeTermSet(dataReader);
		}
		if (list == null)
		{
			list = new List<SharedTermSet>();
		}
		return list;
	}

	internal List<Guid> GetSortedChildTermIds(int termSetId, int parentTermId, int locale)
	{
		List<Guid> list = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.GetSortedChildTermIds(rawPartitionId, termSetId, parentTermId, locale));
		return DeserializeGuidList(dataReader, "T", "a9");
	}

	internal List<SharedTerm> GetTermSetWithAllTerms(Guid termSetId, bool includeDeprecated, bool limitMembership)
	{
		List<SharedTerm> list = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.GetTermSetWithAllTerms(rawPartitionId, termSetId, includeDeprecated, limitMembership));
		return DeserializeTerms(dataReader);
	}

	internal List<SharedTerm> GetTermSetWithAllTerms(Guid termSetId, bool includeDeprecated)
	{
		return GetTermSetWithAllTerms(termSetId, includeDeprecated, limitMembership: false);
	}

	internal List<SharedTerm> GetTermSetWithAllTermsForDatabase(Guid contentDatabaseId, Guid termSetId, bool includeDeprecated, bool limitMembership)
	{
		List<SharedTerm> list = null;
		if (rawPartitionId != Guid.Empty)
		{
			ULS.SendTraceTag(7353437u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "this.rawPartitionId != Guid.Empty in DataAccessManager.GetTermSetWithAllTermsForDatabase()");
		}
		using (IDataReader dataReader = new XmlDataReader(DataAccessRead.GetTermSetWithAllTermsForDatabase(contentDatabaseId, termSetId, includeDeprecated, limitMembership)))
		{
			list = DeserializeTerms(dataReader);
		}
		return list ?? new List<SharedTerm>();
	}

	internal List<SharedTerm> GetDescendentTerms(int termSetId, int termId)
	{
		List<SharedTerm> list = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.GetDescendentTerms(rawPartitionId, termSetId, termId));
		return DeserializeTerms(dataReader);
	}

	internal List<ChangedItem> GetChanges(DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType)
	{
		return GetChanges(forAllPartitions: false, sinceTime, groupId, termSetId, changedItemType, changedOperationType, false);
	}

	internal List<ChangedItem> GetChanges(bool forAllPartitions, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType, bool? enforceUpdate)
	{
		List<ChangedItem> list = null;
		Guid? guid = ((!forAllPartitions) ? new Guid?(rawPartitionId) : ((Guid?)null));
		using (IDataReader dataReader = new XmlDataReader(DataAccessRead.GetChanges(guid, sinceTime, groupId, termSetId, changedItemType, changedOperationType, enforceUpdate)))
		{
			list = DeserializeChanges(dataReader);
		}
		if (list == null)
		{
			list = new List<ChangedItem>();
		}
		return list;
	}

	internal List<ChangedItem> GetChangesForDatabase(Guid contentDatabaseId, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType, bool? enforceUpdate)
	{
		List<ChangedItem> list = null;
		using (IDataReader dataReader = new XmlDataReader(DataAccessRead.GetChangesForDatabase(contentDatabaseId, sinceTime, groupId, termSetId, changedItemType, changedOperationType, enforceUpdate)))
		{
			list = DeserializeChanges(dataReader);
		}
		if (list == null)
		{
			list = new List<ChangedItem>();
		}
		return list;
	}

	internal List<DictionaryEntry> GetChangesForListSync(DateTime sinceTime, Guid webAppId)
	{
		List<DictionaryEntry> list = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.GetChangesForListSync(sinceTime, webAppId));
		return DeserializeChangesForSyncList(dataReader);
	}

	internal List<DictionaryEntry> GetChangesForListSyncForDatabase(Guid contentDatabaseId, DateTime sinceTime, Guid webAppId)
	{
		List<DictionaryEntry> list = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.GetChangesForListSyncForDatabase(contentDatabaseId, sinceTime, webAppId));
		return DeserializeChangesForSyncList(dataReader);
	}

	internal void CleanUpECMChangeLog()
	{
		DataAccessWrite.CleanUpECMChangeLog();
	}

	internal void CleanUpECMChangeLogForDatabase(Guid contentDatabaseId)
	{
		DataAccessWrite.CleanUpECMChangeLogForDatabase(contentDatabaseId);
	}

	internal List<ChangedItem> GetChangesForFullListSync(DateTime sinceTime)
	{
		List<ChangedItem> list = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.GetChangesForFullListSync(sinceTime));
		return DeserializeChanges(dataReader);
	}

	internal List<ChangedItem> GetChangesForFullListSyncForDatabase(Guid contentDatabaseId, DateTime sinceTime)
	{
		List<ChangedItem> list = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.GetChangesForFullListSyncForDatabase(contentDatabaseId, sinceTime));
		return DeserializeChanges(dataReader);
	}

	internal List<ChangedItem> GetChanges(TimeSpan sinceTimeAgo)
	{
		List<ChangedItem> list = null;
		using (IDataReader dataReader = new XmlDataReader(DataAccessRead.GetChangesOverInterval(rawPartitionId, sinceTimeAgo)))
		{
			list = DeserializeChanges(dataReader);
		}
		if (list == null)
		{
			list = new List<ChangedItem>();
		}
		return list;
	}

	internal DateTime GetChangeTime(Guid? groupGuid, Guid? termSetGuid)
	{
		DateTime result = DateTime.MinValue;
		using (IDataReader dataReader = new XmlDataReader(DataAccessRead.GetChangeTime(rawPartitionId, groupGuid, termSetGuid)))
		{
			if (dataReader.Read() && dataReader.Read() && !dataReader.IsNull("a54"))
			{
				result = dataReader.GetDateTime("a54");
			}
		}
		return result;
	}

	internal DateTime GetChangeTimeForDatabase(Guid contentDatabaseId, Guid? groupGuid, Guid? termSetGuid)
	{
		DateTime result = DateTime.MinValue;
		using (IDataReader dataReader = new XmlDataReader(DataAccessRead.GetChangeTimeForDatabase(contentDatabaseId, groupGuid, termSetGuid)))
		{
			if (dataReader.Read() && dataReader.Read() && !dataReader.IsNull("a54"))
			{
				result = dataReader.GetDateTime("a54");
			}
		}
		return result;
	}

	internal List<SharedItem> SearchTermByLabel(int? termSetId, int? anchorId, string label, int? lcid, bool defaultLabelOnly, bool includeIdPath, StringMatchOption stringMatchOption, int resultCollectionSize, bool getFullPath, int? defaultLcid, out List<int> sortedTermIds)
	{
		List<SharedItem> list = null;
		sortedTermIds = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.SearchTermByLabel(rawPartitionId, termSetId, anchorId, label, lcid, defaultLabelOnly, includeIdPath, stringMatchOption, resultCollectionSize, getFullPath, defaultLcid, isOptimized: false, getAllLocalTermSets: false, null));
		return Deserialize(dataReader, ref sortedTermIds);
	}

	internal string SearchTermByLabelAsXml(int? termSetId, int? anchorId, string label, int? lcid, bool defaultLabelOnly, bool includeIdPath, StringMatchOption stringMatchOption, int resultCollectionSize, int? defaultLcid, out List<int> sortedTermIds, bool getAllLocalTermSets, int? siteGroupId)
	{
		sortedTermIds = null;
		return DataAccessRead.SearchTermByLabel(rawPartitionId, termSetId, anchorId, label, lcid, defaultLabelOnly, includeIdPath, stringMatchOption, resultCollectionSize, getFullPath: true, defaultLcid, isOptimized: true, getAllLocalTermSets, siteGroupId);
	}

	internal string SearchTermByLabelAsXml(int? termSetId, int? anchorId, string label, int? lcid, bool defaultLabelOnly, bool includeIdPath, StringMatchOption stringMatchOption, int resultCollectionSize, int? defaultLcid, out List<int> sortedTermIds)
	{
		return SearchTermByLabelAsXml(termSetId, anchorId, label, lcid, defaultLabelOnly, includeIdPath, stringMatchOption, resultCollectionSize, defaultLcid, out sortedTermIds, getAllLocalTermSets: false, null);
	}

	internal List<SharedItem> SearchTermSetByName(string termSetName, int lcid)
	{
		List<SharedItem> list = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.SearchTermSetByName(rawPartitionId, termSetName, lcid));
		return Deserialize(dataReader);
	}

	internal List<SharedItem> SearchTermByProperty(int? termSetId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize)
	{
		List<SharedItem> list = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.SearchTermByProperty(rawPartitionId, termSetId, propertyName, propertyValue, stringMatchOption, resultCollectionSize));
		return Deserialize(dataReader);
	}

	internal List<SharedItem> GetTermSetsByLabel(string[] labels, int? lcid)
	{
		List<SharedItem> list = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.GetTermSetsByLabel(rawPartitionId, labels, lcid));
		return Deserialize(dataReader);
	}

	internal List<TermSetChange> GetChangedTermSets(DateTime sinceTime, string propertyName, string propertyValue)
	{
		List<TermSetChange> list = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.GetChangedTermSets(sinceTime, propertyName, propertyValue));
		return DeserializeChangedTermSets(dataReader);
	}

	internal List<TermSetChange> GetChangedTermSetsForDatabase(Guid contentDatabaseId, DateTime sinceTime, string propertyName, string propertyValue)
	{
		List<TermSetChange> list = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.GetChangedTermSetsForDatabase(contentDatabaseId, sinceTime, propertyName, propertyValue));
		return DeserializeChangedTermSets(dataReader);
	}

	public List<TermSetCustomProperties> SearchAllTermSetsByProperty(string propertyName, string propertyValue, int resultSize, int startId, out int endId)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		endId = 0;
		List<TermSetCustomProperties> result = null;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyMinDbPreMigrationUnexperiment))
		{
			try
			{
				using IDataReader dataReader = new XmlDataReader(DataAccessRead.SearchAllTermSetsByProperty(propertyName, propertyValue, resultSize, startId, rawPartitionId));
				result = DeserializeTermSetProperties(dataReader, out endId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4298694u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Failed to execute SearchAllTermSetsByPropertyWithPartition. Exception: {0}", ex);
				SPMonitoredScope val = new SPMonitoredScope("SearchAllTermSetsByProperty: Fall back to Expensive Query", 10000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					using IDataReader dataReader2 = new XmlDataReader(DataAccessRead.SearchAllTermSetsByProperty(propertyName, propertyValue, resultSize, startId, null));
					result = DeserializeTermSetProperties(dataReader2, out endId);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		else
		{
			using IDataReader dataReader3 = new XmlDataReader(DataAccessRead.SearchAllTermSetsByProperty(propertyName, propertyValue, resultSize, startId, rawPartitionId));
			result = DeserializeTermSetProperties(dataReader3, out endId);
		}
		return result;
	}

	internal List<SharedItem> SearchTermSetsByProperty(int? groupId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize)
	{
		List<SharedItem> list = null;
		using IDataReader dataReader = new XmlDataReader(DataAccessRead.SearchTermSetsByProperty(rawPartitionId, groupId, propertyName, propertyValue, stringMatchOption, resultCollectionSize));
		return Deserialize(dataReader);
	}

	internal void SetSearchNotified(bool isSearchNotified)
	{
		applicationProxy.SetSearchNotified(rawPartitionId, isSearchNotified);
	}

	internal void Write(string data)
	{
		DataAccessWrite.Write(data);
	}

	internal List<SharedItem> Load(string data, out SharedTermStore persistedStore)
	{
		List<SharedItem> list = null;
		using IDataReader dataReader = new XmlDataReader(data);
		persistedStore = SharedTermStore.CreatePersistedTermStore(dataReader, rawPartitionId);
		return Deserialize(dataReader);
	}

	private static void DeserializeSites(IDataReader dataReader, Dictionary<Guid, bool> returnValue)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		while (dataReader.Read())
		{
			if (dataReader.LocalName.Equals("UT", StringComparison.OrdinalIgnoreCase))
			{
				returnValue[dataReader.GetGuid("a60")] = true;
			}
		}
	}

	private static List<SharedItem> Deserialize(IDataReader dataReader, ref List<int> sortedTermIds)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		SharedObjectFactory sharedObjectFactory = new SharedObjectFactory();
		while (true)
		{
			if (dataReader.Read())
			{
				sharedObjectFactory.Process(dataReader);
			}
			else if (!dataReader.NextResult())
			{
				break;
			}
		}
		sortedTermIds = sharedObjectFactory.SharedTermOrder;
		return sharedObjectFactory.SharedObjects;
	}

	private static List<SharedItem> Deserialize(IDataReader dataReader)
	{
		List<int> sortedTermIds = new List<int>();
		return Deserialize(dataReader, ref sortedTermIds);
	}

	private static List<SharedGroup> DeserializeGroup(IDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		SharedObjectFactory sharedObjectFactory = new SharedObjectFactory();
		while (true)
		{
			if (dataReader.Read())
			{
				sharedObjectFactory.ProcessGroup(dataReader);
			}
			else if (!dataReader.NextResult())
			{
				break;
			}
		}
		return sharedObjectFactory.SharedGroupList;
	}

	private static List<SharedTerm> DeserializeTerms(IDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		SharedObjectFactory sharedObjectFactory = new SharedObjectFactory();
		while (true)
		{
			if (dataReader.Read())
			{
				sharedObjectFactory.ProcessTerm(dataReader);
			}
			else if (!dataReader.NextResult())
			{
				break;
			}
		}
		return sharedObjectFactory.SharedTermList;
	}

	private static List<SharedTermSet> DeserializeTermSet(IDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		SharedObjectFactory sharedObjectFactory = new SharedObjectFactory();
		while (true)
		{
			if (dataReader.Read())
			{
				sharedObjectFactory.ProcessTermSet(dataReader);
			}
			else if (!dataReader.NextResult())
			{
				break;
			}
		}
		return sharedObjectFactory.SharedTermSetList;
	}

	private static List<DictionaryEntry> DeserializeChangesForSyncList(IDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		SharedObjectFactory sharedObjectFactory = new SharedObjectFactory();
		dataReader.Read();
		while (true)
		{
			if (dataReader.Read())
			{
				sharedObjectFactory.ProcessChangesForSyncList(dataReader);
			}
			else if (!dataReader.NextResult())
			{
				break;
			}
		}
		return sharedObjectFactory.ChangesForSyncList;
	}

	private static List<TermSetChange> DeserializeChangedTermSets(IDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		List<TermSetChange> list = new List<TermSetChange>();
		if (dataReader.Read())
		{
			while (dataReader.Read())
			{
				list.Add(new TermSetChange
				{
					PartitionId = dataReader.GetGuid("a0"),
					TermSetId = dataReader.GetGuid("a49"),
					ChangedTime = dataReader.GetDateTime("a73")
				});
			}
		}
		return list;
	}

	private static List<TermSetCustomProperties> DeserializeTermSetProperties(IDataReader dataReader, out int endId)
	{
		endId = 0;
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		List<TermSetCustomProperties> list = new List<TermSetCustomProperties>();
		Dictionary<int, TermSetCustomProperties> dictionary = new Dictionary<int, TermSetCustomProperties>();
		if (dataReader.Read())
		{
			while (dataReader.Read())
			{
				Guid guid = dataReader.GetGuid("a0");
				int num = dataReader.GetInt("a24");
				string key = dataReader.GetString("a37");
				string value = dataReader.GetString("a38");
				if (!dictionary.ContainsKey(num))
				{
					dictionary[num] = new TermSetCustomProperties();
					dictionary[num].TermSetId = num;
					dictionary[num].PartitionId = guid;
					list.Add(dictionary[num]);
					if (num > endId)
					{
						endId = num;
					}
				}
				dictionary[num].CustomProperties[key] = value;
			}
		}
		return list;
	}

	private static List<ChangedItem> DeserializeChanges(IDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		SharedObjectFactory sharedObjectFactory = new SharedObjectFactory();
		while (true)
		{
			if (dataReader.Read())
			{
				sharedObjectFactory.ProcessChange(dataReader);
			}
			else if (!dataReader.NextResult())
			{
				break;
			}
		}
		return sharedObjectFactory.ChangedItemList;
	}

	private static List<Guid> DeserializeGuidList(IDataReader dataReader, string tableName, string columnName)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		List<Guid> list = new List<Guid>();
		while (true)
		{
			if (dataReader.Read())
			{
				string localName = dataReader.LocalName;
				if (localName.Equals(tableName, StringComparison.OrdinalIgnoreCase))
				{
					Guid guid = dataReader.GetGuid(columnName);
					list.Add(guid);
				}
			}
			else if (!dataReader.NextResult())
			{
				break;
			}
		}
		return list;
	}
}
