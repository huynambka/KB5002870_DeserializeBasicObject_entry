using System.Collections.Generic;

namespace Microsoft.Office.Project.Conversion;

public class CostRateTableNameConverter : LookupTableConverter
{
	public override IDictionary<int, string> RawTable
	{
		get
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[0] = "ASSN_COST_RATE_TABLE_NAME_0";
			dictionary[1] = "ASSN_COST_RATE_TABLE_NAME_1";
			dictionary[2] = "ASSN_COST_RATE_TABLE_NAME_2";
			dictionary[3] = "ASSN_COST_RATE_TABLE_NAME_3";
			dictionary[4] = "ASSN_COST_RATE_TABLE_NAME_4";
			return dictionary;
		}
	}

	public CostRateTableNameConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}
}
