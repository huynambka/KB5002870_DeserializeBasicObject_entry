using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Collections;

namespace Cobalt.CellStorage;

public class RevisionBuilder
{
	public class UpdatedObject : CellObject
	{
		private readonly Dictionary<PartitionId, PolyRef<ObjectPartition, ObjectGroupNode>> _objectPartitions;

		private bool _isRooted;

		public IEnumerable<ObjectPartition> NewObjects => _objectPartitions.Values.Select((PolyRef<ObjectPartition, ObjectGroupNode> x) => x.TheReference).OfType<ObjectPartition>();

		public IEnumerable<Tuple<PartitionId, ObjectGroupNode>> Existing
		{
			get
			{
				foreach (KeyValuePair<PartitionId, PolyRef<ObjectPartition, ObjectGroupNode>> kv in _objectPartitions)
				{
					KeyValuePair<PartitionId, PolyRef<ObjectPartition, ObjectGroupNode>> keyValuePair = kv;
					if (keyValuePair.Value.TheReference is ObjectGroupNode asObjectGroupNode)
					{
						KeyValuePair<PartitionId, PolyRef<ObjectPartition, ObjectGroupNode>> keyValuePair2 = kv;
						yield return new Tuple<PartitionId, ObjectGroupNode>(keyValuePair2.Key, asObjectGroupNode);
					}
				}
			}
		}

		public bool AreAllExisting => _objectPartitions.Values.All((PolyRef<ObjectPartition, ObjectGroupNode> x) => x.TheReference is ObjectGroupNode);

		public bool IsRooted => _isRooted;

		public override IEnumerable<ObjectPartition> Objects => _objectPartitions.Select((KeyValuePair<PartitionId, PolyRef<ObjectPartition, ObjectGroupNode>> kv) => GetObjectPartition(kv.Key, kv.Value));

		public UpdatedObject(ObjectId objectId)
			: base(objectId)
		{
			_objectPartitions = new Dictionary<PartitionId, PolyRef<ObjectPartition, ObjectGroupNode>>();
		}

		public void AddObjectPartition(ObjectPartition obj)
		{
			if (obj.ObjectPartitionId.ObjectId != base.ObjectId)
			{
				throw new ArgumentException("Object's ID is invalid");
			}
			if (_objectPartitions.ContainsKey(obj.PartitionId))
			{
				throw new ErrorExceptionTag(23659908u, ErrorValue.ObjectGroupDuplicateObjects);
			}
			_objectPartitions.Add(obj.PartitionId, obj);
		}

		public void AddObjectPartition(PartitionId partitionId, ObjectGroupNode objectGroupNode)
		{
			if (!objectGroupNode.HaveObject(new ObjectPartitionId(base.ObjectId, partitionId)))
			{
				throw new ArgumentException("ObjectGroup does not contain the specified object");
			}
			if (_objectPartitions.ContainsKey(partitionId))
			{
				throw new ErrorExceptionTag(23659909u, ErrorValue.ObjectGroupDuplicateObjects);
			}
			_objectPartitions.Add(partitionId, objectGroupNode);
		}

		public void TransitionFromObjectGroup(PartitionId partitionId)
		{
			if (!_objectPartitions.TryGetValue(partitionId, out var value))
			{
				throw new ErrorExceptionTag(23659910u, ErrorValue.InvalidObject);
			}
			if (!(value.TheReference is ObjectGroupNode))
			{
				throw new InvalidOperationException("Partition is not contained in an object group");
			}
			_objectPartitions[partitionId] = GetObjectPartition(partitionId);
		}

		public void MarkRooted()
		{
			_isRooted = true;
		}

		public override ObjectPartition GetObjectPartition(PartitionId partitionId)
		{
			if (!_objectPartitions.TryGetValue(partitionId, out var value))
			{
				throw new ErrorExceptionTag(23659911u, ErrorValue.InvalidObject);
			}
			return GetObjectPartition(partitionId, value);
		}

		public override bool HavePartition(PartitionId partitionId)
		{
			return _objectPartitions.ContainsKey(partitionId);
		}

