using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel.Types;

namespace Microsoft.Ceres.Evaluation.Operators.Utilities;

public class MergeSpecification : SpecificationBase
{
	private readonly IRecordSetTypeDescriptor[] inputs;

	private readonly int thePrefix;

	public int FieldCount => thePrefix;

	public MergeSpecification(OperatorStatus status, IEnumerable<IRecordSetTypeDescriptor> inputTypes)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		IRecordSetTypeDescriptor[] array = (inputs = inputTypes.ToArray());
		if (inputTypes == null || array.Length == 0)
		{
			throw new ArgumentException("You must specify at least one input.");
		}
		thePrefix = array[0].RecordType.Count;
		if (!inputTypes.All((IRecordSetTypeDescriptor i) => i.RecordType.Count == thePrefix))
		{
			string text = "Not all inputs have the same number of fields.";
			if (status == null)
			{
				throw new SchemaException(text);
			}
			status.AddError(text);
			thePrefix = inputTypes.Min((IRecordSetTypeDescriptor i) => i.RecordType.Count);
		}
		Merge(thePrefix, array, status);
	}

	public void SetNullPrerequisite(int position, NullPrerequisite mode)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		if (position < 0 || position >= FieldCount)
		{
			throw new ArgumentException("The position is negative or is outside the record.");
		}
		bool flag = false;
		IEnumerable<bool> source = inputs.Select((IRecordSetTypeDescriptor i) => i.RecordType[position].CanBeNull);
		switch (mode)
		{
		case NullPrerequisite.AllInputsNull:
			flag = source.Aggregate(seed: true, (bool before, bool current) => before && current);
			break;
		case NullPrerequisite.AnyInputNull:
			flag = source.Aggregate(seed: false, (bool before, bool current) => before || current);
			break;
		}
		FieldOccurrence val = base.FieldOccurrences[position];
		if (val.CanBeNull != flag)
		{
			base.FieldOccurrences[position] = new FieldOccurrence(val.Name, val.Type, val.Position, flag);
		}
	}

	private void Merge(int prefix, IRecordSetTypeDescriptor[] inputTypes, OperatorStatus status)
	{
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		BitArray bitArray = new BitArray(prefix);
		IRecordTypeDescriptor recordType = inputTypes[0].RecordType;
		for (int i = 0; i < prefix; i++)
		{
			bitArray.Set(i, recordType[i].CanBeNull);
		}
		for (int j = 1; j < inputTypes.Length; j++)
		{
			for (int k = 0; k < prefix; k++)
			{
				IRecordTypeDescriptor recordType2 = inputTypes[j].RecordType;
				if (!recordType[k].Name.Equals(recordType2[k].Name) || !((object)recordType[k].Type).Equals((object)recordType2[k].Type))
				{
					string text = string.Concat("Discrepancy found at position ", k, " in the inputs: ", recordType, " != ", recordType2);
					if (status == null)
					{
						throw new SchemaException(text);
					}
					status.AddError(text);
				}
				else
				{
					bool value = bitArray.Get(k) || recordType2[k].CanBeNull;
					bitArray.Set(k, value);
				}
			}
		}
		for (int l = 0; l < prefix; l++)
		{
			base.FieldOccurrences.Add(new FieldOccurrence(recordType[l].Name, recordType[l].Type, l, bitArray.Get(l)));
		}
	}

	protected override int CalculateSortedPrefix()
	{
		return 0;
	}
}
