using System.Collections.Generic;

namespace Microsoft.Office.Project.Conversion;

public class TaskStatusConverter : LookupTableConverter
{
	public override IDictionary<int, string> RawTable
	{
		get
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[0] = "TASK_STATUS_COMPLETE";
			dictionary[1] = "TASK_STATUS_ONSCHEDULE";
			dictionary[2] = "TASK_STATUS_LATE";
			dictionary[3] = "TASK_STATUS_FUTURETASK";
			dictionary[4] = "TASK_STATUS_NODATA";
			return dictionary;
		}
	}

	public TaskStatusConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}
}
