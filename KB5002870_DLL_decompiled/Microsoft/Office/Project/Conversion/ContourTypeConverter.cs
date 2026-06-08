using System.Collections.Generic;

namespace Microsoft.Office.Project.Conversion;

public class ContourTypeConverter : LookupTableConverter
{
	public override IDictionary<int, string> RawTable
	{
		get
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[0] = "CONT_TYPE_FLAT";
			dictionary[1] = "CONT_TYPE_BACK_LOADED";
			dictionary[2] = "CONT_TYPE_FRONT_LOADED";
			dictionary[3] = "CONT_TYPE_DOUBLE_PEAK";
			dictionary[4] = "CONT_TYPE_EARLY_PEAK";
			dictionary[5] = "CONT_TYPE_LATE_PEAK";
			dictionary[6] = "CONT_TYPE_BELL";
			dictionary[7] = "CONT_TYPE_TURTLE";
			dictionary[8] = "CONT_TYPE_USER_DEFINED";
			return dictionary;
		}
	}

	public ContourTypeConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}
}
