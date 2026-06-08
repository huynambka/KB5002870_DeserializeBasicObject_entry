using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class PolicyConfigurationEntry
{
	public sealed class PolicyRuleWrapper
	{
		public PolicyRule Rule { get; private set; }

		public PolicyRule LegacyRule { get; private set; }

		public PolicyRule ActiveRule => LegacyRule ?? Rule;

		public PolicyRuleWrapper(PolicyRule rule, PolicyRule legacyRule)
		{
			if (rule == null && legacyRule == null)
			{
				throw new PolicyConfigProviderPermanentException("Rule and Legacy rule cannot both be null");
			}
			Rule = rule;
			LegacyRule = legacyRule;
		}
	}

	public PolicyDefinitionConfig PolicyDefinitionConfig { get; set; }

	public IList<PolicyRuleWrapper> PolicyRules { get; set; }

	public IList<PolicyBindingConfig> BindingConfigs { get; set; }

	public PolicyConfigurationEntry()
	{
	}

	public PolicyConfigurationEntry(PolicyDefinitionConfig policyConfig, IList<PolicyRuleWrapper> rules, IList<PolicyBindingConfig> bindings)
	{
		PolicyDefinitionConfig = policyConfig;
		PolicyRules = rules;
		BindingConfigs = bindings;
	}
}
