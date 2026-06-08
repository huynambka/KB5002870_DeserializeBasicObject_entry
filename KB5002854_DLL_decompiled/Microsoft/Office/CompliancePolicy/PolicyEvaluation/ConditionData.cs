using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class ConditionData
{
	public List<List<KeyValuePair<string, string>>> KeyValueEntries { get; set; }

	public List<string> TextEntries { get; set; }

	public Dictionary<string, string> Properties { get; set; }

	public List<ConditionData> SubConditionsData { get; set; }

	public string Name { get; set; }
}
