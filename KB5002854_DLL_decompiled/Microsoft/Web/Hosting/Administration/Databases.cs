using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class Databases : List<Database>
{
	public Databases()
	{
	}

	public Databases(List<Database> databases)
		: base((IEnumerable<Database>)databases)
	{
	}
}
