using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;

namespace Cobalt.CellStorage;

public class RevisionObjectGraph
{
	private class ObjectIterator : GraphIterator<CellObject>
	{
		private RevisionObjectGraph _revisionObjectGraph;

		private Dictionary<RootId, ObjectId> _updatedRoots;

		private Func<ObjectId, CellObject> _nodeOverride;

		private IEnumerable<CellObject> Roots
		{
			get
			{
				if (_updatedRoots != null)
				{
					return from x in _revisionObjectGraph.GetEffectiveRoots(_updatedRoots)
						where !x.Value.IsNil
						select GetNode(x.Value);
				}
				return from x in (IEnumerable<KeyValuePair<RootId, ObjectId>>)_revisionObjectGraph.Roots
					where !x.Value.IsNil
					select GetNode(x.Value);
			}
		}

		public ObjectIterator(RevisionObjectGraph revisionObjectGraph, Dictionary<RootId, ObjectId> updatedRoots = null, Func<ObjectId, CellObject> nodeOverride = null)
			: base((Action<CellObject, CellObject>)null, iterateAllPaths: false, includeFirstCycleNode: false)
		{
			Init(revisionObjectGraph, updatedRoots, nodeOverride);
		}

		private void Init(RevisionObjectGraph revisionObjectGraph, Dictionary<RootId, ObjectId> updatedRoots, Func<ObjectId, CellObject> nodeOverride)
		{
			_revisionObjectGraph = revisionObjectGraph;
			_updatedRoots = updatedRoots;
			_nodeOverride = nodeOverride;
			FinishInit(GetChildren, null, Roots);
		}

		private IEnumerable<CellObject> GetChildren(CellObject cellObject)
		{
			foreach (ObjectId objectId in cellObject.ObjectReferences)
			{
				ObjectId objectId2 = objectId;
				if (!objectId2.IsNil)
				{
					CellObject node = null;
					if (_nodeOverride != null)
					{
						node = _nodeOverride(objectId);
					}
					if (node != null)
					{
						yield return node;
					}
					else
					{
						yield return _revisionObjectGraph.GetObject(objectId);
					}
				}
			}
		}

		private CellObject GetNode(ObjectId objectId)
		{
			CellObject cellObject = null;
			if (_nodeOverride != null)
			{
				cellObject = _nodeOverride(objectId);
			}
			if (cellObject != null)
			{
				return cellObject;
			}
			return _revisionObjectGraph.GetObject(objectId);
		}
	}

	private readonly ImmutableDictionary<ObjectId, List<Tuple<PartitionId, ObjectGroupNode>>> _objects;

	private readonly ObjectPartitionIdDictionary<RevisionManifestNode> _containingRevisionsForObjects;

	public RevisionManifestNode RevisionManifestNode { get; private set; }

	public ImmutableDictionary<RootId, ObjectId> Roots { get; private set; }

	public RevisionObjectGraph(RevisionNode revisionNode, bool trackObjectToSourceRevision = false)
		: this(revisionNode?.ChildDataElement, trackObjectToSourceRevision)
	{
	}

	public RevisionObjectGraph(RevisionManifestNode revisionManifestNode, bool trackObjectToSourceRevision = false)
	{
		RevisionManifestNode = revisionManifestNode;
		Builder<RootId, ObjectId> val = ImmutableDictionary.CreateBuilder<RootId, ObjectId>();
		Builder<ObjectId, List<Tuple<PartitionId, ObjectGroupNode>>> val2 = ImmutableDictionary.CreateBuilder<ObjectId, List<Tuple<PartitionId, ObjectGroupNode>>>();
		if (trackObjectToSourceRevision)
		{
			_containingRevisionsForObjects = new ObjectPartitionIdDictionary<RevisionManifestNode>();
		}
		if (revisionManifestNode != null)
		{
			foreach (RevisionManifestNode item2 in revisionManifestNode.GetRevisionChain())
			{
				foreach (RootAndObjectId rootObjectId in item2.RootObjectIds)
				{
					if (!val.ContainsKey(rootObjectId.RootId))
					{
						val.Add(rootObjectId.RootId, rootObjectId.ObjectId);
					}
				}
				foreach (ObjectGroupNode objectGroup in item2.ObjectGroups)
				{
					foreach (ObjectPartitionId objectPartitionId in objectGroup.ObjectPartitionIds)
					{
						ObjectPartitionId objectPartitionId2 = objectPartitionId;
						List<Tuple<PartitionId, ObjectGroupNode>> addIfNot = val2.GetAddIfNot<ObjectId, List<Tuple<PartitionId, ObjectGroupNode>>>(objectPartitionId2.ObjectId);
						Func<Tuple<PartitionId, ObjectGroupNode>, bool> predicate = delegate(Tuple<PartitionId, ObjectGroupNode> x)
						{
							PartitionId item = x.Item1;
							ObjectPartitionId objectPartitionId4 = objectPartitionId;
							return item != objectPartitionId4.PartitionId;
						};
						if (addIfNot.All(predicate))
						{
							ObjectPartitionId objectPartitionId3 = objectPartitionId;
							addIfNot.Add(new Tuple<PartitionId, ObjectGroupNode>(objectPartitionId3.PartitionId, objectGroup));
							if (trackObjectToSourceRevision)
							{
								_containingRevisionsForObjects.Add(objectPartitionId, item2);
							}
						}
					}
				}
			}
		}
		Roots = val.ToImmutable();
		_objects = val2.ToImmutable();
	}

