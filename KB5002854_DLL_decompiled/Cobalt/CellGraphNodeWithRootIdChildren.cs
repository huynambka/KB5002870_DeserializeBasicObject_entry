using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Collections;

namespace Cobalt;

public abstract class CellGraphNodeWithRootIdChildren<TChild> : CellGraphNode where TChild : CellGraphNode
{
	private bool _inEnsureLoaded;

	private readonly TrackDirtyDictionary<RootId, TChild> _children;

	protected IEnumerable<ValueTuple<RootId, TChild>> RootIdChildren
	{
		get
		{
			EnsureLoaded();
			return _children.Select((KeyValuePair<RootId, TChild> kv) => new ValueTuple<RootId, TChild>(kv.Key, kv.Value));
		}
	}

	protected IEnumerable<ValueTuple<RootId, TrackDirty<TChild>>> RootIdChildrenWithTombstones
	{
		get
		{
			EnsureLoaded();
			return _children.Entries;
		}
	}

	public override IList<CellGraphNode> ChildList
	{
		get
		{
			EnsureLoaded();
			return _children.Select((KeyValuePair<RootId, TChild> kv) => kv.Value).Cast<CellGraphNode>().ToList();
		}
	}

	public override IList<CellGraphNode> ChildrenNoLoad => _children.Select((KeyValuePair<RootId, TChild> kv) => kv.Value).Cast<CellGraphNode>().ToList();

	private bool AnyChildrenDirty => _children.IsDirty;

	protected CellGraphNodeWithRootIdChildren()
	{
		_children = new TrackDirtyDictionary<RootId, TChild>();
	}

	protected TRootNode GetChildByRootId<TRootNode>(RootId rootId, bool expectSingleRoot, Func<TRootNode> funcCreateNew, Func<TChild, bool> funcCheckExistingRoot) where TRootNode : TChild
	{
		EnsureLoaded();
		if (expectSingleRoot && _children.Count > 1)
		{
			throw new ErrorExceptionTag(23659790u, base.TheCellGraph.SchemaError);
		}
		if (_children.TryGetValue(rootId, out var value))
		{
			if (!(value is TRootNode))
			{
				throw new ErrorExceptionTag(23659791u, base.TheCellGraph.SchemaError);
			}
			if (funcCheckExistingRoot != null && !funcCheckExistingRoot(value))
			{
				throw new ErrorExceptionTag(23659792u, base.TheCellGraph.SchemaError);
			}
			return (TRootNode)value;
		}
		if (funcCreateNew == null)
		{
			return null;
		}
		if (expectSingleRoot && _children.Count > 0)
		{
			throw new ErrorExceptionTag(23659793u, base.TheCellGraph.SchemaError);
		}
		TRootNode val = funcCreateNew();
		AddChild(rootId, (TChild)val);
		return val;
	}

	protected void AddChild(RootId rootId, TChild objectNode)
	{
		EnsureLoaded();
		DisconnectChild(rootId);
		OnDerivedBeforeAddChild(objectNode);
		_children[rootId] = objectNode;
		OnDerivedAfterAddChild(objectNode);
	}

	protected void DisconnectChild(RootId rootId)
	{
		EnsureLoaded();
		if (_children.TryGetValue(rootId, out var value))
		{
			OnDerivedBeforeRemoveChild(value);
			_children.Remove(rootId);
			OnDerivedAfterRemoveChild(value);
		}
	}

