using System;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPPolicyDefinition : PolicyDefinitionConfig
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

	public PolicySource Source { get; set; }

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

	public override string PolicyBlob
	{
		get
		{
			return base.PolicyBlob;
		}
		set
		{
			base.PolicyBlob = value;
		}
	}

	public override int PolicyFlags
	{
		get
		{
			return base.PolicyFlags;
		}
		set
		{
			base.PolicyFlags = value;
		}
	}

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

	public string CanonicalId => SPComplianceObjectFactory.CreateObjectId(this);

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

	public Guid DefaultPolicyRuleConfigId_Client
	{
		get
		{
			return SPComplianceUtility.Convert(DefaultPolicyRuleConfigId);
		}
		set
		{
			DefaultPolicyRuleConfigId = SPComplianceUtility.Convert(value);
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

	internal SPPolicyDefinition()
	{
	}
}
