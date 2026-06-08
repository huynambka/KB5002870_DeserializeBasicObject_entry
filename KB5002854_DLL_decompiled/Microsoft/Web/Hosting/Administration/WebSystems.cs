using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class WebSystems : List<WebSystem>
{
	public WebSystems()
	{
	}

	public WebSystems(List<WebSystem> list)
		: base((IEnumerable<WebSystem>)list)
	{
	}
}
