using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.Monitor;

internal class PolicySyncFailureInformation
{
	public Guid PolicyId { get; set; }

	public HashSet<ConfigurationObjectType> ObjectTypes { get; set; }

	public Exception LastException { get; set; }

	public PolicySyncFailureInformation(Guid policyId)
	{
		PolicyId = policyId;
		ObjectTypes = new HashSet<ConfigurationObjectType>();
	}

	public override string ToString()
	{
		string text = $"PolicyId={PolicyId}";
		if (ObjectTypes.Any())
		{
			text += string.Format("\r\nFailures:{0}", string.Join(",", ObjectTypes));
		}
		return text;
	}
}
