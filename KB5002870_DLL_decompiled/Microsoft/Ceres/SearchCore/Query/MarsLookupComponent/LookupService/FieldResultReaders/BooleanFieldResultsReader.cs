using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.FieldResultReaders;

internal sealed class BooleanFieldResultsReader : IFieldResultsReader
{
	private const string AlternativeBoolTrue = "1";

	private const string AlternativeBoolFalse = "0";

	private static readonly LogContext log = new LogContext("BooleanFieldResultsReader");

	private readonly IStrings[] values;

	private readonly bool multiValue;

	public string Name { get; private set; }

	public BooleanFieldResultsReader(string name, IEnumerable<IDocSumField> docsums, bool multiValue)
	{
		Name = name;
		values = docsums.Cast<IStrings>().ToArray();
		this.multiValue = multiValue;
	}

	public void TransferValueToField(int index, IUpdateableField field)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		IList<string> list = values[index].Values;
		if (multiValue)
		{
			IUpdateableListField<bool?> val = (IUpdateableListField<bool?>)(object)field;
			if (list.Count != 0)
			{
				if (val.List != null)
				{
					((IUpdateableListField)val).Clear();
				}
				else
				{
					val.List = new List<bool?>(list.Count);
				}
				{
					foreach (string item in list)
					{
						val.Add((bool?)Parse(item));
					}
					return;
				}
			}
			val.List = null;
		}
		else if (list.Count == 0)
		{
			((IUpdateableBooleanField)field).NullableBooleanValue = null;
		}
		else
		{
			((IUpdateableBooleanField)field).BooleanValue = Parse(list[list.Count - 1]);
		}
	}

	private bool Parse(string value)
	{
		if (!bool.TryParse(value, out var result))
		{
			if (value != null)
			{
				if (value.Equals("1"))
				{
					return true;
				}
				if (value.Equals("0"))
				{
					return false;
				}
				ULS.SendTraceTag(2401181u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Could not parse boolean value for field " + Name + " from value " + value, new object[0]));
			}
			else
			{
				ULS.SendTraceTag(2401182u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Could not parse boolean value for field " + Name + " from value " + value, new object[0]));
			}
		}
		return result;
	}
}
