using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class PolicyRuleData
{
	public string Name { get; set; }

	public Guid StorageId { get; set; }

	public ConditionData ConditionData { get; set; }

	public List<ActionData> ActionsData { get; set; }

	public bool IsCompatibleVersion { get; set; }

	public Dictionary<string, string> AttributeData { get; set; }

	public List<Dictionary<string, string>> RuleTags { get; set; }

	public List<KeyValuePair<string, string>> Settings { get; set; }

	public PolicyRuleData()
	{
		ActionsData = new List<ActionData>();
		AttributeData = new Dictionary<string, string>();
		RuleTags = new List<Dictionary<string, string>>();
		IsCompatibleVersion = true;
	}
}
