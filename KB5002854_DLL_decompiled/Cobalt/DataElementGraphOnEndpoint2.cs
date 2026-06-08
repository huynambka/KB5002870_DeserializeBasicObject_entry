using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;

namespace Cobalt;

public class DataElementGraphOnEndpoint2 : DataElementGraph
{
	private class CoherencyState
	{
		private StorageIndex _coherencyStorageIndex;

		private DataElementCollection _dataElementsForCoherencyCheck;

		private bool _newGraph;

		public bool NewGraph => _newGraph;

		public CoherencyState(bool newGraph)
		{
			_newGraph = newGraph;
			_coherencyStorageIndex = new StorageIndex.Builder().FinishBuild();
			_dataElementsForCoherencyCheck = new DataElementCollection();
		}

		public void Update(StorageIndex storageIndex, DataElementCollection dataElements)
		{
			StorageIndex.Builder builder = new StorageIndex.Builder();
			foreach (IndexEntry indexEntry in storageIndex.IndexEntries)
			{
				if (indexEntry.IndexNodeType != IndexNodeType.RevisionId)
				{
					builder.AddEntry(indexEntry);
				}
			}
			foreach (IndexEntry indexEntry2 in _coherencyStorageIndex.IndexEntries)
			{
				if (!storageIndex.ContainsEntriesFor(indexEntry2.Edge.SourceNodeId))
				{
					builder.AddEntry(indexEntry2);
				}
			}
			_coherencyStorageIndex = builder.FinishBuild();
			_dataElementsForCoherencyCheck = new DataElementCollection();
			foreach (IndexEntry indexEntry3 in _coherencyStorageIndex.IndexEntries)
			{
				if (indexEntry3.IndexNodeType != IndexNodeType.RevisionId && dataElements.TryGetDataElement(indexEntry3.Edge.TargetNodeId, out var dataElement))
				{
					_dataElementsForCoherencyCheck.AddDataElement(dataElement);
				}
			}
			_newGraph = false;
		}

		public void AddToPutChanges(PutChangesRequest request)
		{
			request.RequestDataElementCollection.AddDataElement(_coherencyStorageIndex);
			request.RequestDataElementCollection.AddDataElements(_dataElementsForCoherencyCheck);
			request.Input.StorageIndexIdExpected = ((_coherencyStorageIndex != null) ? _coherencyStorageIndex.Id : DataElementId.Nil);
		}
	}

	public delegate void RoundtripEventHandler(Roundtrip roundtrip);

	private Roundtrip _roundtrip;

	private bool _havePerformedInitialDownload;

	private readonly CobaltEndpoint _endpoint;

	private readonly DataElementGraphOnEndpointConfig _config;

	private ExtendedGuid.Allocator _allocator;

	private StorageIndex _cachedStorageIndex;

	private readonly DataElementCollection _cachedDataElements;

	private Knowledge _currentKnowledgeState;

	private readonly CoherencyState _coherencyState;

	private readonly FilePartitionId _filePartitionId;

	public CobaltEndpoint CobaltEndpoint => _endpoint;

	public override Knowledge CurrentKnowledgeState
	{
		get
		{
			EnsureDownloaded();
			return _currentKnowledgeState;
		}
	}

	public override ExtendedGuid.Allocator ExtendedGuidAllocator => _allocator;

	public event RoundtripEventHandler OnBeforeExecuteRoundtrip;

	public event RoundtripEventHandler OnAfterExecuteRoundtrip;

	public DataElementGraphOnEndpoint2(CobaltEndpoint endpoint, DataElementGraphOnEndpointConfig config = null, bool newGraph = false, FilePartitionId? filePartitionId = null)
		: base(assignStoreSerialNumbers: false)
	{
		_endpoint = endpoint;
		_filePartitionId = (filePartitionId.HasValue ? filePartitionId.Value : FilePartitionId.Content);
		_config = config ?? new DataElementGraphOnEndpointConfig();
		_coherencyState = new CoherencyState(newGraph);
		_cachedStorageIndex = new StorageIndex.Builder().FinishBuild();
		_cachedDataElements = new DataElementCollection();
	}

