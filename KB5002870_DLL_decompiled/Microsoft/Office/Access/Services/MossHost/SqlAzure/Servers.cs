using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.MossHost.SqlAzure;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/sqlazure/2010/12/")]
internal class Servers : List<Server>
{
	public Servers()
	{
	}

	public Servers(List<Server> servers)
		: base((IEnumerable<Server>)servers)
	{
	}
}
