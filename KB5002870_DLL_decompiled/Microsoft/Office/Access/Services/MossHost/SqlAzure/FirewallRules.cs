using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.MossHost.SqlAzure;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/sqlazure/2010/12/")]
internal class FirewallRules : List<FirewallRule>
{
	public FirewallRules()
	{
	}

	public FirewallRules(List<FirewallRule> firewallRules)
		: base((IEnumerable<FirewallRule>)firewallRules)
	{
	}
}
