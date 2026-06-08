using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Evaluation.DataModel.Types;

namespace Microsoft.Ceres.Evaluation.Operators.Utilities;

[Serializable]
public class TransformationSpecification : SpecificationBase
{
	private readonly HashSet<string> existingNames = new HashSet<string>();

	private readonly IList<Pair<int, int>> encoding = new List<Pair<int, int>>();

	private readonly IDictionary<int, IRecordSetTypeDescriptor> inputTypes = new Dictionary<int, IRecordSetTypeDescriptor>();

	public int InputCount => inputTypes.Keys.Count();

	public int FieldCount => encoding.Count;

	public IEnumerable<Pair<int, int>> Encoding => encoding;

	private void AddNewField(int index, int pos, FieldOccurrence fieldOccurrence, NameCollisionMode mode)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		if (!existingNames.Contains(fieldOccurrence.Name))
		{
			base.FieldOccurrences.Add(fieldOccurrence);
			encoding.Add(new Pair<int, int>(index, pos));
			existingNames.Add(fieldOccurrence.Name);
			return;
		}
		switch (mode)
		{
		case NameCollisionMode.FailIfExisting:
			throw new SchemaException("Added field " + fieldOccurrence.Name + " which already was present.");
		case NameCollisionMode.ReplaceExisting:
		{
			int index3 = base.FieldOccurrences.FindIndex((FieldOccurrence f) => f.Name.Equals(fieldOccurrence.Name));
			base.FieldOccurrences[index3] = fieldOccurrence;
			encoding[index3] = new Pair<int, int>(index, pos);
			break;
		}
		case NameCollisionMode.RemoveExisting:
		{
			int index2 = base.FieldOccurrences.FindIndex((FieldOccurrence f) => f.Name.Equals(fieldOccurrence.Name));
			base.FieldOccurrences.RemoveAt(index2);
			encoding.RemoveAt(index2);
			base.FieldOccurrences.Add(fieldOccurrence);
			encoding.Add(new Pair<int, int>(index, pos));
			break;
		}
		case NameCollisionMode.SkipIfExisting:
			break;
		}
	}

	private void StoreInputDescriptor(int index, IRecordSetTypeDescriptor descriptor)
	{
		if (inputTypes.ContainsKey(index))
		{
			IRecordSetTypeDescriptor val = inputTypes[index];
			if (val != descriptor)
			{
				throw new ArgumentException(string.Concat("Added fields for input ", index, "  with two different input descriptors: ", val, " and ", descriptor));
			}
		}
		else
		{
			inputTypes[index] = descriptor;
		}
	}

	protected override int CalculateSortedPrefix()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (encoding.Count == 0)
		{
			return 0;
		}
		int first = encoding[0].First;
		if (first < 0)
		{
			return 0;
		}
		int sortedPrefix = inputTypes[first].SortedPrefix;
		sortedPrefix = Math.Min(sortedPrefix, encoding.Count);
		int i;
		for (i = 0; i < sortedPrefix && encoding[i].First == first && encoding[i].Second == i; i++)
		{
		}
		return i;
	}

	public void AddAll(int index, IRecordSetTypeDescriptor input)
	{
		AddAll(index, input, NameCollisionMode.FailIfExisting);
	}

	public void AddAll(int index, IRecordSetTypeDescriptor input, NameCollisionMode nameCollisionMode)
	{
		AddPrefix(index, input, input.RecordType.Count, nameCollisionMode);
	}

	public void AddPrefix(int index, IRecordSetTypeDescriptor input, int prefix)
	{
		AddPrefix(index, input, prefix, NameCollisionMode.FailIfExisting);
	}

	public void AddPrefix(int index, IRecordSetTypeDescriptor input, int prefix, NameCollisionMode nameCollisionMode)
	{
		if (index < 0)
		{
			throw new ArgumentException("The index must be non-negative, but was " + index);
		}
		prefix = Math.Min(prefix, input.RecordType.Count);
		for (int i = 0; i < prefix; i++)
		{
			AddNewField(index, i, input.RecordType[i], nameCollisionMode);
		}
		StoreInputDescriptor(index, input);
	}

	public void AddSubset(int index, IRecordSetTypeDescriptor input, params int[] positions)
	{
		AddSubset(index, input, NameCollisionMode.FailIfExisting, positions);
	}

	public void AddSubset(int index, IRecordSetTypeDescriptor input, NameCollisionMode nameCollisionMode, params int[] positions)
	{
		for (int i = 0; i < positions.Length; i++)
		{
			AddNewField(index, positions[i], input.RecordType[positions[i]], nameCollisionMode);
		}
		StoreInputDescriptor(index, input);
	}

	public void AddOwn(string name, ITypeDescriptor type, bool canBeNull)
	{
		AddOwn(name, type, canBeNull, NameCollisionMode.FailIfExisting);
	}

	public void AddOwn(string name, ITypeDescriptor type, bool canBeNull, NameCollisionMode nameCollisionMode)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		AddNewField(-1, -1, new FieldOccurrence(name, type, 0, canBeNull), nameCollisionMode);
	}
}