	protected override ArrayGuid OnGetStoredCellStorageSchemaId()
	{
		EnsureDownloaded();
		if (!_cachedStorageIndex.RootEdge.HasValue)
		{
			return ArrayGuid.Empty;
		}
		if (!_cachedDataElements.TryGetDataElement<StorageManifest>(_cachedStorageIndex.RootEdge.Value.TargetNodeId, out var dataElement, falseIfWrongType: false) || dataElement == null)
		{
			return ArrayGuid.Empty;
		}
		return dataElement.SchemaId;
	}

	protected override DataElement OnGetCachedDataElement(DataElementId dataElementId)
	{
		EnsureDownloaded();
		return _cachedDataElements.GetDataElement<DataElement>(dataElementId, nullIfNotFound: true);
	}

	protected override IEnumerable<DataElement> OnCacheDataElements(ImmutableList<DataElementId> dataElementIds)
	{
		EnsureDownloaded();
		Roundtrip roundtrip = CobaltEndpoint.CreateRoundtrip();
		QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
		queryChangesRequest.Input = new QueryChangesRequest.InputType
		{
			TheFilter = new FilterDataElementIds(dataElementIds)
		};
		roundtrip.Execute();
		roundtrip.ThrowIfAnyError();
		DataElementCollection responseDataElementCollection = roundtrip.CellRequestBatchOption.Output.ResponseDataElementCollection;
		_cachedDataElements.AddDataElements(responseDataElementCollection);
		return responseDataElementCollection;
	}

	protected override DataElementCollection OnGetDataElementFragments(DataElementId dataElementId, SerialNumberKnowledge serialNumberKnowledge, ulong quota)
	{
		throw new NotSupportedException();
	}

	protected override DataElementInfo OnGetDataElementInfo(DataElementId dataElementId, bool nullIfNotFound)
	{
		EnsureDownloaded();
		DataElement dataElement = GetDataElement(dataElementId, nullIfNotFound, excludedDataOk: true);
		if (dataElement == null)
		{
			return null;
		}
		return new DataElementInfo(1073741823, dataElement.Type, dataElement.SerialNumber, dataElement.SerializedSize, dataElement.ComputeCrc32Checksum(), dataElement.DataElementReferences, dataElement.IndexNodeReferences);
	}

	protected override bool OnGetIndexEntry(IndexNodeId key, out IndexEntry indexEntry, out int refCount, out int cellRefCount)
	{
		EnsureDownloaded();
		if (!_cachedStorageIndex.TryGetEdge(new DataElementGraphNodeId(key), BinaryId.Nil, out var edge))
		{
			indexEntry = null;
			refCount = 0;
			cellRefCount = 0;
			return false;
		}
		indexEntry = new IndexEntry(edge, key.IndexNodeType);
		refCount = 0;
		cellRefCount = 0;
		return true;
	}

	protected override DataElement OnAddDataElement(DataElement dataElement, bool assignStoreSerialNumbers)
	{
		_roundtrip.CellRequestBatchOption.Input.RequestDataElementCollection.AddDataElement(dataElement);
		_cachedDataElements.AddDataElement(dataElement);
		return dataElement;
	}

	protected override SerialNumber OnAllocateIndexSerialNumber()
	{
		return SerialNumber.New();
	}

	protected override void OnStartUpdateTransaction(StoreUpdateOptions options = null)
	{
		if (options != null && options.TransactionContext != TransactionContext.Normal)
		{
			throw new NotSupportedException("Multi-session is not supported on this implementation");
		}
		_roundtrip = _endpoint.CreateRoundtrip();
	}

