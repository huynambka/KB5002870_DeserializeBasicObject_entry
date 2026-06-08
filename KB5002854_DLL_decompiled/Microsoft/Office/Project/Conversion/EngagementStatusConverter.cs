using System.Collections.Generic;

namespace Microsoft.Office.Project.Conversion;

public class EngagementStatusConverter : LookupTableConverter
{
	public override IDictionary<int, string> RawTable
	{
		get
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[0] = "RESOURCE_ENGAGEMENT_STATUS_COMMITED";
			dictionary[1] = "RESOURCE_ENGAGEMENT_STATUS_PROPOSED";
			dictionary[2] = "RESOURCE_ENGAGEMENT_STAUS_DRAFT";
			dictionary[3] = "RESOURCE_ENGAGEMENT_STATUS_REJECTED";
			return dictionary;
		}
	}

	public EngagementStatusConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}
}
