using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Collections;

namespace Cobalt.Base.Graphing;

public abstract class PersistedGraph<TId, TNode, TGraph, TRootNode, TRootId, TUpdate> : Graph<TNode, TGraph> where TId : IEquatable<TId> where TNode : PersistedGraph<TId, TNode, TGraph, TRootNode, TRootId, TUpdate>.PersistedGraphNode where TGraph : PersistedGraph<TId, TNode, TGraph, TRootNode, TRootId, TUpdate> where TRootNode : TNode where TUpdate : PersistedGraph<TId, TNode, TGraph, TRootNode, TRootId, TUpdate>.PersistedGraphUpdate
{
	public abstract class PersistedGraphNode : GraphNode<TNode, TGraph>, IObjectWithId<TId>
	{
		public class DelayLoadedChildrenBase<TDelayLoadedList, TChildNode> : IDelayLoadedChildren, IEquatable<IDelayLoadedChildren>, IList<TChildNode>, ICollection<TChildNode>, IEnumerable<TChildNode>, IEnumerable where TDelayLoadedList : IDelayLoadedList<TChildNode, TId> where TChildNode : TNode
		{
			private static readonly Guid UpdateChildrenKillSwitchId = new Guid("{C7259D03-901D-4FD1-9A52-0FA2136949CA}");

			protected PersistedGraphNode OwningNode;

			protected TDelayLoadedList DelayLoadedList;

			public int CountOfChildren => DelayLoadedList.Count;

			public int CountOfLoadedChildren => DelayLoadedList.CountOfLoaded;

			public IEnumerable<TId> NodeIds => DelayLoadedList.ElementIds;

			public bool AllChildrenLoaded => DelayLoadedList.AreAllLoaded;

			IEnumerable<TNode> IDelayLoadedChildren.ChildrenForceLoad
			{
				get
				{
					foreach (IDelayLoadedListElementAccessor<TChildNode, TId> elementAccessor in DelayLoadedList.GetAccessors())
					{
						if (elementAccessor.LoadedElement == null)
						{
							Load(elementAccessor);
						}
						yield return (TNode)elementAccessor.LoadedElement;
					}
				}
			}

			public IEnumerable<TChildNode> ChildrenForceLoad
			{
				get
				{
					foreach (IDelayLoadedListElementAccessor<TChildNode, TId> elementAccessor in DelayLoadedList.GetAccessors())
					{
						if (elementAccessor.LoadedElement == null)
						{
							Load(elementAccessor);
						}
						yield return elementAccessor.LoadedElement;
					}
				}
			}

			public IEnumerable<TNode> LoadedChildren => DelayLoadedList.LoadedElements;

			public ChildEdgeEqualityType ChildEdgeEqualityType
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			public int Count => DelayLoadedList.Count;

			public bool IsReadOnly => false;

			public virtual TChildNode this[int index]
			{
				get
				{
					return GetChild(index, onlyIfLoaded: false);
				}
				set
				{
					if (value == null)
					{
						throw new ArgumentNullException();
					}
					TChildNode val = null;
					if (DelayLoadedList.IsLoaded(index))
					{
						val = DelayLoadedList.GetLoadedElement(index);
						OwningNode.OnDerivedBeforeRemoveChild((TNode)val);
					}
					OwningNode.OnDerivedBeforeAddChild((TNode)value);
					DelayLoadedList.SetElement(index, value);
					OwningNode.OnDerivedAfterAddChild((TNode)value);
					if (val != null)
					{
						OwningNode.OnDerivedAfterRemoveChild((TNode)val);
					}
				}
			}

			public DelayLoadedChildrenBase(PersistedGraphNode owningNode, TDelayLoadedList delayLoadedList)
			{
				OwningNode = owningNode;
				foreach (TChildNode loadedElement in delayLoadedList.LoadedElements)
				{
					OwningNode.OnDerivedBeforeAddChild((TNode)loadedElement);
				}
				DelayLoadedList = delayLoadedList;
				foreach (TChildNode loadedElement2 in delayLoadedList.LoadedElements)
				{
					OwningNode.OnDerivedAfterAddChild((TNode)loadedElement2);
				}
			}

			public bool IsChildLoaded(int index)
			{
				return DelayLoadedList.IsLoaded(index);
			}

			TNode IDelayLoadedChildren.GetChild(int index, bool onlyIfLoaded)
			{
				return (TNode)GetChild(index, onlyIfLoaded);
			}

			public TChildNode GetChild(int index, bool onlyIfLoaded)
			{
				if (!onlyIfLoaded)
				{
					Load(index);
				}
				if (!DelayLoadedList.IsLoaded(index))
				{
					return null;
				}
				return DelayLoadedList.GetLoadedElement(index);
			}

			public TId GetChildId(int index)
			{
				return DelayLoadedList.GetElementId(index);
			}

			public void ResolveDelayLoadedChildren(NodeGetter nodeGetter)
			{
				using (new PushLoadScope(OwningNode.TheGraph))
				{
					foreach (IDelayLoadedListElementAccessor<TChildNode, TId> accessor in DelayLoadedList.GetAccessors())
					{
						if (accessor.LoadedElement == null)
						{
							TChildNode node = nodeGetter.GetNode<TChildNode>(accessor.Id);
							OwningNode.OnDerivedBeforeAddChild((TNode)node);
							accessor.SetLoaded(node);
							OwningNode.OnDerivedAfterAddChild((TNode)node);
						}
					}
				}
			}

			public void Append(TNode node)
			{
				if (node == null)
				{
					throw new ArgumentNullException();
				}
				if (!(node is TChildNode element))
				{
					throw new ArgumentOutOfRangeException($"node must be of type {typeof(TChildNode).FullName}");
				}
				OwningNode.OnDerivedBeforeAddChild(node);
				DelayLoadedList.Add(element);
				OwningNode.OnDerivedAfterAddChild(node);
			}

			public virtual int Remove(TId id)
			{
				int num = DelayLoadedList.IndexOf(id);
				if (num < 0)
				{
					return -1;
				}
				if (DelayLoadedList.IsLoaded(num))
				{
					TChildNode loadedElement = DelayLoadedList.GetLoadedElement(num);
					OwningNode.OnDerivedBeforeRemoveChild((TNode)loadedElement);
					DelayLoadedList.RemoveAt(num);
					OwningNode.OnDerivedAfterRemoveChild((TNode)loadedElement);
				}
				else
				{
					DelayLoadedList.RemoveAt(num);
				}
				return num;
			}

			public virtual void RemoveRange(int index, int count)
			{
				List<TChildNode> list = new List<TChildNode>(count);
				checked
				{
					for (int i = index; i < index + count; i++)
					{
						if (DelayLoadedList.IsLoaded(i))
						{
							TChildNode loadedElement = DelayLoadedList.GetLoadedElement(i);
							list.Add(loadedElement);
							OwningNode.OnDerivedBeforeRemoveChild((TNode)loadedElement);
						}
					}
					DelayLoadedList.RemoveRange(index, count);
					foreach (TChildNode item in list)
					{
						OwningNode.OnDerivedAfterRemoveChild((TNode)item);
					}
				}
			}

			public virtual void UpdateChildren(IEnumerable<TChildNode> nodes)
			{
				UpdateChildren((TDelayLoadedList)(object)new SimpleDelayLoadedList<TChildNode, TId>(nodes));
			}

			public virtual void UpdateChildren(IEnumerable<TId> ids)
			{
				UpdateChildren((TDelayLoadedList)(object)new SimpleDelayLoadedList<TChildNode, TId>(ids));
			}

			public virtual void UpdateChildren(TDelayLoadedList updatedChildren)
			{
				if (KillSwitch.IsActive(UpdateChildrenKillSwitchId, "4/13/2018", "UpdateChildrenKillSwitchId"))
				{
					UpdateChildren_KillSwitched(updatedChildren);
					return;
				}
				TGraph theGraph = OwningNode.TheGraph;
				List<TNode> list = new List<TNode>();
				HashSet<TId> hashSet = new HashSet<TId>();
				HashSet<TChildNode> hashSet2 = new HashSet<TChildNode>(DelayLoadedList.LoadedElements, EqualityComparer<object>.Default);
				foreach (IDelayLoadedListElementAccessor<TChildNode, TId> accessor in updatedChildren.GetAccessors())
				{
					if (accessor.LoadedElement != null)
					{
						TChildNode loadedElement = accessor.LoadedElement;
						if (!loadedElement.Parents.Contains(OwningNode))
						{
							list.Add((TNode)accessor.LoadedElement);
						}
						hashSet2.Remove(accessor.LoadedElement);
					}
					else
					{
						TId id = accessor.Id;
						TNode node = theGraph.GetNode(id, nullIfNotFound: true, onlyIfLoaded: true);
						if (node != null)
						{
							if (!node.Parents.Contains(OwningNode))
							{
								list.Add(node);
							}
							hashSet2.Remove((TChildNode)node);
						}
					}
					hashSet.Add(accessor.Id);
				}
				foreach (TNode item in list)
				{
					OwningNode.OnDerivedBeforeAddChild(item);
				}
				foreach (TChildNode item2 in hashSet2)
				{
					OwningNode.OnDerivedBeforeRemoveChild((TNode)item2);
				}
				DelayLoadedList = updatedChildren;
				foreach (TNode item3 in list)
				{
					OwningNode.OnDerivedAfterAddChild(item3);
				}
				foreach (TChildNode item4 in hashSet2)
				{
					OwningNode.OnDerivedAfterRemoveChild((TNode)item4);
				}
			}