	protected override void OnCommitUpdateTransaction(ICollection<KeyValuePair<Node, bool>> pendingNodes, SerialNumberKnowledge.Builder serialNumberKnowledgeBuilder, ulong clientCurrentWaterline, Knowledge clientCurrentKnowledge, out ulong updatedWaterline, TransactionContext transactionContext, IReadOnlyList<ContentProperty> contentPropertyUpdates)
	{
		if (_roundtrip == null)
		{
			throw new InvalidOperationException("StartUpdateTransaction not called");
		}
		StorageIndex.Builder builder = new StorageIndex.Builder();
		foreach (KeyValuePair<Node, bool> pendingNode in pendingNodes)
		{
			if (!pendingNode.Value)
			{
				if (pendingNode.Key is DataElementNode dataElementNode)
				{
					_ = pendingNode.Key.RefCount;
					_roundtrip.RequestDataElementCollection.AddDataElement(dataElementNode.TheDataElement);
				}
				if (pendingNode.Key is IndexNode indexNode)
				{
					_ = pendingNode.Key.RefCount;
					builder.AddEntry(indexNode.IndexEntry);
				}
			}
		}
		StorageIndex storageIndex = builder.FinishBuild();
		_roundtrip.RequestDataElementCollection.AddDataElement(storageIndex);
		PutChangesRequest putChangesRequest = _roundtrip.PutChanges();
		putChangesRequest.Input = new PutChangesRequest.InputType
		{
			StorageIndexId = storageIndex.Id,
			ExtendedCoherencyUpdate = base.IsExtendedCoherencyUpdate,
			ClientKnowledge = _currentKnowledgeState
		};
		putChangesRequest.PartitionId = _filePartitionId;
		_coherencyState.AddToPutChanges(putChangesRequest);
		AllocateExtendedGuidRangeRequest allocateExtendedGuidRangeRequest = null;
		if (_allocator != null)
		{
			_roundtrip.CellRequestBatchOption.Input.ReservedExtendedGuidRangeUsed = new ExtendedGuidRange(_allocator.PreAllocatedGuid, _allocator.PreAllocatedIntegerRangeUsed);
			allocateExtendedGuidRangeRequest = _roundtrip.AllocateExtendedGuidRange();
			allocateExtendedGuidRangeRequest.Input = new AllocateExtendedGuidRangeRequest.InputType
			{
				RequestedIdCount = uint.MaxValue,
				OpportunisticallyReserve = true
			};
			allocateExtendedGuidRangeRequest.AddDependency(new RequestDependency(putChangesRequest, null));
			_allocator.ForceNewGuid();
		}
		if (this.OnBeforeExecuteRoundtrip != null)
		{
			this.OnBeforeExecuteRoundtrip(_roundtrip);
		}
		_roundtrip.Execute();
		if (this.OnAfterExecuteRoundtrip != null)
		{
			this.OnAfterExecuteRoundtrip(_roundtrip);
		}
		_roundtrip.ThrowIfAnyError();
		_cachedDataElements.AddDataElements(_roundtrip.RequestDataElementCollection);
		_currentKnowledgeState = Knowledge.Merge(_currentKnowledgeState, putChangesRequest.Output.ResultantKnowledge);
		_coherencyState.Update(storageIndex, _cachedDataElements);
		if (allocateExtendedGuidRangeRequest != null && allocateExtendedGuidRangeRequest.CompletedSuccessfully)
		{
			_allocator = new ExtendedGuid.Allocator(allocateExtendedGuidRangeRequest.Output.GuidComponent, allocateExtendedGuidRangeRequest.Output.IntegerRange);
		}
		_roundtrip = null;
		updatedWaterline = clientCurrentWaterline;
	}

	protected override void OnRefresh(bool prefetchTopology)
	{
		Download(full: true);
	}

	protected override IEnumerable<IndexNodeId> OnIncrementalRefresh(bool prefetchTopology)
	{
		Download(full: false);
		_havePerformedInitialDownload = true;
		return null;
	}

	public override void GetDataElementIds(out IEnumerable<DataElementId> dataElementIds, out IEnumerable<IndexNodeId> keys)
	{
		EnsureDownloaded();
		dataElementIds = from dataElement in _cachedDataElements
			where !dataElement.IsEphemeral
			select dataElement.Id;
		keys = (IEnumerable<IndexNodeId>)_cachedStorageIndex.IndexNodeReferences;
	}

	private void EnsureDownloaded()
	{
		if (!_havePerformedInitialDownload)
		{
			Download(full: false);
			_havePerformedInitialDownload = true;
		}
	}