		private ObjectPartition GetObjectPartition(PartitionId partitionId, PolyRef<ObjectPartition, ObjectGroupNode> polyRef)
		{
			if (polyRef.TheReference is ObjectPartition result)
			{
				return result;
			}
			return ((ObjectGroupNode)polyRef.TheReference).GetObject(new ObjectPartitionId(base.ObjectId, partitionId));
		}
	}

	private readonly Dictionary<RootId, ObjectId> _updatedRoots;

	private readonly Dictionary<ObjectId, UpdatedObject> _updatedObjects;

	private readonly DataElementGraphUpdate _update;

	private readonly RevisionNode _revisionBeingBuilt;

	private readonly RevisionNode _baseRevision;

	private readonly RevisionObjectGraph _baseRevisionObjectGraph;

	private readonly SerialNumber _originalSerialNumber;

	private readonly RevisionBuildStrategy _revisionBuildStrategy;

	public RevisionId RevisionId => _revisionBeingBuilt.RevisionId;

	public RevisionBuilder(DataElementGraphUpdate update, RevisionNode revision, RevisionNode baseRevision, RevisionObjectGraph baseRevisionObjectGraph, SerialNumber originalSerialNumber, RevisionBuildStrategy revisionBuildStrategy)
	{
		if (baseRevision != null)
		{
			if (baseRevisionObjectGraph != null && !object.ReferenceEquals(baseRevision.RevisionManifestNode, baseRevisionObjectGraph.RevisionManifestNode))
			{
				throw new ArgumentException("baseObjcetAccessor must be for baseRevision");
			}
		}
		else if (baseRevisionObjectGraph != null)
		{
			throw new ArgumentException("baseObjcetAccessor must not be specified when baseRevision is null");
		}
		_updatedRoots = new Dictionary<RootId, ObjectId>();
		_updatedObjects = new Dictionary<ObjectId, UpdatedObject>();
		_update = update;
		_revisionBeingBuilt = revision;
		_baseRevision = baseRevision;
		_baseRevisionObjectGraph = baseRevisionObjectGraph;
		_originalSerialNumber = originalSerialNumber;
		_revisionBuildStrategy = revisionBuildStrategy;
	}

	public RevisionBuilder(DataElementGraphUpdate update, RevisionId revisionId, RevisionNode baseRevision, RevisionObjectGraph baseRevisionObjectGraph, SerialNumber originalSerialNumber, RevisionBuildStrategy revisionBuildStrategy)
		: this(update, new RevisionNode(revisionId), baseRevision, baseRevisionObjectGraph, originalSerialNumber, revisionBuildStrategy)
	{
	}

