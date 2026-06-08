using System.ComponentModel;

namespace Microsoft.Office.Visio.Server.Model;

internal abstract class MetaObject : IMetaObject
{
	private readonly Entry valueEntry;

	[Browsable(false)]
	public Entry ValueEntry => valueEntry;

	internal MetaObject(Entry valueEntry)
	{
		this.valueEntry = valueEntry;
	}

	public bool GetBooleanValue(MetaProperty property)
	{
		return GetBooleanValue(ValueEntry, property);
	}

	public byte GetByteValue(MetaProperty property)
	{
		return GetByteValue(ValueEntry, property);
	}

	public short GetInt16Value(MetaProperty property)
	{
		return GetInt16Value(ValueEntry, property);
	}

	public ushort GetUInt16Value(MetaProperty property)
	{
		return GetUInt16Value(ValueEntry, property);
	}

	public int GetInt32Value(MetaProperty property)
	{
		return GetInt32Value(ValueEntry, property);
	}

	public uint GetUInt32Value(MetaProperty property)
	{
		return GetUInt32Value(ValueEntry, property);
	}

	public double GetDoubleValue(MetaProperty property)
	{
		return GetDoubleValue(ValueEntry, property);
	}

	public Color GetColorValue(MetaProperty property)
	{
		return GetColorValue(ValueEntry, property);
	}

	public object GetValue(MetaProperty property)
	{
		return GetValue(this, property);
	}

	public void SetValue(MetaProperty property, object value)
	{
		SetValue(this, property, value);
	}

	internal static bool GetBooleanValue(Entry entry, MetaProperty property)
	{
		bool value;
		EntryFlags entryFlags = entry.TryGetValueAtPosition(property.Position, out value);
		if (entryFlags == EntryFlags.Value)
		{
			return value;
		}
		return (bool)property.DefaultValue;
	}

	internal static byte GetByteValue(Entry entry, MetaProperty property)
	{
		byte value;
		EntryFlags entryFlags = entry.TryGetValueAtPosition(property.Position, out value);
		if (entryFlags == EntryFlags.Value)
		{
			return value;
		}
		return (byte)property.DefaultValue;
	}

	internal static short GetInt16Value(Entry entry, MetaProperty property)
	{
		short value;
		EntryFlags entryFlags = entry.TryGetValueAtPosition(property.Position, out value);
		if (entryFlags == EntryFlags.Value)
		{
			return value;
		}
		return (short)property.DefaultValue;
	}

	internal static ushort GetUInt16Value(Entry entry, MetaProperty property)
	{
		ushort value;
		EntryFlags entryFlags = entry.TryGetValueAtPosition(property.Position, out value);
		if (entryFlags == EntryFlags.Value)
		{
			return value;
		}
		return (ushort)property.DefaultValue;
	}

	internal static int GetInt32Value(Entry entry, MetaProperty property)
	{
		int value;
		EntryFlags entryFlags = entry.TryGetValueAtPosition(property.Position, out value);
		if (entryFlags == EntryFlags.Value)
		{
			return value;
		}
		return (int)property.DefaultValue;
	}

	internal static uint GetUInt32Value(Entry entry, MetaProperty property)
	{
		uint value;
		EntryFlags entryFlags = entry.TryGetValueAtPosition(property.Position, out value);
		if (entryFlags == EntryFlags.Value)
		{
			return value;
		}
		return (uint)property.DefaultValue;
	}

	internal static double GetDoubleValue(Entry entry, MetaProperty property)
	{
		double value;
		EntryFlags entryFlags = entry.TryGetValueAtPosition(property.Position, out value);
		if (entryFlags == EntryFlags.Value)
		{
			return value;
		}
		return (double)property.DefaultValue;
	}

	internal static Color GetColorValue(Entry entry, MetaProperty property)
	{
		Color value;
		EntryFlags entryFlags = entry.TryGetValueAtPosition(property.Position, out value);
		if (entryFlags == EntryFlags.Value)
		{
			return value;
		}
		return (Color)property.DefaultValue;
	}

	internal static object GetValue(IMetaObject metaObject, MetaProperty property)
	{
		Entry entryAtPosition = metaObject.ValueEntry.GetEntryAtPosition(property.Position);
		if (entryAtPosition == null)
		{
			return property.Value;
		}
		if (property.IsComposite)
		{
			return MetaType.FromTypeId(property.MetaTypeId).CreateObject(entryAtPosition);
		}
		return entryAtPosition.Value;
	}

	internal static void SetValue(IMetaObject metaObject, MetaProperty property, object value)
	{
		metaObject.ValueEntry.SetValueAtPosition(property.Position, value);
	}

	internal static object GetValue(VObject vobject, PositionTreePath treePath)
	{
		object obj = vobject.RetrieveValue(treePath);
		if (obj is ValueNode valueNode)
		{
			VirtualEntry virtualEntry = new VirtualEntry(vobject, treePath);
			CachedEntry entry = new CachedEntry(valueNode, virtualEntry);
			return MetaType.FromTypeId(valueNode.GetMetaType().TypeId).CreateObject(entry);
		}
		return obj;
	}
}
