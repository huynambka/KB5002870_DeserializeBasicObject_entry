using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;

namespace Cobalt;

public abstract class BPlusTree<TKey, TValue, TNodeId> : PersistedTree<TNodeId, BPlusTree<TKey, TValue, TNodeId>.Node, BPlusTree<TKey, TValue, TNodeId>, BPlusTree<TKey, TValue, TNodeId>.Node, BPlusTree<TKey, TValue, TNodeId>.RootId, BPlusTree<TKey, TValue, TNodeId>.BTreeUpdate>, ISortedDictionary<TKey, TValue>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable where TKey : IComparable<TKey>, IEquatable<TKey> where TNodeId : IEquatable<TNodeId>
{
	public enum RootId
	{
		Default
	}

	public enum NodeType
	{
		Leaf,
		Intermediate
	}

	public abstract class BTreeUpdate : PersistedTreeUpdate
	{
		public BPlusTree<TKey, TValue, TNodeId> Tree { get; private set; }

		public int CountOfAddKeys { get; internal set; }

		public int CountOfUpdatedKeys { get; internal set; }

		public int CountOfRemovedKeys { get; internal set; }

		public int CountOfNewOrUpdatedNodes { get; private set; }

		public int CountOfDeletedNodes { get; private set; }

		protected BTreeUpdate(BPlusTree<TKey, TValue, TNodeId> tree)
			: base((PersistedGraph<TNodeId, Node, BPlusTree<TKey, TValue, TNodeId>, Node, RootId, BTreeUpdate>)tree)
		{
			Tree = tree;
		}

		public abstract TNodeId AllocateNodeId();

		protected sealed override void OnPerformCommit(object commitArgs, IEnumerable<ValueTuple<Node, DirtyReason>> nodes, IDictionary<RootId, Node> updatedRoots)
		{
			List<Tuple<TNodeId, Atom, NodeType>> list = new List<Tuple<TNodeId, Atom, NodeType>>();
			List<TNodeId> list2 = new List<TNodeId>();
			foreach (ValueTuple<Node, DirtyReason> node in nodes)
			{
				Node item = node.Item1;
				if (item.RefCount == 1)
				{
					Atom item2 = item.Serialize();
					list.Add(new Tuple<TNodeId, Atom, NodeType>(item.Id, item2, item.NodeType));
					continue;
				}
				if (item.RefCount == 0)
				{
					list2.Add(item.Id);
					continue;
				}
				throw new ShipAssertFailedException();
			}
			updatedRoots.TryGetValue(RootId.Default, out var value);
			OnPerformCommit((value != null) ? value.Id : default(TNodeId), list, list2);
			CountOfNewOrUpdatedNodes = list.Count;
			CountOfDeletedNodes = list2.Count;
		}

		protected sealed override void OnRecordRevertState(Node node)
		{
		}

		protected sealed override void OnRevertNodeStates(IEnumerable<Node> nodes)
		{
			foreach (Node node in nodes)
			{
				Atom atom = Tree.Load(node.Id);
				node.RevertLoad((atom != null) ? CobaltSerializable.Deserialize<BPlusTreeNodeData>(atom) : null);
			}
		}

		protected abstract void OnPerformCommit(TNodeId newRoot, IList<Tuple<TNodeId, Atom, NodeType>> newOrUpdatedNodes, IList<TNodeId> deletedNodes);
	}

	public class KeyCollection : ICollection<TKey>, IEnumerable<TKey>, IEnumerable
	{
		private readonly BPlusTree<TKey, TValue, TNodeId> _tree;

		public int Count => _tree.Count;

		public bool IsReadOnly => true;

		public KeyCollection(BPlusTree<TKey, TValue, TNodeId> tree)
		{
			_tree = tree;
		}

		public IEnumerator<TKey> GetEnumerator()
		{
			return _tree.Select((KeyValuePair<TKey, TValue> x) => x.Key).GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void Add(TKey item)
		{
			throw new NotSupportedException("Read only");
		}

		public void Clear()
		{
			throw new NotSupportedException("Read only");
		}

		public bool Contains(TKey item)
		{
			return _tree.ContainsKey(item);
		}

		public void CopyTo(TKey[] array, int arrayIndex)
		{
			using IEnumerator<TKey> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				TKey current = enumerator.Current;
				array[checked(arrayIndex++)] = current;
			}
		}

		public bool Remove(TKey item)
		{
			throw new NotSupportedException("Read only");
		}
	}

	public class ValueCollection : ICollection<TValue>, IEnumerable<TValue>, IEnumerable
	{
		private readonly BPlusTree<TKey, TValue, TNodeId> _tree;

		public int Count => _tree.Count;

		public bool IsReadOnly => true;

		public ValueCollection(BPlusTree<TKey, TValue, TNodeId> tree)
		{
			_tree = tree;
		}

		public IEnumerator<TValue> GetEnumerator()
		{
			return _tree.Select((KeyValuePair<TKey, TValue> x) => x.Value).GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void Add(TValue item)
		{
			throw new NotSupportedException("Read only");
		}

		public void Clear()
		{
			throw new NotSupportedException("Read only");
		}

		public bool Contains(TValue item)
		{
			foreach (KeyValuePair<TKey, TValue> item2 in _tree)
			{
				if (EqualityComparer<TValue>.Default.Equals(item2.Value, item))
				{
					return true;
				}
			}
			return false;
		}

		public void CopyTo(TValue[] array, int arrayIndex)
		{
			using IEnumerator<TValue> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				TValue current = enumerator.Current;
				array[checked(arrayIndex++)] = current;
			}
		}

