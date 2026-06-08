using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class PropertyData
{
	public string Id { get; set; }

	public string Name { get; set; }

	public IDictionary<string, string> Properties { get; set; }
}
