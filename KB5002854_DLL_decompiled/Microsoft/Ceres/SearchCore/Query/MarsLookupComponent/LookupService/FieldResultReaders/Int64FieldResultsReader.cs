using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.FieldResultReaders;

internal sealed class Int64FieldResultsReader : IFieldResultsReader
{
	private readonly IInt64s[] values;

	private readonly bool multiValue;

	public string Name { get; private set; }

	public Int64FieldResultsReader(string name, IEnumerable<IDocSumField> fieldValues, bool multiValue)
	{
		Name = name;
		values = fieldValues.Cast<IInt64s>().ToArray();
		this.multiValue = multiValue;
	}

	public void TransferValueToField(int index, IUpdateableField field)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		IList<long> list = values[index].Values;
		if (multiValue)
		{
			IUpdateableListField<long?> val = (IUpdateableListField<long?>)(object)field;
			if (list.Count != 0)
			{
				if (val.List != null)
				{
					((IUpdateableListField)val).Clear();
				}
				else
				{
					val.List = new List<long?>(list.Count);
				}
				{
					foreach (long item in list)
					{
						val.Add((long?)item);
					}
					return;
				}
			}
			val.List = null;
		}
		else if (list.Count == 0)
		{
			((IUpdateableInt64Field)field).NullableInt64Value = null;
		}
		else
		{
			((IUpdateableInt64Field)field).Int64Value = list[list.Count - 1];
		}
	}
}
