using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.Evaluation.Operators.Utilities;

public static class OutputTypeConfigurableOperatorExtensions
{
	public static IRecordSetTypeDescriptor ConfiguredOutput(this IOutputTypeConfigurableOperator op, PlugInStatus status)
	{
		if (op == null)
		{
			throw new ArgumentNullException("op");
		}
		if (op.Schema == null)
		{
			status.AddError("The schema property must be set.");
			return null;
		}
		List<FieldDefinition> list = op.Schema.ToList();
		List<FieldOccurrence> list2 = new List<FieldOccurrence>();
		int count = list.Count;
		FieldOccurrence[] array = (FieldOccurrence[])(object)new FieldOccurrence[count];
		if (op.SortedPrefix < 0)
		{
			status.AddError("The sorted prefix cannot be negative.");
			return null;
		}
		if (op.SortedPrefix > count)
		{
			status.AddError("Sorted prefix cannot be larger than the number of fields.Was " + op.SortedPrefix + ", but there where only " + count + " fields.");
			return null;
		}
		for (int i = 0; i < count; i++)
		{
			array[i] = list[i].AsOccurrence(status, i);
		}
		if (op.PrimaryKeys != null)
		{
			foreach (string primaryKey in op.PrimaryKeys)
			{
				bool flag = false;
				int j;
				for (j = 0; j < array.Length; j++)
				{
					if (array[j].Name.Equals(primaryKey))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					list2.Add(array[j]);
					continue;
				}
				status.AddError("The specified primary key " + primaryKey + " was not found among the fields.");
				return null;
			}
		}
		if (status.Status != ValidationStatus.Error)
		{
			return RecordSetTypeDescriptors.Create(RecordTypeDescriptors.Create(array), op.SortedPrefix, (IEnumerable<FieldOccurrence>)list2);
		}
		return null;
	}
}
