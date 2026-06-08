using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public class LogConfigAdvanced : SerializableLogConfig
{
	private readonly IDictionary<ComponentId, bool> _tagStates;

	private readonly IDictionary<Log.Level, bool> _levelStates;

	public ISet<ComponentId> EnabledTags => new HashSet<ComponentId>(from kv in _tagStates
		where kv.Value
		select kv.Key);

	public Log.Level HighestLevel => (from kv in _levelStates
		where kv.Value
		select kv.Key).Max();

	public IEnumerable<ComponentId> AvailableTags => _tagStates.Keys;

	public IEnumerable<Log.Level> AvailableLevels => _levelStates.Keys;

	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 3u);

	public event EventHandler Changed;

	public LogConfigAdvanced()
	{
		_tagStates = Enum.GetValues(typeof(ComponentId)).Cast<ComponentId>().ToDictionary((ComponentId tag) => tag, (ComponentId tag) => false);
		_levelStates = Enum.GetValues(typeof(Log.Level)).Cast<Log.Level>().ToDictionary((Log.Level level) => level, (Log.Level level) => false);
	}

	public LogConfigAdvanced(IEnumerable<ComponentId> tags, Log.Level toLevel)
		: this()
	{
		foreach (ComponentId item in tags ?? Enumerable.Empty<ComponentId>())
		{
			SetTag(item, enabled: true);
		}
		SetToLevel(toLevel);
	}

	public LogConfigAdvanced(IEnumerable<ComponentId> tags, IEnumerable<Log.Level> levels)
		: this()
	{
		foreach (ComponentId tag in tags)
		{
			SetTag(tag, enabled: true);
		}
		foreach (Log.Level level in levels)
		{
			SetLevel(level, enabled: true);
		}
	}

	public LogConfigAdvanced(LogConfigAdvanced copyFrom)
	{
		_tagStates = new Dictionary<ComponentId, bool>(copyFrom._tagStates);
		_levelStates = new Dictionary<Log.Level, bool>(copyFrom._levelStates);
	}

	public override bool IsEnabled(ComponentId tag, Log.Level level)
	{
		if (!_tagStates.TryGetValue(tag, out var value))
		{
			return false;
		}
		if (!_levelStates.TryGetValue(level, out var value2))
		{
			return false;
		}
		if (value)
		{
			return value2;
		}
		return false;
	}

	public void SetTagsAndLevels(IEnumerable<ComponentId> enabledTags, IEnumerable<Log.Level> enabledLevels)
	{
		KeyValuePair<ComponentId, bool>[] array = _tagStates.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<ComponentId, bool> keyValuePair = array[i];
			_tagStates[keyValuePair.Key] = enabledTags.Contains(keyValuePair.Key);
		}
		KeyValuePair<Log.Level, bool>[] array2 = _levelStates.ToArray();
		for (int j = 0; j < array2.Length; j++)
		{
			KeyValuePair<Log.Level, bool> keyValuePair2 = array2[j];
			_levelStates[keyValuePair2.Key] = enabledLevels.Contains(keyValuePair2.Key);
		}
		RaiseChangedEvent();
	}

	public void SetTagsAndLevels(IEnumerable<ComponentId> enabledTags, Log.Level level)
	{
		KeyValuePair<ComponentId, bool>[] array = _tagStates.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<ComponentId, bool> keyValuePair = array[i];
			_tagStates[keyValuePair.Key] = enabledTags.Contains(keyValuePair.Key);
		}
		SetToLevel(level);
	}

	public void SetTag(ComponentId tag, bool enabled)
	{
		_tagStates[tag] = enabled;
		RaiseChangedEvent();
	}

	public void SetLevel(Log.Level level, bool enabled)
	{
		_levelStates[level] = enabled;
		RaiseChangedEvent();
	}

	public void SetToLevel(Log.Level level)
	{
		for (Log.Level level2 = Log.Level.Always; level2 <= Log.Level.Max; level2 = checked(level2 + 1))
		{
			_levelStates[level2] = level2 <= level;
		}
		RaiseChangedEvent();
	}

	public void EnableAll()
	{
		SetTagsAndLevels(AvailableTags, AvailableLevels);
	}

	private void RaiseChangedEvent()
	{
		if (this.Changed != null)
		{
			this.Changed(this, EventArgs.Empty);
		}
	}

	protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
		base.Serialize(polyWriter);
		PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
		IBinarySerializationWriter binarySerializationWriter = writer;
		if (binarySerializationWriter == null)
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			if (_tagStates != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((uint)_tagStates.Count);
				foreach (KeyValuePair<ComponentId, bool> tagState in _tagStates)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)tagState.Key));
					num += BoolBinarySerializer.GetBinarySerializedSize(tagState.Value);
				}
			}
			else
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
			}
			if (_levelStates != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((uint)_levelStates.Count);
				foreach (KeyValuePair<Log.Level, bool> levelState in _levelStates)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)levelState.Key));
					num += BoolBinarySerializer.GetBinarySerializedSize(levelState.Value);
				}
			}
			else
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
			}
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			if (_tagStates != null)
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)_tagStates.Count);
				foreach (KeyValuePair<ComponentId, bool> tagState2 in _tagStates)
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, unchecked((ulong)tagState2.Key));
					BoolBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, tagState2.Value);
				}
			}
			else
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
			}
			if (_levelStates != null)
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)_levelStates.Count);
				foreach (KeyValuePair<Log.Level, bool> levelState2 in _levelStates)
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, unchecked((ulong)levelState2.Key));
					BoolBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, levelState2.Value);
				}
			}
			else
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
			}
			writer.Finish();
		}
	}

	public LogConfigAdvanced(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		checked
		{
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					_tagStates = new Dictionary<ComponentId, bool>((int)num);
					for (ulong num2 = 0uL; num2 < num; num2++)
					{
						ulong num3 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						unchecked
						{
							ComponentId key = (ComponentId)checked((uint)num3);
							bool value = BoolBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							_tagStates.Add(key, value);
						}
					}
					if (binaryItemGroupReader.MoreItems)
					{
						ulong num4 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						_levelStates = new Dictionary<Log.Level, bool>((int)num4);
						for (ulong num5 = 0uL; num5 < num4; num5++)
						{
							ulong num6 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							unchecked
							{
								Log.Level key2 = (Log.Level)checked((uint)num6);
								bool value2 = BoolBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								_levelStates.Add(key2, value2);
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}
	}
}