		public bool Remove(TValue item)
		{
			throw new NotSupportedException("Read only");
		}
	}

	public abstract class Node : PersistedTreeNode
	{
		private readonly TNodeId _nodeId;

		public int BranchingFactor { get; private set; }

		public abstract NodeType NodeType { get; }

		public override TNodeId Id => _nodeId;

		public override ChildEdgeEqualityType ChildEdgeEqualityType => ChildEdgeEqualityType.Ordered;

		public abstract int MinNumberOfKeys { get; }

		public abstract int MaxNumberOfKeys { get; }

		public abstract int MinNumberOfChildren { get; }

		public abstract int MaxNumberOfChildren { get; }

		public IntermediateNode Parent
		{
			get
			{
				if (base.Parents.Count == 0)
				{
					return null;
				}
				if (base.Parents.Count > 1)
				{
					throw new ShipAssertFailedException("We're meant to be a tree!");
				}
				return (IntermediateNode)base.Parents[0];
			}
		}

		public bool IsRoot => Parent == null;

		public TKey Min => Keys.First();

		public TKey Max => Keys.Last();

		public abstract ICollection<TKey> Keys { get; }

		public abstract bool IsFull { get; }

		public abstract bool HasExtraEntries { get; }

		public abstract bool IsStillLargeEnough { get; }

		public TKey ParentLeftKey => Parent.GetLeftKeyForChild(this);

		public TKey ParentRightKey => Parent.GetRightKeyForChild(this);

		public bool IsZombied { get; private set; }

		protected Node(int branchingFactor, bool isConnected, TNodeId id)
			: base(isConnected)
		{
			BranchingFactor = branchingFactor;
			_nodeId = id;
		}

		public static Node Deserialize(BPlusTree<TKey, TValue, TNodeId> tree, TNodeId id, Atom data)
		{
			BPlusTreeNodeData bPlusTreeNodeData = CobaltSerializable.Deserialize<BPlusTreeNodeData>(data);
			BPlusTreeLeafNodeData bPlusTreeLeafNodeData = bPlusTreeNodeData as BPlusTreeLeafNodeData;
			BPlusTreeIntermediateNodeData bPlusTreeIntermediateNodeData = bPlusTreeNodeData as BPlusTreeIntermediateNodeData;
			if (bPlusTreeLeafNodeData != null)
			{
				return new LeafNode(tree, id, bPlusTreeLeafNodeData);
			}
			if (bPlusTreeIntermediateNodeData != null)
			{
				return new IntermediateNode(tree, id, bPlusTreeIntermediateNodeData);
			}
			throw new ErrorExceptionTag(23861084u, ErrorValue.InvalidSerialization);
		}

		public abstract Atom Serialize();

		public abstract void RevertLoad(BPlusTreeNodeData data);

		public override int GetContentHash()
		{
			return 0;
		}

		public override bool AreNodeContentsEqual(PersistedGraphNode other)
		{
			throw new NotImplementedException();
		}

		protected void SetZombied()
		{
			IsZombied = true;
		}

		public abstract void AssertInvariants();
	}

	public sealed class LeafNode : Node
	{
		private SerializedSortedArray<TKey, TValue> _keyValues;

		public int CountOfKeyValues => _keyValues.Count;

		public IEnumerable<KeyValuePair<TKey, TValue>> KeyValuePairs => _keyValues;

		public override int CountOfChildren => 0;

		public override NodeType NodeType => NodeType.Leaf;

		public override int MinNumberOfKeys
		{
			get
			{
				if (!base.IsRoot)
				{
					return base.BranchingFactor / 2;
				}
				return 0;
			}
		}

		public override int MaxNumberOfKeys => checked(base.BranchingFactor - 1);

		public override int MinNumberOfChildren => 0;

		public override int MaxNumberOfChildren => 0;

		public override ICollection<TKey> Keys => _keyValues.Keys;

		public override bool IsFull => _keyValues.Count >= MaxNumberOfKeys;

		public override bool HasExtraEntries => _keyValues.Count > MinNumberOfKeys;

		public override bool IsStillLargeEnough => _keyValues.Count >= MinNumberOfKeys;

		public LeafNode(BPlusTree<TKey, TValue, TNodeId> tree, bool isConnected, TNodeId id)
			: base(tree.Config.BranchingFactor, isConnected, id)
		{
			_keyValues = new SerializedSortedArray<TKey, TValue>(tree.Config.KeyLength, tree.Config.ValueLength, tree._keyComparer, tree._keySerializer, tree._valueSerializer);
			_keyValues.UpdateEvent += KeyValues_UpdateEvent;
			AssertInvariants();
		}

		public LeafNode(BPlusTree<TKey, TValue, TNodeId> tree, TNodeId id, BPlusTreeLeafNodeData data)
			: base(tree.Config.BranchingFactor, isConnected: true, id)
		{
			_keyValues = new SerializedSortedArray<TKey, TValue>(tree.Config.KeyLength, tree.Config.ValueLength, data.KeyValuePairSerialization, tree._keyComparer, tree._keySerializer, tree._valueSerializer);
			_keyValues.UpdateEvent += KeyValues_UpdateEvent;
			AssertInvariants();
		}

