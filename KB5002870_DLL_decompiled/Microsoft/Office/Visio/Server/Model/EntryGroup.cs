using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct EntryGroup
{
	private ValueBuffer valueBuffer;

	private FormulaBuffer[] formulas;

	private byte formulaCount;

	private PropertyRefCollection[] dependents;

	internal int GetEntryCount(MetaPropertyGroup propertyGroup)
	{
		MetaProperty firstProperty = propertyGroup.FirstProperty;
		if (firstProperty.IsIndexer)
		{
			if (!valueBuffer.IsEmpty)
			{
				return checked(valueBuffer.ByteCount - 6) / firstProperty.ByteCount;
			}
			return 0;
		}
		return propertyGroup.MaxCapacity;
	}

	internal FormulaToken GetToken(MetaProperty property, int index)
	{
		return valueBuffer.GetToken(property, index);
	}

	internal ValueToken GetValueToken(MetaProperty property, int index)
	{
		return valueBuffer.GetValueToken(property, index);
	}

	internal void SetToken(MetaProperty property, int index, FormulaToken token)
	{
		valueBuffer.SetToken(property, index, token);
	}

	internal EntryFlags TryGetValue(MetaProperty property, int index, out bool value)
	{
		return valueBuffer.TryGetValue(property, index, out value);
	}

	internal EntryFlags TryGetValue(MetaProperty property, int index, out byte value)
	{
		return valueBuffer.TryGetValue(property, index, out value);
	}

	internal EntryFlags TryGetValue(MetaProperty property, int index, out short value)
	{
		return valueBuffer.TryGetValue(property, index, out value);
	}

	internal EntryFlags TryGetValue(MetaProperty property, int index, out ushort value)
	{
		return valueBuffer.TryGetValue(property, index, out value);
	}

	internal EntryFlags TryGetValue(MetaProperty property, int index, out int value)
	{
		return valueBuffer.TryGetValue(property, index, out value);
	}

	internal EntryFlags TryGetValue(MetaProperty property, int index, out uint value)
	{
		return valueBuffer.TryGetValue(property, index, out value);
	}

	internal EntryFlags TryGetValue(MetaProperty property, int index, out double value)
	{
		return valueBuffer.TryGetValue(property, index, out value);
	}

	internal EntryFlags TryGetValue(MetaProperty property, int index, out Color value)
	{
		return valueBuffer.TryGetValue(property, index, out value);
	}

	internal object GetValue(MetaProperty property, int index)
	{
		return valueBuffer.GetValue(property, index);
	}

	internal void SetValue(MetaProperty property, int index, object value)
	{
		valueBuffer.SetValue(property, index, value);
	}

	internal ErrorCode GetErrorCode(MetaProperty property, int index)
	{
		return valueBuffer.GetErrorCode(property, index);
	}

	internal void SetErrorCode(MetaProperty property, int index, ErrorCode errorCode)
	{
		valueBuffer.SetErrorCode(property, index, errorCode);
	}

	internal FormulaBase GetFormula(MetaProperty property, int index)
	{
		switch (valueBuffer.GetEntryFlags(property, index))
		{
		case EntryFlags.Empty:
			return null;
		case EntryFlags.Deleted:
			return EmptyFormula.Instance;
		default:
			if (formulas != null && index < formulas.Length)
			{
				FormulaBuffer buffer = formulas[index];
				if (!buffer.IsEmpty)
				{
					return FormulaBase.FromBuffer(buffer);
				}
			}
			return null;
		}
	}

	internal void SetFormula(MetaProperty property, int index, FormulaBase formula)
	{
		switch (valueBuffer.GetEntryFlags(property, index))
		{
		case EntryFlags.Empty:
			if (formula != null)
			{
				throw new InvalidOperationException();
			}
			if (formulas != null && index < formulas.Length)
			{
				formulas[index].Clear();
			}
			break;
		case EntryFlags.Themed:
		case EntryFlags.Value:
			if (formula != null)
			{
				EnsureFormulaCount(checked(index + 1));
				ref FormulaBuffer reference = ref formulas[index];
				reference = formula.Buffer;
			}
			else if (formulas != null && index < formulas.Length)
			{
				formulas[index].Clear();
			}
			break;
		case EntryFlags.Deleted:
			if (!Entry.IsEmptyFormula(formula))
			{
				throw new InvalidOperationException();
			}
			break;
		default:
			throw new InvalidOperationException();
		}
	}

	internal PropertyRefCollection GetDependents(int index)
	{
		if (dependents != null && index < dependents.Length)
		{
			return dependents[index];
		}
		return null;
	}

	internal void SetDependents(int index, PropertyRefCollection dependentsToSet)
	{
		int num = checked(index + 1);
		if (dependents == null || dependents.Length < num)
		{
			Array.Resize(ref dependents, num);
		}
		dependents[index] = dependentsToSet;
	}

	internal bool InsertDependent(int index, PropertyRef dependent)
	{
		int num = checked(index + 1);
		if (dependents == null || dependents.Length < num)
		{
			Array.Resize(ref dependents, num);
			dependents[index] = new PropertyRefCollection(dependent);
			return true;
		}
		if (dependents[index] == null)
		{
			dependents[index] = new PropertyRefCollection(dependent);
			return true;
		}
		return dependents[index].Insert(dependent);
	}

	internal bool RemoveDependent(int index, PropertyRef dependent)
	{
		int num = checked(index + 1);
		if (dependents == null || dependents.Length < num)
		{
			return false;
		}
		PropertyRefCollection propertyRefCollection = dependents[index];
		if (propertyRefCollection == null)
		{
			return false;
		}
		if (!propertyRefCollection.Remove(dependent))
		{
			return false;
		}
		if (propertyRefCollection.GroupCount == 0)
		{
			dependents[index] = null;
		}
		return true;
	}

	public void TrimExcess()
	{
		valueBuffer.TrimExcess();
		if (formulas != null && formulaCount < formulas.Length)
		{
			FormulaBuffer[] sourceArray = formulas;
			formulas = new FormulaBuffer[formulaCount];
			Array.Copy(sourceArray, formulas, formulaCount);
		}
	}

	internal EntryGroup Clone()
	{
		return new EntryGroup
		{
			valueBuffer = valueBuffer.Clone(),
			formulas = formulas,
			formulaCount = formulaCount,
			dependents = dependents
		};
	}

	internal void MergeIndexerGroup(EntryGroup other, IndexerPropertyGroup indexerGroup)
	{
		if (other.valueBuffer.IsEmpty)
		{
			return;
		}
		MetaProperty firstProperty = indexerGroup.FirstProperty;
		int num = checked(other.valueBuffer.ByteCount - 6) / firstProperty.ByteCount;
		valueBuffer.EnsureCapacity(other.valueBuffer.ByteCount, other.valueBuffer.RefCount);
		checked
		{
			for (int i = 0; i < num; i++)
			{
				BufferPosition position = new BufferPosition(firstProperty.ByteOffset + i * firstProperty.ByteCount, firstProperty.RefOffset + i * firstProperty.RefCount);
				if (position.ByteOffset < other.valueBuffer.ByteCount)
				{
					valueBuffer.Merge(other.valueBuffer, firstProperty, position);
					continue;
				}
				break;
			}
		}
	}

	internal void MergePropertyGroup(EntryGroup other, RegularPropertyGroup propertyGroup)
	{
		if (other.valueBuffer.IsEmpty)
		{
			return;
		}
		int maxCapacity = propertyGroup.MaxCapacity;
		valueBuffer.EnsureCapacity(other.valueBuffer.ByteCount, other.valueBuffer.RefCount);
		for (int i = 0; i < maxCapacity; i = checked(i + 1))
		{
			MetaProperty propertyAtIndex = propertyGroup.GetPropertyAtIndex(i);
			if (propertyAtIndex != null)
			{
				BufferPosition position = new BufferPosition(propertyAtIndex.ByteOffset, propertyAtIndex.RefOffset);
				if (position.ByteOffset >= other.valueBuffer.ByteCount)
				{
					break;
				}
				valueBuffer.Merge(other.valueBuffer, propertyAtIndex, position);
			}
		}
	}

	public void EnsureFormulaCount(int count)
	{
		checked
		{
			if (formulas != null)
			{
				int num = formulas.Length;
				if (num < count)
				{
					FormulaBuffer[] sourceArray = formulas;
					formulas = new FormulaBuffer[Math.Max(count, num * 2)];
					Array.Copy(sourceArray, formulas, num);
				}
			}
			else
			{
				if (count <= 0)
				{
					throw new ArgumentException(null, "count");
				}
				formulas = new FormulaBuffer[Math.Max(count, 4)];
			}
			if (count > formulaCount)
			{
				formulaCount = (byte)count;
			}
		}
	}

	internal static bool Equals(EntryGroup group1, EntryGroup group2)
	{
		return ValueBuffer.Equals(group1.valueBuffer, group2.valueBuffer);
	}

	internal static bool Equals(EntryGroup group1, EntryGroup group2, MetaProperty property)
	{
		return ValueBuffer.Equals(group1.valueBuffer, group2.valueBuffer, property);
	}
}
