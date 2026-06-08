using System;
using System.Linq;
using Cobalt.Base.Graphing;

namespace Cobalt;

public abstract class SingleIndexChildDataElementNode<TIndexNode> : DataElementNode where TIndexNode : IndexNode
{
	private DataElementGraphNodeId _delayLoadChildId;

	private TIndexNode _child;

	public TIndexNode Child
	{
		get
		{
			if (_child != null)
			{
				return _child;
			}
			if (!_delayLoadChildId.IsNil)
			{
				using (new PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.PushLoadScope(base.TheGraph))
				{
					TIndexNode child = (TIndexNode)base.TheGraph.GetNode(_delayLoadChildId, nullIfNotFound: false);
					OnDerivedBeforeAddChild(child);
					_child = child;
					OnDerivedAfterAddChild(child);
					_delayLoadChildId = DataElementGraphNodeId.Nil;
				}
			}
			return _child;
		}
		set
		{
			if (_child != value)
			{
				if (_child != null)
				{
					OnDerivedBeforeRemoveChild(_child);
					TIndexNode child = _child;
					_child = null;
					OnDerivedAfterRemoveChild(child);
				}
				if (value != null)
				{
					OnDerivedBeforeAddChild(value);
					_child = value;
					OnDerivedAfterAddChild(_child);
				}
				_delayLoadChildId = DataElementGraphNodeId.Nil;
			}
		}
	}

	public sealed override int CountOfChildren
	{
		get
		{
			if (_child == null && _delayLoadChildId.IsNil)
			{
				return 0;
			}
			return 1;
		}
	}

	protected SingleIndexChildDataElementNode(NewArgs newArgs = null)
		: base(newArgs)
	{
	}

	protected SingleIndexChildDataElementNode(DataElement dataElement, int refCount)
		: base(dataElement, refCount)
	{
		if (dataElement.IndexNodeReferences.Count > 1)
		{
			throw new ErrorExceptionTag(23660130u, base.TheGraph.SchemaError);
		}
		_delayLoadChildId = dataElement.References.Single();
	}

	public int GetChildHash()
	{
		if (_child != null)
		{
			return _child.Id.GetHashCode();
		}
		return _delayLoadChildId.GetHashCode();
	}

	public sealed override DataElementGraphNode GetChild(int index, bool onlyIfLoaded = false)
	{
		if (onlyIfLoaded)
		{
			return _child;
		}
		TIndexNode child = Child;
		if (child != null && index == 0)
		{
			return child;
		}
		throw new ArgumentOutOfRangeException("index");
	}

	public override DataElementGraphNodeId GetChildId(int index)
	{
		if (index != 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (_child != null)
		{
			return _child.Id;
		}
		return _delayLoadChildId;
	}

	internal sealed override void ResolveDelayLoadedChildren(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		if (_child == null && !_delayLoadChildId.IsNil)
		{
			using (new PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.PushLoadScope(base.TheGraph))
			{
				TIndexNode node = nodeGetter.GetNode<TIndexNode>(_delayLoadChildId);
				OnDerivedBeforeAddChild(node);
				_child = node;
				OnDerivedAfterAddChild(node);
				_delayLoadChildId = DataElementGraphNodeId.Nil;
			}
		}
	}

	public override bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		if (other == null)
		{
			return false;
		}
		if (GetType() != other.GetType())
		{
			return false;
		}
		SingleIndexChildDataElementNode<TIndexNode> singleIndexChildDataElementNode = (SingleIndexChildDataElementNode<TIndexNode>)other;
		if (_child == null)
		{
			if (singleIndexChildDataElementNode._child == null)
			{
				return _delayLoadChildId == singleIndexChildDataElementNode._delayLoadChildId;
			}
			return _delayLoadChildId == singleIndexChildDataElementNode._child.Id;
		}
		if (singleIndexChildDataElementNode._child == null)
		{
			return _child.Id == singleIndexChildDataElementNode._delayLoadChildId;
		}
		return _child.Id == singleIndexChildDataElementNode._child.Id;
	}
}
