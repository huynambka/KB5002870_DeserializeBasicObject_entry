using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.BlobStorage;

public class IndexRoot : IDiagnosticDumpable
{
	private class IndexRootBinaryHeader : BinaryHeader
	{
		public static readonly BinaryHeader Singleton = new IndexRootBinaryHeader();

		private readonly byte[] _signature = BitConverter.GetBytes(7995057363512215966L);

		public override byte[] Signature => _signature;

		public override ushort VersionNumber => 1;

		public override ushort VersionNumberOldestCompatible => 1;

		public override ushort OldestVersionNumberWeCanParse => 1;

		public override bool HasVersionNumbers => true;
	}

	public class Builder
	{
		private uint _nextNodeIdToAllocate;

		private SerializedSortedArray<uint, ulong> _indexNodeIdToStorageToken;

		public BinaryId IndexId { get; private set; }

		public int BranchingFactor { get; private set; }

		public uint RootNodeId { get; set; }

		public uint NextNodeIdToAllocate => _nextNodeIdToAllocate;

		public Builder(IndexRoot indexRoot)
		{
			IndexId = indexRoot.IndexId;
			BranchingFactor = indexRoot.BranchingFactor;
			RootNodeId = indexRoot.RootNodeId;
			_nextNodeIdToAllocate = indexRoot.NextNodeIdToAllocate;
			_indexNodeIdToStorageToken = indexRoot._indexNodeIdToStorageToken.Clone();
		}

		public IndexRoot FinishBuild(BlobStore.Update.FinalizeUpdateResults finalizeUpdateResults)
		{
			foreach (KeyValuePair<BlobStore.BlobId, ulong> blobIdToStorageToken in finalizeUpdateResults.BlobIdToStorageTokens)
			{
				BlobStore.BlobId key = blobIdToStorageToken.Key;
				ulong value = blobIdToStorageToken.Value;
				if (key.BinaryId == IndexId)
				{
					_indexNodeIdToStorageToken[key.Integer] = value;
				}
			}
			SerializedSortedArray<uint, ulong> indexNodeIdToStorageToken = _indexNodeIdToStorageToken;
			_indexNodeIdToStorageToken = null;
			return new IndexRoot(IndexId, BranchingFactor, RootNodeId, _nextNodeIdToAllocate, indexNodeIdToStorageToken);
		}

		public uint AllocateNodeId()
		{
			return checked(_nextNodeIdToAllocate++);
		}
	}

	private const int IndexNodeIdLength = 4;

	private const int StorageTokenLength = 4;

	private readonly SerializedSortedArray<uint, ulong> _indexNodeIdToStorageToken;

	public BinaryId IndexId { get; private set; }

	public int BranchingFactor { get; private set; }

	public uint RootNodeId { get; private set; }

	public uint NextNodeIdToAllocate { get; private set; }

	public BlobStore.BlobId IndexRootBlobId => new BlobStore.BlobId(IndexId, 0u);

	public int CountOfNodes => _indexNodeIdToStorageToken.Count;

	public IEnumerable<KeyValuePair<uint, ulong>> NodeIds => _indexNodeIdToStorageToken;

	public FormattedString DiagnosticDumpName => "Index Root";

	public IndexRoot(BinaryId indexId, int branchingFactor)
	{
		IndexId = indexId;
		BranchingFactor = branchingFactor;
		RootNodeId = 0u;
		NextNodeIdToAllocate = 1u;
		_indexNodeIdToStorageToken = new SerializedSortedArray<uint, ulong>(4, 4, null, null, null);
	}

	public IndexRoot(BinaryId indexId, BlobStore.Blob blob)
	{
		IndexRootSerialization indexRootSerialization = CobaltSerializable.Deserialize<IndexRootSerialization>(blob.Data, IndexRootBinaryHeader.Singleton);
		IndexId = indexId;
		checked
		{
			BranchingFactor = (int)indexRootSerialization.BranchingFactor;
			RootNodeId = (uint)indexRootSerialization.RootNodeId;
			NextNodeIdToAllocate = (uint)indexRootSerialization.NextNodeId;
			_indexNodeIdToStorageToken = new SerializedSortedArray<uint, ulong>(4, 4, indexRootSerialization.NodeIdToStorageToken, null, null, null);
			if (RootNodeId >= NextNodeIdToAllocate)
			{
				throw new ErrorExceptionTag(23938336u, ErrorValue.BxStoreBTreeRootNodeInvalid);
			}
			if (_indexNodeIdToStorageToken.Keys.Any((uint x) => x >= NextNodeIdToAllocate))
			{
				throw new ErrorExceptionTag(23938337u, ErrorValue.BxStoreBTreeIndexRootContainsInvalidNodeIds);
			}
		}
	}