	private void Download(bool full)
	{
		if (_coherencyState.NewGraph)
		{
			return;
		}
		int num = 0;
		AllocateExtendedGuidRangeRequest allocateExtendedGuidRangeRequest = null;
		QueryChangesRequest queryChangesRequest;
		bool flag2;
		do
		{
			Roundtrip roundtrip = _endpoint.CreateRoundtrip();
			if (_config.HashToData != null && num == 0)
			{
				roundtrip.CellRequestBatchOption.Input.RequestHashesInsteadOfData = true;
			}
			queryChangesRequest = roundtrip.QueryChanges();
			queryChangesRequest.Input = new QueryChangesRequest.InputType
			{
				Knowledge = (full ? null : _currentKnowledgeState)
			};
			queryChangesRequest.PartitionId = _filePartitionId;
			if (!_config.DisableTopologyFetch)
			{
				queryChangesRequest.Input.TheFilter = new FilterCustom(FilterCustom.GenericFdaTopologyFilter, null);
			}
			if (_config.OpportunisticallyReserveIds)
			{
				allocateExtendedGuidRangeRequest = roundtrip.AllocateExtendedGuidRange();
				allocateExtendedGuidRangeRequest.Input = new AllocateExtendedGuidRangeRequest.InputType
				{
					RequestedIdCount = uint.MaxValue,
					OpportunisticallyReserve = true
				};
			}
			if (this.OnBeforeExecuteRoundtrip != null)
			{
				this.OnBeforeExecuteRoundtrip(roundtrip);
			}
			roundtrip.Execute();
			if (this.OnAfterExecuteRoundtrip != null)
			{
				this.OnAfterExecuteRoundtrip(roundtrip);
			}
			queryChangesRequest.ThrowIfError();
			bool flag = false;
			if (_config.HashToData != null)
			{
				foreach (DataElement item in roundtrip.CellRequestBatchOption.Output.ResponseDataElementCollection)
				{
					if (item.IsIncomplete)
					{
						Atom atom = _config.HashToData(item.Hashes);
						if (atom == null)
						{
							flag = true;
							break;
						}
						_cachedDataElements.AddDataElement(DataElement.RecombineHashedData(item, atom));
					}
					else
					{
						_cachedDataElements.AddDataElement(item);
					}
				}
			}
			else
			{
				_cachedDataElements.AddDataElements(roundtrip.CellRequestBatchOption.Output.ResponseDataElementCollection);
			}
			flag2 = flag && num == 0;
			num = checked(num + 1);
		}
		while (flag2);
		StorageIndex storageIndex = ((!queryChangesRequest.Output.StorageIndexId.IsNil) ? _cachedDataElements.GetDataElement<StorageIndex>(queryChangesRequest.Output.StorageIndexId) : StorageIndex.Empty);
		_cachedStorageIndex = StorageIndex.MergeStorageIndexes(storageIndex, _cachedStorageIndex, index1Wins: true);
		_currentKnowledgeState = Knowledge.Merge(_currentKnowledgeState, queryChangesRequest.Output.LearnedKnowledge);
		_coherencyState.Update(storageIndex, _cachedDataElements);
		if (_config.OpportunisticallyReserveIds && allocateExtendedGuidRangeRequest != null && allocateExtendedGuidRangeRequest.CompletedSuccessfully)
		{
			if (_allocator == null && !allocateExtendedGuidRangeRequest.Output.GuidComponent.IsEmpty && !allocateExtendedGuidRangeRequest.Output.IntegerRange.IsNil)
			{
				_allocator = new ExtendedGuid.Allocator(allocateExtendedGuidRangeRequest.Output.GuidComponent, allocateExtendedGuidRangeRequest.Output.IntegerRange);
			}
		}
		else
		{
			_allocator = null;
		}
		foreach (DataElementGraphNodeId item2 in storageIndex.Records.Select((IndexNodeRecord entry) => entry.NodeId))
		{
			LoadInvalidateIndexNode(item2.AsIndexNodeId);
		}
	}
}
