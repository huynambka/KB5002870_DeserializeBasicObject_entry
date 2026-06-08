using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
public sealed class PolicyIdsCookie : TenantCookie
{
	[DataMember]
	public IEnumerable<Guid> PolicyIds { get; set; }

	public PolicyIdsCookie(Guid tenantId, byte[] cookie, Workload workload, ConfigurationObjectType objectType, IEnumerable<Guid> policyIds, DateTime? deletedObjectTimeThreshold)
		: base(tenantId, cookie, workload, objectType, deletedObjectTimeThreshold)
	{
		if (policyIds == null)
		{
			throw new ArgumentNullException("policyIds");
		}
		PolicyIds = policyIds;
	}
}
