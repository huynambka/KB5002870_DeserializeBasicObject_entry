using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.CollabVectorClock;

namespace Cobalt;

public class CollabVectorClock : IEnumerable<ClockData>, IEnumerable, IDiagnosticDumpable, ICobaltSerializable, ICloneable
{
	private const int DefaultExpiryTimeInHours = 720;

	private const int DefaultMaxCapacity = 500;

	private const byte SchemaVersion = 1;

	private Dictionary<ArrayGuid, ClockData> _items;

	public bool IsDirty { get; set; }

	public int ExpiryTimeInHours { get; set; }

	public int MaxCapacity { get; set; }

	public FormattedString DiagnosticDumpName => "Collab Vector Clock";

	public CollabVectorClock()
	{
		_items = new Dictionary<ArrayGuid, ClockData>();
		ExpiryTimeInHours = 720;
		MaxCapacity = 500;
	}

	public CollabVectorClock(params ClockData[] items)
	{
		_items = new Dictionary<ArrayGuid, ClockData>(items.Length);
		foreach (ClockData item in items)
		{
			Add(item);
		}
		ExpiryTimeInHours = 720;
		MaxCapacity = 500;
	}

	public void Add(ClockData item)
	{
		if (_items.ContainsKey(item.ClientId))
		{
			_items[item.ClientId] = item;
			SetDirty();
		}
		else
		{
			_items.Add(item.ClientId, item);
			SetDirty();
		}
	}

	public void RemoveItemsOlderThanExpiryTime()
	{
		DateTime dateTime = DateTime.UtcNow.AddHours(checked(-ExpiryTimeInHours));
		ClockData[] array = _items.Values.ToArray();
		foreach (ClockData clockData in array)
		{
			if (clockData.LastModified < dateTime)
			{
				Remove(clockData);
			}
		}
	}

	public void TrimItemsToMaxCapacity()
	{
		if (_items.Count > MaxCapacity)
		{
			Dictionary<ArrayGuid, ClockData> items = _items.OrderBy((KeyValuePair<ArrayGuid, ClockData> pair) => pair.Value).Take(MaxCapacity).ToDictionary((KeyValuePair<ArrayGuid, ClockData> x) => x.Key, (KeyValuePair<ArrayGuid, ClockData> x) => x.Value);
			_items = items;
			SetDirty();
		}
	}

	public void Remove(ClockData item)
	{
		_items.Remove(item.ClientId);
		SetDirty();
	}

	public void SetDirty()
	{
		IsDirty = true;
	}

	public Atom Serialize()
	{
		return CobaltSerializable.Serialize(this);
	}

	public static CollabVectorClock FromBlob(Atom data)
	{
		return CobaltSerializable.Deserialize<CollabVectorClock>(data);
	}

	public static CollabVectorClock Deserialize(SerializationReader reader)
	{
		CollabVectorClockElement collabVectorClockElement = CollabVectorClockElement.Deserialize(reader);
		CollabVectorClock collabVectorClock = ((collabVectorClockElement.Items != null) ? new CollabVectorClock(collabVectorClockElement.Items.ToArray()) : new CollabVectorClock());
		collabVectorClock.IsDirty = false;
		return collabVectorClock;
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new CollabVectorClockElement
		{
			Items = new List<ClockData>(_items.Select((KeyValuePair<ArrayGuid, ClockData> keyvalue) => keyvalue.Value))
		}, idOfRootElement);
	}

	public string SerializeToBase64()
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		using CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(atomBuilder);
		cobaltBinaryWriter.Write((byte)1);
		cobaltBinaryWriter.Write(checked((short)_items.Count));
		foreach (ClockData value in _items.Values)
		{
			cobaltBinaryWriter.Write(value.ClientId);
			cobaltBinaryWriter.Write(value.ClockPrefix);
			cobaltBinaryWriter.Write(value.ClockValue);
		}
		Atom atom = atomBuilder.FinishBuild();
		return atom.ToBase64();
	}

	public static CollabVectorClock DeserializeFromBase64(string input)
	{
		CollabVectorClock collabVectorClock = new CollabVectorClock();
		if (string.IsNullOrEmpty(input))
		{
			return collabVectorClock;
		}
		Atom atom = Atom.CreateFromBase64(input);
		using CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom);
		byte b = cobaltBinaryReader.ReadByte();
		short num = cobaltBinaryReader.ReadInt16();
		if (b != 1)
		{
			throw new InvalidOperationException($"Schema version '{b}' not supported");
		}
		for (int i = 0; i < num; i = checked(i + 1))
		{
			collabVectorClock.Add(new ClockData
			{
				ClientId = cobaltBinaryReader.ReadGuid(),
				ClockPrefix = cobaltBinaryReader.ReadGuid(),
				ClockValue = cobaltBinaryReader.ReadUInt32()
			});
		}
		return collabVectorClock;
	}

	public IEnumerator<ClockData> GetEnumerator()
	{
		return _items.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Clock Data entries", (_items.Count > 0) ? ((IEnumerable)_items) : ((IEnumerable)"None"));
		return diagnosticDumpTable;
	}

	public object Clone()
	{
		return CobaltSerializable.RoundtripObject(this);
	}
}
