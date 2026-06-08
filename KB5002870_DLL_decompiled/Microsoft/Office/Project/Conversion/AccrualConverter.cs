using System.Collections.Generic;

namespace Microsoft.Office.Project.Conversion;

public class AccrualConverter : LookupTableConverter
{
	public override IDictionary<int, string> RawTable
	{
		get
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[1] = "ACCRUAL_START";
			dictionary[2] = "ACCRUAL_END";
			dictionary[3] = "ACCRUAL_PRORATED";
			return dictionary;
		}
	}

	public AccrualConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}
}
