using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class Servers : List<Server>
{
	public Servers()
	{
	}

	public Servers(List<Server> list)
		: base((IEnumerable<Server>)list)
	{
	}
}
