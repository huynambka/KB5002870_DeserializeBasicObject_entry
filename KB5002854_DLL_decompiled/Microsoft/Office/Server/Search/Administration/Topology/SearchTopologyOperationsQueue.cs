using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Guid("6586818b-8cde-44c2-abb7-bf8aad0edfa2")]
internal class SearchTopologyOperationsQueue : SPPersistedObject, ISearchTopologyOperationsQueue
{
	private const string constObjectName = "TopologyOperationQueue";

	[Persisted]
	private readonly List<SearchTopologyOperation> _queue;

	[Persisted]
	private readonly Guid _applicationId;

	[Persisted]
	private List<string> _excludedHosts;

	[Persisted]
	private DateTime _lastHostExclusionModification;

	private SearchServiceApplication application;

	private string ConstellationName => FetchConstellationName();

	private SearchServiceApplication SearchApplication => application ?? (application = ((SPPersistedObject)this).Farm.GetObject(_applicationId) as SearchServiceApplication);

	public List<string> ExcludedHosts
	{
		get
		{
			SearchTopologyOperationsQueue searchTopologyOperationsQueue = (SearchTopologyOperationsQueue)((SPPersistedObject)this).Clone();
			if (searchTopologyOperationsQueue._excludedHosts == null)
			{
				return new List<string>();
			}
			if (searchTopologyOperationsQueue._excludedHosts.Count > 0)
			{
				double totalHours = (DateTime.Now - searchTopologyOperationsQueue._lastHostExclusionModification).TotalHours;
				if (totalHours > 48.0)
				{
					ULS.SendTraceTag(34927829u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Exclusion: Clearing exclusion list in constellation [{0}]", FetchConstellationName());
					ClearExcludedHosts();
					return new List<string>();
				}
			}
			return searchTopologyOperationsQueue._excludedHosts;
		}
	}

	public string QueueName => ((SPPersistedObject)this).Name;

	public int Count
	{
		get
		{
			SearchTopologyOperationsQueue searchTopologyOperationsQueue = (SearchTopologyOperationsQueue)((SPPersistedObject)this).Clone();
			return searchTopologyOperationsQueue._queue.Count;
		}
	}

	public SearchTopologyOperationsQueue()
	{
	}

	private SearchTopologyOperationsQueue(SPPersistedObject parent, string objectName)
		: base(objectName, parent)
	{
		_queue = new List<SearchTopologyOperation>();
		_excludedHosts = new List<string>();
		_applicationId = parent.Id;
		_lastHostExclusionModification = DateTime.Now;
	}

	public static ISearchTopologyOperationsQueue GetInstance(SearchServiceApplication searchServiceApplication, string constellationName)
	{
		SPPersistedObject parent = (SPPersistedObject)(object)searchServiceApplication;
		string fullObjectName = GetFullObjectName(constellationName);
		SearchTopologyOperationsQueue topologyQueue = null;
		SearchServiceApplication.CreateOrFetchIgnoreSPDuplicateObjectException($"Creating or fetching {fullObjectName} object from configDb", delegate
		{
			topologyQueue = parent.GetChild<SearchTopologyOperationsQueue>(fullObjectName);
			if ((SPPersistedObject)(object)topologyQueue == (SPPersistedObject)null)
			{
				topologyQueue = new SearchTopologyOperationsQueue(parent, fullObjectName);
				((SPPersistedObject)topologyQueue).Update();
			}
			else
			{
				topologyQueue = ((SPPersistedObject)topologyQueue).Clone() as SearchTopologyOperationsQueue;
			}
		}, null, 4);
		return topologyQueue;
	}

	private static string GetFullObjectName(string constellationName)
	{
		return string.Format("{0}-{1}", "TopologyOperationQueue", constellationName);
	}

	private string FetchConstellationName()
	{
		return ((SPPersistedObject)this).Name.Split('-')[1];
	}

	public void ClearExcludedHosts()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		((SPPersistedObject)this).RunWithConcurrencyRetries((CodeToRunWithRetries)delegate
		{
			_excludedHosts.Clear();
			((SPPersistedObject)this).Update();
		});
	}

	public void ExcludeHost(string hostname)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		((SPPersistedObject)this).RunWithConcurrencyRetries((CodeToRunWithRetries)delegate
		{
			_lastHostExclusionModification = DateTime.Now;
			ULS.SendTraceTag(34927830u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Exclusion: Updating last modified: [{0}]", _lastHostExclusionModification);
			if (!_excludedHosts.Contains(hostname))
			{
				_excludedHosts.Add(hostname);
			}
			((SPPersistedObject)this).Update();
		});
	}

