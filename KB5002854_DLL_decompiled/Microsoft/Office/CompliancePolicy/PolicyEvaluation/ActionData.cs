using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class ActionData
{
	public string Name { get; set; }

	public List<ArgumentData> Arguments { get; set; }

	public IDictionary<string, string> Properties { get; set; }
}
