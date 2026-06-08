using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class CompositeEntry : Entry
{
	private ValueNode valueNode;

	private PropertyRefCollection dependents;

	public ValueNode ValueNode => valueNode;

	public override MetaProperty OwnerProperty => null;

	public override FormulaToken Token
	{
		get
		{
			return ValueToken;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public override ValueToken ValueToken => valueNode;

	public override object Value
	{
		get
		{
			return valueNode;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public override FormulaBase Formula
	{
		get
		{
			return null;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public override ErrorCode ErrorCode
	{
		get
		{
			return ErrorCode.NoError;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public override PropertyRefCollection Dependents
	{
		get
		{
			return dependents;
		}
		internal set
		{
			dependents = value;
		}
	}

	public CompositeEntry(MetaType metaType)
	{
		valueNode = new GenericValueNode(metaType, null);
	}

	private CompositeEntry(CompositeEntry source)
	{
		valueNode = source.valueNode.Clone();
		dependents = source.dependents;
	}

	public override EntryFlags TryGetValue(out bool value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValue(out byte value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValue(out short value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValue(out ushort value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValue(out int value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValue(out uint value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValue(out double value)
	{
		throw new InvalidOperationException();
	}

	public override EntryFlags TryGetValue(out Color value)
	{
		throw new InvalidOperationException();
	}

	public override bool InsertDependent(PropertyRef dependent)
	{
		if (dependents != null)
		{
			return dependents.Insert(dependent);
		}
		dependents = new PropertyRefCollection(dependent);
		return true;
	}

	public override bool RemoveDependent(PropertyRef dependent)
	{
		if (dependents == null)
		{
			return false;
		}
		if (!dependents.Remove(dependent))
		{
			return false;
		}
		if (dependents.GroupCount == 0)
		{
			dependents = null;
		}
		return true;
	}

	public override Entry Clone()
	{
		return new CompositeEntry(this);
	}

	public override Position ResolveName(string nameToResolve)
	{
		return Position.Invalid;
	}

	public override int CountEntries(int group)
	{
		return valueNode.PrimitiveGetEntryCount(group);
	}

	public override Entry GetEntryAtPosition(Position entryPosition)
	{
		return valueNode.PrimitiveGetEntry(entryPosition);
	}

	public override Entry GetEntryByName(string entryName)
	{
		if (valueNode.TryResolveName(entryName, out var position))
		{
			return valueNode.PrimitiveGetEntry(position);
		}
		return null;
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out bool value)
	{
		return ValueNode.TryGetValue(valuePosition, out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out byte value)
	{
		return ValueNode.TryGetValue(valuePosition, out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out short value)
	{
		return ValueNode.TryGetValue(valuePosition, out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out ushort value)
	{
		return ValueNode.TryGetValue(valuePosition, out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out int value)
	{
		return ValueNode.TryGetValue(valuePosition, out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out uint value)
	{
		return ValueNode.TryGetValue(valuePosition, out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out double value)
	{
		return ValueNode.TryGetValue(valuePosition, out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out Color value)
	{
		return ValueNode.TryGetValue(valuePosition, out value);
	}

	public override object GetValueAtPosition(Position valuePosition)
	{
		return valueNode.PrimitiveGetValue(valuePosition);
	}

	public override void SetValueAtPosition(Position valuePosition, object value)
	{
		valueNode.PrimitiveSetValue(valuePosition, value);
	}
}
