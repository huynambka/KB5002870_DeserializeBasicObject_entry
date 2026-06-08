using System.Collections.Generic;

namespace Microsoft.Office.Project.Conversion;

public class TaskTypeConverter : LookupTableConverter
{
	public override IDictionary<int, string> RawTable
	{
		get
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[0] = "TASK_TYPE_FIXED_UNITS";
			dictionary[1] = "TASK_TYPE_FIXED_DURATION";
			dictionary[2] = "TASK_TYPE_FIXED_WORK";
			return dictionary;
		}
	}

	public TaskTypeConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}
}
