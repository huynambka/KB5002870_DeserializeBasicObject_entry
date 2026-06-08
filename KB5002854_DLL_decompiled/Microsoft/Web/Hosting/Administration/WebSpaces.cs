using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class WebSpaces : List<WebSpace>
{
	public WebSpaces()
	{
	}

	public WebSpaces(List<WebSpace> webspaces)
		: base((IEnumerable<WebSpace>)webspaces)
	{
	}
}
