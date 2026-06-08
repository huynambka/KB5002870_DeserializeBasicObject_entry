using System.Collections.Generic;

namespace Microsoft.Office.Project.Conversion;

public class ProjectTypeConverter : LookupTableConverter
{
	public override IDictionary<int, string> RawTable
	{
		get
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[0] = "PROJECT_TYPE_PROJECT";
			dictionary[1] = "PROJECT_TYPE_TEMPLATE";
			dictionary[2] = "PROJECT_TYPE_GLOBAL";
			dictionary[3] = "PROJECT_TYPE_RESGLOBAL";
			dictionary[4] = "PROJECT_TYPE_LWP";
			dictionary[5] = "PROJECT_TYPE_INSERTEDPROJECT";
			dictionary[6] = "PROJECT_TYPE_MASTERPROJECT";
			return dictionary;
		}
	}

	public ProjectTypeConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}
}
