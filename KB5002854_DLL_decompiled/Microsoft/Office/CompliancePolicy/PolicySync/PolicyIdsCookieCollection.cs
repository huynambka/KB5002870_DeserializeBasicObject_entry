using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[CollectionDataContract]
public sealed class PolicyIdsCookieCollection : Collection<PolicyIdsCookie>
{
	[DataMember]
	public Workload Workload { get; private set; }

	[DataMember]
	public ConfigurationObjectType ObjectType { get; private set; }

	public PolicyIdsCookieCollection(Workload workload, ConfigurationObjectType objectType)
	{
		Workload = workload;
		ObjectType = objectType;
	}
}
