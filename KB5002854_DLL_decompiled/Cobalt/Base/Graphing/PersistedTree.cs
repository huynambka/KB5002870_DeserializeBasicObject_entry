using System;

namespace Cobalt.Base.Graphing;

public abstract class PersistedTree<TId, TNode, TGraph, TRootNode, TRootId, TUpdate> : PersistedGraph<TId, TNode, TGraph, TRootNode, TRootId, TUpdate> where TId : IEquatable<TId> where TNode : PersistedGraph<TId, TNode, TGraph, TRootNode, TRootId, TUpdate>.PersistedGraphNode where TGraph : PersistedTree<TId, TNode, TGraph, TRootNode, TRootId, TUpdate> where TRootNode : TNode where TUpdate : PersistedTree<TId, TNode, TGraph, TRootNode, TRootId, TUpdate>.PersistedTreeUpdate
{
	public abstract class PersistedTreeNode : PersistedGraphNode
	{
		protected PersistedTreeNode(bool isConnected)
			: base(isConnected ? 1 : 0)
		{
		}

		protected override void OnBeforeConnect(NodeParent nodeParent)
		{
			base.OnBeforeConnect(nodeParent);
			if (base.Parents.Count >= 1)
			{
				throw new ShipAssertFailedException("A node in a tree cannot have multiple parents");
			}
		}
	}

	public abstract class PersistedTreeUpdate : PersistedGraphUpdate
	{
		protected PersistedTreeUpdate(PersistedGraph<TId, TNode, TGraph, TRootNode, TRootId, TUpdate> graph)
			: base(graph)
		{
		}
	}
}