			public virtual void UpdateChildren_KillSwitched(TDelayLoadedList delayLoadedList)
			{
				TGraph theGraph = OwningNode.TheGraph;
				List<TNode> list = new List<TNode>();
				HashSet<TNode> hashSet = new HashSet<TNode>(DelayLoadedList.LoadedElements, EqualityComparer<object>.Default);
				for (int i = 0; i < delayLoadedList.Count; i = checked(i + 1))
				{
					if (delayLoadedList.IsLoaded(i))
					{
						TChildNode loadedElement = delayLoadedList.GetLoadedElement(i);
						if (!loadedElement.Parents.Contains(OwningNode))
						{
							list.Add((TNode)loadedElement);
						}
						hashSet.Remove((TNode)loadedElement);
						continue;
					}
					TId elementId = delayLoadedList.GetElementId(i);
					TNode node = theGraph.GetNode(elementId, nullIfNotFound: true, onlyIfLoaded: true);
					if (node != null && !node.Parents.Contains(OwningNode))
					{
						list.Add(node);
					}
					if (node != null)
					{
						hashSet.Remove(node);
					}
				}
				foreach (TNode item in list)
				{
					OwningNode.OnDerivedBeforeAddChild(item);
				}
				foreach (TNode item2 in hashSet)
				{
					OwningNode.OnDerivedBeforeRemoveChild(item2);
				}
				DelayLoadedList = delayLoadedList;
				foreach (TNode item3 in list)
				{
					OwningNode.OnDerivedAfterAddChild(item3);
				}
				foreach (TNode item4 in hashSet)
				{
					OwningNode.OnDerivedAfterRemoveChild(item4);
				}
			}

			public IEnumerator<TChildNode> GetEnumerator()
			{
				for (int i = 0; i < Count; i = checked(i + 1))
				{
					yield return GetChild(i, onlyIfLoaded: false);
				}
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return GetEnumerator();
			}

			public virtual void Add(TChildNode node)
			{
				if (node == null)
				{
					throw new ArgumentNullException();
				}
				OwningNode.OnDerivedBeforeAddChild((TNode)node);
				DelayLoadedList.Add(node);
				OwningNode.OnDerivedAfterAddChild((TNode)node);
			}

			public virtual void Clear()
			{
				RemoveRange(0, Count);
			}

			public bool Contains(TChildNode item)
			{
				throw new NotImplementedException();
			}

			public void CopyTo(TChildNode[] array, int arrayIndex)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (arrayIndex < 0)
				{
					throw new ArgumentOutOfRangeException("arrayIndex");
				}
				checked
				{
					if (arrayIndex + Count > array.Length)
					{
						throw new ArgumentException();
					}
					using IEnumerator<TChildNode> enumerator = GetEnumerator();
					while (enumerator.MoveNext())
					{
						TChildNode current = enumerator.Current;
						array[arrayIndex++] = current;
					}
				}
			}

			public virtual bool Remove(TChildNode item)
			{
				ref TDelayLoadedList delayLoadedList = ref DelayLoadedList;
				TId id = item.Id;
				int num = delayLoadedList.IndexOf(id);
				if (num < 0)
				{
					return false;
				}
				OwningNode.OnDerivedBeforeRemoveChild((TNode)item);
				DelayLoadedList.RemoveAt(num);
				OwningNode.OnDerivedAfterRemoveChild((TNode)item);
				return true;
			}

			public int IndexOf(TChildNode item)
			{
				return DelayLoadedList.IndexOf(item);
			}

			public virtual void Insert(int index, TChildNode item)
			{
				OwningNode.OnDerivedBeforeAddChild((TNode)item);
				DelayLoadedList.Insert(index, item);
				OwningNode.OnDerivedAfterAddChild((TNode)item);
			}

			public virtual void RemoveAt(int index)
			{
				TChildNode val = this[index];
				OwningNode.OnDerivedBeforeRemoveChild((TNode)val);
				DelayLoadedList.RemoveAt(index);
				OwningNode.OnDerivedAfterRemoveChild((TNode)val);
			}

			public bool Equals(IDelayLoadedChildren other)
			{
				if (other == null)
				{
					return false;
				}
				if (DelayLoadedList.Count != other.CountOfChildren)
				{
					return false;
				}
				return DelayLoadedList.ElementIds.SequenceEqual(other.NodeIds);
			}

			public int GetChildrenHash()
			{
				int num = 0;
				foreach (TId elementId in DelayLoadedList.ElementIds)
				{
					num = Hashing.CombineHashes(num, elementId.GetHashCode());
				}
				return num;
			}

			private void Load(int index)
			{
				if (DelayLoadedList.IsLoaded(index))
				{
					return;
				}
				using (new PushLoadScope(OwningNode.TheGraph))
				{
					TGraph theGraph = OwningNode.TheGraph;
					TChildNode val = (TChildNode)theGraph.GetNode(DelayLoadedList.GetElementId(index), nullIfNotFound: false);
					OwningNode.OnDerivedBeforeAddChild((TNode)val);
					DelayLoadedList.SetLoaded(index, val);
					OwningNode.OnDerivedAfterAddChild((TNode)val);
				}
			}

			private void Load(IDelayLoadedListElementAccessor<TChildNode, TId> foo)
			{
				if (foo.LoadedElement != null)
				{
					return;
				}
				using (new PushLoadScope(OwningNode.TheGraph))
				{
					TGraph theGraph = OwningNode.TheGraph;
					TChildNode val = (TChildNode)theGraph.GetNode(foo.Id, nullIfNotFound: false);
					OwningNode.OnDerivedBeforeAddChild((TNode)val);
					foo.SetLoaded(val);
					OwningNode.OnDerivedAfterAddChild((TNode)val);
				}
			}
		}

		public class DelayLoadedChildren<TChildNode> : DelayLoadedChildrenBase<IDelayLoadedList<TChildNode, TId>, TChildNode> where TChildNode : TNode
		{
			public class RevertState
			{
				private readonly IDelayLoadedList<TChildNode, TId> _children;

				public RevertState(DelayLoadedChildren<TChildNode> delayLoadedChildren)
				{
					_children = delayLoadedChildren.DelayLoadedList.Clone();
				}

				public void Revert(DelayLoadedChildren<TChildNode> delayLoadedChildren)
				{
					delayLoadedChildren.UpdateChildren(_children);
				}

				public override string ToString()
				{
					if (_children.Count <= 20)
					{
						return string.Join(", ", _children.ElementIds);
					}
					return string.Format("{0} (truncated)", string.Join(", ", _children.ElementIds.Take(20)));
				}
			}

			public DelayLoadedChildren(PersistedGraphNode owningNode, IDelayLoadedList<TChildNode, TId> delayLoadedList)
				: base(owningNode, delayLoadedList)
			{
			}

			public DelayLoadedChildren(PersistedGraphNode owningNode)
				: base(owningNode, (IDelayLoadedList<TChildNode, TId>)new SimpleDelayLoadedList<TChildNode, TId>())
			{
			}

			public DelayLoadedChildren(PersistedGraphNode parent, IEnumerable<TId> childReferences)
				: base(parent, (IDelayLoadedList<TChildNode, TId>)new SimpleDelayLoadedList<TChildNode, TId>(childReferences))
			{
			}

			public DelayLoadedChildren(PersistedGraphNode parent, IEnumerable<TChildNode> children)
				: base(parent, (IDelayLoadedList<TChildNode, TId>)new SimpleDelayLoadedList<TChildNode, TId>(children))
			{
			}
		}

		public class ByTypeDelayLoadedChildrenBase : DelayLoadedChildrenBase<IByTypeDelayLoadedList<TNode, TId>, TNode>
		{
			public ByTypeDelayLoadedChildrenBase(PersistedGraphNode parent, IByTypeDelayLoadedList<TNode, TId> delayLoadedList)
				: base(parent, delayLoadedList)
			{
			}

			public bool HasChild<TChildNode>() where TChildNode : TNode
			{
				return DelayLoadedList.IsElementPresent<TChildNode>();
			}

			public TChildNode GetChild<TChildNode>(bool onlyIfLoaded, bool nullIfNotExist) where TChildNode : TNode
			{
				if (!DelayLoadedList.IsElementPresent<TChildNode>())
				{
					if (!nullIfNotExist)
					{
						throw new InvalidOperationException();
					}
					return null;
				}
				if (!onlyIfLoaded)
				{
					Load<TChildNode>();
				}
				if (!DelayLoadedList.IsLoaded<TChildNode>())
				{
					return null;
				}
				return (TChildNode)DelayLoadedList.GetLoadedElement<TChildNode>();
			}

			public TId GetChildId<TChildNode>() where TChildNode : TNode
			{
				return DelayLoadedList.GetElementId<TChildNode>();
			}

