using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class Policy
{
	public Guid PolicyId { get; set; }

	public IEnumerable<Rule> Rules { get; set; }

	public Policy()
	{
	}

	public Policy(Guid policyId, IEnumerable<Rule> rules)
	{
		PolicyId = policyId;
		Rules = rules;
	}

	public Policy(Guid policyId, Rule rule)
	{
		PolicyId = policyId;
		Rules = new Rule[1] { rule };
	}
}
