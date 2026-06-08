using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Collections;

namespace Cobalt.CellStorage;

public class IntelligentObjectGroupFactorer : ObjectGroupFactorer
{
	private class FrequencyBucket
	{
		private readonly IntelligentObjectGroupFactorer _objectGroupFactorer;

		private ObjectGroupNode _currentObjectGroupNode;

		private ulong _sizeInBytesOfObjectsInCurrentObjectGroup;

		public ObjectChangeFrequency Frequency { get; private set; }

		public ulong MaxSize { get; private set; }

		public FrequencyBucket(IntelligentObjectGroupFactorer objectGroupFactorer, ObjectChangeFrequency frequency, ulong maxSize)
		{
			_objectGroupFactorer = objectGroupFactorer;
			Frequency = frequency;
			MaxSize = maxSize;
		}

		public void Add(ObjectPartition obj)
		{
			ulong num = ObjectSize(obj);
			checked
			{
				if (_currentObjectGroupNode == null || (_sizeInBytesOfObjectsInCurrentObjectGroup + num > MaxSize && _currentObjectGroupNode.CountOfObjects > 0))
				{
					CommitObjectGroup();
				}
				EnsureCurrentObjectGroup();
				_currentObjectGroupNode.AddObject(obj);
				_sizeInBytesOfObjectsInCurrentObjectGroup += num;
			}
		}

		public void AddBatch(IEnumerable<ObjectPartition> objects)
		{
			checked
			{
				ulong num = objects.Aggregate(0uL, (ulong acc, ObjectPartition o) => acc + ObjectSize(o));
				if (_currentObjectGroupNode == null || (_sizeInBytesOfObjectsInCurrentObjectGroup + num > MaxSize && _currentObjectGroupNode.CountOfObjects > 0))
				{
					CommitObjectGroup();
				}
				EnsureCurrentObjectGroup();
				foreach (ObjectPartition @object in objects)
				{
					_currentObjectGroupNode.AddObject(@object);
				}
				_sizeInBytesOfObjectsInCurrentObjectGroup += num;
			}
		}

		public void CommitObjectGroup()
		{
			if (_currentObjectGroupNode != null && _currentObjectGroupNode.CountOfObjects != 0)
			{
				_objectGroupFactorer._completedObjectGroups.Add(_currentObjectGroupNode);
				_currentObjectGroupNode = null;
				_sizeInBytesOfObjectsInCurrentObjectGroup = 0uL;
			}
		}

		private void EnsureCurrentObjectGroup()
		{
			if (_currentObjectGroupNode == null)
			{
				_currentObjectGroupNode = _objectGroupFactorer.GetNewObjectGroupNode();
				_sizeInBytesOfObjectsInCurrentObjectGroup = 0uL;
			}
		}

		private ulong ObjectSize(ObjectPartition obj)
		{
			if (obj.TheData is ObjectPartition.InlineData inlineData)
			{
				return checked((ulong)inlineData.Data.Length);
			}
			return DataElementId.GetBinarySerializedSize(((ObjectPartition.OdbData)obj.TheData).Node.Id.AsDataElementId);
		}
	}

	private const ulong MaxGroupSizeOther = 1048576uL;

	private readonly Dictionary<ObjectChangeFrequency, FrequencyBucket> _frequencyBuckets = new Dictionary<ObjectChangeFrequency, FrequencyBucket>();

	private static readonly Dictionary<ObjectChangeFrequency, ulong> MaxGroupSizes = new Dictionary<ObjectChangeFrequency, ulong>
	{
		{
			ObjectChangeFrequency.Unknown,
			8192uL
		},
		{
			ObjectChangeFrequency.Frequent,
			8192uL
		},
		{
			ObjectChangeFrequency.Infrequent,
			8192uL
		},
		{
			ObjectChangeFrequency.Solo,
			1uL
		}
	};

	private readonly List<ObjectGroupNode> _completedObjectGroups = new List<ObjectGroupNode>();

	public IntelligentObjectGroupFactorer(DataElementGraphUpdate update, SerialNumber originalSerialNumber)
		: base(update, originalSerialNumber)
	{
	}

	protected override void OnAddObject(RevisionBuilder.UpdatedObject updatedObject)
	{
		ObjectChangeFrequency frequency = updatedObject.NewObjects.FirstOrDefault()?.ChangeFrequency ?? ObjectChangeFrequency.Unknown;
		GetFrequencyBucket(frequency).AddBatch(updatedObject.NewObjects);
	}

	protected override IEnumerable<ObjectGroupNode> OnFinish()
	{
		foreach (FrequencyBucket value in _frequencyBuckets.Values)
		{
			value.CommitObjectGroup();
		}
		return _completedObjectGroups;
	}

	private FrequencyBucket GetFrequencyBucket(ObjectChangeFrequency frequency)
	{
		if (_frequencyBuckets.TryGetValue(frequency, out var value))
		{
			return value;
		}
		if (!MaxGroupSizes.TryGetValue(frequency, out var maxSize))
		{
			maxSize = 1048576uL;
		}
		return ((IDictionary<ObjectChangeFrequency, FrequencyBucket>)_frequencyBuckets).GetAddIfNot(frequency, (Func<FrequencyBucket>)(() => new FrequencyBucket(this, frequency, maxSize)));
	}
}
