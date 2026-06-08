using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.FieldResultReaders;

internal sealed class DecimalFieldResultsReader : IFieldResultsReader
{
	private static readonly LogContext log = new LogContext("DecimalFieldResultsReader");

	private readonly IStrings[] fieldValues;

	private readonly bool multiValue;

	public string Name { get; private set; }

	public DecimalFieldResultsReader(string name, IEnumerable<IDocSumField> fieldValues, bool multiValue)
	{
		Name = name;
		this.fieldValues = fieldValues.Cast<IStrings>().ToArray();
		this.multiValue = multiValue;
	}

	public void TransferValueToField(int index, IUpdateableField field)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		IList<string> values = fieldValues[index].Values;
		if (multiValue)
		{
			IUpdateableListField<decimal?> val = (IUpdateableListField<decimal?>)(object)field;
			if (values.Count != 0)
			{
				if (val.List != null)
				{
					((IUpdateableListField)val).Clear();
				}
				else
				{
					val.List = new List<decimal?>(values.Count);
				}
				{
					foreach (string item in values)
					{
						val.Add((decimal?)Parse(item));
					}
					return;
				}
			}
			val.List = null;
		}
		else if (values.Count == 0)
		{
			((IUpdateableDecimalField)field).NullableDecimalValue = null;
		}
		else
		{
			((IUpdateableDecimalField)field).DecimalValue = Parse(values[values.Count - 1]);
		}
	}

	private decimal Parse(string value)
	{
		if (!decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			ULS.SendTraceTag(2401184u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Could not parse decimal value for field " + Name + " from value " + value, new object[0]));
		}
		return result;
	}
}
