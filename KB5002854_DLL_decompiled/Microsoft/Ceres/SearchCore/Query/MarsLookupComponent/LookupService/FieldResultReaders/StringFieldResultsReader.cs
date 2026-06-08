using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.FieldResultReaders;

internal sealed class StringFieldResultsReader : IFieldResultsReader
{
	private readonly IStrings[] fieldValues;

	private readonly bool multiValue;

	public string Name { get; private set; }

	public StringFieldResultsReader(string name, IEnumerable<IDocSumField> fieldValues, bool multiValue)
	{
		Name = name;
		this.fieldValues = fieldValues.Cast<IStrings>().ToArray();
		this.multiValue = multiValue;
	}

	public void TransferValueToField(int index, IUpdateableField field)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		IList<string> values = fieldValues[index].Values;
		int count = values.Count;
		if (multiValue)
		{
			if (count == 0)
			{
				((IUpdateableListField<string>)(object)field).List = null;
			}
			else
			{
				((IUpdateableListField<string>)(object)field).List = values;
			}
			return;
		}
		switch (count)
		{
		case 0:
			((IUpdateableStringField)field).StringValue = null;
			break;
		case 1:
			((IUpdateableStringField)field).StringValue = values[0];
			break;
		default:
			((IUpdateableStringField)field).StringValue = string.Join(" ", values);
			break;
		}
	}

	internal string GetValue(int index)
	{
		return fieldValues[index].Values[0];
	}
}
