using System;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPPolicyBinding : PolicyBindingConfig
{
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

	public new string Scope
	{
		get
		{
			if (base.Scope != null)
			{
				return base.Scope.ImmutableIdentity;
			}
			return string.Empty;
		}
		set
		{
			if (base.Scope == null)
			{
				base.Scope = new BindingMetadata(null, null, value);
			}
			else
			{
				base.Scope.ImmutableIdentity = value;
			}
		}
	}

	public string AlternativeScope
	{
		get
		{
			if (base.Scope != null)
			{
				return base.Scope.Name;
			}
			return string.Empty;
		}
		set
		{
			if (base.Scope == null)
			{
				base.Scope = new BindingMetadata(null, value, null);
			}
			else
			{
				base.Scope.Name = value;
			}
		}
	}

	public PolicyBindingTypes BindingType
	{
		get
		{
			if (base.Scope != null)
			{
				return base.Scope.Type;
			}
			return PolicyBindingTypes.IndividualResource;
		}
		set
		{
			if (base.Scope == null)
			{
				base.Scope = new BindingMetadata(null, null, null, value);
			}
			else
			{
				base.Scope.Type = value;
			}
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

	public Guid PolicyRuleConfigId_Client
	{
		get
		{
			return SPComplianceUtility.Convert(PolicyRuleConfigId);
		}
		set
		{
			PolicyRuleConfigId = SPComplianceUtility.Convert(value);
		}
	}

	public Guid PolicyAssociationConfigId_Client
	{
		get
		{
			return SPComplianceUtility.Convert(PolicyAssociationConfigId);
		}
		set
		{
			PolicyAssociationConfigId = SPComplianceUtility.Convert(value);
		}
	}

	public override bool IsExempt
	{
		get
		{
			return base.IsExempt;
		}
		set
		{
			base.IsExempt = value;
		}
	}

	public PolicySource Source { get; set; }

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

	public DateTime WhenAppliedUTC_Client
	{
		get
		{
			return SPComplianceUtility.Convert(WhenAppliedUTC);
		}
		set
		{
			WhenAppliedUTC = SPComplianceUtility.Convert(value);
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

	public int BindingType_Client
	{
		get
		{
			return (int)BindingType;
		}
		set
		{
			BindingType = (PolicyBindingTypes)value;
		}
	}

	public int WorkLoad_Client
	{
		get
		{
			return (int)Workload;
		}
		set
		{
			Workload = (Workload)value;
		}
	}

	public int PolicyApplyStatus_Client
	{
		get
		{
			return (int)PolicyApplyStatus;
		}
		set
		{
			PolicyApplyStatus = (PolicyApplyStatus)value;
		}
	}

	public string CanonicalId => SPComplianceObjectFactory.CreateObjectId(this);

	internal SPPolicyBinding()
	{
	}
}
