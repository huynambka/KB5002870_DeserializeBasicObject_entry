using System;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPPolicyRule : PolicyRuleConfig
{
	private PolicyRule rule;

	private bool isRuleContentDirty = true;

	private bool isRuleDirty = true;

	public override Guid Identity
	{
		get
		{
			return base.Identity;
		}
		set
		{
			base.Identity = value;
		}
	}

	public override string Name
	{
		get
		{
			return base.Name;
		}
		set
		{
			base.Name = value;
		}
	}

	public override string Description
	{
		get
		{
			return base.Description;
		}
		set
		{
			base.Description = value;
		}
	}

	public override string Comment
	{
		get
		{
			return base.Comment;
		}
		set
		{
			base.Comment = value;
		}
	}

	public override Guid PolicyDefinitionConfigId
	{
		get
		{
			return base.PolicyDefinitionConfigId;
		}
		set
		{
			base.PolicyDefinitionConfigId = value;
		}
	}

	public override int Priority
	{
		get
		{
			return base.Priority;
		}
		set
		{
			base.Priority = value;
		}
	}

	public override string RuleBlob
	{
		get
		{
			if (isRuleContentDirty)
			{
				base.RuleBlob = SPComplianceUtility.SerializePolicyRule(rule);
				isRuleContentDirty = false;
			}
			return base.RuleBlob;
		}
		set
		{
			base.RuleBlob = value;
			isRuleContentDirty = false;
			isRuleDirty = true;
		}
	}

	public PolicyRule Rule
	{
		get
		{
			if (isRuleDirty)
			{
				rule = SPComplianceUtility.DeSerializePolicyRule(base.RuleBlob, base.Scenario);
				isRuleDirty = false;
			}
			return rule;
		}
		set
		{
			rule = value;
			isRuleContentDirty = true;
			isRuleDirty = false;
		}
	}

	public PolicySource Source { get; set; }

	public override bool Enabled
	{
		get
		{
			return base.Enabled;
		}
		set
		{
			base.Enabled = value;
		}
	}

	public override string CreatedBy
	{
		get
		{
			return base.CreatedBy;
		}
		set
		{
			base.CreatedBy = value;
		}
	}

	public override string LastModifiedBy
	{
		get
		{
			return base.LastModifiedBy;
		}
		set
		{
			base.LastModifiedBy = value;
		}
	}

	public int Mode_Client
	{
		get
		{
			return (int)Mode;
		}
		set
		{
			Mode = (Mode)value;
		}
	}

	public int Source_Client
	{
		get
		{
			return (int)Source;
		}
		set
		{
			Source = (PolicySource)value;
		}
	}

	public int Scenario_Client
	{
		get
		{
			return (int)Scenario;
		}
		set
		{
			Scenario = (PolicyScenario)value;
		}
	}

	public string CanonicalId => SPComplianceObjectFactory.CreateObjectId(this);

	public DateTime WhenCreatedUTC_Client
	{
		get
		{
			return SPComplianceUtility.Convert(WhenCreatedUTC);
		}
		set
		{
			WhenCreatedUTC = SPComplianceUtility.Convert(value);
		}
	}

	public DateTime WhenChangedUTC_Client
	{
		get
		{
			return SPComplianceUtility.Convert(WhenChangedUTC);
		}
		set
		{
			WhenChangedUTC = SPComplianceUtility.Convert(value);
		}
	}

	public Guid Version_Client
	{
		get
		{
			return base.Version;
		}
		set
		{
			base.Version = value;
		}
	}

	internal SPPolicyRule()
	{
	}
}