	public IEnumerable<ObjectPartition> GetObjectPartitions(ObjectId objectId)
	{
		List<Tuple<PartitionId, ObjectGroupNode>> source = default(List<Tuple<PartitionId, ObjectGroupNode>>);
		if (!_objects.TryGetValue(objectId, ref source))
		{
			throw new ErrorExceptionTag(23659916u, ErrorValue.InvalidObject);
		}
		return source.Select((Tuple<PartitionId, ObjectGroupNode> tuple) => tuple.Item2.GetObject(new ObjectPartitionId(objectId, tuple.Item1)));
	}

	public IList<Tuple<PartitionId, ObjectGroupNode>> GetObjectGroups(ObjectId objectId, bool nullIfNotFound = false)
	{
		List<Tuple<PartitionId, ObjectGroupNode>> result = default(List<Tuple<PartitionId, ObjectGroupNode>>);
		if (!_objects.TryGetValue(objectId, ref result))
		{
			if (nullIfNotFound)
			{
				return null;
			}
			throw new ErrorExceptionTag(23659917u, ErrorValue.InvalidObject);
		}
		return result;
	}

	public CellObjectFromObjectGroups GetObject(ObjectId objectId, bool nullIfNotFound = false)
	{
		IList<Tuple<PartitionId, ObjectGroupNode>> objectGroups = GetObjectGroups(objectId, nullIfNotFound);
		if (objectGroups == null)
		{
			return null;
		}
		return new CellObjectFromObjectGroups(objectId, objectGroups);
	}

	public bool HasObject(ObjectId objectId)
	{
		return GetObjectGroups(objectId, nullIfNotFound: true) != null;
	}

	public RevisionManifestNode GetRevisionForObject(ObjectPartitionId objectPartitionId)
	{
		if (_containingRevisionsForObjects == null)
		{
			throw new InvalidOperationException("RevisionObjectGraph was not configured with trackObjectToSourceRevision");
		}
		if (!_containingRevisionsForObjects.TryGetValue(objectPartitionId, out var value))
		{
			throw new ErrorExceptionTag(23659918u, ErrorValue.InvalidObject);
		}
		return value;
	}

	public DepthFirstTraverser<CellObject> GetGraphDepthFirstTraverser()
	{
		return new DepthFirstTraverser<CellObject>(new ObjectIterator(this));
	}

	public DepthFirstTraverser<CellObject> GetGraphDepthFirstTraverser(Dictionary<RootId, ObjectId> updatedRoots, Func<ObjectId, CellObject> nodeOverride)
	{
		return new DepthFirstTraverser<CellObject>(new ObjectIterator(this, updatedRoots, nodeOverride));
	}

	public IDictionary<RootId, ObjectId> GetEffectiveRoots(IDictionary<RootId, ObjectId> updatedRoots)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (updatedRoots == null)
		{
			throw new ArgumentNullException();
		}
		Dictionary<RootId, ObjectId> dictionary = updatedRoots.ToDictionary((KeyValuePair<RootId, ObjectId> x) => x.Key, (KeyValuePair<RootId, ObjectId> x) => x.Value);
		Enumerator<RootId, ObjectId> enumerator = Roots.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<RootId, ObjectId> current = enumerator.Current;
				if (!dictionary.ContainsKey(current.Key))
				{
					dictionary.Add(current.Key, current.Value);
				}
			}
			return dictionary;
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	public static string ToText(RevisionNode revisionNode, Func<CellObject, string> nodeToText = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		RevisionObjectGraph revisionObjectGraph = new RevisionObjectGraph(revisionNode);
		ObjectIterator objectIterator = new ObjectIterator(revisionObjectGraph);
		while (flag || !objectIterator.AtRoot)
		{
			flag = false;
			if (objectIterator.CurrentNode != null)
			{
				stringBuilder.Append((nodeToText != null) ? nodeToText(objectIterator.CurrentNode) : objectIterator.CurrentNode.ToString());
			}
			if (objectIterator.GoFirstChild() != null)
			{
				stringBuilder.Append("[");
				continue;
			}
			while (!objectIterator.AtRoot && objectIterator.GoNextSiblingOrPop() == null)
			{
				stringBuilder.Append("]");
			}
			if (objectIterator.AtRoot)
			{
				break;
			}
			stringBuilder.Append(",");
		}
		return stringBuilder.ToString();
	}
}
