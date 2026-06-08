using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.ComplianceData;

public class ComplianceItemRuleInfo
{
	private IDictionary<string, ComplianceItemActionInfo> actions = new Dictionary<string, ComplianceItemActionInfo>();

	private IDictionary<string, string> properties = new Dictionary<string, string>();

	public Guid RuleId { get; set; }

	public PolicyScenario Scenario { get; set; }

	public IDictionary<string, ComplianceItemActionInfo> Actions
	{
		get
		{
			return actions;
		}
		set
		{
			actions = value;
		}
	}

	public IDictionary<string, string> Properties
	{
		get
		{
			return properties;
		}
		set
		{
			properties = value;
		}
	}
}
