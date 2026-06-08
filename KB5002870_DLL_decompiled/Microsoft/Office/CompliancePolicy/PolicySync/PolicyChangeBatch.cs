using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
[KnownType(typeof(AssociationConfiguration))]
[KnownType(typeof(BindingConfiguration))]
[KnownType(typeof(PolicyConfiguration))]
[KnownType(typeof(RuleConfiguration))]
[KnownType(typeof(ScopeConfiguration))]
[KnownType(typeof(TenantCookie))]
[KnownType(typeof(TenantCookieCollection))]
public sealed class PolicyChangeBatch
{
	[DataMember]
	public IEnumerable<PolicyConfigurationBase> Changes { get; set; }

	[DataMember]
	public TenantCookieCollection NewCookies { get; set; }
}
