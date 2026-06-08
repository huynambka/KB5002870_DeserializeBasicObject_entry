using System.Collections.Generic;

namespace Microsoft.Office.Project.Conversion;

public class StatusUpdateTypeConverter : LookupTableConverter
{
	public override IDictionary<int, string> RawTable
	{
		get
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[0] = "STATUS_UPDATE_TYPE_UPDATE";
			dictionary[1] = "STATUS_UPDATE_TYPE_DECLINE";
			dictionary[2] = "STATUS_UPDATE_TYPE_CREATE_TASK";
			dictionary[3] = "STATUS_UPDATE_TYPE_DELEGATE";
			dictionary[4] = "STATUS_UPDATE_TYPE_CREATE_ASSIGNMENT";
			dictionary[5] = "STATUS_UPDATE_TYPE_TEAM_DELEGATE";
			dictionary[6] = "STATUS_UPDATE_TYPE_DELETE_TASK";
			dictionary[7] = "STATUS_UPDATE_TYPE_DELETE_ASSIGNMENT";
			return dictionary;
		}
	}

	public StatusUpdateTypeConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}
}
