using System;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

public class PolicyDefinitionConfig : PolicyConfigBase
{
	public override ConfigurationObjectType ObjectType => ConfigurationObjectType.Policy;

	public virtual string Description
	{
		get
		{
			return (string)base[PolicyDefinitionConfigSchema.Description];
		}
		set
		{
			base[PolicyDefinitionConfigSchema.Description] = value;
		}
	}

	public virtual string Comment
	{
		get
		{
			return (string)base[PolicyDefinitionConfigSchema.Comment];
		}
		set
		{
			base[PolicyDefinitionConfigSchema.Comment] = value;
		}
	}

	public virtual Guid? DefaultPolicyRuleConfigId
	{
		get
		{
			return (Guid?)base[PolicyDefinitionConfigSchema.DefaultPolicyRuleConfigId];
		}
		set
		{
			base[PolicyDefinitionConfigSchema.DefaultPolicyRuleConfigId] = value;
		}
	}

	public virtual Mode Mode
	{
		get
		{
			object obj = base[PolicyDefinitionConfigSchema.Mode];
			if (obj != null)
			{
				return (Mode)obj;
			}
			return Mode.Enforce;
		}
		set
		{
			base[PolicyDefinitionConfigSchema.Mode] = value;
		}
	}

	public virtual PolicyScenario Scenario
	{
		get
		{
			object obj = base[PolicyDefinitionConfigSchema.Scenario];
			if (obj != null)
			{
				return (PolicyScenario)obj;
			}
			return PolicyScenario.Retention;
		}
		set
		{
			base[PolicyDefinitionConfigSchema.Scenario] = value;
		}
	}

	public virtual bool Enabled
	{
		get
		{
			object obj = base[PolicyDefinitionConfigSchema.Enabled];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			base[PolicyDefinitionConfigSchema.Enabled] = value;
		}
	}

	public virtual string CreatedBy
	{
		get
		{
			return (string)base[PolicyDefinitionConfigSchema.CreatedBy];
		}
		set
		{
			base[PolicyDefinitionConfigSchema.CreatedBy] = value;
		}
	}

	public virtual string LastModifiedBy
	{
		get
		{
			return (string)base[PolicyDefinitionConfigSchema.LastModifiedBy];
		}
		set
		{
			base[PolicyDefinitionConfigSchema.LastModifiedBy] = value;
		}
	}

	public virtual int Priority
	{
		get
		{
			object obj = base[PolicyDefinitionConfigSchema.Priority];
			if (obj != null)
			{
				return (int)obj;
			}
			return 0;
		}
		set
		{
			base[PolicyDefinitionConfigSchema.Priority] = value;
		}
	}

	public virtual int PolicyFlags
	{
		get
		{
			object obj = base[PolicyDefinitionConfigSchema.PolicyFlags];
			if (obj != null)
			{
				return (int)obj;
			}
			return 0;
		}
		set
		{
			base[PolicyDefinitionConfigSchema.PolicyFlags] = value;
		}
	}

	public virtual string PolicyBlob
	{
		get
		{
			return (string)base[PolicyDefinitionConfigSchema.PolicyBlob];
		}
		set
		{
			base[PolicyDefinitionConfigSchema.PolicyBlob] = value;
		}
	}
}