			public void SetChild<TChildNode>(TChildNode child) where TChildNode : TNode
			{
				if (DelayLoadedList.IsElementPresent<TChildNode>())
				{
					if (DelayLoadedList.IsLoaded<TChildNode>())
					{
						TNode loadedElement = DelayLoadedList.GetLoadedElement<TChildNode>();
						OwningNode.OnDerivedBeforeRemoveChild(loadedElement);
						DelayLoadedList.Remove<TChildNode>();
						OwningNode.OnDerivedAfterRemoveChild(loadedElement);
					}
					else
					{
						DelayLoadedList.Remove<TChildNode>();
					}
				}
				if (child != null)
				{
					OwningNode.OnDerivedBeforeAddChild((TNode)child);
					DelayLoadedList.Set(child);
					OwningNode.OnDerivedAfterAddChild((TNode)child);
				}
			}

			private void Load<TChildNode>() where TChildNode : TNode
			{
				if (DelayLoadedList.IsLoaded<TChildNode>())
				{
					return;
				}
				using (new PushLoadScope(OwningNode.TheGraph))
				{
					TGraph theGraph = OwningNode.TheGraph;
					TChildNode val = (TChildNode)theGraph.GetNode(DelayLoadedList.GetElementId<TChildNode>(), nullIfNotFound: false);
					OwningNode.OnDerivedBeforeAddChild((TNode)val);
					DelayLoadedList.SetLoaded(val);
					OwningNode.OnDerivedAfterAddChild((TNode)val);
				}
			}
		}

		public class ByTypeDelayLoadedChildren<TChildNode> : ByTypeDelayLoadedChildrenBase where TChildNode : TNode
		{
			public ByTypeDelayLoadedChildren(PersistedGraphNode parent)
				: base(parent, (IByTypeDelayLoadedList<TNode, TId>)new ByTypeDelayLoadedList<TChildNode, TNode, TId>())
			{
			}

			public ByTypeDelayLoadedChildren(PersistedGraphNode parent, TId nodeId1)
				: base(parent, (IByTypeDelayLoadedList<TNode, TId>)new ByTypeDelayLoadedList<TChildNode, TNode, TId>(nodeId1))
			{
			}

			public ByTypeDelayLoadedChildren(PersistedGraphNode parent, TChildNode node1)
				: base(parent, (IByTypeDelayLoadedList<TNode, TId>)new ByTypeDelayLoadedList<TChildNode, TNode, TId>(node1))
			{
			}

			public TChildNode GetChild(bool onlyIfLoaded, bool nullIfNotExist)
			{
				return GetChild<TChildNode>(onlyIfLoaded, nullIfNotExist);
			}

			public TId GetChildId()
			{
				return GetChildId<TChildNode>();
			}

			public override void UpdateChildren(IEnumerable<TId> ids)
			{
				UpdateChildren(new ByTypeDelayLoadedList<TChildNode, TNode, TId>(ids, ErrorValue.StreamGraphSchemaInvalid));
			}
		}

		public class ByTypeDelayLoadedChildren<TChildNode1, TChildNode2> : ByTypeDelayLoadedChildrenBase where TChildNode1 : TNode where TChildNode2 : TNode
		{
			public ByTypeDelayLoadedChildren(PersistedGraphNode parent)
				: base(parent, (IByTypeDelayLoadedList<TNode, TId>)new ByTypeDelayLoadedList<TChildNode1, TChildNode2, TNode, TId>())
			{
			}

			public ByTypeDelayLoadedChildren(PersistedGraphNode parent, TId nodeId1, TId nodeId2)
				: base(parent, (IByTypeDelayLoadedList<TNode, TId>)new ByTypeDelayLoadedList<TChildNode1, TChildNode2, TNode, TId>(nodeId1, nodeId2))
			{
			}

			public ByTypeDelayLoadedChildren(PersistedGraphNode parent, TChildNode1 node1, TChildNode2 node2)
				: base(parent, (IByTypeDelayLoadedList<TNode, TId>)new ByTypeDelayLoadedList<TChildNode1, TChildNode2, TNode, TId>(node1, node2))
			{
			}

			public override void UpdateChildren(IEnumerable<TId> ids)
			{
				UpdateChildren(new ByTypeDelayLoadedList<TChildNode1, TChildNode2, TNode, TId>(ids, ErrorValue.StreamGraphSchemaInvalid));
			}
		}

		public class DelayLoadedChildren<TChildNode, TEdgeData> : DelayLoadedChildrenBase<IDelayLoadedList<TChildNode, TId>, TChildNode> where TChildNode : TNode
		{
			public class RevertState
			{
				private readonly IDelayLoadedList<TChildNode, TId> _children;

				private readonly TEdgeData[] _edges;

				public RevertState(DelayLoadedChildren<TChildNode, TEdgeData> delayLoadedChildren)
				{
					_children = delayLoadedChildren.DelayLoadedList.Clone();
					_edges = delayLoadedChildren._edges.ToArray();
				}

				public void Revert(DelayLoadedChildren<TChildNode, TEdgeData> delayLoadedChildren)
				{
					delayLoadedChildren.UpdateChildren(_children, _edges);
				}

				public override string ToString()
				{
					if (_children.Count <= 20)
					{
						return string.Join(", ", _children.ElementIds);
					}
					return string.Format("{0} (truncated)", string.Join(", ", _children.ElementIds.Take(20)));
				}
			}

			private List<TEdgeData> _edges;

			public IEnumerable<ValueTuple<TId, TEdgeData>> IdsAndEdges => base.NodeIds.Zip(_edges, (TId id, TEdgeData edge) => new ValueTuple<TId, TEdgeData>(id, edge));

			public IEnumerable<ValueTuple<TChildNode, TEdgeData>> ChildrenAndEdgesForceLoad
			{
				get
				{
					for (int i = 0; i < base.Count; i = checked(i + 1))
					{
						yield return new ValueTuple<TChildNode, TEdgeData>(GetChild(i, onlyIfLoaded: false), _edges[i]);
					}
				}
			}

			public override TChildNode this[int index]
			{
				set
				{
					base[index] = value;
					_edges[index] = default(TEdgeData);
				}
			}

			public DelayLoadedChildren(PersistedGraphNode owningNode, IDelayLoadedList<TChildNode, TId> delayLoadedList, IEnumerable<TEdgeData> edges)
				: base(owningNode, delayLoadedList)
			{
				_edges = new List<TEdgeData>(edges);
			}

			public DelayLoadedChildren(PersistedGraphNode owningNode)
				: this(owningNode, (IDelayLoadedList<TChildNode, TId>)new SimpleDelayLoadedList<TChildNode, TId>(), Enumerable.Empty<TEdgeData>())
			{
			}

			public DelayLoadedChildren(PersistedGraphNode parent, IEnumerable<ValueTuple<TId, TEdgeData>> childReferences)
				: this(parent, (IDelayLoadedList<TChildNode, TId>)new SimpleDelayLoadedList<TChildNode, TId>(childReferences.Select((ValueTuple<TId, TEdgeData> x) => x.Item1)), childReferences.Select((ValueTuple<TId, TEdgeData> x) => x.Item2))
			{
			}

			public DelayLoadedChildren(PersistedGraphNode parent, IEnumerable<ValueTuple<TChildNode, TEdgeData>> childReferences)
				: this(parent, (IDelayLoadedList<TChildNode, TId>)new SimpleDelayLoadedList<TChildNode, TId>(childReferences.Select((ValueTuple<TChildNode, TEdgeData> x) => x.Item1)), childReferences.Select((ValueTuple<TChildNode, TEdgeData> x) => x.Item2))
			{
			}

			public int IndexOf(TEdgeData edgeData)
			{
				return _edges.IndexOf((TEdgeData x) => EqualityComparer<TEdgeData>.Default.Equals(x, edgeData));
			}

			public TEdgeData GetEdgeData(int index)
			{
				return _edges[index];
			}

			public TEdgeData GetEdgeData(TChildNode child)
			{
				int num = IndexOf(child);
				if (num < 0)
				{
					return default(TEdgeData);
				}
				return _edges[num];
			}

			public TNodeWithEdge GetChildByEdgeData<TNodeWithEdge>(TEdgeData edgeData, bool expectSingleChild, Func<TNodeWithEdge> funcCreateNew, Func<TChildNode, bool> funcCheckExistingChild) where TNodeWithEdge : TChildNode
			{
				if (expectSingleChild && base.Count > 1)
				{
					TGraph theGraph = OwningNode.TheGraph;
					throw new ErrorExceptionTag(25257569u, theGraph.SchemaError);
				}
				int num = IndexOf(edgeData);
				if (num >= 0)
				{
					TChildNode child = GetChild(num, onlyIfLoaded: false);
					if (!(child is TNodeWithEdge))
					{
						TGraph theGraph2 = OwningNode.TheGraph;
						throw new ErrorExceptionTag(25257570u, theGraph2.SchemaError);
					}
					if (funcCheckExistingChild != null && !funcCheckExistingChild((TChildNode)(TNodeWithEdge)child))
					{
						TGraph theGraph3 = OwningNode.TheGraph;
						throw new ErrorExceptionTag(25257571u, theGraph3.SchemaError);
					}
					return (TNodeWithEdge)child;
				}
				if (funcCreateNew == null)
				{
					return null;
				}
				if (expectSingleChild && DelayLoadedList.Count > 0)
				{
					TGraph theGraph4 = OwningNode.TheGraph;
					throw new ErrorExceptionTag(25257600u, theGraph4.SchemaError);
				}
				TNodeWithEdge val = funcCreateNew();
				Add((TChildNode)val, edgeData);
				return val;
			}

