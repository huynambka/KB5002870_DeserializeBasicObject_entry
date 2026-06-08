using System;
using System.Collections.Generic;
using System.Threading;
using Cobalt.Base;
using Cobalt.Base.Collections;

namespace Cobalt;

public abstract class DataElementGraphStoreUpdate
{
	public struct RootUpdate
	{
		public readonly bool RootUpdated;

		public readonly DataElementGraphNode UpdatedRoot;

		public static readonly RootUpdate NoUpdate = new RootUpdate(rootUpdated: false, null);

		public DataElementGraphNodeId UpdatedRootId
		{
			get
			{
				if (UpdatedRoot == null)
				{
					return DataElementGraphNodeId.Nil;
				}
				return UpdatedRoot.Id;
			}
		}

		public RootUpdate(DataElementGraphNode updatedRoot)
		{
			RootUpdated = true;
			UpdatedRoot = updatedRoot;
		}

		private RootUpdate(bool rootUpdated, DataElementGraphNode updatedRoot)
		{
			RootUpdated = rootUpdated;
			UpdatedRoot = updatedRoot;
		}
	}

	public struct NodeCommitInfo
	{
		public DataElementGraphNode Node { get; private set; }

		public int PreviousRefCount { get; private set; }

		public NodeCommitInfo(DataElementGraphNode node, int previousRefCount)
		{
			this = default(NodeCommitInfo);
			if (node.RefCount == 0 && previousRefCount == 0)
			{
				throw new InvalidOperationException();
			}
			Node = node;
			PreviousRefCount = previousRefCount;
		}

		public override string ToString()
		{
			return Node.ToString();
		}
	}

	private static int _nextUnqiueId = 1;

	public DataElementGraphStore Store { get; private set; }

	public int UniqueInstanceId { get; private set; }

	public abstract ExtendedGuid.Allocator GuidAllocator { get; }

	public abstract BlackBoxWriter BlackBoxWriter { get; }

	protected DataElementGraphStoreUpdate(DataElementGraphStore store)
	{
		if (store.CurrentUpdate != null)
		{
			throw new InvalidOperationException("store already has a current update");
		}
		Store = store;
		Store.CurrentUpdate = this;
		UniqueInstanceId = Interlocked.Increment(ref _nextUnqiueId);
	}

	public abstract ISortedDictionary<BinaryId, DataElementGraphNodeId> GetWriteableIndexForNode(DataElementGraphNodeId id, bool useSharedIndex);

	public void Commit(DataElementGraphNew graph, object commitArgs, RootUpdate rootUpdate, IEnumerable<NodeCommitInfo> nodeCommitInfos)
	{
		OnCommit(graph, commitArgs, rootUpdate, nodeCommitInfos);
		Store.CurrentUpdate = null;
	}

	public void Abort()
	{
		OnAbort();
		Store.CurrentUpdate = null;
	}

	protected abstract void OnCommit(DataElementGraphNew graph, object commitArgs, RootUpdate rootUpdate, IEnumerable<NodeCommitInfo> nodeCommitInfos);

	protected virtual void OnAbort()
	{
	}
}
