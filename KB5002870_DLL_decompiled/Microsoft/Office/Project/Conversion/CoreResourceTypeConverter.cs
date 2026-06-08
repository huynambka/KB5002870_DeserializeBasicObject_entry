using System.Collections.Generic;

namespace Microsoft.Office.Project.Conversion;

public class CoreResourceTypeConverter : LookupTableConverter
{
	public override IDictionary<int, string> RawTable
	{
		get
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[0] = "RES_TYPE_WORK";
			dictionary[1] = "RES_TYPE_MATERIAL";
			dictionary[2] = "RES_TYPE_COST";
			return dictionary;
		}
	}

	public CoreResourceTypeConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}
}
