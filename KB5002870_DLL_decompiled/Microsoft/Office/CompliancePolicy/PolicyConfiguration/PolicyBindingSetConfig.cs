using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

public sealed class PolicyBindingSetConfig : PolicyConfigBase
{
	public override ConfigurationObjectType ObjectType => ConfigurationObjectType.Binding;

	public Guid PolicyDefinitionConfigId
	{
		get
		{
			object obj = base[PolicyBindingSetConfigSchema.PolicyDefinitionConfigId];
			if (obj != null)
			{
				return (Guid)obj;
			}
			return default(Guid);
		}
		set
		{
			base[PolicyBindingSetConfigSchema.PolicyDefinitionConfigId] = value;
		}
	}

	public IEnumerable<PolicyBindingConfig> AppliedScopes
	{
		get
		{
			return (IEnumerable<PolicyBindingConfig>)base[PolicyBindingSetConfigSchema.AppliedScopes];
		}
		set
		{
			base[PolicyBindingSetConfigSchema.AppliedScopes] = value;
		}
	}

	public override void ResetChangeTracking()
	{
		if (AppliedScopes != null)
		{
			foreach (PolicyBindingConfig appliedScope in AppliedScopes)
			{
				appliedScope.ResetChangeTracking();
			}
		}
		base.ResetChangeTracking();
	}

	public override void MarkAsDeleted()
	{
		base.MarkAsDeleted();
		if (AppliedScopes == null)
		{
			return;
		}
		foreach (PolicyBindingConfig appliedScope in AppliedScopes)
		{
			appliedScope.MarkAsDeleted();
		}
	}
}