		public LeafNode(BTreeUpdate update, params KeyValuePair<TKey, TValue>[] keyValues)
			: this(update, (IEnumerable<KeyValuePair<TKey, TValue>>)keyValues)
		{
		}

		private LeafNode(BTreeUpdate update, IEnumerable<KeyValuePair<TKey, TValue>> keyValues)
			: base(update.Tree.Config.BranchingFactor, isConnected: false, update.AllocateNodeId())
		{
			_keyValues = new SerializedSortedArray<TKey, TValue>(update.Tree.Config.KeyLength, update.Tree.Config.ValueLength, update.Tree._keyComparer, update.Tree._keySerializer, update.Tree._valueSerializer);
			foreach (KeyValuePair<TKey, TValue> keyValue in keyValues)
			{
				_keyValues.Add(keyValue.Key, keyValue.Value);
			}
			AssertInvariants();
		}

		public KeyValuePair<TKey, TValue> GetAtIndex(int index)
		{
			return _keyValues.GetAtIndex(index);
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			return _keyValues.TryGetValue(key, out value);
		}

		public void ReplaceValue(TKey key, TValue newValue)
		{
			if (!_keyValues.ContainsKey(key))
			{
				throw new InvalidOperationException();
			}
			_keyValues[key] = newValue;
		}

		public bool ContainsKey(TKey key)
		{
			return _keyValues.ContainsKey(key);
		}

		public IEnumerable<KeyValuePair<TKey, TValue>> EnumerateGreaterThanOrEqual(TKey key)
		{
			return _keyValues.EnumerateGreaterThanOrEqual(key);
		}

		public IEnumerable<KeyValuePair<TKey, TValue>> EnumerateLessThanOrEqual(TKey key)
		{
			return _keyValues.EnumerateLessThanOrEqual(key);
		}

		public Node Insert(TKey key, TValue value)
		{
			if (_keyValues.ContainsKey(key))
			{
				throw new ArgumentException("An element with the same key already exists");
			}
			Node result = null;
			if (!IsFull)
			{
				_keyValues.Add(key, value);
			}
			else
			{
				LeafNode leafNode = SplitInsert(key, value);
				result = ((base.Parent == null) ? new IntermediateNode(base.TheGraph.Update, this, leafNode.Min, leafNode) : base.Parent.Insert(leafNode.Min, leafNode));
			}
			AssertInvariants();
			return result;
		}

		private LeafNode SplitInsert(TKey key, TValue value)
		{
			if (!IsFull)
			{
				throw new InvalidOperationException("SplitInsertcan only be used on full nodes");
			}
			_keyValues.Add(key, value);
			checked
			{
				int num = _keyValues.Count - unchecked(_keyValues.Count / 2);
				LeafNode result = new LeafNode(base.TheGraph.Update, _keyValues.Skip(num));
				for (int num2 = _keyValues.Count - 1; num2 >= num; num2--)
				{
					_keyValues.RemoveAt(num2);
				}
				return result;
			}
		}

		public Node Remove(TKey key)
		{
			Node result = null;
			if (!_keyValues.Remove(key))
			{
				throw new KeyNotFoundException();
			}
			if (_keyValues.Count >= MinNumberOfKeys)
			{
				AssertInvariants();
				return null;
			}
			Tuple<Node, Node> neighbors = base.Parent.GetNeighbors(this);
			LeafNode leafNode = (LeafNode)neighbors.Item1;
			LeafNode leafNode2 = (LeafNode)neighbors.Item2;
			if (leafNode != null && leafNode.HasExtraEntries)
			{
				KeyValuePair<TKey, TValue> keyValuePair = leafNode.RemoveLast();
				_keyValues.Add(keyValuePair.Key, keyValuePair.Value);
				base.Parent.ReplaceKey(base.ParentLeftKey, keyValuePair.Key);
			}
			else if (leafNode2 != null && leafNode2.HasExtraEntries)
			{
				KeyValuePair<TKey, TValue> keyValuePair2 = leafNode2.RemoveFirst();
				_keyValues.Add(keyValuePair2.Key, keyValuePair2.Value);
				base.Parent.ReplaceKey(base.ParentRightKey, leafNode2.Min);
			}
			else if (leafNode != null)
			{
				result = leafNode.Merge(this);
			}
			else
			{
				if (leafNode2 == null)
				{
					throw new ShipAssertFailedException();
				}
				result = Merge(leafNode2);
			}
			AssertInvariants();
			return result;
		}

		private Node Merge(LeafNode rightSibling)
		{
			foreach (KeyValuePair<TKey, TValue> keyValuePair in rightSibling.KeyValuePairs)
			{
				_keyValues.Add(keyValuePair.Key, keyValuePair.Value);
			}
			return base.Parent.Remove(rightSibling.ParentLeftKey);
		}

		public KeyValuePair<TKey, TValue> RemoveFirst()
		{
			if (!HasExtraEntries)
			{
				throw new InvalidOperationException();
			}
			KeyValuePair<TKey, TValue> result = _keyValues.First();
			_keyValues.RemoveAt(0);
			return result;
		}

		public KeyValuePair<TKey, TValue> RemoveLast()
		{
			if (!HasExtraEntries)
			{
				throw new InvalidOperationException();
			}
			KeyValuePair<TKey, TValue> result = _keyValues.Last();
			_keyValues.RemoveAt(checked(_keyValues.Count - 1));
			return result;
		}

