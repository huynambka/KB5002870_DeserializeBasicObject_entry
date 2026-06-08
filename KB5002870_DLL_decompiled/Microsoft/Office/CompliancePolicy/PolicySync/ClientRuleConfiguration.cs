using System;
using System.Runtime.Serialization;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
public sealed class ClientRuleConfiguration : RuleConfiguration
{
	public ClientRuleConfiguration()
	{
		base.ObjectType = ConfigurationObjectType.ClientRule;
	}

	public ClientRuleConfiguration(Guid tenantId, Guid objectId)
		: base(tenantId, objectId)
	{
		base.ObjectType = ConfigurationObjectType.ClientRule;
	}
}
