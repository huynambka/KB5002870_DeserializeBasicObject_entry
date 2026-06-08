using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.FieldResultReaders;

internal sealed class DoubleFieldResultsReader : IFieldResultsReader
{
	private readonly IDoubles[] values;

	private readonly bool multiValue;

	public string Name { get; private set; }

	public DoubleFieldResultsReader(string name, IEnumerable<IDocSumField> fieldValues, bool multiValue)
	{
		Name = name;
		values = fieldValues.Cast<IDoubles>().ToArray();
		this.multiValue = multiValue;
	}

	public void TransferValueToField(int index, IUpdateableField field)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		IList<double> list = values[index].Values;
		if (multiValue)
		{
			IUpdateableListField<double?> val = (IUpdateableListField<double?>)(object)field;
			if (list.Count != 0)
			{
				if (val.List != null)
				{
					((IUpdateableListField)val).Clear();
				}
				else
				{
					val.List = new List<double?>(list.Count);
				}
				{
					foreach (double item in list)
					{
						double value = item;
						val.Add((double?)value);
					}
					return;
				}
			}
			val.List = null;
		}
		else if (list.Count == 0)
		{
			((IUpdateableDoubleField)field).NullableDoubleValue = null;
		}
		else
		{
			((IUpdateableDoubleField)field).DoubleValue = list[list.Count - 1];
		}
	}
}
