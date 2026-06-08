namespace Microsoft.Office.Visio.Server.Model;

internal abstract class Entry
{
	public abstract MetaProperty OwnerProperty { get; }

	public abstract FormulaToken Token { get; set; }

	public abstract ValueToken ValueToken { get; }

	public abstract object Value { get; set; }

	public abstract ErrorCode ErrorCode { get; set; }

	public abstract FormulaBase Formula { get; set; }

	public abstract PropertyRefCollection Dependents { get; internal set; }

	public static bool IsEmptyValue(object value)
	{
		return object.ReferenceEquals(value, EmptyValue.Instance);
	}

	public static bool IsDeletedValue(object value)
	{
		return object.ReferenceEquals(value, DeletedValue.Instance);
	}

	public static bool IsMissing(EntryFlags entryFlags)
	{
		if (entryFlags != EntryFlags.Empty)
		{
			return entryFlags == EntryFlags.Deleted;
		}
		return true;
	}

	public static bool IsMissingValue(object value)
	{
		if (value != null && !IsEmptyValue(value))
		{
			return IsDeletedValue(value);
		}
		return true;
	}

	public static bool IsThemedValue(object value)
	{
		return object.ReferenceEquals(value, ThemedValue.Instance);
	}

	public static bool IsSpecialValue(object value)
	{
		if (!IsEmptyValue(value) && !IsDeletedValue(value))
		{
			return IsThemedValue(value);
		}
		return true;
	}

	public static bool IsEmptyFormula(FormulaBase formula)
	{
		return formula.FormulaType == FormulaType.Empty;
	}

	public abstract EntryFlags TryGetValue(out bool value);

	public abstract EntryFlags TryGetValue(out byte value);

	public abstract EntryFlags TryGetValue(out short value);

	public abstract EntryFlags TryGetValue(out ushort value);

	public abstract EntryFlags TryGetValue(out int value);

	public abstract EntryFlags TryGetValue(out uint value);

	public abstract EntryFlags TryGetValue(out double value);

	public abstract EntryFlags TryGetValue(out Color value);

	public abstract bool InsertDependent(PropertyRef dependent);

	public abstract bool RemoveDependent(PropertyRef dependent);

	public abstract Entry Clone();

	public abstract Position ResolveName(string nameToResolve);

	public abstract int CountEntries(int group);

	public abstract Entry GetEntryAtPosition(Position entryPosition);

	public abstract Entry GetEntryByName(string entryName);

	public abstract EntryFlags TryGetValueAtPosition(Position valuePosition, out bool value);

	public abstract EntryFlags TryGetValueAtPosition(Position valuePosition, out byte value);

	public abstract EntryFlags TryGetValueAtPosition(Position valuePosition, out short value);

	public abstract EntryFlags TryGetValueAtPosition(Position valuePosition, out ushort value);

	public abstract EntryFlags TryGetValueAtPosition(Position valuePosition, out int value);

	public abstract EntryFlags TryGetValueAtPosition(Position valuePosition, out uint value);

	public abstract EntryFlags TryGetValueAtPosition(Position valuePosition, out double value);

	public abstract EntryFlags TryGetValueAtPosition(Position valuePosition, out Color value);

	public abstract object GetValueAtPosition(Position position);

	public abstract void SetValueAtPosition(Position position, object value);
}