			public bool SetChildByEdgeData(TEdgeData edgeData, TChildNode childToAdd, bool okToAdd)
			{
				int num = IndexOf(edgeData);
				if (num >= 0)
				{
					SetChild(num, childToAdd, edgeData);
					return true;
				}
				if (!okToAdd)
				{
					return false;
				}
				if (childToAdd != null)
				{
					Add(childToAdd, edgeData);
				}
				return true;
			}

			public void Add(TChildNode node, TEdgeData edgeData)
			{
				base.Add(node);
				_edges.Add(edgeData);
			}

			public void Insert(int index, TChildNode item, TEdgeData edgeData)
			{
				base.Insert(index, item);
				_edges.Insert(index, edgeData);
			}

			public void SetChild(int index, TChildNode node, TEdgeData edgeData)
			{
				base[index] = node;
				_edges[index] = edgeData;
			}

			public override int Remove(TId id)
			{
				int num = base.Remove(id);
				if (num < 0)
				{
					return num;
				}
				_edges.RemoveAt(num);
				return num;
			}

			public override void RemoveRange(int index, int count)
			{
				base.RemoveRange(index, count);
				_edges.RemoveRange(index, count);
			}

			public override void UpdateChildren(IDelayLoadedList<TChildNode, TId> desiredChildren)
			{
				base.UpdateChildren(desiredChildren);
				_edges = new List<TEdgeData>(Enumerable.Repeat(default(TEdgeData), base.Count));
			}

			public void UpdateChildren(IDelayLoadedList<TChildNode, TId> desiredChildren, IEnumerable<TEdgeData> desiredEdges)
			{
				_edges = desiredEdges.ToList();
				if (_edges.Count != desiredChildren.Count)
				{
					throw new ArgumentException();
				}
				base.UpdateChildren(desiredChildren);
			}

			public override void Add(TChildNode node)
			{
				Add(node, default(TEdgeData));
			}

			public override void Clear()
			{
				base.Clear();
				_edges.Clear();
			}

			public override bool Remove(TChildNode item)
			{
				int num = IndexOf(item);
				if (num < 0)
				{
					return false;
				}
				if (!base.Remove(item))
				{
					throw new ShipAssertFailedException();
				}
				_edges.RemoveAt(num);
				return true;
			}

			public override void Insert(int index, TChildNode item)
			{
				Insert(index, item, default(TEdgeData));
			}

			public override void RemoveAt(int index)
			{
				base.RemoveAt(index);
				_edges.RemoveAt(index);
			}
		}

		public class DelayLoadedChildDictionary<TKey, TChildNode> : DelayLoadedChildrenBase<IDelayLoadedDictionaryList<TKey, TChildNode, TId>, TChildNode>, IDelayLoadedAssociativeChildren<TKey>, IDelayLoadedChildren, IEquatable<IDelayLoadedChildren>, ISortedDictionary<TKey, TChildNode>, IDictionary<TKey, TChildNode>, ICollection<KeyValuePair<TKey, TChildNode>>, IEnumerable<KeyValuePair<TKey, TChildNode>>, IEnumerable where TChildNode : TNode
		{
			public IEnumerable<KeyValuePair<TKey, TId>> KeyIdPairs => DelayLoadedList.KeysAndIds;

			public IEnumerable<KeyValuePair<TKey, TNode>> KeyNodePairs
			{
				get
				{
					foreach (TKey key in DelayLoadedList.Keys)
					{
						yield return new KeyValuePair<TKey, TNode>(key, (TNode)GetChild(key, onlyIfLoaded: false, nullIfNotExist: false));
					}
				}
			}

			public TChildNode this[TKey key]
			{
				get
				{
					return GetChild(key, onlyIfLoaded: false, nullIfNotExist: false);
				}
				set
				{
					Remove(key);
					if (value != null)
					{
						Add(key, value);
					}
				}
			}

			public ICollection<TKey> Keys => DelayLoadedList.Keys;

			public ICollection<TChildNode> Values => DelayLoadedList.KeysAndIds.SelectCollection((KeyValuePair<TKey, TId> kv) => GetChild(kv.Key, onlyIfLoaded: false, nullIfNotExist: false));

			public DelayLoadedChildDictionary(PersistedGraphNode owningNode, IDelayLoadedDictionaryList<TKey, TChildNode, TId> delayLoadedList)
				: base(owningNode, delayLoadedList)
			{
			}

			public bool IsChildLoaded(TKey key)
			{
				return DelayLoadedList.IsLoaded(key);
			}

			TNode IDelayLoadedAssociativeChildren<TKey>.GetChild(TKey key, bool onlyIfLoaded, bool nullIfNotExist)
			{
				return (TNode)GetChild(key, onlyIfLoaded, nullIfNotExist);
			}

			public TId GetChildId(TKey key)
			{
				return DelayLoadedList.GetElementId(key);
			}

			public TKey GetChildKey(TNode node)
			{
				return DelayLoadedList.GetElementKey((TChildNode)node);
			}

			public TChildNode GetChild(TKey key, bool onlyIfLoaded, bool nullIfNotExist)
			{
				if (!onlyIfLoaded)
				{
					Load(key, nullIfNotExist);
				}
				else if (!DelayLoadedList.IsLoaded(key))
				{
					return null;
				}
				return DelayLoadedList.GetLoadedElement(key, nullIfNotExist);
			}

			public TNode2 GetChild<TNode2>(TKey key, bool onlyIfLoaded, bool nullIfNotExist) where TNode2 : TChildNode
			{
				TChildNode child = GetChild(key, onlyIfLoaded, nullIfNotExist);
				if (child == null)
				{
					return null;
				}
				if (!(child is TNode2 result))
				{
					throw new ErrorExceptionTag(36966922u, ErrorValue.StreamGraphSchemaInvalid);
				}
				return result;
			}

			IEnumerator<KeyValuePair<TKey, TChildNode>> IEnumerable<KeyValuePair<TKey, TChildNode>>.GetEnumerator()
			{
				foreach (TKey key in DelayLoadedList.Keys)
				{
					yield return new KeyValuePair<TKey, TChildNode>(key, GetChild(key, onlyIfLoaded: false, nullIfNotExist: false));
				}
			}

			public void Add(KeyValuePair<TKey, TChildNode> item)
			{
				Add(item.Key, item.Value);
			}

			public bool Contains(KeyValuePair<TKey, TChildNode> item)
			{
				if (!TryGetValue(item.Key, out var value))
				{
					return false;
				}
				return object.ReferenceEquals(value, item.Value);
			}

			public void CopyTo(KeyValuePair<TKey, TChildNode>[] array, int arrayIndex)
			{
				throw new NotSupportedException();
			}

			public bool Remove(KeyValuePair<TKey, TChildNode> item)
			{
				throw new NotSupportedException();
			}

			public bool ContainsKey(TKey key)
			{
				return DelayLoadedList.ContainsKey(key);
			}

			public void Add(TKey key, TChildNode value)
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				OwningNode.OnDerivedBeforeAddChild((TNode)value);
				DelayLoadedList.Add(key, value);
				OwningNode.OnDerivedAfterAddChild((TNode)value);
			}

			public bool Remove(TKey key)
			{
				if (!DelayLoadedList.ContainsKey(key))
				{
					return false;
				}
				if (DelayLoadedList.IsLoaded(key))
				{
					TChildNode loadedElement = DelayLoadedList.GetLoadedElement(key, nullIfNotExist: false);
					OwningNode.OnDerivedBeforeRemoveChild((TNode)loadedElement);
					DelayLoadedList.RemoveAt(key);
					OwningNode.OnDerivedAfterRemoveChild((TNode)loadedElement);
				}
				else
				{
					OwningNode.MarkDirty(DirtyReason.ChildRemoved);
					DelayLoadedList.RemoveAt(key);
				}
				return true;
			}

			public bool TryGetValue(TKey key, out TChildNode value)
			{
				value = GetChild(key, onlyIfLoaded: false, nullIfNotExist: true);
				return value != null;
			}

			public KeyValuePair<TKey, TChildNode> GetAtIndex(int index)
			{
				throw new NotImplementedException();
			}

			public void SetAtIndex(int index, TChildNode value)
			{
				throw new NotImplementedException();
			}

			public int IndexOfKey(TKey key)
			{
				throw new NotImplementedException();
			}

			public IEnumerable<KeyValuePair<TKey, TChildNode>> EnumerateGreaterThanOrEqual(TKey key)
			{
				foreach (KeyValuePair<TKey, ValueTuple<TId, TChildNode>> kv in DelayLoadedList.EnumerateGreaterThanOrEqual(key))
				{
					KeyValuePair<TKey, ValueTuple<TId, TChildNode>> keyValuePair = kv;
					if (keyValuePair.Value.Item2 != null)
					{
						KeyValuePair<TKey, ValueTuple<TId, TChildNode>> keyValuePair2 = kv;
						TKey key2 = keyValuePair2.Key;
						KeyValuePair<TKey, ValueTuple<TId, TChildNode>> keyValuePair3 = kv;
						yield return new KeyValuePair<TKey, TChildNode>(key2, keyValuePair3.Value.Item2);
					}
					else
					{
						KeyValuePair<TKey, ValueTuple<TId, TChildNode>> keyValuePair4 = kv;
						TKey key3 = keyValuePair4.Key;
						DelayLoadedChildDictionary<TKey, TChildNode> delayLoadedChildDictionary = this;
						KeyValuePair<TKey, ValueTuple<TId, TChildNode>> keyValuePair5 = kv;
						yield return new KeyValuePair<TKey, TChildNode>(key3, delayLoadedChildDictionary.GetChild(keyValuePair5.Key, onlyIfLoaded: false, nullIfNotExist: false));
					}
				}
			}