		public override string ToString()
		{
			return string.Format("KeyValues=({0})", string.Join(", ", KeyValuePairs.Select((KeyValuePair<TKey, TValue> x) => $"{x.Key}/{x.Value}")));
		}

		public override Node GetChild(int index, bool onlyIfLoaded = false)
		{
			throw new ArgumentOutOfRangeException();
		}

		public override TNodeId GetChildId(int index)
		{
			throw new ArgumentOutOfRangeException();
		}

		public override int GetContentHash()
		{
			return _keyValues.GetHashCode();
		}

		public override Atom Serialize()
		{
			BPlusTreeLeafNodeData bPlusTreeLeafNodeData = new BPlusTreeLeafNodeData();
			bPlusTreeLeafNodeData.KeyValuePairSerialization = _keyValues.Serialize();
			BPlusTreeLeafNodeData obj = bPlusTreeLeafNodeData;
			return CobaltSerializable.Serialize(obj);
		}

		public override void RevertLoad(BPlusTreeNodeData data)
		{
			if (data == null)
			{
				_keyValues = new SerializedSortedArray<TKey, TValue>(base.TheGraph.Config.KeyLength, base.TheGraph.Config.ValueLength, base.TheGraph._keyComparer, base.TheGraph._keySerializer, base.TheGraph._valueSerializer);
				return;
			}
			if (!(data is BPlusTreeLeafNodeData bPlusTreeLeafNodeData))
			{
				throw new ShipAssertFailedException();
			}
			_keyValues = new SerializedSortedArray<TKey, TValue>(base.TheGraph.Config.KeyLength, base.TheGraph.Config.ValueLength, bPlusTreeLeafNodeData.KeyValuePairSerialization, base.TheGraph._keyComparer, base.TheGraph._keySerializer, base.TheGraph._valueSerializer);
		}

		public override void AssertInvariants()
		{
		}

		private void KeyValues_UpdateEvent(object sender, EventArgs e)
		{
			MarkDirty(DirtyReason.NodeContent);
			base.TheGraph.Update.MarkNodeOkIfNotChanged(this);
		}
	}

	public sealed class IntermediateNode : Node
	{
		private SerializedArray<TKey> _keys;

		private DelayLoadedChildren<Node> _children;

		private SerializedDelayLoadedList<Node, TNodeId> _serializedDelayLoadedList;

		private bool _isZombied;

		protected override IDelayLoadedChildren DerivedDelayLoadedChildrenX => _children;

		protected override bool IsDelayLoadedChildrenXImplemented => true;

		public override NodeType NodeType => NodeType.Intermediate;

		public override int MinNumberOfKeys => checked(MinNumberOfChildren - 1);

		public override int MaxNumberOfKeys => checked(MaxNumberOfChildren - 1);

		public override int MinNumberOfChildren
		{
			get
			{
				if (base.IsRoot)
				{
					return 2;
				}
				return base.BranchingFactor / 2;
			}
		}

		public override int MaxNumberOfChildren => base.BranchingFactor;

		public override ICollection<TKey> Keys => _keys;

		public override bool IsFull => _keys.Count >= MaxNumberOfKeys;

		public override bool HasExtraEntries => _keys.Count > MinNumberOfKeys;

		public override bool IsStillLargeEnough => _keys.Count >= MinNumberOfKeys;

		private IntermediateNode(BPlusTree<TKey, TValue, TNodeId> tree, bool isConnected, TNodeId id)
			: base(tree.Config.BranchingFactor, isConnected, id)
		{
			_keys = new SerializedArray<TKey>(tree.Config.ValueLength, tree._keySerializer);
			_keys.UpdateEvent += Keys_UpdateEvent;
			_serializedDelayLoadedList = new SerializedDelayLoadedList<Node, TNodeId>(tree.Config.NodeReferenceLength);
			_children = new DelayLoadedChildren<Node>(this, _serializedDelayLoadedList);
		}

		public IntermediateNode(BTreeUpdate update, Node before, TKey key, Node after)
			: this(update.Tree, isConnected: false, update.AllocateNodeId())
		{
			_keys.Add(key);
			AppendChild(before);
			AppendChild(after);
			AssertInvariants();
		}

		public IntermediateNode(BPlusTree<TKey, TValue, TNodeId> tree, TNodeId id, BPlusTreeIntermediateNodeData data)
			: this(tree, isConnected: true, id)
		{
			_keys = new SerializedArray<TKey>(tree.Config.ValueLength, data.KeySerialization, tree._keySerializer);
			_keys.UpdateEvent += Keys_UpdateEvent;
			_serializedDelayLoadedList = new SerializedDelayLoadedList<Node, TNodeId>(tree.Config.NodeReferenceLength, data.ChildIdSerialization);
			_children = new DelayLoadedChildren<Node>(this, _serializedDelayLoadedList);
			AssertInvariants();
		}

		public IntermediateNode(BTreeUpdate update, IEnumerable<TKey> keys, IEnumerable<Node> children)
			: this(update.Tree, isConnected: false, update.AllocateNodeId())
		{
			_keys.AddRange(keys);
			foreach (Node child in children)
			{
				AppendChild(child);
			}
			AssertInvariants();
		}

		private void AppendChild(Node child)
		{
			_children.Add(child);
		}

		private Node DisconnectChild(int index)
		{
			Node result = _children[index];
			_children.RemoveAt(index);
			return result;
		}

