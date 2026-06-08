using System;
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

internal sealed class DateTimeFieldResultsReader : IFieldResultsReader
{
	private static readonly LogContext log = new LogContext("DateTimeFieldResultsReader");

	private readonly IStrings[] values;

	private readonly bool multiValue;

	public string Name { get; set; }

	public DateTimeFieldResultsReader(string name, IEnumerable<IDocSumField> docsums, bool multiValue)
	{
		Name = name;
		values = docsums.Cast<IStrings>().ToArray();
		this.multiValue = multiValue;
	}

	public void TransferValueToField(int index, IUpdateableField field)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		IList<string> list = values[index].Values;
		if (multiValue)
		{
			IUpdateableListField<DateTime?> val = (IUpdateableListField<DateTime?>)(object)field;
			if (list.Count != 0)
			{
				if (val.List != null)
				{
					((IUpdateableListField)val).Clear();
				}
				else
				{
					val.List = new List<DateTime?>(list.Count);
				}
				{
					foreach (string item in list)
					{
						val.Add(Parse(item));
					}
					return;
				}
			}
			val.List = null;
		}
		else if (list.Count == 0)
		{
			((IUpdateableDateTimeField)field).NullableDateTimeValue = null;
		}
		else
		{
			((IUpdateableDateTimeField)field).NullableDateTimeValue = Parse(list[list.Count - 1]);
		}
	}

	internal DateTime? Parse(string value)
	{
		if (value == null)
		{
			return null;
		}
		if (!SimplifiedTryParse(value, out var ret))
		{
			ULS.SendTraceTag(2401183u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Could not parse datetime value for field " + Name + " from value " + value, new object[0]));
			return null;
		}
		return ret;
	}

	private bool SimplifiedTryParse(string s, out DateTime ret)
	{
		try
		{
			if (s.Length != 28)
			{
				ULS.SendTraceTag(5014499u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "Reverting to old-school datetime parsing for value {0} due to its length {1}", new object[2] { s, s.Length });
				return DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out ret);
			}
			int num = s[0] - 48;
			num *= 10;
			num += s[1] - 48;
			num *= 10;
			num += s[2] - 48;
			num *= 10;
			num += s[3] - 48;
			int num2 = s[5] - 48;
			num2 *= 10;
			num2 += s[6] - 48;
			int num3 = s[8] - 48;
			num3 *= 10;
			num3 += s[9] - 48;
			int num4 = s[11] - 48;
			num4 *= 10;
			num4 += s[12] - 48;
			int num5 = s[14] - 48;
			num5 *= 10;
			num5 += s[15] - 48;
			int num6 = s[17] - 48;
			num6 *= 10;
			num6 += s[18] - 48;
			int num7 = s[20] - 48;
			num7 *= 10;
			num7 += s[21] - 48;
			num7 *= 10;
			num7 += s[22] - 48;
			int num8 = s[23] - 48;
			num8 *= 10;
			num8 += s[24] - 48;
			num8 *= 10;
			num8 += s[25] - 48;
			num8 *= 10;
			num8 += s[26] - 48;
			ret = new DateTime(new DateTime(num, num2, num3, num4, num5, num6, num7, DateTimeKind.Utc).Ticks + num8, DateTimeKind.Utc);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5014528u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "Reverting to old-school datetime parsing for value {0} due to exception {1}", new object[2] { s, ex });
			return DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out ret);
		}
	}
}
