using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel.Types;

namespace Microsoft.Ceres.Evaluation.Operators.Utilities;

[Serializable]
public abstract class SpecificationBase
{
	private readonly List<FieldOccurrence> fields = new List<FieldOccurrence>();

	private IEnumerable<FieldOccurrence> primaryKeysToUse;

	private int sortedPrefixToUse = -1;

	protected List<FieldOccurrence> FieldOccurrences => fields;

	internal SpecificationBase()
	{
	}

	public void SetSortedPrefix(int sortedPrefix)
	{
		if (sortedPrefix < 0 || sortedPrefix > FieldOccurrences.Count)
		{
			throw new ArgumentException("Sorted prefix negative or higher than the number of fields.");
		}
		sortedPrefixToUse = sortedPrefix;
	}

	public void SetPrimaryKeys(params int[] positions)
	{
		SetPrimaryKeys((IEnumerable<int>)positions);
	}

	public void SetPrimaryKeys(IEnumerable<int> positions)
	{
		IList<FieldOccurrence> list = new List<FieldOccurrence>(1);
		foreach (int position in positions)
		{
			if (position < 0 || position >= FieldOccurrences.Count)
			{
				throw new ArgumentException("Position outside the range of fields");
			}
			list.Add(FieldOccurrences[position]);
		}
		primaryKeysToUse = list;
	}

	public void SetPrimaryKeys(params string[] names)
	{
		SetPrimaryKeys((IEnumerable<string>)names);
	}

	public void SetPrimaryKeys(IEnumerable<string> names)
	{
		IList<FieldOccurrence> list = new List<FieldOccurrence>(1);
		foreach (string name in names)
		{
			string theName = name;
			FieldOccurrence val = FieldOccurrences.FirstOrDefault((FieldOccurrence fo) => fo.Name.Equals(theName));
			if (val == null)
			{
				throw new ArgumentException("No field with name " + name);
			}
			list.Add(val);
		}
		primaryKeysToUse = list;
	}

	public void SetPrimaryKeys(IEnumerable<FieldOccurrence> keys)
	{
		SetPrimaryKeys(keys.Select((FieldOccurrence k) => k.Name));
	}

	public IRecordSetTypeDescriptor MakeOutputType()
	{
		if (sortedPrefixToUse < 0)
		{
			sortedPrefixToUse = CalculateSortedPrefix();
		}
		RecordTypeDescriptorBuilder builder = RecordTypeDescriptors.Builder();
		FieldOccurrences.ForEach(delegate(FieldOccurrence f)
		{
			builder.AddField(f);
		});
		IRecordTypeDescriptor recordType = builder.Build();
		IEnumerable<FieldOccurrence> enumerable = ((primaryKeysToUse != null) ? primaryKeysToUse.Select((FieldOccurrence f) => ((IEnumerable<FieldOccurrence>)recordType).First((FieldOccurrence g) => g.Name == f.Name)) : null);
		return RecordSetTypeDescriptors.Create(recordType, sortedPrefixToUse, enumerable);
	}

	protected abstract int CalculateSortedPrefix();
}
