using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Office.Server.Search.ContentProcessing.Feeding;

public class FeedingManager
{
	private readonly List<IFeedingProvider> providers = new List<IFeedingProvider>();

	private IFeedingManagerStorage feedingManagerStorage;

	public int FeedingManagerCapacity { get; set; }

	internal IEnumerable<IFeedingProvider> Providers => providers;

	public FeedingManager()
	{
		FeedingManagerCapacity = 100000;
	}

	public void SetStorage(IFeedingManagerStorage storage)
	{
		feedingManagerStorage = storage;
	}

	public void AddProvider(IFeedingProvider provider)
	{
		if (!providers.Contains(provider))
		{
			providers.Add(provider);
			ULS.SendTraceTag(5022913u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "[Feeding manager] Provider {0} is now registered with the manager", new object[1] { provider.Name });
		}
	}

	public void DoIteration()
	{
		ULS.SendTraceTag(5022914u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "[Feeding manager] Starting iteration.");
		try
		{
			int num = UpdateProgress();
			int num2 = FeedingManagerCapacity - num;
			if (num2 > 0)
			{
				ScheduleNewFeeds(num2);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(5022915u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "[Feeding manager] Caught an exception while processing: {0}. \n{1}", new object[2] { ex3, ex3.StackTrace });
		}
		ULS.SendTraceTag(5022916u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "[Feeding manager] Done with iteration.");
	}

	private int UpdateProgress()
	{
		List<TenantFeedingStatus> feedsInProgress = feedingManagerStorage.GetFeedsInProgress();
		if (feedsInProgress.Count == 0)
		{
			return 0;
		}
		feedsInProgress.Sort((TenantFeedingStatus x, TenantFeedingStatus y) => x.LastRefeedStarted.Value.CompareTo(y.LastRefeedStarted.Value));
		ULS.SendTraceTag(5022917u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "[Feeding manager] There are {0} tenant feeds in progress.", new object[1] { feedsInProgress.Count });
		int num = 0;
		List<FeedingProviderStatus> list = new List<FeedingProviderStatus>();
		foreach (TenantFeedingStatus item in feedsInProgress)
		{
			list.Clear();
			foreach (IFeedingProvider provider in providers)
			{
				FeedingProviderStatus feedingProviderStatus = provider.GetFeedingProviderStatus(item.TenantId, item.LastRefeedStarted.Value, item.Size);
				list.Add(feedingProviderStatus);
			}
			item.UpdateStatus(list);
			item.SaveChanges();
			num += CalculateProgress(item);
		}
		return num;
	}

	private int CalculateProgress(TenantFeedingStatus tenantFeedingStatus)
	{
		int num = 0;
		foreach (TenantFeedingProviderDetails providerDetail in tenantFeedingStatus.ProviderDetails)
		{
			if (!providerDetail.IsDone)
			{
				num += providerDetail.Size - providerDetail.DocumentsFailed;
			}
		}
		return num;
	}

	private void ScheduleNewFeeds(int capacity)
	{
		ULS.SendTraceTag(5022918u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "[Feeding manager] Available capacity is {0}.", new object[1] { capacity });
		List<TenantFeedingStatus> feedsScheduled = feedingManagerStorage.GetFeedsScheduled(capacity);
		List<FeedingProviderStatus> list = new List<FeedingProviderStatus>();
		foreach (TenantFeedingStatus item in feedsScheduled)
		{
			ULS.SendTraceTag(5022919u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "[Feeding manager] Requesting refeed of tenant {0}. Capacity: {1}", new object[2] { item.TenantId, item.Size });
			list.Clear();
			foreach (IFeedingProvider provider in providers)
			{
				list.Add(provider.FeedTenant(item.TenantId));
			}
			item.UpdateStatus(list);
			item.State = FeedingState.Initiated;
			item.LastRefeedStarted = DateTime.UtcNow;
			item.SaveChanges();
		}
	}
}