	public void RemoveExcludedHost(string hostname)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		((SPPersistedObject)this).RunWithConcurrencyRetries((CodeToRunWithRetries)delegate
		{
			_lastHostExclusionModification = DateTime.Now;
			if (_excludedHosts.Contains(hostname))
			{
				_excludedHosts.Remove(hostname);
			}
			((SPPersistedObject)this).Update();
		});
	}

	public List<SearchTopologyOperation> GetAllOperations()
	{
		SearchTopologyOperationsQueue searchTopologyOperationsQueue = (SearchTopologyOperationsQueue)((SPPersistedObject)this).Clone();
		return searchTopologyOperationsQueue._queue.Select((SearchTopologyOperation op) => op.Clone()).ToList();
	}

	public bool EnqueueOperation(SearchTopologyOperation operation)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		bool isAdded = false;
		((SPPersistedObject)this).RunWithConcurrencyRetries((CodeToRunWithRetries)delegate
		{
			if (_queue.Any((SearchTopologyOperation op) => op.OperationType == operation.OperationType || op.OperationId.Equals(operation.OperationId)))
			{
				isAdded = false;
				ULS.SendTraceTag(20739224u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) EnqueueOperation => operation : [{1}] will not be added. Operations in the queue: {2}", QueueName, operation, _queue.Count);
			}
			else
			{
				ULS.SendTraceTag(20739225u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) Adding operation : [{1}] . Operations in the queue: {2}", QueueName, operation, _queue.Count);
				_queue.Add(operation);
				isAdded = true;
				((SPPersistedObject)this).Update();
			}
		});
		ULS.SendTraceTag(20739226u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) EnqueueOperation => {1} was successful: {2}. Operations in the queue: {3}", QueueName, operation, isAdded, _queue.Count);
		return isAdded;
	}

	public SearchTopologyOperation PeekAndAddSyncIfEmpty()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		string constellationName = ConstellationName;
		ISearchTopology topology = SearchApplication.ActiveTopologies.First((ISearchTopology t) => t.ConstellationName.Equals(constellationName));
		((SPPersistedObject)this).RunWithConcurrencyRetries((CodeToRunWithRetries)delegate
		{
			if (_queue.Count == 0)
			{
				ULS.SendTraceTag(20739227u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) PeekAndAddSyncIfEmpty. Queue is empty, enqueue Sync operation", QueueName);
				if (!topology.VerifyIfSynchronizeShouldExecute())
				{
					ULS.SendTraceTag(20739228u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "({0}) PeekAndAddSyncIfEmpty. Topology is in Active State and has 0 components - no Synchronize Operation will be enqueued", QueueName);
				}
				else
				{
					SearchTopologySyncOperation item = new SearchTopologySyncOperation(topology, string.Empty);
					_queue.Add(item);
					((SPPersistedObject)this).Update();
				}
			}
			else
			{
				ULS.SendTraceTag(20739229u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) PeekAndAddSyncIfEmpty. There are ({1}) operations in the queue", QueueName, _queue.Count);
			}
		});
		ULS.SendTraceTag(20739230u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) PeekAndAddSyncIfEmpty. Returning operation {1}", QueueName, _queue.FirstOrDefault());
		return _queue.FirstOrDefault();
	}

	public bool RemoveOperation(Guid operationId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		bool removed = false;
		((SPPersistedObject)this).RunWithConcurrencyRetries((CodeToRunWithRetries)delegate
		{
			if (_queue.Any((SearchTopologyOperation op) => op.OperationId.Equals(operationId)))
			{
				ULS.SendTraceTag(20739231u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) Removing operationId : [{1}]. Operations in the queue: {2}", QueueName, operationId, _queue.Count);
				SearchTopologyOperation item = _queue.First((SearchTopologyOperation op) => op.OperationId.Equals(operationId));
				removed = _queue.Remove(item);
				((SPPersistedObject)this).Update();
			}
			else
			{
				removed = true;
			}
		});
		ULS.SendTraceTag(20739232u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) RemoveOperation => (ID: {1}) was successful: {2}. Operations in the queue: {3}", QueueName, operationId, removed, _queue.Count);
		return removed;
	}

	public bool IsNextOperationHostname(string hostname)
	{
		return PeekAndAddSyncIfEmpty()?.Hostname.Equals(hostname, StringComparison.OrdinalIgnoreCase) ?? false;
	}

	public SearchTopologyOperation PeekOperation()
	{
		SearchTopologyOperationsQueue searchTopologyOperationsQueue = (SearchTopologyOperationsQueue)((SPPersistedObject)this).Clone();
		return searchTopologyOperationsQueue._queue.FirstOrDefault();
	}

	public SearchTopologyOperation GetOperation(Guid operationId)
	{
		SearchTopologyOperationsQueue searchTopologyOperationsQueue = (SearchTopologyOperationsQueue)((SPPersistedObject)this).Clone();
		return searchTopologyOperationsQueue._queue.FirstOrDefault((SearchTopologyOperation op) => op.OperationId.Equals(operationId));
	}

	public void RequeueOperation(Guid operationIdToRemove, SearchTopologyOperation operationToAdd, bool overrideExistingOperation = false)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		bool isOperationRemoved = false;
		bool isOperationAdded = false;
		((SPPersistedObject)this).RunWithConcurrencyRetries((CodeToRunWithRetries)delegate
		{
			if (_queue.Any((SearchTopologyOperation op) => op.OperationId.Equals(operationIdToRemove)))
			{
				SearchTopologyOperation item = _queue.First((SearchTopologyOperation op) => op.OperationId.Equals(operationIdToRemove));
				_queue.Remove(item);
				isOperationRemoved = true;
			}
			if (_queue.Any((SearchTopologyOperation op) => op.OperationType == operationToAdd.OperationType && !op.OperationId.Equals(operationToAdd.OperationId)) && overrideExistingOperation)
			{
				SearchTopologyOperation item2 = _queue.First((SearchTopologyOperation op) => op.OperationType == operationToAdd.OperationType);
				_queue.Remove(item2);
				_queue.Add(operationToAdd);
				isOperationAdded = true;
			}
			if (!_queue.Any((SearchTopologyOperation op) => op.OperationType == operationToAdd.OperationType || op.OperationId.Equals(operationToAdd.OperationId)))
			{
				_queue.Add(operationToAdd);
				isOperationAdded = true;
			}
			((SPPersistedObject)this).Update();
		});
		ULS.SendTraceTag(20739233u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "({0}) RequeueOperation => OperationId: {1} was removed: [{2}]. Operation: {3} was added: [{4}]. Operations in the queue: {5}", QueueName, operationIdToRemove, isOperationRemoved, operationToAdd, isOperationAdded, _queue.Count);
	}
}
