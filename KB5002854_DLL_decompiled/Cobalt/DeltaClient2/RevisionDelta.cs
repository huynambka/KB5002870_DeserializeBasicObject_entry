using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.Collections;

namespace Cobalt.DeltaClient2;

public class RevisionDelta
{
	private readonly RevisionId _revisionId;

	private readonly RevisionId _baseRevisionId;

	private readonly List<RootAndObjectId> _roots;

	private readonly Dictionary<ObjectId, RevisionObject> _objects;

	public RevisionId RevisionId => _revisionId;

	public RevisionId BaseRevisionId => _baseRevisionId;

	public IList<RootAndObjectId> Roots => _roots.AsReadOnly();

	public IDictionary<ObjectId, RevisionObject> Objects => _objects.AsReadOnly();

	public RevisionDelta(RevisionManifest revisionManifest, RevisionId baseRevisionId, StorageIndex storageIndex, DataElementCollection dataElements, bool requireAllData = false)
	{
		_revisionId = revisionManifest.RevisionId;
		_baseRevisionId = baseRevisionId;
		_roots = new List<RootAndObjectId>();
		_objects = new Dictionary<ObjectId, RevisionObject>();
		SetFromRevisionManifest(revisionManifest, storageIndex, dataElements, requireAllData);
	}

	public RevisionDelta(RevisionId revisionId, RevisionId baseRevisionId, List<RootAndObjectId> roots, Dictionary<ObjectId, RevisionObject> objects)
	{
		_revisionId = revisionId;
		_baseRevisionId = baseRevisionId;
		_roots = roots;
		_objects = objects;
	}

	public RevisionDelta(RevisionId revisionId, RevisionId baseRevisionId, IEnumerable<RootAndObjectId> roots, IEnumerable<RevisionObject> objects)
	{
		_revisionId = revisionId;
		_baseRevisionId = baseRevisionId;
		_roots = new List<RootAndObjectId>(roots);
		_objects = new Dictionary<ObjectId, RevisionObject>(objects.ToDictionary((RevisionObject obj) => obj.Id, (RevisionObject obj) => obj));
	}

	public void GetAsDataElementsForPut(CellId cellId, CellStorageUpdate cellStorageUpdate)
	{
		ObjectGroup.Builder builder = new ObjectGroup.Builder();
		foreach (RevisionObject value in Objects.Values)
		{
			builder.AddObject(new ObjectStateInlinedData(value.Id, PartitionId.Default, ObjectChangeFrequency.Unknown, value.References, ImmutableList<CellId>.Empty, value.Data));
		}
		ObjectGroup objectGroup = builder.FinishBuild();
		RevisionManifest.Builder builder2 = new RevisionManifest.Builder();
		builder2.SetRevisionId(_revisionId);
		builder2.SetBaseRevisionId(_baseRevisionId);
		foreach (RootAndObjectId root in Roots)
		{
			builder2.SetRoot(root.RootId, root.ObjectId);
		}
		builder2.ObjectGroupIds.Add(objectGroup.Id);
		RevisionManifest revisionManifest = builder2.FinishBuild();
		cellStorageUpdate.DataElements.AddDataElements(revisionManifest, objectGroup);
		cellStorageUpdate.StorageIndexBuilder.AddEntry(IndexEntry.ForRevision(_revisionId, revisionManifest.Id));
		cellStorageUpdate.SetCell(cellId, _revisionId, _baseRevisionId);
	}

	private void SetFromRevisionManifest(RevisionManifest revisionManifest, StorageIndex storageIndex, DataElementCollection dataElements, bool requireAllData)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		foreach (RootAndObjectId root in revisionManifest.RootObjectIds)
		{
			List<RootAndObjectId> roots = _roots;
			Func<RootAndObjectId, bool> predicate = delegate(RootAndObjectId r)
			{
				RootId rootId = r.RootId;
				RootAndObjectId rootAndObjectId = root;
				return rootId == rootAndObjectId.RootId;
			};
			if (!roots.Any(predicate))
			{
				_roots.Add(root);
			}
		}
		Enumerator<DataElementId> enumerator2 = revisionManifest.ObjectGroupIds.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				DataElementId current = enumerator2.Current;
				if (dataElements.TryGetDataElement<ObjectGroup>(current, out var dataElement, falseIfWrongType: false))
				{
					Enumerator<ObjectStateInObjectGroup> enumerator3 = dataElement.ObjectStates.GetEnumerator();
					try
					{
						while (enumerator3.MoveNext())
						{
							ObjectStateInObjectGroup current2 = enumerator3.Current;
							RevisionObject revisionObject;
							if (current2 is ObjectStateInlinedData)
							{
								revisionObject = new RevisionObject(current2.ObjectId, ((ObjectStateInlinedData)current2).Data, current2.ObjectRefs, ImmutableList<CellId>.Empty);
							}
							else
							{
								if (!(current2 is ObjectStateOdbData))
								{
									throw new ErrorExceptionTag(19277274u, ErrorValue.UnexpectedEndpointBehavior3, "We asked for full data, yet received partial");
								}
								if (!dataElements.TryGetDataElement<ObjectDataBlob>(((ObjectStateOdbData)current2).OdbId, out var dataElement2, falseIfWrongType: false))
								{
									throw new ClientOutOfSyncNeedResync("ODB is already known by client, but is no longer available to DeltaAccess");
								}
								if (!(dataElement2.State is ObjectDataBlobStateFullData objectDataBlobStateFullData))
								{
									throw new ErrorExceptionTag(19277273u, ErrorValue.UnexpectedEndpointBehavior2, "We asked for full data, yet received partial");
								}
								revisionObject = new RevisionObject(current2.ObjectId, objectDataBlobStateFullData.Data, current2.ObjectRefs, ImmutableList<CellId>.Empty);
							}
							if (!_objects.ContainsKey(revisionObject.Id))
							{
								_objects.Add(revisionObject.Id, revisionObject);
							}
						}
					}
					finally
					{
						((IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
					}
				}
				else if (requireAllData)
				{
					throw new ClientOutOfSyncNeedResync();
				}
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
		}
		if (!revisionManifest.BaseRevisionId.IsNil)
		{
			if (storageIndex.MapKey<RevisionManifest>(new IndexNodeId(revisionManifest.BaseRevisionId), dataElements, throwIfKeyNotFound: false, throwIfDataElementNotFound: false, out var dataElement3))
			{
				SetFromRevisionManifest(dataElement3, storageIndex, dataElements, requireAllData);
			}
			else if (requireAllData)
			{
				throw new ClientOutOfSyncNeedResync();
			}
		}
	}
}