			public IEnumerable<KeyValuePair<TKey, TChildNode>> EnumerateLessThanOrEqual(TKey key)
			{
				foreach (KeyValuePair<TKey, ValueTuple<TId, TChildNode>> kv in DelayLoadedList.EnumerateLessThanOrEqual(key))
				{
					KeyValuePair<TKey, ValueTuple<TId, TChildNode>> keyValuePair = kv;
					if (keyValuePair.Value.Item2 != null)
					{
						KeyValuePair<TKey, ValueTuple<TId, TChildNode>> keyValuePair2 = kv;
						TKey key2 = keyValuePair2.Key;
						KeyValuePair<TKey, ValueTuple<TId, TChildNode>> keyValuePair3 = kv;
						yield return new KeyValuePair<TKey, TChildNode>(key2, keyValuePair3.Value.Item2);
					}
					else
					{
						KeyValuePair<TKey, ValueTuple<TId, TChildNode>> keyValuePair4 = kv;
						TKey key3 = keyValuePair4.Key;
						DelayLoadedChildDictionary<TKey, TChildNode> delayLoadedChildDictionary = this;
						KeyValuePair<TKey, ValueTuple<TId, TChildNode>> keyValuePair5 = kv;
						yield return new KeyValuePair<TKey, TChildNode>(key3, delayLoadedChildDictionary.GetChild(keyValuePair5.Key, onlyIfLoaded: false, nullIfNotExist: false));
					}
				}
			}