	protected void SetChildren(IEnumerable<ValueTuple<TChild, RootId>> desiredChildren, bool setDirty = true)
	{
		EnsureLoaded();
		ValueTuple<TChild, RootId>[] array = desiredChildren.Where((ValueTuple<TChild, RootId> desiredRoot) => _children.All((KeyValuePair<RootId, TChild> kv) => kv.Value != desiredRoot.Item1)).ToArray();
		KeyValuePair<RootId, TChild>[] array2 = _children.Where((KeyValuePair<RootId, TChild> child) => desiredChildren.All((ValueTuple<TChild, RootId> x) => x.Item1 != child.Value)).ToArray();
		ValueTuple<TChild, RootId>[] array3 = array;
		for (int num = 0; num < array3.Length; num++)
		{
			ValueTuple<TChild, RootId> valueTuple = array3[num];
			OnDerivedBeforeAddChild(valueTuple.Item1);
		}
		KeyValuePair<RootId, TChild>[] array4 = array2;
		foreach (KeyValuePair<RootId, TChild> keyValuePair in array4)
		{
			OnDerivedBeforeRemoveChild(keyValuePair.Value);
		}
		_children.Clear(setDirty);
		foreach (ValueTuple<TChild, RootId> desiredChild in desiredChildren)
		{
			_children.Add(desiredChild.Item2, desiredChild.Item1, setDirty);
		}
		ValueTuple<TChild, RootId>[] array5 = array;
		for (int num3 = 0; num3 < array5.Length; num3++)
		{
			ValueTuple<TChild, RootId> valueTuple2 = array5[num3];
			OnDerivedAfterAddChild(valueTuple2.Item1);
		}
		KeyValuePair<RootId, TChild>[] array6 = array2;
		foreach (KeyValuePair<RootId, TChild> keyValuePair2 in array6)
		{
			OnDerivedAfterRemoveChild(keyValuePair2.Value);
		}
	}

	protected void UpdateChildren(IDictionary<RootId, TChild> updatedChildren, bool setDirty = true)
	{
		EnsureLoaded();
		KeyValuePair<RootId, TChild>[] array = updatedChildren.Where((KeyValuePair<RootId, TChild> kv) => _children.GetNullIfNot(kv.Key) != kv.Value).ToArray();
		IEnumerable<KeyValuePair<RootId, TChild>> enumerable = _children.Where((KeyValuePair<RootId, TChild> kv) => updatedChildren.ContainsKey(kv.Key) && updatedChildren[kv.Key] != kv.Value);
		foreach (KeyValuePair<RootId, TChild> item in array.Where((KeyValuePair<RootId, TChild> x) => x.Value != null))
		{
			OnDerivedBeforeAddChild(item.Value);
		}
		foreach (KeyValuePair<RootId, TChild> item2 in enumerable)
		{
			OnDerivedBeforeRemoveChild(item2.Value);
		}
		KeyValuePair<RootId, TChild>[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			KeyValuePair<RootId, TChild> keyValuePair = array2[num];
			if (keyValuePair.Value != null)
			{
				_children.Add(keyValuePair.Key, keyValuePair.Value, setDirty, okIfExists: true);
			}
			else
			{
				_children.Remove(keyValuePair.Key);
			}
		}
		foreach (KeyValuePair<RootId, TChild> item3 in array.Where((KeyValuePair<RootId, TChild> x) => x.Value != null))
		{
			OnDerivedAfterAddChild(item3.Value);
		}
		foreach (KeyValuePair<RootId, TChild> item4 in enumerable)
		{
			OnDerivedAfterRemoveChild(item4.Value);
		}
	}

	public override void DisconnectChild(CellGraphNode node)
	{
		EnsureLoaded();
		RootId key = _children.FirstOrDefault((KeyValuePair<RootId, TChild> kv) => kv.Value == node).Key;
		if (!key.IsNil)
		{
			_children.Remove(key);
		}
	}

	public override void ClearTopologyDirty()
	{
		_children.ClearDirty();
		base.ClearTopologyDirty();
	}

	private void EnsureLoaded()
	{
		if (_inEnsureLoaded || base.TheCellGraph == null)
		{
			return;
		}
		try
		{
			_inEnsureLoaded = true;
			base.TheCellGraph.SetLoadInProgress();
			OnEnsureLoaded();
		}
		finally
		{
			_inEnsureLoaded = false;
			base.TheCellGraph.ClearLoadInProgress();
		}
	}

	protected virtual void OnEnsureLoaded()
	{
	}
}
