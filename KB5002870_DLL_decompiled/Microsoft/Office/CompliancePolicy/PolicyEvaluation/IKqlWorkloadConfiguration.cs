using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public interface IKqlWorkloadConfiguration
{
	Dictionary<string, string> PropertyNameMapping { get; set; }

	Dictionary<string, MapKqlPredicateValueDelegate> PropertyValueMapping { get; set; }

	WorkloadKqlConverter KqlConverter { get; set; }

	object WorkloadContext { get; set; }
}
