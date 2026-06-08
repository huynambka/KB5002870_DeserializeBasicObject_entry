using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class EntryProxy : Entry
{
	private readonly MetaProperty property;

	private readonly ValueNode valueNode;

	private readonly Position position;

	public override MetaProperty OwnerProperty => property;

	public override FormulaToken Token
	{
		get
		{
			return valueNode.PrimitiveGetToken(position);
		}
		set
		{
			valueNode.PrimitiveSetToken(position, value);
		}
	}

	public override ValueToken ValueToken => valueNode.PrimitiveGetValueToken(position);

	public override object Value
	{
		get
		{
			return valueNode.PrimitiveGetValue(position);
		}
		set
		{
			valueNode.PrimitiveSetValue(position, value);
		}
	}

	public override FormulaBase Formula
	{
		get
		{
			return valueNode.PrimitiveGetFormula(position);
		}
		set
		{
			valueNode.PrimitiveSetFormula(position, value);
		}
	}

	public override ErrorCode ErrorCode
	{
		get
		{
			return valueNode.PrimitiveGetErrorCode(position);
		}
		set
		{
			valueNode.PrimitiveSetErrorCode(position, value);
		}
	}

	internal ValueNode ValueNode => valueNode;

	internal ValueNode ActualNode => (ValueNode)Value;

	internal Position Position => position;

	public override PropertyRefCollection Dependents
	{
		get
		{
			return valueNode.PrimitiveGetDependents(position);
		}
		internal set
		{
			valueNode.PrimitiveSetDependents(position, value);
		}
	}

	public EntryProxy(MetaProperty property, ValueNode valueNode, Position position)
	{
		this.property = property;
		this.valueNode = valueNode;
		this.position = position;
	}

	public override EntryFlags TryGetValue(out bool value)
	{
		return valueNode.TryGetValue(position, out value);
	}

	public override EntryFlags TryGetValue(out byte value)
	{
		return valueNode.TryGetValue(position, out value);
	}

	public override EntryFlags TryGetValue(out short value)
	{
		return valueNode.TryGetValue(position, out value);
	}

	public override EntryFlags TryGetValue(out ushort value)
	{
		return valueNode.TryGetValue(position, out value);
	}

	public override EntryFlags TryGetValue(out int value)
	{
		return valueNode.TryGetValue(position, out value);
	}

	public override EntryFlags TryGetValue(out uint value)
	{
		return valueNode.TryGetValue(position, out value);
	}

	public override EntryFlags TryGetValue(out double value)
	{
		return valueNode.TryGetValue(position, out value);
	}

	public override EntryFlags TryGetValue(out Color value)
	{
		return valueNode.TryGetValue(position, out value);
	}

	public override bool InsertDependent(PropertyRef dependent)
	{
		return valueNode.PrimitiveInsertDependent(position, dependent);
	}

	public override bool RemoveDependent(PropertyRef dependent)
	{
		return valueNode.PrimitiveRemoveDependent(position, dependent);
	}

	public override Entry Clone()
	{
		throw new InvalidOperationException();
	}

	public override Position ResolveName(string nameToResolve)
	{
		ActualNode.TryResolveName(nameToResolve, out var result);
		return result;
	}

	public override int CountEntries(int group)
	{
		return ActualNode.PrimitiveGetEntryCount(group);
	}

	public override Entry GetEntryAtPosition(Position entryPosition)
	{
		return ActualNode.PrimitiveGetEntry(entryPosition);
	}

	public override Entry GetEntryByName(string entryName)
	{
		if (ActualNode.TryResolveName(entryName, out var position))
		{
			return ActualNode.PrimitiveGetEntry(position);
		}
		return null;
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out bool value)
	{
		return ActualNode.TryGetValue(valuePosition, out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out byte value)
	{
		return ActualNode.TryGetValue(valuePosition, out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out short value)
	{
		return ActualNode.TryGetValue(valuePosition, out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out ushort value)
	{
		return ActualNode.TryGetValue(valuePosition, out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out int value)
	{
		return ActualNode.TryGetValue(valuePosition, out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out uint value)
	{
		return ActualNode.TryGetValue(valuePosition, out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out double value)
	{
		return ActualNode.TryGetValue(valuePosition, out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out Color value)
	{
		return ActualNode.TryGetValue(valuePosition, out value);
	}

	public override object GetValueAtPosition(Position valuePosition)
	{
		return ActualNode.PrimitiveGetValue(valuePosition);
	}

	public override void SetValueAtPosition(Position valuePosition, object value)
	{
		ActualNode.PrimitiveSetValue(valuePosition, value);
	}
}
