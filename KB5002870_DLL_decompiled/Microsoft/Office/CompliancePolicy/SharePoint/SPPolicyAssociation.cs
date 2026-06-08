using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPPolicyAssociation : PolicyAssociationConfig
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

	public override string Scope
	{
		get
		{
			return base.Scope;
		}
		set
		{
			base.Scope = value;
		}
	}

	public override IEnumerable<Guid> PolicyDefinitionConfigIds
	{
		get
		{
			return base.PolicyDefinitionConfigIds;
		}
		set
		{
			base.PolicyDefinitionConfigIds = value;
		}
	}

	public override bool AllowOverride
	{
		get
		{
			return base.AllowOverride;
		}
		set
		{
			base.AllowOverride = value;
		}
	}

	internal AssociationType AssociationType { get; set; }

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

	public Guid DefaultPolicyDefinitionConfigId_Client
	{
		get
		{
			return SPComplianceUtility.Convert(DefaultPolicyDefinitionConfigId);
		}
		set
		{
			DefaultPolicyDefinitionConfigId = SPComplianceUtility.Convert(value);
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

	internal SPPolicyAssociation()
	{
	}
}
