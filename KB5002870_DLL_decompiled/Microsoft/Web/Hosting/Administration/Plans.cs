using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class Plans : List<Plan>
{
	public Plans()
	{
	}

	public Plans(List<Plan> plans)
		: base((IEnumerable<Plan>)plans)
	{
	}
}
