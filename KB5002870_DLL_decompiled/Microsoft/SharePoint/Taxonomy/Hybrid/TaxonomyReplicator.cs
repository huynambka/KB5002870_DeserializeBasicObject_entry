using System;
using System.Collections.Generic;
using System.Net;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal class TaxonomyReplicator : ITaxonomyReplicator
{
	private const int MaxFetchItemRetryTimes = 3;

	private const int MinBatchSize = 16;

	private const int MaxBatchSize = 256;

	private const int ThrottlingErrorTooManyRequests = 429;

	private const int ThrottlingErrorServiceUnavaliable = 503;

	private RemoteService remoteService;

	private LocalService localService;

	private UserPrincipalNameMapper userPrincipalNameMapper;

	public TaxonomyReplicator(TermStore remoteTermStore, TermStore localTermStore, UserPrincipalNameMapper userPrincipalNameMapper, bool treatSiteCollectionGroupAsSpecial = true)
	{
		remoteService = new RemoteService(remoteTermStore, fetchSpecialGroupIds: true, treatSiteCollectionGroupAsSpecial);
		localService = new LocalService(localTermStore);
		this.userPrincipalNameMapper = userPrincipalNameMapper;
	}

	public HybridTaxonomyStatus Replicate(bool isIncremental, bool isFullProperties, HashSet<Guid> targetGroupIds, DateTime lastReplicationTime, out DateTime lastChangedItemTime)
	{
		ULS.SendTraceTag(18932809u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting replication.");
		if (lastReplicationTime == DateTime.MinValue)
		{
			isIncremental = false;
		}
		PrerequisiteChecker prerequisiteChecker = new PrerequisiteChecker(remoteService, localService);
		prerequisiteChecker.CheckReplicationPrerequisite(targetGroupIds);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("IsIncremental", isIncremental);
		TaxonomyUserEngagement.WriteLog("SharePointHybridTaxonomy_ReplicationStarted", dictionary);
		RemoteDataPack remoteDataPack = FetchRemoteItemsWithRetry(isIncremental, isFullProperties, targetGroupIds, lastReplicationTime, 3);
		IUpdateItemsAlgorithm updateItemsAlgorithm = LocalService.GetUpdateItemsAlgorithm(isIncremental);
		HybridTaxonomyStatus hybridTaxonomyStatus = localService.UpdateTaxonomyItems(updateItemsAlgorithm, userPrincipalNameMapper, remoteDataPack, isFullProperties, lastReplicationTime == DateTime.MinValue, targetGroupIds);
		lastChangedItemTime = remoteDataPack.LastChangedItemTime;
		if ((hybridTaxonomyStatus & HybridTaxonomyStatus.ItemOperationFailure) == 0)
		{
			dictionary.Clear();
			dictionary.Add("ModifiedGroupCount", remoteDataPack.GroupCollection.Count);
			dictionary.Add("ModifiedTermSetCount", remoteDataPack.TermSetCollection.Count);
			dictionary.Add("ModifiedTermCount", remoteDataPack.TermCollection.Count);
			dictionary.Add("DeletedGroupCount", remoteDataPack.DeletedGroupIds.Count);
			dictionary.Add("DeletedTermSetCount", remoteDataPack.DeletedTermSetIds.Count);
			dictionary.Add("DeletedTermCount", remoteDataPack.DeletedTermIds.Count);
			TaxonomyUserEngagement.WriteLog("SharePointHybridTaxonomy_ReplicationItemCount", dictionary);
		}
		ULS.SendTraceTag(18932810u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished replication.");
		return hybridTaxonomyStatus;
	}

	public RemoteDataPack FetchRemoteItemsWithRetry(bool isIncremental, bool isFullProperties, HashSet<Guid> targetGroupIds, DateTime lastReplicationTime, int retryCount)
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		int num = 1;
		int num2 = 256;
		while (num <= retryCount)
		{
			ULS.SendTraceTag(19772933u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Fetching items attempts {0}. Batch size {1}.", num, num2);
			try
			{
				IFetchItemsAlgorithm fetchItemsAlgorithm = RemoteService.GetFetchItemsAlgorithm(isIncremental, num2);
				if (fetchItemsAlgorithm is FetchIncrementalItemsAlgorithm fetchIncrementalItemsAlgorithm)
				{
					fetchIncrementalItemsAlgorithm.LocalTermSetIds = localService.LocalTermSetIds;
				}
				return remoteService.FetchTaxonomyItems(fetchItemsAlgorithm, isFullProperties, lastReplicationTime, targetGroupIds);
			}
			catch (WebException ex)
			{
				if (ex.Response is HttpWebResponse httpWebResponse && (httpWebResponse.StatusCode == (HttpStatusCode)429 || httpWebResponse.StatusCode == HttpStatusCode.ServiceUnavailable))
				{
					ULS.SendTraceTag(19772934u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Replication CSOM request was throttled by SPO or AFD. Error code: {0}", httpWebResponse.StatusCode.ToString());
					num2 = ((num2 / 2 < 16) ? 16 : (num2 / 2));
					num = checked(num + 1);
					continue;
				}
				throw;
			}
		}
		throw new SPException(Resources.GetString("TaxonomyOnlineServiceUnavailable"), -2);
	}
}
