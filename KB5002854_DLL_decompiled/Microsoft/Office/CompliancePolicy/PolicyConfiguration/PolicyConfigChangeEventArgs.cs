using System;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

public class PolicyConfigChangeEventArgs : EventArgs
{
	public ChangeType ChangeType { get; private set; }

	public PolicyConfigBase PolicyConfig { get; private set; }

	public PolicyConfigProvider Sender { get; set; }

	public PolicyConfigBase OriginalPolicyConfig { get; private set; }

	public bool Handled { get; set; }

	public PolicyConfigChangeEventArgs(PolicyConfigProvider sender, PolicyConfigBase policyConfig, ChangeType changeType)
		: this(sender, policyConfig, changeType, null)
	{
	}

	public PolicyConfigChangeEventArgs(PolicyConfigProvider sender, PolicyConfigBase policyConfig, ChangeType changeType, PolicyConfigBase originalPolicyConfig)
	{
		ArgumentValidator.ThrowIfNull("sender", sender);
		ArgumentValidator.ThrowIfNull("policyConfig", policyConfig);
		Sender = sender;
		PolicyConfig = policyConfig;
		ChangeType = changeType;
		OriginalPolicyConfig = originalPolicyConfig;
	}
}
