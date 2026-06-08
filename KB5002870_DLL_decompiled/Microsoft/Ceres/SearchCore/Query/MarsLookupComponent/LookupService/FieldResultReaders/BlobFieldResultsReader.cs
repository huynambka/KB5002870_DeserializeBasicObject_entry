using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.FieldResultReaders;

internal sealed class BlobFieldResultsReader : IFieldResultsReader
{
	private readonly IStrings[] fieldValues;

	private readonly bool multiValue;

	public string Name { get; private set; }

	public BlobFieldResultsReader(string name, IEnumerable<IDocSumField> fieldValues, bool multiValue)
	{
		Name = name;
		this.fieldValues = fieldValues.Cast<IStrings>().ToArray();
		this.multiValue = multiValue;
	}

	public void TransferValueToField(int index, IUpdateableField field)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		IList<string> values = fieldValues[index].Values;
		if (multiValue)
		{
			IUpdateableListField<byte[]> val = (IUpdateableListField<byte[]>)(object)field;
			if (values.Count != 0)
			{
				if (val.List != null)
				{
					((IUpdateableListField)val).Clear();
				}
				else
				{
					val.List = new List<byte[]>(values.Count);
				}
				{
					foreach (string item in values)
					{
						val.Add(Convert.FromBase64String(item));
					}
					return;
				}
			}
			val.List = null;
		}
		else if (values.Count == 0)
		{
			((IUpdateableBlobField)field).BlobValue = null;
		}
		else
		{
			string s = values[values.Count - 1];
			((IUpdateableBlobField)field).BlobValue = Convert.FromBase64String(s);
		}
	}
}
