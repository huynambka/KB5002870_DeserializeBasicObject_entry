using System.Collections.Generic;

namespace Microsoft.Office.Project.Conversion;

public class CommittedDecisionResultConverter : LookupTableConverter
{
	public override IDictionary<int, string> RawTable
	{
		get
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary[0] = "COMMITED_DECISION_RESULT_FORCED_IN";
			dictionary[1] = "COMMITED_DECISION_RESULT_FORCED_OUT";
			dictionary[2] = "COMMITED_DECISION_RESULT_OUT";
			dictionary[3] = "COMMITED_DECISION_RESULT_IN";
			return dictionary;
		}
	}

	public CommittedDecisionResultConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}
}
