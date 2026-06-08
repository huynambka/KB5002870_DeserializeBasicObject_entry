using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;

namespace Cobalt;

internal class ObjectSaveStateInternal : ObjectSaveState
{
	private sealed class Modification
	{
		public Atom Data { get; set; }

		public DataElementId OdbId { get; set; }

		public ImmutableList<ObjectId> ObjectRefences { get; set; }

		public ImmutableList<CellId> CellReferences { get; set; }

		public bool Processed { get; set; }
	}

	private readonly ObjectId _objectId;

	private readonly ObjectChangeFrequency _changeFrequency;

	private readonly ObjectLoadStateInternal _baseState;

	private Dictionary<PartitionId, Modification> _modifications;

	public ObjectSaveStateInternal(ObjectId objectId, ObjectChangeFrequency changeFrequency, ObjectLoadStateInternal objectLoadStateInternal = null)
	{
		_objectId = objectId;
		_changeFrequency = changeFrequency;
		_baseState = objectLoadStateInternal;
		_modifications = new Dictionary<PartitionId, Modification>();
	}

	public override void SetDataForPartition(PartitionId partitionId, Atom data, bool inlined = true)
	{
		Modification addIfNot = _modifications.GetAddIfNot(partitionId);
		addIfNot.Data = data;
		if (!inlined)
		{
			addIfNot.OdbId = DataElementId.New();
		}
	}

	public void SetReferencesForPartition(PartitionId partitionId, ImmutableList<ObjectId> objectRefs, ImmutableList<CellId> cellRefs)
	{
		Modification addIfNot = _modifications.GetAddIfNot(partitionId);
		addIfNot.ObjectRefences = objectRefs;
		addIfNot.CellReferences = cellRefs;
	}

	public Dictionary<DataElementId, Atom> GetDataForOdbs()
	{
		return _modifications.Where((KeyValuePair<PartitionId, Modification> mod) => !mod.Value.OdbId.IsNil).ToDictionary((KeyValuePair<PartitionId, Modification> modification) => modification.Value.OdbId, (KeyValuePair<PartitionId, Modification> modification) => modification.Value.Data);
	}

	public ObjectLoadStateInternal BuildLoadState()
	{
		if (_modifications.Count == 0)
		{
			return _baseState;
		}
		ObjectLoadStateInternal objectLoadStateInternal = new ObjectLoadStateInternal(_objectId);
		if (_baseState != null)
		{
			foreach (Tuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode> objectState in _baseState.ObjectStates)
			{
				ObjectStateInObjectGroup item = objectState.Item1;
				DataElementGraph.ObjectGroupNode item2 = objectState.Item2;
				if (!_modifications.TryGetValue(item.PartitionId, out var value))
				{
					objectLoadStateInternal.AddObjectState(item, item2);
					continue;
				}
				if (item is ObjectStateInlinedData)
				{
					objectLoadStateInternal.AddObjectState(new ObjectStateInlinedData(_objectId, item.PartitionId, item.ChangeFrequency, value.ObjectRefences ?? item.ObjectRefs, value.CellReferences ?? item.CellRefs, value.Data ?? ((ObjectStateInlinedData)item).Data), null);
				}
				else
				{
					if (!(item is ObjectStateOdbData))
					{
						throw new CatastrophicBugException("Unsupported ObjectState type");
					}
					objectLoadStateInternal.AddObjectState(new ObjectStateOdbData(_objectId, item.PartitionId, item.ChangeFrequency, value.ObjectRefences ?? item.ObjectRefs, value.CellReferences ?? item.CellRefs, value.OdbId), null);
				}
				value.Processed = true;
			}
		}
		foreach (KeyValuePair<PartitionId, Modification> item3 in _modifications.Where((KeyValuePair<PartitionId, Modification> x) => !x.Value.Processed))
		{
			Modification value2 = item3.Value;
			if (value2.OdbId == DataElementId.Nil)
			{
				objectLoadStateInternal.AddObjectState(new ObjectStateInlinedData(_objectId, item3.Key, _changeFrequency, value2.ObjectRefences, value2.CellReferences, value2.Data ?? Atom.Empty), null);
			}
			else
			{
				objectLoadStateInternal.AddObjectState(new ObjectStateOdbData(_objectId, item3.Key, _changeFrequency, value2.ObjectRefences, value2.CellReferences, value2.OdbId), null);
			}
		}
		_modifications = null;
		return objectLoadStateInternal;
	}
}
