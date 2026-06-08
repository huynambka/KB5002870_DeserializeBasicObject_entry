using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
[KnownType(typeof(AssociationConfiguration))]
[KnownType(typeof(BindingConfiguration))]
[KnownType(typeof(PolicyConfiguration))]
[KnownType(typeof(PolicyIdsCookie))]
[KnownType(typeof(PolicyIdsCookieCollection))]
[KnownType(typeof(RuleConfiguration))]
[KnownType(typeof(ScopeConfiguration))]
public sealed class PolicyIdsChangeBatch
{
	[DataMember]
	public IEnumerable<PolicyConfigurationBase> Changes { get; set; }

	[DataMember]
	public PolicyIdsCookieCollection NewCookies { get; set; }

	[DataMember]
	public PolicyIdsCookie MergedCookie { get; set; }
}