	public RevisionNode FinishBuild()
	{
		bool flag = _revisionBuildStrategy.HasFlag(RevisionBuildStrategy.Chain);
		RevisionObjectGraph revisionObjectGraph = _baseRevisionObjectGraph ?? new RevisionObjectGraph(_baseRevision);
		foreach (CellObject item in revisionObjectGraph.GetGraphDepthFirstTraverser(_updatedRoots, GetNode))
		{
			if (item is UpdatedObject updatedObject)
			{
				updatedObject.MarkRooted();
				continue;
			}
			CellObjectFromObjectGroups cellObjectFromObjectGroups = (CellObjectFromObjectGroups)item;
			if (flag || _updatedObjects.TryGetValue(item.ObjectId, out var _))
			{
				continue;
			}
			UpdatedObject updatedObject2 = GetUpdatedObject(item.ObjectId);
			foreach (Tuple<PartitionId, ObjectGroupNode> partitionToObjectGroup in cellObjectFromObjectGroups.PartitionToObjectGroups)
			{
				updatedObject2.AddObjectPartition(partitionToObjectGroup.Item1, partitionToObjectGroup.Item2);
			}
			updatedObject2.MarkRooted();
		}
		Dictionary<ObjectGroupNode, HashSet<ObjectPartitionId>> dictionary = new Dictionary<ObjectGroupNode, HashSet<ObjectPartitionId>>();
		foreach (UpdatedObject value3 in _updatedObjects.Values)
		{
			foreach (Tuple<PartitionId, ObjectGroupNode> item2 in value3.Existing)
			{
				dictionary.GetAddIfNot(item2.Item2).Add(new ObjectPartitionId(value3.ObjectId, item2.Item1));
			}
		}
		RevisionManifestNode revisionManifestNode = new RevisionManifestNode(_update);
		revisionManifestNode.BaseRevisionNode = (flag ? _baseRevision : null);
		RevisionManifestNode revisionManifestNode2 = revisionManifestNode;
		foreach (KeyValuePair<ObjectGroupNode, HashSet<ObjectPartitionId>> item3 in dictionary)
		{
			ObjectGroupNode key = item3.Key;
			HashSet<ObjectPartitionId> value2 = item3.Value;
			if (value2.IsSupersetOf(key.ObjectPartitionIds))
			{
				if ((_revisionBuildStrategy & RevisionBuildStrategy.OneNoteSpecialCasing) != RevisionBuildStrategy.Default)
				{
					if (!Log.IsEnabled(ComponentId.DataElementGraph, Log.Level.Verbose))
					{
					}
				}
				else
				{
					revisionManifestNode2.AddObjectGroup(key);
				}
				continue;
			}
			foreach (ObjectPartitionId item4 in value2)
			{
				UpdatedObject updatedObject3 = GetUpdatedObject(item4.ObjectId, createIfNotExist: false);
				updatedObject3.TransitionFromObjectGroup(item4.PartitionId);
			}
		}
		ObjectGroupFactorer factorer = ObjectGroupFactorer.GetFactorer(_revisionBuildStrategy, _update, _originalSerialNumber);
		foreach (UpdatedObject item5 in from x in _updatedObjects
			select x.Value into x
			where x.IsRooted
			select x)
		{
			factorer.AddObject(item5);
		}
		IEnumerable<ObjectGroupNode> enumerable = factorer.Finish();
		foreach (ObjectGroupNode item6 in enumerable)
		{
			revisionManifestNode2.AddObjectGroup(item6);
		}
		foreach (KeyValuePair<RootId, ObjectId> item7 in flag ? _updatedRoots : revisionObjectGraph.GetEffectiveRoots(_updatedRoots))
		{
			if (revisionManifestNode2.BaseRevisionNode != null || !item7.Value.IsNil)
			{
				revisionManifestNode2.SetRoot(item7.Key, item7.Value);
			}
		}
		_revisionBeingBuilt.DefaultChild = revisionManifestNode2;
		return _revisionBeingBuilt;
	}

	public void UpdateObject(ObjectPartition obj)
	{
		GetUpdatedObject(obj.ObjectPartitionId.ObjectId).AddObjectPartition(obj);
	}

	public void UpdateObject(ObjectPartitionId objectPartitionId, ObjectGroupNode objectGroupNode)
	{
		if (objectGroupNode == null)
		{
			throw new ArgumentNullException("objectGroupNode");
		}
		GetUpdatedObject(objectPartitionId.ObjectId).AddObjectPartition(objectPartitionId.PartitionId, objectGroupNode);
	}

	public void SetRoot(RootId rootId, ObjectId objectId)
	{
		_updatedRoots[rootId] = objectId;
	}

	public bool HaveAddedRoot(RootId rootId)
	{
		return _updatedRoots.ContainsKey(rootId);
	}

	public bool HaveAddedObject(ObjectPartitionId objectPartitionId)
	{
		if (!_updatedObjects.TryGetValue(objectPartitionId.ObjectId, out var value))
		{
			return false;
		}
		return value.HasObject(objectPartitionId);
	}

	public CellObject GetNode(ObjectId objectId)
	{
		if (!_updatedObjects.TryGetValue(objectId, out var value))
		{
			return null;
		}
		return value;
	}

	private UpdatedObject GetUpdatedObject(ObjectId objectId, bool createIfNotExist = true)
	{
		if (_updatedObjects.TryGetValue(objectId, out var value))
		{
			return value;
		}
		if (!createIfNotExist)
		{
			throw new ErrorExceptionTag(23659912u, ErrorValue.InvalidObject);
		}
		value = new UpdatedObject(objectId);
		_updatedObjects.Add(objectId, value);
		return value;
	}
}
