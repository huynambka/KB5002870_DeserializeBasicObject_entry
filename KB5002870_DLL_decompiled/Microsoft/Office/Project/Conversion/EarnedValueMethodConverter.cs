using System.Collections.Generic;

namespace Microsoft.Office.Project.Conversion;

public class EarnedValueMethodConverter : LookupTableConverter
{
	public override IDictionary<int, string> RawTable
	{
		get
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[0] = "EVMETH_PCTCOMPLETE";
			dictionary[1] = "EVMETH_PHYPCTCOMPLETE";
			return dictionary;
		}
	}

	public EarnedValueMethodConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}
}