		private void AddChild(TKey key, Node rightChild)
		{
			int num = 0;
			checked
			{
				foreach (TKey key2 in _keys)
				{
					int num2 = key.CompareTo(key2);
					if (num2 == 0)
					{
						throw new InvalidOperationException("Key already exists");
					}
					if (num2 >= 0)
					{
						num++;
						continue;
					}
					break;
				}
				_keys.Insert(num, key);
				_children.Insert(num + 1, rightChild);
			}
		}

		public Node Insert(TKey key, Node rightChild)
		{
			Node result = null;
			if (!IsFull)
			{
				AddChild(key, rightChild);
			}
			else
			{
				Tuple<TKey, IntermediateNode> tuple = SplitInsert(key, rightChild);
				result = ((base.Parent == null) ? new IntermediateNode(base.TheGraph.Update, this, tuple.Item1, tuple.Item2) : base.Parent.Insert(tuple.Item1, tuple.Item2));
			}
			AssertInvariants();
			return result;
		}

		private Tuple<TKey, IntermediateNode> SplitInsert(TKey key, Node rightChild)
		{
			if (!IsFull)
			{
				throw new InvalidOperationException("SplitInsert can only be used on full nodes");
			}
			AddChild(key, rightChild);
			checked
			{
				int num = _keys.Count - unchecked(_keys.Count / 2);
				int i = num;
				int num2 = num + 1;
				int num3 = i;
				int num4 = num2;
				TKey item = _keys[i++];
				SerializedArray<TKey> serializedArray = new SerializedArray<TKey>(base.TheGraph.Config.ValueLength, base.TheGraph._keySerializer);
				List<Node> list = new List<Node>();
				for (; i < _keys.Count; i++)
				{
					serializedArray.Add(_keys[i]);
					list.Add(_children[num2++]);
				}
				list.Add(_children[num2++]);
				_keys.RemoveRange(num3, _keys.Count - num3);
				_children.RemoveRange(num4, _children.Count - num4);
				IntermediateNode item2 = new IntermediateNode(base.TheGraph.Update, serializedArray, list);
				return new Tuple<TKey, IntermediateNode>(item, item2);
			}
		}

		public Node Remove(TKey key)
		{
			Node result = null;
			int num = IndexOfKey(key);
			_keys.RemoveAt(num);
			_children.RemoveAt(checked(num + 1));
			if (IsStillLargeEnough)
			{
				AssertInvariants();
				return null;
			}
			if (base.IsRoot)
			{
				if (Keys.Count != 0 || _children.Count != 1)
				{
					throw new ShipAssertFailedException();
				}
				result = _children[0];
				_children.Clear();
				return result;
			}
			Tuple<Node, Node> neighbors = base.Parent.GetNeighbors(this);
			IntermediateNode intermediateNode = (IntermediateNode)neighbors.Item1;
			IntermediateNode intermediateNode2 = (IntermediateNode)neighbors.Item2;
			if (intermediateNode != null && intermediateNode.HasExtraEntries)
			{
				Tuple<TKey, Node> tuple = intermediateNode.RemoveLast();
				PrependKey(base.ParentLeftKey, tuple.Item2);
				base.Parent.ReplaceKey(base.ParentLeftKey, tuple.Item1);
			}
			else if (intermediateNode2 != null && intermediateNode2.HasExtraEntries)
			{
				Tuple<TKey, Node> tuple2 = intermediateNode2.RemoveFirst();
				AppendKey(base.ParentRightKey, tuple2.Item2);
				base.Parent.ReplaceKey(base.ParentRightKey, tuple2.Item1);
			}
			else if (intermediateNode != null)
			{
				result = intermediateNode.Merge(this);
			}
			else
			{
				if (intermediateNode2 == null)
				{
					throw new ShipAssertFailedException();
				}
				result = Merge(intermediateNode2);
			}
			AssertInvariants();
			return result;
		}

		private void PrependKey(TKey key, Node leftChild)
		{
			_keys.Insert(0, key);
			_children.Insert(0, leftChild);
			AssertInvariants();
		}

		private void AppendKey(TKey key, Node rightChild)
		{
			_keys.Add(key);
			_children.Add(rightChild);
			AssertInvariants();
		}

		private Node Merge(IntermediateNode sourceRightSibling)
		{
			TKey parentLeftKey = sourceRightSibling.ParentLeftKey;
			AppendKey(parentLeftKey, sourceRightSibling.DisconnectChild(0));
			for (int i = 0; i < sourceRightSibling._keys.Count; i = checked(i + 1))
			{
				AppendKey(sourceRightSibling._keys[i], sourceRightSibling.DisconnectChild(0));
			}
			sourceRightSibling._isZombied = true;
			return base.Parent.Remove(parentLeftKey);
		}

		public Tuple<TKey, Node> RemoveFirst()
		{
			if (!HasExtraEntries)
			{
				throw new InvalidOperationException();
			}
			Tuple<TKey, Node> result = new Tuple<TKey, Node>(_keys[0], _children[0]);
			_keys.RemoveAt(0);
			_children.RemoveAt(0);
			return result;
		}

		public Tuple<TKey, Node> RemoveLast()
		{
			if (!HasExtraEntries)
			{
				throw new InvalidOperationException();
			}
			checked
			{
				Tuple<TKey, Node> result = new Tuple<TKey, Node>(_keys[_keys.Count - 1], _children[_children.Count - 1]);
				_keys.RemoveAt(_keys.Count - 1);
				_children.RemoveAt(_children.Count - 1);
				return result;
			}
		}