			private void Load(TKey key, bool okIfNotFound)
			{
				if (DelayLoadedList.IsLoaded(key))
				{
					return;
				}
				using (new PushLoadScope(OwningNode.TheGraph))
				{
					if (!DelayLoadedList.TryGetElementId(key, out var id))
					{
						if (!okIfNotFound)
						{
							throw new KeyNotFoundException();
						}
					}
					else
					{
						TGraph theGraph = OwningNode.TheGraph;
						TChildNode val = (TChildNode)theGraph.GetNode(id, nullIfNotFound: false);
						OwningNode.OnDerivedBeforeAddChild((TNode)val);
						DelayLoadedList.SetLoaded(key, val);
						OwningNode.OnDerivedAfterAddChild((TNode)val);
					}
				}
			}
		}

		private class NodeAndChildEdgesEqualsEqualityComparerImpl : EqualityComparer<PersistedGraphNode>
		{
			public override bool Equals(PersistedGraphNode x, PersistedGraphNode y)
			{
				if (object.ReferenceEquals(x, y))
				{
					return true;
				}
				if (object.ReferenceEquals(x, null) || object.ReferenceEquals(y, null))
				{
					return false;
				}
				if (x.CountOfChildren != y.CountOfChildren)
				{
					return false;
				}
				if (x.ChildEdgeEqualityType != y.ChildEdgeEqualityType)
				{
					throw new ShipAssertFailedException("Node ChildEdgeEqualityType must be constant for all instances for a given type");
				}
				checked
				{
					switch (x.ChildEdgeEqualityType)
					{
					case ChildEdgeEqualityType.Ordered:
					{
						for (int j = 0; j < x.CountOfChildren; j++)
						{
							if (!EqualityComparer<TId>.Default.Equals(x.GetChildId(j), y.GetChildId(j)))
							{
								return false;
							}
							object edgeDataForChild = x.GetEdgeDataForChild(j);
							object edgeDataForChild2 = y.GetEdgeDataForChild(j);
							if (!object.ReferenceEquals(edgeDataForChild, edgeDataForChild2))
							{
								if (edgeDataForChild == null || edgeDataForChild2 == null)
								{
									return false;
								}
								if (!edgeDataForChild.Equals(edgeDataForChild2))
								{
									return false;
								}
							}
						}
						break;
					}
					case ChildEdgeEqualityType.Unordered:
					{
						List<Tuple<TId, object>> list = new List<Tuple<TId, object>>();
						List<Tuple<TId, object>> list2 = new List<Tuple<TId, object>>();
						for (int i = 0; i < x.CountOfChildren; i++)
						{
							list.Add(new Tuple<TId, object>(x.GetChildId(i), x.GetEdgeDataForChild(i)));
							list2.Add(new Tuple<TId, object>(y.GetChildId(i), y.GetEdgeDataForChild(i)));
						}
						list.Sort();
						list2.Sort();
						if (!list.SequenceEqual(list2))
						{
							return false;
						}
						break;
					}
					default:
						throw new MissingCodeException();
					}
					return x.AreNodeContentsEqual(y);
				}
			}

			public override int GetHashCode(PersistedGraphNode obj)
			{
				return obj?.GetContentAndEdgeHash() ?? 1;
			}
		}

		public class ChildListImpl : IList<TNode>, ICollection<TNode>, IEnumerable<TNode>, IEnumerable
		{
			private readonly PersistedGraphNode _node;

			public int Count => _node.CountOfChildren;

			public bool IsReadOnly => true;

			public TNode this[int index]
			{
				get
				{
					return _node.GetChild(index);
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			public ChildListImpl(PersistedGraphNode node)
			{
				_node = node;
			}

			public IEnumerator<TNode> GetEnumerator()
			{
				if (_node.IsDelayLoadedChildrenXImplemented)
				{
					foreach (TNode item in _node.DelayLoadedChildrenX.ChildrenForceLoad)
					{
						yield return item;
					}
					yield break;
				}
				for (int i = 0; i < _node.CountOfChildren; i = checked(i + 1))
				{
					yield return _node.GetChild(i);
				}
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return GetEnumerator();
			}

			public void Add(TNode item)
			{
				throw new NotSupportedException();
			}

			public void Clear()
			{
				throw new NotSupportedException();
			}

			public bool Contains(TNode item)
			{
				throw new NotImplementedException();
			}

			public void CopyTo(TNode[] array, int arrayIndex)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (arrayIndex < 0)
				{
					throw new ArgumentOutOfRangeException("arrayIndex");
				}
				checked
				{
					if (arrayIndex + Count > array.Length)
					{
						throw new ArgumentException();
					}
					using IEnumerator<TNode> enumerator = GetEnumerator();
					while (enumerator.MoveNext())
					{
						TNode current = enumerator.Current;
						array[arrayIndex++] = current;
					}
				}
			}

			public bool Remove(TNode item)
			{
				throw new NotSupportedException();
			}

			public int IndexOf(TNode item)
			{
				throw new NotImplementedException();
			}

			public void Insert(int index, TNode item)
			{
				throw new NotImplementedException();
			}

			public void RemoveAt(int index)
			{
				throw new NotSupportedException();
			}
		}

		private int _refCount;

		public static readonly IEqualityComparer<PersistedGraphNode> NodeAndChildEdgesEqualsEqualityComparer = new NodeAndChildEdgesEqualsEqualityComparerImpl();

		private ChildListImpl _childListImpl;

		public sealed override object DiagnosticId => Id;

		public override int CountOfChildren => DelayLoadedChildrenX.CountOfChildren;

		public abstract TId Id { get; }

		public IDelayLoadedChildren DelayLoadedChildrenX => DerivedDelayLoadedChildrenX;

		protected virtual IDelayLoadedChildren DerivedDelayLoadedChildrenX
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		protected virtual bool IsDelayLoadedChildrenXImplemented => false;

		public IEnumerable<TId> ChildIds
		{
			get
			{
				if (IsDelayLoadedChildrenXImplemented)
				{
					return DerivedDelayLoadedChildrenX.NodeIds;
				}
				return Enumerable.Range(0, CountOfChildren).Select(GetChildId);
			}
		}

		public virtual int CountOfLoadedChildren => CountOfChildren;

		public DirtyReason DirtyReason
		{
			get
			{
				if (base.TheGraph != null)
				{
					TGraph theGraph = base.TheGraph;
					if (theGraph.Update != null)
					{
						TGraph theGraph2 = base.TheGraph;
						TUpdate update = theGraph2.Update;
						return update.GetDirtyReason((TNode)this);
					}
				}
				return DirtyReason.None;
			}
		}

		public int RefCount
		{
			get
			{
				return _refCount;
			}
			internal set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				checked
				{
					if (value != 0 && Math.Abs(_refCount - value) > 1)
					{
						throw new InvalidOperationException("RefCount should only be adjusted by +/- 1 or set to zero");
					}
					if (_refCount == value)
					{
						return;
					}
					bool flag = false;
					if (_refCount == 0 && value > 0)
					{
						flag = true;
						_theGraph = WalkParentsToFindGraph();
						if (_theGraph == null)
						{
							throw new CatastrophicBugException();
						}
						ref TGraph theGraph = ref _theGraph;
						TNode node = (TNode)this;
						theGraph.OnAfterNodeConnected(node);
					}
					MarkDirty(DirtyReason.RefCountChanged);
					if (_refCount == 1 && value == 0)
					{
						using (PersistedGraphLogging.IsLoggingVerboseEx ? new LogScope(ComponentId.PersistedGraph, Log.Level.VerboseEx, "Node will be orphaned, loading all children for refcount propagation") : null)
						{
							LoadAllChildren();
						}
					}
					_refCount = value;
					if (flag)
					{
						MarkDirty(DirtyReason.NodeAdded);
						using (PersistedGraphLogging.IsLoggingVerboseEx ? new LogScope(ComponentId.PersistedGraph, Log.Level.VerboseEx, "Propagating ref count to children") : null)
						{
							foreach (TNode child in base.Children)
							{
								TNode current = child;
								int refCount = current.RefCount + 1;
								current.RefCount = refCount;
							}
						}
					}
					if (_refCount != 0)
					{
						return;
					}
					if (PersistedGraphLogging.IsLoggingVerboseEx)
					{
						Log.WriteTag(23602845u, ComponentId.PersistedGraph, Log.Level.VerboseEx, "Node orphaned {0}", Id);
					}
					using (PersistedGraphLogging.IsLoggingVerboseEx ? new LogScope(ComponentId.PersistedGraph, Log.Level.VerboseEx, "Propagating ref count to children") : null)
					{
						foreach (TNode child2 in base.Children)
						{
							TNode current2 = child2;
							int refCount2 = current2.RefCount - 1;
							current2.RefCount = refCount2;
						}
					}
				}
			}
		}

		public abstract ChildEdgeEqualityType ChildEdgeEqualityType { get; }

		public sealed override IList<TNode> ChildList => _childListImpl ?? (_childListImpl = new ChildListImpl(this));

		public sealed override IEnumerable<TNode> LoadedChildren
		{
			get
			{
				if (IsDelayLoadedChildrenXImplemented)
				{
					return DelayLoadedChildrenX.LoadedChildren;
				}
				return base.LoadedChildren;
			}
		}

		protected PersistedGraphNode()
		{
			_refCount = 0;
		}

		protected PersistedGraphNode(int refCount)
		{
			_refCount = refCount;
		}

		public override TNode GetChild(int index, bool onlyIfLoaded = false)
		{
			return DelayLoadedChildrenX.GetChild(index, onlyIfLoaded);
		}

		public TChild GetChild<TChild>(int index, bool onlyIfLoaded = false, ErrorValue errorValue = ErrorValue.DataElementGraphUnexpectedNode) where TChild : TNode
		{
			TNode child = GetChild(index, onlyIfLoaded);
			if (child == null)
			{
				return null;
			}
			if (!(child is TChild result))
			{
				throw new ErrorExceptionTag(34412312u, errorValue);
			}
			return result;
		}

		public override void DisconnectChild(TNode node)
		{
			DelayLoadedChildrenX.Remove(node.Id);
		}

		protected override void InvalidateCachedGraphReference()
		{
		}

		public override bool NodeEquals(GraphNode<TNode, TGraph> other)
		{
			if (other is PersistedGraphNode persistedGraphNode)
			{
				return GetContents().Equals(persistedGraphNode.GetContents());
			}
			return false;
		}

		public virtual TId GetChildId(int index)
		{
			return DelayLoadedChildrenX.GetChildId(index);
		}

		public virtual object GetEdgeDataForChild(int index)
		{
			if (index <= CountOfChildren)
			{
				throw new ArgumentOutOfRangeException();
			}
			return null;
		}

		public virtual void MarkDirty(DirtyReason dirtyReason)
		{
			if (base.TheGraph == null)
			{
				return;
			}
			TGraph theGraph = base.TheGraph;
			if (theGraph.UnderLoadScope)
			{
				return;
			}
			TGraph theGraph2 = base.TheGraph;
			if (!theGraph2.UnderRevertScope)
			{
				TGraph theGraph3 = base.TheGraph;
				if (theGraph3.Update == null)
				{
					throw new InvalidOperationException("A node can only be changed when an update is present");
				}
				TGraph theGraph4 = base.TheGraph;
				TUpdate update = theGraph4.Update;
				update.MarkDirty((TNode)this, dirtyReason);
			}
		}

		internal void ConnectLoaded(TGraph graph)
		{
			if (_refCount == 0)
			{
				throw new InvalidOperationException("A node with a zero ref count cannot be connected to the graph");
			}
			_theGraph = graph;
			ref TGraph theGraph = ref _theGraph;
			TNode node = (TNode)this;
			theGraph.OnAfterNodeConnected(node);
		}

		internal void SetRefCountInternal(int refCount, TGraph graph)
		{
			if (refCount > 0 && graph == null)
			{
				throw new ArgumentException("+ve ref count requires graph reference");
			}
			_refCount = refCount;
			if (_refCount > 0)
			{
				_theGraph = graph;
				ref TGraph theGraph = ref _theGraph;
				TNode node = (TNode)this;
				theGraph.OnAfterNodeConnected(node);
			}
			else
			{
				_theGraph = null;
			}
		}

		internal void DisconnectFromGraph()
		{
			ref TGraph theGraph = ref _theGraph;
			TNode node = (TNode)this;
			theGraph.OnNodeDisconnected(node);
			_theGraph = null;
		}

		public virtual int GetContentHash()
		{
			return GetContents().GetHashCode();
		}

		public virtual NodeContents GetContents()
		{
			throw new NotImplementedException();
		}

		public int GetContentAndEdgeHash()
		{
			int hashCode = Id.GetHashCode();
			hashCode ^= GetContentHash();
			foreach (TId childId in ChildIds)
			{
				hashCode ^= childId.GetHashCode();
			}
			return hashCode;
		}

		public void LoadAllChildren()
		{
			foreach (TNode child in base.Children)
			{
				_ = child;
			}
		}

		public virtual void RevertReload()
		{
			throw new NotImplementedException();
		}

		protected virtual TUpdate GetUpdateThrowIfNull()
		{
			TGraph theGraph = base.TheGraph;
			return theGraph.GetUpdateThrowIfNull();
		}

		public virtual bool AreNodeContentsEqual(PersistedGraphNode other)
		{
			return GetContents().Equals(other.GetContents());
		}

		public bool IsTopologyEqual(PersistedGraphNode other)
		{
			return GetDepthFirstTraverser().SequenceEqual(other.GetDepthFirstTraverser(), NodeAndChildEdgesEqualsEqualityComparer);
		}

		protected override void OnAfterConnect(NodeParent nodeParent)
		{
			base.OnAfterConnect(nodeParent);
			bool flag;
			if (nodeParent.TheKind == NodeParent.Kind.Node)
			{
				TNode node = nodeParent.Node;
				flag = node.RefCount > 0;
				bool a = flag;
				TNode node2 = nodeParent.Node;
				if (!Utils.Implies(a, node2.TheGraph != null))
				{
					throw new GraphRefCountingError();
				}
			}
			else
			{
				flag = true;
			}
			if (!flag)
			{
				return;
			}
			if (base.TheGraph != null)
			{
				TGraph theGraph = base.TheGraph;
				if (theGraph.UnderLoadScope)
				{
					return;
				}
			}
			checked
			{
				using (PersistedGraphLogging.IsLoggingVerboseEx ? new LogScope(ComponentId.PersistedGraph, Log.Level.VerboseEx, "Node AddRef") : null)
				{
					RefCount++;
				}
			}
		}

		protected override void OnAfterDisconnect(NodeParent nodeParent)
		{
			base.OnAfterDisconnect(nodeParent);
			if (base.TheGraph != null)
			{
				TGraph theGraph = base.TheGraph;
				if (!theGraph.UnderLoadScope)
				{
					TGraph theGraph2 = base.TheGraph;
					if (!theGraph2.UnderRevertScope && RefCount > 0 != (base.TheGraph != null))
					{
						throw new GraphRefCountingError();
					}
				}
			}
			if (base.TheGraph != null)
			{
				TGraph theGraph3 = base.TheGraph;
				if (theGraph3.UnderLoadScope)
				{
					return;
				}
			}
			if (nodeParent.TheKind != NodeParent.Kind.Graph)
			{
				TNode node = nodeParent.Node;
				if (node.RefCount <= 0)
				{
					return;
				}
			}
			checked
			{
				using (PersistedGraphLogging.IsLoggingVerboseEx ? new LogScope(ComponentId.PersistedGraph, Log.Level.VerboseEx, "Node ReleaseRef") : null)
				{
					RefCount--;
				}
			}
		}

		protected override void OnBeforeChildConnect(TNode child)
		{
			base.OnBeforeChildConnect(child);
			MarkDirty(DirtyReason.ChildAdded);
		}

		protected override void OnBeforeChildDisconnect(TNode child)
		{
			base.OnBeforeChildDisconnect(child);
			MarkDirty(DirtyReason.ChildRemoved);
		}
	}

	public interface IDelayLoadedChildren : IEquatable<IDelayLoadedChildren>
	{
		int CountOfChildren { get; }

		int CountOfLoadedChildren { get; }

		IEnumerable<TId> NodeIds { get; }

		bool AllChildrenLoaded { get; }

		IEnumerable<TNode> ChildrenForceLoad { get; }

		IEnumerable<TNode> LoadedChildren { get; }

		ChildEdgeEqualityType ChildEdgeEqualityType { get; }

		bool IsChildLoaded(int index);

		TNode GetChild(int index, bool onlyIfLoaded);

		TId GetChildId(int index);

		void ResolveDelayLoadedChildren(NodeGetter nodeGetter);

		void Append(TNode node);

		int Remove(TId id);

		void RemoveRange(int index, int count);
	}

	public interface IDelayLoadedAssociativeChildren<TKey> : IDelayLoadedChildren, IEquatable<IDelayLoadedChildren>
	{
		IEnumerable<KeyValuePair<TKey, TId>> KeyIdPairs { get; }

		IEnumerable<KeyValuePair<TKey, TNode>> KeyNodePairs { get; }

		bool IsChildLoaded(TKey key);

		TNode GetChild(TKey key, bool onlyIfLoaded, bool nullIfNotExist);

		TId GetChildId(TKey key);

		TKey GetChildKey(TNode node);
	}

	public abstract class NodeContents : IEquatable<NodeContents>
	{
		private sealed class EmptyNodeContents : NodeContents
		{
			public override int GetHashCode2()
			{
				return 0;
			}

			public override bool Equals(NodeContents other)
			{
				return other is EmptyNodeContents;
			}
		}

		public static readonly NodeContents Empty = new EmptyNodeContents();

		public sealed override int GetHashCode()
		{
			return GetHashCode2();
		}

		public abstract int GetHashCode2();

		public abstract bool Equals(NodeContents other);
	}

	public abstract class NodeGetter
	{
		protected abstract ErrorValue ErrorIfWrongType { get; }

		public abstract TNode GetNode(TId id);

		public TNodeGet GetNode<TNodeGet>(TId id) where TNodeGet : TNode
		{
			return GetNode<TNodeGet>(id, ErrorIfWrongType);
		}

		public TNodeGet GetNode<TNodeGet>(TId id, ErrorValue errorIfWrongType) where TNodeGet : TNode
		{
			TNode node = GetNode(id);
			if (node == null)
			{
				return null;
			}
			if (!(node is TNodeGet result))
			{
				throw new ErrorExceptionTag(23602843u, errorIfWrongType);
			}
			return result;
		}

		public IEnumerable<TNodeGet> GetNodes<TNodeGet>(IEnumerable<TId> ids) where TNodeGet : TNode
		{
			return ids.Select(GetNode<TNodeGet>);
		}
	}

	public class PushLoadScope : IDisposable
	{
		private PersistedGraph<TId, TNode, TGraph, TRootNode, TRootId, TUpdate> _graph;

		private readonly bool _revertScope;

		private LogScope _logScope;

		public PushLoadScope(PersistedGraph<TId, TNode, TGraph, TRootNode, TRootId, TUpdate> graph, bool revertScope = false, bool shouldLog = true)
		{
			_graph = graph;
			_revertScope = revertScope;
			checked
			{
				if (_graph != null)
				{
					if (_graph._loadScopes == 0 && shouldLog)
					{
						_logScope = new LogScope(ComponentId.PersistedGraph, Log.Level.Verbose, "Load Scope (loading nodes)");
					}
					if (_revertScope)
					{
						_graph._revertScopes++;
					}
					else
					{
						_graph._loadScopes++;
					}
				}
			}
		}

		public void Dispose()
		{
			checked
			{
				if (_graph != null)
				{
					if (_revertScope)
					{
						_graph._revertScopes--;
					}
					else
					{
						_graph._loadScopes--;
					}
					_graph = null;
				}
				if (_logScope != null)
				{
					_logScope.Dispose();
					_logScope = null;
				}
			}
		}
	}

	public abstract class PersistedGraphUpdate : IDisposable
	{
		private struct DirtyNodeInfo
		{
			public readonly DirtyReason Reason;

			public readonly int RefCountBefore;

			public readonly bool RecordedRevertState;

			public DirtyNodeInfo(DirtyReason reason, int refCountBefore, bool recordedRevertState)
			{
				Reason = reason;
				RefCountBefore = refCountBefore;
				RecordedRevertState = recordedRevertState;
			}

			public override string ToString()
			{
				return $"{Reason}, RefCountBefore:{RefCountBefore}, RecordedRevertState:{RecordedRevertState}";
			}
		}

		private PersistedGraph<TId, TNode, TGraph, TRootNode, TRootId, TUpdate> _graph;

		private Dictionary<TNode, DirtyNodeInfo> _updatedNodes;

		private Dictionary<TRootId, TRootNode> _updatedRootIdsAndPreviousNodes;

		private bool _startedCommit;

		private bool _committed;

		private bool _aborted;

		public IEnumerable<TNode> UpdatedNodes => _updatedNodes.Keys;

		protected PersistedGraphUpdate(PersistedGraph<TId, TNode, TGraph, TRootNode, TRootId, TUpdate> graph)
		{
			if (graph.Update != null)
			{
				throw new InvalidOperationException("An update is already in progress for this graph");
			}
			_graph = graph;
			_graph.Update = (TUpdate)this;
			_updatedNodes = new Dictionary<TNode, DirtyNodeInfo>(ReferenceEqualityComparer.Instance);
			_updatedRootIdsAndPreviousNodes = new Dictionary<TRootId, TRootNode>();
		}

		internal void SetGraphRootDirty(TRootId rootId, TRootNode rootBefore)
		{
			if (!_updatedRootIdsAndPreviousNodes.ContainsKey(rootId))
			{
				_updatedRootIdsAndPreviousNodes.Add(rootId, rootBefore);
			}
		}

		internal void MarkDirty(TNode node, DirtyReason dirtyReason)
		{
			if (_startedCommit)
			{
				throw new InvalidOperationException("Can't mark nodes as dirty while a commit is underway.");
			}
			DirtyReason reason;
			int refCountBefore;
			bool flag;
			if (_updatedNodes.TryGetValue(node, out var value))
			{
				reason = value.Reason | dirtyReason;
				refCountBefore = value.RefCountBefore;
				flag = value.RecordedRevertState;
			}
			else
			{
				reason = dirtyReason;
				refCountBefore = node.RefCount;
				flag = false;
			}
			if (dirtyReason != DirtyReason.RefCountChanged && !flag)
			{
				OnRecordRevertState(node);
				flag = true;
			}
			_updatedNodes[node] = new DirtyNodeInfo(reason, refCountBefore, flag);
		}

		public DirtyReason GetDirtyReason(TNode node)
		{
			if (_updatedNodes.TryGetValue(node, out var value))
			{
				return value.Reason;
			}
			return DirtyReason.None;
		}

		public bool IsDirty(TNode node)
		{
			return _updatedNodes.ContainsKey(node);
		}

		public void ClearDirty(TNode node)
		{
			_updatedNodes.Remove(node);
		}

		public void MarkNodeOkIfNotChanged(TNode node)
		{
		}

		public void Commit(object commitArgs = null)
		{
			using (new LogScope(ComponentId.PersistedGraph, Log.Level.VerboseEx, "Commit"))
			{
				if (_committed)
				{
					throw new InvalidOperationException("Update has already been committed");
				}
				Dictionary<TRootId, TRootNode> updatedRoots = _updatedRootIdsAndPreviousNodes.Keys.ToDictionary((TRootId rootId) => rootId, (TRootId rootId) => _graph.GetRoot(rootId));
				OnBeforeCommit(commitArgs, _updatedNodes.Select((KeyValuePair<TNode, DirtyNodeInfo> kv) => new ValueTuple<TNode, DirtyReason>(kv.Key, kv.Value.Reason)), updatedRoots);
				_startedCommit = true;
				if (Log.IsEnabled(ComponentId.PersistedGraph, Log.Level.VerboseEx))
				{
					Log.WriteCollection(ComponentId.PersistedGraph, Log.Level.VerboseEx, "Committing dirty nodes", _updatedNodes.Select(delegate(KeyValuePair<TNode, DirtyNodeInfo> kv)
					{
						TNode key = kv.Key;
						TNode key2 = kv.Key;
						return $"{key}, RefCount:{key2.RefCount}, DirtyInfo:({kv.Value})";
					}));
				}
				OnPerformCommit(commitArgs, _updatedNodes.Select((KeyValuePair<TNode, DirtyNodeInfo> kv) => new ValueTuple<TNode, DirtyReason>(kv.Key, kv.Value.Reason)), updatedRoots);
				DisownDisconnectedNodes();
				Zombie();
				_committed = true;
			}
		}

		public void Abort()
		{
			if (_committed)
			{
				throw new InvalidOperationException("Update has already been committed");
			}
			if (!_aborted)
			{
				using (new PushLoadScope(_graph, revertScope: true))
				{
					OnRevertNodeStates(_updatedNodes.Keys);
					foreach (KeyValuePair<TRootId, TRootNode> updatedRootIdsAndPreviousNode in _updatedRootIdsAndPreviousNodes)
					{
						_graph.SetRoot(updatedRootIdsAndPreviousNode.Key, updatedRootIdsAndPreviousNode.Value);
					}
				}
				DisownDisconnectedNodes();
				Zombie();
			}
			_aborted = true;
		}

		private void DisownDisconnectedNodes()
		{
			foreach (TNode key in _updatedNodes.Keys)
			{
				TNode current = key;
				if (current.RefCount == 0)
				{
					current.DisconnectFromGraph();
				}
			}
		}

		public int PreviousRefCount(TNode node)
		{
			if (!_updatedNodes.TryGetValue(node, out var value))
			{
				return 0;
			}
			return value.RefCountBefore;
		}

		protected virtual void OnBeforeCommit(object commitArgs, IEnumerable<ValueTuple<TNode, DirtyReason>> nodes, IDictionary<TRootId, TRootNode> updatedRoots)
		{
		}

		protected abstract void OnPerformCommit(object commitArgs, IEnumerable<ValueTuple<TNode, DirtyReason>> nodes, IDictionary<TRootId, TRootNode> updatedRoots);

		protected abstract void OnRecordRevertState(TNode node);

		protected abstract void OnRevertNodeStates(IEnumerable<TNode> nodes);

		public void Dispose()
		{
			if (!_committed)
			{
				Abort();
			}
		}

		private void Zombie()
		{
			if (_graph != null)
			{
				if (_graph.Update != this)
				{
					throw new InvalidOperationException("Update nesting error. Are you missing a 'using' around an update?");
				}
				_graph.Update = null;
				_graph = null;
			}
			_updatedNodes = null;
			_updatedRootIdsAndPreviousNodes = null;
		}
	}

	public abstract class PersistedGraphUpdateUsingLoadRevert : PersistedGraphUpdate
	{
		protected PersistedGraphUpdateUsingLoadRevert(PersistedGraph<TId, TNode, TGraph, TRootNode, TRootId, TUpdate> graph)
			: base(graph)
		{
		}

		protected override void OnRecordRevertState(TNode node)
		{
		}

		protected sealed override void OnRevertNodeStates(IEnumerable<TNode> nodes)
		{
			foreach (TNode node in nodes)
			{
				TNode current = node;
				current.RevertReload();
			}
		}
	}

	private readonly Dictionary<TRootId, TRootNode> _loadedRoots = new Dictionary<TRootId, TRootNode>();

	private int _loadScopes;

	private int _revertScopes;

	private readonly Dictionary<TId, TNode> _loadedNodes = new Dictionary<TId, TNode>();

	public sealed override IEnumerable<TNode> Roots => GetAvailableRoots().Select(GetRoot);

	public int CountOfRoots => RootIds.Count();

	public IEnumerable<TRootId> RootIds
	{
		get
		{
			HashSet<TRootId> hashSet = new HashSet<TRootId>(GetAvailableRoots());
			hashSet.UnionWith(from kv in _loadedRoots
				where kv.Value != null
				select kv.Key);
			return hashSet;
		}
	}

	public TUpdate Update { get; internal set; }

	public bool UnderLoadScope => _loadScopes > 0;

	public bool UnderRevertScope => _revertScopes > 0;

	protected PersistedGraph()
	{
	}

	protected PersistedGraph(Error schemaError)
		: base(schemaError)
	{
	}

	public TNode GetLoadedNode(TId id)
	{
		if (!_loadedNodes.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	public IEnumerable<T> LoadNodes<T>() where T : TNode
	{
		return _loadedNodes.Values.OfType<T>();
	}

	public bool IsNodeLoaded(TId id)
	{
		return _loadedNodes.ContainsKey(id);
	}

	public bool AreAnyNodesLoadedAndConnected(params TId[] ids)
	{
		return ids.Any(IsNodeLoaded);
	}

	public bool AreAllNodesLoadedAndConnected(params TId[] ids)
	{
		return ids.All(IsNodeLoaded);
	}

	public TNode GetNode(TId id, bool nullIfNotFound = true, bool onlyIfLoaded = false)
	{
		using (new PushLoadScope(this))
		{
			if (EqualityComparer<TId>.Default.Equals(id, default(TId)))
			{
				return null;
			}
			if (!_loadedNodes.TryGetValue(id, out var value))
			{
				if (onlyIfLoaded)
				{
					return null;
				}
				value = Load(id, nullIfNotFound);
				if (value != null)
				{
					if (value.RefCount == 0)
					{
						throw new CatastrophicBugException("Stores should only return connected nodes");
					}
					TGraph graph = (TGraph)this;
					value.ConnectLoaded(graph);
				}
			}
			return value;
		}
	}

	public T GetNode<T>(TId id) where T : TNode
	{
		TNode node = GetNode(id);
		if (node == null)
		{
			return null;
		}
		if (!(node is T result))
		{
			throw new InvalidOperationException();
		}
		return result;
	}

	public static TId GetNodeId(TNode node)
	{
		if (node == null)
		{
			return default(TId);
		}
		return node.Id;
	}

	public abstract TUpdate CreateUpdateTransaction();

	public override void OnBeforeSubgraphConnected(GraphNode<TNode, TGraph>.NodeParent nodeParent, TNode node)
	{
		base.OnBeforeSubgraphConnected(nodeParent, node);
		if (node.CountOfLoadedChildren > 0)
		{
			foreach (TNode item in node.GetDepthFirstTraverser(loadedOnly: true))
			{
				OnBeforeNodeConnected(item);
			}
			return;
		}
		OnBeforeNodeConnected(node);
	}

	public override void OnAfterSubgraphConnected(GraphNode<TNode, TGraph>.NodeParent nodeParent, TNode node)
	{
		base.OnAfterSubgraphConnected(nodeParent, node);
		using (PersistedGraphLogging.IsLoggingVerboseEx ? new LogScope(ComponentId.PersistedGraph, Log.Level.VerboseEx, "Subgraph Connected") : null)
		{
			if (node.CountOfLoadedChildren > 0)
			{
				foreach (TNode item in node.GetDepthFirstTraverser(loadedOnly: true))
				{
					OnAfterNodeConnected(item);
				}
				return;
			}
			OnAfterNodeConnected(node);
		}
	}

	public IEnumerable<KeyValuePair<TRootId, TRootNode>> GetRoots()
	{
		return RootIds.Select((TRootId rootId) => new KeyValuePair<TRootId, TRootNode>(rootId, GetRoot(rootId)));
	}

	public TRootNode GetRoot(TRootId rootId)
	{
		if (_loadedRoots.TryGetValue(rootId, out var value))
		{
			return value;
		}
		using (new PushLoadScope(this))
		{
			if (GetNodeIdForRoot(rootId, out var id))
			{
				value = (TRootNode)GetNode(id);
				if (value == null)
				{
					throw new GraphUnstableException("Valid root id, returned no corresponding node", null);
				}
			}
			if (value != null)
			{
				OnDerivedBeforeConnectRoot((TNode)value);
				_loadedRoots.Add(rootId, value);
				OnDerivedAfterConnectRoot((TNode)value);
			}
			else
			{
				_loadedRoots.Add(rootId, null);
			}
			return value;
		}
	}

	public TRoot GetRoot<TRoot>(TRootId rootId) where TRoot : TRootNode
	{
		TRootNode root = GetRoot(rootId);
		if (root == null)
		{
			return null;
		}
		if (!(root is TRoot result))
		{
			throw new ErrorExceptionTag(34939745u, base.SchemaError);
		}
		return result;
	}

	public void SetRoot(TRootId rootId, TRootNode root)
	{
		if (Update == null)
		{
			throw new InvalidOperationException("An update must be present to change the graph root");
		}
		TRootNode root2 = GetRoot(rootId);
		if (root2 != null)
		{
			OnDerivedBeforeDisconnectRoot((TNode)root2);
			_loadedRoots[rootId] = null;
			OnDerivedAfterDisconnectRoot((TNode)root2);
		}
		if (root != null)
		{
			OnDerivedBeforeConnectRoot((TNode)root);
			_loadedRoots[rootId] = root;
			OnDerivedAfterConnectRoot((TNode)root);
		}
		if (!UnderLoadScope && !UnderRevertScope)
		{
			TUpdate update = Update;
			update.SetGraphRootDirty(rootId, root2);
		}
	}

	public TUpdate GetUpdateThrowIfNull()
	{
		if (Update == null)
		{
			throw new InvalidOperationException("An update transaction must be present to modify the graph");
		}
		return Update;
	}

	protected abstract bool GetNodeIdForRoot(TRootId rootId, out TId id);

	protected abstract IEnumerable<TRootId> GetAvailableRoots();

	protected void OnBeforeNodeConnected(TNode node)
	{
		if (EqualityComparer<TId>.Default.Equals(node.Id, default(TId)))
		{
			throw new InvalidOperationException("Node cannot have default(TId)");
		}
		if (_loadedNodes.TryGetValue(node.Id, out var value))
		{
			if (!object.ReferenceEquals(value, node))
			{
				throw new InvalidOperationException($"A node with id={node.Id} is already connected to the graph");
			}
		}
		else if (!UnderLoadScope && !UnderRevertScope && !IsKnownNewNode(node) && ExistsAndConnected(node.Id))
		{
			throw new InvalidOperationException($"A node with id={node.Id} is already connected to the graph");
		}
	}

	protected void OnAfterNodeConnected(TNode node)
	{
		using (PersistedGraphLogging.IsLoggingVerboseEx ? new LogScope(ComponentId.PersistedGraph, Log.Level.VerboseEx, "Adding {0} to graph ownership", node.Id) : null)
		{
			_loadedNodes[node.Id] = node;
		}
	}

	protected void OnNodeDisconnected(TNode node)
	{
		_loadedNodes.Remove(node.Id);
	}

	protected abstract TNode Load(TId id, bool nullIfNotFound);

	protected abstract bool ExistsAndConnected(TId id);

	protected virtual bool IsKnownNewNode(TNode node)
	{
		return false;
	}
}
