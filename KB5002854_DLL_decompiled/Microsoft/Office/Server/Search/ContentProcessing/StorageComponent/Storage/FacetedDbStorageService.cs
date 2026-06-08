using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.ContentEngine.Services.ContentPush;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Manager;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Storage.IdMapping;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Storage.Queue;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Storage.Status;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.Analytics.ContentPushStore;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.ContentProcessing.StorageComponent.Storage;

internal class FacetedDbStorageService : IMappingStorage, IStatusStorage<Status>, IQueueStorage<ProcessingDocument>
{
	private static readonly string componentName = typeof(FacetedDbStorageService).FullName;

	private SearchAnalyticsApi dbApi;

	private readonly TimeSpan pollInterval;

	private SearchServiceApplication searchApp;

	private bool searchAppInitialized;

	internal INodeLocal LocalNode { get; set; }

	private ContentPushStore SqlDatabase
	{
		get
		{
			bool flag = UpdateSearchApp();
			if (dbApi == null || flag)
			{
				dbApi = new SearchAnalyticsApi(searchApp);
			}
			return dbApi.ContentPushStore;
		}
	}

	internal FacetedDbStorageService(TimeSpan pollInterval)
	{
		this.pollInterval = pollInterval;
		searchAppInitialized = false;
	}

	private SearchServiceApplication GetSearchApp(INodeLocal localNode)
	{
		string ssaName = (string)localNode.NodeProperties["Managed.Node.SearchServiceApplicationName"];
		return SearchService.Service.SearchServiceApplications.First((SearchServiceApplication ssa) => string.Equals(ssa.ApplicationName, ssaName));
	}

	private bool UpdateSearchApp()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		SearchServiceApplication searchServiceApplication = GetSearchApp(LocalNode);
		if (searchAppInitialized)
		{
			if ((SPPersistedObject)(object)searchApp != (SPPersistedObject)null && ((SPPersistedObject)searchApp).Version == ((SPPersistedObject)searchServiceApplication).Version)
			{
				return false;
			}
			ULS.SendTraceTag(4745163u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, componentName + " : SSA object has changed");
			searchApp = searchServiceApplication;
			if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
			{
				throw new SPException("Unable to locate Search Service Application");
			}
			return true;
		}
		searchApp = GetSearchApp(LocalNode);
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new SPException("Unable to locate Search Service Application");
		}
		searchAppInitialized = true;
		return true;
	}

	public long Map(ExternalKey externalKey)
	{
		return SqlDatabase.MappingStorage.GetOrMap(externalKey);
	}

	public IList<long> Map(IList<ExternalKey> externalKeys)
	{
		return SqlDatabase.MappingStorage.GetOrMap(externalKeys.ToArray());
	}

	public ExternalKey GetMapping(long internalId)
	{
		return SqlDatabase.MappingStorage.GetReverseMapping(internalId);
	}

	public IList<ExternalKey> GetMapping(IList<long> internalIdentifiers)
	{
		IList<ExternalKey> list = new List<ExternalKey>(internalIdentifiers.Count);
		foreach (long internalIdentifier in internalIdentifiers)
		{
			list.Add(GetMapping(internalIdentifier));
		}
		return list;
	}

	public void DeleteMapping(IList<long> key)
	{
		foreach (long item in key)
		{
			DeleteMapping(item);
		}
	}

	public void DeleteMapping(long key)
	{
		SqlDatabase.MappingStorage.Remove(key);
	}

	public void Create(long id)
	{
		SqlDatabase.StatusStorage.Create(id);
	}

	public void Create(IList<long> ids)
	{
		SqlDatabase.StatusStorage.Create(ids.ToArray());
	}

	public void Update(long id, Status status)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected I4, but got Unknown
		if (status.ErrorCode > 0)
		{
			SqlDatabase.StatusStorage.Error(id, status.ErrorCode, status.ErrorMessage);
		}
		else
		{
			SqlDatabase.StatusStorage.Update(id, (int)status.State);
		}
	}

	public Status Get(long id)
	{
		return SqlDatabase.StatusStorage.Get(id);
	}

	public IList<Status> Get(IList<long> ids)
	{
		return SqlDatabase.StatusStorage.Get(ids.ToArray());
	}

	public void Remove(long id)
	{
		SqlDatabase.StatusStorage.Remove(id);
	}

	internal long[] Ressurrect(int minMinutes, int maxTryCount)
	{
		return SqlDatabase.QueueStorage.RessurrectOrDelete(minMinutes, maxTryCount);
	}

	public bool Enqueue(ProcessingDocument item)
	{
		return SqlDatabase.QueueStorage.Enqueue(item);
	}

	public bool Enqueue(ProcessingDocument[] items)
	{
		return SqlDatabase.QueueStorage.Enqueue(items);
	}

	public ProcessingDocument Dequeue()
	{
		return SqlDatabase.QueueStorage.Dequeue(1).Single();
	}

	public bool Dequeue(TimeSpan wait, out ProcessingDocument item)
	{
		ProcessingDocument[] array = SqlDatabase.QueueStorage.Dequeue(1);
		if (!array.Any())
		{
			ULS.SendTraceTag(4745164u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, componentName + " : Tried to dequeue from database storage layer but got empty result back.");
		}
		while (!array.Any() && wait > TimeSpan.Zero)
		{
			array = SqlDatabase.QueueStorage.Dequeue(1);
			Thread.Sleep(pollInterval);
			wait -= pollInterval;
		}
		if (!array.Any())
		{
			item = null;
			return false;
		}
		item = array[0];
		return true;
	}

	public bool Dequeue(int numItems, TimeSpan wait, out ProcessingDocument[] items, out int numDequeued)
	{
		numDequeued = 0;
		items = null;
		List<ProcessingDocument> list = new List<ProcessingDocument>(numItems);
		while (numDequeued < numItems && wait > TimeSpan.Zero)
		{
			items = SqlDatabase.QueueStorage.Dequeue(numItems - numDequeued);
			if (items != null)
			{
				if (items.Length == numItems)
				{
					numDequeued = numItems;
					return true;
				}
				list.AddRange(items);
				numDequeued += items.Length;
				if (numDequeued == numItems)
				{
					items = list.ToArray();
					return true;
				}
			}
			Thread.Sleep(pollInterval);
			wait -= pollInterval;
		}
		if (items == null)
		{
			return false;
		}
		items = list.ToArray();
		return true;
	}

	public void Complete(long item)
	{
		SqlDatabase.QueueStorage.Complete(item);
	}

	public void Abandon(long item)
	{
		SqlDatabase.QueueStorage.Abandon(item);
	}
}