	public static bool IsIndexRoot(Atom data)
	{
		return IndexRootBinaryHeader.Singleton.Check(data);
	}

	private IndexRoot(BinaryId indexId, int branchingFactor, uint rootNodeId, uint nextNodeIdToAllocate, SerializedSortedArray<uint, ulong> indexNodeIdToStorageToken)
	{
		IndexId = indexId;
		BranchingFactor = branchingFactor;
		RootNodeId = rootNodeId;
		NextNodeIdToAllocate = nextNodeIdToAllocate;
		_indexNodeIdToStorageToken = indexNodeIdToStorageToken;
	}

	public bool TryGetStorageToken(uint indexNodeId, out ulong storageToken)
	{
		return _indexNodeIdToStorageToken.TryGetValue(indexNodeId, out storageToken);
	}

	public static BlobStore.BlobId GetIndexRootBlobId(BinaryId indexId)
	{
		return new BlobStore.BlobId(indexId, 0u);
	}

	public static BinaryId GetIndexIdFromIndexRootBlobId(BlobStore.BlobId blobId)
	{
		if (blobId.Integer != 0)
		{
			throw new ArgumentException();
		}
		return blobId.BinaryId;
	}

	public BlobStore.BlobId GetBlobIdForIndexNode(uint indexNodeId)
	{
		return new BlobStore.BlobId(IndexId, indexNodeId);
	}

	public static BlobStore.BlobId GetBlobIdForIndexNode(BinaryId indexId, uint indexNodeId)
	{
		return new BlobStore.BlobId(indexId, indexNodeId);
	}

	public BlobIdAndStorageToken GetBlobIdAndStorageToken(uint indexNodeId, bool nullIfNotFound = false)
	{
		if (!_indexNodeIdToStorageToken.TryGetValue(indexNodeId, out var value))
		{
			if (nullIfNotFound)
			{
				return null;
			}
			throw new ErrorExceptionTag(23938338u, ErrorValue.BxStoreNoIndexRootMappingForBTreeNode);
		}
		return new BlobIdAndStorageToken(new BlobStore.BlobId(IndexId, indexNodeId), value);
	}

	public void DeleteAllIndexBlobs(BlobStore.Update update)
	{
		update.DeleteBlob(GetIndexRootBlobId(IndexId), 0uL);
		foreach (KeyValuePair<uint, ulong> item in _indexNodeIdToStorageToken)
		{
			update.DeleteBlob(GetBlobIdForIndexNode(item.Key), item.Value);
		}
	}

	public Atom Serialize()
	{
		IndexRootSerialization indexRootSerialization = new IndexRootSerialization();
		indexRootSerialization.BranchingFactor = checked((ulong)BranchingFactor);
		indexRootSerialization.RootNodeId = RootNodeId;
		indexRootSerialization.NextNodeId = NextNodeIdToAllocate;
		indexRootSerialization.NodeIdToStorageToken = _indexNodeIdToStorageToken.Serialize();
		return CobaltSerializable.Serialize(indexRootSerialization, IndexRootBinaryHeader.Singleton);
	}

	public void PutToBlob(BlobStore.Update update)
	{
		update.PutBlob(IndexRootBlobId, Serialize(), new BlobStore.BlobProperties(2, BlobChangeFrequency.Frequent, BlobTag.General, nonAggregatable: false, storeInRoot: true), 0uL, 0uL);
	}

	public IndexRoot AdjustForRepacking(BlobStore.Update.FinalizeUpdateResults finalizeUpdateResults)
	{
		Builder builder = new Builder(this);
		return builder.FinishBuild(finalizeUpdateResults);
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("RootNodeId", RootNodeId);
		diagnosticDumpTable.AddRow("NextNodeIdToAllocate", NextNodeIdToAllocate);
		diagnosticDumpTable.AddRow("NodeId -> HostBlobId", _indexNodeIdToStorageToken);
		return diagnosticDumpTable;
	}
}