		public void ReplaceKey(TKey oldKey, TKey newKey)
		{
			int num = _keys.IndexOf(oldKey);
			if (num < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			_keys[num] = newKey;
		}

		public Node FindChildForKey(TKey key)
		{
			AssertInvariants();
			int num = ((IList<TKey>)_keys).BinarySearch(key);
			num = ((num >= 0) ? checked(num + 1) : (~num));
			return _children[num];
		}

		public Tuple<Node, Node> GetNeighbors(Node child)
		{
			int num = IndexOfChild(child);
			checked
			{
				Node item = ((num > 0) ? _children[num - 1] : null);
				Node item2 = ((num < _children.Count - 1) ? _children[num + 1] : null);
				return new Tuple<Node, Node>(item, item2);
			}
		}

		public TKey GetLeftKeyForChild(Node child)
		{
			if (IndexOfChild(child) == 0)
			{
				throw new InvalidOperationException("child is the first child and does not have a left key");
			}
			return _keys[checked(IndexOfChild(child) - 1)];
		}

		public TKey GetRightKeyForChild(Node child)
		{
			int num = IndexOfChild(child);
			if (num >= _keys.Count)
			{
				throw new InvalidOperationException("child is the last child and does not have a right key");
			}
			return _keys[num];
		}

		public override string ToString()
		{
			return string.Format("Keys={0}", string.Join(", ", Keys));
		}

		public override int GetContentHash()
		{
			return _keys.GetHashCode();
		}

		public override Atom Serialize()
		{
			BPlusTreeIntermediateNodeData bPlusTreeIntermediateNodeData = new BPlusTreeIntermediateNodeData();
			bPlusTreeIntermediateNodeData.KeySerialization = _keys.Serialize();
			bPlusTreeIntermediateNodeData.ChildIdSerialization = _serializedDelayLoadedList.Serialize();
			BPlusTreeIntermediateNodeData obj = bPlusTreeIntermediateNodeData;
			return CobaltSerializable.Serialize(obj);
		}

		public override void RevertLoad(BPlusTreeNodeData data)
		{
			if (data == null)
			{
				_keys = new SerializedArray<TKey>(base.TheGraph.Config.ValueLength, base.TheGraph._keySerializer);
				_keys.UpdateEvent += Keys_UpdateEvent;
				_children.Clear();
				return;
			}
			if (!(data is BPlusTreeIntermediateNodeData bPlusTreeIntermediateNodeData))
			{
				throw new ShipAssertFailedException();
			}
			_keys = new SerializedArray<TKey>(base.TheGraph.Config.ValueLength, bPlusTreeIntermediateNodeData.ChildIdSerialization, base.TheGraph._keySerializer);
			_keys.UpdateEvent += Keys_UpdateEvent;
			_children.Clear();
			_serializedDelayLoadedList = new SerializedDelayLoadedList<Node, TNodeId>(base.TheGraph.Config.NodeReferenceLength, bPlusTreeIntermediateNodeData.ChildIdSerialization);
			_children = new DelayLoadedChildren<Node>(this, _serializedDelayLoadedList);
		}

		public override void AssertInvariants()
		{
			_ = _isZombied;
		}

		private int IndexOfKey(TKey key)
		{
			int num = _keys.IndexOf(key);
			if (num < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			return num;
		}

		private int IndexOfChild(Node node)
		{
			int num = _children.IndexOf(node);
			if (num < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			return num;
		}

		private void Keys_UpdateEvent(object sender, EventArgs e)
		{
			MarkDirty(DirtyReason.NodeContent);
			if (base.TheGraph != null)
			{
				base.TheGraph.Update.MarkNodeOkIfNotChanged(this);
			}
		}
	}

	private readonly KeyCollection _keyCollection;

	private readonly ValueCollection _valueCollection;

	private readonly Comparer<TKey> _keyComparer;

	private readonly IBinarySerializer<TKey> _keySerializer;

	private readonly IBinarySerializer<TValue> _valueSerializer;

	public BPlusTreeConfig Config { get; private set; }

	protected abstract TNodeId RootNodeId { get; }

	public Node Root
	{
		get
		{
			return GetRoot(RootId.Default);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			SetRoot(RootId.Default, value);
		}
	}

	public BPlusTreeMetrics Metrics { get; private set; }

	public int Count => GetDepthFirstTraverser().OfType<LeafNode>().Aggregate(0, (int acc, LeafNode x) => checked(acc + x.CountOfKeyValues));

	public bool IsReadOnly => false;

	public TValue this[TKey key]
	{
		get
		{
			LeafNode leafNode = FindLeafForKey(key, addRootIfNeeded: false);
			if (leafNode == null || !leafNode.TryGetValue(key, out var value))
			{
				throw new KeyNotFoundException();
			}
			return value;
		}
		set
		{
			LeafNode leafNode = FindLeafForKey(key, addRootIfNeeded: true);
			bool flag;
			if (!leafNode.TryGetValue(key, out var _))
			{
				flag = false;
				Node node = leafNode.Insert(key, value);
				if (node != null)
				{
					Root = node;
				}
			}
			else
			{
				flag = true;
				leafNode.ReplaceValue(key, value);
			}
			if (flag)
			{
				OnKeyUpdated(key, value);
			}
			else
			{
				OnKeyAdded(key, value);
			}
		}
	}

	public ICollection<TKey> Keys => _keyCollection;

	public ICollection<TValue> Values => _valueCollection;

	protected abstract Atom Load(TNodeId id);

	protected override bool GetNodeIdForRoot(RootId rootId, out TNodeId nodeId)
	{
		if (rootId != RootId.Default)
		{
			throw new ArgumentOutOfRangeException();
		}
		nodeId = RootNodeId;
		return !EqualityComparer<TNodeId>.Default.Equals(nodeId, default(TNodeId));
	}

	protected override IEnumerable<RootId> GetAvailableRoots()
	{
		return RootId.Default.AsEnumerable();
	}

	protected override Node Load(TNodeId id, bool nullIfNotFound)
	{
		Atom atom = Load(id);
		checked
		{
			if (atom != null)
			{
				Metrics.CountOfNodeLoads++;
				return Node.Deserialize(this, id, atom);
			}
			if (id.Equals(RootNodeId))
			{
				return new LeafNode(this, isConnected: true, RootNodeId);
			}
			if (nullIfNotFound)
			{
				return null;
			}
			throw new ErrorExceptionTag(23861082u, ErrorValue.InvalidSerialization);
		}
	}

	protected BPlusTree(BPlusTreeConfig config, Comparer<TKey> keyComparer, IBinarySerializer<TKey> keySerializer, IBinarySerializer<TValue> valueSerializer)
	{
		_keyComparer = keyComparer;
		_keySerializer = keySerializer;
		_valueSerializer = valueSerializer;
		Config = config;
		_keyCollection = new KeyCollection(this);
		_valueCollection = new ValueCollection(this);
		Metrics = new BPlusTreeMetrics();
	}

	public void AddRange(IEnumerable<KeyValuePair<TKey, TValue>> keyValuePairs)
	{
		foreach (KeyValuePair<TKey, TValue> keyValuePair in keyValuePairs)
		{
			Add(keyValuePair.Key, keyValuePair.Value);
		}
	}

	public void RemoveRange(IEnumerable<TKey> keys)
	{
		foreach (TKey key in keys)
		{
			Remove(key);
		}
	}

	public LeafNode FindLeafForKey(TKey key, bool addRootIfNeeded)
	{
		Node node = Root;
		if (node == null && addRootIfNeeded)
		{
			Root = new LeafNode(GetUpdateThrowIfNull());
			node = Root;
		}
		checked
		{
			for (IntermediateNode intermediateNode = node as IntermediateNode; intermediateNode != null; intermediateNode = node as IntermediateNode)
			{
				Metrics.NodesSearched++;
				node = intermediateNode.FindChildForKey(key);
			}
			return (LeafNode)node;
		}
	}

	public GraphIterator<Node> FindLeafIteratorForKey(TKey key, bool addRootIfNeeded, bool reverseChildOrdering)
	{
		if (Root == null && addRootIfNeeded)
		{
			Root = new LeafNode(GetUpdateThrowIfNull());
		}
		if (Root == null)
		{
			return null;
		}
		GraphIterator<Node> iterator = Root.GetIterator();
		checked
		{
			for (IntermediateNode intermediateNode = iterator.CurrentNode as IntermediateNode; intermediateNode != null; intermediateNode = iterator.CurrentNode as IntermediateNode)
			{
				Metrics.NodesSearched++;
				iterator.GoChild(intermediateNode.FindChildForKey(key));
			}
			return iterator;
		}
	}

	public void GetSerializationSizes(out IList<int> childIdSizes, out IList<int> keySizes, out IList<int> valueSizes)
	{
		childIdSizes = new List<int>();
		keySizes = new List<int>();
		valueSizes = new List<int>();
		IBinarySerializer<TNodeId> binarySerializer = BinarySerializer<TNodeId>.Get();
		checked
		{
			foreach (IntermediateNode item in GetDepthFirstTraverser().OfType<IntermediateNode>())
			{
				for (int i = 0; i < item.CountOfChildren; i++)
				{
					childIdSizes.Add((int)binarySerializer.GetBinarySerializedSize(item.GetChildId(i)));
				}
			}
			IBinarySerializer<TKey> binarySerializer2 = BinarySerializer<TKey>.Get();
			IBinarySerializer<TValue> binarySerializer3 = BinarySerializer<TValue>.Get();
			foreach (LeafNode item2 in GetDepthFirstTraverser().OfType<LeafNode>())
			{
				foreach (KeyValuePair<TKey, TValue> keyValuePair in item2.KeyValuePairs)
				{
					keySizes.Add((int)binarySerializer2.GetBinarySerializedSize(keyValuePair.Key));
					valueSizes.Add((int)binarySerializer3.GetBinarySerializedSize(keyValuePair.Value));
				}
			}
		}
	}

	public static IEnumerable<KeyValuePair<TKey, TValue>> LeafKeyValuePairs(Atom data, IBinarySerializer<TKey> keySerializer, IBinarySerializer<TValue> valueSerializer)
	{
		BPlusTreeNodeData bPlusTreeNodeData = CobaltSerializable.Deserialize<BPlusTreeNodeData>(data);
		if (!(bPlusTreeNodeData is BPlusTreeLeafNodeData bPlusTreeLeafNodeData))
		{
			throw new ErrorExceptionTag(23861083u, ErrorValue.InvalidSerialization, "Not a leaf node");
		}
		return new SerializedSortedArray<TKey, TValue>(bPlusTreeLeafNodeData.KeyValuePairSerialization, null, keySerializer, valueSerializer);
	}

	public static IEnumerable<KeyValuePair<TKey, TValue>> LeafKeyValuePairsFromArrayData(Atom data, IBinarySerializer<TKey> keySerializer, IBinarySerializer<TValue> valueSerializer)
	{
		return new SerializedSortedArray<TKey, TValue>(data, null, keySerializer, valueSerializer);
	}

	[Conditional("DEBUG")]
	public void AssertInvariants()
	{
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		foreach (LeafNode node in GetDepthFirstTraverser().OfType<LeafNode>())
		{
			foreach (KeyValuePair<TKey, TValue> keyValuePair in node.KeyValuePairs)
			{
				yield return keyValuePair;
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		Add(item.Key, item.Value);
	}

	public void Clear()
	{
		throw new NotImplementedException();
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		if (!TryGetValue(item.Key, out var value))
		{
			return false;
		}
		object obj = item.Value;
		return value.Equals(obj);
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		using IEnumerator<KeyValuePair<TKey, TValue>> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<TKey, TValue> current = enumerator.Current;
			array[checked(arrayIndex++)] = current;
		}
	}

	public virtual bool Remove(KeyValuePair<TKey, TValue> item)
	{
		LeafNode leafNode = FindLeafForKey(item.Key, addRootIfNeeded: true);
		if (leafNode.TryGetValue(item.Key, out var value))
		{
			object obj = item.Value;
			if (value.Equals(obj))
			{
				Node node = leafNode.Remove(item.Key);
				if (node != null)
				{
					Root = node;
				}
				OnKeyRemoved(item.Key);
				return true;
			}
		}
		return false;
	}

	public bool ContainsKey(TKey key)
	{
		return FindLeafForKey(key, addRootIfNeeded: false)?.ContainsKey(key) ?? false;
	}

	public void Add(TKey key, TValue value)
	{
		using (ComponentTracer.Create(ComponentId.Btree, new VerbosityMessage(Log.Level.VerboseEx, "Add key {0}", key), "Add", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\Collections\\BPlusTree.cs", 494))
		{
			LeafNode leafNode = FindLeafForKey(key, addRootIfNeeded: true);
			Node node = leafNode.Insert(key, value);
			if (node != null)
			{
				Root = node;
			}
			OnKeyAdded(key, value);
		}
	}

	public bool Remove(TKey key)
	{
		using (ComponentTracer.Create(ComponentId.Btree, new VerbosityMessage(Log.Level.VerboseEx, "Remove key {0}", key), "Remove", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\Collections\\BPlusTree.cs", 510))
		{
			LeafNode leafNode = FindLeafForKey(key, addRootIfNeeded: true);
			if (!leafNode.ContainsKey(key))
			{
				return false;
			}
			Node node = leafNode.Remove(key);
			if (node != null)
			{
				Root = node;
			}
			OnKeyRemoved(key);
			return true;
		}
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		LeafNode leafNode = FindLeafForKey(key, addRootIfNeeded: false);
		if (leafNode == null)
		{
			value = default(TValue);
			return false;
		}
		return leafNode.TryGetValue(key, out value);
	}

	public KeyValuePair<TKey, TValue> GetAtIndex(int index)
	{
		foreach (LeafNode item in GetDepthFirstTraverser().OfType<LeafNode>())
		{
			if (index < item.CountOfKeyValues)
			{
				return item.GetAtIndex(index);
			}
			index = checked(index - item.CountOfKeyValues);
		}
		throw new ArgumentOutOfRangeException();
	}

	public void SetAtIndex(int index, TValue value)
	{
		throw new NotImplementedException();
	}

	public int IndexOfKey(TKey key)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<KeyValuePair<TKey, TValue>> EnumerateGreaterThanOrEqual(TKey key)
	{
		GraphIterator<Node> iterator = FindLeafIteratorForKey(key, addRootIfNeeded: false, reverseChildOrdering: false);
		if (iterator == null)
		{
			yield break;
		}
		foreach (LeafNode node in new DepthFirstTraverser<Node>(iterator).OfType<LeafNode>())
		{
			foreach (KeyValuePair<TKey, TValue> item in node.EnumerateGreaterThanOrEqual(key))
			{
				yield return item;
			}
		}
	}

	public IEnumerable<KeyValuePair<TKey, TValue>> EnumerateLessThanOrEqual(TKey key)
	{
		GraphIterator<Node> iterator = FindLeafIteratorForKey(key, addRootIfNeeded: false, reverseChildOrdering: true);
		if (iterator == null)
		{
			yield break;
		}
		foreach (LeafNode node in new DepthFirstTraverser<Node>(iterator).OfType<LeafNode>())
		{
			foreach (KeyValuePair<TKey, TValue> item in node.EnumerateLessThanOrEqual(key))
			{
				yield return item;
			}
		}
	}

	protected virtual void OnKeyAdded(TKey key, TValue value)
	{
		checked
		{
			base.Update.CountOfAddKeys++;
		}
	}

	protected virtual void OnKeyUpdated(TKey key, TValue value)
	{
		checked
		{
			base.Update.CountOfUpdatedKeys++;
		}
	}

	protected virtual void OnKeyRemoved(TKey key)
	{
		checked
		{
			base.Update.CountOfRemovedKeys++;
		}
	}
}
