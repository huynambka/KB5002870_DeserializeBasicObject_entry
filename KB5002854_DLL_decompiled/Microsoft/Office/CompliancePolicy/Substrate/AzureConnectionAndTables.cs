using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.Substrate;

public class AzureConnectionAndTables
{
	public string AzureTableStorageSASKey { get; set; }

	public List<string> AppTableNames { get; set; }
}
