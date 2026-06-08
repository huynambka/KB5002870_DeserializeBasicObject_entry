using System.Collections.Generic;

namespace Microsoft.Office.Project.Conversion;

public class ConstraintTypeConverter : LookupTableConverter
{
	public override IDictionary<int, string> RawTable
	{
		get
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[0] = "CONS_TYPE_ASAP";
			dictionary[1] = "CONS_TYPE_ALAP";
			dictionary[2] = "CONS_TYPE_MSO";
			dictionary[3] = "CONS_TYPE_MFO";
			dictionary[4] = "CONS_TYPE_SNET";
			dictionary[5] = "CONS_TYPE_SNLT";
			dictionary[6] = "CONS_TYPE_FNET";
			dictionary[7] = "CONS_TYPE_FNLT";
			return dictionary;
		}
	}

	public ConstraintTypeConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}
}
