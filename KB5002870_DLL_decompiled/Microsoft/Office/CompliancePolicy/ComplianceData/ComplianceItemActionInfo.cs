using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.ComplianceData;

public class ComplianceItemActionInfo
{
	private IDictionary<string, string> properties = new Dictionary<string, string>();

	public string ActionName { get; set; }

	public string CodeVersion { get; set; }

	public string RuleVersion { get; set; }

	public DateTime LastAppliedTimeUTC { get; set; }

	public IDictionary<string, string> Properties
	{
		get
		{
			return properties;
		}
		set
		{
			properties = value;
		}
	}
}
