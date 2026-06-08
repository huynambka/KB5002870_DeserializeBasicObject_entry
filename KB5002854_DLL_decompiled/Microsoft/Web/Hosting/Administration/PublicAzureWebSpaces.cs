using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
internal class PublicAzureWebSpaces : List<PublicAzureWebSpace>
{
	public PublicAzureWebSpaces()
	{
	}

	public PublicAzureWebSpaces(List<PublicAzureWebSpace> webspaces)
		: base((IEnumerable<PublicAzureWebSpace>)webspaces)
	{
	}
}
